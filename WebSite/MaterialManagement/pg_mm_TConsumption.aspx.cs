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
using System.Data.OleDb;

namespace DentaSoft.MaterialManagement
{
    public partial class pg_mm_TConsumption : System.Web.UI.Page
    {
        //*** Replace MM_TConsumptionDetail With the your table name
        //*** Replace WS_MaterialManagement With Your Module Name
        //*** Add Form related Message In Table..

        #region Varibles_Declaration

        const byte pconstDataSet_Table_MM_TConsumption = 0;
        const byte pconstDataSet_Table_MM_TConsumptionDetail = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_MaterialManagement objWS_MaterialManagement;
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        WS_DentaSoft.WS_Admin objWS_Admin;
        WS_DentaSoft.WS_Common objWS_Common;
        int pvarDataSet_RowCounter;

        const string pconst_grdItemInformation_Edit = "Edit";
        const string pconst_grdItemInformation_Delete = "Delete";
        const string pconst_grdItemInformation_ItemConsumptiondetailID = "ItemConsumptiondetailID";
        const string pconst_grdItemInformation_ReferenceID = "ReferenceID";
        const string pconst_grdItemInformation_ItemConsumptionID = "ItemConsumptionID";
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
        //New Changes As per Shelves Inventory on 17.10.2018 By Vivek
        const string pconst_grdItemInformation_ShelvesID = "ShelvesID";
        const string pconst_grdItemInformation_ShelvesCode = "ShelvesCode";
        const string pconst_grdItemInformation_Shelves = "Shelves";

        const string pconst_grdItemInformation_BasedOn = "BasedOn";
        const string pconst_grdItemInformation_DepartmentId = "DepartmentId";
        const string pconst_grdItemInformation_EmployeeID = "EmployeeID#";
        const string pconst_grdItemInformation_EmployeeCode = "EmployeeCode";
        const string pconst_grdItemInformation_Employee = "Employee";
        const string pconst_grdItemInformation_ViewHistory = "ViewHistory";
        const string pconst_grdItemInformation_DivisionID = "DivisionID#";
        const string pconst_grdItemInformation_CostCenterID = "CostCenterID";
        const string pconst_grdItemInformation_CostCenter = "CostCenter";
        const string pconst_grdItemInformation_Remark = "Remark";
        const string pconst_grdItemInformation_Createdby = "Createdby";
        const string pconst_grdItemInformation_CreationDate = "CreationDate";
        const string pconst_grdItemInformation_ModifyBy = "ModifyBy";
        const string pconst_grdItemInformation_ModificationDate = "ModificationDate";
        const string pconst_grdItemInformation_ProductStructerDetailWise = "ProductStructerDetailWise";
        const string pconst_grdItemInformation_ConsumedUnits = "ConsumedUnits";
        const string pconst_grdItemInformation_ConsumableUnits = "ConsumableUnits";
        const string pconst_grdItemInformation_TransactionDate = "TransactionDate1";
        const string pconst_grdItemInformation_DepartmentItems = "DepartmentItems";
        const string pconst_grdItemInformation_BarcodeshelvesID = "BarcodeshelvesID";

