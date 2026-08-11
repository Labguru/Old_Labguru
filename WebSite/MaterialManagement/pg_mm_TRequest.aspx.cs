using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Configuration;
using System.Data.SqlClient;
using System.Configuration;
using Telerik.Web.UI;
using Telerik.Web.UI.Grid;
using System.Data;
using System.Collections;
using CrystalDecisions.CrystalReports.Engine;
using AjaxControlToolkit;

namespace DentaSoft.MaterialManagement
{
    public partial class pg_mm_TRequest : System.Web.UI.Page
    {
        //*** Replace MM_TRequest With the your table name
        //*** Replace WS_MaterialManagement With Your Module Name
        //*** Add Form related Message In Table.

        #region Varibles_Declaration

        const byte pconstDataSet_Table_MM_TRequest = 0;
        const byte pconstDataSet_Table_MM_TRequest_Detail_DataSet = 0;
        const byte pconstDataSet_Table_SchedulingDetail = 1;
        //*** Changes required if module is different
        WS_DentaSoft.WS_MaterialManagement objWS_MaterialManagement;
        WS_DentaSoft.WS_Common objWS_Common;
        WS_DentaSoft.WS_Reports objWS_Report;
        int pvarDataSet_RowCounter;

        const string pconst_grdItemInformation_Edit = "Edit";
        const string pconst_grdItemInformation_Delete = "Delete";
        const string pconst_grdItemInformation_SerialNo = "SerialNo";
        const string pconst_grdItemInformation_RequestDetailID = "RequestDetailID";
        const string pconst_grdItemInformation_ReferenceID = "ReferenceID";
        const string pconst_grdItemInformation_RequestID = "RequestID";
        const string pconst_grdItemInformation_RefDocSoftwareSubComponentID = "RefDocSoftwareSubComponentID";
        const string pconst_grdItemInformation_RefDocDetailID = "RefDocDetailID";
        const string pconst_grdItemInformation_RefDocReferenceID = "RefDocReferenceID";
        const string pconst_grdItemInformation_ItemNatureID = "ItemNatureID#";
        const string pconst_grdItemInformation_ItemNature = "ItemNature";
        const string pconst_grdItemInformation_ItemID = "ItemID#";
        const string pconst_grdItemInformation_ItemCode = "ItemCode";
        const string pconst_grdItemInformation_Item = "Item#";
        const string pconst_grdItemInformation_Item1 = "Item1#";
        const string pconst_grdItemInformation_UOMID = "UOMID#";
        const string pconst_grdItemInformation_UOMCode = "UOMCode@";
        const string pconst_grdItemInformation_UOM = "UOM$";
        const string pconst_grdItemInformation_DecimalAllowed = "DecimalAllowed";
        const string pconst_grdItemInformation_ClassManagementID = "ClassManagementID";
        const string pconst_grdItemInformation_ItemAttribute = "ItemAttribute";
        const string pconst_grdItemInformation_RequestedUnits = "RequestedUnits#";
        const string pconst_grdItemInformation_TotalRequestedUnits = "RequestedUnits";
        const string pconst_grdItemInformation_Rate = "Rate";
        const string pconst_grdItemInformation_Amount = "Amount";
        const string pconst_grdItemInformation_RequiredDate = "RequiredDate";
        const string pconst_grdItemInformation_SupplierID = "SupplierID";
        const string pconst_grdItemInformation_SupplierCode = "SupplierCode@";
        const string pconst_grdItemInformation_Supplier = "Supplier";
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
        const int pconst_grdItemInformation_ColIndex_RequestDetailID = 3;
        const int pconst_grdItemInformation_ColIndex_ReferenceID = 4;
        const int pconst_grdItemInformation_ColIndex_RequestID = 5;
        const int pconst_grdItemInformation_ColIndex_RefDocSoftwareSubComponentID = 6;
        const int pconst_grdItemInformation_ColIndex_RefDocDetailID = 7;
        const int pconst_grdItemInformation_ColIndex_RefDocReferenceID = 8;
        const int pconst_grdItemInformation_ColIndex_ItemNatureID = 9;
        const int pconst_grdItemInformation_ColIndex_ItemNature = 10;
        const int pconst_grdItemInformation_ColIndex_ItemID = 11;
        const int pconst_grdItemInformation_ColIndex_ItemCode = 12;
        const int pconst_grdItemInformation_ColIndex_Item = 13;
        const int pconst_grdItemInformation_ColIndex_Item1 = 14;
        const int pconst_grdItemInformation_ColIndex_UOMID = 15;
        const int pconst_grdItemInformation_ColIndex_UOMCode = 16;
        const int pconst_grdItemInformation_ColIndex_UOM = 17;
        const int pconst_grdItemInformation_ColIndex_DecimalAllowed = 18;
        const int pconst_grdItemInformation_ColIndex_ClassManagementID = 19;
        const int pconst_grdItemInformation_ColIndex_ItemAttribute = 20;
        const int pconst_grdItemInformation_ColIndex_RequestedUnits = 21;
        const int pconst_grdItemInformation_ColIndex_Rate = 22;
        const int pconst_grdItemInformation_ColIndex_Amount = 23;
        const int pconst_grdItemInformation_ColIndex_RequiredDate = 24;
        const int pconst_grdItemInformation_ColIndex_SupplierID = 25;
        const int pconst_grdItemInformation_ColIndex_SupplierCode = 26;
        const int pconst_grdItemInformation_ColIndex_Supplier = 27;
        const int pconst_grdItemInformation_ColIndex_Remark = 28;
        const int pconst_grdItemInformation_ColIndex_Remark1 = 29;
        const int pconst_grdItemInformation_ColIndex_Createdby = 30;
        const int pconst_grdItemInformation_ColIndex_CreationDate = 31;
        const int pconst_grdItemInformation_ColIndex_ModifyBy = 32;
        const int pconst_grdItemInformation_ColIndex_ModificationDate = 33;

