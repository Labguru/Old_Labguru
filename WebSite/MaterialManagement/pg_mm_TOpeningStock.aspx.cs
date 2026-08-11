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
using Telerik.Web.UI.Grid;
using System.Collections;
using CrystalDecisions.CrystalReports.Engine;
using AjaxControlToolkit;
namespace DentaSoft.MaterialManagement
{
    public partial class pg_mm_TOpeningStock : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_MM_TOpeningStock = 0;
        const byte pconstDataSet_Table_MM_TOpeningStockDetail = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_MaterialManagement objWS_MaterialManagement;

        WS_DentaSoft.WS_Finance objWS_Finance;
        // WS_DentaSoft.WS_Logistic objWS_Logistic;
        WS_DentaSoft.WS_Common objWS_Common;
        WS_DentaSoft.WS_Reports objWS_Report;
        int pvarDataSet_RowCounter;
        //Grid New Code
        //*** Changes required grid column uniquename constants
        const string pconst_grdOpeningStockInformation_Edit = "Edit";
        const string pconst_grdOpeningStockInformation_Delete = "Delete";
        const string pconst_grdOpeningStockInformation_SerialNo = "SerialNo";
        const string pconst_grdOpeningStockInformation_OpeningStockDetailID = "OpeningStockDetailID";
        const string pconst_grdOpeningStockInformation_ReferenceID = "ReferenceID";
        const string pconst_grdOpeningStockInformation_OpeningStockID = "OpeningStockID";
        const string pconst_grdOpeningStockInformation_ItemID = "ItemID#";
        const string pconst_grdOpeningStockInformation_ItemCode = "ItemCode";
        const string pconst_grdOpeningStockInformation_Item = "Item";
        const string pconst_grdOpeningStockInformation_ClassManagementID = "ClassManagementID";
        const string pconst_grdOpeningStockInformation_UOMID = "UOMID#";
        const string pconst_grdOpeningStockInformation_UOMCode = "UOMCode@";
        const string pconst_grdOpeningStockInformation_UOM = "UOM$";
        const string pconst_grdOpeningStockInformation_DecimalAllowed = "DecimalAllowed";
        const string pconst_grdOpeningStockInformation_StockTypeID = "StockTypeID#";
        const string pconst_grdOpeningStockInformation_StockType = "StockType";
        const string pconst_grdOpeningStockInformation_StockSubTypeID = "StockSubTypeID#";
        const string pconst_grdOpeningStockInformation_StockSubType = "StockSubType";
        const string pconst_grdOpeningStockInformation_StockStatusID = "StockStatusID#";
        const string pconst_grdOpeningStockInformation_StockStatus = "StockStatus";
        const string pconst_grdOpeningStockInformation_StorageLocationID = "StorageLocationID#";
        const string pconst_grdOpeningStockInformation_StorageLocationCode = "StorageLocationCode@";
        const string pconst_grdOpeningStockInformation_StorageLocation = "StorageLocation";
        const string pconst_grdOpeningStockInformation_StorageSectionID = "StorageSectionID#";
        const string pconst_grdOpeningStockInformation_StorageSectionCode = "StorageSectionCode@";
        const string pconst_grdOpeningStockInformation_StorageSection = "StorageSection";
        const string pconst_grdOpeningStockInformation_StorageBinID = "StorageBinID";
        const string pconst_grdOpeningStockInformation_StorageBinCode = "StorageBinCode@";
        const string pconst_grdOpeningStockInformation_StorageBin = "StorageBin";
        const string pconst_grdOpeningStockInformation_OpeningUnits = "OpeningUnits#";
        const string pconst_grdOpeningStockInformation_TotalOpeningUnits = "OpeningUnits";
        const string pconst_grdOpeningStockInformation_CostPrice = "CostPrice";
        const string pconst_grdOpeningStockInformation_OpeningValue = "OpeningValue";
        const string pconst_grdOpeningStockInformation_CostingMethodID = "CostingMethodID";
        const string pconst_grdOpeningStockInformation_CostingMethod = "CostingMethod";
        const string pconst_grdOpeningStockInformation_Remark = "Remark";
        const string pconst_grdOpeningStockInformation_Remark1 = "Remark1";
        const string pconst_grdOpeningStockInformation_CreatedBy = "CreatedBy";
        const string pconst_grdOpeningStockInformation_CreationDate = "CreationDate";
        const string pconst_grdOpeningStockInformation_ModifyBy = "ModifyBy";
        const string pconst_grdOpeningStockInformation_ModificationDate = "ModificationDate";

        //*** Changes required grid column index constants
        const int pconst_grdOpeningStockInformation_ColIndex_Edit = 0;
        const int pconst_grdOpeningStockInformation_ColIndex_Delete = 1;
        const int pconst_grdOpeningStockInformation_ColIndex_SerialNo = 2;
        const int pconst_grdOpeningStockInformation_ColIndex_OpeningStockDetailID = 3;
        const int pconst_grdOpeningStockInformation_ColIndex_ReferenceID = 4;
        const int pconst_grdOpeningStockInformation_ColIndex_OpeningStockID = 5;
        const int pconst_grdOpeningStockInformation_ColIndex_ItemID = 6;
        const int pconst_grdOpeningStockInformation_ColIndex_ItemCode = 7;
        const int pconst_grdOpeningStockInformation_ColIndex_Item = 8;
        const int pconst_grdOpeningStockInformation_ColIndex_ClassManagementID = 9;
        const int pconst_grdOpeningStockInformation_ColIndex_UOMID = 10;
        const int pconst_grdOpeningStockInformation_ColIndex_UOMCode = 11;
        const int pconst_grdOpeningStockInformation_ColIndex_UOM = 12;
        const int pconst_grdOpeningStockInformation_ColIndex_DecimalAllowed = 13;
        const int pconst_grdOpeningStockInformation_ColIndex_StockTypeID = 14;
        const int pconst_grdOpeningStockInformation_ColIndex_StockType = 15;
        const int pconst_grdOpeningStockInformation_ColIndex_StockSubTypeID = 16;
        const int pconst_grdOpeningStockInformation_ColIndex_StockSubType = 17;
        const int pconst_grdOpeningStockInformation_ColIndex_StockStatusID = 18;
        const int pconst_grdOpeningStockInformation_ColIndex_StockStatus = 19;
        const int pconst_grdOpeningStockInformation_ColIndex_StorageLocationID = 20;
        const int pconst_grdOpeningStockInformation_ColIndex_StorageLocationCode = 21;
        const int pconst_grdOpeningStockInformation_ColIndex_StorageLocation = 22;
        const int pconst_grdOpeningStockInformation_ColIndex_StorageSectionID = 23;
        const int pconst_grdOpeningStockInformation_ColIndex_StorageSectionCode = 24;
        const int pconst_grdOpeningStockInformation_ColIndex_StorageSection = 25;
        const int pconst_grdOpeningStockInformation_ColIndex_StorageBinID = 26;
        const int pconst_grdOpeningStockInformation_ColIndex_StorageBinCode = 27;
        const int pconst_grdOpeningStockInformation_ColIndex_StorageBin = 28;
        const int pconst_grdOpeningStockInformation_ColIndex_OpeningUnits = 29;
        const int pconst_grdOpeningStockInformation_ColIndex_CostPrice = 30;
        const int pconst_grdOpeningStockInformation_ColIndex_OpeningValue = 31;
        const int pconst_grdOpeningStockInformation_ColIndex_CostingMethodID = 32;
        const int pconst_grdOpeningStockInformation_ColIndex_CostingMethod = 33;
        const int pconst_grdOpeningStockInformation_ColIndex_Remark = 34;
        const int pconst_grdOpeningStockInformation_ColIndex_Remark1 = 35;
        const int pconst_grdOpeningStockInformation_ColIndex_CreatedBy = 36;
        const int pconst_grdOpeningStockInformation_ColIndex_CreationDate = 37;
        const int pconst_grdOpeningStockInformation_ColIndex_ModifyBy = 38;
        const int pconst_grdOpeningStockInformation_ColIndex_ModificationDate = 39;

        //Grid New Code

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes

                rqfvCompanyCode.ErrorMessage = (ViewState["MM_TOpeningStock_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour]["Description"].ToString();
                rqfvOrganizationUnitCode.ErrorMessage = (ViewState["MM_TOpeningStock_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvNumberingSystem.ErrorMessage = (ViewState["MM_TOpeningStock_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvOpeningStockNo.ErrorMessage = (ViewState["MM_TOpeningStock_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvOpeningStockDate.ErrorMessage = (ViewState["MM_TOpeningStock_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvEntryDate.ErrorMessage = (ViewState["MM_TOpeningStock_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                rqfvStatus.ErrorMessage = (ViewState["MM_TOpeningStock_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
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
                BL_Common.Form_Common_Method.Set_Navigate_Button((ViewState["MM_TOpeningStock_DataSet"] == null ? null : (ViewState["MM_TOpeningStock_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TOpeningStock]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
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
            objWS_Finance = new WS_DentaSoft.WS_Finance();
            objWS_Common = new WS_DentaSoft.WS_Common();
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["MM_TOpeningStock_Detail"];

            //DateTime varEffectiveFrom;
            //DateTime varEffectiveTo;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize ? true : false), false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["MM_TOpeningStock_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                byte varSituationID = (byte)BL_Common.Common.Enum_SituationID.None;
                Page page = HttpContext.Current.CurrentHandler as Page;

                DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock)] as DataSet);

                if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Material_Management), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock), Convert.ToInt32(ViewState["OpeningStockID"]), Convert.ToInt32(ViewState["ReferenceID"]), varSituationID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnLanguage);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock)] = SQL_MyDataSet_MultiLanguage_Information;


                if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled)))
                {
                    bool varValid = true;
                    varValid = objWS_MaterialManagement.Check_For_MM_CommonValidations((short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock_OU,
                        Convert.ToInt32(ViewState["OpeningStockID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(cmbStatus.SelectedValue), 0, 0, 0, 0, Convert.ToDateTime(dtpOpeningStockDate.SelectedDate), 1);
                    if (varValid == false)
                    {
                        ajxmngr.Alert("Record Cannot be Cancelled as Item Units has been Consumed.");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }

                if (cmbStatus.SelectedValue != Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled)))
                {
                    if (Convert.ToDateTime(dtpOpeningStockDate.SelectedDate) > objLogin_Information.ServerDate.Date)
                    {
                        ajxmngr.Alert(lblOpeningStockDate.Text + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ServerDateViolation]["Description"].ToString());
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    else if (Convert.ToDateTime(dtpOpeningStockDate.SelectedDate) < objLogin_Information.LoginFinYearStartingDate.Date || Convert.ToDateTime(dtpOpeningStockDate.SelectedDate) > objLogin_Information.LoginFinYearEndingDate.Date)
                    {
                        ajxmngr.Alert(lblOpeningStockDate.Text + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_FinacialYearDateViolation]["Description"].ToString());
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    else if (BL_Common.Form_Common_Method.Check_Admin_MInformationLocking_For_Date(Convert.ToDateTime(dtpOpeningStockDate.SelectedDate), objLogin_Information.LoginReferenceID) == true)
                    {
                        ajxmngr.Alert(lblOpeningStockDate.Text + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InformationLocking_Date_Clash]["Description"].ToString());
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (BL_Common.Form_Common_Method.EntryDate_Validation_New(Session, ajxmngr, lblEntryDate, lblOpeningStockDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(dtpEntryDate.SelectedDate), objLogin_Information.NullDate, Convert.ToDateTime(dtpOpeningStockDate.SelectedDate)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdOpeningStockInformation, false) == false)
                    {
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["MM_TOpeningStock_Detail"] as DataSet).Tables[0], pconst_grdOpeningStockInformation_ItemCode, pconst_grdOpeningStockInformation_Delete, false) == false)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdOpeningStockInformation);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                    {
                        if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdOpeningStockInformation, (ViewState["MM_TOpeningStock_Detail"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdOpeningStockInformation_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdOpeningStockInformation_ColIndex_ItemID, pconst_grdOpeningStockInformation_ColIndex_StockTypeID, pconst_grdOpeningStockInformation_ColIndex_StockSubTypeID, pconst_grdOpeningStockInformation_ColIndex_StockStatusID, pconst_grdOpeningStockInformation_ColIndex_StorageLocationID) == false)
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdOpeningStockInformation);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                    else if (Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value) != 0)
                    {
                        if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdOpeningStockInformation, (ViewState["MM_TOpeningStock_Detail"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdOpeningStockInformation_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdOpeningStockInformation_ColIndex_ItemID, pconst_grdOpeningStockInformation_ColIndex_StockTypeID, pconst_grdOpeningStockInformation_ColIndex_StockSubTypeID, pconst_grdOpeningStockInformation_ColIndex_StockStatusID, pconst_grdOpeningStockInformation_ColIndex_StorageSectionID, pconst_grdOpeningStockInformation_ColIndex_StorageBinID) == false)
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdOpeningStockInformation);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }


