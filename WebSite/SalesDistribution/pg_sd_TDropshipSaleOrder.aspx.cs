using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Telerik.Web.UI;
using Telerik.Web.UI.Grid;
using System.Data.SqlClient;
using System.Configuration;
using System.Collections;
using AjaxControlToolkit;
using CrystalDecisions.CrystalReports.Engine;

namespace DentaSoft.SalesDistribution
{
    public partial class pg_sd_TDropshipSaleOrder : System.Web.UI.Page
    {
        //*** Replace  With the your table name
        //*** Replace WS_ With Your Module Name
        //*** Add Form related Message In Table.

        #region Varibles_Declaration

        //*** Changes required if module is different
        WS_MetaCube.WS_SalesDistribution objWS_SalesDistribution;
        WS_DentaSoft.WS_General objWS_General;
        WS_DentaSoft.WS_Admin objWS_Admin;
        WS_DentaSoft.WS_Common objWS_Common;
        WS_DentaSoft.WS_Reports objWS_Report;
        int pvarDataSet_RowCounter;


        const byte pconstDataSet_Table_SD_tdropshipsaleorder = 0;
        const byte pconstDataSet_Table_SD_tdropshipsaleorderdetail = 0;

        const byte pconstDataSet_Table_Invoice_TCD_Information = 0;
        const byte pconstDataSet_Table_Invoice_Slab_Information = 1;
        const byte pconstDataSet_Table_Invoice_OtherTCD_Information = 2;


        const string pconst_grdItemInformation_Edit = "Edit";
        const string pconst_grdItemInformation_Delete = "Delete";
        const string pconst_grdItemInformation_SerialNo = "SerialNo";
        const string pconst_grdItemInformation_DropShipSaleOrderDetailID = "DropShipSaleOrderDetailID";
        const string pconst_grdItemInformation_ReferenceID = "ReferenceID";
        const string pconst_grdItemInformation_DropShipSaleOrderID = "DropShipSaleOrderID";
        const string pconst_grdItemInformation_RefDocSoftwaresubcomponentID = "RefDocSoftwaresubcomponentID";
        const string pconst_grdItemInformation_RefDocDetailID = "RefDocDetailID";
        const string pconst_grdItemInformation_RefDocReferenceID = "RefDocReferenceID";
        const string pconst_grdItemInformation_ItemNatureID = "ItemNatureID#";
        const string pconst_grdItemInformation_ItemNature = "ItemNature";
        const string pconst_grdItemInformation_ItemID = "ItemID";
        const string pconst_grdItemInformation_ItemIDComp = "ItemID#";
        const string pconst_grdItemInformation_ItemCode = "ItemCode";
        const string pconst_grdItemInformation_Item = "Item";
        const string pconst_grdItemInformation_ItemComp = "Item#";
        const string pconst_grdItemInformation_Item1 = "Item1";
        const string pconst_grdItemInformation_Item1Comp = "Item1#";
        const string pconst_grdItemInformation_ClassManagementID = "ClassManagementID";
        const string pconst_grdItemInformation_UomID = "UomID#";
        const string pconst_grdItemInformation_UomCode = "UomCode@";
        const string pconst_grdItemInformation_Uom = "Uom$";
        const string pconst_grdItemInformation_DecimalAllowed = "DecimalAllowed";
        const string pconst_grdItemInformation_RefDocUnits = "RefDocUnits";
        const string pconst_grdItemInformation_Units = "Units#";
        const string pconst_grdItemInformation_Cost = "Cost";
        const string pconst_grdItemInformation_PriceListID = "PriceListID";
        const string pconst_grdItemInformation_PriceListCode = "PriceListCode@";
        const string pconst_grdItemInformation_PriceList = "PriceList$$";
        const string pconst_grdItemInformation_Rate = "Rate#";
        const string pconst_grdItemInformation_Amount = "Amount";
        const string pconst_grdItemInformation_TCDAmount = "TCDAmount";
        const string pconst_grdItemInformation_ItemTCDAmount = "ItemTCDAmount";
        const string pconst_grdItemInformation_ItemDiscountAmount = "ItemTCDDiscountAmount";
        const string pconst_grdItemInformation_SuspenseAmount = "SuspenseAmount";
        const string pconst_grdItemInformation_NetAmount = "NetAmount";
        const string pconst_grdItemInformation_NetRate = "NetRate";
        const string pconst_grdItemInformation_RequiredDate = "RequiredDate";
        const string pconst_grdItemInformation_CustomerBranchID = "CustomerBranchID";
        const string pconst_grdItemInformation_CustomerBranchCode = "CustomerBranchCode@";
        const string pconst_grdItemInformation_CustomerBranch = "CustomerBranch$$";
        const string pconst_grdItemInformation_GroupTCDID = "GroupTCDID";
        const string pconst_grdItemInformation_GroupTCDCode = "GroupTCDCode@";
        const string pconst_grdItemInformation_GroupTCD = "GroupTCD$$";
        const string pconst_grdItemInformation_Remark = "Remark";
        const string pconst_grdItemInformation_Remark1 = "Remark1";
        const string pconst_grdItemInformation_Createdby = "Createdby";
        const string pconst_grdItemInformation_CreationDate = "CreationDate";
        const string pconst_grdItemInformation_ModifyBy = "ModifyBy";
        const string pconst_grdItemInformation_ModificationDate = "ModificationDate";

        const string pconst_grdItemInformation_RequiredDate_TextBoxID = "txtRequiredDate";
        const string pconst_grdItemInformation_RequiredDate_CalenderID = "calRequiredDate";

        const int pconst_grdItemInformation_ColIndex_Edit = 0;
        const int pconst_grdItemInformation_ColIndex_Delete = 1;
        const int pconst_grdItemInformation_ColIndex_SerialNo = 2;
        const int pconst_grdItemInformation_ColIndex_DropShipSaleOrderDetailID = 32;
        const int pconst_grdItemInformation_ColIndex_ReferenceID = 4;
        const int pconst_grdItemInformation_ColIndex_DropShipSaleOrderID = 5;
        const int pconst_grdItemInformation_ColIndex_RefDocSoftwaresubcomponentID = 6;
        const int pconst_grdItemInformation_ColIndex_RefDocDetailID = 7;
        const int pconst_grdItemInformation_ColIndex_RefDocReferenceID = 8;
        const int pconst_grdItemInformation_ColIndex_ItemNatureID = 9;
        const int pconst_grdItemInformation_ColIndex_ItemNature = 10;
        const int pconst_grdItemInformation_ColIndex_ItemID = 11;
        const int pconst_grdItemInformation_ColIndex_ItemCode = 12;
        const int pconst_grdItemInformation_ColIndex_Item = 13;
        const int pconst_grdItemInformation_ColIndex_Item1 = 14;
        const int pconst_grdItemInformation_ColIndex_ClassManagementID = 15;
        const int pconst_grdItemInformation_ColIndex_UomID = 16;
        const int pconst_grdItemInformation_ColIndex_UomCode = 17;
        const int pconst_grdItemInformation_ColIndex_Uom = 18;
        const int pconst_grdItemInformation_ColIndex_DecimalAllowed = 19;
        const int pconst_grdItemInformation_ColIndex_RefDocUnits = 20;
        const int pconst_grdItemInformation_ColIndex_Units = 21;
        const int pconst_grdItemInformation_ColIndex_Cost = 22;
        const int pconst_grdItemInformation_ColIndex_PriceListID = 23;
        const int pconst_grdItemInformation_ColIndex_PriceListCode = 24;
        const int pconst_grdItemInformation_ColIndex_PriceList = 25;
        const int pconst_grdItemInformation_ColIndex_Rate = 26;
        const int pconst_grdItemInformation_ColIndex_BasicAmount = 27;
        const int pconst_grdItemInformation_ColIndex_TCDAmount = 28;
        const int pconst_grdItemInformation_ColIndex_ItemTCDAmount = 29;
        const int pconst_grdItemInformation_ColIndex_ItemTCDDiscountAmount = 30;
        const int pconst_grdItemInformation_ColIndex_SuspenseAmount = 31;
        const int pconst_grdItemInformation_ColIndex_NetAmount = 32;
        const int pconst_grdItemInformation_ColIndex_NetRate = 33;
        const int pconst_grdItemInformation_ColIndex_RequiredDate = 34;
        const int pconst_grdItemInformation_ColIndex_CustomerBranchID = 35;
        const int pconst_grdItemInformation_ColIndex_CustomerBranchCode = 36;
        const int pconst_grdItemInformation_ColIndex_CustomerBranch = 37;
        const int pconst_grdItemInformation_ColIndex_GroupTCDID = 38;
        const int pconst_grdItemInformation_ColIndex_GroupTCDCode = 39;
        const int pconst_grdItemInformation_ColIndex_GroupTCD = 40;
        const int pconst_grdItemInformation_ColIndex_Remark = 41;
        const int pconst_grdItemInformation_ColIndex_Remark1 = 42;
        const int pconst_grdItemInformation_ColIndex_Createdby = 43;
        const int pconst_grdItemInformation_ColIndex_CreationDate = 44;
        const int pconst_grdItemInformation_ColIndex_ModifyBy = 45;
        const int pconst_grdItemInformation_ColIndex_ModificationDate = 46;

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
        const int pconst_grdInvoiceTCD_ColIndex_IsDocumentLevel = 22;
        const int pconst_grdInvoiceTCD_ColIndex_IsItemWise = 23;
        const int pconst_grdInvoiceTCD_ColIndex_RoundTypeID = 24;

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["SD_TDropshipSaleOrder_DataSet"] == null ? null : (Session["SD_TDropshipSaleOrder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["SD_TDropshipSaleOrder_DataSet"] == null ? null : (Session["SD_TDropshipSaleOrder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton_Top);
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
            }
        }

        #endregion

