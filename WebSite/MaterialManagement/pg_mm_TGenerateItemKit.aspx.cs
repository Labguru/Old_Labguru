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


namespace DentaSoft.MaterialManagement
{
    public partial class pg_mm_TGenerateItemKit : System.Web.UI.Page
    {
        //*** Replace MM_TDirectSaleDetail With the your table name
        //*** Replace WS_MaterialManagement With Your Module Name
        //*** Add Form related Message In Table.

        #region Varibles_Declaration

        const byte pconstDataSet_Table_MM_TGenerateItemKit = 0;
        const byte pconstDataSet_Table_MM_TGenerateItemKitDetail = 0;
        const byte pconstDataSet_Table_Invoice_TCD_Information = 0;
        const byte pconstDataSet_Table_Invoice_Slab_Information = 1;
        const byte pconstDataSet_Table_Invoice_OtherTCD_Information = 2;

        //*** Changes required if module is different
        WS_DentaSoft.WS_MaterialManagement objWS_MaterialManagement;
        WS_DentaSoft.WS_Admin objWS_Admin;
        WS_DentaSoft.WS_Common objWS_Common;
        WS_DentaSoft.WS_General objWS_General;
        WS_DentaSoft.WS_Reports objWS_Report;
        WS_DentaSoft.WS_Finance objWS_Finance;
        int pvarDataSet_RowCounter;

        const string pconst_grdItemInformation_Edit = "Edit";
        const string pconst_grdItemInformation_Delete = "Delete";
        const string pconst_grdItemInformation_GenerateItemKitdetailID = "GenerateItemKitdetailID";
        const string pconst_grdItemInformation_ReferenceID = "ReferenceID";
        const string pconst_grdItemInformation_GenerateItemKitID = "GenerateItemKitID";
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
        const string pconst_grdItemInformation_DecimalAllowed = "DecimalAllowed";
        const string pconst_grdItemInformation_Units = "Units#";
        const string pconst_grdItemInformation_Rate = "Rate";
        const string pconst_grdItemInformation_Amount = "Amount";
        const string pconst_grdItemInformation_Isreturned = "Isreturned";

        //New Changes As per Shelves Inventory on 17.10.2018 By Vivek
        const string pconst_grdItemInformation_ShelvesID = "ShelvesID";
        const string pconst_grdItemInformation_ShelvesCode = "ShelvesCode";
        const string pconst_grdItemInformation_Shelves = "Shelves";
        const string pconst_grdItemInformation_BarcodeshelvesID = "BarcodeshelvesID";



        const string pconst_grdItemInformation_EmployeeID = "EmployeeID";
        const string pconst_grdItemInformation_EmployeeCode = "EmployeeCode";
        const string pconst_grdItemInformation_Employee = "Employee";
        const string pconst_grdItemInformation_Remark = "Remark";
        const string pconst_grdItemInformation_Createdby = "Createdby";
        const string pconst_grdItemInformation_CreationDate = "CreationDate";
        const string pconst_grdItemInformation_ModifyBy = "ModifyBy";
        const string pconst_grdItemInformation_ModificationDate = "ModificationDate";
        const string pconst_grdItemInformation_ProductStructerDetailWise = "ProductStructerDetailWise";
        const string pconst_grdItemInformation_ConsumedUnits = "ConsumedUnits";
        const string pconst_grdItemInformation_ConsumableUnits = "ConsumableUnits";
        const string pconst_grdItemInformation_TransactionDate1 = "TransactionDate1";

        const int pconst_grdItemInformation_ColIndex_Edit = 0;
        const int pconst_grdItemInformation_ColIndex_Delete = 1;
        const int pconst_grdItemInformation_ColIndex_SerialNo = 2;
        const int pconst_grdItemInformation_ColIndex_GenerateItemKitdetailID = 3;
        const int pconst_grdItemInformation_ColIndex_ReferenceID = 4;
        const int pconst_grdItemInformation_ColIndex_GenerateItemKitID = 5;
        const int pconst_grdItemInformation_ColIndex_BarcodeID = 6;
        const int pconst_grdItemInformation_ColIndex_BarcodeNo = 7;
        const int pconst_grdItemInformation_ColIndex_BarcodeDetailID = 8;
        const int pconst_grdItemInformation_ColIndex_ItemID = 9;
        const int pconst_grdItemInformation_ColIndex_ItemCode = 10;
        const int pconst_grdItemInformation_ColIndex_Item = 11;
        const int pconst_grdItemInformation_ColIndex_UOMID = 12;
        const int pconst_grdItemInformation_ColIndex_UOMCode = 13;
        const int pconst_grdItemInformation_ColIndex_UOM = 14;
        const int pconst_grdItemInformation_ColIndex_DecimalAllowed = 15;
        const int pconst_grdItemInformation_ColIndex_ConsumableUnits = 16;
        const int pconst_grdItemInformation_ColIndex_Units = 17;
        const int pconst_grdItemInformation_ColIndex_Rate = 18;

        const int pconst_grdItemInformation_ColIndex_Amount = 19;
        const int pconst_grdItemInformation_ColIndex_Isreturned = 20;

        //New Changes As per Shelves Inventory on 17.10.2018 By Vivek
        const int pconst_grdItemInformation_ColIndex_ShelvesID = 21;
        const int pconst_grdItemInformation_ColIndex_ShelvesCode = 22;
        const int pconst_grdItemInformation_ColIndex_Shelves = 23;
        const int pconst_grdItemInformation_ColIndex_BarcodeshelvesID = 24;

