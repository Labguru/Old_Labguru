using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using Telerik.Web.UI;
using System.Collections;
using System.Threading;
using CrystalDecisions.CrystalReports.Engine;
using AjaxControlToolkit;
using System.IO;
using System.Data.OleDb;
//using Microsoft.Office.Interop.Excel;

namespace DentaSoft.MaterialManagement
{
    public partial class pg_mm_TDirectSale : System.Web.UI.Page
    {
        //***** Replace MM_TDirectSaleDetail With the your table name
        //*** Replace WS_MaterialManagement With Your Module Name
        // sanjay*** Add Form related Message In Table.

        #region Varibles_Declaration

        const byte pconstDataSet_Table_MM_TDirectSale = 0;
        const byte pconstDataSet_Table_MM_TDirectSaleDetail = 0;
        const byte pconstDataSet_Table_Invoice_TCD_Information = 0;
        const byte pconstDataSet_Table_Invoice_Slab_Information = 1;
        const byte pconstDataSet_Table_Invoice_OtherTCD_Information = 2;

        //*** Changes required if module is different
        WS_DentaSoft.WS_MaterialManagement objWS_MaterialManagement;
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        WS_DentaSoft.WS_Admin objWS_Admin;
        WS_DentaSoft.WS_Common objWS_Common;
        WS_DentaSoft.WS_General objWS_General;
        WS_DentaSoft.WS_Reports objWS_Report;
        WS_DentaSoft.WS_Finance objWS_Finance;
        WS_DentaSoft.WS_Account objWS_Account;
        int pvarDataSet_RowCounter;
        const string pconst_grdBlankSpace = "&nbsp;";
        const string pconst_grdItemInformation_Edit = "Edit";
        const string pconst_grdItemInformation_Delete = "Delete";
        const string pconst_grdItemInformation_DirectSaledetailID = "DirectSaledetailID";
        const string pconst_grdItemInformation_ReferenceID = "ReferenceID";
        const string pconst_grdItemInformation_DirectSaleID = "DirectSaleID";
        const string pconst_grdItemInformation_SerialNo = "SerialNo";
        const string pconst_grdItemInformation_BarcodeID = "BarcodeID";
        const string pconst_grdItemInformation_BarcodeDetailID = "BarcodeDetailID";
        const string pconst_grdItemInformation_BarcodeNo = "BarcodeNo";
        const string pconst_grdItemInformation_ItemID = "ItemID#";
        const string pconst_grdItemInformation_ItemCode = "ItemCode";
        const string pconst_grdItemInformation_Item = "Item";

        const string pconst_grdItemInformation_UOMID = "UOMID#";
        const string pconst_grdItemInformation_UOMCode = "UOMCode@";
        const string pconst_grdItemInformation_UOM = "UOM$";

        const string pconst_grdItemInformation_SaleUOMID = "SaleUOMID#";
        const string pconst_grdItemInformation_SaleUOMCode = "SaleUOMCode";
        const string pconst_grdItemInformation_SaleUOM = "SaleUOM";

        const string pconst_grdItemInformation_Weight = "Weight";

        const string pconst_grdItemInformation_DecimalAllowed = "DecimalAllowed";
        const string pconst_grdItemInformation_Units = "Units#";
        const string pconst_grdItemInformation_Rate = "Rate";
        const string pconst_grdItemInformation_Discount1 = "Discount";

        const string pconst_grdItemInformation_Amount = "Amount";

        const string pconst_grdItemInformation_IGSTRate = "IGSTRate";
        const string pconst_grdItemInformation_IGSTAmount = "IGSTAmount";
        const string pconst_grdItemInformation_CGSTRate = "CGSTRate";
        const string pconst_grdItemInformation_CGSTAmount = "CGSTAmount";
        const string pconst_grdItemInformation_SGSTRate = "SGSTRate";
        const string pconst_grdItemInformation_SGSTAmount = "SGSTAmount";

        const string pconst_grdItemInformation_EmployeeID = "EmployeeID";
        const string pconst_grdItemInformation_EmployeeCode = "EmployeeCode";
        const string pconst_grdItemInformation_Employee = "Employee";
        //New Changes As per Shelves Inventory on 17.10.2018 By Vivek
        const string pconst_grdItemInformation_ShelvesID = "ShelvesID";
        const string pconst_grdItemInformation_ShelvesCode = "ShelvesCode";
        const string pconst_grdItemInformation_Shelves = "Shelves";
        const string pconst_grdItemInformation_BarcodeshelvesID = "BarcodeshelvesID";


        const string pconst_grdItemInformation_Remark = "Remark";

        const string pconst_grdItemInformation_TCDAmount = "TCD";
        const string pconst_grdItemInformation_TCAmount = "TCAmount";
        const string pconst_grdItemInformation_Discount = "ItemTCDDiscountAmount";

        const string pconst_grdItemInformation_Createdby = "Createdby";
        const string pconst_grdItemInformation_CreationDate = "CreationDate";
        const string pconst_grdItemInformation_ModifyBy = "ModifyBy";
        const string pconst_grdItemInformation_ModificationDate = "ModificationDate";
        const string pconst_grdItemInformation_ProductStructerDetailWise = "ProductStructerDetailWise";
        const string pconst_grdItemInformation_ConsumedUnits = "ConsumedUnits";
        const string pconst_grdItemInformation_ConsumableUnits = "ConsumableUnits";
        const string pconst_grdItemInformation_Maximum = "Maximum";
        const string pconst_grdItemInformation_Minimum = "Minimum";
        const string pconst_grdItemInformation_FixedRate = "FixedRate";
        const string pconst_grdItemInformation_TransactionDate1 = "TransactionDate1";

        const int pconst_grdItemInformation_ColIndex_Edit = 0;
        const int pconst_grdItemInformation_ColIndex_Delete = 1;
        const int pconst_grdItemInformation_ColIndex_SerialNo = 2;
        const int pconst_grdItemInformation_ColIndex_DirectSaledetailID = 3;
        const int pconst_grdItemInformation_ColIndex_ReferenceID = 4;
        const int pconst_grdItemInformation_ColIndex_DirectSaleID = 5;
        const int pconst_grdItemInformation_ColIndex_BarcodeID = 6;
        const int pconst_grdItemInformation_ColIndex_BarcodeNo = 7;
        const int pconst_grdItemInformation_ColIndex_ItemID = 8;
        const int pconst_grdItemInformation_ColIndex_ItemCode = 9;
        const int pconst_grdItemInformation_ColIndex_Item = 10;
        const int pconst_grdItemInformation_ColIndex_UOMID = 11;
        const int pconst_grdItemInformation_ColIndex_UOMCode = 12;
        const int pconst_grdItemInformation_ColIndex_UOM = 13;

        const int pconst_grdItemInformation_ColIndex_SaleUOMID = 14;
        const int pconst_grdItemInformation_ColIndex_SaleUOMCode = 15;
        const int pconst_grdItemInformation_ColIndex_SaleUOM = 16;

        const int pconst_grdItemInformation_ColIndex_Weight = 17;

        const int pconst_grdItemInformation_ColIndex_DecimalAllowed = 18;
        const int pconst_grdItemInformation_ColIndex_ConsumableUnits = 19;
        const int pconst_grdItemInformation_ColIndex_Units = 20;
        const int pconst_grdItemInformation_ColIndex_Rate = 21;
        const int pconst_grdItemInformation_ColIndex_Discount1 = 22;
        const int pconst_grdItemInformation_ColIndex_Amount = 23;
        const int pconst_grdItemInformation_ColIndex_EmployeeID = 24;
        const int pconst_grdItemInformation_ColIndex_EmployeeCode = 25;
        const int pconst_grdItemInformation_ColIndex_Employee = 26;

        const int pconst_grdItemInformation_ColIndex_TCD = 33;
        const int pconst_grdItemInformation_ColIndex_TCAmount = 34;
        const int pconst_grdItemInformation_ColIndex_Discount = 35;
        const int pconst_grdItemInformation_ColIndex_FinalAmount = 36;

        const int pconst_grdItemInformation_ColIndex_ShelvesID = 37;
        const int pconst_grdItemInformation_ColIndex_ShelvesCode = 38;
        const int pconst_grdItemInformation_ColIndex_Shelves = 39;
        const int pconst_grdItemInformation_ColIndex_BarcodeshelvesID = 40;


        const int pconst_grdItemInformation_ColIndex_Remark = 41;

        const int pconst_grdItemInformation_ColIndex_Createdby = 42;
        const int pconst_grdItemInformation_ColIndex_CreationDate = 43;
        const int pconst_grdItemInformation_ColIndex_ModifyBy = 44;
        const int pconst_grdItemInformation_ColIndex_ModificationDate = 45;
        const int pconst_grdItemInformation_ColIndex_ConsumedUnits = 46;
        const int pconst_grdItemInformation_ColIndex_BarcodeDetailID = 47;
        const int pconst_grdItemInformation_ColIndex_ConsumptionReturn = 48;
        const int pconst_grdItemInformation_ColIndex_UpdateRate = 48;
        const int pconst_grdItemInformation_ColIndex_Maximum = 49;
        const int pconst_grdItemInformation_ColIndex_Minimum = 50;
        const int pconst_grdItemInformation_ColIndex_FixedRate = 51;
        const int pconst_grdItemInformation_ColIndex_TransactionDate1 = 52;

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
        const string pconst_grdInvoiceTCD_CalculateGST = "CalculateGST";

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button(((ViewState["MM_DirectSale_Dataset"] as DataSet) == null ? null : (ViewState["MM_DirectSale_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectSale]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
                BL_Common.Form_Common_Method.Set_Navigate_Button(((ViewState["MM_DirectSale_Dataset"] as DataSet) == null ? null : (ViewState["MM_DirectSale_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectSale]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton_Top);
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
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["MM_TDirectSale_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["MM_TDirectSale_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton, true);
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["MM_TDirectSale_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["MM_TDirectSale_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton_Top, true);
                //   BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New1(pnlOperationButton, (ViewState["MM_TDirectSale_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
                //   BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New1(pnlOperationButton_Top, (ViewState["MM_TDirectSale_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion


        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button enum_Operation_Button)
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            objWS_Admin = new WS_DentaSoft.WS_Admin();
            objWS_Common = new WS_DentaSoft.WS_Common();
            DataSet Sql_MyDataSet = new DataSet();
            Sql_MyDataSet = (DataSet)ViewState["MM_DirectSale_Dataset"];

            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["MM_TDirectSale_Detail"];
            pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

            DateTime varEffectiveFrom;
            DateTime varEffectiveTo;
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            objWS_Finance = new WS_DentaSoft.WS_Finance();
            try
            {

                if (txtAdjustmentAmount.Text != "" && txtAdjustmentAmount.Text != null)
                {
                    if (double.Parse(txtAdjustmentAmount.Text) > 0) //Adjustment Amount add by rupesh
                    {

                        if (objWS_Finance.Check_UsageGeleralLedgerAccountExists(
                            Convert.ToDateTime(dtpTransactionDate.SelectedDate),
                            2,
                            Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)
                            ) == false)
                        {
                            ajxmngr.Alert("Geleral Ledger Account Not Exists For Adjustment Amount");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionnumber);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }



                //System Adj Round Off Checking 
                if (objWS_Finance.Check_UsageGeleralLedgerAccountExists(
                    Convert.ToDateTime(dtpTransactionDate.SelectedDate),
                    7,
                    Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)
                    ) == false)
                {
                    ajxmngr.Alert("Geleral Ledger Account Not Exists For System Adjustment Amount");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionnumber);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }


                //if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdItemInformation, (ViewState["MM_TDirectSale_Detail"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdItemInformation_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdItemInformation_ColIndex_BarcodeNo, pconst_grdItemInformation_ColIndex_BarcodeID, 35) == false)
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}
                //  Repeated as Change Vivek 14.09.2018\\
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdItemInformation, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["MM_TDirectSale_Detail"] as DataSet).Tables[0], pconst_grdItemInformation_ColIndex_DirectSaledetailID, pconst_grdItemInformation_ColIndex_Delete, false, pconst_grdItemInformation_ColIndex_BarcodeID, pconst_grdItemInformation_ColIndex_BarcodeNo, pconst_grdItemInformation_ColIndex_ShelvesID, pconst_grdItemInformation_ColIndex_BarcodeDetailID) == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Form_Common_Method.TransactionNumber_Validation(Session, ajxmngr, Convert.ToInt32(txtTransactionnumber.Text.Trim().Length), Convert.ToInt32(cmbNumberingSystem.SelectedValue), Convert.ToBoolean(ViewState["ScreenInEditMode"])) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionnumber);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }


                if (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Delete)
                {
                    if (Convert.ToByte(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[(int)ViewState["DataSet_RowCounter"]]["StatusID"]) != Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh))
                    {
                        ajxmngr.Alert((ViewState["MM_TDirectSale_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString());
                        //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }

                if (Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExchangeRate.Text) == 0)
                {
                    ajxmngr.Alert((ViewState["PP_TCustomerInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                bool CheckIsPINewOrOld = false;
                if (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Save || enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize)
                {

                    if ((objLogin_Information.LoginCompanyCode == "IDL" && objLogin_Information.LoginOrganizationUnitID == (int)BL_Common.Common.Enum_OU.Vedia_Solutions) &&
                         (Convert.ToInt32(cmbSaleOrderSource.SelectedValue == "" ? "0" : cmbSaleOrderSource.SelectedValue) == Convert.ToInt32(BL_Common.Common.Const_Common_SaleOrderSource_Export))
                    && (dtpTransactionDate.SelectedDate < dtpRefDocDate.SelectedDate))
                    {
                        ajxmngr.Alert("Transaction Date cannot be less than Normal Sale Order date");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpTransactionDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    varEffectiveFrom = Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text));
                    varEffectiveTo = Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text));

                    if (BL_Common.Form_Common_Method.TransactionDate_Validation(Session, ajxmngr, lblTransactionDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(dtpTransactionDate.SelectedDate), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToInt32(cmbNumberingSystem.SelectedValue), varEffectiveFrom, varEffectiveTo) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpTransactionDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    //if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize ? true : false), false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["MM_TDirectSale_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    //{
                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //}
                    byte varSituationID = (byte)BL_Common.Common.Enum_SituationID.None;
                    Page page = HttpContext.Current.CurrentHandler as Page;

                    DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale)] as DataSet);

                    if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Material_Management), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale), Convert.ToInt32(ViewState["DirectSaleID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), varSituationID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {

                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale)] = SQL_MyDataSet_MultiLanguage_Information;
                    if ((enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Save))// && cmbStatus.SelectedValue == Convert.ToString((byte)BL_Common.Common.Enum_Common_Status.Authorize) || cmbStatus.SelectedValue == Convert.ToString((byte)BL_Common.Common.Enum_Common_Status.ShortClose)) || enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize)
                    {

                        objWS_Finance = new WS_DentaSoft.WS_Finance();
                        if (objWS_Finance.Check_Accountdefination_GL(Convert.ToInt32(ViewState["ModuleReferenceID"]),
                            Convert.ToByte(cmbCurrency.SelectedValue),
                            Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer),
                            Convert.ToByte(BL_Common.Common.Enum_Auto_Common_Onetimeregular.Regular),
                            Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                            Convert.ToDateTime(dtpTransactionDate.SelectedDate),
                            Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)) == false)
                        {
                            ajxmngr.Alert("Customer Account is not available");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                        objWS_Finance = new WS_DentaSoft.WS_Finance();
                        if (objWS_Finance.Check_Accountdefination_GL(Convert.ToInt32(ViewState["ModuleReferenceID"]),
                            Convert.ToByte(cmbCurrency.SelectedValue),
                            Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MChartOfAccount),
                            Convert.ToByte(BL_Common.Common.Enum_Auto_Common_Onetimeregular.Regular),
                            Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                            Convert.ToDateTime(dtpTransactionDate.SelectedDate),
                            Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)) == false)
                        {
                            ajxmngr.Alert("Customer Account is not available");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                        string[] varGSTEffectiveDate = Convert.ToString(BL_Common.Common.Const_GSTEffectiveDate_DirectSale).Split('-').ToArray();
                        DateTime newGSTEffectDate = new DateTime(Convert.ToInt32(varGSTEffectiveDate[0]), Convert.ToInt32(varGSTEffectiveDate[1]), Convert.ToInt32(varGSTEffectiveDate[2]));


                        if (Convert.ToDateTime(dtpTransactionDate.SelectedDate).Date <= newGSTEffectDate.Date)
                        {
                            if (txtSaleTypeGroupCode.Text == "")
                            {
                                ajxmngr.Alert("Please Provide Sale Type Group Code.");
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleTypeGroupCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                            }
                        }




                        //if (BL_Common.Form_Common_Method.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MSaleTypeGroup), Convert.ToInt32(hdfSaleTypeGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleTypeGroupID.Value),
                        //       Convert.ToInt32(ViewState["ModuleReferenceID"]), 0, 0, 0, 0, Convert.ToInt32(cmbCurrency.SelectedValue), 0,
                        //      Convert.ToDateTime(dtpTransactionDate.SelectedDate), (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Purchase, (byte)BL_Common.Common.Enum_DebitCredit.Debit, Convert.ToByte(BL_Common.Common.Enum_SituationID.None)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                        //{
                        //    ajxmngr.Alert("Applied General Ledger Account is not proper for : " + txtSaleTypeGroupCode.Text);
                        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleTypeGroupCode);
                        //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //}

                        //if (BL_Common.Form_Common_Method.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MCustomerGroupAccountDefination),
                        //    Convert.ToInt32(hdfCustomerID.Value == "" ? "0" : hdfCustomerID.Value), Convert.ToInt32(ViewState["ModuleReferenceID"]), objLogin_Information.LoginFinancialYearID,
                        //    objLogin_Information.LoginCompanyID, 0,
                        //     Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? "0" : hdfOrganizationUnitID.Value),
                        //    Convert.ToInt32(cmbCurrency.SelectedValue), 1, Convert.ToDateTime(dtpTransactionDate.SelectedDate),
                        //    (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Customer_Receivable_Account, 0,
                        //    Convert.ToByte(BL_Common.Common.Enum_SituationID.None)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                        //{
                        //    ajxmngr.Alert("Customer Receivable Account is not available");
                        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                        //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //}

                        if ((ViewState["Common_Invoice_TCD_DataSet_DirectSale"] as DataSet) != null && (ViewState["Common_Invoice_TCD_DataSet_DirectSale"] as DataSet).Tables[0].Rows.Count > 0)
                        {
                            for (int i = 0; i < (ViewState["Common_Invoice_TCD_DataSet_DirectSale"] as DataSet).Tables[0].Rows.Count; i++)
                            {
                                if (Convert.ToBoolean((ViewState["Common_Invoice_TCD_DataSet_DirectSale"] as DataSet).Tables[0].Rows[i][pconst_grdItemInformation_Delete]) == false &&//Srinivas
                                                                                                                                                                                      //Srinivas- 20/09/2017...Discount effect not checking and subtracting from base amount on account effecting. 
                               Convert.ToByte((ViewState["Common_Invoice_TCD_DataSet_DirectSale"] as DataSet).Tables[0].Rows[i][pconst_grdInvoiceTCD_TCDTypeID]) != (byte)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Discount &&
                              BL_Common.Form_Common_Method.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCDAccountDefination), Convert.ToInt32((ViewState["Common_Invoice_TCD_DataSet_DirectSale"] as DataSet).Tables[0].Rows[i]["TCDID"]),
                                    Convert.ToInt32(ViewState["ModuleReferenceID"]), 0, 0, 0, 0, Convert.ToInt32(cmbCurrency.SelectedValue), 0,
                                    Convert.ToDateTime(dtpTransactionDate.SelectedDate), (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales, (byte)BL_Common.Common.Enum_DebitCredit.Credit, Convert.ToByte(BL_Common.Common.Enum_SituationID.None),
                                    Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)
) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                                {
                                    ajxmngr.Alert("Applied TCD Account is not available for : " + (ViewState["Common_Invoice_TCD_DataSet_DirectSale"] as DataSet).Tables[0].Rows[i]["TCD"]);
                                    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }

                            }
                        }

                        //COGS and sale account credit checking 