        #region

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button enum_Operation_Button, object sender)
        {
            DataSet SQL_MyDataSet_Detail_Information;
            SQL_MyDataSet_Detail_Information = (DataSet)Session["SD_TDropshipSaleOrderDetail_Dataset"];

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            objWS_Common = new WS_DentaSoft.WS_Common();
            try
            {


                DateTime varEffectiveFrom;
                DateTime varEffectiveTo;

                varEffectiveFrom = Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text));
                varEffectiveTo = Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text));// == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)

                if (BL_Common.Form_Common_Method.TransactionDate_Validation(Session, ajxmngr, lblOrderDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpOrderDate.SelectedDate.ToString())), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToInt32(cmbNumberingSystem.SelectedValue), varEffectiveFrom, varEffectiveTo) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpOrderDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Form_Common_Method.EntryDate_Validation_New(Session, ajxmngr, lblEntryDate, lblOrderDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpEntryDate.SelectedDate.ToString())), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpOrderDate.SelectedDate.ToString()))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpOrderDate.SelectedDate.ToString())).Date < Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpPricingDate.SelectedDate.ToString())).Date)
                {
                    ajxmngr.Alert((ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyTwo]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpPricingDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize ? true : false), false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value) != 0)
                {
                    if (Convert.ToBoolean(ViewState["ProperReference_GetDetail"]) == false)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GetDetail_NotUsed_Invalid_Reference]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }

                byte varSituationID = (byte)BL_Common.Common.Enum_SituationID.None;
                if (Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time)
                {
                    varSituationID = (byte)BL_Common.Common.Enum_SituationID.One;
                }

                DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder)] as DataSet);
                if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder), Convert.ToInt32(ViewState["DropShipSaleOrderID"]), Convert.ToInt32(ViewState["ReferenceID"]), varSituationID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnLanguage);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder)] = SQL_MyDataSet_MultiLanguage_Information;

                if ((grdItemInformation.EditItems.Count != 0) || (grdItemInformation.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());

                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["SD_TDropshipSaleOrderDetail_Dataset"] as DataSet).Tables[0], pconst_grdItemInformation_ItemNatureID, pconst_grdItemInformation_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());

                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdItemInformation, (Session["SD_TDropshipSaleOrderDetail_Dataset"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdItemInformation_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdItemInformation_ColIndex_ItemNatureID, pconst_grdItemInformation_ColIndex_ItemID, pconst_grdItemInformation_ColIndex_Item, pconst_grdItemInformation_ColIndex_RequiredDate) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }



                if ((enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Save && cmbStatus.SelectedValue == Convert.ToString((byte)BL_Common.Common.Enum_Common_Status.Authorize)) || enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize)
                {


                    // << Check for item is deactivated or not ...............
                    objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
                    int varReturnValue = 0;

                    // varReturnValue = objWS_SalesDistribution.SD_TDropshipSaleOrder_SavingValidations(Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value), 0, 0, Convert.ToInt32(hdfPaytermID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPaytermID.Value));
                    //case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen:
                    //    {
                    //        ajxmngr.Alert((ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString());
                    //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //    }
                    //case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen:
                    //    {
                    //        ajxmngr.Alert((ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString());
                    //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleOrganizationCode);
                    //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //    }
                    //case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo:
                    //    {
                    //        ajxmngr.Alert((ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo]["Description"].ToString());
                    //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayTermCode);
                    //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //    }
                    varReturnValue = objWS_SalesDistribution.SD_TDropshipSaleOrder_SavingValidations(Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(cmbBillingAddress.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbBillingAddress.SelectedValue), Convert.ToInt32(cmbDeliveryAdd.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDeliveryAdd.SelectedValue), Convert.ToInt32(hdfPaytermID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPaytermID.Value), Convert.ToInt32(hdfPriceListID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPriceListID.Value), Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpOrderDate.SelectedDate.ToString())), Convert.ToByte(cmbCurrency.SelectedValue), Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text)), Convert.ToInt32(ViewState["DropShipSaleOrderID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue), Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value), Convert.ToInt32(hdfRefDocReferanceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferanceID.Value), Convert.ToDateTime(txtRefDocDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtRefDocDate.Text))));

                    switch (varReturnValue)
                    {


                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Sales_Organization:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Sales_Organization]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleOrganizationCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_PayTerm:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_PayTerm]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayTerm);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Short_Close_Reason:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Short_Close_Reason]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShortCloseReasonCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }

                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Group_TCD:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Group_TCD]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCDCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Price_List:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Price_List]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPriceList);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ExchangeRate_OutSideToleranceLimit:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ExchangeRate_OutSideToleranceLimit]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ExchangeRate_OutSideTolerancePercent:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ExchangeRate_OutSideTolerancePercent]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyThree:
                            {
                                ajxmngr.Alert((ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyThree]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyFour:
                            {
                                ajxmngr.Alert((ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyFour]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpOrderDate);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyFive:
                            {
                                ajxmngr.Alert((Session["SD_TSaleQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyFive]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDeliveryAdd);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortySix:
                            {
                                ajxmngr.Alert((Session["SD_TSaleQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortySix]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbBillingAddress);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }


                    }

                    // << Check for item is deactivated or not ...............

                    objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
                    if (Convert.ToInt32(hdfSalePersonEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalePersonEmployeeID.Value) != 0)
                    {
                        varReturnValue = objWS_Common.Saving_Validation_For_Employee(Convert.ToInt32(hdfSalePersonEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalePersonEmployeeID.Value), Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpOrderDate.SelectedDate.ToString())), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));

                        switch (varReturnValue)
                        {
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_Seperated:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_Seperated]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalepersonCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotAssigned:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotAssigned]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalepersonCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotSalesman:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotSalesman]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalepersonCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Salesman_NotMapped_ToCustomer:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Salesman_NotMapped_ToCustomer]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalepersonCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                        }
                    }
                    if (Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value) != Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType))
                    {
                        objWS_Common = new WS_DentaSoft.WS_Common();
                        varReturnValue = objWS_Common.Saving_Validation_For_Customer
                          (BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder,
                          Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                          objLogin_Information.LoginCompanyID,
                          Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value));

                        switch (varReturnValue)
                        {
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Customer:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Customer]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Customer_InvalidUser_Rights:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Customer_InvalidUser_Rights]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Customer_Unavailable_OrgUnit:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Customer_Unavailable_OrgUnit]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                                //break;
                        }
                    }
                    int varOutputRowCounter = 0;
                    decimal varMinimumRate = 0;
                    decimal varMaximumRate = 0;
                    varReturnValue = objWS_Common.Saving_Validation(BL_Common.Common.Enum_GridType.EditDelete, BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder, (Session["SD_TDropshipSaleOrderDetail_Dataset"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorderdetail], true, Convert.ToDateTime(dtpOrderDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpOrderDate.SelectedDate.ToString()))), Convert.ToByte(cmbCurrency.SelectedValue), Convert.ToInt32(ViewState["ReferenceID"]), 0, Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value), Convert.ToInt32(hdfSaleOrganizationID.Value), Convert.ToInt32(hdfDistributionChannelID.Value), 0, 0, 0, 0, 0, false, out varOutputRowCounter, out varMaximumRate, out varMinimumRate);
                    switch (varReturnValue)
                    {
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Item:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Item]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_ItemCode, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_UserRights_For_Item:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_UserRights_For_Item]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_ItemCode, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_OrgUnit:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_OrgUnit]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_ItemCode, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Unit_Of_Measure:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Unit_Of_Measure]["Description"].ToString());
                                if (objLogin_Information.MultiLanguageSupported == true)
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_UomCode, true);
                                }
                                else
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_Uom, true);
                                }
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }

                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UOM_NotConvertible:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UOM_NotConvertible]["Description"].ToString());
                                if (objLogin_Information.MultiLanguageSupported == true)
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_UomCode, true);
                                }
                                else
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_Uom, true);
                                }
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Price_List:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Price_List]["Description"].ToString());
                                if (objLogin_Information.MultiLanguageSupported == true)
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_PriceListCode, true);
                                }
                                else
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_PriceList, true);
                                }
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_Currency_Mismatch:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_Currency_Mismatch]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_TransactionDate_Mismatch:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_TransactionDate_Mismatch]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_Item_UOM_Mismatch:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_Item_UOM_Mismatch]["Description"].ToString());
                                if (objLogin_Information.MultiLanguageSupported == true)
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_PriceListCode, true);
                                }
                                else
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_PriceList, true);
                                }
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_Units_Mismatch:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_Units_Mismatch]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_Units, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_FixRate:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_FixRate]["Description"].ToString() + " " + varMaximumRate);
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_Rate, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_Rate_Slab_Mismatch:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_Rate_Slab_Mismatch]["Description"].ToString() + " " + "(" + varMinimumRate + "," + varMaximumRate + ")");
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_Rate, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_Fixed:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_Fixed]["Description"].ToString());
                                if (objLogin_Information.MultiLanguageSupported == true)
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_PriceListCode, true);
                                }
                                else
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_PriceList, true);
                                }
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                    }

                    //if (grdItemInformation.Items.Count > 0)
                    //{
                    //    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                    //    {
                    //        if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_Delete]) == false)
                    //        {
                    //            int varValue = 0;
                    //            varValue = (objWS_SalesDistribution.SD_TDropshipSaleOrder_SavingValidations_Grid(Session, Convert.ToDateTime(dtpOrderDate.Text), objLogin_Information.LoginReferenceID, Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_ItemNatureID.Remove(pconst_grdItemInformation_ItemNatureID.Length - 1)]), objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginWarehouseID, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_ItemID]), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_UomID.Remove(pconst_grdItemInformation_UomID.Length - 1)]), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_PriceListID] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_PriceListID]), 0, Convert.ToDouble(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_Rate.Remove(pconst_grdItemInformation_Rate.Length - 1)]), Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_RequiredDate].ToString() == "" ? objLogin_Information.NullDate : Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_RequiredDate]))));
                    //            switch (varValue)
                    //            {
                    //                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Item:
                    //                    {
                    //                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Item]["Description"].ToString());
                    //                        BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_ItemCode, true);
                    //                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //                    }
                    //                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_UserRights_For_Item:
                    //                    {
                    //                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_UserRights_For_Item]["Description"].ToString());
                    //                        BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_ItemCode, true);
                    //                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //                    }
                    //                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemLocked:
                    //                    {
                    //                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemLocked]["Description"].ToString());
                    //                        BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_ItemCode, true);
                    //                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //                    }
                    //                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_OrgUnit:
                    //                    {
                    //                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_OrgUnit]["Description"].ToString());
                    //                        BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_ItemCode, true);
                    //                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //                    }

                    //                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Unit_Of_Measure:
                    //                    {
                    //                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Unit_Of_Measure]["Description"].ToString());
                    //                        if (objLogin_Information.MultiLanguageSupported == true)
                    //                        {
                    //                            BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_UomCode, true);
                    //                        }
                    //                        else
                    //                        {
                    //                            BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_UomCode, true);

                    //                        }
                    //                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //                    }
                    //                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UOM_NotConvertible:
                    //                    {
                    //                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UOM_NotConvertible]["Description"].ToString());
                    //                        if (objLogin_Information.MultiLanguageSupported == true)
                    //                        {
                    //                            BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_UomCode, true);
                    //                        }
                    //                        else
                    //                        {
                    //                            BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_UomCode, true);

                    //                        }
                    //                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //                    }

                    //                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFive:
                    //                    {
                    //                        ajxmngr.Alert((ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString());
                    //                        BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_RequiredDate, true);
                    //                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //                    }

                    //            }
                    //        }
                    //    }


                    //}
                }
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;

            }


            catch 
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }

        }

        #endregion

        #region RequiredField_Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful RequiredFieldSavingValidation()
        {
            //if (hdfOrganizationUnitID.Value == "")
            //{
            //    rdtabDropshipSaleOrder.SelectedIndex = 0;
            //    rdmulpageDropshipSaleOrder.SelectedIndex = 0;
            //    ajxmngr.Alert((ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //}
            //if (cmbNumberingSystem.SelectedValue == "" || cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            //{
            //    rdtabDropshipSaleOrder.SelectedIndex = 0;
            //    rdmulpageDropshipSaleOrder.SelectedIndex = 0;
            //    ajxmngr.Alert((ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
            //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //}
            //if (hdfSalesOrganizationID.Value == "")
            //{
            //    rdtabDropshipSaleOrder.SelectedIndex = 0;
            //    rdmulpageDropshipSaleOrder.SelectedIndex = 0;
            //    ajxmngr.Alert((ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesOrganizationCode);
            //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //}
            //if (hdfDistributionChannelID.Value == "")
            //{
            //    rdtabDropshipSaleOrder.SelectedIndex = 0;
            //    rdmulpageDropshipSaleOrder.SelectedIndex = 0;
            //    ajxmngr.Alert((ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDistributionChannelCode);
            //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //}

            //if (cmbStatus.SelectedValue == "" || cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            //{
            //    rdtabDropshipSaleOrder.SelectedIndex = 0;
            //    rdmulpageDropshipSaleOrder.SelectedIndex = 0;
            //    ajxmngr.Alert((ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
            //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //}
            //if (cmbNumberingSystem.SelectedValue == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual).ToString())
            //{
            //    if (txtSaleOrderNumber.Text == "")
            //    {
            //        rdtabDropshipSaleOrder.SelectedIndex = 0;
            //        rdmulpageDropshipSaleOrder.SelectedIndex = 0;
            //        ajxmngr.Alert((ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleOrderNumber);
            //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //    }
            //}

            //if (dtpSaleOrderDate.Text == "")
            //{
            //    rdtabDropshipSaleOrder.SelectedIndex = 0;
            //    rdmulpageDropshipSaleOrder.SelectedIndex = 0;
            //    ajxmngr.Alert((ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleOrderDate);
            //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //}
            //if (dtpEntryDate.Text == "")
            //{
            //    rdtabDropshipSaleOrder.SelectedIndex = 0;
            //    rdmulpageDropshipSaleOrder.SelectedIndex = 0;
            //    ajxmngr.Alert((ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEntryDate);
            //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //}
            //if (hdfPayTermID.Value == "")
            //{
            //    rdtabDropshipSaleOrder.SelectedIndex = 0;
            //    rdmulpageDropshipSaleOrder.SelectedIndex = 0;
            //    ajxmngr.Alert((ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayTermCode);
            //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //}
            //if (cmbCurrency.SelectedValue == "" || cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            //{
            //    rdtabDropshipSaleOrder.SelectedIndex = 0;
            //    rdmulpageDropshipSaleOrder.SelectedIndex = 0;
            //    ajxmngr.Alert((ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString());
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
            //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //}
            //if (txtExchangeRate.Text == "")
            //{
            //    rdtabDropshipSaleOrder.SelectedIndex = 0;
            //    rdmulpageDropshipSaleOrder.SelectedIndex = 0;
            //    ajxmngr.Alert((ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString());
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
            //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //}

            //if (cmbCustomerType.SelectedValue == "" || cmbCustomerType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            //{
            //    rdtabDropshipSaleOrder.SelectedIndex = 1;
            //    rdmulpageDropshipSaleOrder.SelectedIndex = 1;
            //    ajxmngr.Alert((ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerType);
            //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //}

            //if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
            //{
            //    if (txtCustomerName.Text == "")
            //    {
            //        rdtabDropshipSaleOrder.SelectedIndex = 1;
            //        rdmulpageDropshipSaleOrder.SelectedIndex = 1;
            //        ajxmngr.Alert((ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
            //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //    }
            //}
            //else
            //{
            //    if (hdfCustomerID.Value == "")
            //    {
            //        rdtabDropshipSaleOrder.SelectedIndex = 1;
            //        rdmulpageDropshipSaleOrder.SelectedIndex = 1;
            //        ajxmngr.Alert((ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //    }
            //}
            //if (dtpPricingDate.Text == "")
            //{
            //    rdtabDropshipSaleOrder.SelectedIndex = 1;
            //    rdmulpageDropshipSaleOrder.SelectedIndex = 1;
            //    ajxmngr.Alert((ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPricingDate);
            //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //}
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }
        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvOrganizationUnitCode.ErrorMessage = (ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvNumberingSystem.ErrorMessage = (ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvSaleOrganization.ErrorMessage = (ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvDistributionChannel.ErrorMessage = (ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvOrderNo.ErrorMessage = (ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                rqfvOrderDate.ErrorMessage = (ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                rqfvEntryDate.ErrorMessage = (ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString();
                rqfvStatus.ErrorMessage = (ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString();
                rqfvCustomertype.ErrorMessage = (ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString();
                rqfvCustomerCode.ErrorMessage = (ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString();
                rqfvCustomerName.ErrorMessage = (ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString();
                //rqfvCustomerBranch.ErrorMessage = (ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString();
                //rqfvRefDocumentNo.ErrorMessage = (ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyNine]["Description"].ToString();
                rqfvPricingDate.ErrorMessage = (ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString();
                rqfvCurrency.ErrorMessage = (ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString();
                rqfvExchangeRate.ErrorMessage = (ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString();
                rqfvPayterm.ErrorMessage = (ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString();
                rqfvShortCloseReason.ErrorMessage = (ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySix]["Description"].ToString();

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
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton_Top, true);
                Set_Navigate_Button();

                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton, (ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton_Top, (ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                ViewState["DropShipSaleOrderID"] = (Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["DropShipSaleOrderID"].ToString();
                ViewState["ReferenceID"] = (Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();

                hdfOrganizationUnitID.Value = (Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                txtOrganizationUnitCode.Text = (Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"].ToString();
                txtOrganizationUnit.Text = (Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["OrganizationUnit"].ToString();
                hdfOUCalendarStartingDate.Value = (Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["OUCalendarStartingDate"].ToString();
                hdfSaleOrganizationID.Value = (Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["SalesOrganizationID"].ToString();
                txtSaleOrganizationCode.Text = (Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["SalesOrganizationCode"].ToString();
                txtSaleOrganization.Text = (Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["SalesOrganization"].ToString();
                hdfDistributionChannelID.Value = (Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["DistributionChannelID"].ToString();
                txtDistributionChannelCode.Text = (Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["DistributionChannelCode"].ToString();
                txtDistributionChannel.Text = (Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["DistributionChannel"].ToString();
                hdfSalePersonEmployeeID.Value = (Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["SalesPersonEmployeeID"].ToString();
                txtSalepersonCode.Text = (Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["SalesPersonEmployeeCode"].ToString();
                txtSaleperson.Text = (Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["SalesPersonEmployee"].ToString();
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnitCode.Enabled = false;
                txtSaleOrganizationCode.ReadOnly = true;
                txtSaleOrganization.Enabled = false;
                txtDistributionChannelCode.ReadOnly = true;
                imgbtnDistributionChannel.Enabled = false;
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                cmbNumberingSystem.SelectedValue = (Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["NumberingsystemID"].ToString();
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Set_Numbering_System_ViewState();
                }
                txtNumberingSystem.Text = (Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["Numberingsystem"].ToString();
                cmbNumberingSystem.Enabled = false;
                txtOrderNo.Text = (Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["Transactionnumber"].ToString();

                dtpOrderDate.SelectedDate = Convert.ToDateTime((Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["Transactiondate"]);
                //Set_Calendar_Property(txtOrderDate, Convert.ToDateTime((Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["Transactiondate"]));

                txtReferenceEntryNumber.Text = (Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["ReferenceEntryNo"].ToString();

                dtpEntryDate.SelectedDate = Convert.ToDateTime((Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["EntryDate"]);
                //Set_Calendar_Property(txtEntryDate, Convert.ToDateTime((Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["EntryDate"]));

                hdfRefDocID.Value = (Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["RefDocID"].ToString();

                cmbRefDocType.SelectedValue = (Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["RefDocSoftwareSubComponentID"].ToString();
                hdfRefDocReferanceID.Value = (Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["RefDocReferenceID"].ToString();
                txtRefDocNo.Text = (Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["RefDocNo"].ToString();
                if ((Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["RefDocDate"].ToString() == "")
                {
                    txtRefDocDate.Text = "";
                }
                else
                {
                    dtpCustRefDocDate.SelectedDate = Convert.ToDateTime((Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["RefDocDate"]);
                    //Set_Calendar_Property(txtRefDocDate, Convert.ToDateTime((Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["RefDocDate"]));
                }
                //txtCustRefDocNo.Text = (Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["CustomerDocumentNumber"].ToString();

                ViewState["RefDocNumber"] = txtRefDocNo.Text;
                ViewState["RefDocType"] = cmbRefDocType.SelectedValue;
                ViewState["RecordToBeDeleted"] = false;
                cmbCustRefDocType.SelectedValue = (Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["CustomerRefDocTypeID"].ToString();
                txtCustRefDocDetail.Text = (Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["CustRefDocDetail"].ToString();
                txtCustRefDocNo.Text = (Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["CustomerRefDocNo"].ToString();

                if ((Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["CustomerRefDocDate"].ToString() == "")
                {
                    dtpCustRefDocDate.SelectedDate = null;
                }
                else
                {
                    dtpCustRefDocDate.SelectedDate = Convert.ToDateTime((Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["CustomerRefDocDate"]);
                    //Set_Calendar_Property(txtCustRefDocDate, Convert.ToDateTime((Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["CustomerRefDocDate"]));

                }
                cmbStatus.SelectedValue = (Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["StatusID"].ToString();

                cmbCustomerType.SelectedValue = (Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["OnetimeRegularID"].ToString();

                ViewState["StatusID"] = Convert.ToByte(cmbStatus.SelectedValue);

                //cmbCustomerType.Enabled = false;
                SetCustomerTypeControls();

                hdfCustomerID.Value = (Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["CustomerID"].ToString();
                txtCustomerCode.Text = (Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["CustomerCode"].ToString();
                txtCustomer.Text = (Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["Customer"].ToString();
                txtCustomerName.Text = (Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["CustomerName"].ToString();

                hdfCustomerBranchID.Value = (Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["CustomerBranchID"].ToString();
                txtCustomerBranchCode.Text = (Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["CustomerBranchCode"].ToString();
                txtCustomerBranch.Text = (Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["CustomerBranch"].ToString();

                hdfOrderTypeID.Value = (Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["OrderTypeUserDefineTypeID"].ToString();
                txtOrderTypeCode.Text = (Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["OrderTypeUserDefineTypeCode"].ToString();
                txtOrderType.Text = (Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["OrderTypeUserDefineType"].ToString();

                hdfPaytermID.Value = (Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["PayTermID"].ToString();
                txtPayTermCode.Text = (Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["PayTermCode"].ToString();
                txtPayTerm.Text = (Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["PayTerm"].ToString();

                hdfGroupTCDID.Value = (Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["GroupTCDID"].ToString();
                txtGroupTCDCode.Text = (Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["GroupTCDCode"].ToString();
                txtGroupTCD.Text = (Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["GroupTCD"].ToString();

                hdfPriceListID.Value = (Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["PriceListID"].ToString();
                txtPriceList.Text = (Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["PriceListCode"].ToString();
                txtPriceListDescription.Text = (Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["PriceList"].ToString();

                if (Convert.ToInt32(hdfPriceListID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPriceListID.Value) != 0)
                {
                    txtPriceList.ReadOnly = true;
                    imgbtnPriceList.Enabled = false;
                }
                else
                {
                    txtPriceList.ReadOnly = true;
                    imgbtnPriceList.Enabled = false;
                }

                //change
                if (Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value) != 0)
                {
                    Set_Grid_Value_From_DataSet_Invoice_TCD(true, false);
                }
                else
                {
                    Set_Grid_Value_From_DataSet_Invoice_TCD(false, true);
                }
                ActivateRelatedButtons();
                txtGrossAmount.Text = (Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["Amount"].ToString();
                txtTCDAmount.Text = (Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["TCDAmount"].ToString();
                txtDiscountAmount.Text = (Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["TCDDiscountAmount"].ToString();
                txtTotalItemTCDAmount.Text = (Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["ItemTCDAmount"].ToString();
                txtTotalItemDiscountAmount.Text = (Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["ItemTCDDiscountAmount"].ToString();
                txtAdjustmentAmount.Text = (Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["AdjustmentAmount"].ToString();
                txtSuspenseAmount.Text = (Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["SuspenseAmount"].ToString();
                txtNetAmount.Text = (Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["NetAmount"].ToString();

                dtpPricingDate.SelectedDate = Convert.ToDateTime((Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["PricingDate"]);
                cmbCurrency.SelectedValue = (Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["CurrencyID"].ToString();
                txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["ExchangeRate"].ToString());
                txtContactPerson.Text = (Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["ContactPerson"].ToString();
                txtRemarks.Text = (Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["Remark"].ToString();
                hdfShortCloseReasonID.Value = (Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["ShortCloseReasonUserDefineTypeID"].ToString();
                txtShortCloseReasonCode.Text = (Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["ShortCloseReasonUserDefineTypeCode"].ToString();
                txtShortCloseReason.Text = (Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["ShortCloseReasonUserDefineType"].ToString();
                txtShortCloseReasonCode.ReadOnly = true;
                imgbtnShortCloseReason.Enabled = false;
                if (cmbCurrency.SelectedValue == objLogin_Information.LocalCurrencyID.ToString())
                {
                    txtExchangeRate.ReadOnly = true;
                }
                else
                {
                    txtExchangeRate.ReadOnly = false;
                }

                Set_Control_Status_Wise();

                if (Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value) != 0)
                {
                    cmbCurrency.Enabled = false;
                    txtExchangeRate.ReadOnly = true;
                    cmbCustomerType.Enabled = false;
                    txtCustomerCode.ReadOnly = true;
                    txtCustomer.ReadOnly = true;
                    txtCustomerBranchCode.ReadOnly = true;
                    txtCustomerBranch.ReadOnly = true;
                    txtGroupTCDCode.ReadOnly = true;
                    txtGroupTCD.ReadOnly = true;
                    txtPayTermCode.ReadOnly = true;
                    txtPayTerm.ReadOnly = true;
                    cmbBillingAddress.Enabled = false;
                    cmbDeliveryAdd.Enabled = false;
                    chkSameAsBillingAdd.Enabled = false;
                }
                else
                {
                    cmbCurrency.Enabled = true;
                    txtExchangeRate.ReadOnly = false;
                    cmbCustomerType.Enabled = true;
                    txtCustomerCode.ReadOnly = false;
                    txtCustomer.ReadOnly = false;
                    txtCustomerBranchCode.ReadOnly = false;
                    txtCustomerBranch.ReadOnly = false;
                    txtGroupTCDCode.ReadOnly = false;
                    txtGroupTCD.ReadOnly = false;
                    txtPayTermCode.ReadOnly = false;
                    txtPayTerm.ReadOnly = false;
                    if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
                    {
                        cmbBillingAddress.Enabled = true;
                        cmbDeliveryAdd.Enabled = true;
                        chkSameAsBillingAdd.Enabled = true;
                    }
                    else
                    {
                        cmbBillingAddress.Enabled = false;
                        cmbDeliveryAdd.Enabled = false;
                        chkSameAsBillingAdd.Enabled = false;

                    }
                }

                BL_Common.Form_Common_Method.TranslateNumerals_Panel(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, pnlTCDAmount);

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrderNo);
                //Status_Changed();

                lblCreatedBy.Text = (Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                lblModifyBy.Text = (Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());
                lblAuthorizedBy.Text = (Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["AuthorizedBy"].ToString();
                lblAuthorizationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["AuthorizationDate"].ToString());
                lblShortCloseBy.Text = (Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["ShortCloseBy"].ToString();
                lblShortCloseDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["ShortCloseDate"].ToString());

                if (Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value) != 0)
                {
                    ViewState["ProperReference_GetDetail"] = true;
                }
                else
                {
                    ViewState["ProperReference_GetDetail"] = false;
                }
                //Grid New Code
                ViewState["Set_Edit_Delete_Column"] = true;
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["DropShipSaleOrderID"]), Convert.ToInt32(ViewState["ReferenceID"]), false, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder)] = null;

                Grid_Data_Replace_RefDoc_Wise();
                Set_Customer_And_Branch_Readonly();
                txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows.Count.ToString());
                txtRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (Session["SD_tdropshipsaleorder_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows.Count.ToString());
                Session[BL_Common.Common.Const_AddressContactInformation_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder)] = null;

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Control_Status_Wise
        protected void Set_Control_Status_Wise()
        {
            if (Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize) || Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.ShortClose) || Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Closed) || Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled))
            {
                cmbRefDocType.Enabled = false;
                txtRefDocNo.ReadOnly = true;
                imgbtnRefDocNo.Enabled = false;
                btnGetDetail.Enabled = false;
                cmbCustomerType.Enabled = false;
                txtCustomerCode.ReadOnly = true;
                imgbtnCustomer.Enabled = false;
            }
            else
            {
                cmbCustomerType.Enabled = true;
                cmbRefDocType.Enabled = true;
                txtRefDocNo.ReadOnly = false;
                imgbtnRefDocNo.Enabled = true;
                btnGetDetail.Enabled = true;
                txtCustomerCode.ReadOnly = false;
                imgbtnCustomer.Enabled = true;
            }
        }

        #endregion

        #region Update_Into_DataSet

        protected bool Update_Into_DataSet()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (Session["SD_tdropshipsaleorder_DataSet"] as DataSet);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"] = Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"] = txtOrganizationUnitCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["OrganizationUnit"] = txtOrganizationUnit.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["SalesOrganizationID"] = hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["SalesOrganizationCode"] = txtSaleOrganizationCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["SalesOrganization"] = txtSaleOrganization.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["DistributionChannelID"] = hdfDistributionChannelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannelID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["DistributionChannelCode"] = txtDistributionChannelCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["DistributionChannel"] = txtDistributionChannel.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["SalesPersonEmployeeID"] = hdfSalePersonEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalePersonEmployeeID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["SalesPersonEmployeeCode"] = txtSalepersonCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["SalesPersonEmployee"] = txtSaleperson.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["NumberingsystemID"] = Convert.ToInt32(cmbNumberingSystem.SelectedValue);
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["Transactionnumber"] = txtOrderNo.Text.Trim();
                }

                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["Transactiondate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpOrderDate.SelectedDate.ToString()));
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["ReferenceEntryNo"] = txtReferenceEntryNumber.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["EntryDate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpEntryDate.SelectedDate.ToString()));
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["RefDocID"] = Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["RefDocNo"] = txtRefDocNo.Text.Trim();
                //Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["CustomerDocumentNumber"] = txtCustRefDocNo.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["CustomerRefDocTypeID"] = Convert.ToByte(cmbCustRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustRefDocType.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["CustRefDocDetail"] = txtCustRefDocDetail.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["CustomerRefDocNo"] = txtCustRefDocNo.Text.Trim();

                if (dtpCustRefDocDate.SelectedDate != null)
                {
                    //Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["CustomerRefDocDate"] = objLogin_Information.NullDate;
                    Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["CustomerRefDocDate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpCustRefDocDate.SelectedDate.ToString()));
                }
                //else
                //{
                //    Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["CustomerRefDocDate"] = dtpCustRefDocDate.Text;
                //}

                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["CustomerID"] = Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["CustomerCode"] = txtCustomerCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["Customer"] = txtCustomer.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["PayTermID"] = Convert.ToInt32(hdfPaytermID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPaytermID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["PayTermCode"] = txtPayTermCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["PayTerm"] = txtPayTerm.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["CurrencyID"] = Convert.ToByte(cmbCurrency.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["ExchangeRate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text.Trim());
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["ContactPerson"] = txtContactPerson.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["GroupTCDID"] = Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["GroupTCDCode"] = txtGroupTCDCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["GroupTCD"] = txtGroupTCD.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["Amount"] = txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtGrossAmount.Text.Trim());
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["TCDAmount"] = txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtTCDAmount.Text.Trim());
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["ItemTCDAmount"] = txtTotalItemTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtTotalItemTCDAmount.Text.Trim());
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["AdjustmentAmount"] = txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtAdjustmentAmount.Text.Trim());
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["NetAmount"] = txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtNetAmount.Text.Trim());
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["TCDDiscountAmount"] = txtDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtDiscountAmount.Text.Trim());
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["ItemTCDDiscountAmount"] = txtTotalItemDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtTotalItemDiscountAmount.Text);
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["SuspenseAmount"] = txtSuspenseAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtSuspenseAmount.Text.Trim());

                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemarks.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["CustomerBranchID"] = hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["CustomerBranchCode"] = txtCustomerBranchCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["CustomerBranch"] = txtCustomerBranch.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["OrderTypeUserDefineTypeID"] = hdfOrderTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrderTypeID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["OrderTypeUserDefineTypeCode"] = txtOrderTypeCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["OrderTypeUserDefineType"] = txtOrderType.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["RefDocSoftwareSubComponentID"] = cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["OnetimeRegularID"] = cmbCustomerType.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["CustomerName"] = txtCustomerName.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["PricingDate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpPricingDate.SelectedDate.ToString()));
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["ShortCloseReasonUserDefineTypeID"] = hdfShortCloseReasonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShortCloseReasonID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["ShortCloseReasonUserDefineTypeCode"] = txtShortCloseReasonCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["ShortCloseReasonUserDefineType"] = txtShortCloseReason.Text.Trim();

                BL_Common.Form_Common_Method.TranslateNumerals_Panel(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, pnlTCDAmount);

                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                Session["SD_tdropshipsaleorder_DataSet"] = Sql_MyDataSet;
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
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


                ViewState["DropShipSaleOrderID"] = 0;
                ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;
                ViewState["RecordToBeDeleted"] = false;
                hdfSaleOrganizationID.Value = "";
                txtSaleOrganizationCode.Text = "";
                txtSaleOrganization.Text = "";
                hdfDistributionChannelID.Value = "";
                txtDistributionChannelCode.Text = "";
                txtDistributionChannel.Text = "";
                //hdfDeactivate.Value = "";
                txtSaleOrganizationCode.ReadOnly = false;
                imgbtnSaleOrganization.Enabled = true;
                txtDistributionChannelCode.ReadOnly = false;
                hdfSalePersonEmployeeID.Value = "";
                txtSalepersonCode.Text = "";
                txtSaleperson.Text = "";
                imgbtnDistributionChannel.Enabled = true;
                cmbNumberingSystem.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbNumberingSystem.Items.Clear();
                txtNumberingSystem.Text = "";
                txtOrderNo.Text = "";
                dtpOrderDate.SelectedDate = null;
                txtReferenceEntryNumber.Text = "";
                dtpEntryDate.SelectedDate = null;
                cmbRefDocType.Enabled = true;
                btnGetDetail.Enabled = true;
                cmbRefDocType.SelectedValue = "";
                hdfRefDocID.Value = "";
                hdfRefDocReferanceID.Value = "";
                //rqfvRefDocumentNo.Enabled = false;
                txtRefDocNo.Text = "";
                txtRefDocDate.Text = "";
                lblRefDocNo.Font.Bold = false;
                txtRefDocNo.ReadOnly = true;
                cmbCustRefDocType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtCustRefDocDetail.Text = "";
                txtCustRefDocNo.Text = "";
                dtpCustRefDocDate.SelectedDate = null;
                cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbCustomerType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                ViewState["StatusID"] = 0;
                cmbNumberingSystem.Enabled = true;
                cmbCustomerType.Enabled = true;
                hdfCustomerID.Value = "";
                txtCustomerCode.Text = "";
                txtCustomer.Text = "";
                txtCustomerName.Text = "";
                hdfCustomerBranchID.Value = "";
                txtCustomerBranchCode.Text = "";
                txtCustomerBranch.Text = "";
                hdfOrderTypeID.Value = "";
                txtOrderTypeCode.Text = "";
                txtOrderType.Text = "";
                hdfPaytermID.Value = "";
                txtPayTermCode.Text = "";
                txtPayTerm.Text = "";
                hdfGroupTCDID.Value = "";
                txtGroupTCDCode.Text = "";
                txtGroupTCD.Text = "";

                txtPriceList.Text = "";
                txtPriceListDescription.Text = "";
                hdfPriceListID.Value = "";

                txtPriceList.ReadOnly = false;
                imgbtnPriceList.Enabled = true;

                txtGrossAmount.Text = "";
                txtTCDAmount.Text = "";
                txtTotalItemTCDAmount.Text = "";
                txtAdjustmentAmount.Text = "";
                txtTotalItemDiscountAmount.Text = "";
                txtSuspenseAmount.Text = "";
                txtDiscountAmount.Text = "";
                txtNetAmount.Text = "";

                Set_Grid_Value_From_DataSet_Invoice_TCD(false, true);

                dtpPricingDate.SelectedDate = null;
                cmbCurrency.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtExchangeRate.Text = "";
                txtExchangeRate.ReadOnly = false;
                txtContactPerson.Text = "";
                txtRemarks.Text = "";
                cmbBillingAddress.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbDeliveryAdd.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                chkSameAsBillingAdd.Enabled = false;

                Setting_Related_To_Get_Detail("", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "");

                //Set_Calendar_Property(txtOrderDate, objLogin_Information.NullDate);
                //Set_Calendar_Property(txtEntryDate, objLogin_Information.NullDate);
                //Set_Calendar_Property(txtCustRefDocDate, objLogin_Information.NullDate);
                //Set_Calendar_Property(txtPricingDate, objLogin_Information.NullDate);

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Default_Value_In_Controls();
                }
                if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                {
                    SetLoginOrganizationUnitDetail();
                }
                else
                {
                    hdfOrganizationUnitID.Value = "";
                    txtOrganizationUnitCode.Text = "";
                    txtOrganizationUnit.Text = "";
                    txtNumberingSystem.Text = "";
                    hdfOUCalendarStartingDate.Value = "";
                    txtOrganizationUnitCode.ReadOnly = false;
                    imgbtnOrganizationUnitCode.Enabled = true;
                }
                hdfShortCloseReasonID.Value = "";
                txtShortCloseReasonCode.Text = "";
                txtShortCloseReason.Text = "";
                txtShortCloseReasonCode.ReadOnly = true;
                rqfvShortCloseReason.Enabled = false;
                lblShortCloseReason.Font.Bold = false;
                imgbtnShortCloseReason.Enabled = false;
                rqfvExchangeRate.Enabled = true;
                Session["SD_TDropshipSaleOrder_DataSet"] = null;
                Session["SD_TDropshipSaleOrder_DataAdapter"] = null;
                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                ViewState["ConfirmationPostBack_OU"] = false;
                ViewState["ConfirmationPostBack_SO"] = false;
                ViewState["ConfirmationPostBack_DC"] = false;
                ViewState["ConfirmationPostBack_RefDocNo"] = false;
                ViewState["ConfirmationPostBack_RefDocType"] = false;
                ViewState["ConfirmationPostBack_CustomerType"] = false;
                ViewState["ConfirmationPostBack_Customer"] = false;
                ViewState["ProperReference_GetDetail"] = false;

                ViewState["Remember_OU"] = "";
                ViewState["Remember_SO"] = "";
                ViewState["Remember_DC"] = "";
                ViewState["RefDocNumber"] = "";
                ViewState["RefDocType"] = "";


                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["DropShipSaleOrderID"]), Convert.ToInt32(ViewState["ReferenceID"]), false, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                ActivateRelatedButtons();
                hdfSearchComponent.Value = "";
                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";
                lblAuthorizedBy.Text = "";
                lblAuthorizationDate.Text = "";
                lblShortCloseBy.Text = "";
                lblShortCloseDate.Text = "";

                lblRecord.Text = "";
                lblRecord_Top.Text = "";
                txtRecord.Text = "";
                txtRecord_Top.Text = "";
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                Session[BL_Common.Common.Const_AddressContactInformation_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder)] = null;
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder)] = null;
                Set_Customer_And_Branch_Readonly();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);

            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
            }

        }

        #region Fill_Combo

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbRefDocType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_RefDocType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder, BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder, objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCustomerType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Onetimeregular, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder, objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCustRefDocType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SD_CustomerRefDocType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (byte)objLogin_Information.LoginLanguageID, 0, true);

        }

        #endregion

        #endregion

        #region Set_Grid_Value_From_DataSet
        private void Set_Grid_Value_From_DataSet(int varDropShipSaleOrderID, int varReferenceID, bool varFromClearScreen, byte varSituationID)
        {
            try
            {
                if (Search_Detail_Information(varDropShipSaleOrderID, varReferenceID, varFromClearScreen, varSituationID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdItemInformation.DataSource = (DataSet)Session["SD_TDropshipSaleOrderDetail_Dataset"];
                    grdItemInformation.DataBind();
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
            }
        }
        #endregion

        #region Search_Detail_Information //Grid New Code
        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varDropShipSaleOrderID, int varReferenceID, bool varFromPageLoad, byte varSituationID)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdItemInformation);
                if (varFromPageLoad == true && varDropShipSaleOrderID == 0)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdItemInformation);
                    Session["SD_TDropshipSaleOrderDetail_Dataset"] = SQL_MyDataSet_Detail_Information;
                    Session["SD_TDropshipSaleOrderDetail_Dataset_Original"] = (Session["SD_TDropshipSaleOrderDetail_Dataset"] as DataSet).Copy();
                }
                else
                {
                    objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();

                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_SalesDistribution.SD_TDropshipSaleOrder_Search_Detail_Information(
                        Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                        0, varReferenceID, varDropShipSaleOrderID,
                        Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue),
                        Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value),
                        Convert.ToInt32(hdfRefDocReferanceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferanceID.Value),
                        varSituationID);

                    Session["SD_TDropshipSaleOrderDetail_Dataset"] = SQL_MyDataSet_Detail_Information;
                    Session["SD_TDropshipSaleOrderDetail_Dataset_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

            returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            return returnVal;
        }
        #endregion

        protected void Set_Customer_And_Branch_Readonly()
        {
            if (Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value) != 0)
            {
                cmbCustomerType.Enabled = false;
                txtCustomerCode.ReadOnly = true;
                imgbtnCustomer.Enabled = false;
                imgbtnCustomerName.Enabled = false;
                txtCustomerName.ReadOnly = true;
            }
            else
            {
                cmbCustomerType.Enabled = true;
                if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular))
                {
                    txtCustomerCode.ReadOnly = false;
                    imgbtnCustomer.Enabled = true;
                    imgbtnCustomerName.Enabled = false;
                    txtCustomerName.ReadOnly = true;
                }
                else
                {
                    txtCustomerCode.ReadOnly = true;
                    imgbtnCustomer.Enabled = false;
                    imgbtnCustomerName.Enabled = true;
                    txtCustomerName.ReadOnly = false;
                }
            }
        }

        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (cmbRefDocType.SelectedValue == "" || cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    ajxmngr.Alert((ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyEight]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                    return;
                }
                else if ((txtRefDocNo.Text == "") || (txtRefDocNo.Text == BL_Common.Common.Const_Zero_Value_In_String_DataType))
                {
                    ajxmngr.Alert((ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyNine]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                    return;
                }
                else
                {
                    DataRow My_DataRow;
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation, txtRefDocNo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNo.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value), Convert.ToInt32(hdfDistributionChannelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannelID.Value), Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value), Convert.ToInt32(hdfRefDocReferanceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferanceID.Value), BL_Common.Common.Enum_Common_Status.Authorize, "", 0, BL_Common.Common.Enum_SituationID.Two);

                    Setting_Related_To_Get_Detail(My_DataRow["ID"].ToString(), My_DataRow["ContactPerson"].ToString(),
                        My_DataRow["CurrencyID"].ToString(), My_DataRow["ExchangeRate"].ToString(),
                        My_DataRow["OneTimeRegularID"].ToString(), My_DataRow["OneTimeRegular"].ToString(), My_DataRow["CustomerID"].ToString(), My_DataRow["CustomerCode"].ToString(), My_DataRow["Customer"].ToString(), My_DataRow["CustomerName"].ToString(),
                        My_DataRow["CustomerBranchID"].ToString(), My_DataRow["CustomerBranchCode"].ToString(), My_DataRow["CustomerBranch"].ToString(),
                        My_DataRow["GroupTCDID"].ToString(), My_DataRow["GroupTCDCode"].ToString(), My_DataRow["GroupTCD"].ToString(),
                        My_DataRow["PayTermID"].ToString(), My_DataRow["PayTermCode"].ToString(), My_DataRow["PayTerm"].ToString(),
                        "", "", "");
                    // SetCustomerTypeControls();
                    Set_Grid_Value_From_DataSet(0, 0, false, Convert.ToByte(BL_Common.Common.Enum_SituationID.One));
                    ViewState["Set_Edit_Delete_Column"] = true;
                }
                ViewState["ProperReference_GetDetail"] = true;
            }

            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
            }
        }


        protected void cmbBillingAddress_SelectedIndexChanged(object sender, EventArgs e)
        {
            SetBillingAddressAttrubute();
        }

        protected void cmbDeliveryAdd_SelectedIndexChanged(object sender, EventArgs e)
        {
            SetDeliveryAddAttrubute();
        }

        private void SetBillingAddressAttrubute()
        {
            if (cmbBillingAddress.SelectedValue != "" && cmbBillingAddress.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                btnBillingAddressDetail.Attributes.Add("onclick", "Open_CommonAddressDetailWindow(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder) + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Address) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder) + "," + Convert.ToInt32(cmbBillingAddress.SelectedValue) + "," + Convert.ToInt32(ViewState["DropShipSaleOrderID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["DropShipSaleOrderID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]) + "," + 1 + "," + cmbCustomerType.SelectedValue + ",'" + (cmbBillingAddress.Items[cmbBillingAddress.SelectedIndex].FindControl("lblCode") as Label).Text.Trim() + "','" + (cmbBillingAddress.Items[cmbBillingAddress.SelectedIndex].FindControl("lblDescription") as Label).Text.Trim() + "')");
                btnBillingAddressDetail.Enabled = true;
                chkSameAsBillingAdd.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnBillingAddressDetail);
            }
            else
            {
                btnBillingAddressDetail.Enabled = false;
                btnBillingAddressDetail.Attributes.Remove("onclick");
                chkSameAsBillingAdd.Checked = false;
                chkSameAsBillingAdd.Enabled = false;
                btnDeliveryAddressDetail.Enabled = false;
                btnDeliveryAddressDetail.Attributes.Remove("onclick");
                cmbDeliveryAdd.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnBillingAddressDetail);
            }
        }

        private void SetDeliveryAddAttrubute()
        {
            if (cmbDeliveryAdd.SelectedValue != "" && cmbDeliveryAdd.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                btnDeliveryAddressDetail.Attributes.Add("onclick", "Open_CommonAddressDetailWindow(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder) + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Address) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder) + "," + Convert.ToInt32(cmbDeliveryAdd.SelectedValue) + "," + Convert.ToInt32(ViewState["DropShipSaleOrderID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["DropShipSaleOrderID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]) + "," + 2 + "," + cmbCustomerType.SelectedValue + ",'" + (cmbDeliveryAdd.Items[cmbDeliveryAdd.SelectedIndex].FindControl("lblCode") as Label).Text.Trim() + "','" + (cmbDeliveryAdd.Items[cmbDeliveryAdd.SelectedIndex].FindControl("lblDescription") as Label).Text.Trim() + "')");
                btnDeliveryAddressDetail.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDeliveryAddressDetail);
            }
            else
            {
                btnDeliveryAddressDetail.Enabled = false;
                btnDeliveryAddressDetail.Attributes.Remove("onclick");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDeliveryAddressDetail);
            }
        }

        protected void chkSameAsBillingAdd_CheckedChanged(object sender, EventArgs e)
        {
            if (chkSameAsBillingAdd.Checked == true)
            {
                cmbDeliveryAdd.SelectedValue = cmbBillingAddress.SelectedValue;
                btnDeliveryAddressDetail.Attributes.Add("onclick", "Open_CommonAddressDetailWindow(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder) + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Address) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder) + "," + Convert.ToInt32(cmbDeliveryAdd.SelectedValue) + "," + Convert.ToInt32(ViewState["DropShipSaleOrderID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["DropShipSaleOrderID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]) + "," + 1 + "," + cmbCustomerType.SelectedValue + ",'" + (cmbDeliveryAdd.Items[cmbDeliveryAdd.SelectedIndex].FindControl("lblCode") as Label).Text.Trim() + "','" + (cmbDeliveryAdd.Items[cmbDeliveryAdd.SelectedIndex].FindControl("lblDescription") as Label).Text.Trim() + "')");
                btnDeliveryAddressDetail.Enabled = true;
                cmbDeliveryAdd.Enabled = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDeliveryAddressDetail);
            }
            else
            {
                cmbDeliveryAdd.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                btnDeliveryAddressDetail.Attributes.Remove("onclick");
                btnDeliveryAddressDetail.Enabled = false;
                cmbDeliveryAdd.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDeliveryAdd);
            }
        }

        #region Activate_Related_Buttons

        private void ActivateRelatedButtons()
        {
            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                lnkbtnUploadDocument.Enabled = true;
                lnkbtnUploadDocument.Attributes.Add("OnClick", "Open_ScanDocument('" + Convert.ToInt32(ViewState["DropShipSaleOrderID"]) + "','" + Convert.ToInt32(ViewState["ReferenceID"]) + "'," + (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder + "," + 0 + ")");
            }
            else
            {
                lnkbtnUploadDocument.Enabled = false;
                lnkbtnUploadDocument.Attributes.Remove("OnClick");
            }
        }
        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Set_Date_In_Other_Language(Session, this);
            if (!Page.IsPostBack)
            {
                objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_SalesDistribution.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder, hlnkHelp);
                    Fill_Combo();
                    Set_Default_Value_In_Controls();
                    //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, (ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmTDropshipSaleOrder);

                    ViewState["DropShipSaleOrderID"] = 0;
                    ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["Search_From_TextChange"] = false;
                    ViewState["StatusID"] = 0;
                    ViewState["ProperReference_GetDetail"] = false;

                    ViewState["ConfirmationPostBack_OU"] = false;
                    ViewState["ConfirmationPostBack_SO"] = false;
                    ViewState["ConfirmationPostBack_DC"] = false;
                    ViewState["ConfirmationPostBack_RefDocNo"] = false;
                    ViewState["ConfirmationPostBack_RefDocType"] = false;
                    ViewState["ConfirmationPostBack_CustomerType"] = false;
                    ViewState["ConfirmationPostBack_Customer"] = false;
                    ViewState["RecordToBeDeleted"] = false;
                    ViewState["Remember_OU"] = "";
                    ViewState["Remember_SO"] = "";
                    ViewState["Remember_DC"] = "";
                    ViewState["RefDocNumber"] = "";
                    ViewState["RefDocType"] = "";

                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Validator_Error_Message();
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["DropShipSaleOrderID"]), Convert.ToInt32(ViewState["ReferenceID"]), true, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                    Set_Grid_Value_From_DataSet_Invoice_TCD(true, true);
                    ActivateRelatedButtons();
                    ViewState["CustomerType"] = cmbCustomerType.SelectedValue;
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdItemInformation, null);
                    if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                    {
                        grdInvoiceTCD.Columns[pconst_grdInvoiceTCD_ColIndex_TCD1].Visible = true;
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Remark1].Visible = true;
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].Visible = true;
                    }
                    else
                    {
                        grdInvoiceTCD.Columns[pconst_grdInvoiceTCD_ColIndex_TCD1].Visible = false;
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Remark1].Visible = false;
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].Visible = false;
                    }
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    Set_Operation_Button();
                    //BL_Common.Form_Common_Method.InsertPageContolLableInMultiLanguage(frmTDropshipSaleOrder, 3003, 2, "Ar", "Metacube", "Common_i18N");

                    if (Request["TransactionNumber"] != null)
                    {
                        ViewState["Search_From_TextChange"] = true;
                        txtOrderNo.Text = Request["TransactionNumber"].ToString();
                        btnSearch_Click(sender, e);
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                }
                finally
                {
                    objWS_SalesDistribution = null;

                }
            }
        }

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder, txtOrderNo, txtOrderNo.ID, imgbtnOrderNo.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnitCode.ID, "", 0, "");

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, txtSaleOrganizationCode, txtSaleOrganizationCode.ID, imgbtnSaleOrganization.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MDistributionChannel, txtDistributionChannelCode, txtDistributionChannelCode.ID, imgbtnDistributionChannel.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation, txtRefDocNo, txtRefDocNo.ID, imgbtnRefDocNo.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info, txtCustomerBranchCode, txtCustomerBranchCode.ID, imgbtnCustomerBranch.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, txtCustomerCode, txtCustomerCode.ID, imgbtnCustomer.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, txtSalepersonCode, txtSalepersonCode.ID, imgbtnSaleperson.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.Acc_MPayTerm, txtPayTermCode, txtPayTermCode.ID, imgbtnPayTerm.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtGroupTCDCode, txtGroupTCDCode.ID, imgbtnGroupTCD.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtOrderTypeCode, txtOrderTypeCode.ID, imgbtnOrderTypeCode.ID, "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.UDT_DropShip_SaleOrder_OrderType);
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtShortCloseReasonCode, txtShortCloseReasonCode.ID, imgbtnShortCloseReason.ID, "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.UDT_DropShipSaleOrder_Short_Close_Reason);
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList, txtPriceList, txtPriceList.ID, imgbtnPriceList.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, txtCustomerName, txtCustomerName.ID, imgbtnCustomerName.ID, "", 0, "");

            // By Vikram
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtNumberingSystem, txtNumberingSystem.ID, "NOBUTTON", "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder);

        }

        protected void Set_Default_Value_In_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            dtpOrderDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            dtpPricingDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            dtpEntryDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);

            //Set_Calendar_Property(txtOrderDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));
            //Set_Calendar_Property(txtEntryDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));
            //Set_Calendar_Property(txtPricingDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));

            cmbCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
            //cmbCustomerType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Onetimeregular);
            cmbCustomerType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Onetimeregular);
            cmbCustRefDocType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SD_CustomerRefDocType);
            cmbRefDocType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_softwaresubcomponent_refdoctype);
            cmbRefDocType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_softwaresubcomponent_refdoctype);
            //lblRefDocNo.Font.Bold = true;
            txtRefDocNo.ReadOnly = true;
            //rqfvRefDocumentNo.Enabled = true;
            cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
            SetCustomerTypeControls();
            txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, BL_Common.Common.Const_Local_Exchange_Rate.ToString());
            txtExchangeRate.ReadOnly = true;
            SetLoginOrganizationUnitDetail();
            Set_Default_OrderTpye();
        }

        private void SetLoginOrganizationUnitDetail()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                txtOrganizationUnit.Text = objLogin_Information.LoginOrganizationUnit;
                hdfOrganizationUnitID.Value = objLogin_Information.LoginOrganizationUnitID.ToString();
                hdfOUCalendarStartingDate.Value = objLogin_Information.LoginOUCalenderStartingDate.ToString();

                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, true, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, txtSaleOrganizationCode.Text.Trim(), false, true, txtSaleOrganizationCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, 0, txtSaleOrganizationCode.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);
                // test
                hdfSaleOrganizationID.Value = My_DataRow["ID"].ToString();
                txtSaleOrganizationCode.Text = My_DataRow["Code"].ToString();
                txtSaleOrganization.Text = My_DataRow["Description"].ToString();

                hdfDistributionChannelID.Value = My_DataRow["DistributionChannelID"].ToString();
                txtDistributionChannelCode.Text = My_DataRow["DistributionChannelCode"].ToString();
                txtDistributionChannel.Text = My_DataRow["DistributionChannel"].ToString();

                txtOrganizationUnitCode.ReadOnly = true;
                // imgbtnOUCode.Enabled = false;
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                    Set_Numbering_System_ViewState();
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
            }
            else if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Sales_Organization_User))
            {
                hdfSaleOrganizationID.Value = objLogin_Information.LoginSalesOrganizationID.ToString();
                txtSaleOrganizationCode.Text = objLogin_Information.LoginSalesOrganizationCode;
                txtSaleOrganization.Text = objLogin_Information.LoginSalesOrganization;

                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, true, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, txtSaleOrganizationCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSaleOrganizationCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, txtSaleOrganizationCode.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);
                hdfDistributionChannelID.Value = My_DataRow["DistributionChannelID"].ToString();
                txtDistributionChannelCode.Text = My_DataRow["DistributionChannelCode"].ToString();
                txtDistributionChannel.Text = My_DataRow["DistributionChannel"].ToString();

                txtSaleOrganizationCode.ReadOnly = true;
                imgbtnSaleOrganization.Enabled = false;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
            else
            {
                txtOrganizationUnitCode.Text = "";
                txtOrganizationUnit.Text = "";
                hdfOrganizationUnitID.Value = "";
                txtOrganizationUnitCode.ReadOnly = false;
                imgbtnOrganizationUnitCode.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }




        }

        #region Set_Numbering_System_ViewState

        private void Set_Numbering_System_ViewState()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
            if (cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingSystem.SelectedValue == "")
            {
                Set_Focus_To_Next_Control(cmbNumberingSystem);

            }
            else if (Convert.ToInt32(cmbNumberingSystem.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))
            {
                ViewState["AutomaticNumberingSystem"] = false;
                lbldropShipOrderNo.Font.Bold = true;
                lbldropShipOrderNo.Font.Italic = true;
                rqfvOrderNo.Enabled = true;

            }
            else
            {
                hdfEffectiveFrom.Value = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text;
                hdfEffectiveTo.Value = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text;
                ViewState["AutomaticNumberingSystem"] = true;
                lbldropShipOrderNo.Font.Bold = false;
                lbldropShipOrderNo.Font.Italic = false;
                rqfvOrderNo.Enabled = false;

            }
            Set_Focus_To_Next_Control(cmbNumberingSystem);
        }

        #endregion

        protected void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            Status_Changed();

        }
        private void Status_Changed()
        {
            if (Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.ShortClose))
            {
                rqfvShortCloseReason.Enabled = true;
                lblShortCloseReason.Font.Bold = true;
                txtShortCloseReasonCode.ReadOnly = false;
                imgbtnShortCloseReason.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShortCloseReasonCode);

                if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true)
                {
                    Set_Default_ShortCloseReason();
                }
            }
            else
            {
                rqfvShortCloseReason.Enabled = false;
                lblShortCloseReason.Font.Bold = false;
                txtShortCloseReasonCode.ReadOnly = true;
                imgbtnShortCloseReason.Enabled = false;

                hdfShortCloseReasonID.Value = "";
                txtShortCloseReasonCode.Text = "";
                txtShortCloseReason.Text = "";
            }
        }
        #region Set_Default_ShortCloseReason()

        private void Set_Default_ShortCloseReason()
        {
            objWS_Admin = new WS_DentaSoft.WS_Admin();
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

            //  SearchResult = objWS_Admin.Admin_UserDefineCode_QuickSearch(0, BL_Common.Common.Enum_SoftwareSubComponent.UDT_DropShipSaleOrder_Short_Close_Reason, "", true, true, Convert.ToByte(BL_Common.Common.Enum_SituationID.One), out  SQL_MyDataAdapter, out Sql_MyDataSet);
            if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                hdfShortCloseReasonID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["UserDefineTypeID"].ToString();
                txtShortCloseReasonCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["Code"].ToString();
                txtShortCloseReason.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["Description"].ToString();
            }
            else
            {
                hdfShortCloseReasonID.Value = "";
                txtShortCloseReasonCode.Text = "";
                txtShortCloseReason.Text = "";
            }
        }

        #endregion

        #region Set_Default_OrderTpye()

        private void Set_Default_OrderTpye()
        {
            objWS_Admin = new WS_DentaSoft.WS_Admin();
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            //BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            //SearchResult = objWS_Admin.Admin_UserDefineCode_QuickSearch(0, BL_Common.Common.Enum_SoftwareSubComponent.UDT_DropShip_SaleOrder_OrderType, "", true, true, Convert.ToByte(BL_Common.Common.Enum_SituationID.One), out  SQL_MyDataAdapter, out Sql_MyDataSet);
            //if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            //{
            //    hdfOrderTypeID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["UserDefineTypeID"].ToString();
            //    txtOrderTypeCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["Code"].ToString();
            //    txtOrderType.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["Description"].ToString();
            //}
            //else
            //{
            //    hdfOrderTypeID.Value = "";
            //    txtOrderTypeCode.Text = "";
            //    txtOrderType.Text = "";
            //}
        }

        #endregion

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            objWS_Report = new WS_DentaSoft.WS_Reports();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            ReportDocument myReportDocument = new ReportDocument();
            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_sd_TDropshipSaleOrder.rpt"));
            if (objWS_Report.Dropship_Saleorder(Session, this, myReportDocument, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(ViewState["DropShipSaleOrderID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["DropShipSaleOrderID"]), Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]), (Session["SD_TDropshipSaleOrder_Invoice_TCD_DataSet"] as DataSet)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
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
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    objWS_General = new WS_DentaSoft.WS_General();

                    if (Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value) != 0)
                    {
                        if (Session["SD_TDropshipSaleOrder_Invoice_TCD_DataSet"] == null || (Session["SD_TDropshipSaleOrder_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count == 0 || Convert.ToInt32((Session["SD_TDropshipSaleOrder_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[0][pconst_grdInvoiceTCD_GroupTCDID].ToString()) != Convert.ToInt32(hdfGroupTCDID.Value))
                        {
                            Set_Grid_Value_From_DataSet_Invoice_TCD(true, false);
                        }
                    }
                    else
                    {
                        txtGrossAmount.Text = ViewState["GrossAmount"].ToString();
                        txtTCDAmount.Text = "";
                        txtTotalItemTCDAmount.Text = ViewState["TotalItemTCDAmount"].ToString();
                        txtTotalItemDiscountAmount.Text = ViewState["TotalItemDiscountAmount"].ToString();
                        txtAdjustmentAmount.Text = "";
                        txtDiscountAmount.Text = "";
                        txtSuspenseAmount.Text = "";
                        //Session["SD_TDropshipSaleOrder_Invoice_TCD_DataSet"] = null;
                    }
                    if (objWS_General.Update_Into_TCD_Detail_DataSet_New((Session["SD_TDropshipSaleOrder_Invoice_TCD_DataSet"] as DataSet), grdInvoiceTCD, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, out SQL_MyDataSet_Detail_Information) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        Session["SD_TDropshipSaleOrder_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;

                        if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save, sender) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                        {
                            //if (Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value) != 0)
                            //{
                            //    if (Session["SD_TDropshipSaleOrder_Invoice_TCD_DataSet"] == null)
                            //    {
                            //        Set_Grid_Value_From_DataSet_Invoice_TCD(true, false);
                            //    }
                            //    else if ((Session["SD_TDropshipSaleOrder_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count == 0)
                            //    {
                            //        Set_Grid_Value_From_DataSet_Invoice_TCD(true, false);
                            //    }
                            //    else if (Convert.ToInt32((Session["SD_TDropshipSaleOrder_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[0][pconst_grdInvoiceTCD_GroupTCDID].ToString()) == Convert.ToInt32(hdfGroupTCDID.Value))
                            //    {
                            //        Set_Grid_Value_From_DataSet_Invoice_TCD(true, false);
                            //    }
                            //    btnCalculateTCD_Click(sender, e);
                            //}
                            //else
                            //{
                            //    txtGrossAmount.Text = ViewState["GrossAmount"].ToString();
                            //    txtTCDAmount.Text = "";
                            //    txtTotalItemTCDAmount.Text = ViewState["TotalItemTCDAmount"].ToString();
                            //    txtTotalItemDiscountAmount.Text = ViewState["TotalItemDiscountAmount"].ToString();
                            //    txtAdjustmentAmount.Text = "";
                            //    txtDiscountAmount.Text = "";
                            //    txtSuspenseAmount.Text = "";
                            //    Session["SD_TDropshipSaleOrder_Invoice_TCD_DataSet"] = null;
                            //}

                            string varDropShipSaleOrderTransactionNumber = "";
                            int varError_Number = 0;
                            int varDropShipSaleOrderID = 0;
                            int varDropShipSaleOrderReferenceID = 0;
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
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                            }
                                        }
                                        else
                                        {
                                            varError_Number = Insert_Record(false, out varDropShipSaleOrderTransactionNumber, out varDropShipSaleOrderID, out varDropShipSaleOrderReferenceID);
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
                                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedSuccessfully]["Description"].ToString();
                                            }
                                            else
                                            {
                                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                            }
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
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                }
                finally
                {
                    objWS_SalesDistribution = null;
                }
            }
        }

        #region Insert_Record

        private int Insert_Record(bool varFromAuthorized, out string varDropShipSaleOrderTransactionNumber, out int varDropShipSaleOrderID, out int varDropShipSaleOrderReferenceID)
        {
            objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
            varDropShipSaleOrderTransactionNumber = "";
            varDropShipSaleOrderID = 0;
            varDropShipSaleOrderReferenceID = 0;
            int varError_Number = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {

                //*** Screen wise changes for parameters
                varError_Number = objWS_SalesDistribution.SD_TDropshipSaleOrder_Insert(Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToByte(cmbStatus.SelectedValue), Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue), txtOrderNo.Text.Trim(), Convert.ToDateTime(dtpOrderDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpOrderDate.SelectedDate.ToString()))), txtReferenceEntryNumber.Text.Trim(), Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpEntryDate.SelectedDate.ToString()))), Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value), Convert.ToInt32(hdfDistributionChannelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannelID.Value), Convert.ToInt32(hdfSalePersonEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalePersonEmployeeID.Value), Convert.ToInt32(hdfOrderTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrderTypeID.Value), Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue), Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value), Convert.ToInt32(hdfRefDocReferanceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferanceID.Value), Convert.ToByte(cmbCustRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustRefDocType.SelectedValue),
                    txtCustRefDocNo.Text.Trim(),
                    Convert.ToDateTime(dtpCustRefDocDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpCustRefDocDate.SelectedDate.ToString()))),
                    txtCustRefDocDetail.Text.Trim(), Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value), txtCustomerName.Text.Trim(), Convert.ToInt32(cmbBillingAddress.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbBillingAddress.SelectedValue), txtContactPerson.Text.Trim(), Convert.ToInt32(hdfPaytermID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPaytermID.Value), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), Convert.ToDecimal(txtExchangeRate.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text.Trim())), Convert.ToDateTime(dtpPricingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpPricingDate.SelectedDate.ToString()))), Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value),
                    Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtGrossAmount.Text)),
                    Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtTCDAmount.Text)),
                    Convert.ToDecimal(txtTotalItemTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtTotalItemTCDAmount.Text)),
                    Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtAdjustmentAmount.Text)),
                    Convert.ToDecimal(txtSuspenseAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtSuspenseAmount.Text)),
                    Convert.ToDecimal(txtDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtDiscountAmount.Text)),
                    Convert.ToDecimal(txtTotalItemDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtTotalItemDiscountAmount.Text)),

                    Convert.ToInt32(hdfShortCloseReasonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShortCloseReasonID.Value), txtRemarks.Text.Trim(), Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]), (DataSet)Session["SD_TDropshipSaleOrderDetail_Dataset"], (Session["SD_TDropshipSaleOrder_Invoice_TCD_DataSet"] as DataSet), ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder)] as DataSet).Copy()), ((Session[BL_Common.Common.Const_AddressContactInformation_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_AddressContactInformation_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder)] as DataSet)), varFromAuthorized, out varDropShipSaleOrderTransactionNumber, out varDropShipSaleOrderID, out varDropShipSaleOrderReferenceID);
                //$$$ If insert into database is sucessful
                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    ViewState["FromAuthorized"] = varFromAuthorized;
                    ViewState["DropShipSaleOrderTransactionNumber"] = varDropShipSaleOrderTransactionNumber;
                    BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Additional_Info]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                    ViewState["ConfirmationPostBack_Save"] = true;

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
                        //if (varFromAmendment == false)
                        //{
                        //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                        //}
                    }
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
            }
            catch
            {
                varError_Number = -1;
                //if (varFromAmendment == false)
                //{
                //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                //}
            }
            finally
            {
                objWS_SalesDistribution = null;
            }
            return varError_Number;

        }
        #endregion

        #region Update_Record

        private int Update_Record(bool varFromAuthorized)
        {
            objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
            int varError_Number = 0;
            DataSet Sql_MyDataSet = new DataSet();
            Sql_MyDataSet = (Session["SD_TDropshipSaleOrder_DataSet"] as DataSet);
            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                varError_Number = objWS_SalesDistribution.SD_TDropshipSaleOrder_Update((int)Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["DropShipSaleOrderID"], (int)Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["ReferenceID"], txtOrderNo.Text.Trim(), Convert.ToDateTime(dtpOrderDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpOrderDate.SelectedDate.ToString()))), txtReferenceEntryNumber.Text.Trim(), Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpEntryDate.SelectedDate.ToString()))), Convert.ToInt32(hdfSalePersonEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalePersonEmployeeID.Value), Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value), Convert.ToInt32(hdfDistributionChannelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannelID.Value), Convert.ToInt32(hdfOrderTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrderTypeID.Value), Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue), Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value), Convert.ToInt32(hdfRefDocReferanceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferanceID.Value), Convert.ToByte(cmbCustRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustRefDocType.SelectedValue),
                    txtCustRefDocNo.Text.Trim(),
                    Convert.ToDateTime(dtpCustRefDocDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpCustRefDocDate.SelectedDate.ToString()))),
                    txtCustRefDocDetail.Text.Trim(), Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value), txtCustomerName.Text.Trim(), Convert.ToInt32(cmbBillingAddress.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbBillingAddress.SelectedValue), txtContactPerson.Text.Trim(), Convert.ToInt32(hdfPaytermID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPaytermID.Value), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), Convert.ToDecimal(txtExchangeRate.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text.Trim())), Convert.ToDateTime(dtpPricingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpPricingDate.SelectedDate.ToString()))), Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value),
                     Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtGrossAmount.Text)),
                    Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtTCDAmount.Text)),
                    Convert.ToDecimal(txtTotalItemTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtTotalItemTCDAmount.Text)),
                    Convert.ToDecimal(txtDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtDiscountAmount.Text)),
                    Convert.ToDecimal(txtTotalItemDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtTotalItemDiscountAmount.Text)),
                    Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtAdjustmentAmount.Text)),
                    Convert.ToDecimal(txtSuspenseAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtSuspenseAmount.Text)),
                    txtRemarks.Text.Trim(), Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]), varFromAuthorized, Convert.ToBoolean(ViewState["RecordToBeDeleted"]), (DataSet)Session["SD_TDropshipSaleOrderDetail_Dataset"], (Session["SD_TDropshipSaleOrder_Invoice_TCD_DataSet"] as DataSet), (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder)] as DataSet).Copy(), ((Session[BL_Common.Common.Const_AddressContactInformation_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_AddressContactInformation_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder)] as DataSet)));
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
                        Set_Control_Value_From_DataSet();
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
                objWS_SalesDistribution = null;
            }
            return varError_Number;
        }
        #endregion


        #region Cancel_Record

        protected void Cancel_Record()
        {
            objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
            DataSet Sql_MyDataSet = new DataSet();
            Sql_MyDataSet = (Session["SD_tdropshipsaleorder_DataSet"] as DataSet);
            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder), Convert.ToInt32(ViewState["DropShipSaleOrderID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled), 0, false, 0, null, null) == 0)
            {
                ViewState["StatusID"] = cmbStatus.SelectedValue;
                if (Update_Into_DataSet())
                {
                    Set_Control_Value_From_DataSet();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelSuccessful]["Description"].ToString();
                }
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

            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder, Convert.ToInt32(ViewState["DropShipSaleOrderID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.ShortClose), 0, false, Convert.ToInt32(hdfShortCloseReasonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShortCloseReasonID.Value), null, null) == 0)
            {
                ViewState["StatusID"] = cmbStatus.SelectedValue;
                if (Update_Into_DataSet())
                {
                    Set_Control_Value_From_DataSet();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ShortCloseSuccessfully]["Description"].ToString();
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                }
                Set_Operation_Button();
            }
            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ShortCloseFailed]["Description"].ToString());
            }
        }

        #endregion

        protected void btnSaveAndAuthorize_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                objWS_General = new WS_DentaSoft.WS_General();

                if (Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value) != 0)
                {
                    if (Session["SD_TDropshipSaleOrder_Invoice_TCD_DataSet"] == null || (Session["SD_TDropshipSaleOrder_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count == 0 || Convert.ToInt32((Session["SD_TDropshipSaleOrder_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[0][pconst_grdInvoiceTCD_GroupTCDID].ToString()) != Convert.ToInt32(hdfGroupTCDID.Value))
                    {
                        Set_Grid_Value_From_DataSet_Invoice_TCD(true, false);
                    }
                }
                else
                {
                    txtGrossAmount.Text = ViewState["GrossAmount"].ToString();
                    txtTCDAmount.Text = "";
                    txtTotalItemTCDAmount.Text = ViewState["TotalItemTCDAmount"].ToString();
                    txtTotalItemDiscountAmount.Text = ViewState["TotalItemDiscountAmount"].ToString();
                    txtAdjustmentAmount.Text = "";
                    txtDiscountAmount.Text = "";
                    txtSuspenseAmount.Text = "";
                    //Session["SD_TDropshipSaleOrder_Invoice_TCD_DataSet"] = null;
                }
                if (objWS_General.Update_Into_TCD_Detail_DataSet_New((Session["SD_TDropshipSaleOrder_Invoice_TCD_DataSet"] as DataSet), grdInvoiceTCD, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, out SQL_MyDataSet_Detail_Information) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["SD_TDropshipSaleOrder_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;

                    if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize, sender) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        //if (Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value) != 0)
                        //{
                        //    if (Session["SD_TDropshipSaleOrder_Invoice_TCD_DataSet"] == null)
                        //    {
                        //        Set_Grid_Value_From_DataSet_Invoice_TCD(true, false);
                        //    }
                        //    else if ((Session["SD_TDropshipSaleOrder_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count == 0)
                        //    {
                        //        Set_Grid_Value_From_DataSet_Invoice_TCD(true, false);
                        //    }
                        //    else if (Convert.ToInt32((Session["SD_TDropshipSaleOrder_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[0][pconst_grdInvoiceTCD_GroupTCDID].ToString()) == Convert.ToInt32(hdfGroupTCDID.Value))
                        //    {
                        //        Set_Grid_Value_From_DataSet_Invoice_TCD(true, false);
                        //    }
                        //    btnCalculateTCD_Click(sender, e);
                        //}
                        //else
                        //{
                        //    txtGrossAmount.Text = ViewState["GrossAmount"].ToString();
                        //    txtTCDAmount.Text = "";
                        //    txtTotalItemTCDAmount.Text = ViewState["TotalItemTCDAmount"].ToString();
                        //    txtTotalItemDiscountAmount.Text = ViewState["TotalItemDiscountAmount"].ToString();
                        //    txtAdjustmentAmount.Text = "";
                        //    txtDiscountAmount.Text = "";
                        //    txtSuspenseAmount.Text = "";
                        //    Session["SD_TDropshipSaleOrder_Invoice_TCD_DataSet"] = null;
                        //}


                        string varDropShipSaleOrderTransactionNumber = "";
                        int varError_Number = 0;
                        int varDropShipSaleOrderID = 0;
                        int varDropShipSaleOrderReferenceID = 0;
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
                                    varError_Number = Insert_Record(true, out varDropShipSaleOrderTransactionNumber, out varDropShipSaleOrderID, out varDropShipSaleOrderReferenceID);
                                    if (varError_Number == 0)
                                    {
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + varDropShipSaleOrderTransactionNumber;
                                    }
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Fail]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                                    }
                                }
                                break;

                        }
                    }
                }
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes for parameter
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_SalesDistribution.SD_TDropshipSaleOrder_Search(0, 0, 0, 0, txtOrderNo.Text.Trim(), objLogin_Information.NullDate, "", objLogin_Information.NullDate, 0, 0, 0, 0, 0, 0, 0, 0, "", objLogin_Information.NullDate, "", 0, 0, 0, "", "", 0, 0, objLogin_Information.NullDate, 0, 0, "", out Sql_MyDataSet, out  SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {
                    SearchResult = objWS_SalesDistribution.SD_TDropshipSaleOrder_Search(Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue), Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue), txtOrderNo.Text.Trim(), Convert.ToDateTime(dtpOrderDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpOrderDate.SelectedDate.ToString()))), txtReferenceEntryNumber.Text.Trim(), Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpEntryDate.SelectedDate.ToString()))), Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value), Convert.ToInt32(hdfDistributionChannelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannelID.Value), Convert.ToInt32(hdfSalePersonEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalePersonEmployeeID.Value), Convert.ToInt32(hdfOrderTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrderTypeID.Value), Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue), Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value), Convert.ToInt32(hdfRefDocReferanceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferanceID.Value), Convert.ToByte(cmbCustRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustRefDocType.SelectedValue),
                    txtCustRefDocNo.Text.Trim(),
                    Convert.ToDateTime(dtpCustRefDocDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpCustRefDocDate.SelectedDate.ToString()))),
                    txtCustRefDocDetail.Text.Trim(), Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value), txtCustomerName.Text.Trim(), txtContactPerson.Text.Trim(), Convert.ToInt32(hdfPaytermID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPaytermID.Value), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), Convert.ToDateTime(dtpPricingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpPricingDate.SelectedDate.ToString()))), Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value), Convert.ToInt32(hdfShortCloseReasonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShortCloseReasonID.Value), txtRemarks.Text.Trim(), out Sql_MyDataSet, out SQL_MyDataAdapter);
                }
                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["SD_TDropshipSaleOrder_DataSet"] = Sql_MyDataSet;
                    Session["SD_TDropshipSaleOrder_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();

                    lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows.Count.ToString()) + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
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
                objWS_SalesDistribution = null;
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
                //objWS_SalesDistribution = new MetaCube.WebRef_Admin.WS_Admin();
                objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();

                int varError_Number = 0;

                DataSet Sql_MyDataSet = new DataSet();


                try
                {
                    Sql_MyDataSet = (DataSet)Session["SD_TDropshipSaleOrder_DataSet"];


                    pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows.Count;

                    int varDropShipSaleOrderID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["DropShipSaleOrderID"]; ;
                    int varDeletedReferenceID = (int)(Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows[pvarDataSet_RowCounter]["ReferenceID"]);
                    //$$$ If delete from dataset is successful
                    if (Delete_From_DataSet(Sql_MyDataSet))
                    {
                        //*** Screen wise changes for parameter
                        varError_Number = objWS_SalesDistribution.SD_TDropshipSaleOrder_Delete(varDropShipSaleOrderID, varDeletedReferenceID);

                        //$$$ If delete from database is successful
                        if (varError_Number == 0)
                        {
                            Sql_MyDataSet.AcceptChanges();
                            Session["SD_TDropshipSaleOrder_DataSet"] = Sql_MyDataSet;

                            //$$$ If only one record was present and that was deleted suceessfully.
                            if ((varTotalCount == 1) && (pvarDataSet_RowCounter == BL_Common.Common.Const_On_First_Record))
                            {
                                Clear_Page_Control();
                                Set_Operation_Button();
                            }
                            else
                            {
                                //$$$ If last record was deleted and that was deleted suceessfully.
                                if (varTotalCount == (pvarDataSet_RowCounter + 1))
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
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                }
                finally
                {
                    objWS_SalesDistribution = null;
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
                Set_Operation_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MovePrevious]["Description"].ToString();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
            }
            finally
            {

            }
        }

        protected void lnkbtnNext_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] + 1);
                Set_Control_Value_From_DataSet();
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
                Sql_MyDataSet = (DataSet)Session["SD_TDropshipSaleOrder_DataSet"];


                varMoveToRecordCounter = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtRecord.Text)) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtRecord.Text)) - 1;
                    Set_Control_Value_From_DataSet();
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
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

                    SQL_MyDataAdapter = (SqlDataAdapter)Session["SD_TDropshipSaleOrder_DataAdapter"];

                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["SD_TDropshipSaleOrder_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows.Count)
                        {
                            pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                            ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                        }
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();

                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_tdropshipsaleorder].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString();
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

        protected void grdItemInformation_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdItemInformation.Items.Count; i++)
                {
                    for (int j = 0; j < (grdItemInformation.Items[i][pconst_grdItemInformation_RequiredDate].Controls.Count); j++)
                    {
                        if ((grdItemInformation.Items[i][pconst_grdItemInformation_RequiredDate].Controls[j] is TextBox))
                        {
                            if ((grdItemInformation.Items[i][pconst_grdItemInformation_RequiredDate].Controls[j] as TextBox).Text != "")
                            {
                                (grdItemInformation.Items[i][pconst_grdItemInformation_RequiredDate].Controls[j] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (grdItemInformation.Items[i][pconst_grdItemInformation_RequiredDate].Controls[j] as TextBox).Text)).ToShortDateString());
                            }
                        }
                    }
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdItemInformation, (Session["SD_TDropshipSaleOrderDetail_Dataset"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorder], pconst_grdItemInformation_Edit, pconst_grdItemInformation_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, null, grdItemInformation,
                        pconst_grdItemInformation_SerialNo,
                        pconst_grdItemInformation_Units,
                        pconst_grdItemInformation_Rate,
                        pconst_grdItemInformation_Amount,
                        pconst_grdItemInformation_CreationDate,
                        pconst_grdItemInformation_ModificationDate);
        }

        protected void grdItemInformation_CustomAggregate(object sender, GridCustomAggregateEventArgs e)
        {

            double varTotalNetAmount = 0;
            double varItemWiseTotalTCDAmount = 0;
            double varItemwiseTotalDiscountAmount = 0;
            if ((Session["SD_TDropshipSaleOrderDetail_Dataset"] as DataSet).Tables.Count > 0)
            {
                foreach (DataRow row in (Session["SD_TDropshipSaleOrderDetail_Dataset"] as DataSet).Tables[0].Rows)
                {
                    if (Convert.ToBoolean(row[pconst_grdItemInformation_Delete]) == false)
                    {
                        varTotalNetAmount = varTotalNetAmount + Convert.ToDouble(row[pconst_grdItemInformation_Amount]);
                        varItemWiseTotalTCDAmount = varItemWiseTotalTCDAmount + Convert.ToDouble(row[pconst_grdItemInformation_ItemTCDAmount].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : row[pconst_grdItemInformation_ItemTCDAmount]);
                        varItemwiseTotalDiscountAmount = varItemwiseTotalDiscountAmount + Convert.ToDouble(row[pconst_grdItemInformation_ItemDiscountAmount].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : row[pconst_grdItemInformation_ItemDiscountAmount]);
                    }
                }

                if (e.Column.UniqueName == pconst_grdItemInformation_Amount)
                {
                    e.Result = varTotalNetAmount;
                    ViewState["GrossAmount"] = varTotalNetAmount.ToString();
                }
                if (e.Column.UniqueName == pconst_grdItemInformation_ItemTCDAmount)
                {
                    e.Result = varItemWiseTotalTCDAmount;
                    ViewState["TotalItemTCDAmount"] = varItemWiseTotalTCDAmount.ToString();
                }
                if (e.Column.UniqueName == pconst_grdItemInformation_ItemDiscountAmount)
                {
                    e.Result = varItemwiseTotalDiscountAmount;
                    ViewState["TotalItemDiscountAmount"] = varItemWiseTotalTCDAmount.ToString();
                }
            }
        }

        protected void grdItemInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdItemInformation.DataSource = (DataSet)Session["SD_TDropshipSaleOrderDetail_Dataset"];
            }
        }

        protected void grdItemInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdItemInformation, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;


                //(item[pconst_grdItemInformation_Units].Controls[0] as TextBox).MinValue = 0;
                //(item[pconst_grdItemInformation_Units].Controls[0] as TextBox).IncrementSettings.InterceptArrowKeys = false;
                //(item[pconst_grdItemInformation_Units].Controls[0] as TextBox).IncrementSettings.InterceptMouseWheel = false;

                //(item[pconst_grdItemInformation_Rate].Controls[0] as TextBox).MinValue = 0;
                //(item[pconst_grdItemInformation_Rate].Controls[0] as TextBox).IncrementSettings.InterceptArrowKeys = false;
                //(item[pconst_grdItemInformation_Rate].Controls[0] as TextBox).IncrementSettings.InterceptMouseWheel = false;

                //(item[pconst_grdItemInformation_Rate].Controls[0] as TextBox).MaxValue = BL_Common.Common.Const_Decimal_Max_Value;
                //(item[pconst_grdItemInformation_Units].Controls[0] as TextBox).MaxValue = BL_Common.Common.Const_Decimal_Max_Value;


                if ((item[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || (item[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedValue == "")
                {
                    (item[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_Itemtype);
                }
                ItemNature_Changed();
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    (item[pconst_grdItemInformation_CustomerBranch].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdItemInformation_CustomerBranch].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_CustomerBranch].HeaderStyle.Font.Italic = true;
                }
                else
                {
                    (item[pconst_grdItemInformation_CustomerBranch].Controls[0] as TextBox).ReadOnly = false;
                    (item[pconst_grdItemInformation_CustomerBranch].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_CustomerBranch].HeaderStyle.Font.Italic = false;
                }
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    (item[pconst_grdItemInformation_GroupTCD].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdItemInformation_GroupTCD].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_GroupTCD].HeaderStyle.Font.Italic = true;
                }
                else
                {
                    (item[pconst_grdItemInformation_GroupTCD].Controls[0] as TextBox).ReadOnly = false;
                    (item[pconst_grdItemInformation_GroupTCD].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_GroupTCD].HeaderStyle.Font.Italic = false;
                }


                //if ((item[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked == true)
                //{
                //    (item[pconst_grdItemInformation_Units].Controls[0] as TextBox).NumberFormat.DecimalDigits = 2;
                //    (item[pconst_grdItemInformation_Units].Controls[0] as TextBox).NumberFormat.AllowRounding = false;
                //}
                //else
                //{
                //    (item[pconst_grdItemInformation_Units].Controls[0] as TextBox).NumberFormat.DecimalDigits = 0;
                //    (item[pconst_grdItemInformation_Units].Controls[0] as TextBox).NumberFormat.AllowRounding = true;
                //}
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, Convert.ToBoolean((item[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked), pconst_grdItemInformation_Units, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdItemInformation_Rate, BL_Common.Common.Enum_TypeOfDecimalColumns.Rate);

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    if (objLogin_Information.OrganizationLanguageID == objLogin_Information.LoginLanguageID)
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox), (item[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox), (item[pconst_grdItemInformation_Remark1].Controls[0] as TextBox));
                    }
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox), (item[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
                }
                if (grdItemInformation.MasterTableView.IsItemInserted == true)
                {
                    (item[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text = hdfPriceListID.Value;
                    (item[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Text = txtPriceList.Text;
                    (item[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).Text = txtPriceListDescription.Text;

                }
                if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == false && Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular) && hdfCustomerBranchID.Value != "")
                {
                    (item[pconst_grdItemInformation_CustomerBranchID].Controls[0] as RadNumericTextBox).Text = hdfCustomerBranchID.Value;
                    (item[pconst_grdItemInformation_CustomerBranchCode].Controls[0] as TextBox).Text = txtCustomerBranchCode.Text.Trim();
                    (item[pconst_grdItemInformation_CustomerBranch].Controls[0] as TextBox).Text = txtCustomerBranch.Text.Trim();

                }
                if (cmbRefDocType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType && cmbRefDocType.SelectedValue != "")
                {
                    (item[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).Enabled = false;

                    if ((grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName.Contains("#")))
                    {
                        (item[pconst_grdItemInformation_Item1Comp].Controls[0] as TextBox).ReadOnly = true;
                    }
                    else
                    {
                        (item[pconst_grdItemInformation_Item1].Controls[0] as TextBox).ReadOnly = true;
                    }

                    if ((grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName.Contains("#")) == true)
                    {
                        (item[pconst_grdItemInformation_ItemComp].Controls[0] as TextBox).ReadOnly = true;

                    }
                    else
                    {
                        (item[pconst_grdItemInformation_Item].Controls[0] as TextBox).ReadOnly = true;
                        (item[pconst_grdItemInformation_Item].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    }

                    if ((grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName.Contains("#")) == true)
                    {
                        (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = true;

                    }
                    else
                    {
                        (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = true;
                        (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    }



                    (item[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).ReadOnly = true;
                    //(item[pconst_grdItemInformation_Rate].Controls[0] as TextBox).ReadOnly = true;
                    //(item[pconst_grdItemInformation_Amount].Controls[0] as TextBox).ReadOnly = true;
                }

                (item[pconst_grdItemInformation_Amount].Controls[0] as TextBox).Enabled = false;
                (item[pconst_grdItemInformation_Amount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdItemInformation_SerialNo].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_SerialNo].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdItemInformation_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdItemInformation_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdItemInformation_ModificationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdItemInformation_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //BL_Common.Grid_Common_Function.Set_Grid_Calender_Property(Session, item, grdItemInformation, pconst_grdItemInformation_RequiredDate, pconst_grdItemInformation_RequiredDate_TextBoxID, pconst_grdItemInformation_RequiredDate_CalenderID);

                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (e.Item as GridEditableItem), grdItemInformation,
                    pconst_grdItemInformation_SerialNo,
                    pconst_grdItemInformation_Units,
                    pconst_grdItemInformation_Rate,
                    pconst_grdItemInformation_Amount,
                    pconst_grdItemInformation_CreationDate,
                    pconst_grdItemInformation_ModificationDate);
            }

            if (e.Item is GridCommandItem)
            {
                //BL_Common.MultiLanguage.Get_OtherLanguage_DetailText(Session, (ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], (e.Item as GridCommandItem), (byte)BL_Common.Common.Auto_Commom_ControlState.Zero);

                //hdfFixedColumnText1.Value = pconst_grdItemInformation_ItemCode + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                hdfFixedColumnText1.Value = pconst_grdItemInformation_ItemCode + "," + pconst_grdItemInformation_Item + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            }

        }

        protected void grdItemInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdItemInformation_Row"] = e;
                //((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).AutoPostBack = true;
                //((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtItem_TextChanged);
                //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                if (objLogin_Information.MultiLanguageSupported == true)
                {

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtPriceList_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList, ((e.Item as GridEditableItem)[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_PriceListCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_GroupTCDCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_GroupTCDCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtGroupTCD_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, ((e.Item as GridEditableItem)[pconst_grdItemInformation_GroupTCDCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_GroupTCDCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_UomCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_UomCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtUOM_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, ((e.Item as GridEditableItem)[pconst_grdItemInformation_UomCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_UomCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_CustomerBranchCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_CustomerBranchCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtCustomerBranch_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info, ((e.Item as GridEditableItem)[pconst_grdItemInformation_CustomerBranchCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_CustomerBranchCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);


                }
                else
                {

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).TextChanged += new EventHandler(txtPriceList_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList, ((e.Item as GridEditableItem)[pconst_grdItemInformation_PriceList].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_PriceListCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_GroupTCD].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_GroupTCD].Controls[0] as TextBox).TextChanged += new EventHandler(txtGroupTCD_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, ((e.Item as GridEditableItem)[pconst_grdItemInformation_GroupTCD].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_GroupTCD.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_Uom].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_Uom].Controls[0] as TextBox).TextChanged += new EventHandler(txtUOM_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, ((e.Item as GridEditableItem)[pconst_grdItemInformation_Uom].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_UomCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_CustomerBranch].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_CustomerBranch].Controls[0] as TextBox).TextChanged += new EventHandler(txtCustomerBranch_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info, ((e.Item as GridEditableItem)[pconst_grdItemInformation_CustomerBranch].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_CustomerBranchCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                }
                ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtItem_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbItemNature_SelectedIndexChanged);

                ((e.Item as GridEditableItem)[pconst_grdItemInformation_Units].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdItemInformation_Units].Controls[0] as TextBox).TextChanged += new EventHandler(Units_Changed);

                //if (grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockTypeID].UniqueName == pconst_grdItemInformation_StockTypeIDComp)
                //{
                //    ((e.Item as GridEditableItem)[pconst_grdItemInformation_StockTypeIDComp].Controls[0] as RadComboBox).AutoPostBack = true;
                //    ((e.Item as GridEditableItem)[pconst_grdItemInformation_StockTypeIDComp].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbStockType_SelectedIndexChanged);
                //}

                //BL_Common.Grid_Common_Function.Set_Grid_AttributeForCalculation(BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, BL_Common.Common.Enum_Operators.Multiply, ((e.Item as GridEditableItem)[pconst_grdItemInformation_Units].Controls[0] as RadNumericTextBox), ((e.Item as GridEditableItem)[pconst_grdItemInformation_Rate].Controls[0] as RadNumericTextBox), null, null, ((e.Item as GridEditableItem)[pconst_grdItemInformation_Amount].Controls[0] as TextBox), null);
                BL_Common.Grid_Common_Function.Set_Grid_AttributeForCalculationOFAmount(Session, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, ((e.Item as GridEditableItem)[pconst_grdItemInformation_Units].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdItemInformation_Rate].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdItemInformation_Amount].Controls[0] as TextBox));
            }
        }

        protected void Units_Changed(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;

            if (Convert.ToInt32((varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName].Controls[0] as RadNumericTextBox).Text) != 0)
            {
                if (Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_UomID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_UomID].Controls[0] as RadNumericTextBox).Text) != 0)
                {
                    if (Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text) != 0)
                    {
                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, true, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList, (varGridEditableItem[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Text.ToString(), false, true, HttpUtility.UrlEncode(pconst_grdItemInformation_PriceListCode.ToString()), out My_DataRow, 0, 0, (varGridEditableItem[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Text.ToString(), Convert.ToDateTime(dtpOrderDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpOrderDate.SelectedDate.ToString()))), Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text), Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_UomID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_UomID].Controls[0] as RadNumericTextBox).Text), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), (byte)BL_Common.Common.Enum_Auto_sd_pricelist_type.Sales, Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_Units].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_Units].Controls[0] as TextBox).Text), false, false, BL_Common.Common.Enum_SituationID.None);
                        (varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text = My_DataRow["ActualRate"].ToString();
                        (varGridEditableItem[pconst_grdItemInformation_Amount].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text)) * Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_Units].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (varGridEditableItem[pconst_grdItemInformation_Units].Controls[0] as TextBox).Text))).ToString());
                        if ((varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text == "" || (varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as TextBox));
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_RequiredDate].FindControl("txtRequiredDate") as RadDateTimePicker));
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
                else
                {
                    if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.LoginLanguageID == objLogin_Information.OrganizationLanguageID)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_UomCode].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Uom].Controls[0] as TextBox));
                    }
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as TextBox));
            }
        }

        protected void grdItemInformation_ItemCommand(object source, GridCommandEventArgs e)
        {
            //$$$ If New row or exiting row information confirmed by user
            hdfSearchComponent.Value = "";
            if (hdfOrganizationUnitID.Value == "")
            {
                ajxmngr.Alert((ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                e.Canceled = true;
                return;
            }
            //if (hdfSaleOrganizationID.Value == "")
            //{
            //    ajxmngr.Alert((ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleOrganizationCode);
            //    e.Canceled = true;
            //    return;
            //}
            //if (hdfDistributionChannelID.Value == "")
            //{
            //    ajxmngr.Alert((ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDistributionChannelCode);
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
                if (e.CommandName == RadGrid.DeleteCommandName || e.CommandName == RadGrid.PerformInsertCommandName || e.CommandName == RadGrid.UpdateCommandName)
                {
                    BL_Common.Grid_Common_Function.Set_Serial_Number((Session["SD_TDropshipSaleOrderDetail_Dataset"] as DataSet).Tables[0], pconst_grdItemInformation_Edit, pconst_grdItemInformation_Delete, pconst_grdItemInformation_SerialNo);
                }
                ViewState["Set_Edit_Delete_Column"] = true;

                if (e.Canceled == true)
                {
                    return;
                }

            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                Session["SD_TDropshipSaleOrderDetail_Dataset"] = null;
                Session["SD_TDropshipSaleOrderDetail_Dataset"] = (Session["SD_TDropshipSaleOrderDetail_Dataset_Original"] as DataSet).Copy();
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
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["SD_TDropshipSaleOrderDetail_Dataset"];

                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue) != 0)
                    {
                        ajxmngr.Alert((ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forty]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                        e.Canceled = true;
                    }

                    if (txtRefDocNo.Text != "")
                    {
                        ajxmngr.Alert((ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forty]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                        e.Canceled = true;
                    }

                    else if (cmbCustomerType.SelectedValue == "" || cmbCustomerType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        ajxmngr.Alert((ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerType);
                        e.Canceled = true;
                        return;
                    }
                    else if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular) && hdfCustomerID.Value == "")
                    {
                        ajxmngr.Alert((ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                        e.Canceled = true;
                        return;
                    }

                    if ((grdItemInformation.EditItems.Count != 0) || (grdItemInformation.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }


                }

            }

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
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName = pconst_grdItemInformation_Item1;
                    //grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName = pconst_grdItemInformation_StockStatusIDComp;
                    //grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockSubTypeID].UniqueName = pconst_grdItemInformation_StockSubTypeIDComp;
                    //grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockTypeID].UniqueName = pconst_grdItemInformation_StockTypeIDComp;

                    (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = false;
                    (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).ReadOnly = true;
                    (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_Item1].Controls[0] as TextBox).ReadOnly = true;
                    (varGridEditableItem[pconst_grdItemInformation_Item1].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                    (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    (varGridEditableItem[pconst_grdItemInformation_Item1].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                    (varGridEditableItem[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).ReadOnly = false;

                    //(varGridEditableItem[pconst_grdItemInformation_StockTypeIDComp].Controls[0] as RadComboBox).Enabled = true;
                    //(varGridEditableItem[pconst_grdItemInformation_StockSubTypeIDComp].Controls[0] as RadComboBox).Enabled = true;
                    //(varGridEditableItem[pconst_grdItemInformation_StockStatusIDComp].Controls[0] as RadComboBox).Enabled = true;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox));

                    //if ((varGridEditableItem[pconst_grdItemInformation_StockSubTypeIDComp].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || (varGridEditableItem[pconst_grdItemInformation_StockSubTypeIDComp].Controls[0] as RadComboBox).SelectedValue == "")
                    //{
                    //    (varGridEditableItem[pconst_grdItemInformation_StockSubTypeIDComp].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemRequest, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stocktype_stocksubtype_mapping);
                    //}
                    //if ((varGridEditableItem[pconst_grdItemInformation_StockStatusIDComp].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || (varGridEditableItem[pconst_grdItemInformation_StockStatusIDComp].Controls[0] as RadComboBox).SelectedValue == "")
                    //{
                    //    (varGridEditableItem[pconst_grdItemInformation_StockStatusIDComp].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemRequest, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stockstatus);
                    //}
                    //if ((varGridEditableItem[pconst_grdItemInformation_StockTypeIDComp].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || (varGridEditableItem[pconst_grdItemInformation_StockTypeIDComp].Controls[0] as RadComboBox).SelectedValue == "")
                    //{
                    //    (varGridEditableItem[pconst_grdItemInformation_StockTypeIDComp].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemRequest, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stocktype);
                    //}
                }
                else
                {
                    //grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName = pconst_grdItemInformation_StockStatusID;
                    //grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockSubTypeID].UniqueName = pconst_grdItemInformation_StockSubTypeID;
                    //grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockTypeID].UniqueName = pconst_grdItemInformation_StockTypeID;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName = pconst_grdItemInformation_ItemID;
                    (varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = "";

                    //(varGridEditableItem[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    //(varGridEditableItem[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    //(varGridEditableItem[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                    (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = true;
                    (varGridEditableItem[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).ReadOnly = true;

                    //(varGridEditableItem[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).Enabled = false;
                    //(varGridEditableItem[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).Enabled = false;
                    //(varGridEditableItem[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).Enabled = false;
                    (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                    {//Arabic
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = pconst_grdItemInformation_Item;
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName = pconst_grdItemInformation_Item1Comp;


                        (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[pconst_grdItemInformation_Item1Comp].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).ReadOnly = false;
                        (varGridEditableItem[pconst_grdItemInformation_Item1Comp].Controls[0] as TextBox).ReadOnly = false;
                        (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                        (varGridEditableItem[pconst_grdItemInformation_Item1Comp].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox));
                    }
                    else
                    {
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = pconst_grdItemInformation_ItemComp;
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName = pconst_grdItemInformation_Item1;

                        (varGridEditableItem[pconst_grdItemInformation_ItemComp].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[pconst_grdItemInformation_Item1].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[pconst_grdItemInformation_ItemComp].Controls[0] as TextBox).ReadOnly = false;
                        (varGridEditableItem[pconst_grdItemInformation_Item1].Controls[0] as TextBox).ReadOnly = false;
                        (varGridEditableItem[pconst_grdItemInformation_ItemComp].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                        (varGridEditableItem[pconst_grdItemInformation_Item1].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ItemComp].Controls[0] as TextBox));
                    }

                }
            }
            else
            {
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName = pconst_grdItemInformation_ItemID;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = pconst_grdItemInformation_Item;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName = pconst_grdItemInformation_Item1;
                //grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName = pconst_grdItemInformation_StockStatusID;
                //grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockSubTypeID].UniqueName = pconst_grdItemInformation_StockSubTypeID;
                //grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockTypeID].UniqueName = pconst_grdItemInformation_StockTypeID;

                (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = true;
                (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).ReadOnly = true;
                (varGridEditableItem[pconst_grdItemInformation_Item1].Controls[0] as TextBox).ReadOnly = true;
                //(varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).ReadOnly = true;
                (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (varGridEditableItem[pconst_grdItemInformation_Item1].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                //(varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_Item1].Controls[0] as TextBox).Text = "";

                (varGridEditableItem[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).ReadOnly = false;

                //(varGridEditableItem[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).SelectedValue = "";
                //(varGridEditableItem[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue = "";
                //(varGridEditableItem[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue = "";
                //(varGridEditableItem[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).Enabled = false;
                //(varGridEditableItem[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).Enabled = false;
                //(varGridEditableItem[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).Enabled = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox));
            }















            //GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;
            //BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            //objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //if ((sender as RadComboBox).SelectedValue != "" && (sender as RadComboBox).SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            //{
            //    if (Convert.ToByte((sender as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
            //    {
            //        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName = pconst_grdItemInformation_ItemIDComp;
            //        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = pconst_grdItemInformation_Item;
            //        (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = false;
            //        if (objLogin_Information.MultiLanguageSupported == true)
            //        {
            //            (varGridEditableItem[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).ReadOnly = false;
            //            (varGridEditableItem[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).ReadOnly = true;
            //        }
            //        else
            //        {
            //            (varGridEditableItem[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).ReadOnly = true;
            //            (varGridEditableItem[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).ReadOnly = false;

            //        }
            //        (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).Text = "";
            //        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].HeaderStyle.Font.Bold = false;
            //        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemCode].HeaderStyle.Font.Bold = true;
            //        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_PriceListCode].HeaderStyle.Font.Bold = false;

            //        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockSubTypeID].UniqueName = pconst_grdItemInformation_StockSubTypeIDComp;
            //        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName = pconst_grdItemInformation_StockStatusIDComp;
            //        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockSubTypeID].HeaderStyle.Font.Bold = true;
            //        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].HeaderStyle.Font.Bold = true;
            //        (varGridEditableItem[pconst_grdItemInformation_StockSubTypeIDComp].Controls[0] as RadComboBox).Enabled = true;
            //        (varGridEditableItem[pconst_grdItemInformation_StockStatusIDComp].Controls[0] as RadComboBox).Enabled = true;
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox));

            //    }
            //    else
            //    {
            //        //grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_PriceListID].UniqueName = pconst_grdItemInformation_PriceListID;
            //        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName = pconst_grdItemInformation_ItemID;
            //        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = pconst_grdItemInformation_ItemComp;
            //        (varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text = "";
            //        (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = "";
            //        (varGridEditableItem[pconst_grdItemInformation_ItemComp].Controls[0] as TextBox).Text = "";
            //        (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = true;
            //        (varGridEditableItem[pconst_grdItemInformation_ItemComp].Controls[0] as TextBox).ReadOnly = false;
            //        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].HeaderStyle.Font.Bold = true;
            //        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemCode].HeaderStyle.Font.Bold = false;
            //        (varGridEditableItem[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text = "";
            //        (varGridEditableItem[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Text = "";
            //        (varGridEditableItem[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).Text = "";
            //        (varGridEditableItem[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).ReadOnly = true;
            //        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_PriceListCode].HeaderStyle.Font.Bold = false;
            //        (varGridEditableItem[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).ReadOnly = true;
            //        (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Attributes.Remove("onkeydown");
            //        (varGridEditableItem[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Attributes.Remove("onkeydown");
            //        (varGridEditableItem[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).Attributes.Remove("onkeydown");
            //        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockSubTypeID].UniqueName = pconst_grdItemInformation_StockSubTypeID;
            //        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName = pconst_grdItemInformation_StockStatusID;

            //        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockSubTypeID].HeaderStyle.Font.Bold = false;
            //        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].HeaderStyle.Font.Bold = false;
            //        (varGridEditableItem[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).Enabled = false;
            //        (varGridEditableItem[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).Enabled = false;
            //        (varGridEditableItem[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            //        (varGridEditableItem[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ItemComp].Controls[0] as TextBox));
            //    }
            //}
            //else
            //{
            //    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName = pconst_grdItemInformation_ItemID;
            //    //grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_PriceListID].UniqueName = pconst_grdItemInformation_PriceListID;
            //    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = pconst_grdItemInformation_Item;
            //    (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = true;
            //    (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).ReadOnly = true;
            //    (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = "";
            //    (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).Text = "";
            //    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].HeaderStyle.Font.Bold = false;
            //    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemCode].HeaderStyle.Font.Bold = false;
            //    (varGridEditableItem[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).ReadOnly = true;
            //    (varGridEditableItem[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).ReadOnly = true;
            //    (varGridEditableItem[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Text = "";
            //    (varGridEditableItem[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).Text = "";
            //    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_PriceList].HeaderStyle.Font.Bold = false;
            //    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_PriceListCode].HeaderStyle.Font.Bold = false;
            //    (varGridEditableItem[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).Attributes.Remove("onkeydown");
            //    (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Attributes.Remove("onkeydown");
            //    (varGridEditableItem[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Attributes.Remove("onkeydown");
            //    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockSubTypeID].UniqueName = pconst_grdItemInformation_StockSubTypeIDComp;
            //    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName = pconst_grdItemInformation_StockStatusIDComp;

            //    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockSubTypeID].HeaderStyle.Font.Bold = false;
            //    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].HeaderStyle.Font.Bold = false;
            //    (varGridEditableItem[pconst_grdItemInformation_StockSubTypeIDComp].Controls[0] as RadComboBox).Enabled = false;
            //    (varGridEditableItem[pconst_grdItemInformation_StockStatusIDComp].Controls[0] as RadComboBox).Enabled = false;

            //    (varGridEditableItem[pconst_grdItemInformation_StockSubTypeIDComp].Controls[0] as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            //    (varGridEditableItem[pconst_grdItemInformation_StockStatusIDComp].Controls[0] as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ItemNatureID_Comp].Controls[0] as RadComboBox));
            //}
        }

        //protected void cmbStockType_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;
        //    BL_Common.Grid_Common_Function.Set_StockSubType(varGridEditableItem, Convert.ToByte((varGridEditableItem[pconst_grdItemInformation_StockTypeIDComp].Controls[0] as RadComboBox).SelectedValue), pconst_grdItemInformation_StockSubTypeIDComp);
        //    (varGridEditableItem[pconst_grdItemInformation_StockSubTypeIDComp].Controls[0] as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, varGridEditableItem[pconst_grdItemInformation_StockSubTypeIDComp].Controls[0] as RadComboBox);
        //}

        private void ItemNature_Changed()
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
            GridEditableItem item = (GridEditableItem)e1.Item;

            if (Convert.ToByte((item[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
            {
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName = pconst_grdItemInformation_ItemIDComp;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = pconst_grdItemInformation_Item;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName = pconst_grdItemInformation_Item1;
                //grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName = pconst_grdItemInformation_StockStatusIDComp;
                //grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockSubTypeID].UniqueName = pconst_grdItemInformation_StockSubTypeIDComp;
                //grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockTypeID].UniqueName = pconst_grdItemInformation_StockTypeIDComp;


                (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = false;
                //(item[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_Item].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_Item1].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                (item[pconst_grdItemInformation_Item].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdItemInformation_Item1].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                //(item[pconst_grdItemInformation_StockSubTypeIDComp].Controls[0] as RadComboBox).Enabled = true;
                //(item[pconst_grdItemInformation_StockTypeIDComp].Controls[0] as RadComboBox).Enabled = true;
                //(item[pconst_grdItemInformation_StockStatusIDComp].Controls[0] as RadComboBox).Enabled = true;

                //if ((item[pconst_grdItemInformation_StockSubTypeIDComp].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || (item[pconst_grdItemInformation_StockSubTypeIDComp].Controls[0] as RadComboBox).SelectedValue == "")
                //{
                //    (item[pconst_grdItemInformation_StockSubTypeIDComp].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemRequest, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stocktype_stocksubtype_mapping);
                //}
                //if ((item[pconst_grdItemInformation_StockStatusIDComp].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || (item[pconst_grdItemInformation_StockStatusIDComp].Controls[0] as RadComboBox).SelectedValue == "")
                //{
                //    (item[pconst_grdItemInformation_StockStatusIDComp].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemRequest, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stockstatus);
                //}
                //if ((item[pconst_grdItemInformation_StockTypeIDComp].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || (item[pconst_grdItemInformation_StockTypeIDComp].Controls[0] as RadComboBox).SelectedValue == "")
                //{
                //    (item[pconst_grdItemInformation_StockTypeIDComp].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemRequest, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stocktype);
                //}
                //BL_Common.Grid_Common_Function.Set_StockSubType(item, Convert.ToByte((item[pconst_grdItemInformation_StockTypeIDComp].Controls[0] as RadComboBox).SelectedValue), pconst_grdItemInformation_StockSubTypeIDComp);


            }
            else if (Convert.ToByte((item[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.ADHOC))
            {
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName = pconst_grdItemInformation_ItemID;
                //grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName = pconst_grdItemInformation_StockStatusID;
                //grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockSubTypeID].UniqueName = pconst_grdItemInformation_StockSubTypeID;
                //grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockTypeID].UniqueName = pconst_grdItemInformation_StockTypeID;

                if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                {//Arabic
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = pconst_grdItemInformation_Item;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName = pconst_grdItemInformation_Item1Comp;

                    (item[pconst_grdItemInformation_Item].Controls[0] as TextBox).ReadOnly = false;
                    (item[pconst_grdItemInformation_Item1Comp].Controls[0] as TextBox).ReadOnly = false;
                    (item[pconst_grdItemInformation_Item].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                    (item[pconst_grdItemInformation_Item1Comp].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                }
                else
                {
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = pconst_grdItemInformation_ItemComp;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName = pconst_grdItemInformation_Item1;

                    (item[pconst_grdItemInformation_ItemComp].Controls[0] as TextBox).ReadOnly = false;
                    (item[pconst_grdItemInformation_Item1].Controls[0] as TextBox).ReadOnly = false;
                    (item[pconst_grdItemInformation_ItemComp].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                    (item[pconst_grdItemInformation_Item1].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                }

                (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                //(item[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).Enabled = false;
                //(item[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).Enabled = false;
                //(item[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).Enabled = false;

            }
            else
            {
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName = pconst_grdItemInformation_ItemID;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = pconst_grdItemInformation_Item;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = pconst_grdItemInformation_Item1;
                //grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName = pconst_grdItemInformation_StockStatusID;
                //grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockSubTypeID].UniqueName = pconst_grdItemInformation_StockSubTypeID;
                //grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockTypeID].UniqueName = pconst_grdItemInformation_StockTypeID;

                (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_Item].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_Item1].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdItemInformation_Item].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdItemInformation_Item1].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                //(item[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).Enabled = false;
                //(item[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).Enabled = false;
                //(item[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).Enabled = false;
            }


        }

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (varColumnUniqueName == pconst_grdItemInformation_ItemNatureID)
                {
                    ajxmngr.Alert((ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_ItemNatureID, false);
                }

                if (varColumnUniqueName == pconst_grdItemInformation_ItemIDComp)
                {
                    ajxmngr.Alert((ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_ItemCode, false);
                }
                if (varColumnUniqueName == pconst_grdItemInformation_ItemComp)
                {
                    ajxmngr.Alert((ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_Item1, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_ItemComp, false);
                    }
                }

                if (varColumnUniqueName == pconst_grdItemInformation_Item1Comp)
                {
                    ajxmngr.Alert((ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_Item1Comp, false);
                }

                if (varColumnUniqueName == pconst_grdItemInformation_UomID)
                {
                    ajxmngr.Alert((ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFive]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_Uom, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_UomCode, false);
                    }
                }
                if (varColumnUniqueName == pconst_grdItemInformation_Units)
                {
                    ajxmngr.Alert((ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_Units, false);
                }
                if (varColumnUniqueName == pconst_grdItemInformation_Rate)
                {
                    ajxmngr.Alert((ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirty]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_Rate, false);
                }
                //if (varColumnUniqueName == pconst_grdItemInformation_PriceListID)
                //{
                //    ajxmngr.Alert((ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyNine]["Description"].ToString());
                //    BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_PriceListCode, false);
                //}


                //if (varColumnUniqueName == pconst_grdItemInformation_StockSubTypeIDComp)
                //{
                //    ajxmngr.Alert((ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix]["Description"].ToString());
                //    BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_StockSubTypeIDComp, false);
                //}
                //if (varColumnUniqueName == pconst_grdItemInformation_StockStatusIDComp)
                //{
                //    ajxmngr.Alert((ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven]["Description"].ToString());
                //    BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_StockStatusIDComp, false);
                //}

                //if (varColumnUniqueName == pconst_grdItemInformation_CustomerBranchIDComp)
                //{
                //    ajxmngr.Alert((ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne]["Description"].ToString());
                //    if (objLogin_Information.MultiLanguageSupported == true)
                //    {
                //        BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_CustomerBranchCode, false);
                //    }
                //    else
                //    {
                //        BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_CustomerBranch, false);
                //    }
                //}

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                throw ex;
            }
        }

        //multilanguage
        //Grid New Code

        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["SD_TDropshipSaleOrderDetail_Dataset"];
                    Session["SD_TDropshipSaleOrderDetail_Dataset"] = (Session["SD_TDropshipSaleOrderDetail_Dataset"] as DataSet).Copy();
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


                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                DataSet_Row[pconst_grdItemInformation_Delete] = false;
                                DataSet_Row[pconst_grdItemInformation_DropShipSaleOrderDetailID] = 0;
                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                                Session["SD_TDropshipSaleOrderDetail_Dataset"] = SQL_MyDataSet_Detail_Information;
                                grdItemInformation.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {

                                DataSet_Row[pconst_grdItemInformation_Edit] = true;
                                Session["SD_TDropshipSaleOrderDetail_Dataset"] = SQL_MyDataSet_Detail_Information;
                            }

                            if (grdItemInformation.MasterTableView.CommandItemDisplay == GridCommandItemDisplay.Top)
                            {
                                if (cmbRefDocType.SelectedValue == "" || cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                {
                                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdItemInformation.Items.Count + " );", true);
                                }
                            }
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["SD_TDropshipSaleOrderDetail_Dataset"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdItemInformation_Delete] = !Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdItemInformation_Delete]);
                    Session["SD_TDropshipSaleOrderDetail_Dataset"] = SQL_MyDataSet_Detail_Information;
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

        protected void txtPayTermCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MPayTerm, txtPayTermCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPayTermCode.ID, out My_DataRow, 0, 0, txtPayTermCode.Text.Trim(), Convert.ToByte(cmbCurrency.SelectedValue), BL_Common.Common.Enum_Common_Status.Activate, false, true, false, true, BL_Common.Common.Enum_SituationID.None);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MPayTerm, txtPayTermCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPayTermCode.ID, out My_DataRow);
            hdfPaytermID.Value = My_DataRow["ID"].ToString();
            txtPayTermCode.Text = My_DataRow["Code"].ToString();
            txtPayTerm.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;

            Set_Focus_To_Next_Control(sender as Control);

        }
        private void currencyChange()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToByte(cmbCurrency.SelectedValue) == Convert.ToByte(objLogin_Information.LocalCurrencyID))
            {
                txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, BL_Common.Common.Const_Local_Exchange_Rate.ToString());
                txtExchangeRate.ReadOnly = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
            }
            else
            {
                txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToString(BL_Common.Form_Common_Method.Get_ExchangeRate(Convert.ToDateTime(dtpOrderDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpOrderDate.SelectedDate.ToString()))), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), Convert.ToByte(objLogin_Information.LocalCurrencyID))));
                txtExchangeRate.ReadOnly = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
            }
            //CalculateLocalAmount();
        }

        protected void txtCustomerCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


            if (((sender as Control).ID != btnrdwinClose.ID && (sender as Control).ID != imgbtnCustomer.ID) && (grdItemInformation.Items.Count > 0 || grdItemInformation.MasterTableView.IsItemInserted == true))
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_Customer"] = true;
                return;
            }
            else
            {
                if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                {
                    DataRow My_DataRow;
                    //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, txtCustomerCode.Text.Trim(), 0, 0, 0, 0, false, true, BL_Common.Common.Enum_SituationID.None);
                    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, txtCustomerCode.Text.Trim(), false, false, true, 0, 0, (byte)BL_Common.Common.Enum_Auto_sd_natureofbusiness.Trader_Sale);

                    hdfCustomerID.Value = My_DataRow["ID"].ToString();
                    txtCustomerCode.Text = My_DataRow["Code"].ToString();
                    txtCustomer.Text = My_DataRow["Description"].ToString();
                    hdfCustomerBranchID.Value = My_DataRow["BranchID"].ToString();
                    txtCustomerBranchCode.Text = My_DataRow["BranchCode"].ToString();
                    txtCustomerBranch.Text = My_DataRow["Branch"].ToString();
                    hdfPaytermID.Value = My_DataRow["PayTermID"].ToString();
                    txtPayTermCode.Text = My_DataRow["PayTermCode"].ToString();
                    txtPayTerm.Text = My_DataRow["PayTerm"].ToString();
                    cmbCurrency.SelectedValue = My_DataRow["CurrencyID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_DataRow["CurrencyID"].ToString();
                    hdfGroupTCDID.Value = My_DataRow["GroupTCDID"].ToString();
                    txtGroupTCDCode.Text = My_DataRow["GroupTCDCode"].ToString();
                    txtGroupTCD.Text = My_DataRow["GroupTCD"].ToString();
                    hdfPriceListID.Value = My_DataRow["ParentPriceListID"].ToString();
                    txtPriceList.Text = My_DataRow["ParentPriceListCode"].ToString();
                    txtPriceListDescription.Text = My_DataRow["ParentPriceListDescription"].ToString();
                    txtContactPerson.Text = My_DataRow["ContactPerson"].ToString();
                    //hdfCustomerID.Value = My_DataRow["ID"].ToString();
                    //txtCustomerCode.Text = My_DataRow["Code"].ToString();
                    //txtCustomer.Text = My_DataRow["Description"].ToString();

                    //ViewState["CustomerCode"] = txtCustomerCode.Text;

                    //if (My_DataRow["CurrencyID"].ToString() == "")
                    //{
                    //    cmbCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
                    //}
                    //else
                    //{
                    //    cmbCurrency.SelectedValue = My_DataRow["CurrencyID"].ToString();
                    //}
                    //currencyChange();

                    //hdfCustomerBranchID.Value = My_DataRow["CustomerBranchID"].ToString();
                    //txtCustomerBranchCode.Text = My_DataRow["CustomerBranchCode"].ToString();
                    //txtCustomerBranch.Text = My_DataRow["CustomerBranch"].ToString();

                    //if (Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value) != 0)
                    //{
                    //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, true, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info, txtCustomerBranchCode.Text.Trim(), false, true, txtCustomerBranchCode.ID, out My_DataRow, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value), txtCustomerBranchCode.Text.Trim(), Convert.ToDateTime(txtOrderDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   false, txtOrderDate.Text))), BL_Common.Common.Enum_SituationID.Two);

                    //    if (My_DataRow["PayTermID"].ToString() != "" && My_DataRow["PayTermID"].ToString() != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    //    {
                    //        hdfPaytermID.Value = My_DataRow["PayTermID"].ToString();
                    //        txtPayTermCode.Text = My_DataRow["ParentPayTermCode"].ToString();
                    //        txtPayTerm.Text = My_DataRow["ParentPayTerm"].ToString();
                    //        BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtPayTermCode.ID, (sender as Control).ID, true);
                    //    }

                    //    if (My_DataRow["ContactPerson"].ToString() != "")
                    //    {
                    //        txtContactPerson.Text = My_DataRow["ContactPerson"].ToString();
                    //        BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtContactPerson.ID, (sender as Control).ID, true);
                    //    }

                    //    if (My_DataRow["GroupTCDID"].ToString() != "" && My_DataRow["GroupTCDID"].ToString() != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    //    {
                    //        hdfGroupTCDID.Value = My_DataRow["GroupTCDID"].ToString();
                    //        txtGroupTCDCode.Text = My_DataRow["GroupTCDCode"].ToString();
                    //        txtGroupTCD.Text = My_DataRow["GroupTCD"].ToString();

                    //        BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtGroupTCDCode.ID, (sender as Control).ID, true);
                    //    }

                    //    if (My_DataRow["PriceListID"].ToString() != "" && My_DataRow["PriceListID"].ToString() != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    //    {
                    //        hdfPriceListID.Value = My_DataRow["PriceListID"].ToString();
                    //        txtPriceList.Text = My_DataRow["ParentPriceListCode"].ToString();
                    //        txtPriceListDescription.Text = My_DataRow["ParentPriceList"].ToString();

                    //        if (Convert.ToInt32(hdfPriceListID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPriceListID.Value) != 0)
                    //        {
                    //            txtPriceList.ReadOnly = true;
                    //            imgbtnPriceList.Enabled = false;
                    //        }
                    //        else
                    //        {
                    //            txtPriceList.ReadOnly = false;
                    //            imgbtnPriceList.Enabled = true;
                    //        }
                    //    }
                    //    else
                    //    {
                    //        txtPriceList.ReadOnly = false;
                    //        imgbtnPriceList.Enabled = true;
                    //    }

                    // BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtPriceList.ID, (sender as Control).ID, true);
                    // }
                    //else
                    // {
                    //  txtPriceList.ReadOnly = false;
                    //imgbtnPriceList.Enabled = true;

                    //BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtPriceList.ID, (sender as Control).ID, true);
                    // }

                    ViewState["ImageButtonClicked"] = false;
                    Set_Focus_To_Next_Control(sender as Control);
                }
                else
                {
                    txtCustomerCode.Text = "";
                    ajxmngr.Alert((ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                    Set_Cmb(cmbCurrency.SelectedValue);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
            }
        }

        protected void txtCustomerName_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, txtCustomerName.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerName.ID, out My_DataRow, objLogin_Information.LoginCompanyID, 0, 0, txtCustomerName.Text.Trim(), 0, 0, 0, 0, true, true, BL_Common.Common.Enum_SituationID.Two);
            txtCustomerName.Text = My_DataRow["CustomerName"].ToString();
            ViewState["CustomerName"] = txtCustomerName.Text.ToString();
            ViewState["ImageButtonClicked"] = false;
            if (txtCustomerName.Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayTermCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);

            }
        }
        protected void imgbtnCustomerName_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerName_TextChanged(sender, e);
        }

        protected void txtReferenceDocNo_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if ((Convert.ToBoolean(ViewState["ProperReference_GetDetail"]) == true) && grdItemInformation.Items.Count != 0)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_RefDocNo"] = true;
                return;
            }
            if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) == 0)
            {
                ajxmngr.Alert((ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
            else if (Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value) == 0)
            {
                ajxmngr.Alert((ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleOrganizationCode);
            }
            else if (Convert.ToInt32(hdfDistributionChannelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannelID.Value) == 0)
            {
                ajxmngr.Alert((ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDistributionChannelCode);
            }
            else
            {
                ViewState["ProperReference_GetDetail"] = false;
                DataRow My_DataRow;
                //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation, txtRefDocNo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNo.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value), Convert.ToInt32(hdfDistributionChannelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannelID.Value), 0, objLogin_Information.LoginReferenceID, BL_Common.Common.Enum_Common_Status.Authorize, txtRefDocNo.Text.Trim(), 0, BL_Common.Common.Enum_SituationID.None);
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation), txtRefDocNo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNo.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value), Convert.ToInt32(hdfSaleOrganizationID.Value), Convert.ToInt32(hdfDistributionChannelID.Value), 0, objLogin_Information.LoginReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtRefDocNo.Text.Trim(), 0, BL_Common.Common.Enum_SituationID.None);
                txtRefDocNo.Text = My_DataRow["Transactionnumber"].ToString();
                hdfRefDocID.Value = My_DataRow["ID"].ToString();
                hdfRefDocReferanceID.Value = My_DataRow["ReferenceID"].ToString();
                if (My_DataRow["TransactionDate"].ToString() != "")
                {
                    txtRefDocDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, My_DataRow["TransactionDate"].ToString());
                }
                else
                {
                    txtRefDocDate.Text = "";
                }
                //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbAmendmentNo, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.Common_Amendment, BL_Common.Common.Enum_ComboListType.Clt_Boundcode, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation, txtRefDocNo.Text.Trim(), (byte)BL_Common.Common.Enum_SituationID.None);

                ViewState["ImageButtonClicked"] = false;

                ViewState["RefDocNumber"] = txtRefDocNo.Text;
                if (hdfRefDocID.Value != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);

                }
            }
            ViewState["RefDocType"] = cmbRefDocType.SelectedValue;
            ViewState["RefDocNumber"] = txtRefDocNo.Text;
            ViewState["RefDocID"] = hdfRefDocID.Value;
            ViewState["RefDocReferenceID"] = hdfRefDocReferanceID.Value;
            ViewState["RefDocDate"] = txtRefDocDate.Text;
        }

        //<< 03-June-2011  Coding Part..
        protected void imgbtnOUCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
        }

        protected void imgbtnPayterm_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPayTermCode_TextChanged(sender, e);
        }

        protected void imgbtnSalesOrganization_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSalesOrganizationCode_TextChanged(sender, e);
        }

        protected void imgbtnDistributionChannel_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDistributionChannelCode_TextChanged(sender, e);
        }

        protected void imgbtnCustomer_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerCode_TextChanged(sender, e);
        }

        protected void imgbtnBranch_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtBranchCode_TextChanged(sender, e);
        }

        protected void imgbtnGroupTCD_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtGroupTCDCode_TextChanged(sender, e);
        }

        protected void imgbtnOrderTypeCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrderTypeCode_TextChanged(sender, e);
        }

        protected void imgbtnRefDocNuo_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtReferenceDocNo_TextChanged(sender, e);
        }

        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (grdItemInformation.Items.Count > 0 || grdItemInformation.MasterTableView.IsItemInserted == true)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_OU"] = true;
                return;
            }
            else
            {
                DataRow My_DataRow;
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtOrganizationUnitCode.Text.Trim());
                //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow);
                hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
                txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
                txtOrganizationUnit.Text = My_DataRow["Description"].ToString();
                hdfOUCalendarStartingDate.Value = My_DataRow["OUCalendarStartingDate"].ToString();

                ViewState["ImageButtonClicked"] = false;

                if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                {

                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, txtSaleOrganizationCode.Text.Trim(), false, true, txtSaleOrganizationCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, "", false, true, BL_Common.Common.Enum_SituationID.None);
                        hdfSaleOrganizationID.Value = My_DataRow["ID"].ToString();
                        txtSaleOrganizationCode.Text = My_DataRow["Code"].ToString();
                        txtSaleOrganization.Text = My_DataRow["Description"].ToString();
                        hdfDistributionChannelID.Value = My_DataRow["DistributionChannelID"].ToString();
                        txtDistributionChannelCode.Text = My_DataRow["DistributionChannelCode"].ToString();
                        txtDistributionChannel.Text = My_DataRow["DistributionChannel"].ToString();
                    }
                    else
                    {
                        txtNumberingSystem.Text = "";
                    }
                    Set_Numbering_System_ViewState();
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                    cmbNumberingSystem.Items.Clear();
                    cmbNumberingSystem.SelectedValue = "";
                    txtNumberingSystem.Text = "";
                    hdfSaleOrganizationID.Value = "";
                    txtSaleOrganizationCode.Text = "";
                    txtSaleOrganization.Text = "";
                    hdfCustomerID.Value = "";
                    txtCustomerCode.Text = "";
                    txtCustomer.Text = "";
                }

                ViewState["Remember_OU"] = txtOrganizationUnitCode.Text;
                ViewState["Remember_SO"] = txtSaleOrganizationCode.Text;
                ViewState["Remember_DC"] = txtDistributionChannelCode.Text;
            }
        }

        protected void txtSalesOrganizationCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
            {
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, txtSaleOrganizationCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSaleOrganizationCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, txtSaleOrganizationCode.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);
                hdfSaleOrganizationID.Value = My_DataRow["ID"].ToString();
                txtSaleOrganizationCode.Text = My_DataRow["Code"].ToString();
                txtSaleOrganization.Text = My_DataRow["Description"].ToString();
                hdfDistributionChannelID.Value = My_DataRow["DistributionChannelID"].ToString();
                txtDistributionChannelCode.Text = My_DataRow["DistributionChannelCode"].ToString();
                txtDistributionChannel.Text = My_DataRow["DistributionChannel"].ToString();
                ViewState["ImageButtonClicked"] = false;
                ViewState["Remember_SO"] = txtSaleOrganizationCode.Text;
                ViewState["Remember_DC"] = txtDistributionChannelCode.Text;
                Set_Focus_To_Next_Control(sender as Control);
            }
            else
            {
                txtSaleOrganizationCode.Text = "";
                ajxmngr.Alert((ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }


        }

        protected void cmbCurrency_SelectedIndexChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (cmbCurrency.SelectedValue == objLogin_Information.LocalCurrencyID.ToString())
            {
                txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, BL_Common.Common.Const_Local_Exchange_Rate.ToString());
                txtExchangeRate.ReadOnly = true;
            }
            else
            {
                //txtExchangeRate.Text = "";
                //txtExchangeRate.ReadOnly = false;

                txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToString(BL_Common.Form_Common_Method.Get_ExchangeRate(Convert.ToDateTime(dtpOrderDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpOrderDate.SelectedDate.ToString()))), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), Convert.ToByte(objLogin_Information.LocalCurrencyID))));
                txtExchangeRate.ReadOnly = false;
            }
        }

        protected void txtDistributionChannelCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value) != 0)
            {
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MDistributionChannel, txtDistributionChannelCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDistributionChannelCode.ID, out My_DataRow, txtDistributionChannelCode.Text.Trim(), 0, Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value), BL_Common.Common.Enum_SituationID.None);
                hdfDistributionChannelID.Value = My_DataRow["ID"].ToString();
                txtDistributionChannelCode.Text = My_DataRow["Code"].ToString();
                txtDistributionChannel.Text = My_DataRow["Description"].ToString();
                ViewState["ImageButtonClicked"] = false;
                ViewState["Remember_DC"] = txtDistributionChannelCode.Text;
                Set_Focus_To_Next_Control(sender as Control);
            }
            else
            {
                ajxmngr.Alert((ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleOrganizationCode);
            }

        }

        protected void txtBranchCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value) != 0)
            {
                DataRow My_DataRow;
                //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info, txtCustomerBranchCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerBranchCode.ID, out My_DataRow, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), 0, txtCustomerBranchCode.Text.Trim(), Convert.ToDateTime(txtOrderDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtOrderDate.Text))), BL_Common.Common.Enum_SituationID.None);
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, txtCustomerBranchCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerBranchCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), 0, "", txtCustomerBranchCode.Text.Trim(), 0, false, 0, true);
                hdfCustomerBranchID.Value = My_DataRow["ID"].ToString();
                txtCustomerBranchCode.Text = My_DataRow["Code"].ToString();
                txtCustomerBranch.Text = My_DataRow["Description"].ToString();
                hdfPaytermID.Value = My_DataRow["PayTermID"].ToString();
                txtPayTermCode.Text = My_DataRow["PayTermCode"].ToString();
                txtPayTerm.Text = My_DataRow["PayTerm"].ToString();
                cmbCurrency.SelectedValue = My_DataRow["CurrencyID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_DataRow["CurrencyID"].ToString();
                hdfGroupTCDID.Value = My_DataRow["GroupTCDID"].ToString();
                txtGroupTCDCode.Text = My_DataRow["GroupTCDCode"].ToString();
                txtGroupTCD.Text = My_DataRow["GroupTCD"].ToString();
                hdfPriceListID.Value = My_DataRow["ParentPriceListID"].ToString();
                txtPriceList.Text = My_DataRow["ParentPriceListCode"].ToString();
                txtPriceListDescription.Text = My_DataRow["ParentPriceListDescription"].ToString();

                if (Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value) != 0)
                {
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, true, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info, txtCustomerBranchCode.Text.Trim(), false, true, txtCustomerBranchCode.ID, out My_DataRow, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value), txtCustomerBranchCode.Text.Trim(), Convert.ToDateTime(dtpOrderDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpOrderDate.SelectedDate.ToString()))), BL_Common.Common.Enum_SituationID.Two);

                    if (My_DataRow["PayTermID"].ToString() != "" && My_DataRow["PayTermID"].ToString() != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        hdfPaytermID.Value = My_DataRow["PayTermID"].ToString();
                        txtPayTermCode.Text = My_DataRow["ParentPayTermCode"].ToString();
                        txtPayTerm.Text = My_DataRow["ParentPayTerm"].ToString();
                        BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtPayTermCode.ID, (sender as Control).ID, true);
                    }

                    if (My_DataRow["CurrencyID"].ToString() != "" && My_DataRow["CurrencyID"].ToString() != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        cmbCurrency.SelectedValue = My_DataRow["CurrencyID"].ToString();
                        currencyChange();
                        BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, cmbCurrency.ID, (sender as Control).ID, true);
                    }

                    if (My_DataRow["ContactPerson"].ToString() != "")
                    {
                        txtContactPerson.Text = My_DataRow["ContactPerson"].ToString();
                        BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtContactPerson.ID, (sender as Control).ID, true);
                    }

                    if (My_DataRow["GroupTCDID"].ToString() != "" && My_DataRow["GroupTCDID"].ToString() != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        hdfGroupTCDID.Value = My_DataRow["GroupTCDID"].ToString();
                        txtGroupTCDCode.Text = My_DataRow["GroupTCDCode"].ToString();
                        txtGroupTCD.Text = My_DataRow["GroupTCD"].ToString();

                        BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtGroupTCDCode.ID, (sender as Control).ID, true);
                    }

                    if (My_DataRow["PriceListID"].ToString() != "" && My_DataRow["PriceListID"].ToString() != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        hdfPriceListID.Value = My_DataRow["PriceListID"].ToString();
                        txtPriceList.Text = My_DataRow["ParentPriceListCode"].ToString();
                        txtPriceListDescription.Text = My_DataRow["ParentPriceList"].ToString();

                        if (Convert.ToInt32(hdfPriceListID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPriceListID.Value) != 0)
                        {
                            txtPriceList.ReadOnly = true;
                            imgbtnPriceList.Enabled = false;
                        }
                        else
                        {
                            txtPriceList.ReadOnly = false;
                            imgbtnPriceList.Enabled = true;
                        }
                    }
                    else
                    {
                        txtPriceList.ReadOnly = false;
                        imgbtnPriceList.Enabled = true;
                    }

                    BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, imgbtnPriceList.ID, (sender as Control).ID, true);
                }
                else
                {
                    txtPriceList.ReadOnly = false;
                    imgbtnPriceList.Enabled = true;

                    BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, imgbtnPriceList.ID, (sender as Control).ID, true);
                }
                Set_Focus_To_Next_Control(sender as Control);
                ViewState["ImageButtonClicked"] = false;
            }
            else
            {
                txtCustomerBranchCode.Text = "";
                ajxmngr.Alert((ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }

            ViewState["ImageButtonClicked"] = false;
            Set_Focus_To_Next_Control(sender as Control);
        }

        protected void txtOrderTypeCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtOrderTypeCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrderTypeCode.ID, out My_DataRow, 0, BL_Common.Common.Enum_SoftwareSubComponent.UDT_DropShip_SaleOrder_OrderType, txtOrderTypeCode.Text.Trim(), false, false, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
            hdfOrderTypeID.Value = My_DataRow["ID"].ToString();
            txtOrderTypeCode.Text = My_DataRow["Code"].ToString();
            txtOrderType.Text = My_DataRow["Description"].ToString();
            if (txtOrderTypeCode.Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
            }
            else
            {

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrderTypeCode);
            }


        }

        protected void txtGroupTCDCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtGroupTCDCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtGroupTCDCode.ID, out My_DataRow, 0, txtGroupTCDCode.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtGroupTCDCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtGroupTCDCode.ID, out My_DataRow);
            hdfGroupTCDID.Value = My_DataRow["ID"].ToString();
            txtGroupTCDCode.Text = My_DataRow["Code"].ToString();
            txtGroupTCD.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;

            if (hdfGroupTCDID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayTermCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCDCode);
            }

        }

        protected void txtGroupTCD_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;

            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_GroupTCDCode.ToString()), out My_DataRow);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_GroupTCDCode.ToString()), out My_DataRow);
            (varGridEditableItem[pconst_grdItemInformation_GroupTCDID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_GroupTCDCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_GroupTCD].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            hdfSearchComponent.Value = "";
        }

        protected void txtItem_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;

            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow,
            //  objLogin_Information.LoginCompanyID, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, (sender as TextBox).Text.Trim(), false, true, 0, 0, BL_Common.Common.Enum_SituationID.Three);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow,
                objLogin_Information.LoginCompanyID, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value), Convert.ToInt32(hdfDistributionChannelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannelID.Value), 0, 0, (sender as TextBox).Text.Trim(), false, true, 0, 0, 0, BL_Common.Common.Enum_SituationID.Three);
            ViewState["SearchComponentButtonClicked"] = false;
            (varGridEditableItem[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            (varGridEditableItem[pconst_grdItemInformation_UomID].Controls[0] as RadNumericTextBox).Text = My_DataRow["SalesUOMID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_UomCode].Controls[0] as TextBox).Text = My_DataRow["SalesUOMCode"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_Uom].Controls[0] as TextBox).Text = My_DataRow["SalesUOM"].ToString();

            //(varGridEditableItem[pconst_grdItemInformation_ClassManagementID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ClassManagementID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["DecimalAllowed"].ToString() == "" ? "false" : My_DataRow["DecimalAllowed"].ToString());
            (varGridEditableItem[pconst_grdItemInformation_Cost].Controls[0] as RadNumericTextBox).Text = My_DataRow["StandardCost"].ToString();

            BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, varGridEditableItem, Convert.ToBoolean((varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked), pconst_grdItemInformation_Units, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);

            //if ((varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked == true)
            //{
            //    (varGridEditableItem[pconst_grdItemInformation_Units].Controls[0] as TextBox).NumberFormat.DecimalDigits = 2;
            //    (varGridEditableItem[pconst_grdItemInformation_Units].Controls[0] as TextBox).NumberFormat.AllowRounding = false;
            //}
            //else
            //{
            //    (varGridEditableItem[pconst_grdItemInformation_Units].Controls[0] as TextBox).NumberFormat.DecimalDigits = 0;
            //    (varGridEditableItem[pconst_grdItemInformation_Units].Controls[0] as TextBox).NumberFormat.AllowRounding = true;
            //}



            if ((varGridEditableItem[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text == "")
            {
                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varGridEditableItem.ItemIndex, pconst_grdItemInformation_ItemCode, false);
            }
            else
            {
                if (((varGridEditableItem)[pconst_grdItemInformation_UomID].Controls[0] as RadNumericTextBox).Text == "")
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem)[pconst_grdItemInformation_UomCode].Controls[0] as TextBox);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem)[pconst_grdItemInformation_Uom].Controls[0] as TextBox);
                    }
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem)[pconst_grdItemInformation_Units].Controls[0] as TextBox);
                }
                BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session, grdItemInformation, (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemCode].UniqueName].Controls[0] as TextBox).Text, (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).Text);
            }








            //BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            //objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            //DataRow My_DataRow;
            //System.Text.StringBuilder strModalWin = new System.Text.StringBuilder();
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfDistributionChannelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannelID.Value), 0, (sender as TextBox).Text, false, true, Convert.ToByte(BL_Common.Common.Enum_SituationID.Three));

            //(varGridEditableItem[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            //(varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            //(varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            //(varGridEditableItem[pconst_grdItemInformation_UOMIDComp].Controls[0] as RadNumericTextBox).Text = My_DataRow["SalesUOMID"].ToString();
            //(varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).Text = My_DataRow["SalesUOMCode"].ToString();
            //(varGridEditableItem[pconst_grdItemInformation_UOM].Controls[0] as TextBox).Text = My_DataRow["SalesUOM"].ToString();

            //(varGridEditableItem[pconst_grdItemInformation_StandardCost].Controls[0] as RadNumericTextBox).Text = My_DataRow["StandardCost"].ToString();
            //(varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["DecimalAllowed"].ToString() == "" ? false.ToString() : My_DataRow["DecimalAllowed"].ToString());
            //if ((varGridEditableItem[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text == "")
            //{
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox));
            //}
            //else
            //{
            //    (varGridEditableItem[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text = "";
            //    (varGridEditableItem[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Text = "";
            //    (varGridEditableItem[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).Text = "";
            //    if ((varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked == true)
            //    {
            //        (varGridEditableItem[pconst_grdItemInformation_NetQuantity].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 2;
            //        (varGridEditableItem[pconst_grdItemInformation_NetQuantity].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = false;
            //    }
            //    else
            //    {
            //        (varGridEditableItem[pconst_grdItemInformation_NetQuantity].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 0;
            //        (varGridEditableItem[pconst_grdItemInformation_NetQuantity].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = true;
            //    }
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, objLogin_Information.MultiLanguageSupported == true ? (varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox) : (varGridEditableItem[pconst_grdItemInformation_UOM].Controls[0] as TextBox));
            //}
            //ViewState["SearchComponentButtonClicked"] = false;

        }

        protected void txtPriceList_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;

            int varItemID = 0;
            if ((grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName.Contains("#")) == true)
            {
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName = grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName.Remove(grdItemInformation.MasterTableView.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName.IndexOf("#"));
                varItemID = Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text);
            }
            //else
            //{
            //    varItemID = Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ItemID.Remove(pconst_grdItemInformation_ItemID.Length - 1)].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_ItemID.Remove(pconst_grdItemInformation_ItemID.Length - 1)].Controls[0] as RadNumericTextBox).Text);

            //}
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_PriceListCode.ToString()), out My_DataRow, 0, 0, (sender as TextBox).Text.ToString(), objLogin_Information.NullDate, varItemID, ((varGridEditableItem[pconst_grdItemInformation_UomID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_UomID].Controls[0] as RadNumericTextBox).Text), 0, 0, 0, false, true, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning,
                     (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList_QuickSearch, (sender as TextBox).Text.ToString(), false,
                     Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_PriceListCode.ToString()), out My_DataRow,
                     BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, (sender as TextBox).Text.ToString(), objLogin_Information.LocalCurrencyID, objLogin_Information.NullDate, 0, 0, BL_Common.Common.Enum_Auto_PP_PriceListType.Sales);


            (varGridEditableItem[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            if ((varGridEditableItem[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox));

            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as TextBox));
            }
            hdfSearchComponent.Value = "";
            ViewState["SearchComponentButtonClicked"] = false;
        }

        protected void txtUOM_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow; DataSet My_DataSet = new DataSet();

            if (Convert.ToByte((varGridEditableItem[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_UomCode.ToString()), out My_DataRow,
                    (sender as TextBox).Text.Trim(), ((varGridEditableItem[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text), false, true, BL_Common.Common.Enum_SituationID.None);
            }
            else
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_UomCode.ToString()), out My_DataRow,
                    (sender as TextBox).Text.Trim(), ((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text), false, true, BL_Common.Common.Enum_SituationID.None);
            }
            ViewState["SearchComponentButtonClicked"] = false;
            (varGridEditableItem[pconst_grdItemInformation_UomID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_UomCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_Uom].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["DecimalAllowed"].ToString() == "" ? "false" : My_DataRow["DecimalAllowed"].ToString());

            BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, varGridEditableItem, Convert.ToBoolean((varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked), pconst_grdItemInformation_Units, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);

            //if ((varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked == true)
            //{
            //    (varGridEditableItem[pconst_grdItemInformation_Units].Controls[0] as TextBox).NumberFormat.DecimalDigits = 2;
            //    (varGridEditableItem[pconst_grdItemInformation_Units].Controls[0] as TextBox).NumberFormat.AllowRounding = false;
            //}
            //else
            //{
            //    (varGridEditableItem[pconst_grdItemInformation_Units].Controls[0] as TextBox).NumberFormat.DecimalDigits = 0;
            //    (varGridEditableItem[pconst_grdItemInformation_Units].Controls[0] as TextBox).NumberFormat.AllowRounding = true;
            //}

            ViewState["SearchComponentButtonClicked"] = false;
            if (My_DataRow["ID"].ToString() == "")
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_UomCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Uom].Controls[0] as TextBox));
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Units].Controls[0] as TextBox));
            }
            hdfSearchComponent.Value = "";
        }

        protected void txtCustomerBranch_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_CustomerBranchCode.ToString()), out My_DataRow, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), 0, (sender as TextBox).Text.ToString(), objLogin_Information.NullDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
            (varGridEditableItem[pconst_grdItemInformation_CustomerBranchID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_CustomerBranchCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_CustomerBranch].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            if ((varGridEditableItem[pconst_grdItemInformation_CustomerBranchID].Controls[0] as RadNumericTextBox).Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, objLogin_Information.MultiLanguageSupported == true ? (varGridEditableItem[pconst_grdItemInformation_CustomerBranchCode].Controls[0] as TextBox) : (varGridEditableItem[pconst_grdItemInformation_CustomerBranch].Controls[0] as TextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
            }
            ViewState["ImageButtonClicked"] = false;
            hdfSearchComponent.Value = "";
        }

        protected void txtSalepersonCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Four, false, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtSalepersonCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSalepersonCode.ID, out My_DataRow);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtSalepersonCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSalepersonCode.ID, out My_DataRow);
            hdfSalePersonEmployeeID.Value = My_DataRow["ID"].ToString();
            txtSalepersonCode.Text = My_DataRow["Code"].ToString();
            txtSaleperson.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;

            if (hdfSalePersonEmployeeID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalepersonCode);
            }
        }

        protected void txtShortCloseReasonCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtShortCloseReasonCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtShortCloseReasonCode.ID, out My_DataRow, 0, BL_Common.Common.Enum_SoftwareSubComponent.UDT_DropShipSaleOrder_Short_Close_Reason, txtShortCloseReasonCode.Text.Trim(), true, true, BL_Common.Common.Enum_SituationID.None);
            hdfShortCloseReasonID.Value = My_DataRow["ID"].ToString();
            txtShortCloseReasonCode.Text = My_DataRow["Code"].ToString();
            txtShortCloseReason.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (hdfShortCloseReasonID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShortCloseReasonCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);

            }
        }

        protected void dtpOrderDate_SelectedDateChanged(object sender, EventArgs e)
        {
            if (dtpOrderDate.SelectedDate != null && dtpPricingDate.SelectedDate == null)
            {
                dtpPricingDate.SelectedDate = dtpOrderDate.SelectedDate;
            }
        }

        protected void imgbtnShortCloseReasonCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtShortCloseReasonCode_TextChanged(sender, e);
        }

        protected void imgbtnSaleperson_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSalepersonCode_TextChanged(sender, e);
        }

        private void SetCustomerTypeControls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
            {
                hdfCustomerID.Value = "";
                hdfCustomerBranchID.Value = "";
                lblCustomerCode.Font.Bold = false;
                //lblCustomerBranch.Font.Bold = false;
                txtCustomerCode.Text = "";
                txtCustomer.Text = "";
                txtCustomerBranchCode.Text = "";
                txtCustomerBranch.Text = "";
                txtCustomerCode.ReadOnly = true;
                //txtCustomer.Enabled = false;
                txtCustomerBranchCode.ReadOnly = true;
                //txtCustomerBranch.Enabled = false;
                imgbtnCustomer.Enabled = false;
                imgbtnCustomerBranch.Enabled = false;
                chkSameAsBillingAdd.Enabled = true;

                if (hdfRefDocID.Value != "" && hdfRefDocID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    txtCustomerName.ReadOnly = true;
                }
                else
                {
                    txtCustomerName.ReadOnly = false;
                }

                lblCustomerName.Font.Bold = true;
                rqfvCustomerCode.Enabled = false;
                //rqfvCustomerBranch.Enabled = false;
                rqfvCustomerName.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);

                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_CustomerBranchCode].Visible = false;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_CustomerBranch].Visible = false;
                cmbDeliveryAdd.Enabled = true;
                cmbBillingAddress.Enabled = true;

                //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbBillingAddress, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder, Convert.ToInt32(ViewState["DropShipSaleOrderID"]), Convert.ToInt32(ViewState["ReferenceID"]), false, true, false, true);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbBillingAddress, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder, Convert.ToInt32(ViewState["DropShipSaleOrderID"]), Convert.ToInt32(ViewState["ReferenceID"]), false, true, false, true);

                if (cmbBillingAddress.SelectedValue != "" && cmbBillingAddress.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    btnBillingAddressDetail.Attributes.Add("onclick", "Open_CommonAddressDetailWindow(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder) + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Address) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder) + "," + Convert.ToInt32(cmbBillingAddress.SelectedValue) + "," + Convert.ToInt32(ViewState["DropShipSaleOrderID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["DropShipSaleOrderID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]) + "," + 1 + "," + cmbCustomerType.SelectedValue + ",'" + (cmbBillingAddress.Items[cmbBillingAddress.SelectedIndex].FindControl("lblCode") as Label).Text.Trim() + "','" + (cmbBillingAddress.Items[cmbBillingAddress.SelectedIndex].FindControl("lblDescription") as Label).Text.Trim() + "')");
                    btnBillingAddressDetail.Enabled = true;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
                }
                else
                {
                    btnBillingAddressDetail.Enabled = false;
                    btnBillingAddressDetail.Attributes.Remove("onclick");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
                }

                // BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDeliveryAdd, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder, Convert.ToInt32(ViewState["SaleQuotationID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), false, true, false, true);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDeliveryAdd, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder, Convert.ToInt32(ViewState["DropShipSaleOrderID"]), Convert.ToInt32(ViewState["ReferenceID"]), false, true, false, true);

                if (cmbDeliveryAdd.SelectedValue != "" && cmbDeliveryAdd.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    btnDeliveryAddressDetail.Attributes.Add("onclick", "Open_CommonAddressDetailWindow(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder) + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Address) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder) + "," + Convert.ToInt32(cmbDeliveryAdd.SelectedValue) + "," + Convert.ToInt32(ViewState["DropShipSaleOrderID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["DropShipSaleOrderID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]) + "," + 2 + "," + cmbCustomerType.SelectedValue + ",'" + (cmbDeliveryAdd.Items[cmbDeliveryAdd.SelectedIndex].FindControl("lblCode") as Label).Text.Trim() + "','" + (cmbDeliveryAdd.Items[cmbDeliveryAdd.SelectedIndex].FindControl("lblDescription") as Label).Text.Trim() + "')");
                    btnDeliveryAddressDetail.Enabled = true;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
                }
                else
                {
                    btnDeliveryAddressDetail.Enabled = false;
                    btnDeliveryAddressDetail.Attributes.Remove("onclick");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
                }




            }
            else if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular))
            {
                lblCustomerCode.Font.Bold = true;
                //lblCustomerBranch.Font.Bold = true;

                if (hdfRefDocID.Value != "" && hdfRefDocID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    txtCustomerCode.ReadOnly = true;
                    //txtCustomer.Enabled = false;
                    txtCustomerBranchCode.ReadOnly = true;
                    //txtCustomerBranch.Enabled = false;
                    imgbtnCustomer.Enabled = false;
                    imgbtnCustomerBranch.Enabled = false;
                }
                else
                {
                    txtCustomerCode.ReadOnly = false;
                    //txtCustomer.Enabled = true;
                    txtCustomerBranchCode.ReadOnly = false;
                    //txtCustomerBranch.Enabled = true;
                    imgbtnCustomer.Enabled = true;
                    imgbtnCustomerBranch.Enabled = true;
                }
                txtCustomerName.Text = "";
                txtCustomerName.ReadOnly = true;
                lblCustomerName.Font.Bold = false;

                rqfvCustomerCode.Enabled = true;
                //rqfvCustomerBranch.Enabled = true;
                rqfvCustomerName.Enabled = false;
                cmbDeliveryAdd.Enabled = false;
                cmbBillingAddress.Enabled = false;
                cmbDeliveryAdd.Items.Clear();
                cmbBillingAddress.Items.Clear();
                btnBillingAddressDetail.Enabled = false;
                btnDeliveryAddressDetail.Enabled = false;
                chkSameAsBillingAdd.Enabled = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);

                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_CustomerBranchCode].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_CustomerBranch].Visible = true;
            }
            else
            {

                hdfCustomerID.Value = "";
                hdfCustomerBranchID.Value = "";
                txtCustomerCode.Text = "";
                txtCustomer.Text = "";
                txtCustomerBranchCode.Text = "";
                txtCustomerBranch.Text = "";
                txtCustomerCode.ReadOnly = true;
                //txtCustomer.Enabled = false;
                txtCustomerBranchCode.ReadOnly = true;
                //txtCustomerBranch.Enabled = false;
                imgbtnCustomer.Enabled = false;
                imgbtnCustomerBranch.Enabled = false;
                lblCustomerCode.Font.Bold = false;
                lblCustomerBranch.Font.Bold = false;

                txtCustomerName.Text = "";
                txtCustomerName.ReadOnly = true;
                lblCustomerName.Font.Bold = false;
                rqfvCustomerCode.Enabled = false;
                //rqfvCustomerBranch.Enabled = false;
                rqfvCustomerName.Enabled = false;
                cmbBillingAddress.Items.Clear();
                cmbDeliveryAdd.Items.Clear();
                cmbDeliveryAdd.Enabled = false;
                cmbBillingAddress.Enabled = false;
                btnBillingAddressDetail.Enabled = false;
                btnDeliveryAddressDetail.Enabled = false;
                chkSameAsBillingAdd.Enabled = false;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_CustomerBranchCode].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_CustomerBranch].Visible = true;
            }
            grdItemInformation.Rebind();
        }

        protected void txtOrderNumber_TextChanged(object sender, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["ImageButtonClicked"]) == true)
            {
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder, txtOrderNo.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrderNo.ID, out My_DataRow, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value), Convert.ToInt32(hdfDistributionChannelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannelID.Value), 0, Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue), 0, 0, "", txtOrderNo.Text.Trim(), BL_Common.Common.Enum_SituationID.One);
                ViewState["ImageButtonClicked"] = false;
                if (My_DataRow["Transactionnumber"].ToString() != "")
                {
                    txtOrderNo.Text = My_DataRow["Transactionnumber"].ToString();
                    ViewState["Search_From_TextChange"] = true;
                    btnSearch_Click(sender, e);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrderNo);
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpOrderDate);
            }
        }

        protected void imgbtnOrderNumber_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrderNumber_TextChanged(sender, e);
        }

        protected void cmbCustomerType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Convert.ToByte(cmbCustomerType.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time && (grdItemInformation.Items.Count > 0 || grdItemInformation.MasterTableView.IsItemInserted == true))
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_CustomerType"] = true;
                return;
            }
            else
            {
                ViewState["CustomerType"] = cmbCustomerType.SelectedValue;
                SetCustomerTypeControls();
                //SetCustomerControl();
            }

            Set_Focus_To_Next_Control(sender as Control);

        }

        protected void cmbRefDocumentType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (grdItemInformation.Items.Count != 0)
            {
                BL_Common.Error_Message.ShowConfirm((ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySeven]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_RefDocType"] = true;
                return;
            }

            if (cmbRefDocType.SelectedValue == Convert.ToString((Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation))))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation, txtRefDocNo, txtRefDocNo.ID, imgbtnRefDocNo.ID, "", 0, "");
                txtRefDocNo.ReadOnly = false;
                imgbtnRefDocNo.Enabled = true;
                lblRefDocNo.Font.Bold = true;
                //rqfvRefDocumentNo.Enabled = true;


                BL_Common.Grid_Common_Function.Clear_Grid(grdItemInformation);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                ViewState["RefDocType"] = cmbRefDocType.SelectedValue;
            }
            else
            {
                txtRefDocNo.ReadOnly = true;
                imgbtnRefDocNo.Enabled = false;
                lblRefDocNo.Font.Bold = false;
                //rqfvRefDocumentNo.Enabled = false;

                txtRefDocNo.Text = "";
                hdfRefDocID.Value = "";
                hdfRefDocReferanceID.Value = "";
                txtRefDocDate.Text = "";
                Setting_Related_To_Get_Detail("", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "");
                Set_Focus_To_Next_Control(cmbRefDocType);
            }
            ViewState["ProperReference_GetDetail"] = false;
            Set_Customer_And_Branch_Readonly();

        }

        protected void Setting_Related_To_Get_Detail(
            string varRefDocID, string varContactperson, string varCurrency, string varExchangeRate,
            string varOneTimeRegularID, string varOneTimeRegular,
            string varCustomerID, string varCustomerCode, string varCustomer, string varCustomerName,
            string varCustomerBranchID, string varCustomerBranchCode, string varCustomerBranchDesc,
            string varGroupTCDID, string varGroupTCDCode, string varGroupTCDDescription,
            string varPayTermID, string varPayTermCode, string varPayTerm, string varPriceListID, string varPriceListCode, string varPriceList)
        {
            if (Convert.ToInt32(varRefDocID == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varRefDocID) != 0)
            {
                txtContactPerson.Text = varContactperson;
                cmbCurrency.SelectedValue = varCurrency;
                txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, varExchangeRate);
                cmbCustomerType.SelectedValue = varOneTimeRegularID;
                cmbCurrency.Enabled = false;
                txtExchangeRate.ReadOnly = true;
                txtContactPerson.ReadOnly = true;

                if (varCustomerID != "")
                {
                    hdfCustomerID.Value = varCustomerID;
                    txtCustomerCode.Text = varCustomerCode;
                    txtCustomer.Text = varCustomer;
                    txtCustomerName.Text = varCustomerName;

                    hdfCustomerBranchID.Value = varCustomerBranchID;
                    txtCustomerBranchCode.Text = varCustomerBranchCode;
                    txtCustomerBranch.Text = varCustomerBranchDesc;

                    hdfGroupTCDID.Value = varGroupTCDID;
                    txtGroupTCDCode.Text = varGroupTCDCode;
                    txtGroupTCD.Text = varGroupTCDDescription;

                    hdfPaytermID.Value = varPayTermID;
                    txtPayTermCode.Text = varPayTermCode;
                    txtPayTerm.Text = varPayTerm;

                    hdfPriceListID.Value = varPriceListID;
                    txtPriceList.Text = varPriceListCode;
                    txtPriceListDescription.Text = varPriceList;

                    txtCustomerCode.ReadOnly = true;
                    imgbtnCustomer.Enabled = false;
                }
                else
                {
                    txtCustomerCode.ReadOnly = false;
                    imgbtnCustomer.Enabled = true;
                }
            }
            else
            {
                txtRefDocDate.Text = "";
                txtContactPerson.ReadOnly = false;
                cmbCurrency.Enabled = true;
                txtExchangeRate.ReadOnly = false;

                cmbCustomerType.Enabled = true;
                SetCustomerTypeControls();

                txtGroupTCDCode.ReadOnly = false;
                txtGroupTCD.ReadOnly = false;
                txtPayTermCode.ReadOnly = false;
                txtPayTerm.ReadOnly = false;

                txtContactPerson.Text = "";
                cmbCurrency.SelectedValue = "";
                txtExchangeRate.Text = "";

                hdfCustomerID.Value = "";
                txtCustomerCode.Text = "";
                txtCustomer.Text = "";
                txtCustomerName.Text = "";
                hdfCustomerBranchID.Value = "";
                txtCustomerBranchCode.Text = "";
                txtCustomerBranch.Text = "";
                hdfGroupTCDID.Value = "";
                txtGroupTCDCode.Text = "";
                txtGroupTCD.Text = "";
                hdfPaytermID.Value = "";
                txtPayTermCode.Text = "";
                txtPayTerm.Text = "";

                txtPriceList.Text = "";
                txtPriceListDescription.Text = "";
                hdfPriceListID.Value = "";
            }
        }

        #region Grid_Data_Replace_RefDoc_Wise

        protected void Grid_Data_Replace_RefDoc_Wise()
        {

            if (cmbRefDocType.SelectedValue == Convert.ToString((Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation))))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation, txtRefDocNo, txtRefDocNo.ID, imgbtnRefDocNo.ID, "", 0, "");

                txtRefDocNo.ReadOnly = false;
                //rqfvRefDocumentNo.Enabled = true;
                imgbtnRefDocNo.Enabled = true;
                lblRefDocNo.Font.Bold = true;
                //Set_Grid_Column_RefDocTypeWise();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                BL_Common.Grid_Common_Function.Clear_Grid(grdItemInformation);
            }
            else
            {
                //Set_Grid_Column_RefDocTypeWise();
                hdfRefDocID.Value = "";
                hdfRefDocReferanceID.Value = "";
                txtRefDocNo.Text = "";
                txtRefDocDate.Text = "";
                txtRefDocNo.ReadOnly = true;
                //rqfvRefDocumentNo.Enabled = false;
                imgbtnRefDocNo.Enabled = false;
                lblRefDocNo.Font.Bold = false;
                BL_Common.Grid_Common_Function.Clear_Grid(grdItemInformation);
                Set_Focus_To_Next_Control(cmbRefDocType);
            }
        }
        #endregion

        //protected void Set_MultiLanguage_Attribute()
        //{
        //    btnLanguage_Top.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder) + ",'" + ViewState["DropShipSaleOrderID"].ToString() + "','" + ViewState["ReferenceID"] + "',0,true,0)");
        //    btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder) + ",'" + ViewState["DropShipSaleOrderID"].ToString() + "','" + ViewState["ReferenceID"] + "',0,true,0)");
        //}

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            byte varSituationID = (byte)BL_Common.Common.Enum_SituationID.None;
            if (Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time)
            {
                varSituationID = (byte)BL_Common.Common.Enum_SituationID.One;
            }

            ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder) + ",'" + ViewState["DropShipSaleOrderID"].ToString() + "','" + ViewState["ReferenceID"] + "',0,true," + varSituationID + ")", true);
        }

        protected void Set_Focus_To_Next_Control(object sender)
        {
            if (sender == txtOrganizationUnitCode)
            {
                if (txtOrganizationUnitCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                else if (cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingSystem.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }
                else if (txtSaleOrganizationCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleOrganizationCode);
                }
                else if (txtDistributionChannelCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDistributionChannelCode);
                }

                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtOrderNo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrderNo);
                }
                else if (dtpOrderDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpOrderDate);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (cmbRefDocType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                }
                else if (cmbCustomerType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerType);
                }
                else if (txtCustomerCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                else if (txtCustomerBranchCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerBranchCode);
                }
                else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                }
                else if (txtPayTermCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayTermCode);
                }
                else if (dtpPricingDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpPricingDate);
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
                else if (txtSaleOrganizationCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleOrganizationCode);
                }
                else if (txtDistributionChannelCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDistributionChannelCode);
                }

                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtOrderNo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrderNo);
                }
                else if (dtpOrderDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpOrderDate);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (cmbRefDocType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                }
                else if (cmbCustomerType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerType);
                }
                else if (txtCustomerCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                else if (txtCustomerBranchCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerBranchCode);
                }
                else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                }
                else if (txtPayTermCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayTermCode);
                }
                else if (dtpPricingDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpPricingDate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);

                }
            }
            else if (sender == txtSaleOrganizationCode)
            {
                if (txtSaleOrganizationCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleOrganizationCode);
                }
                else if (txtDistributionChannelCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDistributionChannelCode);
                }

                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtOrderNo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrderNo);
                }
                else if (dtpOrderDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpOrderDate);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (cmbRefDocType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                }
                else if (cmbCustomerType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerType);
                }
                else if (txtCustomerCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                else if (txtCustomerBranchCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerBranchCode);
                }
                else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                }
                else if (txtPayTermCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayTermCode);
                }
                else if (dtpPricingDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpPricingDate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);

                }
            }
            else if (sender == txtDistributionChannelCode)
            {
                if (txtDistributionChannelCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDistributionChannelCode);
                }

                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtOrderNo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrderNo);
                }
                else if (dtpOrderDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpOrderDate);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (cmbRefDocType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                }
                else if (cmbCustomerType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerType);
                }
                else if (txtCustomerCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                else if (txtCustomerBranchCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerBranchCode);
                }
                else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                }
                else if (txtPayTermCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayTermCode);
                }
                else if (dtpPricingDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpPricingDate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);

                }
            }
            else if (sender == cmbStatus)
            {
                if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (cmbRefDocType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                }
                else if (cmbCustomerType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerType);
                }
                else if (txtCustomerCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                else if (txtCustomerBranchCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerBranchCode);
                }
                else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                }
                else if (txtPayTermCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayTermCode);
                }
                else if (dtpPricingDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpPricingDate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);

                }
            }
            else if (sender == cmbCustomerType)
            {
                if (cmbCustomerType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerType);
                }
                else if (txtCustomerCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                else if (txtCustomerBranchCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerBranchCode);
                }
                else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                }
                else if (txtPayTermCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayTermCode);
                }
                else if (dtpPricingDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpPricingDate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);

                }
            }
            else if (sender == txtCustomerCode)
            {
                if (txtCustomerCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                else if (txtCustomerBranchCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerBranchCode);
                }
                else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                }
                else if (txtPayTermCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayTermCode);
                }
                else if (dtpPricingDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpPricingDate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);

                }
            }
            else if (sender == txtCustomerBranchCode)
            {
                if (txtCustomerBranchCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerBranchCode);
                }
                else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                }
                else if (txtPayTermCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayTermCode);
                }
                else if (dtpPricingDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpPricingDate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);

                }
            }
            else if (sender == cmbCurrency)
            {
                if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                }
                else if (txtPayTermCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayTermCode);
                }
                else if (dtpPricingDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpPricingDate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);

                }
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

        protected void cmbNumberingSystem_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
            Set_Numbering_System_ViewState();
        }

        private void SetItemNatureControls(GridEditableItem varGridEditableItem, byte varItemNatureID)
        {
            //    //if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true)
            //    //{
            //    //    (varGridEditableItem[pconst_grdItemInformation_ItemNatureID_Comp].Controls[0] as RadComboBox).Enabled = false;
            //    //}
            //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //    if (grdItemInformation.MasterTableView.CommandItemDisplay == GridCommandItemDisplay.None)
            //    {
            //        (varGridEditableItem[pconst_grdItemInformation_ItemNatureID_Comp].Controls[0] as RadComboBox).Enabled = false;
            //        (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = true;
            //        (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).ReadOnly = true;
            //        (varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).ReadOnly = true;
            //        (varGridEditableItem[pconst_grdItemInformation_UOM].Controls[0] as TextBox).ReadOnly = true;
            //    }
            //    if (varItemNatureID == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
            //    {
            //        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName = pconst_grdItemInformation_ItemIDComp;
            //        //grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_PriceListID].UniqueName = pconst_grdItemInformation_PriceListIDComp;
            //        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = pconst_grdItemInformation_Item;
            //        (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = false;
            //        if (objLogin_Information.MultiLanguageSupported == true)
            //        {
            //            (varGridEditableItem[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).ReadOnly = false;
            //            (varGridEditableItem[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).ReadOnly = true;
            //        }
            //        else
            //        {
            //            (varGridEditableItem[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).ReadOnly = true;
            //            (varGridEditableItem[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).ReadOnly = false;
            //        }

            //        (varGridEditableItem[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).Attributes.Remove("onkeydown");
            //        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].HeaderStyle.Font.Bold = false;
            //        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemCode].HeaderStyle.Font.Bold = true;
            //        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_PriceList].HeaderStyle.Font.Bold = false;
            //        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_PriceListCode].HeaderStyle.Font.Bold = false;
            //        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockSubTypeID].UniqueName = pconst_grdItemInformation_StockSubTypeIDComp;
            //        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName = pconst_grdItemInformation_StockStatusIDComp;
            //        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockSubTypeID].HeaderStyle.Font.Bold = true;
            //        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].HeaderStyle.Font.Bold = true;
            //        (varGridEditableItem[pconst_grdItemInformation_StockSubTypeIDComp].Controls[0] as RadComboBox).Enabled = true;
            //        (varGridEditableItem[pconst_grdItemInformation_StockStatusIDComp].Controls[0] as RadComboBox).Enabled = true;
            //        if ((varGridEditableItem[pconst_grdItemInformation_StockSubTypeIDComp].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || (varGridEditableItem[pconst_grdItemInformation_StockSubTypeIDComp].Controls[0] as RadComboBox).SelectedValue == "")
            //        {
            //            (varGridEditableItem[pconst_grdItemInformation_StockSubTypeIDComp].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stocktype_stocksubtype_mapping);
            //        }
            //        if ((varGridEditableItem[pconst_grdItemInformation_StockStatusIDComp].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || (varGridEditableItem[pconst_grdItemInformation_StockStatusIDComp].Controls[0] as RadComboBox).SelectedValue == "")
            //        {
            //            (varGridEditableItem[pconst_grdItemInformation_StockStatusIDComp].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stockstatus);
            //        }
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox));

            //    }
            //    else if (varItemNatureID == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.ADHOC))
            //    {
            //        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName = pconst_grdItemInformation_ItemID;
            //        //grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_PriceListID].UniqueName = pconst_grdItemInformation_PriceListID;
            //        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = pconst_grdItemInformation_ItemComp;
            //        (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = true;
            //        (varGridEditableItem[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).ReadOnly = true;
            //        (varGridEditableItem[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Attributes.Remove("onkeydown");
            //        (varGridEditableItem[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).Attributes.Remove("onkeydown");
            //        (varGridEditableItem[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).ReadOnly = true;
            //        (varGridEditableItem[pconst_grdItemInformation_ItemComp].Controls[0] as TextBox).ReadOnly = false;
            //        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].HeaderStyle.Font.Bold = true;
            //        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemCode].HeaderStyle.Font.Bold = false;
            //        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_PriceListCode].HeaderStyle.Font.Bold = false;

            //        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockSubTypeID].UniqueName = pconst_grdItemInformation_StockSubTypeID;
            //        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName = pconst_grdItemInformation_StockStatusID;

            //        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockSubTypeID].HeaderStyle.Font.Bold = false;
            //        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].HeaderStyle.Font.Bold = false;
            //        (varGridEditableItem[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).Enabled = false;
            //        (varGridEditableItem[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).Enabled = false;

            //        (varGridEditableItem[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            //        (varGridEditableItem[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ItemComp].Controls[0] as TextBox));
            //    }
            //    else
            //    {
            //        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName = pconst_grdItemInformation_ItemID;
            //        //grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_PriceListID].UniqueName = pconst_grdItemInformation_PriceListID;
            //        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = pconst_grdItemInformation_Item;
            //        (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = true;
            //        (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).ReadOnly = true;
            //        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].HeaderStyle.Font.Bold = false;
            //        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemCode].HeaderStyle.Font.Bold = false;

            //        (varGridEditableItem[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).ReadOnly = true;
            //        (varGridEditableItem[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).ReadOnly = true;
            //        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_PriceList].HeaderStyle.Font.Bold = false;
            //        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_PriceListCode].HeaderStyle.Font.Bold = false;
            //        (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Attributes.Remove("onkeydown");
            //        (varGridEditableItem[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Attributes.Remove("onkeydown");
            //        (varGridEditableItem[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).Attributes.Remove("onkeydown");
            //        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockSubTypeID].UniqueName = pconst_grdItemInformation_StockSubTypeIDComp;
            //        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName = pconst_grdItemInformation_StockStatusIDComp;

            //        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockSubTypeID].HeaderStyle.Font.Bold = false;
            //        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].HeaderStyle.Font.Bold = false;
            //        (varGridEditableItem[pconst_grdItemInformation_StockSubTypeIDComp].Controls[0] as RadComboBox).Enabled = false;
            //        (varGridEditableItem[pconst_grdItemInformation_StockStatusIDComp].Controls[0] as RadComboBox).Enabled = false;

            //        (varGridEditableItem[pconst_grdItemInformation_StockSubTypeIDComp].Controls[0] as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            //        (varGridEditableItem[pconst_grdItemInformation_StockStatusIDComp].Controls[0] as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ItemNatureID_Comp].Controls[0] as RadComboBox));
            //    }
        }

        protected void dsItemNature_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsItemNature, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_Itemtype);
        }

        protected void dsStockSubType_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsStockSubType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_StockSubType, objLogin_Information.LoginLanguageID, false, true);
        }

        protected void dsStockType_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsStockType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stocktype, objLogin_Information.LoginLanguageID, false, true);
        }

        protected void dsStockStatus_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsStockStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stockstatus);
        }

        protected void txtRecord_Top_TextChanged(object sender, EventArgs e)
        {
            txtRecord.Text = txtRecord_Top.Text;

        }

        protected void txtRecord_TextChanged(object sender, EventArgs e)
        {
            txtRecord_Top.Text = txtRecord.Text;

        }

        protected void imgbtnPriceList_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPriceList1_TextChanged(sender, e);
        }

        protected void txtPriceList1_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (cmbCurrency.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType && dtpPricingDate.SelectedDate != null)
            {
                DataRow My_DataRow;
                //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList, txtPriceList.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPriceList.ID, out My_DataRow, 0, 0, txtPriceList.Text.Trim(), Convert.ToDateTime(txtPricingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtPricingDate.Text))), 0, 0, Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), BL_Common.Common.Enum_Auto_sd_pricelist_type.Sales, 0, false, true, BL_Common.Common.Enum_SituationID.None);
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning,
                 (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList_QuickSearch, txtPriceList.Text.ToString(), false,
                 Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPriceList.ID, out My_DataRow,
                 BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, txtPriceList.Text.ToString(), objLogin_Information.LocalCurrencyID, objLogin_Information.NullDate, 0, 0, BL_Common.Common.Enum_Auto_PP_PriceListType.Sales);

                hdfPriceListID.Value = My_DataRow["ID"].ToString();
                txtPriceList.Text = My_DataRow["Code"].ToString();
                txtPriceListDescription.Text = My_DataRow["Description"].ToString();
                ViewState["ImageButtonClicked"] = false;

                if (hdfPriceListID.Value != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPriceList);
                }

            }
            else
            {
                if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    ajxmngr.Alert((ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                }
                else if (dtpPricingDate.SelectedDate == null)
                {
                    ajxmngr.Alert((ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpPricingDate);
                }
            }
        }

        #region Search_For_NumberingSystem
        protected void Search_For_NumberingSystem()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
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
                Set_Focus_To_Next_Control(txtOrganizationUnitCode);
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

            switch (Convert.ToByte(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
                //By Vikram
                #region ForNumberingSystem

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForNumberingSystem:
                    {
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbNumberingSystem.ID, false);

                        if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                        {
                            Search_For_NumberingSystem();
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                        }
                        if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder), (ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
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
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnSave.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                txtOrderNo.Text = ViewState["DropShipSaleOrderTransactionNumber"].ToString();
                                ViewState["Search_From_TextChange"] = true;
                                btnSearch_Click(sender, e);
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["DropShipSaleOrderTransactionNumber"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["DropShipSaleOrderTransactionNumber"];
                                }
                            }
                            else
                            {
                                Clear_Page_Control(true);
                                Set_Operation_Button();
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["DropShipSaleOrderTransactionNumber"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["DropShipSaleOrderTransactionNumber"];
                                }
                            }
                            ViewState["DropShipSaleOrderTransactionNumber"] = "";
                            ViewState["ConfirmationPostBack_Save"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_OU"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                Set_Grid_Value_From_DataSet(0, 0, true, 0);
                                txtOrganizationUnitCode_TextChanged(sender, e);
                            }
                            else
                            {
                                txtOrganizationUnitCode.Text = ViewState["Remember_OU"].ToString();
                            }
                            ViewState["ConfirmationPostBack_OU"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtOrganizationUnitCode.ID.ToString(), false);
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_SO"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                Set_Grid_Value_From_DataSet(0, 0, true, 0);
                                txtSalesOrganizationCode_TextChanged(sender, e);
                            }
                            else
                            {
                                txtSaleOrganizationCode.Text = ViewState["Remember_SO"].ToString();
                            }
                            ViewState["ConfirmationPostBack_SO"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtSaleOrganizationCode.ID.ToString(), false);
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_DC"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                Set_Grid_Value_From_DataSet(0, 0, true, 0);
                                txtDistributionChannelCode_TextChanged(sender, e);
                            }
                            else
                            {
                                txtDistributionChannelCode.Text = ViewState["Remember_DC"].ToString();
                            }
                            ViewState["ConfirmationPostBack_DC"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtDistributionChannelCode.ID.ToString(), false);
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_CustomerType"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbCustomerType.ID, false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdItemInformation.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                SetCustomerTypeControls();
                                for (int i = 0; i < (Session["SD_TDropshipSaleOrderDetail_Dataset"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorderdetail].Rows.Count; i++)
                                {
                                    (Session["SD_TDropshipSaleOrderDetail_Dataset"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorderdetail].Rows[i]["CustomerBranchID"] = "";
                                    (Session["SD_TDropshipSaleOrderDetail_Dataset"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorderdetail].Rows[i]["CustomerBranchCode"] = "";
                                    (Session["SD_TDropshipSaleOrderDetail_Dataset"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorderdetail].Rows[i]["CustomerBranch"] = "";
                                }
                                grdItemInformation.Rebind();
                            }
                            else
                            {
                                cmbCustomerType.SelectedValue = ViewState["CustomerType"].ToString();
                            }
                            Set_Focus_To_Next_Control(cmbCustomerType);
                            ViewState["ConfirmationPostBack_CustomerType"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Customer"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtCustomerCode.ID, false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdItemInformation.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                txtCustomerCode_TextChanged(sender, e);
                                for (int i = 0; i < (Session["SD_TDropshipSaleOrderDetail_Dataset"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorderdetail].Rows.Count; i++)
                                {
                                    (Session["SD_TDropshipSaleOrderDetail_Dataset"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorderdetail].Rows[i]["CustomerBranchID"] = "";
                                    (Session["SD_TDropshipSaleOrderDetail_Dataset"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorderdetail].Rows[i]["CustomerBranchCode"] = "";
                                    (Session["SD_TDropshipSaleOrderDetail_Dataset"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipsaleorderdetail].Rows[i]["CustomerBranch"] = "";
                                }
                                grdItemInformation.Rebind();
                            }
                            else
                            {
                                txtCustomerCode.Text = ViewState["CustomerCode"].ToString();
                            }
                            Set_Focus_To_Next_Control(txtCustomerCode);
                            ViewState["ConfirmationPostBack_Customer"] = false;
                            hdfSoftwareSubComponentID.Value = "";

                            //if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            //{
                            //    Set_Grid_Value_From_DataSet(0, 0, true, 0);
                            //    txtCustomerCode_TextChanged(sender, e);
                            //}
                            //else
                            //{
                            //    txtCustomerCode.Text = ViewState["Remember_customer"].ToString();

                            //}
                            //ViewState["ConfirmationPostBack_Customer"] = false;
                            //hdfSoftwareSubComponentID.Value = "";
                            //BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtCustomerCode.ID.ToString(), false);
                            //BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdItemInformation.ID, false);
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_RefDocNo"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                ViewState["ProperReference_GetDetail"] = false;
                                txtRefDocNo.Text = "";
                                txtRefDocDate.Text = "";
                                hdfRefDocID.Value = "";
                                hdfRefDocReferanceID.Value = "";
                                if ((bool)ViewState["ScreenInEditMode"] == true)
                                {
                                    ViewState["RecordToBeDeleted"] = true;
                                }

                                //Set_Grid_Value_From_DataSet(0, 0, true);
                                txtReferenceDocNo_TextChanged(sender, e);
                            }
                            else
                            {
                                cmbRefDocType.SelectedValue = Convert.ToString(ViewState["RefDocType"]);
                                txtRefDocNo.Text = Convert.ToString(ViewState["RefDocNumber"]);
                                hdfRefDocID.Value = Convert.ToString(ViewState["RefDocID"]);
                                hdfRefDocReferanceID.Value = Convert.ToString(ViewState["RefDocReferenceID"]);
                                txtRefDocDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, ViewState["RefDocDate"].ToString());
                            }
                            ViewState["ConfirmationPostBack_RefDocNo"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtRefDocNo.ID.ToString(), false);
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_RefDocType"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                ViewState["ProperReference_GetDetail"] = false;
                                txtRefDocNo.Text = "";
                                txtRefDocDate.Text = "";
                                hdfRefDocID.Value = "";
                                hdfRefDocReferanceID.Value = "";

                                if ((bool)ViewState["ScreenInEditMode"] == true)
                                {
                                    ViewState["RecordToBeDeleted"] = true;
                                }
                                //Set_Grid_Value_From_DataSet(0, 0, true);
                                cmbRefDocumentType_SelectedIndexChanged(sender, e);
                            }
                            else
                            {
                                txtRefDocNo.Text = Convert.ToString(ViewState["RefDocNumber"]);
                                hdfRefDocID.Value = Convert.ToString(ViewState["RefDocID"]);
                                hdfRefDocReferanceID.Value = Convert.ToString(ViewState["RefDocReferenceID"]);
                                txtRefDocDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, ViewState["RefDocDate"].ToString());
                                cmbRefDocType.SelectedValue = ViewState["RefDocType"].ToString();
                            }
                            ViewState["ConfirmationPostBack_RefDocType"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbRefDocType.ID.ToString(), false);
                        }
                    }
                    break;


                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder);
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

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation:
                                    {
                                        if (varSearchComponent[2].ToString() == txtRefDocNo.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfRefDocID);
                                            varControlArrayList.Add(hdfRefDocReferanceID);
                                            varControlArrayList.Add(txtRefDocNo);
                                            varControlArrayList.Add(txtRefDocDate);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(BL_Common.Common.Enum_SituationID.Four), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);//situation changed from Convert.ToByte(varSearchComponent[3])
                                            txtRefDocDate.Text = txtRefDocDate.Text == "" ? "" : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, txtRefDocDate.Text);

                                            ViewState["RefDocType"] = cmbRefDocType.SelectedValue;
                                            ViewState["RefDocNumber"] = txtRefDocNo.Text;
                                            ViewState["RefDocID"] = hdfRefDocID.Value;
                                            ViewState["RefDocReferenceID"] = hdfRefDocReferanceID.Value;
                                            ViewState["RefDocDate"] = txtRefDocDate.Text;
                                            //DataRow My_DataRow = null;

                                            //if (Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value) != 0)
                                            //{
                                            //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation, txtRefDocNo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNo.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value), Convert.ToInt32(hdfDistributionChannelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannelID.Value), Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value), Convert.ToInt32(hdfRefDocReferanceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferanceID.Value), BL_Common.Common.Enum_Common_Status.Authorize, "", 0, BL_Common.Common.Enum_SituationID.Two);
                                            //}

                                            //cmbCustomerType.SelectedValue = My_DataRow["OneTimeRegularID"].ToString();
                                            //hdfCustomerID.Value = My_DataRow["CustomerID"].ToString();
                                            //txtCustomerCode.Text = My_DataRow["CustomerCode"].ToString();
                                            //txtCustomer.Text = My_DataRow["Customer"].ToString();
                                            //txtCustomerName.Text = My_DataRow["CustomerName"].ToString();

                                            //txtContactPerson.Text = My_DataRow["ContactPerson"].ToString();
                                            //hdfCustomerBranchID.Value = My_DataRow["CustomerBranchID"].ToString();
                                            //txtCustomerBranchCode.Text = My_DataRow["CustomerBranchCode"].ToString();
                                            //txtCustomerBranch.Text = My_DataRow["CustomerBranch"].ToString();

                                            //cmbCurrency.SelectedValue = My_DataRow["CurrencyID"].ToString();

                                            //if (My_DataRow["CurrencyID"].ToString() == "")
                                            //{
                                            //    cmbCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
                                            //    cmbCurrency.Enabled = true;
                                            //}
                                            //else
                                            //{
                                            //    cmbCurrency.Enabled = false;
                                            //}
                                            //currencyChange();

                                            //txtExchangeRate.Text = My_DataRow["ExchangeRate"].ToString();

                                            //hdfPaytermID.Value = My_DataRow["PayTermID"].ToString();
                                            //txtPayTermCode.Text = My_DataRow["PayTermCode"].ToString();
                                            //txtPayTerm.Text = My_DataRow["PayTerm"].ToString();

                                            //hdfGroupTCDID.Value = My_DataRow["GroupTCDID"].ToString();
                                            //txtGroupTCDCode.Text = My_DataRow["GroupTCDCode"].ToString();
                                            //txtGroupTCD.Text = My_DataRow["GroupTCD"].ToString();

                                            //hdfPriceListID.Value = My_DataRow["PriceListID"].ToString();
                                            //txtPriceList.Text = My_DataRow["ParentPriceListCode"].ToString();
                                            //txtPriceListDescription.Text = My_DataRow["ParentPriceList"].ToString();


                                            if (hdfRefDocID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);

                                            }

                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser:
                                    {
                                        if (varSearchComponent[2].ToString() == txtOrganizationUnitCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfOrganizationUnitID);
                                            varControlArrayList.Add(txtOrganizationUnitCode);
                                            varControlArrayList.Add(txtOrganizationUnit);
                                            varControlArrayList.Add(hdfOUCalendarStartingDate);
                                            //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                                            {
                                                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                                                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                {
                                                    txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                                                    DataRow My_DataRow;
                                                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, txtSaleOrganizationCode.Text.Trim(), false, true, txtSaleOrganizationCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, "", false, true, BL_Common.Common.Enum_SituationID.None);
                                                    hdfSaleOrganizationID.Value = My_DataRow["ID"].ToString();
                                                    txtSaleOrganizationCode.Text = My_DataRow["Code"].ToString();
                                                    txtSaleOrganization.Text = My_DataRow["Description"].ToString();
                                                    hdfDistributionChannelID.Value = My_DataRow["DistributionChannelID"].ToString();
                                                    txtDistributionChannelCode.Text = My_DataRow["DistributionChannelCode"].ToString();
                                                    txtDistributionChannel.Text = My_DataRow["DistributionChannel"].ToString();
                                                }
                                            }
                                            else
                                            {
                                                hdfSaleOrganizationID.Value = "";
                                                txtSaleOrganizationCode.Text = "";
                                                txtSaleOrganization.Text = "";
                                                hdfDistributionChannelID.Value = "";
                                                txtDistributionChannelCode.Text = "";
                                                txtDistributionChannel.Text = "";
                                            }
                                            ViewState["Remember_OU"] = txtOrganizationUnitCode.Text;
                                            ViewState["Remember_SO"] = txtSaleOrganizationCode.Text;
                                            ViewState["Remember_DC"] = txtDistributionChannelCode.Text;
                                            Set_Numbering_System_ViewState();
                                            Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization:
                                    {
                                        if (varSearchComponent[2].ToString() == txtSaleOrganizationCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfSaleOrganizationID);
                                            varControlArrayList.Add(txtSaleOrganizationCode);
                                            varControlArrayList.Add(txtSaleOrganization);
                                            varControlArrayList.Add(hdfDistributionChannelID);
                                            varControlArrayList.Add(txtDistributionChannelCode);
                                            varControlArrayList.Add(txtDistributionChannel);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_6, varSearchComponent.Length);

                                            Set_Focus_To_Next_Control(txtSaleOrganizationCode);
                                            ViewState["Remember_SO"] = txtSaleOrganizationCode.Text;
                                            ViewState["Remember_DC"] = txtDistributionChannelCode.Text;
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MDistributionChannel:
                                    {
                                        if (varSearchComponent[2].ToString() == txtDistributionChannelCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfDistributionChannelID);
                                            varControlArrayList.Add(txtDistributionChannelCode);
                                            varControlArrayList.Add(txtDistributionChannel);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            Set_Focus_To_Next_Control(txtDistributionChannelCode);
                                            ViewState["Remember_DC"] = txtDistributionChannelCode.Text;
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                    {
                                        if (varSearchComponent[2].ToString() == txtSalepersonCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfSalePersonEmployeeID);
                                            varControlArrayList.Add(txtSalepersonCode);
                                            varControlArrayList.Add(txtSaleperson);
                                            //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            if (hdfSalePersonEmployeeID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalepersonCode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCustomerBranchCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCustomerBranchID);
                                            varControlArrayList.Add(txtCustomerBranchCode);
                                            varControlArrayList.Add(txtCustomerBranch);
                                            varControlArrayList.Add(cmbCurrency);
                                            varControlArrayList.Add(hdfPaytermID);
                                            varControlArrayList.Add(txtPayTermCode);
                                            varControlArrayList.Add(txtPayTerm);
                                            varControlArrayList.Add(hdfGroupTCDID);
                                            varControlArrayList.Add(txtGroupTCDCode);
                                            varControlArrayList.Add(txtGroupTCD);
                                            varControlArrayList.Add(hdfPriceListID);
                                            varControlArrayList.Add(txtPriceList);
                                            varControlArrayList.Add(txtPriceListDescription);

                                            //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                            if (Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value) != 0)
                                            {
                                                DataRow My_DataRow;
                                                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, true, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info, txtCustomerBranchCode.Text.Trim(), false, true, txtCustomerBranchCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value), txtCustomerBranchCode.Text.Trim(), objLogin_Information.NullDate, BL_Common.Common.Enum_SituationID.Two);

                                                txtContactPerson.Text = My_DataRow["ContactPerson"].ToString();
                                                BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtContactPerson.ID, (sender as Control).ID, true);

                                                hdfPaytermID.Value = My_DataRow["PayTermID"].ToString();
                                                txtPayTermCode.Text = My_DataRow["ParentPayTermCode"].ToString();
                                                txtPayTerm.Text = My_DataRow["ParentPayTerm"].ToString();
                                                BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtPayTermCode.ID, (sender as Control).ID, true);

                                                hdfGroupTCDID.Value = My_DataRow["GroupTCDID"].ToString();
                                                txtGroupTCDCode.Text = My_DataRow["GroupTCDCode"].ToString();
                                                txtGroupTCD.Text = My_DataRow["GroupTCD"].ToString();
                                                BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtGroupTCDCode.ID, (sender as Control).ID, true);

                                                hdfPriceListID.Value = My_DataRow["PriceListID"].ToString();
                                                txtPriceList.Text = My_DataRow["ParentPriceListCode"].ToString();
                                                txtPriceListDescription.Text = My_DataRow["ParentPriceList"].ToString();

                                                cmbCurrency.SelectedValue = My_DataRow["CurrencyID"].ToString();

                                                if (Convert.ToInt32(hdfPriceListID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPriceListID.Value) != 0)
                                                {
                                                    txtPriceList.ReadOnly = true;
                                                    imgbtnPriceList.Enabled = false;
                                                }
                                                else
                                                {
                                                    txtPriceList.ReadOnly = false;
                                                    imgbtnPriceList.Enabled = true;
                                                }
                                                BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtPriceList.ID, (sender as Control).ID, true);

                                                if (Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue) == 0)
                                                {
                                                    cmbCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
                                                }
                                                currencyChange();
                                            }
                                            else
                                            {
                                                hdfPaytermID.Value = "";
                                                txtPayTermCode.Text = "";
                                                txtPayTerm.Text = "";

                                                hdfGroupTCDID.Value = "";
                                                txtGroupTCDCode.Text = "";
                                                txtGroupTCD.Text = "";

                                                hdfPriceListID.Value = "";
                                                txtPriceList.Text = "";
                                                txtPriceListDescription.Text = "";

                                                cmbCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
                                                currencyChange();
                                                txtPriceList.ReadOnly = false;
                                                imgbtnPriceList.Enabled = true;
                                                BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtPriceList.ID, (sender as Control).ID, true);
                                            }

                                            if (Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value) != 0)
                                            {
                                                Set_Grid_Value_From_DataSet_Invoice_TCD(true, false);
                                            }
                                            else
                                            {
                                                Set_Grid_Value_From_DataSet_Invoice_TCD(false, true);
                                                ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                                                txtTCDAmount.Text = "";
                                                txtTotalItemTCDAmount.Text = "";
                                                txtAdjustmentAmount.Text = "";
                                                txtNetAmount.Text = "";
                                                txtDiscountAmount.Text = "";
                                                txtSuspenseAmount.Text = "";
                                            }

                                            Set_Focus_To_Next_Control(txtCustomerBranchCode);
                                        }
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdItemInformation.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdItemInformation_CustomerBranchCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_CustomerBranchID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_CustomerBranchCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_CustomerBranch].Controls[0] as TextBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                                    if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_CustomerBranchID].Controls[0] as RadNumericTextBox).Text == "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, objLogin_Information.MultiLanguageSupported == true ? ((e1.Item as GridEditableItem)[pconst_grdItemInformation_CustomerBranchCode].Controls[0] as TextBox) : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_CustomerBranch].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
                                                    }

                                                    hdfSearchComponent.Value = "";
                                                }
                                                Session["grdItemInformation_Row"] = null;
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

                                            //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value) != 0)
                                            {
                                                // Set_Grid_Value_From_DataSet_Invoice_TCD(true, false);
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayTermCode);
                                            }
                                            else
                                            {
                                                Set_Grid_Value_From_DataSet_Invoice_TCD(false, true);
                                                ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                                                txtTCDAmount.Text = "";
                                                txtTotalItemTCDAmount.Text = "";
                                                txtAdjustmentAmount.Text = "";
                                                txtNetAmount.Text = "";
                                                txtDiscountAmount.Text = "";
                                                txtSuspenseAmount.Text = "";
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

                                                    if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_GroupTCDID].Controls[0] as RadNumericTextBox).Text == "")
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdItemInformation_GroupTCDCode].Controls[0] as TextBox);
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdItemInformation_GroupTCD].Controls[0] as TextBox);

                                                        }
                                                    }

                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdItemInformation_Remark].Controls[0] as TextBox);
                                                    }

                                                }
                                                Session["grdItemInformation_Row"] = null;

                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCustomerCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCustomerID);
                                            varControlArrayList.Add(txtCustomerCode);
                                            varControlArrayList.Add(txtCustomer);
                                            varControlArrayList.Add(hdfCustomerBranchID);
                                            varControlArrayList.Add(txtCustomerBranchCode);
                                            varControlArrayList.Add(txtCustomerBranch);
                                            varControlArrayList.Add(hdfPaytermID);
                                            varControlArrayList.Add(txtPayTermCode);
                                            varControlArrayList.Add(txtPayTerm);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(cmbCurrency);
                                            varControlArrayList.Add(hdfGroupTCDID);
                                            varControlArrayList.Add(txtGroupTCDCode);
                                            varControlArrayList.Add(txtGroupTCD);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(hdfPriceListID);
                                            varControlArrayList.Add(txtPriceList);
                                            varControlArrayList.Add(txtPriceListDescription);
                                            varControlArrayList.Add(txtContactPerson);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_17, varSearchComponent.Length);

                                            if (Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue) == 0)
                                            {
                                                cmbCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
                                            }

                                            currencyChange();
                                            Set_Cmb(cmbCurrency.SelectedValue);
                                            if (Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value) != 0)
                                            {
                                                //DataRow My_DataRow;
                                                //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info, txtCustomerBranchCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerBranchCode.ID, out My_DataRow, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value), txtCustomerBranchCode.Text.Trim(), objLogin_Information.NullDate, BL_Common.Common.Enum_SituationID.Two);

                                                //txtContactPerson.Text = My_DataRow["ContactPerson"].ToString();
                                                //BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtContactPerson.ID, (sender as Control).ID, true);

                                                //hdfPaytermID.Value = My_DataRow["PayTermID"].ToString();
                                                //txtPayTermCode.Text = My_DataRow["ParentPayTermCode"].ToString();
                                                //txtPayTerm.Text = My_DataRow["ParentPayTerm"].ToString();
                                                //BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtPayTermCode.ID, (sender as Control).ID, true);

                                                //hdfGroupTCDID.Value = My_DataRow["GroupTCDID"].ToString();
                                                //txtGroupTCDCode.Text = My_DataRow["GroupTCDCode"].ToString();
                                                //txtGroupTCD.Text = My_DataRow["GroupTCD"].ToString();
                                                //BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtGroupTCDCode.ID, (sender as Control).ID, true);

                                                //hdfPriceListID.Value = My_DataRow["PriceListID"].ToString();
                                                //txtPriceList.Text = My_DataRow["ParentPriceListCode"].ToString();
                                                //txtPriceListDescription.Text = My_DataRow["ParentPriceList"].ToString();

                                                if (Convert.ToInt32(hdfPriceListID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPriceListID.Value) != 0)
                                                {
                                                    txtPriceList.ReadOnly = true;
                                                    imgbtnPriceList.Enabled = false;
                                                }
                                                else
                                                {
                                                    txtPriceList.ReadOnly = false;
                                                    imgbtnPriceList.Enabled = true;
                                                }
                                                BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtPriceList.ID, (sender as Control).ID, true);

                                            }
                                            else
                                            {
                                                txtContactPerson.Text = "";
                                                hdfPaytermID.Value = "";
                                                txtPayTermCode.Text = "";
                                                txtPayTerm.Text = "";

                                                hdfGroupTCDID.Value = "";
                                                txtGroupTCDCode.Text = "";
                                                txtGroupTCD.Text = "";

                                                hdfPriceListID.Value = "";
                                                txtPriceList.Text = "";
                                                txtPriceListDescription.Text = "";

                                                txtPriceList.ReadOnly = false;
                                                imgbtnPriceList.Enabled = true;
                                                BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtPriceList.ID, (sender as Control).ID, true);

                                            }
                                            if (Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value) != 0)
                                            {
                                                Set_Grid_Value_From_DataSet_Invoice_TCD(true, false);
                                            }
                                            else
                                            {
                                                Set_Grid_Value_From_DataSet_Invoice_TCD(false, true);
                                                ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                                                txtTCDAmount.Text = "";
                                                txtTotalItemTCDAmount.Text = "";
                                                txtAdjustmentAmount.Text = "";
                                                txtNetAmount.Text = "";
                                                txtDiscountAmount.Text = "";
                                                txtSuspenseAmount.Text = "";
                                            }
                                            ViewState["Remember_customer"] = txtCustomerCode.Text;
                                            Set_Focus_To_Next_Control(txtCustomerCode);
                                        }
                                        if (varSearchComponent[2].ToString() == txtCustomerName.ID.ToString())
                                        {
                                            varControlArrayList.Add(txtCustomerName);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            Set_Focus_To_Next_Control(txtCustomerCode);
                                            ViewState["CustomerName"] = txtCustomerName.Text.ToString();
                                            if (txtCustomerName.Text == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayTermCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);

                                            }
                                        }

                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MPayTerm:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MPayTerm:
                                    {
                                        if (varSearchComponent[2].ToString() == txtPayTermCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfPaytermID);
                                            varControlArrayList.Add(txtPayTermCode);
                                            varControlArrayList.Add(txtPayTerm);
                                            //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            Set_Focus_To_Next_Control(txtPayTermCode);
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder:
                                    {
                                        if (varSearchComponent[2].ToString() == txtOrderNo.ID.ToString())
                                        {
                                            varControlArrayList.Add(txtOrderNo);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (txtOrderNo.Text != "")
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                btnSearch_Click(sender, e);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrderNo);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype:
                                    {
                                        if (varSearchComponent[2].ToString() == txtOrderTypeCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfOrderTypeID);
                                            varControlArrayList.Add(txtOrderTypeCode);
                                            varControlArrayList.Add(txtOrderType);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfOrderTypeID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrderTypeCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                                            }
                                        }
                                        else if (varSearchComponent[2].ToString() == txtShortCloseReasonCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfShortCloseReasonID);
                                            varControlArrayList.Add(txtShortCloseReasonCode);
                                            varControlArrayList.Add(txtShortCloseReason);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (txtShortCloseReasonCode.Text == "")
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

                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_Item].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UomID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UomCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_Uom].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_Cost].Controls[0] as RadNumericTextBox);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, (e1.Item as GridEditableItem), ((e1.Item as GridEditableItem)[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_Units, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);

                                                DataRow My_DataRow;
                                                if (Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text) != 0 && Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_UomID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_UomID].Controls[0] as RadNumericTextBox).Text) != 0)
                                                {
                                                    if (Convert.ToInt32(hdfPriceListID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPriceListID.Value) == 0)
                                                    {
                                                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Eight, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text.ToString(), false, true, HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value), Convert.ToInt32(hdfDistributionChannelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannelID.Value), 0, 0, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text.ToString(), false, true, 0, 0, 0, BL_Common.Common.Enum_SituationID.Eight);
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text = My_DataRow["PriceListID"].ToString();
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Text = My_DataRow["PriceListCode"].ToString();
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).Text = My_DataRow["PriceList"].ToString();
                                                    }
                                                    else
                                                    {
                                                        if (txtPriceList.ReadOnly == false)
                                                        {
                                                            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Eight, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text.ToString(), false, true, HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value), Convert.ToInt32(hdfDistributionChannelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannelID.Value), 0, 0, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text.ToString(), false, true, 0, 0, 0, BL_Common.Common.Enum_SituationID.Eight);

                                                            if (My_DataRow["PricelistIsFix"].ToString() == "" ? false : Convert.ToBoolean(My_DataRow["PricelistIsFix"].ToString()) == true)
                                                            {
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text = My_DataRow["PriceListID"].ToString();
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Text = My_DataRow["PriceListCode"].ToString();
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).Text = My_DataRow["PriceList"].ToString();
                                                            }
                                                            else
                                                            {
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text = hdfPriceListID.Value;
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Text = txtPriceList.Text;
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).Text = txtPriceListDescription.Text;
                                                            }
                                                        }
                                                        else
                                                        {
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text = hdfPriceListID.Value;
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Text = txtPriceList.Text;
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).Text = txtPriceListDescription.Text;
                                                        }
                                                    }
                                                    BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session, grdItemInformation, ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemCode].UniqueName].Controls[0] as TextBox).Text, ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).Text);
                                                }

                                                if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text != "")
                                                {
                                                    if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_UomID].Controls[0] as RadNumericTextBox).Text == "")
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdItemInformation_UomCode].Controls[0] as TextBox);
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdItemInformation_Uom].Controls[0] as TextBox);
                                                        }
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdItemInformation_Units].Controls[0] as TextBox);
                                                    }
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox);
                                                }

                                                if (Convert.ToInt32(((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName].Controls[0] as RadNumericTextBox).Text) != 0 && Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_UomID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_UomID].Controls[0] as RadNumericTextBox).Text) != 0)
                                                {
                                                    if (Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text) != 0)
                                                    {
                                                        if (Convert.ToDecimal(((e1.Item as GridEditableItem)[pconst_grdItemInformation_Units].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Units].Controls[0] as TextBox).Text) != 0)
                                                        {
                                                            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, true, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Text, false, true, HttpUtility.UrlEncode(pconst_grdItemInformation_PriceListCode.ToString()), out My_DataRow, 0, 0, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Text, Convert.ToDateTime(dtpPricingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpPricingDate.SelectedDate.ToString()))), Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text), Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_UomID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_UomID].Controls[0] as RadNumericTextBox).Text), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), (byte)BL_Common.Common.Enum_Auto_sd_pricelist_type.Sales, Convert.ToDecimal(((e1.Item as GridEditableItem)[pconst_grdItemInformation_Units].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Units].Controls[0] as TextBox).Text), false, false, BL_Common.Common.Enum_SituationID.None);
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text = My_DataRow["ActualRate"].ToString();
                                                            //((e1.Item as GridEditableItem)[pconst_grdItemInformation_Amount].Controls[0] as TextBox).Text = (Convert.ToDecimal(((e1.Item as GridEditableItem)[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text) * Convert.ToDecimal(((e1.Item as GridEditableItem)[pconst_grdItemInformation_Units].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Units].Controls[0] as TextBox).Text)).ToString();
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Amount].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (Convert.ToDecimal(((e1.Item as GridEditableItem)[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text)) * Convert.ToDecimal(((e1.Item as GridEditableItem)[pconst_grdItemInformation_Units].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Units].Controls[0] as TextBox).Text))).ToString());
                                                            if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text == "")
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Rate].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_RequiredDate].FindControl("txtRequiredDate") as RadDateTimePicker));
                                                            }
                                                        }
                                                    }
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
                                                if (varSearchComponent[2].ToString() == pconst_grdItemInformation_UomCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UomID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UomCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_Uom].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                    BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, (e1.Item as GridEditableItem), ((e1.Item as GridEditableItem)[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_Units, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);

                                                    DataRow My_DataRow;
                                                    if (Convert.ToInt32(((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName].Controls[0] as RadNumericTextBox).Text) != 0 && Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_UomID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_UomID].Controls[0] as RadNumericTextBox).Text) != 0)
                                                    {
                                                        if (Convert.ToInt32(hdfPriceListID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPriceListID.Value) == 0)
                                                        {
                                                            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Eight, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text.ToString(), false, true, HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value), Convert.ToInt32(hdfDistributionChannelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannelID.Value), 0, 0, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text.ToString(), false, true, 0, 0, BL_Common.Common.Enum_SituationID.Eight);
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text = My_DataRow["PriceListID"].ToString();
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Text = My_DataRow["PriceListCode"].ToString();
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).Text = My_DataRow["PriceList"].ToString();
                                                        }
                                                        else
                                                        {
                                                            if (txtPriceList.ReadOnly == false)
                                                            {
                                                                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Eight, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text.ToString(), false, true, HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value), Convert.ToInt32(hdfDistributionChannelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannelID.Value), 0, 0, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text.ToString(), false, true, 0, 0, BL_Common.Common.Enum_SituationID.Eight);

                                                                if (My_DataRow["PricelistIsFix"].ToString() == "" ? false : Convert.ToBoolean(My_DataRow["PricelistIsFix"].ToString()) == true)
                                                                {
                                                                    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text = My_DataRow["PriceListID"].ToString();
                                                                    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Text = My_DataRow["PriceListCode"].ToString();
                                                                    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).Text = My_DataRow["PriceList"].ToString();
                                                                }
                                                                else
                                                                {
                                                                    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text = hdfPriceListID.Value;
                                                                    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Text = txtPriceList.Text;
                                                                    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).Text = txtPriceListDescription.Text;
                                                                }
                                                            }
                                                            else
                                                            {
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text = hdfPriceListID.Value;
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Text = txtPriceList.Text;
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).Text = txtPriceListDescription.Text;
                                                            }
                                                        }
                                                    }

                                                    hdfSearchComponent.Value = "";

                                                    if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_UomID].Controls[0] as RadNumericTextBox).Text != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdItemInformation_Units].Controls[0] as TextBox);
                                                    }
                                                    else
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_UomCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Uom].Controls[0] as TextBox));
                                                        }
                                                    }

                                                    if (Convert.ToInt32(((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName].Controls[0] as RadNumericTextBox).Text) != 0 && Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_UomID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_UomID].Controls[0] as RadNumericTextBox).Text) != 0)
                                                    {
                                                        if (Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text) != 0)
                                                        {
                                                            if (Convert.ToDecimal(((e1.Item as GridEditableItem)[pconst_grdItemInformation_Units].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Units].Controls[0] as TextBox).Text) != 0)
                                                            {
                                                                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, true, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Text, false, true, HttpUtility.UrlEncode(pconst_grdItemInformation_PriceListCode.ToString()), out My_DataRow, 0, 0, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Text, Convert.ToDateTime(dtpPricingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpPricingDate.SelectedDate.ToString()))), Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text), Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_UomID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_UomID].Controls[0] as RadNumericTextBox).Text), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), (byte)BL_Common.Common.Enum_Auto_sd_pricelist_type.Sales, Convert.ToDecimal(((e1.Item as GridEditableItem)[pconst_grdItemInformation_Units].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Units].Controls[0] as TextBox).Text), false, false, BL_Common.Common.Enum_SituationID.None);
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text = My_DataRow["ActualRate"].ToString();
                                                                //((e1.Item as GridEditableItem)[pconst_grdItemInformation_Amount].Controls[0] as TextBox).Text = (Convert.ToDecimal(((e1.Item as GridEditableItem)[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text) * Convert.ToDecimal(((e1.Item as GridEditableItem)[pconst_grdItemInformation_Units].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Units].Controls[0] as TextBox).Text)).ToString();
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Amount].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (Convert.ToDecimal(((e1.Item as GridEditableItem)[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text)) * Convert.ToDecimal(((e1.Item as GridEditableItem)[pconst_grdItemInformation_Units].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Units].Controls[0] as TextBox).Text))).ToString());
                                                                if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text == "")
                                                                {
                                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Rate].Controls[0] as TextBox));
                                                                }
                                                                else
                                                                {
                                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_RequiredDate].FindControl("txtRequiredDate") as RadDateTimePicker));
                                                                }
                                                                hdfSearchComponent.Value = "";
                                                            }
                                                        }
                                                    }
                                                }
                                                Session["grdItemInformation_Row"] = null;
                                            }

                                        }

                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList_QuickSearch:
                                    {
                                        if (varSearchComponent[2].ToString() == txtPriceList.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfPriceListID);
                                            varControlArrayList.Add(txtPriceList);
                                            varControlArrayList.Add(txtPriceListDescription);

                                            //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfPriceListID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPriceList);
                                            }
                                        }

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

                                                    if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text == "")
                                                    {
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Amount].Controls[0] as TextBox).Text = "";
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceList].Controls[0] as TextBox));
                                                        }
                                                    }
                                                    else
                                                    {
                                                        //((e1.Item as GridEditableItem)[pconst_grdItemInformation_Amount].Controls[0] as TextBox).Text = (Convert.ToDecimal(((e1.Item as GridEditableItem)[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text) * Convert.ToDecimal(((e1.Item as GridEditableItem)[pconst_grdItemInformation_Units].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Units].Controls[0] as TextBox).Text)).ToString();
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Amount].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (Convert.ToDecimal(((e1.Item as GridEditableItem)[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text)) * Convert.ToDecimal(((e1.Item as GridEditableItem)[pconst_grdItemInformation_Units].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Units].Controls[0] as TextBox).Text))).ToString());
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_RequiredDate].FindControl("txtRequiredDate") as RadDateTimePicker));
                                                    }

                                                    hdfSearchComponent.Value = "";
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
                        ViewState["SearchComponentButtonClicked"] = true;
                        GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            txtUOM_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_UomCode].Controls[0] as TextBox), e);
                        }
                        else
                        {
                            txtUOM_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_Uom].Controls[0] as TextBox), e);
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
                            txtGroupTCD_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_GroupTCDCode].Controls[0] as TextBox), e);
                        }
                        else
                        {
                            txtGroupTCD_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_GroupTCD].Controls[0] as TextBox), e);
                        }
                    }
                    if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info))
                    {
                        ViewState["SearchComponentButtonClicked"] = true;
                        GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            txtCustomerBranch_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_CustomerBranchCode].Controls[0] as TextBox), e);
                        }
                        else
                        {
                            txtCustomerBranch_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_CustomerBranch].Controls[0] as TextBox), e);
                        }
                    }



                }

            }
        }

        //protected void cmbAmendmentNo_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    hdfRefDocID.Value = cmbAmendmentNo.SelectedValue;
        //    DataSet SQL_MyDataSet_Detail_Information;
        //    SQL_MyDataSet_Detail_Information = (Session["SD_TDropshipSaleOrderDetail_Dataset"] as DataSet);
        //    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
        //    {
        //        SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_RefDocDetailID] = BL_Common.Common.Const_Zero_Value_In_String_DataType;
        //        SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_RefDocReferenceID] = BL_Common.Common.Const_Zero_Value_In_String_DataType;
        //        SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_Edit] = true;

        //    }
        //    Session["SD_TDropshipSaleOrderDetail_Dataset"] = SQL_MyDataSet_Detail_Information;
        //}

        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        //>>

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
                    SQL_MyDataSet_Detail_Information = objWS_General.Common_TCD_Detail_Search(1, 1, BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder, 0, 0, 0, objLogin_Information.NullDate, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                    Session["SD_TDropshipSaleOrder_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
                    Session["SD_TDropshipSaleOrder_Invoice_TCD_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else
                {

                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_General.Common_TCD_Detail_Search(1, 1, BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder, Convert.ToInt32(ViewState["DropShipSaleOrderID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value), Convert.ToDateTime(dtpOrderDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpOrderDate.SelectedDate.ToString()))), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                    Session["SD_TDropshipSaleOrder_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
                    Session["SD_TDropshipSaleOrder_Invoice_TCD_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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
                    grdInvoiceTCD.DataSource = (Session["SD_TDropshipSaleOrder_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information];
                    grdInvoiceTCD.VirtualItemCount = (Session["SD_TDropshipSaleOrder_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count;
                    ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                    grdInvoiceTCD.DataBind();
                    //if (txtGrossAmount.Text != "" && txtGrossAmount.Text != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    //{
                    //    objWS_General = new WS_MetaCube.WS_General();
                    //    objWS_General.Calculate_Grid_Percentage_Amount(Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text), 0, (Session["SD_TDropshipSaleOrder_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information], (Session["SD_TDropshipSaleOrder_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_Slab_Information], (Session["SD_TDropshipSaleOrder_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_OtherTCD_Information], false);
                    //    grdInvoiceTCD.Rebind();
                    //}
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
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, null, grdInvoiceTCD, pconst_grdInvoiceTCD_Percentage, pconst_grdInvoiceTCD_Amount);
        }

        protected void grdInvoiceTCD_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdInvoiceTCD.DataSource = (Session["SD_TDropshipSaleOrder_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information];
            }
        }

        protected void grdInvoiceTCD_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdInvoiceTCD, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdInvoiceTCD, e, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution);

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
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdInvoiceTCD_Amount, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdInvoiceTCD_Percentage, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
                //(item[pconst_grdInvoiceTCD_GeneralLedgerAccount].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdInvoiceTCD_GeneralLedgerAccount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (e.Item as GridEditableItem), grdInvoiceTCD, pconst_grdInvoiceTCD_Percentage, pconst_grdInvoiceTCD_Amount);
            }
        }

        //Change
        protected void grdInvoiceTCD_CustomAggregate(object sender, GridCustomAggregateEventArgs e)
        {
            double varTotalAmount = 0;
            double varDiscountAmount = 0;
            double varSuspenseAmount = 0;
            if ((Session["SD_TDropshipSaleOrder_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count > 0)
            {
                foreach (DataRow row in (Session["SD_TDropshipSaleOrder_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows)
                {
                    if (Convert.ToByte(row["TCDTypeID"]) != (byte)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Discount && Convert.ToBoolean(row["HasEffectOnNetRate"]) == true)
                    {
                        varTotalAmount = varTotalAmount + Convert.ToDouble(row[pconst_grdItemInformation_Amount].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : row[pconst_grdItemInformation_Amount].ToString());
                    }
                    if (Convert.ToByte(row["TCDTypeID"]) == (byte)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Discount)
                    {
                        varDiscountAmount = varDiscountAmount + Convert.ToDouble(row[pconst_grdItemInformation_Amount].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : row[pconst_grdItemInformation_Amount].ToString());
                    }
                    if (Convert.ToBoolean(row["HasEffectOnNetRate"]) == false)
                    {
                        varSuspenseAmount = varSuspenseAmount + Convert.ToDouble(row[pconst_grdItemInformation_Amount].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : row[pconst_grdItemInformation_Amount].ToString());
                    }
                }
                if (e.Column.UniqueName == pconst_grdInvoiceTCD_Amount)
                {
                    e.Result = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varTotalAmount.ToString());
                    txtTCDAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varTotalAmount.ToString());
                    txtDiscountAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varDiscountAmount.ToString());
                    txtSuspenseAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varSuspenseAmount.ToString());
                    txtNetAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, objWS_General.Compute_Net_Amount_New(Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAdjustmentAmount.Text)), Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtGrossAmount.Text)), (Session["SD_TDropshipSaleOrder_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information]).ToString());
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
            SQL_MyDataSet_Detail_Information = (Session["SD_TDropshipSaleOrder_Invoice_TCD_DataSet"] as DataSet);
            for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count; i++)
            {
                if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_SupplierIsMandatory]) == true && SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_SupplierID].ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    ajxmngr.Alert((ViewState["SD_TDropshipSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyThree]["Description"].ToString() + (i + 1).ToString());
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;

        }

        //change
        protected void btnCalculateTCD_Click(object sender, EventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            objWS_General = new WS_DentaSoft.WS_General();

            txtGrossAmount.Text = ViewState["GrossAmount"].ToString();
            txtTotalItemTCDAmount.Text = ViewState["TotalItemTCDAmount"].ToString();
            txtTotalItemDiscountAmount.Text = ViewState["TotalItemDiscountAmount"].ToString();

            if (txtGrossAmount.Text == "" || txtGrossAmount.Text == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TCDCalculation_Amount_Zero]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnCalculateTCD);
                //ViewState["Set_Edit_Delete_Column"] = true;
                //grdItemInformation.Rebind();
                return;
            }
            if (Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value) != 0)
            {
                if (Session["SD_TDropshipSaleOrder_Invoice_TCD_DataSet"] == null || (Session["SD_TDropshipSaleOrder_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count == 0 || Convert.ToInt32((Session["SD_TDropshipSaleOrder_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[0][pconst_grdInvoiceTCD_GroupTCDID].ToString()) != Convert.ToInt32(hdfGroupTCDID.Value))
                {
                    Set_Grid_Value_From_DataSet_Invoice_TCD(true, false);
                }

                if (objWS_General.Update_Into_TCD_Detail_DataSet_New((Session["SD_TDropshipSaleOrder_Invoice_TCD_DataSet"] as DataSet), grdInvoiceTCD, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, out SQL_MyDataSet_Detail_Information) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["SD_TDropshipSaleOrder_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
                    objWS_General.Calculate_Grid_Percentage_Amount(Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text), 0, SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_TCD_Information], SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_Slab_Information], SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_OtherTCD_Information], false);
                    grdInvoiceTCD.Rebind();
                    CalculateTCDAmount((Session["SD_TDropshipSaleOrderDetail_Dataset"] as DataSet), Convert.ToDouble(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text), Convert.ToDouble(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text));
                }
            }
        }

        private void CalculateTCDAmount(DataSet SQL_MyDataSet_Detail_Information, double varInvoiceTCDAmount, double varGrossAmount)
        {
            for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_tdropshipsaleorderdetail].Rows.Count; i++)
            {
                if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_tdropshipsaleorderdetail].Rows[i][pconst_grdItemInformation_Delete]) == false)
                {
                    double varAmount = Convert.ToDouble(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_tdropshipsaleorderdetail].Rows[i][pconst_grdItemInformation_Amount]);
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_tdropshipsaleorderdetail].Rows[i][pconst_grdItemInformation_TCDAmount] = ((varAmount * varInvoiceTCDAmount) / varGrossAmount);
                }
            }
            Session["SD_TDropshipSaleOrderDetail_Dataset"] = SQL_MyDataSet_Detail_Information;
        }
        # endregion


        //protected void calOrderDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceOrderDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, calOrderDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(txtOrderDate);
        //}

        //protected void calEntryDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceEntryDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, calEntryDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(txtEntryDate);
        //}

        //protected void calCustRefDocDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceCustRefDocDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, calCustRefDocDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(txtCustRefDocDate);
        //}

        //protected void calPricingDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pcePricingDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, calPricingDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(txtPricingDate);
        //}

        //protected void ValidateSelectedDate_TextChanged(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        System.DateTime varSelectedDate;
        //        if (System.DateTime.TryParse(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (sender as TextBox).Text), out varSelectedDate) == false)
        //        {
        //            (sender as TextBox).Text = "";
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
        //        }
        //        else
        //        {
        //            (sender as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(varSelectedDate).ToShortDateString());
        //            Set_Focus_To_Next_Control(sender as TextBox);
        //            Set_Calendar_Property(sender as TextBox, varSelectedDate);
        //        }
        //    }
        //    catch
        //    {
        //        (sender as TextBox).Text = "";
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
        //        throw;
        //    }
        //}

        //protected void calRequiredDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    GridEditableItem itm = (sender as Calendar).NamingContainer as GridEditableItem;
        //    PopupControlExtender pceRequiredDate = (PopupControlExtender)(sender as Calendar).Parent.FindControl("pceRequiredDate");
        //    pceRequiredDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (sender as Calendar).SelectedDate.ToShortDateString()));

        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (itm[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_CustomerBranchCode].UniqueName].Controls[0] as TextBox));

        //}
        //protected void txtRequiredDate_TextChanged(object sender, EventArgs e)
        //{
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    try
        //    {
        //        GridEditableItem itm = (sender as TextBox).NamingContainer as GridEditableItem;

        //        System.DateTime varSelectedDate;
        //        if (System.DateTime.TryParse(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (sender as TextBox).Text), out varSelectedDate) == false)
        //        {
        //            (sender as TextBox).Text = "";

        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
        //        }
        //        else
        //        {
        //            (sender as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(varSelectedDate).ToShortDateString());
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (itm[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_CustomerBranchCode].UniqueName].Controls[0] as TextBox));
        //            (itm[pconst_grdItemInformation_RequiredDate].FindControl("calRequiredDate") as Calendar).SelectedDate = varSelectedDate;
        //            (itm[pconst_grdItemInformation_RequiredDate].FindControl("calRequiredDate") as Calendar).VisibleDate = varSelectedDate;
        //        }
        //    }
        //    catch
        //    {
        //        (sender as TextBox).Text = "";
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
        //        throw;
        //    }
        //}

        //protected void calRequiredDate_VisibleMonthChanged(object sender, MonthChangedEventArgs e)
        //{
        //    Page page = HttpContext.Current.CurrentHandler as Page;

        //    GridEditableItem itm = (sender as Calendar).NamingContainer as GridEditableItem;
        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (itm[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_RequiredDate].UniqueName].FindControl("txtRequiredDate") as RadDateTimePicker));

        //}

        //private void Set_Calendar_Property(object sender, DateTime varDate)
        //{
        //    if ((sender as TextBox).ID == txtOrderDate.ID)
        //    {
        //        calOrderDate.VisibleDate = varDate;
        //        calOrderDate.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == txtEntryDate.ID)
        //    {
        //        calEntryDate.VisibleDate = varDate;
        //        calEntryDate.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == txtCustRefDocDate.ID)
        //    {
        //        calCustRefDocDate.VisibleDate = varDate;
        //        calCustRefDocDate.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == txtPricingDate.ID)
        //    {
        //        calPricingDate.VisibleDate = varDate;
        //        calPricingDate.SelectedDate = varDate;
        //    }
        //}
        protected void Set_Cmb(string varCurrency)
        {
            if (varCurrency != null)
            {
                cmbCurrency.Enabled = false;
            }
            else
            {
                cmbCurrency.Enabled = true;
            }
        }
    }
}