        const int pconst_grdItemInformation_ColIndex_EmployeeID = 25;
        const int pconst_grdItemInformation_ColIndex_EmployeeCode = 26;
        const int pconst_grdItemInformation_ColIndex_Employee = 27;
        const int pconst_grdItemInformation_ColIndex_Remark = 28;
        const int pconst_grdItemInformation_ColIndex_Createdby = 29;
        const int pconst_grdItemInformation_ColIndex_CreationDate = 30;
        const int pconst_grdItemInformation_ColIndex_ModifyBy = 31;
        const int pconst_grdItemInformation_ColIndex_ModificationDate = 32;
        const int pconst_grdItemInformation_ColIndex_ConsumedUnits = 33;
        const int pconst_grdItemInformation_ColIndex_ConsumptionReturn = 34;
        const int pconst_grdItemInformation_ColIndex_TransactionDate1 = 35;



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

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button(((ViewState["MM_GenerateItemKit_Dataset"] as DataSet) == null ? null : (ViewState["MM_GenerateItemKit_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TGenerateItemKit]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
                BL_Common.Form_Common_Method.Set_Navigate_Button(((ViewState["MM_GenerateItemKit_Dataset"] as DataSet) == null ? null : (ViewState["MM_GenerateItemKit_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TGenerateItemKit]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton_Top);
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
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["MM_TGenerateItemKit_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["MM_TGenerateItemKit_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton, true);
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["MM_TGenerateItemKit_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["MM_TGenerateItemKit_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton_Top, true);
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton, (ViewState["MM_TGenerateItemKit_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton_Top, (ViewState["MM_TGenerateItemKit_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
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
            Sql_MyDataSet = (DataSet)ViewState["MM_GenerateItemKit_Dataset"];

            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["MM_TGenerateItemKit_Detail"];
            pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

            DateTime varEffectiveFrom;
            DateTime varEffectiveTo;

            try
            {
                //  Repeated as Change Vivek 14.09.2018\\
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdItemInformation, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["MM_TGenerateItemKit_Detail"] as DataSet).Tables[0], pconst_grdItemInformation_ColIndex_GenerateItemKitdetailID, pconst_grdItemInformation_ColIndex_Delete, false, pconst_grdItemInformation_ColIndex_BarcodeID, pconst_grdItemInformation_ColIndex_BarcodeNo, pconst_grdItemInformation_ColIndex_BarcodeDetailID, pconst_grdItemInformation_ColIndex_ShelvesID) == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Delete)
                {
                    if (Convert.ToByte(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[(int)ViewState["DataSet_RowCounter"]]["StatusID"]) != Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh))
                    {
                        ajxmngr.Alert((ViewState["MM_TGenerateItemKit_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }

                if ((ViewState["MM_TGenerateItemKit_Detail"] as DataSet).Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < (ViewState["MM_TGenerateItemKit_Detail"] as DataSet).Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToBoolean((ViewState["MM_TGenerateItemKit_Detail"] as DataSet).Tables[0].Rows[i]["Delete"]) == false)
                        {
                            DateTime varImpressionDate = Convert.ToDateTime((ViewState["MM_TGenerateItemKit_Detail"] as DataSet).Tables[0].Rows[i]["Transactiondate1"]);
                            string varImpNo = (ViewState["MM_TGenerateItemKit_Detail"] as DataSet).Tables[0].Rows[i]["BarcodeNo"].ToString();


                            //var time = DateTime.Now.ToString("hh:mm:ss tt");
                            //var varkk = Convert.ToDateTime(dtpTransactionDate.SelectedDate).ToString("dd/MM/yyyy");
                            //var myDate = varkk + " " + time;

                            DateTime vartime = Convert.ToDateTime(DateTime.Now.ToString("hh:mm:ss tt"));
                            DateTime vardate = Convert.ToDateTime(dtpTransactionDate.SelectedDate);
                            DateTime myDate = new DateTime(vardate.Year, vardate.Month, vardate.Day, vartime.Hour, vartime.Minute, vartime.Second);

                            if (myDate < varImpressionDate)
                            {
                                ajxmngr.Alert("Transaction date can not be less than Barcode Creation Date" + "(" + varImpressionDate.ToShortDateString() + ")" + " for Item Barcode " + varImpNo);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                    }
                }

                if (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Save || enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize)
                {
                    varEffectiveFrom = Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text));
                    varEffectiveTo = Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text));

                    if (BL_Common.Form_Common_Method.TransactionDate_Validation(Session, ajxmngr, lblTransactionDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(dtpTransactionDate.SelectedDate), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToInt32(cmbNumberingSystem.SelectedValue), varEffectiveFrom, varEffectiveTo) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpTransactionDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize ? true : false), false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["MM_TGenerateItemKit_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    byte varSituationID = (byte)BL_Common.Common.Enum_SituationID.None;
                    Page page = HttpContext.Current.CurrentHandler as Page;

                    DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGenerateItemKit)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGenerateItemKit)] as DataSet);

                    if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Material_Management), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGenerateItemKit), Convert.ToInt32(ViewState["GenerateItemKitID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), varSituationID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {

                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGenerateItemKit)] = SQL_MyDataSet_MultiLanguage_Information;
                    if ((enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Save && cmbStatus.SelectedValue == Convert.ToString((byte)BL_Common.Common.Enum_Common_Status.Authorize) || cmbStatus.SelectedValue == Convert.ToString((byte)BL_Common.Common.Enum_Common_Status.ShortClose)) || enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize)
                    {
                        objWS_Finance = new WS_DentaSoft.WS_Finance();
                        if (objWS_Finance.Check_Accountdefination_GL(Convert.ToInt32(ViewState["ModuleReferenceID"]),
                            Convert.ToByte(objLogin_Information.LocalCurrencyID),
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
                    }

                    if (Convert.ToByte(cmbStatus.SelectedValue) != Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled))
                    {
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

                        if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["MM_TGenerateItemKit_Detail"] as DataSet).Tables[0], pconst_grdItemInformation_ItemCode, pconst_grdItemInformation_Delete, false) == false)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                        //if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdItemInformation, (ViewState["MM_TGenerateItemKit_Detail"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdItemInformation_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdItemInformation_ColIndex_ItemID, pconst_grdItemInformation_ColIndex_Item, pconst_grdItemInformation_ColIndex_UOMID, pconst_grdItemInformation_ColIndex_BarcodeNo, pconst_grdItemInformation_ColIndex_Units) == false)
                        //{
                        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                        //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //}

                        if ((enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize) || (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Save && (Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize))))
                        {

                            byte varRetVal = 0;

                            varRetVal = objWS_MaterialManagement.MM_TGenerateItemKit_SavingValidations(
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
                            varRetVal = objWS_Common.Saving_Validation(BL_Common.Common.Enum_GridType.EditDelete, BL_Common.Common.Enum_SoftwareSubComponent.MM_TGenerateItemKit, (ViewState["MM_TGenerateItemKit_Detail"] as DataSet).Tables[pconstDataSet_Table_MM_TGenerateItemKitDetail], false,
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
                                object var;
                                var = SQL_MyDataSet_Detail_Information.Tables[0].Compute("sum(Units)", "Delete = false and BarcodeNo = '" + dt.Rows[i]["BarcodeNo"] + "'and BarcodeshelvesID = " + dt.Rows[i]["BarcodeshelvesID"] + "");
                                if (var is DBNull == false)
                                {
                                    //New Changes As per Shelves Inventory on 17.10.2018 By Vivek
                                    varReturnValue = 0;
                                    varReturnValue = objWS_MaterialManagement.MM_TGenerateItemKit_SavingValidations_Detail(
                                       0,
                                       objLogin_Information.LoginReferenceID, objLogin_Information.NullDate,
                                        // 0, 0, //Commented by srinivas
                                        0, Convert.ToInt32(dt.Rows[i][pconst_grdItemInformation_BarcodeDetailID]),//Srinivas
                                        Convert.ToString(dt.Rows[i][pconst_grdItemInformation_BarcodeNo]), 0,
                                        0, Convert.ToInt32(dt.Rows[i][pconst_grdItemInformation_ShelvesID].ToString() == "" ? "0" : dt.Rows[i][pconst_grdItemInformation_ShelvesID]),
                                        Convert.ToInt32(dt.Rows[i][pconst_grdItemInformation_BarcodeshelvesID].ToString() == "" ? "0" : dt.Rows[i][pconst_grdItemInformation_BarcodeshelvesID])
                                        );

                                    if (varReturnValue == 0 || (Convert.ToDecimal(var) > varReturnValue && varReturnValue != 0))
                                    {
                                        //ajxmngr.Alert("Not enough units to Sale");
                                        ajxmngr.Alert("Not enough units to Generate Item Kit");
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_Units, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                }
                            }
                        }
                        if ((enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Save && (Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse))))
                        {
                            //byte varRetVal = 0;
                            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                            decimal varReturnValue = 0;
                            varReturnValue = 0;
                            varReturnValue = objWS_MaterialManagement.MM_TGenerateItemKit_SavingValidations_Detail(
                               0,
                               objLogin_Information.LoginReferenceID, objLogin_Information.NullDate,
                                0, 0,
                                Convert.ToString(txtKitBarcodeNo.Text.Trim()), 0,
                                1, 0, 0);

                            if (varReturnValue == 1)
                            {
                                //ajxmngr.Alert("Not enough units to Sale");
                                ajxmngr.Alert("Reference Of This Record Exists, Can Not Reverse.");
                                //BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_Units, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                            //DataTable dt;
                            //string[] arr = new string[1];
                            //arr[0] = "BarcodeNo";
                            //dt = SQL_MyDataSet_Detail_Information.Tables[0].DefaultView.ToTable(true, arr);
                            //for (int i = 0; i < dt.Rows.Count; i++)
                            //{
                            //    object var;
                            //    var = SQL_MyDataSet_Detail_Information.Tables[0].Compute("sum(Units)", "Delete = false and BarcodeNo = '" + dt.Rows[i]["BarcodeNo"] + "'");
                            //    if (var is DBNull == false)
                            //    {
                            //        varReturnValue = 0;
                            //        varReturnValue = objWS_MaterialManagement.MM_TGenerateItemKit_SavingValidations_Detail(
                            //           0,
                            //           objLogin_Information.LoginReferenceID, objLogin_Information.NullDate,
                            //            0, 0,
                            //            Convert.ToString(dt.Rows[i][pconst_grdItemInformation_BarcodeNo]), 0,
                            //            1, 0, 0);

                            //        if (varReturnValue == 1)
                            //        {
                            //            //ajxmngr.Alert("Not enough units to Sale");
                            //            ajxmngr.Alert("Reference Of This Record Exists, Can Not Reverse.");
                            //            //BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_Units, true);
                            //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            //        }
                            //    }
                            //}
                        }
                    }
                }
                objWS_Common.Dispose();
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                objWS_MaterialManagement.Dispose();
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
                int varGenerateItemKitDetailID,
                int varReferenceID,
                int varGenerateItemKitlID,
                bool varFromClearScreen
            )
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdItemInformation);
                if (varGenerateItemKitlID == 0 && varFromClearScreen == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdItemInformation);
                    ViewState["MM_TGenerateItemKit_Detail"] = SQL_MyDataSet_Detail_Information;
                    ViewState["MM_TGenerateItemKit_Detail"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else
                {
                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

                    SQL_MyDataSet_Detail_Information = objWS_MaterialManagement.MM_TGenerateItemKit_Search_Detail_Information(varGenerateItemKitDetailID, varReferenceID, varGenerateItemKitlID);

                    ViewState["MM_TGenerateItemKit_Detail"] = SQL_MyDataSet_Detail_Information.Copy();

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
                ViewState["MM_TGenerateItemKit_Detail"] = SQL_My_DataSet;
                grdItemInformation.DataSource = (DataSet)ViewState["MM_TGenerateItemKit_Detail"];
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
               int varGenerateItemKitDetailID,
                int varReferenceID,
                int varGenerateItemKitlID,
                bool varFromClearScreen
           )
        {
            try
            {
                if (Search_Detail_Information(varGenerateItemKitDetailID, varReferenceID, varGenerateItemKitlID, varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdItemInformation.DataSource = (DataSet)ViewState["MM_TGenerateItemKit_Detail"];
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
                Sql_MyDataSet = (ViewState["MM_GenerateItemKit_Dataset"] as DataSet);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes

                ViewState["GenerateItemKitID"] = (ViewState["MM_GenerateItemKit_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["GenerateItemKitID"].ToString();
                ViewState["ModuleReferenceID"] = (ViewState["MM_GenerateItemKit_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();
                hdfModuleID.Value = (ViewState["MM_GenerateItemKit_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["GenerateItemKitID"].ToString();
                cmbStatus.SelectedValue = (ViewState["MM_GenerateItemKit_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["StatusID"].ToString();

                hdfOrganizationUnitID.Value = (ViewState["MM_GenerateItemKit_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                txtOrganizationUnitCode.Text = (ViewState["MM_GenerateItemKit_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"].ToString();
                txtOrganizationUnitDescription.Text = (ViewState["MM_GenerateItemKit_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["OrganizationUnit"].ToString();
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnitCode.Enabled = false;
                cmbNumberingSystem.Items.Clear();

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGenerateItemKit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);

                cmbNumberingSystem.SelectedValue = (ViewState["MM_GenerateItemKit_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["NumberingsystemID"].ToString();
                txtNumberingSystem.Text = (ViewState["MM_GenerateItemKit_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["Numberingsystem"].ToString();
                cmbNumberingSystem.Enabled = false;
                Set_Numbering_System_ViewState();

                txtTransactionnumber.Text = (ViewState["MM_GenerateItemKit_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["Transactionnumber"].ToString();


                txtReversalNumber.Text = (ViewState["MM_GenerateItemKit_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["ReversalTransactionNumber"].ToString();

                if (((ViewState["MM_GenerateItemKit_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"]) == DBNull.Value)
                {
                    txtReversalDate.Text = "";
                }
                else
                {
                    txtReversalDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime((ViewState["MM_GenerateItemKit_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"]).ToShortDateString());
                }

                txtReversalRemark.Text = (ViewState["MM_GenerateItemKit_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["ReversalRemark"].ToString();

                ViewState["ConfirmationPostBack_GetDetail"] = false;

                txtRemark.Text = (ViewState["MM_GenerateItemKit_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["Remark"].ToString();
                //txtReferenceNumber.Text = (ViewState["MM_GenerateItemKit_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"].ToString();

                dtpTransactionDate.SelectedDate = Convert.ToDateTime((ViewState["MM_GenerateItemKit_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["Transactiondate"]);
                dtpEntryDate.SelectedDate = Convert.ToDateTime((ViewState["MM_GenerateItemKit_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["EntryDate"]);
                //<<rupesh
                dtpOperationalDate_Top.Value = Convert.ToDateTime((ViewState["MM_GenerateItemKit_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["Transactiondate"]).ToString();
                dtpOperationalDate.Value = Convert.ToDateTime((ViewState["MM_GenerateItemKit_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["Transactiondate"]).ToString();
                //>>
                hdfCustomerID.Value = (ViewState["MM_GenerateItemKit_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["CustomerID"].ToString();
                txtCustomerCode.Text = (ViewState["MM_GenerateItemKit_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["CustomerCode"].ToString();
                txtCustomer.Text = (ViewState["MM_GenerateItemKit_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["Customer"].ToString();
                hdfBillingBranchID.Value = (ViewState["MM_GenerateItemKit_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["CustomerBranchID"].ToString();
                txtBillingBranchCode.Text = (ViewState["MM_GenerateItemKit_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["CustomerBranchCode"].ToString();
                txtBillingBranch.Text = (ViewState["MM_GenerateItemKit_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["CustomerBranch"].ToString();
                hdfPayTermID.Value = (ViewState["MM_GenerateItemKit_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["PayTermID"].ToString();
                txtPayTermCode.Text = (ViewState["MM_GenerateItemKit_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["PayTermCode"].ToString();
                txtPayTerm.Text = (ViewState["MM_GenerateItemKit_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["PayTerm"].ToString();
                hdfGroupTCDID.Value = (ViewState["MM_GenerateItemKit_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["GroupTCDID"].ToString();
                txtGroupTCDCode.Text = (ViewState["MM_GenerateItemKit_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["GroupTCDCode"].ToString();
                txtGroupTCD.Text = (ViewState["MM_GenerateItemKit_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["GroupTCD"].ToString();
                txtGrossAmount.Text = (ViewState["MM_GenerateItemKit_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["BaseAmount"].ToString();
                txtTCDAmount.Text = (ViewState["MM_GenerateItemKit_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["TaxChargesAmount"].ToString();
                txtDiscount.Text = (ViewState["MM_GenerateItemKit_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["DiscountAmount"].ToString();
                txtNetAmount.Text = (ViewState["MM_GenerateItemKit_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["NetAmount"].ToString();
                txtKitBarcodeNo.Text = (ViewState["MM_GenerateItemKit_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["Barcodenumber"].ToString();
                cmbKitName.SelectedValue = (ViewState["MM_GenerateItemKit_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["KitID"].ToString();
                //  cmbCurrency.SelectedValue = (ViewState["MM_GenerateItemKit_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["CurrencyID"].ToString();
                // cmbCurrency.Enabled = false;
                //if (Convert.ToByte(cmbCurrency.SelectedValue) == objLogin_Information.LocalCurrencyID)
                //{
                //    txtExchangeRate.ReadOnly = true;
                //}
                //else
                //{
                //    txtExchangeRate.ReadOnly = false;
                //}
                //txtExchangeRate.Text = (ViewState["MM_GenerateItemKit_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["ExchangeRate"].ToString();
                hdfEmplyeeID.Value = (ViewState["MM_GenerateItemKit_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["EmployeeID"].ToString();
                txtEmployeeCode.Text = (ViewState["MM_GenerateItemKit_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["EmployeeCode"].ToString();
                txtEmployee.Text = (ViewState["MM_GenerateItemKit_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["Employee"].ToString();



                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());

                ViewState["StatusID"] = Convert.ToByte(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["StatusID"]);
                Set_Grid_Value_From_DataSet(0, Convert.ToInt32(ViewState["ModuleReferenceID"]), Convert.ToInt32(ViewState["GenerateItemKitID"]), false);
                ViewState["Set_Edit_Delete_Column"] = true;

                Set_Numbering_System_ViewState();
                cmbNumberingSystem.Enabled = false;


                if (Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value) != 0)
                {
                    Set_Grid_Value_From_DataSet_Invoice_TCD(true, false);
                }
                else
                {
                    Set_Grid_Value_From_DataSet_Invoice_TCD(false, true);
                }

                ActivateRelatedButtons();
                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblAuthorizedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["AuthorizedBy"].ToString();
                lblAuthorizationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["AuthorizationDate"].ToString());
                //lblShortCloseBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["ShortCloseBy"].ToString();
                //lblShortCloseDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["ShortCloseDate"].ToString());

                txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows.Count.ToString());
                txtRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows.Count.ToString());
                Set_Button_Disable(Convert.ToInt32(cmbStatus.SelectedValue == "" ? "0" : cmbStatus.SelectedValue));

                if (Convert.ToByte(cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.Authorize)
                {
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ConsumptionReturn].Visible = false;
                }
                else
                {
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ConsumptionReturn].Visible = false;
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
            try
            {
                Sql_MyDataSet = (ViewState["MM_GenerateItemKit_Dataset"] as DataSet);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["StatusID"] = cmbStatus.SelectedValue.ToString();
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["Transactionnumber"] = txtTransactionnumber.Text.Trim();
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["Transactiondate"] = Convert.ToDateTime(dtpTransactionDate.SelectedDate);
                //Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"] = txtReferenceNumber.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"] = Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"] = txtOrganizationUnitCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["OrganizationUnit"] = txtOrganizationUnitDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["ReversalTransactionNumber"] = txtReversalNumber.Text.Trim();
                if (txtReversalDate.Text == "")
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtReversalDate.Text);
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["ReversalRemark"] = txtReversalRemark.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["CustomerID"] = hdfCustomerID.Value == "" ? "0" : hdfCustomerID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["CustomerCode"] = txtCustomerCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["Customer"] = txtCustomer.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["CustomerBranchID"] = hdfBillingBranchID.Value == "" ? "0" : hdfBillingBranchID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["CustomerBranchCode"] = txtBillingBranchCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["CustomerBranch"] = txtBillingBranch.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["PayTermID"] = hdfPayTermID.Value == "" ? "0" : hdfPayTermID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["PayTermCode"] = txtPayTermCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["PayTerm"] = txtPayTerm.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["GroupTCDID"] = hdfGroupTCDID.Value == "" ? "0" : hdfGroupTCDID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["GroupTCDCode"] = txtGroupTCDCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["GroupTCD"] = txtGroupTCD.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["BaseAmount"] = txtGrossAmount.Text.Trim() == "" ? "0" : txtGrossAmount.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["TaxChargesAmount"] = txtTCDAmount.Text.Trim() == "" ? "0" : txtTCDAmount.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["DiscountAmount"] = txtDiscount.Text == "" ? "0" : txtDiscount.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["NetAmount"] = txtNetAmount.Text == "" ? "0" : txtNetAmount.Text.Trim();
                //Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["CurrencyID"] = cmbCurrency.SelectedValue;

                //Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["ExchangeRate"] = txtExchangeRate.Text == "" ? "0" : txtExchangeRate.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["EmployeeID"] = hdfEmplyeeID.Value == "" ? "0" : hdfEmplyeeID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["EmployeeCode"] = txtEmployeeCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["Employee"] = txtEmployee.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemark.Text.Trim();
                Sql_MyDataSet.AcceptChanges();

                ViewState["MM_GenerateItemKit_Dataset"] = Sql_MyDataSet;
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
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
                txtKitBarcodeNo.Text = "";
                ViewState["StatusID"] = 0;
                ViewState["GenerateItemKitID"] = 0;
                ViewState["ModuleReferenceID"] = objLogin_Information.LoginReferenceID;
                ViewState["ConfirmationPostBack_GetDetail"] = false;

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

                cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtTransactionnumber.Text = "";

                dtpTransactionDate.SelectedDate = null;
                dtpEntryDate.SelectedDate = null;

                Set_Button_Disable(Convert.ToInt32(cmbStatus.SelectedValue == "" ? "0" : cmbStatus.SelectedValue));

                hdfEmplyeeID.Value = "";
                txtEmployeeCode.Text = "";
                txtEmployee.Text = "";
                ViewState["AutomaticNumberingSystem"] = true;
                lblTransactionNumber.Font.Bold = true;
                lblTransactionNumber.Font.Italic = true;
                rqfvTransactionnumber.Enabled = true;
                dtpEntryDate.SelectedDate = null;
                dtpTransactionDate.SelectedDate = null;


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
                cmbKitName.SelectedValue = "0";
                cmbKitName.Text = "";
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

                hdfPayTermID.Value = "";
                txtPayTermCode.Text = "";
                txtPayTerm.Text = "";

                hdfGroupTCDID.Value = "";
                txtGroupTCDCode.Text = "";
                txtGroupTCD.Text = "";

                txtGrossAmount.Text = "";
                txtTCDAmount.Text = "";
                txtDiscount.Text = "";
                txtAdjustmentAmount.Text = "";
                txtNetAmount.Text = "";
                // txtExchangeRate.Text = "";
                // txtExchangeRate.ReadOnly = false;

                txtOutStandingDueAmount.Text = "";
                //  cmbCurrency.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                // cmbCurrency.Enabled = true;

                //Reference Controls 
                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                ActivateRelatedButtons();
                Session["MM_GenerateItemKit_DataAdapter"] = null;
                ViewState["MM_GenerateItemKit_Dataset"] = null;
                Session[BL_Common.Common.Const_ItemAttribute_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGenerateItemKit)] = null;

                ViewState["GenerateItemKit_Detail_SerialNo"] = 0;
                ViewState["Set_Edit_Delete_Column"] = true;

                Set_Grid_Value_From_DataSet(0, Convert.ToInt32(ViewState["ModuleReferenceID"]), Convert.ToInt32(ViewState["GenerateItemKitID"]), false);
                Set_Grid_Value_From_DataSet_Invoice_TCD(false, true);
                Set_Focus_To_Next_Control(txtOrganizationUnitCode);

                BL_Common.Grid_Common_Function.Clear_Grid(grdItemInformation);
                (ViewState["MM_TGenerateItemKit_Detail"] as DataSet).Tables[0].Rows.Clear();
                grdItemInformation.DataSource = ViewState["MM_TGenerateItemKit_Detail"] as DataSet;
                grdItemInformation.DataBind();

                hdfSoftwareSubComponentID.Value = "";
                hdfModuleID.Value = "";
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGenerateItemKit)] = null;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ConsumptionReturn].Visible = false;
                txtFromTransactionNumber.Text = "";
                txtToTransactionNumber.Text = "";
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

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGenerateItemKit), objLogin_Information.LoginLanguageID, true);
            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
        }
        #endregion

        #region Set_MultiLanguage_Attribute
        //protected void Set_MultiLanguage_Attribute()
        //{
        //    // " + ViewState["grdSupplierItemInformation_ItemsCount"].ToString() + ", false, " + grdItemInformation.ID + ")");
        //    btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGenerateItemKit) + ",'" + ViewState["GenerateItemKitID"].ToString() + "','" + ViewState["ModuleReferenceID"] + "',0,true,0)");
        //    //btnLanguage_Top.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGenerateItemKit) + ",'" + ViewState["GenerateItemKitID"].ToString() + "','" + ViewState["ModuleReferenceID"] + "',0,true,0)");
        //}

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            //ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Material_Management) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGenerateItemKit) + ",'" + ViewState["GenerateItemKitID"].ToString() + "','" + ViewState["ModuleReferenceID"] + "',0,true,0)", true);
            ScriptManager.RegisterStartupScript(page, page.GetType(), "MultiLanguageWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Material_Management) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGenerateItemKit) + ",'" + ViewState["GenerateItemKitID"].ToString() + "','" + ViewState["ModuleReferenceID"] + "',0,true,0)", true);
        }

        #endregion

        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TGenerateItemKit, txtTransactionnumber, txtTransactionnumber.ID, imgbtnTransactionnumber.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnitCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtGroupTCDCode, txtGroupTCDCode.ID, imgbtnGroupTCD.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MPayTerm, txtPayTermCode, txtPayTermCode.ID, imgbtnPayTerm.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode, txtCustomerCode.ID, imgbtnCustomer.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtBillingBranchCode, txtBillingBranchCode.ID, imgbtnBillingBranchCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtNumberingSystem, txtNumberingSystem.ID, "NOBUTTON", "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGenerateItemKit);
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployeeCode, txtEmployeeCode.ID, imgbtnDeliveryBoyEMP.ID, "", 0, "");
        }

        #endregion

        #region Insert_Record

        private int Insert_Record(bool varFromAuthorized, out string varItemRequestTransactionNumber, out string varBarcodeNumber)
        {
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            varItemRequestTransactionNumber = "";
            int varGenerateItemKitlID = 0;
            int varItemRequestReferenceID = 0;
            int varError_Number = 0;
            varBarcodeNumber = "";

            try
            {

                varError_Number = objWS_MaterialManagement.MM_TGenerateItemKit_Insert(
                                        Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                                        Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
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
                                        Convert.ToByte(objLogin_Information.LocalCurrencyID),
                                        Convert.ToDecimal(1),
                                        Convert.ToInt32(hdfEmplyeeID.Value == "" ? "0" : hdfEmplyeeID.Value),
                                        Convert.ToDecimal(txtGrossAmount.Text == "" ? "0" : txtGrossAmount.Text),
                                        Convert.ToDecimal(txtTCDAmount.Text == "" ? "0" : txtTCDAmount.Text),
                                        Convert.ToDecimal(txtDiscount.Text == "" ? "0" : txtDiscount.Text),
                                        Convert.ToDecimal(txtNetAmount.Text == "" ? "0" : txtNetAmount.Text),

                                         txtRemark.Text.Trim(), txtReversalNumber.Text,
                                        Convert.ToDateTime(txtReversalDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtReversalDate.Text))), txtReversalRemark.Text,
                                         (bool)ViewState["AutomaticNumberingSystem"],
                                        out varItemRequestTransactionNumber,
                                        out varGenerateItemKitlID,
                                        out varItemRequestReferenceID,
                                        (ViewState["MM_TGenerateItemKit_Detail"] as DataSet), (ViewState["Common_Invoice_TCD_DataSet_GenerateItemKit"] as DataSet), varFromAuthorized, out varBarcodeNumber, Convert.ToInt32(cmbKitName.SelectedValue));


                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }

                    ViewState["FromAuthorized"] = varFromAuthorized;
                    ViewState["ItemRequestTransactionNumber"] = varItemRequestTransactionNumber;
                    ViewState["Search_From_TextChange"] = true;
                    txtTransactionnumber.Text = varItemRequestTransactionNumber;
                    btnSearch_Click(null, null);

                    if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                    {
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["ItemRequestTransactionNumber"] + " and Kit Barcode No. is " + varBarcodeNumber;
                    }
                    else
                    {
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["ItemRequestTransactionNumber"] + " and Kit Barcode No. is " + varBarcodeNumber;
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
            Sql_MyDataSet = (DataSet)ViewState["MM_GenerateItemKit_Dataset"];
            pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

            int varError_Number = 0;
            try
            {
                varError_Number = objWS_MaterialManagement.MM_TGenerateItemKit_Update(
                                            Convert.ToInt32(ViewState["GenerateItemKitID"]),
                                            Convert.ToInt32(ViewState["ModuleReferenceID"]),
                                            txtTransactionnumber.Text.Trim(),
                                            Convert.ToDateTime(dtpTransactionDate.SelectedDate),
                                            "",
                                            Convert.ToDateTime(dtpEntryDate.SelectedDate),
                                            Convert.ToInt32(hdfCustomerID.Value == "" ? "0" : hdfCustomerID.Value),
                                            Convert.ToInt32(hdfBillingBranchID.Value == "" ? "0" : hdfBillingBranchID.Value),
                                            Convert.ToInt32(hdfPayTermID.Value == "" ? "0" : hdfPayTermID.Value),
                                            Convert.ToInt32(hdfGroupTCDID.Value == "" ? "0" : hdfGroupTCDID.Value),
                                            Convert.ToByte(objLogin_Information.LocalCurrencyID),
                                            Convert.ToDecimal(1),
                                            Convert.ToInt32(hdfEmplyeeID.Value == "" ? "0" : hdfEmplyeeID.Value),
                                            Convert.ToDecimal(txtGrossAmount.Text == "" ? "0" : txtGrossAmount.Text),
                                            Convert.ToDecimal(txtTCDAmount.Text == "" ? "0" : txtTCDAmount.Text),
                                            Convert.ToDecimal(txtDiscount.Text == "" ? "0" : txtDiscount.Text),
                                            Convert.ToDecimal(txtNetAmount.Text == "" ? "0" : txtNetAmount.Text),
                                             txtRemark.Text.Trim(),
                                            (bool)ViewState["AutomaticNumberingSystem"],
                                            (ViewState["MM_TGenerateItemKit_Detail"] as DataSet), (ViewState["Common_Invoice_TCD_DataSet_GenerateItemKit"] as DataSet), varFromAuthorized, Convert.ToInt32(cmbKitName.SelectedValue));

                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    if (Update_Into_DataSet() == true)
                    {
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();
                        Session[BL_Common.Common.Const_ItemAttribute_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGenerateItemKit)] = null;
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

        #region Cancel_Record

        protected void Cancel_Record()
        {
            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGenerateItemKit, Convert.ToInt32(ViewState["GenerateItemKitID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["GenerateItemKitID"]), Convert.ToInt32(ViewState["ModuleReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ModuleReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled), 0, false, 0, null, null) == 0)
            {
                ViewState["StatusID"] = cmbStatus.SelectedValue;
                if (Update_Into_DataSet() == true)
                {
                    Set_Control_Value_From_DataSet();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelSuccessful]["Description"].ToString();
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                }
            }
            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelFail]["Description"].ToString());
            }
            Set_Operation_Button();
        }

        #endregion


        #region Activate_Related_Buttons

        private void ActivateRelatedButtons()
        {

            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                lnkbtnUploadDocument.Enabled = true;
                lnkbtnUploadDocument.Attributes.Add("OnClick", "Open_ScanDocument('" + Convert.ToInt32(ViewState["GenerateItemKitID"]) + "','" + Convert.ToInt32(ViewState["ModuleReferenceID"]) + "'," + (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGenerateItemKit + "," + 0 + ")");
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


                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                //Neha
                rw3.Visible = false;
                rw4.Visible = false;
                rw5.Visible = false;

                if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                {
                    ViewState["Set_Edit_Delete_Column"] = true;
                    ajxmngr.Alert("Generate Item Kit is available only for 'Organization Unit' Login");
                    lblMessage.Text = "Generate Item Kit is available only for 'Organization Unit' Login";
                    return;
                }

                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                try
                {
                    SQL_MyScreenInitialInformation_DataSet = objWS_MaterialManagement.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGenerateItemKit);
                    ViewState["MM_TGenerateItemKit_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;


                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["AutomaticNumberingSystem"] = false;

                    ViewState["StatusID"] = 0;
                    ViewState["GenerateItemKitID"] = 0;
                    ViewState["ModuleReferenceID"] = objLogin_Information.LoginReferenceID;
                    ViewState["All"] = true;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["GenerateItemKit_Detail_SerialNo"] = 0;
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    Fill_Combo();
                    Set_Value_To_DateTime_Controls();
                    Set_Default_Value_In_Controls();
                    Set_Atribute_For_Search_Component_And_Link_Window();


                    ActivateRelatedButtons();
                    grdInvoiceTCD.Columns[pconst_grdInvoiceTCD_ColIndex_TCD1].Visible = false;

                    Set_Grid_Value_From_DataSet_FirstTime();
                    Set_Operation_Button();
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ConsumptionReturn].Visible = false;
                    Set_Grid_Value_From_DataSet_Invoice_TCD(true, false);
                    ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;

                    //Neha
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbKitName, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID);
                    Page_Locking_Setup();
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
            Save();
        }


        protected void btnPrint_Click(object sender, EventArgs e)
        {
            objWS_Report = new WS_DentaSoft.WS_Reports();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            ReportDocument myReportDocument = new ReportDocument();
            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_mm_TGenerateItemKit.rpt"));
            //if (objWS_Report.Generate_Item_Kit(Session, this, myReportDocument,
            //(short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGenerateItemKit,
            //Convert.ToInt32(ViewState["GenerateItemKitID"]), 
            //Convert.ToInt32(ViewState["ModuleReferenceID"]), 
            //Convert.ToInt32(hdfBillingBranchID.Value)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            //{
            //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            //    return;
            //}
        }


        protected void lnkbtnPrintBarcode_click(object sender, EventArgs e)
        {
            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

            objWS_Report = new WS_DentaSoft.WS_Reports();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            ReportDocument myReportDocument = new ReportDocument();
            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_MM_PrintBarcodeForItem.rpt"));
            if (objWS_Report.Show_RPT_PP_GenerateBarcodeForItem(Session, this, myReportDocument,
                (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGenerateItemKit, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGenerateItemKit,
                Convert.ToInt32(ViewState["GenerateItemKitID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["GenerateItemKitID"]),
                Convert.ToInt32(ViewState["ModuleReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ModuleReferenceID"]), "", txtTransactionnumber.Text.Trim(),
                txtFromTransactionNumber.Text.Trim(), txtToTransactionNumber.Text.Trim()
                ) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                return;
            }
            objWS_Report.Dispose();
        }

        protected void btnPrintBarcodes_Click(object sender, EventArgs e)
        {
            if(txtFromTransactionNumber.Text.Trim()=="" || txtToTransactionNumber.Text.Trim() == "")
            {
                if (txtFromTransactionNumber.Text.Trim() == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtFromTransactionNumber);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtToTransactionNumber);
                }
                ajxmngr.Alert("From Transaction Number And To Transaction Number Both Are Compulsory");
                return;
            }
            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

            objWS_Report = new WS_DentaSoft.WS_Reports();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            ReportDocument myReportDocument = new ReportDocument();
            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_MM_PrintBarcodeForItem.rpt"));
            if (objWS_Report.Show_RPT_PP_GenerateBarcodeForItem(Session, this, myReportDocument,
                (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGenerateItemKit, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGenerateItemKit,
                Convert.ToInt32(ViewState["GenerateItemKitID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["GenerateItemKitID"]),
                Convert.ToInt32(ViewState["ModuleReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ModuleReferenceID"]), "", txtTransactionnumber.Text.Trim(),
                txtFromTransactionNumber.Text.Trim(), txtToTransactionNumber.Text.Trim()
                ) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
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
                    SearchResult = objWS_MaterialManagement.MM_TGenerateItemKit_Search(0, 0, 0, 0, txtTransactionnumber.Text.Trim(), objLogin_Information.NullDate, "", objLogin_Information.NullDate, 0, 0, 0, 0, 0, 0, 0, "", objLogin_Information.NullDate, "", "", "", out Sql_MyDataSet, out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {

                    SearchResult = objWS_MaterialManagement.MM_TGenerateItemKit_Search(
                                            Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                                            0,
                                            Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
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
                                            txtReversalNumber.Text, Convert.ToDateTime(txtReversalDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtReversalDate.Text))),
                                            txtReversalRemark.Text, txtRemark.Text.Trim(), txtKitBarcodeNo.Text.Trim(),
                                            out Sql_MyDataSet, out SQL_MyDataAdapter
                                            );

                }
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["MM_GenerateItemKit_Dataset"] = Sql_MyDataSet;
                    Session["MM_GenerateItemKit_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                    ViewState["ScreenInEditMode"] = true;



                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();

                    lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows.Count.ToString()) + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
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
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
        }

        protected void btnAuthorize_Click(object sender, EventArgs e)
        {
            //Common_Set_RecordStatus((short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGenerateItemKit, Convert.ToInt32(ViewState["GenerateItemKitID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), (short)objLogin_Information.LoginUserID, false, false);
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
                if (objWS_General.Update_Into_TCD_Detail_DataSet_New((ViewState["Common_Invoice_TCD_DataSet_GenerateItemKit"] as DataSet), grdInvoiceTCD, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, out SQL_MyDataSet_Detail_Information) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["Common_Invoice_TCD_DataSet_GenerateItemKit"] = SQL_MyDataSet_Detail_Information;
                    bool return_value = false;

                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

                    string varItemRequestTransactionNumber = "";
                    string varBarcodeNumber = "";
                    int varError_Number = 0;

                    try
                    {
                        #region NEW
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
                                        }
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                    }
                                    else
                                    {
                                        varError_Number = Insert_Record(false, out varItemRequestTransactionNumber, out varBarcodeNumber);
                                    }
                                }
                                break;
                            case (byte)BL_Common.Common.Enum_Common_Status.Authorize:
                                {
                                    Update_Record(true);
                                    if (varError_Number == 0)
                                    {
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedSuccessfully]["Description"].ToString();
                                    }
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedFailed]["Description"].ToString());
                                    }
                                }
                                break;
                            case (byte)BL_Common.Common.Enum_Common_Status.Canceled:
                                {
                                    Cancel_Record();
                                }
                                break;
                            case (byte)BL_Common.Common.Enum_Common_Status.Reverse:
                                {
                                    Reverse_Record();
                                }
                                break;
                        }
                        #endregion
                    }
                    catch (Exception ex)
                    {

                        ajxmngr.Alert(ex.Message);

                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    }
                    finally
                    {
                        objWS_MaterialManagement.Dispose();
                        objWS_General.Dispose();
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

        protected void btnSaveAndAuthorize_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {

                string varItemRequestTransactionNumber = "";
                string varBarcodeNumber = "";
                int varError_Number = 0;
                DataSet Sql_MyDataSet = new DataSet();
                Sql_MyDataSet = (DataSet)ViewState["MM_GenerateItemKit_Dataset"];

                try
                {
                    if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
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
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                    }
                                }
                                else
                                {
                                    varError_Number = Insert_Record(true, out varItemRequestTransactionNumber, out varBarcodeNumber);
                                    if (varError_Number == 0)
                                    {
                                        Clear_Page_Control(true);
                                        Set_Operation_Button();
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + varItemRequestTransactionNumber + " and Kit Barcode No. is " + varBarcodeNumber;

                                    }
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Fail]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                    }
                                }
                                break;
                            case (byte)BL_Common.Common.Enum_Common_Status.ShortClose:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ShortCloseCannotSaveandAuthorize]["Description"].ToString());
                                }
                                break;
                            case (byte)BL_Common.Common.Enum_Common_Status.Canceled:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelCannotSaveandAuthorize]["Description"].ToString());
                                }
                                break;
                        }
                    }

                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSaveAndAuthorize);
                }
                finally
                {
                    objWS_MaterialManagement.Dispose();
                }

            }
        }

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

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            try
            {
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["MM_GenerateItemKit_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);


                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        ViewState["MM_GenerateItemKit_Dataset"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows.Count)
                        {
                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                        }
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();

                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshSuccessful]["Description"].ToString();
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
                if (((varMoveToRecordCounter + 1) <= (ViewState["MM_GenerateItemKit_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TGenerateItemKit].Rows.Count) && ((varMoveToRecordCounter) >= 0))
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

        protected void ReferenceDocItemDetails_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdItemInformation.DataSource = (DataSet)ViewState["MM_TGenerateItemKit_Detail"];
            }
        }

        #region Grid ItemInformation
        protected void grdItemInformation_PreRender(object source, EventArgs e)
        {
            //if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true && (Convert.ToBoolean(ViewState["ConfirmationPostBack_GetDetail"]) == true))
            //{
            //    for (int i = 0; i < grdItemInformation.Items.Count; i++)
            //    {
            //        if (Convert.ToBoolean((ViewState["MM_TGenerateItemKit_Detail"] as DataSet).Tables[0].Rows[i][pconst_grdItemInformation_ProductStructerDetailWise]) == true)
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
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdItemInformation, (ViewState["MM_TGenerateItemKit_Detail"] as DataSet).Tables[pconstDataSet_Table_MM_TGenerateItemKitDetail], pconst_grdItemInformation_Edit, pconst_grdItemInformation_Delete, i);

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
                grdItemInformation.DataSource = (DataSet)ViewState["MM_TGenerateItemKit_Detail"];
            }
        }

        protected void grdItemInformation_CustomAggregate(object sender, GridCustomAggregateEventArgs e)
        {
            double varTotalNetAmount = 0;
            if ((ViewState["MM_TGenerateItemKit_Detail"] as DataSet).Tables[0].Rows.Count > 0)
            {
                foreach (DataRow row in (ViewState["MM_TGenerateItemKit_Detail"] as DataSet).Tables[0].Rows)
                {
                    if (Convert.ToBoolean(row[pconst_grdItemInformation_Delete]) == false)
                    {
                        varTotalNetAmount = varTotalNetAmount + Convert.ToDouble(row["Amount"]);
                    }
                }
                if (e.Column.UniqueName == pconst_grdItemInformation_Amount)
                {
                    e.Result = varTotalNetAmount.ToString();
                    txtGrossAmount.Text = varTotalNetAmount.ToString();
                    // txtNetAmount.Text = (varTotalNetAmount + (Convert.ToDouble(txtAdjustmentAmount.Text == "" ? "0" : txtAdjustmentAmount.Text))).ToString();
                    txtNetAmount.Text = (
                                    (
                                    Convert.ToDecimal(varTotalNetAmount) +
                                    Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text) +
                                    Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAdjustmentAmount.Text)
                                    ) +
                                     (
                                     Convert.ToDecimal(txtDiscount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscount.Text))
                                    ).ToString();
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

                (item[pconst_grdItemInformation_Isreturned].Controls[0] as CheckBox).Enabled = false;
                (item[pconst_grdItemInformation_Isreturned].Controls[0] as CheckBox).BorderStyle = BorderStyle.None;


                int varModuleDetailID = Convert.ToInt32((item[pconst_grdItemInformation_GenerateItemKitdetailID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdItemInformation_GenerateItemKitdetailID].Controls[0] as RadNumericTextBox).Text);


                (item[pconst_grdItemInformation_SerialNo].Controls[0] as TextBox).Text = (grdItemInformation.Items.Count + 1).ToString();
                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdItemInformation_BarcodeNo].Controls[0] as TextBox), (item[pconst_grdItemInformation_Remark].Controls[0] as TextBox));

                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, (item[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_Units, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdItemInformation_Rate, BL_Common.Common.Enum_TypeOfDecimalColumns.Rate);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdItemInformation_Amount, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);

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


                ((e.Item as GridEditableItem)[pconst_grdItemInformation_Units].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdItemInformation_Units].Controls[0] as TextBox).TextChanged += new EventHandler(txtUnits_TextChanged);


                //  ((e.Item as GridEditableItem)[pconst_grdItemInformation_Rate].Controls[0] as RadNumericTextBox).AutoPostBack = true;
                //   ((e.Item as GridEditableItem)[pconst_grdItemInformation_Rate].Controls[0] as RadNumericTextBox).TextChanged += new EventHandler(txtRate_TextChanged);

                BL_Common.Grid_Common_Function.Set_Grid_AttributeForCalculationOFAmount(Session, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, ((e.Item as GridEditableItem)[pconst_grdItemInformation_Units].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdItemInformation_Rate].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdItemInformation_Amount].Controls[0] as TextBox));

            }
        }


        protected void grdItemInformation_ItemCommand(object source, GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet = new DataSet();
            SQL_MyDataSet = (DataSet)ViewState["MM_GenerateItemKit_Dataset"];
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
                    BL_Common.Grid_Common_Function.Set_Serial_Number((ViewState["MM_TGenerateItemKit_Detail"] as DataSet).Tables[pconstDataSet_Table_MM_TGenerateItemKitDetail], pconst_grdItemInformation_Edit, pconst_grdItemInformation_Delete, pconst_grdItemInformation_SerialNo);
                }
                ViewState["Enable_Edit_Delete_Column"] = true;
                if (e.CommandName != RadGrid.PerformInsertCommandName)
                {
                    ViewState["GenerateItemKit_Detail_SerialNo"] = 0;
                }

            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                ViewState["MM_TGenerateItemKit_Detail"] = null;
                ViewState["MM_TGenerateItemKit_Detail"] = (ViewState["MM_TGenerateItemKit_Detail"] as DataSet).Copy();
                ViewState["GenerateItemKit_Detail_SerialNo"] = 0;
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
                        ajxmngr.Alert((ViewState["MM_TGenerateItemKit_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                        e.Canceled = true;


                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    }
                }

            }
            if ((e.CommandName == RadGrid.CancelCommandName) || (e.CommandName == RadGrid.InitInsertCommandName))
            {
                ViewState["GenerateItemKit_Detail_SerialNo"] = 0;
            }
            if ((e.CommandName == RadGrid.EditCommandName) || (e.CommandName == "RowClick"))
            {
                ViewState["Enable_Edit_Delete_Column"] = true;
                ViewState["GenerateItemKit_Detail_SerialNo"] = grdItemInformation.Items[e.Item.ItemIndex][pconst_grdItemInformation_SerialNo].Text;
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

                if (varColumnUniqueName == pconst_grdItemInformation_Units)
                {
                    ajxmngr.Alert("Please Provide Units");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_Units, false);
                }
                //if (varColumnUniqueName == pconst_grdItemInformation_Rate)
                //{
                //    ajxmngr.Alert("Please Provide Rate");
                //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_Rate, false);
                //}
                //if (varColumnUniqueName == pconst_grdItemInformation_Amount)
                //{
                //    ajxmngr.Alert("Please Provide Amount");
                //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_Rate, false);
                //}
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }

        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["MM_TGenerateItemKit_Detail"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TGenerateItemKitDetail].NewRow();
                    }
                    else
                    {
                        // DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TGenerateItemKitDetail].Rows[e.Item.ItemIndex];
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
                                DataSet_Row[pconst_grdItemInformation_GenerateItemKitdetailID] = 0;
                                DataSet_Row[pconst_grdItemInformation_SerialNo] = grdItemInformation.Items.Count + 1;
                                ViewState["GenerateItemKit_Detail_SerialNo"] = grdItemInformation.Items.Count + 1;
                                SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TGenerateItemKitDetail].Rows.Add(DataSet_Row);

                                ViewState["MM_TGenerateItemKit_Detail"] = SQL_MyDataSet_Detail_Information;
                                grdItemInformation.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TGenerateItemKitDetail].Rows.Count;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdItemInformation_Edit] = true;
                                ViewState["MM_TGenerateItemKit_Detail"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdItemInformation.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["MM_TGenerateItemKit_Detail"];
                    ViewState["Item_Deleted"] = !Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TGenerateItemKitDetail].Rows[e.Item.ItemIndex][pconst_grdItemInformation_Delete]);
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TGenerateItemKitDetail].Rows[e.Item.ItemIndex][pconst_grdItemInformation_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TGenerateItemKitDetail].Rows[e.Item.ItemIndex][pconst_grdItemInformation_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TGenerateItemKitDetail].Rows[e.Item.ItemIndex][pconst_grdItemInformation_Delete].ToString()));
                    ViewState["MM_TGenerateItemKit_Detail"] = SQL_MyDataSet_Detail_Information;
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
            ViewState["All"] = false;
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            if ((varGridEditableItem[pconst_grdItemInformation_BarcodeNo].Controls[0] as TextBox).Text == "")
            {
                ajxmngr.Alert("Please Scan Barcode first !");
                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varGridEditableItem.ItemIndex, pconst_grdItemInformation_BarcodeNo, false);
                return;
            }
            if (Convert.ToInt32((sender as TextBox).Text == "" ? "0" : (sender as TextBox).Text) != 0)
            {
                //New Changes As per Shelves Inventory on 17.10.2018 By Vivek
                if (CheckforAvailable_Units((sender as TextBox), varGridEditableItem.ItemIndex,
                Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_BarcodeID].Controls[0] as RadNumericTextBox).Text),
                Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_BarcodeDetailID].Controls[0] as RadNumericTextBox).Text),
                (varGridEditableItem[pconst_grdItemInformation_BarcodeNo].Controls[0] as TextBox).Text,
                Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text),
                Convert.ToDecimal((sender as TextBox).Text),
                Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ShelvesID].Controls[0] as RadNumericTextBox).Text),
                Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_BarcodeshelvesID].Controls[0] as RadNumericTextBox).Text)
                ) == true)
                {
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varGridEditableItem.ItemIndex, pconst_grdItemInformation_Rate, true);
                }
            }

            (varGridEditableItem[pconst_grdItemInformation_Amount].Controls[0] as TextBox).Text = (
              Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text == "" ? "0" :
                (varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text) *
                Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_Units].Controls[0] as TextBox).Text == "" ? "0" :
                (varGridEditableItem[pconst_grdItemInformation_Units].Controls[0] as TextBox).Text)).ToString();

        }

        protected void txtRate_TextChanged(object sender, EventArgs e)
        {
            ViewState["All"] = false;
            GridEditableItem varGridEditableItem = (sender as RadNumericTextBox).NamingContainer as GridEditableItem;
            if ((varGridEditableItem[pconst_grdItemInformation_BarcodeNo].Controls[0] as TextBox).Text == "")
            {
                ajxmngr.Alert("Please Scan Barcode first !");
                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varGridEditableItem.ItemIndex, pconst_grdItemInformation_BarcodeNo, false);
                return;
            }

            (varGridEditableItem[pconst_grdItemInformation_Amount].Controls[0] as RadNumericTextBox).Text = (
              Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as RadNumericTextBox).Text == "" ? "0" :
                (varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as RadNumericTextBox).Text) *
                Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_Units].Controls[0] as RadNumericTextBox).Text == "" ? "0" :
                (varGridEditableItem[pconst_grdItemInformation_Units].Controls[0] as RadNumericTextBox).Text)).ToString();

            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varGridEditableItem.ItemIndex, pconst_grdItemInformation_Remark, true);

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
                0, (sender as TextBox).Text.Trim(), (int)BL_Common.Common.Enum_SituationID.TwentySeven);
            if (msg1 != "")
            {
                ajxmngr.Alert(msg1);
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
                (varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked = Convert.ToBoolean("false");
                (varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text = "0";
                (varGridEditableItem[pconst_grdItemInformation_Units].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_Amount].Controls[0] as TextBox).Text = "0";
                (varGridEditableItem[pconst_grdItemInformation_Units].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_TransactionDate1].Controls[0] as TextBox).Text = "";
                //New Changes As per Shelves Inventory on 17.10.2018 By Vivek
                (varGridEditableItem[pconst_grdItemInformation_ShelvesID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_ShelvesCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_Shelves].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_BarcodeshelvesID].Controls[0] as RadNumericTextBox).Text = "";

                return;
            }
            //
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.TwentyFive, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem_Barcode, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow,
             objLogin_Information.LoginCompanyID, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, 0, (sender as TextBox).Text.Trim(), false, false, 0, 0, 0, BL_Common.Common.Enum_SituationID.TwentyFive);

            (varGridEditableItem[pconst_grdItemInformation_BarcodeshelvesID].Controls[0] as RadNumericTextBox).Text = My_DataRow["BarcodeshelvesID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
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
            //(varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text = My_DataRow["Rate"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text = "0";
            (varGridEditableItem[pconst_grdItemInformation_Units].Controls[0] as TextBox).Text = My_DataRow["ConsumableUnits"].ToString();

            //(varGridEditableItem[pconst_grdItemInformation_Amount].Controls[0] as TextBox).Text = (
            //Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text == "" ? "0" : (varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text) *
            //Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_Units].Controls[0] as TextBox).Text == "" ? "0" : (varGridEditableItem[pconst_grdItemInformation_Units].Controls[0] as TextBox).Text)).ToString();
            (varGridEditableItem[pconst_grdItemInformation_Amount].Controls[0] as TextBox).Text = "0";
            (varGridEditableItem[pconst_grdItemInformation_Units].Controls[0] as TextBox).Text = My_DataRow["ConsumableUnits"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_TransactionDate1].Controls[0] as TextBox).Text = My_DataRow["TransactionDate1"].ToString();
            //New Changes As per Shelves Inventory on 17.10.2018 By Vivek
            (varGridEditableItem[pconst_grdItemInformation_ShelvesID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ShelvesID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_ShelvesCode].Controls[0] as TextBox).Text = My_DataRow["ShelvesCode"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_Shelves].Controls[0] as TextBox).Text = My_DataRow["Shelves"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_BarcodeshelvesID].Controls[0] as RadNumericTextBox).Text = My_DataRow["BarcodeshelvesID"].ToString();

            ViewState["SearchComponentButtonClicked"] = false;

            if ((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text == "")
            {
                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varGridEditableItem.ItemIndex, pconst_grdItemInformation_BarcodeNo, false);
            }
            else
            {

                //validate FIFO SYSTEM on 4-6-2018 by sanjay
                string msg2 = BL_Common.Form_Common_Method.MM_ValidateBarcode_forFIFOApplicable(Session, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? "0" : hdfOrganizationUnitID.Value),
                Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text),
                Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_BarcodeID].Controls[0] as RadNumericTextBox).Text),
                Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_BarcodeDetailID].Controls[0] as RadNumericTextBox).Text), (sender as TextBox).Text.Trim(), 1);
                if (msg2 != "")
                {
                    ajxmngr.Alert(msg2);
                    (sender as TextBox).Text = "";
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varGridEditableItem.ItemIndex, pconst_grdItemInformation_BarcodeNo, false);
                    (varGridEditableItem[pconst_grdItemInformation_BarcodeshelvesID].Controls[0] as RadNumericTextBox).Text = "";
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
                    (varGridEditableItem[pconst_grdItemInformation_Amount].Controls[0] as TextBox).Text = "";
                    //New Changes As per Shelves Inventory on 17.10.2018 By Vivek
                    (varGridEditableItem[pconst_grdItemInformation_ShelvesID].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_ShelvesCode].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_Shelves].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_BarcodeshelvesID].Controls[0] as RadNumericTextBox).Text = "";

                    return;
                }
                //BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session, grdItemInformation, (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemCode].UniqueName].Controls[0] as TextBox).Text, (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).Text);
                // BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varGridEditableItem.ItemIndex, pconst_grdItemInformation_Units, false);
                if (Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_Units].Controls[0] as TextBox).Text == "" ? "0" : (varGridEditableItem[pconst_grdItemInformation_Units].Controls[0] as TextBox).Text) == 0)
                {
                    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Units].Controls[0] as RadNumericTextBox));
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varGridEditableItem.ItemIndex, pconst_grdItemInformation_Units, false);

                }
                else
                {
                    // BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Employee].Controls[0] as TextBox));
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varGridEditableItem.ItemIndex, pconst_grdItemInformation_Rate, false);


                }

            }
            hdfSearchComponent.Value = "";
        }

        protected void txtUOM_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow; DataSet My_DataSet = new DataSet();

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_UOMCode.ToString()), out My_DataRow,
                   (sender as TextBox).Text.Trim(), ((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text), false, true, BL_Common.Common.Enum_SituationID.None);

            (varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_UOM].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["DecimalAllowed"].ToString() == "" ? "false" : My_DataRow["DecimalAllowed"].ToString());


            ViewState["SearchComponentButtonClicked"] = false;
            if (My_DataRow["ID"].ToString() == "")
            {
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Units].Controls[0] as TextBox));
            }
            hdfSearchComponent.Value = "";
        }

        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {
            if ((ViewState["MM_TGenerateItemKit_Detail"] as DataSet).Tables[pconstDataSet_Table_MM_TGenerateItemKitDetail].Rows.Count != 0)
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
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGenerateItemKit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);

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
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGenerateItemKit, txtTransactionnumber.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtTransactionnumber.ID, out My_DataRow,
                    objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginWarehouseID, 0, objLogin_Information.LoginReferenceID, 0, txtTransactionnumber.Text.Trim(), 0, BL_Common.Common.Enum_SituationID.One);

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
            Set_Focus_To_Next_Control(cmbStatus);
        }

        protected void cmbKitName_SelectedIndexChanged(object o, EventArgs e)
        {

        }

        #region Set_Value_To_DateTime_Controls

        public void Set_Value_To_DateTime_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            dtpTransactionDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            dtpEntryDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
            // cmbCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
            // txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, BL_Common.Common.Const_Local_Exchange_Rate.ToString());
            //  txtExchangeRate.ReadOnly = true;
        }

        #endregion

        #region Set_Default_Value_In_Controls
        protected void Set_Default_Value_In_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                txtOrganizationUnitDescription.Text = objLogin_Information.LoginOrganizationUnit;
                hdfOrganizationUnitID.Value = objLogin_Information.LoginOrganizationUnitID.ToString();
                hdfOUCalendarStartingDate.Value = objLogin_Information.LoginOUCalenderStartingDate.ToString();

                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnitCode.Enabled = false;

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGenerateItemKit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);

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
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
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
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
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
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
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
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (txtRemark.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }
            }
            else if (ctrl == cmbStatus)
            {
                if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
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
                        txtUOM_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtUOM_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox), e);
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

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGenerateItemKit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);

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
                        if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGenerateItemKit), (ViewState["MM_TGenerateItemKit_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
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


                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGenerateItemKit);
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

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom:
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
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdItemInformation_Units].Controls[0] as TextBox);
                                                }
                                                else
                                                {
                                                    if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox));
                                                    }
                                                }
                                            }
                                            Session["grdItemInformation_Row"] = null;
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGenerateItemKit:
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
                                                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGenerateItemKit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);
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


                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info:
                                    {

                                        if (varSearchComponent[2].ToString() == txtBillingBranchCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfBillingBranchID);
                                            varControlArrayList.Add(txtBillingBranchCode);
                                            varControlArrayList.Add(txtBillingBranch);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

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
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(hdfGroupTCDID);
                                            varControlArrayList.Add(txtGroupTCDCode);
                                            varControlArrayList.Add(txtGroupTCD);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_13, varSearchComponent.Length);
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
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBillingBranchCode);
                                                }
                                            }

                                            //if (Convert.ToByte(cmbCurrency.SelectedValue) != 0)
                                            //{
                                            //    cmbCurrency.Enabled = false;
                                            //    if (Convert.ToByte(cmbCurrency.SelectedValue) == objLogin_Information.LocalCurrencyID)
                                            //    {
                                            //        txtExchangeRate.Text = "1";
                                            //        txtExchangeRate.ReadOnly = true;
                                            //    }
                                            //    else
                                            //    {
                                            //        txtExchangeRate.Text = Convert.ToString(BL_Common.Form_Common_Method.Get_ExchangeRate(Convert.ToDateTime(dtpTransactionDate.SelectedDate == null ? objLogin_Information.NullDate : dtpTransactionDate.SelectedDate), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), Convert.ToByte(objLogin_Information.LocalCurrencyID)));
                                            //        txtExchangeRate.ReadOnly = false;
                                            //    }
                                            //}
                                            //else
                                            //{
                                            //    cmbCurrency.Enabled = true;
                                            //}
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
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                                            }
                                            else
                                            {
                                                Set_Grid_Value_From_DataSet_Invoice_TCD(true, true);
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
                                    {
                                        if (varSearchComponent[2].ToString() == txtEmployeeCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfEmplyeeID);
                                            varControlArrayList.Add(txtEmployeeCode);
                                            varControlArrayList.Add(txtEmployee);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfEmplyeeID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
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

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[0]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_7, varSearchComponent.Length);
                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);

                                                if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text == "")
                                                {
                                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, e1.Item.ItemIndex, pconst_grdItemInformation_ItemCode, false);
                                                }
                                                else
                                                {
                                                    //validate FIFO SYSTEM on 4-6-2018 by sanjay
                                                    string msg2 = BL_Common.Form_Common_Method.MM_ValidateBarcode_forFIFOApplicable(Session, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? "0" : hdfOrganizationUnitID.Value),
                                                    Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text),
                                                    Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_BarcodeID].Controls[0] as RadNumericTextBox).Text),
                                                    Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_BarcodeDetailID].Controls[0] as RadNumericTextBox).Text),
                                                    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_BarcodeNo].Controls[0] as TextBox).Text.Trim(), 1);
                                                    if (msg2 != "")
                                                    {
                                                        ajxmngr.Alert(msg2);
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_BarcodeNo].Controls[0] as TextBox).Text = "";
                                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, (e1.Item as GridEditableItem).ItemIndex, pconst_grdItemInformation_BarcodeNo, false);
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text = "";
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_BarcodeshelvesID].Controls[0] as RadNumericTextBox).Text = "";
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
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Amount].Controls[0] as TextBox).Text = "";
                                                        //New Changes As per Shelves Inventory on 17.10.2018 By Vivek
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ShelvesID].Controls[0] as RadNumericTextBox).Text = "";
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ShelvesCode].Controls[0] as TextBox).Text = "";
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Shelves].Controls[0] as TextBox).Text = "";
                                                        return;
                                                    }

                                                    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Amount].Controls[0] as TextBox).Text = "0";
                                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, e1.Item.ItemIndex, pconst_grdItemInformation_Units, false);
                                                    BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session, grdItemInformation, ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemCode].UniqueName].Controls[0] as TextBox).Text, ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).Text);

                                                }
                                                hdfSearchComponent.Value = "";
                                            }
                                            Session["grdItemInformation_Row"] = null;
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

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGenerateItemKit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);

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

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Ten, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt, txtReversalNumber.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtReversalNumber.ID, out My_DataRow);
            txtReversalNumber.Text = My_DataRow["TransactionNumber"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["ID"].ToString() != "")
            {
                ViewState["Search_From_TextChange"] = true;
                btnSearch_Click(sender, e);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReversalNumber);
            }
        }
        protected void calReversalDate_SelectionChanged(object sender, EventArgs e)
        {
            pceReversalDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, calReversalDate.SelectedDate.ToShortDateString()));
            Set_Focus_To_Next_Control(txtReversalDate);
        }

        private bool CheckforAvailable_Units(TextBox txt, int varIndex, int varBarcodeID, int varBarcodeDetailID, string BarcodeNo, int varItemID, decimal varUnits,
            int ShelvesID, int BarcodeshelvesID)
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["MM_TGenerateItemKit_Detail"];
                object var;
                var = SQL_MyDataSet_Detail_Information.Tables[0].Compute("sum(Units)", "Delete = false and BarcodeNo = '" + BarcodeNo + "' and BarcodeshelvesID = " + BarcodeshelvesID + "");
                if (var is DBNull == false)
                {
                    if (Convert.ToDecimal(var) > 0)
                    {
                        varUnits = varUnits + Convert.ToDecimal(var);
                    }
                }
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                decimal varReturnValue = 0;
                varReturnValue = (objWS_MaterialManagement.MM_TGenerateItemKit_SavingValidations_Detail(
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
                int GenerateItemKitDetailID = Convert.ToInt32((item["GenerateItemKitDetailID"].Controls[0] as RadNumericTextBox).Text);
                int ReferenceID = Convert.ToInt32((item["ReferenceID"].Controls[0] as RadNumericTextBox).Text);
                int GenerateItemKitID = Convert.ToInt32((item["GenerateItemKitID"].Controls[0] as RadNumericTextBox).Text);
                int ItemID = Convert.ToInt32((item["ItemID#"].Controls[0] as RadNumericTextBox).Text);
                string BarcodeNo = (item["BarcodeNo"].Controls[0] as TextBox).Text;

                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

                if (objWS_MaterialManagement.MM_TGenerateItemKit_Update_ReturnUnits(GenerateItemKitDetailID, ReferenceID, GenerateItemKitID,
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

        protected void txtCustomerCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);


            if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
            {
                DataRow My_DataRow; DataSet My_DataSet = new DataSet();
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, txtCustomerCode.Text.Trim(), false, false, true, 0, 0);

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
                //cmbCurrency.SelectedValue = My_DataRow["CurrencyID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_DataRow["CurrencyID"].ToString();
                hdfGroupTCDID.Value = My_DataRow["GroupTCDID"].ToString();
                txtGroupTCDCode.Text = My_DataRow["GroupTCDCode"].ToString();
                txtGroupTCD.Text = My_DataRow["GroupTCD"].ToString();
                hdfduedays.Value = My_DataRow["DueDays"].ToString();


                if (My_DataRow["Description"].ToString() == "")
                {
                    ViewState["Customer"] = txtCustomerCode.Text;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                else
                {
                    if (txtBillingBranchCode.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBillingBranchCode);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayTermCode);
                    }
                }
                ////for set exchange rate textbox...
                //if (My_DataRow["CurrencyID"].ToString() != "" && My_DataRow["CurrencyID"].ToString() != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                //{
                //    cmbCurrency.Enabled = false;
                //    if (Convert.ToByte(My_DataRow["CurrencyID"]) == objLogin_Information.LocalCurrencyID)
                //    {
                //        txtExchangeRate.Text = "1";
                //        txtExchangeRate.ReadOnly = true;
                //    }
                //    else
                //    {
                //        txtExchangeRate.Text = Convert.ToString(BL_Common.Form_Common_Method.Get_ExchangeRate(Convert.ToDateTime(dtpTransactionDate.SelectedDate == null ? objLogin_Information.NullDate : dtpTransactionDate.SelectedDate), Convert.ToByte(objLogin_Information.LocalCurrencyID), Convert.ToByte(objLogin_Information.LocalCurrencyID)));
                //        txtExchangeRate.ReadOnly = false;
                //    }
                //}
                //else
                //{
                //    cmbCurrency.Enabled = true;
                //    txtExchangeRate.Text = "";
                //    txtExchangeRate.ReadOnly = false;
                //}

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
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }
                else
                {
                    Set_Grid_Value_From_DataSet_Invoice_TCD(true, true);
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
                    SQL_MyDataSet_Detail_Information = objWS_General.Common_TCD_Detail_Search(objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.MM_TGenerateItemKit, 0, 0, 0, objLogin_Information.NullDate, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), 0);
                    ViewState["Common_Invoice_TCD_DataSet_GenerateItemKit"] = SQL_MyDataSet_Detail_Information;
                    ViewState["Common_Invoice_TCD_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else
                {

                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_General.Common_TCD_Detail_Search(objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.MM_TGenerateItemKit, Convert.ToInt32(ViewState["GenerateItemKitID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value), Convert.ToDateTime(dtpTransactionDate.SelectedDate == null ? objLogin_Information.NullDate : dtpTransactionDate.SelectedDate), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), 0);
                    ViewState["Common_Invoice_TCD_DataSet_GenerateItemKit"] = SQL_MyDataSet_Detail_Information;
                    ViewState["Common_Invoice_TCD_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        private void Set_Grid_Value_From_DataSet_Invoice_TCD(bool varIsDocumentLevel, bool varFromPageLoad)
        {
            try
            {
                if (Search_Detail_Information_Invoice_TCD(varIsDocumentLevel, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdInvoiceTCD.DataSource = (ViewState["Common_Invoice_TCD_DataSet_GenerateItemKit"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information];
                    grdInvoiceTCD.VirtualItemCount = (ViewState["Common_Invoice_TCD_DataSet_GenerateItemKit"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count;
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



        private void Set_Invoice_TCD()
        {
            if (ViewState["Common_Invoice_TCD_DataSet_GenerateItemKit"] != null)
            {
                if (hdfGroupTCDID.Value == "" || dtpTransactionDate.SelectedDate == null)
                {
                    (ViewState["Common_Invoice_TCD_DataSet_GenerateItemKit"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Clear();
                    (ViewState["Common_Invoice_TCD_DataSet_GenerateItemKit"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].AcceptChanges();
                }
                else
                {
                    Set_Grid_Value_From_DataSet_Invoice_TCD(true, false);
                    ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                }

                if (txtGrossAmount.Text != "")
                {
                    objWS_General = new WS_DentaSoft.WS_General();
                    objWS_General.Calculate_Grid_Percentage_Amount(Convert.ToDecimal(txtGrossAmount.Text), 0, (ViewState["Common_Invoice_TCD_DataSet_GenerateItemKit"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information], (ViewState["Common_Invoice_TCD_DataSet_GenerateItemKit"] as DataSet).Tables[pconstDataSet_Table_Invoice_Slab_Information], (ViewState["Common_Invoice_TCD_DataSet_GenerateItemKit"] as DataSet).Tables[pconstDataSet_Table_Invoice_OtherTCD_Information], false);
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
                    Set_Grid_Value_From_DataSet_Invoice_TCD(true, false);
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

        protected void grdInvoiceTCD_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdInvoiceTCD.DataSource = (ViewState["Common_Invoice_TCD_DataSet_GenerateItemKit"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information];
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
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdInvoiceTCD_Amount, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdInvoiceTCD_Percentage, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (e.Item as GridEditableItem), grdInvoiceTCD, pconst_grdInvoiceTCD_Percentage, pconst_grdInvoiceTCD_Amount);
            }
        }

        protected void grdInvoiceTCD_CustomAggregate(object sender, GridCustomAggregateEventArgs e)
        {
            decimal varTotalAmount = 0, varTotalDiscountAmount = 0;
            if ((ViewState["Common_Invoice_TCD_DataSet_GenerateItemKit"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count > 0)
            {
                foreach (DataRow row in (ViewState["Common_Invoice_TCD_DataSet_GenerateItemKit"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows)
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
                                    Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text) +
                                     Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAdjustmentAmount.Text)
                                    ) -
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

        }


        protected void btnCalculate_Click(object sender, EventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            objWS_General = new WS_DentaSoft.WS_General();
            if (txtGrossAmount.Text == "" || txtGrossAmount.Text == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ajxmngr.Alert("For TCD Calculation Gross Amount Is Compulsory.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnCalculate);
                ViewState["Set_Edit_Delete_Column"] = true;
                grdItemInformation.Rebind();
                return;
            }

            if (hdfGroupTCDID.Value != "")
            {
                if (ViewState["Common_Invoice_TCD_DataSet_GenerateItemKit"] == null || (ViewState["Common_Invoice_TCD_DataSet_GenerateItemKit"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count == 0 || Convert.ToInt32((ViewState["Common_Invoice_TCD_DataSet_GenerateItemKit"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[0][pconst_grdInvoiceTCD_GroupTCDID].ToString()) != Convert.ToInt32(hdfGroupTCDID.Value))
                {
                    Set_Grid_Value_From_DataSet_Invoice_TCD(true, false);
                }
                if (objWS_General.Update_Into_TCD_Detail_DataSet_New((ViewState["Common_Invoice_TCD_DataSet_GenerateItemKit"] as DataSet), grdInvoiceTCD, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, out SQL_MyDataSet_Detail_Information) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["Common_Invoice_TCD_DataSet_GenerateItemKit"] = SQL_MyDataSet_Detail_Information;
                    objWS_General.Calculate_Grid_Percentage_Amount(Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text), 0, SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_TCD_Information], SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_Slab_Information], SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_OtherTCD_Information], false);
                    grdInvoiceTCD.Rebind();
                }
            }
            else
            {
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
            objWS_General.Dispose();
        }


        protected void txtEmployeeCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployeeCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode.ID, out My_DataRow);

            ViewState["ImageButtonClicked"] = false;
            hdfEmplyeeID.Value = My_DataRow["ID"].ToString();
            txtEmployeeCode.Text = My_DataRow["Code"].ToString();
            txtEmployee.Text = My_DataRow["Description"].ToString();

            if (hdfEmplyeeID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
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
        #region Reverse_Record

        protected void Reverse_Record()
        {
            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGenerateItemKit, Convert.ToInt32(ViewState["GenerateItemKitID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["GenerateItemKitID"]), Convert.ToInt32(ViewState["ModuleReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ModuleReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse), 0, false, 0, null, null) == 0)
            {
                ViewState["StatusID"] = cmbStatus.SelectedValue;
                if (Update_Into_DataSet() == true)
                {
                    Set_Control_Value_From_DataSet();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelSuccessful]["Description"].ToString();
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                }
            }
            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelFail]["Description"].ToString());
            }
            Set_Operation_Button();
        }

        #endregion

        protected void Page_Locking_Setup()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (dtpTransactionDate.SelectedDate != null && BL_Common.Form_Common_Method.Check_PageLockingSystem(Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGenerateItemKit), Convert.ToInt32(objLogin_Information.LoginUserID), dtpTransactionDate.SelectedDate.Value, objLogin_Information.FinancialYearClose) == true)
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
                    btnSave.Enabled = Convert.ToBoolean((ViewState["MM_TGenerateItemKit_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Insert]["Hasprivilege"]) || Convert.ToBoolean((ViewState["MM_TGenerateItemKit_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Granted]["Hasprivilege"]); ;
                    btnSave_Top.Enabled = Convert.ToBoolean((ViewState["MM_TGenerateItemKit_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Insert]["Hasprivilege"]) || Convert.ToBoolean((ViewState["MM_TGenerateItemKit_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Granted]["Hasprivilege"]); ;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
            }
        }

        protected void dtpTransactionDate_SelectedDateChanged(object sender, Telerik.Web.UI.Calendar.SelectedDateChangedEventArgs e)
        {
            Page_Locking_Setup();
        }

        protected void btnUpdateLotnumber_Click(object sender, EventArgs e)
        {
            try
            {               
                int varItemID = Convert.ToInt32(cmbKitName.SelectedValue == "" ? "0" : cmbKitName.SelectedValue);
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_TUpdatelotnumber('" + (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGenerateItemKit + "','" + Convert.ToInt32(ViewState["GenerateItemKitID"]) + "','" + Convert.ToInt32(ViewState["ModuleReferenceID"]) + "','" + varItemID + "');", true);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                objWS_MaterialManagement = null;
            }
        }

        protected void Set_Button_Disable(int StutusID = 0)
        {
            if (StutusID == (int)BL_Common.Common.Enum_Common_Status.Authorize)
            {
                Button1.Enabled = true;
                lnkbtnPrintBarcode_Top.Enabled = true;
                btnUpdateLotnumber.Enabled = true;
                btnUpdateLotnumber_Top.Enabled = true;
                btnPrintNewBarcode.Enabled = true;
                lnkbtnPrintNewBarcode_Top.Enabled = true;
            }
            else
            {
                Button1.Enabled = false;
                lnkbtnPrintBarcode_Top.Enabled = false;
                btnUpdateLotnumber.Enabled = false;
                btnUpdateLotnumber_Top.Enabled = false;
                btnPrintNewBarcode.Enabled = false;
                lnkbtnPrintNewBarcode_Top.Enabled = false;
            }
        }

        

        protected void btnPrintNewBarcode_Click(object sender, EventArgs e)
        {
            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

            objWS_Report = new WS_DentaSoft.WS_Reports();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            ReportDocument myReportDocument = new ReportDocument();
            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_MM_PrintBarcodeForItem_New.rpt"));
            if (objWS_Report.Show_RPT_PP_GenerateBarcodeForItem(Session, this, myReportDocument,
                (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGenerateItemKit, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGenerateItemKit,
                Convert.ToInt32(ViewState["GenerateItemKitID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["GenerateItemKitID"]),
                Convert.ToInt32(ViewState["ModuleReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ModuleReferenceID"]), "", txtTransactionnumber.Text.Trim(),
                txtFromTransactionNumber.Text.Trim(), txtToTransactionNumber.Text.Trim()
                ) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                return;
            }
            objWS_Report.Dispose();
        }
    }
}