                        //Commented on 29 / 3 / 2017 as per new finance posting effect..
                        //if ((ViewState["MM_TDirectSale_Detail"] as DataSet) != null && (ViewState["MM_TDirectSale_Detail"] as DataSet).Tables[0].Rows.Count > 0)
                        //{
                        //    for (int i = 0; i < (ViewState["MM_TDirectSale_Detail"] as DataSet).Tables[0].Rows.Count; i++)
                        //    {
                        //        if (Convert.ToBoolean((ViewState["MM_TDirectSale_Detail"] as DataSet).Tables[0].Rows[i][pconst_grdItemInformation_Delete]) == false)
                        //        {
                        //            if (BL_Common.Form_Common_Method.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MItemAccountDefination), Convert.ToInt32((ViewState["MM_TDirectSale_Detail"] as DataSet).Tables[0].Rows[i]["ItemID"]),
                        //                Convert.ToInt32(ViewState["ModuleReferenceID"]), 0, 0, 0, 0, Convert.ToInt32(cmbCurrency.SelectedValue), (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.Regular,
                        //                Convert.ToDateTime(dtpTransactionDate.SelectedDate), (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.COGS_Account_Credit, (byte)BL_Common.Common.Enum_DebitCredit.Credit, Convert.ToByte(BL_Common.Common.Enum_SituationID.None)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                        //            {
                        //                ajxmngr.Alert("Applied COGS Account Credit is not available for Item: " + (ViewState["MM_TDirectSale_Detail"] as DataSet).Tables[0].Rows[i]["Item"]);
                        //                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //            }
                        //            if (BL_Common.Form_Common_Method.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MItemAccountDefination), Convert.ToInt32((ViewState["MM_TDirectSale_Detail"] as DataSet).Tables[0].Rows[i]["ItemID"]),
                        //                Convert.ToInt32(ViewState["ModuleReferenceID"]), 0, 0, 0, 0, Convert.ToInt32(cmbCurrency.SelectedValue), (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.Regular,
                        //                Convert.ToDateTime(dtpTransactionDate.SelectedDate), (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales_Account_Credit, (byte)BL_Common.Common.Enum_DebitCredit.Credit, Convert.ToByte(BL_Common.Common.Enum_SituationID.None)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                        //            {
                        //                ajxmngr.Alert("Applied Sale Account Credit is not available for Item: " + (ViewState["MM_TDirectSale_Detail"] as DataSet).Tables[0].Rows[i]["Item"]);
                        //                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //            }
                        //        }
                        //    }
                        //}
                    }

                    if ((ViewState["MM_TDirectSale_Detail"] as DataSet).Tables[0].Rows.Count > 0)
                    {
                        DateTime varDatetime = Convert.ToDateTime(objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate());


                        for (int i = 0; i < (ViewState["MM_TDirectSale_Detail"] as DataSet).Tables[0].Rows.Count; i++)
                        {

                            if (Convert.ToBoolean((ViewState["MM_TDirectSale_Detail"] as DataSet).Tables[0].Rows[i]["Delete"]) == false)
                            {
                                DateTime varImpressionDate = Convert.ToDateTime((ViewState["MM_TDirectSale_Detail"] as DataSet).Tables[0].Rows[i]["Transactiondate1"]);
                                string varImpNo = (ViewState["MM_TDirectSale_Detail"] as DataSet).Tables[0].Rows[i]["BarcodeNo"].ToString();

                                //DateTime vartime = Convert.ToDateTime(DateTime.Now.ToString("hh:mm:ss tt"));
                                DateTime vartime = Convert.ToDateTime(varDatetime.ToString("hh:mm:ss tt"));
                                DateTime vardate = Convert.ToDateTime(dtpTransactionDate.SelectedDate);
                                DateTime myDate = new DateTime(vardate.Year, vardate.Month, vardate.Day, vartime.Hour, vartime.Minute, vartime.Second);
                                if (myDate < varImpressionDate)
                                //if (varDatetime < varImpressionDate)
                                {
                                    //ajxmngr.Alert("Transaction date " + "(" + myDate.ToString() + ")" + " can not be less than Barcode Creation Date" + "(" + varImpressionDate.ToString() + ")" + " for Item Barcode " + varImpNo);
                                    ajxmngr.Alert("Transaction date can not be less than Barcode Creation Date" + "(" + varImpressionDate.ToShortDateString() + ")" + " for Item Barcode " + varImpNo);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }

                                string[] varGSTEffectiveDate = Convert.ToString(BL_Common.Common.Const_GSTEffectiveDate_DirectSale).Split('-').ToArray();
                                DateTime newGSTEffectDate = new DateTime(Convert.ToInt32(varGSTEffectiveDate[0]), Convert.ToInt32(varGSTEffectiveDate[1]), Convert.ToInt32(varGSTEffectiveDate[2]));


                                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                                DataSet dsMM_TDirectSale_GetItemGSTRate = new BL_Common.Form_Common_Method().Get_PurchaseOrSaleTypeGSTRate(Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale), Convert.ToInt32((ViewState["MM_TDirectSale_Detail"] as DataSet).Tables[0].Rows[i][pconst_grdItemInformation_ItemID.Remove(pconst_grdItemInformation_ItemID.Length - 1)]),
                                    Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(cmbCurrency.SelectedValue), 0
                                     , Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value));

                                if (dsMM_TDirectSale_GetItemGSTRate != null && dsMM_TDirectSale_GetItemGSTRate.Tables[1].Rows.Count > 0 && Convert.ToDateTime(dtpTransactionDate.SelectedDate).Date > newGSTEffectDate.Date)
                                {
                                    for (int j = 0; j < dsMM_TDirectSale_GetItemGSTRate.Tables[1].Rows.Count; j++)
                                    {
                                        if (BL_Common.Form_Common_Method.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCDAccountDefination), Convert.ToInt32(dsMM_TDirectSale_GetItemGSTRate.Tables[1].Rows[j]["TCDID"]),
                                            Convert.ToInt32(ViewState["ModuleReferenceID"]), 0, 0, 0, 0, Convert.ToInt32(cmbCurrency.SelectedValue), 0,
                                            Convert.ToDateTime(dtpTransactionDate.SelectedDate), (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales,
                                            (byte)BL_Common.Common.Enum_DebitCredit.Credit, Convert.ToByte(BL_Common.Common.Enum_SituationID.None),
                                             Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                                        {
                                            ajxmngr.Alert("Applied TCD Account is not available for : " + dsMM_TDirectSale_GetItemGSTRate.Tables[1].Rows[j]["TypeCode"]);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }

                                        if (BL_Common.Form_Common_Method.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MSaleType), Convert.ToInt32(dsMM_TDirectSale_GetItemGSTRate.Tables[1].Rows[j]["TypeID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : dsMM_TDirectSale_GetItemGSTRate.Tables[1].Rows[j]["TypeID"].ToString()),
                                          Convert.ToInt32(ViewState["ModuleReferenceID"]), 0, 0, 0, 0, Convert.ToInt32(cmbCurrency.SelectedValue), 0,
                                         Convert.ToDateTime(dtpTransactionDate.SelectedDate), (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales, (byte)BL_Common.Common.Enum_DebitCredit.Credit, Convert.ToByte(BL_Common.Common.Enum_SituationID.None),
                                          Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                                        {
                                            ajxmngr.Alert("Applied General Ledger Account is not proper for : " + dsMM_TDirectSale_GetItemGSTRate.Tables[1].Rows[j]["TypeCode"].ToString());
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                    }
                                }
                                decimal varExchangeRate = Convert.ToDecimal(txtExchangeRate.Text == "" ? "1" : txtExchangeRate.Text);
                                varExchangeRate = varExchangeRate == 0 ? 1 : varExchangeRate;
                                string varMSG = objWS_MaterialManagement.MM_TDirectSale_Saving_Rate_Validations_Detail(
                                       objLogin_Information.LoginReferenceID, varExchangeRate, Convert.ToInt32((ViewState["MM_TDirectSale_Detail"] as DataSet).Tables[0].Rows[i][pconst_grdItemInformation_BarcodeID]), Convert.ToInt32((ViewState["MM_TDirectSale_Detail"] as DataSet).Tables[0].Rows[i][pconst_grdItemInformation_BarcodeDetailID]),
                                       Convert.ToString((ViewState["MM_TDirectSale_Detail"] as DataSet).Tables[0].Rows[i][pconst_grdItemInformation_BarcodeNo]), Convert.ToInt32((ViewState["MM_TDirectSale_Detail"] as DataSet).Tables[0].Rows[i]["ItemID"]), 0,
                                       (Convert.ToDecimal((ViewState["MM_TDirectSale_Detail"] as DataSet).Tables[0].Rows[i][pconst_grdItemInformation_Amount].ToString() == "" ? "0" : (ViewState["MM_TDirectSale_Detail"] as DataSet).Tables[0].Rows[i][pconst_grdItemInformation_Amount]) -
                                       Convert.ToDecimal((ViewState["MM_TDirectSale_Detail"] as DataSet).Tables[0].Rows[i][pconst_grdItemInformation_Discount].ToString() == "" ? "0" : (ViewState["MM_TDirectSale_Detail"] as DataSet).Tables[0].Rows[i][pconst_grdItemInformation_Discount])) /
                                        (Convert.ToDecimal((ViewState["MM_TDirectSale_Detail"] as DataSet).Tables[0].Rows[i]["Units"].ToString() == "" ? "0" : (ViewState["MM_TDirectSale_Detail"] as DataSet).Tables[0].Rows[i]["Units"]))
                                        * varExchangeRate,
                                       Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? "0" : hdfOrganizationUnitID.Value)
                                       );

                                if (varMSG != "")
                                {
                                    ajxmngr.Alert(varMSG);
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_Rate, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            }
                        }
                    }
                    //if ((cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse))))
                    //{

                    //    if (BL_Common.Form_Common_Method.EntryDate_Validation(Session, ajxmngr, lblReversalDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString())), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, hdfOUCalendarStartingDate.Value)))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    //    {
                    //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReversalDate);
                    //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //    }

                    //    if (BL_Common.Form_Common_Method.Check_InvoiveReciept_NumberingSystem(Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale_Reversal), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? "0" : hdfOrganizationUnitID.Value)) == true)
                    //    {
                    //        ajxmngr.Alert("Direct Sale Numbering System Not Available For Reversal");
                    //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave_Top);
                    //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //    }

                    //}
                    //if (Convert.ToByte(cmbStatus.SelectedValue) != Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled))
                    //{
                    if (BL_Common.Form_Common_Method.EntryDate_Validation_New(Session, ajxmngr, lblEntryDate, lblTransactionDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(
                        dtpEntryDate.SelectedDate), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)),
                        Convert.ToDateTime(dtpTransactionDate.SelectedDate)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdItemInformation, false) == false)
                    {
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (fuBtnUpload.HasFile == false)
                    {
                        if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["MM_TDirectSale_Detail"] as DataSet).Tables[0], pconst_grdItemInformation_ItemCode, pconst_grdItemInformation_Delete, false) == false)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }

                    //if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdItemInformation, (ViewState["MM_TDirectSale_Detail"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdItemInformation_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdItemInformation_ColIndex_ItemID, pconst_grdItemInformation_ColIndex_Item, pconst_grdItemInformation_ColIndex_UOMID, pconst_grdItemInformation_ColIndex_BarcodeNo, pconst_grdItemInformation_ColIndex_Units) == false)
                    //{
                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //}

                    //if ((enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize) || (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Save && (Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize))))
                    //{

                    byte varRetVal = 0;

                    varRetVal = objWS_MaterialManagement.MM_TDirectSale_SavingValidations(
                        Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)
                    );

                    switch (varRetVal)
                    {
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit]["Description"].ToString());
                                if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                                {
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionnumber);
                                }
                                else
                                {
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                }
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                    }

                    int varOutputRowCounter = 0;
                    decimal varMinimumRate = 0;
                    decimal varMaximumRate = 0;
                    varRetVal = objWS_Common.Saving_Validation(BL_Common.Common.Enum_GridType.EditDelete, BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale, (ViewState["MM_TDirectSale_Detail"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectSaleDetail], false,
                        Convert.ToDateTime(dtpTransactionDate.SelectedDate), 0, Convert.ToInt32(ViewState["ModuleReferenceID"]), 0, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, 0, 0, 0, 0, 0, 0, false, out varOutputRowCounter, out varMaximumRate, out varMinimumRate);

                    switch (varRetVal)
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
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_UOMCode, true);
                                }
                                else
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_UOM, true);
                                }
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }

                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UOM_NotConvertible:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UOM_NotConvertible]["Description"].ToString());
                                if (objLogin_Information.MultiLanguageSupported == true)
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_UOMCode, true);
                                }
                                else
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_UOM, true);
                                }
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }

                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_Seperated:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_Seperated]["Description"].ToString());
                                if (objLogin_Information.MultiLanguageSupported == true)
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_EmployeeCode, true);
                                }
                                else
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_Employee, true);
                                }
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotAssigned:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotAssigned]["Description"].ToString());
                                if (objLogin_Information.MultiLanguageSupported == true)
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_EmployeeCode, true);
                                }
                                else
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_Employee, true);
                                }
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                    }

                    if ((bool)ViewState["ScreenInEditMode"] == false && ViewState["StatusID"].ToString() != "2" && fuBtnUpload.HasFile == false)
                    {
                        objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                        decimal varReturnValue = 0;
                        DataTable dt;
                        string[] arr = new string[4];//changed array value '[1]' to '[2]'Srinivas
                        arr[0] = "BarcodeNo";
                        arr[1] = "BarcodeDetailID";//Srinivas
                        arr[2] = "ShelvesID";
                        arr[3] = "BarcodeshelvesID";//Srinivas
                        dt = SQL_MyDataSet_Detail_Information.Tables[0].DefaultView.ToTable(true, arr);


                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            // if (!dt.Rows[i]["BarcodeNo"].ToString().Contains("K")) //not needed now
                            {
                                object var;
                                var = SQL_MyDataSet_Detail_Information.Tables[0].Compute("sum(Units)", "Delete = false and BarcodeNo = '" + dt.Rows[i]["BarcodeNo"] + "' and BarcodeDetailID = " + dt.Rows[i]["BarcodeDetailID"]);
                                if (var is DBNull == false)
                                {
                                    varReturnValue = 0;
                                    //New Changes As per Shelves Inventory on 17.10.2018 By Vivek
                                    varReturnValue = objWS_MaterialManagement.MM_TDirectSale_SavingValidations_Detail(
                                       0,
                                       objLogin_Information.LoginReferenceID, objLogin_Information.NullDate,
                                       // 0, 0, //Commented by srinivas
                                       0, Convert.ToInt32(dt.Rows[i][pconst_grdItemInformation_BarcodeDetailID]),//Srinivas
                                       Convert.ToString(dt.Rows[i][pconst_grdItemInformation_BarcodeNo]), 0,
                                       0, Convert.ToInt32(dt.Rows[i][pconst_grdItemInformation_ShelvesID].ToString() == "" ? "0" : dt.Rows[i][pconst_grdItemInformation_ShelvesID].ToString()),
                                       Convert.ToInt32(dt.Rows[i][pconst_grdItemInformation_BarcodeshelvesID].ToString() == "" ? "0" : dt.Rows[i][pconst_grdItemInformation_BarcodeshelvesID].ToString())
                                       );

                                    if (varReturnValue == 0 || (Convert.ToDecimal(var) > varReturnValue && varReturnValue != 0))
                                    {
                                        ajxmngr.Alert("Not enough units to Sale for Barcode : " + dt.Rows[i][pconst_grdItemInformation_BarcodeNo].ToString());
                                        //BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_Units, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                }
                            }
                        }


                        if ((objLogin_Information.LoginCompanyCode == "IDL" && objLogin_Information.LoginOrganizationUnitID == (int)BL_Common.Common.Enum_OU.Vedia_Solutions) &&
                            (Convert.ToInt32(cmbSaleOrderSource.SelectedValue == "" ? "0" : cmbSaleOrderSource.SelectedValue) == Convert.ToInt32(BL_Common.Common.Const_Common_SaleOrderSource_Export)))
                        {
                            DataTable dtItemPackingSizeList = (DataTable)ViewState["dtItemPackingSizeList"];

                            for (int i = 0; i < dtItemPackingSizeList.Rows.Count; i++)
                            {
                                object varItemPackingSizeList;
                                varItemPackingSizeList = SQL_MyDataSet_Detail_Information.Tables[0].Compute("sum(Units)", "Delete = false and ItemID = " + dtItemPackingSizeList.Rows[i]["ItemID"]);


                                if (varItemPackingSizeList is DBNull == false)
                                {
                                    if (Convert.ToDecimal(dtItemPackingSizeList.Rows[i]["PackingSize"]) != 0
                                        && Convert.ToBoolean(dtItemPackingSizeList.Rows[i]["IsPINew"]) == false)
                                    {
                                        if ((Convert.ToDecimal(varItemPackingSizeList) % Convert.ToDecimal(dtItemPackingSizeList.Rows[i]["PackingSize"])) != 0)
                                        {
                                            DataRow[] dr = SQL_MyDataSet_Detail_Information.Tables[0].Select("ItemID =" + dtItemPackingSizeList.Rows[i]["ItemID"]);

                                            string varItemCode = dr[0]["ItemCode"].ToString();
                                            string varItem = dr[0]["Item"].ToString();
                                            ajxmngr.Alert("Total Units(" + Convert.ToInt32(varItemPackingSizeList) + ") for Item(" + varItemCode + " -- " + varItem + ") Should be Multiple of Sale Order Packing Size Units(" + Convert.ToInt32(dtItemPackingSizeList.Rows[i]["PackingSize"]) + ").");
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                    }
                                }


                            }

                            DataTable dtItemPackingSizeListAll = (DataTable)ViewState["dtItemPackingSizeListAll"];

                            DataRow[] dr1 = SQL_MyDataSet_Detail_Information.Tables[0].Select("Delete = true", "");

                            bool varIsExclude = false;
                            for (int i = 0; i < dtItemPackingSizeListAll.Rows.Count; i++)
                            {
                                string varPackingBarcodeNo = Convert.ToString(dtItemPackingSizeListAll.Rows[i]["BarcodeNo"]);

                                {
                                    foreach (DataRow row in dr1)
                                    {
                                        string varDetailBarcode = row["BarcodeNo"].ToString();

                                        if (varDetailBarcode == varPackingBarcodeNo)
                                        {
                                            varIsExclude = true;
                                        }

                                    }

                                    if (Convert.ToBoolean(dtItemPackingSizeListAll.Rows[i]["IsPIBarcode"]) == true && varIsExclude == false)
                                    {
                                        if (i > 0)
                                        {
                                            if (CheckIsPINewOrOld != Convert.ToBoolean(dtItemPackingSizeListAll.Rows[i]["IsPINew"]))
                                            {
                                                ajxmngr.Alert("Cannot be add Produce Item Barcodes new and old. Kindly add only Produce Item Barcode of new or old.");
                                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                            }
                                        }

                                        CheckIsPINewOrOld = Convert.ToBoolean(dtItemPackingSizeListAll.Rows[i]["IsPINew"]);
                                    }
                                }
                            }

                            DataSet dsSaleOrderBalanceUnits = (DataSet)ViewState["dsSaleOrderBalanceUnits"];

                            for (int i = 0; i < dsSaleOrderBalanceUnits.Tables[0].Rows.Count; i++)
                            {
                                object varItemUnits;
                                varItemUnits = SQL_MyDataSet_Detail_Information.Tables[0].Compute("sum(Units)", "Delete = false and ItemID = " + dsSaleOrderBalanceUnits.Tables[0].Rows[i]["ItemID"]);


                                if (varItemUnits is DBNull == false)
                                {
                                    if ((Convert.ToDecimal(varItemUnits) > Convert.ToDecimal(dsSaleOrderBalanceUnits.Tables[0].Rows[i]["BalanceUnits"])))
                                    {
                                        DataRow[] dr = SQL_MyDataSet_Detail_Information.Tables[0].Select("ItemID =" + dsSaleOrderBalanceUnits.Tables[0].Rows[i]["ItemID"]);

                                        string varItemCode = dr[0]["ItemCode"].ToString();
                                        string varItem = dr[0]["Item"].ToString();
                                        ajxmngr.Alert("Total Units(" + Convert.ToInt32(varItemUnits) + ") for Item(" + varItemCode + " -- " + varItem + ") cannot be greater than of Sale Order Balance Units(" + Convert.ToInt32(dsSaleOrderBalanceUnits.Tables[0].Rows[i]["BalanceUnits"]) + ").");
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                }
                            }
                        }

                    }

                    // }
                    //}
                }

                ViewState["PI_IsNew"] = CheckIsPINewOrOld;
                // ref Reverse...
                //if (Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse))
                //{
                //    int varReturnValue = 0;
                //    varReturnValue = (objWS_MaterialManagement.MM_TDirectSale_SavingValidations_Reve(Convert.ToInt32(ViewState["DirectSaleID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]),
                //        objLogin_Information.NullDate, 0, 0, "", 0, 0));
                //    if (varReturnValue == 1)
                //    {
                //        ajxmngr.Alert("Record Cannot be Reversed,Reference Exists !!!");
                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //    }
                //}

                DateTime gstEffectDate = new DateTime(2017, 7, 1);

                if (Convert.ToDateTime(dtpTransactionDate.SelectedDate).Date < gstEffectDate.Date && hdfSaleTypeID.Value != "" && hdfSaleTypeID.Value != "0")//GST Effect From 01st July, 2017
                {
                    if (BL_Common.Form_Common_Method.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MSaleType), Convert.ToInt32(hdfSaleTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleTypeID.Value),
                               Convert.ToInt32(ViewState["ModuleReferenceID"]), 0, 0, 0, 0, Convert.ToInt32(cmbCurrency.SelectedValue), 0,
                              Convert.ToDateTime(dtpTransactionDate.SelectedDate), (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Purchase, (byte)BL_Common.Common.Enum_DebitCredit.Debit, Convert.ToByte(BL_Common.Common.Enum_SituationID.None),
                               Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                    {
                        ajxmngr.Alert("Applied General Ledger Account is not proper for : " + txtSaleTypeGroupCode.Text);
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleTypeGroupCode);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }


                //Sale Type group Account Effevt Not Posting so below Code in commented
                //else
                //{
                //    if (new BL_Common.Form_Common_Method().Check_TCDPurchaseSale(Convert.ToDateTime(dtpTransactionDate.SelectedDate), Convert.ToInt32(cmbCurrency.SelectedValue), Convert.ToInt32(hdfSaleTypeGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleTypeGroupID.Value),
                //          objLogin_Information.LoginCompanyChartOfAccountID, objLogin_Information.LoginCompanyID, Convert.ToByte(BL_Common.Common.Enum_SituationID.One),
                //          Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)))
                //    {
                //        ajxmngr.Alert("Applied General Ledger Account is not proper for : " + txtSaleTypeGroupCode.Text);
                //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleTypeGroupCode);
                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //    }
                //}


                objWS_ProductionPlanning.Dispose();
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
        }

        #endregion

        #region Numbering_Type_Defined

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Numbering_Type_Defined()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (cmbNumberingSystem.Items.Count == BL_Common.Common.Const_Numberingsystem_ItemCount)
            {
                txtNumberingSystem.Text = "";
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumberingSystemNotExists]["Description"].ToString());
                if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            else
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information
            (
                int varDirectSaleDetailID,
                int varReferenceID,
                int varDirectSalelID,
                bool varFromClearScreen
            )
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdItemInformation);
                if (varDirectSalelID == 0 && varFromClearScreen == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdItemInformation);
                    ViewState["MM_TDirectSale_Detail"] = SQL_MyDataSet_Detail_Information;
                    ViewState["MM_TDirectSale_Detail"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else
                {
                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

                    SQL_MyDataSet_Detail_Information = objWS_MaterialManagement.MM_TDirectSale_Search_Detail_Information(varDirectSaleDetailID, varReferenceID, varDirectSalelID);

                    ViewState["MM_TDirectSale_Detail"] = SQL_MyDataSet_Detail_Information.Copy();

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

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Set_Grid_Value_From_DataSet_FirstTime()
        {
            DataSet SQL_My_DataSet;
            try
            {
                SQL_My_DataSet = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdItemInformation);
                ViewState["MM_TDirectSale_Detail"] = SQL_My_DataSet;
                grdItemInformation.DataSource = (DataSet)ViewState["MM_TDirectSale_Detail"];
                grdItemInformation.DataBind();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_My_DataSet = null;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        private void Set_Grid_Value_From_DataSet
           (
               int varDirectSaleDetailID,
                int varReferenceID,
                int varDirectSalelID,
                bool varFromClearScreen
           )
        {
            try
            {
                if (Search_Detail_Information(varDirectSaleDetailID, varReferenceID, varDirectSalelID, varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdItemInformation.DataSource = (DataSet)ViewState["MM_TDirectSale_Detail"];
                    grdItemInformation.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (ViewState["MM_DirectSale_Dataset"] as DataSet);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes

                ViewState["DirectSaleID"] = (ViewState["MM_DirectSale_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["DirectSaleID"].ToString();
                ViewState["ModuleReferenceID"] = (ViewState["MM_DirectSale_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();
                hdfModuleID.Value = (ViewState["MM_DirectSale_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["DirectSaleID"].ToString();
                //cmbStatus.SelectedValue = (ViewState["MM_DirectSale_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["StatusID"].ToString();
                cmbFormtoreceipt.SelectedValue = (ViewState["MM_DirectSale_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["FormID"].ToString();

                string varMode = (ViewState["MM_DirectSale_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["Mode"].ToString();
                cmbMode.Items.FindItemByText(varMode).Selected = true;

                txtText.Text = (ViewState["MM_DirectSale_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["Text"].ToString();
                txtFormSerialNo.Text = (ViewState["MM_DirectSale_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["FormSerialNo"].ToString();
                cmbTransactionType.SelectedValue = (ViewState["MM_DirectSale_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["TransactionType"].ToString();
                if (cmbTransactionType.SelectedValue != "0")
                {
                    cmbTransactionType.Enabled = false;
                }
                else
                {
                    cmbTransactionType.Enabled = true;
                }
                cmbMaterialType.SelectedValue = (ViewState["MM_DirectSale_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["MaterialTypeID"].ToString();
                // Added by Sudhir
                bool FinancialYearClose_New = BL_Common.Form_Common_Method.Check_FinancialYearClose_New_OR_Not(Convert.ToInt16(ViewState["ModuleReferenceID"]));
                objLogin_Information.FinancialYearClose_New = FinancialYearClose_New;
                // End

                if ((ViewState["MM_DirectSale_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["FormIssueDate"] == DBNull.Value)
                {
                    dtpFormIssueDate.SelectedDate = null;
                }
                else
                {
                    dtpFormIssueDate.SelectedDate = Convert.ToDateTime((ViewState["MM_DirectSale_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["FormIssueDate"]);
                }

                hdfOrganizationUnitID.Value = (ViewState["MM_DirectSale_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                txtOrganizationUnitCode.Text = (ViewState["MM_DirectSale_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"].ToString();
                txtOrganizationUnitDescription.Text = (ViewState["MM_DirectSale_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["OrganizationUnit"].ToString();
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnitCode.Enabled = false;
                cmbNumberingSystem.Items.Clear();

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);

                cmbNumberingSystem.SelectedValue = (ViewState["MM_DirectSale_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["NumberingsystemID"].ToString();
                txtNumberingSystem.Text = (ViewState["MM_DirectSale_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["Numberingsystem"].ToString();
                cmbNumberingSystem.Enabled = false;
                Set_Numbering_System_ViewState();

                txtTransactionnumber.Text = (ViewState["MM_DirectSale_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["Transactionnumber"].ToString();

                lblStatusSet.Text = (ViewState["MM_DirectSale_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["Status"].ToString();
                lblPIIsNewOrOld.Text = Convert.ToBoolean((ViewState["MM_DirectSale_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["PI_IsNew"]).ToString();
                txtReversalNumber.Text = (ViewState["MM_DirectSale_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["ReversalTransactionNumber"].ToString();

                //if (((ViewState["MM_DirectSale_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"]) == DBNull.Value)
                //{
                //    txtReversalDate.Text = "";
                //}
                //else
                //{
                //    txtReversalDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime((ViewState["MM_DirectSale_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"]).ToShortDateString());
                //}
                if (Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"] == DBNull.Value)
                {
                    dtpReversalDate.SelectedDate = null;
                }
                else
                {
                    dtpReversalDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"]);
                }
                if (Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["SOTransactionDate"] == DBNull.Value)
                {
                    dtpRefDocDate.SelectedDate = null;
                }
                else
                {
                    dtpRefDocDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["SOTransactionDate"]);
                }

                txtReversalRemark.Text = (ViewState["MM_DirectSale_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["ReversalRemark"].ToString();

                ViewState["ConfirmationPostBack_GetDetail"] = false;

                txtRemark.Text = (ViewState["MM_DirectSale_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["Remark"].ToString();
                //txtReferenceNumber.Text = (ViewState["MM_DirectSale_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"].ToString();
                txtShippingBillNo.Text = (ViewState["MM_DirectSale_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["ShippingBillNo"].ToString();
                txtPoNo.Text = (ViewState["MM_DirectSale_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["PurchaseOrderNo"].ToString();
                txtEwayBillNo.Text = (ViewState["MM_DirectSale_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["EwayBillNumber"].ToString();
                dtpTransactionDate.SelectedDate = Convert.ToDateTime((ViewState["MM_DirectSale_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["Transactiondate"]);

                if (Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["ShippingBillDate"] == DBNull.Value)
                {
                    dtpShippingBillDate.SelectedDate = null;
                }
                else
                {
                    dtpShippingBillDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["ShippingBillDate"]);
                }

                //<<rupesh
                dtpOperationalDate_Top.Value = Convert.ToDateTime((ViewState["MM_DirectSale_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["Transactiondate"]).ToString();
                dtpOperationalDate.Value = Convert.ToDateTime((ViewState["MM_DirectSale_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["Transactiondate"]).ToString();
                //>>
                ViewState["OldDate"] = dtpTransactionDate.SelectedDate;
                dtpEntryDate.SelectedDate = Convert.ToDateTime((ViewState["MM_DirectSale_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["EntryDate"]);

                hdfCustomerID.Value = (ViewState["MM_DirectSale_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["CustomerID"].ToString();
                txtCustomerCode.Text = (ViewState["MM_DirectSale_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["CustomerCode"].ToString();
                txtCustomer.Text = (ViewState["MM_DirectSale_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["Customer"].ToString();
                hdfBillingBranchID.Value = (ViewState["MM_DirectSale_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["CustomerBranchID"].ToString();
                txtBillingBranchCode.Text = (ViewState["MM_DirectSale_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["CustomerBranchCode"].ToString();
                txtBillingBranch.Text = (ViewState["MM_DirectSale_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["CustomerBranch"].ToString();
                hdfPayTermID.Value = (ViewState["MM_DirectSale_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["PayTermID"].ToString();
                txtPayTermCode.Text = (ViewState["MM_DirectSale_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["PayTermCode"].ToString();
                txtPayTerm.Text = (ViewState["MM_DirectSale_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["PayTerm"].ToString();
                hdfGroupTCDID.Value = (ViewState["MM_DirectSale_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["GroupTCDID"].ToString();
                txtGroupTCDCode.Text = (ViewState["MM_DirectSale_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["GroupTCDCode"].ToString();
                txtGroupTCD.Text = (ViewState["MM_DirectSale_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["GroupTCD"].ToString();
                txtGrossAmount.Text = (ViewState["MM_DirectSale_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["BaseAmount"].ToString();
                txtTCDAmount.Text = (ViewState["MM_DirectSale_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["TaxChargesAmount"].ToString();
                txtDiscount.Text = (ViewState["MM_DirectSale_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["DiscountAmount"].ToString();
                txtAdjustmentAmount.Text = (ViewState["MM_DirectSale_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["AdjustmentAmount"].ToString();
                txtNetAmount.Text = (ViewState["MM_DirectSale_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["NetAmount"].ToString();
                txtGSTAmount.Text = (ViewState["MM_DirectSale_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["GSTAmount"].ToString();
                txtGSTAmount_SC.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["GSTAmount_SC"].ToString());

                ViewState["GSTAmount_SC_IGST"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["GSTAmount_SC_IGST"].ToString());

                ViewState["GSTAmount_SC_CGST"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["GSTAmount_SC_CGST"].ToString());
                ViewState["GSTAmount_SC_SGST"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["GSTAmount_SC_SGST"].ToString());

                cmbCurrency.SelectedValue = (ViewState["MM_DirectSale_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["CurrencyID"].ToString();
                cmbCurrency.Enabled = false;
                if (Convert.ToByte(cmbCurrency.SelectedValue) == objLogin_Information.LocalCurrencyID)
                {
                    txtExchangeRate.ReadOnly = true;
                }
                else
                {
                    txtExchangeRate.ReadOnly = false;
                }
                txtExchangeRate.Text = (ViewState["MM_DirectSale_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["ExchangeRate"].ToString();

                hdfEmplyeeID.Value = (ViewState["MM_DirectSale_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["EmployeeID"].ToString();
                txtEmployeeCode.Text = (ViewState["MM_DirectSale_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["EmployeeCode"].ToString();
                txtEmployee.Text = (ViewState["MM_DirectSale_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["Employee"].ToString();
                txtRefDocNo.Text = (ViewState["MM_DirectSale_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["SOTransactionnumber"].ToString();


                hdfRefDocID.Value = (ViewState["MM_DirectSale_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["RefDocID"].ToString();
                hdfRefDocReferenceID.Value = (ViewState["MM_DirectSale_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["RefDocReferenceID"].ToString();
                cmbSaleOrderSource.SelectedValue = (ViewState["MM_DirectSale_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["SaleOrderSourceID"].ToString();

                //  cmbSaleOrderSource_SelectedIndexChanged(null, null);
                ChangeSaleOrderSource(false, null);
                hdfSaleTypeID.Value = (ViewState["MM_DirectSale_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["SaleTypeID"].ToString();
                hdfSaleTypeGroupID.Value = (ViewState["MM_DirectSale_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["SaleTypeGroupID"].ToString();

                DateTime gstEffectDate = new DateTime(2017, 7, 1);
                if (Convert.ToDateTime(dtpTransactionDate.SelectedDate).Date < gstEffectDate.Date && (bool)ViewState["ScreenInEditMode"] == true && hdfSaleTypeID.Value != "0")//GST Effect From 01st July, 2017
                {
                    txtSaleTypeGroupCode.Text = (ViewState["MM_DirectSale_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["SaleTypeCode"].ToString();
                    txtSaleTypeGroupDescription.Text = (ViewState["MM_DirectSale_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["SaleType"].ToString();
                }
                else
                {
                    txtSaleTypeGroupCode.Text = (ViewState["MM_DirectSale_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["SaleTypeGroupCode"].ToString();
                    txtSaleTypeGroupDescription.Text = (ViewState["MM_DirectSale_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["SaleTypeGroup"].ToString();
                }

                hdfTCDCode.Value = (ViewState["MM_DirectSale_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["TCDCode"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());

                ViewState["StatusID"] = Convert.ToByte(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["StatusID"]);
                Set_Grid_Value_From_DataSet(0, Convert.ToInt32(ViewState["ModuleReferenceID"]), Convert.ToInt32(ViewState["DirectSaleID"]), false);
                Get_Document_Amount(Convert.ToInt32(ViewState["DirectSaleID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]));
                ViewState["Set_Edit_Delete_Column"] = true;


                if (objLogin_Information.LoginCompanyCode == "IDL" && objLogin_Information.LoginOrganizationUnitID == (int)BL_Common.Common.Enum_OU.Vedia_Solutions)
                {
                    lnkbtnOtherInfo.Visible = true;
                    lnkbtnOtherInfo_Top.Visible = true;
                    lnkbtnPrintPackingBarcode_Top.Visible = true;
                    lnkbtnPrintPackingBarcode_Bottom.Visible = true;
                    lnkbtnPrintPackingList_Bottom.Visible = false;
                    lnkbtnPrintPackingList_Top.Visible = false;
                }
                else
                {
                    lnkbtnOtherInfo.Visible = false;
                    lnkbtnOtherInfo_Top.Visible = false;
                    lnkbtnPrintPackingBarcode_Top.Visible = false;
                    lnkbtnPrintPackingBarcode_Bottom.Visible = false;
                    lnkbtnPrintPackingList_Bottom.Visible = false;
                    lnkbtnPrintPackingList_Top.Visible = false;

                }

                if (Convert.ToBoolean(lblPIIsNewOrOld.Text) == false)
                {
                    lnkbtnPrintPackingBarcode_Top.Visible = true;
                    lnkbtnPrintPackingBarcode_Bottom.Visible = true;
                }
                else
                {
                    lnkbtnPrintPackingBarcode_Top.Visible = false;
                    lnkbtnPrintPackingBarcode_Bottom.Visible = false;
                }

                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    txtCustomerCode.Enabled = false;
                    imgbtnCustomer.Enabled = false;
                    txtSaleTypeGroupCode.Enabled = false;
                    imgbtnSaleTypeGroupCode.Enabled = false;
                }
                else
                {
                    txtCustomerCode.Enabled = true;
                    imgbtnCustomer.Enabled = true;
                    txtSaleTypeGroupCode.Enabled = true;
                    imgbtnSaleTypeGroupCode.Enabled = true;
                }

                Set_Numbering_System_ViewState();
                cmbNumberingSystem.Enabled = false;

                btnAccountEffect.Visible = true;
                btnAccountEffect_Top.Visible = true;





                //if (Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value) != 0)
                //{
                Set_Grid_Value_From_DataSet_Invoice_TCD(true, false, Convert.ToInt32(ViewState["DirectSaleTCDID"]), false);
                //}
                //else
                //{
                //    Set_Grid_Value_From_DataSet_Invoice_TCD(false, true, Convert.ToInt32(ViewState["DirectSaleTCDID"]));
                //}

                ActivateRelatedButtons();
                //Set_Reversal_Information(false);
                txtRefDocNo.ReadOnly = true;
                imgbtnRefDocNo.Enabled = false;
                rqfvtxtRefDocNo.Enabled = false;
                dtpRefDocDate.Enabled = false;
                //lblRefDocNo.Font.Bold = false;
                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblAuthorizedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["AuthorizedBy"].ToString();
                lblAuthorizationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["AuthorizationDate"].ToString());
                //lblShortCloseBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["ShortCloseBy"].ToString();
                //lblShortCloseDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["ShortCloseDate"].ToString());

                txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows.Count.ToString());
                txtRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows.Count.ToString());

                //if (Convert.ToByte(cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.Authorize)
                //{
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ConsumptionReturn].Visible = false;//Srinivas...Changed 'true' to 'false'
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_UpdateRate].Visible = false;
                // }
                // else
                //{
                //    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ConsumptionReturn].Visible = false;
                //    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_UpdateRate].Visible = false;
                // }

                if (Convert.ToDecimal(txtExchangeRate.Text) == 1)
                {
                    btnExportGST.Visible = false;
                    cmbInvoice.Enabled = false;
                    cmbInvoice1.Enabled = false;
                }
                else
                {
                    btnExportGST.Visible = true;
                    cmbInvoice.Enabled = true;
                    cmbInvoice1.Enabled = true;
                }

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionnumber);

            }
            catch (Exception ex)
            {
                Sql_MyDataSet = null;
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
            finally
            {
                Sql_MyDataSet = null;
            }
        }

        #endregion

        #region Update_Into_DataSet

        protected bool Update_Into_DataSet()
        {
            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            try
            {
                Sql_MyDataSet = (ViewState["MM_DirectSale_Dataset"] as DataSet);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                //Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["StatusID"] = cmbStatus.SelectedValue.ToString();
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["Transactionnumber"] = txtTransactionnumber.Text.Trim();
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["Transactiondate"] = Convert.ToDateTime(dtpTransactionDate.SelectedDate);
                //Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"] = txtReferenceNumber.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"] = Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"] = txtOrganizationUnitCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["OrganizationUnit"] = txtOrganizationUnitDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["ReversalTransactionNumber"] = txtReversalNumber.Text.Trim();
                //if (txtReversalDate.Text == "")
                //{
                //    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"] = DBNull.Value;
                //}
                //else
                //{
                //    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtReversalDate.Text);
                //}

                if (dtpReversalDate.SelectedDate == null)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString()));
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["ReversalRemark"] = txtReversalRemark.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["CustomerID"] = hdfCustomerID.Value == "" ? "0" : hdfCustomerID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["CustomerCode"] = txtCustomerCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["Customer"] = txtCustomer.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["CustomerBranchID"] = hdfBillingBranchID.Value == "" ? "0" : hdfBillingBranchID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["CustomerBranchCode"] = txtBillingBranchCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["CustomerBranch"] = txtBillingBranch.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["PayTermID"] = hdfPayTermID.Value == "" ? "0" : hdfPayTermID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["PayTermCode"] = txtPayTermCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["PayTerm"] = txtPayTerm.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["GroupTCDID"] = hdfGroupTCDID.Value == "" ? "0" : hdfGroupTCDID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["GroupTCDCode"] = txtGroupTCDCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["GroupTCD"] = txtGroupTCD.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["BaseAmount"] = txtGrossAmount.Text.Trim() == "" ? "0" : txtGrossAmount.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["TaxChargesAmount"] = txtTCDAmount.Text.Trim() == "" ? "0" : txtTCDAmount.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["DiscountAmount"] = txtDiscount.Text == "" ? "0" : txtDiscount.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["NetAmount"] = txtNetAmount.Text == "" ? "0" : txtNetAmount.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["GSTAmount"] = txtGSTAmount.Text == "" ? "0" : txtGSTAmount.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["GSTAmount_SC"] = txtGSTAmount_SC.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtGSTAmount_SC.Text.Trim());

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["GSTAmount_SC_IGST"] = ViewState["GSTAmount_SC_IGST"];

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["GSTAmount_SC_CGST"] = ViewState["GSTAmount_SC_CGST"];

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["GSTAmount_SC_SGST"] = ViewState["GSTAmount_SC_SGST"];



                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["AdjustmentAmount"] = txtAdjustmentAmount.Text == "" ? "0" : txtAdjustmentAmount.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["CurrencyID"] = cmbCurrency.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["FormID"] = cmbFormtoreceipt.SelectedValue;//AdDeD bY vIvEk
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["TransactionType"] = cmbTransactionType.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["MaterialTypeID"] = cmbMaterialType.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["Mode"] = cmbMode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["Text"] = txtText.Text.Trim();
                if (cmbTransactionType.SelectedValue != "0")
                {
                    cmbTransactionType.Enabled = false;
                }
                else
                {
                    cmbTransactionType.Enabled = true;
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["ExchangeRate"] = txtExchangeRate.Text == "" ? "0" : txtExchangeRate.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["EmployeeID"] = hdfEmplyeeID.Value == "" ? "0" : hdfEmplyeeID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["EmployeeCode"] = txtEmployeeCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["Employee"] = txtEmployee.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["SaleTypeGroupID"] = hdfSaleTypeGroupID.Value == "" ? "0" : hdfSaleTypeGroupID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["SaleTypeGroupCode"] = txtSaleTypeGroupCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["SaleTypeGroup"] = txtSaleTypeGroupDescription.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["ShippingBillNo"] = txtShippingBillNo.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemark.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["PurchaseOrderNo"] = txtPoNo.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["EwayBillNumber"] = txtEwayBillNo.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["TCDCode"] = hdfTCDCode.Value;


                if (dtpShippingBillDate.SelectedDate == null)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["ShippingBillDate"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["ShippingBillDate"] = dtpShippingBillDate.SelectedDate;
                }
                Sql_MyDataSet.AcceptChanges();

                ViewState["MM_DirectSale_Dataset"] = Sql_MyDataSet;
                //Set_Reversal_Information(false);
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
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
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            try
            {
                txtRemark.Text = "";
                ViewState["StatusID"] = 0;
                ViewState["DirectSaleID"] = 0;
                ViewState["DirectSaleTCDID"] = 0;
                ViewState["ModuleReferenceID"] = objLogin_Information.LoginReferenceID;
                ViewState["ConfirmationPostBack_GetDetail"] = false;
                ViewState["ConfirmationPostBack_dtpTransactionDate"] = false;
                ViewState["ActualRate"] = "";
                ViewState["FinalPurchaseRate"] = "";
                ViewState["IsCompleteSearch"] = false;
                if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                {
                    hdfOrganizationUnitID.Value = "";
                    txtOrganizationUnitCode.Text = "";
                    txtOrganizationUnitDescription.Text = "";
                    hdfOUCalendarStartingDate.Value = "";
                    txtOrganizationUnitCode.ReadOnly = false;
                    imgbtnOrganizationUnitCode.Enabled = true;
                    cmbNumberingSystem.Items.Clear();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }

                cmbNumberingSystem.Enabled = true;

                if (arrArgumentClearPage.GetUpperBound(0) == -1)
                {
                    cmbNumberingSystem.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    txtNumberingSystem.Text = "";
                }
                lblStatusSet.Text = "";
                lblPIIsNewOrOld.Text = "";
                //cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbFormtoreceipt.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbTransactionType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbMaterialType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                cmbMode.SelectedValue = "";
                txtText.Text = "";
                txtFormSerialNo.Text = "";
                dtpFormIssueDate.SelectedDate = null;
                txtTransactionnumber.Text = "";
                if (cmbTransactionType.SelectedValue != "0")
                {
                    cmbTransactionType.Enabled = false;
                }
                else
                {
                    cmbTransactionType.Enabled = true;
                }
                dtpTransactionDate.SelectedDate = null;
                ViewState["OldDate"] = dtpTransactionDate.SelectedDate;
                dtpEntryDate.SelectedDate = null;

                txtExchangeRate.Text = "";
                txtExchangeRate.ReadOnly = false;
                cmbCurrency.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbCurrency.Enabled = true;

                hdfEmplyeeID.Value = "";
                txtEmployeeCode.Text = "";
                txtEmployee.Text = "";

                hdfSaleTypeID.Value = "";
                hdfSaleTypeGroupID.Value = "";
                txtSaleTypeGroupCode.Text = "";
                txtSaleTypeGroupDescription.Text = "";

                ViewState["AutomaticNumberingSystem"] = true;
                lblTransactionNumber.Font.Bold = true;
                lblTransactionNumber.Font.Italic = true;
                rqfvTransactionnumber.Enabled = true;
                dtpEntryDate.SelectedDate = null;
                dtpTransactionDate.SelectedDate = null;
                dtpShippingBillDate.SelectedDate = null;
                txtShippingBillNo.Text = "";
                txtEwayBillNo.Text = "";
                txtPoNo.Text = "";
                btnAccountEffect.Visible = false;
                btnAccountEffect_Top.Visible = false;
                lnkbtnOtherInfo.Visible = false;
                lnkbtnOtherInfo_Top.Visible = false;
                txtRefDocNo.ReadOnly = false;
                imgbtnRefDocNo.Enabled = true;
                rqfvtxtRefDocNo.Enabled = true;
                dtpRefDocDate.Enabled = true;
                lblRefDocNo.Font.Bold = true;

                txtRefDocNo.Text = "";
                dtpRefDocDate.Enabled = false;
                lnkbtnPrintPackingBarcode_Bottom.Visible = false;
                lnkbtnPrintPackingBarcode_Top.Visible = false;
                lnkbtnPrintPackingList_Bottom.Visible = false;
                lnkbtnPrintPackingList_Top.Visible = false;
                btnExportGST.Visible = false;
                txtGSTAmount_SC.Text = "";
                ViewState["GSTAmount_SC_IGST"] = 0;
                ViewState["GSTAmount_SC_CGST"] = 0;
                ViewState["GSTAmount_SC_SGST"] = 0;


                //Set_Reversal_Information(false);
                if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }

                //New Code For Default Value Setting in controls                
                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Default_Value_In_Controls();
                    Set_Value_To_DateTime_Controls();
                }

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                //*** Screen wise changes

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModifyBy.Text = "";
                lblModificationDate.Text = "";
                lblAuthorizedBy.Text = "";
                lblAuthorizationDate.Text = "";
                lblShortCloseBy.Text = "";
                lblShortCloseDate.Text = "";

                lblRecord.Text = "";
                txtRecord.Text = "";
                lblRecord_Top.Text = "";
                txtRecord_Top.Text = "";

                hdfCustomerID.Value = "";
                txtCustomerCode.Text = "";
                txtCustomer.Text = "";

                txtCustomerCode.ReadOnly = false;
                imgbtnCustomer.Enabled = true;

                hdfBillingBranchID.Value = "";
                txtBillingBranchCode.Text = "";
                txtBillingBranch.Text = "";
                txtBalanceAmount.Text = "";
                hdfPayTermID.Value = "";
                txtPayTermCode.Text = "";
                txtPayTerm.Text = "";

                hdfGroupTCDID.Value = "";
                txtGroupTCDCode.Text = "";
                txtGroupTCD.Text = "";

                txtGrossAmount.Text = "";
                txtTCDAmount.Text = "";
                txtDiscount.Text = "";
                txtGrossAmount.Text = "";
                txtNetAmount.Text = "";
                txtGSTAmount.Text = "";
                txtAdjustmentAmount.Text = "";
                txtNetAmount.Text = "";
                //rqfvReversalDate.Enabled = false;
                txtOutStandingDueAmount.Text = "";

                txtRefDocNo.Text = "";
                cmbSaleOrderSource.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbSaleOrderSource.Enabled = true;
                hdfRefDocID.Value = "";
                hdfRefDocReferenceID.Value = "";
                hdfRefDocDate.Value = "";
                hdfOldTCDAmount.Value = "0";
                dtpRefDocDate.SelectedDate = null;

                txtCustomerCode.Enabled = true;
                imgbtnCustomer.Enabled = true;
                txtSaleTypeGroupCode.Enabled = true;
                imgbtnSaleTypeGroupCode.Enabled = true;

                //Reference Controls 
                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                ActivateRelatedButtons();
                Session["MM_DirectSale_DataAdapter"] = null;
                ViewState["MM_DirectSale_Dataset"] = null;
                Session[BL_Common.Common.Const_ItemAttribute_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale)] = null;

                ViewState["DirectSale_Detail_SerialNo"] = 0;
                ViewState["Set_Edit_Delete_Column"] = true;
                //cmbSaleOrderSource_SelectedIndexChanged(null, null);
                ChangeSaleOrderSource(false, null);
                Set_Grid_Value_From_DataSet(0, Convert.ToInt32(ViewState["ModuleReferenceID"]), Convert.ToInt32(ViewState["DirectSaleID"]), false);
                Set_Grid_Value_From_DataSet_Invoice_TCD(false, true, Convert.ToInt32(ViewState["DirectSaleTCDID"]), false);
                Set_Focus_To_Next_Control(txtOrganizationUnitCode);

                BL_Common.Grid_Common_Function.Clear_Grid(grdItemInformation);
                (ViewState["MM_TDirectSale_Detail"] as DataSet).Tables[0].Rows.Clear();
                grdItemInformation.DataSource = ViewState["MM_TDirectSale_Detail"] as DataSet;
                grdItemInformation.DataBind();


                ViewState["dtItemPackingSize"] = null;
                ViewState["dtItemPackingSizeList"] = null;
                ViewState["dtItemPackingSizeListAll"] = null;

                hdfSoftwareSubComponentID.Value = "";
                hdfModuleID.Value = "";
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale)] = null;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ConsumptionReturn].Visible = false;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_UpdateRate].Visible = false;

                if (objLogin_Information.LoginCompanyCode == "IDL" && objLogin_Information.LoginOrganizationUnitID == (int)BL_Common.Common.Enum_OU.Vedia_Solutions)
                {
                    cmbInvoice.Enabled = true;
                    cmbInvoice1.Enabled = true;
                }
                else
                {
                    cmbInvoice.Enabled = true;
                    cmbInvoice1.Enabled = true;
                }

                ViewState["IsImportFromFile"] = false;
                ViewState["strFileType"] = "";
                ViewState["strNewPath"] = "";
                lnkbtnViewErrorDetails.Visible = false;
                ViewState["MM_TDirectSale_UploadErrorDetails"] = null;

                EnableDisableFileUpload();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        #region Fill_Combo

        protected void Fill_Combo()
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            // BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale), objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbFormtoreceipt, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_Form, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_Form), objLogin_Information.LoginLanguageID, true);//AdDeD bY vIvEk
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbTransactionType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_TransactionType, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbMaterialType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_MaterialType, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbInvoice, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_invoicetype, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, false);
            // BL_Common.Form_Common_Method.Combo_Fill(Session, cmbInvoice1, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_invoicetype, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, false);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSaleOrderSource, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SaleOrderSource, BL_Common.Common.Enum_ComboListType.Clt_Boundid, true, objLogin_Information.LoginOrganizationUnitID);

        }
        #endregion

        #region Set_MultiLanguage_Attribute
        //protected void Set_MultiLanguage_Attribute()
        //{
        //    // " + ViewState["grdSupplierItemInformation_ItemsCount"].ToString() + ", false, " + grdItemInformation.ID + ")");
        //    btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale) + ",'" + ViewState["DirectSaleID"].ToString() + "','" + ViewState["ModuleReferenceID"] + "',0,true,0)");
        //    //btnLanguage_Top.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale) + ",'" + ViewState["DirectSaleID"].ToString() + "','" + ViewState["ModuleReferenceID"] + "',0,true,0)");
        //}

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            //ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Material_Management) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale) + ",'" + ViewState["DirectSaleID"].ToString() + "','" + ViewState["ModuleReferenceID"] + "',0,true,0)", true);
            ScriptManager.RegisterStartupScript(page, page.GetType(), "MultiLanguageWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Material_Management) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale) + ",'" + ViewState["DirectSaleID"].ToString() + "','" + ViewState["ModuleReferenceID"] + "',0,true,0)", true);
        }

        #endregion

        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale, txtTransactionnumber, txtTransactionnumber.ID, imgbtnTransactionnumber.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder), txtRefDocNo, txtRefDocNo.ID, imgbtnRefDocNo.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale, txtRefDocNo, txtRefDocNo.ID, imgbtnRefDocNo.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnitCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtGroupTCDCode, txtGroupTCDCode.ID, imgbtnGroupTCD.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MPayTerm, txtPayTermCode, txtPayTermCode.ID, imgbtnPayTerm.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode, txtCustomerCode.ID, imgbtnCustomer.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtBillingBranchCode, txtBillingBranchCode.ID, imgbtnBillingBranchCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtNumberingSystem, txtNumberingSystem.ID, "NOBUTTON", "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale);
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployeeCode, txtEmployeeCode.ID, imgbtnDeliveryBoyEMP.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MSaleTypeGroup, txtSaleTypeGroupCode, txtSaleTypeGroupCode.ID, imgbtnSaleTypeGroupCode.ID, "", 0, "");
        }

        #endregion

        #region Insert_Record

        private int Insert_Record(bool varFromAuthorized, out string varItemRequestTransactionNumber)
        {
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            varItemRequestTransactionNumber = "";
            int varDirectSalelID = 0;
            int varItemRequestReferenceID = 0;
            int varError_Number = 0;
            DataSet dsImportFileValidationData = new DataSet();
            try
            {

                varError_Number = objWS_MaterialManagement.MM_TDirectSale_Insert(
                                        Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                                        1,
                                        Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue),
                                        txtTransactionnumber.Text.Trim(),
                                        Convert.ToDateTime(dtpTransactionDate.SelectedDate),
                                        "",
                                        Convert.ToDateTime(dtpEntryDate.SelectedDate),
                                        0,
                                        Convert.ToInt32(hdfCustomerID.Value == "" ? "0" : hdfCustomerID.Value),
                                        Convert.ToInt32(hdfBillingBranchID.Value == "" ? "0" : hdfBillingBranchID.Value),
                                        Convert.ToInt32(hdfPayTermID.Value == "" ? "0" : hdfPayTermID.Value),
                                        Convert.ToInt32(hdfGroupTCDID.Value == "" ? "0" : hdfGroupTCDID.Value),
                                        Convert.ToByte(cmbCurrency.SelectedValue),
                                        Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExchangeRate.Text),
                                        Convert.ToInt32(hdfEmplyeeID.Value == "" ? "0" : hdfEmplyeeID.Value),
                                        Convert.ToDecimal(txtGrossAmount.Text == "" ? "0" : txtGrossAmount.Text),
                                        Convert.ToDecimal(txtTCDAmount.Text == "" ? "0" : txtTCDAmount.Text),
                                        Convert.ToDecimal(txtDiscount.Text == "" ? "0" : txtDiscount.Text),
                                        Convert.ToDecimal(txtNetAmount.Text == "" ? "0" : txtNetAmount.Text),

                                         txtRemark.Text.Trim(), txtReversalNumber.Text,
                                        //Convert.ToDateTime(txtReversalDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtReversalDate.Text))),
                                        Convert.ToDateTime(dtpReversalDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString()))), txtReversalRemark.Text,
                                         (bool)ViewState["AutomaticNumberingSystem"],
                                        Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? "0" : txtAdjustmentAmount.Text),
                                        Convert.ToByte(cmbFormtoreceipt.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbFormtoreceipt.SelectedValue),
                                        (cmbMode.Text.Trim()), (txtText.Text.Trim()),
                                        out varItemRequestTransactionNumber,
                                        out varDirectSalelID,
                                        out varItemRequestReferenceID, Convert.ToInt32(hdfSaleTypeGroupID.Value == "" ? "0" : hdfSaleTypeGroupID.Value),
                                        (ViewState["MM_TDirectSale_Detail"] as DataSet), (ViewState["Common_Invoice_TCD_DataSet_DirectSale"] as DataSet), varFromAuthorized, Convert.ToInt32(cmbTransactionType.SelectedValue)
                                        , Convert.ToInt32(hdfSaleTypeID.Value == "" ? "0" : hdfSaleTypeID.Value), Convert.ToDecimal(txtGSTAmount.Text == "" ? "0" : txtGSTAmount.Text),
                                        Convert.ToInt32(hdfRefDocID.Value == "" ? "0" : hdfRefDocID.Value),
                                        Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? "0" : hdfRefDocReferenceID.Value),
                                        Convert.ToInt32(cmbSaleOrderSource.SelectedValue == "" ? "0" : cmbSaleOrderSource.SelectedValue),
                                        Convert.ToInt32(cmbMaterialType.SelectedValue == "" ? "0" : cmbMaterialType.SelectedValue),
                                        Convert.ToBoolean(ViewState["IsImportFromFile"]),
                                        (ViewState["dsImportData"] as DataSet),
                                        out dsImportFileValidationData,
                                        txtShippingBillNo.Text.Trim(),
                                        txtRefDocNo.Text.Trim(),
                                        Convert.ToDateTime(dtpShippingBillDate.SelectedDate == null ? objLogin_Information.NullDate : dtpShippingBillDate.SelectedDate)
                                        , Convert.ToBoolean(ViewState["PI_IsNew"]), txtPoNo.Text.Trim(), txtEwayBillNo.Text.Trim(),
                                        Convert.ToDecimal(ViewState["GSTAmount_SC_CGST"]),
                            Convert.ToDecimal(ViewState["GSTAmount_SC_SGST"]),
                            Convert.ToDecimal(ViewState["GSTAmount_SC_IGST"]));




                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        //cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        //ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    ExportToPDF(varItemRequestTransactionNumber, varDirectSalelID, varItemRequestReferenceID, Convert.ToDateTime(dtpTransactionDate.SelectedDate));
                    ViewState["FromAuthorized"] = varFromAuthorized;
                    ViewState["ItemRequestTransactionNumber"] = varItemRequestTransactionNumber;
                    ViewState["Search_From_TextChange"] = true;
                    txtTransactionnumber.Text = varItemRequestTransactionNumber;
                    btnSearch_Click(null, null);

                    if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                    {
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["ItemRequestTransactionNumber"];
                    }
                    else
                    {
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["ItemRequestTransactionNumber"];
                    }
                    ViewState["MM_TDirectSale_UploadErrorDetails"] = null;
                    lnkbtnViewErrorDetails.Visible = false;
                }
                else
                {
                    if (varFromAuthorized == true)
                    {
                        if (Convert.ToBoolean(ViewState["IsImportFromFile"]) == true)
                        {
                            if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                            {
                                ViewState["MM_TDirectSale_UploadErrorDetails"] = null;
                                lnkbtnViewErrorDetails.Visible = false;
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionnumber);
                            }
                            else if (varError_Number == 0)
                            {
                                ViewState["MM_TDirectSale_UploadErrorDetails"] = null;
                                lnkbtnViewErrorDetails.Visible = false;
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                            }
                            else
                            {
                                ViewState["MM_TDirectSale_UploadErrorDetails"] = dsImportFileValidationData == null ? null : dsImportFileValidationData.Tables[0];
                                lnkbtnViewErrorDetails.Visible = true;
                                ajxmngr.Alert("Incorrect data found in file.");
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnAttached);

                            }
                        }
                        else
                        {
                            if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionnumber);
                            }
                            //else if (varError_Number == BL_Common.Common.Const_Primary_Key_Violation)
                            //{
                            //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PrimaryKeyContraintFail]["Description"].ToString());
                            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionnumber);
                            //}
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                varError_Number = -1;
                ajxmngr.Alert(ex.Message);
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

            DataSet Sql_MyDataSet = new DataSet();
            Sql_MyDataSet = (DataSet)ViewState["MM_DirectSale_Dataset"];
            pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

            int varError_Number = 0;
            try
            {
                varError_Number = objWS_MaterialManagement.MM_TDirectSale_Update(
                                            Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                                            Convert.ToInt32(ViewState["DirectSaleID"]),
                                            Convert.ToInt32(ViewState["ModuleReferenceID"]),
                                            txtTransactionnumber.Text.Trim(),
                                            Convert.ToDateTime(dtpTransactionDate.SelectedDate),
                                            "",
                                            Convert.ToDateTime(dtpEntryDate.SelectedDate),
                                            Convert.ToInt32(hdfCustomerID.Value == "" ? "0" : hdfCustomerID.Value),
                                            Convert.ToInt32(hdfBillingBranchID.Value == "" ? "0" : hdfBillingBranchID.Value),
                                            Convert.ToInt32(hdfPayTermID.Value == "" ? "0" : hdfPayTermID.Value),
                                            Convert.ToInt32(hdfGroupTCDID.Value == "" ? "0" : hdfGroupTCDID.Value),
                                            Convert.ToInt32((ViewState["MM_DirectSale_Dataset"] as DataSet).Tables[0].Rows[pvarDataSet_RowCounter]["GroupTCDID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (ViewState["MM_DirectSale_Dataset"] as DataSet).Tables[0].Rows[pvarDataSet_RowCounter]["GroupTCDID"].ToString()),
                                            Convert.ToByte(cmbCurrency.SelectedValue),
                                            Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExchangeRate.Text),
                                            Convert.ToInt32(hdfEmplyeeID.Value == "" ? "0" : hdfEmplyeeID.Value),
                                            Convert.ToDecimal(txtGrossAmount.Text == "" ? "0" : txtGrossAmount.Text),
                                            Convert.ToDecimal(txtTCDAmount.Text == "" ? "0" : txtTCDAmount.Text),
                                            Convert.ToDecimal(txtDiscount.Text == "" ? "0" : txtDiscount.Text),
                                            Convert.ToDecimal(txtNetAmount.Text == "" ? "0" : txtNetAmount.Text),
                                             txtRemark.Text.Trim(), Convert.ToInt32(hdfSaleTypeGroupID.Value == "" ? "0" : hdfSaleTypeGroupID.Value),
                                            (bool)ViewState["AutomaticNumberingSystem"],
                                            Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? "0" : txtAdjustmentAmount.Text),
                                            (ViewState["MM_TDirectSale_Detail"] as DataSet), (ViewState["Common_Invoice_TCD_DataSet_DirectSale"] as DataSet), varFromAuthorized,
                                            Convert.ToByte(cmbFormtoreceipt.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbFormtoreceipt.SelectedValue), Convert.ToInt32(cmbTransactionType.SelectedValue)
                                            , Convert.ToInt32(hdfSaleTypeID.Value == "" ? "0" : hdfSaleTypeID.Value),
                                            (cmbMode.Text.Trim()), (txtText.Text.Trim()),
                                            Convert.ToDecimal(txtGSTAmount.Text == "" ? "0" : txtGSTAmount.Text),
                                            Convert.ToInt32(cmbSaleOrderSource.SelectedValue == "" ? "0" : cmbSaleOrderSource.SelectedValue),
                                            Convert.ToInt32(cmbMaterialType.SelectedValue == "" ? "0" : cmbMaterialType.SelectedValue),
                                             txtShippingBillNo.Text.Trim(),
                                            Convert.ToDateTime(dtpShippingBillDate.SelectedDate == null ? objLogin_Information.NullDate : dtpShippingBillDate.SelectedDate),
                                            txtPoNo.Text.Trim(), txtEwayBillNo.Text.Trim(),
                                            Convert.ToDecimal(ViewState["GSTAmount_SC_CGST"]),
                            Convert.ToDecimal(ViewState["GSTAmount_SC_SGST"]),
                            Convert.ToDecimal(ViewState["GSTAmount_SC_IGST"])
                );

                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        //cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        //ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    if (Update_Into_DataSet() == true)
                    {
                        Set_Control_Value_From_DataSet();

                        Sql_MyDataSet = (ViewState["MM_DirectSale_Dataset"] as DataSet);
                        pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);
                        string varFilePath = ExportToPDF(txtTransactionnumber.Text.Trim(), Convert.ToInt32(ViewState["DirectSaleID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), Convert.ToDateTime(dtpTransactionDate.SelectedDate));
                        Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["FilePath"] = varFilePath;
                        Sql_MyDataSet.AcceptChanges();
                        ViewState["MM_DirectSale_Dataset"] = Sql_MyDataSet;

                        Set_Operation_Button();
                        Session[BL_Common.Common.Const_ItemAttribute_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale)] = null;

                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();

                    }
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                    }
                }
                else
                {
                    if (varFromAuthorized == false)
                    {
                        if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionnumber);
                        }

                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                varError_Number = -1;
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                objWS_MaterialManagement.Dispose();
            }
            return varError_Number;
        }
        #endregion

        //#region Cancel_Record

        //protected void Cancel_Record()
        //{
        //    if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale, Convert.ToInt32(ViewState["DirectSaleID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["DirectSaleID"]), Convert.ToInt32(ViewState["ModuleReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ModuleReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled), 0, false, 0, null, null) == 0)
        //    {
        //        ViewState["StatusID"] = cmbStatus.SelectedValue;
        //        if (Update_Into_DataSet() == true)
        //        {
        //            Set_Control_Value_From_DataSet();
        //            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelSuccessful]["Description"].ToString();
        //        }
        //        else
        //        {
        //            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
        //        }
        //    }
        //    else
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelFail]["Description"].ToString());
        //    }
        //    Set_Operation_Button();
        //}

        //#endregion

        //#region Reverse_Record 21.09.2017

        //protected void Reverse_Record()
        //{
        //    if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale, Convert.ToInt32(ViewState["DirectSaleID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["DirectSaleID"]), Convert.ToInt32(ViewState["ModuleReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ModuleReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse), 0, false, 0, null, null) == 0)
        //    {
        //        ViewState["StatusID"] = cmbStatus.SelectedValue;
        //        if (Update_Into_DataSet() == true)
        //        {
        //            Set_Control_Value_From_DataSet();
        //            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelSuccessful]["Description"].ToString();
        //        }
        //        else
        //        {
        //            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
        //        }
        //    }
        //    else
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelFail]["Description"].ToString());
        //    }
        //    Set_Operation_Button();
        //}

        //#endregion

        //#region Reverse_Record

        //protected void Reverse_Record(object sender)
        //{
        //    string varOutputReversalTransactionNumber = "";
        //    int varError_Number = 0;
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    varError_Number = BL_Common.Form_Common_Method.Update_Record_Status_Reverse(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale_Reversal, 0, Convert.ToInt32(ViewState["DirectSaleID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), 0, Convert.ToInt16(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), "", Convert.ToDateTime(dtpReversalDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString()))), txtReversalRemark.Text.Trim(), true, out varOutputReversalTransactionNumber, ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale)] as DataSet)));

        //    if (varError_Number == 0)
        //    {
        //        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReversedSuccessfully_WithTransaction]["Description"].ToString() + varOutputReversalTransactionNumber;
        //        ViewState["StatusID"] = cmbStatus.SelectedValue;
        //        ((DataSet)ViewState["MM_DirectSale_Dataset"]).Tables[pconstDataSet_Table_MM_TDirectSale].Rows[(int)ViewState["DataSet_RowCounter"]]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);
        //        ((DataSet)ViewState["MM_DirectSale_Dataset"]).Tables[pconstDataSet_Table_MM_TDirectSale].Rows[(int)ViewState["DataSet_RowCounter"]]["ReversalTransactionNumber"] = varOutputReversalTransactionNumber;
        //        ((DataSet)ViewState["MM_DirectSale_Dataset"]).Tables[pconstDataSet_Table_MM_TDirectSale].Rows[(int)ViewState["DataSet_RowCounter"]]["ReversalTransactionDate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString());
        //        ((DataSet)ViewState["MM_DirectSale_Dataset"]).Tables[pconstDataSet_Table_MM_TDirectSale].Rows[(int)ViewState["DataSet_RowCounter"]]["ReversalRemark"] = txtReversalRemark.Text.Trim();
        //        txtReversalNumber.Text = varOutputReversalTransactionNumber;
        //        Set_Operation_Button();
        //    }
        //    else if (varError_Number == BL_Common.Common.Const_DataSet_Table_Exceed_InvoiceNo)
        //    {
        //        ajxmngr.Alert(lblReversalNumber.Text + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Exceed_InvoiceNo]["Description"].ToString());
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
        //    }
        //    else if (varError_Number == BL_Common.Common.Const_DataSet_Table_No_NumberingSystem_For_Selected_TranDate)
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumbSysNotAvailable_Reversal]["Description"].ToString());
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReversalNumber);
        //    }

        //    else
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReversedFailed]["Description"].ToString());
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
        //    }
        //}
        //#endregion

        #region Activate_Related_Buttons

        private void ActivateRelatedButtons()
        {

            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                lnkbtnUploadDocument.Enabled = true;
                lnkbtnUploadDocument.Attributes.Add("OnClick", "Open_ScanDocument('" + Convert.ToInt32(ViewState["DirectSaleID"]) + "','" + Convert.ToInt32(ViewState["ModuleReferenceID"]) + "'," + (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale + "," + 0 + ")");
                lnkbtnOtherInfo_Top.Attributes.Add("OnClick", "Open_AddOtherInformation('" + Convert.ToString(txtTransactionnumber.Text) + "' ,'" + Convert.ToInt32(ViewState["DirectSaleID"]) + "','" + Convert.ToInt32(ViewState["ModuleReferenceID"]) + "','" + Convert.ToString(hdfBillingBranchID.Value) + "','" + Convert.ToString(hdfRefDocID.Value == "" ? "0" : hdfRefDocID.Value) + "','" + Convert.ToString(hdfRefDocReferenceID.Value == "" ? "0" : hdfRefDocReferenceID.Value) + "','" + Convert.ToString((int)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder) + "','" + Convert.ToString(txtRefDocNo.Text) + "')");
                lnkbtnOtherInfo.Attributes.Add("OnClick", "Open_AddOtherInformation('" + Convert.ToString(txtTransactionnumber.Text) + "' ,'" + Convert.ToInt32(ViewState["DirectSaleID"]) + "','" + Convert.ToInt32(ViewState["ModuleReferenceID"]) + "','" + Convert.ToString(hdfBillingBranchID.Value) + "','" + Convert.ToString(hdfRefDocID.Value == "" ? "0" : hdfRefDocID.Value) + "','" + Convert.ToString(hdfRefDocReferenceID.Value == "" ? "0" : hdfRefDocReferenceID.Value) + "','" + Convert.ToString((int)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder) + "','" + Convert.ToString(txtRefDocNo.Text) + "')");
            }
            else
            {
                lnkbtnUploadDocument.Enabled = false;
                lnkbtnUploadDocument.Attributes.Remove("OnClick");
                lnkbtnOtherInfo.Attributes.Remove("OnClick");
                lnkbtnOtherInfo_Top.Attributes.Remove("OnClick");
            }
        }
        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Set_Date_In_Other_Language(Session, this);
            if (!Page.IsPostBack)
            {

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


                if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                {
                    ViewState["Set_Edit_Delete_Column"] = true;
                    ajxmngr.Alert("Item Direct Sale is available only for 'Organization Unit' Login");
                    lblMessage.Text = "Item Direct Sale is available only for 'Organization Unit' Login";
                    return;
                }

                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                try
                {
                    SQL_MyScreenInitialInformation_DataSet = objWS_MaterialManagement.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale);
                    ViewState["MM_TDirectSale_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    ViewState["ActualRate"] = "";
                    ViewState["FinalPurchaseRate"] = "";
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["AutomaticNumberingSystem"] = false;

                    ViewState["StatusID"] = 0;
                    ViewState["DirectSaleID"] = 0;
                    ViewState["DirectSaleTCDID"] = 0;
                    ViewState["ModuleReferenceID"] = objLogin_Information.LoginReferenceID;
                    ViewState["All"] = true;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["DirectSale_Detail_SerialNo"] = 0;
                    ViewState["GSTAmount_SC_IGST"] = 0;
                    ViewState["GSTAmount_SC_CGST"] = 0;
                    ViewState["GSTAmount_SC_SGST"] = 0;

                    btnExportGST.Visible = false;

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    Fill_Combo();
                    Set_Value_To_DateTime_Controls();
                    Set_Default_Value_In_Controls();
                    Set_Atribute_For_Search_Component_And_Link_Window();


                    ActivateRelatedButtons();
                    //grdInvoiceTCD.Columns[pconst_grdInvoiceTCD_ColIndex_TCD1].Visible = false;

                    Set_Grid_Value_From_DataSet_FirstTime();
                    Set_Operation_Button();
                    //Set_Reversal_Information(false);
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ConsumptionReturn].Visible = false;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_UpdateRate].Visible = false;
                    Set_Grid_Value_From_DataSet_Invoice_TCD(true, true, Convert.ToInt32(ViewState["DirectSaleTCDID"]), false);
                    ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;

                    if (Request["TransactionNumber"] != null)
                    {
                        ViewState["Search_From_TextChange"] = true;
                        txtTransactionnumber.Text = Request["TransactionNumber"].ToString();
                        btnSearch_Click(sender, e);
                    }
                    ViewState["ConfirmationPostBack_dtpTransactionDate"] = false;

                    if (objLogin_Information.LoginCompanyCode == "IDL" && objLogin_Information.LoginOrganizationUnitID == (int)BL_Common.Common.Enum_OU.Vedia_Solutions)
                    {
                        cmbSaleOrderSource.SelectedValue = Convert.ToString(BL_Common.Common.Const_Common_SaleOrderSource_Export);
                    }
                    else
                    {
                        cmbSaleOrderSource.SelectedValue = Convert.ToString(BL_Common.Common.Const_Common_SaleOrderSource_Offline);
                    }
                    if (objLogin_Information.LoginCompanyCode == "IDL" && objLogin_Information.LoginOrganizationUnitID == (int)BL_Common.Common.Enum_OU.Vedia_Solutions)
                    {
                        cmbInvoice.SelectedValue = "2";
                        cmbInvoice1.SelectedValue = "2";
                        cmbInvoice.Enabled = true;
                        cmbInvoice1.Enabled = true;
                        cmbReportTypeCertificate_Top.SelectedValue = "0";
                        cmbReportTypeCertificate_Bottom.SelectedValue = "0";
                        cmbReportTypeCertificate_Top.Enabled = true;
                        cmbReportTypeCertificate_Bottom.Enabled = true;
                    }
                    else
                    {
                        cmbInvoice.SelectedValue = "1";
                        cmbInvoice1.SelectedValue = "1";
                        cmbInvoice.Enabled = false;
                        cmbInvoice1.Enabled = false;

                        cmbReportTypeCertificate_Top.SelectedValue = "0";
                        cmbReportTypeCertificate_Bottom.SelectedValue = "0";
                        cmbReportTypeCertificate_Top.Enabled = false;
                        cmbReportTypeCertificate_Bottom.Enabled = false;
                    }

                    //  cmbSaleOrderSource_SelectedIndexChanged(null, null);
                    ChangeSaleOrderSource(false, null);
                    ViewState["SaleOrderSource"] = cmbSaleOrderSource.SelectedValue;

                    lnkbtnViewErrorDetails.Visible = false;
                    Page_Locking_Setup();
                    ViewState["IsImportFromFile"] = false;
                    ViewState["strFileType"] = "";
                    ViewState["strNewPath"] = "";
                    EnableDisableFileUpload();

                    ViewState["MM_TDirectSale_UploadErrorDetails"] = null;

                    ViewState["dtItemPackingSize"] = null;
                    ViewState["dtItemPackingSizeList"] = null;
                    ViewState["dtItemPackingSizeListAll"] = null;
                    ViewState["dsSaleOrderBalanceUnits"] = null;

                    //Allow upload files for all OU
                    //if ((objLogin_Information.LoginCompanyCode == "IDL" &&
                    //        (objLogin_Information.LoginOrganizationUnitID == (int)BL_Common.Common.Enum_OU.Vedia_Solutions
                    //        || objLogin_Information.LoginOrganizationUnitID == (int)BL_Common.Common.Enum_OU.Glaze
                    //         || objLogin_Information.LoginOrganizationUnitID == (int)BL_Common.Common.Enum_OU.Trading
                    //          || objLogin_Information.LoginOrganizationUnitID == (int)BL_Common.Common.Enum_OU.Chairside)) ||
                    //   (objLogin_Information.LoginCompanyCode == "Laxmi Dental" && objLogin_Information.LoginOrganizationUnitID == (int)BL_Common.Common.Enum_OU.Kandivali))
                    //{
                    //    pnlUploadFile.Attributes.Add("style", "display:inline");
                    //}
                    //else
                    //{
                    //    pnlUploadFile.Attributes.Add("style", "display:none");
                    //}

                }

                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                }
                finally
                {
                    objWS_MaterialManagement.Dispose();
                }
            }
        }

        #region Operation Button
        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (fuBtnUpload.HasFile == true)
            {
                ajxmngr.Alert("File has been uploaded. Kindly click on button attached and save.");

            }
            else if (fuBtnUpload.HasFile == true && (ViewState["MM_TDirectSale_Detail"] as DataSet).Tables[0].Rows.Count > 0)
            {
                ajxmngr.Alert("File has been uploaded, cannot be add record in detail. Kindly clear the grid and click on button attached and save.");
            }
            else
            {
                Save();
            }
        }
        protected void btnPrint_Click(object sender, EventArgs e)
        {


            objWS_Finance = new WS_DentaSoft.WS_Finance();
            if (objWS_Finance.Reverify_Debit_Credit_Amount(Convert.ToInt32(ViewState["ModuleReferenceID"]),
                    Convert.ToInt32(ViewState["DirectSaleID"]),
                    (int)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale,
                    Convert.ToString(txtTransactionnumber.Text.Trim())) > 1)
            {
                ajxmngr.Alert(BL_Common.Common.Const_Reverify_Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
                return;
            }

            objWS_Report = new WS_DentaSoft.WS_Reports();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            ReportDocument myReportDocument = new ReportDocument();
            int SituationID = 0;



            if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == false)
            {
                ajxmngr.Alert("Please Search the Record First");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbInvoice);
                return;
            }

            if (cmbInvoice.SelectedValue == "2" || cmbInvoice1.SelectedValue == "2")   // 2 Eport 1 Standurd
            {
                myReportDocument.Load(Server.MapPath(@"~/Reports1/rpt_mm_TDirectSale_Export.rpt"));
            }
            else if(cmbInvoice.SelectedValue == "3" || cmbInvoice1.SelectedValue == "3") //Export Invoice
            {
                if (cmbTransactionType.SelectedValue == "1")
                {
                    if (Convert.ToString(ConfigurationManager.AppSettings["DatabaseName"]) == "Kidsedent")
                    {
                        myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_mm_TDirectSale_Kidsedent.rpt"));


                        try
                        {
                            //string vaOUCode = "Glaze_Trading",   comment by rupesh to print the Logo from OuLogo folder as orgcode name
                            string vaOUCode = txtOrganizationUnitCode.Text.Trim();
                            string LogoFolderPath = "";
                            LogoFolderPath = "/OULogo/";
                            myReportDocument.DataDefinition.FormulaFields["Location"].Text = "\"" + (Context.Server.MapPath(Context.Request.ApplicationPath + LogoFolderPath) + (vaOUCode).ToUpper() + ".JPG") + "\"";
                        }
                        catch (Exception)
                        {

                        }
                    }
                    else if (objLogin_Information.LoginOrganizationUnitID == (int)BL_Common.Common.Enum_OU.Glaze_USA)
                    {
                        myReportDocument.Load(Server.MapPath(@"~/Reports1/rpt_mm_TDirectSale_Glaze.rpt"));
                        SituationID = 1;

                        try
                        {
                            //string vaOUCode = "Glaze_Trading",   comment by rupesh to print the Logo from OuLogo folder as orgcode name
                            string vaOUCode = txtOrganizationUnitCode.Text.Trim();
                            string LogoFolderPath = "";
                            LogoFolderPath = "/OULogo/";
                            myReportDocument.DataDefinition.FormulaFields["Location"].Text = "\"" + (Context.Server.MapPath(Context.Request.ApplicationPath + LogoFolderPath) + (vaOUCode).ToUpper() + ".JPG") + "\"";
                        }
                        catch (Exception)
                        {

                        }
                    }
                    else
                    {
                        myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_mm_TDirectSale_ExportInvoice.rpt"));
                    }
                }
                else
                {
                    myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_mm_TDirectSale_Challan.rpt"));
                }
            }
            else
            {
                if (cmbTransactionType.SelectedValue == "1")
                {
                    if (Convert.ToString(ConfigurationManager.AppSettings["DatabaseName"]) == "Kidsedent")
                    {
                        myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_mm_TDirectSale_Kidsedent.rpt"));


                        try
                        {
                            //string vaOUCode = "Glaze_Trading",   comment by rupesh to print the Logo from OuLogo folder as orgcode name
                            string vaOUCode = txtOrganizationUnitCode.Text.Trim();
                            string LogoFolderPath = "";
                            LogoFolderPath = "/OULogo/";
                            myReportDocument.DataDefinition.FormulaFields["Location"].Text = "\"" + (Context.Server.MapPath(Context.Request.ApplicationPath + LogoFolderPath) + (vaOUCode).ToUpper() + ".JPG") + "\"";
                        }
                        catch (Exception)
                        {

                        }
                    }
                    else if (objLogin_Information.LoginOrganizationUnitID == (int)BL_Common.Common.Enum_OU.Glaze_USA)
                    {
                        myReportDocument.Load(Server.MapPath(@"~/Reports1/rpt_mm_TDirectSale_Glaze.rpt"));
                        SituationID = 1;

                        try
                        {
                            //string vaOUCode = "Glaze_Trading",   comment by rupesh to print the Logo from OuLogo folder as orgcode name
                            string vaOUCode = txtOrganizationUnitCode.Text.Trim();
                            string LogoFolderPath = "";
                            LogoFolderPath = "/OULogo/";
                            myReportDocument.DataDefinition.FormulaFields["Location"].Text = "\"" + (Context.Server.MapPath(Context.Request.ApplicationPath + LogoFolderPath) + (vaOUCode).ToUpper() + ".JPG") + "\"";
                        }
                        catch (Exception)
                        {

                        }
                    }
                    else
                    {
                        myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_mm_TDirectSale.rpt"));
                    }
                }
                else
                {
                    myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_mm_TDirectSale_Challan.rpt"));
                }
            }

            if (objWS_Report.Direct_Sale(Session, this, myReportDocument,
            (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale,
            Convert.ToInt32(ViewState["DirectSaleID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), Convert.ToInt32(hdfBillingBranchID.Value), false, Convert.ToInt32(cmbInvoice.SelectedValue), SituationID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                return;
            }
            objWS_Report.Dispose();
        }



        protected void btnSearch_Click(object sender, EventArgs e)
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            try
            {

                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_MaterialManagement.MM_TDirectSale_Search(0, 0, 0, 0, txtTransactionnumber.Text.Trim(), objLogin_Information.NullDate, "", objLogin_Information.NullDate, 0, 0, 0, 0, 0, 0, 0, txtReversalNumber.Text == "" ? "" : txtReversalNumber.Text.Trim(), objLogin_Information.NullDate, "", "", 0, out Sql_MyDataSet, out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {

                    SearchResult = objWS_MaterialManagement.MM_TDirectSale_Search(
                                            Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                                            0,
                                            0,
                                            Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue),
                                            txtTransactionnumber.Text.Trim(),
                                            Convert.ToDateTime(dtpTransactionDate.SelectedDate == null ? objLogin_Information.NullDate : dtpTransactionDate.SelectedDate),
                                            "",
                                            Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate),
                                            0,
                                             Convert.ToInt32(hdfCustomerID.Value == "" ? "0" : hdfCustomerID.Value),
                                        Convert.ToInt32(hdfBillingBranchID.Value == "" ? "0" : hdfBillingBranchID.Value),
                                        Convert.ToInt32(hdfPayTermID.Value == "" ? "0" : hdfPayTermID.Value),
                                        Convert.ToInt32(hdfGroupTCDID.Value == "" ? "0" : hdfGroupTCDID.Value),
                                        Convert.ToByte(objLogin_Information.LocalCurrencyID),
                                        Convert.ToInt32(hdfEmplyeeID.Value == "" ? "0" : hdfEmplyeeID.Value),
                                            txtReversalNumber.Text, Convert.ToDateTime(dtpReversalDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString()))),
                                            //Convert.ToDateTime(txtReversalDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtReversalDate.Text))),
                                            txtReversalRemark.Text, txtRemark.Text.Trim(),
                                            Convert.ToByte(cmbFormtoreceipt.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbFormtoreceipt.SelectedValue),
                                            out Sql_MyDataSet, out SQL_MyDataAdapter
                                            );

                }
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["MM_DirectSale_Dataset"] = Sql_MyDataSet;
                    Session["MM_DirectSale_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                    ViewState["ScreenInEditMode"] = true;


                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();

                    objWS_Finance = new WS_DentaSoft.WS_Finance();
                    if (objWS_Finance.Reverify_Debit_Credit_Amount(Convert.ToInt32(ViewState["ModuleReferenceID"]),
                            Convert.ToInt32(ViewState["DirectSaleID"]),
                            (int)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale,
                            Convert.ToString(txtTransactionnumber.Text.Trim())) != 0)
                    {
                        ajxmngr.Alert(BL_Common.Common.Const_Reverify_Message);
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    }

                    lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows.Count.ToString()) + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSearch);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSearch);
            }
            finally
            {
                objWS_MaterialManagement.Dispose();
                //objWS_Finance.Dispose();
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            int varError_Number = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataSet Sql_MyDataSet = new DataSet();

            try
            {
                ////// ref Reverse...                
                string varReturnValue = "";
                varReturnValue = (objWS_MaterialManagement.MM_TDirectSale_SavingValidations_Reve(Convert.ToInt32(ViewState["DirectSaleID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]),
                    objLogin_Information.NullDate, 0, 0, "", 0, 0));
                if (varReturnValue != "")
                {
                    ajxmngr.Alert(varReturnValue);
                    return;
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

                    Sql_MyDataSet = (ViewState["MM_DirectSale_Dataset"] as DataSet);
                    int varTotalCount = (ViewState["MM_DirectSale_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectSale].Rows.Count;
                    int varDeletedPurchaseOrderID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[(int)ViewState["DataSet_RowCounter"]]["DirectSaleID"];
                    int varDeletedReferenceID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[(int)ViewState["DataSet_RowCounter"]]["ReferenceID"];
                    string filName = (string)Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows[(int)ViewState["DataSet_RowCounter"]]["FilePath"];


                    //$$$ If delete from dataset is successful
                    if (Delete_From_DataSet(Sql_MyDataSet))
                    {
                        //*** Screen wise changes for parameter
                        varError_Number = objWS_MaterialManagement.MM_TDirectSale_Delete(varDeletedPurchaseOrderID, varDeletedReferenceID);
                        if (File.Exists(filName))
                            File.Delete(filName);
                        //$$$ If delete from database is successful
                        if (varError_Number == 0)
                        {
                            Sql_MyDataSet.AcceptChanges();
                            ViewState["MM_DirectSale_Dataset"] = Sql_MyDataSet;

                            //$$$ If only one record was present and that was deleted suceessfully.
                            if ((varTotalCount == 1) && ((int)ViewState["DataSet_RowCounter"] == BL_Common.Common.Const_On_First_Record))
                            {
                                Clear_Page_Control();
                                Set_Operation_Button();

                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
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

        protected void btnAuthorize_Click(object sender, EventArgs e)
        {
            //Common_Set_RecordStatus((short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale, Convert.ToInt32(ViewState["DirectSaleID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), (short)objLogin_Information.LoginUserID, false, false);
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
            if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                objWS_General = new WS_DentaSoft.WS_General();
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                if (objWS_General.Update_Into_TCD_Detail_DataSet_New((ViewState["Common_Invoice_TCD_DataSet_DirectSale"] as DataSet), grdInvoiceTCD, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, out SQL_MyDataSet_Detail_Information) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["Common_Invoice_TCD_DataSet_DirectSale"] = SQL_MyDataSet_Detail_Information;
                    bool return_value = false;

                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

                    string varItemRequestTransactionNumber = "";
                    int varError_Number = 0;
                    btnCalculate_Click(null, null);
                    try
                    {
                        #region NEW
                        //switch (Convert.ToByte(cmbStatus.SelectedValue))
                        //{
                        //case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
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
                            }
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                        }
                        else
                        {
                            varError_Number = Insert_Record(true, out varItemRequestTransactionNumber);
                        }
                        // }
                        //break;
                        //case (byte)BL_Common.Common.Enum_Common_Status.Authorize:
                        //    {
                        //        Update_Record(true);
                        //        if (varError_Number == 0)
                        //        {
                        //            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedSuccessfully]["Description"].ToString();
                        //        }
                        //        else
                        //        {
                        //            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedFailed]["Description"].ToString());
                        //        }
                        //    }
                        //    break;
                        //case (byte)BL_Common.Common.Enum_Common_Status.Canceled:
                        //    {
                        //        Cancel_Record();
                        //    }
                        //    break;
                        //case (byte)BL_Common.Common.Enum_Common_Status.Reverse:
                        //    {
                        //        Reverse_Record(null);
                        //    }
                        //    break;
                        //}
                        #endregion
                    }
                    catch (Exception ex)
                    {

                        ajxmngr.Alert(ex.Message);

                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    }
                    finally
                    {
                        objWS_General.Dispose();
                        objWS_MaterialManagement.Dispose();
                    }
                    return return_value;
                }
                else
                {
                    return false;
                }
            }
            return false;
        }

        //protected void btnSaveAndAuthorize_Click(object sender, EventArgs e)
        //{
        //    if (Page.IsValid)
        //    {

        //        string varItemRequestTransactionNumber = "";
        //        int varError_Number = 0;
        //        DataSet Sql_MyDataSet = new DataSet();
        //        Sql_MyDataSet = (DataSet)ViewState["MM_DirectSale_Dataset"];

        //        try
        //        {
        //            if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
        //            {
        //                btnCalculate_Click(null, null);
        //                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
        //                switch (Convert.ToByte(cmbStatus.SelectedValue))
        //                {
        //                    case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
        //                        if ((bool)ViewState["ScreenInEditMode"] == true)
        //                        {
        //                            varError_Number = Update_Record(true);
        //                            if (varError_Number == 0)
        //                            {
        //                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Sucessful]["Description"].ToString();
        //                            }
        //                            else
        //                            {
        //                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Fail]["Description"].ToString());
        //                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
        //                            }
        //                        }
        //                        else
        //                        {
        //                            varError_Number = Insert_Record(true, out varItemRequestTransactionNumber);
        //                            if (varError_Number == 0)
        //                            {
        //                                Clear_Page_Control(true);
        //                                Set_Operation_Button();
        //                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + varItemRequestTransactionNumber;

        //                            }
        //                            else
        //                            {
        //                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Fail]["Description"].ToString());
        //                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
        //                            }
        //                        }
        //                        break;
        //                    case (byte)BL_Common.Common.Enum_Common_Status.ShortClose:
        //                        {
        //                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ShortCloseCannotSaveandAuthorize]["Description"].ToString());
        //                        }
        //                        break;
        //                    case (byte)BL_Common.Common.Enum_Common_Status.Canceled:
        //                        {
        //                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelCannotSaveandAuthorize]["Description"].ToString());
        //                        }
        //                        break;
        //                }
        //            }

        //        }
        //        catch (Exception ex)
        //        {
        //            ajxmngr.Alert(ex.Message);
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSaveAndAuthorize);
        //        }
        //        finally
        //        {
        //            objWS_MaterialManagement.Dispose();
        //        }

        //    }
        //}

        private void Common_Set_RecordStatus(short varSoftwareSubComponentID, int varModuleID, int varModuleReferenceID, byte varStatusID, short varUserID, bool varUseModificationDate, bool varSaveAndAuthorized)
        {
            try
            {

                if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, varSoftwareSubComponentID, varModuleID, varModuleReferenceID, varStatusID, 0, varUseModificationDate, 0, null, null) != 0)
                {
                    if (varSaveAndAuthorized == false)
                    {
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedSuccessfully]["Description"].ToString();
                    }
                    else
                    {
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedSuccessfully]["Description"].ToString();
                    }
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedFailed]["Description"].ToString());
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
            finally
            {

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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
            }
        }


        # region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvCurrency.ErrorMessage = (ViewState["MM_TDirectSale_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString();
                rqfvExchangeRate.ErrorMessage = (ViewState["MM_TDirectSale_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString();
                // rqfvReversalDate.ErrorMessage = ("Please Select Reversal Date.");
                //$$$ If code generation setting is automatic.

                //*** Screen wise changes
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


            try
            {
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["MM_DirectSale_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);


                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        ViewState["MM_DirectSale_Dataset"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows.Count)
                        {
                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                        }
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();

                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectSale].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshSuccessful]["Description"].ToString();
                    }
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
                    }
                }
                else
                {
                    Clear_Page_Control(true);

                    if (objLogin_Information.LoginCompanyCode == "IDL" && objLogin_Information.LoginOrganizationUnitID == (int)BL_Common.Common.Enum_OU.Vedia_Solutions)
                    {
                        cmbSaleOrderSource.SelectedValue = Convert.ToString(BL_Common.Common.Const_Common_SaleOrderSource_Export);
                        cmbInvoice.Enabled = true;
                        cmbInvoice1.Enabled = true;
                    }
                    else
                    {
                        cmbSaleOrderSource.SelectedValue = Convert.ToString(BL_Common.Common.Const_Common_SaleOrderSource_Offline);
                        cmbInvoice.Enabled = false;
                        cmbInvoice1.Enabled = false;
                    }
                    //cmbSaleOrderSource_SelectedIndexChanged(null, null);
                    ChangeSaleOrderSource(false, null);
                    Set_Operation_Button();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnRefresh);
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
                Set_Operation_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MovePrevious]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnPrevious);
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
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnNext);
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            try
            {
                varMoveToRecordCounter = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtRecord.Text)) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= (ViewState["MM_DirectSale_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectSale].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtRecord.Text)) - 1;
                    Set_Control_Value_From_DataSet();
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
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnGo);
            }
        }
        #endregion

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
                txtExchangeRate.Text = Convert.ToString(BL_Common.Form_Common_Method.Get_ExchangeRate(Convert.ToDateTime(dtpTransactionDate.SelectedDate == null ? objLogin_Information.NullDate : dtpTransactionDate.SelectedDate), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), Convert.ToByte(objLogin_Information.LocalCurrencyID)));
                txtExchangeRate.ReadOnly = false;
            }
            EnableDisableFileUpload();
        }

        protected void ReferenceDocItemDetails_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdItemInformation.DataSource = (DataSet)ViewState["MM_TDirectSale_Detail"];
            }
        }

        #region Grid ItemInformation
        protected void grdItemInformation_PreRender(object source, EventArgs e)
        {
            //if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true && (Convert.ToBoolean(ViewState["ConfirmationPostBack_GetDetail"]) == true))
            //{
            //    for (int i = 0; i < grdItemInformation.Items.Count; i++)
            //    {
            //        if (Convert.ToBoolean((ViewState["MM_TDirectSale_Detail"] as DataSet).Tables[0].Rows[i][pconst_grdItemInformation_ProductStructerDetailWise]) == true)
            //        {
            //            grdItemInformation.Items[i].BackColor = System.Drawing.ColorTranslator.FromHtml(BL_Common.Common.Const_BackColor_Of_UnMappedRow);
            //        }
            //        else
            //        {
            //            grdItemInformation.Items[i].BackColor = System.Drawing.ColorTranslator.FromHtml(BL_Common.Common.Const_BackColor_Of_MappedRow);
            //        }
            //    }
            //}
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdItemInformation.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdItemInformation, (ViewState["MM_TDirectSale_Detail"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectSaleDetail], pconst_grdItemInformation_Edit, pconst_grdItemInformation_Delete, i);

                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
            //   BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, null, grdItemInformation, pconst_grdItemInformation_SerialNo, pconst_grdItemInformation_Units, pconst_grdItemInformation_CreationDate, pconst_grdItemInformation_ModificationDate);
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, null, grdItemInformation, pconst_grdItemInformation_SerialNo, pconst_grdItemInformation_Units, pconst_grdItemInformation_Rate, pconst_grdItemInformation_Amount, pconst_grdItemInformation_CreationDate, pconst_grdItemInformation_ModificationDate);

        }

        protected void grdItemInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind && Convert.ToBoolean(ViewState["All"]) == true)
            {
                grdItemInformation.DataSource = (DataSet)ViewState["MM_TDirectSale_Detail"];
            }
        }

        protected void grdItemInformation_CustomAggregate(object sender, GridCustomAggregateEventArgs e)
        {
            double varTotalNetAmount = 0;

            double varTotalIGSTAmount = 0;
            double varTotalCGSTAmount = 0;
            double varTotalSGSTAmount = 0;

            double varGSTAmount = 0;
            if ((ViewState["MM_TDirectSale_Detail"] as DataSet).Tables[0].Rows.Count > 0)
            {
                foreach (DataRow row in (ViewState["MM_TDirectSale_Detail"] as DataSet).Tables[0].Rows)
                {
                    if (Convert.ToBoolean(row[pconst_grdItemInformation_Delete]) == false)
                    {
                        varTotalNetAmount = varTotalNetAmount + Convert.ToDouble(row["Amount"]);
                        varTotalIGSTAmount = varTotalIGSTAmount + Convert.ToDouble(row["IGSTAmount"]);
                        varTotalCGSTAmount = varTotalCGSTAmount + Convert.ToDouble(row["CGSTAmount"]);
                        varTotalSGSTAmount = varTotalSGSTAmount + Convert.ToDouble(row["SGSTAmount"]);

                        varGSTAmount = varTotalIGSTAmount + varTotalCGSTAmount + varTotalSGSTAmount;
                    }
                }
                if (e.Column.UniqueName == pconst_grdItemInformation_Amount)
                {

                    string[] varAdjustmentamountEffectiveDate = Convert.ToString(BL_Common.Common.Const_Adjustmentamount_EffectiveDate).Split('-').ToArray();
                    DateTime newAdjustmentamountEffectDate = new DateTime(Convert.ToInt32(varAdjustmentamountEffectiveDate[0]), Convert.ToInt32(varAdjustmentamountEffectiveDate[1]), Convert.ToInt32(varAdjustmentamountEffectiveDate[2]));
                    var vartranctiondate = dtpTransactionDate.SelectedDate;


                    e.Result = varTotalNetAmount.ToString();
                    txtGrossAmount.Text = varTotalNetAmount.ToString();
                    // txtNetAmount.Text = (varTotalNetAmount + (Convert.ToDouble(txtAdjustmentAmount.Text == "" ? "0" : txtAdjustmentAmount.Text))).ToString();

                    txtGSTAmount.Text = Convert.ToDecimal(varGSTAmount).ToString();

                    if (vartranctiondate <= newAdjustmentamountEffectDate.Date || cmbCurrency.SelectedItem.Value != Convert.ToString(BL_Common.Common.Const_CurrencyID_INR))
                    {
                        txtAdjustmentAmount.Text = "0";
                        txtAdjustmentAmount.ReadOnly = false;

                        if (Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExchangeRate.Text) != 1)
                        {
                            txtNetAmount.Text = (
                                      (
                                    Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) +
                                       Convert.ToDecimal(txtGSTAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGSTAmount.Text) +
                                      Math.Round(Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text), 2)
                                      + Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAdjustmentAmount.Text)
                                      ) -
                                      (
                                        Math.Round(Convert.ToDecimal(txtDiscount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscount.Text), 2)
                                       )
                                      ).ToString();
                        }
                        else
                        {
                            txtNetAmount.Text = (
                                       (
                                     Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) +
                                        Convert.ToDecimal(txtGSTAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGSTAmount.Text) +
                                       Math.Round(Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text), 2)
                                       + Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAdjustmentAmount.Text) +
                                       Convert.ToDecimal(txtGSTAmount_SC.Text == "" ?
                                    BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGSTAmount_SC.Text)
                                       ) -
                                       (
                                         Math.Round(Convert.ToDecimal(txtDiscount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscount.Text), 2)
                                        )
                                       ).ToString();
                        }

                    }
                    else
                    {

                        txtAdjustmentAmount.ReadOnly = true;

                        if (Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExchangeRate.Text) != 1)
                        {
                            txtNetAmount.Text = (
                                  (
                                     Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) +
                                     Convert.ToDecimal(txtGSTAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGSTAmount.Text) +
                                    Math.Round(Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text), 2)
                                  //+ Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAdjustmentAmount.Text)
                                  ) -
                                  (

                                   Math.Round(Convert.ToDecimal(txtDiscount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscount.Text), 2))
                                  ).ToString();
                        }
                        else
                        {
                            txtNetAmount.Text = (
                                  (
                                     Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) +
                                     Convert.ToDecimal(txtGSTAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGSTAmount.Text) +
                                    Math.Round(Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text), 2) +
                                    Convert.ToDecimal(txtGSTAmount_SC.Text == "" ?
                                    BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGSTAmount_SC.Text)
                                  //+ Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAdjustmentAmount.Text)
                                  ) -
                                  (

                                   Math.Round(Convert.ToDecimal(txtDiscount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscount.Text), 2))
                                  ).ToString();
                        }

                        txtAdjustmentAmount.Text = Convert.ToString(
                                                    (Math.Round(Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text), 0)
                                                    - Math.Round(Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text), 2)
                                                    ));
                        txtNetAmount.Text = Convert.ToString(Math.Round(Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text), 0));

                    }
                }
            }
        }

        protected void grdItemInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdItemInformation, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                (item[pconst_grdItemInformation_SerialNo].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_SerialNo].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdItemInformation_Item].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_Item].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdItemInformation_UOM].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_UOM].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdItemInformation_Shelves].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_Shelves].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdItemInformation_ConsumableUnits].Controls[0] as RadNumericTextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_ConsumableUnits].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdItemInformation_SaleUOM].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_SaleUOM].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                int varModuleDetailID = Convert.ToInt32((item[pconst_grdItemInformation_DirectSaledetailID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdItemInformation_DirectSaledetailID].Controls[0] as RadNumericTextBox).Text);


                (item[pconst_grdItemInformation_SerialNo].Controls[0] as TextBox).Text = (grdItemInformation.Items.Count + 1).ToString();
                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdItemInformation_BarcodeNo].Controls[0] as TextBox), (item[pconst_grdItemInformation_Remark].Controls[0] as TextBox));

                if ((item[pconst_grdItemInformation_BarcodeNo].Controls[0] as TextBox).Text.ToString().Contains("K"))
                {
                    (item[pconst_grdItemInformation_Units].Controls[0] as TextBox).Enabled = false;
                }
                else
                {
                    (item[pconst_grdItemInformation_Units].Controls[0] as TextBox).Enabled = true;
                }

                //if (Convert.ToByte(cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.Authorize)
                //{
                //    (item[pconst_grdItemInformation_BarcodeNo].Controls[0] as TextBox).Enabled = false;
                //    (item[pconst_grdItemInformation_Units].Controls[0] as TextBox).Enabled = false;
                //}

                (item[pconst_grdItemInformation_Amount].Controls[0] as TextBox).Enabled = false;
                (item[pconst_grdItemInformation_Amount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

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


                if ((item[pconst_grdItemInformation_FixedRate].Controls[0] as CheckBox).Checked == true)
                {
                    (item[pconst_grdItemInformation_Rate].Controls[0] as TextBox).ReadOnly = true;
                }

                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, (item[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_Units, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdItemInformation_Rate, BL_Common.Common.Enum_TypeOfDecimalColumns.Rate);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdItemInformation_Amount, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdItemInformation_Discount1, BL_Common.Common.Enum_TypeOfDecimalColumns.Rate);

                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdItemInformation_IGSTRate, BL_Common.Common.Enum_TypeOfDecimalColumns.Rate);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdItemInformation_IGSTAmount, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);

                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdItemInformation_CGSTRate, BL_Common.Common.Enum_TypeOfDecimalColumns.Rate);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdItemInformation_CGSTAmount, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);

                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdItemInformation_SGSTRate, BL_Common.Common.Enum_TypeOfDecimalColumns.Rate);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdItemInformation_SGSTAmount, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);
            }

            if (e.Item is GridCommandItem)
            {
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

                ((e.Item as GridEditableItem)[pconst_grdItemInformation_BarcodeNo].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdItemInformation_BarcodeNo].Controls[0] as TextBox).TextChanged += new EventHandler(txtItem_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_BarcodeNo].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, ((e.Item as GridEditableItem)[pconst_grdItemInformation_BarcodeNo].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_BarcodeNo.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);
                //   ((e.Item as GridEditableItem)[pconst_grdItemInformation_Units].Controls[0] as RadNumericTextBox).AutoPostBack = true;
                //  ((e.Item as GridEditableItem)[pconst_grdItemInformation_Units].Controls[0] as RadNumericTextBox).TextChanged += new EventHandler(txtUnits_TextChanged);

                ((e.Item as GridEditableItem)[pconst_grdItemInformation_Rate].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdItemInformation_Rate].Controls[0] as TextBox).TextChanged += new EventHandler(txtRate_TextChanged);


                ((e.Item as GridEditableItem)[pconst_grdItemInformation_Discount1].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdItemInformation_Discount1].Controls[0] as TextBox).TextChanged += new EventHandler(txtDiscount_TextChanged);


                ((e.Item as GridEditableItem)[pconst_grdItemInformation_SaleUOMCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdItemInformation_SaleUOMCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtSaleUOMCode_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, ((e.Item as GridEditableItem)[pconst_grdItemInformation_SaleUOMCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_SaleUOMCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);
                //BL_Common.Grid_Common_Function.Set_Grid_AttributeForCalculationOFAmount(Session, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, ((e.Item as GridEditableItem)[pconst_grdItemInformation_Units].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdItemInformation_Rate].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdItemInformation_Amount].Controls[0] as TextBox));
                BL_Common.Grid_Common_Function.Set_Grid_AttributeForCalculationOFAmount_Discount(Session, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, ((e.Item as GridEditableItem)[pconst_grdItemInformation_Units].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdItemInformation_Rate].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdItemInformation_Amount].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdItemInformation_Discount1].Controls[0] as TextBox));

                BL_Common.Grid_Common_Function.Set_Grid_AttributeForCalculationOfGST(Session, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, ((e.Item as GridEditableItem)[pconst_grdItemInformation_Units].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdItemInformation_Rate].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdItemInformation_Discount1].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdItemInformation_Amount].Controls[0] as TextBox),
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_IGSTRate].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdItemInformation_CGSTRate].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdItemInformation_SGSTRate].Controls[0] as TextBox),
                     ((e.Item as GridEditableItem)[pconst_grdItemInformation_IGSTAmount].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdItemInformation_CGSTAmount].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdItemInformation_SGSTAmount].Controls[0] as TextBox));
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

            if (Convert.ToInt32((varGridEditableItem[pconst_grdInvoiceTCD_TCDID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdInvoiceTCD_TCDID].Controls[0] as RadNumericTextBox).Text) != 0)
            {
                objWS_Account = new WS_DentaSoft.WS_Account();
                DataSet SQL_MyDataSet;
                int TCDID = Convert.ToInt32((varGridEditableItem[pconst_grdInvoiceTCD_TCDID].Controls[0] as RadNumericTextBox).Text);

                SQL_MyDataSet = objWS_Account.Get_CalculateGST(TCDID);
                if (SQL_MyDataSet.Tables[0].Rows.Count > 0)
                {
                    (varGridEditableItem[pconst_grdInvoiceTCD_CalculateGST].Controls[0] as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet.Tables[0].Rows[0]["CalculateGST"]);

                }


            }
            else
            {
                (varGridEditableItem[pconst_grdInvoiceTCD_CalculateGST].Controls[0] as CheckBox).Text = "false";
            }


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

        protected void grdItemInformation_ItemCommand(object source, GridCommandEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if ((e.CommandName == RadGrid.EditCommandName) || (e.CommandName == RadGrid.DeleteCommandName))
            {
                if ((grdItemInformation.Items[e.Item.ItemIndex][pconst_grdItemInformation_DirectSaledetailID].Text != BL_Common.Common.Const_Zero_Value_In_String_DataType) && (grdItemInformation.Items[e.Item.ItemIndex][pconst_grdItemInformation_DirectSaledetailID].Text != pconst_grdBlankSpace)
                         && ((e.CommandName == RadGrid.EditCommandName) || (e.CommandName == RadGrid.DeleteCommandName)))
                {
                    e.Canceled = true;
                    ajxmngr.Alert("Edit/Delete Not Allowed.");
                    return;
                }
            }
            if ((e.CommandName == RadGrid.EditCommandName) || (e.CommandName == RadGrid.DeleteCommandName) ||
                (e.CommandName == RadGrid.InitInsertCommandName))
            {
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    e.Canceled = true;
                    ajxmngr.Alert("Edit Not Allowed.");
                    return;
                }
            }

            if (hdfCustomerID.Value == "")
            {
                ajxmngr.Alert("Please Provide Customer.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                e.Canceled = true;
                return;
            }

            if (Convert.ToInt32(cmbSaleOrderSource.SelectedValue == "" ? "0" : cmbSaleOrderSource.SelectedValue) == 0)
            {
                ajxmngr.Alert("Please Select Sale Order Source.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSaleOrderSource);
                e.Canceled = true;
                return;
            }

            if ((Convert.ToInt32(cmbSaleOrderSource.SelectedValue == "" ? "0" : cmbSaleOrderSource.SelectedValue) == Convert.ToInt32(BL_Common.Common.Const_Common_SaleOrderSource_Online))
                || (Convert.ToInt32(cmbSaleOrderSource.SelectedValue == "" ? "0" : cmbSaleOrderSource.SelectedValue) == Convert.ToInt32(BL_Common.Common.Const_Common_SaleOrderSource_Export)))
            {
                if (txtRefDocNo.Text == "")
                {
                    ajxmngr.Alert("Please Provide Sale Order No.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                    e.Canceled = true;
                    return;
                }
            }

            if (fuBtnUpload.HasFile == true)
            {
                ajxmngr.Alert("File has been uploaded, cannot be add record.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                e.Canceled = true;
                return;
            }
            if ((objLogin_Information.LoginCompanyCode == "IDL" && objLogin_Information.LoginOrganizationUnitID == (int)BL_Common.Common.Enum_OU.Vedia_Solutions) &&
                    (Convert.ToInt32(cmbSaleOrderSource.SelectedValue == "" ? "0" : cmbSaleOrderSource.SelectedValue) == Convert.ToInt32(BL_Common.Common.Const_Common_SaleOrderSource_Export)))
            {
                DataTable dt = new DataTable();

                dt.Columns.Add("ItemID", typeof(Int32));
                dt.Columns.Add("PackingSize", typeof(Int32));
                dt.Columns.Add("IsPINew", typeof(bool));
                dt.Columns.Add("IsPIBarcode", typeof(bool));
                dt.Columns.Add("BarcodeNo", typeof(string));
                ViewState["dtItemPackingSize"] = dt;

            }


            DataSet SQL_MyDataSet = new DataSet();
            SQL_MyDataSet = (DataSet)ViewState["MM_DirectSale_Dataset"];
            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
            ViewState["All"] = true;
            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset(e);
                if (e.CommandName == RadGrid.DeleteCommandName || e.CommandName == RadGrid.PerformInsertCommandName)
                {
                    BL_Common.Grid_Common_Function.Set_Serial_Number((ViewState["MM_TDirectSale_Detail"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectSaleDetail], pconst_grdItemInformation_Edit, pconst_grdItemInformation_Delete, pconst_grdItemInformation_SerialNo);
                }
                ViewState["Enable_Edit_Delete_Column"] = true;
                if (e.CommandName != RadGrid.PerformInsertCommandName)
                {
                    ViewState["DirectSale_Detail_SerialNo"] = 0;
                }

            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                ViewState["MM_TDirectSale_Detail"] = null;
                ViewState["MM_TDirectSale_Detail"] = (ViewState["MM_TDirectSale_Detail"] as DataSet).Copy();
                ViewState["DirectSale_Detail_SerialNo"] = 0;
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
                    if ((grdItemInformation.EditItems.Count != 0) || (grdItemInformation.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }

                    if (hdfOrganizationUnitID.Value == "")
                    {
                        ajxmngr.Alert((ViewState["MM_TDirectSale_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                        e.Canceled = true;


                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    }
                }

            }
            if ((e.CommandName == RadGrid.CancelCommandName) || (e.CommandName == RadGrid.InitInsertCommandName))
            {
                ViewState["DirectSale_Detail_SerialNo"] = 0;
            }
            if ((e.CommandName == RadGrid.EditCommandName) || (e.CommandName == "RowClick"))
            {
                ViewState["Enable_Edit_Delete_Column"] = true;
                ViewState["DirectSale_Detail_SerialNo"] = grdItemInformation.Items[e.Item.ItemIndex][pconst_grdItemInformation_SerialNo].Text;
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
                    ajxmngr.Alert("Please Scan Item Barcode");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_BarcodeNo, false);
                }
                if (varColumnUniqueName == pconst_grdItemInformation_SaleUOMID)
                {
                    ajxmngr.Alert("Please Provide Sale UOM Code");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_SaleUOMCode, false);
                }
                if (varColumnUniqueName == pconst_grdItemInformation_Units)
                {
                    ajxmngr.Alert("Please Provide Units");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_Units, false);
                }
                //    if (varColumnUniqueName == pconst_grdItemInformation_Rate)
                //    {
                //        ajxmngr.Alert("Please Provide Rate");
                //        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_Rate, false);
                //    }
                //    if (varColumnUniqueName == pconst_grdItemInformation_Amount)
                //    {
                //        ajxmngr.Alert("Please Provide Amount");
                //        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_Rate, false);
                //    }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }

        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["MM_TDirectSale_Detail"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TDirectSaleDetail].NewRow();
                    }
                    else
                    {
                        // DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TDirectSaleDetail].Rows[e.Item.ItemIndex];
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

                            //if ((objLogin_Information.LoginOrganizationUnitID == (int)BL_Common.Common.Enum_OU.Vedia_Solutions) &&
                            //    (Convert.ToInt32(cmbSaleOrderSource.SelectedValue == "" ? "0" : cmbSaleOrderSource.SelectedValue) == Convert.ToInt32(BL_Common.Common.Const_Common_SaleOrderSource_Export)))
                            //{

                            //    if (Convert.ToInt32((DataSet_Row[pconst_grdItemInformation_Units.Replace("#", "")].ToString())) > Convert.ToInt32(ViewState["SaleOrderUnits"]))
                            //    {
                            //        ajxmngr.Alert("Units cannot be greater than Sale Order Units");
                            //        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, e.Item.ItemIndex, pconst_grdItemInformation_Units, false);
                            //        e.Canceled = true;
                            //        return;
                            //    }
                            //}

                            //if (Convert.ToDecimal(DataSet_Row[pconst_grdItemInformation_Rate].ToString() == "" ? "0" : DataSet_Row[pconst_grdItemInformation_Rate].ToString()) != 0 || Convert.ToDecimal(ViewState["FinalPurchaseRate"].ToString() == "" ? "0" : ViewState["FinalPurchaseRate"].ToString()) != 0)
                            //{
                            //    decimal varAtualRate = Convert.ToDecimal(DataSet_Row[pconst_grdItemInformation_Rate].ToString());
                            //    decimal varFinalPurchaseRate = Convert.ToDecimal(ViewState["FinalPurchaseRate"].ToString());
                            //    decimal varResult = 0;
                            //    varResult = varAtualRate / varFinalPurchaseRate * 100;

                            //    if (varResult < 110)
                            //    {
                            //        ajxmngr.Alert("Item Sale Price should be 10% more than or equals Purchase Price : " + varFinalPurchaseRate);
                            //        e.Canceled = true;
                            //        return;
                            //    }
                            //}

                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                DataSet_Row[pconst_grdItemInformation_Delete] = false;
                                DataSet_Row[pconst_grdItemInformation_DirectSaledetailID] = 0;
                                DataSet_Row[pconst_grdItemInformation_SerialNo] = grdItemInformation.Items.Count + 1;
                                ViewState["DirectSale_Detail_SerialNo"] = grdItemInformation.Items.Count + 1;
                                SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TDirectSaleDetail].Rows.Add(DataSet_Row);

                                ViewState["MM_TDirectSale_Detail"] = SQL_MyDataSet_Detail_Information;
                                grdItemInformation.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TDirectSaleDetail].Rows.Count;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdItemInformation_Edit] = true;
                                ViewState["MM_TDirectSale_Detail"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdItemInformation.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["MM_TDirectSale_Detail"];
                    ViewState["Item_Deleted"] = !Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TDirectSaleDetail].Rows[e.Item.ItemIndex][pconst_grdItemInformation_Delete]);
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TDirectSaleDetail].Rows[e.Item.ItemIndex][pconst_grdItemInformation_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TDirectSaleDetail].Rows[e.Item.ItemIndex][pconst_grdItemInformation_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TDirectSaleDetail].Rows[e.Item.ItemIndex][pconst_grdItemInformation_Delete].ToString()));
                    ViewState["MM_TDirectSale_Detail"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        #endregion

        #region Text Change Header & Grid

        protected void txtRecord_Top_TextChanged(object sender, EventArgs e)
        {
            txtRecord.Text = txtRecord_Top.Text;
        }
        protected void txtRecord_TextChanged(object sender, EventArgs e)
        {
            txtRecord_Top.Text = txtRecord.Text;
        }
        protected void txtUnits_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            ViewState["All"] = false;
            GridEditableItem varGridEditableItem = (sender as RadNumericTextBox).NamingContainer as GridEditableItem;
            if ((varGridEditableItem[pconst_grdItemInformation_BarcodeNo].Controls[0] as TextBox).Text == "")
            {
                ajxmngr.Alert("Please Scan Barcode first !");
                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varGridEditableItem.ItemIndex, pconst_grdItemInformation_BarcodeNo, false);
                return;
            }

            //if ((objLogin_Information.LoginOrganizationUnitID == (int)BL_Common.Common.Enum_OU.Vedia_Solutions) &&
            //              (Convert.ToInt32(cmbSaleOrderSource.SelectedValue == "" ? "0" : cmbSaleOrderSource.SelectedValue) == Convert.ToInt32(BL_Common.Common.Const_Common_SaleOrderSource_Export)))
            //{
            //    if (Convert.ToInt32(ViewState["SaleOrderUnits"]) > Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_Units].Controls[0] as TextBox).Text))
            //    {
            //        ajxmngr.Alert("Units cannot be greater than Sale Order Units");
            //        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varGridEditableItem.ItemIndex, pconst_grdItemInformation_BarcodeNo, false);
            //        return;
            //    }
            //}
            //New Changes As per Shelves Inventory on 17.10.2018 By Vivek
            if (CheckforAvailable_Units((sender as RadNumericTextBox), varGridEditableItem.ItemIndex,
            Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_BarcodeID].Controls[0] as RadNumericTextBox).Text),
            Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_BarcodeDetailID].Controls[0] as RadNumericTextBox).Text),
            (varGridEditableItem[pconst_grdItemInformation_BarcodeNo].Controls[0] as TextBox).Text,
            Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text),
            Convert.ToDecimal((sender as RadNumericTextBox).Text),
            Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ShelvesID].Controls[0] as RadNumericTextBox).Text),
            Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_BarcodeshelvesID].Controls[0] as RadNumericTextBox).Text)

            ) == true)
            {
                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varGridEditableItem.ItemIndex, pconst_grdItemInformation_Rate, true);
            }

            (varGridEditableItem[pconst_grdItemInformation_Amount].Controls[0] as TextBox).Text = (
              Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text == "" ? "0" :
                (varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text) *
                Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_Units].Controls[0] as TextBox).Text == "" ? "0" :
                (varGridEditableItem[pconst_grdItemInformation_Units].Controls[0] as TextBox).Text)).ToString();

        }

        protected void txtDiscount_TextChanged(object sender, EventArgs e)
        {

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

            if ((sender as TextBox).Text != "" && Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text == "" ? "0" : (varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text) == 0)
            {
                ajxmngr.Alert("Discount amount is not allowed when Rate is 0.");
                (varGridEditableItem[pconst_grdItemInformation_Discount1].Controls[0] as TextBox).Text = "";
                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varGridEditableItem.ItemIndex, pconst_grdItemInformation_Discount1, false);
                return;
            }
        }

        protected void txtRate_TextChanged(object sender, EventArgs e)
        {
            ViewState["All"] = false;
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

            LinkButton lnkbtnAttribute = new LinkButton();
            if ((varGridEditableItem[pconst_grdItemInformation_BarcodeNo].Controls[0] as TextBox).Text == "")
            {
                ajxmngr.Alert("Please Scan Barcode first !");
                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varGridEditableItem.ItemIndex, pconst_grdItemInformation_BarcodeNo, false);
                return;
            }

            if (Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text == "" ? "0" : (varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text) == 0
                && Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_Discount1].Controls[0] as TextBox).Text == "" ? "0" : (varGridEditableItem[pconst_grdItemInformation_Discount1].Controls[0] as TextBox).Text) != 0)
            {
                ajxmngr.Alert("Discount amount is not allowed when Rate is 0.");
                (varGridEditableItem[pconst_grdItemInformation_Discount1].Controls[0] as TextBox).Text = "";
                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varGridEditableItem.ItemIndex, pconst_grdItemInformation_Rate, false);
                return;
            }


            decimal varMinimum = Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_Minimum].Controls[0] as TextBox).Text == "" ? "0" : (varGridEditableItem[pconst_grdItemInformation_Minimum].Controls[0] as TextBox).Text);
            decimal varMaximum = Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_Maximum].Controls[0] as TextBox).Text == "" ? "0" : (varGridEditableItem[pconst_grdItemInformation_Maximum].Controls[0] as TextBox).Text);
            if (varMinimum != 0 && varMaximum != 0)
            {
                if ((varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text != "" && Convert.ToBoolean((varGridEditableItem[pconst_grdItemInformation_FixedRate].Controls[0] as CheckBox).Checked) == false)
                {
                    if (Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text) >= Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_Minimum].Controls[0] as TextBox).Text)
                        && Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text) <= Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_Maximum].Controls[0] as TextBox).Text))
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
                    }
                    else
                    {
                        string MinimumRate = Math.Round(Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_Minimum].Controls[0] as TextBox).Text)).ToString();
                        string MaximumRate = Math.Round(Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_Maximum].Controls[0] as TextBox).Text)).ToString();
                        ajxmngr.Alert("Rate Should be Between " + MinimumRate + " To " + MaximumRate);
                        (varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text = "";
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as TextBox));
                    }
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
            }

            //(varGridEditableItem[pconst_grdItemInformation_Amount].Controls[0] as RadNumericTextBox).Text = (
            //  Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as RadNumericTextBox).Text == "" ? "0" :
            //    (varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as RadNumericTextBox).Text) *
            //    Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_Units].Controls[0] as RadNumericTextBox).Text == "" ? "0" :
            //    (varGridEditableItem[pconst_grdItemInformation_Units].Controls[0] as RadNumericTextBox).Text)).ToString();

            //BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varGridEditableItem.ItemIndex, pconst_grdItemInformation_Remark, true);

        }

        protected void txtItem_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            grdItemInformation.Focus();
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            LinkButton lnkbtnAttribute = new LinkButton();
            //added by Sudhir
            string msg1 = BL_Common.Form_Common_Method.MM_Consumption_Check_Barcode(Session, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? "0" : hdfOrganizationUnitID.Value),
                 0, (sender as TextBox).Text.Trim(), (int)BL_Common.Common.Enum_SituationID.TwentyFive);
            if (msg1 != "")
            {
                ajxmngr.Alert(msg1);
                (sender as TextBox).Text = "";
                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varGridEditableItem.ItemIndex, pconst_grdItemInformation_BarcodeNo, false);
                (varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_BarcodeID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_BarcodeDetailID].Controls[0] as RadNumericTextBox).Text = "0";
                (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_BarcodeNo].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_ConsumedUnits].Controls[0] as RadNumericTextBox).Text = "0";
                (varGridEditableItem[pconst_grdItemInformation_ConsumableUnits].Controls[0] as RadNumericTextBox).Text = "0";
                (varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text = "0";
                (varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_UOM].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked = false;
                (varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_Units].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_Discount1].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_Amount].Controls[0] as TextBox).Text = "";

                (varGridEditableItem[pconst_grdItemInformation_IGSTRate].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_IGSTAmount].Controls[0] as TextBox).Text = "";

                (varGridEditableItem[pconst_grdItemInformation_CGSTRate].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_CGSTAmount].Controls[0] as TextBox).Text = "";

                (varGridEditableItem[pconst_grdItemInformation_SGSTRate].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_SGSTAmount].Controls[0] as TextBox).Text = "";
                //New Changes As per Shelves Inventory on 17.10.2018 By Vivek
                (varGridEditableItem[pconst_grdItemInformation_ShelvesID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_ShelvesCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_Shelves].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_BarcodeshelvesID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_Weight].Controls[0] as RadNumericTextBox).Text = "";

                return;
            }
            //
            DataSet Ds = new DataSet();
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.TwentyFive, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem_Barcode, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow,
             objLogin_Information.LoginCompanyID, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, 0, (sender as TextBox).Text.Trim(), false, false, 0, 0, 0, BL_Common.Common.Enum_SituationID.TwentyFive);


            (varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();

            decimal varRate = 0;
            int varPIPackingSizeUnits = 0;
            bool varIsPINew = false;
            bool varIsPIBarcode = false;

            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            if ((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text != "")
            {
                if ((Convert.ToInt32(cmbSaleOrderSource.SelectedValue == "" ? "0" : cmbSaleOrderSource.SelectedValue) == Convert.ToInt32(BL_Common.Common.Const_Common_SaleOrderSource_Online))
                 || (Convert.ToInt32(cmbSaleOrderSource.SelectedValue == "" ? "0" : cmbSaleOrderSource.SelectedValue) == Convert.ToInt32(BL_Common.Common.Const_Common_SaleOrderSource_Export)))
                {
                    if (txtRefDocNo.Text == "")
                    {
                        (varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text = "";
                        (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[pconst_grdItemInformation_BarcodeNo].Controls[0] as TextBox).Text = "";
                        ajxmngr.Alert("Please Provide Sale Order No.");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                        return;
                    }

                    Ds = objWS_MaterialManagement.Fn_Check_Item_ExistsORNot(Convert.ToInt32(My_DataRow["BarcodeID"].ToString() == "" ? "0" : My_DataRow["BarcodeID"].ToString()),
                        Convert.ToInt32(My_DataRow["BarcodeDetailID"].ToString() == "" ? "0" : My_DataRow["BarcodeDetailID"].ToString()),
                        Convert.ToString(My_DataRow["BarcodeNo"].ToString() == "" ? "0" : My_DataRow["BarcodeNo"].ToString()),
                        Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text == "" ? "0" : (varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text),
                        txtRefDocNo.Text);

                    if (Ds != null && Ds.Tables[0].Rows.Count == 0)
                    {
                        (varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text = "";
                        (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[pconst_grdItemInformation_BarcodeNo].Controls[0] as TextBox).Text = "";
                        ajxmngr.Alert("Given Item's Barcode not available in Sale order.");
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varGridEditableItem.ItemIndex, pconst_grdItemInformation_BarcodeNo, false);
                        return;
                    }
                    else
                    {

                        if ((objLogin_Information.LoginCompanyCode == "IDL" && objLogin_Information.LoginOrganizationUnitID == (int)BL_Common.Common.Enum_OU.Vedia_Solutions) &&
                           (Convert.ToInt32(cmbSaleOrderSource.SelectedValue == "" ? "0" : cmbSaleOrderSource.SelectedValue) == Convert.ToInt32(BL_Common.Common.Const_Common_SaleOrderSource_Export)))
                        {
                            DataTable dt = (DataTable)ViewState["dtItemPackingSize"];

                            DataRow dr = Ds.Tables[0].Rows[0];

                            int varItemID = Convert.ToInt32(dr["ItemID"]);
                            int varPackingSize = Convert.ToInt32(dr["PackingSize"]);
                            int varSaleOrderUnits = Convert.ToInt32(dr["SaleOrderUnits"]);

                            string varBarcodeNo = (sender as TextBox).Text.Trim();

                            ViewState["SaleOrderUnits"] = varSaleOrderUnits;


                            varRate = Convert.ToDecimal(dr["Rate"]);
                            varPIPackingSizeUnits = Convert.ToInt32(dr["PIPackingSizeUnits"]);
                            varIsPINew = Convert.ToBoolean(dr["IsPINew"]);
                            varIsPIBarcode = Convert.ToBoolean(dr["IsPIBarcode"]);



                            if (ViewState["dtItemPackingSizeList"] == null)
                            {
                                dt.Rows.Add(varItemID, varPackingSize, varIsPINew, varIsPIBarcode, varBarcodeNo);
                                ViewState["dtItemPackingSizeList"] = dt;
                                ViewState["dtItemPackingSizeListAll"] = dt;
                            }
                            else
                            {

                                DataTable dt1 = (DataTable)ViewState["dtItemPackingSizeList"];

                                if (dt1.Select("ItemID =" + varItemID).Count() == 0)
                                {
                                    dt1.Rows.Add(varItemID, varPackingSize, varIsPINew, varIsPIBarcode, varBarcodeNo);
                                    ViewState["dtItemPackingSizeList"] = dt1;
                                }

                                DataTable dt2 = (DataTable)ViewState["dtItemPackingSizeListAll"];
                                dt2.Rows.Add(varItemID, varPackingSize, varIsPINew, varIsPIBarcode, varBarcodeNo);
                                ViewState["dtItemPackingSizeListAll"] = dt2;
                            }

                        }
                    }

                }

                string[] varGSTEffectiveDate = Convert.ToString(BL_Common.Common.Const_GSTEffectiveDate_DirectSale).Split('-').ToArray();
                DateTime newGSTEffectDate = new DateTime(Convert.ToInt32(varGSTEffectiveDate[0]), Convert.ToInt32(varGSTEffectiveDate[1]), Convert.ToInt32(varGSTEffectiveDate[2]));

                if (Convert.ToDateTime(dtpTransactionDate.SelectedDate).Date > newGSTEffectDate.Date)
                {

                    DataSet dsMM_TDirectSale_GetItemGSTRate = new BL_Common.Form_Common_Method().Get_PurchaseOrSaleTypeGSTRate(Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale), Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text),
                         Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(cmbCurrency.SelectedValue), 0
                         , Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)
                         );

                    if (dsMM_TDirectSale_GetItemGSTRate != null)
                    {

                        if (dsMM_TDirectSale_GetItemGSTRate != null && dsMM_TDirectSale_GetItemGSTRate.Tables[1].Rows.Count > 0)
                        {
                            for (int i = 0; i < dsMM_TDirectSale_GetItemGSTRate.Tables[1].Rows.Count; i++)
                            {
                                if (BL_Common.Form_Common_Method.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCDAccountDefination), Convert.ToInt32(dsMM_TDirectSale_GetItemGSTRate.Tables[1].Rows[i]["TCDID"]),
                                    Convert.ToInt32(ViewState["ModuleReferenceID"]), 0, 0, 0, 0, Convert.ToInt32(cmbCurrency.SelectedValue), 0,
                                    Convert.ToDateTime(dtpTransactionDate.SelectedDate), (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales,
                                    (byte)BL_Common.Common.Enum_DebitCredit.Credit, Convert.ToByte(BL_Common.Common.Enum_SituationID.None),
                                     Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                                {
                                    (varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text = "";
                                    (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = "";
                                    (varGridEditableItem[pconst_grdItemInformation_BarcodeNo].Controls[0] as TextBox).Text = "";
                                    ajxmngr.Alert("Applied TCD Account is not available for : " + dsMM_TDirectSale_GetItemGSTRate.Tables[1].Rows[i]["TypeCode"]);
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varGridEditableItem.ItemIndex, pconst_grdItemInformation_BarcodeNo, false);

                                    return;
                                }

                                if (BL_Common.Form_Common_Method.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MSaleType),
                                    Convert.ToInt32(dsMM_TDirectSale_GetItemGSTRate.Tables[1].Rows[i]["TypeID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : dsMM_TDirectSale_GetItemGSTRate.Tables[1].Rows[i]["TypeID"].ToString()),
                                Convert.ToInt32(ViewState["ModuleReferenceID"]), 0, 0, 0, 0, Convert.ToInt32(cmbCurrency.SelectedValue), 0,
                                Convert.ToDateTime(dtpTransactionDate.SelectedDate), (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales,
                                (byte)BL_Common.Common.Enum_DebitCredit.Credit, Convert.ToByte(BL_Common.Common.Enum_SituationID.None),
                                 Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                                {
                                    (varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text = "";
                                    (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = "";
                                    (varGridEditableItem[pconst_grdItemInformation_BarcodeNo].Controls[0] as TextBox).Text = "";
                                    ajxmngr.Alert("Applied General Ledger Account is not proper for : " + dsMM_TDirectSale_GetItemGSTRate.Tables[1].Rows[i]["TypeCode"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varGridEditableItem.ItemIndex, pconst_grdItemInformation_BarcodeNo, false);
                                    return;
                                }

                            }
                        }

                        ViewState["StateID"] = dsMM_TDirectSale_GetItemGSTRate.Tables[0].Rows[0]["StateID"];

                        if (Convert.ToInt32(ViewState["StateID"]) == 3)//OU State Not Found
                        {
                            (varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text = "";
                            (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = "";
                            (varGridEditableItem[pconst_grdItemInformation_BarcodeNo].Controls[0] as TextBox).Text = "";
                            ajxmngr.Alert("Organization Unit State not found. Kindly Contact to Administrator.");
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varGridEditableItem.ItemIndex, pconst_grdItemInformation_BarcodeNo, false);

                            return;
                        }

                        if (Convert.ToInt32(ViewState["StateID"]) == 2)//State Not Found for customer or supplier
                        {
                            (varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text = "";
                            (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = "";
                            (varGridEditableItem[pconst_grdItemInformation_BarcodeNo].Controls[0] as TextBox).Text = "";
                            ajxmngr.Alert("Provided Customer State not found");
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varGridEditableItem.ItemIndex, pconst_grdItemInformation_BarcodeNo, false);

                            return;
                        }

                        //if (Convert.ToDecimal(dsMM_TDirectSale_GetItemGSTRate.Tables[0].Rows[0][pconst_grdItemInformation_IGSTRate]) == 0 ||
                        //    Convert.ToDecimal(dsMM_TDirectSale_GetItemGSTRate.Tables[0].Rows[0][pconst_grdItemInformation_CGSTRate]) == 0 ||
                        //    Convert.ToDecimal(dsMM_TDirectSale_GetItemGSTRate.Tables[0].Rows[0][pconst_grdItemInformation_SGSTRate]) == 0)
                        if (dsMM_TDirectSale_GetItemGSTRate.Tables[1].Rows.Count == 0)
                        {

                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varGridEditableItem.ItemIndex, pconst_grdItemInformation_BarcodeNo, false);
                            ajxmngr.Alert("Item Tax not mapped for Code : " + (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text);

                            (varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text = "";
                            (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = "";
                            (varGridEditableItem[pconst_grdItemInformation_BarcodeNo].Controls[0] as TextBox).Text = "";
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
                        (varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text = "";
                        (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[pconst_grdItemInformation_BarcodeNo].Controls[0] as TextBox).Text = "";
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varGridEditableItem.ItemIndex, pconst_grdItemInformation_BarcodeNo, false);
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

                (varGridEditableItem[pconst_grdItemInformation_BarcodeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["BarcodeID"].ToString();
                (varGridEditableItem[pconst_grdItemInformation_BarcodeDetailID].Controls[0] as RadNumericTextBox).Text = My_DataRow["BarcodeDetailID"].ToString();
                (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                (varGridEditableItem[pconst_grdItemInformation_BarcodeNo].Controls[0] as TextBox).Text = My_DataRow["BarcodeNo"].ToString();
                (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
                (varGridEditableItem[pconst_grdItemInformation_ConsumedUnits].Controls[0] as RadNumericTextBox).Text = My_DataRow["ConsumedUnits"].ToString();
                (varGridEditableItem[pconst_grdItemInformation_ConsumableUnits].Controls[0] as RadNumericTextBox).Text = My_DataRow["AvailableUnits"].ToString();
                (varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text = My_DataRow["BaseUOMID"].ToString();
                (varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).Text = My_DataRow["BaseUOMCode"].ToString();
                (varGridEditableItem[pconst_grdItemInformation_UOM].Controls[0] as TextBox).Text = My_DataRow["BaseUOM"].ToString();
                (varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["DecimalAllowed"].ToString() == "" ? "false" : My_DataRow["DecimalAllowed"].ToString());
                (varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text = ((Convert.ToInt32(cmbSaleOrderSource.SelectedValue == "" ? "0" : cmbSaleOrderSource.SelectedValue) == Convert.ToInt32(BL_Common.Common.Const_Common_SaleOrderSource_Online))
                                                                                                       )
                                                                                                        ? Ds.Tables[0].Rows[0]["Rate"].ToString() : My_DataRow["Rate"].ToString();
                (varGridEditableItem[pconst_grdItemInformation_Units].Controls[0] as TextBox).Text = My_DataRow["ConsumableUnits"].ToString();
                (varGridEditableItem[pconst_grdItemInformation_TransactionDate1].Controls[0] as TextBox).Text = My_DataRow["TransactionDate1"].ToString();
                (varGridEditableItem[pconst_grdItemInformation_Discount1].Controls[0] as TextBox).Text = "0";
                (varGridEditableItem[pconst_grdItemInformation_Amount].Controls[0] as TextBox).Text = "0";
                (varGridEditableItem[pconst_grdItemInformation_IGSTAmount].Controls[0] as TextBox).Text = "0";
                (varGridEditableItem[pconst_grdItemInformation_CGSTAmount].Controls[0] as TextBox).Text = "0";
                (varGridEditableItem[pconst_grdItemInformation_SGSTAmount].Controls[0] as TextBox).Text = "0";
                //New Changes As per Shelves Inventory on 17.10.2018 By Vivek
                (varGridEditableItem[pconst_grdItemInformation_ShelvesID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ShelvesID"].ToString();
                (varGridEditableItem[pconst_grdItemInformation_ShelvesCode].Controls[0] as TextBox).Text = My_DataRow["ShelvesCode"].ToString();
                (varGridEditableItem[pconst_grdItemInformation_Shelves].Controls[0] as TextBox).Text = My_DataRow["Shelves"].ToString();
                (varGridEditableItem[pconst_grdItemInformation_BarcodeshelvesID].Controls[0] as RadNumericTextBox).Text = My_DataRow["BarcodeshelvesID"].ToString();
                (varGridEditableItem[pconst_grdItemInformation_Weight].Controls[0] as RadNumericTextBox).Text = My_DataRow["Weight"].ToString();


                ViewState["FinalPurchaseRate"] = (varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text;//My_DataRow["Rate"].ToString();

                DataSet Pricelist_Alldata = new DataSet();

                if ((Convert.ToInt32(cmbSaleOrderSource.SelectedValue == "" ? "0" : cmbSaleOrderSource.SelectedValue) == Convert.ToInt32(BL_Common.Common.Const_Common_SaleOrderSource_Offline))
                    || (Convert.ToInt32(cmbSaleOrderSource.SelectedValue == "" ? "0" : cmbSaleOrderSource.SelectedValue) == Convert.ToInt32(BL_Common.Common.Const_Common_SaleOrderSource_Export)))
                {
                    Pricelist_Alldata = objWS_MaterialManagement.Get_PP_MPricelist_Rate(Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(BL_Common.Common.Enum_Auto_PP_PriceListType.Sales), 0, Convert.ToDateTime(dtpTransactionDate.SelectedDate));
                    if (Pricelist_Alldata.Tables[0].Rows.Count != 0)
                    {
                        (varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text = Pricelist_Alldata.Tables[0].Rows[0]["ActualRate"].ToString();

                        if (varIsPINew == true)
                        {
                            (varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text = Convert.ToString(varRate);
                            (varGridEditableItem[pconst_grdItemInformation_Units].Controls[0] as TextBox).Text = Convert.ToString(varPIPackingSizeUnits);

                        }

                        ViewState["ActualRate"] = Pricelist_Alldata.Tables[0].Rows[0]["ActualRate"].ToString();
                        (varGridEditableItem[pconst_grdItemInformation_Amount].Controls[0] as TextBox).Text =
                          (

                          Math.Round((Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text == "" ? "0" :
                      (varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text) *
                      Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_Units].Controls[0] as TextBox).Text == "" ? "0" :
                      (varGridEditableItem[pconst_grdItemInformation_Units].Controls[0] as TextBox).Text)) -
                      Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_Discount1].Controls[0] as TextBox).Text == "" ? "0" :
                      (varGridEditableItem[pconst_grdItemInformation_Discount1].Controls[0] as TextBox).Text))).ToString();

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
                        (varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text = "";
                        (varGridEditableItem[pconst_grdItemInformation_BarcodeID].Controls[0] as RadNumericTextBox).Text = "";
                        (varGridEditableItem[pconst_grdItemInformation_BarcodeDetailID].Controls[0] as RadNumericTextBox).Text = "0";
                        (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[pconst_grdItemInformation_BarcodeNo].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[pconst_grdItemInformation_ConsumedUnits].Controls[0] as RadNumericTextBox).Text = "0";
                        (varGridEditableItem[pconst_grdItemInformation_ConsumableUnits].Controls[0] as RadNumericTextBox).Text = "0";
                        (varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text = "0";
                        (varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[pconst_grdItemInformation_UOM].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked = false;
                        (varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[pconst_grdItemInformation_Units].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[pconst_grdItemInformation_Discount1].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[pconst_grdItemInformation_Amount].Controls[0] as TextBox).Text = "";

                        (varGridEditableItem[pconst_grdItemInformation_IGSTRate].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[pconst_grdItemInformation_IGSTAmount].Controls[0] as TextBox).Text = "";

                        (varGridEditableItem[pconst_grdItemInformation_CGSTRate].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[pconst_grdItemInformation_CGSTAmount].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[pconst_grdItemInformation_Minimum].Controls[0] as TextBox).Text = "0";
                        (varGridEditableItem[pconst_grdItemInformation_Maximum].Controls[0] as TextBox).Text = "0";

                        (varGridEditableItem[pconst_grdItemInformation_SGSTRate].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[pconst_grdItemInformation_SGSTAmount].Controls[0] as TextBox).Text = "";
                        //New Changes As per Shelves Inventory on 17.10.2018 By Vivek
                        (varGridEditableItem[pconst_grdItemInformation_ShelvesID].Controls[0] as RadNumericTextBox).Text = "";
                        (varGridEditableItem[pconst_grdItemInformation_ShelvesCode].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[pconst_grdItemInformation_Shelves].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[pconst_grdItemInformation_BarcodeshelvesID].Controls[0] as RadNumericTextBox).Text = "";
                        (varGridEditableItem[pconst_grdItemInformation_Weight].Controls[0] as RadNumericTextBox).Text = "";

                        ajxmngr.Alert("Provided Item not belongs to selected Customer pricelist.");
                    }
                }
            }
            else
            {
                (varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_BarcodeID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_BarcodeDetailID].Controls[0] as RadNumericTextBox).Text = "0";
                (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_BarcodeNo].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_ConsumedUnits].Controls[0] as RadNumericTextBox).Text = "0";
                (varGridEditableItem[pconst_grdItemInformation_ConsumableUnits].Controls[0] as RadNumericTextBox).Text = "0";
                (varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text = "0";
                (varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_UOM].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked = false;
                (varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_Units].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_Discount1].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_Amount].Controls[0] as TextBox).Text = "";

                (varGridEditableItem[pconst_grdItemInformation_IGSTRate].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_IGSTAmount].Controls[0] as TextBox).Text = "";

                (varGridEditableItem[pconst_grdItemInformation_CGSTRate].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_CGSTAmount].Controls[0] as TextBox).Text = "";

                (varGridEditableItem[pconst_grdItemInformation_SGSTRate].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_SGSTAmount].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_Minimum].Controls[0] as TextBox).Text = "0";
                (varGridEditableItem[pconst_grdItemInformation_Maximum].Controls[0] as TextBox).Text = "0";
                //New Changes As per Shelves Inventory on 17.10.2018 By Vivek
                (varGridEditableItem[pconst_grdItemInformation_ShelvesID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_ShelvesCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_Shelves].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_BarcodeshelvesID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_Weight].Controls[0] as RadNumericTextBox).Text = "";
            }
            if ((varGridEditableItem[pconst_grdItemInformation_BarcodeNo].Controls[0] as TextBox).Text.ToString().Contains("K") || varIsPINew == true)
            {
                (varGridEditableItem[pconst_grdItemInformation_Units].Controls[0] as TextBox).Enabled = false;
            }
            else
            {
                (varGridEditableItem[pconst_grdItemInformation_Units].Controls[0] as TextBox).Enabled = true;
            }

            ViewState["SearchComponentButtonClicked"] = false;
            hdfSearchComponent.Value = "";

            if ((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text == "")
            {
                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varGridEditableItem.ItemIndex, pconst_grdItemInformation_BarcodeNo, false);
            }
            else
            {
                //validate FIFO SYSTEM on 4-6-2018 by sanjay
                string msg2 = BL_Common.Form_Common_Method.MM_ValidateBarcode_forFIFOApplicable(Session, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? "0" : hdfOrganizationUnitID.Value),
                Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text == "" ? "0" : (varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text),
                Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_BarcodeID].Controls[0] as RadNumericTextBox).Text == "" ? "0" : (varGridEditableItem[pconst_grdItemInformation_BarcodeID].Controls[0] as RadNumericTextBox).Text),
                Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_BarcodeDetailID].Controls[0] as RadNumericTextBox).Text == "" ? "0" : (varGridEditableItem[pconst_grdItemInformation_BarcodeDetailID].Controls[0] as RadNumericTextBox).Text), (sender as TextBox).Text.Trim(), 1);
                if (msg2 != "")
                {
                    ajxmngr.Alert(msg2);
                    (sender as TextBox).Text = "";
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varGridEditableItem.ItemIndex, pconst_grdItemInformation_BarcodeNo, false);
                    (varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_BarcodeID].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_BarcodeDetailID].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_BarcodeNo].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_ConsumedUnits].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_ConsumableUnits].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_UOM].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked = false;
                    (varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_Units].Controls[0] as TextBox).Text = "";
                    return;
                }

                //BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session, grdItemInformation, (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemCode].UniqueName].Controls[0] as TextBox).Text, (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).Text);
                // BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varGridEditableItem.ItemIndex, pconst_grdItemInformation_Units, false);
                if (Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_Units].Controls[0] as TextBox).Text == "" ? "0" : (varGridEditableItem[pconst_grdItemInformation_Units].Controls[0] as TextBox).Text) == 0)
                {
                    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Units].Controls[0] as RadNumericTextBox));
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varGridEditableItem.ItemIndex, pconst_grdItemInformation_SaleUOMCode, false);

                }
                else
                {
                    // BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Employee].Controls[0] as TextBox));
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varGridEditableItem.ItemIndex, pconst_grdItemInformation_SaleUOMCode, false);

                }

            }
        }

        protected void txtSaleUOMCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow; DataSet My_DataSet = new DataSet();

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_SaleUOMCode.ToString()), out My_DataRow,
                   (sender as TextBox).Text.Trim(), 0, false, true, BL_Common.Common.Enum_SituationID.None);

            (varGridEditableItem[pconst_grdItemInformation_SaleUOMID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_SaleUOMCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_SaleUOM].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            ViewState["SearchComponentButtonClicked"] = false;
            if (My_DataRow["ID"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_SaleUOMCode].Controls[0] as TextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Units].Controls[0] as TextBox));
            }
            hdfSearchComponent.Value = "";
        }

        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {
            if ((ViewState["MM_TDirectSale_Detail"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectSaleDetail].Rows.Count != 0)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_OU"] = true;
                return;
            }
            else
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow);

                hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
                txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
                txtOrganizationUnitDescription.Text = My_DataRow["Description"].ToString();
                hdfOUCalendarStartingDate.Value = My_DataRow["OUCalendarStartingDate"].ToString();

                ViewState["OrganizationUnitCode"] = txtOrganizationUnitCode.Text;

                if (hdfOrganizationUnitID.Value != "")
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);

                    ViewState["NumberingSyatem_DefaultValue"] = cmbNumberingSystem.SelectedValue;
                    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                        Set_Numbering_System_ViewState();
                    }
                }
                else
                {
                    cmbNumberingSystem.Items.Clear();
                    txtNumberingSystem.Text = "";
                    ViewState["AutomaticNumberingSystem"] = true;
                    lblTransactionNumber.Font.Bold = true;
                    lblTransactionNumber.Font.Italic = true;
                    rqfvTransactionnumber.Enabled = true;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
            }
            ViewState["ImageButtonClicked"] = false;
            Set_Focus_To_Next_Control(txtOrganizationUnitCode);
        }



        protected void txtRequisitionerEmployeeCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

            DataRow My_DataRow;
            // Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_EmployeeCode.ToString()), out My_DataRow);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, (sender as TextBox).Text.Trim(), true, false, HttpUtility.UrlEncode(pconst_grdItemInformation_EmployeeCode.ToString()), out My_DataRow);

            (varGridEditableItem[pconst_grdItemInformation_EmployeeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_EmployeeCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_Employee].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            if ((varGridEditableItem[pconst_grdItemInformation_EmployeeID].Controls[0] as RadNumericTextBox).Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Employee].Controls[0] as TextBox));

            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
            }
            hdfSearchComponent.Value = "";
            ViewState["SearchComponentButtonClicked"] = false;
        }


        protected void txtTransactionnumber_TextChange(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToBoolean(ViewState["ImageButtonClicked"]) == true)
            {
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale, txtTransactionnumber.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtTransactionnumber.ID, out My_DataRow,
                    objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginWarehouseID, 0, objLogin_Information.LoginReferenceID, 0, txtTransactionnumber.Text.Trim(), 0, BL_Common.Common.Enum_SituationID.One, 0);

                ViewState["ImageButtonClicked"] = false;
                if (My_DataRow["TransactionNumber"].ToString() != "")
                {
                    txtTransactionnumber.Text = My_DataRow["TransactionNumber"].ToString();
                    ViewState["Search_From_TextChange"] = true;
                    btnSearch_Click(sender, e);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionnumber);
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionnumber);
            }
        }



        #endregion

        protected void cmbNumberingSystem_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbNumberingSystem.Items.Count > 0)
            {
                if (cmbNumberingSystem.SelectedValue == Convert.ToString((int)BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionnumber);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpTransactionDate);
                }
                Set_Numbering_System_ViewState();
            }
        }

        protected void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            //Set_Focus_To_Next_Control(cmbStatus);
            //Set_Reversal_Information(true);
        }


        #region Set_Value_To_DateTime_Controls

        public void Set_Value_To_DateTime_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            dtpTransactionDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            dtpEntryDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            //cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
            cmbCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
            txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, BL_Common.Common.Const_Local_Exchange_Rate.ToString());
            txtExchangeRate.ReadOnly = true;
            cmbTransactionType.SelectedValue = "1";

            ViewState["OldDate"] = dtpTransactionDate.SelectedDate;
        }

        #endregion

        #region Set_Default_Value_In_Controls
        protected void Set_Default_Value_In_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            cmbCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
            txtExchangeRate.Text = Convert.ToString(1);
            txtExchangeRate.ReadOnly = true;


            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                txtOrganizationUnitDescription.Text = objLogin_Information.LoginOrganizationUnit;
                hdfOrganizationUnitID.Value = objLogin_Information.LoginOrganizationUnitID.ToString();
                hdfOUCalendarStartingDate.Value = objLogin_Information.LoginOUCalenderStartingDate.ToString();

                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnitCode.Enabled = false;

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);

                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Set_Numbering_System_ViewState();
                    txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                }
                else
                {
                    txtNumberingSystem.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }

            }
            else
            {
                txtOrganizationUnitCode.Text = "";
                txtOrganizationUnitDescription.Text = "";
                hdfOrganizationUnitID.Value = "";
                hdfOUCalendarStartingDate.Value = "";
                txtOrganizationUnitCode.ReadOnly = false;
                imgbtnOrganizationUnitCode.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }
        #endregion

        #region SetDateCulture
        private void SetDateCulture()
        {
            //if (objLogin_Information.LoginLanguageID == objLogin_Information.OrganizationLanguageID)
            //{
            //    dtpTransactionDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            //    dtpEntryDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            //    CultureInfo cInfo = new CultureInfo("en-US");
            //    cInfo.DateTimeFormat.Calendar = new HijriCalendar();
            //    Thread.CurrentThread.CurrentCulture = cInfo;
            //    Thread.CurrentThread.CurrentUICulture = cInfo;
            //    dtpTransactionDate.Calendar.CultureInfo = cInfo;// new System.Globalization.CultureInfo("en-US");
            //    dtpEntryDate.Calendar.CultureInfo = cInfo;// new System.Globalization.CultureInfo("en-US");

            //}
            //else
            //{
            //    dtpTransactionDate.MinDate = Convert.ToDateTime("01/01/1000");
            //    dtpTransactionDate.MaxDate = Convert.ToDateTime("01/01/3000");
            //    dtpEntryDate.MinDate = Convert.ToDateTime("01/01/1000");
            //    dtpEntryDate.MaxDate = Convert.ToDateTime("01/01/3000");
            //    dtpTransactionDate.SelectedDate = Convert.ToDateTime(BL_Common.Form_Common_Method.ToCultureDate(BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate)));
            //    dtpEntryDate.SelectedDate = Convert.ToDateTime(BL_Common.Form_Common_Method.ToCultureDate(BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate)));
            //    // dtpTransactionDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            //    // dtpEntryDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            //    dtpTransactionDate.Calendar.CultureInfo = new System.Globalization.CultureInfo("ar-SA", true);
            //    dtpEntryDate.Calendar.CultureInfo = new System.Globalization.CultureInfo("ar-SA", true);
            //    //   txtNumeric.Text = BL_Common.Form_Common_Method.ToCultureNumber(123);

            //}

        }

        protected void Click(object sender, EventArgs e)
        {
            //CultureInfo cih=new CultureInfo("ar-SA");
            //CultureInfo cig=new CultureInfo("en-US");
            //HijriCalendar h=new HijriCalendar();
            //GregorianCalendar g=new GregorianCalendar();
            //cih.DateTimeFormat.Calendar=h;

            //DateTime dt_gr=DateTime.ParseExact("1431/1/1", "dd/MM/yyyy", cih.DateTimeFormat,DateTimeStyles.AllowWhiteSpaces);
            // txtDateValue.Text = ConvertToCultureToEnglish((DateTime)dtpCalendar.SelectedDate);
            //txtDateValue.Text =ConvertToCulture((DateTime)dtpCalendar.SelectedDate);
            //dtpCalendar.SelectedDate =Convert.ToDateTime(ConvertToCulture((DateTime)dtpCalendar.SelectedDate));
        }



        protected void onDateChange(object sender, EventArgs e)
        {
            //txtDateValue.Text = ConvertToCulture((DateTime)dtpCalendar.SelectedDate);
            //dtpCalendar.SelectedDate = Convert.ToDateTime(ConvertToCulture((DateTime)dtpCalendar.SelectedDate));
        }
        #endregion



        private void Set_Numbering_System_ViewState()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
            if (cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ViewState["AutomaticNumberingSystem"] = false;
                lblTransactionNumber.Font.Bold = true;
                lblTransactionNumber.Font.Italic = true;
                rqfvTransactionnumber.Enabled = true;
            }
            else if (Convert.ToInt32(cmbNumberingSystem.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))
            {
                ViewState["AutomaticNumberingSystem"] = false;
                lblTransactionNumber.Font.Bold = true;
                lblTransactionNumber.Font.Italic = true;
                rqfvTransactionnumber.Enabled = true;
            }
            else
            {
                hdfEffectiveFrom.Value = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text;
                hdfEffectiveTo.Value = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text;
                ViewState["AutomaticNumberingSystem"] = true;
                lblTransactionNumber.Font.Bold = false;
                lblTransactionNumber.Font.Italic = false;
                rqfvTransactionnumber.Enabled = false;
            }
            Set_Focus_To_Next_Control(cmbNumberingSystem);
        }

        protected void Set_Focus_To_Next_Control(Control ctrl)
        {
            if (ctrl == txtOrganizationUnitCode)
            {
                if (txtOrganizationUnitCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                else if (cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingSystem.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }
                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtTransactionnumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionnumber);
                }
                else if (dtpTransactionDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpTransactionDate);
                }
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (txtCustomerCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                else if (txtEmployeeCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                }
                else if (txtRemark.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }
            }
            else if (ctrl == cmbNumberingSystem)
            {
                if (cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingSystem.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }
                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtTransactionnumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionnumber);
                }
                else if (dtpTransactionDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpTransactionDate);
                }
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (txtCustomerCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                else if (txtEmployeeCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                }
                else if (txtRemark.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }
            }
            else if (ctrl == txtTransactionnumber)
            {
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtTransactionnumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionnumber);
                }
                else if (dtpTransactionDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpTransactionDate);
                }
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (txtCustomerCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                else if (txtEmployeeCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                }
                else if (txtRemark.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }
            }
            else if (ctrl == dtpTransactionDate)
            {
                if (dtpTransactionDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpTransactionDate);
                }
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (txtCustomerCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                else if (txtEmployeeCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                }
                else if (txtRemark.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }
            }
            else if (ctrl == dtpEntryDate)
            {
                if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (txtCustomerCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                else if (txtEmployeeCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                }
                else if (txtRemark.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
        }

        #region Image Button // Component Search

        protected void imgbtnTransactionnumber_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtTransactionnumber_TextChange(sender, e);
        }


        protected void imgbtnOrganizationUnitCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
        }

        protected void imgbtnBillingBranchCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtBillingBranchCode_TextChanged(sender, e);
        }

        protected void imgbtnCustomer_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerCode_TextChanged(sender, e);
        }
        protected void imgbtnPayTerm_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPayTermCode_TextChanged(sender, e);
        }

        protected void imgbtnGroupTCD_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtGroupTCDCode_TextChanged(sender, e);
        }


        #endregion

        #region btnrdwinclose & btnSearch Component
        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];

                    txtItem_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_Item].Controls[0] as TextBox), e);
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, (e1.Item as GridEditableItem).ItemIndex, pconst_grdItemInformation_Units, false);
                }

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];

                    txtRequisitionerEmployeeCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_Employee].Controls[0] as TextBox), e);

                }
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtSaleUOMCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_SaleUOMCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtSaleUOMCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_SaleUOM].Controls[0] as TextBox), e);
                    }
                }

                if (varGridSearchComponent[2] == grdInvoiceTCD.ID)
                {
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

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        #region Search_For_NumberingSystem
        protected void Search_For_NumberingSystem()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);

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
                // By Vikram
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
                        if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale), (ViewState["MM_TDirectSale_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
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
                                ViewState["dtItemPackingSize"] = null;
                                ViewState["dtItemPackingSizeList"] = null;
                                ViewState["dtItemPackingSizeListAll"] = null;
                                ViewState["dsSaleOrderBalanceUnits"] = null;

                                ViewState["IsImportFromFile"] = false;
                                ViewState["strFileType"] = "";
                                ViewState["strNewPath"] = "";


                                (ViewState["MM_TDirectSale_Detail"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectSaleDetail].Rows.Clear();
                                grdItemInformation.Rebind();

                                (ViewState["Common_Invoice_TCD_DataSet_DirectSale"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Clear();
                                grdInvoiceTCD.Rebind();


                                txtTCDAmount.Text = "0.00";
                                txtDiscount.Text = "0.00";
                                txtNetAmount.Text = "0.00";
                                txtAdjustmentAmount.Text = "0.00";
                                ViewState["OldDate"] = dtpTransactionDate.SelectedDate;
                            }
                            else
                            {
                                if (ViewState["OldDate"] == null)
                                    dtpTransactionDate.SelectedDate = null;
                                else
                                    dtpTransactionDate.SelectedDate = Convert.ToDateTime(ViewState["OldDate"]);
                            }
                            ViewState["ConfirmationPostBack_dtpTransactionDate"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_OU"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtOrganizationUnitCode.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                Set_Grid_Value_From_DataSet(0, 0, 0, false);
                                txtOrganizationUnitCode_TextChanged(sender, e);
                            }
                            else
                            {
                                txtOrganizationUnitCode.Text = ViewState["OrganizationUnitCode"].ToString();
                            }
                            Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                            ViewState["ConfirmationPostBack_OU"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Save"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnSave.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                txtTransactionnumber.Text = ViewState["ItemRequestTransactionNumber"].ToString();
                                ViewState["Search_From_TextChange"] = true;
                                btnSearch_Click(sender, e);
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["ItemRequestTransactionNumber"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["ItemRequestTransactionNumber"];
                                }
                            }
                            else
                            {
                                Clear_Page_Control(true);
                                Set_Operation_Button();
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["ItemRequestTransactionNumber"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["ItemRequestTransactionNumber"];
                                }
                            }
                            ViewState["ItemRequestTransactionNumber"] = "";
                            ViewState["ConfirmationPostBack_Save"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Customer"]) == true)
                        {
                            int varError_Number = 0;
                            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtCustomerCode.ID, false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdItemInformation.ID, false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnCalculate.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                ViewState["UpdateReferenceData"] = true;
                                //if (cmbStatus.SelectedValue == "1")
                                //{
                                //    for (int i = 0; i < (ViewState["MM_TDirectSale_Detail"] as DataSet).Tables[0].Rows.Count; i++)
                                //    {
                                //        if ((ViewState["MM_TDirectSale_Detail"] as DataSet).Tables[0].Rows.Count != 0 && Convert.ToInt32((ViewState["MM_TDirectSale_Detail"] as DataSet).Tables[0].Rows[i]["DirectSaleID"]) != 0)
                                //        {
                                //            varError_Number = objWS_MaterialManagement.Delete_Detail_Information_ON_Customer_Chenge(Convert.ToInt32(ViewState["ModuleReferenceID"]), Convert.ToInt32(ViewState["DirectSaleID"]), Convert.ToInt32((ViewState["MM_TDirectSale_Detail"] as DataSet).Tables[0].Rows[i]["DirectSaleDetailID"]));
                                //        }
                                //    }
                                //}
                                (ViewState["MM_TDirectSale_Detail"] as DataSet).Tables[0].Rows.Clear();
                                grdItemInformation.Rebind();
                                txtGrossAmount.Text = "0";
                                txtGSTAmount.Text = "0";
                                txtNetAmount.Text = "0";
                                ViewState["dtItemPackingSize"] = null;
                                ViewState["dtItemPackingSizeList"] = null;
                                ViewState["dtItemPackingSizeListAll"] = null;
                                ViewState["dsSaleOrderBalanceUnits"] = null;

                                ViewState["IsImportFromFile"] = false;
                                ViewState["strFileType"] = "";
                                ViewState["strNewPath"] = "";


                                BL_Common.Grid_Common_Function.Clear_Grid(grdItemInformation);
                                txtCustomerCode_TextChanged(sender, e);
                            }
                            else
                            {
                                txtCustomerCode.Text = ViewState["Customer"].ToString();
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                            }

                            ViewState["ConfirmationPostBack_Customer"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }


                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_SaleOrder"]) == true)
                        {
                            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                            //BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtCustomerCode.ID, false);
                            //BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdItemInformation.ID, false);
                            //BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnCalculate.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                ViewState["UpdateReferenceData"] = true;
                                (ViewState["MM_TDirectSale_Detail"] as DataSet).Tables[0].Rows.Clear();
                                grdItemInformation.Rebind();
                                txtRefDocNo.Text = "";
                                hdfRefDocID.Value = "0";
                                hdfRefDocReferenceID.Value = "0";
                                hdfRefDocDate.Value = "";
                                hdfOldTCDAmount.Value = "0";
                                dtpRefDocDate.SelectedDate = null;

                                ViewState["dtItemPackingSize"] = null;
                                ViewState["dtItemPackingSizeList"] = null;
                                ViewState["dtItemPackingSizeListAll"] = null;
                                ViewState["dsSaleOrderBalanceUnits"] = null;

                                ViewState["IsImportFromFile"] = false;
                                ViewState["strFileType"] = "";
                                ViewState["strNewPath"] = "";


                                BL_Common.Grid_Common_Function.Clear_Grid(grdItemInformation);
                                //  cmbSaleOrderSource_SelectedIndexChanged(null,null);
                                ChangeSaleOrderSource(false, null);
                            }
                            else
                            {
                                cmbSaleOrderSource.SelectedValue = ViewState["SaleOrderSource"].ToString();
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                            }

                            ViewState["ConfirmationPostBack_SaleOrder"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_RefDocNo"]) == true)
                        {
                            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                            //BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtCustomerCode.ID, false);
                            //BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdItemInformation.ID, false);
                            //BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnCalculate.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                ViewState["UpdateReferenceData"] = true;
                                (ViewState["MM_TDirectSale_Detail"] as DataSet).Tables[0].Rows.Clear();
                                grdItemInformation.Rebind();

                                ViewState["dtItemPackingSize"] = null;
                                ViewState["dtItemPackingSizeList"] = null;
                                ViewState["dtItemPackingSizeListAll"] = null;
                                ViewState["dsSaleOrderBalanceUnits"] = null;

                                ViewState["IsImportFromFile"] = false;
                                ViewState["strFileType"] = "";
                                ViewState["strNewPath"] = "";
                                //txtRefDocNo.Text = "";
                                //hdfRefDocID.Value = "0";
                                //hdfRefDocReferenceID.Value = "0";
                                //hdfRefDocDate.Value = "";
                                dtpRefDocDate.SelectedDate = null;

                                BL_Common.Grid_Common_Function.Clear_Grid(grdItemInformation);

                                (ViewState["Common_Invoice_TCD_DataSet_DirectSale"] as DataSet).Tables[0].Rows.Clear();
                                grdInvoiceTCD.Rebind();
                                BL_Common.Grid_Common_Function.Clear_Grid(grdInvoiceTCD);

                                txtTCDAmount.Text = "0.00";
                                txtDiscount.Text = "0.00";
                                txtNetAmount.Text = "0.00";
                                txtAdjustmentAmount.Text = "0.00";

                            }
                            else
                            {
                                txtRefDocNo.Text = ViewState["RefDocNo"].ToString();
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                            }

                            ViewState["ConfirmationPostBack_RefDocNo"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }


                    }
                    break;


                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale);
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
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_CalculateGST].Controls[0] as CheckBox);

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
                                        if (hdfSearchComponent.Value != "")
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
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_BarcodeID].Controls[0] as RadNumericTextBox);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);


                                                    if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text == "")
                                                    {
                                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, e1.Item.ItemIndex, pconst_grdItemInformation_ItemCode, false);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, e1.Item.ItemIndex, pconst_grdItemInformation_Units, false);
                                                        BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session, grdItemInformation, ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemCode].UniqueName].Controls[0] as TextBox).Text, ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).Text);

                                                    }
                                                    hdfSearchComponent.Value = "";
                                                }
                                                Session["grdItemInformation_Row"] = null;
                                            }
                                        }


                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem_Barcode:
                                    {
                                        if (varSearchComponent_Grid[2] == grdItemInformation.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdItemInformation_ItemCode)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_BarcodeshelvesID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_BarcodeDetailID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_Item].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_BarcodeID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_BarcodeNo].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ConsumedUnits].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_Rate].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_Units].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ConsumableUnits].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_TransactionDate1].Controls[0] as TextBox);
                                                //New Changes As per Shelves Inventory on 17.10.2018 By Vivek
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ShelvesID].Controls[0] as RadNumericTextBox); //New Changes As per Shelves Inventory on 17.10.2018 By Vivek
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ShelvesCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_Shelves].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_Weight].Controls[0] as RadNumericTextBox);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[0]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_8, varSearchComponent.Length);
                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);
                                                DataSet Pricelist_Alldata = new DataSet();
                                                DataSet Ds = new DataSet();
                                                if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text == "")
                                                {
                                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, e1.Item.ItemIndex, pconst_grdItemInformation_ItemCode, false);
                                                }
                                                else
                                                {
                                                    //validate FIFO SYSTEM on 4-6-2018 by sanjay
                                                    string msg2 = BL_Common.Form_Common_Method.MM_ValidateBarcode_forFIFOApplicable(Session, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? "0" : hdfOrganizationUnitID.Value),
                                                    Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text == "" ? "0" : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text),
                                                    Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_BarcodeID].Controls[0] as RadNumericTextBox).Text == "" ? "0" : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_BarcodeID].Controls[0] as RadNumericTextBox).Text),
                                                    Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_BarcodeDetailID].Controls[0] as RadNumericTextBox).Text == "" ? "0" : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_BarcodeDetailID].Controls[0] as RadNumericTextBox).Text),
                                                    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_BarcodeNo].Controls[0] as TextBox).Text.Trim(), 1);
                                                    if (msg2 != "")
                                                    {
                                                        ajxmngr.Alert(msg2);
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_BarcodeNo].Controls[0] as TextBox).Text = "";
                                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, (e1.Item as GridEditableItem).ItemIndex, pconst_grdItemInformation_BarcodeNo, false);
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text = "";
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_BarcodeID].Controls[0] as RadNumericTextBox).Text = "";
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_BarcodeDetailID].Controls[0] as RadNumericTextBox).Text = "";
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = "";
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_BarcodeNo].Controls[0] as TextBox).Text = "";
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Item].Controls[0] as TextBox).Text = "";
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ConsumedUnits].Controls[0] as RadNumericTextBox).Text = "";
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ConsumableUnits].Controls[0] as RadNumericTextBox).Text = "";
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text = "";
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).Text = "";
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox).Text = "";
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked = false;
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text = "";
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Units].Controls[0] as TextBox).Text = "";
                                                        //New Changes As per Shelves Inventory on 17.10.2018 By Vivek
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ShelvesID].Controls[0] as RadNumericTextBox).Text = "";
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ShelvesCode].Controls[0] as TextBox).Text = "";
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Shelves].Controls[0] as TextBox).Text = "";
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Weight].Controls[0] as RadNumericTextBox).Text = "";

                                                        return;
                                                    }

                                                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

                                                    if ((Convert.ToInt32(cmbSaleOrderSource.SelectedValue == "" ? "0" : cmbSaleOrderSource.SelectedValue) == Convert.ToInt32(BL_Common.Common.Const_Common_SaleOrderSource_Online))
                                                        || (Convert.ToInt32(cmbSaleOrderSource.SelectedValue == "" ? "0" : cmbSaleOrderSource.SelectedValue) == Convert.ToInt32(BL_Common.Common.Const_Common_SaleOrderSource_Export)))
                                                    {
                                                        if (txtRefDocNo.Text == "")
                                                        {
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_BarcodeNo].Controls[0] as TextBox).Text = "";
                                                            ajxmngr.Alert("Please Provide Sale Order No.");
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                                                            return;
                                                        }

                                                        Ds = objWS_MaterialManagement.Fn_Check_Item_ExistsORNot(Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_BarcodeID].Controls[0] as RadNumericTextBox).Text == "" ? "0" : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_BarcodeID].Controls[0] as RadNumericTextBox).Text),
                                                            Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_BarcodeDetailID].Controls[0] as RadNumericTextBox).Text == "" ? "0" : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_BarcodeDetailID].Controls[0] as RadNumericTextBox).Text),
                                                            Convert.ToString(((e1.Item as GridEditableItem)[pconst_grdItemInformation_BarcodeNo].Controls[0] as TextBox).Text == "" ? "0" : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_BarcodeNo].Controls[0] as TextBox).Text),
                                                            Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text == "" ? "0" : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text),
                                                            txtRefDocNo.Text);

                                                        if (Ds != null && Ds.Tables[0].Rows.Count == 0)
                                                        {
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_BarcodeNo].Controls[0] as TextBox).Text = "";
                                                            ajxmngr.Alert("Given Item's Barcode not available in Sale order.");
                                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, (e1.Item as GridEditableItem).ItemIndex, pconst_grdItemInformation_BarcodeNo, false);
                                                            return;
                                                        }
                                                        else
                                                        {
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text = Ds.Tables[0].Rows[0]["Rate"].ToString();
                                                        }
                                                    }

                                                    string[] varGSTEffectiveDate = Convert.ToString(BL_Common.Common.Const_GSTEffectiveDate_DirectSale).Split('-').ToArray();
                                                    DateTime newGSTEffectDate = new DateTime(Convert.ToInt32(varGSTEffectiveDate[0]), Convert.ToInt32(varGSTEffectiveDate[1]), Convert.ToInt32(varGSTEffectiveDate[2]));

                                                    if (dtpTransactionDate.SelectedDate != null && Convert.ToDateTime(dtpTransactionDate.SelectedDate).Date > newGSTEffectDate.Date)
                                                    {

                                                        DataSet dsMM_TDirectSale_GetItemGSTRate = new BL_Common.Form_Common_Method().Get_PurchaseOrSaleTypeGSTRate(Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale), Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text),
                                                            Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(cmbCurrency.SelectedValue), 0
                                                            , Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value));

                                                        if (dsMM_TDirectSale_GetItemGSTRate != null)
                                                        {

                                                            if (dsMM_TDirectSale_GetItemGSTRate != null && dsMM_TDirectSale_GetItemGSTRate.Tables[1].Rows.Count > 0)
                                                            {
                                                                for (int i = 0; i < dsMM_TDirectSale_GetItemGSTRate.Tables[1].Rows.Count; i++)
                                                                {
                                                                    if (BL_Common.Form_Common_Method.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCDAccountDefination), Convert.ToInt32(dsMM_TDirectSale_GetItemGSTRate.Tables[1].Rows[i]["TCDID"]),
                                                                        Convert.ToInt32(ViewState["ModuleReferenceID"]), 0, 0, 0, 0, Convert.ToInt32(cmbCurrency.SelectedValue), 0,
                                                                        Convert.ToDateTime(dtpTransactionDate.SelectedDate), (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales,
                                                                        (byte)BL_Common.Common.Enum_DebitCredit.Credit, Convert.ToByte(BL_Common.Common.Enum_SituationID.None),
                                                                        Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                                                                    {
                                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text = "";
                                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = "";
                                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Item].Controls[0] as TextBox).Text = "";
                                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_BarcodeNo].Controls[0] as TextBox).Text = "";
                                                                        ajxmngr.Alert("Applied TCD Account is not available for : " + dsMM_TDirectSale_GetItemGSTRate.Tables[1].Rows[i]["TypeCode"]);

                                                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, e1.Item.ItemIndex, pconst_grdItemInformation_BarcodeNo, false);

                                                                        return;
                                                                    }

                                                                    if (BL_Common.Form_Common_Method.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MSaleType),
                                                                        Convert.ToInt32(dsMM_TDirectSale_GetItemGSTRate.Tables[1].Rows[i]["TypeID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : dsMM_TDirectSale_GetItemGSTRate.Tables[1].Rows[i]["TypeID"].ToString()),
                                                                         Convert.ToInt32(ViewState["ModuleReferenceID"]), 0, 0, 0, 0, Convert.ToInt32(cmbCurrency.SelectedValue), 0,
                                                                        Convert.ToDateTime(dtpTransactionDate.SelectedDate), (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales, (byte)BL_Common.Common.Enum_DebitCredit.Credit, Convert.ToByte(BL_Common.Common.Enum_SituationID.None),
                                                                         Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                                                                    {
                                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text = "";
                                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = "";
                                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Item].Controls[0] as TextBox).Text = "";
                                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_BarcodeNo].Controls[0] as TextBox).Text = "";
                                                                        ajxmngr.Alert("Applied General Ledger Account is not proper for : " + dsMM_TDirectSale_GetItemGSTRate.Tables[1].Rows[i]["TypeCode"].ToString());
                                                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, e1.Item.ItemIndex, pconst_grdItemInformation_BarcodeNo, false);
                                                                        return;
                                                                    }

                                                                }
                                                            }

                                                            ViewState["StateID"] = dsMM_TDirectSale_GetItemGSTRate.Tables[0].Rows[0]["StateID"];

                                                            if (Convert.ToInt32(ViewState["StateID"]) == 3)//OU State Not Found
                                                            {
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text = "";
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = "";
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Item].Controls[0] as TextBox).Text = "";
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_BarcodeNo].Controls[0] as TextBox).Text = "";
                                                                ajxmngr.Alert("Organization Unit State not found. Kindly Contact to Administrator.");
                                                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, e1.Item.ItemIndex, pconst_grdItemInformation_BarcodeNo, false);

                                                                return;
                                                            }

                                                            if (Convert.ToInt32(ViewState["StateID"]) == 2)//State Not Found for customer or supplier
                                                            {
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text = "";
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = "";
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Item].Controls[0] as TextBox).Text = "";
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_BarcodeNo].Controls[0] as TextBox).Text = "";
                                                                ajxmngr.Alert("Provided Customer State not found");
                                                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, e1.Item.ItemIndex, pconst_grdItemInformation_BarcodeNo, false);

                                                                return;
                                                            }

                                                            //if (Convert.ToDecimal(dsMM_TDirectSale_GetItemGSTRate.Tables[0].Rows[0][pconst_grdItemInformation_IGSTRate]) == 0 ||
                                                            //    Convert.ToDecimal(dsMM_TDirectSale_GetItemGSTRate.Tables[0].Rows[0][pconst_grdItemInformation_CGSTRate]) == 0 ||
                                                            //    Convert.ToDecimal(dsMM_TDirectSale_GetItemGSTRate.Tables[0].Rows[0][pconst_grdItemInformation_SGSTRate]) == 0)
                                                            if (dsMM_TDirectSale_GetItemGSTRate.Tables[1].Rows.Count == 0)
                                                            {

                                                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, e1.Item.ItemIndex, pconst_grdItemInformation_BarcodeNo, false);
                                                                ajxmngr.Alert("Item Tax not mapped for Code : " + ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text);

                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text = "";
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = "";
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Item].Controls[0] as TextBox).Text = "";
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_BarcodeNo].Controls[0] as TextBox).Text = "";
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
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Item].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_BarcodeNo].Controls[0] as TextBox).Text = "";
                                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, e1.Item.ItemIndex, pconst_grdItemInformation_BarcodeNo, false);
                                                            ajxmngr.Alert("GST Not Found");
                                                            return;
                                                        }
                                                    }
                                                    else
                                                    {
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_IGSTRate].Controls[0] as TextBox).Text = "0";
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_CGSTRate].Controls[0] as TextBox).Text = "0";
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_SGSTRate].Controls[0] as TextBox).Text = "0";

                                                    }

                                                    if ((Convert.ToInt32(cmbSaleOrderSource.SelectedValue == "" ? "0" : cmbSaleOrderSource.SelectedValue) == Convert.ToInt32(BL_Common.Common.Const_Common_SaleOrderSource_Offline))
                                                    || (Convert.ToInt32(cmbSaleOrderSource.SelectedValue == "" ? "0" : cmbSaleOrderSource.SelectedValue) == Convert.ToInt32(BL_Common.Common.Const_Common_SaleOrderSource_Export)))
                                                    {
                                                        Pricelist_Alldata = objWS_MaterialManagement.Get_PP_MPricelist_Rate(Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(BL_Common.Common.Enum_Auto_PP_PriceListType.Sales), 0, Convert.ToDateTime(dtpTransactionDate.SelectedDate));
                                                        if (Pricelist_Alldata.Tables[0].Rows.Count != 0)
                                                        {
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text = Pricelist_Alldata.Tables[0].Rows[0]["ActualRate"].ToString();
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Amount].Controls[0] as TextBox).Text =
                                                              (

                                                              Math.Round((Convert.ToDecimal(((e1.Item as GridEditableItem)[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text == "" ? "0" :
                                                          ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text) *
                                                          Convert.ToDecimal(((e1.Item as GridEditableItem)[pconst_grdItemInformation_Units].Controls[0] as TextBox).Text == "" ? "0" :
                                                          ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Units].Controls[0] as TextBox).Text)) -
                                                          Convert.ToDecimal(((e1.Item as GridEditableItem)[pconst_grdItemInformation_Discount1].Controls[0] as TextBox).Text == "" ? "0" :
                                                          ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Discount1].Controls[0] as TextBox).Text))).ToString();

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
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_BarcodeID].Controls[0] as RadNumericTextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_BarcodeDetailID].Controls[0] as RadNumericTextBox).Text = "0";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_BarcodeNo].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Item].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ConsumedUnits].Controls[0] as RadNumericTextBox).Text = "0";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ConsumableUnits].Controls[0] as RadNumericTextBox).Text = "0";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text = "0";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked = false;
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Units].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Discount1].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Amount].Controls[0] as TextBox).Text = "";

                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_IGSTRate].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_IGSTAmount].Controls[0] as TextBox).Text = "";

                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_CGSTRate].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_CGSTAmount].Controls[0] as TextBox).Text = "";

                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_SGSTRate].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_SGSTAmount].Controls[0] as TextBox).Text = "";
                                                            //New Changes As per Shelves Inventory on 17.10.2018 By Vivek
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ShelvesID].Controls[0] as RadNumericTextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ShelvesCode].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Shelves].Controls[0] as TextBox).Text = "";

                                                            ajxmngr.Alert("Provided Item not belongs to selected Customer pricelist.");
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_BarcodeNo].Controls[0] as TextBox));
                                                        }
                                                    }
                                                    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Discount1].Controls[0] as TextBox).Text = "0";
                                                    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Amount].Controls[0] as TextBox).Text = "0";
                                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, e1.Item.ItemIndex, pconst_grdItemInformation_SaleUOMCode, false);
                                                    BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session, grdItemInformation, ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemCode].UniqueName].Controls[0] as TextBox).Text, ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).Text);

                                                }
                                                hdfSearchComponent.Value = "";
                                            }
                                            Session["grdItemInformation_Row"] = null;
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom:
                                    {
                                        GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                                        if (varSearchComponent[2].ToString() == pconst_grdItemInformation_SaleUOMCode)
                                        {
                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_SaleUOMID].Controls[0] as RadNumericTextBox);
                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_SaleUOMCode].Controls[0] as TextBox);
                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_SaleUOM].Controls[0] as TextBox);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);

                                            if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_SaleUOMID].Controls[0] as RadNumericTextBox).Text != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdItemInformation_Units].Controls[0] as TextBox);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_SaleUOMCode].Controls[0] as TextBox));
                                            }
                                            hdfSearchComponent.Value = "";
                                        }
                                        Session["grdItemInformation_Row"] = null;
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale:
                                    {
                                        if (varSearchComponent[2].ToString() == txtTransactionnumber.ID.ToString())
                                        {

                                            varControlArrayList.Add(txtTransactionnumber);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (txtTransactionnumber.Text != "")
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                btnSearch_Click(sender, e);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionnumber);
                                            }
                                        }
                                        if (varSearchComponent[2].ToString() == txtReversalNumber.ID.ToString())
                                        {
                                            varControlArrayList.Add(txtReversalNumber);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (txtReversalNumber.Text != "")
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                btnSearch_Click(sender, e);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReversalNumber);
                                            }
                                        }
                                    }
                                    break;


                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit:
                                    {
                                        if (varSearchComponent[2].ToString() == txtOrganizationUnitCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfOrganizationUnitID);
                                            varControlArrayList.Add(txtOrganizationUnitCode);
                                            varControlArrayList.Add(txtOrganizationUnitDescription);
                                            varControlArrayList.Add(hdfOUCalendarStartingDate);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            ViewState["OrganizationUnitCode"] = txtOrganizationUnitCode.Text;

                                            if (hdfOrganizationUnitID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);
                                                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                {
                                                    txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                                                    Set_Numbering_System_ViewState();
                                                }
                                            }
                                            else
                                            {
                                                cmbNumberingSystem.Items.Clear();
                                                txtNumberingSystem.Text = "";
                                                ViewState["AutomaticNumberingSystem"] = true;
                                                lblTransactionNumber.Font.Bold = true;
                                                lblTransactionNumber.Font.Italic = true;
                                                rqfvTransactionnumber.Enabled = true;
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                            }

                                            Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                                        }
                                    }
                                    break;


                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder:
                                    {
                                        if (varSearchComponent[2].ToString() == txtRefDocNo.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfRefDocID);
                                            varControlArrayList.Add(hdfRefDocReferenceID);
                                            varControlArrayList.Add(txtRefDocNo);
                                            varControlArrayList.Add(hdfRefDocDate);
                                            varControlArrayList.Add(hdfOldTCDAmount);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);
                                            if (txtRefDocNo.Text != "")
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                ViewState["RefDocNo"] = txtRefDocNo.Text;


                                                if (hdfRefDocDate.Value != "")
                                                    dtpRefDocDate.SelectedDate = Convert.ToDateTime(hdfRefDocDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfRefDocDate.Value));

                                                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                                                DataSet dsSaleOrderBalanceUnits = objWS_MaterialManagement.Select_MM_TItemDirectSale_Saleorder_BalanceUnits(Convert.ToInt32(hdfRefDocID.Value), Convert.ToInt32(hdfRefDocReferenceID.Value));
                                                ViewState["dsSaleOrderBalanceUnits"] = dsSaleOrderBalanceUnits;

                                                Set_Grid_Value_From_DataSet_Invoice_TCD(true, false, Convert.ToInt32(ViewState["DirectSaleTCDID"]), true);
                                                grdInvoiceTCD.Rebind();
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                                            }
                                        }
                                    }
                                    break;


                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info:
                                    {

                                        if (varSearchComponent[2].ToString() == txtBillingBranchCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfBillingBranchID);
                                            varControlArrayList.Add(txtBillingBranchCode);
                                            varControlArrayList.Add(txtBillingBranch);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(hdfGroupTCDID);
                                            varControlArrayList.Add(txtGroupTCDCode);
                                            varControlArrayList.Add(txtGroupTCD);
                                            varControlArrayList.Add(hdfPayTermID);
                                            varControlArrayList.Add(txtPayTermCode);
                                            varControlArrayList.Add(txtPayTerm);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                            if (hdfBillingBranchID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayTermCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBillingBranchCode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCustomerCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCustomerID);
                                            varControlArrayList.Add(txtCustomerCode);
                                            varControlArrayList.Add(txtCustomer);
                                            varControlArrayList.Add(hdfBillingBranchID);
                                            varControlArrayList.Add(txtBillingBranchCode);
                                            varControlArrayList.Add(txtBillingBranch);
                                            varControlArrayList.Add(hdfPayTermID);
                                            varControlArrayList.Add(txtPayTermCode);
                                            varControlArrayList.Add(txtPayTerm);
                                            varControlArrayList.Add(hdfduedays);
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
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);//SaleTypeID
                                            varControlArrayList.Add(null);//SaleTypeCode
                                            varControlArrayList.Add(null);//SaleTypeDescription
                                            varControlArrayList.Add(null);//TCDID
                                            varControlArrayList.Add(hdfTCDCode);//*\\
                                            //varControlArrayList.Add(hdfSaleTypeGroupID);
                                            //varControlArrayList.Add(txtSaleTypeGroupCode);
                                            //varControlArrayList.Add(txtSaleTypeGroupDescription);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_38, varSearchComponent.Length);
                                            if (hdfCustomerID.Value == "")
                                            {

                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                            }
                                            else
                                            {
                                                ViewState["Customer"] = txtCustomerCode.Text;
                                                if (txtBillingBranchCode.Text == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBillingBranchCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                                                }

                                                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                                                if (objWS_MaterialManagement.Check_SD_MCustomer_Credit_Block(Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), objLogin_Information.LoginCompanyID) == true)
                                                {
                                                    txtBillingBranch.Text = "";
                                                    hdfBillingBranchID.Value = "";
                                                    cmbCurrency.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                                                    txtExchangeRate.Text = "";
                                                    txtSaleTypeGroupCode.Text = "";
                                                    txtSaleTypeGroupDescription.Text = "";
                                                    hdfSaleTypeID.Value = "";
                                                    hdfSaleTypeGroupID.Value = "";
                                                    hdfCustomerID.Value = "";
                                                    txtCustomerCode.Text = "";
                                                    txtCustomer.Text = "";
                                                    txtBillingBranchCode.Text = "";
                                                    ajxmngr.Alert("Customer has been Blocked and Black Listed by Admin for Non Payment !!! Please Kindly Contact Admininstrator for More Detail");
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                                    return;
                                                }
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
                                                    txtExchangeRate.Text = Convert.ToString(BL_Common.Form_Common_Method.Get_ExchangeRate(Convert.ToDateTime(dtpTransactionDate.SelectedDate == null ? objLogin_Information.NullDate : dtpTransactionDate.SelectedDate), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), Convert.ToByte(objLogin_Information.LocalCurrencyID)));
                                                    txtExchangeRate.ReadOnly = false;
                                                }
                                            }
                                            else
                                            {
                                                cmbCurrency.Enabled = true;
                                            }
                                            if (txtSaleTypeGroupCode.Text != "")
                                            {
                                                ViewState["IsCompleteSearch"] = true;
                                                txtSaleTypeGroupCode_TextChanged(null, null);
                                            }
                                            else
                                            {
                                                ViewState["IsCompleteSearch"] = false;
                                                (ViewState["Common_Invoice_TCD_DataSet_DirectSale"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Clear();
                                                grdInvoiceTCD.Rebind();
                                            }
                                            EnableDisableFileUpload();
                                        }
                                        //objWS_MaterialManagement.Dispose();
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MPayTerm:
                                    {
                                        if (varSearchComponent[2].ToString() == txtPayTermCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfPayTermID);
                                            varControlArrayList.Add(txtPayTermCode);
                                            varControlArrayList.Add(txtPayTerm);
                                            varControlArrayList.Add(hdfduedays);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_6, varSearchComponent.Length);
                                            if (hdfPayTermID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayTermCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCDCode);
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
                                                Set_Grid_Value_From_DataSet_Invoice_TCD(true, false, Convert.ToInt32(ViewState["DirectSaleTCDID"]), false);
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                                            }
                                            else
                                            {
                                                Set_Grid_Value_From_DataSet_Invoice_TCD(true, true, Convert.ToInt32(ViewState["DirectSaleTCDID"]), false);
                                                ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                                                txtTCDAmount.Text = "";
                                                txtDiscount.Text = "";
                                                txtNetAmount.Text = "0";
                                                txtAdjustmentAmount.Text = "";
                                                grdInvoiceTCD.Rebind();
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCDCode);
                                            }

                                        }

                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch:
                                    {
                                        if (varSearchComponent[2].ToString() == txtEmployeeCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfEmplyeeID);
                                            varControlArrayList.Add(txtEmployeeCode);
                                            varControlArrayList.Add(txtEmployee);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length); //Result_Pattern_1
                                            if (hdfEmplyeeID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbTransactionType);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSaleTypeGroup:
                                    {
                                        if (varSearchComponent[2].ToString() == txtSaleTypeGroupCode.ID.ToString())
                                        {
                                            ViewState["PreviousTCDCode"] = hdfTCDCode.Value;
                                            varControlArrayList.Add(hdfSaleTypeGroupID);
                                            varControlArrayList.Add(txtSaleTypeGroupCode);
                                            varControlArrayList.Add(txtSaleTypeGroupDescription);
                                            //varControlArrayList.Add(hdfTCDID);
                                            //varControlArrayList.Add(hdfTCDCode);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_34, varSearchComponent.Length);
                                            if (txtSaleTypeGroupCode.Text != "")
                                            {
                                                string[] varGSTEffectiveDate = Convert.ToString(BL_Common.Common.Const_GSTEffectiveDate_DirectSale).Split('-').ToArray();
                                                DateTime newGSTEffectDate = new DateTime(Convert.ToInt32(varGSTEffectiveDate[0]), Convert.ToInt32(varGSTEffectiveDate[1]), Convert.ToInt32(varGSTEffectiveDate[2]));

                                                if (dtpTransactionDate.SelectedDate != null && Convert.ToDateTime(dtpTransactionDate.SelectedDate).Date <= newGSTEffectDate.Date)
                                                {
                                                    DataSet DataSet_Get_TCDPurchaseSale = new BL_Common.Form_Common_Method().Get_TCDPurchaseSale(Convert.ToInt32(hdfSaleTypeGroupID.Value), 1, null);
                                                    if (DataSet_Get_TCDPurchaseSale != null && DataSet_Get_TCDPurchaseSale.Tables[0].Rows.Count > 0)
                                                    {
                                                        AddOrRemoveInvoiceTCDCodeOfPurchaseCategoryCode(
                                                          Convert.ToString(ViewState["InvoiceTCDCode"]),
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
                                                        (ViewState["Common_Invoice_TCD_DataSet_DirectSale"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Clear();
                                                        txtTCDAmount.Text = "0.00";
                                                        txtDiscount.Text = "0.00";
                                                        txtNetAmount.Text = (
                                                                    (
                                                                    Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) +
                                                                    Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text) +
                                                                     Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAdjustmentAmount.Text)
                                                                    ) -
                                                                    (

                                                                     Convert.ToDecimal(txtDiscount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscount.Text))
                                                                    ).ToString();
                                                        grdInvoiceTCD.Rebind();
                                                    }

                                                    ViewState["InvoiceTCDID"] = hdfTCDID.Value;
                                                    ViewState["InvoiceTCDCode"] = hdfTCDCode.Value;
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                                                    AddOrRemoveInvoiceTCDCodeOfPurchaseCategoryCode(Convert.ToString(ViewState["InvoiceTCDCode"]),
                                                                                           Convert.ToString(ViewState["PreviousTCDCode"]), 0);
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleTypeGroupCode);
                                                    AddOrRemoveInvoiceTCDCodeOfPurchaseCategoryCode(Convert.ToString(ViewState["InvoiceTCDCode"]),
                                                                                           Convert.ToString(ViewState["PreviousTCDCode"]), 1);

                                                }
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleTypeGroupCode);
                                                AddOrRemoveInvoiceTCDCodeOfPurchaseCategoryCode(Convert.ToString(ViewState["InvoiceTCDCode"]),
                                                                                       Convert.ToString(ViewState["PreviousTCDCode"]), 1);

                                            }

                                        }
                                    }
                                    break;
                            }
                        }
                    }
                    break;
            }
            Session[BL_Common.Common.Const_Search_Component_Session] = null;
            hdfSoftwareSubComponentID.Value = "";
        }
        #endregion


        protected void cmbConsumptionType_SelectedIndexChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);

            if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                Set_Numbering_System_ViewState();
                txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
            }
            else
            {
                txtNumberingSystem.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
            }
        }

        protected void imgbtnReversalNumber_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtReversalNumber_TextChanged(sender, e);
        }




        protected void txtReversalNumber_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Ten, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale, txtReversalNumber.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtReversalNumber.ID, out My_DataRow);
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Ten, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TInvoiceReceipt, txtReversalNumber.Text.Trim(), true, true, txtReversalNumber.ID, out My_DataRow, Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse), txtReversalNumber.Text, Convert.ToByte(BL_Common.Common.Enum_SituationID.Ten));
            txtReversalNumber.Text = My_DataRow["TransactionNumber"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["TransactionNumber"].ToString() != "")
            {
                ViewState["Search_From_TextChange"] = true;
                btnSearch_Click(sender, e);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReversalNumber);
            }
        }
        //protected void calReversalDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceReversalDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, calReversalDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(txtReversalDate);
        //}

        private bool CheckforAvailable_Units(RadNumericTextBox txt, int varIndex, int varBarcodeID, int varBarcodeDetailID, string BarcodeNo, int varItemID, decimal varUnits,
            int ShelvesID, int BarcodeshelvesID)
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["MM_TDirectSale_Detail"];
                object var;
                var = SQL_MyDataSet_Detail_Information.Tables[0].Compute("sum(Units)", "Delete = false and BarcodeNo = '" + BarcodeNo + "'  and BarcodeDetailID = " + varBarcodeDetailID);
                if (var is DBNull == false)
                {
                    if (Convert.ToDecimal(var) > 0)
                    {
                        varUnits = varUnits + Convert.ToDecimal(var);
                    }
                }
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                decimal varReturnValue = 0;
                varReturnValue = (objWS_MaterialManagement.MM_TDirectSale_SavingValidations_Detail(
                   0,
                   objLogin_Information.LoginReferenceID, objLogin_Information.NullDate,
                    varBarcodeID,
                    varBarcodeDetailID,
                    BarcodeNo,
                    varItemID, 0, ShelvesID, BarcodeshelvesID));


                if (varReturnValue == 0 || (varUnits > varReturnValue && varReturnValue != 0))
                {
                    ajxmngr.Alert("Not enough units to consume");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varIndex, pconst_grdItemInformation_Units, true);
                    txt.Text = "";
                    return false;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //
                return false;
            }
            objWS_MaterialManagement.Dispose();
            return true;

        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            GridEditableItem item = (GridEditableItem)btn.NamingContainer;
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                int varIssuedUnis = Convert.ToInt32((item["Units#"].Controls[0] as TextBox).Text == "" ? "0" :
                                                    (item["Units#"].Controls[0] as TextBox).Text);
                int varReturnUnis = Convert.ToInt32((item["ConsumptionReturn"].FindControl("txtReturnUnits") as RadNumericTextBox).Text == "" ? "0" :
                                                    (item["ConsumptionReturn"].FindControl("txtReturnUnits") as RadNumericTextBox).Text);
                string varReson = (item["ConsumptionReturn"].FindControl("txtReason") as RadTextBox).Text;

                if (varReturnUnis == 0)
                {
                    ajxmngr.Alert("Please Provide Return Units");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item["ConsumptionReturn"].FindControl("txtReturnUnits") as RadNumericTextBox));

                    return;
                }
                if (varReturnUnis > varIssuedUnis)
                {
                    ajxmngr.Alert("Return Units should be less than or equal to Issued units");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item["ConsumptionReturn"].FindControl("txtReturnUnits") as RadNumericTextBox));
                    return;
                }
                if (varReson == "")
                {
                    ajxmngr.Alert("Please Provide Reason for return");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item["ConsumptionReturn"].FindControl("txtReason") as RadTextBox));
                    return;
                }
                int DirectSaleDetailID = Convert.ToInt32((item["DirectSaleDetailID"].Controls[0] as RadNumericTextBox).Text);
                int ReferenceID = Convert.ToInt32((item["ReferenceID"].Controls[0] as RadNumericTextBox).Text);
                int DirectSaleID = Convert.ToInt32((item["DirectSaleID"].Controls[0] as RadNumericTextBox).Text);
                int ItemID = Convert.ToInt32((item["ItemID#"].Controls[0] as RadNumericTextBox).Text);
                string BarcodeNo = (item["BarcodeNo"].Controls[0] as TextBox).Text;

                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

                if (objWS_MaterialManagement.MM_TDirectSale_Update_ReturnUnits(DirectSaleDetailID, ReferenceID, DirectSaleID,
                    ItemID, BarcodeNo, varReturnUnis, varReson, objLogin_Information.LoginUserID) == 0)
                {
                    ajxmngr.Alert("Updated successfully");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item["ConsumptionReturn"].FindControl("btnUpdate") as Button));
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                objWS_MaterialManagement.Dispose();
            }
        }

        protected void btnUpdateRate_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            GridEditableItem item = (GridEditableItem)btn.NamingContainer;
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                int DirectSaleDetailID = Convert.ToInt32((item["DirectSaleDetailID"].Controls[0] as RadNumericTextBox).Text);
                int ReferenceID = Convert.ToInt32((item["ReferenceID"].Controls[0] as RadNumericTextBox).Text);
                int DirectSaleID = Convert.ToInt32((item["DirectSaleID"].Controls[0] as RadNumericTextBox).Text);
                int ItemID = Convert.ToInt32((item["ItemID#"].Controls[0] as RadNumericTextBox).Text);
                decimal Rate = Convert.ToDecimal((item["Rate"].Controls[0] as TextBox).Text == "" ? "0" : (item["Rate"].Controls[0] as TextBox).Text);

                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

                //if (objWS_MaterialManagement.MM_TDirectSale_Update_Rate(5172,DirectSaleDetailID, ReferenceID, DirectSaleID,
                //    ItemID, objLogin_Information.LoginUserID, Rate) == 0)
                //{
                //    ajxmngr.Alert("Updated successfully");
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item["UpdateRate"].FindControl("btnUpdateRate") as Button));
                //}

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
            finally
            {

            }
        }

        private void EnableDisableFileUpload()
        {
            if (Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue) == Convert.ToByte(BL_Common.Common.Const_CurrencyID_INR))
            {
                //pnlUploadFile.Visible = false;
                //trUploadFile.Visible = false;
                // pnlUploadFile.Attributes.Add("style", "display:none");
            }
            else
            {
                //   pnlUploadFile.Attributes.Add("style", "display:block");
                // pnlUploadFile.Visible = true;
                //trUploadFile.Visible = true;
            }
        }

        protected void txtCustomerCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);



            if (hdfCustomerID.Value != "" && (grdItemInformation.Items.Count > 0 || (grdItemInformation.EditItems.Count != 0) || (grdItemInformation.MasterTableView.IsItemInserted == true)))
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_Customer"] = true;
                return;
            }

            if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
            {
                DataRow My_DataRow; DataSet My_DataSet = new DataSet();
                //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, txtCustomerCode.Text.Trim(), false, false, true, 0, 0);
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, txtCustomerCode.Text.Trim(), false, false, true, 0, 0, (byte)BL_Common.Common.Enum_Auto_sd_natureofbusiness.Trader_Sale);

                ViewState["ImageButtonClicked"] = false;

                hdfCustomerID.Value = My_DataRow["ID"].ToString();
                txtCustomerCode.Text = My_DataRow["Code"].ToString();
                txtCustomer.Text = My_DataRow["Description"].ToString();
                hdfBillingBranchID.Value = My_DataRow["BranchID"].ToString();
                txtBillingBranchCode.Text = My_DataRow["BranchCode"].ToString();
                txtBillingBranch.Text = My_DataRow["Branch"].ToString();
                hdfPayTermID.Value = My_DataRow["PayTermID"].ToString();
                txtPayTermCode.Text = My_DataRow["PayTermCode"].ToString();
                txtPayTerm.Text = My_DataRow["PayTerm"].ToString();
                cmbCurrency.SelectedValue = My_DataRow["CurrencyID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_DataRow["CurrencyID"].ToString();
                hdfGroupTCDID.Value = My_DataRow["GroupTCDID"].ToString();
                txtGroupTCDCode.Text = My_DataRow["GroupTCDCode"].ToString();
                txtGroupTCD.Text = My_DataRow["GroupTCD"].ToString();
                hdfduedays.Value = My_DataRow["DueDays"].ToString();

                //hdfSaleTypeGroupID.Value = My_DataRow["SaleTypeGroupID"].ToString();
                //txtSaleTypeGroupCode.Text = My_DataRow["SaleTypeGroupCode"].ToString();
                //txtSaleTypeGroupDescription.Text = My_DataRow["SaleTypeGroup"].ToString();
                hdfTCDCode.Value = My_DataRow["TCDCode"].ToString();
                if (My_DataRow["Description"].ToString() == "")
                {
                    ViewState["Customer"] = txtCustomerCode.Text;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                else
                {
                    ViewState["Customer"] = txtCustomerCode.Text;
                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                    if (objWS_MaterialManagement.Check_SD_MCustomer_Credit_Block(Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), objLogin_Information.LoginCompanyID) == true)
                    {
                        txtBillingBranch.Text = "";
                        hdfBillingBranchID.Value = "";
                        cmbCurrency.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                        txtExchangeRate.Text = "";
                        txtSaleTypeGroupCode.Text = "";
                        txtSaleTypeGroupDescription.Text = "";
                        hdfSaleTypeID.Value = "";
                        hdfSaleTypeGroupID.Value = "";
                        hdfCustomerID.Value = "";
                        txtCustomerCode.Text = "";
                        txtCustomer.Text = "";
                        txtBillingBranchCode.Text = "";
                        ajxmngr.Alert("Customer has been Blocked and Black Listed by Admin for Non Payment !!! Please Kindly Contact Admininstrator for More Detail");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);

                        if (txtSaleTypeGroupCode.Text == "")
                        {
                            (ViewState["Common_Invoice_TCD_DataSet_DirectSale"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Clear();
                            grdInvoiceTCD.Rebind();
                        }

                        return;
                    }

                    if (txtBillingBranchCode.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBillingBranchCode);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                    }
                }

                //for set exchange rate textbox...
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
                        txtExchangeRate.Text = Convert.ToString(BL_Common.Form_Common_Method.Get_ExchangeRate(Convert.ToDateTime(dtpTransactionDate.SelectedDate == null ? objLogin_Information.NullDate : dtpTransactionDate.SelectedDate), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), Convert.ToByte(objLogin_Information.LocalCurrencyID)));
                        txtExchangeRate.ReadOnly = false;
                    }

                }
                else
                {
                    cmbCurrency.Enabled = true;
                    txtExchangeRate.Text = "";
                    txtExchangeRate.ReadOnly = false;
                    txtRefDocNo.Text = "";
                    hdfRefDocID.Value = "";
                    hdfRefDocReferenceID.Value = "";
                    hdfRefDocDate.Value = "";
                    hdfOldTCDAmount.Value = "0";
                    dtpRefDocDate.SelectedDate = null;
                }

                if (txtSaleTypeGroupCode.Text != "")
                {
                    ViewState["IsCompleteSearch"] = true;
                    txtSaleTypeGroupCode_TextChanged(null, null);
                }
                else
                {
                    ViewState["IsCompleteSearch"] = false;
                    (ViewState["Common_Invoice_TCD_DataSet_DirectSale"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Clear();
                    grdInvoiceTCD.Rebind();
                }
                EnableDisableFileUpload();
            }
            else
            {
                txtCustomerCode.Text = "";
                ajxmngr.Alert("Please Provide Organization Unit");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        protected void txtPayTermCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value) != 0)
            {
                DataRow My_DataRow; DataSet My_DataSet = new DataSet();
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MPayTerm, txtPayTermCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPayTermCode.ID, out My_DataRow);
                hdfPayTermID.Value = My_DataRow["ID"].ToString();
                txtPayTermCode.Text = My_DataRow["Code"].ToString();
                txtPayTerm.Text = My_DataRow["Description"].ToString();
                hdfduedays.Value = My_DataRow["DueDays"].ToString();
                ViewState["ImageButtonClicked"] = false;

                if (My_DataRow["Description"].ToString() == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayTermCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCDCode);

                }
            }
            else
            {
                txtPayTermCode.Text = "";
                ajxmngr.Alert("Please Provide Customer");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
        }

        protected void txtGroupTCDCode_TextChanged(object sender, EventArgs e)
        {
            if (Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value) != 0)
            {
                DataRow My_DataRow; DataSet My_DataSet = new DataSet();
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtGroupTCDCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtGroupTCDCode.ID, out My_DataRow);
                ViewState["ImageButtonClicked"] = false;
                hdfGroupTCDID.Value = My_DataRow["ID"].ToString();
                txtGroupTCDCode.Text = My_DataRow["Code"].ToString();
                txtGroupTCD.Text = My_DataRow["Description"].ToString();

                if (My_DataRow["Description"].ToString() != "")
                {
                    Set_Grid_Value_From_DataSet_Invoice_TCD(true, false, Convert.ToInt32(ViewState["DirectSaleTCDID"]), false);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }
                else
                {
                    Set_Grid_Value_From_DataSet_Invoice_TCD(true, true, Convert.ToInt32(ViewState["DirectSaleTCDID"]), false);
                    ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                    txtTCDAmount.Text = "";
                    txtDiscount.Text = "";
                    txtNetAmount.Text = "0";
                    txtAdjustmentAmount.Text = "";

                    grdInvoiceTCD.Rebind();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCDCode);
                }
            }
            else
            {
                txtGroupTCDCode.Text = "";
                ajxmngr.Alert("Please Provide Customer");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
            //objWS_MaterialManagement.Dispose();
        }

        protected void cmbFormtoreceipt_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        protected void txtBillingBranchCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value) != 0)
            {
                DataRow My_DataRow; DataSet My_DataSet = new DataSet();
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, txtBillingBranchCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtBillingBranchCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), 0, "", txtBillingBranchCode.Text.Trim(), 0, false, 0, true);
                ViewState["ImageButtonClicked"] = false;

                hdfBillingBranchID.Value = My_DataRow["ID"].ToString();
                txtBillingBranchCode.Text = My_DataRow["Code"].ToString();
                txtBillingBranch.Text = My_DataRow["Description"].ToString();
                hdfPayTermID.Value = My_DataRow["PayTermID"].ToString();
                txtPayTermCode.Text = My_DataRow["PayTermCode"].ToString();
                txtPayTerm.Text = My_DataRow["PayTerm"].ToString();
                hdfGroupTCDID.Value = My_DataRow["GroupTCDID"].ToString();
                txtGroupTCDCode.Text = My_DataRow["GroupTCDCode"].ToString();
                txtGroupTCD.Text = My_DataRow["GroupTCD"].ToString();
                if (hdfBillingBranchID.Value != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayTerm);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBillingBranchCode);
                }
            }
            else
            {
                txtBillingBranchCode.Text = "";
                ajxmngr.Alert("Please Provide Customer");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
        }

        #region Search_Detail_Information_Invoice_TCD //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_Invoice_TCD(bool varIsDocumentLevel, bool varFromPageLoad, int varDirectSaleTCDID, bool varFromRefDoc)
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
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdInvoiceTCD);
                    ViewState["Common_Invoice_TCD_DataSet_DirectSale"] = SQL_MyDataSet_Detail_Information.Copy();
                    ViewState["Common_Invoice_TCD_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varDirectSaleTCDID == 0 && varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = objWS_General.Common_TCD_Detail_Search(objLogin_Information.OrganizationLanguageID,
                    objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale, 0, 0, 0,
                    objLogin_Information.NullDate, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL),
                    Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), 2);
                    ViewState["Common_Invoice_TCD_DataSet_DirectSale"] = SQL_MyDataSet_Detail_Information;
                    ViewState["Common_Invoice_TCD_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else
                {

                    if ((objLogin_Information.LoginCompanyCode == "IDL" && objLogin_Information.LoginOrganizationUnitID == (int)BL_Common.Common.Enum_OU.Vedia_Solutions) &&
                           (Convert.ToInt32(cmbSaleOrderSource.SelectedValue == "" ? "0" : cmbSaleOrderSource.SelectedValue) == Convert.ToInt32(BL_Common.Common.Const_Common_SaleOrderSource_Export))
                         && varFromRefDoc == true)
                    {
                        SQL_MyDataSet_Detail_Information = objWS_General.Common_TCD_Detail_Search(objLogin_Information.OrganizationLanguageID,
                      objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder,

                    Convert.ToInt32(hdfRefDocID.Value == "" ? "0" : hdfRefDocID.Value),
                    Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? "0" : hdfRefDocReferenceID.Value),
                      Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value),

                      Convert.ToDateTime(dtpRefDocDate.SelectedDate == null ? objLogin_Information.NullDate : dtpRefDocDate.SelectedDate),
                      Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL),
                      Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), 2);

                        for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                        {
                            SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceTCD_CommonGroupTCDDetailID] = 0;
                            SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceTCD_ModuleSoftwareSubComponentID] = 0;
                            SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceTCD_ModuleID] = 0;
                            SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceTCD_ModuleReferenceID] = 0;

                            decimal Result = 0;
                            if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceTCD_TCDTypeID]) == (int)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Charge)
                            {
                                decimal Amount = Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceTCD_Amount].ToString());
                                decimal TCDAmt = Convert.ToDecimal(hdfOldTCDAmount.Value.ToString());
                                Result = Amount - TCDAmt;
                                SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceTCD_Amount] = Result;

                            }
                        }

                        ViewState["Common_Invoice_TCD_DataSet_DirectSale"] = SQL_MyDataSet_Detail_Information;
                        ViewState["Common_Invoice_TCD_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                    }
                    else
                    {
                        //Grid New Code
                        //*** Screen wise changes for parameter
                        SQL_MyDataSet_Detail_Information = objWS_General.Common_TCD_Detail_Search(objLogin_Information.OrganizationLanguageID,
                        objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale,
                        Convert.ToInt32(ViewState["DirectSaleID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]),
                        Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value),
                        Convert.ToDateTime(dtpTransactionDate.SelectedDate == null ? objLogin_Information.NullDate : dtpTransactionDate.SelectedDate),
                        Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL),
                        Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), 2);
                        ViewState["Common_Invoice_TCD_DataSet_DirectSale"] = SQL_MyDataSet_Detail_Information;
                        ViewState["Common_Invoice_TCD_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                    }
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

        private void Set_Grid_Value_From_DataSet_Invoice_TCD(bool varIsDocumentLevel, bool varFromPageLoad, int varDirectSaleTCDID, bool varFromRefDoc)
        {
            try
            {
                if (Search_Detail_Information_Invoice_TCD(varIsDocumentLevel, varFromPageLoad, varDirectSaleTCDID, varFromRefDoc) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdInvoiceTCD.DataSource = (ViewState["Common_Invoice_TCD_DataSet_DirectSale"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information];
                    grdInvoiceTCD.VirtualItemCount = (ViewState["Common_Invoice_TCD_DataSet_DirectSale"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count;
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

        protected void Update_Single_Row_In_Dataset_TCD(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["Common_Invoice_TCD_DataSet_DirectSale"];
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
                                ViewState["Common_Invoice_TCD_DataSet_DirectSale"] = SQL_MyDataSet_Detail_Information;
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
                                ViewState["Common_Invoice_TCD_DataSet_DirectSale"] = SQL_MyDataSet_Detail_Information;
                            }
                            //ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdInvoiceTCD.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["Common_Invoice_TCD_DataSet_DirectSale"];
                    if (e.Item.OwnerGridID == grdInvoiceTCD.ID)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdInvoiceTCD_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdInvoiceTCD_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdInvoiceTCD_Delete].ToString()));
                    }
                    ViewState["Common_Invoice_TCD_DataSet_DirectSale"] = SQL_MyDataSet_Detail_Information;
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

        private void Set_Invoice_TCD()
        {
            if (ViewState["Common_Invoice_TCD_DataSet_DirectSale"] != null)
            {
                if (hdfGroupTCDID.Value == "" || dtpTransactionDate.SelectedDate == null)
                {
                    (ViewState["Common_Invoice_TCD_DataSet_DirectSale"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Clear();
                    (ViewState["Common_Invoice_TCD_DataSet_DirectSale"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].AcceptChanges();
                }
                else
                {
                    Set_Grid_Value_From_DataSet_Invoice_TCD(true, false, Convert.ToInt32(ViewState["DirectSaleTCDID"]), false);
                    ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                }

                if (txtGrossAmount.Text != "")
                {
                    objWS_General = new WS_DentaSoft.WS_General();
                    objWS_General.Calculate_Grid_Percentage_Amount(Convert.ToDecimal(txtGrossAmount.Text), 0, (ViewState["Common_Invoice_TCD_DataSet_DirectSale"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information], (ViewState["Common_Invoice_TCD_DataSet_DirectSale"] as DataSet).Tables[pconstDataSet_Table_Invoice_Slab_Information], (ViewState["Common_Invoice_TCD_DataSet_DirectSale"] as DataSet).Tables[pconstDataSet_Table_Invoice_OtherTCD_Information], false);
                    txtNetAmount.Text = (
                                     (
                                     Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) +
                                     Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text) +
                                     Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAdjustmentAmount.Text)
                                     ) +
                                      (
                                      Convert.ToDecimal(txtDiscount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscount.Text))
                                     ).ToString();
                }
                else
                {
                    Set_Grid_Value_From_DataSet_Invoice_TCD(true, false, Convert.ToInt32(ViewState["DirectSaleTCDID"]), false);
                    ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                    txtTCDAmount.Text = "";
                    txtDiscount.Text = "";
                    txtNetAmount.Text = "";
                    txtAdjustmentAmount.Text = "";
                }
                grdInvoiceTCD.Rebind();
                objWS_General.Dispose();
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
                ViewState["Common_Invoice_TCD_DataSet_DirectSale"] = null;
                ViewState["Common_Invoice_TCD_DataSet_DirectSale"] = (ViewState["Common_Invoice_TCD_DataSet_DirectSale"] as DataSet).Copy();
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
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["Common_Invoice_TCD_DataSet_DirectSale"];
                    ViewState["Common_Invoice_TCD_DataSet_DirectSale"] = SQL_MyDataSet_Detail_Information;
                }
            }

        }

        protected void grdInvoiceTCD_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column_Invoice_TCD"] == true)
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["Common_Invoice_TCD_DataSet_DirectSale"];
                for (int i = 0; i < grdInvoiceTCD.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdInvoiceTCD, (ViewState["Common_Invoice_TCD_DataSet_DirectSale"] as DataSet).Tables[0], pconst_grdInvoiceTCD_Edit, pconst_grdInvoiceTCD_Delete, i);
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
                grdInvoiceTCD.DataSource = (ViewState["Common_Invoice_TCD_DataSet_DirectSale"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information];
            }
        }

        protected void grdInvoiceTCD_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdInvoiceTCD, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdInvoiceTCD, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                (item[pconst_grdInvoiceTCD_CalculateGST].Controls[0] as CheckBox).Enabled = false;
                (item[pconst_grdInvoiceTCD_CalculateGST].Controls[0] as CheckBox).BorderStyle = BorderStyle.None;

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
                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (e.Item as GridEditableItem), grdInvoiceTCD, pconst_grdInvoiceTCD_Percentage, pconst_grdInvoiceTCD_Amount);
                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdInvoiceTCD, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (item[pconst_grdInvoiceTCD_TCD].Controls[0] as TextBox), (item[pconst_grdInvoiceTCD_Remark].Controls[0] as TextBox));
            }
        }

        protected void grdInvoiceTCD_CustomAggregate(object sender, GridCustomAggregateEventArgs e)
        {
            decimal varTotalAmount = 0, varTotalDiscountAmount = 0;
            if ((ViewState["Common_Invoice_TCD_DataSet_DirectSale"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count > 0)
            {
                foreach (DataRow row in (ViewState["Common_Invoice_TCD_DataSet_DirectSale"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows)
                {
                    if (Convert.ToBoolean(row["Delete"]) == false)
                    {
                        if (Convert.ToByte(row["TCDAppliedOnID"]) != (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdappliedon.Gross_Amount_With_TCD)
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
                    }
                }
                txtTCDAmount.Text = Math.Round((varTotalAmount), 2).ToString();
                txtDiscount.Text = Math.Round(varTotalDiscountAmount, 2).ToString();

                string[] varAdjustmentamountEffectiveDate = Convert.ToString(BL_Common.Common.Const_Adjustmentamount_EffectiveDate).Split('-').ToArray();
                DateTime newAdjustmentamountEffectDate = new DateTime(Convert.ToInt32(varAdjustmentamountEffectiveDate[0]), Convert.ToInt32(varAdjustmentamountEffectiveDate[1]), Convert.ToInt32(varAdjustmentamountEffectiveDate[2]));
                var vartranctiondate = dtpTransactionDate.SelectedDate;

                if (vartranctiondate <= newAdjustmentamountEffectDate.Date || cmbCurrency.SelectedItem.Value != Convert.ToString(BL_Common.Common.Const_CurrencyID_INR))
                {
                    txtAdjustmentAmount.Text = "0";
                    txtAdjustmentAmount.ReadOnly = false;

                    if (Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExchangeRate.Text) != 1)
                    {
                        txtNetAmount.Text = ((
                                 Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) +
                                  Convert.ToDecimal(txtGSTAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGSTAmount.Text) +
                                 Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text)
                                 + Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAdjustmentAmount.Text)
                                 ) -
                                 (
                                  Convert.ToDecimal(txtDiscount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscount.Text)
                                 )
                                 ).ToString();
                    }
                    else
                    {
                        txtNetAmount.Text = ((
                                 Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) +
                                  Convert.ToDecimal(txtGSTAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGSTAmount.Text) +
                                 Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text)
                                 + Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAdjustmentAmount.Text)
                                 + Convert.ToDecimal(txtGSTAmount_SC.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGSTAmount_SC.Text)
                                 ) -
                                 (
                                  Convert.ToDecimal(txtDiscount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscount.Text)
                                 )
                                 ).ToString();
                    }

                }
                else
                {
                    txtAdjustmentAmount.ReadOnly = true;

                    if (Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExchangeRate.Text) != 1)
                    {
                        txtNetAmount.Text = (
                                    (
                                    Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) +
                                    Convert.ToDecimal(txtGSTAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGSTAmount.Text) +
                                    Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text)
                                    //+ Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAdjustmentAmount.Text)
                                    ) -
                                    (

                                     Convert.ToDecimal(txtDiscount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscount.Text))
                                    ).ToString();
                    }
                    else
                    {
                        txtNetAmount.Text = (
                                    (
                                    Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) +
                                    Convert.ToDecimal(txtGSTAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGSTAmount.Text) +
                                    Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text)
                                    + Convert.ToDecimal(txtGSTAmount_SC.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGSTAmount_SC.Text)
                                    //+ Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAdjustmentAmount.Text)
                                    ) -
                                    (

                                     Convert.ToDecimal(txtDiscount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscount.Text))
                                    ).ToString();
                    }

                    txtAdjustmentAmount.Text = Convert.ToString(
                                               (Math.Round(Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text), 0)
                                               - Math.Round(Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text), 2)
                                               ));
                    txtNetAmount.Text = Convert.ToString(Math.Round(Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text), 0));
                }

                if (e.Column.UniqueName == pconst_grdInvoiceTCD_Amount)
                {
                    e.Result = varTotalAmount;

                }

            }


        }

        protected void grdInvoiceTCD_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdInvoiceTCD_Row"] = e;

                ((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_TCD].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_TCD].Controls[0] as TextBox).TextChanged += new EventHandler(txtTCD_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD, ((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_TCD].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdInvoiceTCD_TCD.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdInvoiceTCD.ID);

                BL_Common.Grid_Common_Function.Set_Numeric_Fields_Attribute_For_Arabic_Conversion(Session, false, (e.Item as GridEditableItem), grdInvoiceTCD, pconst_grdInvoiceTCD_Percentage, pconst_grdInvoiceTCD_Amount);
            }
        }


        protected void btnCalculate_Click(object sender, EventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            objWS_General = new WS_DentaSoft.WS_General();

            txtGSTAmount_SC.Text = "";
            ViewState["GSTAmount_SC_IGST"] = 0;
            ViewState["GSTAmount_SC_CGST"] = 0;
            ViewState["GSTAmount_SC_SGST"] = 0;

            if ((txtGrossAmount.Text == "" || txtGrossAmount.Text == BL_Common.Common.Const_Zero_Value_In_String_DataType))
            {
                ajxmngr.Alert("For TCD Calculation Gross Amount Is Compulsory.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnCalculate);
                //ViewState["Set_Edit_Delete_Column"] = true;
                grdItemInformation.Rebind();
                return;
            }

            //if (hdfGroupTCDID.Value != "")
            //{
            //    if (ViewState["Common_Invoice_TCD_DataSet_DirectSale"] == null || (ViewState["Common_Invoice_TCD_DataSet_DirectSale"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count == 0 || Convert.ToInt32((ViewState["Common_Invoice_TCD_DataSet_DirectSale"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[0][pconst_grdInvoiceTCD_GroupTCDID].ToString()) != Convert.ToInt32(hdfGroupTCDID.Value))
            //    {
            //        Set_Grid_Value_From_DataSet_Invoice_TCD(true, false, Convert.ToInt32(ViewState["DirectSaleTCDID"]));
            //    }
            if (objWS_General.Update_Into_TCD_Detail_DataSet_New1((ViewState["Common_Invoice_TCD_DataSet_DirectSale"] as DataSet), grdInvoiceTCD, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, out SQL_MyDataSet_Detail_Information) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                ViewState["Common_Invoice_TCD_DataSet_DirectSale"] = SQL_MyDataSet_Detail_Information;
                objWS_General.Calculate_Grid_Percentage_Amount_New(Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text), 0, (ViewState["Common_Invoice_TCD_DataSet_DirectSale"] as DataSet).Tables[0], null, null, true);
                grdInvoiceTCD.Rebind();
                CalculateTCDAmount((ViewState["MM_TDirectSale_Detail"] as DataSet),
                    Convert.ToDouble(txtDiscount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtDiscount.Text)),
                    Convert.ToDouble(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtTCDAmount.Text)),
                    Convert.ToDouble(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtGrossAmount.Text)));
                


                CalculateGSTAmountShipping((ViewState["MM_TDirectSale_Detail"] as DataSet), (ViewState["Common_Invoice_TCD_DataSet_DirectSale"] as DataSet));

                grdItemInformation.Rebind();
            }
            // }
            //else
            //{
            //    txtNetAmount.Text = (
            //                         (
            //                         Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) +
            //                         Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text) +
            //                         Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAdjustmentAmount.Text)
            //                         ) +
            //                          (
            //                          Convert.ToDecimal(txtDiscount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscount.Text))
            //                         ).ToString();

            //}
            objWS_General.Dispose();
        }

        private void CalculateGSTAmountShipping(DataSet SQL_MyDataSet_Detail_Information, DataSet TCD_Details)
        {
            //try
            //{
            DataTable dt = new DataTable();
            dt = SQL_MyDataSet_Detail_Information.Tables[0];
            decimal CGSTAmount = 0;
            decimal SGSTAmount = 0;
            decimal IGSTAmount = 0;
            decimal GSTAmount = 0;

            decimal varCGSTRate = Convert.ToDecimal(dt.AsEnumerable()
                        .Where(row => row["Delete"].ToString() == "False")
                        .Max(row => row["CGSTRate"]));
            decimal varSGSTRate = Convert.ToDecimal(dt.AsEnumerable()
                        .Where(row => row["Delete"].ToString() == "False")
                        .Max(row => row["SGSTRate"]));
            decimal varIGSTRate = Convert.ToDecimal(dt.AsEnumerable()
                        .Where(row => row["Delete"].ToString() == "False")
                        .Max(row => row["IGSTRate"]));

            for (int i = 0; i < TCD_Details.Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count; i++)
            {
                if ((Convert.ToBoolean(TCD_Details.Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_CalculateGST]) == true) && Convert.ToBoolean(TCD_Details.Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_Delete]) == false && Convert.ToInt32(TCD_Details.Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i]["TCDTypeID"]) == (int)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Charge)
                {
                    if (varIGSTRate == 0 && Convert.ToDecimal(txtExchangeRate.Text) != 1)
                    {
                        varIGSTRate = 5;
                    }

                    decimal varAmount = Convert.ToDecimal(TCD_Details.Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_Amount]);
                    CGSTAmount = Math.Round((((varAmount) * varCGSTRate) / 100), 2);
                    SGSTAmount = Math.Round((((varAmount) * varSGSTRate) / 100), 2);
                    IGSTAmount = Math.Round((((varAmount) * varIGSTRate) / 100), 2);

                    ViewState["GSTAmount_SC_IGST"] = Convert.ToDecimal(ViewState["GSTAmount_SC_IGST"]) + IGSTAmount;
                    ViewState["GSTAmount_SC_CGST"] = Convert.ToDecimal(ViewState["GSTAmount_SC_CGST"]) + CGSTAmount;
                    ViewState["GSTAmount_SC_SGST"] = Convert.ToDecimal(ViewState["GSTAmount_SC_SGST"]) + SGSTAmount;

                    GSTAmount = GSTAmount + CGSTAmount + SGSTAmount + IGSTAmount;

                    CGSTAmount = 0;
                    SGSTAmount = 0;
                    IGSTAmount = 0;
                }

            }
            txtGSTAmount_SC.Text = Convert.ToString(GSTAmount);
            //}
            //catch (Exception ex)
            //{
            //    ex.Message;
            //    //throw ex.Message;
            //}
        }

        private void CalculateTCDAmount(DataSet SQL_MyDataSet_Detail_Information, double varInvoiceTCDDiscountAmount, double varInvoiceTCDAmount, double varGrossAmount)
        {
            for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TDirectSaleDetail].Rows.Count; i++)
            {
                if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TDirectSaleDetail].Rows[i][pconst_grdItemInformation_Delete]) == false)
                {
                    double varAmount = Convert.ToDouble(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TDirectSaleDetail].Rows[i][pconst_grdItemInformation_Amount]);
                    double varItemDiscount = Math.Round(((varAmount * varInvoiceTCDDiscountAmount) / varGrossAmount), 2);


                    double varTCDAmount;
                    if (varInvoiceTCDAmount == 0)
                    {
                        varTCDAmount = 0;
                    }
                    else
                    {
                        varTCDAmount = Math.Round(((varAmount * (varInvoiceTCDAmount == 0 ? 1 : varInvoiceTCDAmount)) / (varGrossAmount == 0 ? 1 : varGrossAmount)), 2);
                    }
                    // SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TDirectSaleDetail].Rows[i][pconst_grdItemInformation_TCAmount] = varTCDAmount;



                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TDirectSaleDetail].Rows[i][pconst_grdItemInformation_TCDAmount] = Convert.ToDouble(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtTCDAmount.Text));//((varAmount * varInvoiceTCDAmount) / varGrossAmount);
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TDirectSaleDetail].Rows[i][pconst_grdItemInformation_TCAmount] = Math.Round(((varAmount * varInvoiceTCDAmount) / varGrossAmount), 2);
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TDirectSaleDetail].Rows[i][pconst_grdItemInformation_Discount] = varItemDiscount;
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TDirectSaleDetail].Rows[i][pconst_grdItemInformation_Edit] = true;


                    double varIGSTRate = Convert.ToDouble(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TDirectSaleDetail].Rows[i][pconst_grdItemInformation_IGSTRate]);
                    double varCGSTRate = Convert.ToDouble(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TDirectSaleDetail].Rows[i][pconst_grdItemInformation_CGSTRate]);
                    double varSGSTRate = Convert.ToDouble(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TDirectSaleDetail].Rows[i][pconst_grdItemInformation_SGSTRate]);

                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TDirectSaleDetail].Rows[i][pconst_grdItemInformation_IGSTAmount] = Math.Round((((varAmount - varItemDiscount) * varIGSTRate) / 100), 2);
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TDirectSaleDetail].Rows[i][pconst_grdItemInformation_CGSTAmount] = Math.Round((((varAmount - varItemDiscount) * varSGSTRate) / 100), 2);
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TDirectSaleDetail].Rows[i][pconst_grdItemInformation_SGSTAmount] = Math.Round((((varAmount - varItemDiscount) * varCGSTRate) / 100), 2);

                }
            }

            ViewState["MM_TDirectSale_Detail"] = SQL_MyDataSet_Detail_Information;
        }

        protected void txtEmployeeCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow;
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployeeCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode.ID, out My_DataRow, 5);

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtEmployeeCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode.ID, out My_DataRow,
               (byte)BL_Common.Common.Enum_SituationID.Three, 0, 0, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID
               );

            ViewState["ImageButtonClicked"] = false;
            hdfEmplyeeID.Value = My_DataRow["ID"].ToString();
            txtEmployeeCode.Text = My_DataRow["Code"].ToString();
            txtEmployee.Text = My_DataRow["Description"].ToString();

            if (hdfEmplyeeID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbTransactionType);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
            }


        }
        protected void imgbtnEmployee_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtEmployeeCode_TextChanged(sender, e);
        }
        protected void imgbtnSaleTypeGroupCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSaleTypeGroupCode_TextChanged(sender, e);
        }
        protected void cmbReporttype_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbReporttype_Top.SelectedValue = cmbReporttype.SelectedValue;
        }

        protected void cmbReporttype_Top_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbReporttype.SelectedValue = cmbReporttype_Top.SelectedValue;
        }

        protected void txtSaleTypeGroupCode_TextChanged(object sender, EventArgs e)
        {
            if (txtCustomerCode.Text != "")
            {

                if (dtpTransactionDate.SelectedDate == null)
                {
                    ajxmngr.Alert("Please Provide Invoice Date.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpTransactionDate);
                    txtCustomerCode.Text = "";
                    txtCustomer.Text = "";
                    return;
                }


                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                ViewState["PreviousTCDCode"] = hdfTCDCode.Value;
                DataRow My_DataRow;

                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSaleTypeGroup, txtSaleTypeGroupCode.Text.Trim(), Convert.ToBoolean(ViewState["IsCompleteSearch"]), Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSaleTypeGroupCode.ID, out My_DataRow);

                hdfSaleTypeGroupID.Value = My_DataRow["ID"].ToString();
                txtSaleTypeGroupCode.Text = My_DataRow["Code"].ToString();
                txtSaleTypeGroupDescription.Text = My_DataRow["Description"].ToString();
                //hdfTCDCode.Value = My_DataRow["TCDCode"].ToString();
                //hdfTCDID.Value = My_DataRow["TCDID"].ToString();


                //if (txtSaleTypeGroupCode.Text != "")
                //{
                //    ViewState["InvoiceTCDID"] = hdfTCDID.Value;
                //    ViewState["InvoiceTCDCode"] = hdfTCDCode.Value;
                //}
                ViewState["IsCompleteSearch"] = false;
                if (txtSaleTypeGroupCode.Text == "")
                {
                    ViewState["ImageButtonClicked"] = false;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleTypeGroupCode);
                    AddOrRemoveInvoiceTCDCodeOfPurchaseCategoryCode(
                   Convert.ToString(ViewState["InvoiceTCDCode"]),
                   Convert.ToString(ViewState["PreviousTCDCode"]), 1);
                }
                else
                {

                    string[] varGSTEffectiveDate = Convert.ToString(BL_Common.Common.Const_GSTEffectiveDate_DirectSale).Split('-').ToArray();
                    DateTime newGSTEffectDate = new DateTime(Convert.ToInt32(varGSTEffectiveDate[0]), Convert.ToInt32(varGSTEffectiveDate[1]), Convert.ToInt32(varGSTEffectiveDate[2]));

                    if (dtpTransactionDate.SelectedDate != null && Convert.ToDateTime(dtpTransactionDate.SelectedDate).Date <= newGSTEffectDate.Date)
                    {
                        DataSet DataSet_Get_TCDPurchaseSale = new BL_Common.Form_Common_Method().Get_TCDPurchaseSale(Convert.ToInt32(hdfSaleTypeGroupID.Value), 1, null);
                        if (DataSet_Get_TCDPurchaseSale != null && DataSet_Get_TCDPurchaseSale.Tables[0].Rows.Count > 0)
                        {
                            AddOrRemoveInvoiceTCDCodeOfPurchaseCategoryCode(
                              Convert.ToString(ViewState["InvoiceTCDCode"]),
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
                            (ViewState["Common_Invoice_TCD_DataSet_DirectSale"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Clear();
                            txtTCDAmount.Text = "0.00";
                            txtDiscount.Text = "0.00";
                            txtNetAmount.Text = (
                                        (
                                        Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) +
                                        Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text) +
                                         Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAdjustmentAmount.Text)
                                        ) -
                                        (

                                         Convert.ToDecimal(txtDiscount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscount.Text))
                                        ).ToString();
                            grdInvoiceTCD.Rebind();

                        }


                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);

                    }
                    else
                    {
                        AddOrRemoveInvoiceTCDCodeOfPurchaseCategoryCode(
                                          Convert.ToString(ViewState["InvoiceTCDCode"]),
                                          Convert.ToString(ViewState["PreviousTCDCode"]), 1);
                    }
                }

            }
            else
            {
                txtSaleTypeGroupCode.Text = "";
                ajxmngr.Alert("Please Provide Customer");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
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
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["Common_Invoice_TCD_DataSet_DirectSale"];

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
                            ViewState["Common_Invoice_TCD_DataSet_DirectSale"] = SQL_MyDataSet_Detail_Information;

                            grdInvoiceTCD.DataSource = (ViewState["Common_Invoice_TCD_DataSet_DirectSale"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information];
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
                            ViewState["Common_Invoice_TCD_DataSet_DirectSale"] = SQL_MyDataSet_Detail_Information;

                            grdInvoiceTCD.DataSource = (ViewState["Common_Invoice_TCD_DataSet_DirectSale"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information];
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
                                ViewState["Common_Invoice_TCD_DataSet_DirectSale"] = SQL_MyDataSet_Detail_Information;
                                grdInvoiceTCD.DataSource = (ViewState["Common_Invoice_TCD_DataSet_DirectSale"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information];

                                grdInvoiceTCD.DataBind();
                            }
                        }
                        else
                        {
                            if (Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceTCD_TCDCode.Remove(pconst_grdInvoiceTCD_TCDCode.Length - 1)]) == PreviousTCDCode)
                            {
                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Remove(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]);
                                ViewState["Common_Invoice_TCD_DataSet_DirectSale"] = SQL_MyDataSet_Detail_Information;
                                grdInvoiceTCD.DataSource = (ViewState["Common_Invoice_TCD_DataSet_DirectSale"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information];

                                grdInvoiceTCD.DataBind();
                            }

                        }

                    }
                }

            }
            else if (AddOrRemove == 1)
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["Common_Invoice_TCD_DataSet_DirectSale"];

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
                        //for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                        //{
                        //    if (Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceTCD_TCDCode.Remove(pconst_grdInvoiceTCD_TCDCode.Length - 1)]) == TCDCode)
                        //    {
                        //        SQL_MyDataSet_Detail_Information.Tables[0].Rows.Remove(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]);
                        //    }
                        //}

                        SQL_MyDataSet_Detail_Information.Tables[0].Rows.Clear();

                    }
                    ViewState["Common_Invoice_TCD_DataSet_DirectSale"] = SQL_MyDataSet_Detail_Information;

                    grdInvoiceTCD.DataSource = (ViewState["Common_Invoice_TCD_DataSet_DirectSale"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information];
                    grdInvoiceTCD.VirtualItemCount = (ViewState["Common_Invoice_TCD_DataSet_DirectSale"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count;
                    grdInvoiceTCD.DataBind();
                }
            }
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful CheckBarcode(BL_Common.Common.Enum_Operation_Button enum_Operation_Button)
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            objWS_Admin = new WS_DentaSoft.WS_Admin();
            objWS_Common = new WS_DentaSoft.WS_Common();
            DataSet Sql_MyDataSet = new DataSet();

            decimal varReturnValue = 0;
            varReturnValue = objWS_MaterialManagement.MM_TDirectSale_SavingValidations_Detail(0, objLogin_Information.LoginReferenceID, objLogin_Information.NullDate, 0, 0, Convert.ToString(""), 0, 0, 0, 0);

            if (varReturnValue == 0)
            {
                ajxmngr.Alert("Units.");
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        //protected void txtSaleUOMCode_TextChanged(object sender, EventArgs e)
        //{
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
        //    DataRow My_DataRow = null;

        //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_SaleUOMCode.ToString()), out My_DataRow, (sender as TextBox).Text, 0, false, true, BL_Common.Common.Enum_SituationID.Two);

        //    (varGridEditableItem[pconst_grdItemInformation_SaleUOMID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
        //    (varGridEditableItem[pconst_grdItemInformation_SaleUOMCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
        //    (varGridEditableItem[pconst_grdItemInformation_SaleUOM].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

        //    if (Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_SaleUOMID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_SaleUOMID].Controls[0] as RadNumericTextBox).Text) != 0)
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Units].Controls[0] as RadComboBox));
        //    }
        //    else
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_SaleUOMCode].Controls[0] as TextBox));
        //    }
        //    ViewState["SearchComponentButtonClicked"] = false;
        //    hdfSearchComponent.Value = "";
        //}
        protected void btnAccountEffect_Click(object sender, EventArgs e)//04/09/2017 Vivek
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = new BL_Common.Form_Common_Method().Get_AccountEffect_Information((short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale, txtTransactionnumber.Text, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale_Reversal);
                grdAccountEffect.DataSource = SQL_MyDataSet_Detail_Information.Tables[0];
                grdCostCenterEffect.DataSource = SQL_MyDataSet_Detail_Information.Tables[1];
                DataTable table, table1;

                table = SQL_MyDataSet_Detail_Information.Tables[0];
                table1 = SQL_MyDataSet_Detail_Information.Tables[1];
                object sumObject, sumObject1, costCenterCredit, costCenterDebit;

                sumObject = table.Compute("Sum(LocalAmount)", "LocalAmount<0");
                sumObject1 = table.Compute("Sum(LocalAmount)", "LocalAmount>0");
                txtgrdTotalCreditAmount.Text = (Math.Round(Convert.ToDecimal(sumObject), 2)).ToString();
                txtgrdTotalDebitAmount.Text = (Math.Round(Convert.ToDecimal(sumObject1), 2)).ToString();
                if (table1.Rows.Count != 0)
                {
                    costCenterCredit = table1.Compute("Sum(LocalAmount)", "LocalAmount<0");
                    costCenterDebit = table1.Compute("Sum(LocalAmount)", "LocalAmount>0");
                    txtgrdCostCenterCreditAmount.Text = Math.Round(Convert.ToDecimal(costCenterCredit.ToString() == "" ? "0" : costCenterCredit), 2).ToString();
                    txtgrdCostCenterDebitAmount.Text = Math.Round(Convert.ToDecimal(costCenterDebit.ToString() == "" ? "0" : costCenterDebit), 2).ToString();
                }
                grdAccountEffect.DataBind();
                grdCostCenterEffect.DataBind();
                tltpAccountEffect.Visible = true;
                tltpAccountEffect.Show();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
        }
        //protected void Set_Reversal_Information(bool varSetFocus)
        //{
        //    if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse)))
        //    {//}
        //        rqfvReversalDate.Enabled = true;
        //        lblReversalDate.Font.Bold = true;
        //        if (varSetFocus == true)
        //        {
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReversalDate);
        //        }
        //    }
        //    else
        //    {
        //        rqfvReversalDate.Enabled = false;
        //        lblReversalDate.Font.Bold = false;
        //        txtReversalNumber.Text = "";
        //        dtpReversalDate.SelectedDate = null;
        //        txtReversalRemark.Text = "";
        //    }
        protected void imgbtnRefDocNo_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtRefDocNo_TextChanged(sender, e);
        }
        protected void txtRefDocNo_TextChanged(object sender, EventArgs e)
        {
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

            if (hdfCustomerID.Value != "")
            {
                DataRow My_DataRow;
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                if ((grdItemInformation.Items.Count > 0 || (grdItemInformation.EditItems.Count != 0) || (grdItemInformation.MasterTableView.IsItemInserted == true)) ||
                    (grdInvoiceTCD.Items.Count > 0 || (grdInvoiceTCD.EditItems.Count != 0) || (grdInvoiceTCD.MasterTableView.IsItemInserted == true)))
                {
                    BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                    ViewState["ConfirmationPostBack_RefDocNo"] = true;
                    return;
                }

                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder, txtRefDocNo.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNo.ID, out My_DataRow,
                       objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID,
                       objLogin_Information.LoginSalesOrganizationID, 0, Convert.ToString((byte)BL_Common.Common.Enum_Common_Status.Authorize), 1, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), "", txtRefDocNo.Text.Trim(), 5);

                ViewState["ImageButtonClicked"] = false;
                if (My_DataRow["TransactionNumber"].ToString() != "")
                {
                    txtRefDocNo.Text = My_DataRow["TransactionNumber"].ToString();
                    hdfRefDocID.Value = My_DataRow["ID"].ToString();
                    hdfRefDocReferenceID.Value = My_DataRow["ReferenceID"].ToString();
                    hdfRefDocDate.Value = My_DataRow["Transactiondate"].ToString();
                    hdfOldTCDAmount.Value = My_DataRow["OldTCDAmount"].ToString();

                    dtpRefDocDate.SelectedDate = Convert.ToDateTime(hdfRefDocDate.Value);
                    ViewState["RefDocNo"] = txtRefDocNo.Text;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);

                    DataSet dsSaleOrderBalanceUnits = objWS_MaterialManagement.Select_MM_TItemDirectSale_Saleorder_BalanceUnits(Convert.ToInt32(hdfRefDocID.Value), Convert.ToInt32(hdfRefDocReferenceID.Value));
                    ViewState["dsSaleOrderBalanceUnits"] = dsSaleOrderBalanceUnits;

                    Set_Grid_Value_From_DataSet_Invoice_TCD(true, false, Convert.ToInt32(ViewState["DirectSaleTCDID"]), true);
                    grdInvoiceTCD.Rebind();
                }
                else
                {
                    txtRefDocNo.Text = "";
                    hdfRefDocID.Value = "";
                    hdfRefDocReferenceID.Value = "";
                    hdfRefDocDate.Value = "";
                    hdfOldTCDAmount.Value = "0";
                    dtpRefDocDate.SelectedDate = null;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                }
            }
            else
            {
                hdfCustomerID.Value = "";
                txtCustomerCode.Text = "";
                txtCustomer.Text = "";
                txtRefDocNo.Text = "";
                ajxmngr.Alert("Please Provide Customer");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
        }

        protected void dtpTransactionDate_SelectedDateChanged(object sender, Telerik.Web.UI.Calendar.SelectedDateChangedEventArgs e)
        {
            //Check for Lock setup
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            Page_Locking_Setup();
            //


            string[] varGSTEffectiveDate = Convert.ToString(BL_Common.Common.Const_GSTEffectiveDate_DirectSale).Split('-').ToArray();
            DateTime newGSTEffectDate = new DateTime(Convert.ToInt32(varGSTEffectiveDate[0]), Convert.ToInt32(varGSTEffectiveDate[1]), Convert.ToInt32(varGSTEffectiveDate[2]));

            if (dtpTransactionDate.SelectedDate != null && Convert.ToDateTime(dtpTransactionDate.SelectedDate).Date <= newGSTEffectDate.Date)
            {
                txtSaleTypeGroupCode.Text = "";
                txtSaleTypeGroupDescription.Text = "";
            }

            if ((grdItemInformation.Items.Count > 0 || grdItemInformation.MasterTableView.IsItemInserted == true) && ((bool)ViewState["ScreenInEditMode"] == false))
            {
                BL_Common.Error_Message.ShowConfirm("Are you sure want to clear Barcode Detail and TCD Detail ?", btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_dtpTransactionDate"] = true;
                return;
            }
            ViewState["ConfirmationPostBack_dtpTransactionDate"] = false;

            ViewState["OldDate"] = dtpTransactionDate.SelectedDate;
        }


        private void Get_Document_Amount(int varDirectSaleID, int varReferenceID)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                objWS_Finance = new WS_DentaSoft.WS_Finance();

                decimal varAmount = new WS_DentaSoft.WS_Finance().Get_document_amount(
                                  ((short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale),
                                   Convert.ToInt32(ViewState["DirectSaleID"].ToString() == "" ? "0" : ViewState["DirectSaleID"].ToString()),
                                     Convert.ToInt32(ViewState["ModuleReferenceID"].ToString() == "" ? "0" : ViewState["ModuleReferenceID"].ToString()), 0,
                                     Convert.ToDecimal(txtNetAmount.Text.ToString() == "" ? "0" : txtNetAmount.Text.ToString()),
                                     0, 0, 0, 0, 0, objLogin_Information.NullDate);

                txtBalanceAmount.Text = varAmount.ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }
        protected void ImgBalanceAmount_Click(object sender, ImageClickEventArgs e)
        {
            try
            {

                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet ds = new DataSet();
                ds = objWS_ProductionPlanning.PP_Check_Invoice_Reference(0, ((short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale), txtTransactionnumber.Text.Trim());

                grdBalanceAmount.DataSource = ds;
                grdBalanceAmount.VirtualItemCount = ds.Tables[0].Rows.Count;
                grdBalanceAmount.CurrentPageIndex = 0;
                grdBalanceAmount.DataBind();
                tltpBalanceAmount.Show();

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }





        private string ExportToPDF(string varItemRequestTransactionNumber, int varDirectSaleID, int varReferenceID, DateTime dtpTransactionDate)
        {
            string filName = string.Empty;

            objWS_Report = new WS_DentaSoft.WS_Reports();
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            int varError_Number = 0;
            ReportDocument myReportDocument = new ReportDocument();
            var serverFolderPath = new BL_Common.Form_Common_Method().GetServerFolderPath((int)BL_Common.Common.Enum_FolderID.DirectSale);
            string folderPath = serverFolderPath.Tables[0].Rows[0]["PhysicalFilePath"].ToString();

            filName = folderPath + objLogin_Information.LoginOULegacyCode.Trim() + "/" + dtpTransactionDate.ToString("yyyy") + "/" + dtpTransactionDate.ToString("MMMM") + "/" + varItemRequestTransactionNumber.ToUpper() + ".PDF";
            string filNamePath = folderPath + objLogin_Information.LoginOULegacyCode.Trim() + "/" + dtpTransactionDate.ToString("yyyy") + "/" + dtpTransactionDate.ToString("MMMM");

            string AzurePath = folderPath + objLogin_Information.LoginOULegacyCode.Trim() + "/" + dtpTransactionDate.ToString("yyyy") + "/" + dtpTransactionDate.ToString("MMMM");

            string Directory = "Direct Sale/" + objLogin_Information.LoginOULegacyCode.Trim() + "/" + dtpTransactionDate.ToString("yyyy") + "/" + dtpTransactionDate.ToString("MMMM");

            string varPassword = Guid.NewGuid().ToString();// System.Web.Security.Membership.GeneratePassword(6, 3);                  

            varError_Number = objWS_ProductionPlanning.PP_TCustomerInvoice_Bill_Insert(varItemRequestTransactionNumber, filName, varPassword, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale, (int)BL_Common.Common.Enum_FolderID.DirectSale);

            if (File.Exists(filName))
                File.Delete(filName);
            int SituationID = 0;

            if (!System.IO.Directory.Exists(filNamePath))
            {
                System.IO.Directory.CreateDirectory(filNamePath);
            }
            if (varItemRequestTransactionNumber.Trim().Contains("/") == false)
            {
                try
                {
                    if (cmbInvoice.SelectedValue == "2" || cmbInvoice1.SelectedValue == "2")   // 2 Eport 1 Standurd
                    {
                        myReportDocument.Load(Server.MapPath(@"~/Reports1/rpt_mm_TDirectSale_Export.rpt"));
                    }
                    else if (cmbTransactionType.SelectedValue == "1")
                    {
                        if (Convert.ToString(ConfigurationManager.AppSettings["DatabaseName"]) == "Kidsedent")
                        {
                            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_mm_TDirectSale_Kidsedent.rpt"));
                        }
                        else if (objLogin_Information.LoginOrganizationUnitID == (int)BL_Common.Common.Enum_OU.Glaze_USA)
                        {
                            myReportDocument.Load(Server.MapPath(@"~/Reports1/rpt_mm_TDirectSale_Glaze.rpt"));
                            SituationID = 1;
                        }
                        else
                        {
                            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_mm_TDirectSale.rpt"));
                        }
                    }
                    else
                    {
                        myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_mm_TDirectSale_Challan.rpt"));
                    }

                    if (objWS_Report.Direct_Sale(Session, this, myReportDocument,
                        (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale,
                        Convert.ToInt32(varDirectSaleID), Convert.ToInt32(varReferenceID), Convert.ToInt32(hdfBillingBranchID.Value), true, 0, SituationID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                        return "";
                    }
                    myReportDocument.Refresh();
                    myReportDocument.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, filName);

                    //Start Azure 
                    new BL_Common.AzureStorage().UploadFileOnAzure((int)BL_Common.Common.Enum_FolderID.DirectSale, filName, Directory, AzurePath);
                    //End Azure 
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    myReportDocument.Close();
                    myReportDocument.Dispose();
                    ajxmngr.Alert(ex.Message);
                    return "";
                }
            }
            myReportDocument.Close();
            myReportDocument.Dispose();
            objWS_MaterialManagement.Dispose();
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionnumber);
            return filName;
        }
        private void ChangeSaleOrderSource(bool fromChange, object o)
        {

            if (fromChange == true && ((grdItemInformation.Items.Count > 0 || (grdItemInformation.EditItems.Count != 0) || (grdItemInformation.MasterTableView.IsItemInserted == true))))
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_SaleOrder"] = true;
                return;
            }

            if ((Convert.ToInt32(cmbSaleOrderSource.SelectedValue == "" ? "0" : cmbSaleOrderSource.SelectedValue) == Convert.ToInt32(BL_Common.Common.Const_Common_SaleOrderSource_Online))
                || (Convert.ToInt32(cmbSaleOrderSource.SelectedValue == "" ? "0" : cmbSaleOrderSource.SelectedValue) == Convert.ToInt32(BL_Common.Common.Const_Common_SaleOrderSource_Export)))
            {
                lblRefDocNo.Font.Bold = true;
                //lblRefDocDate.Font.Bold = true;
                txtRefDocNo.Enabled = true;
                imgbtnRefDocNo.Enabled = true;
                if (o != null)
                {
                    txtRefDocNo.Text = "";
                    hdfRefDocID.Value = "0";
                    hdfRefDocReferenceID.Value = "0";
                    hdfRefDocDate.Value = "";
                    hdfOldTCDAmount.Value = "0";
                    dtpRefDocDate.SelectedDate = null;
                }
            }
            else
            {
                lblRefDocNo.Font.Bold = false;
                //lblRefDocDate.Font.Bold = false;
                txtRefDocNo.Enabled = false;
                imgbtnRefDocNo.Enabled = false;
                if (o != null)
                {
                    txtRefDocNo.Text = "";
                    hdfRefDocID.Value = "0";
                    hdfRefDocReferenceID.Value = "0";
                    hdfRefDocDate.Value = "";
                    hdfOldTCDAmount.Value = "0";
                    dtpRefDocDate.SelectedDate = null;
                }
            }
        }

        protected void cmbSaleOrderSource_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            ChangeSaleOrderSource(true, o);
        }

        protected void Page_Locking_Setup()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            if (dtpTransactionDate.SelectedDate != null && BL_Common.Form_Common_Method.Check_PageLockingSystem(Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale), Convert.ToInt32(objLogin_Information.LoginUserID), dtpTransactionDate.SelectedDate.Value, objLogin_Information.FinancialYearClose) == true)
            {
                btnSave.Enabled = false;
                btnSave_Top.Enabled = false;
                dtpTransactionDate.SelectedDate = null;
                ajxmngr.Alert(BL_Common.Common.Const_PageLock_Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpTransactionDate);
                return;

            }
            else
            {
                if (objLogin_Information.FinancialYearClose == false)
                {
                    btnSave.Enabled = Convert.ToBoolean((ViewState["MM_TDirectSale_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Insert]["Hasprivilege"]) || Convert.ToBoolean((ViewState["MM_TDirectSale_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Granted]["Hasprivilege"]); ;
                    btnSave_Top.Enabled = Convert.ToBoolean((ViewState["MM_TDirectSale_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Insert]["Hasprivilege"]) || Convert.ToBoolean((ViewState["MM_TDirectSale_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Granted]["Hasprivilege"]); ;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
            }
        }
        protected void cmbInvoice_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            cmbInvoice1.SelectedValue = cmbInvoice.SelectedValue;
        }

        protected void cmbInvoice1_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            cmbInvoice.SelectedValue = cmbInvoice1.SelectedValue;
        }

        protected void lnkbtnPrintPackingBarcode_click(object sender, EventArgs e)
        {
            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

            objWS_Report = new WS_DentaSoft.WS_Reports();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            ReportDocument myReportDocument = new ReportDocument();
            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_MM_PrintBarcodeForItem.rpt"));
            if (objWS_Report.Show_RPT_PP_GeneratePackingBarcodeForDirectSaleItem(Session, this, myReportDocument,
                Convert.ToInt32(ViewState["DirectSaleID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["DirectSaleID"]),
                Convert.ToInt32(ViewState["ModuleReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ModuleReferenceID"])
                ) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
                return;
            }

        }

        bool isDigitsOnly(string str)
        {
            try
            {
                if (str == "")
                {
                    return true;
                }
                else if (str.Contains("."))
                {
                    return true;
                }
                int number = Convert.ToInt32(str);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private int ImportData(out string varErrorMsg)
        {
            int varErrorNumber = 0;
            string varMsg = "";
            try
            {

                string varFilePath = Convert.ToString(ViewState["strNewPath"]);

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                DataSet My_Return_DataSet = new DataSet();
                DataSet My_Excel_DataSet = new DataSet();
                DataTable My_Excel_DataTable;

                string varexcelConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + varFilePath + ";Extended Properties=Excel 12.0;Persist Security Info=False";
                //OleDbConnection conn = new OleDbConnection(BL_Common.Form_Common_Method.Get_Excel_ConnectionString(varFileType, varFilePath));
                OleDbConnection conn = new OleDbConnection(varexcelConnectionString);

                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                string sheet = "Sheet1$";

                OleDbCommand My_OleDbCommand = new OleDbCommand("SELECT * FROM [" + sheet + "]", conn);
                My_OleDbCommand.CommandType = CommandType.Text;

                My_Excel_DataTable = new DataTable();
                My_Excel_DataSet.Tables.Add(My_Excel_DataTable);

                OleDbDataAdapter oad = new OleDbDataAdapter();
                oad.SelectCommand = My_OleDbCommand;
                oad.FillSchema(My_Excel_DataTable, SchemaType.Mapped);

                oad.Fill(My_Excel_DataTable);

                if (My_Excel_DataTable == null || My_Excel_DataTable.Rows.Count == 0)
                {
                    varErrorNumber = 1;
                    varMsg = "No Data Found in File";

                }

                if (varErrorNumber == 0)
                {
                    decimal varAmount = 0;



                    for (int i = 0; i < My_Excel_DataTable.Rows.Count; i++)
                    {

                        object varSaleUnits = My_Excel_DataTable.Rows[i]["SaleUnits"];
                        object varRate = My_Excel_DataTable.Rows[i]["Rate"];
                        object varDiscount = My_Excel_DataTable.Rows[i]["Discount"];
                        object vaBarcodeNo = My_Excel_DataTable.Rows[i]["ItemBarcode"];

                        string str_SaleUnits = varSaleUnits.ToString();
                        string str_rate = varRate.ToString();
                        string str_discount = varDiscount.ToString();


                        if (isDigitsOnly(str_SaleUnits) == false)
                        {
                            varMsg = "Allow Number only for BarcodeNo:" + Convert.ToString(vaBarcodeNo);
                            varErrorNumber = 1;
                            break;
                        }
                        else if (isDigitsOnly(str_rate) == false)
                        {
                            varMsg = "Allow Number only for BarcodeNo:" + Convert.ToString(vaBarcodeNo);
                            varErrorNumber = 1;
                            break;
                        }
                        else if (isDigitsOnly(str_discount) == false)
                        {
                            varMsg = "Allow Number only for BarcodeNo:" + Convert.ToString(vaBarcodeNo);
                            varErrorNumber = 1;
                            break;
                        }

                        if (str_SaleUnits != "")
                        {
                            if (str_SaleUnits.Contains("."))
                            {
                                varMsg = "Please Check SaleUnits in attached file, decimal value not allowed for BarcodeNo:" + Convert.ToString(vaBarcodeNo);
                                varErrorNumber = 1;
                                break;
                            }
                        }

                        if (str_rate != "")
                        {
                            string[] dec_rate = str_rate.Split(new char[] { '.' });
                            if (dec_rate != null && dec_rate.Length > 1)
                            {
                                int CountDecimal_rate = dec_rate[1].Length;
                                if (CountDecimal_rate > 2)
                                {
                                    varMsg = "Please Check Rate in attached file, more than 2 decimal places not allowed for BarcodeNo:" + Convert.ToString(vaBarcodeNo);
                                    varErrorNumber = 1;
                                    break;
                                }
                            }

                        }


                        if (str_discount != "")
                        {
                            string[] dec_discount = str_discount.Split(new char[] { '.' });
                            if (dec_discount != null && dec_discount.Length > 1)
                            {
                                int CountDecimal_discount = dec_discount[1].Length;
                                if (CountDecimal_discount > 2)
                                {
                                    varMsg = "Please Check Discount in attached file, more than 2 decimal places not allowed for BarcodeNo:" + Convert.ToString(vaBarcodeNo); ;
                                    varErrorNumber = 1;
                                    break;
                                }
                            }


                        }


                        varAmount = varAmount + ((Convert.ToDecimal(varSaleUnits is DBNull ? 0 : varSaleUnits)
                                * Convert.ToDecimal(varRate is DBNull ? 0 : varRate))
                                - Convert.ToDecimal(varDiscount is DBNull ? 0 : varDiscount)
                            );
                    }


                    if (varErrorNumber == 0)
                    {
                        DataSet ds = new DataSet();
                        ds.Tables.Add(My_Excel_DataTable.Copy());

                        ViewState["dsImportData"] = ds;
                        txtGrossAmount.Text = varAmount.ToString();
                        txtNetAmount.Text = varAmount.ToString();
                        varMsg = "";
                    }
                    else
                    {
                        ViewState["dsImportData"] = null;
                    }
                }
                varErrorMsg = varMsg;

            }
            catch (Exception ex)
            {
                varErrorMsg = ex.Message;
                varErrorNumber = 1;
            }
            return varErrorNumber;
        }
        protected void btnAttached_Click(object sender, EventArgs e)
        {
            int varErrorNumber = 0;
            try
            {
                if (ViewState["MM_TDirectSale_UploadErrorDetails"] == null)
                {
                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                    DataSet ds_result = new DataSet();
                    ViewState["Grid_Result"] = null;
                    if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true)
                    {
                        ajxmngr.Alert("Cannot be upload file in screen edit mode");
                        return;
                    }

                    //if (Convert.ToByte(cmbCurrency.SelectedValue) == Convert.ToByte(BL_Common.Common.Const_CurrencyID_INR))
                    //{
                    //    ajxmngr.Alert("File can be upload of other than INR currency.");
                    //    return;
                    //}

                    if (Convert.ToInt32(cmbSaleOrderSource.SelectedValue == "" ? "0" : cmbSaleOrderSource.SelectedValue) == 0)
                    {
                        ajxmngr.Alert("Please Select Sale Order Source.");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSaleOrderSource);
                        return;
                    }
                    if (fuBtnUpload.HasFile == true && (ViewState["MM_TDirectSale_Detail"] as DataSet).Tables[0].Rows.Count > 0)
                    {
                        ajxmngr.Alert("File has been uploaded, cannot be add record in detail. Kindly clear the grid.");
                    }

                    if ((Convert.ToInt32(cmbSaleOrderSource.SelectedValue == "" ? "0" : cmbSaleOrderSource.SelectedValue) == Convert.ToInt32(BL_Common.Common.Const_Common_SaleOrderSource_Online))
                        || (Convert.ToInt32(cmbSaleOrderSource.SelectedValue == "" ? "0" : cmbSaleOrderSource.SelectedValue) == Convert.ToInt32(BL_Common.Common.Const_Common_SaleOrderSource_Export)))
                    {
                        if (txtRefDocNo.Text == "")
                        {
                            ajxmngr.Alert("Please Provide Sale Order No.");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                            return;
                        }
                    }


                    {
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
                                    if (strFileName.Remove(strFileName.LastIndexOf("."), 4) != "DirectSaleItemBarcodes")
                                    {
                                        ajxmngr.Alert("File name is not same as dowloaded file name.");
                                        return;
                                    }
                                }

                                if (varFileExt.ToLower() == ".xlsx")
                                {
                                    if (strFileName.Remove(strFileName.LastIndexOf("."), 5) != "DirectSaleItemBarcodes")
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

                                ViewState["IsImportFromFile"] = true;
                                string varErrorMsg = "";
                                varErrorNumber = ImportData(out varErrorMsg);
                                if (varErrorNumber == 0)
                                {
                                    Save();
                                }
                                else
                                {
                                    ajxmngr.Alert(varErrorMsg);
                                    return;
                                }

                            }
                            else
                            {
                                ajxmngr.Alert("File type should be .xls or .xslx");
                            }
                        }
                        else
                        {
                            ajxmngr.Alert("File not found");
                        }
                    }
                    objWS_MaterialManagement.Dispose();
                }
                else
                {
                    ajxmngr.Alert("Kindly clear data and again import the file.");

                }
                if (fuBtnUpload.PostedFile != null)
                {
                    fuBtnUpload.PostedFile.InputStream.Dispose();
                }
            }
            catch (Exception ex)
            {
                if (fuBtnUpload.PostedFile != null)
                {
                    fuBtnUpload.PostedFile.InputStream.Dispose();
                }
                ajxmngr.Alert(ex.Message);
            }
        }

        protected void lnkbtnViewErrorDetails_Click(object sender, EventArgs e)
        {
            grdUploadErrorDetails.DataSource = (DataTable)ViewState["MM_TDirectSale_UploadErrorDetails"];
            grdUploadErrorDetails.DataBind();
            tltpImportErrorDetails.Show();
        }


        protected void lnkbtnPrintPackingList_click(object sender, EventArgs e)
        {


        }

        protected void lnkbtnPrintPackingList_Top_Click(object sender, EventArgs e)
        {


            objWS_Report = new WS_DentaSoft.WS_Reports();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            ReportDocument myReportDocument = new ReportDocument();
            myReportDocument.Load(Server.MapPath(@"~/Reports1/rpt_mm_TDirectSale_PackingList.rpt"));
            if (objWS_Report.Direct_Sale(Session, this, myReportDocument,
            (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale,
            Convert.ToInt32(ViewState["DirectSaleID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), Convert.ToInt32(hdfBillingBranchID.Value), false, 2, 0) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                return;
            }
            objWS_Report.Dispose();

        }


        protected void cmbReportTypeCertificate_Top_TextChanged(object sender, EventArgs e)
        {
            cmbReportTypeCertificate_Bottom.SelectedValue = cmbReportTypeCertificate_Top.SelectedValue;
            Common_PrinReport();

        }

        protected void cmbReportTypeCertificate_Bottom_TextChanged(object sender, EventArgs e)
        {
            cmbReportTypeCertificate_Top.SelectedValue = cmbReportTypeCertificate_Bottom.SelectedValue;
            Common_PrinReport();
        }

        private void Common_PrinReport()
        {
            objWS_Report = new WS_DentaSoft.WS_Reports();
            if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == false)
            {
                cmbReportTypeCertificate_Top.SelectedValue = "0";
                cmbReportTypeCertificate_Bottom.SelectedValue = "0";
                ajxmngr.Alert("Please Search the Record First");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReportTypeCertificate_Top);
                return;
            }
            //if(cmbReportTypeCertificate_Top.SelectedValue=="0")
            //{ 
            //    ajxmngr.Alert("Please Select Report Type");
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReportTypeCertificate_Top);
            //    return;
            //}

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (cmbReportTypeCertificate_Bottom.SelectedValue == "1") //Print Packing List
            {
                ReportDocument myReportDocument = new ReportDocument();
                myReportDocument.Load(Server.MapPath(@"~/Reports1/rpt_mm_TDirectSale_PackingList.rpt"));
                if (objWS_Report.Direct_Sale(Session, this, myReportDocument,
                (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale,
                Convert.ToInt32(ViewState["DirectSaleID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), Convert.ToInt32(hdfBillingBranchID.Value), false, 2, 0) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    return;
                }
                objWS_Report.Dispose();
            }
            else if (cmbReportTypeCertificate_Bottom.SelectedValue == "2") //Certificate of Origin
            {
                ReportDocument myReportDocument = new ReportDocument();
                myReportDocument.Load(Server.MapPath(@"~/Reports1/rpt_mm_TDirectSale_CertificateofOrigin.rpt"));
                if (objWS_Report.Direct_Sale_Certificates(Session, this, myReportDocument,
                (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale,
                Convert.ToInt32(ViewState["DirectSaleID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), Convert.ToInt32(hdfBillingBranchID.Value), false, 2, Convert.ToInt32(cmbReportTypeCertificate_Bottom.SelectedValue)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    return;
                }
                objWS_Report.Dispose();

            }
            else if (cmbReportTypeCertificate_Bottom.SelectedValue == "3") //Certificate of Analysis of Premium
            {
                ReportDocument myReportDocument = new ReportDocument();
                myReportDocument.Load(Server.MapPath(@"~/Reports1/rpt_mm_TDirectSale_CertificateofAnalysis_Premium.rpt"));
                if (objWS_Report.Direct_Sale_Certificates(Session, this, myReportDocument,
                (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale,
                Convert.ToInt32(ViewState["DirectSaleID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), Convert.ToInt32(hdfBillingBranchID.Value), false, 2, Convert.ToInt32(cmbReportTypeCertificate_Bottom.SelectedValue)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    return;
                }
                objWS_Report.Dispose();

            }
            else if (cmbReportTypeCertificate_Bottom.SelectedValue == "4") //Certificate of Analysis of Tuff
            {
                ReportDocument myReportDocument = new ReportDocument();
                myReportDocument.Load(Server.MapPath(@"~/Reports1/rpt_mm_TDirectSale_CertificateofAnalysis_Tuff.rpt"));
                if (objWS_Report.Direct_Sale_Certificates(Session, this, myReportDocument,
                (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale,
                Convert.ToInt32(ViewState["DirectSaleID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), Convert.ToInt32(hdfBillingBranchID.Value), false, 2, Convert.ToInt32(cmbReportTypeCertificate_Bottom.SelectedValue)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    return;
                }
                objWS_Report.Dispose();

            }
            else if (cmbReportTypeCertificate_Bottom.SelectedValue == "5") //CertificateofConformation of Premium
            {
                ReportDocument myReportDocument = new ReportDocument();
                myReportDocument.Load(Server.MapPath(@"~/Reports1/rpt_mm_TDirectSale_CertificateOfConformity_Premium.rpt"));
                if (objWS_Report.Direct_Sale_Certificates(Session, this, myReportDocument,
                (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale,
                Convert.ToInt32(ViewState["DirectSaleID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), Convert.ToInt32(hdfBillingBranchID.Value), false, 2, Convert.ToInt32(cmbReportTypeCertificate_Bottom.SelectedValue)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    return;
                }
                objWS_Report.Dispose();

            }
            else if (cmbReportTypeCertificate_Bottom.SelectedValue == "6") //CertificateofConformation of Tuff
            {
                ReportDocument myReportDocument = new ReportDocument();
                myReportDocument.Load(Server.MapPath(@"~/Reports1/rpt_mm_TDirectSale_CertificateOfConformity_Tuff.rpt"));
                if (objWS_Report.Direct_Sale_Certificates(Session, this, myReportDocument,
                (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale,
                Convert.ToInt32(ViewState["DirectSaleID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), Convert.ToInt32(hdfBillingBranchID.Value), false, 2, Convert.ToInt32(cmbReportTypeCertificate_Bottom.SelectedValue)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    return;
                }
                objWS_Report.Dispose();

            }
            //else
            //{
            //    ajxmngr.Alert("Please Select Report Type For Print.");
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            //    return;
            //}



        }

        protected void btnExportGST_Click(object sender, EventArgs e)
        {
            try
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                int varErrorNumber = 0;

                if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true)
                {
                    varErrorNumber = BL_Common.Form_Common_Method.Insert_GSTAccountEffect(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale),
                                       ViewState["DirectSaleID"].ToString() == "" ? 0 : Convert.ToInt32(ViewState["DirectSaleID"]),
                                         ViewState["ModuleReferenceID"].ToString() == "" ? 0 : Convert.ToInt32(ViewState["ModuleReferenceID"]));

                    if (varErrorNumber == 0)
                    {
                        ajxmngr.Alert("GST has been added succesfully");
                    }
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }
    }
}
