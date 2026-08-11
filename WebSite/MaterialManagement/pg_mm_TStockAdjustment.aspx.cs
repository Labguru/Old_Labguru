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
namespace DentaSoft.MaterialManagement
{
    public partial class pg_mm_TStockAdjustment : System.Web.UI.Page
    {
        #region Varibles_Declaration....>> VAIBHAV....

        const byte pconstDataSet_Table_MM_TStockAdjustment = 0;
        const byte pconstDataSet_Table_MM_TStockAdjustmentDetail = 0;

        WS_DentaSoft.WS_MaterialManagement objWS_MaterialManagement;
        //WS_DentaSoft.WS_Logistic objWS_Logistic;
        WS_DentaSoft.WS_Reports objWS_Report;
        WS_DentaSoft.WS_Common objWS_Common;
      
        int pvarDataSet_RowCounter;

        const string pconst_grdItemInformation_Edit = "Edit";
        const string pconst_grdItemInformation_Delete = "Delete";
        const string pconst_grdItemInformation_SerialNumber = "SerialNo";
        const string pconst_grdItemInformation_StockAdjustmentDetailID = "StockAdjustmentDetailID";
        const string pconst_grdItemInformation_ReferenceID = "ReferenceID";
        const string pconst_grdItemInformation_StockAdjustmentID = "StockAdjustmentID";
        const string pconst_grdItemInformation_ItemID = "ItemID#";
        const string pconst_grdItemInformation_ItemCode = "ItemCode";
        const string pconst_grdItemInformation_Item = "Item";
        const string pconst_grdItemInformation_UOMID = "UOMID#";
        const string pconst_grdItemInformation_UOMCode = "UOMCode@";
        const string pconst_grdItemInformation_UOM = "UOM$";
        const string pconst_grdItemInformation_DecimalAllowed = "DecimalAllowed";
        const string pconst_grdItemInformation_StockTypeID = "StockTypeID#";
        const string pconst_grdItemInformation_StockSubTypeID = "StockSubTypeID#";
        const string pconst_grdItemInformation_StockSubType = "StockSubType";
        const string pconst_grdItemInformation_StockStatusID = "StockStatusID#";
        const string pconst_grdItemInformation_StockStatus = "StockStatus";
        const string pconst_grdItemInformation_StorageLocationID = "StorageLocationID#";
        const string pconst_grdItemInformation_StorageLocationCode = "StorageLocationCode@";
        const string pconst_grdItemInformation_StorageLocation = "StorageLocation$";

        const string pconst_grdItemInformation_StorageSectionID = "StorageSectionID#";
        const string pconst_grdItemInformation_StorageSectionIDNotComp = "StorageSectionID";
        const string pconst_grdItemInformation_StorageSectionCode = "StorageSectionCode@";
        const string pconst_grdItemInformation_StorageSection = "StorageSection$";

        const string pconst_grdItemInformation_StorageBinID = "StorageBinID";
        const string pconst_grdItemInformation_StorageBinCode = "StorageBinCode@";
        const string pconst_grdItemInformation_StorageBin = "StorageBin$$";

        const string pconst_grdItemInformation_ActualStock = "ActualStock#";
        const string pconst_grdItemInformation_StockAsPerSystem = "StockAsPerSystem";
        const string pconst_grdItemInformation_AdjustmentStock = "AdjustmentStock#";
        const string pconst_grdItemInformation_AdjustmentStockNotComp = "AdjustmentStock";
        const string pconst_grdItemInformation_ActualCost = "ActualCost#";
        const string pconst_grdItemInformation_CostAsPerSystem = "CostAsPerSystem";
        const string pconst_grdItemInformation_AdjustmentAmount = "AdjustmentAmount#";
        const string pconst_grdItemInformation_AdjustmentAmountNotComp = "AdjustmentAmount";
        const string pconst_grdItemInformation_StockCostAsPerSystem = "StockCostAsPerSystem";
        const string pconst_grdItemInformation_ActualStockCost = "ActualStockCost";
        const string pconst_grdItemInformation_Remark = "Remark";
        const string pconst_grdItemInformation_Remark1 = "Remark1";
        const string pconst_grdItemInformation_Createdby = "Createdby";
        const string pconst_grdItemInformation_CreationDate = "CreationDate";
        const string pconst_grdItemInformation_ModifyBy = "ModifyBy";
        const string pconst_grdItemInformation_ModificationDate = "ModificationDate";


        const int pconst_grdItemInformation_ColIndex_Edit = 0;
        const int pconst_grdItemInformation_ColIndex_Delete = 1;
        const int pconst_grdItemInformation_ColIndex_SerialNo = 2;
        const int pconst_grdItemInformation_ColIndex_StockAdjustmentDetailID = 3;
        const int pconst_grdItemInformation_ColIndex_ReferenceID = 4;
        const int pconst_grdItemInformation_ColIndex_StockAdjustmentID = 5;
        const int pconst_grdItemInformation_ColIndex_ItemID = 6;
        const int pconst_grdItemInformation_ColIndex_ItemCode = 7;
        const int pconst_grdItemInformation_ColIndex_Item = 8;
        const int pconst_grdItemInformation_ColIndex_UOMID = 9;
        const int pconst_grdItemInformation_ColIndex_UOMCode = 10;
        const int pconst_grdItemInformation_ColIndex_UOM = 11;
        const int pconst_grdItemInformation_ColIndex_DecimalAllowed = 12;
        const int pconst_grdItemInformation_ColIndex_StockTypeID = 13;
        const int pconst_grdItemInformation_ColIndex_StockSubTypeID = 14;
        const int pconst_grdItemInformation_ColIndex_StockSubType = 15;
        const int pconst_grdItemInformation_ColIndex_StockStatusID = 16;
        const int pconst_grdItemInformation_ColIndex_StockStatus = 17;
        const int pconst_grdItemInformation_ColIndex_StorageLocationID = 18;
        const int pconst_grdItemInformation_ColIndex_StorageLocationCode = 19;
        const int pconst_grdItemInformation_ColIndex_StorageLocation = 20;
        const int pconst_grdItemInformation_ColIndex_StorageSectionID = 21;
        const int pconst_grdItemInformation_ColIndex_StorageSectionCode = 22;
        const int pconst_grdItemInformation_ColIndex_StorageSection = 23;
        const int pconst_grdItemInformation_ColIndex_StorageBinID = 24;
        const int pconst_grdItemInformation_ColIndex_StorageBinCode = 25;
        const int pconst_grdItemInformation_ColIndex_StorageBin = 26;
        const int pconst_grdItemInformation_ColIndex_ActualStock = 27;
        const int pconst_grdItemInformation_ColIndex_StockAsPerSystem = 28;
        const int pconst_grdItemInformation_ColIndex_AdjustmentStock = 29;
        const int pconst_grdItemInformation_ColIndex_ActualCost = 30;
        const int pconst_grdItemInformation_ColIndex_CostAsPerSystem = 31;
        const int pconst_grdItemInformation_ColIndex_BaseUOMUnits = 32;
        const int pconst_grdItemInformation_ColIndex_AdjustmentAmount = 33;
        const int pconst_grdItemInformation_ColIndex_StockCostAsPerSystem = 34;
        const int pconst_grdItemInformation_ColIndex_ActualStockCost = 35;
        const int pconst_grdItemInformation_ColIndex_Remark = 36;
        const int pconst_grdItemInformation_ColIndex_Remark1 = 37;
        const int pconst_grdItemInformation_ColIndex_Createdby = 38;
        const int pconst_grdItemInformation_ColIndex_CreationDate = 39;
        const int pconst_grdItemInformation_ColIndex_ModifyBy = 40;
        const int pconst_grdItemInformation_ColIndex_ModificationDate = 41;

        #endregion

        #region Set_Validator_Message....>> VAIBHAV....

        private void Set_Validator_Error_Message()
        {
            try
            {
                rqfvOrganizationUnitCode.ErrorMessage = (Session["MM_TStockAdjustment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvNumberingSystem.ErrorMessage = (Session["MM_TStockAdjustment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvStockAdjustmentNo.ErrorMessage = (Session["MM_TStockAdjustment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvStockAdjustmentDate.ErrorMessage = (Session["MM_TStockAdjustment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvEntryDate.ErrorMessage = (Session["MM_TStockAdjustment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                rqfvAdjustmentType.ErrorMessage = (Session["MM_TStockAdjustment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString();
                rqfvStatus.ErrorMessage = (Session["MM_TStockAdjustment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Navigate_Button....>> VAIBHAV....

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["MM_TStockAdjustment_DataSet"] == null ? null : (Session["MM_TStockAdjustment_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TStockAdjustment]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["MM_TStockAdjustment_DataSet"] == null ? null : (Session["MM_TStockAdjustment_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TStockAdjustment]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton_Top);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }
        #endregion

        #region Set_Operation_Button....>> VAIBHAV....

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["MM_TStockAdjustment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["MM_TStockAdjustment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton, true);
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["MM_TStockAdjustment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["MM_TStockAdjustment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton_Top, true);
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton, (Session["MM_TStockAdjustment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton_Top, (Session["MM_TStockAdjustment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Activate_Related_Buttons

        private void ActivateRelatedButtons()
        {
            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                lnkbtnUploadDocument.Enabled = true;
                lnkbtnUploadDocument.Attributes.Add("OnClick", "Open_ScanDocument('" + Convert.ToInt32(ViewState["StockAdjustmentID"]) + "','" + Convert.ToInt32(ViewState["ReferenceID"]) + "'," + (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment + "," + 0 + ")");
            }
            else
            {
                lnkbtnUploadDocument.Enabled = false;
                lnkbtnUploadDocument.Attributes.Remove("OnClick");
            }
        }
        #endregion

        #region Saving_Validation....>> VAIBHAV....

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button enum_Operation_Button)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            ////
            //          Saving Validation Is Placed in right sequence acording to me...
            //          So If U Found something wrng than please specify it else I'll not come to know...
            /////

            //if (Convert.ToBoolean(ViewState["FromGetDetail"]) == true)
            //{
            //    bool editrowfound = false;
            //    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
            //    {
            //        if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_Delete]) == false)
            //        {
            //            if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_Edit]) == true)
            //            {
            //                editrowfound = true;
            //            }
            //        }
            //        if (editrowfound == true)
            //        {
            //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            //        }
            //    }
            //    if (editrowfound == true)
            //    {
            //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            //    }
            //    else
            //    {
            //        ajxmngr.Alert((Session["MM_TStockAdjustment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyTwo]["Description"].ToString());
            //        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, 0, pconst_grdItemInformation_ItemCode, true);
            //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //    }
            //}
            //}

            //for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
            //{
            //    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_Delete]) == false)
            //    {
            //        if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ?BL_Common.Common.Const_Zero_Value_In_String_DataType:hdfOrganizationUnitID.Value)!=0)
            //        {
            //            if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_StorageLocationID.Remove(pconst_grdItemInformation_StorageLocationID.Length - 1)]) == 0)
            //            {
            //                ajxmngr.Alert((Session["MM_TStockAdjustment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
            //                if (objLogin_Information.MultiLanguageSupported == true)
            //                {
            //                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_StorageLocationCode, true);
            //                }
            //                else
            //                {
            //                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_StorageLocation, true);

            //                }
            //                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //            }
            //        }
            //        if (Convert.ToInt32(hdfWarehouseID.Value == "" ?BL_Common.Common.Const_Zero_Value_In_String_DataType:hdfWarehouseID.Value)!=0)
            //        {
            //            if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_StorageSectionID.Remove(pconst_grdItemInformation_StorageSectionID.Length - 1)]) == 0)
            //            {
            //                ajxmngr.Alert((Session["MM_TStockAdjustment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne]["Description"].ToString());
            //                if (objLogin_Information.MultiLanguageSupported == true)
            //                {
            //                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_StorageSectionCode, true);
            //                }
            //                else
            //                {
            //                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_StorageSection, true);

            //                }
            //                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //            }
            //        }
            //    }
            //}



            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];

            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            //objWS_Logistic = new WS_DentaSoft.WS_Logistic();

            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)Session["MM_TStockAdjustment_Detail"];

            DateTime varEffectiveFrom;
            DateTime varEffectiveTo;
            try
            {
                if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize ? true : false), false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["MM_TStockAdjustment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                ////
                //          Saving Validation Is Placed in right sequence according to me...
                //          So If U Found something wrng than please specify it else I'll not come to know...
                /////

                varEffectiveFrom = Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text));
                varEffectiveTo = Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text));// == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)

                if (BL_Common.Form_Common_Method.TransactionDate_Validation(Session, ajxmngr, lblStockAdjustmentDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtStockAdjustmentDate.Text)), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToInt32(cmbNumberingSystem.SelectedValue), varEffectiveFrom, varEffectiveTo) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStockAdjustmentDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Form_Common_Method.EntryDate_Validation_New(Session, ajxmngr, lblEntryDate, lblStockAdjustmentDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEntryDate.Text)), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtStockAdjustmentDate.Text))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEntryDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                //$$ Grid Validation

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdItemInformation, false) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["MM_TStockAdjustment_Detail"] as DataSet).Tables[0], pconst_grdItemInformation_ItemCode, pconst_grdItemInformation_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                /*Autorize  Validation for Grid */

