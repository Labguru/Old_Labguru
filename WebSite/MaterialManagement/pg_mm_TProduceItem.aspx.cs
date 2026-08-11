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
    //fff
    public partial class pg_mm_TProduceItem : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_MM_TProduceItem = 0;
        const byte pconstDataSet_Table_MM_TProduceItemDetail = 0;
        const byte pconstDataSet_Table_Invoice_TCD_Information = 0;
        const byte pconstDataSet_Table_Invoice_Slab_Information = 1;
        const byte pconstDataSet_Table_Invoice_OtherTCD_Information = 2;


        const byte pconstDataSet_Table_MM_TPurchaseReturn = 0;
        const byte pconstDataSet_Table_MM_TPurchaseReturnDetail = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_MaterialManagement objWS_MaterialManagement;
        WS_DentaSoft.WS_Admin objWS_Admin;
        WS_DentaSoft.WS_Common objWS_Common;
        WS_DentaSoft.WS_General objWS_General;
        WS_DentaSoft.WS_Reports objWS_Report;
        WS_DentaSoft.WS_Finance objWS_Finance;
        int pvarDataSet_RowCounter;

        const string pconst_grdBlankSpace = "&nbsp;";
        const string pconst_grdProduceItemInformation_Edit = "Edit";
        const string pconst_grdProduceItemInformation_Delete = "Delete";
        const string pconst_grdProduceItemInformation_SerialNo = "SerialNo";
        const string pconst_grdProduceItemInformation_ProduceItemdetailID = "ProduceItemdetailID";
        const string pconst_grdProduceItemInformation_ReferenceID = "ReferenceID";
        const string pconst_grdProduceItemInformation_ProduceItemID = "ProduceItemID";
        const string pconst_grdProduceItemInformation_BarcodeID = "BarcodeID";
        const string pconst_grdProduceItemInformation_BarcodeNo = "BarcodeNo";
        const string pconst_grdProduceItemInformation_ItemIDComp = "ItemID#";
        const string pconst_grdProduceItemInformation_ItemID = "ItemID";
        const string pconst_grdProduceItemInformation_ItemCode = "ItemCode";
        const string pconst_grdProduceItemInformation_Item = "Item";

        const string pconst_grdProduceItemInformation_UOMIDComp = "UOMID#";
        const string pconst_grdProduceItemInformation_UOMID = "UOMID";
        const string pconst_grdProduceItemInformation_UOMCode = "UOMCode@";
        const string pconst_grdProduceItemInformation_UOM = "UOM$$";

        const string pconst_grdProduceItemInformation_DecimalAllowed = "DecimalAllowed";
        const string pconst_grdProduceItemInformation_Units = "Units#";
        const string pconst_grdProduceItemInformation_Rate = "Rate";
        const string pconst_grdProduceItemInformation_Amount = "Amount";
        const string pconst_grdProduceItemInformation_Remark = "Remark";
        const string pconst_grdProduceItemInformation_Createdby = "Createdby";
        const string pconst_grdProduceItemInformation_CreationDate = "CreationDate";
        const string pconst_grdProduceItemInformation_ModifyBy = "ModifyBy";
        const string pconst_grdProduceItemInformation_ModificationDate = "ModificationDate";
        const string pconst_grdProduceItemInformation_BarcodeDetailID = "BarcodeDetailID";
        const string pconst_grdProduceItemInformation_GenerateProduceItemID = "GenerateProduceItemID";
        const string pconst_grdProduceItemInformation_GenerateProduceItemDetailID = "GenerateProduceItemDetailID";
        const string pconst_grdProduceItemInformation_LotNumber = "LotNumber";
        const string pconst_grdProduceItemInformation_PackingSizeUnits = "PackingSizeUnits#";
        const string pconst_grdProduceItemInformation_PackingSizeBox = "PackingSizeBox";
        const string pconst_grdProduceItemInformation_SubsetPackingSizeUnits = "SubsetPackingSizeUnits#";        
        const string pconst_grdProduceItemInformation_SubsetPackingSizeBox = "SubsetPackingSizeBox";

        const int pconst_grdProduceItemInformation_ColIndex_Edit = 0;
        const int pconst_grdProduceItemInformation_ColIndex_Delete = 1;
        const int pconst_grdProduceItemInformation_ColIndex_SerialNo = 2;
        const int pconst_grdProduceItemInformation_ColIndex_ProduceItemdetailID = 3;
        const int pconst_grdProduceItemInformation_ColIndex_ProduceItemID = 4;
        const int pconst_grdProduceItemInformation_ColIndex_ReferenceID = 5;
        const int pconst_grdProduceItemInformation_ColIndex_ItemID = 6;
        const int pconst_grdProduceItemInformation_ColIndex_ItemCode = 7;
        const int pconst_grdProduceItemInformation_ColIndex_Item = 8;
        const int pconst_grdProduceItemInformation_ColIndex_UOMID = 9;
        const int pconst_grdProduceItemInformation_ColIndex_UOMCode = 10;
        const int pconst_grdProduceItemInformation_ColIndex_UOM = 11;
        const int pconst_grdProduceItemInformation_ColIndex_Units = 12;
        const int pconst_grdProduceItemInformation_ColIndex_PackingSizeUnits = 13;
        const int pconst_grdProduceItemInformation_ColIndex_PackingSizeBox = 14;
        const int pconst_grdProduceItemInformation_ColIndex_SubsetPackingSizeUnits = 15;
        const int pconst_grdProduceItemInformation_ColIndex_SubsetPackingSizeBox = 16;
        //const int pconst_grdProduceItemInformation_ColIndex_LotNumber = 17;
        const int pconst_grdProduceItemInformation_ColIndex_Remark = 18;

        const int pconst_grdProduceItemInformation_ColIndex_Createdby = 19;
        const int pconst_grdProduceItemInformation_ColIndex_CreationDate = 20;
        const int pconst_grdProduceItemInformation_ColIndex_ModifyBy = 21;
        const int pconst_grdProduceItemInformation_ColIndex_ModificationDate = 22;

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button(((ViewState["MM_TProduceItem_Dataset"] as DataSet) == null ? null : (ViewState["MM_TProduceItem_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TProduceItem]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
                BL_Common.Form_Common_Method.Set_Navigate_Button(((ViewState["MM_TProduceItem_Dataset"] as DataSet) == null ? null : (ViewState["MM_TProduceItem_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TProduceItem]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton_Top);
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
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["MM_TProduceItem_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["MM_TProduceItem_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton, true);
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["MM_TProduceItem_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["MM_TProduceItem_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton_Top, true);
                //BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton, (ViewState["MM_TProduceItem_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
                //BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton_Top, (ViewState["MM_TProduceItem_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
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
            Sql_MyDataSet = (DataSet)ViewState["MM_TProduceItem_Dataset"];

            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_TProduceItem_Detail"];
            pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

            DateTime varEffectiveFrom;
            DateTime varEffectiveTo;

            try
            {
                if (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Delete)
                {
                    if (Convert.ToByte(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TProduceItem].Rows[(int)ViewState["DataSet_RowCounter"]]["StatusID"]) != Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh))
                    {
                        ajxmngr.Alert((ViewState["MM_TProduceItem_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString());
                        // BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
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

                    byte varSituationID = (byte)BL_Common.Common.Enum_SituationID.None;
                    Page page = HttpContext.Current.CurrentHandler as Page;

                    DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TProduceItem)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TProduceItem)] as DataSet);

                    if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Material_Management), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TProduceItem), Convert.ToInt32(ViewState["ProduceItemID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), varSituationID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {

                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TProduceItem)] = SQL_MyDataSet_MultiLanguage_Information;


                    //if (Convert.ToByte(cmbStatus.SelectedValue) != Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled))
                    {
                        if (BL_Common.Form_Common_Method.EntryDate_Validation_New(Session, ajxmngr, lblEntryDate, lblTransactionDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(
                            dtpEntryDate.SelectedDate), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)),
                            Convert.ToDateTime(dtpTransactionDate.SelectedDate)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                        if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdProduceItemInformation, false) == false)
                        {
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                        if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["PP_TProduceItem_Detail"] as DataSet).Tables[0], pconst_grdProduceItemInformation_ItemCode, pconst_grdProduceItemInformation_Delete, false) == false)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdProduceItemInformation);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                        if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdProduceItemInformation, (ViewState["PP_TProduceItem_Detail"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdProduceItemInformation_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdProduceItemInformation_ColIndex_ItemID, pconst_grdProduceItemInformation_ColIndex_Item, pconst_grdProduceItemInformation_ColIndex_UOMID) == false)
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdProduceItemInformation);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                        // if ((enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize) || (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Save && (Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize))))
                        {

                            byte varRetVal = 0;

                            varRetVal = objWS_MaterialManagement.MM_TProduceItem_SavingValidations(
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
                            varRetVal = objWS_Common.Saving_Validation(BL_Common.Common.Enum_GridType.EditDelete, BL_Common.Common.Enum_SoftwareSubComponent.MM_TProduceItem, (ViewState["PP_TProduceItem_Detail"] as DataSet).Tables[pconstDataSet_Table_MM_TProduceItemDetail], false,
                                Convert.ToDateTime(dtpTransactionDate.SelectedDate), 0, Convert.ToInt32(ViewState["ModuleReferenceID"]), 0, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, 0, 0, 0, 0, 0, 0, false, out varOutputRowCounter, out varMaximumRate, out varMinimumRate);

                            switch (varRetVal)
                            {
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Item:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Item]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdProduceItemInformation, varOutputRowCounter, pconst_grdProduceItemInformation_ItemCode, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_UserRights_For_Item:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_UserRights_For_Item]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdProduceItemInformation, varOutputRowCounter, pconst_grdProduceItemInformation_ItemCode, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_OrgUnit:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_OrgUnit]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdProduceItemInformation, varOutputRowCounter, pconst_grdProduceItemInformation_ItemCode, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Unit_Of_Measure:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Unit_Of_Measure]["Description"].ToString());
                                        if (objLogin_Information.MultiLanguageSupported == true)
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdProduceItemInformation, varOutputRowCounter, pconst_grdProduceItemInformation_UOMCode, true);
                                        }
                                        else
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdProduceItemInformation, varOutputRowCounter, pconst_grdProduceItemInformation_UOM, true);
                                        }
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }

                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UOM_NotConvertible:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UOM_NotConvertible]["Description"].ToString());
                                        if (objLogin_Information.MultiLanguageSupported == true)
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdProduceItemInformation, varOutputRowCounter, pconst_grdProduceItemInformation_UOMCode, true);
                                        }
                                        else
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdProduceItemInformation, varOutputRowCounter, pconst_grdProduceItemInformation_UOM, true);
                                        }
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }

                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_Seperated:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_Seperated]["Description"].ToString());
                                        if (objLogin_Information.MultiLanguageSupported == true)
                                        {
                                            // BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdProduceItemInformation, varOutputRowCounter, pconst_grdProduceItemInformation_EmployeeCode, true);
                                        }
                                        else
                                        {
                                            // BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdProduceItemInformation, varOutputRowCounter, pconst_grdProduceItemInformation_Employee, true);
                                        }
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotAssigned:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotAssigned]["Description"].ToString());
                                        if (objLogin_Information.MultiLanguageSupported == true)
                                        {
                                            // BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdProduceItemInformation, varOutputRowCounter, pconst_grdProduceItemInformation_EmployeeCode, true);
                                        }
                                        else
                                        {
                                            // BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdProduceItemInformation, varOutputRowCounter, pconst_grdProduceItemInformation_Employee, true);
                                        }
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                            }

                            //objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                            //decimal varReturnValue = 0;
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
                            //        varReturnValue = objWS_MaterialManagement.MM_TGenerateProduceItem_SavingValidations_Detail(
                            //           0,
                            //           objLogin_Information.LoginReferenceID, objLogin_Information.NullDate,
                            //            0, 0,
                            //            Convert.ToString(dt.Rows[i][pconst_grdProduceItemInformation_BarcodeNo]), 0,
                            //            0);

                            //        if (varReturnValue == 0 || (Convert.ToDecimal(var) > varReturnValue && varReturnValue != 0))
                            //        {
                            //            //ajxmngr.Alert("Not enough units to Sale");
                            //            ajxmngr.Alert("Not enough units to Generate Item Produce");
                            //            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdProduceItemInformation, i, pconst_grdProduceItemInformation_Units, true);
                            //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            //        }
                            //    }
                            //}
                        }
                        //if ((enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Save && (Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse))))
                        {
                            //byte varRetVal = 0;
                            //objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                            //decimal varReturnValue = 0;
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
                            //        varReturnValue = objWS_MaterialManagement.MM_TGenerateProduceItem_SavingValidations_Detail(
                            //           0,
                            //           objLogin_Information.LoginReferenceID, objLogin_Information.NullDate,
                            //            0, 0,
                            //            Convert.ToString(dt.Rows[i][pconst_grdProduceItemInformation_BarcodeNo]), 0,
                            //            1);

                            //        if (varReturnValue == 1)
                            //        {
                            //            //ajxmngr.Alert("Not enough units to Sale");
                            //            ajxmngr.Alert("Reference Of This Record Exists, Can Not Reverse.");
                            //            //BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdProduceItemInformation, i, pconst_grdProduceItemInformation_Units, true);
                            //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            //        }
                            //    }
                            //}
                        }
                    }

                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdProduceItemInformation_Delete]) == false)
                        {
                            string varUnits = Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdProduceItemInformation_Units.Replace("#", "")]);
                            string varPackingSizeUnits = Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdProduceItemInformation_PackingSizeUnits.Replace("#", "")]);
                            string varPackingSizeBox = Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdProduceItemInformation_PackingSizeBox.Replace("#", "")]);
                            string varSubsetPackingSizeUnits = Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdProduceItemInformation_SubsetPackingSizeUnits.Replace("#", "")]);
                            string varSubsetPackingSizeBox = Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdProduceItemInformation_SubsetPackingSizeBox.Replace("#", "")]);

                            if (varUnits == "" || varUnits == "0")
                            {
                                ajxmngr.Alert("Please Provide Units");
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdProduceItemInformation, i, pconst_grdProduceItemInformation_Units, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                            else if (varPackingSizeUnits == "" || varPackingSizeUnits == "0")
                            {
                                ajxmngr.Alert("Please Provide Packing Size Units");
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdProduceItemInformation, i, pconst_grdProduceItemInformation_PackingSizeUnits, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                            else if (varPackingSizeBox == "" || varPackingSizeBox == "0")
                            {
                                ajxmngr.Alert("Packing Size Box cannot be empty or zero");
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdProduceItemInformation, i, pconst_grdProduceItemInformation_PackingSizeUnits, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                            else if (varSubsetPackingSizeUnits == "" || varSubsetPackingSizeUnits == "0")
                            {
                                ajxmngr.Alert("Please Provide Subset Packing Size Units");
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdProduceItemInformation, i, pconst_grdProduceItemInformation_SubsetPackingSizeUnits, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                            else if (varSubsetPackingSizeBox == "" || varSubsetPackingSizeBox == "0")
                            {
                                ajxmngr.Alert("Subset Packing Size Box cannot be empty or zero");
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdProduceItemInformation, i, pconst_grdProduceItemInformation_SubsetPackingSizeUnits, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }

                            else if (Convert.ToDecimal(varUnits) != (Convert.ToDecimal(varPackingSizeUnits) * Convert.ToDecimal(varPackingSizeBox)))
                            {
                                ajxmngr.Alert("Packing Size Units not matched with Units. Units should divisable by Packing Size Units.");
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdProduceItemInformation, i, pconst_grdProduceItemInformation_SubsetPackingSizeUnits, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }

                            else if (Convert.ToDecimal(varPackingSizeUnits) != (Convert.ToDecimal(varSubsetPackingSizeUnits) * Convert.ToDecimal(varSubsetPackingSizeBox)))
                            {
                                ajxmngr.Alert("Subset Packing Size Units not matched with Packing Size Units. Packing Size Units should divisable by Subset Packing Size Units.");
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdProduceItemInformation, i, pconst_grdProduceItemInformation_SubsetPackingSizeUnits, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                    }  

                }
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
                int varGenerateProduceItemDetailID,
                int varReferenceID,
                int varGenerateProduceItemlID,
                bool varFromClearScreen
            )
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdProduceItemInformation);
                if (varGenerateProduceItemlID == 0 && varFromClearScreen == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdProduceItemInformation);
                    ViewState["PP_TProduceItem_Detail"] = SQL_MyDataSet_Detail_Information;
                    ViewState["PP_TProduceItem_Detail"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else
                {
                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

                    SQL_MyDataSet_Detail_Information = objWS_MaterialManagement.MM_TProduceItem_Search_Detail_Information(varGenerateProduceItemDetailID, varReferenceID, varGenerateProduceItemlID);
                    //SQL_MyDataSet_Detail_Information = objWS_MaterialManagement.MM_TGenerateProduceItem_Search_Detail_Information(varGenerateProduceItemDetailID, varReferenceID, varGenerateProduceItemlID);
                    ViewState["PP_TProduceItem_Detail"] = SQL_MyDataSet_Detail_Information.Copy();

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
                SQL_My_DataSet = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdProduceItemInformation);
                ViewState["PP_TProduceItem_Detail"] = SQL_My_DataSet;
                grdProduceItemInformation.DataSource = (DataSet)ViewState["PP_TProduceItem_Detail"];
                grdProduceItemInformation.DataBind();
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
              int varGenerateProduceItemDetailID,
               int varReferenceID,
               int varGenerateProduceItemlID,
               bool varFromClearScreen
          )
        {
            try
            {
                if (Search_Detail_Information(varGenerateProduceItemDetailID, varReferenceID, varGenerateProduceItemlID, varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdProduceItemInformation.DataSource = (DataSet)ViewState["PP_TProduceItem_Detail"];
                    grdProduceItemInformation.DataBind();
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
                Sql_MyDataSet = (ViewState["MM_TProduceItem_Dataset"] as DataSet);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes

                ViewState["ProduceItemID"] = (ViewState["MM_TProduceItem_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TProduceItem].Rows[pvarDataSet_RowCounter]["ProduceItemID"].ToString();
                hdfHeaderItemID.Value = (ViewState["MM_TProduceItem_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TProduceItem].Rows[pvarDataSet_RowCounter]["ProduceItemID"].ToString();
                //txtHeaderAvailableUnits.Text = (ViewState["MM_TProduceItem_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TProduceItem].Rows[pvarDataSet_RowCounter]["HeaderUnits"].ToString();
                txtProduceUnits.Text = (ViewState["MM_TProduceItem_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TProduceItem].Rows[pvarDataSet_RowCounter]["HeaderUnits"].ToString();
                ViewState["ModuleReferenceID"] = (ViewState["MM_TProduceItem_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TProduceItem].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();
                //cmbStatus.SelectedValue = (ViewState["MM_TProduceItem_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TProduceItem].Rows[pvarDataSet_RowCounter]["StatusID"].ToString();
                lblStatusSet.Text = (ViewState["MM_TProduceItem_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TProduceItem].Rows[pvarDataSet_RowCounter]["Status"].ToString();
                hdfOrganizationUnitID.Value = (ViewState["MM_TProduceItem_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TProduceItem].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                txtOrganizationUnitCode.Text = (ViewState["MM_TProduceItem_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TProduceItem].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"].ToString();
                txtOrganizationUnitDescription.Text = (ViewState["MM_TProduceItem_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TProduceItem].Rows[pvarDataSet_RowCounter]["OrganizationUnit"].ToString();
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnitCode.Enabled = false;
                txtProduceUnits.Enabled = false;
                cmbNumberingSystem.Items.Clear();

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TProduceItem, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);

                cmbNumberingSystem.SelectedValue = (ViewState["MM_TProduceItem_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TProduceItem].Rows[pvarDataSet_RowCounter]["NumberingsystemID"].ToString();
                txtNumberingSystem.Text = (ViewState["MM_TProduceItem_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TProduceItem].Rows[pvarDataSet_RowCounter]["Numberingsystem"].ToString();
                cmbNumberingSystem.Enabled = false;
                txtProduceBarcodeNo.Enabled = false;
                Set_Numbering_System_ViewState();

                txtTransactionnumber.Text = (ViewState["MM_TProduceItem_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TProduceItem].Rows[pvarDataSet_RowCounter]["Transactionnumber"].ToString();

                ViewState["ConfirmationPostBack_GetDetail"] = false;

                txtRemark.Text = (ViewState["MM_TProduceItem_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TProduceItem].Rows[pvarDataSet_RowCounter]["Remark"].ToString();

                dtpTransactionDate.SelectedDate = Convert.ToDateTime((ViewState["MM_TProduceItem_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TProduceItem].Rows[pvarDataSet_RowCounter]["Transactiondate"]);
                dtpEntryDate.SelectedDate = Convert.ToDateTime((ViewState["MM_TProduceItem_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TProduceItem].Rows[pvarDataSet_RowCounter]["EntryDate"]);

                dtpOperationalDate_Top.Value = Convert.ToDateTime((ViewState["MM_TProduceItem_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TProduceItem].Rows[pvarDataSet_RowCounter]["Transactiondate"]).ToString();
                dtpOperationalDate.Value = Convert.ToDateTime((ViewState["MM_TProduceItem_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TProduceItem].Rows[pvarDataSet_RowCounter]["Transactiondate"]).ToString();
                txtProduceBarcodeNo.Text = (ViewState["MM_TProduceItem_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TProduceItem].Rows[pvarDataSet_RowCounter]["Barcodenumber"].ToString();

                hdfHeaderBarcodeID.Value = (ViewState["MM_TProduceItem_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TProduceItem].Rows[pvarDataSet_RowCounter]["HeaderBarcodeID"].ToString();
                hdfHeaderBarcodeDetailID.Value = (ViewState["MM_TProduceItem_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TProduceItem].Rows[pvarDataSet_RowCounter]["HeaderBarcodeDetailID"].ToString();
                hdfHeaderBarcodeShelvesID.Value = (ViewState["MM_TProduceItem_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TProduceItem].Rows[pvarDataSet_RowCounter]["HeaderBarcodeShelvesID"].ToString();
                hdfBarcodeTransactionDate.Value = "";
                lnkbtnPrintBarcode_Bottom.Enabled = true;
                lnkbtnPrintBarcode_Top.Enabled = true;
                lnkbtnPrintSubsetBarcode_Bottom.Enabled = true;
                lnkbtnPrintSubsetBarcode_Top.Enabled = true;
                lnkbtnPrintNewBarcode_Bottom.Enabled = true;
                lnkbtnPrintNewBarcode_Top.Enabled = true;

                lnkbtnPrintQRBarcode_Bottom.Enabled = true;
                lnkbtnPrintQRBarcode_Top.Enabled = true;
                lnkbtnPrintSubsetQRBarcode_Bottom.Enabled = true;
                lnkbtnPrintSubsetQRBarcode_Top.Enabled = true;

                if (objLogin_Information.LoginOrganizationUnitID == (int)BL_Common.Common.Enum_OU.Vedia_Solutions)
                {
                    lnkbtnUpdateLotNumberBottom.Enabled = true;
                    lnkbtnUpdateLotNumberTop.Enabled = true;
                }


                txtLotNumber.Text = (ViewState["MM_TProduceItem_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TProduceItem].Rows[pvarDataSet_RowCounter]["LotNumber"].ToString();

                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TProduceItem].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TProduceItem].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());

                ViewState["StatusID"] = Convert.ToByte(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TProduceItem].Rows[pvarDataSet_RowCounter]["StatusID"]);
                Set_Grid_Value_From_DataSet(0, Convert.ToInt32(ViewState["ModuleReferenceID"]), Convert.ToInt32(ViewState["ProduceItemID"]), false);
                ViewState["Set_Edit_Delete_Column"] = true;

                //Set_Numbering_System_ViewState();
                //cmbNumberingSystem.Enabled = false;
                //txtProduceBarcodeNo.Enabled = false;

                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TProduceItem].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TProduceItem].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblAuthorizedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TProduceItem].Rows[pvarDataSet_RowCounter]["AuthorizedBy"].ToString();
                lblAuthorizationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TProduceItem].Rows[pvarDataSet_RowCounter]["AuthorizationDate"].ToString());

                txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TProduceItem].Rows.Count.ToString());
                txtRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TProduceItem].Rows.Count.ToString());

                txtLotNumber.Enabled = false;
                DisableLinkButton();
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
                Sql_MyDataSet = (ViewState["MM_TProduceItem_Dataset"] as DataSet);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                //Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TProduceItem].Rows[pvarDataSet_RowCounter]["StatusID"] = cmbStatus.SelectedValue.ToString();
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TProduceItem].Rows[pvarDataSet_RowCounter]["Transactionnumber"] = txtTransactionnumber.Text.Trim();
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TProduceItem].Rows[pvarDataSet_RowCounter]["Transactiondate"] = Convert.ToDateTime(dtpTransactionDate.SelectedDate);
                //Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TProduceItem].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"] = txtReferenceNumber.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TProduceItem].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"] = Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TProduceItem].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"] = txtOrganizationUnitCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TProduceItem].Rows[pvarDataSet_RowCounter]["OrganizationUnit"] = txtOrganizationUnitDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TProduceItem].Rows[pvarDataSet_RowCounter]["ReversalTransactionNumber"] = "";//txtReversalNumber.Text.Trim();

                //if (txtReversalDate.Text == "")
                //{
                //    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TProduceItem].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"] = DBNull.Value;
                //}
                //else
                //{
                //    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TProduceItem].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtReversalDate.Text);
                //}                                                                                                                         
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TProduceItem].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"] = DBNull.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TProduceItem].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"] = DBNull.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TProduceItem].Rows[pvarDataSet_RowCounter]["ReversalRemark"] = "";//txtReversalRemark.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TProduceItem].Rows[pvarDataSet_RowCounter]["CustomerID"] = "0";//hdfCustomerID.Value == "" ? "0" : hdfCustomerID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TProduceItem].Rows[pvarDataSet_RowCounter]["CustomerCode"] = "";//txtCustomerCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TProduceItem].Rows[pvarDataSet_RowCounter]["Customer"] = "";// txtCustomer.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TProduceItem].Rows[pvarDataSet_RowCounter]["CustomerBranchID"] = "0";// hdfBillingBranchID.Value == "" ? "0" : hdfBillingBranchID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TProduceItem].Rows[pvarDataSet_RowCounter]["CustomerBranchCode"] = "";// txtBillingBranchCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TProduceItem].Rows[pvarDataSet_RowCounter]["CustomerBranch"] = "";// txtBillingBranch.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TProduceItem].Rows[pvarDataSet_RowCounter]["PayTermID"] = "0";// hdfPayTermID.Value == "" ? "0" : hdfPayTermID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TProduceItem].Rows[pvarDataSet_RowCounter]["PayTermCode"] = "";// txtPayTermCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TProduceItem].Rows[pvarDataSet_RowCounter]["PayTerm"] = "";// txtPayTerm.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TProduceItem].Rows[pvarDataSet_RowCounter]["GroupTCDID"] = "0";//hdfGroupTCDID.Value == "" ? "0" : hdfGroupTCDID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TProduceItem].Rows[pvarDataSet_RowCounter]["GroupTCDCode"] = "";// txtGroupTCDCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TProduceItem].Rows[pvarDataSet_RowCounter]["GroupTCD"] = "";// txtGroupTCD.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TProduceItem].Rows[pvarDataSet_RowCounter]["BaseAmount"] = "0";//txtGrossAmount.Text.Trim() == "" ? "0" : txtGrossAmount.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TProduceItem].Rows[pvarDataSet_RowCounter]["TaxChargesAmount"] = "0"; //txtTCDAmount.Text.Trim() == "" ? "0" : txtTCDAmount.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TProduceItem].Rows[pvarDataSet_RowCounter]["DiscountAmount"] = "0"; //txtDiscount.Text == "" ? "0" : txtDiscount.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TProduceItem].Rows[pvarDataSet_RowCounter]["NetAmount"] = "0"; //txtNetAmount.Text == "" ? "0" : txtNetAmount.Text.Trim();
                //Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TProduceItem].Rows[pvarDataSet_RowCounter]["CurrencyID"] = cmbCurrency.SelectedValue;

                //Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TProduceItem].Rows[pvarDataSet_RowCounter]["ExchangeRate"] = txtExchangeRate.Text == "" ? "0" : txtExchangeRate.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TProduceItem].Rows[pvarDataSet_RowCounter]["EmployeeID"] = "0";//hdfEmplyeeID.Value == "" ? "0" : hdfEmplyeeID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TProduceItem].Rows[pvarDataSet_RowCounter]["EmployeeCode"] = "";// txtEmployeeCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TProduceItem].Rows[pvarDataSet_RowCounter]["Employee"] = "";// txtEmployee.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TProduceItem].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemark.Text.Trim();
                Sql_MyDataSet.AcceptChanges();

                ViewState["MM_TProduceItem_Dataset"] = Sql_MyDataSet;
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

        #region Clear_Page_Control

        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            try
            {

                txtRemark.Text = "";
                txtProduceBarcodeNo.Text = "";

                hdfHeaderBarcodeDetailID.Value = "";
                hdfHeaderBarcodeID.Value = "";
                hdfHeaderBarcodeShelvesID.Value = "";
                hdfBarcodeTransactionDate.Value = "";
                hdfHeaderItemID.Value = "";
                txtHeaderAvailableUnits.Text = "";
                txtProduceUnits.Text = "";
                txtProduceUnits.Enabled = true;
                lnkbtnPrintBarcode_Bottom.Enabled = false;
                lnkbtnPrintBarcode_Top.Enabled = false;
                lnkbtnPrintSubsetBarcode_Bottom.Enabled = false;
                lnkbtnPrintSubsetBarcode_Top.Enabled = false;
                lnkbtnPrintNewBarcode_Bottom.Enabled = false;
                lnkbtnPrintNewBarcode_Top.Enabled = false;


                lnkbtnPrintQRBarcode_Bottom.Enabled = false;
                lnkbtnPrintQRBarcode_Top.Enabled = false;
                lnkbtnPrintSubsetQRBarcode_Bottom.Enabled = false;
                lnkbtnPrintSubsetQRBarcode_Top.Enabled = false;

                lnkbtnPrevious_Top.Enabled = false;

                ViewState["StatusID"] = 0;
                ViewState["ProduceItemID"] = 0;
                ViewState["ModuleReferenceID"] = objLogin_Information.LoginReferenceID;
                ViewState["ConfirmationPostBack_GetDetail"] = false;


                if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                {
                    hdfCompanyID.Value = "";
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
                //txtProduceBarcodeNo.Enabled = true;
                if (arrArgumentClearPage.GetUpperBound(0) == -1)
                {
                    cmbNumberingSystem.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    txtNumberingSystem.Text = "";
                }
                lblStatusSet.Text = "";
                //cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtTransactionnumber.Text = "";

                dtpTransactionDate.SelectedDate = null;
                dtpEntryDate.SelectedDate = null;
                txtLotNumber.Enabled = true;
                txtLotNumber.Text = "";

                //hdfEmplyeeID.Value = "";
                //txtEmployeeCode.Text = "";
                //txtEmployee.Text = "";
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
                cmbProduceName.SelectedValue = "0";
                cmbProduceName.Text = "";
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

                //hdfCustomerID.Value = "";
                //txtCustomerCode.Text = "";
                //txtCustomer.Text = "";

                //txtCustomerCode.ReadOnly = false;
                //imgbtnCustomer.Enabled = true;

                //hdfBillingBranchID.Value = "";
                //txtBillingBranchCode.Text = "";
                //txtBillingBranch.Text = "";

                //hdfPayTermID.Value = "";
                //txtPayTermCode.Text = "";
                //txtPayTerm.Text = "";

                //hdfGroupTCDID.Value = "";
                //txtGroupTCDCode.Text = "";
                //txtGroupTCD.Text = "";

                //txtGrossAmount.Text = "";
                //txtTCDAmount.Text = "";
                //txtDiscount.Text = "";
                //txtAdjustmentAmount.Text = "";
                //txtNetAmount.Text = "";
                // txtExchangeRate.Text = "";
                // txtExchangeRate.ReadOnly = false;

                //txtOutStandingDueAmount.Text = "";
                //  cmbCurrency.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                // cmbCurrency.Enabled = true;

                //Reference Controls 
                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                //ActivateRelatedButtons();
                Session["MM_TProduceItem_DataAdapter"] = null;
                ViewState["MM_TProduceItem_Dataset"] = null;
                Session[BL_Common.Common.Const_ItemAttribute_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TProduceItem)] = null;

                ViewState["ProduceItem_Detail_SerialNo"] = 0;
                ViewState["Set_Edit_Delete_Column"] = true;

                Set_Grid_Value_From_DataSet(0, Convert.ToInt32(ViewState["ModuleReferenceID"]), Convert.ToInt32(ViewState["ProduceItemID"]), false);
                //Set_Grid_Value_From_DataSet_Invoice_TCD(false, true);
                Set_Focus_To_Next_Control(txtOrganizationUnitCode);

                BL_Common.Grid_Common_Function.Clear_Grid(grdProduceItemInformation);
                (ViewState["PP_TProduceItem_Detail"] as DataSet).Tables[0].Rows.Clear();
                grdProduceItemInformation.DataSource = ViewState["PP_TProduceItem_Detail"] as DataSet;
                grdProduceItemInformation.DataBind();
                //cmbStatus.SelectedValue = "2";
                //cmbStatus.Enabled = false;

                hdfSoftwareSubComponentID.Value = "";
                hdfModuleID.Value = "";
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TProduceItem)] = null;
                // grdProduceItemInformation.Columns[pconst_grdProduceItemInformation_ColIndex_ConsumptionReturn].Visible = false;
                txtProduceBarcodeNo.Enabled = true;
               
                DisableLinkButton();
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

        }
        #endregion

        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TProduceItem, txtTransactionnumber, txtTransactionnumber.ID, imgbtnTransactionnumber.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnitCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem_Barcode, txtProduceBarcodeNo, txtProduceBarcodeNo.ID, imgbtnProduceBarcodeNo.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtNumberingSystem, txtNumberingSystem.ID, "NOBUTTON", "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TProduceItem);

        }

        #endregion

        #region Insert_Record

        private int Insert_Record(bool varFromAuthorized, out string varItemRequestTransactionNumber, out string varBarcodeNumber)
        {
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            varItemRequestTransactionNumber = "";
            int varGenerateProduceItemID = 0;
            int varItemRequestReferenceID = 0;
            int varError_Number = 0;
            varBarcodeNumber = "";

            try
            {

                varError_Number = objWS_MaterialManagement.MM_TProduceItem_Insert(
                                        Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                                        1,
                                        Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue),
                                        txtTransactionnumber.Text.Trim(),
                                        Convert.ToDateTime(dtpTransactionDate.SelectedDate),
                                          Convert.ToDateTime(dtpEntryDate.SelectedDate),
                                          txtProduceBarcodeNo.Text.Trim(),//out varBarcodeNumber,
                                           Convert.ToInt32(hdfHeaderBarcodeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfHeaderBarcodeID.Value),
                                       Convert.ToInt32(hdfHeaderBarcodeDetailID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfHeaderBarcodeDetailID.Value),
                                        Convert.ToInt32(hdfHeaderBarcodeShelvesID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfHeaderBarcodeShelvesID.Value),
                                        Convert.ToByte(objLogin_Information.LocalCurrencyID),
                                         Convert.ToDecimal(1),
                                         txtRemark.Text.Trim(),
                                          (bool)ViewState["AutomaticNumberingSystem"],
                                           out varItemRequestTransactionNumber,
                                        out varGenerateProduceItemID,
                                        out varItemRequestReferenceID,
                                          (ViewState["PP_TProduceItem_Detail"] as DataSet),
                                         varFromAuthorized,
                                      //Convert.ToInt32(txtHeaderAvailableUnits.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtHeaderAvailableUnits.Text)
                                      Convert.ToInt32(txtProduceUnits.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtProduceUnits.Text),
                                      txtLotNumber.Text
                                        );


                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        //cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        //ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }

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
            Sql_MyDataSet = (DataSet)ViewState["MM_TProduceItem_Dataset"];
            pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

            int varError_Number = 0;
            try
            {
                varError_Number = objWS_MaterialManagement.MM_TProduceItem_Update(
                                            Convert.ToInt32(ViewState["ProduceItemID"]),
                                            Convert.ToInt32(ViewState["ModuleReferenceID"]),
                                            txtTransactionnumber.Text.Trim(),
                                            Convert.ToDateTime(dtpTransactionDate.SelectedDate),

                                            Convert.ToDateTime(dtpEntryDate.SelectedDate),

                                            Convert.ToByte(objLogin_Information.LocalCurrencyID),
                                            Convert.ToDecimal(1),
                                             txtRemark.Text.Trim(),
                                            (bool)ViewState["AutomaticNumberingSystem"],
                                            (ViewState["PP_TProduceItem_Detail"] as DataSet),//(ViewState["PP_TProduceItem_Detail"] as DataSet),

                                            varFromAuthorized, txtLotNumber.Text);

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
                        Set_Operation_Button();
                        Session[BL_Common.Common.Const_ItemAttribute_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TProduceItem)] = null;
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
        //    if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TProduceItem, Convert.ToInt32(ViewState["ProduceItemID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ProduceItemID"]), Convert.ToInt32(ViewState["ModuleReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ModuleReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled), 0, false, 0, null, null) == 0)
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

        protected void Page_Load(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Set_Date_In_Other_Language(Session, this);
            if (!Page.IsPostBack)
            {


                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                //Neha
                //rw3.Visible = false;
                //rw4.Visible = false;
                //rw5.Visible = false;

                if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                {
                    ViewState["Set_Edit_Delete_Column"] = true;
                    ajxmngr.Alert(" Produce Item  is available only for 'Organization Unit' Login");
                    lblMessage.Text = " Produce Item  is available only for 'Organization Unit' Login";
                    return;
                }

                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                try
                {
                    SQL_MyScreenInitialInformation_DataSet = objWS_MaterialManagement.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.MM_TProduceItem);
                    ViewState["MM_TProduceItem_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;


                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["AutomaticNumberingSystem"] = false;


                    ViewState["ProduceItemID"] = 0;
                    ViewState["ModuleReferenceID"] = objLogin_Information.LoginReferenceID;
                    ViewState["All"] = true;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["ProduceItem_Detail_SerialNo"] = 0;
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    Fill_Combo();
                    Set_Value_To_DateTime_Controls();
                    Set_Default_Value_In_Controls();
                    Set_Atribute_For_Search_Component_And_Link_Window();


                    //ActivateRelatedButtons();
                    //grdInvoiceTCD.Columns[pconst_grdInvoiceTCD_ColIndex_TCD1].Visible = false;

                    Set_Grid_Value_From_DataSet_FirstTime();
                    Set_Operation_Button();
                    //grdProduceItemInformation.Columns[pconst_grdProduceItemInformation_ColIndex_ConsumptionReturn].Visible = false;
                    //Set_Grid_Value_From_DataSet_Invoice_TCD(true, false);
                    //ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                    Page_Locking_Setup();
                    //cmbStatus.SelectedValue = "2";
                    //ViewState["StatusID"] = cmbStatus.SelectedValue;
                    //cmbStatus.Enabled = false;
                    DisableLinkButton();


                    //Neha
                    //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbProduceName, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID);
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
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                ViewState["Set_Edit_Delete_Column"] = true;
                ajxmngr.Alert(" Produce Item  is available only for 'Organization Unit' Login");
                lblMessage.Text = " Produce Item  is available only for 'Organization Unit' Login";
                return;
            }


            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                ajxmngr.Alert("Record cannot be save in edit mode.");
                return;
            }

            if (txtLotNumber.Text == "")
            {
                ajxmngr.Alert("Please Provide Lot Number");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtLotNumber);
                return;
            }
            if (Convert.ToInt32(txtProduceUnits.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtProduceUnits.Text) == 0)
            {
                ajxmngr.Alert("Produce Units Cannot be zero.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProduceUnits);
                return;
            }

            if (Convert.ToInt32(txtProduceUnits.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtProduceUnits.Text) >
                Convert.ToInt32(txtHeaderAvailableUnits.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtHeaderAvailableUnits.Text))
            {
                ajxmngr.Alert("Produce Units Cannot be greater than Available Units.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProduceUnits);
                return;
            }
            btnSaveAndAuthorize_Click(sender, e);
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

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            //objWS_Report = new WS_DentaSoft.WS_Reports();

            //BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            //objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);


            //if (objWS_Report.Generate_Item_Produce(Session, this, myReportDocument,
            //(short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TProduceItem,
            //Convert.ToInt32(ViewState["ProduceItemID"]), 
            //Convert.ToInt32(ViewState["ModuleReferenceID"]), 
            //Convert.ToInt32(hdfBillingBranchID.Value)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            //{
            //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            //    return;
            //}

            objWS_Report = new WS_DentaSoft.WS_Reports();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            ReportDocument myReportDocument = new ReportDocument();
            myReportDocument.Load(Server.MapPath(@"~/Reports1/rpt_MM_PrintBarcode.rpt"));
            if (objWS_Report.MM_TCommon_BacodePrint(Session, this, myReportDocument, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TProduceItem,
               Convert.ToInt32(ViewState["ProduceItemID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ProduceItemID"]),
               Convert.ToInt32(ViewState["ModuleReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ModuleReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_SituationID.None)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
                return;
            }
        }

        protected void lnkbtnPrintBarcode_click(object sender, EventArgs e)
        {
            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

            objWS_Report = new WS_DentaSoft.WS_Reports();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            ReportDocument myReportDocument = new ReportDocument();
            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_MM_PrintBarcodeForItem_ProduceItem.rpt"));

            if (objWS_Report.Show_RPT_PP_GenerateBarcodeForItem(Session, this, myReportDocument,
               Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.MM_TProduceItem), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TProduceItem)
                , Convert.ToInt32(ViewState["ProduceItemID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), "", txtTransactionnumber.Text.Trim(), "", "") == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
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
            if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                ViewState["Set_Edit_Delete_Column"] = true;
                ajxmngr.Alert(" Produce Item  is available only for 'Organization Unit' Login");
                lblMessage.Text = " Produce Item  is available only for 'Organization Unit' Login";
                return;
            }

            try
            {

                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_MaterialManagement.MM_TProduceItem_Search(0, 0, 0, 0, txtTransactionnumber.Text.Trim(), objLogin_Information.NullDate, objLogin_Information.NullDate, out Sql_MyDataSet, out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {

                    SearchResult = objWS_MaterialManagement.MM_TProduceItem_Search(
                                            Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                                            0,
                                            0,
                                            Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue),
                                            txtTransactionnumber.Text.Trim(),
                                            Convert.ToDateTime(dtpTransactionDate.SelectedDate == null ? objLogin_Information.NullDate : dtpTransactionDate.SelectedDate),
                                            Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate),

                                            out Sql_MyDataSet, out SQL_MyDataAdapter
                                            );

                }
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["MM_TProduceItem_Dataset"] = Sql_MyDataSet;
                    Session["MM_TProduceItem_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();

                    lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TProduceItem].Rows.Count.ToString()) + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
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

        protected void btnSaveAndAuthorize_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {

                string varItemRequestTransactionNumber = "";
                string varBarcodeNumber = "";
                int varError_Number = 0;
                DataSet Sql_MyDataSet = new DataSet();
                Sql_MyDataSet = (DataSet)ViewState["MM_TProduceItem_Dataset"];
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    Save();
                    if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        int varProduceItemID = Convert.ToInt32(ViewState["ProduceItemID"].ToString() == "" ? "0" : ViewState["ProduceItemID"]),
                       varModuleReferenceID = Convert.ToInt32(ViewState["ModuleReferenceID"].ToString() == "" ? "0" : ViewState["ModuleReferenceID"]),
                       varLoginOUID = objLogin_Information.LoginOrganizationUnitID;
                        int varSituationID = 1;

                        // string msg1 = objWS_MaterialManagement.Chk_MM_ProduceItem_Check_Barcode(varProduceItemID, varModuleReferenceID, varSituationID, txtProduceBarcodeNo.Text, Convert.ToDateTime(dtpTransactionDate.SelectedDate));

                        //if (msg1 != "")
                        //{
                        //    ajxmngr.Alert(msg1);
                        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
                        //    return;
                        //}
                        if (Convert.ToDateTime(hdfBarcodeTransactionDate.Value) > Convert.ToDateTime(dtpTransactionDate.SelectedDate))
                        {
                            ajxmngr.Alert("Transaction Date should greater than Barcode Date");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProduceBarcodeNo);
                            return;

                        }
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
                                //Set_Operation_Button();
                                ViewState["Search_From_TextChange"] = true;
                                txtTransactionnumber.Text = varItemRequestTransactionNumber;
                                btnSearch_Click(null, null);
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + varItemRequestTransactionNumber;
                                //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + varItemRequestTransactionNumber;

                            }
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Fail]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                            }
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

        protected void btnClear_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                ViewState["Set_Edit_Delete_Column"] = true;
                ajxmngr.Alert(" Produce Item  is available only for 'Organization Unit' Login");
                lblMessage.Text = " Produce Item  is available only for 'Organization Unit' Login";
                return;
            }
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

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                ViewState["Set_Edit_Delete_Column"] = true;
                ajxmngr.Alert(" Produce Item  is available only for 'Organization Unit' Login");
                lblMessage.Text = " Produce Item  is available only for 'Organization Unit' Login";
                return;
            }

            try
            {
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["MM_TProduceItem_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);


                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TProduceItemDetail].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        ViewState["MM_TProduceItem_Dataset"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TProduceItemDetail].Rows.Count)
                        {
                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                        }
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();

                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TProduceItemDetail].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshSuccessful]["Description"].ToString();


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
                if (((varMoveToRecordCounter + 1) <= (ViewState["MM_TProduceItem_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TProduceItem].Rows.Count) && ((varMoveToRecordCounter) >= 0))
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

        #region Grid ItemInformation
        protected void grdProduceItemInformation_PreRender(object source, EventArgs e)
        {
            //if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true && (Convert.ToBoolean(ViewState["ConfirmationPostBack_GetDetail"]) == true))
            //{
            //    for (int i = 0; i < grdProduceItemInformation.Items.Count; i++)
            //    {
            //        if (Convert.ToBoolean((ViewState["PP_TProduceItem_Detail"] as DataSet).Tables[0].Rows[i][pconst_grdProduceItemInformation_ProductStructerDetailWise]) == true)
            //        {
            //            grdProduceItemInformation.Items[i].BackColor = System.Drawing.ColorTranslator.FromHtml(BL_Common.Common.Const_BackColor_Of_UnMappedRow);
            //        }
            //        else
            //        {
            //            grdProduceItemInformation.Items[i].BackColor = System.Drawing.ColorTranslator.FromHtml(BL_Common.Common.Const_BackColor_Of_MappedRow);
            //        }
            //    }
            //}
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdProduceItemInformation.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdProduceItemInformation, (ViewState["PP_TProduceItem_Detail"] as DataSet).Tables[pconstDataSet_Table_MM_TProduceItemDetail], pconst_grdProduceItemInformation_Edit, pconst_grdProduceItemInformation_Delete, i);

                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
            //   BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, null, grdProduceItemInformation, pconst_grdProduceItemInformation_SerialNo, pconst_grdProduceItemInformation_Units, pconst_grdProduceItemInformation_CreationDate, pconst_grdProduceItemInformation_ModificationDate);
            // BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, null, grdProduceItemInformation, pconst_grdProduceItemInformation_SerialNo, pconst_grdProduceItemInformation_Units, pconst_grdProduceItemInformation_Rate, pconst_grdProduceItemInformation_Amount, pconst_grdProduceItemInformation_CreationDate, pconst_grdProduceItemInformation_ModificationDate);

        }

        protected void grdProduceItemInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind && Convert.ToBoolean(ViewState["All"]) == true)
            {
                grdProduceItemInformation.DataSource = (DataSet)ViewState["PP_TProduceItem_Detail"];
            }
        }

        protected void grdProduceItemInformation_CustomAggregate(object sender, GridCustomAggregateEventArgs e)
        {
            double varTotalNetAmount = 0;
            if ((ViewState["PP_TProduceItem_Detail"] as DataSet).Tables[0].Rows.Count > 0)
            {
                foreach (DataRow row in (ViewState["PP_TProduceItem_Detail"] as DataSet).Tables[0].Rows)
                {
                    if (Convert.ToBoolean(row[pconst_grdProduceItemInformation_Delete]) == false)
                    {
                        varTotalNetAmount = varTotalNetAmount + Convert.ToDouble(row["Amount"]);
                    }
                }
                if (e.Column.UniqueName == pconst_grdProduceItemInformation_Amount)
                {
                    e.Result = varTotalNetAmount.ToString();
                    // txtGrossAmount.Text = varTotalNetAmount.ToString();
                    // txtNetAmount.Text = (varTotalNetAmount + (Convert.ToDouble(txtAdjustmentAmount.Text == "" ? "0" : txtAdjustmentAmount.Text))).ToString();
                    //txtNetAmount.Text = (
                    //                (
                    //                Convert.ToDecimal(varTotalNetAmount) +
                    //                Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text) +
                    //                Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAdjustmentAmount.Text)
                    //                ) +
                    //                 (
                    //                 Convert.ToDecimal(txtDiscount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscount.Text))
                    //                ).ToString();
                }
            }
        }

        protected void grdProduceItemInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdProduceItemInformation, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdProduceItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                (item[pconst_grdProduceItemInformation_SerialNo].Controls[0] as TextBox).Text = (grdProduceItemInformation.Items.Count + 1).ToString();

                (item[pconst_grdProduceItemInformation_SerialNo].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdProduceItemInformation_SerialNo].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdProduceItemInformation_Item].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdProduceItemInformation_Item].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdProduceItemInformation_UOM].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdProduceItemInformation_UOM].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdProduceItemInformation_Units].Controls[0] as RadNumericTextBox).MinValue = 0;
                (item[pconst_grdProduceItemInformation_PackingSizeUnits].Controls[0] as RadNumericTextBox).MinValue = 0;
                (item[pconst_grdProduceItemInformation_SubsetPackingSizeUnits].Controls[0] as RadNumericTextBox).MinValue = 0;
                

                (item[pconst_grdProduceItemInformation_PackingSizeBox].Controls[0] as RadNumericTextBox).ReadOnly = true;
                (item[pconst_grdProduceItemInformation_PackingSizeBox].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdProduceItemInformation_SubsetPackingSizeBox].Controls[0] as RadNumericTextBox).ReadOnly = true;
                (item[pconst_grdProduceItemInformation_SubsetPackingSizeBox].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.None;

                int varDetailID = Convert.ToInt32((item[pconst_grdProduceItemInformation_ProduceItemdetailID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdProduceItemInformation_ProduceItemdetailID].Controls[0] as RadNumericTextBox).Text);

                if (varDetailID != 0)
                {
                    (item[pconst_grdProduceItemInformation_LotNumber].FindControl("lnkbtnUpdateLotNumber") as LinkButton).Enabled = true;
                }

                else
                {
                    (item[pconst_grdProduceItemInformation_LotNumber].FindControl("lnkbtnUpdateLotNumber") as LinkButton).Enabled = false;
                }
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    DisableLinkButton();
                }
                else
                {
                    EnableLinkButton();

                }
                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdProduceItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdProduceItemInformation_ItemCode].Controls[0] as TextBox), (item[pconst_grdProduceItemInformation_Remark].Controls[0] as TextBox));


            }

            if (e.Item is GridCommandItem)
            {
                hdfFixedColumnText1.Value = pconst_grdProduceItemInformation_ItemCode + "," + pconst_grdProduceItemInformation_Item + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;

            }
        }

        protected void grdProduceItemInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            //BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            //objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            //{
            //    Session["grdProduceItemInformation_Row"] = e;

            //    ((e.Item as GridEditableItem)[pconst_grdProduceItemInformation_BarcodeNo].Controls[0] as TextBox).AutoPostBack = true;
            //    // ((e.Item as GridEditableItem)[pconst_grdProduceItemInformation_BarcodeNo].Controls[0] as TextBox).TextChanged += new EventHandler(txtItem_TextChanged);
            //    //  BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdProduceItemInformation.Columns[pconst_grdProduceItemInformation_ColIndex_BarcodeNo].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, ((e.Item as GridEditableItem)[pconst_grdProduceItemInformation_BarcodeNo].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdProduceItemInformation_BarcodeNo.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdProduceItemInformation.ID);


            //    //   ((e.Item as GridEditableItem)[pconst_grdProduceItemInformation_Units].Controls[0] as RadNumericTextBox).AutoPostBack = true;
            //    //  ((e.Item as GridEditableItem)[pconst_grdProduceItemInformation_Units].Controls[0] as RadNumericTextBox).TextChanged += new EventHandler(txtUnits_TextChanged);

            //    //  ((e.Item as GridEditableItem)[pconst_grdProduceItemInformation_Rate].Controls[0] as RadNumericTextBox).AutoPostBack = true;
            //    //   ((e.Item as GridEditableItem)[pconst_grdProduceItemInformation_Rate].Controls[0] as RadNumericTextBox).TextChanged += new EventHandler(txtRate_TextChanged);

            //    BL_Common.Grid_Common_Function.Set_Grid_AttributeForCalculationOFAmount(Session, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, ((e.Item as GridEditableItem)[pconst_grdProduceItemInformation_Units].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdProduceItemInformation_Rate].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdProduceItemInformation_Amount].Controls[0] as TextBox));

            //}

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdProduceItemInformation_Row"] = e;
                ((e.Item as GridEditableItem)[pconst_grdProduceItemInformation_ItemCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdProduceItemInformation_ItemCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtItem_TextChanged);


                ((e.Item as GridEditableItem)[pconst_grdProduceItemInformation_Units].Controls[0] as RadNumericTextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdProduceItemInformation_Units].Controls[0] as RadNumericTextBox).TextChanged += new EventHandler(txtUnits_TextChanged);


                ((e.Item as GridEditableItem)[pconst_grdProduceItemInformation_PackingSizeUnits].Controls[0] as RadNumericTextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdProduceItemInformation_PackingSizeUnits].Controls[0] as RadNumericTextBox).TextChanged += new EventHandler(txtPackingSizeUnits_TextChanged);

                ((e.Item as GridEditableItem)[pconst_grdProduceItemInformation_SubsetPackingSizeUnits].Controls[0] as RadNumericTextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdProduceItemInformation_SubsetPackingSizeUnits].Controls[0] as RadNumericTextBox).TextChanged += new EventHandler(txtSubsetPackingSizeUnits_TextChanged);


                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdProduceItemInformation.Columns[pconst_grdProduceItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, ((e.Item as GridEditableItem)[pconst_grdProduceItemInformation_ItemCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdProduceItemInformation_ItemCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdProduceItemInformation.ID);

             
            }
        }

        protected void txtItem_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdProduceItemInformation_ItemCode.ToString()), out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? (objLogin_Information.LoginCompanyID).ToString() : hdfCompanyID.Value), 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, 0, (sender as TextBox).Text, false, false, 0, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two));

            (varGridEditableItem[pconst_grdProduceItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdProduceItemInformation_ItemCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdProduceItemInformation_Item].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            (varGridEditableItem[pconst_grdProduceItemInformation_UOMIDComp].Controls[0] as RadNumericTextBox).Text = My_DataRow["PurchaseUOMID"].ToString();
            (varGridEditableItem[pconst_grdProduceItemInformation_UOMCode].Controls[0] as TextBox).Text = My_DataRow["PurchaseUOMCode"].ToString();
            (varGridEditableItem[pconst_grdProduceItemInformation_UOM].Controls[0] as TextBox).Text = My_DataRow["PurchaseUOM"].ToString();
            //(varGridEditableItem[pconst_grdProduceItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["DecimalAllowed"].ToString() == "" ? false.ToString() : My_DataRow["DecimalAllowed"].ToString());
            //(varGridEditableItem[pconst_grdProduceItemInformation_StandardCost].Controls[0] as RadNumericTextBox).Text = My_DataRow["StandardCost"].ToString();


            if ((varGridEditableItem[pconst_grdProduceItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text != "")
            {
                //Commented below part as per Naresh on 09 nov,2020. It should allow same Produce Barcode Item and Detail Item.
                //if (Convert.ToInt32(hdfHeaderItemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfHeaderItemID.Value) == Convert.ToInt32(My_DataRow["ID"].ToString()))
                //{
                //    (varGridEditableItem[pconst_grdProduceItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text = "";
                //    (varGridEditableItem[pconst_grdProduceItemInformation_ItemCode].Controls[0] as TextBox).Text = "";
                //    (varGridEditableItem[pconst_grdProduceItemInformation_Item].Controls[0] as TextBox).Text = "";
                //    (varGridEditableItem[pconst_grdProduceItemInformation_UOMIDComp].Controls[0] as RadNumericTextBox).Text = "";
                //    (varGridEditableItem[pconst_grdProduceItemInformation_UOMCode].Controls[0] as TextBox).Text = "";
                //    (varGridEditableItem[pconst_grdProduceItemInformation_UOM].Controls[0] as TextBox).Text = "";

                //    (varGridEditableItem[pconst_grdProduceItemInformation_Units].Controls[0] as RadNumericTextBox).Text = "";
                //    (varGridEditableItem[pconst_grdProduceItemInformation_PackingSizeUnits].Controls[0] as RadNumericTextBox).Text = "";
                //    (varGridEditableItem[pconst_grdProduceItemInformation_PackingSizeBox].Controls[0] as RadNumericTextBox).Text = "";
                //    (varGridEditableItem[pconst_grdProduceItemInformation_SubsetPackingSizeUnits].Controls[0] as RadNumericTextBox).Text = "";
                //    (varGridEditableItem[pconst_grdProduceItemInformation_SubsetPackingSizeBox].Controls[0] as RadNumericTextBox).Text = "";

                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdProduceItemInformation_ItemCode].Controls[0] as TextBox));
                //    ajxmngr.Alert("Provided Produce Barcode Item and Detail Item cannot be same");
                //    return;
                //}
                string msg1 = BL_Common.Form_Common_Method.Check_Item_HSNCode(Session, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? "0" : hdfOrganizationUnitID.Value),
                Convert.ToInt32((varGridEditableItem[pconst_grdProduceItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text == "" ? "0" : (varGridEditableItem[pconst_grdProduceItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text), (int)BL_Common.Common.Enum_SituationID.None);

                if (msg1 != "")
                {
                    (varGridEditableItem[pconst_grdProduceItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdProduceItemInformation_ItemCode].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdProduceItemInformation_Item].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdProduceItemInformation_UOMIDComp].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdProduceItemInformation_UOMCode].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdProduceItemInformation_UOM].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdProduceItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked = false;

                    (varGridEditableItem[pconst_grdProduceItemInformation_Units].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdProduceItemInformation_PackingSizeUnits].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdProduceItemInformation_PackingSizeBox].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdProduceItemInformation_SubsetPackingSizeUnits].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdProduceItemInformation_SubsetPackingSizeBox].Controls[0] as RadNumericTextBox).Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdProduceItemInformation_ItemCode].Controls[0] as TextBox));
                    ajxmngr.Alert(msg1);
                    return;
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdProduceItemInformation_Units].Controls[0] as RadNumericTextBox));
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdProduceItemInformation_Units].Controls[0] as RadNumericTextBox));
            }

            //BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session, grdProduceItemInformation, (varGridEditableItem[pconst_grdProduceItemInformation_ItemCode].Controls[0] as TextBox).Text, (varGridEditableItem[pconst_grdProduceItemInformation_Item].Controls[0] as TextBox).Text);

            //hdfSearchComponent.Value = "";
            ViewState["SearchComponentButtonClicked"] = false;


        }

        protected void txtUnits_TextChanged(object sender, EventArgs e)
        {
            
            GridEditableItem varGridEditableItem = (sender as RadNumericTextBox).NamingContainer as GridEditableItem;
            if ((varGridEditableItem[pconst_grdProduceItemInformation_ItemCode].Controls[0] as TextBox).Text == "")
            {
                (varGridEditableItem[pconst_grdProduceItemInformation_ItemCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdProduceItemInformation_Units].Controls[0] as RadNumericTextBox).Text = "";
                ajxmngr.Alert("Please Provide Item Code");
                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdProduceItemInformation, varGridEditableItem.ItemIndex, pconst_grdProduceItemInformation_ItemCode, false);
                return;
            }
            else if ((varGridEditableItem[pconst_grdProduceItemInformation_Units].Controls[0] as RadNumericTextBox).Text == "")
            {
                (varGridEditableItem[pconst_grdProduceItemInformation_Units].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdProduceItemInformation_PackingSizeUnits].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdProduceItemInformation_PackingSizeBox].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdProduceItemInformation_SubsetPackingSizeUnits].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdProduceItemInformation_SubsetPackingSizeBox].Controls[0] as RadNumericTextBox).Text = "";

                //ajxmngr.Alert("Please Provide Units");
                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdProduceItemInformation, varGridEditableItem.ItemIndex, pconst_grdProduceItemInformation_Units, false);
                return;
            }
            else
            {
                (varGridEditableItem[pconst_grdProduceItemInformation_PackingSizeUnits].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdProduceItemInformation_PackingSizeBox].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdProduceItemInformation_SubsetPackingSizeUnits].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdProduceItemInformation_SubsetPackingSizeBox].Controls[0] as RadNumericTextBox).Text = "";

                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdProduceItemInformation, varGridEditableItem.ItemIndex, pconst_grdProduceItemInformation_PackingSizeUnits, false);
            }


        }

        protected void txtPackingSizeUnits_TextChanged(object sender, EventArgs e)
        {            
            GridEditableItem varGridEditableItem = (sender as RadNumericTextBox).NamingContainer as GridEditableItem;

            string varUnits = Convert.ToString((varGridEditableItem[pconst_grdProduceItemInformation_Units].Controls[0] as RadNumericTextBox).Text);
            string varPackingSizeUnits = Convert.ToString((varGridEditableItem[pconst_grdProduceItemInformation_PackingSizeUnits].Controls[0] as RadNumericTextBox).Text);
            
            if (varUnits == "" || varUnits == "0")
            {
                (varGridEditableItem[pconst_grdProduceItemInformation_Units].Controls[0] as RadNumericTextBox).Text = "";                
                ajxmngr.Alert("Please Provide Units");
                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdProduceItemInformation, varGridEditableItem.ItemIndex, pconst_grdProduceItemInformation_Units, false);
                return;
            }

            else if (varPackingSizeUnits == "" || varPackingSizeUnits == "0")
            {

                ClearPackingSize( varGridEditableItem);
                return;
            }
                 
            else if (Convert.ToDecimal(varPackingSizeUnits) > Convert.ToDecimal(varUnits))
            {                            
                ajxmngr.Alert("Packing Size Units cannot be greater than Units");
                ClearPackingSize( varGridEditableItem);
                return;
            }

            decimal varPackingSizeBox = (Convert.ToDecimal(varUnits) / Convert.ToDecimal(varPackingSizeUnits));

            if (Convert.ToDecimal(varUnits) != (Convert.ToDecimal(varPackingSizeUnits) * Convert.ToInt32(varPackingSizeBox)))
            {                 
                ajxmngr.Alert("Packing Size Units not matched with Units. Units should divisable by Packing Size Units.");
                ClearPackingSize( varGridEditableItem);
                return;
            }
            else if (Convert.ToString(varPackingSizeBox).Contains("."))
            {                
                ajxmngr.Alert("Packing Size Box cannot be in decimal value");
                ClearPackingSize(varGridEditableItem);
                return;
            }
            else
            {
                (varGridEditableItem[pconst_grdProduceItemInformation_PackingSizeBox].Controls[0] as RadNumericTextBox).Text = Convert.ToString(varPackingSizeBox);
                (varGridEditableItem[pconst_grdProduceItemInformation_SubsetPackingSizeUnits].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdProduceItemInformation_SubsetPackingSizeBox].Controls[0] as RadNumericTextBox).Text = "";

                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdProduceItemInformation, varGridEditableItem.ItemIndex, pconst_grdProduceItemInformation_SubsetPackingSizeUnits, false);

            }


        }

        private void ClearPackingSize(GridEditableItem varGridEditableItem)
        {             
                (varGridEditableItem[pconst_grdProduceItemInformation_PackingSizeUnits].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdProduceItemInformation_PackingSizeBox].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdProduceItemInformation_SubsetPackingSizeUnits].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdProduceItemInformation_SubsetPackingSizeBox].Controls[0] as RadNumericTextBox).Text = "";
                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdProduceItemInformation, varGridEditableItem.ItemIndex, pconst_grdProduceItemInformation_PackingSizeUnits, false);
                       
        }
        protected void txtSubsetPackingSizeUnits_TextChanged(object sender, EventArgs e)
        {
             
            GridEditableItem varGridEditableItem = (sender as RadNumericTextBox).NamingContainer as GridEditableItem;

            string varPackingSizeUnits = Convert.ToString((varGridEditableItem[pconst_grdProduceItemInformation_PackingSizeUnits].Controls[0] as RadNumericTextBox).Text);
            string varSubsetPackingSizeUnits = Convert.ToString((varGridEditableItem[pconst_grdProduceItemInformation_SubsetPackingSizeUnits].Controls[0] as RadNumericTextBox).Text);

            bool varIsError = false;
            if ((varGridEditableItem[pconst_grdProduceItemInformation_Units].Controls[0] as RadNumericTextBox).Text == "")
            {
                (varGridEditableItem[pconst_grdProduceItemInformation_Units].Controls[0] as RadNumericTextBox).Text = "";
                ajxmngr.Alert("Please Provide Units");
                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdProduceItemInformation, varGridEditableItem.ItemIndex, pconst_grdProduceItemInformation_Units, false);
                return;
            }

            else if (varPackingSizeUnits == "" || varPackingSizeUnits == "0")
            {
                (varGridEditableItem[pconst_grdProduceItemInformation_PackingSizeUnits].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdProduceItemInformation_PackingSizeBox].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdProduceItemInformation_SubsetPackingSizeUnits].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdProduceItemInformation_SubsetPackingSizeBox].Controls[0] as RadNumericTextBox).Text = "";

                ajxmngr.Alert("Please Provide Packing Size Units");
                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdProduceItemInformation, varGridEditableItem.ItemIndex, pconst_grdProduceItemInformation_PackingSizeUnits, false);
                return;
            }

            else if ((varGridEditableItem[pconst_grdProduceItemInformation_PackingSizeBox].Controls[0] as RadNumericTextBox).Text == "" ||
                (varGridEditableItem[pconst_grdProduceItemInformation_PackingSizeBox].Controls[0] as RadNumericTextBox).Text == "0")
            {
                (varGridEditableItem[pconst_grdProduceItemInformation_PackingSizeUnits].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdProduceItemInformation_PackingSizeBox].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdProduceItemInformation_SubsetPackingSizeUnits].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdProduceItemInformation_SubsetPackingSizeBox].Controls[0] as RadNumericTextBox).Text = "";

                ajxmngr.Alert("Packing Size Box cannot be empty or zero.");
                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdProduceItemInformation, varGridEditableItem.ItemIndex, pconst_grdProduceItemInformation_PackingSizeUnits, false);
                return;
            }
            else if (varSubsetPackingSizeUnits == "" || varSubsetPackingSizeUnits == "0")
            {
                ClearSubsetPackingSize(varGridEditableItem);
                return;
            }
  
            else if (Convert.ToDecimal(varSubsetPackingSizeUnits) > Convert.ToDecimal(varPackingSizeUnits))
            {                 
                ajxmngr.Alert("Subset Packing Size Units cannot be greater than Packing size Units");
                ClearSubsetPackingSize(varGridEditableItem);
                return;
            }

            decimal varSubsetPackingSizeBox = (Convert.ToDecimal(varPackingSizeUnits) / Convert.ToDecimal(varSubsetPackingSizeUnits));

            if (Convert.ToDecimal(varPackingSizeUnits) != (Convert.ToDecimal(varSubsetPackingSizeUnits) * Convert.ToInt32(varSubsetPackingSizeBox)))
            {
                
                ajxmngr.Alert("Subset Packing Size Units not matched with Packing Size Units. Subset Packing Size Units should divisable by Packing Size Units.");
                ClearSubsetPackingSize(varGridEditableItem);
                return;

            }
            else if (Convert.ToString(varSubsetPackingSizeBox).Contains("."))
            {
                varIsError = true;
                ajxmngr.Alert("Subset Packing Size Box cannot be in decimal value");
                ClearSubsetPackingSize(varGridEditableItem);
                return;

            }
            else
            {
                (varGridEditableItem[pconst_grdProduceItemInformation_SubsetPackingSizeBox].Controls[0] as RadNumericTextBox).Text = Convert.ToString(varSubsetPackingSizeBox);
                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdProduceItemInformation, varGridEditableItem.ItemIndex, pconst_grdProduceItemInformation_Remark, false);
            }
        }
        private void ClearSubsetPackingSize(GridEditableItem varGridEditableItem)
        {
            (varGridEditableItem[pconst_grdProduceItemInformation_SubsetPackingSizeUnits].Controls[0] as RadNumericTextBox).Text = "";
            (varGridEditableItem[pconst_grdProduceItemInformation_SubsetPackingSizeBox].Controls[0] as RadNumericTextBox).Text = "";
            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdProduceItemInformation, varGridEditableItem.ItemIndex, pconst_grdProduceItemInformation_SubsetPackingSizeUnits, false);

        }
        protected void grdProduceItemInformation_ItemCommand(object source, GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet = new DataSet();
            SQL_MyDataSet = (DataSet)ViewState["MM_TProduceItem_Dataset"];
            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
            ViewState["All"] = true;

            if ((e.CommandName == RadGrid.DeleteCommandName))
            {
                if ((grdProduceItemInformation.Items[e.Item.ItemIndex][pconst_grdProduceItemInformation_ProduceItemdetailID].Text != BL_Common.Common.Const_Zero_Value_In_String_DataType) && (grdProduceItemInformation.Items[e.Item.ItemIndex][pconst_grdProduceItemInformation_ProduceItemdetailID].Text != pconst_grdBlankSpace)
                         && ((e.CommandName == RadGrid.EditCommandName) || (e.CommandName == RadGrid.DeleteCommandName)))
                {
                    e.Canceled = true;
                    ajxmngr.Alert("Delete Not Allowed.");
                    return;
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
                    BL_Common.Grid_Common_Function.Set_Serial_Number((ViewState["PP_TProduceItem_Detail"] as DataSet).Tables[pconstDataSet_Table_MM_TProduceItemDetail], pconst_grdProduceItemInformation_Edit, pconst_grdProduceItemInformation_Delete, pconst_grdProduceItemInformation_SerialNo);
                }
                ViewState["Enable_Edit_Delete_Column"] = true;
                if (e.CommandName != RadGrid.PerformInsertCommandName)
                {
                    ViewState["ProduceItem_Detail_SerialNo"] = 0;
                }

            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                ViewState["PP_TProduceItem_Detail"] = null;
                ViewState["PP_TProduceItem_Detail"] = (ViewState["PP_TProduceItem_Detail"] as DataSet).Copy();
                ViewState["ProduceItem_Detail_SerialNo"] = 0;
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
                    if ((grdProduceItemInformation.EditItems.Count != 0) || (grdProduceItemInformation.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }

                    if (hdfOrganizationUnitID.Value == "")
                    {
                        ajxmngr.Alert((ViewState["MM_TProduceItem_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                        e.Canceled = true;


                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    }
                }

            }
            if ((e.CommandName == RadGrid.CancelCommandName) || (e.CommandName == RadGrid.InitInsertCommandName))
            {
                ViewState["ProduceItem_Detail_SerialNo"] = 0;
            }
            if ((e.CommandName == RadGrid.EditCommandName) || (e.CommandName == "RowClick"))
            {
                ViewState["Enable_Edit_Delete_Column"] = true;
                ViewState["ProduceItem_Detail_SerialNo"] = grdProduceItemInformation.Items[e.Item.ItemIndex][pconst_grdProduceItemInformation_SerialNo].Text;
            }

        }

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (varColumnUniqueName == pconst_grdProduceItemInformation_ItemIDComp)
                {
                    ajxmngr.Alert("Please Provide Item");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdProduceItemInformation, varItemIndex, pconst_grdProduceItemInformation_ItemCode, false);
                }

                if (varColumnUniqueName == pconst_grdProduceItemInformation_Units)
                {
                    ajxmngr.Alert("Please Provide Units");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdProduceItemInformation, varItemIndex, pconst_grdProduceItemInformation_Units, false);
                }

                if (varColumnUniqueName == pconst_grdProduceItemInformation_PackingSizeUnits)
                {
                    ajxmngr.Alert("Please Provide Packing Size Units");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdProduceItemInformation, varItemIndex, pconst_grdProduceItemInformation_PackingSizeUnits, false);
                }

                if (varColumnUniqueName == pconst_grdProduceItemInformation_SubsetPackingSizeUnits)
                {
                    ajxmngr.Alert("Please Provide Subset Packing Size Units");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdProduceItemInformation, varItemIndex, pconst_grdProduceItemInformation_SubsetPackingSizeUnits, false);
                }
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
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_TProduceItem_Detail"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TProduceItemDetail].NewRow();
                    }
                    else
                    {
                        // DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TProduceItemDetail].Rows[e.Item.ItemIndex];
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
                                DataSet_Row[pconst_grdProduceItemInformation_Delete] = false;
                                //DataSet_Row[pconst_grdProduceItemInformation_GenerateProduceItemdetailID] = 0;
                                DataSet_Row[pconst_grdProduceItemInformation_SerialNo] = grdProduceItemInformation.Items.Count + 1;
                                ViewState["ProduceItem_Detail_SerialNo"] = grdProduceItemInformation.Items.Count + 1;
                                SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TProduceItemDetail].Rows.Add(DataSet_Row);

                                ViewState["PP_TProduceItem_Detail"] = SQL_MyDataSet_Detail_Information;
                                grdProduceItemInformation.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TProduceItemDetail].Rows.Count;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdProduceItemInformation_Edit] = true;
                                ViewState["PP_TProduceItem_Detail"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdProduceItemInformation.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_TProduceItem_Detail"];
                    ViewState["Item_Deleted"] = !Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TProduceItemDetail].Rows[e.Item.ItemIndex][pconst_grdProduceItemInformation_Delete]);
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TProduceItemDetail].Rows[e.Item.ItemIndex][pconst_grdProduceItemInformation_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TProduceItemDetail].Rows[e.Item.ItemIndex][pconst_grdProduceItemInformation_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TProduceItemDetail].Rows[e.Item.ItemIndex][pconst_grdProduceItemInformation_Delete].ToString()));
                    ViewState["PP_TProduceItem_Detail"] = SQL_MyDataSet_Detail_Information;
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

        //protected void txtItem_TextChanged(object sender, EventArgs e)
        //{
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
        //    grdProduceItemInformation.Focus();
        //    GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
        //    DataRow My_DataRow;
        //    LinkButton lnkbtnAttribute = new LinkButton();

        //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.TwentyOne, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdProduceItemInformation_ItemCode.ToString()), out My_DataRow,
        //     objLogin_Information.LoginCompanyID, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, 0, (sender as TextBox).Text.Trim(), false, false, 0, 0, 0, BL_Common.Common.Enum_SituationID.TwentyOne);


        //    (varGridEditableItem[pconst_grdProduceItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
        //    (varGridEditableItem[pconst_grdProduceItemInformation_BarcodeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["BarcodeID"].ToString();
        //    (varGridEditableItem[pconst_grdProduceItemInformation_BarcodeDetailID].Controls[0] as RadNumericTextBox).Text = My_DataRow["BarcodeDetailID"].ToString();
        //    (varGridEditableItem[pconst_grdProduceItemInformation_ItemCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
        //    (varGridEditableItem[pconst_grdProduceItemInformation_BarcodeNo].Controls[0] as TextBox).Text = My_DataRow["BarcodeNo"].ToString();
        //    (varGridEditableItem[pconst_grdProduceItemInformation_Item].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
        //    (varGridEditableItem[pconst_grdProduceItemInformation_ConsumedUnits].Controls[0] as RadNumericTextBox).Text = My_DataRow["ConsumedUnits"].ToString();
        //    (varGridEditableItem[pconst_grdProduceItemInformation_ConsumableUnits].Controls[0] as RadNumericTextBox).Text = My_DataRow["AvailableUnits"].ToString();
        //    (varGridEditableItem[pconst_grdProduceItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text = My_DataRow["BaseUOMID"].ToString();
        //    (varGridEditableItem[pconst_grdProduceItemInformation_UOMCode].Controls[0] as TextBox).Text = My_DataRow["BaseUOMCode"].ToString();
        //    (varGridEditableItem[pconst_grdProduceItemInformation_UOM].Controls[0] as TextBox).Text = My_DataRow["BaseUOM"].ToString();
        //    (varGridEditableItem[pconst_grdProduceItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["DecimalAllowed"].ToString() == "" ? "false" : My_DataRow["DecimalAllowed"].ToString());
        //    //(varGridEditableItem[pconst_grdProduceItemInformation_Rate].Controls[0] as TextBox).Text = My_DataRow["Rate"].ToString();
        //    (varGridEditableItem[pconst_grdProduceItemInformation_Rate].Controls[0] as TextBox).Text = "0";
        //    (varGridEditableItem[pconst_grdProduceItemInformation_Units].Controls[0] as TextBox).Text = My_DataRow["ConsumableUnits"].ToString();

        //    //(varGridEditableItem[pconst_grdProduceItemInformation_Amount].Controls[0] as TextBox).Text = (
        //    //Convert.ToDecimal((varGridEditableItem[pconst_grdProduceItemInformation_Rate].Controls[0] as TextBox).Text == "" ? "0" : (varGridEditableItem[pconst_grdProduceItemInformation_Rate].Controls[0] as TextBox).Text) *
        //    //Convert.ToDecimal((varGridEditableItem[pconst_grdProduceItemInformation_Units].Controls[0] as TextBox).Text == "" ? "0" : (varGridEditableItem[pconst_grdProduceItemInformation_Units].Controls[0] as TextBox).Text)).ToString();
        //    (varGridEditableItem[pconst_grdProduceItemInformation_Amount].Controls[0] as TextBox).Text = "0";

        //    ViewState["SearchComponentButtonClicked"] = false;

        //    if ((varGridEditableItem[pconst_grdProduceItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text == "")
        //    {
        //        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdProduceItemInformation, varGridEditableItem.ItemIndex, pconst_grdProduceItemInformation_BarcodeNo, false);
        //    }
        //    else
        //    {
        //        //BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session, grdProduceItemInformation, (varGridEditableItem[grdProduceItemInformation.Columns[pconst_grdProduceItemInformation_ColIndex_ItemCode].UniqueName].Controls[0] as TextBox).Text, (varGridEditableItem[grdProduceItemInformation.Columns[pconst_grdProduceItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).Text);
        //        // BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdProduceItemInformation, varGridEditableItem.ItemIndex, pconst_grdProduceItemInformation_Units, false);
        //        if (Convert.ToDecimal((varGridEditableItem[pconst_grdProduceItemInformation_Units].Controls[0] as TextBox).Text == "" ? "0" : (varGridEditableItem[pconst_grdProduceItemInformation_Units].Controls[0] as TextBox).Text) == 0)
        //        {
        //            //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdProduceItemInformation_Units].Controls[0] as RadNumericTextBox));
        //            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdProduceItemInformation, varGridEditableItem.ItemIndex, pconst_grdProduceItemInformation_Units, false);

        //        }
        //        else
        //        {
        //            // BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdProduceItemInformation_Employee].Controls[0] as TextBox));
        //            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdProduceItemInformation, varGridEditableItem.ItemIndex, pconst_grdProduceItemInformation_Rate, false);


        //        }

        //    }
        //    hdfSearchComponent.Value = "";
        //}

        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {
            if ((ViewState["PP_TProduceItem_Detail"] as DataSet).Tables[pconstDataSet_Table_MM_TProduceItemDetail].Rows.Count != 0)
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

                hdfCompanyID.Value = My_DataRow["CompanyID"].ToString();
                hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
                txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
                txtOrganizationUnitDescription.Text = My_DataRow["Description"].ToString();
                hdfOUCalendarStartingDate.Value = My_DataRow["OUCalendarStartingDate"].ToString();

                ViewState["OrganizationUnitCode"] = txtOrganizationUnitCode.Text;

                if (hdfOrganizationUnitID.Value != "")
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TProduceItem, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);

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

        //protected void txtRequisitionerEmployeeCode_TextChanged(object sender, EventArgs e)
        //{
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

        //    DataRow My_DataRow;
        //    // Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdProduceItemInformation_EmployeeCode.ToString()), out My_DataRow);
        //    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, (sender as TextBox).Text.Trim(), true, false, HttpUtility.UrlEncode(pconst_grdProduceItemInformation_EmployeeCode.ToString()), out My_DataRow);

        //    (varGridEditableItem[pconst_grdProduceItemInformation_EmployeeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
        //    (varGridEditableItem[pconst_grdProduceItemInformation_EmployeeCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
        //    (varGridEditableItem[pconst_grdProduceItemInformation_Employee].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

        //    if ((varGridEditableItem[pconst_grdProduceItemInformation_EmployeeID].Controls[0] as RadNumericTextBox).Text == "")
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdProduceItemInformation_Employee].Controls[0] as TextBox));

        //    }
        //    else
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdProduceItemInformation_Remark].Controls[0] as TextBox));
        //    }
        //    hdfSearchComponent.Value = "";
        //    ViewState["SearchComponentButtonClicked"] = false;
        //}


        protected void txtTransactionnumber_TextChange(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TProduceItem, txtTransactionnumber.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtTransactionnumber.ID, out My_DataRow,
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
        }

        protected void cmbProduceName_SelectedIndexChanged(object o, EventArgs e)
        {

        }

        #region Set_Value_To_DateTime_Controls

        public void Set_Value_To_DateTime_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            dtpTransactionDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            dtpEntryDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            SetLotNumber();
            //cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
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
                hdfCompanyID.Value = objLogin_Information.LoginCompanyID.ToString();
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnitCode.Enabled = false;

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TProduceItem, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);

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
                hdfCompanyID.Value = "";
                hdfOUCalendarStartingDate.Value = "";
                txtOrganizationUnitCode.ReadOnly = false;
                imgbtnOrganizationUnitCode.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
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
                //else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                //}
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                //else if (txtRemark.Text == "")
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                //}
                else if (txtProduceBarcodeNo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProduceBarcodeNo);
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
                //else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                //}
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                //else if (txtRemark.Text == "")
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                //}
                else if (txtProduceBarcodeNo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProduceBarcodeNo);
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
                //else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                //}
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                //else if (txtRemark.Text == "")
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                //}
                else if (txtProduceBarcodeNo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProduceBarcodeNo);
                }
            }
            else if (ctrl == dtpTransactionDate)
            {
                if (dtpTransactionDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpTransactionDate);
                }
                //else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                //}
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                //else if (txtRemark.Text == "")
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                //}
                else if (txtProduceBarcodeNo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProduceBarcodeNo);
                }
            }
            //else if (ctrl == cmbStatus)
            //{
            //    if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
            //    }
            //    else if (dtpEntryDate.SelectedDate == null)
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
            //    }
            //    //else if (txtRemark.Text == "")
            //    //{
            //    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
            //    //}
            //    else if (txtProduceBarcodeNo.Text == "")
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProduceBarcodeNo);
            //    }
            //}
            else if (ctrl == dtpEntryDate)
            {
                if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                //else if (txtRemark.Text == "")
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                //}
                else if (txtProduceBarcodeNo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProduceBarcodeNo);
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
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdProduceItemInformation_Row"];

                    txtItem_TextChanged(((e1.Item as GridEditableItem)[pconst_grdProduceItemInformation_ItemCode].Controls[0] as TextBox), e);
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdProduceItemInformation, (e1.Item as GridEditableItem).ItemIndex, pconst_grdProduceItemInformation_Units, false);
                }

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdProduceItemInformation_Row"];

                    //txtRequisitionerEmployeeCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdProduceItemInformation_Employee].Controls[0] as TextBox), e);

                }
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdProduceItemInformation_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        // txtUOM_TextChanged(((e1.Item as GridEditableItem)[pconst_grdProduceItemInformation_UOMCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        // txtUOM_TextChanged(((e1.Item as GridEditableItem)[pconst_grdProduceItemInformation_UOM].Controls[0] as TextBox), e);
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

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TProduceItem, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);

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
                        if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TProduceItem), (ViewState["MM_TProduceItem_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TProduceItem);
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
                                            if (varSearchComponent_Grid[2] == grdProduceItemInformation.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdProduceItemInformation_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdProduceItemInformation_ItemCode)
                                                {

                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdProduceItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdProduceItemInformation_ItemCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdProduceItemInformation_Item].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdProduceItemInformation_UOMIDComp].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdProduceItemInformation_UOMCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdProduceItemInformation_UOM].Controls[0] as TextBox);
                                                    //varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdProduceItemInformation_DecimalAllowed].Controls[0] as CheckBox);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);
                                                    if (((e1.Item as GridEditableItem)[pconst_grdProduceItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text == "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdProduceItemInformation_ItemCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        if (Convert.ToInt32(hdfHeaderItemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfHeaderItemID.Value) == Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdProduceItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text))
                                                        {
                                                            ((e1.Item as GridEditableItem)[pconst_grdProduceItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdProduceItemInformation_ItemCode].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdProduceItemInformation_Item].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdProduceItemInformation_UOMIDComp].Controls[0] as RadNumericTextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdProduceItemInformation_UOMCode].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdProduceItemInformation_UOM].Controls[0] as TextBox).Text = "";

                                                            ((e1.Item as GridEditableItem)[pconst_grdProduceItemInformation_Units].Controls[0] as RadNumericTextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdProduceItemInformation_PackingSizeUnits].Controls[0] as RadNumericTextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdProduceItemInformation_PackingSizeBox].Controls[0] as RadNumericTextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdProduceItemInformation_SubsetPackingSizeUnits].Controls[0] as RadNumericTextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdProduceItemInformation_SubsetPackingSizeBox].Controls[0] as RadNumericTextBox).Text = "";

                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdProduceItemInformation_ItemCode].Controls[0] as TextBox));
                                                            ajxmngr.Alert("Provided Produce Barcode Item and Detail Item cannot be same");
                                                            return;
                                                        }
                                                        string msg1 = BL_Common.Form_Common_Method.Check_Item_HSNCode(Session, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? "0" : hdfOrganizationUnitID.Value),
                                                            Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdProduceItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text == "" ? "0" : ((e1.Item as GridEditableItem)[pconst_grdProduceItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text), (int)BL_Common.Common.Enum_SituationID.None);

                                                        if (msg1 != "")
                                                        {
                                                            ((e1.Item as GridEditableItem)[pconst_grdProduceItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdProduceItemInformation_ItemCode].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdProduceItemInformation_Item].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdProduceItemInformation_UOMIDComp].Controls[0] as RadNumericTextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdProduceItemInformation_UOMCode].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdProduceItemInformation_UOM].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdProduceItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked = false;

                                                            ((e1.Item as GridEditableItem)[pconst_grdProduceItemInformation_Units].Controls[0] as RadNumericTextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdProduceItemInformation_PackingSizeUnits].Controls[0] as RadNumericTextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdProduceItemInformation_PackingSizeBox].Controls[0] as RadNumericTextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdProduceItemInformation_SubsetPackingSizeUnits].Controls[0] as RadNumericTextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdProduceItemInformation_SubsetPackingSizeBox].Controls[0] as RadNumericTextBox).Text = "";

                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdProduceItemInformation_ItemCode].Controls[0] as TextBox));
                                                            ajxmngr.Alert(msg1);
                                                            return;
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdProduceItemInformation_Units].Controls[0] as RadNumericTextBox));
                                                        }

                                                        // BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session, grdProduceItemInformation, ((e1.Item as GridEditableItem)[pconst_grdProduceItemInformation_ItemCode].Controls[0] as TextBox).Text, ((e1.Item as GridEditableItem)[pconst_grdProduceItemInformation_Item].Controls[0] as TextBox).Text);

                                                    }



                                                    hdfSearchComponent.Value = "";
                                                }
                                                Session["grdProduceItemInformation_Row"] = null;
                                            }
                                        }


                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom:
                                    {
                                        if (varSearchComponent_Grid[2] == grdProduceItemInformation.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdProduceItemInformation_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdProduceItemInformation_UOMCode)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdProduceItemInformation_UOMID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdProduceItemInformation_UOMCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdProduceItemInformation_UOM].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdProduceItemInformation_DecimalAllowed].Controls[0] as CheckBox);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                hdfSearchComponent.Value = "";

                                                if (((e1.Item as GridEditableItem)[pconst_grdProduceItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdProduceItemInformation_Units].Controls[0] as RadNumericTextBox);
                                                }
                                                else
                                                {
                                                    if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdProduceItemInformation_UOMCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdProduceItemInformation_UOM].Controls[0] as TextBox));
                                                    }
                                                }
                                            }
                                            Session["grdProduceItemInformation_Row"] = null;
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TProduceItem:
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
                                                DisableLinkButton();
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
                                                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TProduceItem, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);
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
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem_Barcode:
                                    {
                                        if (varSearchComponent[2].ToString() == txtProduceBarcodeNo.ID.ToString())
                                        {


                                            //varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_BarcodeshelvesID].Controls[0] as RadNumericTextBox);
                                            //varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_BarcodeDetailID].Controls[0] as RadNumericTextBox);
                                            //varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox);
                                            //varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox);
                                            //varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_Item].Controls[0] as TextBox);
                                            //varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox);
                                            //varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox);
                                            //varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox);
                                            //varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox);
                                            //varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_BarcodeID].Controls[0] as RadNumericTextBox);
                                            //varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_BarcodeNo].Controls[0] as TextBox);
                                            //varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ConsumedUnits].Controls[0] as RadNumericTextBox);
                                            //varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_Rate].Controls[0] as TextBox);
                                            //varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_Units].Controls[0] as TextBox);
                                            //varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ConsumableUnits].Controls[0] as RadNumericTextBox);
                                            //varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_TransactionDate1].Controls[0] as TextBox);

                                            //varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ShelvesID].Controls[0] as RadNumericTextBox); //New Changes As per Shelves Inventory on 17.10.2018 By Vivek
                                            //varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ShelvesCode].Controls[0] as TextBox);
                                            //varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_Shelves].Controls[0] as TextBox);
                                            //varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_Weight].Controls[0] as RadNumericTextBox);

                                            varControlArrayList.Add(hdfHeaderBarcodeShelvesID);
                                            varControlArrayList.Add(hdfHeaderBarcodeDetailID);
                                            varControlArrayList.Add(hdfHeaderItemID);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(hdfHeaderBarcodeID);
                                            varControlArrayList.Add(txtProduceBarcodeNo);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(txtHeaderAvailableUnits);
                                            varControlArrayList.Add(hdfBarcodeTransactionDate);



                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[0]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_8, varSearchComponent.Length);


                                            if (hdfHeaderBarcodeID.Value != "")
                                            {

                                                EnableLinkButton();
                                            }
                                            else
                                            {
                                                txtProduceBarcodeNo.Text = "";
                                                hdfHeaderBarcodeID.Value = "";
                                                hdfHeaderBarcodeDetailID.Value = "";
                                                hdfHeaderBarcodeShelvesID.Value = "";
                                                hdfBarcodeTransactionDate.Value = "";
                                                hdfHeaderItemID.Value = "";
                                                txtHeaderAvailableUnits.Text = "";
                                                DisableLinkButton();
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProduceBarcodeNo);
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

        //#region Reverse_Record

        //protected void Reverse_Record()
        //{
        //    if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TProduceItem, Convert.ToInt32(ViewState["ProduceItemID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ProduceItemID"]), Convert.ToInt32(ViewState["ModuleReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ModuleReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse), 0, false, 0, null, null) == 0)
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

        protected void txtProduceBarcodeNo_TextChanged(object sender, EventArgs e)
        {

            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow;
            try
            {

                DataSet SQL_My_DataSet = new DataSet();
                if (txtProduceBarcodeNo.Text == "")
                {
                    SQL_My_DataSet = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdProduceItemInformation);
                    ViewState["PP_TProduceItem_Detail"] = SQL_My_DataSet;
                    grdProduceItemInformation.DataSource = (DataSet)ViewState["PP_TProduceItem_Detail"];
                    grdProduceItemInformation.DataBind();
                    DisableLinkButton();
                    ajxmngr.Alert("Please provide Produce Barcode No.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProduceBarcodeNo);
                }
                else
                {
                    string msg1 = BL_Common.Form_Common_Method.MM_Consumption_Check_Barcode(Session, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? "0" : hdfOrganizationUnitID.Value),
                     0, txtProduceBarcodeNo.Text.Trim(), (int)BL_Common.Common.Enum_SituationID.TwentyFive);

                    if (msg1 != "")
                    {
                        ajxmngr.Alert(msg1);
                        txtProduceBarcodeNo.Text = "";
                        hdfHeaderBarcodeID.Value = "";
                        hdfHeaderBarcodeDetailID.Value = "";
                        hdfHeaderBarcodeShelvesID.Value = "";
                        hdfHeaderItemID.Value = "";
                        txtHeaderAvailableUnits.Text = "";
                        DisableLinkButton();
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProduceBarcodeNo);

                    }
                    else
                    {

                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.TwentyFive, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem_Barcode, txtProduceBarcodeNo.Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode("txtProduceBarcodeNo"), out My_DataRow,
                         objLogin_Information.LoginCompanyID, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, 0, txtProduceBarcodeNo.Text.Trim(), false, false, 0, 0, 0, BL_Common.Common.Enum_SituationID.TwentyFive);

                        ViewState["ImageButtonClicked"] = false;
                        hdfHeaderItemID.Value = My_DataRow["ID"].ToString();
                        //My_DataRow["Code"].ToString();

                        if (hdfHeaderItemID.Value != "")
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProduceBarcodeNo);
                            hdfHeaderBarcodeID.Value = My_DataRow["BarcodeID"].ToString();
                            hdfHeaderBarcodeDetailID.Value = My_DataRow["BarcodeDetailID"].ToString();
                            hdfHeaderBarcodeShelvesID.Value = My_DataRow["BarcodeshelvesID"].ToString();
                            hdfBarcodeTransactionDate.Value = My_DataRow["TransactionDate1"].ToString();
                            txtHeaderAvailableUnits.Text = My_DataRow["AvailableUnits"].ToString();
                            EnableLinkButton();
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProduceUnits);
                        }
                        else
                        {

                            txtProduceBarcodeNo.Text = "";
                            hdfHeaderBarcodeID.Value = "";
                            hdfHeaderBarcodeDetailID.Value = "";
                            hdfHeaderBarcodeShelvesID.Value = "";
                            hdfBarcodeTransactionDate.Value = "";
                            hdfHeaderItemID.Value = "";
                            txtHeaderAvailableUnits.Text = "";
                            DisableLinkButton();
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProduceBarcodeNo);
                        }

                    }
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProduceBarcodeNo);
            }
            finally
            {
                objWS_MaterialManagement = null;
                Sql_MyDataSet = null;
            }
        }

        private void DisableLinkButton()
        {
            GridCommandItem cmdItem = (GridCommandItem)grdProduceItemInformation.MasterTableView.GetItems(GridItemType.CommandItem)[0];
            LinkButton linkBtn1 = (LinkButton)cmdItem.FindControl("lnkbtnAddRecord");
            linkBtn1.Visible = false;
        }
        private void EnableLinkButton()
        {
            GridCommandItem cmdItem = (GridCommandItem)grdProduceItemInformation.MasterTableView.GetItems(GridItemType.CommandItem)[0];
            LinkButton linkBtn1 = (LinkButton)cmdItem.FindControl("lnkbtnAddRecord");
            linkBtn1.Visible = true;
        }
        protected void dtpTransactionDate_SelectedDateChanged(object sender, Telerik.Web.UI.Calendar.SelectedDateChangedEventArgs e)
        {
          
            Page_Locking_Setup();
            SetLotNumber();
        }

        private void SetLotNumber()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (objLogin_Information.LoginCompanyCode == "IDL" && (objLogin_Information.LoginOrganizationUnitID == (int)BL_Common.Common.Enum_OU.Vedia_Solutions))
            {
                if (dtpTransactionDate.SelectedDate != null)
                {
                    txtLotNumber.Text = ("VS" +
                                            Convert.ToString(Convert.ToDateTime(dtpTransactionDate.SelectedDate).Day)
                                                 + Convert.ToString(Convert.ToDateTime(dtpTransactionDate.SelectedDate).Month)
                                                 + Convert.ToString(Convert.ToDateTime(dtpTransactionDate.SelectedDate).Year)
                                          );
                    txtLotNumber.Enabled = false;
                }
                else
                {
                    txtLotNumber.Enabled = true;
                    txtLotNumber.Text = "";
                }
            }
            else
            {
                txtLotNumber.Enabled = true;
                txtLotNumber.Text = "";
            }
           
        }
        protected void Page_Locking_Setup()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (dtpTransactionDate.SelectedDate != null && BL_Common.Form_Common_Method.Check_PageLockingSystem(Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.MM_TProduceItem), Convert.ToInt32(objLogin_Information.LoginUserID), dtpTransactionDate.SelectedDate.Value, objLogin_Information.FinancialYearClose) == true)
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
                    btnSave.Enabled = Convert.ToBoolean((ViewState["MM_TProduceItem_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Insert]["Hasprivilege"]) || Convert.ToBoolean((ViewState["MM_TProduceItem_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Granted]["Hasprivilege"]); ;
                    btnSave_Top.Enabled = Convert.ToBoolean((ViewState["MM_TProduceItem_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Insert]["Hasprivilege"]) || Convert.ToBoolean((ViewState["MM_TProduceItem_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Granted]["Hasprivilege"]); ;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
            }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                ViewState["Set_Edit_Delete_Column"] = true;
                ajxmngr.Alert("Produce Item  is available only for 'Organization Unit' Login");
                lblMessage.Text = "Produce Item  is available only for 'Organization Unit' Login";
                return;
            }

            /* Reversal Validation */
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

            if (Convert.ToBoolean(ViewState["Delete_Confirmation"]) == false)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteConfirmation]["Description"].ToString(), btnDelete.ID, hdfSoftwareSubComponentID.ID);
                ViewState["Delete_Confirmation"] = true;
                return;
            }
            if (Convert.ToBoolean(ViewState["Delete_Confirmation"]) == true)
            {
                ViewState["Delete_Confirmation"] = false;


                int varProduceItemID = Convert.ToInt32(ViewState["ProduceItemID"].ToString() == "" ? "0" : ViewState["ProduceItemID"]),
                       varModuleReferenceID = Convert.ToInt32(ViewState["ModuleReferenceID"].ToString() == "" ? "0" : ViewState["ModuleReferenceID"]),
                       varLoginOUID = objLogin_Information.LoginOrganizationUnitID,
                       varSituationID = 0;

                string msg1 = objWS_MaterialManagement.Chk_MM_ProduceItem_Check_Barcode(varProduceItemID, varModuleReferenceID, varSituationID, txtProduceBarcodeNo.Text, Convert.ToDateTime(dtpTransactionDate.SelectedDate));

                if (msg1 != "")
                {
                    ajxmngr.Alert(msg1);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
                    return;
                }



                if ((hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' })[1] == "" ? false : Convert.ToBoolean(hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' })[1])) == false)
                {
                    hdfSoftwareSubComponentID.Value = "";
                    return;
                }
                hdfSoftwareSubComponentID.Value = "";
                int varError_Number = 0;
                DataSet Sql_MyDataSet = new DataSet();
                Sql_MyDataSet = (DataSet)ViewState["MM_TProduceItem_Dataset"];
                try
                {


                    pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows.Count;

                    int varDeletedSupplierAdvanceID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["ProduceItemID"]);
                    int varReferenceID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TPurchaseReturn].Rows[pvarDataSet_RowCounter]["ReferenceID"]);

                    //$$$ If delete from dataset is successful
                    if (Delete_From_DataSet(Sql_MyDataSet))
                    {
                        //*** Screen wise changes for parameter
                        varError_Number = objWS_MaterialManagement.MM_TProduceItem_Delete(varDeletedSupplierAdvanceID, varReferenceID);

                        //$$$ If delete from database is successful
                        if (varError_Number == 0)
                        {
                            Sql_MyDataSet.AcceptChanges();
                            ViewState["MM_TProduceItem_Dataset"] = Sql_MyDataSet;

                            //$$$ If only one record was present and that was deleted suceessfully.
                            if ((varTotalCount == 1) && (pvarDataSet_RowCounter == BL_Common.Common.Const_On_First_Record))
                            {
                                Clear_Page_Control();
                                Set_Operation_Button();
                                txtTransactionnumber.Text = "";
                                txtProduceBarcodeNo.Text = "";
                                hdfHeaderBarcodeID.Value = "";
                                hdfHeaderBarcodeDetailID.Value = "";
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
                    objWS_MaterialManagement = null;
                    Sql_MyDataSet = null;
                }
            }
        }

        protected bool Delete_From_DataSet(DataSet Sql_MyDataSet)
        {
            bool varReturnVal = true;
            try
            {
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TPurchaseReturnDetail].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                varReturnVal = false;
            }
            return varReturnVal;
        }

        protected void imgbtnProduceBarcodeNo_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtProduceBarcodeNo_TextChanged(sender, e);
        }
        protected void btnUpdatelotnumber_Click(object sender, EventArgs e)
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                LinkButton imgbtnview = sender as LinkButton;
                GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;

                int varItemID = Convert.ToInt32((item[grdProduceItemInformation.Columns[6].UniqueName].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[grdProduceItemInformation.Columns[6].UniqueName].Controls[0] as RadNumericTextBox).Text);
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_TUpdatelotnumber('" + (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TProduceItem + "','" + Convert.ToInt32(ViewState["ProduceItemID"]) + "','" + Convert.ToInt32(ViewState["ModuleReferenceID"]) + "','" + varItemID + "');", true);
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

        protected void lnkbtnPrintSubsetBarcode_Click(object sender, EventArgs e)
        {
            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

            objWS_Report = new WS_DentaSoft.WS_Reports();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            ReportDocument myReportDocument = new ReportDocument();
            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_MM_PrintBarcodeForItem_ProduceItem.rpt"));

            if (objWS_Report.Show_RPT_PP_GenerateBarcodeForItem(Session, this, myReportDocument,
               Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.MM_TProduceItem), 52071
                , Convert.ToInt32(ViewState["ProduceItemID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), "", txtTransactionnumber.Text.Trim(), "", "") == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                return;
            }
            objWS_Report.Dispose();
        }

         
        protected void lnkbtnPrintQRBarcode_Click(object sender, EventArgs e)
        {
            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

            objWS_Report = new WS_DentaSoft.WS_Reports();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            ReportDocument myReportDocument = new ReportDocument();
            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_MM_PrintQRBarcodeForItem_ProduceItem.rpt"));

            if (objWS_Report.Show_RPT_PP_GenerateBarcodeForItem(Session, this, myReportDocument,
               Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.MM_TProduceItem), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TProduceItem)
                , Convert.ToInt32(ViewState["ProduceItemID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), "", txtTransactionnumber.Text.Trim(), "QR", "") == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                return;
            }
            objWS_Report.Dispose();
        }

        protected void lnkbtnPrintSubsetQRBarcode_Click(object sender, EventArgs e)
        {
            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

            objWS_Report = new WS_DentaSoft.WS_Reports();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            ReportDocument myReportDocument = new ReportDocument();
            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_MM_PrintQRBarcodeForItem_ProduceItem.rpt"));

            if (objWS_Report.Show_RPT_PP_GenerateBarcodeForItem(Session, this, myReportDocument,
               Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.MM_TProduceItem), 52071
                , Convert.ToInt32(ViewState["ProduceItemID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), "", txtTransactionnumber.Text.Trim(), "QR", "") == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                return;
            }
            objWS_Report.Dispose();
        }
        protected void lnkbtnUpdateLotNumberTop_Click(object sender, EventArgs e)
        {
            tltpUpdateLotNumber.Show();
            txtPreviousLotNumber.Text = txtLotNumber.Text;
            tltpAddRemrk.Text = txtTransactionnumber.Text;
        }



        protected void btnUpdateNewLotNumber_Click(object sender, EventArgs e)
        {
            int varStatus = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            objWS_Report = new WS_DentaSoft.WS_Reports();
            if (txtNewLotNumber.Text == "")
            {
                ajxmngr.Alert("Please enter lot number");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNewLotNumber);
                return;
            }
            if (txtPreviousLotNumber.Text == txtNewLotNumber.Text)
            {
                ajxmngr.Alert("Previous and New lot number does not same");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNewLotNumber);
                return;
            }
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            varStatus = objWS_MaterialManagement.Update_LotNumber_MM_TProduceItem(txtTransactionnumber.Text, txtNewLotNumber.Text, objLogin_Information.LoginUserID, txtPreviousLotNumber.Text);
            if (varStatus == 0)
            {
                tltpUpdateLotNumber.Visible = false;
                txtLotNumber.Text = txtNewLotNumber.Text;
                ajxmngr.Alert("Record Updated successfully.");
            }

        }

        protected void lnkbtnPrintNewBarcode_Bottom_Click(object sender, EventArgs e)
        {
            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

            objWS_Report = new WS_DentaSoft.WS_Reports();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            ReportDocument myReportDocument = new ReportDocument();
            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_MM_PrintBarcodeForItem_ProduceItem_New.rpt"));

            if (objWS_Report.Show_RPT_PP_GenerateBarcodeForItem(Session, this, myReportDocument,
               Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.MM_TProduceItem), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TProduceItem)
                , Convert.ToInt32(ViewState["ProduceItemID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), "", txtTransactionnumber.Text.Trim(), "", "") == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                return;
            }
            objWS_Report.Dispose();
        }

        protected void lnkbtnPrintNewBarcode_Top_Click(object sender, EventArgs e)
        {
            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

            objWS_Report = new WS_DentaSoft.WS_Reports();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            ReportDocument myReportDocument = new ReportDocument();
            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_MM_PrintBarcodeForItem_ProduceItem_New.rpt"));

            if (objWS_Report.Show_RPT_PP_GenerateBarcodeForItem(Session, this, myReportDocument,
               Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.MM_TProduceItem), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TProduceItem)
                , Convert.ToInt32(ViewState["ProduceItemID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), "", txtTransactionnumber.Text.Trim(), "", "") == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                return;
            }
            objWS_Report.Dispose();
        }
    }
}