        //>>


        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button enum_Operation_Button)
        {
            DataSet SQL_MyDataSet_Detail_Information;
            DataSet SQL_MyDataSet_Costcenter_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["MM_TRequest_Detail_DataSet"];

            DateTime varEffectiveFrom;
            DateTime varEffectiveTo;
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            objWS_Common = new WS_DentaSoft.WS_Common();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            int varSupplierID = 0;
            try
            {
                if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize ? true : false), false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["MM_TRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }


                varEffectiveFrom = Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text));
                varEffectiveTo = Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text));// == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)

                //if (txtPurchaseRequestDate.Text <= objLogin_Information.LoginFinYearStartingDate || txtPurchaseRequestDate.Text > objLogin_Information.LoginFinYearEndingDate)
                //{
                //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_FinacialYearDateViolation]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseRequestDate);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}

                if (BL_Common.Form_Common_Method.TransactionDate_Validation(Session, ajxmngr, lblPurchaseRequestDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtPurchaseRequestDate.Text)), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToInt32(cmbNumberingType.SelectedValue), varEffectiveFrom, varEffectiveTo) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseRequestDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Form_Common_Method.EntryDate_Validation_New(Session, ajxmngr, lblEntryDate, lblPurchaseRequestDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEntryDate.Text)), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtPurchaseRequestDate.Text))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEntryDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                //DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(hdfSoftwareSubComponentIdentify.Value)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(hdfSoftwareSubComponentIdentify.Value)] as DataSet);
                DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(hdfSoftwareSubComponentIdentify.Value)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(hdfSoftwareSubComponentIdentify.Value)] as DataSet);
                if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Material_Management), Convert.ToInt16(hdfSoftwareSubComponentIdentify.Value), Convert.ToInt32(ViewState["RequestID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), 0) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(hdfSoftwareSubComponentIdentify.Value)] = SQL_MyDataSet_MultiLanguage_Information;


                if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdItemInformation, false) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["MM_TRequest_Detail_DataSet"] as DataSet).Tables[0], pconst_grdItemInformation_ItemNatureID, pconst_grdItemInformation_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                {
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdItemInformation, (ViewState["MM_TRequest_Detail_DataSet"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdItemInformation_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdItemInformation_ColIndex_ItemNatureID, pconst_grdItemInformation_ColIndex_ItemID, pconst_grdItemInformation_ColIndex_Item, pconst_grdItemInformation_ColIndex_Item1, pconst_grdItemInformation_ColIndex_RequiredDate) == false)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                else
                {
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdItemInformation, (ViewState["MM_TRequest_Detail_DataSet"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdItemInformation_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdItemInformation_ColIndex_ItemNatureID, pconst_grdItemInformation_ColIndex_ItemID, pconst_grdItemInformation_ColIndex_Item, pconst_grdItemInformation_ColIndex_RequiredDate) == false)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }

                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    DataSet Sql_MyDataSet = new DataSet();
                    Sql_MyDataSet = (ViewState["MM_TRequest_DataSet"] as DataSet);
                    if (
                        (Convert.ToInt16(cmbRefDocumentType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocumentType.SelectedValue) != Convert.ToInt16(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequest].Rows[(int)ViewState["DataSet_RowCounter"]]["RefDocSoftwareSubComponentID"]))
                        || (Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value) != Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequest].Rows[(int)ViewState["DataSet_RowCounter"]]["RefDocID"]) || Convert.ToInt32(hdfRefDocRefID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocRefID.Value) != Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequest].Rows[(int)ViewState["DataSet_RowCounter"]]["RefDocReferenceID"])))
                    {
                        ViewState["RecordToBeDeleted"] = true;
                    }
                    else
                    {
                        ViewState["RecordToBeDeleted"] = false;
                    }
                }

                // validation for shortclose.......
                if (Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.ShortClose))
                {
                    if (hdfShortclosereasonTypeID.Value == "" || hdfShortclosereasonTypeID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        ajxmngr.Alert((ViewState["MM_TRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShortclosereasontypecode);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    else
                    {
                        // validation for deactive shortclose.......

                        //objWS_Admin = new WS_DentaSoft.WS_Admin();
                        //if (objWS_Admin.Check_UserDefineType_Deactivate((short)BL_Common.Common.Enum_SoftwareSubComponent.UDT_Contract_Short_Close_Reason_Type, Convert.ToInt32(hdfShortclosereasonTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShortclosereasonTypeID.Value)) == true)
                        //{
                        //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Short_Close_Reason]["Description"].ToString());
                        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShortclosereasontypecode);
                        //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //}

                    }

                }

                //Newly Added
                if (Convert.ToBoolean(ViewState["ProperReference_GetDetail"]) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GetDetail_NotUsed_Invalid_Reference]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                //Newly Added

                if ((cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize))) || (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize))
                {
                    int varReturnValue = 0;
                    byte varReturnval = 0;

                    varReturnval = objWS_MaterialManagement.MM_TRequest_SavingValidations(Convert.ToInt32(hdfOrganizationUnitID.Value), Convert.ToInt16(cmbRefDocumentType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocumentType.SelectedValue), Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value), Convert.ToInt32(hdfRefDocRefID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocRefID.Value), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtPurchaseRequestDate.Text)), Convert.ToDateTime(txtReferenceDocumentDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(txtReferenceDocumentDate.Text)));
                    switch (varReturnval)
                    {
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyTwo:
                            {
                                ajxmngr.Alert((ViewState["MM_TRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyTwo]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocumentNo);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne:
                            {
                                ajxmngr.Alert((ViewState["MM_TRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseRequestDate);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                    }

                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                    {
                        varSupplierID = Convert.ToInt32((ViewState["MM_TRequest_Detail_DataSet"] as DataSet).Tables[0].Rows[i][pconst_grdItemInformation_SupplierID].ToString() == "" ? Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType) : Convert.ToInt32((ViewState["MM_TRequest_Detail_DataSet"] as DataSet).Tables[0].Rows[i][pconst_grdItemInformation_SupplierID]));
                        if (varSupplierID != 0)
                        {
                            varReturnValue = objWS_Common.Saving_Validation_For_Supplier(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseRequest, varSupplierID,
                                Convert.ToInt32(objLogin_Information.LoginCompanyID),
                                Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value));
                            switch (varReturnValue)
                            {
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Supplier:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Supplier]["Description"].ToString());
                                        if (objLogin_Information.MultiLanguageSupported == true)
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_SupplierCode, true);
                                        }
                                        else
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_Supplier, true);
                                        }
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Supplier_InvalidUser_Rights:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Supplier_InvalidUser_Rights]["Description"].ToString());
                                        if (objLogin_Information.MultiLanguageSupported == true)
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_SupplierCode, true);
                                        }
                                        else
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_Supplier, true);
                                        }
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Supplier_Unavailable_OrgUnit:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Supplier_Unavailable_OrgUnit]["Description"].ToString());
                                        if (objLogin_Information.MultiLanguageSupported == true)
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_SupplierCode, true);
                                        }
                                        else
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_Supplier, true);
                                        }
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                            }
                        }


                    }

                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_Delete]) == false)
                        {

                            varReturnValue = objWS_MaterialManagement.MM_TRequest_SavingValidations_Detail(Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtPurchaseRequestDate.Text)),
                                Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_RequiredDate] == System.DBNull.Value ? objLogin_Information.NullDate : Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_RequiredDate])),
                                Convert.ToInt16(cmbRefDocumentType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocumentType.SelectedValue),
                                Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value),
                                Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_RefDocDetailID]),
                                Convert.ToInt32(hdfRefDocRefID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocRefID.Value));
                            switch (varReturnValue)
                            {
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyThree:
                                    {
                                        ajxmngr.Alert((ViewState["MM_TRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyThree]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_RequestedUnits, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten:
                                    {
                                        ajxmngr.Alert((ViewState["MM_TRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_RequiredDate, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }

                            }
                        }
                    }

                    int varOutputRowCounter = 0;
                    decimal varMinimumRate = 0;
                    decimal varMaximumRate = 0;

                    varReturnValue = objWS_Common.Saving_Validation(BL_Common.Common.Enum_GridType.EditDelete, BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseRequest, (ViewState["MM_TRequest_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TRequest_Detail_DataSet], false, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtPurchaseRequestDate.Text)),
                                    0, objLogin_Information.LoginReferenceID, 0, Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                                    0, 0, 0, 0, 0, 0, 0, 0, 0, false, out varOutputRowCounter, out varMaximumRate, out varMinimumRate);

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
                    }
                }
            }
            catch  
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button((ViewState["MM_TRequest_DataSet"] == null ? null : (ViewState["MM_TRequest_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TRequest]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseRequestNumber);
                throw ex;
            }
        }
        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["MM_TRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["MM_TRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
                Set_Navigate_Button();
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton, (ViewState["MM_TRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseRequestNumber);
                throw ex;
            }
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet(DataSet Sql_MyDataSet, int varRowCounter)
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(hdfSoftwareSubComponentIdentify.Value), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                ViewState["RequestID"] = (ViewState["MM_TRequest_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TRequest].Rows[pvarDataSet_RowCounter]["RequestID"].ToString();
                ViewState["ModuleReferenceID"] = (ViewState["MM_TRequest_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TRequest].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();
                //cmbRequesttype.SelectedValue = (ViewState["MM_TRequest_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TRequest].Rows[pvarDataSet_RowCounter]["RequestTypeID"].ToString();
                //BL_Common.Form_Common_Method.Combo_Fill(Session,cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(hdfSoftwareSubComponentIdentify.Value), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, 0, 0, 0, true, true);
                //cmbRequesttype.Enabled = false;
                cmbNumberingType.Enabled = false;

                hdfOrganizationUnitID.Value = (ViewState["MM_TRequest_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TRequest].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                txtOrganizationUnitCode.Text = (ViewState["MM_TRequest_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TRequest].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"].ToString();
                txtOrganizationUnit.Text = (ViewState["MM_TRequest_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TRequest].Rows[pvarDataSet_RowCounter]["OrganizationUnit"].ToString();

                cmbStatus.SelectedValue = (ViewState["MM_TRequest_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TRequest].Rows[pvarDataSet_RowCounter]["StatusID"].ToString();
                ViewState["StatusID"] = Convert.ToByte(cmbStatus.SelectedValue);

                ViewState["RecordToBeDeleted"] = false;

                cmbNumberingType.SelectedValue = (ViewState["MM_TRequest_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TRequest].Rows[pvarDataSet_RowCounter]["NumberingsystemID"].ToString();
                txtNumberingDescription.Text = (ViewState["MM_TRequest_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TRequest].Rows[pvarDataSet_RowCounter]["Numberingsystem"].ToString();
                txtPurchaseRequestNumber.Text = (ViewState["MM_TRequest_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TRequest].Rows[pvarDataSet_RowCounter]["TransactionNumber"].ToString();
                txtPurchaseRequestDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime((ViewState["MM_TRequest_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TRequest].Rows[pvarDataSet_RowCounter]["Transactiondate"]).ToShortDateString());
                Set_Calendar_Property(txtPurchaseRequestDate, Convert.ToDateTime((ViewState["MM_TRequest_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TRequest].Rows[pvarDataSet_RowCounter]["Transactiondate"]));
               
                txtReferenceEntryNumber.Text = (ViewState["MM_TRequest_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TRequest].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"].ToString();
                txtEntryDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime((ViewState["MM_TRequest_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TRequest].Rows[pvarDataSet_RowCounter]["EntryDate"]).ToShortDateString());
                Set_Calendar_Property(txtEntryDate, Convert.ToDateTime((ViewState["MM_TRequest_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TRequest].Rows[pvarDataSet_RowCounter]["EntryDate"]));
               
                hdfShortclosereasonTypeID.Value = (ViewState["MM_TRequest_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TRequest].Rows[pvarDataSet_RowCounter]["ShortCloseReasonUserDefineTypeID"].ToString();
                txtShortclosereasontypecode.Text = (ViewState["MM_TRequest_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TRequest].Rows[pvarDataSet_RowCounter]["ShortCloseReasonUserDefineTypeCode"].ToString();
                txtShortclosereasontype.Text = (ViewState["MM_TRequest_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TRequest].Rows[pvarDataSet_RowCounter]["ShortCloseReasonUserDefineType"].ToString();

                if (hdfShortclosereasonTypeID.Value == "" || hdfShortclosereasonTypeID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    lblShortclosereasontype.Font.Bold = false;
                }
                else
                {
                    lblShortclosereasontype.Font.Bold = true;
                }

                txtRemark.Text = (ViewState["MM_TRequest_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TRequest].Rows[pvarDataSet_RowCounter]["Remark"].ToString();

                cmbRefDocumentType.SelectedValue = (ViewState["MM_TRequest_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TRequest].Rows[pvarDataSet_RowCounter]["RefDocSoftwareSubComponentID"].ToString();

                if (cmbRefDocumentType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    lblRefDocumentNo.Font.Bold = false;
                    rqfvRefDocumentNo.Enabled = false;
                }
                else
                {
                    lblRefDocumentNo.Font.Bold = true;
                    rqfvRefDocumentNo.Enabled = true;
                }
                hdfRefDocID.Value = (ViewState["MM_TRequest_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TRequest].Rows[pvarDataSet_RowCounter]["RefDocID"].ToString();
                hdfRefDocRefID.Value = (ViewState["MM_TRequest_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TRequest].Rows[pvarDataSet_RowCounter]["RefDocReferenceID"].ToString();

                txtRefDocumentNo.Text = (ViewState["MM_TRequest_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TRequest].Rows[pvarDataSet_RowCounter]["RefDocNo"].ToString();
                ViewState["RefDocNo_Old"] = (ViewState["MM_TRequest_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TRequest].Rows[pvarDataSet_RowCounter]["RefDocNo"].ToString();
                ViewState["RefDocType_Old"] = (ViewState["MM_TRequest_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TRequest].Rows[pvarDataSet_RowCounter]["RefDocSoftwareSubComponentID"].ToString();
                ViewState["RefDocID_Old"] = (ViewState["MM_TRequest_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TRequest].Rows[pvarDataSet_RowCounter]["RefDocID"].ToString();
                ViewState["RefDocRefID_Old"] = (ViewState["MM_TRequest_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TRequest].Rows[pvarDataSet_RowCounter]["RefDocReferenceID"].ToString();
                if (((ViewState["MM_TRequest_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TRequest].Rows[pvarDataSet_RowCounter]["RefDocDate"]) == DBNull.Value)
                {
                    txtReferenceDocumentDate.Text = "";
                }
                else
                {
                    txtReferenceDocumentDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime((ViewState["MM_TRequest_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TRequest].Rows[pvarDataSet_RowCounter]["RefDocDate"].ToString()).ToShortDateString());
                }
                ViewState["RefDocDate_Old"] = txtReferenceDocumentDate.Text;
                ViewState["ProperReference_GetDetail"] = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseRequestNumber);
                ViewState["Set_Edit_Delete_Column"] = true;
                //*** Screen wise changes
                Set_Control_Status_Wise();
                ActivateRelatedButtons();
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["RequestID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), Convert.ToInt16(cmbRefDocumentType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocumentType.SelectedValue), Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value), Convert.ToInt32(hdfRefDocRefID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocRefID.Value), false, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnit.Enabled = false;
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(hdfSoftwareSubComponentIdentify.Value)] = null;
                Session[BL_Common.Common.Const_ItemAttribute_Session + Convert.ToInt16(hdfSoftwareSubComponentIdentify.Value)] = null;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseRequestNumber);
                lblCreatedBy.Text = (ViewState["MM_TRequest_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TRequest].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (ViewState["MM_TRequest_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TRequest].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                lblModifyBy.Text = (ViewState["MM_TRequest_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TRequest].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (ViewState["MM_TRequest_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TRequest].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());
                lblAuthorizedBy.Text = (ViewState["MM_TRequest_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TRequest].Rows[pvarDataSet_RowCounter]["AuthorizedBy"].ToString();
                lblAuthorizationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (ViewState["MM_TRequest_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TRequest].Rows[pvarDataSet_RowCounter]["AuthorizationDate"].ToString());
                lblShortCloseBy.Text = (ViewState["MM_TRequest_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TRequest].Rows[pvarDataSet_RowCounter]["ShortCloseBy"].ToString();
                lblShortCloseDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (ViewState["MM_TRequest_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TRequest].Rows[pvarDataSet_RowCounter]["ShortCloseDate"].ToString());

                txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (ViewState["MM_TRequest_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TRequest].Rows.Count.ToString());

                Set_Numbering_System_ViewState();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseRequestNumber);
                throw ex;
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
                Sql_MyDataSet = (ViewState["MM_TRequest_DataSet"] as DataSet);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequest].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"] = Convert.ToInt32(hdfOrganizationUnitID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequest].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"] = txtOrganizationUnitCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequest].Rows[pvarDataSet_RowCounter]["OrganizationUnit"] = txtOrganizationUnit.Text.Trim();

                //Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequest].Rows[pvarDataSet_RowCounter]["RequestTypeID"] = Convert.ToInt32(cmbRequesttype.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequest].Rows[pvarDataSet_RowCounter]["NumberingsystemID"] = Convert.ToInt32(cmbNumberingType.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequest].Rows[pvarDataSet_RowCounter]["Transactiondate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtPurchaseRequestDate.Text));
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequest].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"] = txtReferenceEntryNumber.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequest].Rows[pvarDataSet_RowCounter]["EntryDate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEntryDate.Text));
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequest].Rows[pvarDataSet_RowCounter]["ShortCloseReasonUserDefineTypeID"] = Convert.ToInt32(hdfShortclosereasonTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShortclosereasonTypeID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequest].Rows[pvarDataSet_RowCounter]["ShortCloseReasonUserDefineTypeCode"] = txtShortclosereasontypecode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequest].Rows[pvarDataSet_RowCounter]["ShortCloseReasonUserDefineType"] = txtShortclosereasontype.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequest].Rows[pvarDataSet_RowCounter]["RefDocSoftwareSubComponentID"] = Convert.ToInt16(cmbRefDocumentType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocumentType.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequest].Rows[pvarDataSet_RowCounter]["RefDocID"] = Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequest].Rows[pvarDataSet_RowCounter]["RefDocReferenceID"] = Convert.ToInt32(hdfRefDocRefID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocRefID.Value);

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequest].Rows[pvarDataSet_RowCounter]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequest].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemark.Text.Trim();
                if ((bool)ViewState["AutomaticNumberingSystem"] == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequest].Rows[pvarDataSet_RowCounter]["TransactionNumber"] = txtPurchaseRequestNumber.Text;
                }

                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                ViewState["MM_TRequest_DataSet"] = Sql_MyDataSet;
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseRequestNumber);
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequest].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseRequestNumber);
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

                ViewState["RequestID"] = 0;
                ViewState["ModuleReferenceID"] = objLogin_Information.LoginReferenceID;
                ViewState["pconst_grdItemInformation_DetailSerialNo"] = 0;
                ViewState["RecordToBeDeleted"] = false;

                if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                {
                    hdfOrganizationUnitID.Value = "";
                    txtOrganizationUnitCode.Text = "";
                    txtOrganizationUnit.Text = "";
                    hdfOUCalendarStartingDate.Value = "";
                    txtOrganizationUnitCode.ReadOnly = false;
                    imgbtnOrganizationUnit.Enabled = true;
                    cmbNumberingType.Items.Clear();
                }

                ViewState["AutomaticNumberingSystem"] = false;
                txtPurchaseRequestNumber.Text = "";
                lblPurchaseRequestNumber.Font.Bold = true;
                lblPurchaseRequestNumber.Font.Italic = true;

                lblSubContractNumber.Font.Bold = true;
                lblSubContractNumber.Font.Italic = true;
                rqfvPurchaseRequestNumber.Enabled = true;

                txtReferenceEntryNumber.Text = "";
                hdfShortclosereasonTypeID.Value = "";
                txtShortclosereasontypecode.Text = "";

                txtShortclosereasontype.Text = "";
                rqfvShortclosereasontype.Enabled = false;
                lblShortclosereasontype.Font.Bold = false;

                cmbNumberingType.Enabled = true;
                cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtNumberingDescription.Text = "";

                txtRemark.Text = "";

                txtEntryDate.Text = "";
                txtPurchaseRequestDate.Text = "";

                cmbRefDocumentType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbRefDocumentType.Enabled = true;
                hdfRefDocID.Value = "";
                hdfRefDocRefID.Value = "";
                lblRefDocumentNo.Font.Bold = false;
                imgbtnRefDocumentNo.Enabled = false;
                rqfvRefDocumentNo.Enabled = false;
                txtRefDocumentNo.Text = "";
                txtRefDocumentNo.ReadOnly = true;
                txtReferenceDocumentDate.Text = "";
                ViewState["RefDocType_Old"] = 0;
                ViewState["RefDocID_Old"] = 0;
                ViewState["RefDocRefID_Old"] = 0;
                ViewState["RefDocNo_Old"] = "";
                ViewState["RefDocDate_Old"] = "";
                ViewState["ProperReference_GetDetail"] = true;
                btnGetDetail.Enabled = true;

                Set_Calendar_Property(txtPurchaseRequestDate, objLogin_Information.ServerDate);
                Set_Calendar_Property(txtEntryDate, objLogin_Information.ServerDate);
              
                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModifyBy.Text = "";
                lblModificationDate.Text = "";
                lblAuthorizedBy.Text = "";
                lblAuthorizationDate.Text = "";
                lblShortCloseBy.Text = "";
                lblShortCloseDate.Text = "";

                hdfPurchaseRequestID.Value = "";
                //hdfUOMDecimalAllowd.Value = "";
                lblRecord.Text = "";
                txtRecord.Text = "";
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["RequestID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), 0, 0, 0, true, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(hdfSoftwareSubComponentIdentify.Value)] = null;
                Session[BL_Common.Common.Const_ItemAttribute_Session + Convert.ToInt16(hdfSoftwareSubComponentIdentify.Value)] = null;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                SetLoginOrganizationUnitDetail();


                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    SetLoginOrganizationUnitDetail();
                    Set_Default_Value_In_Controls();
                }

                Set_Focus_To_Next_Control(txtOrganizationUnitCode);

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                ActivateRelatedButtons();
                Session["MM_TRequest_DataAdapter"] = null;
                ViewState["MM_TRequest_DataSet"] = null;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseRequestNumber);
                throw ex;
            }

        }

        #endregion

        #region Set_Numbering_System_ViewState

        private void Set_Numbering_System_ViewState()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            txtNumberingDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
            if (cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ViewState["AutomaticNumberingSystem"] = false;
                lblPurchaseRequestNumber.Font.Bold = true;
                lblPurchaseRequestNumber.Font.Italic = true;

                lblSubContractNumber.Font.Bold = true;
                lblSubContractNumber.Font.Italic = true;
                rqfvPurchaseRequestNumber.Enabled = true;
            }
            else if (Convert.ToInt32(cmbNumberingType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))
            {
                ViewState["AutomaticNumberingSystem"] = false;
                lblPurchaseRequestNumber.Font.Bold = true;
                lblPurchaseRequestNumber.Font.Italic = true;

                lblSubContractNumber.Font.Bold = true;
                lblSubContractNumber.Font.Italic = true;
                rqfvPurchaseRequestNumber.Enabled = true;
            }
            else
            {
                hdfEffectiveFrom.Value = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text;
                hdfEffectiveTo.Value = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text;
                ViewState["AutomaticNumberingSystem"] = true;
                lblPurchaseRequestNumber.Font.Bold = false;
                rqfvPurchaseRequestNumber.Enabled = false;
                lblPurchaseRequestNumber.Font.Italic = false;
                lblSubContractNumber.Font.Bold = false;
                lblSubContractNumber.Font.Italic = false;
            }

            Set_Focus_To_Next_Control(cmbNumberingType);
        }

        #endregion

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
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnit.Enabled = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(hdfSoftwareSubComponentIdentify.Value), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Set_Numbering_System_ViewState();
                }
            }
            else
            {
                txtOrganizationUnitCode.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                txtOrganizationUnit.Text = "";
                hdfOrganizationUnitID.Value = "";
                txtOrganizationUnitCode.ReadOnly = false;
                imgbtnOrganizationUnit.Enabled = true;
            }
        }

        protected void Set_Component_Search_Attribute()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(hdfSoftwareSubComponentIdentify.Value), txtPurchaseRequestNumber, txtPurchaseRequestNumber.ID, imgbtnPurchaseRequestNumber.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnit.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtShortclosereasontypecode, txtShortclosereasontypecode.ID, imgbtnShortclosereasontype.ID, "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequest_ShortClose_Reason_Type);
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemRequest, txtRefDocumentNo, txtRefDocumentNo.ID, imgbtnRefDocumentNo.ID, "", 0, "");

            // By Vikram
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtNumberingDescription, txtNumberingDescription.ID, "NOBUTTON", "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseRequest);
        }

        //protected void Set_MultiLanguage_Attribute()
        //{
        //    btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(hdfSoftwareSubComponentIdentify.Value) + ",'" + ViewState["RequestID"].ToString() + "','" + ViewState["ModuleReferenceID"].ToString() + "',0,true,0)");
        //}

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;

            //ScriptManager.RegisterStartupScript(page, page.GetType(), "MultiLanguageWindow", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareComponent.Material_Management)+ "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem) + ",'" + ViewState["ItemID"].ToString() + "',0,0,true,0);", true);
            ScriptManager.RegisterStartupScript(page, page.GetType(), "MultiLanguageWindow", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareComponent.Material_Management) + "," + Convert.ToInt16(hdfSoftwareSubComponentIdentify.Value) + ",'" + ViewState["RequestID"].ToString() + "','" + ViewState["ModuleReferenceID"].ToString() + "',0,true,0)", true);
        }


        #region Activate_Related_Buttons

        private void ActivateRelatedButtons()
        {
            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                lnkbtnUploadDocument.Enabled = true;
                lnkbtnUploadDocument.Attributes.Add("OnClick", "Open_ScanDocument('" + Convert.ToInt32(ViewState["RequestID"]) + "','" + Convert.ToInt32(ViewState["ModuleReferenceID"]) + "'," + (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequest + "," + 0 + ")");
            }
            else
            {
                lnkbtnUploadDocument.Enabled = false;
                lnkbtnUploadDocument.Attributes.Remove("OnClick");
            }
        }
        #endregion

        protected void Set_Default_Value_In_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            txtPurchaseRequestDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate).ToShortDateString());
            txtEntryDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate).ToShortDateString());
            Set_Calendar_Property(txtPurchaseRequestDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));
            Set_Calendar_Property(txtEntryDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));
         
            cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
            cmbRefDocumentType.SelectedValue = Convert.ToString((short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemRequest);
            if (cmbRefDocumentType.SelectedValue == Convert.ToString((Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemRequest))))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemRequest, txtRefDocumentNo, txtRefDocumentNo.ID, imgbtnRefDocumentNo.ID, "", 0, "");
            }
            lblRefDocumentNo.Font.Bold = true;
            txtRefDocumentNo.ReadOnly = false;
            imgbtnRefDocumentNo.Enabled = true;
            //hdfSoftwareSubComponentIdentify.Value = ViewState["SSCID"].ToString();
            if (Convert.ToInt16(hdfSoftwareSubComponentIdentify.Value) == (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseRequest)
            {
                lblScreenInformation_PR.Visible = true;
                lblPurchaseRequestNumber.Visible = true;
                lblPurchaseRequestDate.Visible = true;
                //cmbRequesttype.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseRequest, BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseRequest);
            }
            else if (Convert.ToInt16(hdfSoftwareSubComponentIdentify.Value) == (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TSubContractRequest)
            {
                lblScreenInformation_SR.Visible = true;
                lblSubContractNumber.Visible = true;
                lblSubcontractRequestDate.Visible = true;
                //cmbRequesttype.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.MM_TSubContractRequest, BL_Common.Common.Enum_SoftwareSubComponent.MM_TSubContractRequest);
            }

            //cmbRequesttype.Enabled = false;
        }

        protected void dsItemNature_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsItemNature, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_Itemtype);
            }
            catch
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseRequestNumber);
            }
        }

        protected void dsStockType_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsStockType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stocktype);
            }
            catch
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseRequestNumber);
            }
        }

        protected void dsStockSubType_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsStockSubType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stocktype_stocksubtype_mapping, objLogin_Information.LoginLanguageID, Convert.ToByte(BL_Common.Common.Enum_StockTpe.Valueated_Stock), false, true);
            }
            catch
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseRequestNumber);
            }
        }

        protected void dsStockStatus_Init(object sender, EventArgs e)
        {
            try
            {
                BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsStockStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stockstatus);
            }
            catch
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseRequestNumber);
            }
        }


        protected void Set_Focus_To_Next_Control(object sender)
        {
            if (sender == txtOrganizationUnitCode)
            {
                if (txtOrganizationUnitCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                else if (cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingType.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                }
                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtPurchaseRequestNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseRequestNumber);
                }
                else if (txtPurchaseRequestDate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseRequestDate);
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
            }
            else if (sender == cmbNumberingType)
            {
                if (cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingType.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                }
                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtPurchaseRequestNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseRequestNumber);
                }
                else if (txtPurchaseRequestDate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseRequestDate);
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
            }
            else if (sender == txtPurchaseRequestNumber)
            {
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtPurchaseRequestNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseRequestNumber);
                }
                else if (txtPurchaseRequestDate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseRequestDate);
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
            }
            else if (sender == txtPurchaseRequestDate)
            {
                if (txtPurchaseRequestDate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseRequestDate);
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
                else if (txtRemark.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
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
            }
            else if (sender == cmbRefDocumentType)
            {
                if (cmbRefDocumentType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocumentType);
                }
                else if (txtRefDocumentNo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocumentNo);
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

        #region Set_Control_Status_Wise
        protected void Set_Control_Status_Wise()
        {
            if (Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize) || Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.ShortClose) || Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled))
            {
                cmbRefDocumentType.Enabled = false;
                txtRefDocumentNo.ReadOnly = true;
                imgbtnRefDocumentNo.Enabled = false;
                btnGetDetail.Enabled = false;

            }
            else
            {

                if (cmbRefDocumentType.SelectedValue == Convert.ToString((Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemRequest))))
                {
                    cmbRefDocumentType.Enabled = true;
                    txtRefDocumentNo.ReadOnly = false;
                    imgbtnRefDocumentNo.Enabled = true;
                    lblRefDocumentNo.Font.Bold = true;
                    btnGetDetail.Enabled = true;
                }

                else
                {
                    cmbRefDocumentType.Enabled = true;
                    txtRefDocumentNo.ReadOnly = true;
                    imgbtnRefDocumentNo.Enabled = false;
                    btnGetDetail.Enabled = true;
                }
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

                try
                {
                    //*** Screen wise changes for softwaresubcomponent
                    hdfSoftwareSubComponentIdentify.Value = Request.QueryString["SSCID"].ToString();
                    SQL_MyScreenInitialInformation_DataSet = objWS_MaterialManagement.Get_Screen_Initial_Information((BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(hdfSoftwareSubComponentIdentify.Value));
                    ViewState["MM_TRequest_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequest, HyperLinkScreen_Help);

                    Set_Validator_Error_Message();
                    FillCombo();
                    Set_Default_Value_In_Controls();
                    ViewState["StatusID"] = cmbStatus.SelectedValue;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["RequestID"] = 0;
                    ViewState["ModuleReferenceID"] = objLogin_Information.LoginReferenceID;
                    ViewState["RecordToBeDeleted"] = false;
                    ViewState["pconst_grdItemInformation_RequestDetailID"] = 0;
                    ViewState["pconst_grdItemInformation_DetailSerialNo"] = 0;

                    ViewState["ProperReference_GetDetail"] = true;
                    //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmTPurchaseRequest);

                    Set_Component_Search_Attribute();

                    //cmbRequesttype.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequest, BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequest);
                    //cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh)).ToString();
                    ActivateRelatedButtons();
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["RequestID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), 0, 0, 0, true, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));

                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdItemInformation, null);

                    if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                    {
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Remark1].Visible = true;
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].Visible = true;

                    }
                    else
                    {
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Remark1].Visible = false;
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].Visible = false;
                    }
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdItemInformation, null);

                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Supplier].HeaderStyle.Font.Italic = true;
                    }
                    else
                    {
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Supplier].HeaderStyle.Font.Italic = false;
                    }
                    Set_Operation_Button();
                    SetLoginOrganizationUnitDetail();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    if (Request["TransactionNumber"] != null)
                    {
                        ViewState["Search_From_TextChange"] = true;
                        txtPurchaseRequestNumber.Text = Request["TransactionNumber"].ToString();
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

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                // *** Screen wise changes
                rqfvOrganizationUnit.ErrorMessage = (ViewState["MM_TRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                //rqfvRequesttype.ErrorMessage = (ViewState["MM_TRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvStatus.ErrorMessage = (ViewState["MM_TRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvNumberingsystem.ErrorMessage = (ViewState["MM_TRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                if (Convert.ToInt16(hdfSoftwareSubComponentIdentify.Value) == (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseRequest)
                {
                    rqfvPurchaseRequestNumber.ErrorMessage = (ViewState["MM_TRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                    rqfvPurchaseRequestDate.ErrorMessage = (ViewState["MM_TRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                }
                else if (Convert.ToInt16(hdfSoftwareSubComponentIdentify.Value) == (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TSubContractRequest)
                {
                    rqfvPurchaseRequestNumber.ErrorMessage = (ViewState["MM_TRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString();
                    rqfvPurchaseRequestDate.ErrorMessage = (ViewState["MM_TRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString();
                }

                rqfvEntryDate.ErrorMessage = (ViewState["MM_TRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString();
                rqfvRefDocumentNo.ErrorMessage = (ViewState["MM_TRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour]["Description"].ToString();
                rqfvRefDocNumber_GetDetail.ErrorMessage = (ViewState["MM_TRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour]["Description"].ToString();
                rqfvShortclosereasontype.ErrorMessage = (ViewState["MM_TRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString();

            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
            }

        }

        #endregion

        protected void FillCombo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbRequesttype, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_refdoctype, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(hdfSoftwareSubComponentIdentify.Value), (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(hdfSoftwareSubComponentIdentify.Value), objLogin_Information.LoginLanguageID, false);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(hdfSoftwareSubComponentIdentify.Value), objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbRefDocumentType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_RefDocType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(Request.QueryString["SSCID"]), Convert.ToInt16(Request.QueryString["SSCID"]), objLogin_Information.LoginLanguageID, true);//Software Subcomponet ID is required
        }

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varRequestID, int varReferenceID, short varRefDocSoftwaresubcomponentID, int varRefDocID, int varRefDocRefID, bool varFromPageLoad, byte varSituationID)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdItemInformation);
                if (varFromPageLoad == true && varRequestID == 0)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdItemInformation);
                    ViewState["MM_TRequest_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                    ViewState["MM_TRequest_Detail_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varFromPageLoad == false && varRequestID == 0 && varReferenceID == 0)
                {
                    (ViewState["MM_TRequest_Detail_DataSet"] as DataSet).Tables[0].Rows.Clear();
                    ViewState["MM_TRequest_Detail_DataSet"] = (ViewState["MM_TRequest_Detail_DataSet"] as DataSet).Copy();
                }
                else
                {
                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_MaterialManagement.MM_TRequest_Search_Detail_Information((BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(hdfSoftwareSubComponentIdentify.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, varReferenceID, varRequestID, Convert.ToInt16(cmbRefDocumentType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocumentType.SelectedValue), Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value), Convert.ToInt32(hdfRefDocRefID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocRefID.Value), varSituationID);

                    ViewState["MM_TRequest_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                    ViewState["MM_TRequest_Detail_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                    BL_Common.Grid_Common_Function.Set_Serial_Number((ViewState["MM_TRequest_Detail_DataSet"] as DataSet).Tables[0], pconst_grdItemInformation_Edit, pconst_grdItemInformation_Delete, pconst_grdItemInformation_SerialNo);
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

        private void Set_Grid_Value_From_DataSet(int varRequestID, int varReferenceID, short varRefDocSoftwaresubcomponentID, int varRefDocID, int varRefDocRefID, bool varFromPageLoad, byte varSituationID)
        {
            try
            {

                if (Search_Detail_Information(varRequestID, varReferenceID, varRefDocSoftwaresubcomponentID, varRefDocID, varRefDocRefID, varFromPageLoad, varSituationID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdItemInformation.DataSource = (DataSet)ViewState["MM_TRequest_Detail_DataSet"];
                    grdItemInformation.DataBind();
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Authorize_Record

        protected void Authorize_Record()
        {
            if ((short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseRequest == Convert.ToInt16(hdfSoftwareSubComponentIdentify.Value))
            {
                if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseRequest, Convert.ToInt32(ViewState["RequestID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, false, 0, null, null) == 0)
                {
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedSuccessfully]["Description"].ToString();
                    ViewState["StatusID"] = cmbStatus.SelectedValue;
                    Set_Operation_Button();
                }

            }
            else if ((short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TSubContractRequest == Convert.ToInt16(hdfSoftwareSubComponentIdentify.Value))
            {
                if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TSubContractRequest, Convert.ToInt32(ViewState["RequestID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, false, 0, null, null) == 0)
                {
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedSuccessfully]["Description"].ToString();
                    ViewState["StatusID"] = cmbStatus.SelectedValue;
                    Set_Operation_Button();
                }
            }

            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedFailed]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
        }

        #endregion

        #region Insert_Record
        private int Insert_Record(bool varFromAuthorized, out int varRequestID, out string varTransactionNumber)
        {
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            varTransactionNumber = "";
            int varError_Number = 0, varRequestReferenceID;
            varRequestID = 0;
            try
            {
                //*** Screen wise changes for parameters
                //*** Screen wise changes for parameters
                varError_Number = objWS_MaterialManagement.MM_TRequest_Insert((BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(hdfSoftwareSubComponentIdentify.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                Convert.ToInt16(hdfSoftwareSubComponentIdentify.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSoftwareSubComponentIdentify.Value),
                    //Convert.ToInt16(cmbRequesttype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRequesttype.SelectedValue),
                Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue), txtPurchaseRequestNumber.Text.Trim(), Convert.ToDateTime(txtPurchaseRequestDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtPurchaseRequestDate.Text))), txtReferenceEntryNumber.Text.Trim(), Convert.ToDateTime(txtEntryDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEntryDate.Text))), Convert.ToInt16(cmbRefDocumentType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocumentType.SelectedValue), Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value), Convert.ToInt32(hdfRefDocRefID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocRefID.Value),
                txtRemark.Text.Trim(), (bool)ViewState["AutomaticNumberingSystem"],
                (ViewState["MM_TRequest_Detail_DataSet"] as DataSet),
                ((Session[BL_Common.Common.Const_ItemAttribute_Session + (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(hdfSoftwareSubComponentIdentify.Value)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_ItemAttribute_Session + (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(hdfSoftwareSubComponentIdentify.Value)] as DataSet)),
                ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(hdfSoftwareSubComponentIdentify.Value)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(hdfSoftwareSubComponentIdentify.Value)] as DataSet).Copy()), varFromAuthorized,
                out varTransactionNumber, out varRequestID, out varRequestReferenceID);

                //$$$ If insert into database is sucessful

                //$$$ If insert into database is sucessful
                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    ViewState["FromAuthorized"] = varFromAuthorized;
                    ViewState["RequestTransactionNumber"] = varTransactionNumber;
                    BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Additional_Info]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                    ViewState["ConfirmationPostBack_Save"] = true;
                }
                //$$$ If insert into database is not sucessful
                else
                {
                    //$$$ If Unique Key Violation 
                    if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    }
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    }
                }
            }
            catch
            {
                varError_Number = -1;

                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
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
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataSet Sql_MyDataSet = new DataSet();
            Sql_MyDataSet = (ViewState["MM_TRequest_DataSet"] as DataSet);
            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
            int varError_Number = 0;
            try
            {
                //*** Screen wise changes for parameters
                varError_Number = objWS_MaterialManagement.MM_TRequest_Update((BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(hdfSoftwareSubComponentIdentify.Value), Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequest].Rows[pvarDataSet_RowCounter]["RequestID"]), Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequest].Rows[pvarDataSet_RowCounter]["ReferenceID"]),
                txtPurchaseRequestNumber.Text.Trim(), Convert.ToDateTime(txtPurchaseRequestDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtPurchaseRequestDate.Text))), txtReferenceEntryNumber.Text.Trim(), Convert.ToDateTime(txtEntryDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEntryDate.Text))), Convert.ToInt16(cmbRefDocumentType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocumentType.SelectedValue), Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value), Convert.ToInt32(hdfRefDocRefID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocRefID.Value), txtRemark.Text.Trim(),
                (bool)ViewState["AutomaticNumberingSystem"], (bool)ViewState["RecordToBeDeleted"], varFromAuthorized,
                (ViewState["MM_TRequest_Detail_DataSet"] as DataSet),
                ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(hdfSoftwareSubComponentIdentify.Value)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(hdfSoftwareSubComponentIdentify.Value)] as DataSet).Copy()),
                ((Session[BL_Common.Common.Const_ItemAttribute_Session + Convert.ToInt16(hdfSoftwareSubComponentIdentify.Value)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_ItemAttribute_Session + Convert.ToInt16(hdfSoftwareSubComponentIdentify.Value)] as DataSet)));
                //$$$ If update into database is sucessful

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
                        Set_Control_Value_From_DataSet(Sql_MyDataSet, pvarDataSet_RowCounter);
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseRequestNumber);
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                    }
                    //$$$ If update into dataset is not sucessful
                    else
                    {
                        Clear_Page_Control();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                    }
                    Set_Operation_Button();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);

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

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
            }
            catch
            {
                varError_Number = -1;
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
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
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            DataSet Sql_MyDataSet = new DataSet();
            Sql_MyDataSet = (ViewState["MM_TRequest_DataSet"] as DataSet);
            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, Convert.ToInt16(hdfSoftwareSubComponentIdentify.Value), Convert.ToInt32(ViewState["RequestID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled), 0, false, 0, null, null) == 0)
            {
                ViewState["StatusID"] = cmbStatus.SelectedValue;
                if (Update_Into_DataSet())
                {
                    Set_Control_Value_From_DataSet(Sql_MyDataSet, pvarDataSet_RowCounter);
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelSuccessful]["Description"].ToString();
                }
                Set_Operation_Button();
            }
            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }

            //if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, Convert.ToInt16(hdfSoftwareSubComponentIdentify.Value), Convert.ToInt32(ViewState["RequestID"]), 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled), 0, false, 0, null) == 0)
            //{
            //    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelSuccessful]["Description"].ToString();
            //    ViewState["StatusID"] = cmbStatus.SelectedValue;
            //    Set_Operation_Button();
            //}
            //else
            //{
            //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelFail]["Description"].ToString());
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            //}
        }

        #endregion

        #region ShortClose_Record

        protected void ShortClose_Record()
        {
            DataSet Sql_MyDataSet = new DataSet();
            Sql_MyDataSet = (ViewState["MM_TRequest_DataSet"] as DataSet);
            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, Convert.ToInt16(hdfSoftwareSubComponentIdentify.Value), Convert.ToInt32(ViewState["RequestID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.ShortClose), 0, false, Convert.ToInt32(hdfShortclosereasonTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShortclosereasonTypeID.Value), null, null) == 0)
            {
                ViewState["StatusID"] = cmbStatus.SelectedValue;
                if (Update_Into_DataSet() == true)
                {
                    Set_Control_Value_From_DataSet(Sql_MyDataSet, pvarDataSet_RowCounter);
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
        }

        #endregion

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            objWS_Report = new WS_DentaSoft.WS_Reports();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            ReportDocument myReportDocument = new ReportDocument();

            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_mm_TPurchaseRequest.rpt"));
            if (objWS_Report.Purchase_Request(Session, this, myReportDocument, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequest, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(ViewState["RequestID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["RequestID"]), Convert.ToInt32(ViewState["ModuleReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ModuleReferenceID"])
                , (ViewState["MM_TRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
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
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    int varRequestID = 0;
                    string varTransactionNumber = "";
                    int varError_Number = 0;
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
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                    }
                                }
                                else
                                {
                                    varError_Number = Insert_Record(false, out varRequestID, out varTransactionNumber);
                                }
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Common_Status.Authorize:
                            {
                                varError_Number = Update_Record(true);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedSuccessfully]["Description"].ToString();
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
                                ShortClose_Record();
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
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            try
            {
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    //*** Screen wise changes for parameter
                    SearchResult = objWS_MaterialManagement.MM_TRequest_Search((BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(hdfSoftwareSubComponentIdentify.Value),
                    Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                    0, 0, Convert.ToInt16(hdfSoftwareSubComponentIdentify.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSoftwareSubComponentIdentify.Value),
                    0, txtPurchaseRequestNumber.Text.Trim(), objLogin_Information.NullDate,
                    "", objLogin_Information.NullDate, 0, 0, 0, 0, "", out Sql_MyDataSet, out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {
                    SearchResult = objWS_MaterialManagement.MM_TRequest_Search((BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(hdfSoftwareSubComponentIdentify.Value),
                       Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                       0,
                       Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                       Convert.ToInt16(hdfSoftwareSubComponentIdentify.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSoftwareSubComponentIdentify.Value),
                       Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue),
                       txtPurchaseRequestNumber.Text.Trim(),
                       Convert.ToDateTime(txtPurchaseRequestDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(txtPurchaseRequestDate.Text)),
                       txtReferenceEntryNumber.Text.Trim(), Convert.ToDateTime(txtEntryDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEntryDate.Text))),
                       Convert.ToInt16(cmbRefDocumentType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocumentType.SelectedValue), Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value), Convert.ToInt32(hdfRefDocRefID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocRefID.Value),
                       Convert.ToInt32(hdfShortclosereasonTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShortclosereasonTypeID.Value),
                       txtRemark.Text.Trim(), out Sql_MyDataSet, out SQL_MyDataAdapter);
                }

                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["MM_TRequest_DataSet"] = Sql_MyDataSet;
                    Session["MM_TRequest_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet((ViewState["MM_TRequest_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
                    Set_Operation_Button();

                    lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequest].Rows.Count.ToString()) + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSearch);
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

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            //objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            //int varError_Number = 0;

            //DataSet Sql_MyDataSet = new DataSet();

            //try
            //{
            //    Sql_MyDataSet = (ViewState["MM_TRequest_DataSet"] as DataSet);
            //    int varTotalCount = (ViewState["MM_TRequest_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TRequest].Rows.Count;
            //    int varDeletedRequestID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequest].Rows[(int)ViewState["DataSet_RowCounter"]]["RequestID"]);
            //    int varDeletedReferenceID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequest].Rows[(int)ViewState["DataSet_RowCounter"]]["ReferenceID"]);

            //    //$$$ If delete from dataset is successful
            //    if (Delete_From_DataSet(Sql_MyDataSet))
            //    {
            //        //*** Screen wise changes for parameter
            //        varError_Number = objWS_MaterialManagement.MM_TRequest_Delete(varDeletedRequestID, varDeletedReferenceID);

            //        //$$$ If delete from database is successful
            //        if (varError_Number == 0)
            //        {
            //            Sql_MyDataSet.AcceptChanges();
            //            ViewState["MM_TRequest_DataSet"] = Sql_MyDataSet;

            //            //$$$ If only one record was present and that was deleted suceessfully.
            //            if ((varTotalCount == 1) && ((int)ViewState["DataSet_RowCounter"] == BL_Common.Common.Const_On_First_Record))
            //            {
            //                Clear_Page_Control();
            //                Set_Operation_Button();
            //            }
            //            else
            //            {
            //                //$$$ If last record was deleted and that was deleted suceessfully.
            //                if (varTotalCount == ((int)ViewState["DataSet_RowCounter"] + 1))
            //                {
            //                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
            //                }
            //                Set_Control_Value_From_DataSet();
            //                Set_Navigate_Button();

            //                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
            //            }
            //        }
            //        //$$$ If delete from database is not successful
            //        else
            //        {
            //            if (varError_Number == BL_Common.Common.Const_Foreign_Key_Violation)
            //            {
            //                Sql_MyDataSet.RejectChanges();
            //                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteKey]["Description"].ToString());
            //            }
            //            else
            //            {
            //                Sql_MyDataSet.RejectChanges();
            //                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
            //            }
            //        }
            //    }
            //    //$$$ If delete from dataset is not successful
            //    else
            //    {
            //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
            //    }
            //}
            //catch
            //{
            //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
            //}
            //finally
            //{
            //    objWS_MaterialManagement = null;
            //    Sql_MyDataSet = null;
            //}
        }

        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] - 1);

                Set_Control_Value_From_DataSet((ViewState["MM_TRequest_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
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
                Set_Control_Value_From_DataSet((ViewState["MM_TRequest_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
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
            try
            {
                varMoveToRecordCounter = Convert.ToInt32(txtRecord.Text) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= (ViewState["MM_TRequest_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TRequest].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(txtRecord.Text) - 1;
                    Set_Control_Value_From_DataSet((ViewState["MM_TRequest_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnGo);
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
            { //$$$ If Screen in edit mode
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["MM_TRequest_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequest].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        ViewState["MM_TRequest_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequest].Rows.Count)
                        {
                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                        }
                        Set_Control_Value_From_DataSet((ViewState["MM_TRequest_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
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
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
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

        protected void btnSaveAndAuthorize_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    int varError_Number = 0;
                    int varRequestID = 0;
                    string varPurchaseRequestNumber = "";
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
                                }
                            }
                            else
                            {
                                varError_Number = Insert_Record(true, out varRequestID, out varPurchaseRequestNumber);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + "" + varPurchaseRequestNumber;
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Fail]["Description"].ToString());
                                }
                            }
                            break;
                    }
                }
            }

        }

        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                if ((cmbRefDocumentType.SelectedValue != "" && txtRefDocumentNo.Text != "") || Convert.ToBoolean(ViewState["ProperReference_GetDetail"]) == false)
                {

                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["RequestID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), Convert.ToInt16(cmbRefDocumentType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocumentType.SelectedValue), Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value), Convert.ToInt32(hdfRefDocRefID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocRefID.Value), false, Convert.ToByte(BL_Common.Common.Enum_SituationID.One));
                    ViewState["ProperReference_GetDetail"] = true;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
                else if (cmbRefDocumentType.SelectedValue == "" || cmbRefDocumentType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    ajxmngr.Alert((ViewState["MM_TRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocumentType);

                }
            }

            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
            }
        }

        //Grid New Code
        //$$$ In this readonly column information is getting set as well as if user deletes or remove delete checked any record based on this then edit column image should changed.
        protected void grdItemInformation_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdItemInformation.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdItemInformation, (ViewState["MM_TRequest_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TRequest_Detail_DataSet], pconst_grdItemInformation_Edit, pconst_grdItemInformation_Delete, i);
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
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces,Session, false, null, grdItemInformation, pconst_grdItemInformation_SerialNo, pconst_grdItemInformation_RequestedUnits, pconst_grdItemInformation_Rate, pconst_grdItemInformation_Amount, pconst_grdItemInformation_CreationDate, pconst_grdItemInformation_ModificationDate);

        }

        protected void grdItemInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdItemInformation.DataSource = (DataSet)ViewState["MM_TRequest_Detail_DataSet"];
            }
        }

        protected void grdItemInformation_CustomAggregate(object sender, GridCustomAggregateEventArgs e)
        {
            decimal varTotalNetAmount = 0;
            if ((ViewState["MM_TRequest_Detail_DataSet"] as DataSet).Tables.Count > 0)
            {
                foreach (DataRow row in (ViewState["MM_TRequest_Detail_DataSet"] as DataSet).Tables[0].Rows)
                {
                    if (Convert.ToBoolean(row[pconst_grdItemInformation_Delete]) == false)
                    {
                        varTotalNetAmount = varTotalNetAmount + Convert.ToDecimal(row[pconst_grdItemInformation_Amount]);
                    }
                }

                if (e.Column.UniqueName == pconst_grdItemInformation_Amount)
                {
                    e.Result = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, varTotalNetAmount.ToString());
                }
            }
        }


        //Grid New Code
        //$$$ Sets edit grid row controls style property as per requirement.

        protected void grdItemInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdItemInformation, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                int varModuleDetailID, varModuleReferenceID;

                //BL_Common.Grid_Common_Function.SetNumberFormat(item, (item[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_RequestedUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
                //BL_Common.Grid_Common_Function.SetNumberFormat(item, true, pconst_grdItemInformation_Rate, BL_Common.Common.Enum_TypeOfDecimalColumns.Rate);
                //BL_Common.Grid_Common_Function.SetNumberFormat(item, true, pconst_grdItemInformation_Amount, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);

                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, (item[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_RequestedUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdItemInformation_Rate, BL_Common.Common.Enum_TypeOfDecimalColumns.Rate);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdItemInformation_Amount, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);


                (item[pconst_grdItemInformation_UOM].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_UOM].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdItemInformation_SerialNo].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdItemInformation_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdItemInformation_ModificationDate].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_SerialNo].Controls[0] as TextBox).Text = (grdItemInformation.Items.Count).ToString();

                (item[pconst_grdItemInformation_SerialNo].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                //(item[pconst_grdItemInformation_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                //(item[pconst_grdItemInformation_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

               // BL_Common.Grid_Common_Function.Set_Grid_Calender_Property(Session, item, grdItemInformation, pconst_grdItemInformation_RequiredDate, pconst_grdItemInformation_RequiredDate_TextBoxID, pconst_grdItemInformation_RequiredDate_CalenderID);

                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces,Session, false, (e.Item as GridEditableItem), grdItemInformation, pconst_grdItemInformation_SerialNo, pconst_grdItemInformation_RequestedUnits, pconst_grdItemInformation_Rate, pconst_grdItemInformation_Amount, pconst_grdItemInformation_CreationDate, pconst_grdItemInformation_ModificationDate);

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
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (item[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox), (item[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
                }

                if (grdItemInformation.MasterTableView.IsItemInserted == true)
                {
                    if (((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.MM_TGateEntry, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_Itemtype); ;

                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox);
                    }
                }
                if (Convert.ToByte((item[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
                {
                    if ((grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName.Contains("#")) == false)
                    {
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName = pconst_grdItemInformation_ItemID;
                    }

                    if ((grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName.Contains("#")))
                    {
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName.Remove(grdItemInformation.MasterTableView.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName.IndexOf("#"));
                    }

                    if ((grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName.Contains("#")))
                    {
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName = grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName.Remove(grdItemInformation.MasterTableView.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName.IndexOf("#"));
                    }

                    (item[pconst_grdItemInformation_Item.Remove(pconst_grdItemInformation_Item.IndexOf("#"))].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdItemInformation_Item.Remove(pconst_grdItemInformation_Item.IndexOf("#"))].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                }
                else if (Convert.ToByte((item[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.ADHOC))
                {
                    if (grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName.Contains("#"))
                    {
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName = grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName.Remove(grdItemInformation.MasterTableView.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName.IndexOf("#"));
                    }
                    if ((grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName.Contains("#")) == false)
                    {
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = pconst_grdItemInformation_Item;
                    }

                    if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                    {
                        if ((grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName.Contains("#")))
                        {
                            grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName = pconst_grdItemInformation_Item1;
                        }
                    }
                    else
                    {
                        if ((grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName.Contains("#")))
                        {
                            grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName = grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName.Remove(grdItemInformation.MasterTableView.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName.IndexOf("#"));
                        }
                    }

                    (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                    (item[pconst_grdItemInformation_Item].Controls[0] as TextBox).ReadOnly = false;
                    (item[pconst_grdItemInformation_Item].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                }
                else
                {
                    (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = false;
                    (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                    if ((grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName.Contains("#")) == false)
                    {
                        (item[pconst_grdItemInformation_Item.Remove(pconst_grdItemInformation_Item.IndexOf("#"))].Controls[0] as TextBox).ReadOnly = true;
                        (item[pconst_grdItemInformation_Item.Remove(pconst_grdItemInformation_Item.IndexOf("#"))].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                    }
                    else
                    {
                        (item[pconst_grdItemInformation_Item.Remove(pconst_grdItemInformation_Item.Length - 1)].Controls[0] as TextBox).ReadOnly = true;
                        (item[pconst_grdItemInformation_Item.Remove(pconst_grdItemInformation_Item.Length - 1)].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    }

                    if ((grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName.Contains("#")))
                    {
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName = grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName.Remove(grdItemInformation.MasterTableView.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName.IndexOf("#"));
                    }
                }

                ViewState["pconst_grdItemInformation_DetailSerialNo"] = grdItemInformation.Items.Count + 1;
                varModuleDetailID = Convert.ToInt32((item[pconst_grdItemInformation_RequestDetailID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdItemInformation_RequestDetailID].Controls[0] as RadNumericTextBox).Text);
                varModuleReferenceID = Convert.ToInt32((item[pconst_grdItemInformation_ReferenceID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdItemInformation_ReferenceID].Controls[0] as RadNumericTextBox).Text);


                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    (item[pconst_grdItemInformation_Supplier].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdItemInformation_Supplier].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Supplier].HeaderStyle.Font.Italic = true;
                }
                else
                {
                    (item[pconst_grdItemInformation_Supplier].Controls[0] as TextBox).ReadOnly = false;
                    (item[pconst_grdItemInformation_Supplier].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Supplier].HeaderStyle.Font.Italic = false;
                }


                if (cmbRefDocumentType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    if (cmbRefDocumentType.SelectedValue == Convert.ToString((Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemRequest))))
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdItemInformation_RequestedUnits].Controls[0] as TextBox));

                        if ((item[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedValue != "0")
                        {

                            (item[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).Enabled = false;

                        }
                        else
                        {
                            ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedValue = Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular).ToString();
                            (item[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).Enabled = false;
                        }
                        if ((grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName.Contains("#")))
                        {
                            (item[pconst_grdItemInformation_Item1].Controls[0] as TextBox).ReadOnly = true;
                        }
                        else
                        {
                            (item[pconst_grdItemInformation_Item1.Remove(pconst_grdItemInformation_Item1.Length - 1)].Controls[0] as TextBox).ReadOnly = true;
                        }

                        if ((grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName.Contains("#")) == true)
                        {
                            grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName.Remove(grdItemInformation.MasterTableView.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName.IndexOf("#"));
                            (item[pconst_grdItemInformation_Item.Remove(pconst_grdItemInformation_Item.Length - 1)].Controls[0] as TextBox).ReadOnly = true;

                        }
                        else
                        {
                            (item[pconst_grdItemInformation_Item.Remove(pconst_grdItemInformation_Item.Length - 1)].Controls[0] as TextBox).ReadOnly = true;
                            (item[pconst_grdItemInformation_Item.Remove(pconst_grdItemInformation_Item.Length - 1)].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                        }
                        (item[pconst_grdItemInformation_RequiredDate].Controls[0] as RadDatePicker).Enabled = false;
                       // (item[pconst_grdItemInformation_RequiredDate].FindControl("txtRequiredDate") as TextBox).Enabled = false;

                        if ((grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName.Contains("#")) == true)
                        {
                            grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName = pconst_grdItemInformation_ItemID.Remove(pconst_grdItemInformation_ItemID.Length - 1);
                            (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = true;

                        }
                        else
                        {
                            (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = true;
                            (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                        }
                    }

                }

            }

            if (e.Item is GridCommandItem)
            {
                //hdfFixedColumnText1.Value = grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                hdfFixedColumnText1.Value = pconst_grdItemInformation_ItemCode + "," + pconst_grdItemInformation_Item + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                //BL_Common.MultiLanguage.Get_OtherLanguage_DetailText(Session, (ViewState["MM_TRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], (e.Item as GridCommandItem), (byte)BL_Common.Common.Auto_Commom_ControlState.Zero);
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
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    Session["grdItemInformation_Row"] = e;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtItem_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_SupplierCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_SupplierCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtSupplierCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, ((e.Item as GridEditableItem)[pconst_grdItemInformation_SupplierCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_SupplierCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtUOM_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_UOMCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                }
                else
                {
                    Session["grdItemInformation_Row"] = e;

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtItem_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_Supplier].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_Supplier].Controls[0] as TextBox).TextChanged += new EventHandler(txtSupplierCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, ((e.Item as GridEditableItem)[pconst_grdItemInformation_Supplier].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_Supplier.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox).TextChanged += new EventHandler(txtUOM_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_UOM.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);
                }

                ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbItemNature_SelectedIndexChanged);

                //BL_Common.Grid_Common_Function.Set_Grid_AttributeForCalculationAmount(BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, ((e.Item as GridEditableItem)[pconst_grdItemInformation_RequestedUnits].Controls[0] as RadNumericTextBox), ((e.Item as GridEditableItem)[pconst_grdItemInformation_Rate].Controls[0] as RadNumericTextBox), ((e.Item as GridEditableItem)[pconst_grdItemInformation_Amount].Controls[0] as RadNumericTextBox), null);
                BL_Common.Grid_Common_Function.Set_Grid_AttributeForCalculationOFAmount(Session, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, ((e.Item as GridEditableItem)[pconst_grdItemInformation_RequestedUnits].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdItemInformation_Rate].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdItemInformation_Amount].Controls[0] as TextBox));

            }

        }

        protected void cmbItemNature_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToByte((sender as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
            {
                if ((grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName.Contains("#")) == false)
                {
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName = pconst_grdItemInformation_ItemID;
                }

                if ((grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName.Contains("#")))
                {
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName.Remove(grdItemInformation.MasterTableView.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName.IndexOf("#"));
                }

                if ((grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName.Contains("#")))
                {
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName = grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName.Remove(grdItemInformation.MasterTableView.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName.IndexOf("#"));
                }

                (varGridEditableItem[pconst_grdItemInformation_Item.Remove(pconst_grdItemInformation_Item.IndexOf("#"))].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_Item1.Remove(pconst_grdItemInformation_Item1.IndexOf("#"))].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_UOM].Controls[0] as TextBox).Text = "";

                (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = false;
                (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;

                (varGridEditableItem[pconst_grdItemInformation_Item.Remove(pconst_grdItemInformation_Item.IndexOf("#"))].Controls[0] as TextBox).ReadOnly = true;
                (varGridEditableItem[pconst_grdItemInformation_Item.Remove(pconst_grdItemInformation_Item.IndexOf("#"))].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (varGridEditableItem[pconst_grdItemInformation_Item.Remove(pconst_grdItemInformation_Item.Length - 1)].Controls[0] as TextBox).Text = "";


                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox));

            }
            else if (Convert.ToByte((sender as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.ADHOC))
            {
                if (grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName.Contains("#"))
                {
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName = grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName.Remove(grdItemInformation.MasterTableView.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName.IndexOf("#"));
                }
                if ((grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName.Contains("#")) == false)
                {
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = pconst_grdItemInformation_Item;
                }

                if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                {
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName = pconst_grdItemInformation_Item1;
                }
                else
                {
                    if ((grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName.Contains("#")))
                    {
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName = grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName.Remove(grdItemInformation.MasterTableView.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName.IndexOf("#"));
                    }
                }

                (varGridEditableItem[pconst_grdItemInformation_ItemID.Remove(pconst_grdItemInformation_ItemID.IndexOf("#"))].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_UOM].Controls[0] as TextBox).Text = "";

                (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = true;
                (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).ReadOnly = false;
                (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox));
            }
            else
            {
                (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = true;
                (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                if ((grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName.Contains("#")) == false)
                {
                    (varGridEditableItem[pconst_grdItemInformation_Item.Remove(pconst_grdItemInformation_Item.IndexOf("#"))].Controls[0] as TextBox).ReadOnly = true;
                    (varGridEditableItem[pconst_grdItemInformation_Item.Remove(pconst_grdItemInformation_Item.IndexOf("#"))].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                }
                else
                {
                    (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).ReadOnly = true;
                    (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                }

                if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                {
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName = pconst_grdItemInformation_Item1;
                }
                else
                {
                    if ((grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName.Contains("#")))
                    {
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName = grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName.Remove(grdItemInformation.MasterTableView.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName.IndexOf("#"));
                    }
                }
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox));
            }

        }

        protected void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.ShortClose))
            {
                DataRow My_DataRow;
                if (Convert.ToInt32(hdfShortclosereasonTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShortclosereasonTypeID.Value) == 0)
                {
                    //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtShortclosereasontypecode.Text.ToString(), false, true, txtShortclosereasontypecode.ID, out My_DataRow, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequest_ShortClose_Reason_Type, txtShortclosereasontypecode.Text.Trim(), false, true, Convert.ToByte(BL_Common.Common.Enum_SituationID.One));
                    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtShortclosereasontypecode.Text.ToString(), false, true, txtShortclosereasontypecode.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequest_ShortClose_Reason_Type, 1, 1, 0, "", txtShortclosereasontypecode.Text, false, true);
           
                    txtShortclosereasontypecode.Text = My_DataRow["Code"].ToString();
                    txtShortclosereasontype.Text = My_DataRow["Description"].ToString();
                    hdfShortclosereasonTypeID.Value = My_DataRow["ID"].ToString();
                }
                rqfvShortclosereasontype.Visible = true;
                lblShortclosereasontype.Font.Bold = true;
                txtShortclosereasontypecode.Enabled = true;
                imgbtnShortclosereasontype.Enabled = true;
            }
            else
            {
                txtShortclosereasontypecode.Text = "";
                txtShortclosereasontype.Text = "";
                hdfShortclosereasonTypeID.Value = "";

                rqfvShortclosereasontype.Visible = false;
                lblShortclosereasontype.Font.Bold = false;
                txtShortclosereasontypecode.Enabled = false;
                imgbtnShortclosereasontype.Enabled = false;
            }

            Set_Focus_To_Next_Control(cmbStatus);
        }

        protected void txtShortclosereasontypecode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            // Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtShortclosereasontypecode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtShortclosereasontypecode.ID, out My_DataRow, 0, BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequest_ShortClose_Reason_Type, txtShortclosereasontypecode.Text, false, false, BL_Common.Common.Enum_SituationID.None);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtShortclosereasontypecode.Text.ToString(), false, true, txtShortclosereasontypecode.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemRequest_ShortCloseReason, 1, 1, 0, "", txtShortclosereasontypecode.Text, false, true);
           
            hdfShortclosereasonTypeID.Value = My_DataRow["ID"].ToString();
            txtShortclosereasontypecode.Text = My_DataRow["Code"].ToString();
            txtShortclosereasontype.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShortclosereasontypecode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
            ViewState["ImageButtonClicked"] = false;
        }

        protected void txtItem_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //int varModuleDetailID, varModuleReferenceID;
            //bool varDecimalAllowed;
            LinkButton lnkbtnAttribute = new LinkButton();
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null;
            System.Text.StringBuilder strModalWin = new System.Text.StringBuilder();

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, objLogin_Information.LoginWarehouseID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, 0, (sender as TextBox).Text.Trim(), false, false, 0, 0, 0, BL_Common.Common.Enum_SituationID.Two);

            (varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();

            (varGridEditableItem[pconst_grdItemInformation_Item.Remove(pconst_grdItemInformation_Item.IndexOf("#"))].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text = My_DataRow["PurchaseUOMID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).Text = My_DataRow["PurchaseUOMCode"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_UOM].Controls[0] as TextBox).Text = My_DataRow["PurchaseUOM"].ToString();

            (varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["DecimalAllowed"].ToString() == "" ? "false" : My_DataRow["DecimalAllowed"].ToString());

            (varGridEditableItem[pconst_grdItemInformation_ClassManagementID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ClassManagementID"].ToString();

            //BL_Common.Grid_Common_Function.SetNumberFormat(varGridEditableItem, (varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_RequestedUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
            BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, varGridEditableItem, (varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_RequestedUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);

            //if ((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text != "" && ((varGridEditableItem[pconst_grdItemInformation_ClassManagementID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_ClassManagementID].Controls[0] as RadNumericTextBox).Text) != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            //{
            //    varModuleDetailID = Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_RequestDetailID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_RequestDetailID].Controls[0] as RadNumericTextBox).Text);
            //    varModuleReferenceID = Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ReferenceID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_ReferenceID].Controls[0] as RadNumericTextBox).Text);

            //    lnkbtnAttribute = (LinkButton)varGridEditableItem[pconst_grdItemInformation_ItemAttribute].FindControl("lnkbtnAttribute");
            //    lnkbtnAttribute.Visible = true;
            //    lnkbtnAttribute.Attributes.Add("onclick", "Open_MM_CommonItemAttributeWindow(" + (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(hdfSoftwareSubComponentIdentify.Value) + "," + (varGridEditableItem[pconst_grdItemInformation_ClassManagementID].Controls[0] as RadNumericTextBox).Text + "," + varModuleDetailID + "," + varModuleReferenceID + "," + ViewState["pconst_grdItemInformation_DetailSerialNo"].ToString() + ")");
            //}
            //else
            //{
            //    lnkbtnAttribute.Visible = false;
            //}

            if (((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text) != "" && (varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text != "")
            {

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_RequestedUnits].Controls[0] as TextBox));
                BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session, grdItemInformation, (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemCode].UniqueName].Controls[0] as TextBox).Text, (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).Text);
            }
            else if ((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text != "" && ((varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text == ""))
            {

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
                BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session, grdItemInformation, (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemCode].UniqueName].Controls[0] as TextBox).Text, (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).Text);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
            }
            ViewState["SearchComponentButtonClicked"] = false;
            hdfSearchComponent.Value = "";
        }

        protected void txtUOM_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


            int varItemID;
            if ((grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName.Contains("#")) == true)
            {
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName = grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName.Remove(grdItemInformation.MasterTableView.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName.IndexOf("#"));
                varItemID = Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ItemID.Remove(pconst_grdItemInformation_ItemID.Length - 1)].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_ItemID.Remove(pconst_grdItemInformation_ItemID.Length - 1)].Controls[0] as RadNumericTextBox).Text);
            }
            else
            {
                varItemID = Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ItemID.Remove(pconst_grdItemInformation_ItemID.Length - 1)].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_ItemID.Remove(pconst_grdItemInformation_ItemID.Length - 1)].Controls[0] as RadNumericTextBox).Text);

            }


            if ((varGridEditableItem[pconst_grdItemInformation_ItemID.Remove(pconst_grdItemInformation_ItemID.Length - 1)].Controls[0] as RadNumericTextBox).Text != "0")
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_UOMCode.ToString()), out My_DataRow, (sender as TextBox).Text, varItemID, false, false, BL_Common.Common.Enum_SituationID.None);
            }
            else
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_UOMCode.ToString()), out My_DataRow, (sender as TextBox).Text, 0, false, false, BL_Common.Common.Enum_SituationID.None);

            }
            (varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_UOM].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Text = My_DataRow["DecimalAllowed"].ToString();
            ViewState["SearchComponentButtonClicked"] = false;
            //BL_Common.Grid_Common_Function.SetNumberFormat(varGridEditableItem, (varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_RequestedUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
            BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, varGridEditableItem, (varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_RequestedUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);

            if (((varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text) != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_RequestedUnits].Controls[0] as TextBox));
            }
            else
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
            hdfSearchComponent.Value = "";

        }
        //Grid New Code

        protected void grdItemInformation_ItemCommand(object source, GridCommandEventArgs e)
        {
            hdfSearchComponent.Value = "";
            //$$$ If New row or exiting row information confirmed by user
            if (
               (e.CommandName == RadGrid.PerformInsertCommandName)
               || (e.CommandName == RadGrid.UpdateCommandName)
               || (e.CommandName == RadGrid.DeleteCommandName)
              )
            {
                Update_Single_Row_In_Dataset(e);
                if (e.CommandName == RadGrid.DeleteCommandName || e.CommandName == RadGrid.PerformInsertCommandName)
                {
                    BL_Common.Grid_Common_Function.Set_Serial_Number((ViewState["MM_TRequest_Detail_DataSet"] as DataSet).Tables[0], pconst_grdItemInformation_Edit, pconst_grdItemInformation_Delete, pconst_grdItemInformation_SerialNo);
                    //if ((bool)ViewState["ScreenInEditMode"] == true)
                    //{
                    //    if (ViewState["StatusID"].ToString() == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.ShortClose)) || ViewState["StatusID"].ToString() == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)))
                    //    {
                    //        e.Canceled = true;
                    //        ajxmngr.Alert((ViewState["MM_TRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix]["Description"].ToString());
                    //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                    //        grdItemInformation.Rebind();

                    //    }
                    //}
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
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["MM_TRequest_Detail_DataSet"];
                    if ((bool)ViewState["ScreenInEditMode"] == true)
                    {
                        if (ViewState["StatusID"].ToString() == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.ShortClose)) || ViewState["StatusID"].ToString() == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)))
                        {
                            ajxmngr.Alert((ViewState["MM_TRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFive]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                            e.Canceled = true;
                        }
                    }

                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdItemInformation, true) == false)
                    {
                        e.Canceled = true;
                        return;
                    }

                    else if (hdfOrganizationUnitID.Value == "")
                    {
                        ajxmngr.Alert((ViewState["MM_TRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                        e.Canceled = true;
                        return;
                    }
                    else if (cmbRefDocumentType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {

                        if (cmbRefDocumentType.SelectedValue == Convert.ToString((Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemRequest))))
                        {
                            ajxmngr.Alert((ViewState["MM_TRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                            e.Canceled = true;
                            return;
                        }
                    }

                    else if ((bool)ViewState["ScreenInEditMode"] == true)
                    {
                        if (ViewState["StatusID"].ToString() == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.ShortClose)) || ViewState["StatusID"].ToString() == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)))
                        {
                            ajxmngr.Alert((ViewState["MM_TRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                            e.Canceled = true;
                            return;
                        }
                    }
                    else
                    {
                        e.Canceled = false;
                    }

                    if (Convert.ToBoolean(ViewState["ProperReference_GetDetail"]) == false)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GetDetail_NotUsed_Invalid_Reference]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                        e.Canceled = true;
                        return;
                    }
                }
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
                    ajxmngr.Alert((ViewState["MM_TRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_ItemCode, false);
                }
                if (varColumnUniqueName == pconst_grdItemInformation_Item)
                {
                    ajxmngr.Alert((ViewState["MM_TRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_Item, false);
                }
                if (varColumnUniqueName == pconst_grdItemInformation_Item1)
                {
                    ajxmngr.Alert((ViewState["MM_TRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_Item1, false);
                }
                if (varColumnUniqueName == pconst_grdItemInformation_ItemNatureID)
                {
                    ajxmngr.Alert((ViewState["MM_TRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_ItemNatureID, false);
                }

                if (varColumnUniqueName == pconst_grdItemInformation_UOMID)
                {
                    ajxmngr.Alert((ViewState["MM_TRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_UOMCode, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_UOM, false);
                    }
                }


                if (varColumnUniqueName == pconst_grdItemInformation_RequestedUnits)
                {
                    ajxmngr.Alert((ViewState["MM_TRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_RequestedUnits, false);

                }

            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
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
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["MM_TRequest_Detail_DataSet"];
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
                    //string dr = grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName;
                    //if (dr.Contains("#") == false)
                    //{
                    //    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = pconst_grdItemInformation_ItemComp;
                    //}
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
                                DataSet_Row[pconst_grdItemInformation_RequestDetailID] = 0;
                                DataSet_Row[pconst_grdItemInformation_ReferenceID] = 0;
                                DataSet_Row[pconst_grdItemInformation_SerialNo] = grdItemInformation.Items.Count + 1;
                                ViewState["pconst_grdItemInformation_DetailSerialNo"] = grdItemInformation.Items.Count + 1;
                                SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TRequest_Detail_DataSet].Rows.Add(DataSet_Row);

                                ViewState["MM_TRequest_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdItemInformation_Edit] = true;
                                ViewState["MM_TRequest_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }
                            if (cmbRefDocumentType.SelectedValue == "" || cmbRefDocumentType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                            {
                                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdItemInformation.Items.Count + " );", true);
                            }
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["MM_TRequest_Detail_DataSet"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdItemInformation_Delete] = !Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdItemInformation_Delete]);
                    ViewState["MM_TRequest_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }

        }

        protected void imgbtnOrganizationUnit_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
        }

        protected void imgbtnShortclosereasontype_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtShortclosereasontypecode_TextChanged(sender, e);
        }
        protected void imgbtnRefDocumentNo_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtRefDocumentNo_TextChanged(sender, e);
        }
        #region Numbering_Type_Defined

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Numbering_Type_Defined()
        {
            if (cmbNumberingType.Items.Count == BL_Common.Common.Const_Numberingsystem_ItemCount)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumberingSystemNotExists]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            else
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
        }

        #endregion

        protected void cmbRefDocumentType_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {

            Grid_Data_Replace_RefDoc_Wise();
            // 
        }
        #region Grid_Data_Replace_RefDoc_Wise

        protected void Grid_Data_Replace_RefDoc_Wise()
        {
            if ((ViewState["MM_TRequest_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TRequest_Detail_DataSet].Rows.Count != 0)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Changing_Reference_Document]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack"] = true;
                return;
            }
            else
            {
                ViewState["RefDocType_Old"] = cmbRefDocumentType.SelectedValue;
                ViewState["RefDocID_Old"] = hdfRefDocID.Value;
                ViewState["RefDocRefID_Old"] = hdfRefDocRefID.Value;
                ViewState["RefDocNo_Old"] = txtRefDocumentNo.Text;
                ViewState["RefDocDate_Old"] = txtReferenceDocumentDate.Text;

                if (cmbRefDocumentType.SelectedValue == Convert.ToString((Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemRequest))))
                {

                    txtRefDocumentNo.ReadOnly = false;
                    rqfvRefDocumentNo.Enabled = true;
                    imgbtnRefDocumentNo.Enabled = true;
                    lblRefDocumentNo.Font.Bold = true;
                    rqfvRefDocumentNo.Enabled = true;
                    rqfvRefDocNumber_GetDetail.Enabled = true;
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemRequest, txtRefDocumentNo, txtRefDocumentNo.ID, imgbtnRefDocumentNo.ID, "", 0, "");

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocumentNo);

                }
                else
                {

                    if (txtRefDocumentNo.Text == "")
                    {
                        hdfRefDocID.Value = "";
                        hdfRefDocRefID.Value = "";
                        txtRefDocumentNo.Text = "";
                        txtReferenceDocumentDate.Text = "";
                        BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtRefDocumentNo.ID, cmbRefDocumentType.ID, true);
                    }

                    txtRefDocumentNo.ReadOnly = true;
                    rqfvRefDocumentNo.Enabled = false;
                    rqfvRefDocNumber_GetDetail.Enabled = false;
                    imgbtnRefDocumentNo.Enabled = false;
                    lblRefDocumentNo.Font.Bold = false;

                    Set_Focus_To_Next_Control(cmbRefDocumentType);
                }
            }

        }
        #endregion

        protected void txtRefDocumentNo_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (txtOrganizationUnitCode.Text != "")
            {
                if ((Convert.ToBoolean(ViewState["ProperReference_GetDetail"]) == true) && grdItemInformation.Items.Count > 0 || grdItemInformation.MasterTableView.IsItemInserted == true)
                {
                    BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Changing_Reference_Document]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                    ViewState["ConfirmationPostBack_RefDocNo"] = true;
                    return;
                }
                else
                {
                    ViewState["ProperReference_GetDetail"] = false;
                    DataRow My_DataRow;
                    //if (Convert.ToInt16(cmbRefDocumentType.SelectedValue) == (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemRequest)
                    //{
                    //    BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                    //    ViewState["ConfirmationPostBack_RefDocNo"] = true;
                    //    return;
                    //}
                    //else
                    //{

                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Four, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemRequest, txtRefDocumentNo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocumentNo.ID, out My_DataRow,
                         objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginWarehouseID, 0, objLogin_Information.LoginReferenceID, (byte)BL_Common.Common.Enum_Common_Status.Authorize, txtRefDocumentNo.Text.Trim(), (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemRequest, BL_Common.Common.Enum_SituationID.Four);

                    hdfRefDocID.Value = My_DataRow["ID"].ToString();
                    hdfRefDocRefID.Value = My_DataRow["ReferenceID"].ToString();
                    txtRefDocumentNo.Text = My_DataRow["Transactionnumber"].ToString();
                    if ((My_DataRow["TransactionDate"]).ToString() == "" || Convert.ToDateTime(My_DataRow["TransactionDate"]) == objLogin_Information.NullDate)
                    {
                        txtReferenceDocumentDate.Text = "";
                    }
                    else
                    {
                        txtReferenceDocumentDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(My_DataRow["TransactionDate"]).ToShortDateString());
                    }

                    //}
                    ViewState["ImageButtonClicked"] = false;
                    //if ((ViewState["MM_TRequest_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TRequest_Detail_DataSet].Rows.Count != 0)
                    //{
                    //    BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                    //    ViewState["ConfirmationPostBack"] = true;
                    //    return;
                    //}
                    //else
                    //{
                    ViewState["RefDocType_Old"] = cmbRefDocumentType.SelectedValue;
                    ViewState["RefDocID_Old"] = hdfRefDocID.Value;
                    ViewState["RefDocRefID_Old"] = hdfRefDocRefID.Value;
                    ViewState["RefDocNo_Old"] = txtRefDocumentNo.Text;
                    ViewState["RefDocDate_Old"] = txtReferenceDocumentDate.Text;
                    ViewState["ConfirmationPostBack_RefDocNo"] = false;
                    //}
                    if (hdfRefDocID.Value != "" && hdfRefDocID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocumentNo);
                    }
                }
            }
            else
            {
                ajxmngr.Alert((ViewState["MM_TRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);



            if ((ViewState["MM_TRequest_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TRequest_Detail_DataSet].Rows.Count != 0)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_OU"] = true;
                return;
            }
            else
            {
                DataRow My_DataRow;

                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow);
                hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
                txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
                txtOrganizationUnit.Text = My_DataRow["Description"].ToString();
                hdfOUCalendarStartingDate.Value = My_DataRow["OUCalendarStartingDate"].ToString();

                ViewState["OrganizationUnitID"] = hdfOrganizationUnitID.Value;
                ViewState["OrganizationUnitCode"] = txtOrganizationUnitCode.Text;
                ViewState["OrganizationUnit"] = txtOrganizationUnit.Text;
                ViewState["OUCalendarStartingDate"] = hdfOUCalendarStartingDate.Value;

                if (hdfOrganizationUnitID.Value != "")// && cmbRequesttype.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(hdfSoftwareSubComponentIdentify.Value), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        Set_Numbering_System_ViewState();
                    }
                    else
                    {
                        cmbNumberingType.Items.Clear();
                        txtNumberingDescription.Text = "";

                    }
                    Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                }
                else
                {
                    cmbNumberingType.Items.Clear();
                    txtNumberingDescription.Text = "";
                    Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                }

                if (Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value) != 0)
                {
                    hdfRefDocID.Value = "";
                    hdfRefDocRefID.Value = "";
                    txtRefDocumentNo.Text = "";
                    txtReferenceDocumentDate.Text = "";
                    BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtRefDocumentNo.ID, (sender as Control).ID, true);
                }
            }
            ViewState["ConfirmationPostBack_OU"] = false;
            ViewState["ImageButtonClicked"] = false;
        }

        protected void txtSupplierCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            DataSet My_DataSet = new DataSet();

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_SupplierCode.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), (sender as TextBox).Text.ToString(), false, false, 0, 0, 0, 0, BL_Common.Common.Enum_SituationID.None);
          //  Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdInvoiceTCD_SupplierCode.ToString()), out My_DataRow);
               
            (varGridEditableItem[pconst_grdItemInformation_SupplierID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_SupplierCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_Supplier].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["SearchComponentButtonClicked"] = false;

            hdfSearchComponent.Value = "";
            if (((varGridEditableItem[pconst_grdItemInformation_SupplierID].Controls[0] as RadNumericTextBox).Text) != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Remark].Controls[0] as TextBox));

            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_SupplierCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Supplier].Controls[0] as TextBox));

                }
            }
        }

        protected void txtBranchCode_TextChanged(object sender, EventArgs e)
        {
            //BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            //objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            //DataRow My_DataRow;
            //DataSet My_DataSet = new DataSet();

            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_SupplierBranchCode.ToString()), out My_DataRow);
            //(varGridEditableItem[pconst_grdItemInformation_SupplierBranchID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            //(varGridEditableItem[pconst_grdItemInformation_SupplierBranchCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            //(varGridEditableItem[pconst_grdItemInformation_SupplierBranch].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            //ViewState["SearchComponentButtonClicked"] = false;

            //if (((varGridEditableItem[pconst_grdItemInformation_SupplierBranchID].Controls[0] as RadNumericTextBox).Text) != "")
            //{
            //    if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Remark1].Controls[0] as TextBox));
            //    }
            //    else
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
            //    }
            //}
            //else
            //{
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_SupplierBranchCode].Controls[0] as TextBox));
            //}
        }

        protected void cmbRequesttype_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (cmbRequesttype.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType && hdfOrganizationUnitID.Value != "")
            //{
            //    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(cmbRequesttype.SelectedValue), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, true, true);
            //    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            //    {
            //        Set_Numbering_System_ViewState();
            //    }
            //    if (cmbStatus.Text != "")
            //    {
            //        if (cmbNumberingType.SelectedValue == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingType.Manual).ToString())
            //        {
            //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseRequestNumber);
            //        }
            //        else
            //        {
            //            if (txtPurchaseRequestDate.Text == "")
            //            {
            //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseRequestDate);
            //            }
            //            else if (txtEntryDate.Text == "")
            //            {
            //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEntryDate);
            //            }
            //            else
            //            {
            //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
            //            }
            //        }
            //    }
            //    else
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
            //    }
            //    if (cmbNumberingType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            //    {
            //        if (cmbNumberingType.SelectedValue == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingType.Manual).ToString())
            //        {
            //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseRequestNumber);                        
            //        }
            //        else
            //        {
            //            if (txtPurchaseRequestDate.Text == "")
            //            {
            //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseRequestDate);
            //            }
            //            else if (txtEntryDate.Text == "")
            //            {
            //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEntryDate);
            //            }
            //            else
            //            {
            //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
            //            }
            //        }
            //    }
            //}
            //else
            //{
            //    cmbNumberingType.Items.Clear();
            //    txtNumberingDescription.Text = "";
            //}
        }

        protected void cmbNumberingType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbNumberingType.SelectedValue != "")
            {
                Set_Numbering_System_ViewState();
            }
        }

        #region Search_For_NumberingSystem
        protected void Search_For_NumberingSystem()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(hdfSoftwareSubComponentIdentify.Value), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
            if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                txtNumberingDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                Set_Numbering_System_ViewState();
            }
            else
            {
                cmbNumberingType.Items.Clear();
                txtNumberingDescription.Text = "";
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
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbNumberingType.ID, false);

                        if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                        {
                            Search_For_NumberingSystem();
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                        }
                        if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(Request.QueryString["SSCID"]), (ViewState["MM_TRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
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
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnGetDetail.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                Set_Grid_Value_From_DataSet(0, 0, 0, 0, 0, false, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                                txtOrganizationUnitCode_TextChanged(sender, e);

                            }
                            else
                            {
                                hdfOrganizationUnitID.Value = ViewState["OrganizationUnitID"].ToString();
                                txtOrganizationUnitCode.Text = ViewState["OrganizationUnitCode"].ToString();
                                txtOrganizationUnit.Text = ViewState["OrganizationUnit"].ToString();
                                hdfOUCalendarStartingDate.Value = ViewState["OUCalendarStartingDate"].ToString();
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
                                txtPurchaseRequestNumber.Text = ViewState["RequestTransactionNumber"].ToString();
                                ViewState["Search_From_TextChange"] = true;
                                btnSearch_Click(sender, e);
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["RequestTransactionNumber"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["RequestTransactionNumber"];
                                }
                            }
                            else
                            {
                                Clear_Page_Control(true);
                                Set_Operation_Button();
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["RequestTransactionNumber"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["RequestTransactionNumber"];
                                }
                            }
                            ViewState["RequestTransactionNumber"] = "";
                            ViewState["ConfirmationPostBack_Save"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbRefDocumentType.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                ViewState["ProperReference_GetDetail"] = false;

                                if (cmbRefDocumentType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                {
                                    if (txtRefDocumentNo.Text != "")
                                    {
                                        txtReferenceDocumentDate.Text = "";
                                        txtRefDocumentNo.Text = "";
                                        hdfRefDocID.Value = "";
                                        hdfRefDocRefID.Value = "";
                                        ViewState["RefDocID_Old"] = hdfRefDocID.Value;
                                        ViewState["RefDocRefID_Old"] = hdfRefDocRefID.Value;
                                        ViewState["RefDocNo_Old"] = txtRefDocumentNo.Text;
                                        ViewState["RefDocDate_Old"] = txtReferenceDocumentDate.Text;
                                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtRefDocumentNo.ID, false);

                                    }
                                    lblRefDocumentNo.Font.Bold = false;
                                    rqfvRefDocumentNo.Enabled = false;
                                    txtRefDocumentNo.ReadOnly = true;
                                    imgbtnRefDocumentNo.Enabled = false;
                                    rqfvRefDocNumber_GetDetail.Enabled = false;
                                }
                                else
                                {
                                    lblRefDocumentNo.Font.Bold = true;
                                    rqfvRefDocumentNo.Enabled = true;
                                    txtRefDocumentNo.ReadOnly = false;
                                    imgbtnRefDocumentNo.Enabled = true;
                                    rqfvRefDocNumber_GetDetail.Enabled = true;
                                }
                                ViewState["RefDocType_Old"] = cmbRefDocumentType.SelectedValue;
                                if (cmbRefDocumentType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                {
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocumentType);
                                }
                                else
                                {
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocumentNo);
                                }
                            }
                            else
                            {
                                cmbRefDocumentType.SelectedValue = ViewState["RefDocType_Old"].ToString();
                                //hdfRefDocID.Value = ViewState["RefDocID_Old"].ToString();
                                //hdfRefDocRefID.Value = ViewState["RefDocRefID_Old"].ToString();
                                //txtRefDocumentNo.Text = ViewState["RefDocNo_Old"].ToString();
                                //txtReferenceDocumentDate.Text = Convert.ToDateTime(ViewState["RefDocDate_Old"] == "" ? objLogin_Information.NullDate : Convert.ToDateTime(ViewState["RefDocDate_Old"]));

                                if (cmbRefDocumentType.SelectedValue == Convert.ToString((Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemRequest))))
                                {
                                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemRequest, txtRefDocumentNo, txtRefDocumentNo.ID, imgbtnRefDocumentNo.ID, "", 0, "");
                                    txtRefDocumentNo.ReadOnly = false;
                                    imgbtnRefDocumentNo.Enabled = true;
                                    lblRefDocumentNo.Font.Bold = true;
                                    rqfvRefDocumentNo.Enabled = true;
                                    rqfvRefDocNumber_GetDetail.Enabled = true;
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocumentNo);
                                }
                                else
                                {
                                    hdfRefDocID.Value = "";
                                    hdfRefDocRefID.Value = "";
                                    txtRefDocumentNo.Text = "";
                                    txtReferenceDocumentDate.Text = "";
                                    txtRefDocumentNo.ReadOnly = true;
                                    rqfvRefDocumentNo.Enabled = false;
                                    imgbtnRefDocumentNo.Enabled = false;
                                    lblRefDocumentNo.Font.Bold = false;
                                    rqfvRefDocNumber_GetDetail.Enabled = false;
                                    Set_Focus_To_Next_Control(cmbRefDocumentType);

                                }

                            }
                            ViewState["ConfirmationPostBack"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_RefDocNo"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtRefDocumentNo.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                ViewState["ProperReference_GetDetail"] = false;

                                DataRow My_DataRow; DataSet My_DataSet = new DataSet();
                                //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, Convert.ToInt16(cmbRefDocType.SelectedValue), txtRefDocNo.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNo.ID, out My_DataRow, Convert.ToInt32(hdfOrganizationUnitID.Value), Convert.ToInt32(hdfSaleOrganizationID.Value), objLogin_Information.LoginReferenceID, 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtRefDocNo.Text.Trim(), BL_Common.Common.Enum_SituationID.None);
                                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemRequest, txtRefDocumentNo.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocumentNo.ID, out My_DataRow,
                                objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginWarehouseID, 0, objLogin_Information.LoginReferenceID, (byte)BL_Common.Common.Enum_Common_Status.Authorize, txtRefDocumentNo.Text.Trim(), (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemRequest, BL_Common.Common.Enum_SituationID.None); hdfRefDocID.Value = My_DataRow["ID"].ToString();
                                hdfRefDocRefID.Value = My_DataRow["ReferenceID"].ToString();
                                txtRefDocumentNo.Text = My_DataRow["TransactionNumber"].ToString();
                                if (My_DataRow["TransactionDate"].ToString() != "")
                                {
                                    txtReferenceDocumentDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(My_DataRow["TransactionDate"].ToString()).ToShortDateString());
                                }
                                else
                                {
                                    txtReferenceDocumentDate.Text = "";
                                }
                                //ViewState["RefDocNo"] = txtRefDocumentNo.Text;
                                //ViewState["RefDocType_Old"] = cmbRefDocumentType.SelectedValue;
                                ViewState["RefDocID_Old"] = hdfRefDocID.Value;
                                ViewState["RefDocRefID_Old"] = hdfRefDocRefID.Value;
                                ViewState["RefDocNo_Old"] = txtRefDocumentNo.Text;
                                ViewState["RefDocDate_Old"] = txtReferenceDocumentDate.Text;
                            }
                            else
                            {
                                txtRefDocumentNo.Text = ViewState["RefDocNo_Old"].ToString();
                                hdfRefDocID.Value = ViewState["RefDocID_Old"].ToString();
                                hdfRefDocRefID.Value = ViewState["RefDocRefID_Old"].ToString();
                                txtReferenceDocumentDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(ViewState["RefDocDate_Old"].ToString() == "" ? objLogin_Information.NullDate : Convert.ToDateTime(ViewState["RefDocDate_Old"])).ToShortDateString());
                            }

                            if (txtRefDocumentNo.Text == "")
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocumentNo);
                            }
                            else
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                            }

                            ViewState["ConfirmationPostBack_RefDocNo"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                    }
                    break;

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, Convert.ToInt16(hdfSoftwareSubComponentIdentify.Value));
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
                                case (short)(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseRequest):
                                case (short)(BL_Common.Common.Enum_SoftwareSubComponent.MM_TSubContractRequest):
                                    {
                                        if (varSearchComponent[2].ToString() == txtPurchaseRequestNumber.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfPurchaseRequestID);
                                            varControlArrayList.Add(txtPurchaseRequestNumber);
                                            varControlArrayList.Add(txtPurchaseRequestDate);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                            if (hdfPurchaseRequestID.Value != "")
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                btnSearch_Click(sender, e);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseRequestNumber);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemRequest:
                                    {
                                        if (varSearchComponent[2].ToString() == txtRefDocumentNo.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfRefDocID);
                                            varControlArrayList.Add(hdfRefDocRefID);
                                            varControlArrayList.Add(txtRefDocumentNo);
                                            varControlArrayList.Add(txtReferenceDocumentDate);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                            //if ((ViewState["MM_TRequest_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TRequest_Detail_DataSet].Rows.Count != 0)
                                            //{
                                            //    BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                                            //    ViewState["ConfirmationPostBack"] = true;
                                            //    return;
                                            //}
                                            //else
                                            //{
                                            ViewState["RefDocType_Old"] = cmbRefDocumentType.SelectedValue;
                                            ViewState["RefDocID_Old"] = hdfRefDocID.Value;
                                            ViewState["RefDocRefID_Old"] = hdfRefDocRefID.Value;
                                            ViewState["RefDocNo_Old"] = txtRefDocumentNo.Text;
                                            ViewState["RefDocDate_Old"] = txtReferenceDocumentDate.Text;
                                            //}
                                            ViewState["ProperReference_GetDetail"] = false;
                                            if (hdfRefDocID.Value == "" || hdfRefDocRefID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocumentNo);
                                            }
                                            else
                                            {
                                                //ViewState["Set_Edit_Delete_Column"] = true;
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                                            }
                                        }
                                    }
                                    break;


                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype:
                                    {
                                        if (varSearchComponent[2].ToString() == txtShortclosereasontypecode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfShortclosereasonTypeID);
                                            varControlArrayList.Add(txtShortclosereasontypecode);
                                            varControlArrayList.Add(txtShortclosereasontype);

                                          //  BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                           
                                            if (hdfShortclosereasonTypeID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShortclosereasontypecode);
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
                                            varControlArrayList.Add(txtOrganizationUnit);
                                            varControlArrayList.Add(hdfOUCalendarStartingDate);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.None);
                                            if ((ViewState["MM_TRequest_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TRequest_Detail_DataSet].Rows.Count != 0)
                                            {
                                                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                                                ViewState["ConfirmationPostBack_OU"] = true;
                                                return;
                                            }
                                            else
                                            {
                                                ViewState["OrganizationUnitID"] = hdfOrganizationUnitID.Value;
                                                ViewState["OrganizationUnitCode"] = txtOrganizationUnitCode.Text;
                                                ViewState["OrganizationUnit"] = txtOrganizationUnit.Text;
                                                ViewState["OUCalendarStartingDate"] = hdfOUCalendarStartingDate.Value;

                                                if (hdfOrganizationUnitID.Value != "")// && cmbRequesttype.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                                {
                                                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(hdfSoftwareSubComponentIdentify.Value), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                                                    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                    {
                                                        Set_Numbering_System_ViewState();
                                                    }
                                                    else
                                                    {
                                                        cmbNumberingType.Items.Clear();
                                                        txtNumberingDescription.Text = "";

                                                    }
                                                    Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                                                }
                                                else
                                                {
                                                    cmbNumberingType.Items.Clear();
                                                    txtNumberingDescription.Text = "";
                                                    Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                                                }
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
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.Two);
                                                //ViewState["UOMDecimalAllowed"] = hdfUOMDecimalAllowd.Value;
                                                hdfSearchComponent.Value = "";

                                                if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_RequestedUnits].Controls[0] as TextBox));
                                                }
                                                else
                                                {
                                                    if (objLogin_Information.MultiLanguageSupported == true)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox));
                                                    }
                                                }
                                                //BL_Common.Grid_Common_Function.SetNumberFormat((e1.Item as GridEditableItem), ((e1.Item as GridEditableItem)[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_RequestedUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
                                                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, (e1.Item as GridEditableItem), ((e1.Item as GridEditableItem)[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_RequestedUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);

                                                //if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked == true)
                                                //{
                                                //    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_RequestedUnits].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 2;
                                                //    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_RequestedUnits].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = false;
                                                //}
                                                //else
                                                //{
                                                //    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_RequestedUnits].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 0;
                                                //    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_RequestedUnits].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = true;
                                                //}
                                            }

                                            Session["AccountDefinationInformationCommon"] = null;
                                        }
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
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_Item.Remove(pconst_grdItemInformation_Item.Length - 1)].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox);
                                                    varControlArrayList.Add(null);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                    hdfSearchComponent.Value = "";

                                                    //int varModuleDetailID, varModuleReferenceID;
                                                    //LinkButton lnkbtnAttribute = new LinkButton();
                                                    //if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text != "" && (((e1.Item as GridEditableItem)[pconst_grdItemInformation_ClassManagementID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ClassManagementID].Controls[0] as RadNumericTextBox).Text) != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                                    //{
                                                    //    varModuleDetailID = Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_RequestDetailID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_RequestDetailID].Controls[0] as RadNumericTextBox).Text);
                                                    //    varModuleReferenceID = Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReferenceID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReferenceID].Controls[0] as RadNumericTextBox).Text);

                                                    //    lnkbtnAttribute = (LinkButton)(e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemAttribute].FindControl("lnkbtnAttribute");
                                                    //    lnkbtnAttribute.Visible = true;
                                                    //    lnkbtnAttribute.Attributes.Add("onclick", "Open_MM_CommonItemAttributeWindow(" + (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(hdfSoftwareSubComponentIdentify.Value) + "," + ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ClassManagementID].Controls[0] as RadNumericTextBox).Text + "," + varModuleDetailID + "," + varModuleReferenceID + "," + ViewState["pconst_grdItemInformation_DetailSerialNo"].ToString() + ")");
                                                    //}
                                                    //else
                                                    //{
                                                    //    lnkbtnAttribute.Visible = false;
                                                    //}

                                                    //BL_Common.Grid_Common_Function.SetNumberFormat((e1.Item as GridEditableItem), ((e1.Item as GridEditableItem)[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_RequestedUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
                                                    BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, (e1.Item as GridEditableItem), ((e1.Item as GridEditableItem)[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_RequestedUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);

                                                    //if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked == true)
                                                    //{
                                                    //    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_RequestedUnits].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 2;
                                                    //    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_RequestedUnits].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = false;
                                                    //}
                                                    //else
                                                    //{
                                                    //    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_RequestedUnits].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 0;
                                                    //    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_RequestedUnits].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = true;
                                                    //}
                                                    if ((((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text) != "" && ((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text != "")
                                                    {

                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_RequestedUnits].Controls[0] as TextBox));
                                                        BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session, grdItemInformation, ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemCode].UniqueName].Controls[0] as TextBox).Text, ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).Text);

                                                    }
                                                    else if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text != "" && (((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text == ""))
                                                    {

                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox));
                                                            }
                                                        }
                                                        BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session, grdItemInformation, ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemCode].UniqueName].Controls[0] as TextBox).Text, ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).Text);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox));

                                                    }


                                                }
                                                Session["grdItemInformation_Row"] = null;
                                            }

                                        }

                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier:
                                    {
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdItemInformation.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdItemInformation_SupplierCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_SupplierID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_SupplierCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_Supplier].Controls[0] as TextBox);
                                                    varControlArrayList.Add(null);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_7, varSearchComponent.Length);
                                                    hdfSearchComponent.Value = "";
                                                    if ((((e1.Item as GridEditableItem)[pconst_grdItemInformation_SupplierID].Controls[0] as RadNumericTextBox).Text) != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Remark].Controls[0] as TextBox));

                                                    }
                                                    else
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {

                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_SupplierCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Supplier].Controls[0] as TextBox));

                                                        }
                                                    }
                                                }
                                                Session["grdItemInformation_Row"] = null;
                                            }

                                        }

                                    }
                                    break;


                            }
                        }
                        Session[BL_Common.Common.Const_Search_Component_Session] = null;
                        hdfSoftwareSubComponentID.Value = "";
                        break;
                    }
            }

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
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];

                    if (varGridSearchComponent[3] == HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()))
                    {
                        txtItem_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox), e);
                    }
                }
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        if (varGridSearchComponent[3] == HttpUtility.UrlEncode(pconst_grdItemInformation_SupplierCode.ToString()))
                        {
                            txtSupplierCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_SupplierCode].Controls[0] as TextBox), e);
                        }
                    }
                    else
                    {
                        if (varGridSearchComponent[3] == HttpUtility.UrlEncode(pconst_grdItemInformation_Supplier.ToString()))
                        {
                            txtSupplierCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_Supplier].Controls[0] as TextBox), e);
                        }
                    }
                }
                //if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info))
                //{
                //    ViewState["SearchComponentButtonClicked"] = true;
                //    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                //    if (objLogin_Information.MultiLanguageSupported == true)
                //    {
                //        if (varGridSearchComponent[3] == HttpUtility.UrlEncode(pconst_grdItemInformation_SupplierBranchCode.ToString()))
                //        {
                //            txtBranchCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_SupplierBranchCode].Controls[0] as TextBox), e);
                //        }
                //    }
                //    else
                //    {
                //        if (varGridSearchComponent[3] == HttpUtility.UrlEncode(pconst_grdItemInformation_SupplierBranch.ToString()))
                //        {
                //            txtBranchCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_SupplierBranch].Controls[0] as TextBox), e);
                //        }
                //    }
                //}

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        if (varGridSearchComponent[3] == HttpUtility.UrlEncode(pconst_grdItemInformation_UOMCode.ToString()))
                        {
                            txtUOM_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox), e);
                        }
                    }
                    else
                    {
                        if (varGridSearchComponent[3] == HttpUtility.UrlEncode(pconst_grdItemInformation_UOM.ToString()))
                        {
                            txtUOM_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox), e);
                        }
                    }
                }
            }

        }

        protected void txtPurchaseRequestNumber_TextChanged(object sender, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["ImageButtonClicked"]) == true)
            {
                DataRow My_DataRow = null;
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None,  (short)BL_Common.Common.Enum_SoftwareSubComponent_Functions.MM_Reference_QuickSearch, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, Convert.ToInt16(hdfSoftwareSubComponentIdentify.Value) , txtPurchaseRequestNumber.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPurchaseRequestNumber.ID, out My_DataRow, Convert.ToInt16(hdfSoftwareSubComponentIdentify.Value) , objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, txtPurchaseRequestNumber.Text.Trim(),objLogin_Information.NullDate, 0, 0, 0, 0, 0);
                //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None,  (short)BL_Common.Common.Enum_SoftwareSubComponent_Functions.QuickSearch, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TSupplierAdjustmentVoucher, txtAdjustmentVoucherNumber.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtAdjustmentVoucherNumber.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TSupplierAdjustmentVoucher, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginUserID, 0, 0, 0, 0, 0, txtAdjustmentVoucherNumber, 0, BL_Common.Common.Enum_SoftwareSubComponent_Functions.Self);
                if (Convert.ToInt16(hdfSoftwareSubComponentIdentify.Value) == (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseRequest)
                {
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseRequest, txtPurchaseRequestNumber.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPurchaseRequestNumber.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseRequest, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseRequest, 0, 0, 0, txtPurchaseRequestNumber.Text.Trim(), BL_Common.Common.Enum_SituationID.One);
                }
                else if (Convert.ToInt16(hdfSoftwareSubComponentIdentify.Value) == (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TSubContractRequest)
                {
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TSubContractRequest, txtPurchaseRequestNumber.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPurchaseRequestNumber.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.MM_TSubContractRequest, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TSubContractRequest, 0, 0, 0, txtPurchaseRequestNumber.Text, BL_Common.Common.Enum_SituationID.One);
                }
                ViewState["ImageButtonClicked"] = false;
                if (My_DataRow["TransactionNumber"].ToString() != "")
                {
                    txtPurchaseRequestNumber.Text = My_DataRow["TransactionNumber"].ToString();
                    ViewState["Search_From_TextChange"] = true;
                    btnSearch_Click(sender, e);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseRequestNumber);
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseRequestNumber);
            }
        }

        protected void imgbtnPurchaseRequestNumber_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPurchaseRequestNumber_TextChanged(sender, e);
        }

        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        //>>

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

        protected void calPurchaseRequestDate_SelectionChanged(object sender, EventArgs e)
        {
            pcePurchaseRequestDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, calPurchaseRequestDate.SelectedDate.ToShortDateString()));
            Set_Focus_To_Next_Control(txtPurchaseRequestDate);

        }

        protected void calEntryDate_SelectionChanged(object sender, EventArgs e)
        {
            pceEntryDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, calEntryDate.SelectedDate.ToShortDateString()));
            Set_Focus_To_Next_Control(txtEntryDate);
        }

        protected void calRequiredDate_SelectionChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem itm = (sender as Calendar).NamingContainer as GridEditableItem;
            PopupControlExtender pceRequiredDate = (PopupControlExtender)(sender as Calendar).Parent.FindControl("pceRequiredDate");
            pceRequiredDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (sender as Calendar).SelectedDate.ToShortDateString()));

            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (itm[pconst_grdItemInformation_Remark].Controls[0] as TextBox));

        }

       
        private void Set_Calendar_Property(object sender, DateTime varDate)
        {
            if ((sender as TextBox).ID == txtPurchaseRequestDate.ID)
            {
                calPurchaseRequestDate.VisibleDate = varDate;
                calPurchaseRequestDate.SelectedDate = varDate;
            }
            else if ((sender as TextBox).ID == txtEntryDate.ID)
            {
                calEntryDate.VisibleDate = varDate;
                calEntryDate.SelectedDate = varDate;
            }

        }

           
    }
}
