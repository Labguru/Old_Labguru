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
namespace DentaSoft.MaterialManagement
{
    public partial class pg_mm_TStockStatusConversion : System.Web.UI.Page
    {
        //*** Replace MM_TStockStatusConversionDetail With the your table name
        //*** Replace WS_MaterialManagement With Your Module Name
        //*** Add Form related Message In Table.

        #region Varibles_Declaration
        const byte pconstDataSet_Table_MM_TStockStatusConversion = 0;
        const byte pconstDataSet_Table_MM_TStockStatusConversionDetail = 0;
        //*** Changes required if module is different
        WS_DentaSoft.WS_MaterialManagement objWS_MaterialManagement;
        WS_DentaSoft.WS_Common objWS_Common;
        WS_DentaSoft.WS_Admin objWS_Admin;
        WS_DentaSoft.WS_Reports objWS_Report;
        int pvarDataSet_RowCounter;

        const string pconst_grdItemInformation_Edit = "Edit";
        const string pconst_grdItemInformation_Delete = "Delete";
        const string pconst_grdItemInformation_SerialNo = "SerialNo";
        const string pconst_grdItemInformation_StockStatusConversionDetailID = "StockStatusConversionDetailID";
        const string pconst_grdItemInformation_ReferenceID = "ReferenceID";
        const string pconst_grdItemInformation_StockStatusConversionID = "StockStatusConversionID";
        const string pconst_grdItemInformation_ItemID = "ItemID#";
        const string pconst_grdItemInformation_ItemCode = "ItemCode";
        const string pconst_grdItemInformation_Item = "Item";
        const string pconst_grdItemInformation_UOMID = "UOMID#";
        const string pconst_grdItemInformation_UOMCode = "UOMCode@";
        const string pconst_grdItemInformation_UOM = "UOM$";
        const string pconst_grdItemInformation_DecimalAllowed = "DecimalAllowed";
        const string pconst_grdItemInformation_StorageLocationID = "StorageLocationID#";
        const string pconst_grdItemInformation_StorageLocationCode = "StorageLocationCode@";
        const string pconst_grdItemInformation_StorageLocation = "StorageLocation";
        const string pconst_grdItemInformation_StorageSectionID = "StorageSectionID#";
        const string pconst_grdItemInformation_StorageSectionCode = "StorageSectionCode@";
        const string pconst_grdItemInformation_StorageSection = "StorageSection";
        const string pconst_grdItemInformation_StorageBinID = "StorageBinID";
        const string pconst_grdItemInformation_StorageBinCode = "StorageBinCode@";
        const string pconst_grdItemInformation_StorageBin = "StorageBin";
        const string pconst_grdItemInformation_StockTypeID = "StockTypeID#";
        const string pconst_grdItemInformation_StockType = "StockType";
        const string pconst_grdItemInformation_StockSubTypeID = "StockSubTypeID#";
        const string pconst_grdItemInformation_StockSubType = "StockSubType";
        const string pconst_grdItemInformation_FromStockConversionStatusID = "FromStockConversionStatusID#";
        const string pconst_grdItemInformation_FromStockConversionStatus = "FromStockConversionStatus";
        const string pconst_grdItemInformation_ToStockConversionStatusID = "ToStockConversionStatusID#";
        const string pconst_grdItemInformation_ToStockConversionStatus = "ToStockConversionStatus";
        const string pconst_grdItemInformation_RefDocUnits = "RefDocUnits";
        const string pconst_grdItemInformation_ConvertedUnits = "ConvertedUnits#";
        const string pconst_grdItemInformation_ReasonUserDefineTypeID = "ReasonUserDefineTypeID#";
        const string pconst_grdItemInformation_ReasonUserDefineTypeCode = "ReasonUserDefineTypeCode@";
        const string pconst_grdItemInformation_ReasonUserDefineType = "ReasonUserDefineType$";

        const string pconst_grdItemInformation_EmployeeID = "EmployeeID";
        const string pconst_grdItemInformation_EmployeeCode = "EmployeeCode@";
        const string pconst_grdItemInformation_Employee = "Employee$$";
        const string pconst_grdItemInformation_Remark = "Remark";
        const string pconst_grdItemInformation_Remark1 = "Remark1";
        //const string pconst_grdItemInformation_Language = "Language";
        //const string pconst_grdItemInformation_RefDocLineNo = "RefDocLineNo";
        const string pconst_grdItemInformation_ItemTypeID = "ItemTypeID";
        //const string pconst_grdItemInformation_StockIsManagedInStorageBin = "StockIsManagedInStorageBin";
        const string pconst_grdItemInformation_RefDocLineNo = "RefDocLineNo";
        const string pconst_grdItemInformation_Createdby = "Createdby";
        const string pconst_grdItemInformation_CreationDate = "CreationDate";
        const string pconst_grdItemInformation_ModifyBy = "ModifyBy";
        const string pconst_grdItemInformation_ModificationDate = "ModificationDate";
        const string pconst_grdItemInformation_StockIsManagedInStorageBin = "StockIsManagedInStorageBin";