                //if ((cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize))) || (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize))
                //{
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdItemInformation, (Session["MM_TStockAdjustment_Detail"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdItemInformation_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdItemInformation_ColIndex_ItemID, pconst_grdItemInformation_ColIndex_StockSubTypeID, pconst_grdItemInformation_ColIndex_StockStatusID, pconst_grdItemInformation_ColIndex_StorageLocationID) == false)
                {
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (Convert.ToBoolean(ViewState["FromGetDetail"]) == true)
                {
                    DataRow[] dr;
                    dr = (Session["MM_TStockAdjustment_Detail"] as DataSet).Tables[0].Select("Edit=true");

                    if (dr.Length > 0)
                    {
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                    }
                    else
                    {
                        ajxmngr.Alert((Session["MM_TStockAdjustment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyTwo]["Description"].ToString());
                        BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdItemInformation, 0, pconst_grdItemInformation_ItemCode, true);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }

                if ((cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize))) || (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize))
                {
                    //      Check OU...
                    byte varRetVal = 0;
                    int varIndex = 0;


                    //decimal varSystemTotalStock = 0;
                    //decimal varActualTotalStock = 0;


                    int varRowIndex;
                    varRetVal = objWS_MaterialManagement.MM_TStockAdjustment_SavingValidation(
                        Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                        Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value),
                        Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value),
                        Convert.ToInt32(ViewState["ReferenceID"]),
                        objLogin_Information.LoginFinancialYearID, Convert.ToByte(hdfCurrencyID.Value),
                        Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtStockAdjustmentDate.Text)),
                        Session["MM_TStockAdjustment_Detail"] as DataSet, out varRowIndex,
                        Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value));


                    switch (varRetVal)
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
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Warehouse_Company_Unmapped_Or_Locked:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Warehouse_Company_Unmapped_Or_Locked]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWareHouseCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Company:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Company]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Account_For_Item:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Account_For_Item]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdItemInformation, varRowIndex, pconst_grdItemInformation_ItemCode, true);

                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight:
                            {
                                ajxmngr.Alert((Session["MM_TStockAdjustment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdItemInformation, varRowIndex, pconst_grdItemInformation_ItemCode, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                    }




                    

                    objWS_Common = new WS_DentaSoft.WS_Common();

                    int varOutputRowCounter = 0;
                    decimal varMinimumRate = 0;
                    decimal varMaximumRate = 0;
                    varRetVal = objWS_Common.Saving_Validation(BL_Common.Common.Enum_GridType.EditDelete, BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment, (Session["MM_TStockAdjustment_Detail"] as DataSet).Tables[pconstDataSet_Table_MM_TStockAdjustmentDetail], true,
                        Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtStockAdjustmentDate.Text)), 0, Convert.ToInt32(ViewState["ReferenceID"]), 0, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value),
                        Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value),
                        0, 0, 0, 0, 0, 0, 0, 0, false, out varOutputRowCounter, out varMaximumRate, out varMinimumRate);
                    switch (varRetVal)
                    {
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Item:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Item]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_ItemCode, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_UserRights_For_Item:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_UserRights_For_Item]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_ItemCode, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemLocked:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemLocked]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_Delete, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_OrgUnit:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_OrgUnit]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_ItemCode, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_Warehouse:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_Warehouse]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_Delete, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NotAllow_NegativeStock:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NotAllow_NegativeStock]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_Delete, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }

                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Unit_Of_Measure:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Unit_Of_Measure]["Description"].ToString());
                                if (objLogin_Information.MultiLanguageSupported == true)
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_UOMCode, true);
                                }
                                else
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_UOM, true);
                                }
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }

                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UOM_NotConvertible:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UOM_NotConvertible]["Description"].ToString());
                                if (objLogin_Information.MultiLanguageSupported == true)
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_UOMCode, true);
                                }
                                else
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_UOM, true);
                                }
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        //case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Storage_Section:
                        //    {
                        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Storage_Section]["Description"].ToString());
                        //        if (objLogin_Information.MultiLanguageSupported == true)
                        //        {
                        //            BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_StorageSectionCode, true);
                        //        }
                        //        else
                        //        {
                        //            BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_StorageSection, true);
                        //        }

                        //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //    }

                        //case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_StockMaintained_StorageSection:
                        //    {
                        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_StockMaintained_StorageSection]["Description"].ToString());
                        //        if (objLogin_Information.MultiLanguageSupported == true)
                        //        {
                        //            BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_StorageSectionCode, true);
                        //        }
                        //        else
                        //        {
                        //            BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_StorageSection, true);
                        //        }

                        //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //    }

                        //case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_StockMaintained_StorageBin:
                        //    {
                        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_StockMaintained_StorageBin]["Description"].ToString());
                        //        if (objLogin_Information.MultiLanguageSupported == true)
                        //        {
                        //            BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_StorageBinCode, true);
                        //        }
                        //        else
                        //        {
                        //            BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_StorageBin, true);
                        //        }
                        //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //    }

                        //case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Storage_Bin:
                        //    {
                        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Storage_Bin]["Description"].ToString());
                        //        if (objLogin_Information.MultiLanguageSupported == true)
                        //        {
                        //            BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_StorageBinCode, true);
                        //        }
                        //        else
                        //        {
                        //            BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_StorageBin, true);
                        //        }
                        //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //    }
                        //case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Storage_Location:
                        //    {
                        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Storage_Location]["Description"].ToString());
                        //        if (objLogin_Information.MultiLanguageSupported == true)
                        //        {
                        //            BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_StorageLocationCode, true);
                        //        }
                        //        else
                        //        {
                        //            BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_StorageLocation, true);
                        //        }
                        //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //    }
                            

                    }

                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_Delete]) == false)
                        {
                           
                            decimal varTotalStock = 0;
                           // decimal varTotalCost = 0;
                            decimal varCostPerItem = 0;

                            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                            DataSet Sql_MyDataSet = new DataSet();
                            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
                            if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                            {
                                SearchResult = objWS_MaterialManagement.MM_MItem_ItemInformationAsPerSystem
                                  (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0,
                                  Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_StorageLocationID.Remove(pconst_grdItemInformation_StorageLocationID.Length - 1)]), 0, 0,
                                  Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_ItemID.Remove(pconst_grdItemInformation_ItemID.Length - 1)]),
                                  Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_UOMID.Remove(pconst_grdItemInformation_UOMID.Length - 1)]),
                                  Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_StockTypeID.Remove(pconst_grdItemInformation_StockTypeID.Length - 1)]),
                                  Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_StockSubTypeID.Remove(pconst_grdItemInformation_StockSubTypeID.Length - 1)]),
                                  Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_StockStatusID.Remove(pconst_grdItemInformation_StockStatusID.Length - 1)]),
                                  out varTotalStock, out varCostPerItem);
                            }
                            else if (Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value) != 0)
                            {
                                SearchResult = objWS_MaterialManagement.MM_MItem_ItemInformationAsPerSystem
                              (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0,
                              0, (hdfStockIsManagedInSubDivision.Value == "" ? false : Convert.ToBoolean(hdfStockIsManagedInSubDivision.Value)) == true ? Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StorageSectionID"]) : Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StorageSectionID"]), 0,
                              Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_ItemID.Remove(pconst_grdItemInformation_ItemID.Length - 1)]),
                              Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_UOMID.Remove(pconst_grdItemInformation_UOMID.Length - 1)]),
                              Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_StockTypeID.Remove(pconst_grdItemInformation_StockTypeID.Length - 1)]),
                              Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_StockSubTypeID.Remove(pconst_grdItemInformation_StockSubTypeID.Length - 1)]),
                              Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_StockStatusID.Remove(pconst_grdItemInformation_StockStatusID.Length - 1)]),
                              out varTotalStock, out varCostPerItem);


                            }
                            if (varTotalStock + Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AdjustmentStock"]) < 0)
                            {

                                varRetVal = objWS_MaterialManagement.MM_TStockAdjustment_SavingValidation_For_Systemstockcost
                                   (
                                    Convert.ToInt32(ViewState["ReferenceID"]),
                                    Convert.ToDateTime(txtStockAdjustmentDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtStockAdjustmentDate.Text))),
                                    Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value),
                                    Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                                    Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value),
                                    Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_ItemID.Remove(pconst_grdItemInformation_ItemID.Length - 1)]),
                                    Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_UOMID.Remove(pconst_grdItemInformation_UOMID.Length - 1)])
                                   );
                                switch (varRetVal)
                                {
                                    case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NotAllow_NegativeStock:
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NotAllow_NegativeStock]["Description"].ToString());
                                            BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdItemInformation, varIndex, pconst_grdItemInformation_Delete, true);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                }
                            }

                            if (Update_Into_Detail_DataSet_Runtime(varTotalStock, varCostPerItem) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                            {
                                SQL_MyDataSet_Detail_Information = (DataSet)Session["MM_TStockAdjustment_Detail"];
                            }

                            bool varReturnValue = objWS_MaterialManagement.MM_TStockAdjustment_Check_ForUserRight(Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value),
                               Convert.ToByte(cmbAdjustmentType.SelectedValue), Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AdjustmentStock"]), Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AdjustmentAmount"]));

                            if (varReturnValue == false)
                            {
                                ajxmngr.Alert((Session["MM_TStockAdjustment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFour]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_ItemCode, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                            

                            varRetVal = objWS_MaterialManagement.MM_TStockAdjustment_SavingValidation_For_PlanClosing(
                           Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtStockAdjustmentDate.Text)),
                           Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value),
                           Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                           Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value),
                           (hdfOrganizationUnitID.Value == "" ? 0 : Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StorageLocationID"])),
                           (hdfStockIsManagedInSubDivision.Value == "" ? false : Convert.ToBoolean(hdfStockIsManagedInSubDivision.Value)) == true ? Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StorageSectionID"]) : Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StorageSectionID"]), Convert.ToByte(BL_Common.Common.Enum_SituationID.One)
                           );


                            switch (varRetVal)
                            {
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirty:
                                    {
                                        ajxmngr.Alert((Session["MM_TStockAdjustment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirty]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStockAdjustmentDate);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                   // break;
                            }
                            //if (varTotalStock != Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_StockAsPerSystem]))
                            //{
                            //    ajxmngr.Alert((Session["MM_TStockAdjustment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString());
                            //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varIndex, pconst_grdItemInformation_StockAsPerSystem, true);
                            //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            //}
                            //else if (varCostPerItem != Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_CostAsPerSystem]))
                            //{
                            //    ajxmngr.Alert((Session["MM_TStockAdjustment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString());
                            //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varIndex, pconst_grdItemInformation_CostAsPerSystem, true);
                            //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            //}

                            if (varCostPerItem == 0)
                            {
                                BL_Common.Error_Message.ShowConfirm((Session["MM_TStockAdjustment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyNine]["Description"].ToString() + " " + Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_SerialNumber]) + (Session["MM_TStockAdjustment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyThree]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                                ViewState["RowIndex"] = i;
                                ViewState["ConfirmationPostBack_ZeroCost"] = true;
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                    }
                }
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
        }
        #endregion

        #region Update_Into_Detail_DataSet_Credit //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet_Runtime(decimal varStockPerSystem, decimal varCostPerSystem)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {

                for (int i = 0; i < grdItemInformation.Items.Count; i++)
                {
                    (Session["MM_TStockAdjustment_Detail"] as DataSet).Tables[0].Rows[i][pconst_grdItemInformation_StockAsPerSystem] = varStockPerSystem;
                    (Session["MM_TStockAdjustment_Detail"] as DataSet).Tables[0].Rows[i][pconst_grdItemInformation_CostAsPerSystem] = varCostPerSystem;



                }
                Session["MM_TStockAdjustment_Detail"] = (Session["MM_TStockAdjustment_Detail"] as DataSet);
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


        //protected void Set_MultiLanguage_Attribute()
        //{
        //    btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment) + ",'" + ViewState["StockAdjustmentID"].ToString() + "','" + ViewState["ReferenceID"].ToString() + "',0,true,0)");
        //}

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Material_Management) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment) + ",'" + ViewState["StockAdjustmentID"].ToString() + "','" + ViewState["ReferenceID"].ToString() + "',0,true,0)", true);
        }


        #region Search_Detail_Information //Grid New Code....>> VAIBHAV....

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varStockAdjustmentID, int varReferenceID, bool varGetDetail, bool varFromPageLoad)
        {


            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdItemInformation);
                if (varFromPageLoad == true && varStockAdjustmentID == 0 && varGetDetail == false)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdItemInformation);
                    Session["MM_TStockAdjustment_Detail"] = SQL_MyDataSet_Detail_Information;
                    Session["MM_TStockAdjustment_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varFromPageLoad == false && varStockAdjustmentID == 0 && varGetDetail == false)
                {
                    (Session["MM_TStockAdjustment_Detail"] as DataSet).Tables[0].Rows.Clear();
                    Session["MM_TStockAdjustment_Detail_Original"] = (Session["MM_TStockAdjustment_Detail"] as DataSet).Copy();
                }
                else
                {
                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

                    returnVal = objWS_MaterialManagement.MM_TStockAdjustment_Search_Detail_Information(Convert.ToInt16(Request.QueryString["SSCID"]), 0, Convert.ToInt32(ViewState["StockAdjustmentID"]),
                        Convert.ToInt32(ViewState["ReferenceID"]),
                        Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value),
                        Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                        Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value),
                        Convert.ToInt32(hdfItemCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemCategoryID.Value),
                        Convert.ToInt32(hdfItemGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemGroupID.Value), varGetDetail,
                        Session["MM_TStockAdjustment_Detail"] == null ? null : varGetDetail == false ? null : (Session["MM_TStockAdjustment_Detail"] as DataSet),
                        out SQL_MyDataSet_Detail_Information,
                        out SQL_MyDataAdapter);

                    if (returnVal == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        if (varGetDetail == true)
                        {
                            (Session["MM_TStockAdjustment_Detail"] as DataSet).Tables[0].Merge(SQL_MyDataSet_Detail_Information.Tables[0]);
                        }
                        else
                        {
                            Session["MM_TStockAdjustment_Detail"] = SQL_MyDataSet_Detail_Information;
                        }
                        Session["MM_TStockAdjustment_Detail_Original"] = (Session["MM_TStockAdjustment_Detail_Original"] as DataSet).Copy();
                    }

                    //Session["MM_TStockAdjustment_Detail"] = SQL_MyDataSet_Detail_Information;
                    //Session["MM_TStockAdjustment_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                Setting_Focust_To_First_Possible_Control();
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
            return returnVal;
        }

        #endregion

        #region Set_Grid_Value_From_DataSet//Grid New Code....>> VAIBHAV....

        private void Set_Grid_Value_From_DataSet(int varStackAdjustmentID, int varReferenceID, bool varGetDetail, bool varFromPageLoad)
        {
            try
            {
                if (Search_Detail_Information(varStackAdjustmentID, varReferenceID, varGetDetail, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdItemInformation.DataSource = (DataSet)Session["MM_TStockAdjustment_Detail"];
                    grdItemInformation.VirtualItemCount = (Session["MM_TStockAdjustment_Detail"] as DataSet).Tables[0].Rows.Count;
                    grdItemInformation.CurrentPageIndex = 0;
                    grdItemInformation.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Control_Value_From_DataSet....>> VAIBHAV....

        private void Set_Control_Value_From_DataSet()
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                ViewState["StockAdjustmentID"] = Convert.ToInt32((Session["MM_TStockAdjustment_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TStockAdjustment].Rows[pvarDataSet_RowCounter]["StockAdjustmentID"]);
                ViewState["ReferenceID"] = Convert.ToInt32((Session["MM_TStockAdjustment_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TStockAdjustment].Rows[pvarDataSet_RowCounter]["ReferenceID"]);
                hdfModuleID.Value = (Session["MM_TStockAdjustment_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TStockAdjustment].Rows[pvarDataSet_RowCounter]["StockAdjustmentID"].ToString();

                hdfCompanyID.Value = (Session["MM_TStockAdjustment_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TStockAdjustment].Rows[pvarDataSet_RowCounter]["CompanyID"].ToString();
                txtCompanyCode.Text = (Session["MM_TStockAdjustment_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TStockAdjustment].Rows[pvarDataSet_RowCounter]["CompanyCode"].ToString();
                txtCompany.Text = (Session["MM_TStockAdjustment_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TStockAdjustment].Rows[pvarDataSet_RowCounter]["Company"].ToString();
                txtCompanyCode.ReadOnly = true;
                imgbtnCompanyCode.Enabled = false;

                hdfOrganizationUnitID.Value = (Session["MM_TStockAdjustment_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TStockAdjustment].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                txtOrganizationUnitCode.Text = (Session["MM_TStockAdjustment_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TStockAdjustment].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"].ToString();
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnit.Enabled = false;
                txtOrganizationUnit.Text = (Session["MM_TStockAdjustment_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TStockAdjustment].Rows[pvarDataSet_RowCounter]["OrganizationUnit"].ToString();
                hdfOUCalendarStartingDate.Value = (Session["MM_TStockAdjustment_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TStockAdjustment].Rows[pvarDataSet_RowCounter]["OUCalendarStartingDate"].ToString();

                hdfWarehouseID.Value = (Session["MM_TStockAdjustment_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TStockAdjustment].Rows[pvarDataSet_RowCounter]["WarehouseID"].ToString();
                txtWareHouseCode.Text = (Session["MM_TStockAdjustment_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TStockAdjustment].Rows[pvarDataSet_RowCounter]["WarehouseCode"].ToString();
                txtWareHouseCode.ReadOnly = true;
                imgbtnWareHouseCode.Enabled = false;
                txtWareHouse.Text = (Session["MM_TStockAdjustment_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TStockAdjustment].Rows[pvarDataSet_RowCounter]["Warehouse"].ToString();
                hdfWarehouseCalendarStartingDate.Value = (Session["MM_TStockAdjustment_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TStockAdjustment].Rows[pvarDataSet_RowCounter]["WHCalendarStartingDate"].ToString();

                if (Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value) != 0)
                {
                    rqfvOrganizationUnitCode.Enabled = false;
                    lblOrganizationUnitCode.Font.Bold = false;
                    lblWareHouse.Font.Bold = true;

                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment_WH, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, true, true);
                }
                else if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                {
                    lblWareHouse.Font.Bold = false;
                    rqfvOrganizationUnitCode.Enabled = true;
                    lblOrganizationUnitCode.Font.Bold = true;

                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment_OU, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                }

                hdfPhysicalInventoryPlanID.Value = (Session["MM_TStockAdjustment_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TStockAdjustment].Rows[pvarDataSet_RowCounter]["RefDocID"].ToString();
                hdfPhysicalInventoryPlanReferenceID.Value = (Session["MM_TStockAdjustment_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TStockAdjustment].Rows[pvarDataSet_RowCounter]["RefDocReferenceID"].ToString();
                txtPhysicalinvetoryplannocode.Text = (Session["MM_TStockAdjustment_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TStockAdjustment].Rows[pvarDataSet_RowCounter]["RefDocNo"].ToString();
                txtPhysicalinventoryplandescription.Text = (Session["MM_TStockAdjustment_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TStockAdjustment].Rows[pvarDataSet_RowCounter]["RefDocDescription"].ToString();
                txtPhysicalinvetoryplannocode.ReadOnly = true;
                imgbtnPhysicalinventory.Enabled = false;
                
                hdfCurrencyID.Value = (Session["MM_TStockAdjustment_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TStockAdjustment].Rows[pvarDataSet_RowCounter]["CurrencyID"].ToString();

                txtStockAdjustmentNo.Text = (Session["MM_TStockAdjustment_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TStockAdjustment].Rows[pvarDataSet_RowCounter]["Transactionnumber"].ToString();
                txtStockAdjustmentDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime((Session["MM_TStockAdjustment_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TStockAdjustment].Rows[pvarDataSet_RowCounter]["Transactiondate"]).ToShortDateString());
                Set_Calendar_Property(txtStockAdjustmentDate, Convert.ToDateTime((Session["MM_TStockAdjustment_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TStockAdjustment].Rows[pvarDataSet_RowCounter]["Transactiondate"]));

                txtReferenceEntryNo.Text = (Session["MM_TStockAdjustment_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TStockAdjustment].Rows[pvarDataSet_RowCounter]["ReferenceEntryNo"].ToString();

                txtEntryDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime((Session["MM_TStockAdjustment_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TStockAdjustment].Rows[pvarDataSet_RowCounter]["EntryDate"]).ToShortDateString());
                Set_Calendar_Property(txtEntryDate, Convert.ToDateTime((Session["MM_TStockAdjustment_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TStockAdjustment].Rows[pvarDataSet_RowCounter]["EntryDate"]));

                cmbAdjustmentType.SelectedValue = (Session["MM_TStockAdjustment_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TStockAdjustment].Rows[pvarDataSet_RowCounter]["AdjustmentTypeID"].ToString();
                ViewState["AdjustmentType"] = cmbAdjustmentType.SelectedValue;
                cmbStatus.SelectedValue = (Session["MM_TStockAdjustment_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TStockAdjustment].Rows[pvarDataSet_RowCounter]["StatusID"].ToString();
                //cmbOrganizationUnit.SelectedValue = (Session["MM_TStockAdjustment_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TStockAdjustment].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                //txtReferenceEntryNo.SelectedValue = (Session["MM_TStockAdjustment_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TStockAdjustment].Rows[pvarDataSet_RowCounter]["PIPlanNo"].ToString();
                txtRemark.Text = (Session["MM_TStockAdjustment_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TStockAdjustment].Rows[pvarDataSet_RowCounter]["Remark"].ToString();

                cmbNumberingSystem.SelectedValue = (Session["MM_TStockAdjustment_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TStockAdjustment].Rows[pvarDataSet_RowCounter]["NumberingsystemID"].ToString();
                txtNumberingSystem.Text = (Session["MM_TStockAdjustment_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TStockAdjustment].Rows[pvarDataSet_RowCounter]["Numberingsystem"].ToString();
                Set_Numbering_System_ViewState();
                cmbNumberingSystem.Enabled = false;
                if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToInt32(BL_Common.Common.Enum_Common_Status.Fresh)))
                {
                    cmbAdjustmentType.Enabled = true;
                }
                else
                {
                    cmbAdjustmentType.Enabled = false;
                }


                ActivateRelatedButtons();
                ViewState["StatusID"] = Convert.ToByte(cmbStatus.SelectedValue);
                ViewState["Set_Edit_Delete_Column"] = true;

                //.....>> Check Adjustment Type set visible grid columns....
                //if (cmbAdjustmentType.SelectedValue == Convert.ToString(Convert.ToInt32(BL_Common.Common.Enum_Auto_mm_stockadjustmenttype.Quantity)))
                //{
                //    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_CostAsPerSystem].Visible = false;
                //    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ActualCost].Visible = false;
                //    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_AdjustmentAmount].Visible = false;

                //    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockAsPerSystem].Visible = true;
                //    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ActualStock].Visible = true;
                //    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_AdjustmentStock].Visible = true;
                //}
                //else
                //{
                //    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockAsPerSystem].Visible = false;
                //    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ActualStock].Visible = false;
                //    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_AdjustmentStock].Visible = false;

                //    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_CostAsPerSystem].Visible = true;
                //    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ActualCost].Visible = true;
                //    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_AdjustmentAmount].Visible = true;
                //}

                if (cmbAdjustmentType.SelectedValue == Convert.ToString(Convert.ToInt32(BL_Common.Common.Enum_Auto_mm_stockadjustmenttype.Quantity)))
                {
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ActualStock].Visible = true;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockAsPerSystem].Visible = true;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_AdjustmentStock].Visible = true;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_CostAsPerSystem].Visible = true;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_AdjustmentAmount].Visible = true;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_AdjustmentAmount].HeaderStyle.Font.Bold = false;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_AdjustmentAmount].HeaderStyle.Font.Italic = true;


                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ActualCost].Visible = false;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ActualStockCost].Visible = false;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockCostAsPerSystem].Visible = false;

                }
                else if (cmbAdjustmentType.SelectedValue == Convert.ToString(Convert.ToInt32(BL_Common.Common.Enum_Auto_mm_stockadjustmenttype.Value)))
                {
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockAsPerSystem].Visible = true;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ActualCost].Visible = true;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_CostAsPerSystem].Visible = true;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_AdjustmentAmount].Visible = true;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_AdjustmentAmount].HeaderStyle.Font.Bold = true;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_AdjustmentAmount].HeaderStyle.Font.Italic = false;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ActualStockCost].Visible = true;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockCostAsPerSystem].Visible = true;


                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ActualStock].Visible = false;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_AdjustmentStock].Visible = false;

                }

                GridColumnChange();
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
                //.....>>
                ViewState["Remember_AdjustmentType"] = cmbAdjustmentType.SelectedValue;
                ViewState["Remember_OU"] = txtOrganizationUnitCode.Text;
                ViewState["Remember_Com"] = txtCompanyCode.Text;
                ViewState["Remember_WH"] = txtWareHouseCode.Text;
                ViewState["FromGetDetail"] = false;
                Set_Grid_Value_From_DataSet((int)ViewState["StockAdjustmentID"], Convert.ToInt32(ViewState["ReferenceID"]), false, false);
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment)] = null;

                lblCreatedBy.Text = (Session["MM_TStockAdjustment_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TStockAdjustment].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = (Session["MM_TStockAdjustment_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TStockAdjustment].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (Session["MM_TStockAdjustment_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TStockAdjustment].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (Session["MM_TStockAdjustment_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TStockAdjustment].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());
                lblAuthorizedBy.Text = (Session["MM_TStockAdjustment_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TStockAdjustment].Rows[pvarDataSet_RowCounter]["AuthorizedBy"].ToString();
                lblAuthorizationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (Session["MM_TStockAdjustment_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TStockAdjustment].Rows[pvarDataSet_RowCounter]["AuthorizationDate"].ToString());

                txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                txtRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (Session["MM_TStockAdjustment_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TStockAdjustment].Rows.Count.ToString());
                lblRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (Session["MM_TStockAdjustment_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TStockAdjustment].Rows.Count.ToString());
            }
            catch (Exception ex)
            {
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
                Sql_MyDataSet = (DataSet)Session["MM_TStockAdjustment_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                //                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockAdjustment].Rows[pvarDataSet_RowCounter]["StockAdjustmentTypeID"] = cmbTransactionType.SelectedValue;
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockAdjustment].Rows[pvarDataSet_RowCounter]["Transactionnumber"] = txtStockAdjustmentNo.Text;
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockAdjustment].Rows[pvarDataSet_RowCounter]["Transactiondate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtStockAdjustmentDate.Text);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockAdjustment].Rows[pvarDataSet_RowCounter]["ReferenceEntryNo"] = txtReferenceEntryNo.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockAdjustment].Rows[pvarDataSet_RowCounter]["EntryDate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEntryDate.Text);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockAdjustment].Rows[pvarDataSet_RowCounter]["StatusID"] = ViewState["StatusID"].ToString();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockAdjustment].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemark.Text;
                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                Session["MM_TStockAdjustment_DataSet"] = Sql_MyDataSet;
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

        //      No use
        #region Delete_From_DataSet

        protected bool Delete_From_DataSet(DataSet Sql_MyDataSet)
        {
            bool varReturnVal = true;
            try
            {
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockAdjustment].Rows[pvarDataSet_RowCounter].Delete();
            }
            catch
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString();
                varReturnVal = false;
            }
            return varReturnVal;
        }

        #endregion
        //      No use

        #region Clear_Page_Control

        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                hdfCompanyID.Value = "";
                txtCompany.Text = "";
                txtCompanyCode.Text = "";
                txtCompanyCode.ReadOnly = false;
                imgbtnCompanyCode.Enabled = true;


                hdfOrganizationUnitID.Value = "";
                hdfOUCalendarStartingDate.Value = "";
                txtOrganizationUnit.Text = "";
                txtOrganizationUnitCode.Text = "";
                txtOrganizationUnitCode.ReadOnly = false;
                imgbtnOrganizationUnit.Enabled = true;

                hdfWarehouseCalendarStartingDate.Value = "";
                hdfWarehouseID.Value = "";
                txtWareHouseCode.Text = "";
                txtWareHouse.Text = "";
                txtWareHouseCode.ReadOnly = false;
                imgbtnWareHouseCode.Enabled = true;

                txtStockAdjustmentNo.Text = "";
                hdfStockAdjustmentNo.Value = "";
                lblStockAdjustmentNumber.Font.Bold = true;
                rqfvAdjustmentType.Enabled = true;
                txtStockAdjustmentDate.Text = "";

                txtReferenceEntryNo.Text = "";
                txtEntryDate.Text = "";
                cmbNumberingSystem.Items.Clear();
                cmbNumberingSystem.Enabled = true;
                cmbAdjustmentType.Enabled = true;

                cmbAdjustmentType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtRemark.Text = "";

                hdfPhysicalInventoryPlanID.Value = "";
                hdfPhysicalInventoryPlanReferenceID.Value ="";
                txtPhysicalinvetoryplannocode.Text = "";
                txtPhysicalinventoryplandescription.Text = "";
                txtPhysicalinvetoryplannocode.ReadOnly = false;
                imgbtnPhysicalinventory.Enabled = true;
                
                txtItemCategoryCode.Text = "";
                txtItemCategoryDescription.Text = "";
                txtItemGroup.Text = "";
                txtItemgroupcode.Text = "";
                hdfItemCategoryID.Value = "";
                hdfItemGroupID.Value = "";

                Set_Calendar_Property(txtStockAdjustmentDate, objLogin_Information.ServerDate);
                Set_Calendar_Property(txtEntryDate, objLogin_Information.ServerDate);

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";
                lblAuthorizedBy.Text = "";
                lblAuthorizationDate.Text = "";

                lblRecord.Text = "";
                txtRecord.Text = "";

                lblRecord_Top.Text = "";
                txtRecord_Top.Text = "";

                ViewState["StockAdjustmentID"] = 0;
                ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;
                ViewState["Set_Edit_Delete_Column"] = true;
                ViewState["Detail_Info_Changed"] = false;
                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                ViewState["Search_From_TextChange"] = false;
                Session["MM_TStockAdjustment_DataAdapter"] = null;
                Session["MM_TStockAdjustment_DataSet"] = null;
                //(Session["MM_TStockAdjustment_Detail"] as DataSet).Tables[0].Rows.Clear();

                ViewState["ConfirmationPostBack_OU"] = false;
                ViewState["ConfirmationPostBack_Com"] = false;
                ViewState["ConfirmationPostBack_WH"] = false;
                ViewState["FromGetDetail"] = false;

                ViewState["ConfirmationPostBack_AdjustmentType"] = false;


                ViewState["Remember_OU"] = "";
                ViewState["Remember_Com"] = "";
                ViewState["Remember_WH"] = "";
                ViewState["Remember_AdjustmentType"] = "";
                ViewState["StatusID"] = 0;

                ActivateRelatedButtons();
                //Set_Default_Value_In_Controls_As_Per_RoleType();

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Default_Values();
                    cmbNumberingSystem.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    txtNumberingSystem.Text = "";
                }
                else
                {
                    cmbNumberingSystem.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    txtNumberingSystem.Text = "";
                }
                Set_Value_As_Login();

                Set_Grid_Value_From_DataSet((int)ViewState["StockAdjustmentID"], Convert.ToInt32(ViewState["ReferenceID"]), false, false);
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment)] = null;

                Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment) + BL_Common.Common.Const_Zero_Value_In_String_DataType] = null;


                AdjustmentTypeChange_OnSelectedIndexChanged();                //Setting_Focust_To_First_Possible_Control();

                Set_Focus_To_Next_Control(txtCompanyCode);
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnRefresh);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
                }
                throw ex;
            }
        }

        #endregion

        #region Fill_Combo....>> VAIBHAV....

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment), objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbAdjustmentType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stockadjustmenttype, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
        }

        #endregion

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False",null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment, txtStockAdjustmentNo, txtStockAdjustmentNo.ID, imgbtnStockAdjustmentNo.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtCompanyCode, txtCompanyCode.ID, imgbtnCompanyCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnit.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, txtWareHouseCode, txtWareHouseCode.ID, imgbtnWareHouseCode.ID, "", 0, "");

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemCategory, txtItemCategoryCode, txtItemCategoryCode.ID, imgbtntemCategory.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemGroup, txtItemgroupcode, txtItemgroupcode.ID, imgbtnItemgroup.ID, "", 0, "");

            if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment_OU))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_OU, txtPhysicalinvetoryplannocode, txtPhysicalinvetoryplannocode.ID, imgbtnPhysicalinventory.ID, "", 0, "");
            }
            else if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment_WH))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_WH, txtPhysicalinvetoryplannocode, txtPhysicalinvetoryplannocode.ID, imgbtnPhysicalinventory.ID, "", 0, "");
            }
            // By Vikram
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtNumberingSystem, txtNumberingSystem.ID, "NOBUTTON", "", 0, "", Convert.ToInt16(Request.QueryString["SSCID"]));
        }

        protected void Set_Date_Value_In_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            txtStockAdjustmentDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate).ToShortDateString());
            txtEntryDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate).ToShortDateString());

            Set_Calendar_Property(txtStockAdjustmentDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));
            Set_Calendar_Property(txtEntryDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));
        }

        #region Set_Default_Values....>> VAIBHAV....

        protected void Set_Default_Values()
        {
            Set_Date_Value_In_Controls();
            cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
            cmbAdjustmentType.SelectedValue = Convert.ToString(Convert.ToInt32(BL_Common.Common.Enum_Auto_mm_stockadjustmenttype.Quantity));
        }

        #endregion

        #region Numbering_System Events::-- SelectedIndexChanged , Type_Defined & Set_ViewState....>> VAIBHAV....

        protected void cmbNumberingSystem_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;

            Set_Numbering_System_ViewState();
            Setting_Focust_To_First_Possible_Control();
        }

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

        private void Set_Numbering_System_ViewState1()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if ((cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingSystem.SelectedValue == "") && (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User)))
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                return;
            }
            else if (cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingSystem.SelectedValue == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                return;
            }
            else if (cmbNumberingSystem.SelectedValue == Convert.ToString(Convert.ToInt32((BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))))
            {
                ViewState["AutomaticNumberingSystem"] = false;
                lblStockAdjustmentNumber.Font.Bold = true;
                lblStockAdjustmentNumber.Font.Italic = true;
                rqfvStockAdjustmentNo.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStockAdjustmentNo);
                return;
            }
            else if (txtStockAdjustmentDate.Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStockAdjustmentDate);
            }
            else if (cmbStatus.SelectedValue == "" || cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
            }
            else if (cmbAdjustmentType.SelectedValue == "" || cmbAdjustmentType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbAdjustmentType);
            }
            else if (txtEntryDate.Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEntryDate);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
            }
            ViewState["AutomaticNumberingSystem"] = true;
            lblStockAdjustmentNumber.Font.Bold = false;
            lblStockAdjustmentNumber.Font.Italic = false;
            rqfvStockAdjustmentNo.Enabled = false;
        }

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
                    lblStockAdjustmentNumber.Font.Bold = true;
                    lblStockAdjustmentNumber.Font.Italic = true;
                    rqfvStockAdjustmentNo.Enabled = true;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }
                else if (Convert.ToInt32(cmbNumberingSystem.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))
                {
                    ViewState["AutomaticNumberingSystem"] = false;
                    hdfEffectiveFrom.Value = "";
                    hdfEffectiveTo.Value = "";
                    lblStockAdjustmentNumber.Font.Bold = true;
                    lblStockAdjustmentNumber.Font.Italic = true;
                    rqfvStockAdjustmentNo.Enabled = true;
                    // BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOpeningStockNo);
                }
                else
                {
                    hdfEffectiveFrom.Value = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text;
                    hdfEffectiveTo.Value = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text;
                    ViewState["AutomaticNumberingSystem"] = true;
                    lblStockAdjustmentNumber.Font.Bold = false;
                    lblStockAdjustmentNumber.Font.Italic = false;
                    rqfvStockAdjustmentNo.Enabled = false;
                    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEntryDate);
                }
                Set_Focus_To_Next_Control(cmbNumberingSystem);
            }
        }
        #endregion

        protected void Setting_Focust_To_First_Possible_Control()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == false && cmbNumberingSystem.SelectedValue != Convert.ToString(Convert.ToInt32((BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))))
            {
                if ((objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User)) && (txtOrganizationUnitCode.Text == ""))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                else if (cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingSystem.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                else if (cmbNumberingSystem.SelectedValue == Convert.ToString(Convert.ToInt32((BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStockAdjustmentNo);
                }
                else if (txtStockAdjustmentDate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStockAdjustmentDate);
                }
                else if (cmbStatus.SelectedValue == "" || cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (cmbAdjustmentType.SelectedValue == "" || cmbAdjustmentType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbAdjustmentType);
                }
                else if (txtEntryDate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEntryDate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }
            }

            else if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true) // Can be combined into above condition
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStockAdjustmentNo);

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
                else
                {
                    Set_Focus_To_Next_Control(cmbNumberingSystem);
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
                    Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                }
                else if (txtWareHouseCode.Text == "" && txtWareHouseCode.ReadOnly == false)
                {
                    Set_Focus_To_Next_Control(txtWareHouseCode);
                }
            }
            else if (sender == txtOrganizationUnitCode || sender == imgbtnOrganizationUnit)
            {
                if (txtOrganizationUnitCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                else
                {
                    Set_Focus_To_Next_Control(txtStockAdjustmentNo);
                }
            }
            else if (sender == txtWareHouseCode || sender == imgbtnWareHouseCode)
            {
                if (txtWareHouseCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWareHouseCode);
                }
                else
                {
                    Set_Focus_To_Next_Control(txtStockAdjustmentNo);
                }
            }
            else if (sender == txtStockAdjustmentNo || sender == imgbtnStockAdjustmentNo)
            {
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtStockAdjustmentNo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStockAdjustmentNo);
                }
                else if (txtStockAdjustmentDate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStockAdjustmentDate);
                }
                else if (txtEntryDate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEntryDate);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else
                {
                    Set_Focus_To_Next_Control(cmbAdjustmentType);
                }
            }
            else if (sender == txtStockAdjustmentDate)
            {
                if (txtStockAdjustmentDate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStockAdjustmentDate);
                }
                else if (txtEntryDate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEntryDate);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else
                {
                    Set_Focus_To_Next_Control(cmbAdjustmentType);
                }
            }
            else if (sender == txtEntryDate)
            {
                if (txtEntryDate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEntryDate);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else
                {
                    Set_Focus_To_Next_Control(cmbAdjustmentType);
                }
            }
            else if (sender == cmbAdjustmentType)
            {
                if (cmbAdjustmentType.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbAdjustmentType);
                }
                else if (txtEntryDate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEntryDate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }
            }
            else if (sender == txtItemCategoryCode || sender == imgbtntemCategory)
            {
                if (txtItemCategoryCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCategoryCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                }
            }
            else if (sender == txtItemgroupcode || sender == imgbtnItemgroup)
            {
                if (txtItemgroupcode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemgroupcode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                }
            }
        }




        #region Set_Value_As_Login

        protected void Set_Value_As_Login()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User))
            {
                txtCompanyCode.Text = objLogin_Information.LoginCompanyCode;
                txtCompany.Text = objLogin_Information.LoginCompany;
                hdfCompanyID.Value = Convert.ToString(objLogin_Information.LoginCompanyID);
                txtCompanyCode.ReadOnly = true;
                imgbtnCompanyCode.Enabled = false;

                if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment_OU))
                {
                    lblWareHouse.Font.Bold = false;
                    txtWareHouseCode.ReadOnly = true;
                    imgbtnWareHouseCode.Enabled = false;
                }
                else if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment_WH))
                {
                    lblOrganizationUnitCode.Font.Bold = false;
                    txtOrganizationUnitCode.ReadOnly = true;
                    imgbtnOrganizationUnit.Enabled = false;
                }

                rqfvOrganizationUnitCode.Enabled = true;
                hdfCurrencyID.Value = Convert.ToString(Convert.ToByte (objLogin_Information.LocalCurrencyID));
                SetGridColumn(false, false);

            }
            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                txtCompanyCode.Text = objLogin_Information.LoginCompanyCode;
                txtCompany.Text = objLogin_Information.LoginCompany;
                hdfCompanyID.Value = Convert.ToString(objLogin_Information.LoginCompanyID);

                txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                txtOrganizationUnit.Text = objLogin_Information.LoginOrganizationUnit;
                hdfOrganizationUnitID.Value = Convert.ToString(objLogin_Information.LoginOrganizationUnitID);
                hdfOUCalendarStartingDate.Value = objLogin_Information.LoginOUCalenderStartingDate.ToString();

                lblOrganizationUnitCode.Font.Bold = true;
                lblWareHouse.Font.Bold = false;
                txtCompanyCode.ReadOnly = true;
                imgbtnCompanyCode.Enabled = false;
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnit.Enabled = false;
                txtWareHouseCode.ReadOnly = true;
                imgbtnWareHouseCode.Enabled = false;
                hdfCurrencyID.Value = Convert.ToString(Convert.ToByte (objLogin_Information.LocalCurrencyID));

                if (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) != 0)
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment_OU, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value),Convert.ToInt32(hdfOrganizationUnitID.Value==""?BL_Common.Common.Const_Zero_Value_In_String_DataType:hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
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
            }
            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Warehouse_User))
            {
                //txtWareHouseCode.Text = objLogin_Information.LoginWarehouseCode;
                //txtWareHouse.Text = objLogin_Information.LoginWarehouse;
                //hdfWarehouseID.Value = Convert.ToString(objLogin_Information.LoginWarehouseID);
                //hdfWarehouseCalendarStartingDate.Value = objLogin_Information.LoginWHCalenderStartingDate.ToString();
                //hdfStockIsManagedInSubDivision.Value = objLogin_Information.LoginWareHouseStockManagedInStorageSection.ToString();

                lblOrganizationUnitCode.Font.Bold = false;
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
                hdfCompanyID.Value = "";
                txtCompanyCode.Text = "";
                txtCompany.Text = "";
                cmbNumberingSystem.Items.Clear();
                txtNumberingSystem.Text = "";
                SetGridColumn(false, true);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                hdfCurrencyID.Value = Convert.ToString(Convert.ToByte (objLogin_Information.LocalCurrencyID));

                if (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) != 0)
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment_WH, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value==""?BL_Common.Common.Const_Zero_Value_In_String_DataType:hdfCompanyID.Value), 0, 0, Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, true, true);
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
        #endregion

        private void SetGridColumn(bool varFromOU, bool varFromWH)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (varFromOU == true)
            {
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
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationID].UniqueName = pconst_grdItemInformation_StorageLocationID;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageSectionID].UniqueName = pconst_grdItemInformation_StorageSectionID.Remove(pconst_grdItemInformation_StorageSectionID.Length - 1);
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationCode].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocation].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageSectionCode].Visible = false;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageSection].Visible = false;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageBinCode].Visible = false;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageBin].Visible = false;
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
            }
            grdItemInformation.Rebind();
        }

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
                    if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment_OU))
                    {
                        SQL_MyScreenInitialInformation_DataSet = objWS_MaterialManagement.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment_OU);
                    }
                    else if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment_WH))
                    {
                        SQL_MyScreenInitialInformation_DataSet = objWS_MaterialManagement.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment_WH);
                    }
                    //SQL_MyScreenInitialInformation_DataSet = objWS_MaterialManagement.Get_Screen_Initial_Information((BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt32(Request.QueryString["SSCID"]));
                    Session["MM_TStockAdjustment_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.LoginLanguageID != (byte)BL_Common.Common.Enum_Auto_Common_Language.English))
                    {
                        //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmTStockAdjustment);
                    }

                    // BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment, hlnkHelp);
                    ViewState["StockAdjustmentID"] = 0;
                    ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;
                    ViewState["StatusID"] = 0;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["Detail_Info_Changed"] = false;

                    ViewState["ConfirmationPostBack_OU"] = false;
                    ViewState["ConfirmationPostBack_Com"] = false;
                    ViewState["ConfirmationPostBack_WH"] = false;
                    ViewState["ConfirmationPostBack_AdjustmentType"] = false;
                    ViewState["FromGetDetail"] = false;
                    ViewState["Remember_AdjustmentType"] = "";
                    ViewState["Remember_OU"] = "";
                    ViewState["Remember_Com"] = "";
                    ViewState["Remember_WH"] = "";

                    lblStockAdjustmentNumber.Font.Bold = true;
                    lblStockAdjustmentNumber.Font.Italic = true;

                    Set_Validator_Error_Message();
                    Fill_Combo();
                    ActivateRelatedButtons();
                    Set_Default_Values();
                    AdjustmentTypeChange_OnSelectedIndexChanged();
                    //Set_Default_Value_In_Controls_As_Per_RoleType();
                    Set_Value_As_Login();
                    Set_Atribute_For_Search_Component_And_Link_Window();

                    Set_Operation_Button();
                    Set_Grid_Value_From_DataSet((int)ViewState["StockAdjustmentID"], Convert.ToInt32(ViewState["ReferenceID"]), false, true);
                    Setting_Focust_To_First_Possible_Control();
                    if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                    {
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Remark1].Visible = true;
                    }
                    else
                    {
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Remark1].Visible = false;
                    }

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    
                    if (Request["TransactionNumber"] != null)
                    {
                        ViewState["Search_From_TextChange"] = true;
                        txtStockAdjustmentNo.Text = Request["TransactionNumber"].ToString();
                        btnSearch_Click(sender, e);
                    }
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


        #region Operation Buttons Events.....>> VAIBHAV....

        protected void btnSaveAndAuthorize_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                int varStockAdjustmentID = 0;
                int varStockAdjustmentReferenceID = 0;
                int varError_Number = 0;
                DataSet Sql_MyDataSet = new DataSet();
                Sql_MyDataSet = (DataSet)Session["MM_TStockAdjustment_DataSet"];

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
                                    varError_Number = Update_Record(true, BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize);
                                    if (varError_Number == 0)
                                    {
                                        //                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Sucessful]["Description"].ToString();
                                    }
                                    else
                                    {
                                        //                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Fail]["Description"].ToString());
                                    }
                                }
                                else
                                {
                                    varError_Number = Insert_Record(false, true, out varStockAdjustmentID, out varStockAdjustmentReferenceID, BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize);
                                    if (varError_Number == 0)
                                    {
                                        //                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString();
                                    }
                                    else
                                    {
                                        //                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Fail]["Description"].ToString());
                                    }
                                }
                                break;
                            case (byte)BL_Common.Common.Enum_Common_Status.Canceled:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelCannotSaveandAuthorize]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                                }
                                break;
                        }
                    }
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedFailed]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSaveAndAuthorize);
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

            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_mm_TStockAdjustment.rpt"));
            if (objWS_Report.Stock_Adjustment(Session, this, myReportDocument, Convert.ToInt16(Request.QueryString["SSCID"]), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(ViewState["StockAdjustmentID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["StockAdjustmentID"]), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]), Convert.ToByte(Convert.ToString(ViewState["AdjustmentType"]) == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Convert.ToString(ViewState["AdjustmentType"]))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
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
                Save();
            }
        }

        protected bool Save()
        {
            if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                bool return_value = false;

                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

                int varStockAdjustmentID = 0;
                int varReferenceStockAdjustmentID = 0;
                int varError_Number = 0;
                //string varTransactionCode;

                try
                {
                    #region NEW
                    switch (Convert.ToByte(cmbStatus.SelectedValue))
                    {
                        case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                            {
                                if ((bool)ViewState["ScreenInEditMode"] == true)
                                {
                                    varError_Number = Update_Record(false, BL_Common.Common.Enum_Operation_Button.Save);
                                    if (varError_Number == 0)
                                    {
                                        //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                    }
                                    else
                                    {
                                        //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                    }
                                }
                                else
                                {
                                    varError_Number = Insert_Record(false, false, out varStockAdjustmentID, out varReferenceStockAdjustmentID, BL_Common.Common.Enum_Operation_Button.Save);
                                }
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Common_Status.Authorize:
                            {
                                varError_Number = Update_Record(true, BL_Common.Common.Enum_Operation_Button.Save);
                                if (varError_Number == 0)
                                {
                                    //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedSuccessfully]["Description"].ToString();
                                }
                                else
                                {
                                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                }
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Common_Status.Canceled:
                            {
                                Cancel_Record();
                            }
                            break;
                    }
                    #endregion
                }
                catch  
                {
                    if ((bool)ViewState["ScreenInEditMode"] == true)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                    }
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                    }
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
                finally
                {
                    objWS_MaterialManagement = null;
                }
                return return_value;
            }
            else
            {
                return false;
            }
        }

        #region save_Specific_Activities

        #region Insert_Record

        private int Insert_Record(bool varFromAmendment, bool varFromAuthorized, out int varStockAdjustmentID, out int varStockAdjustmentReferenceID, BL_Common.Common.Enum_Operation_Button OperationButton)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            string varTransactionnumberout = "";
            varStockAdjustmentID = 0;
            varStockAdjustmentReferenceID = 0;
            int varError_Number = 0;
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            try
            {
                varError_Number = objWS_MaterialManagement.MM_TStockAdjustment_Insert
                   (
                   Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value),
                   Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                   Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value),
                   Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                   Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue),
                   txtStockAdjustmentNo.Text.ToString(),
                   Convert.ToDateTime(txtStockAdjustmentDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtStockAdjustmentDate.Text))),
                   txtReferenceEntryNo.Text.ToString(),
                   Convert.ToDateTime(txtEntryDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEntryDate.Text))),
                   Convert.ToByte(cmbAdjustmentType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAdjustmentType.SelectedValue),
                   txtRemark.Text, (bool)ViewState["AutomaticNumberingSystem"], (Session["MM_TStockAdjustment_Detail"] as DataSet),
                   ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment)] as DataSet).Copy()),
                   varFromAuthorized, out varTransactionnumberout, out varStockAdjustmentID, out varStockAdjustmentReferenceID);

                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                        //Update_Into_DataSet();
                    }
                    ViewState["FromAuthorized"] = varFromAuthorized;
                    ViewState["StockAdjustmentNo"] = varTransactionnumberout;
                    BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Additional_Info]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                    ViewState["ConfirmationPostBack_Save"] = true;
                    //Clear_Page_Control(true);
                    //Set_Operation_Button();

                    //if (OperationButton == BL_Common.Common.Enum_Operation_Button.Save)
                    //{
                    //    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + varTransactionnumberout;
                    //}
                    //else
                    //{
                    //    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + varTransactionnumberout;
                    //}
                }
                else
                {
                    //$$$ If Unique Key Violation 
                    if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStockAdjustmentNo);
                    }
                    else
                    {
                        if (varFromAmendment == false)
                        {
                            if (OperationButton == BL_Common.Common.Enum_Operation_Button.Save)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                            }
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Fail]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSaveAndAuthorize);
                            }
                        }
                    }
                }
            }
            catch
            {
                if (varFromAmendment == false)
                {
                    if (OperationButton == BL_Common.Common.Enum_Operation_Button.Save)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    }
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Fail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSaveAndAuthorize);
                    }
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

        private int Update_Record(bool varFromAuthorized, BL_Common.Common.Enum_Operation_Button OperationButton)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            int varError_Number = 0;
            DataSet Sql_MyDataSet = new DataSet();
            Sql_MyDataSet = (Session["MM_TStockAdjustment_DataSet"] as DataSet);
            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
            try
            {
                varError_Number = objWS_MaterialManagement.MM_TStockAdjustment_Update
                   (
                     Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockAdjustment].Rows[pvarDataSet_RowCounter]["StockAdjustmentID"]),
                     Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockAdjustment].Rows[pvarDataSet_RowCounter]["ReferenceID"]),
                     txtStockAdjustmentNo.Text.ToString(),
                     Convert.ToDateTime(txtStockAdjustmentDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtStockAdjustmentDate.Text))),
                     txtReferenceEntryNo.Text.ToString(),
                     Convert.ToDateTime(txtEntryDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEntryDate.Text))),
                     txtRemark.Text.Trim(), Convert.ToByte(cmbAdjustmentType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAdjustmentType.SelectedValue), (bool)ViewState["AutomaticNumberingSystem"],
                     varFromAuthorized, (Session["MM_TStockAdjustment_Detail"] as DataSet),
                     ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment)] as DataSet).Copy()));

                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    if (Update_Into_DataSet())
                    {
                        Set_Control_Value_From_DataSet();

                        if (OperationButton == BL_Common.Common.Enum_Operation_Button.Save)
                        {
                            if (varFromAuthorized)
                            {
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedSuccessfully]["Description"].ToString();
                            }
                            else
                            {
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                            }
                        }
                        else
                        {
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Sucessful]["Description"].ToString();
                        }
                    }
                    else
                    {
                        Clear_Page_Control();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                    }
                    Set_Operation_Button();
                }
                else
                {
                    if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStockAdjustmentNo);
                    }
                    else
                    {
                        if (OperationButton == BL_Common.Common.Enum_Operation_Button.Save)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                        }
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Fail]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSaveAndAuthorize);
                        }
                    }
                }
            }
            catch
            {
                varError_Number = -1;
                if (OperationButton == BL_Common.Common.Enum_Operation_Button.Save)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Fail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSaveAndAuthorize);
                }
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
            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment, Convert.ToInt32(ViewState["StockAdjustmentID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled), 0, false, 0, null, null) == 0)
            {
                ViewState["StatusID"] = cmbStatus.SelectedValue;
                Set_Operation_Button();
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelSuccessful]["Description"].ToString();
            }
            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
        }

        #endregion

        #endregion

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
            SearchResult = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;

            try
            {
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_MaterialManagement.MM_TStockAdjustment_Search
                       (Convert.ToInt16(Request.QueryString["SSCID"]), 0, 0, 0, 0, objLogin_Information.LoginReferenceID,
                        0, 0, txtStockAdjustmentNo.Text.Trim(), objLogin_Information.NullDate,
                        "", objLogin_Information.NullDate, 0, "",0,0,0, out Sql_MyDataSet, out SQL_MyDataAdapter);
                }
                else
                {
                    SearchResult = objWS_MaterialManagement.MM_TStockAdjustment_Search
                       (
                       Convert.ToInt16(Request.QueryString["SSCID"]),
                       Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value),
                       Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                       Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value),
                        0, objLogin_Information.LoginReferenceID,
                        Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                        Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue.ToString()),
                        txtStockAdjustmentNo.Text.Trim(),
                        Convert.ToDateTime(txtStockAdjustmentDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtStockAdjustmentDate.Text))),
                        txtReferenceEntryNo.Text.ToString(),
                        Convert.ToDateTime(txtEntryDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEntryDate.Text))),
                        Convert.ToByte(cmbAdjustmentType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAdjustmentType.SelectedValue),
                        txtRemark.Text.Trim(), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan), Convert.ToInt32(hdfPhysicalInventoryPlanID.Value==""?BL_Common.Common.Const_Zero_Value_In_String_DataType:hdfPhysicalInventoryPlanID.Value), Convert.ToInt32(hdfPhysicalInventoryPlanReferenceID.Value==""?BL_Common.Common.Const_Zero_Value_In_String_DataType:hdfPhysicalInventoryPlanReferenceID.Value), out Sql_MyDataSet, out SQL_MyDataAdapter);
                }
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["MM_TStockAdjustment_DataSet"] = Sql_MyDataSet;
                    Session["MM_TStockAdjustment_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                    ViewState["ScreenInEditMode"] = true;
                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();
                    Setting_Focust_To_First_Possible_Control();
                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockAdjustment].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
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
            //}
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdItemInformation);
                Clear_Page_Control();
                Set_Operation_Button();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
            }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            //objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            //int varError_Number = 0;
            //DataSet Sql_MyDataSet = new DataSet();

            //try
            //{
            //    if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Delete) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            //    {
            //        Sql_MyDataSet = (DataSet)Session["MM_TStockAdjustment_DataSet"];

            //        int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockAdjustment].Rows.Count;
            //        int varDeletedStockAdjustmentID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockAdjustment].Rows[pvarDataSet_RowCounter]["StockAdjustmentID"];
            //        int varDeletedReferenceID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockAdjustment].Rows[pvarDataSet_RowCounter]["ReferenceID"];

            //        //$$$ If delete from dataset is successful
            //        if (Delete_From_DataSet(Sql_MyDataSet))
            //        {
            //            //*** Screen wise changes for parameter
            //            varError_Number = objWS_MaterialManagement.MM_TStockAdjustment_Delete(varDeletedStockAdjustmentID, varDeletedReferenceID);

            //            //$$$ If delete from database is successful
            //            if (varError_Number == 0)
            //            {
            //                Sql_MyDataSet.AcceptChanges();
            //                Session["MM_TStockAdjustment_DataSet"] = Sql_MyDataSet;

            //                //$$$ If only one record was present and that was deleted suceessfully.
            //                if ((varTotalCount == 1) && ((int)ViewState["DataSet_RowCounter"] == BL_Common.Common.Const_On_First_Record))
            //                {
            //                    Clear_Page_Control();
            //                    Set_Operation_Button();
            //                }
            //                else
            //                {
            //                    //$$$ If last record was deleted and that was deleted suceessfully.
            //                    if (varTotalCount == ((int)ViewState["DataSet_RowCounter"] + 1))
            //                    {
            //                        ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
            //                    }
            //                    Set_Control_Value_From_DataSet();
            //                    Set_Navigate_Button();
            //                }
            //                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
            //            }
            //            //$$$ If delete from database is not successful
            //            else
            //            {
            //                if (varError_Number == BL_Common.Common.Const_Foreign_Key_Violation)
            //                {
            //                    Sql_MyDataSet.RejectChanges();
            //                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteKey]["Description"].ToString());
            //                }
            //                else
            //                {
            //                    Sql_MyDataSet.RejectChanges();
            //                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
            //                }
            //            }
            //        }
            //        //$$$ If delete from dataset is not successful
            //        else
            //        {
            //            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
            //        }
            //    }
            //}
            //catch
            //{
            //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
            //    Sql_MyDataSet.RejectChanges();
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
            //}
            //finally
            //{
            //    objWS_MaterialManagement = null;
            //    Sql_MyDataSet = null;
            //}
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            try
            { //$$$ If Screen in edit mode
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["MM_TStockAdjustment_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockAdjustment].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["MM_TStockAdjustment_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockAdjustment].Rows.Count)
                        {
                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                        }
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();

                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshSuccessful]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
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

        #endregion

        #region Link Buttons Events....>> VAIBHAV....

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
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnNext);
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (DataSet)Session["MM_TStockAdjustment_DataSet"];
                varMoveToRecordCounter = Convert.ToInt32(txtRecord.Text) - 1;

                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockAdjustment].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(txtRecord.Text) - 1;
                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveDesiredRecord]["Description"].ToString();
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TotalCountExceed]["Description"].ToString());
                    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRecord_Top);
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnGo);
            }
            finally
            {
                Sql_MyDataSet = null;
            }
        }

        #endregion

        #region Grid All Events & Related Too....>> VAIBHAV....

        protected void grdItemInformation_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdItemInformation.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column( grdItemInformation, (Session["MM_TStockAdjustment_Detail"] as DataSet).Tables[pconstDataSet_Table_MM_TStockAdjustmentDetail], pconst_grdItemInformation_Edit, pconst_grdItemInformation_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces,Session, false, null, grdItemInformation, pconst_grdItemInformation_SerialNumber, pconst_grdItemInformation_StockAsPerSystem, pconst_grdItemInformation_CostAsPerSystem, pconst_grdItemInformation_StockCostAsPerSystem, grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ActualCost].UniqueName, grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ActualStock].UniqueName, grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ActualStockCost].UniqueName, grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_AdjustmentAmount].UniqueName, grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_AdjustmentStock].UniqueName);
        }

        protected void grdItemInformation_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            if ((grdItemInformation.EditItems.Count != 0) || (grdItemInformation.MasterTableView.IsItemInserted == true))
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                e.Canceled = true;
                return;
            }

            ViewState["Set_Edit_Delete_Column"] = true;
            grdItemInformation.Rebind();
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
        }
        protected void grdItemInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdItemInformation.DataSource = (DataSet)Session["MM_TStockAdjustment_Detail"];
            }
        }

        protected void grdItemInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdItemInformation, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution);
            //BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdItemInformation);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                GridColumnChange();
                (item[pconst_grdItemInformation_CostAsPerSystem].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_CostAsPerSystem].Controls[0] as TextBox).TabIndex = -1;
                (item[pconst_grdItemInformation_CostAsPerSystem].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdItemInformation_StockAsPerSystem].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_StockAsPerSystem].Controls[0] as TextBox).TabIndex = -1;
                (item[pconst_grdItemInformation_StockAsPerSystem].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdItemInformation_StockCostAsPerSystem].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_StockCostAsPerSystem].Controls[0] as TextBox).TabIndex = -1;
                (item[pconst_grdItemInformation_StockCostAsPerSystem].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdItemInformation_SerialNumber].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_SerialNumber].Controls[0] as TextBox).TabIndex = -1;
                (item[pconst_grdItemInformation_SerialNumber].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdItemInformation_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_CreationDate].Controls[0] as TextBox).TabIndex = -1;
                //(item[pconst_grdItemInformation_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                
                //(item[pconst_grdItemInformation_ModificationDate].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_ModificationDate].Controls[0] as TextBox).TabIndex = -1;
                //(item[pconst_grdItemInformation_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
               // (item[pconst_grdItemInformation_SerialNo].Controls[0] as TextBox).Text = (grdItemInformation.Items.Count + 1).ToString();
                if (cmbAdjustmentType.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_mm_stockadjustmenttype.Value)))
                {
                    //(item[pconst_grdItemInformation_ActualCost].Controls[0] as TextBox).MinValue = -922337203685477.5808;
                    //(item[pconst_grdItemInformation_ActualCost].Controls[0] as TextBox).IncrementSettings.InterceptArrowKeys = false;
                    //(item[pconst_grdItemInformation_ActualCost].Controls[0] as TextBox).IncrementSettings.InterceptMouseWheel = false;

                    //(item[pconst_grdItemInformation_AdjustmentAmount].Controls[0] as TextBox).MinValue = -922337203685477.5808;
                    //(item[pconst_grdItemInformation_AdjustmentAmount].Controls[0] as TextBox).IncrementSettings.InterceptArrowKeys = false;
                    //(item[pconst_grdItemInformation_AdjustmentAmount].Controls[0] as TextBox).IncrementSettings.InterceptMouseWheel = false;
                    //(item[pconst_grdItemInformation_AdjustmentAmount].Controls[0] as TextBox).NumberFormat.DecimalDigits = 4;
                    //(item[pconst_grdItemInformation_ActualCost].Controls[0] as TextBox).MaxValue = 922337203685476.5807;
                    //(item[pconst_grdItemInformation_AdjustmentAmount].Controls[0] as TextBox).MaxValue = 922337203685476.5807;

                    BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, true, Session, item, true, pconst_grdItemInformation_ActualCost, BL_Common.Common.Enum_TypeOfDecimalColumns.Cost);
                    BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdItemInformation_CostAsPerSystem, BL_Common.Common.Enum_TypeOfDecimalColumns.Cost);
                    BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdItemInformation_StockAsPerSystem, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
                    BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, true, Session, item, true, pconst_grdItemInformation_ActualStockCost, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
                    //BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdItemInformation_AdjustmentAmount, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);

                    (item[pconst_grdItemInformation_AdjustmentAmount].Controls[0] as TextBox).ReadOnly = false;
                    (item[pconst_grdItemInformation_AdjustmentStockNotComp].Controls[0] as TextBox).ReadOnly = true;
                }
                else
                {
                    BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, true, Session, item, (item[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ActualStock].UniqueName, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
                    BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, true, Session, item, (item[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_AdjustmentStock].UniqueName, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
                    BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, true, Session, item, true, grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_AdjustmentAmount].UniqueName, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount_NegativeAllow);
                    //BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, (item[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_ActualStock, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
                    //BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, (item[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_AdjustmentStock, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
                    //BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdItemInformation_AdjustmentAmountNotComp, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);

                    (item[pconst_grdItemInformation_AdjustmentAmountNotComp].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdItemInformation_AdjustmentStock].Controls[0] as TextBox).ReadOnly = false;
                }

                (item[pconst_grdItemInformation_Item].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_Item].Controls[0] as TextBox).BorderStyle = BorderStyle.None;



                if ((item[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || (item[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue == "")
                {
                    (item[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stocktype_stocksubtype_mapping);
                }
                if ((item[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || (item[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue == "")
                {
                    (item[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stockstatus);
                }
                if ((item[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || (item[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).SelectedValue == "")
                {
                    (item[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stocktype);
                }
                BL_Common.Grid_Common_Function.Set_StockSubType(item, Convert.ToByte((item[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).SelectedValue), pconst_grdItemInformation_StockSubTypeID);

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    if (objLogin_Information.OrganizationLanguageID == objLogin_Information.LoginLanguageID)
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox), (item[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox), (item[pconst_grdItemInformation_Remark1].Controls[0] as TextBox));
                    }
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox), (item[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
                }
                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces,Session, false, item, grdItemInformation, pconst_grdItemInformation_SerialNumber, pconst_grdItemInformation_StockAsPerSystem, pconst_grdItemInformation_CostAsPerSystem, pconst_grdItemInformation_StockCostAsPerSystem, grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ActualCost].UniqueName, grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ActualStock].UniqueName, grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ActualStockCost].UniqueName, grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_AdjustmentAmount].UniqueName, grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_AdjustmentStock].UniqueName);
            }
            if (e.Item is GridCommandItem)
            {
                //BL_Common.MultiLanguage.Get_OtherLanguage_DetailText(Session, (Session["MM_TStockAdjustment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], (e.Item as GridCommandItem), (byte)BL_Common.Common.Auto_Commom_ControlState.Zero); 
                hdfFixedColumnText1.Value = pconst_grdItemInformation_ItemCode + "," + pconst_grdItemInformation_Item + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            }
        }

        protected void grdItemInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                //multilanguage
                GridEditableItem item = (GridEditableItem)e.Item;
                Session["grdItemInformation_Row"] = e;

                BL_Common.Grid_Common_Function.Set_Numeric_Fields_Attribute_For_Arabic_Conversion(Session, false, (e.Item as GridEditableItem), grdItemInformation, grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ActualCost].UniqueName, grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ActualStock].UniqueName, grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ActualStockCost].UniqueName, grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_AdjustmentAmount].UniqueName, grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_AdjustmentStock].UniqueName);

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtItem_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtUOM_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_UOMCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtStorageLocation_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location, ((e.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_StorageLocationCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_StorageSectionCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_StorageSectionCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtStorageSection_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageSection, ((e.Item as GridEditableItem)[pconst_grdItemInformation_StorageSectionCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_StorageSectionCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);


                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_StorageBinCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_StorageBinCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtStorageBin_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageBin, ((e.Item as GridEditableItem)[pconst_grdItemInformation_StorageBinCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_StorageBinCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);
                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtItem_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox).TextChanged += new EventHandler(txtUOM_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_UOM.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);


                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox).TextChanged += new EventHandler(txtStorageLocation_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location, ((e.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_StorageLocation.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_StorageSection].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_StorageSection].Controls[0] as TextBox).TextChanged += new EventHandler(txtStorageSection_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageSection, ((e.Item as GridEditableItem)[pconst_grdItemInformation_StorageSection].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_StorageSection.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_StorageBin].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_StorageBin].Controls[0] as TextBox).TextChanged += new EventHandler(txtStorageBin_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageBin, ((e.Item as GridEditableItem)[pconst_grdItemInformation_StorageBin].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_StorageBin.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);
                }

                ((e.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockTypeID].UniqueName].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockTypeID].UniqueName].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbStockType_SelectedIndexChanged);

                ((e.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockSubTypeID].UniqueName].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockSubTypeID].UniqueName].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbStockSubType_SelectedIndexChanged);

                ((e.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbStockStatus_SelectedIndexChanged);


                GridColumnChange();
                //if (cmbAdjustmentType.SelectedValue == Convert.ToString(Convert.ToInt32(BL_Common.Common.Enum_Auto_mm_stockadjustmenttype.Value)))
                //{
                //    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ActualCost].Controls[0] as TextBox).AutoPostBack = true;
                //    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ActualCost].Controls[0] as TextBox).TextChanged += new EventHandler(calculateCost);

                //    ((e.Item as GridEditableItem)[pconst_grdItemInformation_AdjustmentAmount].Controls[0] as TextBox).AutoPostBack = true;
                //    ((e.Item as GridEditableItem)[pconst_grdItemInformation_AdjustmentAmount].Controls[0] as TextBox).TextChanged += new EventHandler(calculateCost);

                //    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ActualStockCost].Controls[0] as TextBox).AutoPostBack = true;
                //    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ActualStockCost].Controls[0] as TextBox).TextChanged += new EventHandler(calculateCost);
                //}
                //else
                //{
                //    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ActualStock].Controls[0] as TextBox).AutoPostBack = true;
                //    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ActualStock].Controls[0] as TextBox).TextChanged += new EventHandler(calculateStock);

                //    ((e.Item as GridEditableItem)[pconst_grdItemInformation_AdjustmentStock].Controls[0] as TextBox).AutoPostBack = true;
                //    ((e.Item as GridEditableItem)[pconst_grdItemInformation_AdjustmentStock].Controls[0] as TextBox).TextChanged += new EventHandler(calculateStock);
                //}
                //BL_Common.Grid_Common_Function.Set_Grid_AttributeForCalculatingAdjustedStock("*", ((e.Item as GridEditableItem)[pconst_grdItemInformation_ActualStock].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdItemInformation_StockAsPerSystem].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdItemInformation_AdjustmentStock].Controls[0] as  RadNumericTextBox));
                //BL_Common.Grid_Common_Function.Set_Grid_AttributeForCalculatingActualStock("*", ((e.Item as GridEditableItem)[pconst_grdItemInformation_AdjustmentStock].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdItemInformation_StockAsPerSystem].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdItemInformation_ActualStock].Controls[0] as TextBox));
            }
        }

        protected void cmbStockType_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;
            BL_Common.Grid_Common_Function.Set_StockSubType(varGridEditableItem, Convert.ToByte((varGridEditableItem[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).SelectedValue), pconst_grdItemInformation_StockSubTypeID);
            (varGridEditableItem[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, varGridEditableItem[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox);
        }

        protected void cmbStockSubType_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;

            if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
            {
                if (
                   (varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text != "" &&
                   (varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text != "" &&
                   (varGridEditableItem[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue != "" &&
                   (varGridEditableItem[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue != "" &&
                   ((varGridEditableItem[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text) != BL_Common.Common.Const_Zero_Value_In_String_DataType
                   )
                {
                    ItemInformationAsPerSystem(varGridEditableItem,
                        Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text),
                        Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text),
                        Convert.ToByte((varGridEditableItem[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).SelectedValue),
                        Convert.ToByte((varGridEditableItem[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue),
                        Convert.ToByte((varGridEditableItem[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue),
                        Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text),
                        0, 0);

                    if (cmbAdjustmentType.SelectedValue == Convert.ToString(Convert.ToInt32(BL_Common.Common.Enum_Auto_mm_stockadjustmenttype.Quantity)))
                    {
                        calculateStock((varGridEditableItem[pconst_grdItemInformation_ActualStock].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        calculateCost((varGridEditableItem[pconst_grdItemInformation_ActualCost].Controls[0] as TextBox), e);
                    }
                }
                else
                {
                    if (cmbAdjustmentType.SelectedValue == Convert.ToString(Convert.ToInt32(BL_Common.Common.Enum_Auto_mm_stockadjustmenttype.Quantity)))
                    {
                        (varGridEditableItem[pconst_grdItemInformation_ActualStock].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[pconst_grdItemInformation_StockAsPerSystem].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[pconst_grdItemInformation_AdjustmentStock].Controls[0] as TextBox).Text = "";
                    }
                    else
                    {
                        (varGridEditableItem[pconst_grdItemInformation_ActualCost].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[pconst_grdItemInformation_CostAsPerSystem].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[pconst_grdItemInformation_AdjustmentAmount].Controls[0] as TextBox).Text = "";
                    }
                }
            }
            else
            {
                if (
                   (varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text != "" &&
                   (varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text != "" &&
                   (varGridEditableItem[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue != "" &&
                   (varGridEditableItem[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue != "" &&
                   ((hdfStockIsManagedInSubDivision.Value == "" ? false : Convert.ToBoolean(hdfStockIsManagedInSubDivision.Value)) == true ? (varGridEditableItem[pconst_grdItemInformation_StorageSectionID].Controls[0] as RadNumericTextBox).Text : (varGridEditableItem[pconst_grdItemInformation_StorageSectionIDNotComp].Controls[0] as RadNumericTextBox).Text) != ""
                   )
                {
                    ItemInformationAsPerSystem(varGridEditableItem,
                        Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text),
                        Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text),
                        Convert.ToByte((varGridEditableItem[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).SelectedValue),
                        Convert.ToByte((varGridEditableItem[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue),
                        Convert.ToByte((varGridEditableItem[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue),
                        0,
                       (hdfStockIsManagedInSubDivision.Value == "" ? false : Convert.ToBoolean(hdfStockIsManagedInSubDivision.Value)) == true ? Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_StorageSectionID].Controls[0] as RadNumericTextBox).Text) : Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_StorageSectionIDNotComp].Controls[0] as RadNumericTextBox).Text),
                       Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text));

                    if (cmbAdjustmentType.SelectedValue == Convert.ToString(Convert.ToInt32(BL_Common.Common.Enum_Auto_mm_stockadjustmenttype.Quantity)))
                    {
                        calculateStock((varGridEditableItem[pconst_grdItemInformation_ActualStock].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        calculateCost((varGridEditableItem[pconst_grdItemInformation_ActualCost].Controls[0] as TextBox), e);
                    }
                }
                else
                {
                    if (cmbAdjustmentType.SelectedValue == Convert.ToString(Convert.ToInt32(BL_Common.Common.Enum_Auto_mm_stockadjustmenttype.Quantity)))
                    {
                        (varGridEditableItem[pconst_grdItemInformation_ActualStock].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[pconst_grdItemInformation_StockAsPerSystem].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[pconst_grdItemInformation_AdjustmentStock].Controls[0] as TextBox).Text = "";
                    }
                    else
                    {
                        (varGridEditableItem[pconst_grdItemInformation_ActualCost].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[pconst_grdItemInformation_CostAsPerSystem].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[pconst_grdItemInformation_AdjustmentAmount].Controls[0] as TextBox).Text = "";
                    }
                }
            }
            if (((varGridEditableItem[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue != "") || ((varGridEditableItem[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType))
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox));
            }
        }
        protected void cmbStockStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;

            DataRow My_DataRow;
            if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
            {
                if ((Convert.ToInt32((varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName].Controls[0] as RadNumericTextBox).Text) != 0) && (Convert.ToInt32((varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName].Controls[0] as RadComboBox).SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName].Controls[0] as RadComboBox).SelectedValue) != 0))
                {
                    if (Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text) == 0)
                    {
                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Eight, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem_Configuration, "", false, true, HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem_Configuration, objLogin_Information.LoginCompanyID, 0, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment_OU, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue), Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text), BL_Common.Common.Enum_SituationID.Eight);
                        (varGridEditableItem[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text = My_DataRow["PreferedStorageLocationID"].ToString();
                        (varGridEditableItem[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox).Text = My_DataRow["PreferedStorageLocationCode"].ToString();
                        (varGridEditableItem[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox).Text = My_DataRow["PreferedStorageLocation"].ToString();
                    }
                }
            }

            if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
            {
                if (
                   (varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text != "" &&
                   (varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text != "" &&
                   (varGridEditableItem[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue != "" &&
                   (varGridEditableItem[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue != "" &&
                   ((varGridEditableItem[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text) != BL_Common.Common.Const_Zero_Value_In_String_DataType
                   )
                {
                    ItemInformationAsPerSystem(varGridEditableItem,
                        Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text),
                        Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text),
                        Convert.ToByte((varGridEditableItem[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).SelectedValue),
                        Convert.ToByte((varGridEditableItem[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue),
                        Convert.ToByte((varGridEditableItem[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue),
                        Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text),
                        0, 0);

                    if (cmbAdjustmentType.SelectedValue == Convert.ToString(Convert.ToInt32(BL_Common.Common.Enum_Auto_mm_stockadjustmenttype.Quantity)))
                    {
                        calculateStock((varGridEditableItem[pconst_grdItemInformation_ActualStock].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        calculateCost((varGridEditableItem[pconst_grdItemInformation_ActualCost].Controls[0] as TextBox), e);
                    }
                }
                else
                {
                    if (cmbAdjustmentType.SelectedValue == Convert.ToString(Convert.ToInt32(BL_Common.Common.Enum_Auto_mm_stockadjustmenttype.Quantity)))
                    {
                        (varGridEditableItem[pconst_grdItemInformation_ActualStock].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[pconst_grdItemInformation_StockAsPerSystem].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[pconst_grdItemInformation_AdjustmentStock].Controls[0] as TextBox).Text = "";
                    }
                    else
                    {
                        (varGridEditableItem[pconst_grdItemInformation_ActualCost].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[pconst_grdItemInformation_CostAsPerSystem].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[pconst_grdItemInformation_AdjustmentAmount].Controls[0] as TextBox).Text = "";
                    }
                }
            }
            else
            {
                if (
                   (varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text != "" &&
                   (varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text != "" &&
                   (varGridEditableItem[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue != "" &&
                   (varGridEditableItem[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue != "" &&
                   ((hdfStockIsManagedInSubDivision.Value == "" ? false : Convert.ToBoolean(hdfStockIsManagedInSubDivision.Value)) == true ? (varGridEditableItem[pconst_grdItemInformation_StorageSectionID].Controls[0] as RadNumericTextBox).Text : (varGridEditableItem[pconst_grdItemInformation_StorageSectionIDNotComp].Controls[0] as RadNumericTextBox).Text) != ""
                   )
                {
                    ItemInformationAsPerSystem(varGridEditableItem,
                        Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text),
                        Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text),
                        Convert.ToByte((varGridEditableItem[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).SelectedValue),
                        Convert.ToByte((varGridEditableItem[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue),
                        Convert.ToByte((varGridEditableItem[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue),
                        0,
                       (hdfStockIsManagedInSubDivision.Value == "" ? false : Convert.ToBoolean(hdfStockIsManagedInSubDivision.Value)) == true ? Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_StorageSectionID].Controls[0] as RadNumericTextBox).Text) : Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_StorageSectionIDNotComp].Controls[0] as RadNumericTextBox).Text),
                       Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text));

                    if (cmbAdjustmentType.SelectedValue == Convert.ToString(Convert.ToInt32(BL_Common.Common.Enum_Auto_mm_stockadjustmenttype.Quantity)))
                    {
                        calculateStock((varGridEditableItem[pconst_grdItemInformation_ActualStock].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        calculateCost((varGridEditableItem[pconst_grdItemInformation_ActualCost].Controls[0] as TextBox), e);
                    }
                }
                else
                {
                    if (cmbAdjustmentType.SelectedValue == Convert.ToString(Convert.ToInt32(BL_Common.Common.Enum_Auto_mm_stockadjustmenttype.Quantity)))
                    {
                        (varGridEditableItem[pconst_grdItemInformation_ActualStock].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[pconst_grdItemInformation_StockAsPerSystem].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[pconst_grdItemInformation_AdjustmentStock].Controls[0] as TextBox).Text = "";
                    }
                    else
                    {
                        (varGridEditableItem[pconst_grdItemInformation_ActualCost].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[pconst_grdItemInformation_CostAsPerSystem].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[pconst_grdItemInformation_AdjustmentAmount].Controls[0] as TextBox).Text = "";
                    }
                }
            }
            if (((varGridEditableItem[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue != "") || ((varGridEditableItem[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType))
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
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox));
            }
        }

        protected void calculateStock(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            decimal varBaseUOMUnits = objWS_MaterialManagement.Get_BaseUOMUnits(Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text), Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text));

            if (((TextBox)sender).Text.Trim() == "" || BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, ((TextBox)sender).Text.Trim()) == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                (varGridEditableItem[pconst_grdItemInformation_ActualStock].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_AdjustmentStock].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_AdjustmentAmountNotComp].Controls[0] as TextBox).Text = "";

                if ((TextBox)sender == (varGridEditableItem[pconst_grdItemInformation_ActualStock].Controls[0] as TextBox))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ActualStock].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_AdjustmentStock].Controls[0] as TextBox));
                }
            }
            else
            {
                if ((varGridEditableItem[pconst_grdItemInformation_StockAsPerSystem].Controls[0] as TextBox).Text.Trim() != "")
                {
                    if ((TextBox)sender == (varGridEditableItem[pconst_grdItemInformation_ActualStock].Controls[0] as TextBox))
                    {
                        (varGridEditableItem[pconst_grdItemInformation_AdjustmentStock].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToString(Math.Round(((Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (varGridEditableItem[pconst_grdItemInformation_ActualStock].Controls[0] as TextBox).Text)) * varBaseUOMUnits) - Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (varGridEditableItem[pconst_grdItemInformation_StockAsPerSystem].Controls[0] as TextBox).Text))), 4)));
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
                    }
                    else if ((TextBox)sender == (varGridEditableItem[pconst_grdItemInformation_AdjustmentStock].Controls[0] as TextBox))
                    {
                        (varGridEditableItem[pconst_grdItemInformation_ActualStock].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToString(Math.Round((Convert.ToDecimal((Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (varGridEditableItem[pconst_grdItemInformation_StockAsPerSystem].Controls[0] as TextBox).Text)) + Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (varGridEditableItem[pconst_grdItemInformation_AdjustmentStock].Controls[0] as TextBox).Text)))/Convert.ToDecimal(varBaseUOMUnits))), 4)));
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
                    }
                }

                if (Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_CostAsPerSystem].Controls[0] as TextBox).Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (varGridEditableItem[pconst_grdItemInformation_CostAsPerSystem].Controls[0] as TextBox).Text.Trim())) != 0)
                {
                    (varGridEditableItem[pconst_grdItemInformation_AdjustmentAmountNotComp].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToString(Math.Round((Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (varGridEditableItem[pconst_grdItemInformation_AdjustmentStock].Controls[0] as TextBox).Text)) * Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (varGridEditableItem[pconst_grdItemInformation_CostAsPerSystem].Controls[0] as TextBox).Text))), 4)));
                }
            }
        }
        protected void calculateCost(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

        //if sender cost {} else if adjument {} else if {}

            if (((TextBox)sender).Text.Trim() == "" || BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, ((TextBox)sender).Text.Trim()) == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                (varGridEditableItem[pconst_grdItemInformation_ActualCost].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_AdjustmentAmount].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_ActualStockCost].Controls[0] as TextBox).Text = "";

                if ((TextBox)sender == (varGridEditableItem[pconst_grdItemInformation_ActualCost].Controls[0] as TextBox))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ActualCost].Controls[0] as TextBox));
                }
                else if ((TextBox)sender == (varGridEditableItem[pconst_grdItemInformation_ActualStockCost].Controls[0] as TextBox))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ActualStockCost].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_AdjustmentAmount].Controls[0] as TextBox));
                }
            }
            else
            {
                if ((varGridEditableItem[pconst_grdItemInformation_CostAsPerSystem].Controls[0] as TextBox).Text.Trim() != "")
                {
                    decimal varStockInSystem = Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_StockAsPerSystem].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (varGridEditableItem[pconst_grdItemInformation_StockAsPerSystem].Controls[0] as TextBox).Text));
                    decimal varNewUnitCost = Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_ActualCost].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (varGridEditableItem[pconst_grdItemInformation_ActualCost].Controls[0] as TextBox).Text));
                    decimal varUnitCostInSystem = Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_CostAsPerSystem].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (varGridEditableItem[pconst_grdItemInformation_CostAsPerSystem].Controls[0] as TextBox).Text));
                    decimal varAdjustmentAmount = Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_AdjustmentAmount].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (varGridEditableItem[pconst_grdItemInformation_AdjustmentAmount].Controls[0] as TextBox).Text));
                    decimal varTotalStockCostInSystem = Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_StockCostAsPerSystem].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (varGridEditableItem[pconst_grdItemInformation_StockCostAsPerSystem].Controls[0] as TextBox).Text));
                    decimal varActualTotalStockCost = Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_ActualStockCost].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (varGridEditableItem[pconst_grdItemInformation_ActualStockCost].Controls[0] as TextBox).Text));

                    if ((TextBox)sender == (varGridEditableItem[pconst_grdItemInformation_ActualCost].Controls[0] as TextBox))
                    {
                        if (varStockInSystem != Convert.ToDecimal(BL_Common.Common.Const_Zero_Value_In_String_DataType) &&
                            varNewUnitCost != Convert.ToDecimal(BL_Common.Common.Const_Zero_Value_In_String_DataType))
                        {
                            (varGridEditableItem[pconst_grdItemInformation_ActualStockCost].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToString(Math.Round((varStockInSystem * varNewUnitCost), 4)));
                            (varGridEditableItem[pconst_grdItemInformation_AdjustmentAmount].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToString(Math.Round(((varNewUnitCost - varUnitCostInSystem) * varStockInSystem), 4)));
                        }

                        //(varGridEditableItem[pconst_grdItemInformation_AdjustmentAmount].Controls[0] as TextBox).Text = Convert.ToString((varNewUnitCost - varUnitCostInSystem) * varStockInSystem);

                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
                    }
                    else if ((TextBox)sender == (varGridEditableItem[pconst_grdItemInformation_AdjustmentAmount].Controls[0] as TextBox))
                    {
                        if (varAdjustmentAmount != Convert.ToDecimal(BL_Common.Common.Const_Zero_Value_In_String_DataType) &&
                            varStockInSystem != Convert.ToDecimal(BL_Common.Common.Const_Zero_Value_In_String_DataType))
                        {
                            //(varGridEditableItem[pconst_grdItemInformation_ActualCost].Controls[0] as TextBox).Text = Convert.ToString((varAdjustmentAmount / varStockInSystem) + varUnitCostInSystem);
                            (varGridEditableItem[pconst_grdItemInformation_ActualCost].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToString(Math.Round(((varAdjustmentAmount + varTotalStockCostInSystem) / varStockInSystem), 4)));
                            //(varGridEditableItem[pconst_grdItemInformation_ActualStockCost].Controls[0] as TextBox).Text = Convert.ToString(((varAdjustmentAmount / varStockInSystem) + varUnitCostInSystem) * varNewUnitCost);
                            (varGridEditableItem[pconst_grdItemInformation_ActualStockCost].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToString(Math.Round((((varAdjustmentAmount + varTotalStockCostInSystem) / varStockInSystem) * varStockInSystem), 4)));
                        }

                        //(varGridEditableItem[pconst_grdItemInformation_ActualStockCost].Controls[0] as TextBox).Text = Convert.ToString(Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_ActualCost].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_ActualCost].Controls[0] as TextBox).Text) * varNewUnitCost);
                        
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Remark].Controls[0] as TextBox));

                    }
                    else if ((TextBox)sender == (varGridEditableItem[pconst_grdItemInformation_ActualStockCost].Controls[0] as TextBox))
                    {
                        if (varStockInSystem != Convert.ToDecimal(BL_Common.Common.Const_Zero_Value_In_String_DataType))
                        {
                            (varGridEditableItem[pconst_grdItemInformation_ActualCost].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToString(Math.Round(((varActualTotalStockCost / varStockInSystem)), 4)));
                            (varGridEditableItem[pconst_grdItemInformation_AdjustmentAmount].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToString(Math.Round((((varActualTotalStockCost / varStockInSystem) - varUnitCostInSystem) * varStockInSystem), 4)));
                        }

                        //(varGridEditableItem[pconst_grdItemInformation_AdjustmentAmount].Controls[0] as TextBox).Text = Convert.ToString((Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_ActualCost].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_ActualCost].Controls[0] as TextBox).Text) - varUnitCostInSystem) * varStockInSystem);
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
                    }
                }
            }
        }

        protected void grdItemInformation_ItemCommand(object source, GridCommandEventArgs e)
        {
            hdfSearchComponent.Value = "";
            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset(e);
                if (e.CommandName == RadGrid.DeleteCommandName || e.CommandName == RadGrid.PerformInsertCommandName || e.CommandName == RadGrid.UpdateCommandName)
                {
                    BL_Common.Grid_Common_Function.Set_Serial_Number((Session["MM_TStockAdjustment_Detail"] as DataSet).Tables[0], pconst_grdItemInformation_Edit, pconst_grdItemInformation_Delete, pconst_grdItemInformation_SerialNumber);
                }
            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                Session["MM_TStockAdjustment_Detail"] = null;
                Session["MM_TStockAdjustment_Detail"] = (Session["MM_TStockAdjustment_Detail_Original"] as DataSet).Copy();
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

                if ((e.CommandName == RadGrid.InitInsertCommandName) || (e.CommandName == RadGrid.InitInsertCommandName))
                {
                    if (grdItemInformation.EditItems.Count != 0)
                    {
                        e.Canceled = true;
                    }
                }
                if (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) == 0)
                {
                    ajxmngr.Alert((Session["MM_TStockAdjustment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFive]["Description"].ToString());
                    e.Canceled = true;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                }
                if (Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value) == 0)
                {
                    if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) == 0)
                    {
                        ajxmngr.Alert((Session["MM_TStockAdjustment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                        e.Canceled = true;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                        return;
                    }
                }
                if (Convert.ToInt32(cmbAdjustmentType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAdjustmentType.SelectedValue) == 0)
                {
                    ajxmngr.Alert((Session["MM_TStockAdjustment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString());
                    e.Canceled = true;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbAdjustmentType);
                }
            }
        }

        protected void grdItemInformation_CustomAggregate(object sender, GridCustomAggregateEventArgs e)
        {
            decimal varTotalAmount = 0;
            if ((Session["MM_TStockAdjustment_Detail"] as DataSet).Tables.Count > 0)
            {
                foreach (DataRow row in (Session["MM_TStockAdjustment_Detail"] as DataSet).Tables[pconstDataSet_Table_MM_TStockAdjustmentDetail].Rows)
                {
                    if (Convert.ToBoolean(row[pconst_grdItemInformation_Delete]) == false)
                    {
                        varTotalAmount = varTotalAmount + Convert.ToDecimal(row[pconst_grdItemInformation_AdjustmentAmountNotComp]);
                    }
                }
            }
            if (e.Column.UniqueName == pconst_grdItemInformation_AdjustmentAmount)
            {
                e.Result = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, varTotalAmount.ToString());
            }
            else if (e.Column.UniqueName == pconst_grdItemInformation_AdjustmentAmountNotComp)
            {
                e.Result = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, varTotalAmount.ToString());
            }
        }
        #endregion

        #region Update_Single_Row & Display_Message_For_Compulsory....>> VAIBHAV....

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (varColumnUniqueName == pconst_grdItemInformation_ItemID)
                {
                    ajxmngr.Alert((Session["MM_TStockAdjustment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_ItemCode, false);
                }

                if (varColumnUniqueName == pconst_grdItemInformation_UOMID)
                {
                    ajxmngr.Alert((Session["MM_TStockAdjustment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_UOMCode, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_UOM, false);
                    }
                }

                if (varColumnUniqueName == pconst_grdItemInformation_StorageLocationID)
                {
                    ajxmngr.Alert((Session["MM_TStockAdjustment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_StorageLocationCode, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_StorageLocation, false);
                    }
                }
                if (varColumnUniqueName == pconst_grdItemInformation_StorageSectionID)
                {
                    ajxmngr.Alert((Session["MM_TStockAdjustment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_StorageSectionCode, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_StorageSection, false);
                    }
                }

                if (varColumnUniqueName == pconst_grdItemInformation_StockTypeID)
                {
                    ajxmngr.Alert((Session["MM_TStockAdjustment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_StockTypeID, false);
                }
                if (varColumnUniqueName == pconst_grdItemInformation_StockSubTypeID)
                {
                    ajxmngr.Alert((Session["MM_TStockAdjustment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_StockSubTypeID, false);
                }

                if (varColumnUniqueName == pconst_grdItemInformation_StockStatusID)
                {
                    ajxmngr.Alert((Session["MM_TStockAdjustment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_StockStatusID, false);
                }
                if (varColumnUniqueName == pconst_grdItemInformation_ActualCost)
                {
                    ajxmngr.Alert((Session["MM_TStockAdjustment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_ActualCost, false);
                }
                if (varColumnUniqueName == pconst_grdItemInformation_ActualStock)
                {
                    ajxmngr.Alert((Session["MM_TStockAdjustment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_ActualStock, false);
                }
                if (varColumnUniqueName == pconst_grdItemInformation_AdjustmentAmount)
                {
                    ajxmngr.Alert((Session["MM_TStockAdjustment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_AdjustmentAmount, false);
                }
                if (varColumnUniqueName == pconst_grdItemInformation_AdjustmentStock)
                {
                    ajxmngr.Alert((Session["MM_TStockAdjustment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_AdjustmentStock, false);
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
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["MM_TStockAdjustment_Detail"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                    }
                    else
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdItemInformation.PageSize * grdItemInformation.CurrentPageIndex) + e.Item.ItemIndex];
                    }

                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

                    if (varCompulsary_Column_UniqueName != "")
                    {
                        Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, (grdItemInformation.PageSize * grdItemInformation.CurrentPageIndex) + e.Item.ItemIndex);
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
                                DataSet_Row[pconst_grdItemInformation_StockAdjustmentDetailID] = 0;

                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                                Session["MM_TStockAdjustment_Detail"] = SQL_MyDataSet_Detail_Information;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdItemInformation_Edit] = true;
                                Session["MM_TStockAdjustment_Detail"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + (grdItemInformation.PageSize * grdItemInformation.CurrentPageIndex) + e.Item.ItemIndex + ", " + grdItemInformation.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    ViewState["Detail_Info_Changed"] = true;
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["MM_TStockAdjustment_Detail"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdItemInformation.PageSize * grdItemInformation.CurrentPageIndex) + e.Item.ItemIndex][pconst_grdItemInformation_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdItemInformation.PageSize * grdItemInformation.CurrentPageIndex) + e.Item.ItemIndex][pconst_grdItemInformation_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdItemInformation.PageSize * grdItemInformation.CurrentPageIndex) + e.Item.ItemIndex][pconst_grdItemInformation_Delete].ToString()));
                    Session["MM_TStockAdjustment_Detail"] = SQL_MyDataSet_Detail_Information;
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

        #endregion

        #region Image button Click....>> VAIBHAV....

        protected void imgbtnCompanyCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCompanyCode_TextChanged(sender, e);
        }

        protected void imgbtnOrganizationUnit_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
        }

        protected void imgbtnWareHouseCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtWareHouseCode_TextChanged(sender, e);
        }
        protected void imgbtnStockAdjustmentNo_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtStockAdjustmentNo_TextChanged(sender, e);
        }

        protected void imgbtnItemgroup_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtItemgroupcode_TextChanged(sender, e);
        }

        protected void imgbtntemCategory_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtItemCategoryCode_TextChanged(sender, e);
        }

        #endregion

        #region Text Change Events....>> VAIBHAV....

        protected void txtCompanyCode_TextChanged(object sender, EventArgs e)
        {
            if (grdItemInformation.Items.Count != 0)
            {
                BL_Common.Error_Message.ShowConfirm((Session["MM_TStockAdjustment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_Com"] = true;
                return;
            }
            else
            {
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtCompanyCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCompanyCode.ID, out My_DataRow, 0, Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), txtCompanyCode.Text.Trim(), false, true, 0, 0, BL_Common.Common.Enum_SituationID.Three);
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                hdfCompanyID.Value = My_DataRow["ID"].ToString();
                txtCompanyCode.Text = My_DataRow["Code"].ToString();
                txtCompany.Text = My_DataRow["Description"].ToString();
                hdfCurrencyID.Value = My_DataRow["CurrencyID"].ToString();
                if (My_DataRow["ID"].ToString() != "")
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment_WH, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value==""?BL_Common.Common.Const_Zero_Value_In_String_DataType:hdfCompanyID.Value), 0, 0, Convert.ToInt32(hdfWarehouseID.Value==""?BL_Common.Common.Const_Zero_Value_In_String_DataType:hdfWarehouseID.Value), 0, true, true);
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
            }
            ViewState["ImageButtonClicked"] = false;
            ViewState["Remember_Com"] = txtCompanyCode.Text;
            Set_Focus_To_Next_Control(sender as Control);
        }

        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if ((Session["MM_TStockAdjustment_Detail"] as DataSet).Tables[pconstDataSet_Table_MM_TStockAdjustmentDetail].Rows.Count != 0)
            {
                //BL_Common.Error_Message.ShowConfirm((Session["MM_TStockAdjustment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_OU"] = true;
                return;
            }

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), objLogin_Information.LoginOrganizationUnitID, txtOrganizationUnitCode.Text.Trim(), true, true, BL_Common.Common.Enum_SituationID.None);

            hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            txtOrganizationUnit.Text = My_DataRow["Description"].ToString();
            hdfOUCalendarStartingDate.Value = My_DataRow["OUCalendarStartingDate"].ToString();
            ViewState["ImageButtonClicked"] = false;

            if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
            {
                cmbNumberingSystem.Items.Clear();
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment_OU, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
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

                if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment_OU), (Session["MM_TStockAdjustment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Set_Operation_Button();
                }


                hdfWarehouseID.Value = "";
                txtWareHouseCode.Text = "";
                txtWareHouse.Text = "";
                hdfWarehouseCalendarStartingDate.Value = "";


                txtWareHouseCode.ReadOnly = true;
                imgbtnWareHouseCode.Enabled = false;
                lblWareHouse.Font.Bold = false;
                txtWareHouseCode.ReadOnly = true;
                imgbtnWareHouseCode.Enabled = false;

                lblOrganizationUnitCode.Font.Bold = true;
                lblWareHouse.Font.Bold = false;
                SetGridColumn(true, false);
            }
            else
            {
                if (Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value) == 0)
                {
                    lblWareHouse.Font.Bold = false;
                    lblOrganizationUnitCode.Font.Bold = false;
                }
                //txtWareHouseCode.ReadOnly = false;
                //imgbtnWareHouseCode.Enabled = true;

                cmbNumberingSystem.Items.Clear();
                txtNumberingSystem.Text = "";

                SetGridColumn(false, false);
            }
            ViewState["Remember_OU"] = txtOrganizationUnitCode.Text;
            Set_Focus_To_Next_Control(sender as Control);
        }

        protected void txtRecord_Top_TextChanged(object sender, EventArgs e)
        {
            txtRecord.Text = txtRecord_Top.Text;

        }

        protected void txtRecord_TextChanged(object sender, EventArgs e)
        {
            txtRecord_Top.Text = txtRecord.Text;
        }

        protected void txtWareHouseCode_TextChanged(object sender, EventArgs e)
        {
            if ((Session["MM_TStockAdjustment_Detail"] as DataSet).Tables[pconstDataSet_Table_MM_TStockAdjustmentDetail].Rows.Count != 0)
            {
                //BL_Common.Error_Message.ShowConfirm((Session["MM_TStockAdjustment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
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
                hdfWarehouseCalendarStartingDate.Value = My_DataRow["WHCalendarStartingDate"].ToString();
                hdfStockIsManagedInSubDivision.Value = My_DataRow["StockIsManagedInSubDivison"].ToString();

                if (Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value) != 0)
                {

                    cmbNumberingSystem.Items.Clear();
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment_WH, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value==""?BL_Common.Common.Const_Zero_Value_In_String_DataType:hdfCompanyID.Value), 0, 0, Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, true, true);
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

                    if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment_WH), (Session["MM_TStockAdjustment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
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
                    lblOrganizationUnitCode.Font.Bold = false;
                    rqfvOrganizationUnitCode.Enabled = false;
                    SetGridColumn(false, true);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStockAdjustmentNo);
                }
                else
                {
                    cmbNumberingSystem.Items.Clear();
                    txtNumberingSystem.Text = "";
                    if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) == 0)
                    {
                        lblWareHouse.Font.Bold = false;
                        lblOrganizationUnitCode.Font.Bold = false;
                    }
                    //rqfvOrganizationUnitCode.Enabled = true;
                    //txtOrganizationUnitCode.ReadOnly = false;
                    //imgbtnOrganizationUnit.Enabled = true;
                    SetGridColumn(false, false);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWareHouseCode);
                }
            }
            ViewState["ImageButtonClicked"] = false;
            ViewState["Remember_WH"] = txtWareHouseCode.Text.Trim();
            Set_Focus_To_Next_Control(sender as Control);
        }

        protected void txtStockAdjustmentNo_TextChanged(object sender, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["ImageButtonClicked"]) == true)
            {
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, Convert.ToInt16(Request.QueryString["SSCID"]), txtStockAdjustmentNo.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtStockAdjustmentNo.ID, out My_DataRow);
                ViewState["ImageButtonClicked"] = false;
                if (My_DataRow["TransactionNumber"].ToString() != "")
                {
                    hdfStockAdjustmentNo.Value = My_DataRow["ID"].ToString();
                    txtStockAdjustmentNo.Text = My_DataRow["TransactionNumber"].ToString();
                    txtStockAdjustmentDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(My_DataRow["TransactionDate"].ToString()).ToShortDateString());
                    cmbAdjustmentType.SelectedValue = My_DataRow["AdjustmentTypeID"].ToString();
                    //                    cmbAdjustmentType_OnSelectedIndexChanged(sender, e);
                    ViewState["Search_From_TextChange"] = true;
                    btnSearch_Click(sender, e);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStockAdjustmentNo);
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStockAdjustmentNo);
            }
            hdfSoftwareSubComponentID.Value = "";
        }

        protected void txtItemgroupcode_TextChanged(object sender, EventArgs e)
        {
            if ((Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) != 0)
            && ((Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
            || (Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value) != 0)
            ))
            {
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemGroup, txtItemgroupcode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtItemgroupcode.ID, out My_DataRow);
                ViewState["ImageButtonClicked"] = false;
                hdfItemGroupID.Value = My_DataRow["ID"].ToString();
                txtItemgroupcode.Text = My_DataRow["Code"].ToString();
                txtItemGroup.Text = My_DataRow["Description"].ToString();
                ViewState["Search_From_TextChange"] = true;
                if (My_DataRow["ID"].ToString() == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemgroupcode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCategoryCode);
                }
            }
            else
            {
                if (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) == 0)
                {
                    ajxmngr.Alert((Session["MM_TStockAdjustment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFive]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                }
                if (Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value) == 0)
                {
                    if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) == 0)
                    {
                        ajxmngr.Alert((Session["MM_TStockAdjustment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                        return;
                    }
                }
            }
        }


        protected void txtItemCategoryCode_TextChanged(object sender, EventArgs e)
        {
            if ((Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) != 0)
             && ((Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
             || (Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value) != 0)
             ))
            {
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemCategory, txtItemCategoryCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtItemCategoryCode.ID, out My_DataRow);
                ViewState["ImageButtonClicked"] = false;
                hdfItemCategoryID.Value = My_DataRow["ID"].ToString();
                txtItemCategoryCode.Text = My_DataRow["Code"].ToString();
                txtItemCategoryDescription.Text = My_DataRow["Description"].ToString();
                if (My_DataRow["Code"].ToString() != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCategoryCode);
                }
            }
            else
            {
                if (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) == 0)
                {
                    ajxmngr.Alert((Session["MM_TStockAdjustment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFive]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                }
                if (Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value) == 0)
                {
                    if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) == 0)
                    {
                        ajxmngr.Alert((Session["MM_TStockAdjustment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                        return;
                    }
                }
            }

        }
        //        Grid_Text_Changed Events -->>>

        protected void txtItem_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Seven, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, 0, (sender as TextBox).Text.ToString(), false, false, 0, 0, 0, BL_Common.Common.Enum_SituationID.Seven);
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

            ViewState["UOMGroupID"] = My_DataRow["ParentUOMGroupID"].ToString();
            ViewState["SearchComponentButtonClicked"] = false;

            if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
            {
                if ((Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text) != 0) && (Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue) != 0))
                {
                    if (Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text) == 0)
                    {
                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Eight, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem_Configuration, (sender as TextBox).Text.ToString(), false, true, HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem_Configuration, objLogin_Information.LoginCompanyID, 0, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment_OU, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue), Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text), BL_Common.Common.Enum_SituationID.Eight);
                        (varGridEditableItem[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text = My_DataRow["PreferedStorageLocationID"].ToString();
                        (varGridEditableItem[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox).Text = My_DataRow["PreferedStorageLocationCode"].ToString();
                        (varGridEditableItem[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox).Text = My_DataRow["PreferedStorageLocation"].ToString();
                    }
                    BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session,grdItemInformation, (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemCode].UniqueName].Controls[0] as TextBox).Text, (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).Text);
                }
                else
                {
                    (varGridEditableItem[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox).Text = "";

                }
            }
            if (Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value) != 0)
            {
                if (hdfStockIsManagedInSubDivision.Value == "" ? false : Convert.ToBoolean(hdfStockIsManagedInSubDivision.Value) == true)
                {
                    if ((Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text) != 0) && (Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue) != 0))
                    {
                        if (Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_StorageSectionID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_StorageSectionID].Controls[0] as RadNumericTextBox).Text) == 0)
                        {

                            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Eight, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, (sender as TextBox).Text.ToString(), false, true, HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, 0, 0, Convert.ToByte((varGridEditableItem[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue), Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text), (sender as TextBox).Text.Trim(), false, false, 0, 0, 0, BL_Common.Common.Enum_SituationID.Eight);
                            (varGridEditableItem[pconst_grdItemInformation_StorageSectionID].Controls[0] as RadNumericTextBox).Text = My_DataRow["StorageSectionID"].ToString();
                            (varGridEditableItem[pconst_grdItemInformation_StorageSectionCode].Controls[0] as TextBox).Text = My_DataRow["StorageSectionCode"].ToString();
                            (varGridEditableItem[pconst_grdItemInformation_StorageSection].Controls[0] as TextBox).Text = My_DataRow["StorageSection"].ToString();
                            (varGridEditableItem[pconst_grdItemInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text = My_DataRow["StorageBinID"].ToString();
                            (varGridEditableItem[pconst_grdItemInformation_StorageBinCode].Controls[0] as TextBox).Text = My_DataRow["StorageBinCode"].ToString();
                            (varGridEditableItem[pconst_grdItemInformation_StorageBin].Controls[0] as TextBox).Text = My_DataRow["StorageBin"].ToString();

                            if (Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text) != 0)
                            {
                                if (cmbAdjustmentType.SelectedValue == Convert.ToString(Convert.ToInt32(BL_Common.Common.Enum_Auto_mm_stockadjustmenttype.Quantity)))
                                {
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ActualStock].Controls[0] as TextBox));
                                }
                                else
                                {
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_AdjustmentAmount].Controls[0] as TextBox));
                                }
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
                        BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session,grdItemInformation, (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemCode].UniqueName].Controls[0] as TextBox).Text, (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).Text);
               
                    }
                    else
                    {
                        (varGridEditableItem[pconst_grdItemInformation_StorageSectionID].Controls[0] as RadNumericTextBox).Text = "";
                        (varGridEditableItem[pconst_grdItemInformation_StorageSectionCode].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[pconst_grdItemInformation_StorageSection].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[pconst_grdItemInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text = "";
                        (varGridEditableItem[pconst_grdItemInformation_StorageBinCode].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[pconst_grdItemInformation_StorageBin].Controls[0] as TextBox).Text = "";
                    }
                }
            }
            if (cmbAdjustmentType.SelectedValue == Convert.ToString(Convert.ToInt32(BL_Common.Common.Enum_Auto_mm_stockadjustmenttype.Quantity)))
            {
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, true, Session, varGridEditableItem, (varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_ActualStock, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, true, Session, varGridEditableItem, (varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_AdjustmentStock, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
            }

            if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
            {
                if (
                   (varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text != "" &&
                   (varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text != "" &&
                   (varGridEditableItem[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue != "" &&
                   (varGridEditableItem[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue != "" &&
                   ((varGridEditableItem[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text) != BL_Common.Common.Const_Zero_Value_In_String_DataType
                   )
                {
                    ItemInformationAsPerSystem(varGridEditableItem,
                        Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text),
                        Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text),
                        Convert.ToByte((varGridEditableItem[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).SelectedValue),
                        Convert.ToByte((varGridEditableItem[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue),
                        Convert.ToByte((varGridEditableItem[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue),
                        Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text),
                        0, 0);

                    if (cmbAdjustmentType.SelectedValue == Convert.ToString(Convert.ToInt32(BL_Common.Common.Enum_Auto_mm_stockadjustmenttype.Quantity)))
                    {
                        calculateStock((varGridEditableItem[pconst_grdItemInformation_ActualStock].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        calculateCost((varGridEditableItem[pconst_grdItemInformation_ActualCost].Controls[0] as TextBox), e);
                    }
                }
                else
                {
                    if (cmbAdjustmentType.SelectedValue == Convert.ToString(Convert.ToInt32(BL_Common.Common.Enum_Auto_mm_stockadjustmenttype.Quantity)))
                    {
                        (varGridEditableItem[pconst_grdItemInformation_ActualStock].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[pconst_grdItemInformation_StockAsPerSystem].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[pconst_grdItemInformation_AdjustmentStock].Controls[0] as TextBox).Text = "";
                    }
                    else
                    {
                        (varGridEditableItem[pconst_grdItemInformation_ActualCost].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[pconst_grdItemInformation_CostAsPerSystem].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[pconst_grdItemInformation_AdjustmentAmount].Controls[0] as TextBox).Text = "";
                    }
                }
            }
            else
            {
                if (
                   (varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text != "" &&
                   (varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text != "" &&
                   (varGridEditableItem[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue != "" &&
                   (varGridEditableItem[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue != "" &&
                   ((hdfStockIsManagedInSubDivision.Value == "" ? false : Convert.ToBoolean(hdfStockIsManagedInSubDivision.Value)) == true ? (varGridEditableItem[pconst_grdItemInformation_StorageSectionID].Controls[0] as RadNumericTextBox).Text : (varGridEditableItem[pconst_grdItemInformation_StorageSectionIDNotComp].Controls[0] as RadNumericTextBox).Text) != ""
                   )
                {
                    ItemInformationAsPerSystem(varGridEditableItem,
                        Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text),
                        Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text),
                        Convert.ToByte((varGridEditableItem[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).SelectedValue),
                        Convert.ToByte((varGridEditableItem[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue),
                        Convert.ToByte((varGridEditableItem[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue),
                        0,
                       (hdfStockIsManagedInSubDivision.Value == "" ? false : Convert.ToBoolean(hdfStockIsManagedInSubDivision.Value)) == true ? Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_StorageSectionID].Controls[0] as RadNumericTextBox).Text) : Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_StorageSectionIDNotComp].Controls[0] as RadNumericTextBox).Text),
                       Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text));

                    if (cmbAdjustmentType.SelectedValue == Convert.ToString(Convert.ToInt32(BL_Common.Common.Enum_Auto_mm_stockadjustmenttype.Quantity)))
                    {
                        calculateStock((varGridEditableItem[pconst_grdItemInformation_ActualStock].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        calculateCost((varGridEditableItem[pconst_grdItemInformation_ActualCost].Controls[0] as TextBox), e);
                    }
                }
                else
                {
                    if (cmbAdjustmentType.SelectedValue == Convert.ToString(Convert.ToInt32(BL_Common.Common.Enum_Auto_mm_stockadjustmenttype.Quantity)))
                    {
                        (varGridEditableItem[pconst_grdItemInformation_ActualStock].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[pconst_grdItemInformation_StockAsPerSystem].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[pconst_grdItemInformation_AdjustmentStock].Controls[0] as TextBox).Text = "";
                    }
                    else
                    {
                        (varGridEditableItem[pconst_grdItemInformation_ActualCost].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[pconst_grdItemInformation_CostAsPerSystem].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[pconst_grdItemInformation_AdjustmentAmount].Controls[0] as TextBox).Text = "";
                    }
                }
            }

            if ((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox));
            }
            else
            {
                if ((varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text == "")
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
            hdfSearchComponent.Value = "";
        }

        protected void txtUOM_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            if ((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text != "")
            {
                DataRow My_DataRow;
                ViewState["UOMGroupID"] = 0;

                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_UOMCode.ToString()), out My_DataRow, (sender as TextBox).Text.ToString(), Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text), false, true, BL_Common.Common.Enum_SituationID.None);
                (varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                (varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                (varGridEditableItem[pconst_grdItemInformation_UOM].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
                (varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["DecimalAllowed"].ToString() == "" ? "false" : My_DataRow["DecimalAllowed"].ToString());

                if (cmbAdjustmentType.SelectedValue == Convert.ToString(Convert.ToInt32(BL_Common.Common.Enum_Auto_mm_stockadjustmenttype.Quantity)))
                {
                    BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, true, Session, varGridEditableItem, (varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_ActualStock, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
                    BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, true, Session, varGridEditableItem, (varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_AdjustmentStock, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
                }
                

                if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                {
                    if (
                       (varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text != "" &&
                       (varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text != "" &&
                       (varGridEditableItem[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue != "" &&
                       (varGridEditableItem[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue != "" &&
                        ((varGridEditableItem[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text) != BL_Common.Common.Const_Zero_Value_In_String_DataType
                       )
                    {
                        ItemInformationAsPerSystem(varGridEditableItem,
                            Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text),
                            Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text),
                            Convert.ToByte((varGridEditableItem[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).SelectedValue),
                            Convert.ToByte((varGridEditableItem[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue),
                            Convert.ToByte((varGridEditableItem[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue),
                            Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text),
                            0, 0);

                        if (cmbAdjustmentType.SelectedValue == Convert.ToString(Convert.ToInt32(BL_Common.Common.Enum_Auto_mm_stockadjustmenttype.Quantity)))
                        {
                            calculateStock((varGridEditableItem[pconst_grdItemInformation_ActualStock].Controls[0] as TextBox), e);
                        }
                        else
                        {
                            calculateCost((varGridEditableItem[pconst_grdItemInformation_ActualCost].Controls[0] as TextBox), e);
                        }
                    }
                    else
                    {
                        if (cmbAdjustmentType.SelectedValue == Convert.ToString(Convert.ToInt32(BL_Common.Common.Enum_Auto_mm_stockadjustmenttype.Quantity)))
                        {
                            (varGridEditableItem[pconst_grdItemInformation_ActualStock].Controls[0] as TextBox).Text = "";
                            (varGridEditableItem[pconst_grdItemInformation_StockAsPerSystem].Controls[0] as TextBox).Text = "";
                            (varGridEditableItem[pconst_grdItemInformation_AdjustmentStock].Controls[0] as TextBox).Text = "";
                        }
                        else
                        {
                            (varGridEditableItem[pconst_grdItemInformation_ActualCost].Controls[0] as TextBox).Text = "";
                            (varGridEditableItem[pconst_grdItemInformation_CostAsPerSystem].Controls[0] as TextBox).Text = "";
                            (varGridEditableItem[pconst_grdItemInformation_AdjustmentAmount].Controls[0] as TextBox).Text = "";
                        }
                    }
                }
                else
                {
                    if (
                       (varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text != "" &&
                       (varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text != "" &&
                       (varGridEditableItem[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue != "" &&
                       (varGridEditableItem[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue != "" &&
                       ((hdfStockIsManagedInSubDivision.Value == "" ? false : Convert.ToBoolean(hdfStockIsManagedInSubDivision.Value)) == true ? (varGridEditableItem[pconst_grdItemInformation_StorageSectionID].Controls[0] as RadNumericTextBox).Text : (varGridEditableItem[pconst_grdItemInformation_StorageSectionIDNotComp].Controls[0] as RadNumericTextBox).Text) != ""
                       )
                    {
                        ItemInformationAsPerSystem(varGridEditableItem,
                            Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text),
                            Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text),
                            Convert.ToByte((varGridEditableItem[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).SelectedValue),
                            Convert.ToByte((varGridEditableItem[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue),
                            Convert.ToByte((varGridEditableItem[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue),
                            0,
                       (hdfStockIsManagedInSubDivision.Value == "" ? false : Convert.ToBoolean(hdfStockIsManagedInSubDivision.Value)) == true ? Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_StorageSectionID].Controls[0] as RadNumericTextBox).Text) : Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_StorageSectionIDNotComp].Controls[0] as RadNumericTextBox).Text),
                       Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text)
                            );

                        if (cmbAdjustmentType.SelectedValue == Convert.ToString(Convert.ToInt32(BL_Common.Common.Enum_Auto_mm_stockadjustmenttype.Quantity)))
                        {
                            calculateStock((varGridEditableItem[pconst_grdItemInformation_ActualStock].Controls[0] as TextBox), e);
                        }
                        else
                        {
                            calculateCost((varGridEditableItem[pconst_grdItemInformation_ActualCost].Controls[0] as TextBox), e);
                        }
                    }
                    else
                    {
                        if (cmbAdjustmentType.SelectedValue == Convert.ToString(Convert.ToInt32(BL_Common.Common.Enum_Auto_mm_stockadjustmenttype.Quantity)))
                        {
                            (varGridEditableItem[pconst_grdItemInformation_ActualStock].Controls[0] as TextBox).Text = "";
                            (varGridEditableItem[pconst_grdItemInformation_StockAsPerSystem].Controls[0] as TextBox).Text = "";
                            (varGridEditableItem[pconst_grdItemInformation_AdjustmentStock].Controls[0] as TextBox).Text = "";
                        }
                        else
                        {
                            (varGridEditableItem[pconst_grdItemInformation_ActualCost].Controls[0] as TextBox).Text = "";
                            (varGridEditableItem[pconst_grdItemInformation_CostAsPerSystem].Controls[0] as TextBox).Text = "";
                            (varGridEditableItem[pconst_grdItemInformation_AdjustmentAmount].Controls[0] as TextBox).Text = "";
                        }
                    }
                }

                ViewState["SearchComponentButtonClicked"] = false;
                if ((varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text == "")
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
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox));
            }
            hdfSearchComponent.Value = "";
        }

        protected void txtStorageLocation_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null;
            DataSet My_DataSet = new DataSet();

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_StorageLocationCode.ToString()), out My_DataRow, 0, (sender as TextBox).Text.ToString(), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), false, false, BL_Common.Common.Enum_SituationID.None);

            (varGridEditableItem[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["SearchComponentButtonClicked"] = false;

            if (
                (varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text != "" &&
                (varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text != "" &&
                (varGridEditableItem[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue != "" &&
                (varGridEditableItem[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue != "" &&
                ((varGridEditableItem[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text) != BL_Common.Common.Const_Zero_Value_In_String_DataType
                )
            {
                ItemInformationAsPerSystem(varGridEditableItem,
                    Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text),
                    Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text),
                    Convert.ToByte((varGridEditableItem[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).SelectedValue),
                    Convert.ToByte((varGridEditableItem[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue),
                    Convert.ToByte((varGridEditableItem[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue),
                    Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text),
                    0, 0);

                if (cmbAdjustmentType.SelectedValue == Convert.ToString(Convert.ToInt32(BL_Common.Common.Enum_Auto_mm_stockadjustmenttype.Quantity)))
                {
                    calculateStock((varGridEditableItem[pconst_grdItemInformation_ActualStock].Controls[0] as TextBox), e);
                }
                else
                {
                    calculateCost((varGridEditableItem[pconst_grdItemInformation_ActualCost].Controls[0] as TextBox), e);
                }
            }
            else
            {
                if (cmbAdjustmentType.SelectedValue == Convert.ToString(Convert.ToInt32(BL_Common.Common.Enum_Auto_mm_stockadjustmenttype.Quantity)))
                {
                    (varGridEditableItem[pconst_grdItemInformation_ActualStock].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_StockAsPerSystem].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_AdjustmentStock].Controls[0] as TextBox).Text = "";
                }
                else
                {
                    (varGridEditableItem[pconst_grdItemInformation_ActualCost].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_CostAsPerSystem].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_AdjustmentAmount].Controls[0] as TextBox).Text = "";
                }
            }
            if ((varGridEditableItem[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text == "")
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
            else
            {
                if (cmbAdjustmentType.SelectedValue == Convert.ToString(Convert.ToInt32(BL_Common.Common.Enum_Auto_mm_stockadjustmenttype.Quantity)))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ActualStock].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ActualCost].Controls[0] as TextBox));
                }
            }
            hdfSearchComponent.Value = "";
        }

        protected void txtStorageSection_TextChanged(object sender, EventArgs e)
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
            if (
                (varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text != "" &&
                (varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text != "" &&
                (varGridEditableItem[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue != "" &&
                (varGridEditableItem[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue != "" &&
                ((hdfStockIsManagedInSubDivision.Value == "" ? false : Convert.ToBoolean(hdfStockIsManagedInSubDivision.Value)) == true ? (varGridEditableItem[pconst_grdItemInformation_StorageSectionID].Controls[0] as RadNumericTextBox).Text : (varGridEditableItem[pconst_grdItemInformation_StorageSectionIDNotComp].Controls[0] as RadNumericTextBox).Text) != ""
                )
            {
                ItemInformationAsPerSystem(varGridEditableItem,
                    Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text),
                    Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text),
                    Convert.ToByte((varGridEditableItem[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).SelectedValue),
                    Convert.ToByte((varGridEditableItem[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue),
                    Convert.ToByte((varGridEditableItem[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue),
                    0,
                       (hdfStockIsManagedInSubDivision.Value == "" ? false : Convert.ToBoolean(hdfStockIsManagedInSubDivision.Value)) == true ? Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_StorageSectionID].Controls[0] as RadNumericTextBox).Text) : Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_StorageSectionIDNotComp].Controls[0] as RadNumericTextBox).Text),
                       Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text)
                    );

                if (cmbAdjustmentType.SelectedValue == Convert.ToString(Convert.ToInt32(BL_Common.Common.Enum_Auto_mm_stockadjustmenttype.Quantity)))
                {
                    calculateStock((varGridEditableItem[pconst_grdItemInformation_ActualStock].Controls[0] as TextBox), e);
                }
                else
                {
                    calculateCost((varGridEditableItem[pconst_grdItemInformation_ActualCost].Controls[0] as TextBox), e);
                }
            }
            else
            {
                if (cmbAdjustmentType.SelectedValue == Convert.ToString(Convert.ToInt32(BL_Common.Common.Enum_Auto_mm_stockadjustmenttype.Quantity)))
                {
                    (varGridEditableItem[pconst_grdItemInformation_ActualStock].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_StockAsPerSystem].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_AdjustmentStock].Controls[0] as TextBox).Text = "";
                }
                else
                {
                    (varGridEditableItem[pconst_grdItemInformation_ActualCost].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_CostAsPerSystem].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_AdjustmentAmount].Controls[0] as TextBox).Text = "";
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

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageBin, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_StorageBinCode.ToString()), out My_DataRow, 0, (sender as TextBox).Text.Trim(), (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageSectionID].UniqueName].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageSectionID].UniqueName].Controls[0] as RadNumericTextBox).Text, false, false, BL_Common.Common.Enum_SituationID.None);
            (varGridEditableItem[pconst_grdItemInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_StorageBinCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_StorageBin].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["SearchComponentButtonClicked"] = false;

            if (((varGridEditableItem[pconst_grdItemInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text) != "")
            {
                if (cmbAdjustmentType.SelectedValue == Convert.ToString(Convert.ToInt32(BL_Common.Common.Enum_Auto_mm_stockadjustmenttype.Quantity)))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ActualStock].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ActualCost].Controls[0] as TextBox));
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
            }
            if (
                (varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text != "" &&
                (varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text != "" &&
                (varGridEditableItem[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue != "" &&
                (varGridEditableItem[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue != "" &&
                ((hdfStockIsManagedInSubDivision.Value == "" ? false : Convert.ToBoolean(hdfStockIsManagedInSubDivision.Value)) == true ? (varGridEditableItem[pconst_grdItemInformation_StorageSectionID].Controls[0] as RadNumericTextBox).Text : (varGridEditableItem[pconst_grdItemInformation_StorageSectionIDNotComp].Controls[0] as RadNumericTextBox).Text) != ""
                )
            {
                ItemInformationAsPerSystem(varGridEditableItem,
                    Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text),
                    Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text),
                    Convert.ToByte((varGridEditableItem[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).SelectedValue),
                    Convert.ToByte((varGridEditableItem[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue),
                    Convert.ToByte((varGridEditableItem[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue),
                    0,
                   (hdfStockIsManagedInSubDivision.Value == "" ? false : Convert.ToBoolean(hdfStockIsManagedInSubDivision.Value)) == true ? Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_StorageSectionID].Controls[0] as RadNumericTextBox).Text) : Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_StorageSectionIDNotComp].Controls[0] as RadNumericTextBox).Text),
                   Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text)
                    );

                if (cmbAdjustmentType.SelectedValue == Convert.ToString(Convert.ToInt32(BL_Common.Common.Enum_Auto_mm_stockadjustmenttype.Quantity)))
                {
                    calculateStock((varGridEditableItem[pconst_grdItemInformation_ActualStock].Controls[0] as TextBox), e);
                }
                else
                {
                    calculateCost((varGridEditableItem[pconst_grdItemInformation_ActualCost].Controls[0] as TextBox), e);
                }
            }
            else
            {
                if (cmbAdjustmentType.SelectedValue == Convert.ToString(Convert.ToInt32(BL_Common.Common.Enum_Auto_mm_stockadjustmenttype.Quantity)))
                {
                    (varGridEditableItem[pconst_grdItemInformation_ActualStock].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_StockAsPerSystem].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_AdjustmentStock].Controls[0] as TextBox).Text = "";
                }
                else
                {
                    (varGridEditableItem[pconst_grdItemInformation_ActualCost].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_CostAsPerSystem].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_AdjustmentAmount].Controls[0] as TextBox).Text = "";
                }
            }
            hdfSearchComponent.Value = "";
        }

        #endregion

        protected void ItemInformationAsPerSystem(GridEditableItem GridEditableItem, int itemID, int uomID, byte stocktypeID, byte stocksubtypeID, byte stockstatusID, int storagelocation, int storagesection, int storagebin)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = GridEditableItem;
            decimal varTotalStock;
            //decimal varTotalCost;
            decimal varCostPerItem;

            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            SearchResult = objWS_MaterialManagement.MM_MItem_ItemInformationAsPerSystem
              (
              Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value),
              Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
              Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value),
              storagelocation, storagesection, storagebin, itemID, uomID, stocktypeID, stocksubtypeID, stockstatusID, out varTotalStock, out varCostPerItem);


            if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                (varGridEditableItem[pconst_grdItemInformation_StockAsPerSystem].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, varTotalStock.ToString());
                (varGridEditableItem[pconst_grdItemInformation_CostAsPerSystem].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, varCostPerItem.ToString());
                (varGridEditableItem[pconst_grdItemInformation_StockCostAsPerSystem].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (varCostPerItem * varTotalStock).ToString());
            }
        }

        #region DataSource.....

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

        #endregion

        protected void btnGetDetails_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Convert.ToInt32(hdfItemGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemGroupID.Value) != 0
                    || Convert.ToInt32(hdfItemCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemCategoryID.Value) != 0
                    )
                {
                    ViewState["FromGetDetail"] = true;
                    Set_Grid_Value_From_DataSet(0, 0, true, false);
                }
                else
                {
                    ajxmngr.Alert((Session["MM_TStockAdjustment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemgroupcode);

                }
            }
        }


        protected void AdjustmentTypeChange_OnSelectedIndexChanged()
        {
            //BL_Common.Grid_Common_Function.Clear_Grid(grdItemInformation);
            if (grdItemInformation.Items.Count != 0)
            {
                BL_Common.Error_Message.ShowConfirm((Session["MM_TStockAdjustment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_AdjustmentType"] = true;
                return;
            }

            if (cmbAdjustmentType.SelectedValue == Convert.ToString(Convert.ToInt32(BL_Common.Common.Enum_Auto_mm_stockadjustmenttype.Quantity)))
            {
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ActualStock].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockAsPerSystem].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_AdjustmentStock].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_CostAsPerSystem].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_AdjustmentAmount].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_AdjustmentAmount].HeaderStyle.Font.Bold = false;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_AdjustmentAmount].HeaderStyle.Font.Italic = true;


                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ActualCost].Visible = false;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ActualStockCost].Visible = false;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockCostAsPerSystem].Visible = false;

            }
            else if (cmbAdjustmentType.SelectedValue == Convert.ToString(Convert.ToInt32(BL_Common.Common.Enum_Auto_mm_stockadjustmenttype.Value)))
            {
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockAsPerSystem].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ActualCost].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_CostAsPerSystem].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_AdjustmentAmount].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_AdjustmentAmount].HeaderStyle.Font.Bold = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_AdjustmentAmount].HeaderStyle.Font.Italic = false;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ActualStockCost].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockCostAsPerSystem].Visible = true;


                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ActualStock].Visible = false;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_AdjustmentStock].Visible = false;

            }
            else
            {
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockAsPerSystem].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ActualStock].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_AdjustmentStock].Visible = true;

                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_CostAsPerSystem].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ActualCost].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_AdjustmentAmount].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_AdjustmentAmount].HeaderStyle.Font.Bold = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_AdjustmentAmount].HeaderStyle.Font.Italic = false;
            }

            GridColumnChange();
            ViewState["AdjustmentType_SelectedValue"] = cmbAdjustmentType.SelectedValue;
            if (txtEntryDate.Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEntryDate);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
            }
        }
        protected void cmbAdjustmentType_OnSelectedIndexChanged(object sender, EventArgs e)
        {
            AdjustmentTypeChange_OnSelectedIndexChanged();
            grdItemInformation.Rebind();
        }

        protected void imgbtnPhysicalinventory_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPhysicalinvetoryplannocode_TextChanged(sender, e);
        }
        protected void txtPhysicalinvetoryplannocode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


            DataRow My_DataRow = null;

            if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment_OU))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_OU, txtPhysicalinvetoryplannocode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPhysicalinvetoryplannocode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, objLogin_Information.LoginReferenceID, BL_Common.Common.Enum_Common_Status.Closed, txtPhysicalinvetoryplannocode.Text, BL_Common.Common.Enum_SituationID.None);
            }
            else if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment_WH))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_WH, txtPhysicalinvetoryplannocode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPhysicalinvetoryplannocode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, objLogin_Information.LoginReferenceID, BL_Common.Common.Enum_Common_Status.Closed, txtPhysicalinvetoryplannocode.Text, BL_Common.Common.Enum_SituationID.None);
            }
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan, txtPhysicalinvetoryplannocode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPhysicalinvetoryplannocode.ID, out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, objLogin_Information.LoginReferenceID, BL_Common.Common.Enum_Common_Status.Authorize, txtPhysicalinvetoryplannocode.Text, BL_Common.Common.Enum_SituationID.None);
            hdfPhysicalInventoryPlanID.Value = My_DataRow["ID"].ToString();
            hdfPhysicalInventoryPlanReferenceID.Value = My_DataRow["ReferenceID"].ToString();
            txtPhysicalinvetoryplannocode.Text = My_DataRow["TransactionNumber"].ToString();
            txtPhysicalinventoryplandescription.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (hdfPhysicalInventoryPlanID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPhysicalinvetoryplannocode);
            }

       }

       

        private void GridColumnChange()
        {
            if (cmbAdjustmentType.SelectedValue == Convert.ToString(Convert.ToInt32(BL_Common.Common.Enum_Auto_mm_stockadjustmenttype.Value)))
            {
                if (grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ActualStock].UniqueName.Contains("#"))
                {
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ActualStock].UniqueName = pconst_grdItemInformation_ActualStock.Remove(pconst_grdItemInformation_ActualStock.Length - 1);
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_AdjustmentStock].UniqueName = pconst_grdItemInformation_AdjustmentStock.Remove(pconst_grdItemInformation_AdjustmentStock.Length - 1);

                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ActualCost].UniqueName = pconst_grdItemInformation_ActualCost;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_AdjustmentAmount].UniqueName = pconst_grdItemInformation_AdjustmentAmount;
                }
            }
            else
            {
                if (grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ActualCost].UniqueName.Contains("#"))
                {
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ActualCost].UniqueName = pconst_grdItemInformation_ActualCost.Remove(pconst_grdItemInformation_ActualCost.Length - 1);
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_AdjustmentAmount].UniqueName = pconst_grdItemInformation_AdjustmentAmount.Remove(pconst_grdItemInformation_AdjustmentAmount.Length - 1);

                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ActualStock].UniqueName = pconst_grdItemInformation_ActualStock;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_AdjustmentStock].UniqueName = pconst_grdItemInformation_AdjustmentStock;
                }
            }
        }

        #region btnSearchComponent_Click And rdwin_Close Event....>> VAIBHAV....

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

                    txtItem_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox), e);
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

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtStorageLocation_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtStorageLocation_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox), e);
                    }
                }

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageSection))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtStorageSection_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageSectionCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtStorageSection_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageSection].Controls[0] as TextBox), e);
                    }
                }

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageBin))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtStorageBin_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageBinCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtStorageBin_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageBin].Controls[0] as TextBox), e);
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
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment_OU, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);

            }
            else
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment_WH, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, true, true);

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

                        if (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) != 0 && Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                        {
                            Search_For_NumberingSystem(true);
                            if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment_OU), (Session["MM_TStockAdjustment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                            {
                                Set_Operation_Button();
                            }

                        }
                        else if (Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value) != 0)
                        {
                            Search_For_NumberingSystem(false);
                            if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment_WH), (Session["MM_TStockAdjustment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                            {
                                Set_Operation_Button();
                            }
                        }
                        if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(Request.QueryString["SSCID"]), (Session["MM_TStockAdjustment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                        {
                            Set_Operation_Button();
                        }

                    }
                    break;

                #endregion

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.CallingCodeBehindEvent:
                    {
                        GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                        if (e1 != null)
                        {
                            if (cmbAdjustmentType.SelectedValue == Convert.ToString(Convert.ToInt32(BL_Common.Common.Enum_Auto_mm_stockadjustmenttype.Quantity)))
                            {
                                calculateStock(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ActualStock].Controls[0] as TextBox), e);
                            }
                            else
                            {
                                calculateCost(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ActualCost].Controls[0] as TextBox), e);
                            }
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdItemInformation.ID, false);
                        }
                    }
                    break;

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.GlobalKeyPress:
                    {
                        BL_Common.Form_Common_Method.Open_Global_Page(Session,ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }
                   //-- break;

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForConfirmationMessage:
                    {
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Com"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtCompanyCode.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                Set_Grid_Value_From_DataSet(0, 0, false, true);
                                txtCompanyCode_TextChanged(sender, e);
                            }
                            else
                            {
                                //Set_Grid_Value_From_DataSet((int)ViewState["StockAdjustmentID"], Convert.ToInt32(ViewState["ReferenceID"]), true);
                                txtCompanyCode.Text = ViewState["Remember_Com"].ToString();
                            }
                            ViewState["ConfirmationPostBack_Com"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_ZeroCost"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnSave.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                int varStockAdjustmentID = 0;
                                int varStockAdjustmentReferenceID = 0;
                                int varError_Number = 0;

                                if ((bool)ViewState["ScreenInEditMode"] == true)
                                {
                                    varError_Number = Update_Record(true, BL_Common.Common.Enum_Operation_Button.Save);
                                    if (varError_Number == 0)
                                    {
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedSuccessfully]["Description"].ToString();
                                    }
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedFailed]["Description"].ToString());
                                    }
                                }
                                else
                                {
                                    varError_Number = Insert_Record(false, true, out varStockAdjustmentID, out varStockAdjustmentReferenceID, BL_Common.Common.Enum_Operation_Button.Save);
                                }
                            }
                            else
                            {
                                int varRowIndex = Convert.ToInt32(ViewState["RowIndex"]);
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varRowIndex ,pconst_grdItemInformation_ItemCode, true);
                            }
                            ViewState["ConfirmationPostBack_ZeroCost"] = false;
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_OU"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtOrganizationUnitCode.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                Set_Grid_Value_From_DataSet(0, 0, false, true);
                                txtOrganizationUnitCode_TextChanged(sender, e);
                            }
                            else
                            {
                                //Set_Grid_Value_From_DataSet((int)ViewState["StockAdjustmentID"], Convert.ToInt32(ViewState["ReferenceID"]), true);
                                txtOrganizationUnitCode.Text = ViewState["Remember_OU"].ToString();
                            }
                            ViewState["ConfirmationPostBack_OU"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_WH"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtWareHouseCode.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                Set_Grid_Value_From_DataSet(0, 0, false, true);
                                txtWareHouseCode_TextChanged(sender, e);
                            }
                            else
                            {
                                //Set_Grid_Value_From_DataSet((int)ViewState["StockAdjustmentID"], Convert.ToInt32(ViewState["ReferenceID"]), true);
                                txtWareHouseCode.Text = ViewState["Remember_WH"].ToString();
                            }
                            ViewState["ConfirmationPostBack_WH"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_AdjustmentType"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbAdjustmentType.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                Set_Grid_Value_From_DataSet(0, 0, false, true);
                                //                                Set_Grid_Value_From_DataSet((int)ViewState["StockAdjustmentID"], Convert.ToInt32(ViewState["ReferenceID"]), true);
                                cmbAdjustmentType_OnSelectedIndexChanged(sender, e);
                            }
                            else
                            {
                                //                                Set_Grid_Value_From_DataSet((int)ViewState["StockAdjustmentID"], Convert.ToInt32(ViewState["ReferenceID"]), true);
                                cmbAdjustmentType.SelectedValue = ViewState["Remember_AdjustmentType"].ToString();
                            }
                            ViewState["ConfirmationPostBack_AdjustmentType"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Save"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnSave.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                txtStockAdjustmentNo.Text = ViewState["StockAdjustmentNo"].ToString();
                                ViewState["Search_From_TextChange"] = true;
                                btnSearch_Click(sender, e);
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["StockAdjustmentNo"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["StockAdjustmentNo"];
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
                            ViewState["StockAdjustmentNo"] = "";
                            ViewState["ConfirmationPostBack_Save"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                    }
                    break;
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
                                    #region Company
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany:
                                        {
                                            if (varSearchComponent[2].ToString() == txtCompanyCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfCompanyID);
                                                varControlArrayList.Add(txtCompanyCode);
                                                varControlArrayList.Add(txtCompany);
                                                varControlArrayList.Add(hdfCurrencyID);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                Set_Focus_To_Next_Control(txtCompanyCode);

                                                ViewState["Remember_Com"] = txtCompanyCode.Text;

                                                if (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) != 0)
                                                {
                                                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment_WH, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, true, true);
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
                                                else
                                                {
                                                    cmbNumberingSystem.Items.Clear();
                                                    txtNumberingSystem.Text = "";
                                                }
                                            }
                                            Set_Focus_To_Next_Control(txtCompanyCode);
                                        }
                                        break;
                                    #endregion
                                    #region OU..
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit:
                                        {
                                            if (varSearchComponent[2].ToString() == txtOrganizationUnitCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfOrganizationUnitID);
                                                varControlArrayList.Add(txtOrganizationUnitCode);
                                                varControlArrayList.Add(txtOrganizationUnit);
                                                varControlArrayList.Add(hdfOUCalendarStartingDate);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                                                {
                                                    cmbNumberingSystem.Items.Clear();
                                                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment_OU, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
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

                                                    if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment_OU), (Session["MM_TStockAdjustment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                    {
                                                        Set_Operation_Button();
                                                    }

                                                    hdfWarehouseID.Value = "";
                                                    txtWareHouseCode.Text = "";
                                                    txtWareHouse.Text = "";
                                                    hdfWarehouseCalendarStartingDate.Value = "";


                                                    txtWareHouseCode.ReadOnly = true;
                                                    imgbtnWareHouseCode.Enabled = false;
                                                    lblWareHouse.Font.Bold = false;
                                                    txtWareHouseCode.ReadOnly = true;
                                                    imgbtnWareHouseCode.Enabled = false;

                                                    lblOrganizationUnitCode.Font.Bold = true;
                                                    lblWareHouse.Font.Bold = false;
                                                    SetGridColumn(true, false);
                                                }
                                                else
                                                {
                                                    if (Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value) == 0)
                                                    {
                                                        lblWareHouse.Font.Bold = false;
                                                        lblOrganizationUnitCode.Font.Bold = false;
                                                    }

                                                    //txtWareHouseCode.ReadOnly = false;
                                                    //imgbtnWareHouseCode.Enabled = true;
                                                    SetGridColumn(false, false);
                                                }
                                                ViewState["Remember_OU"] = txtOrganizationUnitCode.Text;
                                                Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                                            }
                                        }
                                        break;
                                    #endregion
                                    #region WH..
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
                                                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment_WH, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, true, true);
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

                                                    if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment_WH), (Session["MM_TStockAdjustment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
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
                                                    lblOrganizationUnitCode.Font.Bold = false;
                                                    rqfvOrganizationUnitCode.Enabled = false;
                                                    SetGridColumn(false, true);
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStockAdjustmentNo);
                                                }
                                                else
                                                {
                                                    cmbNumberingSystem.Items.Clear();
                                                    txtNumberingSystem.Text = "";
                                                    if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) == 0)
                                                    {
                                                        lblWareHouse.Font.Bold = false;
                                                        lblOrganizationUnitCode.Font.Bold = false;
                                                    }
                                                    rqfvOrganizationUnitCode.Enabled = true;
                                                    //txtOrganizationUnitCode.ReadOnly = false;
                                                    //imgbtnOrganizationUnit.Enabled = true;
                                                    SetGridColumn(false, false);
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWareHouseCode);
                                                }
                                                ViewState["Remember_WH"] = txtWareHouseCode.Text.Trim();
                                                Set_Focus_To_Next_Control(txtWareHouseCode);
                                            }
                                        }
                                        break;
                                    #endregion
                                    #region Transaction Number..
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment_OU:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment_WH:
                                        {
                                            if (varSearchComponent[2].ToString() == txtStockAdjustmentNo.ID.ToString())
                                            {
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(txtStockAdjustmentNo);
                                                varControlArrayList.Add(txtStockAdjustmentDate);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (txtStockAdjustmentNo.Text != "")
                                                {
                                                    ViewState["Search_From_TextChange"] = true;
                                                    btnSearch_Click(sender, e);
                                                    // BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceEntryNumber); as discussed no need to set focus here....
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStockAdjustmentNo);
                                                }
                                            }
                                        }
                                        break;
                                    #endregion

                                    case (short)(BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan):
                                    case (short)(BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_OU):
                                    case (short)(BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_WH):
                                        {
                                            if (varSearchComponent[2].ToString() == txtPhysicalinvetoryplannocode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfPhysicalInventoryPlanID);
                                                varControlArrayList.Add(hdfPhysicalInventoryPlanReferenceID);
                                                varControlArrayList.Add(txtPhysicalinvetoryplannocode);
                                                varControlArrayList.Add(txtPhysicalinventoryplandescription);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                if (hdfPhysicalInventoryPlanID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPhysicalinvetoryplannocode);
                                                }
 
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemCategory:
                                        {
                                            if (varSearchComponent[2].ToString() == txtItemCategoryCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfItemCategoryID);
                                                varControlArrayList.Add(txtItemCategoryCode);
                                                varControlArrayList.Add(txtItemCategoryDescription);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (txtItemCategoryCode.Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCategoryCode);
                                                }
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemGroup:
                                        {
                                            if (varSearchComponent[2].ToString() == txtItemgroupcode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfItemGroupID);
                                                varControlArrayList.Add(txtItemgroupcode);
                                                varControlArrayList.Add(txtItemGroup);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (txtItemgroupcode.Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemgroupcode);
                                                }
                                            }
                                        }
                                        break;

                                    // Grid 

                                    #region Item
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem:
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
                                                    DataRow My_DataRow;
                                                    hdfSearchComponent.Value = "";

                                                    if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                                                    {
                                                        if ((Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text) != 0) && (Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue) != 0))
                                                        {
                                                            if (Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text) == 0)
                                                            {
                                                                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Eight, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem_Configuration, Convert.ToString(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text), false, true, HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem_Configuration, objLogin_Information.LoginCompanyID, 0, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment_OU, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue), Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text), BL_Common.Common.Enum_SituationID.Eight);

                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text = My_DataRow["PreferedStorageLocationID"].ToString();
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox).Text = My_DataRow["PreferedStorageLocationCode"].ToString();
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox).Text = My_DataRow["PreferedStorageLocation"].ToString();

                                                            }
                                                            BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session,grdItemInformation, ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemCode].UniqueName].Controls[0] as TextBox).Text, ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).Text);
               
                                                        }
                                                        else
                                                        {
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox).Text = "";

                                                        }
                                                    }
                                                    if (Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value) != 0)
                                                    {
                                                        if (hdfStockIsManagedInSubDivision.Value == "" ? false : Convert.ToBoolean(hdfStockIsManagedInSubDivision.Value) == true)
                                                        {
                                                            if ((Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text) != 0) && (Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue) != 0))
                                                            {
                                                                if (Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageSectionID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageSectionID].Controls[0] as RadNumericTextBox).Text) == 0)
                                                                {
                                                                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Eight, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, "", false, true, HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, 0, 0, Convert.ToByte(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue), Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text), "", false, false, 0, 0, 0, BL_Common.Common.Enum_SituationID.Eight);
                                                                    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageSectionID].Controls[0] as RadNumericTextBox).Text = My_DataRow["StorageSectionID"].ToString();
                                                                    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageSectionCode].Controls[0] as TextBox).Text = My_DataRow["StorageSectionCode"].ToString();
                                                                    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageSection].Controls[0] as TextBox).Text = My_DataRow["StorageSection"].ToString();
                                                                    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text = My_DataRow["StorageBinID"].ToString();
                                                                    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageBinCode].Controls[0] as TextBox).Text = My_DataRow["StorageBinCode"].ToString();
                                                                    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageBin].Controls[0] as TextBox).Text = My_DataRow["StorageBin"].ToString();

                                                                    if (Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text) != 0)
                                                                    {
                                                                        //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ConvertedUnits].Controls[0] as RadNumericTextBox));
                                                                        if (cmbAdjustmentType.SelectedValue == Convert.ToString(Convert.ToInt32(BL_Common.Common.Enum_Auto_mm_stockadjustmenttype.Quantity)))
                                                                        {
                                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ActualStock].Controls[0] as TextBox));
                                                                        }
                                                                        else
                                                                        {
                                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_AdjustmentAmount].Controls[0] as TextBox));
                                                                        }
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
                                                                BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session,grdItemInformation, ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemCode].UniqueName].Controls[0] as TextBox).Text, ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).Text);
                                                            }
                                                            else
                                                            {
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageSectionID].Controls[0] as RadNumericTextBox).Text = "";
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageSectionCode].Controls[0] as TextBox).Text = "";
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageSection].Controls[0] as TextBox).Text = "";
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text = "";
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageBinCode].Controls[0] as TextBox).Text = "";
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageBin].Controls[0] as TextBox).Text = "";

                                                            }
                                                        }
                                                    }
                                                    if (cmbAdjustmentType.SelectedValue == Convert.ToString(Convert.ToInt32(BL_Common.Common.Enum_Auto_mm_stockadjustmenttype.Quantity)))
                                                    {
                                                        BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, true, Session, (e1.Item as GridEditableItem), ((e1.Item as GridEditableItem)[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_ActualStock, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
                                                        BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, true, Session, (e1.Item as GridEditableItem), ((e1.Item as GridEditableItem)[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_AdjustmentStock, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);      

                                                        
                                                    }
                                                    else
                                                    {
                                                        //((e1.Item as GridEditableItem)[pconst_grdItemInformation_ActualCost].Controls[0] as TextBox).IncrementSettings.InterceptArrowKeys = false;
                                                        //((e1.Item as GridEditableItem)[pconst_grdItemInformation_ActualCost].Controls[0] as TextBox).IncrementSettings.InterceptMouseWheel = false;
                                                        //((e1.Item as GridEditableItem)[pconst_grdItemInformation_AdjustmentAmount].Controls[0] as TextBox).IncrementSettings.InterceptArrowKeys = false;
                                                        //((e1.Item as GridEditableItem)[pconst_grdItemInformation_AdjustmentAmount].Controls[0] as TextBox).IncrementSettings.InterceptMouseWheel = false;

                                                        BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, true, Session, (e1.Item as GridEditableItem), true, pconst_grdItemInformation_ActualCost, BL_Common.Common.Enum_TypeOfDecimalColumns.Cost);
                                                        //BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, (e1.Item as GridEditableItem), true, pconst_grdItemInformation_AdjustmentAmount, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);

                                                    }

                                                    if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                                                    {
                                                        if (
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text != "" &&
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text != "" &&
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue != "" &&
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue != "" &&
                                                            (((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text) != BL_Common.Common.Const_Zero_Value_In_String_DataType
                                                            )
                                                        {
                                                            ItemInformationAsPerSystem((e1.Item as GridEditableItem),
                                                                Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text),
                                                                Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text),
                                                                Convert.ToByte(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).SelectedValue),
                                                                Convert.ToByte(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue),
                                                                Convert.ToByte(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue),
                                                                Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text),
                                                                0, 0
                                                                );

                                                            if (cmbAdjustmentType.SelectedValue == Convert.ToString(Convert.ToInt32(BL_Common.Common.Enum_Auto_mm_stockadjustmenttype.Quantity)))
                                                            {
                                                                calculateStock(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ActualStock].Controls[0] as TextBox), e);
                                                            }
                                                            else
                                                            {
                                                                calculateCost(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ActualCost].Controls[0] as TextBox), e);
                                                            }
                                                        }
                                                        else
                                                        {
                                                            if (cmbAdjustmentType.SelectedValue == Convert.ToString(Convert.ToInt32(BL_Common.Common.Enum_Auto_mm_stockadjustmenttype.Quantity)))
                                                            {
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ActualStock].Controls[0] as TextBox).Text = "";
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StockAsPerSystem].Controls[0] as TextBox).Text = "";
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_AdjustmentStock].Controls[0] as TextBox).Text = "";
                                                            }
                                                            else
                                                            {
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ActualCost].Controls[0] as TextBox).Text = "";
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_CostAsPerSystem].Controls[0] as TextBox).Text = "";
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_AdjustmentAmount].Controls[0] as TextBox).Text = "";
                                                            }
                                                        }
                                                    }
                                                    else
                                                    {
                                                        if (
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text != "" &&
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text != "" &&
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue != "" &&
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue != "" &&
                                                            ((hdfStockIsManagedInSubDivision.Value == "" ? false : Convert.ToBoolean(hdfStockIsManagedInSubDivision.Value)) == true ? ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageSectionID].Controls[0] as RadNumericTextBox).Text : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageSectionIDNotComp].Controls[0] as RadNumericTextBox).Text) != ""
                                                            )
                                                        {
                                                            ItemInformationAsPerSystem((e1.Item as GridEditableItem),
                                                                Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text),
                                                                Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text),
                                                                Convert.ToByte(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).SelectedValue),
                                                                Convert.ToByte(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue),
                                                                Convert.ToByte(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue),
                                                                0,
                                                                (hdfStockIsManagedInSubDivision.Value == "" ? false : Convert.ToBoolean(hdfStockIsManagedInSubDivision.Value)) == true ? Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageSectionID].Controls[0] as RadNumericTextBox).Text) : Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageSectionIDNotComp].Controls[0] as RadNumericTextBox).Text),
                                                                Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text)
                                                                );

                                                            if (cmbAdjustmentType.SelectedValue == Convert.ToString(Convert.ToInt32(BL_Common.Common.Enum_Auto_mm_stockadjustmenttype.Quantity)))
                                                            {
                                                                calculateStock(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ActualStock].Controls[0] as TextBox), e);
                                                            }
                                                            else
                                                            {
                                                                calculateCost(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ActualCost].Controls[0] as TextBox), e);
                                                            }
                                                        }
                                                        else
                                                        {
                                                            if (cmbAdjustmentType.SelectedValue == Convert.ToString(Convert.ToInt32(BL_Common.Common.Enum_Auto_mm_stockadjustmenttype.Quantity)))
                                                            {
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ActualStock].Controls[0] as TextBox).Text = "";
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StockAsPerSystem].Controls[0] as TextBox).Text = "";
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_AdjustmentStock].Controls[0] as TextBox).Text = "";
                                                            }
                                                            else
                                                            {
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ActualCost].Controls[0] as TextBox).Text = "";
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_CostAsPerSystem].Controls[0] as TextBox).Text = "";
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_AdjustmentAmount].Controls[0] as TextBox).Text = "";
                                                            }
                                                        }
                                                    }
                                                    if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text != "")
                                                    {
                                                        if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text == "")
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
                                                        else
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
                                                            else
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
                                                        }
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox);
                                                    }
                                                }
                                                Session["grdItemInformation_Row"] = null;
                                            }
                                        }
                                        break;
                                    #endregion
                                    #region UOM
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


                                                    if (cmbAdjustmentType.SelectedValue == Convert.ToString(Convert.ToInt32(BL_Common.Common.Enum_Auto_mm_stockadjustmenttype.Quantity)))
                                                    {
                                                        BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, true, Session, (e1.Item as GridEditableItem), ((e1.Item as GridEditableItem)[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ActualStock].UniqueName, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
                                                        BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, true, Session, (e1.Item as GridEditableItem), ((e1.Item as GridEditableItem)[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_AdjustmentStock].UniqueName, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);      
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, true, Session, (e1.Item as GridEditableItem), true, pconst_grdItemInformation_ActualCost, BL_Common.Common.Enum_TypeOfDecimalColumns.Cost);
                                                        //BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, (e1.Item as GridEditableItem), true, pconst_grdItemInformation_AdjustmentAmount, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);

                                                    }

                                                    if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                                                    {
                                                        if (
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text != "" &&
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text != "" &&
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue != "" &&
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue != "" &&
                                                            (((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text) != BL_Common.Common.Const_Zero_Value_In_String_DataType
                                                            )
                                                        {
                                                            ItemInformationAsPerSystem((e1.Item as GridEditableItem),
                                                                Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text),
                                                                Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text),
                                                                Convert.ToByte(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).SelectedValue),
                                                                Convert.ToByte(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue),
                                                                Convert.ToByte(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue),
                                                                Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text),
                                                                0, 0);

                                                            if (cmbAdjustmentType.SelectedValue == Convert.ToString(Convert.ToInt32(BL_Common.Common.Enum_Auto_mm_stockadjustmenttype.Quantity)))
                                                            {
                                                                calculateStock(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ActualStock].Controls[0] as TextBox), e);
                                                            }
                                                            else
                                                            {
                                                                calculateCost(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ActualCost].Controls[0] as TextBox), e);
                                                            }
                                                        }
                                                        else
                                                        {
                                                            if (cmbAdjustmentType.SelectedValue == Convert.ToString(Convert.ToInt32(BL_Common.Common.Enum_Auto_mm_stockadjustmenttype.Quantity)))
                                                            {
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ActualStock].Controls[0] as TextBox).Text = "";
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StockAsPerSystem].Controls[0] as TextBox).Text = "";
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_AdjustmentStock].Controls[0] as TextBox).Text = "";
                                                            }
                                                            else
                                                            {
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ActualCost].Controls[0] as TextBox).Text = "";
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_CostAsPerSystem].Controls[0] as TextBox).Text = "";
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_AdjustmentAmount].Controls[0] as TextBox).Text = "";
                                                            }
                                                        }
                                                    }
                                                    else
                                                    {
                                                        if (
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text != "" &&
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text != "" &&
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue != "" &&
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue != "" &&
                                                            ((hdfStockIsManagedInSubDivision.Value == "" ? false : Convert.ToBoolean(hdfStockIsManagedInSubDivision.Value)) == true ? ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageSectionID].Controls[0] as RadNumericTextBox).Text : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageSectionIDNotComp].Controls[0] as RadNumericTextBox).Text) != ""
                                                            )
                                                        {
                                                            ItemInformationAsPerSystem((e1.Item as GridEditableItem),
                                                                Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text),
                                                                Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text),
                                                                Convert.ToByte(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).SelectedValue),
                                                                Convert.ToByte(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue),
                                                                Convert.ToByte(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue),
                                                                0,
                                                                (hdfStockIsManagedInSubDivision.Value == "" ? false : Convert.ToBoolean(hdfStockIsManagedInSubDivision.Value)) == true ? Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageSectionID].Controls[0] as RadNumericTextBox).Text) : Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageSectionIDNotComp].Controls[0] as RadNumericTextBox).Text),
                                                                Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text)
                                                                );

                                                            if (cmbAdjustmentType.SelectedValue == Convert.ToString(Convert.ToInt32(BL_Common.Common.Enum_Auto_mm_stockadjustmenttype.Quantity)))
                                                            {
                                                                calculateStock(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ActualStock].Controls[0] as TextBox), e);
                                                            }
                                                            else
                                                            {
                                                                calculateCost(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ActualCost].Controls[0] as TextBox), e);
                                                            }
                                                        }
                                                        else
                                                        {
                                                            if (cmbAdjustmentType.SelectedValue == Convert.ToString(Convert.ToInt32(BL_Common.Common.Enum_Auto_mm_stockadjustmenttype.Quantity)))
                                                            {
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ActualStock].Controls[0] as TextBox).Text = "";
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StockAsPerSystem].Controls[0] as TextBox).Text = "";
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_AdjustmentStock].Controls[0] as TextBox).Text = "";
                                                            }
                                                            else
                                                            {
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ActualCost].Controls[0] as TextBox).Text = "";
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_CostAsPerSystem].Controls[0] as TextBox).Text = "";
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_AdjustmentAmount].Controls[0] as TextBox).Text = "";
                                                            }
                                                        }
                                                    }
                                                    if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text == "")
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
                                                    else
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
                                                        else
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
                                                    }
                                                }
                                                Session["grdItemInformation_Row"] = null;
                                            }
                                        }
                                        break;
                                    #endregion
                                    #region StorageLocation
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location:
                                        {
                                            if (varSearchComponent_Grid[2] == grdItemInformation.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdItemInformation_StorageLocationCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    hdfSearchComponent.Value = "";

                                                    if (
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text != "" &&
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text != "" &&
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue != "" &&
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue != "" &&
                                                        (((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text) != BL_Common.Common.Const_Zero_Value_In_String_DataType
                                                        )
                                                    {
                                                        ItemInformationAsPerSystem((e1.Item as GridEditableItem),
                                                            Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text),
                                                            Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text),
                                                            Convert.ToByte(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).SelectedValue),
                                                            Convert.ToByte(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue),
                                                            Convert.ToByte(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue),
                                                            Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text),
                                                            0, 0);

                                                        if (cmbAdjustmentType.SelectedValue == Convert.ToString(Convert.ToInt32(BL_Common.Common.Enum_Auto_mm_stockadjustmenttype.Quantity)))
                                                        {
                                                            calculateStock(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ActualStock].Controls[0] as TextBox), e);
                                                        }
                                                        else
                                                        {
                                                            calculateCost(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ActualCost].Controls[0] as TextBox), e);
                                                        }
                                                    }
                                                    else
                                                    {
                                                        if (cmbAdjustmentType.SelectedValue == Convert.ToString(Convert.ToInt32(BL_Common.Common.Enum_Auto_mm_stockadjustmenttype.Quantity)))
                                                        {
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ActualStock].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StockAsPerSystem].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_AdjustmentStock].Controls[0] as TextBox).Text = "";
                                                        }
                                                        else
                                                        {
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ActualCost].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_CostAsPerSystem].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_AdjustmentAmount].Controls[0] as TextBox).Text = "";
                                                        }
                                                    }
                                                    if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text != "")
                                                    {
                                                        if (cmbAdjustmentType.SelectedValue == Convert.ToString(Convert.ToInt32(BL_Common.Common.Enum_Auto_mm_stockadjustmenttype.Quantity)))
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ActualStock].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ActualCost].Controls[0] as TextBox));
                                                        }
                                                    }
                                                    else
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
                                                }
                                                Session["grdItemInformation_Row"] = null;
                                            }
                                        }
                                        break;
                                    #endregion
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

                                                    if (
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text != "" &&
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text != "" &&
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue != "" &&
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue != "" &&
                                                        ((hdfStockIsManagedInSubDivision.Value == "" ? false : Convert.ToBoolean(hdfStockIsManagedInSubDivision.Value)) == true ? ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageSectionID].Controls[0] as RadNumericTextBox).Text : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageSectionIDNotComp].Controls[0] as RadNumericTextBox).Text) != ""
                                                        )
                                                    {
                                                        ItemInformationAsPerSystem((e1.Item as GridEditableItem),
                                                            Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text),
                                                            Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text),
                                                            Convert.ToByte(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).SelectedValue),
                                                            Convert.ToByte(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue),
                                                            Convert.ToByte(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue),
                                                            0,
                                                            (hdfStockIsManagedInSubDivision.Value == "" ? false : Convert.ToBoolean(hdfStockIsManagedInSubDivision.Value)) == true ? Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageSectionID].Controls[0] as RadNumericTextBox).Text) : Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageSectionIDNotComp].Controls[0] as RadNumericTextBox).Text),
                                                            Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text)
                                                            );

                                                        if (cmbAdjustmentType.SelectedValue == Convert.ToString(Convert.ToInt32(BL_Common.Common.Enum_Auto_mm_stockadjustmenttype.Quantity)))
                                                        {
                                                            calculateStock(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ActualStock].Controls[0] as TextBox), e);
                                                        }
                                                        else
                                                        {
                                                            calculateCost(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ActualCost].Controls[0] as TextBox), e);
                                                        }
                                                    }
                                                    else
                                                    {
                                                        if (cmbAdjustmentType.SelectedValue == Convert.ToString(Convert.ToInt32(BL_Common.Common.Enum_Auto_mm_stockadjustmenttype.Quantity)))
                                                        {
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ActualStock].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StockAsPerSystem].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_AdjustmentStock].Controls[0] as TextBox).Text = "";
                                                        }
                                                        else
                                                        {
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ActualCost].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_CostAsPerSystem].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_AdjustmentAmount].Controls[0] as TextBox).Text = "";
                                                        }
                                                    }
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

                                                    if (
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text != "" &&
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text != "" &&
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue != "" &&
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue != "" &&
                                                        ((hdfStockIsManagedInSubDivision.Value == "" ? false : Convert.ToBoolean(hdfStockIsManagedInSubDivision.Value)) == true ? ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageSectionID].Controls[0] as RadNumericTextBox).Text : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageSectionIDNotComp].Controls[0] as RadNumericTextBox).Text) != ""
                                                        )
                                                    {
                                                        ItemInformationAsPerSystem((e1.Item as GridEditableItem),
                                                            Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text),
                                                            Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text),
                                                            Convert.ToByte(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).SelectedValue),
                                                            Convert.ToByte(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue),
                                                            Convert.ToByte(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue),
                                                            0,
                                                            (hdfStockIsManagedInSubDivision.Value == "" ? false : Convert.ToBoolean(hdfStockIsManagedInSubDivision.Value)) == true ? Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageSectionID].Controls[0] as RadNumericTextBox).Text) : Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageSectionIDNotComp].Controls[0] as RadNumericTextBox).Text),
                                                            Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text)
                                                            );

                                                        if (cmbAdjustmentType.SelectedValue == Convert.ToString(Convert.ToInt32(BL_Common.Common.Enum_Auto_mm_stockadjustmenttype.Quantity)))
                                                        {
                                                            calculateStock(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ActualStock].Controls[0] as TextBox), e);
                                                        }
                                                        else
                                                        {
                                                            calculateCost(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ActualCost].Controls[0] as TextBox), e);
                                                        }
                                                    }
                                                    else
                                                    {
                                                        if (cmbAdjustmentType.SelectedValue == Convert.ToString(Convert.ToInt32(BL_Common.Common.Enum_Auto_mm_stockadjustmenttype.Quantity)))
                                                        {
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ActualStock].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StockAsPerSystem].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_AdjustmentStock].Controls[0] as TextBox).Text = "";
                                                        }
                                                        else
                                                        {
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ActualCost].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_CostAsPerSystem].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_AdjustmentAmount].Controls[0] as TextBox).Text = "";
                                                        }
                                                    }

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
                                                        if (cmbAdjustmentType.SelectedValue == Convert.ToString(Convert.ToInt32(BL_Common.Common.Enum_Auto_mm_stockadjustmenttype.Quantity)))
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ActualStock].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ActualCost].Controls[0] as TextBox));
                                                        }
                                                    }
                                                }
                                                Session["grdItemInformation_Row"] = null;
                                            }
                                        }
                                        break;
                                }
                            }
                        }
                        Session[BL_Common.Common.Const_Search_Component_Session] = null;
                        hdfSoftwareSubComponentID.Value = "";
                        hdfSearchComponent.Value = "";
                    }
                    break;
            }
        }

        #endregion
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
            if ((sender as TextBox).ID == txtStockAdjustmentDate.ID)
            {
                calStockAdjustmentDate.VisibleDate = varDate;
                calStockAdjustmentDate.SelectedDate = varDate;
            }
            else if ((sender as TextBox).ID == txtEntryDate.ID)
            {
                calEntryDate.VisibleDate = varDate;
                calEntryDate.SelectedDate = varDate;
            }
        }

        protected void calStockAdjustmentDate_SelectionChanged(object sender, EventArgs e)
        {
            pceStockAdjustmentDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, calStockAdjustmentDate.SelectedDate.ToShortDateString()));
            Set_Focus_To_Next_Control(txtStockAdjustmentDate);
        }

        protected void calEntryDate_SelectionChanged(object sender, EventArgs e)
        {
            pceEntryDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, calEntryDate.SelectedDate.ToShortDateString()));
            Set_Focus_To_Next_Control(txtEntryDate);
        }
    }
}