        const int pconst_grdItemInformation_ColIndex_Edit = 0;
        const int pconst_grdItemInformation_ColIndex_Delete = 1;
        const int pconst_grdItemInformation_ColIndex_SerialNo = 2;
        const int pconst_grdItemInformation_ColIndex_ItemConsumptiondetailID = 3;
        const int pconst_grdItemInformation_ColIndex_ReferenceID = 4;
        const int pconst_grdItemInformation_ColIndex_ItemConsumptionID = 5;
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
        const int pconst_grdItemInformation_ColIndex_ShelvesID = 20;
        const int pconst_grdItemInformation_ColIndex_ShelvesCode = 21;
        const int pconst_grdItemInformation_ColIndex_Shelves = 22;
        const int pconst_grdItemInformation_ColIndex_BasedOn = 23;
        const int pconst_grdItemInformation_ColIndex_DepartmentId = 24;
        const int pconst_grdItemInformation_ColIndex_Department = 25;
        const int pconst_grdItemInformation_ColIndex_EmployeeID = 26;
        const int pconst_grdItemInformation_ColIndex_EmployeeCode = 27;
        const int pconst_grdItemInformation_ColIndex_Employee = 28;
        const int pconst_grdItemInformation_ColIndex_ViewHistory = 29;
        const int pconst_grdItemInformation_ColIndex_Division = 30;
        const int pconst_grdItemInformation_ColIndex_CostCenterID = 31;
        const int pconst_grdItemInformation_ColIndex_CostCenter = 32;
        const int pconst_grdItemInformation_ColIndex_Remark = 33;
        const int pconst_grdItemInformation_ColIndex_Createdby = 34;
        const int pconst_grdItemInformation_ColIndex_CreationDate = 35;
        const int pconst_grdItemInformation_ColIndex_ModifyBy = 36;
        const int pconst_grdItemInformation_ColIndex_ModificationDate = 37;
        const int pconst_grdItemInformation_ColIndex_ConsumedUnits = 38;
        const int pconst_grdItemInformation_ColIndex_ReturnUnits = 39;
        const int pconst_grdItemInformation_ColIndex_ConsumptionReturn = 40;
        const int pconst_grdItemInformation_ColIndex_TransactionDate = 41;
        const int pconst_grdItemInformation_ColIndex_DepartmentItems = 42;


        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvNumberingType.ErrorMessage = (ViewState["MM_TConsumption_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvTransactionnumber.ErrorMessage = (ViewState["MM_TConsumption_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvTransactionDate.ErrorMessage = (ViewState["MM_TConsumption_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvEntryDate.ErrorMessage = (ViewState["MM_TConsumption_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvOrganizationUnitCode.ErrorMessage = (ViewState["MM_TConsumption_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                rqfvStatusID.ErrorMessage = (ViewState["MM_TConsumption_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                rqfvConsumptionType.ErrorMessage = (ViewState["MM_TConsumption_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button(((ViewState["MM_TConsumption_DataSet"] as DataSet) == null ? null : (ViewState["MM_TConsumption_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TConsumption]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
                BL_Common.Form_Common_Method.Set_Navigate_Button(((ViewState["MM_TConsumption_DataSet"] as DataSet) == null ? null : (ViewState["MM_TConsumption_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TConsumption]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton_Top);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }
        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["MM_TConsumption_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["MM_TConsumption_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton, true);
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["MM_TConsumption_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["MM_TConsumption_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton_Top, true);
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton, (ViewState["MM_TConsumption_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton_Top, (ViewState["MM_TConsumption_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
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
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            objWS_Admin = new WS_DentaSoft.WS_Admin();
            objWS_Common = new WS_DentaSoft.WS_Common();
            DataSet Sql_MyDataSet = new DataSet();
            Sql_MyDataSet = (DataSet)ViewState["MM_TConsumption_DataSet"];

            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["MM_TConsumption_Detail"];
            pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

            DateTime varEffectiveFrom;
            DateTime varEffectiveTo;

            try
            {
                //  Repeated as Change Vivek 14.09.2018\\
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdItemInformation, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["MM_TConsumption_Detail"] as DataSet).Tables[0], pconst_grdItemInformation_ColIndex_ItemConsumptiondetailID, pconst_grdItemInformation_ColIndex_Delete, false, pconst_grdItemInformation_ColIndex_BarcodeID, pconst_grdItemInformation_ColIndex_BarcodeNo, pconst_grdItemInformation_ColIndex_BarcodeDetailID, pconst_grdItemInformation_ColIndex_ShelvesID, pconst_grdItemInformation_ColIndex_EmployeeID) == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Form_Common_Method.TransactionDate_Validation(Session, ajxmngr, Convert.ToDateTime(dtpTransactionDate.SelectedDate), Convert.ToBoolean(ViewState["ScreenInEditMode"])) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpTransactionDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Delete)
                {
                    if (Convert.ToByte(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TConsumption].Rows[(int)ViewState["DataSet_RowCounter"]]["StatusID"]) != Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh))
                    {
                        ajxmngr.Alert((ViewState["MM_TConsumption_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                if (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Save || enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize)
                {
                    varEffectiveFrom = Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text));
                    varEffectiveTo = Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text));

                    //transaction date validation that no allow next date
                    if (BL_Common.Form_Common_Method.TransactionDate_Validation(Session, ajxmngr, lblTransactionDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(dtpTransactionDate.SelectedDate), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToInt32(cmbNumberingSystem.SelectedValue), varEffectiveFrom, varEffectiveTo) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpTransactionDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize ? true : false), false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["MM_TConsumption_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    byte varSituationID = (byte)BL_Common.Common.Enum_SituationID.None;
                    Page page = HttpContext.Current.CurrentHandler as Page;

                    DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TConsumption)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TConsumption)] as DataSet);

                    if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Material_Management), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TConsumption), Convert.ToInt32(ViewState["ItemConsumptionID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), varSituationID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {

                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TConsumption)] = SQL_MyDataSet_MultiLanguage_Information;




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

                        if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["MM_TConsumption_Detail"] as DataSet).Tables[0], pconst_grdItemInformation_ItemCode, pconst_grdItemInformation_Delete, false) == false)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                      

                        //if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdItemInformation, (ViewState["MM_TConsumption_Detail"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdItemInformation_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdItemInformation_ColIndex_ItemID, pconst_grdItemInformation_ColIndex_Item, pconst_grdItemInformation_ColIndex_UOMID, pconst_grdItemInformation_ColIndex_BarcodeNo, pconst_grdItemInformation_ColIndex_EmployeeID) == false)
                        //{
                        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                        //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //}

                        if ((ViewState["MM_TConsumption_Detail"] as DataSet).Tables[0].Rows.Count > 0)
                        {
                            DateTime varDatetime = Convert.ToDateTime(objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate());

                            for (int i = 0; i < (ViewState["MM_TConsumption_Detail"] as DataSet).Tables[0].Rows.Count; i++)
                            {
                                //2017-07-25 11:45:00.000
                                if (Convert.ToBoolean((ViewState["MM_TConsumption_Detail"] as DataSet).Tables[0].Rows[i]["Delete"]) == false)
                                {
                                    DateTime varImpressionDate = Convert.ToDateTime((ViewState["MM_TConsumption_Detail"] as DataSet).Tables[0].Rows[i]["Transactiondate1"]);
                                    string varImpNo = (ViewState["MM_TConsumption_Detail"] as DataSet).Tables[0].Rows[i]["BarcodeNo"].ToString();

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
                                }
                            }
                        }

                        if ((enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize) || (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Save && (Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize))))
                        {

                            byte varRetVal = 0;
                            //int varIndex = 0;

                            varRetVal = objWS_MaterialManagement.MM_TConsumption_SavingValidations(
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
                            varRetVal = objWS_Common.Saving_Validation(BL_Common.Common.Enum_GridType.EditDelete, BL_Common.Common.Enum_SoftwareSubComponent.MM_TConsumption, (ViewState["MM_TConsumption_Detail"] as DataSet).Tables[pconstDataSet_Table_MM_TConsumptionDetail], false,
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
                            arr[2] = "BarcodeshelvesID"; //Vivek //New Changes As per Shelves Inventory on 17.10.2018 By Vivek
                            arr[3] = "ShelvesID";
                            dt = SQL_MyDataSet_Detail_Information.Tables[0].DefaultView.ToTable(true, arr);
                            for (int i = 0; i < dt.Rows.Count; i++)
                            {
                                object var;
                                // var = SQL_MyDataSet_Detail_Information.Tables[0].Compute("sum(Units)", "Delete = false and BarcodeNo = '" + dt.Rows[i]["BarcodeNo"] + "'");
                                var = SQL_MyDataSet_Detail_Information.Tables[0].Compute("sum(Units)", "Delete = false and BarcodeNo = '" + dt.Rows[i]["BarcodeNo"] + "'and BarcodeshelvesID = " + Convert.ToInt32(dt.Rows[i]["BarcodeshelvesID"].ToString() == "" ? "0" : dt.Rows[i]["BarcodeshelvesID"]).ToString() + "");
                                if (var is DBNull == false)
                                {
                                    varReturnValue = 0;
                                    varReturnValue = objWS_MaterialManagement.MM_TConsumption_SavingValidations_Detail(
                                       0,
                                       objLogin_Information.LoginReferenceID, objLogin_Information.NullDate,
                                        // 0, 0, //Commented by srinivas
                                        0, Convert.ToInt32(dt.Rows[i][pconst_grdItemInformation_BarcodeDetailID]),//Srinivas
                                        Convert.ToString(dt.Rows[i][pconst_grdItemInformation_BarcodeNo]), 0,
                                        0,
                                        Convert.ToInt32(dt.Rows[i][pconst_grdItemInformation_ShelvesID]),
                                        Convert.ToInt32(dt.Rows[i][pconst_grdItemInformation_BarcodeshelvesID]));

                                    if (varReturnValue == 0 || (Convert.ToDecimal(var) > varReturnValue && varReturnValue != 0))
                                    {
                                        ajxmngr.Alert("Not enough units to consume");
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_Units, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                }
                            }

                            //for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                            //{
                            //    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_Delete]) == false)
                            //    {
                            //        varReturnValue = 0;
                            //        varReturnValue = (objWS_MaterialManagement.MM_TConsumption_SavingValidations_Detail(
                            //           0,
                            //           objLogin_Information.LoginReferenceID, objLogin_Information.NullDate,
                            //            Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_BarcodeID]),
                            //            Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_BarcodeDetailID]),
                            //            Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_BarcodeNo]),
                            //            Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemID"]), 0));


                            //        if (varReturnValue == 0 || (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Units"]) > varReturnValue && varReturnValue != 0))
                            //        {
                            //            ajxmngr.Alert("Not enough units to consume");
                            //            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_Units, true);
                            //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;


                            //        }
                            //    }
                            //}
                        }
                        if ((enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Save && (Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse))))
                        {
                            //byte varRetVal = 0;
                            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                            decimal varReturnValue = 0;
                            DataTable dt;
                            string[] arr = new string[4];//changed array value '[1]' to '[2]'Srinivas
                            arr[0] = "BarcodeNo";
                            arr[1] = "BarcodeDetailID";//Srinivas
                            arr[2] = "BarcodeshelvesID";//New Changes As per Shelves Inventory on 17.10.2018 By Vivek
                            arr[3] = "ShelvesID";
                            dt = SQL_MyDataSet_Detail_Information.Tables[0].DefaultView.ToTable(true, arr);
                            for (int i = 0; i < dt.Rows.Count; i++)
                            {
                                object var;
                                var = SQL_MyDataSet_Detail_Information.Tables[0].Compute("sum(Units)", "Delete = false and BarcodeNo = '" + dt.Rows[i]["BarcodeNo"] + "'and BarcodeshelvesID = " + Convert.ToInt32(dt.Rows[i]["BarcodeshelvesID"].ToString() == "" ? "0" : dt.Rows[i]["BarcodeshelvesID"]).ToString() + "");
                                if (var is DBNull == false)
                                {
                                    varReturnValue = 0;
                                    varReturnValue = objWS_MaterialManagement.MM_TConsumption_SavingValidations_Detail(
                                       0,
                                       objLogin_Information.LoginReferenceID, objLogin_Information.NullDate,
                                        // 0, 0, //Commented by srinivas
                                        0, Convert.ToInt32(dt.Rows[i][pconst_grdItemInformation_BarcodeDetailID]),//Srinivas
                                        Convert.ToString(dt.Rows[i][pconst_grdItemInformation_BarcodeNo]), 0,
                                        1,
                                        Convert.ToInt32(dt.Rows[i][pconst_grdItemInformation_ShelvesID]),
                                        Convert.ToInt32(dt.Rows[i][pconst_grdItemInformation_BarcodeshelvesID])
                                        );

                                    if (varReturnValue == 1)
                                    {
                                        ajxmngr.Alert("Reference Of This Record Exists, Can Not Reverse.");
                                        //BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_Units, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                }
                            }
                        }
                    }
                }
                objWS_ProductionPlanning.Dispose();
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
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
                int varItemconsumptionDetailID,
                int varReferenceID,
                int varItemconsumptionlID,
                bool varFromClearScreen
            )
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (Convert.ToBoolean(ViewState["IsErrorDataFoundExcel"]) == false)
                {
                    BL_Common.Grid_Common_Function.Clear_Grid(grdItemInformation);
                }
                
                //BL_Common.Grid_Common_Function.Clear_Grid(grdItemInformation);
                if (varItemconsumptionlID == 0 && varFromClearScreen == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdItemInformation);
                    ViewState["MM_TConsumption_Detail"] = SQL_MyDataSet_Detail_Information;
                    ViewState["MM_TConsumption_Detail"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else
                {
                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

                    SQL_MyDataSet_Detail_Information = objWS_MaterialManagement.MM_TConsumption_Search_Detail_Information(varItemconsumptionDetailID, varReferenceID, varItemconsumptionlID);

                    ViewState["MM_TConsumption_Detail"] = SQL_MyDataSet_Detail_Information.Copy();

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
                ViewState["MM_TConsumption_Detail"] = SQL_My_DataSet;
                grdItemInformation.DataSource = (DataSet)ViewState["MM_TConsumption_Detail"];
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
               int varItemconsumptionDetailID,
                int varReferenceID,
                int varItemconsumptionlID,
                bool varFromClearScreen
           )
        {
            try
            {
                if (Search_Detail_Information(varItemconsumptionDetailID, varReferenceID, varItemconsumptionlID, varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdItemInformation.DataSource = (DataSet)ViewState["MM_TConsumption_Detail"];
                    grdItemInformation.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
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
                Sql_MyDataSet = (ViewState["MM_TConsumption_DataSet"] as DataSet);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes

                ViewState["ItemConsumptionID"] = (ViewState["MM_TConsumption_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TConsumption].Rows[pvarDataSet_RowCounter]["ItemConsumptionID"].ToString();
                ViewState["ModuleReferenceID"] = (ViewState["MM_TConsumption_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TConsumption].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();
                hdfModuleID.Value = (ViewState["MM_TConsumption_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TConsumption].Rows[pvarDataSet_RowCounter]["ItemConsumptionID"].ToString();
                cmbStatus.SelectedValue = (ViewState["MM_TConsumption_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TConsumption].Rows[pvarDataSet_RowCounter]["StatusID"].ToString();

                hdfOrganizationUnitID.Value = (ViewState["MM_TConsumption_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TConsumption].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                txtOrganizationUnitCode.Text = (ViewState["MM_TConsumption_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TConsumption].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"].ToString();
                txtOrganizationUnitDescription.Text = (ViewState["MM_TConsumption_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TConsumption].Rows[pvarDataSet_RowCounter]["OrganizationUnit"].ToString();
                //  hdfOUCalendarStartingDate.Value = (ViewState["MM_TConsumption_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TConsumption].Rows[pvarDataSet_RowCounter]["OUCalendarStartingDate"].ToString();
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnitCode.Enabled = false;
                cmbNumberingSystem.Items.Clear();

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid,
                    (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemConsumption, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);

                cmbNumberingSystem.SelectedValue = (ViewState["MM_TConsumption_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TConsumption].Rows[pvarDataSet_RowCounter]["NumberingsystemID"].ToString();
                txtNumberingSystem.Text = (ViewState["MM_TConsumption_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TConsumption].Rows[pvarDataSet_RowCounter]["Numberingsystem"].ToString();
                cmbNumberingSystem.Enabled = false;
                Set_Numbering_System_ViewState();

                txtTransactionnumber.Text = (ViewState["MM_TConsumption_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TConsumption].Rows[pvarDataSet_RowCounter]["Transactionnumber"].ToString();


                txtReversalNumber.Text = (ViewState["MM_TConsumption_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TConsumption].Rows[pvarDataSet_RowCounter]["ReversalTransactionNumber"].ToString();

                if (((ViewState["MM_TConsumption_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TConsumption].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"]) == DBNull.Value)
                {
                    txtReversalDate.Text = "";
                }
                else
                {
                    txtReversalDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime((ViewState["MM_TConsumption_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TConsumption].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"]).ToShortDateString());
                }

                txtReversalRemark.Text = (ViewState["MM_TConsumption_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TConsumption].Rows[pvarDataSet_RowCounter]["ReversalRemark"].ToString();

                ViewState["ConfirmationPostBack_GetDetail"] = false;

                txtRemark.Text = (ViewState["MM_TConsumption_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TConsumption].Rows[pvarDataSet_RowCounter]["Remark"].ToString();
                txtReferenceNumber.Text = (ViewState["MM_TConsumption_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TConsumption].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"].ToString();
                dtpTransactionDate.SelectedDate = Convert.ToDateTime((ViewState["MM_TConsumption_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TConsumption].Rows[pvarDataSet_RowCounter]["Transactiondate"]);
                dtpEntryDate.SelectedDate = Convert.ToDateTime((ViewState["MM_TConsumption_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TConsumption].Rows[pvarDataSet_RowCounter]["EntryDate"]);
                //<<rupesh
                dtpOperationalDate_Top.Value = Convert.ToDateTime((ViewState["MM_TConsumption_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TConsumption].Rows[pvarDataSet_RowCounter]["Transactiondate"]).ToString();
                dtpOperationalDate.Value = Convert.ToDateTime((ViewState["MM_TConsumption_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TConsumption].Rows[pvarDataSet_RowCounter]["Transactiondate"]).ToString();
                //>>
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TConsumption].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TConsumption].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());

                ViewState["StatusID"] = Convert.ToByte(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TConsumption].Rows[pvarDataSet_RowCounter]["StatusID"]);
                Set_Grid_Value_From_DataSet(0, Convert.ToInt32(ViewState["ModuleReferenceID"]), Convert.ToInt32(ViewState["ItemConsumptionID"]), false);
                ViewState["Set_Edit_Delete_Column"] = true;

                Set_Numbering_System_ViewState();
                cmbNumberingSystem.Enabled = false;

                ActivateRelatedButtons();
                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TConsumption].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TConsumption].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblAuthorizedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TConsumption].Rows[pvarDataSet_RowCounter]["AuthorizedBy"].ToString();
                lblAuthorizationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TConsumption].Rows[pvarDataSet_RowCounter]["AuthorizationDate"].ToString());
                //lblShortCloseBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TConsumption].Rows[pvarDataSet_RowCounter]["ShortCloseBy"].ToString();
                //lblShortCloseDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TConsumption].Rows[pvarDataSet_RowCounter]["ShortCloseDate"].ToString());

                txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TConsumption].Rows.Count.ToString());
                txtRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TConsumption].Rows.Count.ToString());

                if (Convert.ToByte(cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.Authorize)
                {
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ConsumptionReturn].Visible = false;
                }
                else
                {
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ConsumptionReturn].Visible = false;
                }
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionnumber);

                //grdItemInformation.Columns[pconst_grdItemInformation_CostCenterID].
                //(item[pconst_grdItemInformation_CostCenterID].Controls[0] as RadComboBox).SelectedValue = cmbCostCenter.SelectedValue;
            }
            catch (Exception ex)
            {
                Sql_MyDataSet = null;
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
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
                Sql_MyDataSet = (ViewState["MM_TConsumption_DataSet"] as DataSet);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TConsumption].Rows[pvarDataSet_RowCounter]["StatusID"] = cmbStatus.SelectedValue.ToString();
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TConsumption].Rows[pvarDataSet_RowCounter]["Transactionnumber"] = txtTransactionnumber.Text.Trim();
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TConsumption].Rows[pvarDataSet_RowCounter]["Transactiondate"] = Convert.ToDateTime(dtpTransactionDate.SelectedDate);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TConsumption].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"] = txtReferenceNumber.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TConsumption].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"] = Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TConsumption].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"] = txtOrganizationUnitCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TConsumption].Rows[pvarDataSet_RowCounter]["OrganizationUnit"] = txtOrganizationUnitDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TConsumption].Rows[pvarDataSet_RowCounter]["ReversalTransactionNumber"] = txtReversalNumber.Text.Trim();
                if (txtReversalDate.Text == "")
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TConsumption].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TConsumption].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtReversalDate.Text);
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TConsumption].Rows[pvarDataSet_RowCounter]["ReversalRemark"] = txtReversalRemark.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TConsumption].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemark.Text.Trim();
                Sql_MyDataSet.AcceptChanges();
                ViewState["MM_TConsumption_DataSet"] = Sql_MyDataSet;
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TConsumption].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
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
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                cmbConsumptionType.SelectedIndex = 0;
                txtRemark.Text = "";
                ViewState["StatusID"] = 0;
                ViewState["ItemConsumptionID"] = 0;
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
                txtReferenceNumber.Text = "";
                dtpTransactionDate.SelectedDate = null;
                dtpEntryDate.SelectedDate = null;

                cmbEmployee.SelectedValue = "0";

                ViewState["AutomaticNumberingSystem"] = true;
                lblTransactionNumber.Font.Bold = true;
                lblTransactionNumber.Font.Italic = true;
                rqfvTransactionnumber.Enabled = true;
                dtpEntryDate.SelectedDate = null;
                dtpTransactionDate.SelectedDate = null;
                lnkbtnViewErrorDetails.Visible = false;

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
                cmbCostCenter.SelectedValue = "";
                //Reference Controls 
                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                ActivateRelatedButtons();
                Session["MM_TConsumption_DataAdapter"] = null;
                ViewState["MM_TConsumption_DataSet"] = null;
                Session[BL_Common.Common.Const_ItemAttribute_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TConsumption)] = null;

                ViewState["ItemRequest_Detail_SerialNo"] = 0;
                ViewState["Set_Edit_Delete_Column"] = true;

                Set_Grid_Value_From_DataSet(0, Convert.ToInt32(ViewState["ModuleReferenceID"]), Convert.ToInt32(ViewState["ItemConsumptionID"]), false);

                Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                ViewState["DepartmentSet"] = "";
                hdfSoftwareSubComponentID.Value = "";
                hdfModuleID.Value = "";
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TConsumption)] = null;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ConsumptionReturn].Visible = false;

                ViewState["MM_TItemConsumption_UploadErrorDetails"] = null;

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

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TConsumption), objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbConsumptionType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.MM_TConsumption, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, false);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbEmployee, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt32(objLogin_Information.LoginOrganizationUnitID), 1,objLogin_Information.LoginUserID,objLogin_Information.LoginCompanyID);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCostCenter, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.CTRL_TCommonCostCenter, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
        }
        #endregion

        #region Set_MultiLanguage_Attribute
        //protected void Set_MultiLanguage_Attribute()
        //{
        //    // " + ViewState["grdSupplierItemInformation_ItemsCount"].ToString() + ", false, " + grdItemInformation.ID + ")");
        //    btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TConsumption) + ",'" + ViewState["ItemConsumptionID"].ToString() + "','" + ViewState["ModuleReferenceID"] + "',0,true,0)");
        //    //btnLanguage_Top.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TConsumption) + ",'" + ViewState["ItemConsumptionID"].ToString() + "','" + ViewState["ModuleReferenceID"] + "',0,true,0)");
        //}

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            //ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Material_Management) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TConsumption) + ",'" + ViewState["ItemConsumptionID"].ToString() + "','" + ViewState["ModuleReferenceID"] + "',0,true,0)", true);
            ScriptManager.RegisterStartupScript(page, page.GetType(), "MultiLanguageWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Material_Management) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TConsumption) + ",'" + ViewState["ItemConsumptionID"].ToString() + "','" + ViewState["ModuleReferenceID"] + "',0,true,0)", true);
        }

        #endregion

        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TConsumption, txtTransactionnumber, txtTransactionnumber.ID, imgbtnTransactionnumber.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnitCode.ID, "", 0, "");

            //By Vikram
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtNumberingSystem, txtNumberingSystem.ID, "NOBUTTON", "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TConsumption);
        }

        #endregion

        #region Insert_Record

        private int Insert_Record(bool varFromAuthorized, out string varItemRequestTransactionNumber)
        {
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            varItemRequestTransactionNumber = "";
            int varItemconsumptionlID = 0;
            int varItemRequestReferenceID = 0;
            int varError_Number = 0;

            try
            {

                varError_Number = objWS_MaterialManagement.MM_TConsumption_Insert(
                                        Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                                        Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                                        Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue),
                                        txtTransactionnumber.Text.Trim(),
                                        Convert.ToDateTime(dtpTransactionDate.SelectedDate),
                                        txtReferenceNumber.Text.Trim(),
                                        Convert.ToDateTime(dtpEntryDate.SelectedDate),
                                        Convert.ToInt16(cmbConsumptionType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbConsumptionType.SelectedValue),

                                         txtRemark.Text.Trim(), txtReversalNumber.Text,
                                        Convert.ToDateTime(txtReversalDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtReversalDate.Text))), txtReversalRemark.Text,
                                         (bool)ViewState["AutomaticNumberingSystem"],
                                        out varItemRequestTransactionNumber,
                                        out varItemconsumptionlID,
                                        out varItemRequestReferenceID,
                                        (ViewState["MM_TConsumption_Detail"] as DataSet), varFromAuthorized);


                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }

                    ViewState["FromAuthorized"] = varFromAuthorized;
                    ViewState["ItemRequestTransactionNumber"] = varItemRequestTransactionNumber;
                    txtTransactionnumber.Text = varItemRequestTransactionNumber;
                    ViewState["Search_From_TextChange"] = true;
                    btnSearch_Click(null, null);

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
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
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
            Sql_MyDataSet = (DataSet)ViewState["MM_TConsumption_DataSet"];
            pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

            int varError_Number = 0;
            try
            {
                varError_Number = objWS_MaterialManagement.MM_TConsumption_Update(
                                            Convert.ToInt32(ViewState["ItemConsumptionID"]),
                                            Convert.ToInt32(ViewState["ModuleReferenceID"]),
                                            txtTransactionnumber.Text.Trim(),
                                            Convert.ToDateTime(dtpTransactionDate.SelectedDate),
                                            txtReferenceNumber.Text.Trim(),
                                            Convert.ToDateTime(dtpEntryDate.SelectedDate),
                                             txtRemark.Text.Trim(),
                                            (bool)ViewState["AutomaticNumberingSystem"],
                                            (ViewState["MM_TConsumption_Detail"] as DataSet), varFromAuthorized);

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
                        Session[BL_Common.Common.Const_ItemAttribute_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TConsumption)] = null;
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
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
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
            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TConsumption, Convert.ToInt32(ViewState["ItemConsumptionID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ItemConsumptionID"]), Convert.ToInt32(ViewState["ModuleReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ModuleReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled), 0, false, 0, null, null) == 0)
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

        #region
        protected void Reverse_Record()
        {
            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TConsumption, Convert.ToInt32(ViewState["ItemConsumptionID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ItemConsumptionID"]), Convert.ToInt32(ViewState["ModuleReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ModuleReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse), 0, false, 0, null, null) == 0)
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
                lnkbtnUploadDocument.Attributes.Add("OnClick", "Open_ScanDocument('" + Convert.ToInt32(ViewState["ItemConsumptionID"]) + "','" + Convert.ToInt32(ViewState["ReferenceID"]) + "'," + (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TConsumption + "," + 0 + ")");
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


                if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                {
                    ViewState["Set_Edit_Delete_Column"] = true;
                    ajxmngr.Alert("Item Consumption is available only for 'Organization Unit' Login");
                    lblMessage.Text = "Item Consumption is available only for 'Organization Unit' Login";
                    return;
                }

                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                try
                {
                    SQL_MyScreenInitialInformation_DataSet = objWS_MaterialManagement.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.MM_TConsumption);
                    ViewState["MM_TConsumption_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;


                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["AutomaticNumberingSystem"] = false;

                    ViewState["StatusID"] = 0;
                    ViewState["ItemConsumptionID"] = 0;
                    ViewState["ModuleReferenceID"] = objLogin_Information.LoginReferenceID;
                    ViewState["DepartmentSet"] = "";
                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["ItemRequest_Detail_SerialNo"] = 0;
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    Fill_Combo();
                    Set_Value_To_DateTime_Controls();
                    Set_Default_Value_In_Controls();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    // ViewState["IsErrorDataFoundExcel"] = false;
                    lnkbtnViewErrorDetails.Visible = false;
                    ActivateRelatedButtons();
                    Set_Validator_Error_Message();
                    Set_Grid_Value_From_DataSet_FirstTime();
                    Set_Operation_Button();
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ConsumptionReturn].Visible = false;
                    int CastceterID = new BL_Common.Form_Common_Method().fn_SetCostCenter_OUwise(objLogin_Information.LoginOrganizationUnitID);
                    if (CastceterID != 0)
                    {
                        cmbCostCenter.SelectedValue = Convert.ToString(CastceterID);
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
        }

        #region Operation Button
        protected void btnSave_Click(object sender, EventArgs e)
        {
            Save();
        }
        protected void btnPrint_Click(object sender, EventArgs e)
        {
            //objWS_Report = new WS_DentaSoft.WS_Reports();

            //BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            //objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //ReportDocument myReportDocument = new ReportDocument();

            //myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_MM_TConsumption.rpt"));
            //if (objWS_Report.Item_Request(Session, this, myReportDocument, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TConsumption, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(ViewState["ItemConsumptionID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ItemConsumptionID"]), Convert.ToInt32(ViewState["ModuleReferenceID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ModuleReferenceID"]),
            //    (ViewState["MM_TConsumption_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            //{
            //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
            //    return;
            //}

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
                    SearchResult = objWS_MaterialManagement.MM_TConsumption_Search(0, 0, 0, 0, txtTransactionnumber.Text.Trim(), objLogin_Information.NullDate, "", objLogin_Information.NullDate, 0, "", objLogin_Information.NullDate, "", "", out Sql_MyDataSet, out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {

                    SearchResult = objWS_MaterialManagement.MM_TConsumption_Search(
                                            Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                                            0,
                                            Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                                            Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue),
                                            txtTransactionnumber.Text.Trim(),
                                            Convert.ToDateTime(dtpTransactionDate.SelectedDate == null ? objLogin_Information.NullDate : dtpTransactionDate.SelectedDate),
                                            txtReferenceNumber.Text.Trim(),
                                            Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate),
                                            Convert.ToInt16(cmbConsumptionType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbConsumptionType.SelectedValue),
                                            txtReversalNumber.Text, Convert.ToDateTime(txtReversalDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtReversalDate.Text))),
                                            txtReversalRemark.Text, txtRemark.Text.Trim(),
                                            out Sql_MyDataSet, out SQL_MyDataAdapter
                                            );

                }
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["MM_TConsumption_DataSet"] = Sql_MyDataSet;
                    Session["MM_TConsumption_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                    ViewState["ScreenInEditMode"] = true;



                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();

                    lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TConsumption].Rows.Count.ToString()) + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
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
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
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
            //if (Convert.ToBoolean(ViewState["Delete_Confirmation"]) == false)
            //{
            //    BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteConfirmation]["Description"].ToString(), btnDelete.ID, hdfSoftwareSubComponentID.ID);
            //    ViewState["Delete_Confirmation"] = true;
            //    return;
            //}
            //if (Convert.ToBoolean(ViewState["Delete_Confirmation"]) == true)
            //{
            //    ViewState["Delete_Confirmation"] = false;
            //    if ((hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' })[1] == "" ? false : Convert.ToBoolean(hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' })[1])) == false)
            //    {
            //        hdfSoftwareSubComponentID.Value = "";
            //        return;
            //    }
            //    hdfSoftwareSubComponentID.Value = "";
            //    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            //    int varError_Number = 0;

            //    DataSet Sql_MyDataSet = new DataSet();

            //    try
            //    {
            //        if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Delete) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            //        {
            //            Sql_MyDataSet = (ViewState["MM_TConsumption_DataSet"] as DataSet);
            //            int varTotalCount = (ViewState["MM_TConsumption_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TConsumption].Rows.Count;
            //            int varDeletedItemConsumptionID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TConsumption].Rows[(int)ViewState["DataSet_RowCounter"]]["ItemConsumptionID"]);
            //            int varDeletedReferenceID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TConsumption].Rows[(int)ViewState["DataSet_RowCounter"]]["ReferenceID"]);
            //            //$$$ If delete from dataset is successful
            //            if (Delete_From_DataSet(Sql_MyDataSet))
            //            {
            //                //*** Screen wise changes for parameter
            //                varError_Number = objWS_MaterialManagement.MM_TConsumption_Delete(varDeletedItemConsumptionID, varDeletedReferenceID);

            //                //$$$ If delete from database is successful
            //                if (varError_Number == 0)
            //                {
            //                    Sql_MyDataSet.AcceptChanges();
            //                    ViewState["MM_TConsumption_DataSet"] = Sql_MyDataSet;

            //                    //$$$ If only one record was present and that was deleted suceessfully.
            //                    if ((varTotalCount == 1) && ((int)ViewState["DataSet_RowCounter"] == BL_Common.Common.Const_On_First_Record))
            //                    {
            //                        Clear_Page_Control();
            //                        Set_Operation_Button();
            //                    }
            //                    else
            //                    {
            //                        //$$$ If last record was deleted and that was deleted suceessfully.
            //                        if (varTotalCount == ((int)ViewState["DataSet_RowCounter"] + 1))
            //                        {
            //                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
            //                        }
            //                        Set_Control_Value_From_DataSet();
            //                        Set_Operation_Button();

            //                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
            //                    }
            //                }
            //                //$$$ If delete from database is not successful
            //                else
            //                {
            //                    if (varError_Number == BL_Common.Common.Const_Foreign_Key_Violation)
            //                    {
            //                        Sql_MyDataSet.RejectChanges();
            //                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteKey]["Description"].ToString());
            //                    }
            //                    else
            //                    {
            //                        Sql_MyDataSet.RejectChanges();
            //                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
            //                    }
            //                }
            //            }
            //            //$$$ If delete from dataset is not successful
            //            else
            //            {
            //                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
            //            }
            //        }
            //    }
            //    catch
            //    {
            //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
            //        Sql_MyDataSet.RejectChanges();
            //        //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
            //    }
            //    finally
            //    {
            //        objWS_MaterialManagement = null;
            //        Sql_MyDataSet = null;
            //    }
            //}
        }

        protected void btnAuthorize_Click(object sender, EventArgs e)
        {
            //Common_Set_RecordStatus((short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TConsumption, Convert.ToInt32(ViewState["ItemConsumptionID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), (short)objLogin_Information.LoginUserID, false, false);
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
                bool return_value = false;

                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

                string varItemRequestTransactionNumber = "";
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
                                    varError_Number = Insert_Record(false, out varItemRequestTransactionNumber);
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
                    if ((bool)ViewState["ScreenInEditMode"] == true)
                    {
                        ajxmngr.Alert(ex.Message);
                        // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                    }
                    else
                    {
                        ajxmngr.Alert(ex.Message);
                        //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                    }
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
                finally
                {
                    objWS_MaterialManagement.Dispose();
                }
                return return_value;
            }
            else
            {
                return false;
            }
        }

        protected void btnSaveAndAuthorize_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {

                string varItemRequestTransactionNumber = "";
                int varError_Number = 0;
                DataSet Sql_MyDataSet = new DataSet();
                Sql_MyDataSet = (DataSet)ViewState["MM_TConsumption_DataSet"];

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
                                    varError_Number = Insert_Record(true, out varItemRequestTransactionNumber);
                                    if (varError_Number == 0)
                                    {
                                        Clear_Page_Control(true);
                                        Set_Operation_Button();
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + varItemRequestTransactionNumber;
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
                            case (byte)BL_Common.Common.Enum_Common_Status.Reverse:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReverseCannotSaveandAuthorize]["Description"].ToString());
                                }
                                break;
                        }
                    }

                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendmentFail]["Description"].ToString());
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
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedFailed]["Description"].ToString());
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
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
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
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["MM_TConsumption_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);


                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TConsumption].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        ViewState["MM_TConsumption_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TConsumption].Rows.Count)
                        {
                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                        }
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();

                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TConsumption].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshSuccessful]["Description"].ToString();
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
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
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
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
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
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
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
                if (((varMoveToRecordCounter + 1) <= (ViewState["MM_TConsumption_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TConsumption].Rows.Count) && ((varMoveToRecordCounter) >= 0))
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
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnGo);
            }
        }
        #endregion

        protected void ReferenceDocItemDetails_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdItemInformation.DataSource = (DataSet)ViewState["MM_TConsumption_Detail"];
            }
        }