        const int pconst_grdItemInformation_ColIndex_Edit = 0;
        const int pconst_grdItemInformation_ColIndex_Delete = 1;
        const int pconst_grdItemInformation_ColIndex_SerialNo = 2;
        const int pconst_grdItemInformation_ColIndex_StockStatusConversionDetailID = 3;
        const int pconst_grdItemInformation_ColIndex_ReferenceID = 4;
        const int pconst_grdItemInformation_ColIndex_StockStatusConversionID = 5;
        const int pconst_grdItemInformation_ColIndex_ItemID = 6;
        const int pconst_grdItemInformation_ColIndex_ItemCode = 7;
        const int pconst_grdItemInformation_ColIndex_Item = 8;
        const int pconst_grdItemInformation_ColIndex_UOMID = 9;
        const int pconst_grdItemInformation_ColIndex_UOMCode = 10;
        const int pconst_grdItemInformation_ColIndex_UOM = 11;
        const int pconst_grdItemInformation_ColIndex_DecimalAllowed = 12;
        const int pconst_grdItemInformation_ColIndex_StorageLocationID = 13;
        const int pconst_grdItemInformation_ColIndex_StorageLocationCode = 14;
        const int pconst_grdItemInformation_ColIndex_StorageLocation = 15;
        const int pconst_grdItemInformation_ColIndex_StorageSectionID = 16;
        const int pconst_grdItemInformation_ColIndex_StorageSectionCode = 17;
        const int pconst_grdItemInformation_ColIndex_StorageSection = 18;
        const int pconst_grdItemInformation_ColIndex_StorageBinID = 19;
        const int pconst_grdItemInformation_ColIndex_StorageBinCode = 20;
        const int pconst_grdItemInformation_ColIndex_StorageBin = 21;
        const int pconst_grdItemInformation_ColIndex_StockTypeID = 22;
        const int pconst_grdItemInformation_ColIndex_StockType = 23;
        const int pconst_grdItemInformation_ColIndex_StockSubTypeID = 24;
        const int pconst_grdItemInformation_ColIndex_StockSubType = 25;
        const int pconst_grdItemInformation_ColIndex_FromStockConversionStatusID = 26;
        const int pconst_grdItemInformation_ColIndex_FromStockConversionStatus = 27;
        const int pconst_grdItemInformation_ColIndex_ToStockConversionStatusID = 28;
        const int pconst_grdItemInformation_ColIndex_ToStockConversionStatus = 29;
        const int pconst_grdItemInformation_ColIndex_RefDocUnits = 30;
        const int pconst_grdItemInformation_ColIndex_ConvertedUnits = 31;
        const int pconst_grdItemInformation_ColIndex_ReasonUserDefineTypeID = 32;
        const int pconst_grdItemInformation_ColIndex_ReasonUserDefineTypeCode = 33;
        const int pconst_grdItemInformation_ColIndex_ReasonUserDefineType = 34;
        const int pconst_grdItemInformation_ColIndex_EmployeeID = 35;
        const int pconst_grdItemInformation_ColIndex_EmployeeCode = 36;
        const int pconst_grdItemInformation_ColIndex_Employee = 37;
        const int pconst_grdItemInformation_ColIndex_Remark = 38;
        const int pconst_grdItemInformation_ColIndex_Remark1 = 39;
        const int pconst_grdItemInformation_ColIndex_ItemTypeID = 40;
        const int pconst_grdItemInformation_ColIndex_StockIsManagedInStorageBin = 41;
        const int pconst_grdItemInformation_ColIndex_RefDocLineNo = 42;
        const int pconst_grdItemInformation_ColIndex_Createdby = 43;
        const int pconst_grdItemInformation_ColIndex_CreationDate = 44;
        const int pconst_grdItemInformation_ColIndex_ModifyBy = 45;
        const int pconst_grdItemInformation_ColIndex_ModificationDate = 46;
        const int pconst_grdItemInformation_ColIndex_RefDocSoftwareSubComponentID = 47;
        const int pconst_grdItemInformation_ColIndex_RefDocDetailID = 48;
        const int pconst_grdItemInformation_ColIndex_RefDocReferenceID = 49;
        const int pconst_grdItemInformation_ColIndex_BaseUOMUnits = 50;


        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvNumberingSystem.ErrorMessage = (Session["MM_TStockStatusConversion_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvStockStatusConversionNo.ErrorMessage = (Session["MM_TStockStatusConversion_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvStockStatusConversionDate.ErrorMessage = (Session["MM_TStockStatusConversion_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                rqfvEntryDate.ErrorMessage = (Session["MM_TStockStatusConversion_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                rqfvOrganizationUnitCode.ErrorMessage = (Session["MM_TStockStatusConversion_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvStatus.ErrorMessage = (Session["MM_TStockStatusConversion_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString();
                rqfvCompanyCode.ErrorMessage = (Session["MM_TStockStatusConversion_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven]["Description"].ToString();
                //rqfvWareHouseCode.ErrorMessage = (Session["MM_TStockStatusConversion_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvReferenceDocNo.ErrorMessage = (Session["MM_TStockStatusConversion_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyEight]["Description"].ToString();
                rqfvGetRefDocType.ErrorMessage = (Session["MM_TStockStatusConversion_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight]["Description"].ToString();
                rqfvGetRefDocNumber.ErrorMessage = (Session["MM_TStockStatusConversion_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirty]["Description"].ToString();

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
                BL_Common.Form_Common_Method.Set_Navigate_Button(((Session["MM_TStockStatusConversion_DataSet"] as DataSet) == null ? null : (Session["MM_TStockStatusConversion_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TStockStatusConversion]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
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
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["MM_TStockStatusConversion_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["MM_TStockStatusConversion_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton, true);
                Set_Navigate_Button();
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton, (Session["MM_TStockStatusConversion_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button enum_Operation_Button, object sender)
        {
            GridEditableItem varGridEditableItem = NamingContainer as GridEditableItem;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)Session["MM_TStockStatusConversion_Detail"];

            DateTime varEffectiveFrom;
            DateTime varEffectiveTo;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                varEffectiveFrom = Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text));
                varEffectiveTo = Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text));// == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)

                if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize ? true : false), false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["MM_TStockStatusConversion_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Form_Common_Method.TransactionDate_Validation(Session, ajxmngr, lblStockStatusConversionDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtStockStatusConversionDate.Text)), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToInt32(cmbNumberingSystem.SelectedValue), varEffectiveFrom, varEffectiveTo) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStockStatusConversionDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Form_Common_Method.EntryDate_Validation_New(Session, ajxmngr, lblEntryDate, lblStockStatusConversionDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEntryDate.Text)), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtStockStatusConversionDate.Text))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEntryDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }


                if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdItemInformation, false) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["MM_TStockStatusConversion_Detail"] as DataSet).Tables[0], pconst_grdItemInformation_ItemCode, pconst_grdItemInformation_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdItemInformation, (Session["MM_TStockStatusConversion_Detail"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdItemInformation_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdItemInformation_ColIndex_ItemID, pconst_grdItemInformation_ColIndex_StockTypeID, pconst_grdItemInformation_ColIndex_StockSubTypeID, pconst_grdItemInformation_ColIndex_StorageLocationID, pconst_grdItemInformation_ColIndex_StorageSectionID, pconst_grdItemInformation_ColIndex_StorageBinID) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                // in case when items come from ref doc
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_Delete]) == false)
                    {
                        if ((hdfOrganizationUnitID.Value != "" || hdfOrganizationUnitID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType) && (hdfWarehouseID.Value == "" || hdfWarehouseID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType))
                        {
                            if (Convert.ToInt32((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_StorageLocationID.Remove(pconst_grdItemInformation_StorageLocationID.Length - 1)])) == 0)
                            {
                                ajxmngr.Alert((Session["MM_TStockStatusConversion_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                                if (objLogin_Information.MultiLanguageSupported == true)
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_StorageLocationCode, true);
                                }
                                else
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_StorageLocation, true);
                                }

                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                        if ((hdfOrganizationUnitID.Value == "" || hdfOrganizationUnitID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType) && (hdfWarehouseID.Value != "" || hdfWarehouseID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType))
                        {
                            if (Convert.ToInt32((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_StorageSectionID.Remove(pconst_grdItemInformation_StorageSectionID.Length - 1)])) == 0)
                            {
                                ajxmngr.Alert((Session["MM_TStockStatusConversion_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                                if (objLogin_Information.MultiLanguageSupported == true)
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_StorageSectionCode, true);
                                }
                                else
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_StorageSection, true);
                                }

                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }

                        }

                        if (Convert.ToByte((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_StockTypeID.Remove(pconst_grdItemInformation_StockTypeID.Length - 1)])) == 0)
                        {
                            ajxmngr.Alert((Session["MM_TStockStatusConversion_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne]["Description"].ToString());
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                        //if (Convert.ToByte((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_StockSubTypeID.Remove(pconst_grdItemInformation_StockSubTypeID.Length - 1)])) == 0)
                        //{
                        //    ajxmngr.Alert((Session["MM_TStockStatusConversion_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString());
                        //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //}
                        if (Convert.ToByte((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_FromStockConversionStatusID.Remove(pconst_grdItemInformation_FromStockConversionStatusID.Length - 1)])) == 0)
                        {
                            ajxmngr.Alert((Session["MM_TStockStatusConversion_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                        if (Convert.ToByte((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_ToStockConversionStatusID.Remove(pconst_grdItemInformation_ToStockConversionStatusID.Length - 1)])) == 0)
                        {
                            ajxmngr.Alert((Session["MM_TStockStatusConversion_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                        if (Convert.ToDecimal((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_ConvertedUnits.Remove(pconst_grdItemInformation_ConvertedUnits.Length - 1)])) == 0)
                        {
                            ajxmngr.Alert((Session["MM_TStockStatusConversion_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySeven]["Description"].ToString());
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                    }
                }

                //>>



                /*Autorize  Validation for Grid */

                if ((cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize))) || (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize))
                {
                    if ((enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Save) || (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize))
                    {


                        objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                        objWS_Common = new WS_DentaSoft.WS_Common();

                        int varReturnValue = 0;
                        varReturnValue = objWS_MaterialManagement.MM_TStockStatusConversion_SavingValidations(Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value),
                            Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtStockStatusConversionDate.Text)), Convert.ToDateTime(txtRefDocDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtRefDocDate.Text))));

                        switch (varReturnValue)
                        {
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Warehouse:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Warehouse]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWareHouseCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Company:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Company]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Warehouse_Company_Unmapped_Or_Locked:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Warehouse_Company_Unmapped_Or_Locked]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWareHouseCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forty:
                                {
                                    ajxmngr.Alert((Session["MM_TStockStatusConversion_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forty]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStockStatusConversionDate);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }


                        }


                        int varOutputRowCounter = 0;
                        decimal varMinimumRate = 0;
                        decimal varMaximumRate = 0;

                        varReturnValue = objWS_Common.Saving_Validation(BL_Common.Common.Enum_GridType.EditDelete, BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockStatusConversion, SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TStockStatusConversionDetail], true, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtStockStatusConversionDate.Text)), 0, Convert.ToInt32(ViewState["ReferenceID"]), 0, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, 0, 0, 0, 0, 0, 0, 0, false, out varOutputRowCounter, out varMaximumRate, out varMinimumRate);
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

                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemLocked:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemLocked]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_ItemCode, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_OrgUnit:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_OrgUnit]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_ItemCode, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_Warehouse:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_Warehouse]["Description"].ToString());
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
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_UOMCode, true);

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
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_UOMCode, true);

                                    }
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }

                            //case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Storage_Location:
                            //    {
                            //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Storage_Location]["Description"].ToString());
                            //        if (objLogin_Information.MultiLanguageSupported == true)
                            //        {
                            //            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_StorageLocationCode, true);
                            //        }
                            //        else
                            //        {
                            //            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_StorageLocation, true);
                            //        }

                            //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            //    }

                            //case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Storage_Section:
                            //    {
                            //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Storage_Section]["Description"].ToString());
                            //        if (objLogin_Information.MultiLanguageSupported == true)
                            //        {
                            //            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_StorageSectionCode, true);
                            //        }
                            //        else
                            //        {
                            //            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_StorageSection, true);
                            //        }

                            //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            //    }


                            //case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Storage_Bin:
                            //    {
                            //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Storage_Bin]["Description"].ToString());
                            //        if (objLogin_Information.MultiLanguageSupported == true)
                            //        {
                            //            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_StorageBinCode, true);
                            //        }
                            //        else
                            //        {
                            //            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_StorageBin, true);
                            //        }
                            //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            //    }



                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen:
                                {
                                    ajxmngr.Alert((Session["MM_TStockStatusConversion_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString());

                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_FromStockConversionStatusID, true);

                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }

                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NotAllow_NegativeStock:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NotAllow_NegativeStock]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_ConvertedUnits, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }

                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix:
                                {
                                    ajxmngr.Alert((Session["MM_TStockStatusConversion_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix]["Description"].ToString());

                                    if (objLogin_Information.MultiLanguageSupported == true)
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_ReasonUserDefineTypeCode, true);
                                    }
                                    else
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_ReasonUserDefineType, true);
                                    }
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }

                        }

                    }

                }

                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {

            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information
            (
                int varStockStatusConversionID,
                int varReferenceID,
                bool varFromPageLoad
            )
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdItemInformation);
                    Session["MM_TStockStatusConversion_Detail"] = SQL_MyDataSet_Detail_Information;
                    Session["MM_TStockStatusConversion_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else
                {
                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_MaterialManagement.MM_TStockStatusConversion_Search_Detail_Information(Convert.ToInt16(Request.QueryString["SSCID"]), 0, varReferenceID, varStockStatusConversionID, Convert.ToInt16(cmbRefDocType.SelectedValue),
                    Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value), Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value)
                    );

                    Session["MM_TStockStatusConversion_Detail"] = SQL_MyDataSet_Detail_Information;
                    Session["MM_TStockStatusConversion_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                    BL_Common.Grid_Common_Function.Set_Serial_Number((Session["MM_TStockStatusConversion_Detail"] as DataSet).Tables[pconstDataSet_Table_MM_TStockStatusConversion], pconst_grdItemInformation_Edit, pconst_grdItemInformation_Delete, pconst_grdItemInformation_SerialNo);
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

        private void Set_Grid_Value_From_DataSet
           (
              int varStockStatusConversionID,
              int varReferenceID,
              bool varFromPageLoad
           )
        {
            try
            {
                if (Search_Detail_Information(varStockStatusConversionID, varReferenceID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdItemInformation.DataSource = (DataSet)Session["MM_TStockStatusConversion_Detail"];
                    grdItemInformation.DataBind();
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                Sql_MyDataSet = (Session["MM_TStockStatusConversion_DataSet"] as DataSet);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                ViewState["StockStatusConversionID"] = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockStatusConversion].Rows[pvarDataSet_RowCounter]["StockStatusConversionID"];
                ViewState["ReferenceID"] = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockStatusConversion].Rows[pvarDataSet_RowCounter]["ReferenceID"];

                hdfCompanyID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockStatusConversion].Rows[pvarDataSet_RowCounter]["CompanyID"].ToString();
                txtCompanyCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockStatusConversion].Rows[pvarDataSet_RowCounter]["CompanyCode"].ToString();
                txtCompany.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockStatusConversion].Rows[pvarDataSet_RowCounter]["Company"].ToString();
                txtCompanyCode.ReadOnly = true;
                imgbtnCompanyCode.Enabled = false;


                hdfOrganizationUnitID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockStatusConversion].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                txtOrganizationUnitCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockStatusConversion].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"].ToString();
                txtOrganizationUnit.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockStatusConversion].Rows[pvarDataSet_RowCounter]["OrganizationUnit"].ToString();
                hdfOUCalendarStartingDate.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockStatusConversion].Rows[pvarDataSet_RowCounter]["OUCalendarStartingDate"].ToString();
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnit.Enabled = false;
                hdfWarehouseID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockStatusConversion].Rows[pvarDataSet_RowCounter]["WarehouseID"].ToString();
                txtWareHouseCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockStatusConversion].Rows[pvarDataSet_RowCounter]["WarehouseCode"].ToString();
                txtWareHouse.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockStatusConversion].Rows[pvarDataSet_RowCounter]["Warehouse"].ToString();
                hdfWarehouseCalendarStartingDate.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockStatusConversion].Rows[pvarDataSet_RowCounter]["WareHousecalendarStartingDate"].ToString();
                hdfWarehouseCalendarStartingDate.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockStatusConversion].Rows[pvarDataSet_RowCounter]["WareHousecalendarStartingDate"].ToString();
                txtWareHouseCode.ReadOnly = true;
                imgbtnWareHouseCode.Enabled = false;

                if (hdfWarehouseID.Value != "" && hdfWarehouseID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    rqfvOrganizationUnitCode.Enabled = false;
                    lblOrganizationUnit.Font.Bold = false;
                    lblWareHouse.Font.Bold = true;

                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockStatusConversion_Warehouse, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, true, true);
                }
                else if (hdfOrganizationUnitID.Value != "" && hdfOrganizationUnitID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    lblWareHouse.Font.Bold = false;
                    rqfvOrganizationUnitCode.Enabled = true;
                    lblOrganizationUnit.Font.Bold = true;

                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_Stock_Status_Conversion_OU, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                }



                ViewState["StockTypeID"] = 1;

                cmbNumberingSystem.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockStatusConversion].Rows[pvarDataSet_RowCounter]["NumberingsystemID"].ToString();
                txtNumberingSystem.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockStatusConversion].Rows[pvarDataSet_RowCounter]["Numberingsystem"].ToString();
                cmbNumberingSystem.Enabled = false;
                Set_Numbering_System_ViewState();

                txtStockStatusConversionNo.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockStatusConversion].Rows[pvarDataSet_RowCounter]["Transactionnumber"].ToString();
                txtStockStatusConversionDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockStatusConversion].Rows[pvarDataSet_RowCounter]["TransactionDate"]).ToShortDateString());

                Set_Calendar_Property(txtStockStatusConversionDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockStatusConversion].Rows[pvarDataSet_RowCounter]["TransactionDate"]));

                txtReferenceEntryNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockStatusConversion].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"].ToString();
                cmbStatus.SelectedValue = (Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockStatusConversion].Rows[pvarDataSet_RowCounter]["StatusID"]).ToString();
                ViewState["StatusID"] = Convert.ToByte(cmbStatus.SelectedValue);

                txtEntryDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockStatusConversion].Rows[pvarDataSet_RowCounter]["EntryDate"]).ToShortDateString());
                Set_Calendar_Property(txtEntryDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockStatusConversion].Rows[pvarDataSet_RowCounter]["EntryDate"]));

                txtRemark.Text = (Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockStatusConversion].Rows[pvarDataSet_RowCounter]["Remark"]).ToString();

                cmbRefDocType.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockStatusConversion].Rows[pvarDataSet_RowCounter]["RefDocSoftwareSubComponentID"].ToString();
                hdfRefDocID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockStatusConversion].Rows[pvarDataSet_RowCounter]["RefDocID"].ToString();
                hdfRefDocReferenceID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockStatusConversion].Rows[pvarDataSet_RowCounter]["RefDocReferenceID"].ToString();
                txtReferenceDocNo.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockStatusConversion].Rows[pvarDataSet_RowCounter]["RefDocNo"].ToString();

                if (Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockStatusConversion].Rows[pvarDataSet_RowCounter]["RefDocDate"].ToString() == "")
                {
                    txtRefDocDate.Text = "";
                }
                else
                {
                    txtRefDocDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockStatusConversion].Rows[pvarDataSet_RowCounter]["RefDocDate"]).ToShortDateString());
                }
                ViewState["Remember_RefDocNo"] = txtReferenceDocNo.Text;
                ViewState["Remember_RefDocType"] = cmbRefDocType.SelectedValue;
                ViewState["RecordToBeDeleted"] = false;
                Set_Control_Status_Wise();
                ActivateRelatedButtons();
                if (hdfOrganizationUnitID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    SetGridColumn(true, false);
                }
                else if (hdfWarehouseID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    SetGridColumn(false, true);
                }
                else
                {
                    SetGridColumn(false, false);
                }
                ViewState["Set_Edit_Delete_Column"] = true;
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["StockStatusConversionID"]), Convert.ToInt32(ViewState["ReferenceID"]), false);
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockStatusConversion)] = null;

                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockStatusConversion].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockStatusConversion].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockStatusConversion].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockStatusConversion].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());
                lblAuthorizedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockStatusConversion].Rows[pvarDataSet_RowCounter]["AuthorizedBy"].ToString();
                lblAuthorizationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockStatusConversion].Rows[pvarDataSet_RowCounter]["AuthorizationDate"].ToString());

                txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockStatusConversion].Rows.Count.ToString());

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStockStatusConversionNo);

                Sql_MyDataSet = null;
            }
            catch (Exception ex)
            {
                Sql_MyDataSet = null;
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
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
                Sql_MyDataSet = (Session["MM_TStockStatusConversion_DataSet"] as DataSet);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                //*** Screen wise changes
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockStatusConversion].Rows[pvarDataSet_RowCounter]["NumberingsystemID"] = Convert.ToInt32(cmbNumberingSystem.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockStatusConversion].Rows[pvarDataSet_RowCounter]["Numberingsystem"] = txtNumberingSystem.Text.Trim();
                if ((bool)ViewState["AutomaticNumberingSystem"] == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockStatusConversion].Rows[pvarDataSet_RowCounter]["Transactionnumber"] = txtStockStatusConversionNo.Text.Trim();

                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockStatusConversion].Rows[pvarDataSet_RowCounter]["Transactiondate"] = txtStockStatusConversionDate.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockStatusConversion].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"] = txtReferenceEntryNumber.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockStatusConversion].Rows[pvarDataSet_RowCounter]["EntryDate"] = txtEntryDate.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockStatusConversion].Rows[pvarDataSet_RowCounter]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockStatusConversion].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemark.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockStatusConversion].Rows[pvarDataSet_RowCounter]["CompanyID"] = hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockStatusConversion].Rows[pvarDataSet_RowCounter]["CompanyCode"] = txtCompanyCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockStatusConversion].Rows[pvarDataSet_RowCounter]["Company"] = txtCompany.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockStatusConversion].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"] = hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockStatusConversion].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"] = txtOrganizationUnitCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockStatusConversion].Rows[pvarDataSet_RowCounter]["OrganizationUnit"] = txtOrganizationUnit.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockStatusConversion].Rows[pvarDataSet_RowCounter]["OUCalendarStartingDate"] = hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate.ToString() : hdfOUCalendarStartingDate.Value;

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockStatusConversion].Rows[pvarDataSet_RowCounter]["WarehouseID"] = hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockStatusConversion].Rows[pvarDataSet_RowCounter]["WarehouseCode"] = txtWareHouseCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockStatusConversion].Rows[pvarDataSet_RowCounter]["Warehouse"] = txtWareHouse.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockStatusConversion].Rows[pvarDataSet_RowCounter]["WareHousecalendarStartingDate"] = hdfWarehouseCalendarStartingDate.Value == "" ? objLogin_Information.NullDate.ToString() : hdfWarehouseCalendarStartingDate.Value;

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockStatusConversion].Rows[pvarDataSet_RowCounter]["RefDocSoftwareSubComponentID"] = cmbRefDocType.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockStatusConversion].Rows[pvarDataSet_RowCounter]["RefDocID"] = hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockStatusConversion].Rows[pvarDataSet_RowCounter]["RefDocReferenceID"] = hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockStatusConversion].Rows[pvarDataSet_RowCounter]["RefDocNo"] = txtReferenceDocNo.Text.Trim();

                if (Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockStatusConversion].Rows[pvarDataSet_RowCounter]["RefDocDate"].ToString() == "")
                {
                    txtRefDocDate.Text = null;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockStatusConversion].Rows[pvarDataSet_RowCounter]["RefDocDate"] = txtRefDocDate.Text;
                }



                Sql_MyDataSet.AcceptChanges();
                Session["MM_TStockStatusConversion_DataSet"] = Sql_MyDataSet;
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

        #region Clear_Page_Control

        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes

                ViewState["StockStatusConversionID"] = 0;
                ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;
                ViewState["StockTypeID"] = 0;
                ViewState["RecordToBeDeleted"] = false;
                hdfOrganizationUnitID.Value = "";
                txtOrganizationUnitCode.Text = "";
                txtOrganizationUnit.Text = "";
                hdfOUCalendarStartingDate.Value = "";
                txtOrganizationUnitCode.ReadOnly = false;
                imgbtnOrganizationUnit.Enabled = true;



                hdfWarehouseID.Value = "";
                txtWareHouseCode.Text = "";
                txtWareHouse.Text = "";
                hdfStockIsManagedInSubDivision.Value = "";
                hdfWarehouseCalendarStartingDate.Value = "";
                txtWareHouseCode.ReadOnly = false;
                imgbtnWareHouseCode.Enabled = true;
                btnGetDetail.Enabled = true;
                txtCompanyCode.Text = "";
                txtCompany.Text = "";
                hdfCompanyID.Value = "";
                txtCompanyCode.ReadOnly = false;
                imgbtnCompanyCode.Enabled = true;
                cmbRefDocType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbNumberingSystem.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtNumberingSystem.Text = "";
                cmbNumberingSystem.Enabled = true;
                lblWareHouse.Font.Bold = true;
                lblOrganizationUnit.Font.Bold = true;
                lblReferenceDocNo.Font.Bold = false;
                rqfvReferenceDocNo.Enabled = false;
                ViewState["UpdateReferenceDate"] = false;
                lblStockStatusConversionNo.Font.Bold = true;
                lblStockStatusConversionNo.Font.Italic = true;
                rqfvStockStatusConversionNo.Enabled = true;

                txtStockStatusConversionNo.Text = "";
                txtStockStatusConversionDate.Text = null;
                txtEntryDate.Text = null;
                cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtReferenceEntryNumber.Text = "";
                txtRemark.Text = "";
                cmbRefDocType.Text = "";
                hdfRefDocID.Value = "";
                hdfRefDocReferenceID.Value = "";
                txtReferenceDocNo.Text = "";
                txtRefDocDate.Text = null;
                ViewState["Remember_RefDocNo"] = "";
                ViewState["Remember_RefDocType"] = "";
                ViewState["Search_From_TextChange"] = false;
                ViewState["Set_Edit_Delete_Column"] = true;
                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Set_Control_Value_AsPerLoginRoleType();
                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Default_Value_In_Controls();
                    Set_Control_Value_AsPerLoginRoleType();
                    //cmbNumberingSystem.SelectedValue = (BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual).ToString();
                }
                ActivateRelatedButtons();
                Set_Control_Status_Wise();

                Set_Calendar_Property(txtStockStatusConversionDate, objLogin_Information.ServerDate);
                Set_Calendar_Property(txtEntryDate, objLogin_Information.ServerDate);

                SetGridColumn(false, false);
                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";
                lblAuthorizedBy.Text = "";
                lblAuthorizationDate.Text = "";

                lblRecord.Text = "";
                txtRecord.Text = "";
                //lblRecord_Top.Text = "";
                //txtRecord_Top.Text = "";

                (Session["MM_TStockStatusConversion_Detail_Original"] as DataSet).Tables[0].Rows.Clear();
                (Session["MM_TStockStatusConversion_Detail"] as DataSet).Tables[0].Rows.Clear();
                grdItemInformation.DataSource = (Session["MM_TStockStatusConversion_Detail"] as DataSet).Tables[0];
                grdItemInformation.DataBind();

                BL_Common.Grid_Common_Function.Clear_Grid(grdItemInformation);
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockStatusConversion)] = null;

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                Session["MM_TStockStatusConversion_DataAdapter"] = null;
                Session["MM_TStockStatusConversion_DataSet"] = null;
                hdfSearchComponent.Value = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);


            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        protected void Set_Default_Value_In_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            txtStockStatusConversionDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate).ToShortDateString());
            txtEntryDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate).ToShortDateString());

            Set_Calendar_Property(txtStockStatusConversionDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));
            Set_Calendar_Property(txtEntryDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));

            cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status); ViewState["StatusID"] = 0;
            //cmbRefDocType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockStatusConversion, BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt);
            //lblReferenceDocNo.Font.Bold = true;

            //txtReferenceDocNo.ReadOnly = false;
            ViewState["StatusID"] = cmbStatus.SelectedValue;
        }

        protected void Set_Control_Value_AsPerLoginRoleType()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User))
            {
                hdfCompanyID.Value = objLogin_Information.LoginCompanyID.ToString();
                txtCompanyCode.Text = objLogin_Information.LoginCompanyCode.ToString();
                txtCompany.Text = objLogin_Information.LoginCompany.ToString();
                txtCompanyCode.ReadOnly = true;
                imgbtnCompanyCode.Enabled = false;

                if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_Stock_Status_Conversion_OU))
                {
                    lblWareHouse.Font.Bold = false;
                    txtWareHouseCode.ReadOnly = true;
                    imgbtnWareHouseCode.Enabled = false;
                }
                else if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockStatusConversion_Warehouse))
                {
                    lblOrganizationUnit.Font.Bold = false;
                    txtOrganizationUnitCode.ReadOnly = true;
                    imgbtnOrganizationUnit.Enabled = false;
                }

                rqfvOrganizationUnitCode.Enabled = true;
                SetGridColumn(false, false);

                //if (hdfCompanyID.Value != "")
                //{
                //    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockStatusConversion, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value), 0, 0, 0, 0, true, true);
                //    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                //    {
                //        txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                //        Set_Numbering_System_ViewState();
                //    }
                //    else
                //    {
                //        cmbNumberingSystem.Items.Clear();
                //        txtNumberingSystem.Text = "";
                //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                //    }

                //}
                //else
                //{
                //    cmbNumberingSystem.Items.Clear();
                //    txtNumberingSystem.Text = "";
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                //}

            }
            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                hdfCompanyID.Value = objLogin_Information.LoginCompanyID.ToString();
                txtCompanyCode.Text = objLogin_Information.LoginCompanyCode.ToString();
                txtCompany.Text = objLogin_Information.LoginCompany.ToString();

                txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                txtOrganizationUnit.Text = objLogin_Information.LoginOrganizationUnit;
                hdfOrganizationUnitID.Value = objLogin_Information.LoginOrganizationUnitID.ToString();
                hdfOUCalendarStartingDate.Value = objLogin_Information.LoginOUCalenderStartingDate.ToString();

                lblOrganizationUnit.Font.Bold = true;
                lblWareHouse.Font.Bold = false;
                txtCompanyCode.ReadOnly = true;
                imgbtnCompanyCode.Enabled = false;
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnit.Enabled = false;
                txtWareHouseCode.ReadOnly = true;
                imgbtnWareHouseCode.Enabled = false;
                if (hdfCompanyID.Value != "")
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_Stock_Status_Conversion_OU, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                        Set_Numbering_System_ViewState();

                    }
                    else
                    {
                        cmbNumberingSystem.Items.Clear();
                        txtNumberingSystem.Text = "";
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                    }

                }
                else
                {
                    cmbNumberingSystem.Items.Clear();
                    txtNumberingSystem.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                }
                SetGridColumn(true, false);
                Set_Numbering_System_ViewState();

            }
            else if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Warehouse_User))
            {
                //hdfWarehouseID.Value = objLogin_Information.LoginWarehouseID.ToString();
                //txtWareHouseCode.Text = objLogin_Information.LoginWarehouseCode;
                //txtWareHouse.Text = objLogin_Information.LoginWarehouse;
                //hdfWarehouseCalendarStartingDate.Value = objLogin_Information.LoginWHCalenderStartingDate.ToString();
                //hdfStockIsManagedInSubDivision.Value = objLogin_Information.LoginWareHouseStockManagedInStorageSection.ToString();
                lblOrganizationUnit.Font.Bold = false;
                lblWareHouse.Font.Bold = true;
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnit.Enabled = false;
                rqfvOrganizationUnitCode.Enabled = false;
                txtWareHouseCode.ReadOnly = true;
                imgbtnWareHouseCode.Enabled = false;
                txtOrganizationUnitCode.Attributes.Remove("onkeydown");
                txtWareHouseCode.Attributes.Remove("onkeydown");
                txtCompanyCode.ReadOnly = false;
                imgbtnCompanyCode.Enabled = true;
                SetGridColumn(false, true);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                hdfCompanyID.Value = "";
                txtCompanyCode.Text = "";
                txtCompany.Text = "";
                cmbNumberingSystem.Items.Clear();
                txtNumberingSystem.Text = "";

                if (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) != 0)
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockStatusConversion_Warehouse, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, true, true);
                    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                        Set_Numbering_System_ViewState();
                    }
                    else
                    {
                        cmbNumberingSystem.Items.Clear();
                        txtNumberingSystem.Text = "";
                    }
                }

            }
        }

        #region Set_Numbering_System_ViewState

        private void Set_Numbering_System_ViewState()
        {
            if (cmbNumberingSystem.Items.Count != Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType))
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
                    lblStockStatusConversionNo.Font.Bold = true;
                    lblStockStatusConversionNo.Font.Italic = true;
                    rqfvStockStatusConversionNo.Enabled = true;
                    Set_Focus_To_Next_Control(cmbNumberingSystem);
                }
                else
                {
                    hdfEffectiveFrom.Value = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text;
                    hdfEffectiveTo.Value = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text;
                    ViewState["AutomaticNumberingSystem"] = true;
                    lblStockStatusConversionNo.Font.Bold = false;
                    lblStockStatusConversionNo.Font.Italic = false;
                    rqfvStockStatusConversionNo.Enabled = false;
                    Set_Focus_To_Next_Control(cmbNumberingSystem);
                }
            }
        }

        #endregion

        #region Activate_Related_Buttons

        private void ActivateRelatedButtons()
        {

            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                lnkbtnUploadDocument.Enabled = true;
                lnkbtnUploadDocument.Attributes.Add("OnClick", "Open_ScanDocument('" + Convert.ToInt32(ViewState["StockStatusConversionID"]) + "','" + Convert.ToInt32(ViewState["ReferenceID"]) + "'," + (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockStatusConversion + "," + 0 + ")");
            }
            else
            {
                lnkbtnUploadDocument.Enabled = false;
                lnkbtnUploadDocument.Attributes.Remove("OnClick");
            }
        }
        #endregion

        //protected void Set_MultiLanguage_Attribute()
        //{
        //    btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockStatusConversion) + ",'" + ViewState["StockStatusConversionID"].ToString() + "','" + ViewState["ReferenceID"] + "',0,true,0)");
        //}

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Material_Management) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockStatusConversion) + ",'" + ViewState["StockStatusConversionID"].ToString() + "','" + ViewState["ReferenceID"] + "',0,true,0)", true);
        }

        #region Search_ReceiptType()

        private void Search_ReceiptType()
        {
            objWS_Admin = new WS_DentaSoft.WS_Admin();
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
           // BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //SearchResult = objWS_Admin.Admin_UserDefineCode_QuickSearch(0, BL_Common.Common.Enum_SoftwareSubComponent.SundryReceiptType, "", true, true, Convert.ToByte(BL_Common.Common.Enum_SituationID.One), out  SQL_MyDataAdapter, out Sql_MyDataSet);
            //if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            //{
            //    ViewState["ReasonID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockStatusConversion].Rows[pvarDataSet_RowCounter]["UserDefineTypeID"].ToString();
            //    ViewState["ReasonCode"] = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockStatusConversion].Rows[pvarDataSet_RowCounter]["Code"].ToString();
            //    ViewState["Reason"] = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockStatusConversion].Rows[pvarDataSet_RowCounter]["Description"].ToString();
            //}
            //else
            //{
            //    ViewState["ReasonID"] = "";
            //    ViewState["ReasonCode"] = "";
            //    ViewState["Reason"] = "";
            //}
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
                    SQL_MyScreenInitialInformation_DataSet = objWS_MaterialManagement.Get_Screen_Initial_Information((BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt32(Request.QueryString["SSCID"]));
                    Session["MM_TStockStatusConversion_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmStockStatusConversion);

                    // BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockStatusConversion, hlnkHelp);
                    Set_Validator_Error_Message();
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["StockStatusConversionID"] = 0;
                    ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;
                    ViewState["StockTypeID"] = 0;
                    ViewState["UpdateReferenceDate"] = false;
                    ViewState["Set_Edit_Delete_Column"] = false;
                    ViewState["ImageButtonClicked"] = false;
                    ViewState["Remember_RefDocNo"] = "";
                    ViewState["Remember_RefDocType"] = "";
                    ViewState["RecordToBeDeleted"] = false;

                    Set_Default_Value_In_Controls();
                    Set_Control_Value_AsPerLoginRoleType();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    ActivateRelatedButtons();
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["StockStatusConversionID"]), Convert.ToInt32(ViewState["ReferenceID"]), true);
                    Fill_Combo();


                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdItemInformation, null);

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
                        txtStockStatusConversionNo.Text = Request["TransactionNumber"].ToString();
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
                    objLogin_Information = null;
                }



            }
        }

        #region Insert_Record

        private int Insert_Record(bool varFromAuthorized, out int varStockStatusConversionID, out int varStockStatusConversionReferenceID, out string varStockStatusConversionTransactionNumber)
        {
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            varStockStatusConversionTransactionNumber = "";
            varStockStatusConversionID = 0;
            varStockStatusConversionReferenceID = 0;
            int varError_Number = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                varError_Number = objWS_MaterialManagement.MM_TStockStatusConversion_Insert(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockStatusConversion, Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(cmbNumberingSystem.SelectedValue),
                      txtStockStatusConversionNo.Text.Trim(), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtStockStatusConversionDate.Text)),
                      txtReferenceEntryNumber.Text.Trim(), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEntryDate.Text)),
                      Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue), Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value), Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value),
                       txtRemark.Text.Trim(),
                       (bool)ViewState["AutomaticNumberingSystem"], varFromAuthorized, (Session["MM_TStockStatusConversion_Detail"] as DataSet), ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockStatusConversion)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockStatusConversion)] as DataSet).Copy()), out varStockStatusConversionTransactionNumber, out varStockStatusConversionID, out varStockStatusConversionReferenceID);



                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }

                    ViewState["FromAuthorized"] = varFromAuthorized;
                    ViewState["StockStatusConversionNo"] = varStockStatusConversionTransactionNumber;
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
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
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
            int varError_Number = 0;
            DataSet Sql_MyDataSet = new DataSet();
            Sql_MyDataSet = (Session["MM_TStockStatusConversion_DataSet"] as DataSet);
            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                varError_Number = objWS_MaterialManagement.MM_TStockStatusConversion_Update(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockStatusConversion, Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockStatusConversion].Rows[pvarDataSet_RowCounter]["StockStatusConversionID"]), Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockStatusConversion].Rows[pvarDataSet_RowCounter]["ReferenceID"]), txtStockStatusConversionNo.Text.Trim(), Convert.ToDateTime(txtStockStatusConversionDate.Text == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtStockStatusConversionDate.Text))), txtReferenceEntryNumber.Text.Trim(), Convert.ToDateTime(txtEntryDate.Text == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEntryDate.Text))),
                (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? "" : cmbRefDocType.SelectedValue), Convert.ToInt32(hdfRefDocID.Value), Convert.ToInt32(hdfRefDocReferenceID.Value),
                 txtRemark.Text.Trim(), (bool)ViewState["AutomaticNumberingSystem"], Convert.ToBoolean(ViewState["RecordToBeDeleted"]), varFromAuthorized, (Session["MM_TStockStatusConversion_Detail"] as DataSet), ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockStatusConversion)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockStatusConversion)] as DataSet).Copy()));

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
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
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
            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockStatusConversion), Convert.ToInt32(ViewState["StockStatusConversionID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled), 0, false, 0, null, null) == 0)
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


        protected void btnPrint_Click(object sender, EventArgs e)
        {
            objWS_Report = new WS_DentaSoft.WS_Reports();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            ReportDocument myReportDocument = new ReportDocument();

            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_mm_TStockStatusConversion.rpt"));
            if (objWS_Report.Stock_Status_Conversion(Session, this, myReportDocument, Convert.ToInt16(Request.QueryString["SSCID"]), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(ViewState["StockStatusConversionID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["StockStatusConversionID"]), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"])) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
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

                    if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save, sender) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        string varStockStatusConversionTransactionNumber = "";
                        int varError_Number = 0;
                        int varStockStatusConversionID = 0;
                        int varReferenceID = 0;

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
                                    }
                                    else
                                    {
                                        varError_Number = Insert_Record(false, out varStockStatusConversionID, out varReferenceID, out varStockStatusConversionTransactionNumber);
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
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                    }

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
                    string varStockStatusConversionTransactionNumber = "";
                    int varError_Number = 0;
                    int varStockStatusConversionID = 0;
                    int varReferenceID = 0;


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
                                varError_Number = Insert_Record(true, out varStockStatusConversionID, out varReferenceID, out varStockStatusConversionTransactionNumber);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + varStockStatusConversionTransactionNumber;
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
                //*** Screen wise changes for parameter
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_MaterialManagement.MM_TStockStatusConversion_Search(Convert.ToInt16(Request.QueryString["SSCID"]),
                        0, 0, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                       0, txtStockStatusConversionNo.Text.ToString(),
                      objLogin_Information.NullDate, "", objLogin_Information.NullDate,
                     0, 0, 0, "", out Sql_MyDataSet, out SQL_MyDataAdapter);


                }
                else
                {
                    SearchResult = objWS_MaterialManagement.MM_TStockStatusConversion_Search(Convert.ToInt16(Request.QueryString["SSCID"]),
                        0, Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue),
                        txtStockStatusConversionNo.Text.ToString(),
                        Convert.ToDateTime(txtStockStatusConversionDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtStockStatusConversionDate.Text))), txtReferenceEntryNumber.Text.ToString(),
                        Convert.ToDateTime(txtEntryDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEntryDate.Text))), Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue), Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value), Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value),
                       txtRemark.Text.Trim(), out Sql_MyDataSet, out SQL_MyDataAdapter);
                }
                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {

                    Session["MM_TStockStatusConversion_DataSet"] = Sql_MyDataSet;
                    Session["MM_TStockStatusConversion_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();

                    lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockStatusConversion].Rows.Count.ToString()) + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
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

        #region Set_Component_Search_Attribute

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnit.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, txtWareHouseCode, txtWareHouseCode.ID, imgbtnWareHouseCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockStatusConversion, txtStockStatusConversionNo, txtStockStatusConversionNo.ID, imgbtnStockStatusConversion.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtCompanyCode, txtCompanyCode.ID, imgbtnCompanyCode.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, txtWareHouseCode, txtWareHouseCode.ID, imgbtnWareHouseCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt, txtReferenceDocNo, txtReferenceDocNo.ID, imgbtnReferenceDocNo.ID, "", 0, "");

            // By Vikram
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtNumberingSystem, txtNumberingSystem.ID, "NOBUTTON", "", 0, "", Convert.ToInt16(Request.QueryString["SSCID"]));
        }

        #endregion

        protected void Set_Focus_To_Next_Control(object sender)
        {
            if (sender == txtCompanyCode)
            {
                if (txtCompanyCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                }
                else if (cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingSystem.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }

                else if (txtOrganizationUnitCode.Text == "" && txtOrganizationUnitCode.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }

                else if (txtWareHouseCode.Text == "" && txtWareHouseCode.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWareHouseCode);
                }

                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtStockStatusConversionNo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStockStatusConversionNo);
                }
                else if (txtStockStatusConversionDate.Text == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStockStatusConversionDate);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (txtEntryDate.Text == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEntryDate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }

            }
            else if (sender == cmbNumberingSystem)
            {
                if (cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingSystem.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }
                else if (txtOrganizationUnitCode.Text == "" && txtOrganizationUnitCode.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }

                else if (txtWareHouseCode.Text == "" && txtWareHouseCode.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWareHouseCode);
                }
                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtStockStatusConversionNo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStockStatusConversionNo);
                }
                else if (txtStockStatusConversionDate.Text == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStockStatusConversionDate);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (txtEntryDate.Text == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEntryDate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }

            }

            else if (sender == txtOrganizationUnitCode)
            {
                if (txtOrganizationUnitCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtStockStatusConversionNo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStockStatusConversionNo);
                }
                else if (txtStockStatusConversionDate.Text == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStockStatusConversionDate);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }

                else if (txtEntryDate.Text == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEntryDate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }

            }
            else if (sender == txtWareHouseCode)
            {
                if (txtWareHouseCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtStockStatusConversionNo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStockStatusConversionNo);
                }
                else if (txtStockStatusConversionDate.Text == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStockStatusConversionDate);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (txtEntryDate.Text == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEntryDate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }

            }

            else if (sender == txtStockStatusConversionNo)
            {
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtStockStatusConversionNo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStockStatusConversionNo);
                }
                else if (txtStockStatusConversionDate.Text == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStockStatusConversionDate);
                }
                else if (txtEntryDate.Text == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEntryDate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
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
                Set_Control_Value_From_DataSet();
                Set_Navigate_Button();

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
                varMoveToRecordCounter = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtRecord.Text)) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= (Session["MM_TStockStatusConversion_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TStockStatusConversion].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtRecord.Text)) - 1;
                    Set_Control_Value_From_DataSet();
                    Set_Navigate_Button();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveDesiredRecord]["Description"].ToString();
                }
                //$$$ If provided record count information is not valid.
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TotalCountExceed]["Description"].ToString());
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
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
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            { //$$$ If Screen in edit mode
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["MM_TStockStatusConversion_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockStatusConversion].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["MM_TStockStatusConversion_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockStatusConversion].Rows.Count)
                        {
                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                        }
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();

                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockStatusConversion].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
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
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdItemInformation, (Session["MM_TStockStatusConversion_Detail"] as DataSet).Tables[pconstDataSet_Table_MM_TStockStatusConversionDetail], pconst_grdItemInformation_Edit, pconst_grdItemInformation_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, null, grdItemInformation, pconst_grdItemInformation_SerialNo, pconst_grdItemInformation_ConvertedUnits, pconst_grdItemInformation_CreationDate, pconst_grdItemInformation_ModificationDate);
        }

        //Grid New Code
        //$$$ Rebinds the grid. And sets a falag to true so that the readonly or any previously deleted row information user gets as it is.


        //Grid New Code

        protected void grdItemInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdItemInformation.DataSource = (DataSet)Session["MM_TStockStatusConversion_Detail"];
            }
        }

        //Grid New Code
        //$$$ Sets edit grid row controls style property as per requirement.

        protected void grdItemInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdItemInformation, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management);
            //BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdItemInformation);
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {

                GridEditableItem item = (GridEditableItem)e.Item;

                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, (item[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_ConvertedUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);

                (item[pconst_grdItemInformation_Item].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_Item].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdItemInformation_SerialNo].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_SerialNo].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdItemInformation_SerialNo].Controls[0] as TextBox).Text = (grdItemInformation.Items.Count + 1).ToString();
                //(item[pconst_grdItemInformation_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdItemInformation_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdItemInformation_ModificationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdItemInformation_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                if (((e.Item as GridEditableItem)[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockStatusConversion, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stocktype);
                }

                if (((e.Item as GridEditableItem)[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockStatusConversion, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stocktype_stocksubtype_mapping); ;
                }
                if (((e.Item as GridEditableItem)[pconst_grdItemInformation_FromStockConversionStatusID].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || (item[pconst_grdItemInformation_FromStockConversionStatusID].Controls[0] as RadComboBox).SelectedValue == "")
                {
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_FromStockConversionStatusID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stockstatus);
                }
                if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID)
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox), (item[pconst_grdItemInformation_Remark1].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox), (item[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
                }


                if (grdItemInformation.MasterTableView.IsItemInserted == true ||
                   (Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value) != 0
                   && (item[pconst_grdItemInformation_ReasonUserDefineTypeID].Controls[0] as RadNumericTextBox).Text == ""))
                {
                    // to set default values od udt reason..............


                }

                if ((hdfOrganizationUnitID.Value != "" || hdfOrganizationUnitID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType) && (hdfWarehouseID.Value == "" || hdfWarehouseID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType))
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        (item[pconst_grdItemInformation_StorageSectionCode].Controls[0] as TextBox).ReadOnly = true;
                        (item[pconst_grdItemInformation_StorageSection].Controls[0] as TextBox).ReadOnly = true;
                        (item[pconst_grdItemInformation_StorageSection].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                        (item[pconst_grdItemInformation_StorageBinCode].Controls[0] as TextBox).ReadOnly = true;
                        (item[pconst_grdItemInformation_StorageBin].Controls[0] as TextBox).ReadOnly = true;
                        (item[pconst_grdItemInformation_StorageBin].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                        (item[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox).ReadOnly = true;
                        (item[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                    }
                    else
                    {
                        (item[pconst_grdItemInformation_StorageSection].Controls[0] as TextBox).ReadOnly = true;
                        (item[pconst_grdItemInformation_StorageSection].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                        (item[pconst_grdItemInformation_StorageBin].Controls[0] as TextBox).ReadOnly = true;
                        (item[pconst_grdItemInformation_StorageBin].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;

                    }

                }
                else if ((hdfOrganizationUnitID.Value == "" || hdfOrganizationUnitID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType) && (hdfWarehouseID.Value != "" || hdfWarehouseID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType))
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        (item[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox).ReadOnly = true;
                        (item[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox).ReadOnly = true;
                        (item[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                        (item[pconst_grdItemInformation_StorageSection].Controls[0] as TextBox).ReadOnly = true;
                        (item[pconst_grdItemInformation_StorageSection].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                        (item[pconst_grdItemInformation_StorageBin].Controls[0] as TextBox).ReadOnly = true;
                        (item[pconst_grdItemInformation_StorageBin].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    }
                    else
                    {
                        (item[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox).ReadOnly = true;
                        (item[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                    }
                }
                else
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        (item[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox).ReadOnly = true;
                        (item[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocation].HeaderStyle.Font.Italic = true;
                        (item[pconst_grdItemInformation_StorageSection].Controls[0] as TextBox).ReadOnly = true;
                        (item[pconst_grdItemInformation_StorageSection].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                        // grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageSection].HeaderStyle.Font.Italic = true;
                        (item[pconst_grdItemInformation_StorageBin].Controls[0] as TextBox).ReadOnly = true;
                        (item[pconst_grdItemInformation_StorageBin].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageBin].HeaderStyle.Font.Italic = true;
                    }
                    else
                    {
                        (item[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox).ReadOnly = false;
                        (item[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocation].HeaderStyle.Font.Italic = false;
                        (item[pconst_grdItemInformation_StorageSection].Controls[0] as TextBox).ReadOnly = false;
                        (item[pconst_grdItemInformation_StorageSection].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageSection].HeaderStyle.Font.Italic = false;
                        (item[pconst_grdItemInformation_StorageBin].Controls[0] as TextBox).ReadOnly = false;
                        (item[pconst_grdItemInformation_StorageBin].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageBin].HeaderStyle.Font.Italic = false;
                    }

                }
                string varModuleID;
                varModuleID = (item[pconst_grdItemInformation_StockStatusConversionDetailID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdItemInformation_StockStatusConversionDetailID].Controls[0] as RadNumericTextBox).Text;
                if (varModuleID != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    if ((item[pconst_grdItemInformation_StockIsManagedInStorageBin].Controls[0] as CheckBox).Checked == false)
                    {

                        (item[pconst_grdItemInformation_StorageBin].Controls[0] as TextBox).ReadOnly = true;
                        //  grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageBinID].UniqueName = pconst_grdItemInformation_StorageBinID;
                    }
                    else
                    {
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            (item[pconst_grdItemInformation_StorageBinCode].Controls[0] as TextBox).ReadOnly = false;
                        }
                        else
                        {
                            (item[pconst_grdItemInformation_StorageBin].Controls[0] as TextBox).ReadOnly = false;
                        }

                        //  grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageBinID].UniqueName = pconst_grdItemInformation_StorageBinID;
                    }
                }

                if (cmbRefDocType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {

                    (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdItemInformation_Item].Controls[0] as TextBox).ReadOnly = true;

                    (item[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdItemInformation_UOM].Controls[0] as TextBox).ReadOnly = true;
                }

                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, item, grdItemInformation, pconst_grdItemInformation_SerialNo, pconst_grdItemInformation_ConvertedUnits, pconst_grdItemInformation_CreationDate, pconst_grdItemInformation_ModificationDate);
            }
            if (e.Item is GridCommandItem)
            {
                //BL_Common.MultiLanguage.Get_OtherLanguage_DetailText(Session, (Session["MM_TStockStatusConversion_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], (e.Item as GridCommandItem), (byte)BL_Common.Common.Auto_Commom_ControlState.Zero); 
                hdfFixedColumnText1.Value = pconst_grdItemInformation_ItemCode + "," + pconst_grdItemInformation_Item + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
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
                GridEditableItem item = (GridEditableItem)e.Item;
                Session["grdItemInformation_Row"] = e;
                BL_Common.Grid_Common_Function.Set_Numeric_Fields_Attribute_For_Arabic_Conversion(Session, false, (e.Item as GridEditableItem), grdItemInformation, pconst_grdItemInformation_ConvertedUnits);
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtItem_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);



                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtUOM_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_UOMCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);


                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ReasonUserDefineTypeCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ReasonUserDefineTypeCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtReason_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, ((e.Item as GridEditableItem)[pconst_grdItemInformation_ReasonUserDefineTypeCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_ReasonUserDefineTypeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID, BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockStatusConversion_Reason);


                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtStorageLocationCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location, ((e.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_StorageLocationCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);



                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_StorageSectionCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_StorageSectionCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtStorageSectionCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageSection, ((e.Item as GridEditableItem)[pconst_grdItemInformation_StorageSectionCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_StorageSectionCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);


                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_StorageBinCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_StorageBinCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtStorageBinCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageBin, ((e.Item as GridEditableItem)[pconst_grdItemInformation_StorageBinCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_StorageBinCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);


                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_EmployeeCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_EmployeeCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtEmployee_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, ((e.Item as GridEditableItem)[pconst_grdItemInformation_EmployeeCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_EmployeeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                }
                else
                {

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtItem_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);



                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox).TextChanged += new EventHandler(txtUOM_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_UOM.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ReasonUserDefineType].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ReasonUserDefineType].Controls[0] as TextBox).TextChanged += new EventHandler(txtReason_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, ((e.Item as GridEditableItem)[pconst_grdItemInformation_ReasonUserDefineType].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_ReasonUserDefineType.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);


                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox).TextChanged += new EventHandler(txtStorageLocationCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location, ((e.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_StorageLocation.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);



                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_StorageSection].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_StorageSection].Controls[0] as TextBox).TextChanged += new EventHandler(txtStorageSectionCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageSection, ((e.Item as GridEditableItem)[pconst_grdItemInformation_StorageSection].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_StorageSection.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);


                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_StorageBin].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_StorageBin].Controls[0] as TextBox).TextChanged += new EventHandler(txtStorageBinCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageBin, ((e.Item as GridEditableItem)[pconst_grdItemInformation_StorageBin].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_StorageBin.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);



                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_Employee].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_Employee].Controls[0] as TextBox).TextChanged += new EventHandler(txtEmployee_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, ((e.Item as GridEditableItem)[pconst_grdItemInformation_Employee].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_Employee.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                }
                ((e.Item as GridEditableItem)[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbStockType_SelectedIndexChanged);

                ((e.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_FromStockConversionStatusID].UniqueName].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_FromStockConversionStatusID].UniqueName].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbStockStatus_SelectedIndexChanged);

            }
        }

        //Grid New Code
        protected void grdItemInformation_ItemCommand(object source, GridCommandEventArgs e)
        {
            //$$$ If New row or exiting row information confirmed by user
            hdfSearchComponent.Value = "";
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset(e);

                if (e.CommandName == RadGrid.DeleteCommandName || e.CommandName == RadGrid.PerformInsertCommandName)
                {
                    BL_Common.Grid_Common_Function.Set_Serial_Number((Session["MM_TStockStatusConversion_Detail"] as DataSet).Tables[0], pconst_grdItemInformation_Edit, pconst_grdItemInformation_Delete, pconst_grdItemInformation_SerialNo);
                }


            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                Session["MM_TStockStatusConversion_Detail"] = null;
                Session["MM_TStockStatusConversion_Detail"] = (Session["MM_TStockStatusConversion_Detail_Original"] as DataSet).Copy();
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
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["MM_TStockStatusConversion_Detail"];


                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdItemInformation, true) == false)
                    {
                        e.Canceled = true;
                    }
                    else if (hdfOrganizationUnitID.Value == "" && hdfWarehouseID.Value == "")
                    {
                        ajxmngr.Alert((Session["MM_TStockStatusConversion_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyNine]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                        e.Canceled = true;
                        return;
                    }

                    else if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Warehouse_User) && hdfWarehouseID.Value == "" && hdfCompanyID.Value == "")
                    {
                        ajxmngr.Alert((Session["MM_TStockStatusConversion_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                        e.Canceled = true;
                        return;
                    }
                    else if (Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue) != 0)
                    {
                        ajxmngr.Alert((Session["MM_TStockStatusConversion_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySix]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                        e.Canceled = true;
                        return;
                    }
                    else if (txtReferenceDocNo.Text != "")
                    {
                        ajxmngr.Alert((Session["MM_TStockStatusConversion_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySix]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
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
                    ajxmngr.Alert((Session["MM_TStockStatusConversion_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_ItemCode, false);

                }
                if (varColumnUniqueName == pconst_grdItemInformation_UOMID)
                {
                    ajxmngr.Alert((Session["MM_TStockStatusConversion_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_UOMCode, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_UOM, false);

                    }
                }
                if (varColumnUniqueName == pconst_grdItemInformation_StockTypeID)
                {
                    ajxmngr.Alert((Session["MM_TStockStatusConversion_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_StockTypeID, false);

                }
                //if (varColumnUniqueName == pconst_grdItemInformation_StockSubTypeID)
                //{
                //    ajxmngr.Alert((Session["MM_TStockStatusConversion_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString());
                //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_StockSubTypeID, false);

                //}

                if (varColumnUniqueName == pconst_grdItemInformation_FromStockConversionStatusID)
                {
                    ajxmngr.Alert((Session["MM_TStockStatusConversion_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_FromStockConversionStatusID, false);

                }
                if (varColumnUniqueName == pconst_grdItemInformation_ToStockConversionStatusID)
                {
                    ajxmngr.Alert((Session["MM_TStockStatusConversion_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_ToStockConversionStatusID, false);

                }

                if (varColumnUniqueName == pconst_grdItemInformation_ConvertedUnits)
                {
                    ajxmngr.Alert((Session["MM_TStockStatusConversion_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySeven]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_ConvertedUnits, false);

                }
                if (varColumnUniqueName == pconst_grdItemInformation_ReasonUserDefineTypeID)
                {
                    ajxmngr.Alert((Session["MM_TStockStatusConversion_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_ReasonUserDefineTypeCode, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_ReasonUserDefineType, false);

                    }
                }
                if (varColumnUniqueName == pconst_grdItemInformation_StorageLocationID)
                {
                    ajxmngr.Alert((Session["MM_TStockStatusConversion_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_StorageLocationCode, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_StorageLocation, false);
                    }
                }


            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
            }
        }

        protected void grdItemInformation_CustomAggregate(object sender, GridCustomAggregateEventArgs e)
        {
            double varTotalRefDocUnits = 0;
            double varTotalConvertedUnit = 0;

            if ((Session["MM_TStockStatusConversion_Detail"] as DataSet).Tables.Count > 0)
            {
                foreach (DataRow row in (Session["MM_TStockStatusConversion_Detail"] as DataSet).Tables[0].Rows)
                {
                    if (Convert.ToBoolean(row[pconst_grdItemInformation_Delete]) == false)
                    {
                        //varTotalRefDocUnits = varTotalRefDocUnits + Convert.ToDouble(row[pconst_grdItemInformation_RefDocUnits]);
                        varTotalConvertedUnit = varTotalConvertedUnit + Convert.ToDouble(row[pconst_grdItemInformation_ConvertedUnits.Remove(pconst_grdItemInformation_ConvertedUnits.Length - 1)]);
                    }
                }
            }
            if (e.Column.UniqueName == pconst_grdItemInformation_RefDocUnits)
            {
                e.Result = varTotalRefDocUnits;
            }

            if (e.Column.UniqueName == pconst_grdItemInformation_ConvertedUnits)
            {
                e.Result = varTotalConvertedUnit;
            }

        }

        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {

            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["MM_TStockStatusConversion_Detail"];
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

                    // new extra code
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                    if ((hdfOrganizationUnitID.Value != "" || hdfOrganizationUnitID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType) && (hdfWarehouseID.Value == "" || hdfWarehouseID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType) && (Convert.ToBoolean(hdfStockIsManagedInSubDivision.Value == "" ? false.ToString() : hdfStockIsManagedInSubDivision.Value) == false))
                    {
                        if (DataSet_Row[pconst_grdItemInformation_StorageLocationID.Remove(pconst_grdItemInformation_StorageLocationID.Length - 1)].ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                        {
                            ajxmngr.Alert((Session["MM_TStockStatusConversion_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());

                            if (objLogin_Information.MultiLanguageSupported == true)
                            {
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, e.Item.ItemIndex, pconst_grdItemInformation_StorageLocationCode, false);
                            }
                            else
                            {
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, e.Item.ItemIndex, pconst_grdItemInformation_StorageLocation, false);

                            }
                            e.Canceled = true;
                            return;
                        }
                    }
                    else if ((hdfOrganizationUnitID.Value == "" || hdfOrganizationUnitID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType) && (hdfWarehouseID.Value != "" || hdfWarehouseID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType) && (Convert.ToBoolean(hdfStockIsManagedInSubDivision.Value == "" ? false.ToString() : hdfStockIsManagedInSubDivision.Value) == true))
                    {
                        if (DataSet_Row[pconst_grdItemInformation_StorageSectionID.Remove(pconst_grdItemInformation_StorageSectionID.Length - 1)].ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                        {
                            ajxmngr.Alert((Session["MM_TStockStatusConversion_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());

                            if (objLogin_Information.MultiLanguageSupported == true)
                            {
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, e.Item.ItemIndex, pconst_grdItemInformation_StorageSectionCode, false);
                            }
                            else
                            {
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, e.Item.ItemIndex, pconst_grdItemInformation_StorageSection, false);

                            }
                            e.Canceled = true;
                            return;
                        }
                        //Convert.ToBoolean(DataSet_Row[pconst_grdItemInformation_StockIsManagedInStorageBin]) == true && 
                        //if (DataSet_Row[pconst_grdItemInformation_StorageBinID].ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                        //{
                        //    ajxmngr.Alert((Session["MM_TStockStatusConversion_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                        //    if (objLogin_Information.MultiLanguageSupported == true)
                        //    {
                        //        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, e.Item.ItemIndex, pconst_grdItemInformation_StorageBinCode, false);
                        //    }
                        //    else
                        //    {
                        //        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, e.Item.ItemIndex, pconst_grdItemInformation_StorageBin, false);

                        //    }
                        //    e.Canceled = true;
                        //    return;
                        //}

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
                                DataSet_Row[pconst_grdItemInformation_StockStatusConversionDetailID] = 0;
                                //DataSet_Row[pconst_grdOpeningStockInformation_SerialNo] = grdOpeningStockInformation.Items.Count + 1;
                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);
                                Session["MM_TStockStatusConversion_Detail"] = SQL_MyDataSet_Detail_Information;
                                grdItemInformation.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdItemInformation_Edit] = true;
                                Session["MM_TStockStatusConversion_Detail"] = SQL_MyDataSet_Detail_Information;
                            }
                            if (cmbRefDocType.SelectedValue == "" || cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || txtReferenceDocNo.Text == "")
                            {
                                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdItemInformation.Items.Count + " );", true);
                            }
                        }
                    }
                }

                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["MM_TStockStatusConversion_Detail"];
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TStockStatusConversionDetail].Rows[e.Item.ItemIndex][pconst_grdItemInformation_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TStockStatusConversionDetail].Rows[e.Item.ItemIndex][pconst_grdItemInformation_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TStockStatusConversionDetail].Rows[e.Item.ItemIndex][pconst_grdItemInformation_Delete].ToString()));
                    Session["MM_TStockStatusConversion_Detail"] = SQL_MyDataSet_Detail_Information;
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
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtItem_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtItem_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_Item].Controls[0] as TextBox), e);
                    }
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

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtReason_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReasonUserDefineTypeCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtReason_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReasonUserDefineType].Controls[0] as TextBox), e);
                    }
                }

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtStorageLocationCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtStorageLocationCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox), e);
                    }
                }

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageSection))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];

                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtStorageSectionCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageSectionCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtStorageSectionCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageSection].Controls[0] as TextBox), e);
                    }

                }
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageBin))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtStorageBinCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageBinCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtStorageBinCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageBin].Controls[0] as TextBox), e);
                    }


                }
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtEmployee_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_EmployeeCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtEmployee_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_Employee].Controls[0] as TextBox), e);
                    }
                }
            }
        }

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        protected void txtItem_TextChanged(object sender, EventArgs e)
        {
            //GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            //DataRow My_DataRow = null;
            //BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            //objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null;
            // Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Seven, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, 0, (sender as TextBox).Text.Trim(), false, false, 0, 0, 0, BL_Common.Common.Enum_SituationID.Seven);
            if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Seven, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, 0, (sender as TextBox).Text.Trim(), false, false, 0, 0, 0, BL_Common.Common.Enum_SituationID.Seven);
            }
            else
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Twelve, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, 0, (sender as TextBox).Text.Trim(), false, false, 0, 0, 0, BL_Common.Common.Enum_SituationID.Twelve);
            }

            (varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            (varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text = My_DataRow["BaseUOMID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).Text = My_DataRow["BaseUOMCode"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_UOM].Controls[0] as TextBox).Text = My_DataRow["BaseUOM"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["DecimalAllowed"].ToString() == "" ? "false" : My_DataRow["DecimalAllowed"].ToString());
            BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, varGridEditableItem, (varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_ConvertedUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);

            ViewState["SearchComponentButtonClicked"] = false;
            if (((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text) != "" && (varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text != "")
            {
                if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox));

                    }
                }
                else if (Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value) != 0)
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_StorageSectionCode].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_StorageSection].Controls[0] as TextBox));

                    }
                }

                if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                {
                    if (Convert.ToInt32((varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName].Controls[0] as RadNumericTextBox).Text) != 0)
                    {
                        if (Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text) == 0)
                        {
                            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Eight, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem_Configuration, (sender as TextBox).Text.ToString(), false, true, HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem_Configuration, objLogin_Information.LoginCompanyID, 0, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockStatusConversion, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_FromStockConversionStatusID].Controls[0] as RadComboBox).SelectedValue), Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text), BL_Common.Common.Enum_SituationID.Eight);
                            (varGridEditableItem[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text = My_DataRow["PreferedStorageLocationID"].ToString();
                            (varGridEditableItem[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox).Text = My_DataRow["PreferedStorageLocationCode"].ToString();
                            (varGridEditableItem[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox).Text = My_DataRow["PreferedStorageLocation"].ToString();

                            if (Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text) != 0)
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ConvertedUnits].Controls[0] as RadNumericTextBox));
                            }
                        }
                    }
                }

                if (Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value) != 0)
                {
                    if (hdfStockIsManagedInSubDivision.Value == "" ? false : Convert.ToBoolean(hdfStockIsManagedInSubDivision.Value) == true)
                    {
                        if (Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_StorageSectionID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_StorageSectionID].Controls[0] as RadNumericTextBox).Text) == 0)
                        {

                            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Eight, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, (sender as TextBox).Text.ToString(), false, true, HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, 0, 0, Convert.ToByte((varGridEditableItem[pconst_grdItemInformation_FromStockConversionStatusID].Controls[0] as RadComboBox).SelectedValue), Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text), (sender as TextBox).Text.Trim(), false, false, 0, 0, 0, BL_Common.Common.Enum_SituationID.Eight);
                            (varGridEditableItem[pconst_grdItemInformation_StorageSectionID].Controls[0] as RadNumericTextBox).Text = My_DataRow["StorageSectionID"].ToString();
                            (varGridEditableItem[pconst_grdItemInformation_StorageSectionCode].Controls[0] as TextBox).Text = My_DataRow["StorageSectionCode"].ToString();
                            (varGridEditableItem[pconst_grdItemInformation_StorageSection].Controls[0] as TextBox).Text = My_DataRow["StorageSection"].ToString();
                            (varGridEditableItem[pconst_grdItemInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text = My_DataRow["StorageBinID"].ToString();
                            (varGridEditableItem[pconst_grdItemInformation_StorageBinCode].Controls[0] as TextBox).Text = My_DataRow["StorageBinCode"].ToString();
                            (varGridEditableItem[pconst_grdItemInformation_StorageBin].Controls[0] as TextBox).Text = My_DataRow["StorageBin"].ToString();

                            if (Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text) != 0)
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ConvertedUnits].Controls[0] as RadNumericTextBox));
                            }
                            else
                            {
                                if (Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_StorageSectionID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_StorageSectionID].Controls[0] as RadNumericTextBox).Text) != 0)
                                {
                                    if (objLogin_Information.MultiLanguageSupported == true)
                                    {
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_StorageBinCode].Controls[0] as TextBox));
                                    }
                                    else
                                    {
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_StorageBin].Controls[0] as TextBox));
                                    }
                                }
                            }
                        }
                    }
                }
                BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session, grdItemInformation, (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemCode].UniqueName].Controls[0] as TextBox).Text, (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).Text);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox));
            }
            hdfSearchComponent.Value = "";

        }

        //private void SearchForStorage(int varItemID, GridEditableItem varGridEditableItem)
        //{
        //    if (Convert.ToBoolean(hdfStockIsManagedInSubDivision.Value == "" ? false.ToString() : hdfStockIsManagedInSubDivision.Value) == true || Convert.ToBoolean(hdfOUStockIsManagedInSubDivision.Value == "" ? false.ToString() : hdfOUStockIsManagedInSubDivision.Value) == true)
        //    {
        //        BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //        objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //        DataRow My_DataRow = null;
        //        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Eight, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, "", false, true, HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), (hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, varItemID, "", false, false, 0, 0, BL_Common.Common.Enum_SituationID.Eight);

        //        if ((hdfOrganizationUnitID.Value != "" || hdfOrganizationUnitID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType) && (hdfWarehouseID.Value == "" || hdfWarehouseID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType))
        //        {
        //            (varGridEditableItem[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text = My_DataRow["StorageLocationID"].ToString();
        //            (varGridEditableItem[pconst_grdItemInformation_StorageSectionID].Controls[0] as RadNumericTextBox).Text = My_DataRow["StorageSectionID"].ToString();
        //            (varGridEditableItem[pconst_grdItemInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text = My_DataRow["StorageBinID"].ToString();
        //        }
        //        else if ((hdfOrganizationUnitID.Value == "" || hdfOrganizationUnitID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType) && (hdfWarehouseID.Value != "" || hdfWarehouseID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType))
        //        {
        //            (varGridEditableItem[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text = My_DataRow["StorageLocationID"].ToString();
        //            (varGridEditableItem[pconst_grdItemInformation_StorageSectionID].Controls[0] as RadNumericTextBox).Text = My_DataRow["StorageSectionID"].ToString();
        //            (varGridEditableItem[pconst_grdItemInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text = My_DataRow["StorageBinID"].ToString();

        //        }
        //        (varGridEditableItem[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox).Text = My_DataRow["StorageLocationCode"].ToString();
        //        (varGridEditableItem[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox).Text = My_DataRow["StorageLocation"].ToString();
        //        (varGridEditableItem[pconst_grdItemInformation_StorageSectionCode].Controls[0] as TextBox).Text = My_DataRow["StorageSectionCode"].ToString();
        //        (varGridEditableItem[pconst_grdItemInformation_StorageSection].Controls[0] as TextBox).Text = My_DataRow["StorageSection"].ToString();
        //        (varGridEditableItem[pconst_grdItemInformation_StorageBinCode].Controls[0] as TextBox).Text = My_DataRow["StorageBinCode"].ToString();
        //        (varGridEditableItem[pconst_grdItemInformation_StorageBin].Controls[0] as TextBox).Text = My_DataRow["StorageBin"].ToString();
        //    }
        //    else
        //    {
        //        (varGridEditableItem[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox).ReadOnly = true;
        //        (varGridEditableItem[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox).ReadOnly = true;
        //        (varGridEditableItem[pconst_grdItemInformation_StorageSectionCode].Controls[0] as TextBox).ReadOnly = true;
        //        (varGridEditableItem[pconst_grdItemInformation_StorageSection].Controls[0] as TextBox).ReadOnly = true;
        //        (varGridEditableItem[pconst_grdItemInformation_StorageBinCode].Controls[0] as TextBox).ReadOnly = true;
        //        (varGridEditableItem[pconst_grdItemInformation_StorageBin].Controls[0] as TextBox).ReadOnly = true;

        //        //grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageSectionID].UniqueName = pconst_grdItemInformation_StorageSectionID;
        //        //grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageBinID].UniqueName = pconst_grdItemInformation_StorageBinID;
        //        //grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationID].UniqueName = pconst_grdItemInformation_StorageLocationID;

        //    }
        //}

        protected void txtUOM_TextChanged(object sender, EventArgs e)
        {

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            if ((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text != "")
            {
                DataRow My_DataRow; DataSet My_DataSet = new DataSet();
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_UOMCode.ToString()), out My_DataRow, (sender as TextBox).Text, (varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text, false, false, BL_Common.Common.Enum_SituationID.Two);

                (varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                (varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                (varGridEditableItem[pconst_grdItemInformation_UOM].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
                (varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["DecimalAllowed"].ToString() == "" ? "false" : My_DataRow["DecimalAllowed"].ToString());

                (varGridEditableItem[pconst_grdItemInformation_ConvertedUnits].Controls[0] as RadNumericTextBox).MinValue = 0;
                (varGridEditableItem[pconst_grdItemInformation_ConvertedUnits].Controls[0] as RadNumericTextBox).MaxValue = BL_Common.Common.Const_Decimal_Max_Value;


                if ((varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked == true)
                {
                    (varGridEditableItem[pconst_grdItemInformation_ConvertedUnits].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 2;
                    (varGridEditableItem[pconst_grdItemInformation_ConvertedUnits].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = false;
                }
                else
                {
                    (varGridEditableItem[pconst_grdItemInformation_ConvertedUnits].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 0;
                    (varGridEditableItem[pconst_grdItemInformation_ConvertedUnits].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = true;
                }
                hdfSearchComponent.Value = "";
                ViewState["SearchComponentButtonClicked"] = false;

                if (My_DataRow["ID"].ToString() == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                }
                else
                {
                    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadNumericTextBox));
                }
            }
            else
            {
                ajxmngr.Alert((Session["MM_TStockStatusConversion_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as TextBox));
            }
        }

        protected void txtReason_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow = null; DataSet My_DataSet = new DataSet();

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), (sender as TextBox).ID, out My_DataRow,
            BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockStatusConversion_Reason, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, "", (sender as TextBox).Text.ToString(), false, false);

            (varGridEditableItem[pconst_grdItemInformation_ReasonUserDefineTypeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_ReasonUserDefineTypeCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_ReasonUserDefineType].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            hdfSearchComponent.Value = "";
            ViewState["SearchComponentButtonClicked"] = false;
            if (((varGridEditableItem[pconst_grdItemInformation_ReasonUserDefineTypeID].Controls[0] as RadNumericTextBox).Text) != "")
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_EmployeeCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Employee].Controls[0] as TextBox));

                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
            }

        }

        protected void txtEmployee_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null; DataSet My_DataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_EmployeeCode.ToString()), out My_DataRow);

            (varGridEditableItem[pconst_grdItemInformation_EmployeeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_EmployeeCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_Employee].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            hdfSearchComponent.Value = "";
            ViewState["SearchComponentButtonClicked"] = false;
            if ((varGridEditableItem[pconst_grdItemInformation_EmployeeID].Controls[0] as RadNumericTextBox).Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));

            }
        }

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbRefDocType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_RefDocType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockStatusConversion, BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockStatusConversion, objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockStatusConversion, objLogin_Information.LoginLanguageID, true);

            //if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Warehouse_User))
            //{
            //    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockStatusConversion, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value), 0, 0, 0, 0, true, true);
            //}

        }

        protected void cmbNumberingSystem_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbNumberingSystem.SelectedValue != "")
            {
                Set_Numbering_System_ViewState();
            }

        }

        protected void imgbtnOrganizationUnit_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
        }

        protected void imgbtnCompanyCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCompanyCode_TextChanged(sender, e);
        }

        protected void imgbtnWareHouseCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtWareHouseCode_TextChanged(sender, e);
        }

        protected void txtCompanyCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtCompanyCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCompanyCode.ID, out My_DataRow, 0, Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), txtCompanyCode.Text.Trim(), false, true, 0, 0, BL_Common.Common.Enum_SituationID.Three);
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            hdfCompanyID.Value = My_DataRow["ID"].ToString();
            txtCompanyCode.Text = My_DataRow["Code"].ToString();
            txtCompany.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockStatusConversion_Warehouse, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, true, true);
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                    Set_Numbering_System_ViewState();
                }
                else
                {
                    cmbNumberingSystem.Items.Clear();
                    txtNumberingSystem.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                }

            }
            else
            {
                cmbNumberingSystem.Items.Clear();
                txtNumberingSystem.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
            }

            ViewState["ImageButtonClicked"] = false;
            Set_Focus_To_Next_Control(txtCompanyCode);
        }

        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {
            if (grdItemInformation.Items.Count > 0)
            {
                BL_Common.Error_Message.ShowConfirm((Session["MM_TStockStatusConversion_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_OU"] = true;
                return;
            }

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), objLogin_Information.LoginOrganizationUnitID, txtOrganizationUnitCode.Text.Trim(), true, true, BL_Common.Common.Enum_SituationID.None);
            hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            txtOrganizationUnit.Text = My_DataRow["Description"].ToString();
            hdfOUCalendarStartingDate.Value = My_DataRow["OUCalendarStartingDate"].ToString();
            ViewState["ImageButtonClicked"] = false;

            if (hdfOrganizationUnitID.Value != "")
            {
                cmbNumberingSystem.Items.Clear();
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_Stock_Status_Conversion_OU, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                    Set_Numbering_System_ViewState();
                    Set_Operation_Button();
                }
                else
                {
                    cmbNumberingSystem.Items.Clear();
                    txtNumberingSystem.Text = "";
                }


                if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_Stock_Status_Conversion_OU), (Session["MM_TStockStatusConversion_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Set_Operation_Button();
                }

                hdfWarehouseID.Value = "";
                txtWareHouseCode.Text = "";
                txtWareHouse.Text = "";
                hdfWarehouseCalendarStartingDate.Value = "";
                hdfStockIsManagedInSubDivision.Value = "";

                txtWareHouseCode.ReadOnly = true;
                imgbtnWareHouseCode.Enabled = false;
                lblWareHouse.Font.Bold = false;
                txtWareHouseCode.ReadOnly = true;
                imgbtnWareHouseCode.Enabled = false;

                lblOrganizationUnit.Font.Bold = true;
                lblWareHouse.Font.Bold = false;
                SetGridColumn(true, false);

            }
            else
            {
                if (Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value) == 0)
                {
                    lblWareHouse.Font.Bold = false;
                    lblOrganizationUnit.Font.Bold = false;
                }
                //txtWareHouseCode.ReadOnly = false;
                //imgbtnWareHouseCode.Enabled = true;
                cmbNumberingSystem.Items.Clear();
                txtNumberingSystem.Text = "";
                SetGridColumn(false, false);

            }

            if (Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value) != 0)
            {
                hdfRefDocID.Value = "";
                hdfRefDocReferenceID.Value = "";
                txtReferenceDocNo.Text = "";
                txtRefDocDate.Text = null;
                BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtReferenceDocNo.ID, (sender as Control).ID, true);
            }

            Set_Focus_To_Next_Control(txtOrganizationUnitCode);
        }

        protected void txtWareHouseCode_TextChanged(object sender, EventArgs e)
        {
            if (grdItemInformation.Items.Count != 0)
            {
                BL_Common.Error_Message.ShowConfirm((Session["MM_TStockStatusConversion_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_WH"] = true;
                return;
            }

            DataRow My_DataRow = null;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, txtWareHouseCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtWareHouseCode.ID, out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), txtWareHouseCode.Text.Trim(), 0, false, true, false, true, BL_Common.Common.Enum_SituationID.None);

            hdfWarehouseID.Value = My_DataRow["ID"].ToString();
            txtWareHouseCode.Text = My_DataRow["Code"].ToString();
            txtWareHouse.Text = My_DataRow["Description"].ToString();
            hdfWarehouseCalendarStartingDate.Value = My_DataRow["WHCalendarStartingDate"].ToString();
            hdfStockIsManagedInSubDivision.Value = My_DataRow["StockIsManagedInSubDivison"].ToString();
            ViewState["StockIsManagedInSubDivision"] = hdfStockIsManagedInSubDivision.Value;
            ViewState["ImageButtonClicked"] = false;
            if (hdfWarehouseID.Value != "")
            {
                cmbNumberingSystem.Items.Clear();
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockStatusConversion_Warehouse, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, true, true);
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                    Set_Numbering_System_ViewState();
                    Set_Operation_Button();
                }
                else
                {
                    cmbNumberingSystem.Items.Clear();
                    txtNumberingSystem.Text = "";
                }

                if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockStatusConversion_Warehouse), (Session["MM_TStockStatusConversion_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Set_Operation_Button();
                }


                hdfOrganizationUnitID.Value = "";
                txtOrganizationUnitCode.Text = "";
                txtOrganizationUnit.Text = "";
                hdfOUCalendarStartingDate.Value = "";

                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnit.Enabled = false;

                lblWareHouse.Font.Bold = true;
                lblOrganizationUnit.Font.Bold = false;
                rqfvOrganizationUnitCode.Enabled = false;
                SetGridColumn(false, true);
            }
            else
            {
                if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) == 0)
                {
                    lblWareHouse.Font.Bold = false;
                    lblOrganizationUnit.Font.Bold = false;
                }
                cmbNumberingSystem.Items.Clear();
                txtNumberingSystem.Text = "";

                rqfvOrganizationUnitCode.Enabled = true;
                //txtOrganizationUnitCode.ReadOnly = false;
                //imgbtnOrganizationUnit.Enabled = true;
                SetGridColumn(false, false);
            }

            if (Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value) != 0)
            {
                hdfRefDocID.Value = "";
                hdfRefDocReferenceID.Value = "";
                txtReferenceDocNo.Text = "";
                txtRefDocDate.Text = null;
                BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtReferenceDocNo.ID, (sender as Control).ID, true);
            }

            Set_Focus_To_Next_Control(txtWareHouseCode);
        }

        private void SetGridColumn(bool varFromOU, bool varFromWH)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (varFromOU == true)
            {

                // grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationCode].HeaderStyle.Font.Bold = true;


                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationCode].HeaderStyle.Font.Bold = true;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageSectionCode].HeaderStyle.Font.Bold = false;
                }
                else
                {
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocation].HeaderStyle.Font.Italic = false;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageSection].HeaderStyle.Font.Bold = false;

                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageSection].HeaderStyle.Font.Italic = true;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageBin].HeaderStyle.Font.Italic = true;

                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocation].HeaderStyle.Font.Bold = true;
                }
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageSectionID].UniqueName = pconst_grdItemInformation_StorageSectionID.Remove(pconst_grdItemInformation_StorageSectionID.Length - 1);
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationCode].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocation].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageSectionCode].Visible = false;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageSection].Visible = false;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageBinCode].Visible = false;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageBin].Visible = false;



                ViewState["OrganizationUnitID"] = hdfOrganizationUnitID.Value;
                ViewState["OrganizationUnitCode"] = txtOrganizationUnitCode.Text.Trim();
                ViewState["OrganizationUnit"] = txtOrganizationUnit.Text.Trim();
                ViewState["OUCalendarStartingDate"] = hdfOUCalendarStartingDate.Value;


            }
            else if (varFromWH == true)
            {

                if (hdfStockIsManagedInSubDivision.Value == "" ? false : Convert.ToBoolean(hdfStockIsManagedInSubDivision.Value) == true)
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageSectionCode].HeaderStyle.Font.Bold = true;
                    }
                    else
                    {
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageSection].HeaderStyle.Font.Italic = false;
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageSection].HeaderStyle.Font.Bold = true;
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageBin].HeaderStyle.Font.Italic = false;
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocation].HeaderStyle.Font.Italic = true;
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocation].HeaderStyle.Font.Bold = false;
                    }
                }
                else
                {
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageSectionID].UniqueName = pconst_grdItemInformation_StorageSectionID.Remove(pconst_grdItemInformation_StorageSectionID.Length - 1);
                }
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationID].UniqueName = pconst_grdItemInformation_StorageLocationID.Remove(pconst_grdItemInformation_StorageLocationID.Length - 1);

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationCode].HeaderStyle.Font.Bold = false;
                }
                else
                {
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationCode].HeaderStyle.Font.Bold = false;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationCode].HeaderStyle.Font.Italic = true;

                }
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationCode].Visible = false;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocation].Visible = false;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageSectionCode].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageSection].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageBinCode].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageBin].Visible = true;
                ViewState["WarehouseID"] = hdfWarehouseID.Value;
                ViewState["WarehouseCode"] = txtWareHouseCode.Text.Trim();
                ViewState["Warehouse"] = txtWareHouse.Text.Trim();
                ViewState["WHCalendarStartingDate"] = hdfWarehouseCalendarStartingDate.Value;
            }
            else
            {
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageSectionID].UniqueName = pconst_grdItemInformation_StorageSectionID;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageBinID].UniqueName = pconst_grdItemInformation_StorageBinID;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationID].UniqueName = pconst_grdItemInformation_StorageLocationID;
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationCode].HeaderStyle.Font.Bold = false;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageSectionCode].HeaderStyle.Font.Bold = false;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocation].HeaderStyle.Font.Italic = true;
                }
                else
                {
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocation].HeaderStyle.Font.Bold = false;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageSection].HeaderStyle.Font.Bold = false;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocation].HeaderStyle.Font.Italic = false;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageSection].HeaderStyle.Font.Italic = false;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageBin].HeaderStyle.Font.Italic = false;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageBin].HeaderStyle.Font.Italic = false;

                }
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationCode].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocation].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageSectionCode].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageSection].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageBinCode].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageBin].Visible = true;
                ViewState["OrganizationUnitID"] = 0;
                ViewState["OrganizationUnitCode"] = "";
                ViewState["OrganizationUnit"] = "";
                ViewState["OUCalendarStartingDate"] = "";
                ViewState["WarehouseID"] = 0;
                ViewState["WarehouseCode"] = "";
                ViewState["Warehouse"] = "";
                ViewState["WHCalendarStartingDate"] = "";
            }
            grdItemInformation.Rebind();
        }

        protected void imgbtnStockStatusConversion_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtStockStatusConversionNo_TextChanged(sender, e);

        }

        protected void txtStockStatusConversionNo_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToBoolean(ViewState["ImageButtonClicked"]) == true)
            {
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, Convert.ToInt16(Request.QueryString["SSCID"]), txtStockStatusConversionNo.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtStockStatusConversionNo.ID, out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, txtStockStatusConversionNo.Text.Trim(), 0, BL_Common.Common.Enum_SituationID.One);


                ViewState["ImageButtonClicked"] = false;
                if (My_DataRow["TransactionNumber"].ToString() != "")
                {
                    txtStockStatusConversionNo.Text = My_DataRow["TransactionNumber"].ToString();
                    txtStockStatusConversionDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(My_DataRow["TransactionDate"].ToString()).ToShortDateString());
                    ViewState["Search_From_TextChange"] = true;
                    btnSearch_Click(sender, e);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStockStatusConversionNo);
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStockStatusConversionDate);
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

        protected void imgbtnReferenceDocNo_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtReferenceDocNo_TextChanged(sender, e);
        }

        protected void txtReferenceDocNo_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (grdItemInformation.Items.Count != 0)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_RefDocNo"] = true;
                return;
            }
            if (hdfOrganizationUnitID.Value == "" && hdfWarehouseID.Value == "")
            {
                ajxmngr.Alert((Session["MM_TStockStatusConversion_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyNine]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                return;
            }

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Warehouse_User) && hdfWarehouseID.Value == "" && hdfCompanyID.Value == "")
            {
                ajxmngr.Alert((Session["MM_TStockStatusConversion_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                return;
            }
            DataRow My_DataRow = null; DataSet My_DataSet = new DataSet();

            if (Convert.ToInt16(cmbRefDocType.SelectedValue) == (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn)
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn, txtReferenceDocNo.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtReferenceDocNo.ID, out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, 0, objLogin_Information.LoginReferenceID, BL_Common.Common.Enum_Common_Status.Authorize, txtReferenceDocNo.Text.Trim(), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));

            }
            else if (Convert.ToInt16(cmbRefDocType.SelectedValue) == (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt)
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt, txtReferenceDocNo.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtReferenceDocNo.ID, out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, BL_Common.Common.Enum_Common_Status.Authorize, txtReferenceDocNo.Text, 0, BL_Common.Common.Enum_SituationID.None);
            }

            hdfRefDocID.Value = My_DataRow["ID"].ToString();
            hdfRefDocReferenceID.Value = My_DataRow["ReferenceID"].ToString();
            txtReferenceDocNo.Text = My_DataRow["TransactionNumber"].ToString();
            if (My_DataRow["TransactionDate"].ToString() == "")
            {
                txtRefDocDate.Text = "";
            }
            else
            {
                txtRefDocDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(My_DataRow["TransactionDate"].ToString()).ToShortDateString());
            }
            ViewState["ImageButtonClicked"] = false;
            ViewState["Remember_RefDocNo"] = txtReferenceDocNo.Text;
            if (hdfRefDocID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceDocNo);
            }


        }

        protected void dsFromStockConversionStatus_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsFromStockConversionStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stockstatus, objLogin_Information.LoginLanguageID, false, false);
        }

        protected void dsToStockConversionStatus_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsToStockConversionStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stockstatus, objLogin_Information.LoginLanguageID, false, false);
        }


        protected void dsStockSubType_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsStockSubType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_StockSubType, objLogin_Information.LoginLanguageID, false, true);
        }

        protected void dsStockType_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsStockType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stocktype);
        }

        //

        protected void cmbRefDocType_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            ViewState["RefDocType_Old"] = e.OldValue;
            Grid_Data_Replace_RefDoc_Wise();

        }
        protected void Grid_Data_Replace_RefDoc_Wise()
        {
            ViewState["RefDocID_Old"] = hdfRefDocID.Value;
            ViewState["RefDocRefID_Old"] = hdfRefDocReferenceID.Value;
            ViewState["RefDocNo_Old"] = txtReferenceDocNo.Text;
            ViewState["RefDocDate_Old"] = txtRefDocDate.Text;
            hdfRefDocID.Value = "";
            hdfRefDocReferenceID.Value = "";
            txtReferenceDocNo.Text = "";
            txtRefDocDate.Text = null;
            if (Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue) != 0)
            {
                Open_Search_Component_Window_based_ON_Reference_Doc();

                txtReferenceDocNo.ReadOnly = false;
                rqfvReferenceDocNo.Enabled = true;
                imgbtnReferenceDocNo.Enabled = true;
                lblReferenceDocNo.Font.Bold = true;

                //Set_Grid_Column_Visible_RefDocTypeWise();

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceDocNo);

            }
            else
            {

                hdfRefDocID.Value = "";
                hdfRefDocReferenceID.Value = "";
                txtReferenceDocNo.Text = "";
                txtRefDocDate.Text = null;
                txtReferenceDocNo.ReadOnly = true;
                rqfvReferenceDocNo.Enabled = false;
                imgbtnReferenceDocNo.Enabled = false;
                lblReferenceDocNo.Font.Bold = false;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                //Set_Focus_To_Next_Control(cmbRefDocType);
            }

            if ((Session["MM_TStockStatusConversion_Detail"] as DataSet).Tables[pconstDataSet_Table_MM_TStockStatusConversionDetail].Rows.Count != 0)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack"] = true;
                return;
            }
        }

        protected void Open_Search_Component_Window_based_ON_Reference_Doc()
        {
            if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn, txtReferenceDocNo, txtReferenceDocNo.ID, imgbtnReferenceDocNo.ID, "", 0, "");
            }
            else if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt, txtReferenceDocNo, txtReferenceDocNo.ID, imgbtnReferenceDocNo.ID, "", 0, "");
            }

        }

        #region Set_Control_Status_Wise
        protected void Set_Control_Status_Wise()
        {
            if (Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize))
            {
                cmbRefDocType.Enabled = false;
                txtReferenceDocNo.ReadOnly = true;
                imgbtnReferenceDocNo.Enabled = false;
                btnGetDetail.Enabled = false;
            }
            else
            {
                cmbRefDocType.Enabled = true;
                txtReferenceDocNo.ReadOnly = false;
                imgbtnReferenceDocNo.Enabled = true;
                btnGetDetail.Enabled = true;

            }
        }

        #endregion

        protected void txtStorageLocationCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null;

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location, (sender as TextBox).Text.Trim(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_StorageLocationCode.ToString()), out My_DataRow,
                0, (sender as TextBox).Text, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), false, false, BL_Common.Common.Enum_SituationID.None);

            if ((grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationID].UniqueName.Contains("#")) == false)
            {
                (varGridEditableItem[pconst_grdItemInformation_StorageLocationID.Remove(pconst_grdItemInformation_StorageLocationID.Length - 1)].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            }
            else
            {
                (varGridEditableItem[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            }
            //(varGridEditableItem[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["SearchComponentButtonClicked"] = false;

            if (((varGridEditableItem[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text) != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ConvertedUnits].Controls[0] as RadNumericTextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
            }
            hdfSearchComponent.Value = "";
        }

        protected void txtStorageSectionCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageSection, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_StorageSectionCode.ToString()), out My_DataRow, 0, (sender as TextBox).Text.Trim(), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), false, true, false, false, BL_Common.Common.Enum_SituationID.None);

            if ((grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageSectionID].UniqueName.Contains("#")) == false)
            {
                (varGridEditableItem[pconst_grdItemInformation_StorageSectionID.Remove(pconst_grdItemInformation_StorageSectionID.Length - 1)].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            }
            else
            {
                (varGridEditableItem[pconst_grdItemInformation_StorageSectionID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            }

            (varGridEditableItem[pconst_grdItemInformation_StorageSectionCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_StorageSection].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["SearchComponentButtonClicked"] = false;

            if ((grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageSectionID].UniqueName.Contains("#")) == false)
            {
                if (((varGridEditableItem[pconst_grdItemInformation_StorageSectionID.Remove(pconst_grdItemInformation_StorageSectionID.Length - 1)].Controls[0] as RadNumericTextBox).Text) != "")
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_StorageBinCode].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_StorageBin].Controls[0] as TextBox));

                    }
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                }
            }
            else
            {
                if (((varGridEditableItem[pconst_grdItemInformation_StorageSectionID].Controls[0] as RadNumericTextBox).Text) != "")
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_StorageBinCode].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_StorageBin].Controls[0] as TextBox));

                    }
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                }
            }
            hdfSearchComponent.Value = "";
        }

        protected void txtStorageBinCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null;

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageBin, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_StorageBinCode.ToString()), out My_DataRow, 0, (sender as TextBox).Text.Trim(), (varGridEditableItem[pconst_grdItemInformation_StorageSectionID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_StorageSectionID].Controls[0] as RadNumericTextBox).Text, false, false, BL_Common.Common.Enum_SituationID.None);
            (varGridEditableItem[pconst_grdItemInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_StorageBinCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_StorageBin].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["SearchComponentButtonClicked"] = false;

            if (((varGridEditableItem[pconst_grdItemInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text) != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ConvertedUnits].Controls[0] as RadNumericTextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
            }
            hdfSearchComponent.Value = "";
        }

        //protected void cmbStockType_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    if ((sender as RadComboBox).SelectedValue != "" && (sender as RadComboBox).SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
        //    {
        //        ViewState["StockTypeID"] = (sender as RadComboBox).SelectedValue;
        //        //(varGridEditableItem[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).Items.Clear();

        //        BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsStockSubType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stocktype_stocksubtype_mapping, objLogin_Information.LoginLanguageID, Convert.ToByte((sender as RadComboBox).SelectedValue), false, true);

        //        //(varGridEditableItem[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).DataSource = dsStockSubType;
        //        //(varGridEditableItem[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).DataBind();
        //        //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox));
        //    }
        //    else
        //    {
        //        ViewState["StockTypeID"] = 0;
        //        //(varGridEditableItem[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).Items.Clear();
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox));
        //    }
        //}

        protected void cmbStockType_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;
            BL_Common.Grid_Common_Function.Set_StockSubType(varGridEditableItem, Convert.ToByte((varGridEditableItem[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).SelectedValue), pconst_grdItemInformation_StockSubTypeID);
            (varGridEditableItem[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, varGridEditableItem[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox);
        }

        protected void cmbStockStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            if (Convert.ToByte((varGridEditableItem[pconst_grdItemInformation_FromStockConversionStatusID].Controls[0] as RadComboBox).SelectedValue) != 0)
            {
                if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                {
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Eight, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem_Configuration, "", false, true, HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem_Configuration, objLogin_Information.LoginCompanyID, 0, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockissue_OU, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_FromStockConversionStatusID].Controls[0] as RadComboBox).SelectedValue), Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text), BL_Common.Common.Enum_SituationID.Eight);
                    (varGridEditableItem[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text = My_DataRow["PreferedStorageLocationID"].ToString();
                    (varGridEditableItem[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox).Text = My_DataRow["PreferedStorageLocationCode"].ToString();
                    (varGridEditableItem[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox).Text = My_DataRow["PreferedStorageLocation"].ToString();

                    if (Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text) != 0)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
                    }
                    else
                    {
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox));
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox));
                        }
                    }
                }

                if (Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value) != 0)
                {
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Eight, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text.ToString(), false, true, HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, 0, 0, Convert.ToByte((varGridEditableItem[pconst_grdItemInformation_FromStockConversionStatusID].Controls[0] as RadComboBox).SelectedValue), Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text), (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text.Trim(), false, false, 0, 0, 0, BL_Common.Common.Enum_SituationID.Eight);
                    (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageSectionID].UniqueName].Controls[0] as RadNumericTextBox).Text = My_DataRow["StorageSectionID"].ToString();
                    (varGridEditableItem[pconst_grdItemInformation_StorageSectionCode].Controls[0] as TextBox).Text = My_DataRow["StorageSectionCode"].ToString();
                    (varGridEditableItem[pconst_grdItemInformation_StorageSection].Controls[0] as TextBox).Text = My_DataRow["StorageSection"].ToString();
                    (varGridEditableItem[pconst_grdItemInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text = My_DataRow["StorageBinID"].ToString();
                    (varGridEditableItem[pconst_grdItemInformation_StorageBinCode].Controls[0] as TextBox).Text = My_DataRow["StorageBinCode"].ToString();
                    (varGridEditableItem[pconst_grdItemInformation_StorageBin].Controls[0] as TextBox).Text = My_DataRow["StorageBin"].ToString();

                    if (Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text) != 0)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
                    }
                    else
                    {
                        if (Convert.ToInt32((varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageSectionID].UniqueName].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageSectionID].UniqueName].Controls[0] as RadNumericTextBox).Text) != 0)
                        {
                            if (objLogin_Information.MultiLanguageSupported == true)
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_StorageBinCode].Controls[0] as TextBox));
                            }
                            else
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_StorageBin].Controls[0] as TextBox));
                            }
                        }
                        else
                        {
                            if (objLogin_Information.MultiLanguageSupported == true)
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_StorageSectionCode].Controls[0] as TextBox));
                            }
                            else
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_StorageSection].Controls[0] as TextBox));
                            }
                        }
                    }
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_FromStockConversionStatusID].Controls[0] as RadComboBox));
            }
        }

        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Set_Grid_Value_From_DataSet(0, 0, false);
            ViewState["Set_Edit_Delete_Column"] = true;
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
        }

        #region Search_For_NumberingSystem
        protected void Search_For_NumberingSystem(bool varFromOU)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (varFromOU == true)
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_Stock_Status_Conversion_OU, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);

            }
            else
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockStatusConversion_Warehouse, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, 0, 0, Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, true, true);

            }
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

                        if (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) != 0 && Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                        {
                            Search_For_NumberingSystem(true);

                            if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_Stock_Status_Conversion_OU), (Session["MM_TStockStatusConversion_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                            {
                                Set_Operation_Button();
                            }

                        }
                        else if (Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value) != 0)
                        {
                            Search_For_NumberingSystem(false);

                            if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockStatusConversion_Warehouse), (Session["MM_TStockStatusConversion_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                            {
                                Set_Operation_Button();
                            }

                        }
                        else
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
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

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_RefDocNo"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                if ((bool)ViewState["ScreenInEditMode"] == true)
                                {
                                    ViewState["RecordToBeDeleted"] = true;
                                }
                                Set_Grid_Value_From_DataSet(0, 0, true);
                                txtReferenceDocNo_TextChanged(sender, e);
                            }
                            else
                            {
                                txtReferenceDocNo.Text = ViewState["Remember_RefDocNo"].ToString();
                            }
                            ViewState["ConfirmationPostBack_RefDocNo"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtReferenceDocNo.ID.ToString(), false);
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                (Session["MM_TStockStatusConversion_Detail"] as DataSet).Tables[0].Rows.Clear();
                                Session["MM_TStockStatusConversion_Detail_Original"] = (Session["MM_TStockStatusConversion_Detail"] as DataSet).Copy();
                                grdItemInformation.Rebind();

                                if ((bool)ViewState["ScreenInEditMode"] == true)
                                {
                                    ViewState["RecordToBeDeleted"] = true;
                                }
                                hdfRefDocID.Value = "";
                                hdfRefDocReferenceID.Value = "";
                                txtReferenceDocNo.Text = "";
                                txtRefDocDate.Text = null;
                                if (cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                {
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                                }
                                else
                                {
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceDocNo);
                                }
                            }
                            else
                            {
                                cmbRefDocType.SelectedValue = ViewState["RefDocType_Old"].ToString();
                                hdfRefDocID.Value = ViewState["RefDocID_Old"].ToString();
                                hdfRefDocReferenceID.Value = ViewState["RefDocRefID_Old"].ToString();
                                txtReferenceDocNo.Text = ViewState["RefDocNo_Old"].ToString();
                                txtRefDocDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(ViewState["RefDocDate_Old"].ToString() == "" ? objLogin_Information.NullDate : Convert.ToDateTime(ViewState["RefDocDate_Old"])).ToShortDateString());

                                if (cmbRefDocType.SelectedValue != "" || cmbRefDocType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                {
                                    Open_Search_Component_Window_based_ON_Reference_Doc();
                                    txtReferenceDocNo.ReadOnly = false;
                                    rqfvReferenceDocNo.Enabled = true;
                                    imgbtnReferenceDocNo.Enabled = true;
                                    lblReferenceDocNo.Font.Bold = true;
                                    rqfvReferenceDocNo.Enabled = true;
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceDocNo);
                                }
                                else
                                {
                                    hdfRefDocID.Value = "";
                                    hdfRefDocReferenceID.Value = "";
                                    txtReferenceDocNo.Text = "";
                                    txtRefDocDate.Text = null;
                                    txtReferenceDocNo.ReadOnly = true;
                                    rqfvReferenceDocNo.Enabled = false;
                                    imgbtnReferenceDocNo.Enabled = false;
                                    lblReferenceDocNo.Font.Bold = false;
                                    //Set_Focus_To_Next_Control(cmbRefDocType);

                                }

                            }
                            ViewState["ConfirmationPostBack"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbRefDocType.ID.ToString(), false);
                        }
                        else if (Convert.ToBoolean(ViewState["ConfirmationPostBack_OU"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                hdfOrganizationUnitID.Value = "";
                                txtOrganizationUnitCode.Text = "";
                                txtOrganizationUnit.Text = "";
                                hdfOUCalendarStartingDate.Value = "";
                                hdfOUStockIsManagedInSubDivision.Value = "";
                                txtWareHouseCode.ReadOnly = false;
                                imgbtnWareHouseCode.Enabled = true;
                                (Session["MM_TStockStatusConversion_Detail"] as DataSet).Tables[0].Rows.Clear();
                                grdItemInformation.DataSource = (Session["MM_TStockStatusConversion_Detail"] as DataSet).Tables[0];
                                grdItemInformation.DataBind();
                                SetGridColumn(false, false);
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);

                            }
                            else
                            {

                                hdfOrganizationUnitID.Value = ViewState["OrganizationUnitID"].ToString();
                                txtOrganizationUnitCode.Text = ViewState["OrganizationUnitCode"].ToString();
                                txtOrganizationUnit.Text = ViewState["OrganizationUnit"].ToString();
                                hdfOUCalendarStartingDate.Value = ViewState["OUCalendarStartingDate"].ToString();
                                hdfOUStockIsManagedInSubDivision.Value = true.ToString();
                            }
                            Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                            ViewState["ConfirmationPostBack_OU"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtOrganizationUnitCode.ID.ToString(), false);

                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_WH"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                hdfWarehouseID.Value = "";
                                txtWareHouseCode.Text = "";
                                txtWareHouse.Text = "";
                                hdfWarehouseCalendarStartingDate.Value = "";
                                hdfStockIsManagedInSubDivision.Value = "";
                                txtOrganizationUnitCode.ReadOnly = false;
                                imgbtnWareHouseCode.Enabled = true;
                                (Session["MM_TStockStatusConversion_Detail"] as DataSet).Tables[0].Rows.Clear();
                                grdItemInformation.DataSource = (Session["MM_TStockStatusConversion_Detail"] as DataSet).Tables[0];
                                grdItemInformation.DataBind();
                                SetGridColumn(false, false);
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);

                            }
                            else
                            {

                                hdfWarehouseID.Value = ViewState["WarehouseID"].ToString();
                                txtWareHouseCode.Text = ViewState["WarehouseCode"].ToString();
                                txtWareHouse.Text = ViewState["Warehouse"].ToString();
                                hdfWarehouseCalendarStartingDate.Value = ViewState["WHCalendarStartingDate"].ToString();
                                hdfStockIsManagedInSubDivision.Value = ViewState["WHStockIsManagedInSubDivision"].ToString();
                            }
                            Set_Focus_To_Next_Control(txtWareHouseCode);
                            ViewState["ConfirmationPostBack_WH"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtWareHouseCode.ID.ToString(), false);


                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Save"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnSave.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                txtStockStatusConversionNo.Text = ViewState["StockStatusConversionNo"].ToString();
                                ViewState["Search_From_TextChange"] = true;
                                btnSearch_Click(sender, e);
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["StockStatusConversionNo"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["StockStatusConversionNo"];
                                }
                            }
                            else
                            {
                                Clear_Page_Control(true);
                                Set_Operation_Button();
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["StockStatusConversionNo"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["StockStatusConversionNo"];
                                }
                            }
                            ViewState["StockStatusConversionNo"] = "";
                            ViewState["ConfirmationPostBack_Save"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                    }
                    break;

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockStatusConversion);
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
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockStatusConversion:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Stock_Status_Conversion_OU:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockStatusConversion_Warehouse:
                                        {
                                            if (varSearchComponent[2].ToString() == txtStockStatusConversionNo.ID.ToString())
                                            {
                                                varControlArrayList.Add(txtStockStatusConversionNo);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (txtStockStatusConversionNo.Text != "")
                                                {
                                                    ViewState["Search_From_TextChange"] = true;
                                                    btnSearch_Click(sender, e);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStockStatusConversionNo);
                                                }
                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse:
                                        {
                                            if (varSearchComponent[2].ToString() == txtWareHouseCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfWarehouseID);
                                                varControlArrayList.Add(txtWareHouseCode);
                                                varControlArrayList.Add(txtWareHouse);
                                                varControlArrayList.Add(hdfWarehouseCalendarStartingDate);
                                                varControlArrayList.Add(hdfStockIsManagedInSubDivision);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_6, varSearchComponent.Length);
                                                ViewState["StockIsManagedInSubDivision"] = hdfStockIsManagedInSubDivision.Value;
                                                if (hdfWarehouseID.Value != "")
                                                {
                                                    cmbNumberingSystem.Items.Clear();
                                                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockStatusConversion_Warehouse, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, true, true);
                                                    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                    {
                                                        txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                                                        Set_Numbering_System_ViewState();
                                                        Set_Operation_Button();
                                                    }
                                                    else
                                                    {
                                                        cmbNumberingSystem.Items.Clear();
                                                        txtNumberingSystem.Text = "";
                                                    }


                                                    if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockStatusConversion_Warehouse), (Session["MM_TStockStatusConversion_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                    {
                                                        Set_Operation_Button();
                                                    }

                                                    hdfOrganizationUnitID.Value = "";
                                                    txtOrganizationUnitCode.Text = "";
                                                    txtOrganizationUnit.Text = "";
                                                    hdfOUCalendarStartingDate.Value = "";

                                                    txtOrganizationUnitCode.ReadOnly = true;
                                                    imgbtnOrganizationUnit.Enabled = false;

                                                    lblWareHouse.Font.Bold = true;
                                                    lblOrganizationUnit.Font.Bold = false;
                                                    rqfvOrganizationUnitCode.Enabled = false;
                                                    SetGridColumn(false, true);
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStockStatusConversionNo);
                                                }
                                                else
                                                {
                                                    if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) == 0)
                                                    {
                                                        lblWareHouse.Font.Bold = false;
                                                        lblOrganizationUnit.Font.Bold = false;
                                                    }
                                                    rqfvOrganizationUnitCode.Enabled = true;
                                                    //txtOrganizationUnitCode.ReadOnly = false;
                                                    //imgbtnOrganizationUnit.Enabled = true;
                                                    SetGridColumn(false, false);
                                                    cmbNumberingSystem.Items.Clear();
                                                    txtNumberingSystem.Text = "";
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWareHouseCode);

                                                }
                                                Set_Focus_To_Next_Control(txtWareHouseCode);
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
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);

                                                if (hdfOrganizationUnitID.Value != "")
                                                {
                                                    cmbNumberingSystem.Items.Clear();
                                                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_Stock_Status_Conversion_OU, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                                                    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                    {
                                                        txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                                                        Set_Numbering_System_ViewState();
                                                        Set_Operation_Button();
                                                    }
                                                    else
                                                    {
                                                        cmbNumberingSystem.Items.Clear();
                                                        txtNumberingSystem.Text = "";
                                                    }

                                                    if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_Stock_Status_Conversion_OU), (Session["MM_TStockStatusConversion_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                    {
                                                        Set_Operation_Button();
                                                    }


                                                    hdfWarehouseID.Value = "";
                                                    txtWareHouseCode.Text = "";
                                                    txtWareHouse.Text = "";
                                                    hdfWarehouseCalendarStartingDate.Value = "";
                                                    hdfStockIsManagedInSubDivision.Value = "";

                                                    txtWareHouseCode.ReadOnly = true;
                                                    imgbtnWareHouseCode.Enabled = false;
                                                    lblWareHouse.Font.Bold = false;
                                                    txtWareHouseCode.ReadOnly = true;
                                                    imgbtnWareHouseCode.Enabled = false;

                                                    lblOrganizationUnit.Font.Bold = true;
                                                    lblWareHouse.Font.Bold = false;
                                                    SetGridColumn(true, false);
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStockStatusConversionNo);
                                                }
                                                else
                                                {
                                                    if (Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value) == 0)
                                                    {
                                                        lblWareHouse.Font.Bold = false;
                                                        lblOrganizationUnit.Font.Bold = false;
                                                    }
                                                    //txtWareHouseCode.ReadOnly = false;
                                                    //imgbtnWareHouseCode.Enabled = true;
                                                    cmbNumberingSystem.Items.Clear();
                                                    txtNumberingSystem.Text = "";
                                                    SetGridColumn(false, false);
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                                }
                                                Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany:
                                        {
                                            if (varSearchComponent[2].ToString() == txtCompanyCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfCompanyID);
                                                varControlArrayList.Add(txtCompanyCode);
                                                varControlArrayList.Add(txtCompany);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                if (hdfCompanyID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockStatusConversion_Warehouse, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, true, true);
                                                    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                    {
                                                        txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                                                        Set_Numbering_System_ViewState();
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                                                    }
                                                    else
                                                    {
                                                        cmbNumberingSystem.Items.Clear();
                                                        txtNumberingSystem.Text = "";
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                                                    }

                                                }
                                                else
                                                {
                                                    cmbNumberingSystem.Items.Clear();
                                                    txtNumberingSystem.Text = "";
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                                                }

                                                Set_Focus_To_Next_Control(txtCompanyCode);
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn:
                                        {
                                            if (varSearchComponent[2].ToString() == txtReferenceDocNo.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfRefDocID);
                                                varControlArrayList.Add(hdfRefDocReferenceID);
                                                varControlArrayList.Add(txtReferenceDocNo);
                                                varControlArrayList.Add(txtRefDocDate);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                if (txtReferenceDocNo.Text != "")
                                                {
                                                    ViewState["Search_From_TextChange"] = true;
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceDocNo);
                                                }
                                            }

                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt:
                                        {
                                            if (varSearchComponent[2].ToString() == txtReferenceDocNo.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfRefDocID);
                                                varControlArrayList.Add(hdfRefDocReferenceID);
                                                varControlArrayList.Add(txtReferenceDocNo);
                                                varControlArrayList.Add(txtRefDocDate);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                                if (txtReferenceDocNo.Text != "")
                                                {
                                                    ViewState["Search_From_TextChange"] = true;
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceDocNo);
                                                }
                                            }

                                        }
                                        break;

                                    //case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem:
                                    //    {
                                    //        if (hdfSearchComponent.Value != "")
                                    //        {
                                    //            if (varSearchComponent_Grid[2] == grdItemInformation.ID)
                                    //            {
                                    //                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                                    //                if (varSearchComponent[2].ToString() == pconst_grdItemInformation_ItemCode)
                                    //                {
                                    //                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox);
                                    //                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox);
                                    //                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_Item].Controls[0] as TextBox);
                                    //                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox);
                                    //                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox);
                                    //                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox);
                                    //                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox);
                                    //                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemTypeID].Controls[0] as RadNumericTextBox);

                                    //                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);
                                    //                    hdfSearchComponent.Value = "";

                                    //                    if ((Convert.ToBoolean(((e1.Item as GridEditableItem)[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked)) == false)
                                    //                    {
                                    //                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ConvertedUnits].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 0;
                                    //                    }
                                    //                    else
                                    //                    {
                                    //                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ConvertedUnits].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 2;

                                    //                    }
                                    //                    hdfSearchComponent.Value = "";

                                    //                    //if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text != "")
                                    //                    //{
                                    //                    //    SearchForStorage(Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text), (e1.Item as GridEditableItem));
                                    //                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox));
                                    //                    //}
                                    //                    //else
                                    //                    //{
                                    //                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox));
                                    //                    //}
                                    //                    Session["grdItemInformation_Row"] = null;
                                    //                }
                                    //            }
                                    //        }
                                    //    }
                                    //    break;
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
                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                        BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, (e1.Item as GridEditableItem), ((e1.Item as GridEditableItem)[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_ConvertedUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);

                                                        hdfSearchComponent.Value = "";

                                                        DataRow My_DataRow;
                                                        if ((((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text) != "" && ((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text != "")
                                                        {
                                                            if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                                                            {
                                                                if (objLogin_Information.MultiLanguageSupported == true)
                                                                {
                                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox));
                                                                }
                                                                else
                                                                {
                                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox));

                                                                }
                                                            }
                                                            else if (Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value) != 0)
                                                            {
                                                                if (objLogin_Information.MultiLanguageSupported == true)
                                                                {
                                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageSectionCode].Controls[0] as TextBox));
                                                                }
                                                                else
                                                                {
                                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageSection].Controls[0] as TextBox));

                                                                }
                                                            }

                                                            if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                                                            {
                                                                if (Convert.ToInt32(((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName].Controls[0] as RadNumericTextBox).Text) != 0)
                                                                {
                                                                    if (Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text) == 0)
                                                                    {
                                                                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Eight, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem_Configuration, Convert.ToString(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text), false, true, HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem_Configuration, objLogin_Information.LoginCompanyID, 0, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockStatusConversion, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_FromStockConversionStatusID].Controls[0] as RadComboBox).SelectedValue), Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text), BL_Common.Common.Enum_SituationID.Eight);

                                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text = My_DataRow["PreferedStorageLocationID"].ToString();
                                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox).Text = My_DataRow["PreferedStorageLocationCode"].ToString();
                                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox).Text = My_DataRow["PreferedStorageLocation"].ToString();


                                                                        if (Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text) != 0)
                                                                        {
                                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ConvertedUnits].Controls[0] as RadNumericTextBox));
                                                                        }
                                                                    }
                                                                }
                                                            }

                                                            if (Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value) != 0)
                                                            {
                                                                if (hdfStockIsManagedInSubDivision.Value == "" ? false : Convert.ToBoolean(hdfStockIsManagedInSubDivision.Value) == true)
                                                                {
                                                                    if (Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageSectionID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageSectionID].Controls[0] as RadNumericTextBox).Text) == 0)
                                                                    {
                                                                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Eight, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, "", false, true, HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, 0, 0, Convert.ToByte(((e1.Item as GridEditableItem)[pconst_grdItemInformation_FromStockConversionStatusID].Controls[0] as RadComboBox).SelectedValue), Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text), "", false, false, 0, 0, 0, BL_Common.Common.Enum_SituationID.Eight);
                                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageSectionID].Controls[0] as RadNumericTextBox).Text = My_DataRow["StorageSectionID"].ToString();
                                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageSectionCode].Controls[0] as TextBox).Text = My_DataRow["StorageSectionCode"].ToString();
                                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageSection].Controls[0] as TextBox).Text = My_DataRow["StorageSection"].ToString();
                                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text = My_DataRow["StorageBinID"].ToString();
                                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageBinCode].Controls[0] as TextBox).Text = My_DataRow["StorageBinCode"].ToString();
                                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageBin].Controls[0] as TextBox).Text = My_DataRow["StorageBin"].ToString();

                                                                        if (Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text) != 0)
                                                                        {
                                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ConvertedUnits].Controls[0] as RadNumericTextBox));
                                                                        }
                                                                        else
                                                                        {
                                                                            if (Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageSectionID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageSectionID].Controls[0] as RadNumericTextBox).Text) != 0)
                                                                            {
                                                                                if (objLogin_Information.MultiLanguageSupported == true)
                                                                                {
                                                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageBinCode].Controls[0] as TextBox));
                                                                                }
                                                                                else
                                                                                {
                                                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageBin].Controls[0] as TextBox));
                                                                                }
                                                                            }
                                                                        }
                                                                    }
                                                                }
                                                            }
                                                            BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session, grdItemInformation, ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemCode].UniqueName].Controls[0] as TextBox).Text, ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).Text);
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox);
                                                        }
                                                    }
                                                    Session["grdItemInformation_Row"] = null;
                                                }
                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype:
                                        {
                                            if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent_Grid[2] == grdItemInformation.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdItemInformation_ReasonUserDefineTypeCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReasonUserDefineTypeID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReasonUserDefineTypeCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReasonUserDefineType].Controls[0] as TextBox);
                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                        hdfSearchComponent.Value = "";
                                                        if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReasonUserDefineTypeID].Controls[0] as RadNumericTextBox).Text != "")
                                                        {

                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_EmployeeCode].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Employee].Controls[0] as TextBox));

                                                            }
                                                        }
                                                        else
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReasonUserDefineTypeCode].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReasonUserDefineType].Controls[0] as TextBox));

                                                            }
                                                        }
                                                    }
                                                    Session["grdItemInformation_Row"] = null;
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
                                                        if ((Convert.ToBoolean(((e1.Item as GridEditableItem)[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked)) == false)
                                                        {
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ConvertedUnits].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 0;


                                                        }
                                                        else
                                                        {
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ConvertedUnits].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 2;


                                                        }
                                                        hdfSearchComponent.Value = "";

                                                        if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text != "")
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox));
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


                                                    }
                                                    Session["grdItemInformation_Row"] = null;
                                                }

                                            }

                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location:
                                        {
                                            if (varSearchComponent_Grid[2] == grdItemInformation.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdItemInformation_StorageLocationCode)
                                                {
                                                    //varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox);
                                                    if ((grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationID].UniqueName.Contains("#")) == false)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocationID.Remove(pconst_grdItemInformation_StorageLocationID.Length - 1)].Controls[0] as RadNumericTextBox);
                                                    }
                                                    else
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox);
                                                    }
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    hdfSearchComponent.Value = "";


                                                    if ((grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationID].UniqueName.Contains("#")) == false)
                                                    {
                                                        if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocationID.Remove(pconst_grdItemInformation_StorageLocationID.Length - 1)].Controls[0] as RadNumericTextBox).Text == "")
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox));
                                                            }


                                                        }
                                                        else
                                                        {

                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Remark1].Controls[0] as TextBox));
                                                        }

                                                    }
                                                    else
                                                    {
                                                        if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text == "")
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox));
                                                            }
                                                        }
                                                        else
                                                        {

                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Remark1].Controls[0] as TextBox));

                                                        }
                                                    }
                                                }
                                                Session["grdItemInformation_Row"] = null;
                                            }
                                        }
                                        break;


                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageSection:
                                        {
                                            if (varSearchComponent_Grid[2] == grdItemInformation.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdItemInformation_StorageSectionCode)
                                                {
                                                    if ((grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageSectionID].UniqueName.Contains("#")) == false)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageSectionID.Remove(pconst_grdItemInformation_StorageSectionID.Length - 1)].Controls[0] as RadNumericTextBox);
                                                    }
                                                    else
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageSectionID].Controls[0] as RadNumericTextBox);
                                                    }
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageSectionCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageSection].Controls[0] as TextBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    hdfSearchComponent.Value = "";
                                                    if ((grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageSectionID].UniqueName.Contains("#")) == false)
                                                    {
                                                        if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageSectionID.Remove(pconst_grdItemInformation_StorageSectionID.Length - 1)].Controls[0] as RadNumericTextBox).Text == "")
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageSectionCode].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageSection].Controls[0] as TextBox));
                                                            }


                                                        }
                                                        else
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageBinCode].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageBin].Controls[0] as TextBox));
                                                            }
                                                        }
                                                    }
                                                    else
                                                    {
                                                        if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageSectionID].Controls[0] as RadNumericTextBox).Text == "")
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageSectionCode].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageSection].Controls[0] as TextBox));
                                                            }


                                                        }
                                                        else
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageBinCode].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageBin].Controls[0] as TextBox));
                                                            }
                                                        }
                                                    }
                                                }
                                                Session["grdItemInformation_Row"] = null;
                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageBin:
                                        {
                                            if (varSearchComponent_Grid[2] == grdItemInformation.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdItemInformation_StorageBinCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageBinID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageBinCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageBin].Controls[0] as TextBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    hdfSearchComponent.Value = "";

                                                    if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text == "")
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageBinCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageBin].Controls[0] as TextBox));
                                                        }
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdItemInformation_ConvertedUnits].Controls[0] as RadNumericTextBox);
                                                    }
                                                }
                                                Session["grdItemInformation_Row"] = null;
                                            }
                                        }
                                        break;


                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                        {
                                            if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent_Grid[2] == grdItemInformation.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdItemInformation_EmployeeCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_EmployeeID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_EmployeeCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_Employee].Controls[0] as TextBox);
                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                        hdfSearchComponent.Value = "";
                                                        if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_EmployeeID].Controls[0] as RadNumericTextBox).Text == "")
                                                        {

                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_EmployeeCode].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Employee].Controls[0] as TextBox));
                                                            }


                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Remark].Controls[0] as RadDatePicker));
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
                    Set_Focus_To_Next_Control(sender as TextBox);
                    Set_Calendar_Property(sender as TextBox, varSelectedDate);
                }
            }
            catch
            {
                (sender as TextBox).Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                throw;
            }
        }

        private void Set_Calendar_Property(object sender, DateTime varDate)
        {
            if ((sender as TextBox).ID == txtStockStatusConversionDate.ID)
            {
                calStockStatusConversionDate.VisibleDate = varDate;
                calStockStatusConversionDate.SelectedDate = varDate;
            }
            else if ((sender as TextBox).ID == txtEntryDate.ID)
            {
                calEntryDate.VisibleDate = varDate;
                calEntryDate.SelectedDate = varDate;
            }
        }

        protected void calStockStatusConversionDate_SelectionChanged(object sender, EventArgs e)
        {
            pceStockAdjustmentDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, calStockStatusConversionDate.SelectedDate.ToShortDateString()));
            Set_Focus_To_Next_Control(txtStockStatusConversionDate);
        }

        protected void calEntryDate_SelectionChanged(object sender, EventArgs e)
        {
            pceEntryDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, calEntryDate.SelectedDate.ToShortDateString()));
            Set_Focus_To_Next_Control(txtEntryDate);
        }
    }
}