                    /*Autorize  Validation for Grid */
                    if ((cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize))) || (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize))
                    {
                        int varReturnValue = 0;
                        varReturnValue = objWS_MaterialManagement.MM_TOpeningStock_SavingValidations(Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                            Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value));

                        switch (varReturnValue)
                        {
                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen:
                                {
                                    ajxmngr.Alert((ViewState["MM_TOpeningStock_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen:
                                {
                                    ajxmngr.Alert((ViewState["MM_TOpeningStock_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix:
                                {
                                    ajxmngr.Alert((ViewState["MM_TOpeningStock_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWareHouseCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                        }

                        int varOutputRowCounter = 0;
                        decimal varMinimumRate = 0;
                        decimal varMaximumRate = 0;
                        varReturnValue = objWS_Common.Saving_Validation(BL_Common.Common.Enum_GridType.EditDelete, BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock, (ViewState["MM_TOpeningStock_Detail"] as DataSet).Tables[0], true, Convert.ToDateTime(dtpOpeningStockDate.SelectedDate), (byte)objLogin_Information.LocalCurrencyID, objLogin_Information.LoginReferenceID, 0, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value),
                                        Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                                        Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value),
                                        0, 0, 0, 0, 0, 0, 0, 0, false, out varOutputRowCounter, out varMaximumRate, out varMinimumRate);

                        switch (varReturnValue)
                        {
                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen:
                                {
                                    ajxmngr.Alert((ViewState["MM_TOpeningStock_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdOpeningStockInformation, varOutputRowCounter, pconst_grdOpeningStockInformation_ItemCode, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Item:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Item]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdOpeningStockInformation, varOutputRowCounter, pconst_grdOpeningStockInformation_ItemCode, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_UserRights_For_Item:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_UserRights_For_Item]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdOpeningStockInformation, varOutputRowCounter, pconst_grdOpeningStockInformation_ItemCode, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemLocked:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemLocked]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdOpeningStockInformation, varOutputRowCounter, pconst_grdOpeningStockInformation_ItemCode, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_OrgUnit:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_OrgUnit]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdOpeningStockInformation, varOutputRowCounter, pconst_grdOpeningStockInformation_ItemCode, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_Warehouse:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_Warehouse]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdOpeningStockInformation, varOutputRowCounter, pconst_grdOpeningStockInformation_ItemCode, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NotAllow_NegativeStock:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NotAllow_NegativeStock]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdOpeningStockInformation, varOutputRowCounter, pconst_grdOpeningStockInformation_OpeningUnits, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Unit_Of_Measure:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Unit_Of_Measure]["Description"].ToString());
                                    if (objLogin_Information.MultiLanguageSupported == true)
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdOpeningStockInformation, varOutputRowCounter, pconst_grdOpeningStockInformation_UOMCode, true);
                                    }
                                    else
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdOpeningStockInformation, varOutputRowCounter, pconst_grdOpeningStockInformation_UOM, true);
                                    }
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }

                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UOM_NotConvertible:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UOM_NotConvertible]["Description"].ToString());
                                    if (objLogin_Information.MultiLanguageSupported == true)
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdOpeningStockInformation, varOutputRowCounter, pconst_grdOpeningStockInformation_UOMCode, true);
                                    }
                                    else
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdOpeningStockInformation, varOutputRowCounter, pconst_grdOpeningStockInformation_UOM, true);
                                    }
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Account_For_Item:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Account_For_Item]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdOpeningStockInformation, varOutputRowCounter, pconst_grdOpeningStockInformation_ItemCode, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                        }
                    }
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["MM_TOpeningStock_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["MM_TOpeningStock_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton, true);
                Set_Navigate_Button();
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton, (ViewState["MM_TOpeningStock_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(Request.QueryString["SSCID"]), txtOpeningStockNo, txtOpeningStockNo.ID, imgbtnOpeningStock.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtCompanyCode, txtCompanyCode.ID, imgbtnCompanyCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganization, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnit.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, txtWareHouseCode, txtWareHouseCode.ID, imgbtnWareHouseCode.ID, "", 0, "");

            //By Vikram
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtNumberingSystem, txtNumberingSystem.ID, "NOBUTTON", "", 0, "", Convert.ToInt16(Request.QueryString["SSCID"]));
        }

        #endregion

        //protected void Set_MultiLanguage_Attribute()
        //{
        //    btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock) + ",'" + ViewState["OpeningStockID"].ToString() + "','" + ViewState["ReferenceID"] + "',0,true,0)");
        //}

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            //ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Material_Management) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock) + ",'" + ViewState["OpeningStockID"].ToString() + "','" + ViewState["ReferenceID"] + "',0,true,0)", true);
            ScriptManager.RegisterStartupScript(page, page.GetType(), "MultiLanguageWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Material_Management) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock) + ",'" + ViewState["OpeningStockID"].ToString() + "','" + ViewState["ReferenceID"] + "',0,true,0)", true);
            #region comment
            //if(Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock_OU))
            //{
            //    ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Material_Management) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock_OU) + ",'" + ViewState["OpeningStockID"].ToString() + "','" + ViewState["ReferenceID"] + "',0,true,0)", true);
            //}
            //else if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock_Warehouse))
            //{
            //    ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock_Warehouse) + ",'" + ViewState["OpeningStockID"].ToString() + "','" + ViewState["ReferenceID"] + "',0,true,0)", true);
            //}
            #endregion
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

                if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock_OU))
                {
                    lblWareHouse.Font.Bold = false;
                    txtWareHouseCode.ReadOnly = true;
                    imgbtnWareHouseCode.Enabled = false;
                }
                else if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock_Warehouse))
                {
                    lblOrganizationUnit.Font.Bold = false;
                    txtOrganizationUnitCode.ReadOnly = true;
                    imgbtnOrganizationUnit.Enabled = false;
                }

                rqfvOrganizationUnitCode.Enabled = true;
                SetGridColumn(false, false);

                //if (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) != 0)
                //{
                //    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value), 0, 0, 0, 0, true, true);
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

                lblOrganizationUnit.Font.Bold = true;
                lblWareHouse.Font.Bold = false;
                txtCompanyCode.ReadOnly = true;
                imgbtnCompanyCode.Enabled = false;
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnit.Enabled = false;
                txtWareHouseCode.ReadOnly = true;
                imgbtnWareHouseCode.Enabled = false;


                if (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) != 0)
                {
                    //  BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock_OU, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock_OU, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);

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
                hdfWarehouseID.Value = objLogin_Information.LoginWarehouseID.ToString();
                //txtWareHouseCode.Text = objLogin_Information.LoginWarehouseCode;
                // txtWareHouse.Text = objLogin_Information.LoginWarehouse;
                // hdfStockIsManagedInSubDivision.Value = objLogin_Information.LoginWareHouseStockManagedInStorageSection.ToString();
                //  hdfWarehouseCalendarStartingDate.Value = objLogin_Information.LoginWHCalenderStartingDate.ToString();

                ViewState["SockIsManagedInSubDivision"] = hdfStockIsManagedInSubDivision.Value;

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

                if (Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value) != 0)
                {
                    // BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock_Warehouse, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, 0, 0, Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, true, true);
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock_OU, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);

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


        #region Search_For_NumberingSystem
        protected void Search_For_NumberingSystem(bool varFromOU)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (varFromOU == true)
            {
                // BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock_OU, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock_OU, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);

            }
            else
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock_Warehouse, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, 0, 0, Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, true, true);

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

        private void SetGridColumn(bool varFromOU, bool varFromWH)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (varFromOU == true)
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_StorageLocationCode].HeaderStyle.Font.Bold = true;
                    grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_StorageSectionCode].HeaderStyle.Font.Bold = false;
                }
                else
                {
                    grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_StorageLocation].HeaderStyle.Font.Italic = false;
                    grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_StorageSection].HeaderStyle.Font.Bold = false;

                    grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_StorageSection].HeaderStyle.Font.Italic = true;
                    grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_StorageBin].HeaderStyle.Font.Italic = true;

                    grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_StorageLocation].HeaderStyle.Font.Bold = true;
                }
                grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_StorageLocationID].UniqueName = pconst_grdOpeningStockInformation_StorageLocationID;
                grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_StorageSectionID].UniqueName = pconst_grdOpeningStockInformation_StorageSectionID.Remove(pconst_grdOpeningStockInformation_StorageSectionID.Length - 1);
                grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_StorageLocationCode].Visible = true;
                grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_StorageLocation].Visible = true;
                grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_StorageSectionCode].Visible = false;
                grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_StorageSection].Visible = false;
                grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_StorageBinCode].Visible = false;
                grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_StorageBin].Visible = false;
            }
            else if (varFromWH == true)
            {
                if (hdfStockIsManagedInSubDivision.Value == "" ? false : Convert.ToBoolean(hdfStockIsManagedInSubDivision.Value) == true)
                {
                    grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_StorageSectionID].UniqueName = pconst_grdOpeningStockInformation_StorageSectionID;
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_StorageSectionCode].HeaderStyle.Font.Bold = true;
                    }
                    else
                    {
                        grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_StorageSection].HeaderStyle.Font.Italic = false;
                        grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_StorageSection].HeaderStyle.Font.Bold = true;
                        grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_StorageBin].HeaderStyle.Font.Italic = false;
                        grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_StorageLocation].HeaderStyle.Font.Italic = true;
                        grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_StorageLocation].HeaderStyle.Font.Bold = false;
                    }
                }
                else
                {
                    grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_StorageSectionID].UniqueName = pconst_grdOpeningStockInformation_StorageSectionID.Remove(pconst_grdOpeningStockInformation_StorageSectionID.Length - 1);
                }
                grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_StorageLocationID].UniqueName = pconst_grdOpeningStockInformation_StorageLocationID.Remove(pconst_grdOpeningStockInformation_StorageLocationID.Length - 1);

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_StorageLocationCode].HeaderStyle.Font.Bold = false;
                }
                else
                {
                    grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_StorageLocationCode].HeaderStyle.Font.Bold = false;
                    grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_StorageLocationCode].HeaderStyle.Font.Italic = true;

                }
                grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_StorageLocationCode].Visible = false;
                grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_StorageLocation].Visible = false;
                grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_StorageSectionCode].Visible = true;
                grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_StorageSection].Visible = true;
                grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_StorageBinCode].Visible = true;
                grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_StorageBin].Visible = true;
            }
            else
            {
                grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_StorageSectionID].UniqueName = pconst_grdOpeningStockInformation_StorageSectionID;
                grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_StorageBinID].UniqueName = pconst_grdOpeningStockInformation_StorageBinID;
                grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_StorageLocationID].UniqueName = pconst_grdOpeningStockInformation_StorageLocationID;
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_StorageLocationCode].HeaderStyle.Font.Bold = false;
                    grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_StorageSectionCode].HeaderStyle.Font.Bold = false;
                    grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_StorageLocation].HeaderStyle.Font.Italic = true;
                }
                else
                {
                    grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_StorageLocation].HeaderStyle.Font.Bold = false;
                    grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_StorageSection].HeaderStyle.Font.Bold = false;
                    grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_StorageLocation].HeaderStyle.Font.Italic = false;
                    grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_StorageSection].HeaderStyle.Font.Italic = false;
                    grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_StorageBin].HeaderStyle.Font.Italic = false;
                    grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_StorageBin].HeaderStyle.Font.Italic = false;

                }
                grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_StorageLocationCode].Visible = true;
                grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_StorageLocation].Visible = true;
                grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_StorageSectionCode].Visible = true;
                grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_StorageSection].Visible = true;
                grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_StorageBinCode].Visible = true;
                grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_StorageBin].Visible = true;
            }
            grdOpeningStockInformation.Rebind();
        }

        //protected void Set_Control_Value_Roletype()
        //{
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    //if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User) && ((short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock_OU == Convert.ToInt16(Request.QueryString["SSCID"])))
        //    //{
        //    //    hdfCompanyID.Value = objLogin_Information.LoginCompanyID.ToString();
        //    //    txtCompanyCode.Text = objLogin_Information.LoginCompanyCode;
        //    //    txtCompany.Text = objLogin_Information.LoginCompany;
        //    //    txtCompanyCode.ReadOnly = true;
        //    //    imgbtnCompanyCode.Enabled = false;
        //    //    //txtOU_WHCode.Text = objLogin_Information.LoginOrganizationUnitCode;
        //    //    //txtOU_WH.Text = objLogin_Information.LoginOrganizationUnit;
        //    //    hdfOrganizationUnitID.Value = objLogin_Information.LoginOrganizationUnitID.ToString();
        //    //    hdfOUCalendarStartingDate.Value = objLogin_Information.LoginOUCalenderStartingDate.ToString();
        //    //   // txtOU_WHCode.ReadOnly = true;
        //    //    //imgbtnOU_WH.Enabled = false;
        //    //    set_OU_NumberingSystem();
        //    //    Set_Numbering_System_ViewState();

        //    //}
        //    //else if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Warehouse_User) && ((short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock_Warehouse == Convert.ToInt16(Request.QueryString["SSCID"])))
        //    //{
        //    //    hdfWarehouseID.Value = objLogin_Information.LoginWarehouseID.ToString();
        //    //    //txtOU_WHCode.Text = objLogin_Information.LoginWarehouseCode;
        //    //    //txtOU_WH.Text = objLogin_Information.LoginWarehouse;
        //    //    //txtOU_WHCode.ReadOnly = true;
        //    //    //imgbtnOU_WH.Enabled = false;
        //    //    set_WH_NumberingSystem();
        //    //    Set_Numbering_System_ViewState();

        //    //}
        //    //else if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User))
        //    //{
        //    //    hdfCompanyID.Value = objLogin_Information.LoginCompanyID.ToString();
        //    //    txtCompanyCode.Text = objLogin_Information.LoginCompanyCode;
        //    //    txtCompany.Text = objLogin_Information.LoginCompany;
        //    //    txtCompanyCode.ReadOnly = true;
        //    //    imgbtnCompanyCode.Enabled = false;
        //    //    //hdfOU_WHID.Value = "";
        //    //    //txtOU_WHCode.Text = "";
        //    //    //txtOU_WH.Text = "";
        //    //    //txtOU_WHCode.ReadOnly = false;
        //    //    //imgbtnOU_WH.Enabled = true;
        //    //    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOU_WHCode);
        //    //    cmbNumberingSystem.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
        //    //    cmbNumberingSystem.Items.Clear();
        //    //    cmbNumberingSystem.Enabled = true;
        //    //    txtNumberingSystem.Text = "";

        //    //}
        //    //else
        //    //{
        //    //    hdfCompanyID.Value = "";
        //    //    txtCompanyCode.Text = "";
        //    //    txtCompany.Text = "";
        //    //    txtCompanyCode.ReadOnly = false;
        //    //    imgbtnCompanyCode.Enabled = true;
        //    //    hdfOU_WHID.Value = "";
        //    //    txtOU_WHCode.Text = "";
        //    //    txtOU_WH.Text = "";
        //    //    txtOU_WHCode.ReadOnly = false;
        //    //    imgbtnOU_WH.Enabled = true;
        //    //    cmbNumberingSystem.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
        //    //    cmbNumberingSystem.Items.Clear();
        //    //    cmbNumberingSystem.Enabled = true;
        //    //    txtNumberingSystem.Text = "";


        //    //}

        //}

        protected void Set_Date_status_Values()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //dtpOpeningStockDate.SelectedDate = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, objLogin_Information.LoginFinYearStartingDate.ToShortDateString());
            // dtpOpeningStockDate.ReadOnly = true;
            //dtpOpeningStockDate.DatePopupButton.Enabled = false;

            dtpOpeningStockDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);

            dtpEntryDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);

            //Set_Calendar_Property(dtpEntryDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));
            cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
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
                    ViewState["AutomaticNumberingSystem"] = false;
                    lblOpeningStockNo.Font.Bold = true;
                    lblOpeningStockNo.Font.Italic = true;
                    rqfvOpeningStockNo.Enabled = true;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }
                else if (Convert.ToInt32(cmbNumberingSystem.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))
                {
                    ViewState["AutomaticNumberingSystem"] = false;
                    hdfEffectiveFrom.Value = "";
                    hdfEffectiveTo.Value = "";
                    lblOpeningStockNo.Font.Bold = true;
                    lblOpeningStockNo.Font.Italic = true;
                    rqfvOpeningStockNo.Enabled = true;
                    // BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOpeningStockNo);
                }
                else
                {
                    hdfEffectiveFrom.Value = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text;
                    hdfEffectiveTo.Value = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text;
                    ViewState["AutomaticNumberingSystem"] = true;
                    lblOpeningStockNo.Font.Bold = false;
                    lblOpeningStockNo.Font.Italic = false;
                    rqfvOpeningStockNo.Enabled = false;
                    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                Set_Focus_To_Next_Control(cmbNumberingSystem);
            }
        }

        #endregion

        protected void Setting_Focust_To_First_Possible_Control()
        {
            if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == false && cmbNumberingSystem.SelectedValue != Convert.ToString(Convert.ToInt32((BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))))
            {
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOpeningStockNo);
                }
                else if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == false)
                {
                    if (dtpOpeningStockDate.SelectedDate == null)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpOpeningStockDate);
                    }
                    else if (dtpEntryDate.SelectedDate == null)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                    }
                }
            }
            else if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true) // Can be combined into above condition
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOpeningStockNo);

            }
        }

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet(DataSet Sql_MyDataSet, int varRowCounter)
        {
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                    //*** Screen wise changes
                    ViewState["OpeningStockID"] = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TOpeningStock].Rows[pvarDataSet_RowCounter]["OpeningStockID"];
                    ViewState["ReferenceID"] = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TOpeningStock].Rows[pvarDataSet_RowCounter]["ReferenceID"];

                    // Added by Sudhir
                    bool FinancialYearClose_New = BL_Common.Form_Common_Method.Check_FinancialYearClose_New_OR_Not(Convert.ToInt16(ViewState["ReferenceID"]));
                    objLogin_Information.FinancialYearClose_New = FinancialYearClose_New;
                    // End

                    hdfCompanyID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TOpeningStock].Rows[pvarDataSet_RowCounter]["CompanyID"].ToString();
                    txtCompanyCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TOpeningStock].Rows[pvarDataSet_RowCounter]["CompanyCode"].ToString();
                    txtCompany.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TOpeningStock].Rows[pvarDataSet_RowCounter]["Company"].ToString();
                    txtCompanyCode.ReadOnly = true;
                    imgbtnCompanyCode.Enabled = false;
                    hdfOrganizationUnitID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TOpeningStock].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                    txtOrganizationUnitCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TOpeningStock].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"].ToString();
                    txtOrganizationUnit.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TOpeningStock].Rows[pvarDataSet_RowCounter]["OrganizationUnit"].ToString();
                    txtOrganizationUnitCode.ReadOnly = true;
                    imgbtnOrganizationUnit.Enabled = false;

                    hdfWarehouseID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TOpeningStock].Rows[pvarDataSet_RowCounter]["WarehouseID"].ToString();
                    txtWareHouseCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TOpeningStock].Rows[pvarDataSet_RowCounter]["WarehouseCode"].ToString();
                    txtWareHouse.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TOpeningStock].Rows[pvarDataSet_RowCounter]["Warehouse"].ToString();
                    hdfStockIsManagedInSubDivision.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TOpeningStock].Rows[pvarDataSet_RowCounter]["StockIsManagedInSubDivison"].ToString();

                    if (Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value) != 0)
                    {
                        rqfvOrganizationUnitCode.Enabled = false;
                        lblOrganizationUnit.Font.Bold = false;
                        lblWareHouse.Font.Bold = true;

                        // BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock_Warehouse, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, 0, 0, Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, true, true);
                        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock_OU, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);

                    }
                    else if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                    {
                        lblWareHouse.Font.Bold = false;
                        rqfvOrganizationUnitCode.Enabled = true;
                        lblOrganizationUnit.Font.Bold = true;

                        // BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock_OU, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock_OU, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);

                    }
                    txtWareHouseCode.ReadOnly = true;
                    imgbtnWareHouseCode.Enabled = false;

                    //if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Warehouse_User))
                    //{
                    //    if (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) != 0)
                    //    {
                    //        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock_Warehouse, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value), 0, 0, 0, 0, true, true);
                    //    }
                    //}

                    cmbNumberingSystem.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TOpeningStock].Rows[pvarDataSet_RowCounter]["NumberingsystemID"].ToString();
                    txtNumberingSystem.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TOpeningStock].Rows[pvarDataSet_RowCounter]["Numberingsystem"].ToString();
                    cmbNumberingSystem.Enabled = false;
                    Set_Numbering_System_ViewState();
                    txtOpeningStockNo.Text = (Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TOpeningStock].Rows[pvarDataSet_RowCounter]["Transactionnumber"]).ToString();
                    dtpOpeningStockDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TOpeningStock].Rows[pvarDataSet_RowCounter]["TransactionDate"]);
                    dtpOperationalDate.Value = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TOpeningStock].Rows[pvarDataSet_RowCounter]["TransactionDate"]).ToString();
                    txtReferenceEntryNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TOpeningStock].Rows[pvarDataSet_RowCounter]["ReferenceEntryNo"].ToString();
                    cmbStatus.SelectedValue = (Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TOpeningStock].Rows[pvarDataSet_RowCounter]["StatusID"]).ToString();
                    ViewState["StatusID"] = Convert.ToByte(cmbStatus.SelectedValue);

                    if ((Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TOpeningStock].Rows[pvarDataSet_RowCounter]["EntryDate"]) == DBNull.Value)
                    {
                        dtpEntryDate.SelectedDate = null;
                    }
                    else
                    {
                        dtpEntryDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TOpeningStock].Rows[pvarDataSet_RowCounter]["EntryDate"]);
                        //Set_Calendar_Property(dtpEntryDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TOpeningStock].Rows[pvarDataSet_RowCounter]["EntryDate"]));
                    }
                    txtRemark.Text = (Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TOpeningStock].Rows[pvarDataSet_RowCounter]["Remark"]).ToString();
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

                    ActivateRelatedButtons();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOpeningStockNo);
                    ViewState["Set_Edit_Delete_Column"] = true;
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["OpeningStockID"]), Convert.ToInt32(ViewState["ReferenceID"]), false);
                    Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock)] = null;

                    lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TOpeningStock].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                    lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TOpeningStock].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                    lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TOpeningStock].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                    lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TOpeningStock].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());
                    lblAuthorizedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TOpeningStock].Rows[pvarDataSet_RowCounter]["AuthorizedBy"].ToString();
                    lblAuthorizationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TOpeningStock].Rows[pvarDataSet_RowCounter]["AuthorizationDate"].ToString());

                    txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                    lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TOpeningStock].Rows.Count.ToString());

                    if (Convert.ToByte(cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.Authorize)
                    {
                        lnkbtnPrintBarcode.Enabled = true;
                        btnAssociatedInfo.Visible = true;
                        lnkbtnPrintNewBarcode.Enabled = true;
                    }
                    else
                    {
                        lnkbtnPrintBarcode.Enabled = false;
                        btnAssociatedInfo.Visible = false;
                        lnkbtnPrintNewBarcode.Enabled = false;
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                    throw ex;
                }
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varOpeningStockID, int varReferenceID, bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdOpeningStockInformation);
                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdOpeningStockInformation);
                    ViewState["MM_TOpeningStock_Detail"] = SQL_MyDataSet_Detail_Information;
                    ViewState["MM_TOpeningStock_Detail_Original"] = (ViewState["MM_TOpeningStock_Detail"] as DataSet).Copy();
                }

                else if (varFromPageLoad == false && varOpeningStockID == 0)
                {
                    (ViewState["MM_TOpeningStock_Detail"] as DataSet).Tables[0].Rows.Clear();
                    ViewState["MM_TOpeningStock_Detail_Original"] = (ViewState["MM_TOpeningStock_Detail"] as DataSet).Copy();
                }
                else
                {
                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                    SQL_MyDataSet_Detail_Information = objWS_MaterialManagement.MM_TOpeningStock_Search_Detail_Information(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock), 0, varOpeningStockID, varReferenceID);
                    ViewState["MM_TOpeningStock_Detail"] = SQL_MyDataSet_Detail_Information;
                    ViewState["MM_TOpeningStock_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        private void Set_Grid_Value_From_DataSet(int varOpeningStockID, int varReferenceID, bool varFromPageLoad)
        {
            try
            {
                if (Search_Detail_Information(varOpeningStockID, varReferenceID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdOpeningStockInformation.DataSource = (DataSet)ViewState["MM_TOpeningStock_Detail"];

                    grdOpeningStockInformation.VirtualItemCount = (ViewState["MM_TOpeningStock_Detail"] as DataSet).Tables[0].Rows.Count;
                    grdOpeningStockInformation.CurrentPageIndex = 0;
                    grdOpeningStockInformation.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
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
                Sql_MyDataSet = (DataSet)ViewState["MM_TOpeningStock_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TOpeningStock].Rows[pvarDataSet_RowCounter]["CompanyID"] = hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TOpeningStock].Rows[pvarDataSet_RowCounter]["CompanyCode"] = txtCompanyCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TOpeningStock].Rows[pvarDataSet_RowCounter]["Company"] = txtCompany.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TOpeningStock].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"] = hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TOpeningStock].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"] = txtOrganizationUnitCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TOpeningStock].Rows[pvarDataSet_RowCounter]["OrganizationUnit"] = txtOrganizationUnit.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TOpeningStock].Rows[pvarDataSet_RowCounter]["WarehouseID"] = hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TOpeningStock].Rows[pvarDataSet_RowCounter]["WarehouseCode"] = txtWareHouseCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TOpeningStock].Rows[pvarDataSet_RowCounter]["Warehouse"] = txtWareHouse.Text.Trim();

                if ((bool)ViewState["AutomaticNumberingSystem"] == false)
                {

                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TOpeningStock].Rows[pvarDataSet_RowCounter]["Transactionnumber"] = txtOpeningStockNo.Text.Trim();
                }
                //Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TOpeningStock].Rows[pvarDataSet_RowCounter]["Transactionnumber"] = txtOpeningStockNo.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TOpeningStock].Rows[pvarDataSet_RowCounter]["TransactionDate"] = Convert.ToDateTime(dtpOpeningStockDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpOpeningStockDate.SelectedDate));
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TOpeningStock].Rows[pvarDataSet_RowCounter]["ReferenceEntryNo"] = txtReferenceEntryNumber.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TOpeningStock].Rows[pvarDataSet_RowCounter]["EntryDate"] = Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpEntryDate.SelectedDate));
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TOpeningStock].Rows[pvarDataSet_RowCounter]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TOpeningStock].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemark.Text.Trim();

                Sql_MyDataSet.AcceptChanges();
                ViewState["MM_TOpeningStock_DataSet"] = Sql_MyDataSet;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                varReturnVal = false;
                throw ex;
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TOpeningStock].Rows[pvarDataSet_RowCounter].Delete();
            }
            catch
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString();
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
                dtpFromDate.SelectedDate = null;
                dtpToDate.SelectedDate = null;

                lnkbtnPrintBarcode.Enabled = false;
                btnAssociatedInfo.Visible = false;
                lnkbtnPrintNewBarcode.Enabled = false;
                //*** Screen wise changes
                ViewState["OpeningStockID"] = 0;
                ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;
                hdfOpeningStockNo.Value = "";
                txtOpeningStockNo.Text = "";
                dtpOpeningStockDate.SelectedDate = null;
                dtpEntryDate.SelectedDate = null;
                cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtReferenceEntryNumber.Text = "";
                txtRemark.Text = "";
                hdfOrganizationUnitID.Value = "";
                txtOrganizationUnitCode.Text = "";
                txtOrganizationUnit.Text = "";
                txtOrganizationUnitCode.ReadOnly = false;
                imgbtnOrganizationUnit.Enabled = true;
                hdfWarehouseID.Value = "";
                txtWareHouseCode.Text = "";
                txtWareHouse.Text = "";
                hdfStockIsManagedInSubDivision.Value = "";
                hdfWarehouseCalendarStartingDate.Value = "";

                txtWareHouseCode.ReadOnly = false;
                imgbtnWareHouseCode.Enabled = true;
                lblOpeningStockNo.Font.Bold = true;
                lblOpeningStockNo.Font.Italic = true;
                cmbNumberingSystem.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtNumberingSystem.Text = "";
                cmbNumberingSystem.Enabled = true;

                //Set_Calendar_Property(dtpEntryDate, objLogin_Information.ServerDate);

                ViewState["Search_From_TextChange"] = false;
                ViewState["Set_Edit_Delete_Column"] = true;
                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                ViewState["StatusID"] = 0;
                ViewState["SockIsManagedInSubDivision"] = 0;

                Set_Control_Value_AsPerLoginRoleType();
                ActivateRelatedButtons();

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Control_Value_AsPerLoginRoleType();
                    Set_Date_status_Values();
                }

                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["OpeningStockID"]), Convert.ToInt32(ViewState["ReferenceID"]), false);
                hdfSearchComponent.Value = "";
                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";
                lblAuthorizedBy.Text = "";
                lblAuthorizationDate.Text = "";

                txtRecord.Text = "";
                lblRecord.Text = "";

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock)] = null;

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                Session["MM_TOpeningStock_DataSet_DataAdapter"] = null;
                ViewState["MM_TOpeningStock_DataSet"] = null;


            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                Setting_Focust_To_First_Possible_Control();
                throw ex;
            }
        }

        #endregion

        #region Fill_Combo

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(Request.QueryString["SSCID"]), objLogin_Information.LoginLanguageID, true);

        }

        #endregion

        #region Activate_Related_Buttons

        private void ActivateRelatedButtons()
        {

            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                lnkbtnUploadDocument.Enabled = true;
                lnkbtnUploadDocument.Attributes.Add("OnClick", "Open_ScanDocument('" + Convert.ToInt32(ViewState["OpeningStockID"]) + "','" + Convert.ToInt32(ViewState["ReferenceID"]) + "'," + (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock + "," + 0 + ")");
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
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                    SQL_MyScreenInitialInformation_DataSet = objWS_MaterialManagement.Get_Screen_Initial_Information((BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(Request.QueryString["SSCID"]));
                    // SQL_MyScreenInitialInformation_DataSet = objWS_MaterialManagement.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_Dashboard_Coupon, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["MM_TOpeningStock_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    // BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmOpeningStock);

                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock, hlnkHelp);

                    Set_Validator_Error_Message();
                    Fill_Combo();
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["OpeningStockID"] = 0;
                    ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;

                    ViewState["Set_Edit_Delete_Column"] = false;
                    ViewState["ImageButtonClicked"] = false;

                    ViewState["StatusID"] = cmbStatus.SelectedValue;


                    Set_Atribute_For_Search_Component_And_Link_Window();

                    ViewState["AutomaticNumberingSystem"] = false;
                    lblOpeningStockNo.Font.Bold = true;
                    lblOpeningStockNo.Font.Italic = true;
                    ActivateRelatedButtons();
                    Set_Date_status_Values();
                    //Set_Default_Value_In_Controls();
                    Set_Control_Value_AsPerLoginRoleType();
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["OpeningStockID"]), Convert.ToInt32(ViewState["ReferenceID"]), true);
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdOpeningStockInformation, null);

                    if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                    {
                        grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_Remark1].Visible = true;

                    }
                    else
                    {
                        grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_Remark1].Visible = false;
                    }

                    Set_Operation_Button();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    //Below code has been added by rupesh on 06-07-2019 to restrict Export to Excel based on User access..
                    if (Convert.ToBoolean((ViewState["MM_TOpeningStock_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                    {
                        btnExportToExcel.Visible = false;
                    }
                    else
                    {
                        btnExportToExcel.Visible = true;
                    }//end
                    if (Request["TransactionNumber"] != null)
                    {
                        ViewState["Search_From_TextChange"] = true;
                        txtOpeningStockNo.Text = Request["TransactionNumber"].ToString();
                        btnSearch_Click(sender, e);
                    }
                    Page_Locking_Setup();
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                    Setting_Focust_To_First_Possible_Control();

                }
                finally
                {
                    objWS_MaterialManagement = null;

                }
            }
        }

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            objWS_Report = new WS_DentaSoft.WS_Reports();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            ReportDocument myReportDocument = new ReportDocument();
            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_mm_TOpeningStock.rpt"));
            if (objWS_Report.Show_Opening_Stock(Session, this, myReportDocument, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock, Convert.ToInt32(ViewState["OpeningStockID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["OpeningStockID"].ToString()), Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"].ToString()), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value),
                (ViewState["MM_TOpeningStock_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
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
                    int varError_Number = 0;
                    int varOpeningStockID = 0;
                    int varReferenceID = 0;
                    string varOpeningStockTransactionNumber = "";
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
                                    //else
                                    //{
                                    //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                    //}
                                }
                                else
                                {
                                    varError_Number = Insert_Record(false, out varOpeningStockID, out varReferenceID, out varOpeningStockTransactionNumber);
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
                    }
                }
            }

        }

        protected void btnSaveAndAuthorize_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {

                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    int varError_Number = 0;
                    int varOpeningStockID = 0;
                    int varReferenceID = 0;
                    string varOpeningStockTransactionNumber = "";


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
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSaveAndAuthorize);
                                }
                            }
                            else
                            {
                                varError_Number = Insert_Record(true, out varOpeningStockID, out varReferenceID, out varOpeningStockTransactionNumber);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + varOpeningStockTransactionNumber;
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Fail]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSaveAndAuthorize);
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
                    //SearchResult = objWS_MaterialManagement.MM_TOpeningStock_Search(Convert.ToInt16(Request.QueryString["SSCID"]), 0, 0, objLogin_Information.LoginCompanyID, objLogin_Information.LoginWarehouseID, 0, 0, txtOpeningStockNo.Text.Trim(), objLogin_Information.NullDate, "", objLogin_Information.NullDate, "", out Sql_MyDataSet, out SQL_MyDataAdapter);
                    SearchResult = objWS_MaterialManagement.MM_TOpeningStock_Search(Convert.ToInt16(Request.QueryString["SSCID"]), 0, 0, objLogin_Information.LoginCompanyID, objLogin_Information.LoginWarehouseID, 0, 0, txtOpeningStockNo.Text.Trim(), objLogin_Information.NullDate, "", objLogin_Information.NullDate, "", out Sql_MyDataSet, out SQL_MyDataAdapter);

                }
                else
                {
                    SearchResult = objWS_MaterialManagement.MM_TOpeningStock_Search(Convert.ToInt16(Request.QueryString["SSCID"]), 0, Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue), txtOpeningStockNo.Text.Trim(), Convert.ToDateTime(dtpOpeningStockDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpOpeningStockDate.SelectedDate)), txtReferenceEntryNumber.Text.Trim(), Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpEntryDate.SelectedDate)), txtRemark.Text.Trim(), out Sql_MyDataSet, out SQL_MyDataAdapter);

                }
                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["MM_TOpeningStock_DataSet"] = Sql_MyDataSet;
                    Session["MM_TOpeningStock_DataSet_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet((ViewState["MM_TOpeningStock_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
                    Set_Operation_Button();
                    lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TOpeningStock].Rows.Count.ToString()) + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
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

        #region Insert_Record

        private int Insert_Record(bool varFromAuthorized, out int varOpeningStockID, out int varReferenceID, out string varTransactionnumberout)
        {
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            varOpeningStockID = 0;
            varReferenceID = 0;
            varTransactionnumberout = "";
            int varError_Number = 0;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                varError_Number = objWS_MaterialManagement.MM_TOpeningStock_Insert(Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value),
                    Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue), txtOpeningStockNo.Text.Trim(), Convert.ToDateTime(dtpOpeningStockDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpOpeningStockDate.SelectedDate)), txtReferenceEntryNumber.Text.Trim(), Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpEntryDate.SelectedDate)), txtRemark.Text.Trim(), (bool)ViewState["AutomaticNumberingSystem"], (ViewState["MM_TOpeningStock_Detail"] as DataSet), ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock)] as DataSet).Copy()), varFromAuthorized, out varTransactionnumberout, out varOpeningStockID, out varReferenceID);
                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                        // Update_Into_DataSet();
                    }

                    ViewState["FromAuthorized"] = varFromAuthorized;
                    ViewState["OpeningStockNo"] = varTransactionnumberout;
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
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOpeningStockNo);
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
            int varError_Number = 0;
            DataSet Sql_MyDataSet = new DataSet();
            Sql_MyDataSet = (ViewState["MM_TOpeningStock_DataSet"] as DataSet);
            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {


                varError_Number = objWS_MaterialManagement.MM_TOpeningStock_Update(Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TOpeningStock].Rows[pvarDataSet_RowCounter]["OpeningStockID"]), Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TOpeningStock].Rows[pvarDataSet_RowCounter]["ReferenceID"]), txtOpeningStockNo.Text.Trim(), Convert.ToDateTime(dtpOpeningStockDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpOpeningStockDate.SelectedDate)), txtReferenceEntryNumber.Text.Trim(), Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpEntryDate.SelectedDate)), txtRemark.Text.Trim(), (bool)ViewState["AutomaticNumberingSystem"], varFromAuthorized, (ViewState["MM_TOpeningStock_Detail"] as DataSet), ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock)] as DataSet).Copy()));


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

                        Set_Control_Value_From_DataSet(Sql_MyDataSet, pvarDataSet_RowCounter);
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
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOpeningStockNo);
                    }
                    //$$$ If Other than Unique Key Violation 
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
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
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            DataSet Sql_MyDataSet = new DataSet();
            Sql_MyDataSet = (ViewState["MM_TOpeningStock_DataSet"] as DataSet);
            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock), Convert.ToInt32(ViewState["OpeningStockID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled), 0, false, 0, null, null) == 0)
            {
                ViewState["StatusID"] = cmbStatus.SelectedValue;
                if (Update_Into_DataSet() == true)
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
        }

        #endregion

        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = (Convert.ToInt32(ViewState["DataSet_RowCounter"]) - 1);

                Set_Control_Value_From_DataSet((ViewState["MM_TOpeningStock_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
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
                ViewState["DataSet_RowCounter"] = (Convert.ToInt32(ViewState["DataSet_RowCounter"]) + 1);
                Set_Control_Value_From_DataSet((ViewState["MM_TOpeningStock_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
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
                varMoveToRecordCounter = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtRecord.Text)) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= (ViewState["MM_TOpeningStock_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TOpeningStock].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtRecord.Text)) - 1;
                    Set_Control_Value_From_DataSet((ViewState["MM_TOpeningStock_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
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

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            { //$$$ If Screen in edit mode
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["MM_TOpeningStock_DataSet_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TOpeningStock].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        ViewState["MM_TOpeningStock_DataSet"] = Sql_MyDataSet;

                        if (Convert.ToInt32(ViewState["DataSet_RowCounter"]) >= Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TOpeningStock].Rows.Count)
                        {
                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                        }
                        Set_Control_Value_From_DataSet((ViewState["MM_TOpeningStock_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
                        Set_Operation_Button();

                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshSuccessful]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();

                        dtpOpeningStockDate.SelectedDate = Convert.ToDateTime(objLogin_Information.NullDate);
                        dtpEntryDate.SelectedDate = Convert.ToDateTime(objLogin_Information.NullDate);

                        Set_Operation_Button();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());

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

        protected void grdOpeningStockInformation_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdOpeningStockInformation.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdOpeningStockInformation, (ViewState["MM_TOpeningStock_Detail"] as DataSet).Tables[pconstDataSet_Table_MM_TOpeningStockDetail], pconst_grdOpeningStockInformation_Edit, pconst_grdOpeningStockInformation_Delete, i);

                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, null, grdOpeningStockInformation, pconst_grdOpeningStockInformation_SerialNo, pconst_grdOpeningStockInformation_OpeningUnits, pconst_grdOpeningStockInformation_CostPrice, pconst_grdOpeningStockInformation_OpeningValue, pconst_grdOpeningStockInformation_CreationDate, pconst_grdOpeningStockInformation_ModificationDate);
        }

        protected void grdOpeningStockInformation_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            if ((grdOpeningStockInformation.EditItems.Count != 0) || (grdOpeningStockInformation.MasterTableView.IsItemInserted == true))
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                e.Canceled = true;
                return;
            }

            ViewState["Set_Edit_Delete_Column"] = true;
            grdOpeningStockInformation.Rebind();
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdOpeningStockInformation);
        }
        protected void grdOpeningStockInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdOpeningStockInformation.DataSource = (DataSet)ViewState["MM_TOpeningStock_Detail"];
            }
        }

        protected void grdOpeningStockInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdOpeningStockInformation, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdOpeningStockInformation, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                (item[pconst_grdOpeningStockInformation_Item].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdOpeningStockInformation_Item].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdOpeningStockInformation_OpeningUnits].Controls[0] as RadNumericTextBox).MaxValue = BL_Common.Common.Const_Decimal_Max_Value;
                //(item[pconst_grdOpeningStockInformation_OpeningUnits].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptArrowKeys = false;
                //(item[pconst_grdOpeningStockInformation_OpeningUnits].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptMouseWheel = false;

                //if ((item[pconst_grdOpeningStockInformation_DecimalAllowed].Controls[0] as CheckBox).Checked == true)
                //{
                //    (item[pconst_grdOpeningStockInformation_OpeningUnits].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 2;
                //    (item[pconst_grdOpeningStockInformation_OpeningUnits].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = false;
                //    (item[pconst_grdOpeningStockInformation_OpeningUnits].Controls[0] as RadNumericTextBox).NumberFormat.DecimalSeparator = ".";
                //}
                //else
                //{
                //    (item[pconst_grdOpeningStockInformation_OpeningUnits].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 0;
                //    (item[pconst_grdOpeningStockInformation_OpeningUnits].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = false;
                //    (item[pconst_grdOpeningStockInformation_OpeningUnits].Controls[0] as RadNumericTextBox).NumberFormat.GroupSeparator = "";
                //    (item[pconst_grdOpeningStockInformation_OpeningUnits].Controls[0] as RadNumericTextBox).NumberFormat.DecimalSeparator = " ";
                //}

                //(item[pconst_grdOpeningStockInformation_CostPrice].Controls[0] as RadNumericTextBox).MinValue = 0;
                //(item[pconst_grdOpeningStockInformation_CostPrice].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptArrowKeys = false;
                //(item[pconst_grdOpeningStockInformation_CostPrice].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptMouseWheel = false;

                //(item[pconst_grdOpeningStockInformation_CostPrice].Controls[0] as RadNumericTextBox).MaxValue = 922337203685476.5807;
                //BL_Common.Grid_Common_Function.SetNumberFormat(item, true, pconst_grdOpeningStockInformation_CostPrice, BL_Common.Common.Enum_TypeOfDecimalColumns.Cost);

                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, (item[pconst_grdOpeningStockInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdOpeningStockInformation_OpeningUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdOpeningStockInformation_CostPrice, BL_Common.Common.Enum_TypeOfDecimalColumns.Cost);

                (item[pconst_grdOpeningStockInformation_UOM].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdOpeningStockInformation_UOM].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdOpeningStockInformation_SerialNo].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdOpeningStockInformation_SerialNo].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdOpeningStockInformation_OpeningValue].Controls[0] as TextBox).Enabled = false;
                (item[pconst_grdOpeningStockInformation_OpeningValue].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdOpeningStockInformation_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdOpeningStockInformation_ModificationDate].Controls[0] as TextBox).ReadOnly = true;

                //(item[pconst_grdOpeningStockInformation_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                //(item[pconst_grdOpeningStockInformation_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdOpeningStockInformation_SerialNo].Controls[0] as TextBox).Text = (grdOpeningStockInformation.Items.Count + 1).ToString();

                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (e.Item as GridEditableItem), grdOpeningStockInformation, pconst_grdOpeningStockInformation_SerialNo, pconst_grdOpeningStockInformation_OpeningUnits, pconst_grdOpeningStockInformation_CostPrice, pconst_grdOpeningStockInformation_OpeningValue, pconst_grdOpeningStockInformation_CreationDate, pconst_grdOpeningStockInformation_ModificationDate);


                if (((e.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StockTypeID].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    ((e.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StockTypeID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stocktype);
                    BL_Common.Grid_Common_Function.Set_StockSubType((e.Item as GridEditableItem), Convert.ToByte(((e.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StockTypeID].Controls[0] as RadComboBox).SelectedValue), pconst_grdOpeningStockInformation_StockSubTypeID);
                }

                ((e.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StockTypeID].Controls[0] as RadComboBox).Enabled = false;

                if (((e.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    ((e.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stocktype_stocksubtype_mapping);
                }
                if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID)
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdOpeningStockInformation, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (item[pconst_grdOpeningStockInformation_ItemCode].Controls[0] as TextBox), (item[pconst_grdOpeningStockInformation_Remark1].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdOpeningStockInformation, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (item[pconst_grdOpeningStockInformation_ItemCode].Controls[0] as TextBox), (item[pconst_grdOpeningStockInformation_Remark].Controls[0] as TextBox));
                }

                if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        (item[pconst_grdOpeningStockInformation_StorageSectionCode].Controls[0] as TextBox).ReadOnly = true;
                        (item[pconst_grdOpeningStockInformation_StorageSection].Controls[0] as TextBox).ReadOnly = true;
                        (item[pconst_grdOpeningStockInformation_StorageSection].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                        (item[pconst_grdOpeningStockInformation_StorageBinCode].Controls[0] as TextBox).ReadOnly = true;
                        (item[pconst_grdOpeningStockInformation_StorageBin].Controls[0] as TextBox).ReadOnly = true;
                        (item[pconst_grdOpeningStockInformation_StorageBin].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                        (item[pconst_grdOpeningStockInformation_StorageLocation].Controls[0] as TextBox).ReadOnly = true;
                        (item[pconst_grdOpeningStockInformation_StorageLocation].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                    }
                    else
                    {
                        (item[pconst_grdOpeningStockInformation_StorageSection].Controls[0] as TextBox).ReadOnly = true;
                        (item[pconst_grdOpeningStockInformation_StorageSection].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                        (item[pconst_grdOpeningStockInformation_StorageBin].Controls[0] as TextBox).ReadOnly = true;
                        (item[pconst_grdOpeningStockInformation_StorageBin].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;

                    }
                }
                else if (Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value) != 0)
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        (item[pconst_grdOpeningStockInformation_StorageLocationCode].Controls[0] as TextBox).ReadOnly = true;
                        (item[pconst_grdOpeningStockInformation_StorageLocation].Controls[0] as TextBox).ReadOnly = true;
                        (item[pconst_grdOpeningStockInformation_StorageLocation].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                        (item[pconst_grdOpeningStockInformation_StorageSection].Controls[0] as TextBox).ReadOnly = true;
                        (item[pconst_grdOpeningStockInformation_StorageSection].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                        (item[pconst_grdOpeningStockInformation_StorageBin].Controls[0] as TextBox).ReadOnly = true;
                        (item[pconst_grdOpeningStockInformation_StorageBin].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    }
                    else
                    {
                        (item[pconst_grdOpeningStockInformation_StorageLocation].Controls[0] as TextBox).ReadOnly = true;
                        (item[pconst_grdOpeningStockInformation_StorageLocation].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                    }
                }
                else
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        (item[pconst_grdOpeningStockInformation_StorageLocation].Controls[0] as TextBox).ReadOnly = true;
                        (item[pconst_grdOpeningStockInformation_StorageLocation].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                        grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_StorageLocation].HeaderStyle.Font.Italic = true;
                        (item[pconst_grdOpeningStockInformation_StorageSection].Controls[0] as TextBox).ReadOnly = true;
                        (item[pconst_grdOpeningStockInformation_StorageSection].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                        (item[pconst_grdOpeningStockInformation_StorageBin].Controls[0] as TextBox).ReadOnly = true;
                        (item[pconst_grdOpeningStockInformation_StorageBin].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                        grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_StorageBin].HeaderStyle.Font.Italic = true;
                    }
                    else
                    {
                        (item[pconst_grdOpeningStockInformation_StorageLocation].Controls[0] as TextBox).ReadOnly = false;
                        (item[pconst_grdOpeningStockInformation_StorageLocation].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                        grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_StorageLocation].HeaderStyle.Font.Italic = false;
                        (item[pconst_grdOpeningStockInformation_StorageSection].Controls[0] as TextBox).ReadOnly = false;
                        (item[pconst_grdOpeningStockInformation_StorageSection].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                        grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_StorageSection].HeaderStyle.Font.Italic = false;
                        (item[pconst_grdOpeningStockInformation_StorageBin].Controls[0] as TextBox).ReadOnly = false;
                        (item[pconst_grdOpeningStockInformation_StorageBin].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                        grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_StorageBin].HeaderStyle.Font.Italic = false;
                    }

                }
            }
            if (e.Item is GridCommandItem)
            {
                //hdfFixedColumnText1.Value = pconst_grdOpeningStockInformation_ItemCode + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                hdfFixedColumnText1.Value = pconst_grdOpeningStockInformation_ItemCode + "," + pconst_grdOpeningStockInformation_Item + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                // BL_Common.MultiLanguage.Get_OtherLanguage_DetailText(Session, (ViewState["MM_TOpeningStock_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], (e.Item as GridCommandItem), (byte)BL_Common.Common.Auto_Commom_ControlState.Zero);
            }
        }

        protected void cmbStockType_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;
            BL_Common.Grid_Common_Function.Set_StockSubType(varGridEditableItem, Convert.ToByte((varGridEditableItem[pconst_grdOpeningStockInformation_StockTypeID].Controls[0] as RadComboBox).SelectedValue), pconst_grdOpeningStockInformation_StockSubTypeID);
            (varGridEditableItem[pconst_grdOpeningStockInformation_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, varGridEditableItem[pconst_grdOpeningStockInformation_StockSubTypeID].Controls[0] as RadComboBox);
        }

        protected void cmbStockStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            if (Convert.ToByte((varGridEditableItem[pconst_grdOpeningStockInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue) != 0)
            {
                if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                {
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Eight, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem_Configuration, "", false, true, HttpUtility.UrlEncode(pconst_grdOpeningStockInformation_ItemCode.ToString()), out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem_Configuration, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, Convert.ToInt16(Request.QueryString["SSCID"]), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, Convert.ToInt32((varGridEditableItem[pconst_grdOpeningStockInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue), Convert.ToInt32((varGridEditableItem[pconst_grdOpeningStockInformation_ItemID].Controls[0] as RadNumericTextBox).Text), BL_Common.Common.Enum_SituationID.Eight);
                    (varGridEditableItem[pconst_grdOpeningStockInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text = My_DataRow["PreferedStorageLocationID"].ToString();
                    (varGridEditableItem[pconst_grdOpeningStockInformation_StorageLocationCode].Controls[0] as TextBox).Text = My_DataRow["PreferedStorageLocationCode"].ToString();
                    (varGridEditableItem[pconst_grdOpeningStockInformation_StorageLocation].Controls[0] as TextBox).Text = My_DataRow["PreferedStorageLocation"].ToString();

                    if (Convert.ToInt32((varGridEditableItem[pconst_grdOpeningStockInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdOpeningStockInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text) != 0)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdOpeningStockInformation_OpeningUnits].Controls[0] as TextBox));
                    }
                    else
                    {
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdOpeningStockInformation_StorageLocationCode].Controls[0] as TextBox));
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdOpeningStockInformation_StorageLocation].Controls[0] as TextBox));
                        }
                    }
                }

                if (Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value) != 0)
                {
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Eight, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, (varGridEditableItem[pconst_grdOpeningStockInformation_ItemCode].Controls[0] as TextBox).Text.ToString(), false, true, HttpUtility.UrlEncode(pconst_grdOpeningStockInformation_ItemCode.ToString()), out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, 0, 0, Convert.ToByte((varGridEditableItem[pconst_grdOpeningStockInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue), Convert.ToInt32((varGridEditableItem[pconst_grdOpeningStockInformation_ItemID].Controls[0] as RadNumericTextBox).Text), (varGridEditableItem[pconst_grdOpeningStockInformation_ItemCode].Controls[0] as TextBox).Text.Trim(), false, false, 0, 0, 0, BL_Common.Common.Enum_SituationID.Eight);
                    (varGridEditableItem[grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_StorageSectionID].UniqueName].Controls[0] as RadNumericTextBox).Text = My_DataRow["StorageSectionID"].ToString();
                    (varGridEditableItem[pconst_grdOpeningStockInformation_StorageSectionCode].Controls[0] as TextBox).Text = My_DataRow["StorageSectionCode"].ToString();
                    (varGridEditableItem[pconst_grdOpeningStockInformation_StorageSection].Controls[0] as TextBox).Text = My_DataRow["StorageSection"].ToString();
                    (varGridEditableItem[pconst_grdOpeningStockInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text = My_DataRow["StorageBinID"].ToString();
                    (varGridEditableItem[pconst_grdOpeningStockInformation_StorageBinCode].Controls[0] as TextBox).Text = My_DataRow["StorageBinCode"].ToString();
                    (varGridEditableItem[pconst_grdOpeningStockInformation_StorageBin].Controls[0] as TextBox).Text = My_DataRow["StorageBin"].ToString();

                    if (Convert.ToInt32((varGridEditableItem[pconst_grdOpeningStockInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdOpeningStockInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text) != 0)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdOpeningStockInformation_OpeningUnits].Controls[0] as TextBox));
                    }
                    else
                    {
                        if (Convert.ToInt32((varGridEditableItem[grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_StorageSectionID].UniqueName].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_StorageSectionID].UniqueName].Controls[0] as RadNumericTextBox).Text) != 0)
                        {
                            if (objLogin_Information.MultiLanguageSupported == true)
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdOpeningStockInformation_StorageBinCode].Controls[0] as TextBox));
                            }
                            else
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdOpeningStockInformation_StorageBin].Controls[0] as TextBox));
                            }
                        }
                        else
                        {
                            if (objLogin_Information.MultiLanguageSupported == true)
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdOpeningStockInformation_StorageSectionCode].Controls[0] as TextBox));
                            }
                            else
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdOpeningStockInformation_StorageSection].Controls[0] as TextBox));
                            }
                        }
                    }
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdOpeningStockInformation_StockStatusID].Controls[0] as RadComboBox));
            }
        }

        protected void grdOpeningStockInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                Session["grdOpeningStockInformation_Row"] = e;

                //((e.Item as GridEditableItem)[pconst_grdOpeningStockInformation_OpeningUnits].Controls[0] as RadNumericTextBox).MaxValue = BL_Common.Common.Const_Decimal_Max_Value;
                //((e.Item as GridEditableItem)[pconst_grdOpeningStockInformation_OpeningUnits].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptArrowKeys = false;
                //((e.Item as GridEditableItem)[pconst_grdOpeningStockInformation_OpeningUnits].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptMouseWheel = false;

                //if (((e.Item as GridEditableItem)[pconst_grdOpeningStockInformation_DecimalAllowed].Controls[0] as CheckBox).Checked == true)
                //{
                //    ((e.Item as GridEditableItem)[pconst_grdOpeningStockInformation_OpeningUnits].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 2;
                //    ((e.Item as GridEditableItem)[pconst_grdOpeningStockInformation_OpeningUnits].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = false;
                //    ((e.Item as GridEditableItem)[pconst_grdOpeningStockInformation_OpeningUnits].Controls[0] as RadNumericTextBox).NumberFormat.DecimalSeparator = ".";
                //}
                //else
                //{
                //    ((e.Item as GridEditableItem)[pconst_grdOpeningStockInformation_OpeningUnits].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 0;
                //    ((e.Item as GridEditableItem)[pconst_grdOpeningStockInformation_OpeningUnits].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = false;
                //    ((e.Item as GridEditableItem)[pconst_grdOpeningStockInformation_OpeningUnits].Controls[0] as RadNumericTextBox).NumberFormat.GroupSeparator = "";
                //    ((e.Item as GridEditableItem)[pconst_grdOpeningStockInformation_OpeningUnits].Controls[0] as RadNumericTextBox).NumberFormat.DecimalSeparator = " ";
                //}

                ((e.Item as GridEditableItem)[pconst_grdOpeningStockInformation_ItemCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdOpeningStockInformation_ItemCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtItem_TextChanged); ;
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, ((e.Item as GridEditableItem)[pconst_grdOpeningStockInformation_ItemCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdOpeningStockInformation_ItemCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdOpeningStockInformation.ID);

                if (objLogin_Information.MultiLanguageSupported == true)
                {

                    ((e.Item as GridEditableItem)[pconst_grdOpeningStockInformation_UOMCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdOpeningStockInformation_UOMCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtUOM_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, ((e.Item as GridEditableItem)[pconst_grdOpeningStockInformation_UOMCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdOpeningStockInformation_UOMCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdOpeningStockInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StorageLocationCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StorageLocationCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtStorageLocation_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location, ((e.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StorageLocationCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdOpeningStockInformation_StorageLocationCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdOpeningStockInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StorageSectionCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StorageSectionCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtStorageSection_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageSection, ((e.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StorageSectionCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdOpeningStockInformation_StorageSectionCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdOpeningStockInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StorageBinCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StorageBinCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtStorageBin_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageBin, ((e.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StorageBinCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdOpeningStockInformation_StorageBinCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdOpeningStockInformation.ID);

                }
                else
                {
                    //((e.Item as GridEditableItem)[pconst_grdOpeningStockInformation_ItemCode].Controls[0] as TextBox).AutoPostBack = true;
                    //((e.Item as GridEditableItem)[pconst_grdOpeningStockInformation_ItemCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtItem_TextChanged);
                    //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, ((e.Item as GridEditableItem)[pconst_grdOpeningStockInformation_ItemCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdOpeningStockInformation_ItemCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdOpeningStockInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdOpeningStockInformation_UOM].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdOpeningStockInformation_UOM].Controls[0] as TextBox).TextChanged += new EventHandler(txtUOM_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, ((e.Item as GridEditableItem)[pconst_grdOpeningStockInformation_UOM].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdOpeningStockInformation_UOM.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdOpeningStockInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StorageLocation].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StorageLocation].Controls[0] as TextBox).TextChanged += new EventHandler(txtStorageLocation_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location, ((e.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StorageLocation].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdOpeningStockInformation_StorageLocation.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdOpeningStockInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StorageSection].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StorageSection].Controls[0] as TextBox).TextChanged += new EventHandler(txtStorageSection_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageSection, ((e.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StorageSection].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdOpeningStockInformation_StorageSection.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdOpeningStockInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StorageBin].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StorageBin].Controls[0] as TextBox).TextChanged += new EventHandler(txtStorageBin_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageBin, ((e.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StorageBin].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdOpeningStockInformation_StorageBin.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdOpeningStockInformation.ID);

                }
                ((e.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StockTypeID].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StockTypeID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbStockType_SelectedIndexChanged);

                ((e.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StockStatusID].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StockStatusID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbStockStatus_SelectedIndexChanged);

                //BL_Common.Grid_Common_Function.Set_Grid_AttributeForCalculation(BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, BL_Common.Common.Enum_Operators.Multiply, ((e.Item as GridEditableItem)[pconst_grdOpeningStockInformation_OpeningUnits].Controls[0] as RadNumericTextBox), ((e.Item as GridEditableItem)[pconst_grdOpeningStockInformation_CostPrice].Controls[0] as RadNumericTextBox), null, null, ((e.Item as GridEditableItem)[pconst_grdOpeningStockInformation_OpeningValue].Controls[0] as TextBox), null);
                BL_Common.Grid_Common_Function.Set_Grid_AttributeForCalculationOFAmount(Session, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, ((e.Item as GridEditableItem)[pconst_grdOpeningStockInformation_OpeningUnits].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdOpeningStockInformation_CostPrice].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdOpeningStockInformation_OpeningValue].Controls[0] as TextBox));

            }
        }

        protected void grdOpeningStockInformation_CustomAggregate(object sender, GridCustomAggregateEventArgs e)
        {
            double varTotalNetAmount = 0;

            if ((ViewState["MM_TOpeningStock_Detail"] as DataSet).Tables[0].Rows.Count > 0)
            {
                foreach (DataRow row in (ViewState["MM_TOpeningStock_Detail"] as DataSet).Tables[0].Rows)
                {
                    if (Convert.ToBoolean(row[pconst_grdOpeningStockInformation_Delete]) == false)
                    {
                        varTotalNetAmount = varTotalNetAmount + Convert.ToDouble(row[pconst_grdOpeningStockInformation_OpeningValue]);
                    }
                }
                if (e.Column.UniqueName == pconst_grdOpeningStockInformation_OpeningValue)
                {
                    e.Result = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, varTotalNetAmount.ToString());
                }
            }


        }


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

                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtOpeningStockNo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOpeningStockNo);
                }
                else if (dtpOpeningStockDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpOpeningStockDate);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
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
                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtOpeningStockNo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOpeningStockNo);
                }
                else if (dtpOpeningStockDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpOpeningStockDate);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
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
                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtOpeningStockNo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOpeningStockNo);
                }
                else if (dtpOpeningStockDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpOpeningStockDate);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }

                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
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
                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtOpeningStockNo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOpeningStockNo);
                }
                else if (dtpOpeningStockDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpOpeningStockDate);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }

            }

            else if (sender == txtOpeningStockNo)
            {
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtOpeningStockNo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOpeningStockNo);
                }
                else if (dtpOpeningStockDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpOpeningStockDate);
                }
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }
            }
            else if (sender == dtpEntryDate)
            {
                if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }

        }

        protected void grdOpeningStockInformation_ItemCommand(object source, GridCommandEventArgs e)
        {
            hdfSearchComponent.Value = "";
            if (
               (e.CommandName == RadGrid.PerformInsertCommandName)
               || (e.CommandName == RadGrid.UpdateCommandName)
               || (e.CommandName == RadGrid.DeleteCommandName)
              )
            {
                Update_Single_Row_In_Dataset(e);
                if (e.CommandName == RadGrid.DeleteCommandName || e.CommandName == RadGrid.PerformInsertCommandName)
                {
                    BL_Common.Grid_Common_Function.Set_Serial_Number((ViewState["MM_TOpeningStock_Detail"] as DataSet).Tables[0], pconst_grdOpeningStockInformation_Edit, pconst_grdOpeningStockInformation_Delete, pconst_grdOpeningStockInformation_SerialNo);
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
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["MM_TOpeningStock_Detail"];

                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdOpeningStockInformation, true) == false)
                    {
                        e.Canceled = true;
                    }

                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["MM_TOpeningStock_Detail"];
                    if (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) != 0)
                    {
                        if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) == 0 && Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value) == 0)
                        {
                            e.Canceled = true;
                            ajxmngr.Alert((ViewState["MM_TOpeningStock_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                        }
                    }
                    else
                    {
                        e.Canceled = true;
                        ajxmngr.Alert((ViewState["MM_TOpeningStock_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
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
                if (varColumnUniqueName == pconst_grdOpeningStockInformation_ItemID)
                {
                    ajxmngr.Alert((ViewState["MM_TOpeningStock_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdOpeningStockInformation, varItemIndex, pconst_grdOpeningStockInformation_ItemCode, false);
                }

                if (varColumnUniqueName == pconst_grdOpeningStockInformation_UOMID)
                {
                    ajxmngr.Alert((ViewState["MM_TOpeningStock_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdOpeningStockInformation, varItemIndex, pconst_grdOpeningStockInformation_UOMCode, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdOpeningStockInformation, varItemIndex, pconst_grdOpeningStockInformation_UOM, false);
                    }
                }

                if (varColumnUniqueName == pconst_grdOpeningStockInformation_StorageLocationID)
                {
                    ajxmngr.Alert((ViewState["MM_TOpeningStock_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdOpeningStockInformation, varItemIndex, pconst_grdOpeningStockInformation_StorageLocationCode, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdOpeningStockInformation, varItemIndex, pconst_grdOpeningStockInformation_StorageLocation, false);
                    }
                }

                if (varColumnUniqueName == pconst_grdOpeningStockInformation_StockTypeID)
                {
                    ajxmngr.Alert((ViewState["MM_TOpeningStock_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdOpeningStockInformation, varItemIndex, pconst_grdOpeningStockInformation_StockTypeID, false);
                }

                if (varColumnUniqueName == pconst_grdOpeningStockInformation_StockSubTypeID)
                {
                    ajxmngr.Alert((ViewState["MM_TOpeningStock_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdOpeningStockInformation, varItemIndex, pconst_grdOpeningStockInformation_StockSubTypeID, false);
                }

                if (varColumnUniqueName == pconst_grdOpeningStockInformation_StorageSectionID)
                {
                    ajxmngr.Alert((ViewState["MM_TOpeningStock_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdOpeningStockInformation, varItemIndex, pconst_grdOpeningStockInformation_StorageSectionCode, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdOpeningStockInformation, varItemIndex, pconst_grdOpeningStockInformation_StorageSection, false);
                    }
                }

                //if (varColumnUniqueName == pconst_grdOpeningStockInformation_StorageBinID)
                //{
                //    ajxmngr.Alert((ViewState["MM_TOpeningStock_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                //    BL_Common.Grid_Common_Function.Set_Focus_New(false,, ajxmngr, grdOpeningStockInformation, varItemIndex, pconst_grdOpeningStockInformation_StorageBinCode, false);

                //}


                if (varColumnUniqueName == pconst_grdOpeningStockInformation_StockStatusID)
                {
                    ajxmngr.Alert((ViewState["MM_TOpeningStock_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdOpeningStockInformation, varItemIndex, pconst_grdOpeningStockInformation_StockStatusID, false);

                }

                if (varColumnUniqueName == pconst_grdOpeningStockInformation_OpeningUnits)
                {
                    ajxmngr.Alert((ViewState["MM_TOpeningStock_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdOpeningStockInformation, varItemIndex, pconst_grdOpeningStockInformation_OpeningUnits, false);

                }

                //if (varColumnUniqueName == pconst_grdOpeningStockInformation_CostPrice)
                //{
                //    ajxmngr.Alert((ViewState["MM_TOpeningStock_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                //    BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdOpeningStockInformation, varItemIndex, pconst_grdOpeningStockInformation_CostPrice, false);

                //}
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                throw ex;
            }
        }

        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {

            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["MM_TOpeningStock_Detail"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                    }
                    else
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdOpeningStockInformation.PageSize * grdOpeningStockInformation.CurrentPageIndex) + e.Item.ItemIndex];
                    }

                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

                    if (varCompulsary_Column_UniqueName != "")
                    {
                        Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, (grdOpeningStockInformation.PageSize * grdOpeningStockInformation.CurrentPageIndex) + e.Item.ItemIndex);
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Canceled == false)
                        {

                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                DataSet_Row[pconst_grdOpeningStockInformation_Delete] = false;
                                DataSet_Row[pconst_grdOpeningStockInformation_OpeningStockDetailID] = 0;
                                //DataSet_Row[pconst_grdOpeningStockInformation_SerialNo] = grdOpeningStockInformation.Items.Count + 1;
                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);
                                ViewState["MM_TOpeningStock_Detail"] = SQL_MyDataSet_Detail_Information;
                                grdOpeningStockInformation.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdOpeningStockInformation_Edit] = true;
                                ViewState["MM_TOpeningStock_Detail"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + (grdOpeningStockInformation.PageSize * grdOpeningStockInformation.CurrentPageIndex) + e.Item.ItemIndex + ", " + grdOpeningStockInformation.Items.Count + " );", true);
                        }
                    }
                }

                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["MM_TOpeningStock_Detail"];
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TOpeningStockDetail].Rows[(grdOpeningStockInformation.PageSize * grdOpeningStockInformation.CurrentPageIndex) + e.Item.ItemIndex][pconst_grdOpeningStockInformation_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TOpeningStockDetail].Rows[(grdOpeningStockInformation.PageSize * grdOpeningStockInformation.CurrentPageIndex) + e.Item.ItemIndex][pconst_grdOpeningStockInformation_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TOpeningStockDetail].Rows[(grdOpeningStockInformation.PageSize * grdOpeningStockInformation.CurrentPageIndex) + e.Item.ItemIndex][pconst_grdOpeningStockInformation_Delete].ToString()));
                    ViewState["MM_TOpeningStock_Detail"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdOpeningStockInformation);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }

        }
        // Grid 
        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                ViewState["SearchComponentButtonClicked"] = true;
                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdOpeningStockInformation_Row"];

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem))
                {
                    txtItem_TextChanged(((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_ItemCode].Controls[0] as TextBox), e);
                }
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom))
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtUOM_TextChanged(((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_UOMCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtUOM_TextChanged(((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_UOM].Controls[0] as TextBox), e);

                    }
                }
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location))
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtStorageLocation_TextChanged(((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StorageLocationCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtStorageLocation_TextChanged(((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StorageLocation].Controls[0] as TextBox), e);
                    }
                }

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageSection))
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtStorageSection_TextChanged(((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StorageSectionCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtStorageSection_TextChanged(((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StorageSection].Controls[0] as TextBox), e);
                    }
                }
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageBin))
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtStorageBin_TextChanged(((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StorageBinCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtStorageBin_TextChanged(((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StorageBin].Controls[0] as TextBox), e);
                    }
                }
            }
        }

        protected void imgbtnOrganizationUnitCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnit_TextChanged(sender, e);
        }
        protected void imgbtnWareHouseCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtWareHouseCode_TextChanged(sender, e);
        }

        protected void imgbtnOpeningStock_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOpeningStockNo_TextChanged(sender, e);
        }

        protected void imgbtnCompanyCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCompanyCode_TextChanged(sender, e);
        }

        protected void txtOrganizationUnit_TextChanged(object sender, EventArgs e)
        {
            if ((ViewState["MM_TOpeningStock_Detail"] as DataSet).Tables[pconstDataSet_Table_MM_TOpeningStockDetail].Rows.Count != 0)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_OU"] = true;
                return;
            }
            else
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                DataRow My_DataRow = null;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganization, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), objLogin_Information.LoginOrganizationUnitID, txtOrganizationUnitCode.Text.Trim(), true, true, BL_Common.Common.Enum_SituationID.None);
                hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
                txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
                txtOrganizationUnit.Text = My_DataRow["Description"].ToString();
                ViewState["OrgUnitID"] = My_DataRow["ID"].ToString();
                ViewState["OrgUnitCode"] = My_DataRow["Code"].ToString();
                ViewState["OrgUnit"] = My_DataRow["Description"].ToString();

                if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                {
                    cmbNumberingSystem.Items.Clear();
                    //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock_OU, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock_OU, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);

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

                    if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock_OU), (ViewState["MM_TOpeningStock_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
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
            }
            Set_Focus_To_Next_Control(txtOrganizationUnitCode);
            ViewState["ImageButtonClicked"] = false;

        }

        protected void txtWareHouseCode_TextChanged(object sender, EventArgs e)
        {
            if ((ViewState["MM_TOpeningStock_Detail"] as DataSet).Tables[pconstDataSet_Table_MM_TOpeningStockDetail].Rows.Count != 0)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_WH"] = true;
                return;
            }
            else
            {
                DataRow My_DataRow = null;
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, txtWareHouseCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtWareHouseCode.ID, out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), txtWareHouseCode.Text.Trim(), 0, false, true, false, true, BL_Common.Common.Enum_SituationID.None);

                hdfWarehouseID.Value = My_DataRow["ID"].ToString();
                txtWareHouseCode.Text = My_DataRow["Code"].ToString();
                txtWareHouse.Text = My_DataRow["Description"].ToString();
                hdfStockIsManagedInSubDivision.Value = My_DataRow["StockIsManagedInSubDivison"].ToString();
                hdfWarehouseCalendarStartingDate.Value = My_DataRow["WHCalendarStartingDate"].ToString();

                if (Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value) != 0)
                {
                    cmbNumberingSystem.Items.Clear();
                    //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock_Warehouse, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, 0, 0, Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, true, true);
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock_OU, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);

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

                    if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock_Warehouse), (ViewState["MM_TOpeningStock_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        Set_Operation_Button();
                    }

                    hdfOrganizationUnitID.Value = "";
                    txtOrganizationUnitCode.Text = "";
                    txtOrganizationUnit.Text = "";

                    txtOrganizationUnitCode.ReadOnly = true;
                    imgbtnOrganizationUnit.Enabled = false;

                    lblWareHouse.Font.Bold = true;
                    lblOrganizationUnit.Font.Bold = false;
                    rqfvOrganizationUnitCode.Enabled = false;
                    SetGridColumn(false, true);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOpeningStockNo);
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
                    cmbNumberingSystem.Items.Clear();
                    txtNumberingSystem.Text = "";

                    SetGridColumn(false, false);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWareHouseCode);
                }
            }
            Set_Focus_To_Next_Control(txtWareHouseCode);
            ViewState["ImageButtonClicked"] = false;
        }

        protected void txtCompanyCode_TextChanged(object sender, EventArgs e)
        {
            if ((ViewState["MM_TOpeningStock_Detail"] as DataSet).Tables[pconstDataSet_Table_MM_TOpeningStockDetail].Rows.Count != 0)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_Company"] = true;
                return;
            }
            else
            {
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtCompanyCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCompanyCode.ID, out My_DataRow, 0, Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), txtCompanyCode.Text.Trim(), false, true, 0, 0, BL_Common.Common.Enum_SituationID.Three);
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                hdfCompanyID.Value = My_DataRow["ID"].ToString();
                txtCompanyCode.Text = My_DataRow["Code"].ToString();
                txtCompany.Text = My_DataRow["Description"].ToString();

                ViewState["CompanyCode"] = txtCompanyCode.Text;
                //if (My_DataRow["ID"].ToString() != "")
                //{
                //    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value), 0, 0, 0, 0, true, true);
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
            ViewState["ImageButtonClicked"] = false;
            Set_Focus_To_Next_Control(sender as Control);
        }

        protected void txtOpeningStockNo_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToBoolean(ViewState["ImageButtonClicked"]) == true)
            {
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, 5058, txtOpeningStockNo.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOpeningStockNo.ID, out My_DataRow, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginWarehouseID, 0, 0, txtOpeningStockNo.Text.Trim(), BL_Common.Common.Enum_SituationID.One);
                ViewState["ImageButtonClicked"] = false;
                if (My_DataRow["TransactionNumber"].ToString() != "")
                {
                    hdfOpeningStockNo.Value = My_DataRow["ID"].ToString();
                    txtOpeningStockNo.Text = My_DataRow["TransactionNumber"].ToString();
                    dtpOpeningStockDate.SelectedDate = Convert.ToDateTime(My_DataRow["TransactionDate"]);
                    ViewState["Search_From_TextChange"] = true;
                    btnSearch_Click(sender, e);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOpeningStockNo);
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpOpeningStockDate);
            }

        }

        protected void txtItem_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null;
            if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Seven, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdOpeningStockInformation_ItemCode.ToString()), out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, 0, (sender as TextBox).Text.Trim(), false, false, 0, 0, 0, BL_Common.Common.Enum_SituationID.Seven);
            }
            else
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Twelve, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdOpeningStockInformation_ItemCode.ToString()), out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, 0, (sender as TextBox).Text.Trim(), false, false, 0, 0, 0, BL_Common.Common.Enum_SituationID.Twelve);
            }
            (varGridEditableItem[pconst_grdOpeningStockInformation_ItemID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdOpeningStockInformation_ItemCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdOpeningStockInformation_Item].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            (varGridEditableItem[pconst_grdOpeningStockInformation_UOMID].Controls[0] as RadNumericTextBox).Text = My_DataRow["BaseUOMID"].ToString();
            (varGridEditableItem[pconst_grdOpeningStockInformation_UOMCode].Controls[0] as TextBox).Text = My_DataRow["BaseUOMCode"].ToString();
            (varGridEditableItem[pconst_grdOpeningStockInformation_UOM].Controls[0] as TextBox).Text = My_DataRow["BaseUOM"].ToString();
            (varGridEditableItem[pconst_grdOpeningStockInformation_DecimalAllowed].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["DecimalAllowed"].ToString() == "" ? "false" : My_DataRow["DecimalAllowed"].ToString());

            //(varGridEditableItem[pconst_grdOpeningStockInformation_OpeningUnits].Controls[0] as RadNumericTextBox).MaxValue = BL_Common.Common.Const_Decimal_Max_Value;
            //(varGridEditableItem[pconst_grdOpeningStockInformation_OpeningUnits].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptArrowKeys = false;
            //(varGridEditableItem[pconst_grdOpeningStockInformation_OpeningUnits].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptMouseWheel = false;

            //if ((varGridEditableItem[pconst_grdOpeningStockInformation_DecimalAllowed].Controls[0] as CheckBox).Checked == true)
            //{
            //    (varGridEditableItem[pconst_grdOpeningStockInformation_OpeningUnits].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 2;
            //    (varGridEditableItem[pconst_grdOpeningStockInformation_OpeningUnits].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = false;
            //    (varGridEditableItem[pconst_grdOpeningStockInformation_OpeningUnits].Controls[0] as RadNumericTextBox).NumberFormat.DecimalSeparator = ".";
            //}
            //else
            //{
            //    (varGridEditableItem[pconst_grdOpeningStockInformation_OpeningUnits].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 0;
            //    (varGridEditableItem[pconst_grdOpeningStockInformation_OpeningUnits].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = false;
            //    (varGridEditableItem[pconst_grdOpeningStockInformation_OpeningUnits].Controls[0] as RadNumericTextBox).NumberFormat.GroupSeparator = "";
            //    (varGridEditableItem[pconst_grdOpeningStockInformation_OpeningUnits].Controls[0] as RadNumericTextBox).NumberFormat.DecimalSeparator = " ";
            //}

            ViewState["SearchComponentButtonClicked"] = false;
            if (((varGridEditableItem[pconst_grdOpeningStockInformation_ItemID].Controls[0] as RadNumericTextBox).Text) != "" && (varGridEditableItem[pconst_grdOpeningStockInformation_UOMID].Controls[0] as RadNumericTextBox).Text != "")
            {
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, varGridEditableItem, (varGridEditableItem[pconst_grdOpeningStockInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdOpeningStockInformation_OpeningUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);

                if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdOpeningStockInformation_StorageLocationCode].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdOpeningStockInformation_StorageLocation].Controls[0] as TextBox));

                    }
                }
                else if (Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value) != 0)
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdOpeningStockInformation_StorageSectionCode].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdOpeningStockInformation_StorageSection].Controls[0] as TextBox));

                    }
                }

                if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                {
                    if (Convert.ToInt32((varGridEditableItem[pconst_grdOpeningStockInformation_ItemID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdOpeningStockInformation_ItemID].Controls[0] as RadNumericTextBox).Text) != 0)
                    {
                        if (Convert.ToInt32((varGridEditableItem[pconst_grdOpeningStockInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdOpeningStockInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text) == 0)
                        {
                            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Eight, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, (sender as TextBox).Text.ToString(), false, true, HttpUtility.UrlEncode(pconst_grdOpeningStockInformation_ItemCode.ToString()), out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, Convert.ToInt32((varGridEditableItem[pconst_grdOpeningStockInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue), Convert.ToInt32((varGridEditableItem[pconst_grdOpeningStockInformation_ItemID].Controls[0] as RadNumericTextBox).Text), (sender as TextBox).Text.Trim(), false, false, 0, 0, 0, BL_Common.Common.Enum_SituationID.Eight);
                            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Eight, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem_Configuration, (sender as TextBox).Text.ToString(), false, true, HttpUtility.UrlEncode(pconst_grdOpeningStockInformation_ItemCode.ToString()), out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem_Configuration, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, Convert.ToInt16(Request.QueryString["SSCID"]), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, Convert.ToInt32((varGridEditableItem[pconst_grdOpeningStockInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue), Convert.ToInt32((varGridEditableItem[pconst_grdOpeningStockInformation_ItemID].Controls[0] as RadNumericTextBox).Text), BL_Common.Common.Enum_SituationID.Eight);
                            (varGridEditableItem[pconst_grdOpeningStockInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text = My_DataRow["PreferedStorageLocationID"].ToString();
                            (varGridEditableItem[pconst_grdOpeningStockInformation_StorageLocationCode].Controls[0] as TextBox).Text = My_DataRow["PreferedStorageLocationCode"].ToString();
                            (varGridEditableItem[pconst_grdOpeningStockInformation_StorageLocation].Controls[0] as TextBox).Text = My_DataRow["PreferedStorageLocation"].ToString();

                            if (Convert.ToInt32((varGridEditableItem[pconst_grdOpeningStockInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdOpeningStockInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text) != 0)
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdOpeningStockInformation_OpeningUnits].Controls[0] as TextBox));
                            }
                        }
                    }
                    else
                    {
                        (varGridEditableItem[pconst_grdOpeningStockInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text = "";
                        (varGridEditableItem[pconst_grdOpeningStockInformation_StorageLocationCode].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[pconst_grdOpeningStockInformation_StorageLocation].Controls[0] as TextBox).Text = "";

                    }
                }

                if (Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value) != 0)
                {
                    if (Convert.ToInt32((varGridEditableItem[grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_StorageSectionID].UniqueName].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_StorageSectionID].UniqueName].Controls[0] as RadNumericTextBox).Text) == 0)
                    {
                        if (hdfStockIsManagedInSubDivision.Value == "" ? false : Convert.ToBoolean(hdfStockIsManagedInSubDivision.Value) == true)
                        {
                            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Eight, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, (sender as TextBox).Text.ToString(), false, true, HttpUtility.UrlEncode(pconst_grdOpeningStockInformation_ItemCode.ToString()), out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, 0, 0, Convert.ToInt32((varGridEditableItem[pconst_grdOpeningStockInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue), Convert.ToInt32((varGridEditableItem[pconst_grdOpeningStockInformation_ItemID].Controls[0] as RadNumericTextBox).Text), (sender as TextBox).Text.Trim(), false, false, 0, 0, 0, BL_Common.Common.Enum_SituationID.Eight);
                            (varGridEditableItem[grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_StorageSectionID].UniqueName].Controls[0] as RadNumericTextBox).Text = My_DataRow["StorageSectionID"].ToString();
                            (varGridEditableItem[pconst_grdOpeningStockInformation_StorageSectionCode].Controls[0] as TextBox).Text = My_DataRow["StorageSectionCode"].ToString();
                            (varGridEditableItem[pconst_grdOpeningStockInformation_StorageSection].Controls[0] as TextBox).Text = My_DataRow["StorageSection"].ToString();
                            (varGridEditableItem[pconst_grdOpeningStockInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text = My_DataRow["StorageBinID"].ToString();
                            (varGridEditableItem[pconst_grdOpeningStockInformation_StorageBinCode].Controls[0] as TextBox).Text = My_DataRow["StorageBinCode"].ToString();
                            (varGridEditableItem[pconst_grdOpeningStockInformation_StorageBin].Controls[0] as TextBox).Text = My_DataRow["StorageBin"].ToString();

                            if (Convert.ToInt32((varGridEditableItem[pconst_grdOpeningStockInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdOpeningStockInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text) != 0)
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdOpeningStockInformation_OpeningUnits].Controls[0] as TextBox));
                            }
                            else
                            {
                                if (Convert.ToInt32((varGridEditableItem[grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_StorageSectionID].UniqueName].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_StorageSectionID].UniqueName].Controls[0] as RadNumericTextBox).Text) != 0)
                                {
                                    if (objLogin_Information.MultiLanguageSupported == true)
                                    {
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdOpeningStockInformation_StorageBinCode].Controls[0] as TextBox));
                                    }
                                    else
                                    {
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdOpeningStockInformation_StorageBin].Controls[0] as TextBox));
                                    }
                                }
                            }
                        }
                    }
                }
                BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session, grdOpeningStockInformation, (varGridEditableItem[pconst_grdOpeningStockInformation_ItemCode].Controls[0] as TextBox).Text, (varGridEditableItem[pconst_grdOpeningStockInformation_Item].Controls[0] as TextBox).Text);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
            }
            hdfSearchComponent.Value = "";
        }

        protected void txtStorageLocation_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null;

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location, (sender as TextBox).Text.Trim(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdOpeningStockInformation_StorageLocationCode.ToString()), out My_DataRow,
                0, (sender as TextBox).Text, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), false, false, BL_Common.Common.Enum_SituationID.None);

            (varGridEditableItem[pconst_grdOpeningStockInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdOpeningStockInformation_StorageLocationCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdOpeningStockInformation_StorageLocation].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["SearchComponentButtonClicked"] = false;

            if (((varGridEditableItem[pconst_grdOpeningStockInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text) != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdOpeningStockInformation_OpeningUnits].Controls[0] as TextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
            }
            hdfSearchComponent.Value = "";
        }

        protected void txtStorageSection_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageSection, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdOpeningStockInformation_StorageSectionCode.ToString()), out My_DataRow, 0, (sender as TextBox).Text.Trim(), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), false, true, false, false, BL_Common.Common.Enum_SituationID.None);

            if ((grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_StorageSectionID].UniqueName.Contains("#")) == false)
            {
                (varGridEditableItem[pconst_grdOpeningStockInformation_StorageSectionID.Remove(pconst_grdOpeningStockInformation_StorageSectionID.Length - 1)].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            }
            else
            {
                (varGridEditableItem[pconst_grdOpeningStockInformation_StorageSectionID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            }

            (varGridEditableItem[pconst_grdOpeningStockInformation_StorageSectionCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdOpeningStockInformation_StorageSection].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["SearchComponentButtonClicked"] = false;

            if ((grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_StorageSectionID].UniqueName.Contains("#")) == false)
            {
                if (((varGridEditableItem[pconst_grdOpeningStockInformation_StorageSectionID.Remove(pconst_grdOpeningStockInformation_StorageSectionID.Length - 1)].Controls[0] as RadNumericTextBox).Text) != "")
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdOpeningStockInformation_StorageBinCode].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdOpeningStockInformation_StorageBin].Controls[0] as TextBox));

                    }
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                }
            }
            else
            {
                if (((varGridEditableItem[pconst_grdOpeningStockInformation_StorageSectionID].Controls[0] as RadNumericTextBox).Text) != "")
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdOpeningStockInformation_StorageBinCode].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdOpeningStockInformation_StorageBin].Controls[0] as TextBox));

                    }
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                }
            }
            hdfSearchComponent.Value = "";
        }


        protected void txtStorageBin_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null;

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageBin, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdOpeningStockInformation_StorageBinCode.ToString()), out My_DataRow, 0, (sender as TextBox).Text.Trim(), (varGridEditableItem[grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_StorageSectionID].UniqueName].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_StorageSectionID].UniqueName].Controls[0] as RadNumericTextBox).Text, false, false, BL_Common.Common.Enum_SituationID.None);
            (varGridEditableItem[pconst_grdOpeningStockInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdOpeningStockInformation_StorageBinCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdOpeningStockInformation_StorageBin].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["SearchComponentButtonClicked"] = false;

            if (((varGridEditableItem[pconst_grdOpeningStockInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text) != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdOpeningStockInformation_OpeningUnits].Controls[0] as TextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
            }
            hdfSearchComponent.Value = "";
        }

        protected void txtUOM_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow; DataSet My_DataSet = new DataSet();
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdOpeningStockInformation_UOMCode.ToString()), out My_DataRow, (sender as TextBox).Text, (varGridEditableItem[pconst_grdOpeningStockInformation_ItemID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdOpeningStockInformation_ItemID].Controls[0] as RadNumericTextBox).Text, false, false, BL_Common.Common.Enum_SituationID.None);
            (varGridEditableItem[pconst_grdOpeningStockInformation_UOMID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdOpeningStockInformation_UOMCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdOpeningStockInformation_UOM].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            (varGridEditableItem[pconst_grdOpeningStockInformation_DecimalAllowed].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["DecimalAllowed"].ToString() == "" ? "false" : My_DataRow["DecimalAllowed"].ToString());

            //(varGridEditableItem[pconst_grdOpeningStockInformation_OpeningUnits].Controls[0] as RadNumericTextBox).MaxValue = BL_Common.Common.Const_Decimal_Max_Value;
            //(varGridEditableItem[pconst_grdOpeningStockInformation_OpeningUnits].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptArrowKeys = false;
            //(varGridEditableItem[pconst_grdOpeningStockInformation_OpeningUnits].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptMouseWheel = false;

            //if ((varGridEditableItem[pconst_grdOpeningStockInformation_DecimalAllowed].Controls[0] as CheckBox).Checked == true)
            //{
            //    (varGridEditableItem[pconst_grdOpeningStockInformation_OpeningUnits].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 2;
            //    (varGridEditableItem[pconst_grdOpeningStockInformation_OpeningUnits].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = false;
            //    (varGridEditableItem[pconst_grdOpeningStockInformation_OpeningUnits].Controls[0] as RadNumericTextBox).NumberFormat.DecimalSeparator = ".";
            //}
            //else
            //{
            //    (varGridEditableItem[pconst_grdOpeningStockInformation_OpeningUnits].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 0;
            //    (varGridEditableItem[pconst_grdOpeningStockInformation_OpeningUnits].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = false;
            //    (varGridEditableItem[pconst_grdOpeningStockInformation_OpeningUnits].Controls[0] as RadNumericTextBox).NumberFormat.GroupSeparator = "";
            //    (varGridEditableItem[pconst_grdOpeningStockInformation_OpeningUnits].Controls[0] as RadNumericTextBox).NumberFormat.DecimalSeparator = " ";
            //}

            if (My_DataRow["ID"].ToString() == "")
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdOpeningStockInformation_UOMCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdOpeningStockInformation_UOM].Controls[0] as TextBox));
                }
            }
            else
            {
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, varGridEditableItem, (varGridEditableItem[pconst_grdOpeningStockInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdOpeningStockInformation_OpeningUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);

                if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {

                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdOpeningStockInformation_StorageLocationCode].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdOpeningStockInformation_StorageLocation].Controls[0] as TextBox));

                    }
                }
                else if (Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value) != 0)
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdOpeningStockInformation_StorageSectionCode].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdOpeningStockInformation_StorageSection].Controls[0] as TextBox));
                    }
                }

            }
            hdfSearchComponent.Value = "";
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

        protected void dsStockStatus_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsStockStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stockstatus, objLogin_Information.LoginLanguageID, false, false);
        }

        protected void dsCostingMethod_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsCostingMethod, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_item_costingmethod);
        }

        protected void cmbNumberingSystem_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
            Set_Numbering_System_ViewState();
            //Setting_Focust_To_First_Possible_Control();
        }

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            switch (Convert.ToInt16(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
                //By Vikram
                #region ForNumberingSystem
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForNumberingSystem:
                    {
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbNumberingSystem.ID, false);

                        if (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) != 0 && Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                        {
                            Search_For_NumberingSystem(true);
                            if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock_OU), (ViewState["MM_TOpeningStock_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                            {
                                Set_Operation_Button();
                            }

                        }
                        else if (Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value) != 0)
                        {
                            Search_For_NumberingSystem(false);
                            if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock_Warehouse), (ViewState["MM_TOpeningStock_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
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
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Company"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtCompanyCode.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                Set_Grid_Value_From_DataSet(0, 0, false);
                                txtCompanyCode_TextChanged(sender, e);
                            }
                            else
                            {
                                txtCompanyCode.Text = ViewState["CompanyCode"].ToString();
                            }
                            ViewState["ConfirmationPostBack_Company"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_OU"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtOrganizationUnitCode.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                Set_Grid_Value_From_DataSet(0, 0, false);
                                txtOrganizationUnit_TextChanged(sender, e);
                            }
                            else
                            {
                                txtOrganizationUnitCode.Text = ViewState["OrganizationUnitCode"].ToString();
                            }
                            Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                            ViewState["ConfirmationPostBack_OU"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_WH"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtWareHouseCode.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                Set_Grid_Value_From_DataSet(0, 0, false);
                                txtWareHouseCode_TextChanged(sender, e);
                            }
                            else
                            {
                                txtWareHouseCode.Text = ViewState["WareHouseCode"].ToString();
                            }
                            Set_Focus_To_Next_Control(txtWareHouseCode);
                            ViewState["ConfirmationPostBack_WH"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Save"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnSave.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                txtOpeningStockNo.Text = ViewState["OpeningStockNo"].ToString();
                                ViewState["Search_From_TextChange"] = true;
                                btnSearch_Click(sender, e);
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["OpeningStockNo"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["OpeningStockNo"];
                                }
                            }
                            else
                            {
                                Clear_Page_Control(true);
                                Set_Operation_Button();
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["OpeningStockNo"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["OpeningStockNo"];
                                }
                            }
                            ViewState["OpeningStockNo"] = "";
                            ViewState["ConfirmationPostBack_Save"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                    }
                    break;

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock));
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
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock_OU:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock_Warehouse:
                                    {
                                        if (varSearchComponent[2].ToString() == txtOpeningStockNo.ID.ToString())
                                        {
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(txtOpeningStockNo);
                                            varControlArrayList.Add(dtpOpeningStockDate);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.One);
                                            if (txtOpeningStockNo.Text != "")
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                btnSearch_Click(sender, e);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOpeningStockNo);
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

                                            if (Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value) != 0)
                                            {
                                                cmbNumberingSystem.Items.Clear();
                                                //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock_Warehouse, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, 0, 0, Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, true, true);
                                                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock_OU, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);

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

                                                if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock_Warehouse), (ViewState["MM_TOpeningStock_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                {
                                                    Set_Operation_Button();
                                                }

                                                hdfOrganizationUnitID.Value = "";
                                                txtOrganizationUnitCode.Text = "";
                                                txtOrganizationUnit.Text = "";

                                                txtOrganizationUnitCode.ReadOnly = true;
                                                imgbtnOrganizationUnit.Enabled = false;

                                                lblWareHouse.Font.Bold = true;
                                                lblOrganizationUnit.Font.Bold = false;
                                                rqfvOrganizationUnitCode.Enabled = false;
                                                SetGridColumn(false, true);
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOpeningStockNo);
                                            }
                                            else
                                            {
                                                if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) == 0)
                                                {
                                                    lblWareHouse.Font.Bold = false;
                                                    lblOrganizationUnit.Font.Bold = false;
                                                }
                                                //rqfvOrganizationUnitCode.Enabled = true;
                                                //txtOrganizationUnitCode.ReadOnly = false;
                                                imgbtnOrganizationUnit.Enabled = true;
                                                cmbNumberingSystem.Items.Clear();
                                                txtNumberingSystem.Text = "";

                                                SetGridColumn(false, false);
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWareHouseCode);
                                            }
                                            ViewState["WareHouseCode"] = txtWareHouseCode.Text;
                                            Set_Focus_To_Next_Control(txtWareHouseCode);
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganization:
                                    {
                                        if (varSearchComponent[2].ToString() == txtOrganizationUnitCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfOrganizationUnitID);
                                            varControlArrayList.Add(txtOrganizationUnitCode);
                                            varControlArrayList.Add(txtOrganizationUnit);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);

                                            if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                                            {

                                                cmbNumberingSystem.Items.Clear();
                                                // BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock_OU, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                                                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock_OU, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);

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

                                                if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock_OU), (ViewState["MM_TOpeningStock_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                {
                                                    Set_Operation_Button();
                                                }

                                                hdfWarehouseID.Value = "";
                                                txtWareHouseCode.Text = "";
                                                txtWareHouse.Text = "";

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
                                            ViewState["OrganizationUnitCode"] = txtOrganizationUnitCode.Text;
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
                                            Set_Focus_To_Next_Control(txtCompanyCode);


                                            ViewState["CompanyCode"] = txtCompanyCode.Text;


                                            //if (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) != 0)
                                            //{
                                            //    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value), 0, 0, 0, 0, true, true);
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
                                        Set_Focus_To_Next_Control(txtCompanyCode);
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom:
                                    {
                                        if (varSearchComponent_Grid[2] == grdOpeningStockInformation.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdOpeningStockInformation_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdOpeningStockInformation_UOMCode)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_UOMID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_UOMCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_UOM].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_DecimalAllowed].Controls[0] as CheckBox);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                                //((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_OpeningUnits].Controls[0] as RadNumericTextBox).MaxValue = BL_Common.Common.Const_Decimal_Max_Value;
                                                //((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_OpeningUnits].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptArrowKeys = false;
                                                //((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_OpeningUnits].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptMouseWheel = false;

                                                //if (((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_DecimalAllowed].Controls[0] as CheckBox).Checked == true)
                                                //{
                                                //    ((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_OpeningUnits].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 2;
                                                //    ((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_OpeningUnits].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = false;
                                                //    ((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_OpeningUnits].Controls[0] as RadNumericTextBox).NumberFormat.DecimalSeparator = ".";
                                                //}
                                                //else
                                                //{
                                                //    ((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_OpeningUnits].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 0;
                                                //    ((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_OpeningUnits].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = false;
                                                //    ((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_OpeningUnits].Controls[0] as RadNumericTextBox).NumberFormat.GroupSeparator = "";
                                                //    ((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_OpeningUnits].Controls[0] as RadNumericTextBox).NumberFormat.DecimalSeparator = " ";
                                                //}

                                                hdfSearchComponent.Value = "";

                                                if (((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_UOMID].Controls[0] as RadNumericTextBox).Text != "")
                                                {
                                                    BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, (e1.Item as GridEditableItem), ((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdOpeningStockInformation_OpeningUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
                                                    if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {

                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StorageLocationCode].Controls[0] as TextBox);
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StorageLocation].Controls[0] as TextBox);

                                                        }
                                                    }
                                                    else if (Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value) != 0)
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {

                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StorageSectionCode].Controls[0] as TextBox);
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StorageSection].Controls[0] as TextBox);

                                                        }
                                                    }
                                                }
                                                else
                                                {
                                                    if (objLogin_Information.MultiLanguageSupported == true)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_UOMCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_UOM].Controls[0] as TextBox));
                                                    }
                                                }
                                            }
                                            Session["grdOpeningStockInformation_Row"] = null;
                                        }
                                    }
                                    break;



                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location:
                                    {
                                        if (varSearchComponent_Grid[2] == grdOpeningStockInformation.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdOpeningStockInformation_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdOpeningStockInformation_StorageLocationCode)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StorageLocationID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StorageLocationCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StorageLocation].Controls[0] as TextBox);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                hdfSearchComponent.Value = "";

                                                if (((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text == "")
                                                {
                                                    if (objLogin_Information.MultiLanguageSupported == true)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StorageLocationCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StorageLocation].Controls[0] as TextBox));
                                                    }

                                                }
                                                else
                                                {

                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_OpeningUnits].Controls[0] as TextBox));

                                                }
                                            }
                                            Session["grdOpeningStockInformation_Row"] = null;
                                        }
                                    }
                                    break;


                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageSection:
                                    {
                                        if (varSearchComponent_Grid[2] == grdOpeningStockInformation.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdOpeningStockInformation_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdOpeningStockInformation_StorageSectionCode)
                                            {
                                                if ((grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_StorageSectionID].UniqueName.Contains("#")) == false)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StorageSectionID.Remove(pconst_grdOpeningStockInformation_StorageSectionID.Length - 1)].Controls[0] as RadNumericTextBox);
                                                }
                                                else
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StorageSectionID].Controls[0] as RadNumericTextBox);
                                                }
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StorageSectionCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StorageSection].Controls[0] as TextBox);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                hdfSearchComponent.Value = "";
                                                if ((grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_StorageSectionID].UniqueName.Contains("#")) == false)
                                                {
                                                    if (((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StorageSectionID.Remove(pconst_grdOpeningStockInformation_StorageSectionID.Length - 1)].Controls[0] as RadNumericTextBox).Text == "")
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StorageSectionCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StorageSection].Controls[0] as TextBox));
                                                        }


                                                    }
                                                    else
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StorageBinCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StorageBin].Controls[0] as TextBox));
                                                        }
                                                    }
                                                }
                                                else
                                                {
                                                    if (((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StorageSectionID].Controls[0] as RadNumericTextBox).Text == "")
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StorageSectionCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StorageSection].Controls[0] as TextBox));
                                                        }
                                                    }
                                                    else
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StorageBinCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StorageBin].Controls[0] as TextBox));
                                                        }
                                                    }
                                                }
                                            }
                                            Session["grdOpeningStockInformation_Row"] = null;
                                        }
                                    }
                                    break;

                                //case (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageBin:
                                //    {
                                //        if (varSearchComponent_Grid[2] == grdOpeningStockInformation.ID)
                                //        {
                                //            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdOpeningStockInformation_Row"];
                                //            if (varSearchComponent[2].ToString() == pconst_grdOpeningStockInformation_StorageBinCode)
                                //            {
                                //                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StorageBinID].Controls[0] as RadNumericTextBox);
                                //                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StorageBinCode].Controls[0] as TextBox);
                                //                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StorageBin].Controls[0] as TextBox);
                                //                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                //                hdfSearchComponent.Value = "";

                                //                if (((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text == "")
                                //                {
                                //                    if (objLogin_Information.MultiLanguageSupported == true)
                                //                    {
                                //                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StorageBinCode].Controls[0] as TextBox));
                                //                    }
                                //                    else
                                //                    {
                                //                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StorageBin].Controls[0] as TextBox));
                                //                    }
                                //                }
                                //                else
                                //                {
                                //                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_OpeningUnits].Controls[0] as TextBox);
                                //                }
                                //            }
                                //            Session["grdOpeningStockInformation_Row"] = null;
                                //        }
                                //    }
                                //    break;





                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem:
                                    {
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdOpeningStockInformation.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdOpeningStockInformation_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdOpeningStockInformation_ItemCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_ItemID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_ItemCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_Item].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_UOMID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_UOMCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_UOM].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_DecimalAllowed].Controls[0] as CheckBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                    //((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_OpeningUnits].Controls[0] as TextBox).MaxValue = BL_Common.Common.Const_Decimal_Max_Value;
                                                    //((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_OpeningUnits].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptArrowKeys = false;
                                                    //((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_OpeningUnits].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptMouseWheel = false;

                                                    //if (((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_DecimalAllowed].Controls[0] as CheckBox).Checked == true)
                                                    //{
                                                    //    ((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_OpeningUnits].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 2;
                                                    //    ((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_OpeningUnits].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = false;
                                                    //    ((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_OpeningUnits].Controls[0] as RadNumericTextBox).NumberFormat.DecimalSeparator = ".";
                                                    //}
                                                    //else
                                                    //{
                                                    //    ((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_OpeningUnits].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 0;
                                                    //    ((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_OpeningUnits].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = false;
                                                    //    ((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_OpeningUnits].Controls[0] as RadNumericTextBox).NumberFormat.GroupSeparator = "";
                                                    //    ((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_OpeningUnits].Controls[0] as RadNumericTextBox).NumberFormat.DecimalSeparator = " ";
                                                    //}

                                                    hdfSearchComponent.Value = "";

                                                    DataRow My_DataRow;
                                                    if ((((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_ItemID].Controls[0] as RadNumericTextBox).Text) != "" && ((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_UOMID].Controls[0] as RadNumericTextBox).Text != "")
                                                    {
                                                        BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, (e1.Item as GridEditableItem), ((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdOpeningStockInformation_OpeningUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
                                                        if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StorageLocationCode].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StorageLocation].Controls[0] as TextBox));

                                                            }
                                                        }
                                                        else if (Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value) != 0)
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StorageSectionCode].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StorageSection].Controls[0] as TextBox));

                                                            }
                                                        }

                                                        if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                                                        {
                                                            if (Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_ItemID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_ItemID].Controls[0] as RadNumericTextBox).Text) != 0)
                                                            {
                                                                if (Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text) == 0)
                                                                {
                                                                    //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Eight, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, "", false, true, HttpUtility.UrlEncode(pconst_grdOpeningStockInformation_ItemCode.ToString()), out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, Convert.ToByte(((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue), Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_ItemID].Controls[0] as RadNumericTextBox).Text), "", false, false, 0, 0, 0, BL_Common.Common.Enum_SituationID.Eight);
                                                                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Eight, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem_Configuration, "", false, true, HttpUtility.UrlEncode(pconst_grdOpeningStockInformation_ItemCode.ToString()), out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem_Configuration, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, Convert.ToInt16(Request.QueryString["SSCID"]), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue), Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_ItemID].Controls[0] as RadNumericTextBox).Text), BL_Common.Common.Enum_SituationID.Eight);
                                                                    ((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text = My_DataRow["PreferedStorageLocationID"].ToString();
                                                                    ((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StorageLocationCode].Controls[0] as TextBox).Text = My_DataRow["PreferedStorageLocationCode"].ToString();
                                                                    ((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StorageLocation].Controls[0] as TextBox).Text = My_DataRow["PreferedStorageLocation"].ToString();

                                                                    if (Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text) != 0)
                                                                    {
                                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_OpeningUnits].Controls[0] as TextBox));
                                                                    }
                                                                }
                                                            }
                                                        }

                                                        if (Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value) != 0)
                                                        {
                                                            if (Convert.ToInt32(((e1.Item as GridEditableItem)[grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_StorageSectionID].UniqueName].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_StorageSectionID].UniqueName].Controls[0] as RadNumericTextBox).Text) == 0)
                                                            {
                                                                if (hdfStockIsManagedInSubDivision.Value == "" ? false : Convert.ToBoolean(hdfStockIsManagedInSubDivision.Value) == true)
                                                                {
                                                                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Eight, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, "", false, true, HttpUtility.UrlEncode(pconst_grdOpeningStockInformation_ItemCode.ToString()), out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, 0, 0, Convert.ToByte(((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue), Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_ItemID].Controls[0] as RadNumericTextBox).Text), "", false, false, 0, 0, 0, BL_Common.Common.Enum_SituationID.Eight);
                                                                    ((e1.Item as GridEditableItem)[grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_StorageSectionID].UniqueName].Controls[0] as RadNumericTextBox).Text = My_DataRow["StorageSectionID"].ToString();
                                                                    ((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StorageSectionCode].Controls[0] as TextBox).Text = My_DataRow["StorageSectionCode"].ToString();
                                                                    ((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StorageSection].Controls[0] as TextBox).Text = My_DataRow["StorageSection"].ToString();
                                                                    ((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text = My_DataRow["StorageBinID"].ToString();
                                                                    ((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StorageBinCode].Controls[0] as TextBox).Text = My_DataRow["StorageBinCode"].ToString();
                                                                    ((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StorageBin].Controls[0] as TextBox).Text = My_DataRow["StorageBin"].ToString();

                                                                    if (Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text) != 0)
                                                                    {
                                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_OpeningUnits].Controls[0] as TextBox));
                                                                    }
                                                                    else
                                                                    {
                                                                        if (Convert.ToInt32(((e1.Item as GridEditableItem)[grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_StorageSectionID].UniqueName].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[grdOpeningStockInformation.Columns[pconst_grdOpeningStockInformation_ColIndex_StorageSectionID].UniqueName].Controls[0] as RadNumericTextBox).Text) != 0)
                                                                        {
                                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                                            {
                                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StorageBinCode].Controls[0] as TextBox));
                                                                            }
                                                                            else
                                                                            {
                                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_StorageBin].Controls[0] as TextBox));
                                                                            }
                                                                        }
                                                                    }
                                                                }
                                                            }
                                                        }
                                                        BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session, grdOpeningStockInformation, ((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_ItemCode].Controls[0] as TextBox).Text, ((e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_Item].Controls[0] as TextBox).Text);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdOpeningStockInformation_ItemCode].Controls[0] as TextBox);
                                                    }
                                                }
                                                Session["grdOpeningStockInformation_Row"] = null;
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
            hdfSearchComponent.Value = "";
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
                    //Set_Calendar_Property(sender, varSelectedDate);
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

        //protected void calEntryDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceEntryDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, calEntryDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(dtpEntryDate);
        //}

        //private void Set_Calendar_Property(object sender, DateTime varDate)
        //{
        //    if ((sender as TextBox).ID == dtpEntryDate.ID)
        //    {
        //        calEntryDate.VisibleDate = varDate;
        //        calEntryDate.SelectedDate = varDate;
        //    }

        //}

        protected void lnkbtnPrintBarcode_click(object sender, EventArgs e)
        {

            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

            objWS_Report = new WS_DentaSoft.WS_Reports();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            ReportDocument myReportDocument = new ReportDocument();
            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_MM_PrintBarcodeForItem.rpt"));
            if (objWS_Report.Show_RPT_PP_GenerateBarcodeForItem(Session, this, myReportDocument,
                (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock_OU, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock_OU,
                Convert.ToInt32(ViewState["OpeningStockID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["OpeningStockID"]),
                Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]), "", txtOpeningStockNo.Text.Trim(), "", ""
                ) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
                return;
            }


        }

        #region Assets Associated Information

        protected void grdAssetDetails_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Set_Edit_grdAssetDetails"]) == true)
            {
                for (int i = 0; i < grdAssetDetails.Items.Count; i++)
                {
                    grdAssetDetails.Items[i].Edit = true;
                }
                ViewState["Set_Edit_grdAssetDetails"] = false;
                grdAssetDetails.Rebind();
            }
        }

        protected void grdAssetDetails_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdAssetDetails, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management);
        }

        protected void grdAssetDetails_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdAssetDetails.DataSource = (ViewState["Dataset_MySQLDataSet"] as DataSet).Tables[0];
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful))
                {
                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                    objWS_MaterialManagement.Save_Asset_Associated_Information((ViewState["Dataset_MySQLDataSet"] as DataSet), 0);
                    //grdAssetDetails.DataSource = objWS_MaterialManagement.Search_Asset_Associated_Information(
                    //5006, Convert.ToInt32(ViewState["OpeningStockID"]), Convert.ToInt32(ViewState["ReferenceID"]));
                    //grdAssetDetails.DataBind();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnAssociatedInfo);
                    ajxmngr.Alert("Information update successfuly.");
                }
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

        protected void btnAssociatedInfo_click(object sender, EventArgs e)
        {
            try
            {
                ViewState["Set_Edit_grdAssetDetails"] = true;
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                DataSet Dataset_MySQLDataSet = new DataSet();
                Dataset_MySQLDataSet = objWS_MaterialManagement.Search_Asset_Associated_Information(
                (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock_OU,
                Convert.ToInt32(ViewState["OpeningStockID"]),
                Convert.ToInt32(ViewState["ReferenceID"]));
                grdAssetDetails.DataSource = Dataset_MySQLDataSet;
                grdAssetDetails.DataBind();
                ViewState["Dataset_MySQLDataSet"] = Dataset_MySQLDataSet;
                if (Dataset_MySQLDataSet.Tables[0].Rows.Count > 0)
                {
                    tltpAssetDetails.Show();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAssetDetails);
                }
                else
                {
                    ajxmngr.Alert("Nothing to display.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnAssociatedInfo);
                }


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

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                SQL_MyDataSet_Detail_Information = (ViewState["Dataset_MySQLDataSet"] as DataSet);
                for (int i = 0; i < grdAssetDetails.Items.Count; i++)
                {
                    //for (int j = 0; j < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; j++)
                    //{
                    //    if ((grdAssetDetails.Items[i]["BarcodeNo"].Controls[0] as TextBox).Text == SQL_MyDataSet_Detail_Information.Tables[0].Rows[j]["BarcodeNo"].ToString())
                    //    {
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo"] = (grdAssetDetails.Items[i]["SerialNo"].Controls[0] as TextBox).Text;
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["WarantyInDays"] = (grdAssetDetails.Items[i]["WarantyInDays"].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdAssetDetails.Items[i]["WarantyInDays"].Controls[0] as RadNumericTextBox).Text;
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["remark"] = (grdAssetDetails.Items[i]["remark"].Controls[0] as TextBox).Text;
                    if ((grdAssetDetails.Items[i]["PurchaseDate"].Controls[0] as RadDatePicker).SelectedDate != null)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PurchaseDate"] = (grdAssetDetails.Items[i]["PurchaseDate"].Controls[0] as RadDatePicker).SelectedDate;
                    }
                    //    }
                    //}
                }
                ViewState["Dataset_MySQLDataSet"] = SQL_MyDataSet_Detail_Information;
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }



        #endregion

        protected void btnExportToExcel_Click(object sender, EventArgs e)
        {
            if (dtpFromDate.SelectedDate != null && dtpToDate.SelectedDate != null)
            {
                //Make a DB Call to get the details and then export to excel the output datatable.
                DataSet ds = new DataSet();
                ds = new BL_Common.Form_Common_Method().Get_MM_Common_InvoiceDetail(5118, Convert.ToDateTime(dtpFromDate.SelectedDate), Convert.ToDateTime(dtpToDate.SelectedDate));

                string FileName = "OpeningStock";

                string attachment = "attachment; filename=" + FileName + ".xls";
                HttpContext.Current.Response.Clear();
                HttpContext.Current.Response.AddHeader("content-disposition", attachment);
                HttpContext.Current.Response.ContentType = "application/vnd.ms-excel";
                string sTab = "";
                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    DataTable dt = new DataTable();
                    dt = ds.Tables[0];
                    foreach (DataColumn dc in dt.Columns)
                    {
                        HttpContext.Current.Response.Write(sTab + dc.ColumnName);
                        sTab = "\t";
                    }
                    HttpContext.Current.Response.Write("\n");
                    int i;
                    foreach (DataRow dr in dt.Rows)
                    {
                        sTab = "";
                        for (i = 0; i < dt.Columns.Count; i++)
                        {
                            HttpContext.Current.Response.Write(sTab + dr[i].ToString());
                            sTab = "\t";
                        }
                        HttpContext.Current.Response.Write("\n");
                    }
                    HttpContext.Current.Response.End();
                }
            }
            else
            {
                ajxmngr.Alert("Please select both dates to export.");
            }
        }


        //page Lock system
        protected void dtpOpeningStockDate_SelectedDateChanged(object sender, Telerik.Web.UI.Calendar.SelectedDateChangedEventArgs e)
        {
            Page_Locking_Setup();
        }
        protected void Page_Locking_Setup()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            if (dtpOpeningStockDate.SelectedDate != null && BL_Common.Form_Common_Method.Check_PageLockingSystem(Convert.ToInt16(Request.QueryString["SSCID"]), Convert.ToInt32(objLogin_Information.LoginUserID), dtpOpeningStockDate.SelectedDate.Value, objLogin_Information.FinancialYearClose) == true)
            {
                btnSave.Enabled = false;
                btnSaveAndAuthorize.Enabled = false;
                dtpOpeningStockDate.SelectedDate = null;
                ajxmngr.Alert(BL_Common.Common.Const_PageLock_Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpOpeningStockDate);
                return;

            }
            else
            {
                if (objLogin_Information.FinancialYearClose == false)
                {
                    btnSave.Enabled = Convert.ToBoolean((ViewState["MM_TOpeningStock_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Insert]["Hasprivilege"]) || Convert.ToBoolean((ViewState["MM_TOpeningStock_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Granted]["Hasprivilege"]);
                    btnSaveAndAuthorize.Enabled = Convert.ToBoolean((ViewState["MM_TOpeningStock_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Insert]["Hasprivilege"]) || Convert.ToBoolean((ViewState["MM_TOpeningStock_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Granted]["Hasprivilege"]);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
            }
        }

        protected void lnkbtnPrintNewBarcode_Click(object sender, EventArgs e)
        {

            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

            objWS_Report = new WS_DentaSoft.WS_Reports();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            ReportDocument myReportDocument = new ReportDocument();
            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_MM_PrintBarcodeForItem_New.rpt"));
            if (objWS_Report.Show_RPT_PP_GenerateBarcodeForItem(Session, this, myReportDocument,
                (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock_OU, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock_OU,
                Convert.ToInt32(ViewState["OpeningStockID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["OpeningStockID"]),
                Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]), "", txtOpeningStockNo.Text.Trim(), "", ""
                ) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
                return;
            }


        }

    }
}