        #region Grid ItemInformation
        protected void grdItemInformation_PreRender(object source, EventArgs e)
        {
            //if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true && (Convert.ToBoolean(ViewState["ConfirmationPostBack_GetDetail"]) == true))
            //{
            //    for (int i = 0; i < grdItemInformation.Items.Count; i++)
            //    {
            //        if (Convert.ToBoolean((ViewState["MM_TConsumption_Detail"] as DataSet).Tables[0].Rows[i][pconst_grdItemInformation_ProductStructerDetailWise]) == true)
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
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdItemInformation, (ViewState["MM_TConsumption_Detail"] as DataSet).Tables[pconstDataSet_Table_MM_TConsumptionDetail], pconst_grdItemInformation_Edit, pconst_grdItemInformation_Delete, i);

                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, null, grdItemInformation, pconst_grdItemInformation_SerialNo, pconst_grdItemInformation_Units, pconst_grdItemInformation_CreationDate, pconst_grdItemInformation_ModificationDate);
        }

        protected void grdItemInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdItemInformation.DataSource = (DataSet)ViewState["MM_TConsumption_Detail"];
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

                (item[pconst_grdItemInformation_ConsumableUnits].Controls[0] as RadNumericTextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_ConsumableUnits].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdItemInformation_Rate].Controls[0] as RadNumericTextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_Rate].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdItemInformation_Amount].Controls[0] as RadNumericTextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_Amount].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdItemInformation_BasedOn].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_BasedOn].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                //New Changes As per Shelves Inventory on 17.10.2018 By Vivek
                (item[pconst_grdItemInformation_ShelvesCode].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_ShelvesCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdItemInformation_Shelves].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_Shelves].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                if (ViewState["MM_TConsumption_DataSet"] != null)
                {
                    if (Convert.ToByte((ViewState["MM_TConsumption_DataSet"] as DataSet).Tables[0].Rows[0]["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Authorize || Convert.ToByte(cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.Reverse)
                    {
                        (item[pconst_grdItemInformation_Units].Controls[0] as RadNumericTextBox).Enabled = false;
                    }
                    else
                    {
                        (item[pconst_grdItemInformation_Units].Controls[0] as RadNumericTextBox).Enabled = true;
                    }
                }
                else
                {
                    (item[pconst_grdItemInformation_Units].Controls[0] as RadNumericTextBox).Enabled = true;
                }
                //if (cmbCostCenter.Enabled == false)
                //{
                //    (item[pconst_grdItemInformation_CostCenterID].Controls[0] as RadComboBox).Enabled = false;
                //    (item[pconst_grdItemInformation_CostCenterID].Controls[0] as RadComboBox).BorderStyle = BorderStyle.None;
                //}
                int varModuleDetailID = Convert.ToInt32((item[pconst_grdItemInformation_ItemConsumptiondetailID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdItemInformation_ItemConsumptiondetailID].Controls[0] as RadNumericTextBox).Text);

                if (varModuleDetailID == 0 && cmbEmployee.Items.Count > 0)
                {
                    (item[pconst_grdItemInformation_EmployeeID].Controls[0] as RadNumericTextBox).Text = cmbEmployee.SelectedValue;
                    (item[pconst_grdItemInformation_EmployeeCode].Controls[0] as TextBox).Text = (cmbEmployee.Items[cmbEmployee.SelectedIndex].FindControl("lblECode") as Label).Text;
                    (item[pconst_grdItemInformation_Employee].Controls[0] as TextBox).Text = (cmbEmployee.Items[cmbEmployee.SelectedIndex].FindControl("lblEDescription") as Label).Text;
                }
                if (varModuleDetailID == 0 && cmbCostCenter.Items.Count > 0)
                {
                    (item[pconst_grdItemInformation_CostCenterID].Controls[0] as RadNumericTextBox).Text = cmbCostCenter.SelectedValue;
                    (item[pconst_grdItemInformation_CostCenter].Controls[0] as TextBox).Text = cmbCostCenter.Text;
                }

                //if ((item[pconst_grdItemInformation_BasedOn].Controls[0] as TextBox).Text == "Process")
                //{
                //    (item[pconst_grdItemInformation_DptDescription].Controls[0] as RadComboBox).SelectedValue = Convert.ToInt32(0).ToString();
                //    (item[pconst_grdItemInformation_DptDescription].Controls[0] as TextBox).Enabled = false;
                //}
                (item[pconst_grdItemInformation_SerialNo].Controls[0] as TextBox).Text = (grdItemInformation.Items.Count + 1).ToString();
                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdItemInformation_BarcodeNo].Controls[0] as TextBox), (item[pconst_grdItemInformation_Remark].Controls[0] as TextBox));


                if ((item[pconst_grdItemInformation_BasedOn].Controls[0] as TextBox).Text == "Department")
                {
                    //grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_DepartmentId].UniqueName = "DepartmentId#";
                    (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_DepartmentId].UniqueName].Controls[0] as RadComboBox).Enabled = true;
                    string commaSeparatorItems = (item["DepartmentItems"].Controls[0] as TextBox).Text;//My_DataRow["DepartmentItems"].ToString();
                    if (commaSeparatorItems != "")
                    {
                        commaSeparatorItems = "," + commaSeparatorItems;
                        string[] arrItems = commaSeparatorItems.TrimEnd(',').Split(',').ToArray();

                        for (int i = 0; i < (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_DepartmentId].UniqueName].Controls[0] as RadComboBox).Items.Count; i++)
                        {
                            (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_DepartmentId].UniqueName].Controls[0] as RadComboBox).Items[i].Visible = true;
                            if (!arrItems.Contains((item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_DepartmentId].UniqueName].Controls[0] as RadComboBox).Items[i].Text))
                            {
                                (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_DepartmentId].UniqueName].Controls[0] as RadComboBox).Items[i].Visible = false;
                            }

                        }
                        (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_DepartmentId].UniqueName].Controls[0] as RadComboBox).Enabled = true;
                    }

                }
                else
                {

                    //grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_DepartmentId].UniqueName = "DepartmentId";
                    (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_DepartmentId].UniqueName].Controls[0] as RadComboBox).Enabled = false;
                    for (int i = 0; i < (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_DepartmentId].UniqueName].Controls[0] as RadComboBox).Items.Count; i++)
                    {

                        if ((item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_DepartmentId].UniqueName].Controls[0] as RadComboBox).Items[i].Text != "")
                        {
                            (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_DepartmentId].UniqueName].Controls[0] as RadComboBox).Items[i].Visible = false;
                        }

                    }
                    (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_DepartmentId].UniqueName].Controls[0] as RadComboBox).SelectedIndex = 0;
                    (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_DepartmentId].UniqueName].Controls[0] as RadComboBox).Enabled = false;
                }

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


                ((e.Item as GridEditableItem)[pconst_grdItemInformation_Employee].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdItemInformation_Employee].Controls[0] as TextBox).TextChanged += new EventHandler(txtRequisitionerEmployeeCode_TextChanged);
                //  BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, ((e.Item as GridEditableItem)[pconst_grdItemInformation_Employee].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_EmployeeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                ((e.Item as GridEditableItem)[pconst_grdItemInformation_Units].Controls[0] as RadNumericTextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdItemInformation_Units].Controls[0] as RadNumericTextBox).TextChanged += new EventHandler(txtUnits_TextChanged);
                //Start..Srinivas
                //if (((e.Item as GridEditableItem)[pconst_grdItemInformation_BasedOn].Controls[0] as TextBox).Text == "Department")
                //{
                //    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_DepartmentId].UniqueName = "DepartmentId#";

                //}
                //else
                //{
                //    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_DepartmentId].UniqueName = "DepartmentId";
                //}
                ((e.Item as GridEditableItem)[pconst_grdItemInformation_DepartmentId].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdItemInformation_DepartmentId].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(Pg_mm_TConsumption_SelectedIndexChanged);
                //End..Srinivas


                ((e.Item as GridEditableItem)[pconst_grdItemInformation_CostCenter].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdItemInformation_CostCenter].Controls[0] as TextBox).TextChanged += new EventHandler(txtCostCenter_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter, ((e.Item as GridEditableItem)[pconst_grdItemInformation_CostCenter].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_CostCenter.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);
            }
        }



        protected void grdItemInformation_ItemCommand(object source, GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet = new DataSet();
            SQL_MyDataSet = (DataSet)ViewState["MM_TConsumption_DataSet"];
            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

            //if (cmbCostCenter.SelectedValue == "0")
            //{
            //    ajxmngr.Alert("Please Seletct Cost Center.");
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCostCenter);
            //    e.Canceled = true;
            //    return;
            //}
            int Status = Convert.ToInt32(cmbStatus.SelectedValue == "" ? "0" : cmbStatus.SelectedValue);
            if ((e.CommandName == RadGrid.EditCommandName) || (e.CommandName == RadGrid.DeleteCommandName))
            {
                int vara = Convert.ToInt32((grdItemInformation.Items[e.Item.ItemIndex][pconst_grdItemInformation_ItemConsumptiondetailID].Text == "" ? "0" : grdItemInformation.Items[e.Item.ItemIndex][pconst_grdItemInformation_ItemConsumptiondetailID].Text));
                if (vara != 0 && Status == 2)
                {
                    ajxmngr.Alert("Edit/Delete Not Allowed.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                    e.Canceled = true; return;
                }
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
                    BL_Common.Grid_Common_Function.Set_Serial_Number((ViewState["MM_TConsumption_Detail"] as DataSet).Tables[pconstDataSet_Table_MM_TConsumptionDetail], pconst_grdItemInformation_Edit, pconst_grdItemInformation_Delete, pconst_grdItemInformation_SerialNo);
                }
                ViewState["Enable_Edit_Delete_Column"] = true;
                if (e.CommandName != RadGrid.PerformInsertCommandName)
                {
                    ViewState["ItemRequest_Detail_SerialNo"] = 0;
                }

            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                ViewState["MM_TConsumption_Detail"] = null;
                ViewState["MM_TConsumption_Detail"] = (ViewState["MM_TConsumption_Detail"] as DataSet).Copy();
                ViewState["ItemRequest_Detail_SerialNo"] = 0;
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
                        ajxmngr.Alert((ViewState["MM_TConsumption_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                        e.Canceled = true;


                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    }
                }

            }
            if ((e.CommandName == RadGrid.CancelCommandName) || (e.CommandName == RadGrid.InitInsertCommandName))
            {
                ViewState["ItemRequest_Detail_SerialNo"] = 0;
            }
            if ((e.CommandName == RadGrid.EditCommandName) || (e.CommandName == "RowClick"))
            {
                ViewState["Enable_Edit_Delete_Column"] = true;
                ViewState["ItemRequest_Detail_SerialNo"] = grdItemInformation.Items[e.Item.ItemIndex][pconst_grdItemInformation_SerialNo].Text;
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
                    ajxmngr.Alert((ViewState["MM_TConsumption_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_BarcodeNo, false);
                }

                if (varColumnUniqueName == pconst_grdItemInformation_Units)
                {
                    ajxmngr.Alert((ViewState["MM_TConsumption_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_Units, false);
                }
                if (varColumnUniqueName == pconst_grdItemInformation_EmployeeID)
                {
                    ajxmngr.Alert((ViewState["MM_TConsumption_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_Employee, false);
                }
                if (varColumnUniqueName == grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_DepartmentId].UniqueName)
                {
                    ajxmngr.Alert("Please Select Department");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_DepartmentId].UniqueName, false);
                }

                if (varColumnUniqueName == pconst_grdItemInformation_DivisionID)
                {
                    ajxmngr.Alert("Please Select Division");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_DivisionID, false);
                }


                //if (varColumnUniqueName == pconst_grdItemInformation_CostCenterID)
                //{
                //    ajxmngr.Alert("Please Select Cost Center.");
                //    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_CostCenterID);
                //}

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
        }

        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["MM_TConsumption_Detail"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TConsumptionDetail].NewRow();
                    }
                    else
                    {
                        // DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TConsumptionDetail].Rows[e.Item.ItemIndex];
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex];
                    }

                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

                    if (DataSet_Row[pconst_grdItemInformation_ColIndex_DepartmentId].ToString() == "0" && DataSet_Row[pconst_grdItemInformation_ColIndex_BasedOn].ToString() == "Department")
                    {
                        varCompulsary_Column_UniqueName = "DepartmentId";
                        Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                        e.Canceled = true;
                    }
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
                                DataSet_Row[pconst_grdItemInformation_ItemConsumptiondetailID] = 0;
                                DataSet_Row[pconst_grdItemInformation_SerialNo] = grdItemInformation.Items.Count + 1;
                                ViewState["ItemRequest_Detail_SerialNo"] = grdItemInformation.Items.Count + 1;
                                SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TConsumptionDetail].Rows.Add(DataSet_Row);

                                ViewState["MM_TConsumption_Detail"] = SQL_MyDataSet_Detail_Information;
                                grdItemInformation.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TConsumptionDetail].Rows.Count;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdItemInformation_Edit] = true;
                                ViewState["MM_TConsumption_Detail"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdItemInformation.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["MM_TConsumption_Detail"];
                    ViewState["Item_Deleted"] = !Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TConsumptionDetail].Rows[e.Item.ItemIndex][pconst_grdItemInformation_Delete]);
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TConsumptionDetail].Rows[e.Item.ItemIndex][pconst_grdItemInformation_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TConsumptionDetail].Rows[e.Item.ItemIndex][pconst_grdItemInformation_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TConsumptionDetail].Rows[e.Item.ItemIndex][pconst_grdItemInformation_Delete].ToString()));
                    ViewState["MM_TConsumption_Detail"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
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
            GridEditableItem varGridEditableItem = (sender as RadNumericTextBox).NamingContainer as GridEditableItem;
            if ((varGridEditableItem[pconst_grdItemInformation_BarcodeNo].Controls[0] as TextBox).Text == "")
            {
                ajxmngr.Alert("Please Scan Barcode first !");
                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varGridEditableItem.ItemIndex, pconst_grdItemInformation_BarcodeNo, false);
                return;
            }
            if (CheckforAvailable_Units(varGridEditableItem, (sender as RadNumericTextBox), varGridEditableItem.ItemIndex,
            Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_BarcodeID].Controls[0] as RadNumericTextBox).Text),
            Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_BarcodeDetailID].Controls[0] as RadNumericTextBox).Text),
            (varGridEditableItem[pconst_grdItemInformation_BarcodeNo].Controls[0] as TextBox).Text,
            Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text),
            Convert.ToDecimal((sender as RadNumericTextBox).Text),
            Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ShelvesID].Controls[0] as RadNumericTextBox).Text), //New Changes As per Shelves Inventory on 17.10.2018 By Vivek
            Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_BarcodeshelvesID].Controls[0] as RadNumericTextBox).Text)
            ) == true)
            {
                //BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varGridEditableItem.ItemIndex, pconst_grdItemInformation_Employee, true);
                if ((varGridEditableItem[pconst_grdItemInformation_BasedOn].Controls[0] as TextBox).Text == "Process")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Employee].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, sender as DropDownList);
                }
            }
        }


        //int itemID = 0;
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
                 0, (sender as TextBox).Text.Trim(), (int)BL_Common.Common.Enum_SituationID.TwentyOne);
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
                (varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked = false;
                (varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_Units].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_Amount].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_BasedOn].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_TransactionDate].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_ShelvesID].Controls[0] as RadNumericTextBox).Text = ""; //New Changes As per Shelves Inventory on 17.10.2018 By Vivek
                (varGridEditableItem[pconst_grdItemInformation_ShelvesCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_Shelves].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_BarcodeshelvesID].Controls[0] as RadNumericTextBox).Text = "";
                return;
            }
            //
            if (Convert.ToInt16(cmbConsumptionType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemConsumption))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.TwentyOne, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem_Barcode, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow,
                objLogin_Information.LoginCompanyID, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, 0, (sender as TextBox).Text.Trim(), false, false, 0, 0, 0, BL_Common.Common.Enum_SituationID.TwentyOne);

            }
            else
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.TwentyOne, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem_Barcode, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow,
                objLogin_Information.LoginCompanyID, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, 0, (sender as TextBox).Text.Trim(), false, false, 0, 0, 0, BL_Common.Common.Enum_SituationID.TwentyOne);

            }

            //itemID = Convert.ToInt32(My_DataRow["ID"].ToString());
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
            (varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as RadNumericTextBox).Text = My_DataRow["Rate"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_Units].Controls[0] as RadNumericTextBox).Text = My_DataRow["ConsumableUnits"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_Amount].Controls[0] as RadNumericTextBox).Text =
                (
                Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as RadNumericTextBox).Text == "" ? "0" :
                (varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as RadNumericTextBox).Text) *
                Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_Units].Controls[0] as RadNumericTextBox).Text == "" ? "0" :
                (varGridEditableItem[pconst_grdItemInformation_Units].Controls[0] as RadNumericTextBox).Text)
                ).ToString();
            (varGridEditableItem[pconst_grdItemInformation_BasedOn].Controls[0] as TextBox).Text = My_DataRow["BasedOn"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_TransactionDate].Controls[0] as TextBox).Text = My_DataRow["TransactionDate1"].ToString();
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
                    (varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_Units].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_Amount].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_BasedOn].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_TransactionDate].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_ShelvesID].Controls[0] as RadNumericTextBox).Text = "";//New Changes As per Shelves Inventory on 17.10.2018 By Vivek
                    (varGridEditableItem[pconst_grdItemInformation_ShelvesCode].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_Shelves].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_BarcodeshelvesID].Controls[0] as RadNumericTextBox).Text = "";
                    return;
                }

                string msg = "";
                if (msg != "")
                {

                }
                else
                {
                    if (Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_Units].Controls[0] as RadNumericTextBox).Text == "" ? "0" : (varGridEditableItem[pconst_grdItemInformation_Units].Controls[0] as RadNumericTextBox).Text) == 0)
                    {
                        //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Units].Controls[0] as RadNumericTextBox));
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varGridEditableItem.ItemIndex, pconst_grdItemInformation_Units, false);

                    }


                    else
                    {
                        // BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Employee].Controls[0] as TextBox));
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varGridEditableItem.ItemIndex, pconst_grdItemInformation_Employee, false);
                    }
                    if ((varGridEditableItem[pconst_grdItemInformation_BasedOn].Controls[0] as TextBox).Text == "Department")
                    {
                        ViewState["DepartmentSet"] = "";
                        //grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_DepartmentId].UniqueName = "DepartmentId#";
                        (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_DepartmentId].UniqueName].Controls[0] as RadComboBox).Enabled = true;
                        string commaSeparatorItems = My_DataRow["DepartmentItems"].ToString();
                        ViewState["DepartmentSet"] = My_DataRow["DepartmentItems"].ToString();
                        (varGridEditableItem["DepartmentItems"].Controls[0] as TextBox).Text = commaSeparatorItems;
                        if (commaSeparatorItems != "")
                        {
                            commaSeparatorItems = "," + commaSeparatorItems;
                            string[] arrItems = commaSeparatorItems.TrimEnd(',').Split(',').ToArray();

                            for (int i = 0; i < (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_DepartmentId].UniqueName].Controls[0] as RadComboBox).Items.Count; i++)
                            {
                                (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_DepartmentId].UniqueName].Controls[0] as RadComboBox).Items[i].Visible = true;
                                if (!arrItems.Contains((varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_DepartmentId].UniqueName].Controls[0] as RadComboBox).Items[i].Text))
                                {
                                    (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_DepartmentId].UniqueName].Controls[0] as RadComboBox).Items[i].Visible = false;
                                }

                            }
                            (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_DepartmentId].UniqueName].Controls[0] as RadComboBox).SelectedIndex = 0;
                            (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_DepartmentId].UniqueName].Controls[0] as RadComboBox).Enabled = true;
                        }

                    }
                    else
                    {

                        (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_DepartmentId].UniqueName].Controls[0] as RadComboBox).Enabled = false;
                        //grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_DepartmentId].UniqueName = "DepartmentId";
                        for (int i = 0; i < (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_DepartmentId].UniqueName].Controls[0] as RadComboBox).Items.Count; i++)
                        {

                            if ((varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_DepartmentId].UniqueName].Controls[0] as RadComboBox).Items[i].Text != "")
                            {
                                (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_DepartmentId].UniqueName].Controls[0] as RadComboBox).Items[i].Visible = false;
                            }

                        }
                        (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_DepartmentId].UniqueName].Controls[0] as RadComboBox).SelectedIndex = 0;
                        (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_DepartmentId].UniqueName].Controls[0] as RadComboBox).Enabled = false;
                    }

                    //if ((varGridEditableItem[pconst_grdItemInformation_Employee].Controls[0] as TextBox).Text != "" && (varGridEditableItem[pconst_grdItemInformation_BasedOn].Controls[0] as TextBox).Text != "Department")
                    //{
                    //    ShowEmployeeToolTip(varGridEditableItem);
                    //}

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
            if ((ViewState["MM_TConsumption_Detail"] as DataSet).Tables[pconstDataSet_Table_MM_TConsumptionDetail].Rows.Count != 0)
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
                    //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TConsumption, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator,
                        BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid,
                        (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemConsumption, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);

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
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, (sender as TextBox).Text.Trim(), true, false, HttpUtility.UrlEncode(pconst_grdItemInformation_EmployeeCode.ToString()), out My_DataRow
               , (byte)BL_Common.Common.Enum_SituationID.Four, 0, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID);

            string emp = (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Employee].UniqueName].Controls[0] as TextBox).Text;
            (varGridEditableItem[pconst_grdItemInformation_EmployeeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_EmployeeCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_Employee].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            if ((varGridEditableItem[pconst_grdItemInformation_EmployeeID].Controls[0] as RadNumericTextBox).Text == "" && emp != "")
            {
                ajxmngr.Alert("No Records found");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Employee].Controls[0] as TextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_DivisionID].Controls[0] as RadComboBox));
            }
            hdfSearchComponent.Value = "";
            ViewState["SearchComponentButtonClicked"] = false;
            //tooltip
            //if ((varGridEditableItem[pconst_grdItemInformation_Employee].Controls[0] as TextBox).Text != "" && (varGridEditableItem[pconst_grdItemInformation_BasedOn].Controls[0] as TextBox).Text == "Process")
            //{
            //    ShowEmployeeToolTip(varGridEditableItem);
            //}
        }


        protected void txtTransactionnumber_TextChange(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToBoolean(ViewState["ImageButtonClicked"]) == true)
            {
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One,
                    false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TConsumption,
                    txtTransactionnumber.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtTransactionnumber.ID, out My_DataRow,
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


        #region Set_Value_To_DateTime_Controls

        public void Set_Value_To_DateTime_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            dtpTransactionDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            dtpEntryDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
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

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid,
                    (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemConsumption, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);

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

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtCostCenter_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_CostCenter].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtCostCenter_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_CostCenter].Controls[0] as TextBox), e);
                    }

                }
            }
        }
        protected void txtCostCenter_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Controlling, (short)BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_CostCenter.ToString()), out My_DataRow);
            (varGridEditableItem[pconst_grdItemInformation_CostCenterID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_CostCenter].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();

            ViewState["SearchComponentButtonClicked"] = false;
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_CostCenter].Controls[0] as TextBox));

            if ((varGridEditableItem[pconst_grdItemInformation_CostCenterID].Controls[0] as RadNumericTextBox).Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_CostCenter].Controls[0] as TextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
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

            // BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TConsumption, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator,
                BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid,
                (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemConsumption, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);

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
                        if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TConsumption), (ViewState["MM_TConsumption_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TConsumption);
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

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter:
                                    {
                                        if (varSearchComponent_Grid[2] == grdItemInformation.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdItemInformation_CostCenter)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_CostCenterID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_CostCenter].Controls[0] as TextBox);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_17, varSearchComponent.Length);
                                                if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_CostCenterID].Controls[0] as RadNumericTextBox).Text == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, objLogin_Information.MultiLanguageSupported == true ? ((e1.Item as GridEditableItem)[pconst_grdItemInformation_CostCenter].Controls[0] as TextBox) : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_CostCenter].Controls[0] as TextBox));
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
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem_Barcode:
                                    {
                                        if (varSearchComponent_Grid[2] == grdItemInformation.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdItemInformation_ItemCode)
                                            {
                                                ////Vivek~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_BarcodeshelvesID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_BarcodeDetailID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_Item].Controls[0] as TextBox);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_BarcodeID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_BarcodeNo].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ConsumedUnits].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_Rate].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_Units].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ConsumableUnits].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_TransactionDate].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_BasedOn].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_DepartmentItems].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ShelvesID].Controls[0] as RadNumericTextBox); //New Changes As per Shelves Inventory on 17.10.2018 By Vivek
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ShelvesCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_Shelves].Controls[0] as TextBox);

                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[0]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);//Vivek
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[0]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_6, varSearchComponent.Length);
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
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Rate].Controls[0] as RadNumericTextBox).Text = "";
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Units].Controls[0] as RadNumericTextBox).Text = "";
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Amount].Controls[0] as RadNumericTextBox).Text = "";
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_BasedOn].Controls[0] as TextBox).Text = "";
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_TransactionDate].Controls[0] as TextBox).Text = "";
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_DepartmentItems].Controls[0] as TextBox).Text = "";////Vivek~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ShelvesID].Controls[0] as RadNumericTextBox).Text = ""; //New Changes As per Shelves Inventory on 17.10.2018 By Vivek
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ShelvesCode].Controls[0] as TextBox).Text = "";
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Shelves].Controls[0] as TextBox).Text = "";
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_BarcodeshelvesID].Controls[0] as RadNumericTextBox).Text = "";
                                                        return;
                                                    }

                                                    ////Vivek~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
                                                    if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_BasedOn].Controls[0] as TextBox).Text == "Department")
                                                    {
                                                        //grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_DepartmentId].UniqueName = "DepartmentId#";
                                                        ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_DepartmentId].UniqueName].Controls[0] as RadComboBox).Enabled = true;
                                                        string commaSeparatorItems = ((e1.Item as GridEditableItem)[pconst_grdItemInformation_DepartmentItems].Controls[0] as TextBox).Text.ToString();//Vivek

                                                        ((e1.Item as GridEditableItem)["DepartmentItems"].Controls[0] as TextBox).Text = commaSeparatorItems;
                                                        if (commaSeparatorItems != "")
                                                        {
                                                            commaSeparatorItems = "," + commaSeparatorItems;
                                                            string[] arrItems = commaSeparatorItems.TrimEnd(',').Split(',').ToArray();

                                                            for (int i = 0; i < ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_DepartmentId].UniqueName].Controls[0] as RadComboBox).Items.Count; i++)
                                                            {
                                                                ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_DepartmentId].UniqueName].Controls[0] as RadComboBox).Items[i].Visible = true;
                                                                if (!arrItems.Contains(((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_DepartmentId].UniqueName].Controls[0] as RadComboBox).Items[i].Text))
                                                                {
                                                                    ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_DepartmentId].UniqueName].Controls[0] as RadComboBox).Items[i].Visible = false;
                                                                }

                                                            }
                                                            ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_DepartmentId].UniqueName].Controls[0] as RadComboBox).SelectedIndex = 0;
                                                            ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_DepartmentId].UniqueName].Controls[0] as RadComboBox).Enabled = true;
                                                        }

                                                    }
                                                    else
                                                    {

                                                        ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_DepartmentId].UniqueName].Controls[0] as RadComboBox).Enabled = false;
                                                        //grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_DepartmentId].UniqueName = "DepartmentId";
                                                        for (int i = 0; i < ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_DepartmentId].UniqueName].Controls[0] as RadComboBox).Items.Count; i++)
                                                        {

                                                            if (((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_DepartmentId].UniqueName].Controls[0] as RadComboBox).Items[i].Text != "")
                                                            {
                                                                ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_DepartmentId].UniqueName].Controls[0] as RadComboBox).Items[i].Visible = false;
                                                            }

                                                        }
                                                        ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_DepartmentId].UniqueName].Controls[0] as RadComboBox).SelectedIndex = 0;
                                                        ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_DepartmentId].UniqueName].Controls[0] as RadComboBox).Enabled = false;
                                                    }
                                                    ////Vivek~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~ end
                                                    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Amount].Controls[0] as RadNumericTextBox).Text = (
                                                        Convert.ToDecimal(((e1.Item as GridEditableItem)[pconst_grdItemInformation_Rate].Controls[0] as RadNumericTextBox).Text == "" ? "0" : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Rate].Controls[0] as RadNumericTextBox).Text) *
                                                        Convert.ToDecimal(((e1.Item as GridEditableItem)[pconst_grdItemInformation_Units].Controls[0] as RadNumericTextBox).Text == "" ? "0" : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Units].Controls[0] as RadNumericTextBox).Text)).ToString();

                                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, e1.Item.ItemIndex, pconst_grdItemInformation_Units, false);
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
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TConsumption:
                                    {
                                        if (varSearchComponent[2].ToString() == txtTransactionnumber.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfTransactionNumber);
                                            varControlArrayList.Add(txtTransactionnumber);
                                            varControlArrayList.Add(dtpTransactionDate);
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
                                                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid,
                                                    (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemConsumption, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);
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

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                    {
                                        if (varSearchComponent_Grid[2] == grdItemInformation.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdItemInformation_EmployeeCode)
                                            {

                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_EmployeeID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_EmployeeCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_Employee].Controls[0] as TextBox);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_EmployeeID].Controls[0] as RadNumericTextBox).Text == "")
                                                {
                                                    if (objLogin_Information.MultiLanguageSupported == true)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdItemInformation_EmployeeCode].Controls[0] as TextBox);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdItemInformation_Employee].Controls[0] as TextBox);
                                                    }
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdItemInformation_DivisionID].Controls[0] as RadComboBox);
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

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid,
                (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemConsumption, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);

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

        private bool CheckforAvailable_Units(GridEditableItem varGridEditableItem, RadNumericTextBox txt, int varIndex, int varBarcodeID, int varBarcodeDetailID, string BarcodeNo, int varItemID, decimal varUnits
            , int shelvesID, int BarcodeshelvesID)
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["MM_TConsumption_Detail"];
                object var;
                //var = SQL_MyDataSet_Detail_Information.Tables[0].Compute("sum(Units)", "Delete = false and BarcodeNo = '" + BarcodeNo + "'");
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
                varReturnValue = (objWS_MaterialManagement.MM_TConsumption_SavingValidations_Detail(
                   0,
                   objLogin_Information.LoginReferenceID, objLogin_Information.NullDate,
                    varBarcodeID,
                    varBarcodeDetailID,
                    BarcodeNo,
                    varItemID, 0,
                    shelvesID, BarcodeshelvesID));


                if (varReturnValue == 0 || (varUnits > varReturnValue && varReturnValue != 0))
                {
                    ajxmngr.Alert("Not enough units to consume");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varIndex, pconst_grdItemInformation_Units, true);
                    txt.Text = "";
                    return false;
                }
                else
                {
                    (varGridEditableItem[pconst_grdItemInformation_Amount].Controls[0] as RadNumericTextBox).Text =
                    (
                    Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as RadNumericTextBox).Text == "" ? "0" :
                    (varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as RadNumericTextBox).Text) *
                    Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_Units].Controls[0] as RadNumericTextBox).Text == "" ? "0" :
                    (varGridEditableItem[pconst_grdItemInformation_Units].Controls[0] as RadNumericTextBox).Text)
                    ).ToString();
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
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                int varIssuedUnis = Convert.ToInt32((item["Units#"].Controls[0] as RadNumericTextBox).Text == "" ? "0" :
                                                    (item["Units#"].Controls[0] as RadNumericTextBox).Text);
                int varAlreadyReturnUnis = Convert.ToInt32((item["ReturnUnits"].Controls[0] as RadNumericTextBox).Text == "" ? "0" :
                                                   (item["ReturnUnits"].Controls[0] as RadNumericTextBox).Text);
                int varReturnUnis = Convert.ToInt32((item["ConsumptionReturn"].FindControl("txtReturnUnits") as RadNumericTextBox).Text == "" ? "0" :
                                                    (item["ConsumptionReturn"].FindControl("txtReturnUnits") as RadNumericTextBox).Text);
                string varReson = (item["ConsumptionReturn"].FindControl("txtReason") as RadTextBox).Text;

                if (varReturnUnis == 0)
                {
                    ajxmngr.Alert("Please Provide Return Units");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item["ConsumptionReturn"].FindControl("txtReturnUnits") as RadNumericTextBox));

                    return;
                }
                if ((varReturnUnis + varAlreadyReturnUnis) > varIssuedUnis)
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
                int ItemConsumptionDetailID = Convert.ToInt32((item["ItemConsumptionDetailID"].Controls[0] as RadNumericTextBox).Text);
                int ReferenceID = Convert.ToInt32((item["ReferenceID"].Controls[0] as RadNumericTextBox).Text);
                int ItemConsumptionID = Convert.ToInt32((item["ItemConsumptionID"].Controls[0] as RadNumericTextBox).Text);
                int ItemID = Convert.ToInt32((item["ItemID#"].Controls[0] as RadNumericTextBox).Text);
                int BarcodeID = Convert.ToInt32((item["BarcodeID"].Controls[0] as RadNumericTextBox).Text);//Srinivas
                int BarcodeDetailID = Convert.ToInt32((item["BarcodeDetailID"].Controls[0] as RadNumericTextBox).Text);//Srinivas
                string BarcodeNo = (item["BarcodeNo"].Controls[0] as TextBox).Text;
                int ShelvesID = Convert.ToInt32((item["ShelvesID"].Controls[0] as RadNumericTextBox).Text);
                int BarcodeshelvesID = Convert.ToInt32((item["BarcodeshelvesID"].Controls[0] as RadNumericTextBox).Text);
                //New Changes As per Shelves Inventory on 17.10.2018 By Vivek

                if (objWS_MaterialManagement.MM_TConsumption_Update_ReturnUnits(ItemConsumptionDetailID, ReferenceID, ItemConsumptionID,
                    ItemID, BarcodeNo, varReturnUnis, varReson, objLogin_Information.LoginUserID, BarcodeID, BarcodeDetailID, ShelvesID, BarcodeshelvesID) == 0)
                {
                    ajxmngr.Alert("Updated successfully");
                    grdItemInformation.MasterTableView.ClearEditItems();
                    Set_Grid_Value_From_DataSet(0, Convert.ToInt32(ViewState["ModuleReferenceID"]), Convert.ToInt32(ViewState["ItemConsumptionID"]), false);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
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

        protected void dsDepartment_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsDepartment, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TConsumption, 0);
        }
        protected void dsDivision_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsDivision, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MDivision, objLogin_Information.LoginLanguageID, true);
        }

        //protected void dsCostCenter_Init(object sender, EventArgs e)
        //{
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsCostCenter, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.CTRL_TCommonCostCenter, objLogin_Information.LoginLanguageID, true);
        //}




        protected void lbl_ViewEmployeeUnits_Click(object sender, EventArgs e)
        {

            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            //tooltip
            if ((item[pconst_grdItemInformation_BarcodeNo].Controls[0] as TextBox).Text != "" && ((item[pconst_grdItemInformation_Employee].Controls[0] as TextBox).Text != "" || (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_DepartmentId].UniqueName].Controls[0] as RadComboBox).SelectedIndex != 0))
            {

                ShowEmployeeToolTip(item);

            }
            else
            {
                ajxmngr.Alert("Please provide Barcode and Employee/Department to View History");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as LinkButton));
            }
        }
        //Start...Srinivas
        private void ShowEmployeeToolTip(GridEditableItem item)
        {

            try
            {

                int index = (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_DepartmentId].UniqueName].Controls[0] as RadComboBox).SelectedIndex;
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                DataTable MyDatatable = new DataTable();
                MyDatatable = objWS_MaterialManagement.MM_TConsumption_EmployeeWise
                            (Convert.ToInt32((item[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text),
                                Convert.ToInt32((item[pconst_grdItemInformation_EmployeeID].Controls[0] as RadNumericTextBox).Text),
                                Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                                (item[pconst_grdItemInformation_BasedOn].Controls[0] as TextBox).Text,
                                Convert.ToInt32((item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_DepartmentId].UniqueName].Controls[0] as RadComboBox).SelectedValue));
                DataTable dt = null;
                if (MyDatatable.Rows.Count > 0)
                {

                    //if (MyDatatable.Columns.Count > 3)
                    {

                        dt = MyDatatable.AsEnumerable()
                                     .GroupBy(r => new { Col1 = r["Issue Date"], Col2 = r["Employee"] })
                                     .Select(g => g.OrderBy(r => r["Issue Date"]).First())
                                     .CopyToDataTable();


                        var groupbySumresult = from details in MyDatatable.AsEnumerable()
                                               group details by new { IssueDate = details.Field<string>("Issue Date"), Employee = details.Field<string>("Employee") } into grp
                                               select new
                                               {
                                                   issueDate = grp.Key.IssueDate,
                                                   employee = grp.Key.Employee,
                                                   Sum = grp.Sum(r => r.Field<decimal>("Issue Units"))
                                               };

                        foreach (var row in groupbySumresult)
                        {
                            DataRow[] dr1 = dt.Select("[Issue Date] ='" + row.issueDate.ToString() + "' and Employee = '" + row.employee.ToString() + "'");
                            dr1[0]["Issue Units"] = row.Sum;
                        }
                        DataRow dr = dt.NewRow();

                        dr["Ageing"] = "Total:";
                        for (int i = 4; i < dt.Columns.Count; i++)
                        {

                            dr[i] = dt.Compute("Sum([" + dt.Columns[i].ToString() + "])", "");

                        }
                        dt.Rows.Add(dr);
                        grdEmployeeDetails.DataSource = dt;
                        grdEmployeeDetails.DataBind();

                    }
                }
                else
                {
                    grdEmployeeDetails.DataSource = MyDatatable;
                    grdEmployeeDetails.DataBind();

                }
                if ((item[pconst_grdItemInformation_BasedOn].Controls[0] as TextBox).Text == "Department")
                {

                    lblHeader.Text = "Last three month consumption details of " + (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_DepartmentId].UniqueName].Controls[0] as RadComboBox).Text + " department";
                    tltpEmployeeDetails.Show();
                }
                else
                {

                    lblHeader.Text = "Last three month consumption details for " + (item[pconst_grdItemInformation_Item].Controls[0] as TextBox).Text + " of " + (item[pconst_grdItemInformation_Employee].Controls[0] as TextBox).Text;
                    tltpEmployeeDetails.Show();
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

        protected void Pg_mm_TConsumption_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridEditableItem item = (sender as RadComboBox).NamingContainer as GridEditableItem;

            if ((item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_DepartmentId].UniqueName].Controls[0] as RadComboBox).SelectedIndex != 0)
            {
                //ShowEmployeeToolTip(item);
            }
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as RadComboBox));
        }

        //End...Srinivas
        protected void dtpTransactionDate_SelectedDateChanged(object sender, Telerik.Web.UI.Calendar.SelectedDateChangedEventArgs e)
        {
            Page_Locking_Setup();
        }
        protected void Page_Locking_Setup()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (dtpTransactionDate.SelectedDate != null && BL_Common.Form_Common_Method.Check_PageLockingSystem(Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.MM_TConsumption), Convert.ToInt32(objLogin_Information.LoginUserID), dtpTransactionDate.SelectedDate.Value, objLogin_Information.FinancialYearClose) == true)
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
                    btnSave.Enabled = Convert.ToBoolean((ViewState["MM_TConsumption_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Insert]["Hasprivilege"]) || Convert.ToBoolean((ViewState["MM_TConsumption_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Granted]["Hasprivilege"]); ;
                    btnSave_Top.Enabled = Convert.ToBoolean((ViewState["MM_TConsumption_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Insert]["Hasprivilege"]) || Convert.ToBoolean((ViewState["MM_TConsumption_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Granted]["Hasprivilege"]); ;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
            }
        }

        protected void btnAttached_Click(object sender, EventArgs e)
        {
            int varErrorNumber = 0;
            try
            {
                if (ViewState["MM_TItemConsumption_UploadErrorDetails"] == null)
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

                    if (fuBtnUpload.HasFile == true && (ViewState["MM_TConsumption_Detail"] as DataSet).Tables[0].Rows.Count > 0)
                    {
                        ajxmngr.Alert("File has been uploaded, cannot be add record in detail. Kindly clear the grid.");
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
                                    if (strFileName.Remove(strFileName.LastIndexOf("."), 4) != "ConsumptionUploadFormat")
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
                                    ds_result = objWS_MaterialManagement.Import_Item_Consumption_Data(
                                                (ViewState["strFileType"].ToString()), ViewState["strNewPath"].ToString(),
                                                 Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_Dentee_Receipt_Sale)
                                               );

                                    if (ds_result != null && ds_result.Tables[0].Rows.Count > 0)
                                    {

                                        if ((ds_result.Tables[0].Rows[0]["Reason"].ToString()) == "")
                                        {
                                            ViewState["MM_TConsumption_Detail"] = ds_result;

                                            // ViewState["MM_TItemConsumption_UploadErrorDetails"] = ds_result.Tables[1];
                                            // ViewState["MM_TItemConsumption_UploadErrorDetails"] = ds_result.Tables[1];
                                            lnkbtnViewErrorDetails.Visible = false;

                                            grdItemInformation.DataSource = ds_result.Tables[0];
                                            grdItemInformation.DataBind();
                                        }
                                        else
                                        {
                                            //ds_result.Tables[0].Rows.Clear();
                                            ViewState["MM_TConsumption_Detail"] = ds_result;
                                            ViewState["MM_TConsumption_Detail_new_new"] = ds_result.Copy();
                                            ViewState["IsErrorDataFoundExcel"] = true;
                                            ViewState["MM_TItemConsumption_UploadErrorDetails"] = ds_result.Tables[0];
                                            lnkbtnViewErrorDetails.Visible = true;
                                            ajxmngr.Alert("Incorrect data found in file.");

                                        }
                                    }
                                    //if (ds_result != null && ds_result.Tables[0].Rows.Count > 0)
                                    //{
                                    //    //var results = from myRow in ds_result.Tables[0].AsEnumerable()
                                    //    //              where myRow.Field<string>("Reason") == ""
                                    //    //              select myRow;

                                    //    //if (ds_result.Tables[0].Select().Any(k => k.ItemArray[8].ToString() == ""))
                                    //    //{

                                    //    //}
                                    //    //else { 
                                    //    //}
                                    //    DataSet ds = new DataSet();
                                    //        ds = (DataSet)ds_result;
                                    //        ViewState["MM_TConsumption_Detail"] = ds;

                                    //        lnkbtnViewErrorDetails.Visible = false;

                                    //        grdItemInformation.DataSource = ds_result.Tables[0];
                                    //        grdItemInformation.DataBind();

                                    //}

                                    //else
                                    //{

                                    //    ViewState["MM_TItemConsumption_UploadErrorDetails"] = ds_result.Tables[0];
                                    //    lnkbtnViewErrorDetails.Visible = true;
                                    //    ajxmngr.Alert("Incorrect data found in file.");
                                    //}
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

                OleDbCommand My_OleDbCommand = new OleDbCommand("SELECT * FROM [" + sheet + "] Where ItemBarcode Is Not Null", conn);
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

                    for (int i = 0; i < My_Excel_DataTable.Rows.Count; i++)
                    {

                        object varBarcodeNo = My_Excel_DataTable.Rows[i]["ItemBarcode"];
                        object varUnit = My_Excel_DataTable.Rows[i]["IssuingUnits"];
                        object varEmployeecode = My_Excel_DataTable.Rows[i]["Employeecode"];
                        object varShelves = My_Excel_DataTable.Rows[i]["Shelves"];
                        
                    }
                    if (varErrorNumber == 0)
                    {
                        DataSet ds = new DataSet();
                        ds.Tables.Add(My_Excel_DataTable.Copy());

                        ViewState["dsImportData"] = ds;
                      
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

        protected void lnkbtnViewErrorDetails_Click(object sender, EventArgs e)
        {
            grdUploadErrorDetails.DataSource = (DataTable)ViewState["MM_TItemConsumption_UploadErrorDetails"];
            grdUploadErrorDetails.DataBind();
            tltpImportErrorDetails.Show();
        }

        protected void grdUploadErrorDetails_ItemCommand(object source, GridCommandEventArgs e)
        {
            grdUploadErrorDetails.ExportSettings.FileName = "Error Details";
        }
    }
}
