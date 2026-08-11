using System.Linq;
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
    public partial class pg_mm_TStockTransfer : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_MM_TDirectStockTransfer = 0;
        const byte pconstDataSet_Table_MM_TDirectStockTransferDetail = 0;

        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        WS_DentaSoft.WS_MaterialManagement objWS_MaterialManagement;
        WS_DentaSoft.WS_Common objWS_Common;
        WS_DentaSoft.WS_Reports objWS_Report;
        int pvarDataSet_RowCounter;

        const string pconst_grdItemInformation_Edit = "Edit";
        const string pconst_grdItemInformation_Delete = "Delete";
        const string pconst_grdItemInformation_DirectStockTransferDetailID = "DirectStockTransferDetailID";
        const string pconst_grdItemInformation_ReferenceID = "ReferenceID";
        const string pconst_grdItemInformation_DirectStockTransferID = "DirectStockTransferID";
        const string pconst_grdItemInformation_ModuleSoftwareSubComponentID = "ModuleSoftwareSubComponentID";
        const string pconst_grdItemInformation_ModuleDetailID = "ModuleDetailID";
        const string pconst_grdItemInformation_ModuleReferenceID = "ModuleReferenceID";
        const string pconst_grdItemInformation_ItemNatureID = "ItemNatureID#";
        const string pconst_grdItemInformation_ItemID = "ItemID#";
        const string pconst_grdItemInformation_ItemCode = "ItemCode";
        const string pconst_grdItemInformation_Item = "Item#";
        const string pconst_grdItemInformation_Item1 = "Item1#";
        const string pconst_grdItemInformation_ClassManagementID = "ClassManagementID";
        const string pconst_grdItemInformation_UOMID = "UOMID#";
        const string pconst_grdItemInformation_UOMCode = "UOMCode@";
        const string pconst_grdItemInformation_UOM = "UOM$";
        const string pconst_grdItemInformation_DecimalAllowed = "DecimalAllowed";
        const string pconst_grdItemInformation_StockTypeID = "StockTypeID#";
        const string pconst_grdItemInformation_StockType = "StockType";
        const string pconst_grdItemInformation_StockSubTypeID = "StockSubTypeID#";
        const string pconst_grdItemInformation_StockSubType = "StockSubType";
        const string pconst_grdItemInformation_StockStatusID = "StockStatusID#";
        const string pconst_grdItemInformation_StockStatus = "StockStatus";
        const string pconst_grdItemInformation_ShippingCurrentStock = "ShippingCurrentStock";
        const string pconst_grdItemInformation_ReceivingCurrentStock = "ReceivingCurrentStock";
        const string pconst_grdItemInformation_Packing = "Packing";
        const string pconst_grdItemInformation_ReceivedUnits = "ReceivedUnits#";
        const string pconst_grdItemInformation_StandardCost = "Cost";
        const string pconst_grdItemInformation_Rate = "Rate";
        const string pconst_grdItemInformation_Amount = "Amount";

        const string pconst_grdItemInformation_BarcodeID = "BarcodeID";
        const string pconst_grdItemInformation_BarcodeDetailID = "BarcodeDetailID";
        const string pconst_grdItemInformation_BarcodeNo = "BarcodeNo";
        const string pconst_grdItemInformation_ConsumableUnits = "ConsumableUnits";//srinivas
        const string pconst_grdItemInformation_ConsumedUnits = "ConsumedUnits";

        const string pconst_grdItemInformation_ShippingStorageLocationID = "ShippingStorageLocationID#";
        const string pconst_grdItemInformation_ShippingStorageLocationCode = "ShippingStorageLocationCode@";
        const string pconst_grdItemInformation_ShippingStorageLocation = "ShippingStorageLocation$$";
        const string pconst_grdItemInformation_ShippingStorageSectionID = "ShippingStorageSectionID#";
        const string pconst_grdItemInformation_ShippingStorageSectionCode = "ShippingStorageSectionCode@";
        const string pconst_grdItemInformation_ShippingStorageSection = "ShippingStorageSection$$";
        const string pconst_grdItemInformation_ShippingWHStockIsManagedInStorageBin = "ShippingWHStockIsManagedInStorageBin";
        const string pconst_grdItemInformation_ShippingStorageBinID = "ShippingStorageBinID";
        const string pconst_grdItemInformation_ShippingStorageBinCode = "ShippingStorageBinCode@";
        const string pconst_grdItemInformation_ShippingStorageBin = "ShippingStorageBin$$";

        const string pconst_grdItemInformation_ReceivingStorageLocationID = "ReceivingStorageLocationID#";
        const string pconst_grdItemInformation_ReceivingStorageLocationCode = "ReceivingStorageLocationCode@";
        const string pconst_grdItemInformation_ReceivingStorageLocation = "ReceivingStorageLocation$$";
        const string pconst_grdItemInformation_ReceivingStorageSectionID = "ReceivingStorageSectionID#";
        const string pconst_grdItemInformation_ReceivingStorageSectionCode = "ReceivingStorageSectionCode@";
        const string pconst_grdItemInformation_ReceivingStorageSection = "ReceivingStorageSection$$";
        const string pconst_grdItemInformation_ReceivingWHStockIsManagedInStorageBin = "ReceivingWHStockIsManagedInStorageBin";
        const string pconst_grdItemInformation_ReceivingStorageBinID = "ReceivingStorageBinID";
        const string pconst_grdItemInformation_ReceivingStorageBinCode = "ReceivingStorageBinCode@";
        const string pconst_grdItemInformation_ReceivingStorageBin = "ReceivingStorageBin$$";

        const string pconst_grdItemInformation_Remark = "Remark";
        const string pconst_grdItemInformation_Remark1 = "Remark1";
        const string pconst_grdItemInformation_ItemTypeID = "ItemTypeID";
        const string pconst_grdItemInformation_SerialNo = "SerialNo";
        const string pconst_grdItemInformation_Createdby = "Createdby";
        const string pconst_grdItemInformation_CreationDate = "CreationDate";
        const string pconst_grdItemInformation_ModifyBy = "ModifyBy";
        const string pconst_grdItemInformation_ModificationDate = "ModificationDate";

        const string pconst_grdItemInformation_RequiredDate = "RequiredDate";
        const string pconst_grdItemInformation_TransactionDate = "TransactionDate1";

        //New Changes As per Shelves Inventory on 17.10.2018 By Vivek
        const string pconst_grdItemInformation_ShelvesID = "ShelvesID";
        const string pconst_grdItemInformation_ShelvesCode = "ShelvesCode";
        const string pconst_grdItemInformation_Shelves = "Shelves";
        const string pconst_grdItemInformation_BarcodeshelvesID = "BarcodeshelvesID";


        const int pconst_grdItemInformation_ColIndex_Edit = 0;
        const int pconst_grdItemInformation_ColIndex_Delete = 1;
        const int pconst_grdItemInformation_ColIndex_DirectStockTransferDetailID = 2;
        const int pconst_grdItemInformation_ColIndex_ReferenceID = 3;
        const int pconst_grdItemInformation_ColIndex_DirectStockTransferID = 4;
        const int pconst_grdItemInformation_ColIndex_ModuleSoftwareSubComponentID = 5;
        const int pconst_grdItemInformation_ColIndex_ModuleDetailID = 6;
        const int pconst_grdItemInformation_ColIndex_ModuleReferenceID = 7;
        const int pconst_grdItemInformation_ColIndex_SerialNo = 8;
        const int pconst_grdItemInformation_ColIndex_ItemNatureID = 9;
        const int pconst_grdItemInformation_ColIndex_ItemNature = 10;
        const int pconst_grdItemInformation_ColIndex_BarcodeNo = 11;

        const int pconst_grdItemInformation_ColIndex_ItemID = 12;
        const int pconst_grdItemInformation_ColIndex_ItemCode = 13;
        const int pconst_grdItemInformation_ColIndex_Item = 14;
        const int pconst_grdItemInformation_ColIndex_Item1 = 15;
        const int pconst_grdItemInformation_ColIndex_ClassManagementID = 16;
        const int pconst_grdItemInformation_ColIndex_UOMID = 17;
        const int pconst_grdItemInformation_ColIndex_UOMCode = 18;
        const int pconst_grdItemInformation_ColIndex_UOM = 19;
        const int pconst_grdItemInformation_ColIndex_DecimalAllowed = 20;
        const int pconst_grdItemInformation_ColIndex_StockTypeID = 21;
        const int pconst_grdItemInformation_ColIndex_StockType = 22;
        const int pconst_grdItemInformation_ColIndex_StockSubTypeID = 23;
        const int pconst_grdItemInformation_ColIndex_StockSubType = 24;
        const int pconst_grdItemInformation_ColIndex_StockStatusID = 25;
        const int pconst_grdItemInformation_ColIndex_StockStatus = 26;

        const int pconst_grdItemInformation_ColIndex_ShippingCurrentStock = 27;
        const int pconst_grdItemInformation_ColIndex_ReceivingCurrentStock = 28;
        const int pconst_grdItemInformation_ColIndex_Packing = 29;

        const int pconst_grdItemInformation_ColIndex_ConsumableUnits = 30;//srinivas
        const int pconst_grdItemInformation_ColIndex_ReceivedUnits = 31;
        const int pconst_grdItemInformation_ColIndex_StandardCost = 32;
        const int pconst_grdItemInformation_ColIndex_Rate = 33;
        const int pconst_grdItemInformation_ColIndex_Amount = 34;

        const int pconst_grdItemInformation_ColIndex_ShippingStorageLocationID = 35;
        const int pconst_grdItemInformation_ColIndex_ShippingStorageLocationCode = 36;
        const int pconst_grdItemInformation_ColIndex_ShippingStorageLocation = 37;
        const int pconst_grdItemInformation_ColIndex_ShippingStorageSectionID = 38;
        const int pconst_grdItemInformation_ColIndex_ShippingStorageSectionCode = 39;
        const int pconst_grdItemInformation_ColIndex_ShippingStorageSection = 40;
        const int pconst_grdItemInformation_ColIndex_ShippingWHStockIsManagedInStorageBin = 41;
        const int pconst_grdItemInformation_ColIndex_ShippingStorageBinID = 42;
        const int pconst_grdItemInformation_ColIndex_ShippingStorageBinCode = 43;
        const int pconst_grdItemInformation_ColIndex_ShippingStorageBin = 44;

        const int pconst_grdItemInformation_ColIndex_ReceivingStorageLocationID = 45;
        const int pconst_grdItemInformation_ColIndex_ReceivingStorageLocationCode = 46;
        const int pconst_grdItemInformation_ColIndex_ReceivingStorageLocation = 47;
        const int pconst_grdItemInformation_ColIndex_ReceivingStorageSectionID = 48;
        const int pconst_grdItemInformation_ColIndex_ReceivingStorageSectionCode = 49;
        const int pconst_grdItemInformation_ColIndex_ReceivingStorageSection = 50;
        const int pconst_grdItemInformation_ColIndex_ReceivingWHStockIsManagedInStorageBin = 51;
        const int pconst_grdItemInformation_ColIndex_ReceivingStorageBinID = 52;
        const int pconst_grdItemInformation_ColIndex_ReceivingStorageBinCode = 53;
        const int pconst_grdItemInformation_ColIndex_ReceivingStorageBin = 54;

        const int pconst_grdItemInformation_ColIndex_RequiredDate = 55;
        //New Changes As per Shelves Inventory on 17.10.2018 By Vivek
        const int pconst_grdItemInformation_ColIndex_Shelves = 56;
        const int pconst_grdItemInformation_ColIndex_ShelvesCode = 57;
        const int pconst_grdItemInformation_ColIndex_ShelvesID = 58;

        const int pconst_grdItemInformation_ColIndex_Remark = 59;
        const int pconst_grdItemInformation_ColIndex_Remark1 = 60;
        const int pconst_grdItemInformation_ColIndex_Createdby = 61;
        const int pconst_grdItemInformation_ColIndex_CreationDate = 62;
        const int pconst_grdItemInformation_ColIndex_ModifyBy = 63;
        const int pconst_grdItemInformation_ColIndex_ModificationDate = 64;
        const int pconst_grdItemInformation_ColIndex_TransactionDate1 = 65;

        const int pconst_grdItemInformation_ColIndex_BarcodeDetailID = 66;
        const int pconst_grdItemInformation_ColIndex_BarcodeID = 67;
        bool isExcelUpload = false;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                rqfvCompany.ErrorMessage = (ViewState["MM_TDirectStockTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString();
                rqfvStatusID.ErrorMessage = (ViewState["MM_TDirectStockTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvNumberingtype.ErrorMessage = (ViewState["MM_TDirectStockTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvTransactionnumber.ErrorMessage = (ViewState["MM_TDirectStockTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvTransactiondate.ErrorMessage = (ViewState["MM_TDirectStockTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvEntryDate.ErrorMessage = (ViewState["MM_TDirectStockTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                rqfvRefDocType_GetDetail.ErrorMessage = (ViewState["MM_TDirectStockTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString();
                rqfvRefDocNumber_GetDetail.ErrorMessage = (ViewState["MM_TDirectStockTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                rqfvRefDocNumber.ErrorMessage = (ViewState["MM_TDirectStockTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                rqfvShippingOUCode.ErrorMessage = (ViewState["MM_TDirectStockTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString();
                rqfvReceivingOUCode.ErrorMessage = (ViewState["MM_TDirectStockTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString();
                // rqfvReversalDate.ErrorMessage = (ViewState["MM_TDirectStockTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyThree]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Focus_To_Next_Control

        protected void Set_Focus_To_Next_Control(object sender)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (sender == txtCompanyCode || sender == imgbtnCompanyCode)
            {
                if (txtCompanyCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                }
                else if (cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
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
                else if (txtShippingOUCode.Text == "" && txtShippingOUCode.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShippingOUCode);
                }
                else if (txtReceivingOUCode.Text == "" && txtReceivingOUCode.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingOUCode);
                }
                else if (txtShippingWHCode.Text == "" && txtShippingWHCode.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShippingWHCode);
                }
                else if (txtReceivingWHCode.Text == "" && txtReceivingWHCode.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingWHCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                }
            }
            else if (sender == cmbNumberingType)
            {
                if ((cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingType.SelectedValue == "") && (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Warehouse_User)))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                }
                else if (cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingType.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                }
                else
                {
                    Set_Focus_To_Next_Control(txtTransactionNumber);
                }
            }
            else if (sender == txtTransactionNumber || sender == imgbtnTransactionNumber)
            {
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtTransactionNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionNumber);
                }
                else if (dtpTransactionDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpTransactionDate);
                }
                else if (Convert.ToByte(cmbStatus.SelectedValue) == 0)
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
                else if (txtShippingOUCode.Text == "" && txtShippingOUCode.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShippingOUCode);
                }
                else if (txtReceivingOUCode.Text == "" && txtReceivingOUCode.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingOUCode);
                }
                else if (txtShippingWHCode.Text == "" && txtShippingWHCode.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShippingWHCode);
                }
                else if (txtReceivingWHCode.Text == "" && txtReceivingWHCode.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingWHCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                }
            }
            else if (sender == dtpTransactionDate)
            {
                if (dtpTransactionDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpTransactionDate);
                }
                else if (Convert.ToByte(cmbStatus.SelectedValue) == 0)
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
                else if (txtShippingOUCode.Text == "" && txtShippingOUCode.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShippingOUCode);
                }
                else if (txtReceivingOUCode.Text == "" && txtReceivingOUCode.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingOUCode);
                }
                else if (txtShippingWHCode.Text == "" && txtShippingWHCode.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShippingWHCode);
                }
                else if (txtReceivingWHCode.Text == "" && txtReceivingWHCode.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingWHCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                }
            }
            else if (sender == cmbStatus)
            {
                if (Convert.ToByte(cmbStatus.SelectedValue) == 0)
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
            else if (sender == cmbRefDocType)
            {
                if (cmbRefDocType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType && cmbRefDocType.SelectedValue != "")
                {
                    if (txtRefDocNumber.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumber);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                    }
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                }
            }
            else if (sender == txtRefDocNumber || sender == imgbtnRefDocNumber)
            {
                if (txtRefDocNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumber);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == txtGroupTCDCode || sender == imgbtnGroupTCD)
            {
                if (txtGroupTCDCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCDCode);
                }
                else if (txtShippingOUCode.Text == "" && txtShippingOUCode.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShippingOUCode);
                }
                else if (txtShippingWHCode.Text == "" && txtShippingWHCode.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShippingWHCode);
                }
                else if (txtReceivingOUCode.Text == "" && txtReceivingOUCode.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingOUCode);
                }
                else if (txtReceivingWHCode.Text == "" && txtReceivingWHCode.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingWHCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                }
            }
            else if (sender == txtShippingOUCode || sender == imgbtnShippingOUCode)
            {
                if (txtShippingOUCode.Text == "" && txtShippingOUCode.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShippingOUCode);
                }
                else if (txtReceivingOUCode.Text == "" && txtReceivingOUCode.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingOUCode);
                }
                else if (txtReceivingWHCode.Text == "" && txtReceivingWHCode.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingWHCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                }
            }
            else if (sender == txtReceivingOUCode || sender == imgbtnReceivingOUCode)
            {
                if (txtReceivingOUCode.Text == "" && txtReceivingOUCode.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingOUCode);
                }
                else if (txtReceivingWHCode.Text == "" && txtReceivingWHCode.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingWHCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                }
            }
            else if (sender == txtReceivingWHCode || sender == imgbtnReceivingWHCode)
            {
                if (txtReceivingWHCode.Text == "" && txtReceivingWHCode.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingWHCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                }
            }

            else if (sender == txtShippingWHCode || sender == imgbtnShippingWHCode)
            {
                if (txtShippingWHCode.Text == "" && txtShippingWHCode.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShippingWHCode);
                }
                else if (txtReceivingOUCode.Text == "" && txtReceivingOUCode.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingOUCode);
                }
                else if (txtReceivingWHCode.Text == "" && txtReceivingWHCode.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingWHCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
        }

        #endregion

        protected void txtRecord_Top_TextChanged(object sender, EventArgs e)
        {
            txtRecord.Text = txtRecord_Top.Text;
        }

        protected void txtRecord_TextChanged(object sender, EventArgs e)
        {
            txtRecord_Top.Text = txtRecord.Text;
        }

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button((ViewState["MM_TDirectStockTransfer_DataSet"] == null ? null : (ViewState["MM_TDirectStockTransfer_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectStockTransfer]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
                BL_Common.Form_Common_Method.Set_Navigate_Button((ViewState["MM_TDirectStockTransfer_DataSet"] == null ? null : (ViewState["MM_TDirectStockTransfer_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectStockTransfer]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton_Top);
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
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["MM_TDirectStockTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["MM_TDirectStockTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton, true);
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton, (ViewState["MM_TDirectStockTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (bool)ViewState["ScreenInEditMode"], cmbStatus, Convert.ToByte(ViewState["StatusID"]));

                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["MM_TDirectStockTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["MM_TDirectStockTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton_Top, true);
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton_Top, (ViewState["MM_TDirectStockTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (bool)ViewState["ScreenInEditMode"], cmbStatus, Convert.ToByte(ViewState["StatusID"]));

                Set_Navigate_Button();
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
            DateTime varEffectiveFrom;
            DateTime varEffectiveTo;

            DataSet SQL_MyDataSet_Detail_Information;
            SQL_MyDataSet_Detail_Information = (ViewState["MM_TDirectStockTransfer_Detail"] as DataSet);
            pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

            objWS_Common = new WS_DentaSoft.WS_Common();
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {

                if (BL_Common.Form_Common_Method.TransactionDate_Validation(Session, ajxmngr, Convert.ToDateTime(dtpTransactionDate.SelectedDate), Convert.ToBoolean(ViewState["ScreenInEditMode"])) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpTransactionDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Save || enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize)
                {
                    varEffectiveFrom = Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text));
                    varEffectiveTo = Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text));

                    if ((bool)ViewState["ScreenInEditMode"] == true)
                    {
                        DataSet Sql_MyDataSet = new DataSet();
                        Sql_MyDataSet = (ViewState["MM_TDirectStockTransfer_DataSet"] as DataSet);
                        if (
                            (Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue) != Convert.ToInt16(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[(int)ViewState["DataSet_RowCounter"]]["RefDocSoftwareSubComponentID"]))
                            || (Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value) != Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[(int)ViewState["DataSet_RowCounter"]]["RefDocID"]) || Convert.ToInt32(hdfRefDocReferanceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferanceID.Value) != Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[(int)ViewState["DataSet_RowCounter"]]["RefDocReferenceID"]))
                            || (Convert.ToInt32(hdfReceivingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOUID.Value) != Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[(int)ViewState["DataSet_RowCounter"]]["ReceivingOrganizationUnitID"]) || (Convert.ToInt32(hdfReceivingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWHID.Value) != Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[(int)ViewState["DataSet_RowCounter"]]["ReceivingWarehouseID"]))))
                        {
                            ViewState["RecordToBeDeleted"] = true;
                        }
                        else
                        {
                            ViewState["RecordToBeDeleted"] = false;
                        }
                    }
                    if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize ? true : false), false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["MM_TDirectStockTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (BL_Common.Form_Common_Method.TransactionDate_Validation(Session, ajxmngr, lblTransactionDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(dtpTransactionDate.SelectedDate), objLogin_Information.NullDate, Convert.ToInt32(cmbNumberingType.SelectedValue), varEffectiveFrom, varEffectiveTo) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpTransactionDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }


                    if (BL_Common.Form_Common_Method.EntryDate_Validation_New(Session, ajxmngr, lblEntryDate, lblTransactionDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(dtpEntryDate.SelectedDate), objLogin_Information.NullDate, Convert.ToDateTime(dtpTransactionDate.SelectedDate)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    //if (Convert.ToBoolean(ViewState["ProperReference_GetDetail"]) == false)
                    //{
                    //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GetDetail_NotUsed_Invalid_Reference]["Description"].ToString());
                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //}

                    if (Convert.ToByte(cmbStatus.SelectedValue) != (byte)BL_Common.Common.Enum_Common_Status.Canceled)
                    {
                        //if (Convert.ToInt32(hdfReceivingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOUID.Value) != 0)
                        //{
                        //    if (Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value) == Convert.ToInt32(hdfReceivingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOUID.Value))
                        //    {
                        //        ajxmngr.Alert((ViewState["MM_TDirectStockTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree]["Description"].ToString());
                        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShippingOUCode);
                        //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //    }
                        //}

                        //if (Convert.ToInt32(hdfReceivingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWHID.Value) != 0)
                        //{
                        //    if (Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value) == Convert.ToInt32(hdfReceivingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWHID.Value))
                        //    {
                        //        ajxmngr.Alert((ViewState["MM_TDirectStockTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirty]["Description"].ToString());
                        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShippingWHCode);
                        //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //    }
                        //}

                        if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdItemInformation, false) == false)
                        {
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                        if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information(SQL_MyDataSet_Detail_Information.Tables[0], pconst_grdItemInformation_ItemNatureID, pconst_grdItemInformation_Delete, false) == false)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                        for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TDirectStockTransferDetail].Rows.Count; i++)
                        {
                            if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TDirectStockTransferDetail].Rows[i]["Delete"]) == false)
                            {
                                if (cmbRefDocType.SelectedValue != "0")
                                {
                                    DataTable myDataTable;
                                    myDataTable = (DataTable)ViewState["RequestStockDetails"];


                                    DataTable dt = new DataTable();
                                    dt = SQL_MyDataSet_Detail_Information.Tables[0];

                                    var result = (from tab in dt.AsEnumerable().Where(s => s.Field<bool>("Delete").ToString() == "False")
                                                  group tab by tab["ItemID"]
                                                      into groupDt
                                                  select new
                                                  {
                                                      Sum = groupDt.Sum((r) => int.Parse(Convert.ToInt32(r["ReceivedUnits"]).ToString()))
                                                      ,
                                                      ItemId = groupDt.Key.ToString()
                                                  }
                                                      ).ToList();

                                    for (int k = 0; k < result.Count; k++)
                                    {
                                        var ReceivedItemId = result[k].ItemId.ToString();
                                        var ReceivedQty = result[k].Sum;
                                        for (int j = 0; j < myDataTable.Rows.Count; j++)
                                        {
                                            var ItemId = myDataTable.Rows[j]["ItemID"].ToString();
                                            var RequestedQty = myDataTable.Rows[j]["RequestedUnits"];
                                            if (ReceivedItemId == ItemId)
                                            {
                                                if (Convert.ToInt32(ReceivedQty) > Convert.ToInt32(RequestedQty))
                                                {
                                                    ajxmngr.Alert("Received unit is greater than requested unit");
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                                }
                                            }
                                        }
                                    }





                                }




                                if (Convert.ToInt32(hdfReceivingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOUID.Value) != 0)
                                {
                                    if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TDirectStockTransferDetail].Rows[i]["ReceivingStorageLocationID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TDirectStockTransferDetail].Rows[i]["ReceivingStorageLocationID"]) == 0)
                                    {
                                        ajxmngr.Alert((ViewState["MM_TDirectStockTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight]["Description"].ToString());
                                        if (objLogin_Information.MultiLanguageSupported == true)
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_ReceivingStorageLocationCode, true);
                                        }
                                        else
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_ReceivingStorageLocation, true);
                                        }
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                }

                                if (Convert.ToInt32(hdfReceivingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWHID.Value) != 0)
                                {
                                    if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TDirectStockTransferDetail].Rows[i]["ReceivingStorageSectionID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TDirectStockTransferDetail].Rows[i]["ReceivingStorageSectionID"]) == 0)
                                    {
                                        ajxmngr.Alert((ViewState["MM_TDirectStockTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyNine]["Description"].ToString());
                                        if (objLogin_Information.MultiLanguageSupported == true)
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_ReceivingStorageSectionCode, true);
                                        }
                                        else
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_ReceivingStorageSection, true);
                                        }
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                }

                                if (Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value) != 0)
                                {
                                    if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TDirectStockTransferDetail].Rows[i]["ShippingStorageLocationID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TDirectStockTransferDetail].Rows[i]["ShippingStorageLocationID"]) == 0)
                                    {
                                        ajxmngr.Alert((ViewState["MM_TDirectStockTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour]["Description"].ToString());
                                        if (objLogin_Information.MultiLanguageSupported == true)
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_ShippingStorageLocationCode, true);
                                        }
                                        else
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_ShippingStorageLocation, true);
                                        }
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                }

                                if (Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value) != 0)
                                {
                                    if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TDirectStockTransferDetail].Rows[i]["ShippingStorageSectionID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TDirectStockTransferDetail].Rows[i]["ShippingStorageSectionID"]) == 0)
                                    {
                                        ajxmngr.Alert((ViewState["MM_TDirectStockTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFive]["Description"].ToString());
                                        if (objLogin_Information.MultiLanguageSupported == true)
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_ShippingStorageSectionCode, true);
                                        }
                                        else
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_ShippingStorageSection, true);
                                        }
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                }
                                if (Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value) != 0 && Convert.ToInt32(hdfReceivingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOUID.Value) != 0)
                                {
                                    if (Convert.ToInt32(hdfShippingOUID.Value) == Convert.ToInt32(hdfReceivingOUID.Value))
                                    {
                                        if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TDirectStockTransferDetail].Rows[i]["ShippingStorageLocationID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TDirectStockTransferDetail].Rows[i]["ShippingStorageLocationID"]) == Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TDirectStockTransferDetail].Rows[i]["ReceivingStorageLocationID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TDirectStockTransferDetail].Rows[i]["ReceivingStorageLocationID"]))
                                        {
                                            ajxmngr.Alert((ViewState["MM_TDirectStockTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree]["Description"].ToString());
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_ShippingStorageLocationCode, true);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                    }
                                }
                                if (Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value) != 0 && Convert.ToInt32(hdfReceivingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWHID.Value) != 0)
                                {
                                    if (Convert.ToInt32(hdfShippingWHID.Value) == Convert.ToInt32(hdfReceivingWHID.Value))
                                    {
                                        if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TDirectStockTransferDetail].Rows[i]["ShippingStorageSectionID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TDirectStockTransferDetail].Rows[i]["ShippingStorageSectionID"]) == Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TDirectStockTransferDetail].Rows[i]["ReceivingStorageSectionID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TDirectStockTransferDetail].Rows[i]["ReceivingStorageSectionID"]))
                                        {
                                            ajxmngr.Alert((ViewState["MM_TDirectStockTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirty]["Description"].ToString());
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_ShippingStorageSectionCode, true);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                    }
                                }
                            }
                        }

                        if ((ViewState["MM_TDirectStockTransfer_Detail"] as DataSet).Tables[0].Rows.Count > 0)
                        {
                            DateTime varDatetime = Convert.ToDateTime(objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate());
                            for (int i = 0; i < (ViewState["MM_TDirectStockTransfer_Detail"] as DataSet).Tables[0].Rows.Count; i++)
                            {
                                if (Convert.ToBoolean((ViewState["MM_TDirectStockTransfer_Detail"] as DataSet).Tables[0].Rows[i]["Delete"]) == false)
                                {
                                    DateTime varImpressionDate = Convert.ToDateTime((ViewState["MM_TDirectStockTransfer_Detail"] as DataSet).Tables[0].Rows[i]["Transactiondate1"]);
                                    string varImpNo = (ViewState["MM_TDirectStockTransfer_Detail"] as DataSet).Tables[0].Rows[i]["BarcodeNo"].ToString();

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

                        //if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdItemInformation, SQL_MyDataSet_Detail_Information.Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdItemInformation_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages],
                        //    pconst_grdItemInformation_ColIndex_ItemNatureID,
                        //    pconst_grdItemInformation_ColIndex_BarcodeNo,
                        //    pconst_grdItemInformation_ColIndex_ItemID,
                        //    pconst_grdItemInformation_ColIndex_Item,
                        //    pconst_grdItemInformation_ColIndex_StockSubTypeID,
                        //    pconst_grdItemInformation_ColIndex_StockStatusID,
                        //    pconst_grdItemInformation_ColIndex_ShippingStorageLocationID,
                        //    pconst_grdItemInformation_ColIndex_ReceivingStorageLocationID
                        //        ) == false)
                        if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdItemInformation, SQL_MyDataSet_Detail_Information.Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdItemInformation_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages],
                            pconst_grdItemInformation_ColIndex_BarcodeNo,
                            pconst_grdItemInformation_ColIndex_ShelvesID,
                            pconst_grdItemInformation_ColIndex_BarcodeDetailID,
                            pconst_grdItemInformation_ColIndex_BarcodeID) == false)
                        //if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdItemInformation, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["MM_TConsumption_Detail"] as DataSet).Tables[0], pconst_grdItemInformation_BarcodeID, pconst_grdItemInformation_ColIndex_Delete, false, pconst_grdItemInformation_ColIndex_BarcodeID, pconst_grdItemInformation_ColIndex_BarcodeNo, pconst_grdItemInformation_ColIndex_BarcodeDetailID, pconst_grdItemInformation_ColIndex_ShelvesID) == false)
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                        //Check before Save - Record is Authorised or not
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            if (BL_Common.Form_Common_Method.Check_For_Record_Authorised((short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectCompanyStockTransfer, Convert.ToInt32(ViewState["DirectStockTransferID"]),
                           Convert.ToInt32(ViewState["ReferenceID"])) == true)
                            {
                                ajxmngr.Alert("Record is Already Authorised.");
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnRefresh_Top);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                        //Check before Save - Record is Authorised or not

                        if ((enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize) || (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Save && (Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize))))
                        {


                            byte returnval = 0;
                            //returnval = objWS_MaterialManagement.MM_TDirectStockTransfer_SavingValidations(Convert.ToInt32(hdfCompanyID.Value), Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value), Convert.ToInt32(hdfReceivingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOUID.Value), Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value), Convert.ToInt32(hdfReceivingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWHID.Value), Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value), Convert.ToInt32(hdfRefDocReferanceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferanceID.Value), Convert.ToDateTime(txtRefDocDate.SelectedDate == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtRefDocDate.Text))), Convert.ToDateTime(dtpTransactionDate.SelectedDate), Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value));
                            returnval = objWS_MaterialManagement.MM_TDirectStockTransfer_SavingValidations(Convert.ToInt32(hdfCompanyID.Value), Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value),
                                Convert.ToInt32(hdfReceivingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOUID.Value),
                                Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value),
                                Convert.ToInt32(hdfReceivingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWHID.Value),
                                0,
                                0,
                                Convert.ToDateTime(objLogin_Information.NullDate),
                                Convert.ToDateTime(dtpTransactionDate.SelectedDate), Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value));

                            switch (returnval)
                            {
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Company:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Company]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Shipping_OrganizationUnit:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Shipping_OrganizationUnit]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShippingOUCode);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Receiving_OrganizationUnit:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Receiving_OrganizationUnit]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingOUCode);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                //case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Shipping_Warehouse:
                                //    {
                                //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Shipping_Warehouse]["Description"].ToString());
                                //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShippingWHCode);
                                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                //    }
                                //case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Receiving_Warehouse:
                                //    {
                                //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Receiving_Warehouse]["Description"].ToString());
                                //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingWHCode);
                                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                //    }
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix:
                                    {
                                        ajxmngr.Alert((ViewState["MM_TDirectStockTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumber);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven:
                                    {
                                        ajxmngr.Alert((ViewState["MM_TDirectStockTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumber);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Warehouse_Company_Unmapped_Or_Locked:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Warehouse_Company_Unmapped_Or_Locked]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShippingWHCode);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                            }

                            int varOutputRowCounter = 0;
                            decimal varMinimumRate = 0;
                            decimal varMaximumRate = 0;
                            returnval = objWS_Common.Saving_Validation(BL_Common.Common.Enum_GridType.EditDelete, BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectCompanyStockTransfer, (ViewState["MM_TDirectStockTransfer_Detail"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectStockTransferDetail], true, Convert.ToDateTime(dtpTransactionDate.SelectedDate), 0, Convert.ToInt32(ViewState["ReferenceID"]), 0, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, 0, 0, 0, Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value), Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value), Convert.ToInt32(hdfReceivingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOUID.Value), Convert.ToInt32(hdfReceivingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWHID.Value), 0, false, out varOutputRowCounter, out varMaximumRate, out varMinimumRate);
                            switch (returnval)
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
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_ShippingOrgUnit:
                                    {
                                        ajxmngr.Alert("Item Unavailable in Shipping Organization Unit");
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_ItemCode, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_ReceivingOrgUnit:
                                    {
                                        ajxmngr.Alert("Item Unavailable in Receiving Organization Unit");
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_ItemCode, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_ShippingWarehouse:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_ShippingWarehouse]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_ItemCode, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_ReceivingWarehouse:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_ReceivingWarehouse]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_ItemCode, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NotAllow_NegativeStock:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NotAllow_NegativeStock]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_ReceivedUnits, true);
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

                                //case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Shipping_Storage_Location:
                                //    {
                                //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Shipping_Storage_Location]["Description"].ToString());
                                //        if (objLogin_Information.MultiLanguageSupported == true)
                                //        {
                                //            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_ShippingStorageLocationCode, true);
                                //        }
                                //        else
                                //        {
                                //            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_ShippingStorageLocation, true);
                                //        }
                                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                //    }

                                //case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Receiving_Storage_Location:
                                //    {
                                //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Receiving_Storage_Location]["Description"].ToString());
                                //        if (objLogin_Information.MultiLanguageSupported == true)
                                //        {
                                //            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_ReceivingStorageLocationCode, true);
                                //        }
                                //        else
                                //        {
                                //            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_ReceivingStorageLocation, true);
                                //        }
                                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                //    }

                                //case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_StockMaintained_Shipping_StorageSection:
                                //    {
                                //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_StockMaintained_Shipping_StorageSection]["Description"].ToString());
                                //        if (objLogin_Information.MultiLanguageSupported == true)
                                //        {
                                //            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_ShippingStorageSectionCode, true);
                                //        }
                                //        else
                                //        {
                                //            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_ShippingStorageSection, true);
                                //        }
                                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                //    }

                                //case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_StockMaintained_Receiving_StorageSection:
                                //    {
                                //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_StockMaintained_Receiving_StorageSection]["Description"].ToString());
                                //        if (objLogin_Information.MultiLanguageSupported == true)
                                //        {
                                //            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_ReceivingStorageSectionCode, true);
                                //        }
                                //        else
                                //        {
                                //            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_ReceivingStorageSection, true);
                                //        }
                                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                //    }

                                //case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Shipping_Storage_Section:
                                //    {
                                //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Shipping_Storage_Section]["Description"].ToString());
                                //        if (objLogin_Information.MultiLanguageSupported == true)
                                //        {
                                //            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_ShippingStorageSectionCode, true);
                                //        }
                                //        else
                                //        {
                                //            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_ShippingStorageSection, true);
                                //        }
                                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                //    }

                                //case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Receiving_Storage_Section:
                                //    {
                                //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Receiving_Storage_Section]["Description"].ToString());
                                //        if (objLogin_Information.MultiLanguageSupported == true)
                                //        {
                                //            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_ReceivingStorageSectionCode, true);
                                //        }
                                //        else
                                //        {
                                //            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_ReceivingStorageSection, true);
                                //        }
                                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                //    }

                                //case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_StockMaintained_Shipping_StorageBin:
                                //    {
                                //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_StockMaintained_Shipping_StorageBin]["Description"].ToString());
                                //        if (objLogin_Information.MultiLanguageSupported == true)
                                //        {
                                //            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_ShippingStorageBinCode, true);
                                //        }
                                //        else
                                //        {
                                //            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_ShippingStorageBin, true);
                                //        }
                                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                //    }

                                //case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_StockMaintained_Receiving_StorageBin:
                                //    {
                                //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_StockMaintained_Receiving_StorageBin]["Description"].ToString());
                                //        if (objLogin_Information.MultiLanguageSupported == true)
                                //        {
                                //            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_ReceivingStorageBinCode, true);
                                //        }
                                //        else
                                //        {
                                //            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_ReceivingStorageBin, true);
                                //        }
                                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                //    }

                                //case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Shipping_Storage_Bin:
                                //    {
                                //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Shipping_Storage_Bin]["Description"].ToString());
                                //        if (objLogin_Information.MultiLanguageSupported == true)
                                //        {
                                //            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_ShippingStorageBinCode, true);
                                //        }
                                //        else
                                //        {
                                //            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_ShippingStorageBin, true);
                                //        }
                                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                //    }

                                //case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Receiving_Storage_Bin:
                                //    {
                                //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Receiving_Storage_Bin]["Description"].ToString());
                                //        if (objLogin_Information.MultiLanguageSupported == true)
                                //        {
                                //            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_ReceivingStorageBinCode, true);
                                //        }
                                //        else
                                //        {
                                //            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_ReceivingStorageBin, true);
                                //        }
                                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                //    }
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne:
                                    {
                                        ajxmngr.Alert((ViewState["MM_TDirectStockTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_ReceivedUnits, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                            }

                            returnval = objWS_Common.Saving_Validation_For_Allow_Negative_Stock(BL_Common.Common.Enum_GridType.EditDelete, BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectCompanyStockTransfer, (ViewState["MM_TDirectStockTransfer_Detail"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectStockTransferDetail], objLogin_Information.LoginReferenceID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value), Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value), Convert.ToDateTime(dtpTransactionDate.SelectedDate), out varOutputRowCounter);
                            switch (returnval)
                            {
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NotAllow_NegativeStock:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NotAllow_NegativeStock]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_ReceivedUnits, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }

                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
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
                                //var = SQL_MyDataSet_Detail_Information.Tables[0].Compute("sum(ReceivedUnits)", "Delete = false and BarcodeNo = '" + dt.Rows[i]["BarcodeNo"] + "'");
                                var = SQL_MyDataSet_Detail_Information.Tables[0].Compute("sum(ReceivedUnits)", "Delete = false and BarcodeNo = '" + dt.Rows[i]["BarcodeNo"] + "'and BarcodeshelvesID = " + dt.Rows[i]["BarcodeshelvesID"] + "");
                                if (var is DBNull == false)
                                {
                                    varReturnValue = 0;
                                    varReturnValue = objWS_MaterialManagement.MM_TConsumption_SavingValidations_Detail(
                                       0,
                                       objLogin_Information.LoginReferenceID, objLogin_Information.NullDate,
                                        // 0, 0, //Commented by srinivas
                                        0, Convert.ToInt32(dt.Rows[i][pconst_grdItemInformation_BarcodeDetailID]),//Srinivas
                                        Convert.ToString(dt.Rows[i][pconst_grdItemInformation_BarcodeNo]), 0,
                                        0, Convert.ToInt32(dt.Rows[i][pconst_grdItemInformation_ShelvesID]),//New Changes As per Shelves Inventory on 17.10.2018 By Vivek
                                        Convert.ToInt32(dt.Rows[i][pconst_grdItemInformation_BarcodeshelvesID]));

                                    if (varReturnValue == 0 || (Convert.ToDecimal(var) > varReturnValue && varReturnValue != 0))
                                    {
                                        ajxmngr.Alert("Not enough units to consume");
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_ReceivedUnits, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                }
                            }

                        }

                        if ((Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse)))
                        {
                            if (BL_Common.Form_Common_Method.EntryDate_Validation_New(Session, ajxmngr, lblReversalDate, lblTransactionDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(dtpReversalDate.SelectedDate), objLogin_Information.NullDate, Convert.ToDateTime(dtpTransactionDate.SelectedDate)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReversalDate);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }

                            if (BL_Common.Form_Common_Method.Check_Admin_MInformationLocking_For_Date(Convert.ToDateTime(dtpReversalDate.SelectedDate == null ? objLogin_Information.NullDate : dtpReversalDate.SelectedDate).Date, objLogin_Information.LoginReferenceID) == true)
                            {
                                ajxmngr.Alert(lblReversalDate.Text + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InformationLocking_Date_Clash]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReversalDate);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }

                            byte returnval = 0;
                            int varOutputRowCounter = 0;
                            returnval = objWS_Common.Saving_Validation_For_Allow_Negative_Stock(BL_Common.Common.Enum_GridType.EditDelete, BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectStockTransfer_Reversal, (ViewState["MM_TDirectStockTransfer_Detail"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectStockTransferDetail], objLogin_Information.LoginReferenceID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfReceivingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOUID.Value), Convert.ToInt32(hdfReceivingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWHID.Value), Convert.ToDateTime(dtpTransactionDate.SelectedDate), out varOutputRowCounter);

                            switch (returnval)
                            {
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NotAllow_NegativeStock:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NotAllow_NegativeStock]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_ReceivedUnits, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }

                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                            }
                            byte returnval1 = 0;
                            for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TDirectStockTransferDetail].Rows.Count; i++)
                            {
                                returnval1 = objWS_MaterialManagement.MM_TDirectStockTransfer_SavingValidations1(Convert.ToInt32(ViewState["DirectStockTransferID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["DirectStockTransferID"].ToString()), Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"].ToString()), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TDirectStockTransferDetail].Rows[i]["BarCodeID"]), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TDirectStockTransferDetail].Rows[i]["BarCodeDetailID"]));

                                if (returnval1 == 1)
                                {
                                    ajxmngr.Alert("Reference Of This Record Exists, Can Not Reverse.");
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                var msg = ex;
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            objWS_ProductionPlanning.Dispose();
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region Saving_Validation_For_Multilanguage

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation_For_Multilanguage()
        {
            DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectCompanyStockTransfer)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectCompanyStockTransfer)] as DataSet);
            if (Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse))
            {
                if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Material_Management), Convert.ToInt16(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectCompanyStockTransfer)), Convert.ToInt32(ViewState["DirectStockTransferID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt16(BL_Common.Common.Enum_SituationID.One)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnLanguage);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }
            else
            {
                if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Material_Management), Convert.ToInt16(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectCompanyStockTransfer)), Convert.ToInt32(ViewState["DirectStockTransferID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt16(BL_Common.Common.Enum_SituationID.None)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnLanguage);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }
            Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectCompanyStockTransfer)] = SQL_MyDataSet_MultiLanguage_Information;

            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet(DataSet Sql_MyDataSet, int varRowCounter)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                pvarDataSet_RowCounter = varRowCounter;

                ViewState["DirectStockTransferID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["DirectStockTransferID"].ToString();
                ViewState["ReferenceID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();

                cmbStatus.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["StatusID"].ToString();
                ViewState["StatusID"] = Convert.ToByte(cmbStatus.SelectedValue);

                hdfCompanyID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["CompanyID"].ToString();
                txtCompanyCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["CompanyCode"].ToString();
                txtCompany.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["Company"].ToString();
                hdfLocalCurrencyID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["CurrencyID"].ToString();
                txtTransactionNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["TransactionNumber"].ToString();
                dtpTransactionDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["TransactionDate"]);
                //Set_Calendar_Property(dtpTransactionDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["TransactionDate"]));

                txtReferenceEntryNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["ReferenceEntryNo"].ToString();
                dtpEntryDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["EntryDate"]);
                //Set_Calendar_Property(dtpEntryDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["EntryDate"]));

                cmbRefDocType.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["RefDocSoftwareSubComponentID"].ToString();
                hdfRefDocID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["RefDocID"].ToString();
                hdfRefDocReferanceID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["RefDocReferenceID"].ToString();
                txtRefDocNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["RefDocNo"].ToString();

                //if (txtRefDocNumber.Text != "")
                //{
                //    //GetTransactionDetails(txtRefDocNumber.Text, "R");
                //    Sql_MyDataSet = objWS_MaterialManagement.GetTransactionNoData(txtRefDocNumber.Text, "R");           
                //    ViewState["RequestStockDetails"] = Sql_MyDataSet.Tables[0];

                //}
                if (Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["RefDocDate"] == DBNull.Value)
                {
                    txtRefDocDate.SelectedDate = null;
                }
                else
                {
                    //txtRefDocDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["RefDocDate"]).ToShortDateString());
                    txtRefDocDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[0].Rows[0]["RefDocDate"]);
                }
                //<<rupesh
                dtpOperationalDate_Top.Value = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["Transactiondate"]).ToString();
                dtpOperationalDate.Value = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["Transactiondate"]).ToString();
                //>>
                ReferenceDocType_Change();
                ViewState["RefDocType"] = cmbRefDocType.SelectedValue;
                ViewState["RefDocNumber"] = txtRefDocNumber.Text;

                hdfReceivingOUID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["ReceivingOrganizationUnitID"].ToString();
                txtReceivingOUCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["ReceivingOrganizationUnitCode"].ToString();
                txtReceivingOU.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["ReceivingOrganizationUnit"].ToString();

                hdfReceivingWHID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["ReceivingWarehouseID"].ToString();
                txtReceivingWHCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["ReceivingWarehouseCode"].ToString();
                txtReceivingWHDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["ReceivingWarehouse"].ToString();

                hdfShippingOUID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["ShippingOrganizationUnitID"].ToString();
                txtShippingOUCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["ShippingOrganizationUnitCode"].ToString();
                txtShippingOUDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["ShippingOrganizationUnit"].ToString();

                hdfShippingWHID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["ShippingWarehouseID"].ToString();
                txtShippingWHCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["ShippingWarehouseCode"].ToString();
                txtShippingWHDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["ShippingWarehouse"].ToString();


                //if (hdfShippingOUID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                //{
                //    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectOUStockTransfer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value), 0, 0, 0, true, true);
                //}
                //else
                //{
                //    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.WM_TDirectWarehouseStockTransfer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, 0, 0, Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value), 0, true, true);
                //}

                //if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                //{
                //    txtNumberingSystem.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                //    Set_Numbering_System_ViewState();
                //}
                //else
                //{
                //    cmbNumberingType.Items.Clear();
                //    txtNumberingSystem.Text = "";
                //}
                if (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) != 0 && Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value) != 0)
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectOUStockTransfer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value), 0, 0, 0, true, true);
                    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        txtNumberingSystem.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                    }
                    Set_Numbering_System_ViewState();
                }
                else if (Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value) != 0)
                {
                    //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.WM_TDirectWarehouseStockTransfer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value), 0, true, true);
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.WM_TDirectWarehouseStockTransfer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value), 0, true, true);
                    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        txtNumberingSystem.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                    }
                    Set_Numbering_System_ViewState();
                }
                else
                {
                    cmbNumberingType.Items.Clear();
                    txtNumberingSystem.Text = "";
                    ViewState["AutomaticNumberingSystem"] = false;
                    lblTransactionNumber.Font.Bold = true;
                    lblTransactionNumber.Font.Italic = true;
                    rqfvTransactionnumber.Enabled = true;
                }

                cmbNumberingType.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["NumberingsystemID"].ToString();
                txtNumberingSystem.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["Numberingsystem"].ToString();
                cmbNumberingType.Enabled = false;

                ViewState["CompanyCode"] = txtCompanyCode.Text;
                ViewState["ShippingOUCode"] = txtShippingOUCode.Text;
                ViewState["ShippingWHCode"] = txtShippingWHCode.Text;
                ViewState["ReceivingOUCode"] = txtReceivingOUCode.Text;
                ViewState["ReceivingWHCode"] = txtReceivingWHCode.Text;
                ViewState["RecordToBeDeleted"] = false;
                ViewState["ProperReference_GetDetail"] = true;

                ReferenceDocType_Change();
                Sett_RefDocRelatedControls();
                Set_ShippingControls();
                Set_ReceivingControls();
                Set_Control_Status_Wise();
                if (Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value) != 0)
                {
                    lblShippingOUCode.Font.Bold = true;
                    lblShippingWHCode.Font.Bold = false;
                    rqfvShippingOUCode.Enabled = true;
                }
                else
                {
                    lblShippingOUCode.Font.Bold = false;
                    lblShippingWHCode.Font.Bold = true;
                    rqfvShippingOUCode.Enabled = false;
                }

                if (Convert.ToInt32(hdfReceivingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOUID.Value) != 0)
                {
                    lblReceivingOUCode.Font.Bold = true;
                    lblReceivingWHCode.Font.Bold = false;
                    rqfvReceivingOUCode.Enabled = true;
                }
                else
                {
                    lblReceivingOUCode.Font.Bold = false;
                    lblReceivingWHCode.Font.Bold = true;
                    rqfvReceivingOUCode.Enabled = false;
                }

                hdfGroupTCDID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["GroupTCDID"].ToString();
                txtGroupTCDCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["GroupTCDCode"].ToString();
                txtGroupTCDDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["GroupTCD"].ToString();

                txtReversalNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["ReversalTransactionNumber"].ToString();

                if ((Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"]) == DBNull.Value)
                {
                    dtpReversalDate.SelectedDate = null;
                    //Set_Calendar_Property(dtpReversalDate, objLogin_Information.ServerDate);
                }
                else
                {
                    dtpReversalDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"]);
                    //Set_Calendar_Property(dtpReversalDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"]));
                }

                txtRemark.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["Remark"].ToString();
                txtReversalRemark.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["ReversalRemark"].ToString();

                ViewState["Set_Edit_Delete_Column"] = true;
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["DirectStockTransferID"]), Convert.ToInt32(ViewState["ReferenceID"]), false, false, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectCompanyStockTransfer)] = null;
                Session[BL_Common.Common.Const_Common_StockTransfer_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectCompanyStockTransfer) + Convert.ToByte(BL_Common.Common.Auto_Common_movementtype.Outward)] = null;

                Reversal_Information_Related();

                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());
                lblAuthorizedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["AuthorizedBy"].ToString();
                lblAuthorizationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["AuthorizationDate"].ToString());
                lblReversedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["ReversedBy"].ToString();
                lblReversedDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["ReversedDate"].ToString());
                //txtReceivingOUCode.ReadOnly = true;
                //imgbtnReceivingOUCode.Enabled = false;
                //txtReceivingWHCode.ReadOnly = true;
                //imgbtnReceivingWHCode.Enabled = false;

                //if (Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value) != 0)
                //{
                //    txtShippingOUCode.ReadOnly = false;
                //    imgbtnShippingOUCode.Enabled = true;

                //    txtShippingWHCode.ReadOnly = true;
                //    imgbtnShippingWHCode.Enabled = false;
                //}
                //else if (Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value) != 0)
                //{
                //    txtShippingOUCode.ReadOnly = true;
                //    imgbtnShippingOUCode.Enabled = false;

                //    txtShippingWHCode.ReadOnly = false;
                //    imgbtnShippingWHCode.Enabled = true;
                //}

                //if (cmbStatus.SelectedValue != Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh).ToString())
                //{
                //    txtRefDocNumber.ReadOnly = true;
                //    imgbtnRefDocNumber.Enabled = false;
                //    cmbRefDocType.Enabled = false;
                //    btnGetDetail.Enabled = false;

                //    txtShippingOUCode.ReadOnly = true;
                //    imgbtnShippingOUCode.Enabled = false;

                //    txtShippingWHCode.ReadOnly = true;
                //    imgbtnShippingWHCode.Enabled = false;
                //}

                if (Convert.ToByte(cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.Authorize)
                {
                    lnkbtnPrintBarcode.Enabled = true;
                    lnkbtnPrintBarcode_Top.Enabled = true;
                    btnPrint_Top.Visible = true;
                    btnPrint.Visible = true;
                    btnPrint_Top.Enabled = true;
                    btnPrint.Enabled = true;
                    lnkbtnPrintNewBarcode.Enabled = true;
                    lnkbtnPrintNewBarcode_Top.Enabled = true;
                }
                else
                {
                    lnkbtnPrintBarcode.Enabled = false;
                    lnkbtnPrintBarcode_Top.Enabled = false;
                    btnPrint_Top.Visible = false;
                    btnPrint.Visible = false;
                    btnPrint_Top.Enabled = false;
                    btnPrint.Enabled = false;
                    lnkbtnPrintNewBarcode.Enabled = false;
                    lnkbtnPrintNewBarcode_Top.Enabled = false;
                }

                SetGridControls();
                ActivateRelatedButtons();
                txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows.Count.ToString());
                txtRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows.Count.ToString());

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionNumber);

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                throw ex;
            }
            finally
            {
                Sql_MyDataSet = null;
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varDirectStockTransferID, int varReferenceID, bool varFromPageLoad, bool varFromGetDetail, byte varSituationID)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdItemInformation);
                    ViewState["MM_TDirectStockTransfer_Detail"] = SQL_MyDataSet_Detail_Information;
                    ViewState["MM_TDirectStockTransfer_Detail_Original"] = (ViewState["MM_TDirectStockTransfer_Detail"] as DataSet).Copy();
                }
                else if (varFromPageLoad == false && varDirectStockTransferID == 0 && varFromGetDetail == false)
                {
                    (ViewState["MM_TDirectStockTransfer_Detail"] as DataSet).Tables[0].Rows.Clear();
                    ViewState["MM_TDirectStockTransfer_Detail_Original"] = (ViewState["MM_TDirectStockTransfer_Detail"] as DataSet).Copy();
                }
                else
                {
                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                    SQL_MyDataSet_Detail_Information = objWS_MaterialManagement.MM_TDirectStockTransfer_Search_Detail_Information(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectCompanyStockTransfer), 0, varReferenceID, varDirectStockTransferID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfReceivingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOUID.Value), Convert.ToInt32(hdfReceivingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWHID.Value), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value), Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value), Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue), Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value), Convert.ToInt32(hdfRefDocReferanceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferanceID.Value), varSituationID);

                    ViewState["MM_TDirectStockTransfer_Detail"] = SQL_MyDataSet_Detail_Information;
                    ViewState["MM_TDirectStockTransfer_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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
                //objWS_MaterialManagement.Dispose();
            }
            return returnVal;
        }

        #endregion

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet(int varDirectStockTransferID, int varReferenceID, bool varFromPageLoad, bool varFromGetDetail, byte varSituationID)
        {
            try
            {
                if (Search_Detail_Information(varDirectStockTransferID, varReferenceID, varFromPageLoad, varFromGetDetail, varSituationID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    BL_Common.Grid_Common_Function.Clear_Grid(grdItemInformation);
                    grdItemInformation.DataSource = (DataSet)ViewState["MM_TDirectStockTransfer_Detail"];
                    BL_Common.Grid_Common_Function.Set_Serial_Number((ViewState["MM_TDirectStockTransfer_Detail"] as DataSet).Tables[0], pconst_grdItemInformation_Edit, pconst_grdItemInformation_Delete, pconst_grdItemInformation_SerialNo);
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

        #region Update_Into_DataSet

        protected bool Update_Into_DataSet()
        {
            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (DataSet)ViewState["MM_TDirectStockTransfer_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["NumberingsystemID"] = Convert.ToInt32(cmbNumberingType.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["NumberingsystemCode"] = cmbNumberingType.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["Numberingsystem"] = txtNumberingSystem.Text;
                if ((bool)ViewState["AutomaticNumberingSystem"] == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["Transactionnumber"] = txtTransactionNumber.Text;
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["TransactionDate"] = dtpTransactionDate.SelectedDate;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["ReferenceEntryNo"] = txtReferenceEntryNumber.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["EntryDate"] = dtpEntryDate.SelectedDate;

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["RefDocSoftwareSubComponentID"] = Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["RefDocID"] = Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["RefDocReferenceID"] = Convert.ToInt32(hdfRefDocReferanceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferanceID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["RefDocNo"] = txtRefDocNumber.Text.Trim();
                if (txtRefDocDate.SelectedDate == null)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["RefDocDate"] = DBNull.Value;
                }
                else
                {
                    //*** Screen wise changes
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["RefDocDate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtRefDocDate.SelectedDate.ToString());
                }

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["ReceivingOrganizationUnitID"] = hdfReceivingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOUID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["ReceivingOrganizationUnitCode"] = txtReceivingOUCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["ReceivingOrganizationUnit"] = txtReceivingOU.Text;

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["ReceivingWarehouseID"] = hdfReceivingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWHID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["ReceivingWarehouseCode"] = txtReceivingWHCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["ReceivingWarehouse"] = txtReceivingWHDescription.Text;

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["ShippingOrganizationUnitID"] = hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["ShippingOrganizationUnitCode"] = txtShippingOUCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["ShippingOrganizationUnit"] = txtShippingOUDescription.Text;

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["ShippingWarehouseID"] = hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["ShippingWarehouseCode"] = txtShippingWHCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["ShippingWarehouse"] = txtShippingWHDescription.Text;

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["ReversalTransactionNumber"] = txtReversalNumber.Text.Trim();
                if (dtpReversalDate.SelectedDate == null)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"] = dtpReversalDate.SelectedDate;
                }

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["GroupTCDID"] = hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["GroupTCDCode"] = txtGroupTCDCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["GroupTCD"] = txtGroupTCDDescription.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemark.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[pvarDataSet_RowCounter]["ReversalRemark"] = txtReversalRemark.Text.Trim();
                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                ViewState["MM_TDirectStockTransfer_DataSet"] = Sql_MyDataSet;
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
                lnkbtnPrintBarcode.Enabled = false;
                lnkbtnPrintBarcode_Top.Enabled = false;
                if (objLogin_Information.LoginRoleTypeID == (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Company_User)
                {
                    hdfShippingOUID.Value = "";
                    txtShippingOUCode.Text = "";
                    txtShippingOUDescription.Text = "";
                    hdfOUCalendarStartingDate.Value = "";

                    hdfShippingWHID.Value = "";
                    txtShippingWHCode.Text = "";
                    txtShippingWHDescription.Text = "";
                    hdfShippingWHStockIsManagedInSubDivision.Value = "";
                    hdfWarehouseCalendarStartingDate.Value = "";

                    cmbNumberingType.Items.Clear();

                    rqfvShippingOUCode.Enabled = true;

                    lblShippingOUCode.Font.Bold = false;
                    lblShippingWHCode.Font.Bold = false;

                    txtShippingOUCode.ReadOnly = false;
                    imgbtnShippingOUCode.Enabled = true;

                    txtShippingWHCode.ReadOnly = false;
                    imgbtnShippingWHCode.Enabled = true;
                }

                if (objLogin_Information.LoginRoleTypeID == (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User)
                {
                    hdfShippingWHID.Value = "";
                    txtShippingWHCode.Text = "";
                    txtShippingWHDescription.Text = "";
                    hdfShippingWHStockIsManagedInSubDivision.Value = "";
                    hdfWarehouseCalendarStartingDate.Value = "";

                    rqfvShippingOUCode.Enabled = true;

                    lblShippingOUCode.Font.Bold = true;
                    lblShippingWHCode.Font.Bold = false;
                }

                if (objLogin_Information.LoginRoleTypeID == (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Warehouse_User)
                {
                    hdfCompanyID.Value = "";
                    txtCompanyCode.Text = "";
                    txtCompany.Text = "";

                    txtCompanyCode.ReadOnly = false;
                    imgbtnCompanyCode.Enabled = true;

                    hdfShippingOUID.Value = "";
                    txtShippingOUCode.Text = "";
                    txtShippingOUDescription.Text = "";
                    hdfOUCalendarStartingDate.Value = "";

                    rqfvShippingOUCode.Enabled = false;

                    lblShippingOUCode.Font.Bold = false;
                    lblShippingWHCode.Font.Bold = true;
                }

                cmbNumberingType.Enabled = true;
                cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtNumberingSystem.Text = "";

                cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                hdfReceivingOUID.Value = "";
                txtReceivingOUCode.Text = "";
                txtReceivingOU.Text = "";

                hdfReceivingWHID.Value = "";
                txtReceivingWHCode.Text = "";
                txtReceivingWHDescription.Text = "";
                hdfReceivingWHStockIsManagedInSubDivision.Value = "";

                rqfvReceivingOUCode.Enabled = true;

                txtReceivingOUCode.ReadOnly = false;
                imgbtnReceivingOUCode.Enabled = true;

                txtReceivingWHCode.ReadOnly = false;
                imgbtnReceivingWHCode.Enabled = true;

                hdfTransactionNumber.Value = "";
                txtTransactionNumber.Text = "";
                dtpTransactionDate.SelectedDate = null;

                lblTransactionNumber.Font.Bold = true;
                lblTransactionNumber.Font.Italic = true;

                ViewState["AutomaticNumberingSystem"] = false;

                lblReceivingOUCode.Font.Bold = false;
                lblReceivingWHCode.Font.Bold = false;

                txtReferenceEntryNumber.Text = "";
                dtpEntryDate.SelectedDate = null;

                cmbRefDocType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                hdfGroupTCDID.Value = "";
                txtGroupTCDCode.Text = "";
                txtGroupTCDDescription.Text = "";

                txtRemark.Text = "";

                cmbRefDocType.Enabled = true;
                btnGetDetail.Enabled = true;

                ViewState["DirectStockTransferID"] = 0;
                ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;
                ViewState["StatusID"] = 0;
                ViewState["Set_Edit_Delete_Column"] = true;

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                ViewState["ProperReference_GetDetail"] = true;
                ActivateRelatedButtons();

                ViewState["RecordToBeDeleted"] = false;
                ViewState["CompanyCode"] = "";
                ViewState["ShippingOUCode"] = "";
                ViewState["ShippingWHCode"] = "";
                ViewState["ReceivingOUCode"] = "";
                ViewState["ReceivingWHCode"] = "";
                Session["MM_TDirectStockTransfer_DataSet_DataAdapter"] = null;
                ViewState["MM_TDirectStockTransfer_DataSet"] = null;

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";
                lblAuthorizedBy.Text = "";
                lblAuthorizationDate.Text = "";
                lblReversedBy.Text = "";
                lblReversedDate.Text = "";

                lblRecord.Text = "";
                txtRecord.Text = "";
                lblRecord_Top.Text = "";
                txtRecord_Top.Text = "";
                ReferenceDocType_Change();


                dtpReversalDate.SelectedDate = null;
                txtReversalNumber.Text = "";
                txtReversalRemark.Text = "";
                Reversal_Information_Related();
                btnPrint_Top.Visible = false;
                btnPrint.Visible = false;
                btnPrint_Top.Enabled = false;
                btnPrint.Enabled = false;

                //Set_Calendar_Property(dtpTransactionDate, objLogin_Information.ServerDate);
                //Set_Calendar_Property(dtpEntryDate, objLogin_Information.ServerDate);
                //Set_Calendar_Property(dtpReversalDate, objLogin_Information.ServerDate);

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    //Set_Value_As_Login();
                    Set_Default_Value_In_Controls(true);
                }

                if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User))
                {
                    if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectOUStockTransfer))
                    {
                        txtShippingWHCode.ReadOnly = true;
                        imgbtnShippingWHCode.Enabled = false;
                    }
                    else if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WM_TDirectWarehouseStockTransfer))
                    {
                        txtShippingOUCode.ReadOnly = true;
                        imgbtnShippingOUCode.Enabled = false;
                    }
                }
                ViewState["RefDocType"] = cmbRefDocType.SelectedValue;
                ViewState["RefDocNumber"] = txtRefDocNumber.Text;

                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["DirectStockTransferID"]), Convert.ToInt32(ViewState["ReferenceID"]), false, false, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpTransactionDate);
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectCompanyStockTransfer)] = null;
                //srinivas
                lnkbtnViewErrorDetails.Visible = false;
                grdItemInformation.MasterTableView.GetColumn("Edit").Display = true;//srinivas
                GridItem cmdItem = grdItemInformation.MasterTableView.GetItems(GridItemType.CommandItem)[0];//srinivas
                cmdItem.Visible = true;//srinivas

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Fill_Combo

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbInvoice, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice), objLogin_Information.LoginLanguageID, false);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbInvoice_Top, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice), objLogin_Information.LoginLanguageID, false);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectCompanyStockTransfer, objLogin_Information.LoginLanguageID, true);
            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbRefDocType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_RefDocType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectCompanyStockTransfer, BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectCompanyStockTransfer, objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbRefDocType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_RefDocType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_OrganizationUnit, BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_OrganizationUnit, objLogin_Information.LoginLanguageID, true);
        }

        protected void dsItemType_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsItemType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_Itemtype);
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
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsStockStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stockstatus);
        }

        #endregion

        //protected void Set_MultiLanguage_Attribute()
        //{
        //    btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectCompanyStockTransfer) + ",'" + ViewState["DirectStockTransferID"].ToString() + "','" + ViewState["ReferenceID"].ToString() + "',0,true,0)");
        //}

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            byte varSituationID = Convert.ToByte(BL_Common.Common.Enum_SituationID.None);
            if (Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse))
            {
                varSituationID = Convert.ToByte(BL_Common.Common.Enum_SituationID.One);
            }
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Material_Management) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectCompanyStockTransfer) + ",'" + ViewState["DirectStockTransferID"].ToString() + "','" + ViewState["ReferenceID"].ToString() + "',0,true," + varSituationID + ")", true);
        }


        #region Set_Component_Search_Attribute

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectCompanyStockTransfer, txtTransactionNumber, txtTransactionNumber.ID, imgbtnTransactionNumber.ID, "", 0, "");

            if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectOUStockTransfer))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "True", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtReversalNumber, txtReversalNumber.ID, imgbtnReversalNumber.ID, "", 0, "", Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.OU_TDirectStockTransfer_Reversal));
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtReceivingOUCode, txtReceivingOUCode.ID, imgbtnReceivingOUCode.ID, "", 0, "");

            }
            else if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WM_TDirectWarehouseStockTransfer))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "True", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtReversalNumber, txtReversalNumber.ID, imgbtnReversalNumber.ID, "", 0, "", Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WH_DirectStockTransfer_Reversal));
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_Without_UserAccess, txtReceivingOUCode, txtReceivingOUCode.ID, imgbtnReceivingOUCode.ID, "", 0, "");
            }



            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtCompanyCode, txtCompanyCode.ID, imgbtnCompanyCode.ID, "", 0, "");

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtShippingOUCode, txtShippingOUCode.ID, imgbtnShippingOUCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, txtReceivingWHCode, txtReceivingWHCode.ID, imgbtnReceivingWHCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, txtShippingWHCode, txtShippingWHCode.ID, imgbtnShippingWHCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtGroupTCDCode, txtGroupTCDCode.ID, imgbtnGroupTCD.ID, "", 0, "");

            // By Vikram
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtNumberingSystem, txtNumberingSystem.ID, "NOBUTTON", "", 0, "", Convert.ToInt16(Request.QueryString["SSCID"]));

        }
        #endregion

        #region ImageButtton_Clicked_Events

        protected void imgbtnTransactionNumber_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtTransactionNumber_TextChange(sender, e);
        }

        protected void imgbtnReceivingOUCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtReceivingOUCode_TextChanged(sender, e);
        }

        protected void imgbtnShippingOUCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtShippingOUCode_TextChanged(sender, e);
        }

        protected void imgbtnReceivingWHCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtReceivingWHCode_TextChanged(sender, e);
        }

        protected void imgbtnShippingWHCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtShippingWHCode_TextChanged(sender, e);
        }

        protected void imgbtnGroupTCD_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtGroupTCDCode_TextChanged(sender, e);
        }

        protected void imgbtnRefDocNumber_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtRefDocNumber_TextChanged(sender, e);
        }

        protected void imgbtnReversalNumber_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtReversalNumber_TextChanged(sender, e);
        }

        #endregion

        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbRefDocType.SelectedValue == "0")
                {
                    ajxmngr.Alert("Please select reference doc type");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                    return;
                }
                if ((txtRefDocNumber.Text == "") || (txtRefDocNumber.Text == null))
                {
                    ajxmngr.Alert("Please enter document no.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumber);
                    return;
                }
                //Get_RefDocRelatedData();
                //if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectOUStockTransfer))
                //{
                //    txtShippingWHCode.ReadOnly = true;
                //    imgbtnShippingWHCode.Enabled = false;
                //}
                //else if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WM_TDirectWarehouseStockTransfer))
                //{
                //    txtShippingOUCode.ReadOnly = true;
                //    imgbtnShippingOUCode.Enabled = false;
                //}
                //Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["DirectStockTransferID"]), Convert.ToInt32(ViewState["ReferenceID"]), false, true, Convert.ToByte(BL_Common.Common.Enum_SituationID.One));
                //ViewState["Set_Edit_Delete_Column"] = true;
                //ViewState["ProperReference_GetDetail"] = true;
                //SetGridControls();
                var GetDetailsType = "R";
                GetTransactionDetails(txtRefDocNumber.Text);
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
            }
        }


        #region Cancel_Record

        protected void Cancel_Record()
        {
            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectCompanyStockTransfer, Convert.ToInt32(ViewState["DirectStockTransferID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled), 0, false, 0, null, null) == 0)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelSuccessful]["Description"].ToString();
                ViewState["StatusID"] = cmbStatus.SelectedValue;
                Set_Operation_Button();
            }
            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelFail]["Description"].ToString());
            }
        }

        #endregion

        #region Insert_Record

        private int Insert_Record(bool varFromAuthorized, out int varDirectStockTransferID, out int varDirectStockTransferReferenceID)
        {
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            string varTransactionnumberout = "";
            varDirectStockTransferID = 0;
            varDirectStockTransferReferenceID = 0;

            int varError_Number = 0;
            try
            {
                //DataSet ds = (Session[BL_Common.Common.Const_Common_StockTransfer_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectCompanyStockTransfer) + Convert.ToByte(BL_Common.Common.Auto_Common_movementtype.Outward)] as DataSet);
                ////*** Screen wise changes for parameters
                varError_Number = objWS_MaterialManagement.MM_TDirectStockTransfer_Insert(
                            Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                            Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue),
                            txtTransactionNumber.Text.Trim(),
                            Convert.ToDateTime(dtpTransactionDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpTransactionDate.SelectedDate)),
                            txtReferenceEntryNumber.Text.Trim(),
                            txtReversalNumber.Text.Trim(), objLogin_Information.NullDate,
                            Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpEntryDate.SelectedDate)),
                            Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value),
                            Convert.ToInt32(hdfReceivingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOUID.Value),
                            Convert.ToInt32(hdfReceivingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWHID.Value),
                            Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value),
                            Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value),
                            Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue),
                            Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value),
                            Convert.ToInt32(hdfRefDocReferanceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferanceID.Value),
                            Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value),
                            txtRemark.Text.Trim(), "",
                            (bool)ViewState["AutomaticNumberingSystem"], (ViewState["MM_TDirectStockTransfer_Detail"] as DataSet),
                            ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectCompanyStockTransfer)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectCompanyStockTransfer)] as DataSet).Copy()),
                         varFromAuthorized, out varTransactionnumberout, out varDirectStockTransferID, out varDirectStockTransferReferenceID);

                //$$$ If insert into database is sucessful
                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    ViewState["FromAuthorized"] = varFromAuthorized;
                    ViewState["StockTransferTransactionNumber"] = varTransactionnumberout;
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
                objWS_MaterialManagement.Dispose();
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

            int varError_Number = 0;
            try
            {

                varError_Number = objWS_MaterialManagement.MM_TDirectStockTransfer_Update(
                        Convert.ToInt32(ViewState["DirectStockTransferID"]), Convert.ToInt32(ViewState["ReferenceID"]),
                        txtTransactionNumber.Text.Trim(),
                        Convert.ToDateTime(dtpTransactionDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpTransactionDate.SelectedDate)),
                        txtReferenceEntryNumber.Text.Trim(),
                        Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpEntryDate.SelectedDate)), Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue),
                        Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value),
                        Convert.ToInt32(hdfRefDocReferanceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferanceID.Value),
                        Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value),
                        Convert.ToInt32(hdfReceivingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOUID.Value),
                        Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value),
                        Convert.ToInt32(hdfReceivingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWHID.Value),
                        txtRemark.Text.Trim(),
                        (bool)ViewState["AutomaticNumberingSystem"], Convert.ToBoolean(ViewState["RecordToBeDeleted"]), (ViewState["MM_TDirectStockTransfer_Detail"] as DataSet),
                        ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectCompanyStockTransfer)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectCompanyStockTransfer)] as DataSet).Copy()), varFromAuthorized);

                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                        Set_Operation_Button();
                    }
                    ////$$$ If insert into dataset is sucessful
                    if (Update_Into_DataSet())
                    {
                        // //$$$ If update suceesful then search for detail information again.
                        Set_Control_Value_From_DataSet((ViewState["MM_TDirectStockTransfer_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
                        // Grid New Code
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();

                    }
                    //  //$$$ If update into dataset is not sucessful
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
                    //  //$$$ If Unique Key Violation 
                    if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    }
                    //  //$$$ If Other than Unique Key Violation 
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
            finally
            {
                objWS_MaterialManagement.Dispose();
            }
            return varError_Number;
        }
        #endregion


        #region SetLoginOrgUnitWarehouseDetail

        protected void SetLoginOrgUnitWarehouseDetail(bool varSearchNumberingSystem)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User))
            {
                txtCompanyCode.Text = objLogin_Information.LoginCompanyCode;
                txtCompany.Text = objLogin_Information.LoginCompany;
                hdfCompanyID.Value = objLogin_Information.LoginCompanyID.ToString();

                txtCompanyCode.ReadOnly = true;
                imgbtnCompanyCode.Enabled = false;

                if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectOUStockTransfer))
                {
                    txtShippingWHCode.ReadOnly = true;
                    imgbtnShippingWHCode.Enabled = false;

                    txtShippingWHCode.TabIndex = -1;
                }
                else if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WM_TDirectWarehouseStockTransfer))
                {
                    txtShippingOUCode.ReadOnly = true;
                    imgbtnShippingOUCode.Enabled = false;

                    txtShippingOUCode.TabIndex = -1;
                }

                //if (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) != 0)
                //{
                //    if (varSearchNumberingSystem == true)
                //    {
                //        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value), 0, 0, 0, 0, true, true);
                //        if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                //        {
                //            txtNumberingSystem.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                //            Set_Numbering_System_ViewState();
                //        }
                //        else
                //        {
                //            cmbNumberingType.Items.Clear();
                //            txtNumberingSystem.Text = "";
                //        }
                //    }
                //}

                //Set_Focus_To_Next_Control(txtCompanyCode);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpTransactionDate);
            }
            else if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                txtCompanyCode.Text = objLogin_Information.LoginCompanyCode;
                txtCompany.Text = objLogin_Information.LoginCompany;
                hdfCompanyID.Value = objLogin_Information.LoginCompanyID.ToString();

                txtShippingOUCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                txtShippingOUDescription.Text = objLogin_Information.LoginOrganizationUnit;
                hdfShippingOUID.Value = objLogin_Information.LoginOrganizationUnitID.ToString();
                hdfOUCalendarStartingDate.Value = objLogin_Information.LoginOUCalenderStartingDate.ToString();

                txtCompanyCode.ReadOnly = true;
                imgbtnCompanyCode.Enabled = false;

                txtShippingOUCode.ReadOnly = true;
                imgbtnShippingOUCode.Enabled = false;

                txtShippingWHCode.ReadOnly = true;
                imgbtnShippingWHCode.Enabled = false;
                //$$$$rqfvWarehouseCode.Enabled = false;

                if (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) != 0)
                {
                    if (varSearchNumberingSystem == true)
                    {
                        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectOUStockTransfer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value), 0, 0, 0, true, true);
                        if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                        {
                            txtNumberingSystem.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                            Set_Numbering_System_ViewState();
                        }
                        else
                        {
                            cmbNumberingType.Items.Clear();
                            txtNumberingSystem.Text = "";
                        }
                    }
                    //DataRow My_DataRow;
                    if (Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value) != 0)
                    {
                        hdfShippingWHID.Value = "";
                        txtShippingWHCode.Text = "";
                        txtShippingWHDescription.Text = "";
                        hdfWarehouseCalendarStartingDate.Value = "";
                        hdfShippingWHStockIsManagedInSubDivision.Value = "";
                        ViewState["SockIsManagedInSubDivision"] = false;
                        txtShippingWHCode.ReadOnly = true;
                        imgbtnShippingWHCode.Enabled = false;
                        //$$$$rqfvWarehouseCode.Enabled = false;
                        BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtShippingWHCode.ID, txtShippingOUCode.ID, true);

                    }
                    SetGridControls();
                    BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, grdItemInformation.ID, txtShippingOUCode.ID, true);


                }
                Set_Focus_To_Next_Control(txtShippingOUCode);
            }
            else if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Warehouse_User))
            {
                //txtShippingWHCode.Text = objLogin_Information.LoginWarehouseCode;
                //txtShippingWHDescription.Text = objLogin_Information.LoginWarehouse;
                //hdfShippingWHID.Value = objLogin_Information.LoginWarehouseID.ToString();
                //hdfWarehouseCalendarStartingDate.Value = objLogin_Information.LoginWHCalenderStartingDate.ToString();
                //hdfShippingWHStockIsManagedInSubDivision.Value = objLogin_Information.LoginWareHouseStockManagedInStorageSection.ToString();
                ViewState["SockIsManagedInSubDivision"] = hdfShippingWHStockIsManagedInSubDivision.Value;
                txtShippingOUCode.ReadOnly = true;
                imgbtnShippingOUCode.Enabled = false;
                //$$$$rqfvOrganizationUnitCode.Enabled = false;
                if (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) != 0)
                {
                    if (varSearchNumberingSystem == true)
                    {

                        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.WM_TDirectWarehouseStockTransfer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value), 0, true, true);

                        if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                        {
                            txtNumberingSystem.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                            Set_Numbering_System_ViewState();
                        }
                        else
                        {
                            cmbNumberingType.Items.Clear();
                            txtNumberingSystem.Text = "";
                        }

                    }
                }
                txtShippingWHCode.ReadOnly = true;
                imgbtnShippingWHCode.Enabled = false;

                Set_Focus_To_Next_Control(txtCompanyCode);
            }
            //else if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Sales_Organization_User))
            //{
            //    hdfSalesOrganizationID.Value = objLogin_Information.LoginSalesOrganizationID.ToString();
            //    txtSalesOrganizationCode.Text = objLogin_Information.LoginSalesOrganizationCode;
            //    txtSalesOrganization.Text = objLogin_Information.LoginSalesOrganization;

            //    DataRow My_DataRow;
            //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, true, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, txtSalesOrganizationCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSalesOrganizationCode.ID, out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfReceivingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOUID.Value), 0, txtSalesOrganizationCode.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);
            //    hdfDistributionChannelID.Value = My_DataRow["DistributionChannelID"].ToString();
            //    txtDistributionChannelCode.Text = My_DataRow["DistributionChannelCode"].ToString();
            //    txtDistributionChannel.Text = My_DataRow["DistributionChannel"].ToString();

            //    txtSalesOrganizationCode.ReadOnly = false;
            //    imgbtnSalesOrganization.Enabled = false;
            //}
            else
            {
                txtCompanyCode.Text = "";
                txtCompany.Text = "";
                hdfCompanyID.Value = "";

                txtShippingOUCode.Text = "";
                txtShippingOUDescription.Text = "";
                hdfShippingOUID.Value = "";
                hdfOUCalendarStartingDate.Value = "";

                txtShippingWHCode.Text = "";
                txtShippingWHDescription.Text = "";
                hdfShippingWHID.Value = "";
                hdfWarehouseCalendarStartingDate.Value = "";
                hdfShippingWHStockIsManagedInSubDivision.Value = "";
                ViewState["SockIsManagedInSubDivision"] = false;
                txtCompanyCode.ReadOnly = false;
                imgbtnCompanyCode.Enabled = true;
                txtShippingOUCode.ReadOnly = false;
                imgbtnShippingOUCode.Enabled = true;
                txtShippingWHCode.ReadOnly = false;
                imgbtnShippingWHCode.Enabled = true;

                cmbNumberingType.Items.Clear();
                txtNumberingSystem.Text = "";

                Set_Focus_To_Next_Control(txtCompanyCode);
            }
        }

        #endregion

        #region Set_Default_Value_In_Controls

        public void Set_Default_Value_In_Controls(bool varSearchNumberingSystem)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            dtpTransactionDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            dtpEntryDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
            //cmbRefDocType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectCompanyStockTransfer, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_softwaresubcomponent_refdoctype);

            //Set_Calendar_Property(dtpTransactionDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));
            //Set_Calendar_Property(dtpEntryDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));

            // cmbInvoice.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], (BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice), BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType);
            // cmbInvoice_Top.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], (BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice), BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType);

            SetLoginOrgUnitWarehouseDetail(varSearchNumberingSystem);
            Reversal_Information_Related();
            ReferenceDocType_Change();
        }

        #endregion

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Numbering_Type_Defined()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (cmbNumberingType.Items.Count == BL_Common.Common.Const_Numberingsystem_ItemCount)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumberingSystemNotExists]["Description"].ToString());
                if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShippingOUCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                }
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            else
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
        }

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        #region Set_Value_As_Login

        protected void Set_Value_As_Login()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                txtCompanyCode.Text = objLogin_Information.LoginCompanyCode;
                txtCompany.Text = objLogin_Information.LoginCompany;
                hdfCompanyID.Value = Convert.ToString(objLogin_Information.LoginCompanyID);

                txtCompanyCode.ReadOnly = true;
                imgbtnCompanyCode.Enabled = false;

                txtReceivingOUCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                txtReceivingOU.Text = objLogin_Information.LoginOrganizationUnit;
                hdfReceivingOUID.Value = Convert.ToString(objLogin_Information.LoginOrganizationUnitID);

                lblReceivingOUCode.Font.Bold = true;

                txtReceivingOUCode.ReadOnly = true;
                imgbtnReceivingOUCode.Enabled = false;

                txtReceivingWHCode.ReadOnly = true;
                imgbtnReceivingWHCode.Enabled = false;

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectCompanyStockTransfer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, 0, 0, true, true);

                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    cmbNumberingType.SelectedIndex = 0;
                    txtNumberingSystem.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                    Set_Numbering_System_ViewState();
                }
                else
                {
                    cmbNumberingType.Items.Clear();
                    txtNumberingSystem.Text = "";
                }
            }

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Warehouse_User))
            {
                //txtReceivingWHCode.Text = objLogin_Information.LoginWarehouseCode;
                //txtReceivingWHDescription.Text = objLogin_Information.LoginWarehouse;
                //hdfReceivingWHID.Value = Convert.ToString(objLogin_Information.LoginWarehouseID);

                txtReceivingWHCode.ReadOnly = true;
                imgbtnReceivingWHCode.Enabled = false;
                rqfvReceivingOUCode.Enabled = false;

                txtReceivingOUCode.ReadOnly = true;
                imgbtnReceivingOUCode.Enabled = false;

                lblReceivingWHCode.Font.Bold = true;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
            }

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User))
            {
                txtCompanyCode.Text = objLogin_Information.LoginCompanyCode;
                txtCompany.Text = objLogin_Information.LoginCompany;
                hdfCompanyID.Value = Convert.ToString(objLogin_Information.LoginCompanyID);

                txtCompanyCode.ReadOnly = true;
                imgbtnCompanyCode.Enabled = false;

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectCompanyStockTransfer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, 0, 0, 0, 0, true, true);

                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    cmbNumberingType.SelectedIndex = 0;
                    txtNumberingSystem.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                    Set_Numbering_System_ViewState();
                }
                else
                {
                    cmbNumberingType.Items.Clear();
                    txtNumberingSystem.Text = "";
                }
            }

            SetGridControls();
        }

        #endregion

        private void Set_ShippingControls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value) != 0)
            {
                hdfShippingWHID.Value = "";
                txtShippingWHCode.Text = "";
                txtShippingWHDescription.Text = "";
                hdfShippingWHStockIsManagedInSubDivision.Value = "";

                txtShippingWHCode.ReadOnly = true;
                imgbtnShippingWHCode.Enabled = false;

                if (txtRefDocNumber.Text != "")
                {
                    txtShippingOUCode.ReadOnly = true;
                    imgbtnShippingOUCode.Enabled = false;
                    lblShippingOUCode.Font.Bold = true;
                    lblShippingWHCode.Font.Bold = false;
                }
                else
                {
                    if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true)
                    {
                        txtShippingOUCode.ReadOnly = true;
                        imgbtnShippingOUCode.Enabled = false;
                    }
                    else
                    {
                        txtShippingOUCode.ReadOnly = false;
                        imgbtnShippingOUCode.Enabled = true;
                    }
                    lblShippingOUCode.Font.Bold = true;
                    lblShippingWHCode.Font.Bold = false;

                }
                // txtShippingOUCode.ReadOnly = false;
                //imgbtnShippingOUCode.Enabled = true;

                //lblShippingOUCode.Font.Bold = true;
                //lblShippingWHCode.Font.Bold = false;
            }
            else if (Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value) != 0)
            {
                hdfShippingOUID.Value = "";
                txtShippingOUCode.Text = "";
                txtShippingOUDescription.Text = "";

                txtShippingOUCode.ReadOnly = true;
                imgbtnShippingOUCode.Enabled = false;

                //txtShippingWHCode.ReadOnly = false;
                //imgbtnShippingWHCode.Enabled = true;

                //lblShippingOUCode.Font.Bold = false;
                //lblShippingWHCode.Font.Bold = true;

                //rqfvShippingOUCode.Enabled = false;

                if (txtRefDocNumber.Text != "")
                {
                    txtShippingWHCode.ReadOnly = true;
                    imgbtnShippingWHCode.Enabled = false;
                    lblShippingWHCode.Font.Bold = true;
                    lblShippingOUCode.Font.Bold = false;
                }
                else
                {
                    if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Warehouse_User))
                    {
                        if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true)
                        {
                            txtShippingWHCode.ReadOnly = true;
                            imgbtnShippingWHCode.Enabled = false;
                        }
                        else
                        {
                            txtShippingWHCode.ReadOnly = false;
                            imgbtnShippingWHCode.Enabled = true;
                        }
                        lblShippingOUCode.Font.Bold = false;
                        lblShippingWHCode.Font.Bold = true;
                    }
                    else
                    {
                        txtShippingWHCode.ReadOnly = true;
                        imgbtnShippingWHCode.Enabled = false;
                        lblShippingWHCode.Font.Bold = true;

                    }
                }
                rqfvShippingOUCode.Enabled = false;
            }
            else
            {
                hdfShippingWHID.Value = "";
                txtShippingWHCode.Text = "";
                txtShippingWHDescription.Text = "";
                hdfShippingWHStockIsManagedInSubDivision.Value = "";

                txtShippingWHCode.ReadOnly = false;
                imgbtnShippingWHCode.Enabled = true;

                hdfShippingOUID.Value = "";
                txtShippingOUCode.Text = "";
                txtShippingOUDescription.Text = "";

                txtShippingOUCode.ReadOnly = false;
                imgbtnShippingOUCode.Enabled = true;

                lblShippingOUCode.Font.Bold = false;
                lblShippingWHCode.Font.Bold = false;

                rqfvShippingOUCode.Enabled = true;
            }
            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User))
            {
                if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectOUStockTransfer))
                {
                    txtShippingWHCode.ReadOnly = true;
                    imgbtnShippingWHCode.Enabled = false;
                }
                else if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WM_TDirectWarehouseStockTransfer))
                {
                    txtShippingOUCode.ReadOnly = true;
                    imgbtnShippingOUCode.Enabled = false;
                }
            }
        }

        private void Set_ReceivingControls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToInt32(hdfReceivingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOUID.Value) != 0)
            {
                hdfReceivingWHID.Value = "";
                txtReceivingWHCode.Text = "";
                txtReceivingWHDescription.Text = "";
                hdfReceivingWHStockIsManagedInSubDivision.Value = "";

                txtReceivingWHCode.ReadOnly = true;
                imgbtnReceivingWHCode.Enabled = false;

                if (txtRefDocNumber.Text != "")
                {
                    txtReceivingOUCode.ReadOnly = true;
                    imgbtnReceivingOUCode.Enabled = false;
                    lblReceivingOUCode.Font.Bold = true;
                    lblReceivingWHCode.Font.Bold = false;
                }
                else
                {

                    txtReceivingOUCode.ReadOnly = false;
                    imgbtnReceivingOUCode.Enabled = true;
                    lblReceivingOUCode.Font.Bold = true;
                    lblReceivingWHCode.Font.Bold = false;
                }

                //if (objLogin_Information.LoginRoleTypeID != (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User)
                //{
                //    txtReceivingOUCode.ReadOnly = false;
                //    imgbtnReceivingOUCode.Enabled = true;
                //}
                //lblReceivingOUCode.Font.Bold = true;
                //lblReceivingWHCode.Font.Bold = false;

            }
            else if (Convert.ToInt32(hdfReceivingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWHID.Value) != 0)
            {
                hdfReceivingOUID.Value = "";
                txtReceivingOUCode.Text = "";
                txtReceivingOU.Text = "";

                txtReceivingOUCode.ReadOnly = true;
                imgbtnReceivingOUCode.Enabled = false;

                if (txtRefDocNumber.Text != "")
                {
                    if (objLogin_Information.LoginRoleTypeID != (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Warehouse_User)
                    {
                        txtReceivingWHCode.ReadOnly = true;
                        imgbtnReceivingWHCode.Enabled = false;
                    }
                    lblReceivingWHCode.Font.Bold = true;
                    lblReceivingOUCode.Font.Bold = false;
                }
                else
                {
                    if (objLogin_Information.LoginRoleTypeID != (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Warehouse_User)
                    {
                        txtReceivingWHCode.ReadOnly = false;
                        imgbtnReceivingWHCode.Enabled = true;
                    }
                    lblReceivingWHCode.Font.Bold = true;
                    lblReceivingOUCode.Font.Bold = false;
                }
                //if (objLogin_Information.LoginRoleTypeID != (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Warehouse_User)
                //{
                //    txtReceivingWHCode.ReadOnly = false;
                //    imgbtnReceivingWHCode.Enabled = true;
                //}
                //lblReceivingOUCode.Font.Bold = false;
                //lblReceivingWHCode.Font.Bold = true;

                rqfvReceivingOUCode.Enabled = false;
            }
            else
            {
                hdfReceivingWHID.Value = "";
                txtReceivingWHCode.Text = "";
                txtReceivingWHDescription.Text = "";
                hdfReceivingWHStockIsManagedInSubDivision.Value = "";

                txtReceivingWHCode.ReadOnly = false;
                imgbtnReceivingWHCode.Enabled = true;

                hdfReceivingOUID.Value = "";
                txtReceivingOUCode.Text = "";
                txtReceivingOU.Text = "";

                txtReceivingOUCode.ReadOnly = false;
                imgbtnReceivingOUCode.Enabled = true;

                lblReceivingOUCode.Font.Bold = false;
                lblReceivingWHCode.Font.Bold = false;

                rqfvReceivingOUCode.Enabled = true;
            }
        }

        private void SetGridControls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value) != 0)
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ShippingStorageLocationCode].HeaderStyle.Font.Bold = true;
                }
                else
                {
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ShippingStorageLocation].HeaderStyle.Font.Bold = true;
                }

                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ShippingStorageLocationID].UniqueName = pconst_grdItemInformation_ShippingStorageLocationID;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ShippingStorageLocationCode].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ShippingStorageLocation].Visible = true;

                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ShippingStorageSectionID].UniqueName = pconst_grdItemInformation_ShippingStorageSectionID.Remove(pconst_grdItemInformation_ShippingStorageSectionID.Length - 1);
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ShippingStorageSectionCode].Visible = false;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ShippingStorageSection].Visible = false;

                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ShippingStorageBinCode].Visible = false;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ShippingStorageBin].Visible = false;
            }
            else if (Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value) != 0)
            {
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ShippingStorageLocationID].UniqueName = pconst_grdItemInformation_ShippingStorageLocationID.Remove(pconst_grdItemInformation_ShippingStorageLocationID.Length - 1);
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ShippingStorageLocationCode].Visible = false;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ShippingStorageLocation].Visible = false;

                if (hdfShippingWHStockIsManagedInSubDivision.Value == "" ? false : Convert.ToBoolean(hdfShippingWHStockIsManagedInSubDivision.Value) == true)
                {
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ShippingStorageSectionID].UniqueName = pconst_grdItemInformation_ShippingStorageSectionID;

                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ShippingStorageSectionCode].HeaderStyle.Font.Bold = true;
                    }
                    else
                    {
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ShippingStorageSection].HeaderStyle.Font.Bold = true;
                    }
                }

                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ShippingStorageSectionCode].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ShippingStorageSection].Visible = true;

                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ShippingStorageBinCode].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ShippingStorageBin].Visible = true;
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ShippingStorageLocationCode].HeaderStyle.Font.Bold = false;
                }
                else
                {
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ShippingStorageLocation].HeaderStyle.Font.Bold = false;
                }

                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ShippingStorageLocationID].UniqueName = pconst_grdItemInformation_ShippingStorageLocationID.Remove(pconst_grdItemInformation_ShippingStorageLocationID.Length - 1);
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ShippingStorageLocationCode].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ShippingStorageLocation].Visible = true;

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ShippingStorageSectionCode].HeaderStyle.Font.Bold = false;
                }
                else
                {
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ShippingStorageSection].HeaderStyle.Font.Bold = false;
                }

                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ShippingStorageSectionID].UniqueName = pconst_grdItemInformation_ShippingStorageSectionID.Remove(pconst_grdItemInformation_ShippingStorageSectionID.Length - 1);
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ShippingStorageSectionCode].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ShippingStorageSection].Visible = true;

                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ShippingStorageBinCode].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ShippingStorageBin].Visible = true;
            }

            if (Convert.ToInt32(hdfReceivingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOUID.Value) != 0)
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReceivingStorageLocationCode].HeaderStyle.Font.Bold = true;
                }
                else
                {
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReceivingStorageLocation].HeaderStyle.Font.Bold = true;
                }
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReceivingStorageLocationID].UniqueName = pconst_grdItemInformation_ReceivingStorageLocationID;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReceivingStorageLocationCode].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReceivingStorageLocation].Visible = true;

                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReceivingStorageSectionID].UniqueName = pconst_grdItemInformation_ReceivingStorageSectionID.Remove(pconst_grdItemInformation_ReceivingStorageSectionID.Length - 1);
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReceivingStorageSectionCode].Visible = false;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReceivingStorageSection].Visible = false;

                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReceivingStorageBinCode].Visible = false;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReceivingStorageBin].Visible = false;
            }
            else if (Convert.ToInt32(hdfReceivingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWHID.Value) != 0)
            {
                if (hdfReceivingWHStockIsManagedInSubDivision.Value == "" ? false : Convert.ToBoolean(hdfReceivingWHStockIsManagedInSubDivision.Value) == true)
                {
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReceivingStorageSectionID].UniqueName = pconst_grdItemInformation_ReceivingStorageSectionID;

                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReceivingStorageSectionCode].HeaderStyle.Font.Bold = true;
                    }
                    else
                    {
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReceivingStorageSection].HeaderStyle.Font.Bold = true;
                    }
                }

                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReceivingStorageLocationID].UniqueName = pconst_grdItemInformation_ReceivingStorageLocationID.Remove(pconst_grdItemInformation_ReceivingStorageLocationID.Length - 1);
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReceivingStorageLocationCode].Visible = false;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReceivingStorageLocation].Visible = false;

                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReceivingStorageSectionID].UniqueName = pconst_grdItemInformation_ReceivingStorageSectionID;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReceivingStorageSectionCode].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReceivingStorageSection].Visible = true;

                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReceivingStorageBinCode].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReceivingStorageBin].Visible = true;
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReceivingStorageLocationCode].HeaderStyle.Font.Bold = false;
                }
                else
                {
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReceivingStorageLocation].HeaderStyle.Font.Bold = false;
                }

                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReceivingStorageLocationID].UniqueName = pconst_grdItemInformation_ReceivingStorageLocationID.Remove(pconst_grdItemInformation_ReceivingStorageLocationID.Length - 1);
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReceivingStorageLocationCode].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReceivingStorageLocation].Visible = true;

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReceivingStorageSectionCode].HeaderStyle.Font.Bold = false;
                }
                else
                {
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReceivingStorageSection].HeaderStyle.Font.Bold = false;
                }

                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReceivingStorageSectionID].UniqueName = pconst_grdItemInformation_ReceivingStorageSectionID.Remove(pconst_grdItemInformation_ReceivingStorageSectionID.Length - 1);
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReceivingStorageSectionCode].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReceivingStorageSection].Visible = true;

                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReceivingStorageBinCode].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReceivingStorageBin].Visible = true;
            }

            grdItemInformation.Rebind();
        }

        private void Sett_RefDocRelatedControls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_Main))
            {
                //txtReceivingOUCode.ReadOnly = true;
                //imgbtnReceivingOUCode.Enabled = false;

                //txtReceivingWHCode.ReadOnly = true;
                //imgbtnReceivingWHCode.Enabled = false;

                //txtCompanyCode.ReadOnly = true;
                //imgbtnCompanyCode.Enabled = false;

                //if (Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value) != 0)
                //{
                //    txtShippingOUCode.ReadOnly = true;
                //    imgbtnShippingOUCode.Enabled = false;

                //    txtShippingWHCode.ReadOnly = true;
                //    imgbtnShippingWHCode.Enabled = false;
                //}
                //else if (Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value) != 0)
                //{
                //    txtShippingWHCode.ReadOnly = true;
                //    imgbtnShippingWHCode.Enabled = false;

                //    txtShippingOUCode.ReadOnly = true;
                //    imgbtnShippingOUCode.Enabled = false;
                //}
                //else
                //{
                //    txtShippingOUCode.ReadOnly = false;
                //    imgbtnShippingOUCode.Enabled = true;

                //    txtShippingWHCode.ReadOnly = false;
                //    imgbtnShippingWHCode.Enabled = true;
                //}
                if (txtShippingOUCode.Text == "" && txtShippingWHCode.Text == "")
                {
                    if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectOUStockTransfer))
                    {
                        txtShippingOUCode.ReadOnly = false;
                        imgbtnShippingOUCode.Enabled = true;

                        txtShippingWHCode.ReadOnly = true;
                        imgbtnShippingWHCode.Enabled = false;

                        lblShippingOUCode.Font.Bold = true;
                        lblShippingWHCode.Font.Bold = false;
                    }
                    else
                    {
                        txtShippingOUCode.ReadOnly = true;
                        imgbtnShippingOUCode.Enabled = false;

                        txtShippingWHCode.ReadOnly = false;
                        imgbtnShippingWHCode.Enabled = true;

                        lblShippingOUCode.Font.Bold = false;
                        lblShippingWHCode.Font.Bold = true;
                    }
                }
                else if (txtReceivingOUCode.Text == "" && txtReceivingWHCode.Text == "")
                {
                    txtReceivingOUCode.ReadOnly = false;
                    imgbtnReceivingOUCode.Enabled = true;

                    txtReceivingWHCode.ReadOnly = false;
                    imgbtnReceivingWHCode.Enabled = true;
                }
                else
                {
                    txtShippingOUCode.ReadOnly = true;
                    imgbtnShippingOUCode.Enabled = false;

                    txtShippingWHCode.ReadOnly = true;
                    imgbtnShippingWHCode.Enabled = false;

                    txtReceivingOUCode.ReadOnly = true;
                    imgbtnReceivingOUCode.Enabled = false;

                    txtReceivingWHCode.ReadOnly = true;
                    imgbtnReceivingWHCode.Enabled = false;
                }


            }
            else
            {

                //if (objLogin_Information.LoginRoleTypeID == (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Warehouse_User)
                //{
                //    if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true)
                //    {
                //        txtCompanyCode.ReadOnly = true;
                //        imgbtnCompanyCode.Enabled = false;
                //    }
                //    else
                //    {
                //        txtCompanyCode.ReadOnly = false;
                //        imgbtnCompanyCode.Enabled = true;
                //    }
                //}

                //if (Convert.ToInt32(hdfReceivingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOUID.Value) != 0)
                //{
                //    if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true)
                //    {
                //        txtReceivingOUCode.ReadOnly = true;
                //        imgbtnReceivingOUCode.Enabled = false;
                //    }
                //    else
                //    {
                //        if (objLogin_Information.LoginRoleTypeID != (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User)
                //        {
                //            txtReceivingOUCode.ReadOnly = false;
                //            imgbtnReceivingOUCode.Enabled = true;
                //        }
                //    }
                //    txtReceivingWHCode.ReadOnly = true;
                //    imgbtnReceivingWHCode.Enabled = false;
                //}
                //else if (Convert.ToInt32(hdfReceivingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWHID.Value) != 0)
                //{
                //    if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true)
                //    {
                //        txtReceivingWHCode.ReadOnly = true;
                //        imgbtnReceivingWHCode.Enabled = false;
                //    }
                //    else
                //    {
                //        if (objLogin_Information.LoginRoleTypeID != (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Warehouse_User)
                //        {
                //            txtReceivingWHCode.ReadOnly = false;
                //            imgbtnReceivingWHCode.Enabled = true;
                //        }
                //    }


                //    txtReceivingOUCode.ReadOnly = true;
                //    imgbtnReceivingOUCode.Enabled = false;
                //}
                //else
                //{
                //    txtReceivingOUCode.ReadOnly = false;
                //    imgbtnReceivingOUCode.Enabled = true;

                //    txtReceivingWHCode.ReadOnly = false;
                //    imgbtnReceivingWHCode.Enabled = true;
                //}

                //if (Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value) != 0)
                //{
                //    txtShippingOUCode.ReadOnly = false;
                //    imgbtnShippingOUCode.Enabled = true;

                //    txtShippingWHCode.ReadOnly = true;
                //    imgbtnShippingWHCode.Enabled = false;
                //}
                //else if (Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value) != 0)
                //{
                //    txtShippingWHCode.ReadOnly = true;
                //    imgbtnShippingWHCode.Enabled = false;

                //    txtShippingOUCode.ReadOnly = false;
                //    imgbtnShippingOUCode.Enabled = true;
                //}
                //else
                //{
                //    txtShippingOUCode.ReadOnly = false;
                //    imgbtnShippingOUCode.Enabled = true;

                //    txtShippingWHCode.ReadOnly = false;
                //    imgbtnShippingWHCode.Enabled = true;
                //}
                if (Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize))
                {

                    txtShippingOUCode.ReadOnly = true;
                    imgbtnShippingOUCode.Enabled = false;

                    txtShippingWHCode.ReadOnly = true;
                    imgbtnShippingWHCode.Enabled = false;

                    txtReceivingOUCode.ReadOnly = true;
                    imgbtnReceivingOUCode.Enabled = false;

                    txtReceivingWHCode.ReadOnly = true;
                    imgbtnReceivingWHCode.Enabled = false;
                }
                else
                {
                    if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Warehouse_User))
                    {
                        txtShippingOUCode.ReadOnly = true;
                        imgbtnShippingOUCode.Enabled = false;

                        lblShippingOUCode.Font.Bold = false;
                        lblShippingWHCode.Font.Bold = true;
                        if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true)
                        {
                            txtCompanyCode.ReadOnly = true;
                            imgbtnCompanyCode.Enabled = false;
                        }
                        else
                        {
                            txtCompanyCode.ReadOnly = false;
                            imgbtnCompanyCode.Enabled = true;
                        }
                    }
                    else if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Warehouse_User))
                    {
                        if (Convert.ToInt16(Request.QueryString["SSCID"]) == (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectOUStockTransfer)
                        {
                            txtShippingWHCode.ReadOnly = true;
                            imgbtnShippingWHCode.Enabled = false;

                            lblShippingOUCode.Font.Bold = true;
                            lblShippingWHCode.Font.Bold = false;
                        }
                        else
                        {
                            if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true)
                            {
                                txtShippingWHCode.ReadOnly = true;
                                imgbtnShippingWHCode.Enabled = false;
                            }
                            else
                            {
                                txtShippingWHCode.ReadOnly = false;
                                imgbtnShippingWHCode.Enabled = true;
                            }
                            lblShippingOUCode.Font.Bold = false;
                            lblShippingWHCode.Font.Bold = true;
                        }
                    }
                    else
                    {
                        if (Convert.ToInt16(Request.QueryString["SSCID"]) == (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectOUStockTransfer)
                        {
                            if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true)
                            {
                                txtShippingOUCode.ReadOnly = true;
                                imgbtnShippingOUCode.Enabled = false;
                            }
                            else
                            {
                                txtShippingOUCode.ReadOnly = false;
                                imgbtnShippingOUCode.Enabled = true;
                            }
                            lblShippingOUCode.Font.Bold = true;
                            lblShippingWHCode.Font.Bold = false;
                        }
                        else
                        {
                            txtShippingOUCode.ReadOnly = true;
                            imgbtnShippingOUCode.Enabled = false;

                            lblShippingOUCode.Font.Bold = false;
                            lblShippingWHCode.Font.Bold = true;
                        }
                    }
                    txtReceivingOUCode.ReadOnly = false;
                    imgbtnReceivingOUCode.Enabled = true;

                    txtReceivingWHCode.ReadOnly = false;
                    imgbtnReceivingWHCode.Enabled = true;

                }
            }
        }

        #region Set_Control_Status_Wise
        protected void Set_Control_Status_Wise()
        {
            if (Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize) || Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse))
            {
                cmbRefDocType.Enabled = false;
                txtRefDocNumber.ReadOnly = true;
                imgbtnRefDocNumber.Enabled = false;
                btnGetDetail.Enabled = false;
                txtShippingOUCode.ReadOnly = true;
                imgbtnShippingOUCode.Enabled = false;
                txtShippingWHCode.ReadOnly = true;
                imgbtnShippingWHCode.Enabled = false;
                txtReceivingOUCode.ReadOnly = true;
                imgbtnReceivingOUCode.Enabled = false;
                txtReceivingWHCode.ReadOnly = true;
                imgbtnReceivingWHCode.Enabled = false;

            }
            else
            {
                cmbRefDocType.Enabled = true;
                txtRefDocNumber.ReadOnly = false;
                imgbtnRefDocNumber.Enabled = true;
                btnGetDetail.Enabled = true;

                if (Convert.ToInt16(Request.QueryString["SSCID"]) == (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectOUStockTransfer)
                {
                    if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true)
                    {
                        txtShippingOUCode.ReadOnly = true;
                        imgbtnShippingOUCode.Enabled = false;
                    }
                    else
                    {
                        txtShippingOUCode.ReadOnly = false;
                        imgbtnShippingOUCode.Enabled = true;
                    }

                    lblShippingOUCode.Font.Bold = true;
                    lblShippingWHCode.Font.Bold = false;
                }

                if (Convert.ToInt16(Request.QueryString["SSCID"]) == (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_TDirectWarehouseStockTransfer)
                {
                    if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true)
                    {
                        txtShippingWHCode.ReadOnly = true;
                        imgbtnShippingWHCode.Enabled = false;
                    }
                    else
                    {
                        txtShippingWHCode.ReadOnly = false;
                        imgbtnShippingWHCode.Enabled = true;
                    }
                    lblShippingOUCode.Font.Bold = false;
                    lblShippingWHCode.Font.Bold = true;
                }
                if (txtRefDocNumber.Text != "")
                {
                    txtReceivingOUCode.ReadOnly = true;
                    imgbtnReceivingOUCode.Enabled = false;
                    txtReceivingWHCode.ReadOnly = true;
                    imgbtnReceivingWHCode.Enabled = false;
                }
                else
                {
                    txtReceivingOUCode.ReadOnly = false;
                    imgbtnReceivingOUCode.Enabled = true;
                    txtReceivingWHCode.ReadOnly = false;
                    imgbtnReceivingWHCode.Enabled = true;

                }
            }
        }

        #endregion
        private void Get_RefDocRelatedData()
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if ((Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_Main)) && (Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value) != 0))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_Main, txtRefDocNumber.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNumber.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_Main, 0, 0, 0, Convert.ToInt32(hdfRefDocID.Value), Convert.ToInt32(hdfRefDocReferanceID.Value), 0, txtRefDocNumber.Text.Trim(), BL_Common.Common.Enum_SituationID.Two);


                hdfReceivingOUID.Value = My_DataRow["RequestingOrganizationUnitID"].ToString();
                txtReceivingOUCode.Text = My_DataRow["RequestingOrganizationUnitCode"].ToString();
                txtReceivingOU.Text = My_DataRow["RequestingOrganizationUnit"].ToString();
                hdfOUCalendarStartingDate.Value = My_DataRow["RequestingOUCalendarStartingDate"].ToString();

                ViewState["ReceivingOUCode"] = txtReceivingOUCode.Text;

                hdfReceivingWHID.Value = My_DataRow["RequestingWarehouseID"].ToString();
                txtReceivingWHCode.Text = My_DataRow["RequestingWarehouseCode"].ToString();
                txtReceivingWHDescription.Text = My_DataRow["RequestingWarehouse"].ToString();
                hdfReceivingWHStockIsManagedInSubDivision.Value = My_DataRow["RequestingWHStockIsManagedInSubDivision"].ToString();
                hdfWarehouseCalendarStartingDate.Value = My_DataRow["RequestingWHCalendarStartingDate"].ToString();

                ViewState["ReceivingWHCode"] = txtReceivingWHCode.Text;

                if (objLogin_Information.LoginRoleTypeID == (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Company_User)
                {
                    hdfShippingOUID.Value = My_DataRow["ShippingOrganizationUnitID"].ToString();
                    txtShippingOUCode.Text = My_DataRow["ShippingOrganizationUnitCode"].ToString();
                    txtShippingOUDescription.Text = My_DataRow["ShippingOrganizationUnit"].ToString();
                    ViewState["ShippingOUCode"] = txtShippingOUCode.Text;

                    hdfShippingWHID.Value = My_DataRow["ShippingWarehouseID"].ToString();
                    txtShippingWHCode.Text = My_DataRow["ShippingWarehouseCode"].ToString();
                    txtShippingWHDescription.Text = My_DataRow["ShippingWarehouse"].ToString();
                    hdfShippingWHStockIsManagedInSubDivision.Value = My_DataRow["ShippingWHStockIsManagedInSubDivision"].ToString();
                    ViewState["ShippingWHCode"] = txtShippingWHCode.Text;
                    if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == false)
                    {
                        if (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) != 0 && Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value) != 0)
                        {
                            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectOUStockTransfer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value), 0, 0, 0, true, true);
                            if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                            {
                                Set_Numbering_System_ViewState();
                            }
                        }
                        else if (Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value) != 0)
                        {
                            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.WM_TDirectWarehouseStockTransfer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value), 0, true, true);
                            if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                            {
                                Set_Numbering_System_ViewState();
                            }
                        }
                        else
                        {
                            cmbNumberingType.Items.Clear();
                            txtNumberingSystem.Text = "";
                            ViewState["AutomaticNumberingSystem"] = false;
                            lblTransactionNumber.Font.Bold = true;
                            lblTransactionNumber.Font.Italic = true;
                            rqfvTransactionnumber.Enabled = true;
                        }
                    }
                    if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(Request.QueryString["SSCID"]), (ViewState["MM_TDirectStockTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        Set_Operation_Button();
                    }
                    //if (hdfShippingOUID.Value != "" && hdfShippingOUID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    //{
                    //    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectOUStockTransfer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value), 0, 0, 0, true, true);
                    //    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    //    {
                    //        Set_Numbering_System_ViewState();
                    //    }
                    //}
                    //else
                    //{
                    //    cmbNumberingType.Items.Clear();
                    //    txtNumberingSystem.Text = "";
                    //}
                    //if (hdfShippingWHID.Value != "" && hdfShippingWHID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    //{
                    //    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.WM_TDirectWarehouseStockTransfer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, 0, 0, Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value), 0, true, true);
                    //    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    //    {
                    //        Set_Numbering_System_ViewState();
                    //    }
                    //}
                    //else
                    //{
                    //    cmbNumberingType.Items.Clear();
                    //    txtNumberingSystem.Text = "";
                    //}


                    //}
                }

                if (Convert.ToInt32(hdfReceivingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOUID.Value) != 0)
                {
                    lblReceivingOUCode.Font.Bold = true;
                }
                else
                {
                    lblReceivingOUCode.Font.Bold = false;
                }

                if (Convert.ToInt32(hdfReceivingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWHID.Value) != 0)
                {
                    rqfvReceivingOUCode.Enabled = false;
                    lblReceivingWHCode.Font.Bold = true;
                }
                else
                {
                    rqfvReceivingOUCode.Enabled = true;
                    lblReceivingWHCode.Font.Bold = false;
                }

                if (Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value) != 0)
                {
                    lblShippingOUCode.Font.Bold = true;
                }
                else
                {
                    lblShippingOUCode.Font.Bold = false;
                }

                if (Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value) != 0)
                {
                    rqfvShippingOUCode.Enabled = false;
                    lblShippingWHCode.Font.Bold = true;
                }
                else
                {
                    rqfvShippingOUCode.Enabled = true;
                    lblShippingWHCode.Font.Bold = false;
                }
            }

            Sett_RefDocRelatedControls();
            ReferenceDocType_Change();
        }

        private void ReferenceDocType_Change()
        {
            if (Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue) == 0)
            {
                lblRefDocnumber.Font.Bold = false;
                txtRefDocNumber.ReadOnly = true;
                imgbtnRefDocNumber.Enabled = false;
                rqfvRefDocNumber.Enabled = false;

                if (Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value) != 0)
                {
                    txtRefDocDate.SelectedDate = null;
                    txtRefDocNumber.Text = "";
                    hdfRefDocID.Value = "";
                    hdfRefDocReferanceID.Value = "";
                }
                txtRefDocNumber.Attributes.Remove("Onkeydown");
            }
            else
            {
                lblRefDocnumber.Font.Bold = true;
                txtRefDocNumber.ReadOnly = false;
                imgbtnRefDocNumber.Enabled = true;
                rqfvRefDocNumber.Enabled = true;

                if ((BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(Request.QueryString["SSCID"]) == BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectOUStockTransfer)
                {
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_OrganizationUnit, txtRefDocNumber, txtRefDocNumber.ID, imgbtnRefDocNumber.ID, "", 0, "");
                }
                else
                {
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_WareHouse, txtRefDocNumber, txtRefDocNumber.ID, imgbtnRefDocNumber.ID, "", 0, "");
                }
            }
        }

        private void Reversal_Information_Related()
        {
            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse)))
                {
                    pnlReverseInformation.Enabled = true;
                    lblReversalDate.Font.Bold = true;
                    rqfvReversalDate.Enabled = true;
                }
                else
                {
                    pnlReverseInformation.Enabled = false;
                    lblReversalDate.Font.Bold = false;
                    rqfvReversalDate.Enabled = false;
                }
            }
            else
            {
                pnlReverseInformation.Enabled = true;
                lblReversalDate.Font.Bold = false;
                rqfvReversalDate.Enabled = false;
            }
        }

        #region Activate_Related_Buttons

        private void ActivateRelatedButtons()
        {

            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                lnkbtnUploadDocument.Enabled = true;
                lnkbtnUploadDocument.Attributes.Add("OnClick", "Open_ScanDocument('" + Convert.ToInt32(ViewState["DirectStockTransferID"]) + "','" + Convert.ToInt32(ViewState["ReferenceID"]) + "'," + (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectCompanyStockTransfer + "," + 0 + ")");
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
                isExcelUpload = false;
                ViewState["IsExcelUpload"] = isExcelUpload;
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    // *** Screen wise changes for softwaresubcomponent
                    if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectOUStockTransfer))
                    {
                        SQL_MyScreenInitialInformation_DataSet = objWS_MaterialManagement.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectOUStockTransfer);
                    }
                    else if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WM_TDirectWarehouseStockTransfer))
                    {
                        SQL_MyScreenInitialInformation_DataSet = objWS_MaterialManagement.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.WM_TDirectWarehouseStockTransfer);
                    }
                    //SQL_MyScreenInitialInformation_DataSet = objWS_MaterialManagement.Get_Screen_Initial_Information((BL_Common.Common.Enum_SoftwareSubComponent)(Convert.ToInt16(Request.QueryString["SSCID"])));

                    ViewState["MM_TDirectStockTransfer_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    // BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectCompanyStockTransfer, hlnkHelp);

                    //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmDirectStockTransferOneStep);

                    Set_Validator_Error_Message();
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;

                    ViewState["DirectStockTransferID"] = 0;
                    ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;
                    ViewState["Set_Edit_Delete_Column"] = true;

                    ViewState["AutomaticNumberingSystem"] = false;
                    ViewState["ScreenInEditModeValidation"] = false;
                    ViewState["ProperReference_GetDetail"] = true;
                    //Set_Value_As_Login();
                    Fill_Combo();

                    Set_Default_Value_In_Controls(true);
                    Set_Atribute_For_Search_Component_And_Link_Window();

                    ActivateRelatedButtons();
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["DirectStockTransferID"]), Convert.ToInt32(ViewState["ReferenceID"]), true, false, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdItemInformation, null);

                    if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID)
                    {
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].Visible = true;
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Remark1].Visible = true;
                    }
                    else
                    {
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].Visible = false;
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Remark1].Visible = false;
                    }
                    Set_Operation_Button();
                    ViewState["StatusID"] = cmbStatus.SelectedValue;

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    if (Request["TransactionNumber"] != null)
                    {
                        ViewState["Search_From_TextChange"] = true;
                        txtTransactionNumber.Text = Request["TransactionNumber"].ToString();
                        btnSearch_Click(sender, e);
                    }
                    //srinivas
                    lnkbtnViewErrorDetails.Visible = false; Page_Locking_Setup();
                    if (!string.IsNullOrEmpty(Server.UrlDecode(Request.QueryString["SSCID2"])))
                    {
                        ViewState["SSCID2"] = Server.UrlDecode(Request.QueryString["SSCID2"].ToString());
                        cmbRefDocType.SelectedValue = Server.UrlDecode(Request.QueryString["SSCID2"].ToString());
                        var TransactionNo = Request.QueryString["TransactionNo"].ToString();
                        GetTransactionDetails(TransactionNo);
                        //txtShippingOUCode_TextChanged(sender, e);
                        //txtReceivingOUCode_TextChanged(sender, e);
                    }
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                finally
                {
                    objWS_MaterialManagement.Dispose();
                }
            }
        }
        protected void GetTransactionDetails(string TransactionNo)
        {
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataSet Sql_MyDataSet = new DataSet();

            Sql_MyDataSet = objWS_MaterialManagement.GetTransactionNoData(TransactionNo);
            //if (Type == "T")
            //{
            //    txtRefDocNumber.Text = Sql_MyDataSet.Tables[0].Rows[0]["TransactionNumber"].ToString();
            //    cmbRefDocType.SelectedValue = Sql_MyDataSet.Tables[0].Rows[0]["RefDocSoftwareSubComponentID"].ToString();
            //}
            //else
            //{
            //    txtRefDocNumber.Text = TransactionNo;
            //}
            txtRefDocNumber.Text = TransactionNo;
            ViewState["TransactionNo"] = TransactionNo;

            ViewState["RequestStockDetails"] = Sql_MyDataSet.Tables[0];
            var Dat = Sql_MyDataSet.Tables[0].Rows[0]["ShippingOuName"];
            hdfRefDocID.Value = Sql_MyDataSet.Tables[0].Rows[0]["StockTransferRequestId"].ToString();
            hdfRefDocReferanceID.Value = Sql_MyDataSet.Tables[0].Rows[0]["ReferenceId"].ToString();
            txtRefDocDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[0].Rows[0]["TransactionDate"]);
            txtShippingOUCode.Text = Sql_MyDataSet.Tables[0].Rows[0]["RequsterName"].ToString();
            txtReceivingOUCode.Text = Sql_MyDataSet.Tables[0].Rows[0]["ShippingOuName"].ToString();
            txtShippingOUCode_TextChanged(null, null);
            txtReceivingOUCode_TextChanged(null, null);

        }

        #region Reverse_Record

        protected void Reverse_Record(object sender)
        {
            string varOutputReversalTransactionNumber = "";
            int varError_Number = 0;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value) != 0)
            {
                varError_Number = BL_Common.Form_Common_Method.Update_Record_Status_Reverse(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectCompanyStockTransfer, (short)BL_Common.Common.Enum_SoftwareSubComponent.OU_TDirectStockTransfer_Reversal, 0, Convert.ToInt32(ViewState["DirectStockTransferID"]), Convert.ToInt32(ViewState["ReferenceID"]), 0, Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value), "", Convert.ToDateTime(dtpReversalDate.SelectedDate == null ? objLogin_Information.NullDate : dtpReversalDate.SelectedDate), txtReversalRemark.Text.Trim(), true, out varOutputReversalTransactionNumber, ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectCompanyStockTransfer)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectCompanyStockTransfer)] as DataSet)));
            }
            else
            {
                varError_Number = BL_Common.Form_Common_Method.Update_Record_Status_Reverse(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectCompanyStockTransfer, (short)BL_Common.Common.Enum_SoftwareSubComponent.WH_DirectStockTransfer_Reversal, 0, Convert.ToInt32(ViewState["DirectStockTransferID"]), Convert.ToInt32(ViewState["ReferenceID"]), 0, Convert.ToInt32(hdfReceivingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOUID.Value), "", Convert.ToDateTime(dtpReversalDate.SelectedDate == null ? objLogin_Information.NullDate : dtpReversalDate.SelectedDate), txtReversalRemark.Text.Trim(), true, out varOutputReversalTransactionNumber, ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectCompanyStockTransfer)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectCompanyStockTransfer)] as DataSet)));
            }
            //varError_Number = BL_Common.Form_Common_Method.Update_Record_Status_Reverse(Session,0, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectStockTransfer_Reversal, 0, Convert.ToInt32(ViewState["DirectStockTransferID"]), Convert.ToInt32(ViewState["ReferenceID"]), 0, 0, "", Convert.ToDateTime(dtpReversalDate.SelectedDate == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpReversalDate.SelectedDate))), txtReversalRemark.Text.Trim(), true, out varOutputReversalTransactionNumber, null, ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectCompanyStockTransfer)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectCompanyStockTransfer)] as DataSet)));

            if (varError_Number == 0)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReversedSuccessfully_WithTransaction]["Description"].ToString() + " " + varOutputReversalTransactionNumber;
                cmbStatus.SelectedValue = (Convert.ToByte((BL_Common.Common.Enum_Common_Status.Reverse))).ToString();
                ViewState["StatusID"] = cmbStatus.SelectedValue;
                txtReversalNumber.Text = varOutputReversalTransactionNumber;

                ((DataSet)ViewState["MM_TDirectStockTransfer_DataSet"]).Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[(int)ViewState["DataSet_RowCounter"]]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);
                ((DataSet)ViewState["MM_TDirectStockTransfer_DataSet"]).Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[(int)ViewState["DataSet_RowCounter"]]["ReversalTransactionNumber"] = txtReversalNumber.Text.Trim();
                ((DataSet)ViewState["MM_TDirectStockTransfer_DataSet"]).Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[(int)ViewState["DataSet_RowCounter"]]["ReversalTransactionDate"] = dtpReversalDate.SelectedDate;
                ((DataSet)ViewState["MM_TDirectStockTransfer_DataSet"]).Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows[(int)ViewState["DataSet_RowCounter"]]["ReversalRemark"] = txtReversalRemark.Text.Trim();
                Set_Control_Value_From_DataSet((ViewState["MM_TDirectStockTransfer_DataSet"] as DataSet), Convert.ToInt32(ViewState["DataSet_RowCounter"]));
                Set_Operation_Button();
            }
            else if (varError_Number == BL_Common.Common.Const_DataSet_Table_Exceed_InvoiceNo)
            {
                ajxmngr.Alert(lblReversalNumber.Text + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Exceed_InvoiceNo]["Description"].ToString());
            }
            else if (varError_Number == BL_Common.Common.Const_DataSet_Table_No_NumberingSystem_For_Selected_TranDate)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumbSysNotAvailable_Reversal]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReversalNumber);
            }

            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReversedFailed]["Description"].ToString());
            }
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
        }

        #endregion


        #region btn Events....
        protected void btnPrint_Click(object sender, EventArgs e)
        {
            //objWS_Report = new WS_DentaSoft.WS_Reports();

            //BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            //objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //ReportDocument myReportDocument = new ReportDocument();

            //myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_mm_TDirectStockTransfer.rpt"));
            //if (objWS_Report.Direct_Stock_Transfer(Session, this, myReportDocument, Convert.ToInt16(Request.QueryString["SSCID"]), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value), Convert.ToInt32(ViewState["DirectStockTransferID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["DirectStockTransferID"]), Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            //{
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
            //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());

            //    return;
            //}
            //objWS_Report.Dispose();


            objWS_Report = new WS_DentaSoft.WS_Reports();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            ReportDocument myReportDocument = new ReportDocument();
            myReportDocument.Load(Server.MapPath(@"~/Reports1/rpt_MM_PrintBarcode.rpt"));
            if (objWS_Report.MM_TCommon_BacodePrint(Session, this, myReportDocument, Convert.ToInt16(Request.QueryString["SSCID"]),
                Convert.ToInt32(ViewState["DirectStockTransferID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["DirectStockTransferID"]),
                Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_SituationID.None)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
                return;
            }
            objWS_Report.Dispose();

        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            //Grid New Code
            if (Page.IsValid)
            {
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    if (Saving_Validation_For_Multilanguage() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {

                        int varDirectStockTransferID = 0;
                        int varDirectStockTransfeReferenceID = 0;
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
                                        }
                                    }
                                    else
                                    {
                                        varError_Number = Insert_Record(false, out varDirectStockTransferID, out varDirectStockTransfeReferenceID);
                                    }
                                    //Srinivas
                                    lnkbtnViewErrorDetails.Visible = false;
                                    grdItemInformation.MasterTableView.GetColumn("Edit").Display = true;
                                }
                                break;
                            case (byte)BL_Common.Common.Enum_Common_Status.Authorize:
                                {
                                    Update_Record(true);
                                    if (varError_Number == 0)
                                    {
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedSuccessfully]["Description"].ToString();
                                        Set_Operation_Button();
                                    }
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedFailed]["Description"].ToString());
                                    }
                                    //Srinivas
                                    lnkbtnViewErrorDetails.Visible = false;
                                    grdItemInformation.MasterTableView.GetColumn("Edit").Display = true;
                                }
                                break;
                            case (byte)BL_Common.Common.Enum_Common_Status.Canceled:
                                {
                                    Cancel_Record();
                                    //Srinivas
                                    lnkbtnViewErrorDetails.Visible = false;
                                    grdItemInformation.MasterTableView.GetColumn("Edit").Display = true;
                                }
                                break;
                            case (byte)BL_Common.Common.Enum_Common_Status.Reverse:
                                {
                                    Reverse_Record(sender);
                                    //Srinivas
                                    lnkbtnViewErrorDetails.Visible = false;
                                    grdItemInformation.MasterTableView.GetColumn("Edit").Display = true;
                                }
                                break;
                        }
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
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_MaterialManagement.MM_TDirectStockTransfer_Search(Convert.ToInt16(Request.QueryString["SSCID"]), 0, objLogin_Information.LoginReferenceID, 0, 0, txtTransactionNumber.Text.Trim(), objLogin_Information.NullDate, "", objLogin_Information.NullDate, txtReversalNumber.Text.Trim(), objLogin_Information.NullDate,
                    0, 0, 0, 0, 0, 0, 0, 0, 0, "", "", out Sql_MyDataSet, out SQL_MyDataAdapter);

                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {
                    SearchResult = objWS_MaterialManagement.MM_TDirectStockTransfer_Search(Convert.ToInt16(Request.QueryString["SSCID"]),
                        Convert.ToInt32(ViewState["DirectStockTransferID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["DirectStockTransferID"]), objLogin_Information.LoginReferenceID,
                                    Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                                    Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue),
                                    txtTransactionNumber.Text.Trim(),
                                    Convert.ToDateTime(dtpTransactionDate.SelectedDate == null ? objLogin_Information.NullDate : (Convert.ToDateTime(dtpTransactionDate.SelectedDate))),
                                    txtReferenceEntryNumber.Text.Trim(),
                                    Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : (dtpEntryDate.SelectedDate)),
                                    txtReversalNumber.Text.Trim(),
                                    Convert.ToDateTime(dtpReversalDate.SelectedDate == null ? objLogin_Information.NullDate : dtpReversalDate.SelectedDate),
                                    Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value),
                                    Convert.ToInt32(hdfReceivingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOUID.Value),
                                    Convert.ToInt32(hdfReceivingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWHID.Value),
                                    Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value),
                                    Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value),
                                    Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue),
                                    Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value),
                                    Convert.ToInt32(hdfRefDocReferanceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferanceID.Value),
                                    Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value),
                                    txtRemark.Text.Trim(), txtReversalRemark.Text.Trim(), out Sql_MyDataSet, out SQL_MyDataAdapter);
                }

                //   $$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["MM_TDirectStockTransfer_DataSet"] = Sql_MyDataSet;
                    Session["MM_TDirectStockTransfer_DataSet_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                    ViewState["ScreenInEditMode"] = true;
                    ViewState["ScreenInEditModeValidation"] = true;

                    Set_Control_Value_From_DataSet((ViewState["MM_TDirectStockTransfer_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
                    Set_Operation_Button();

                    lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows.Count.ToString()) + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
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
                objWS_MaterialManagement.Dispose();
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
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
            {
                // //$$$ If Screen in edit mode
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["MM_TDirectStockTransfer_DataSet_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //     //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        ViewState["MM_TDirectStockTransfer_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows.Count)
                        {
                            pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                            ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                        }

                        Set_Control_Value_From_DataSet((ViewState["MM_TDirectStockTransfer_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
                        Set_Operation_Button();

                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshSuccessful]["Description"].ToString();
                    }
                    //  //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                    }
                }
                // //$$$ If Screen in insert mode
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

        protected void btnSaveAndAuthorize_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    if (Saving_Validation_For_Multilanguage() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        int varError_Number = 0;
                        int varDirectStockTransferID = 0;
                        int varDirectStockTransfeReferenceID = 0;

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
                                    //Srinivas
                                    lnkbtnViewErrorDetails.Visible = false;
                                    grdItemInformation.MasterTableView.GetColumn("Edit").Display = true;
                                }
                                else
                                {
                                    varError_Number = Insert_Record(true, out varDirectStockTransferID, out varDirectStockTransfeReferenceID);
                                    if (varError_Number == 0)
                                    {
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString();
                                    }
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Fail]["Description"].ToString());
                                        //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPriceListType);
                                    }
                                    //Srinivas
                                    lnkbtnViewErrorDetails.Visible = false;
                                    grdItemInformation.MasterTableView.GetColumn("Edit").Display = true;
                                }
                                break;
                        }
                    }
                }
            }
        }

        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] - 1);
                Set_Control_Value_From_DataSet((ViewState["MM_TDirectStockTransfer_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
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
                Set_Control_Value_From_DataSet((ViewState["MM_TDirectStockTransfer_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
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
                Sql_MyDataSet = (DataSet)ViewState["MM_TDirectStockTransfer_DataSet"];

                varMoveToRecordCounter = Convert.ToInt16(txtRecord.Text) - 1;

                // //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TDirectStockTransfer].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt16(txtRecord.Text) - 1;
                    Set_Control_Value_From_DataSet((ViewState["MM_TDirectStockTransfer_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
                    Set_Operation_Button();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveDesiredRecord]["Description"].ToString();
                }
                //    //$$$ If provided record count information is not valid.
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
            finally
            {
                Sql_MyDataSet = null;
            }
        }

        #endregion

        #region Textchanged...

        protected void txtTransactionNumber_TextChange(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToBoolean(ViewState["ImageButtonClicked"]) == true)
            {
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, Convert.ToInt16(Request.QueryString["SSCID"]), txtTransactionNumber.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtTransactionNumber.ID, out My_DataRow);
                ViewState["ImageButtonClicked"] = false;

                if (My_DataRow["TransactionNumber"].ToString() != "")
                {
                    txtTransactionNumber.Text = My_DataRow["TransactionNumber"].ToString();
                    ViewState["Search_From_TextChange"] = true;
                    btnSearch_Click(sender, e);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionNumber);
                }
                if (txtRefDocNumber.Text != "")
                {
                    DataSet Sql_MyDataSet = new DataSet();
                    //GetTransactionDetails(txtRefDocNumber.Text, "R");
                    Sql_MyDataSet = objWS_MaterialManagement.GetTransactionNoData(txtRefDocNumber.Text);
                    ViewState["RequestStockDetails"] = Sql_MyDataSet.Tables[0];

                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionNumber);
            }
        }

        protected void txtCompanyCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if ((ViewState["MM_TDirectStockTransfer_Detail"] as DataSet).Tables[0].Rows.Count > 0)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_Company"] = true;
                return;
            }
            else
            {
                DataRow MyDataRow;

                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtCompanyCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCompanyCode.ID, out MyDataRow, 0, Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value), txtCompanyCode.Text.Trim(), true, true, 0, 0, BL_Common.Common.Enum_SituationID.Three);
                ViewState["ImageButtonClicked"] = false;
                hdfCompanyID.Value = MyDataRow["ID"].ToString();
                txtCompanyCode.Text = MyDataRow["Code"].ToString();
                txtCompany.Text = MyDataRow["Description"].ToString();
                hdfLocalCurrencyID.Value = MyDataRow["CurrencyID"].ToString();
                ViewState["CompanyCode"] = txtCompanyCode.Text;

                if (hdfCompanyID.Value != "")
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.WM_TDirectWarehouseStockTransfer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value), 0, 0, Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value), 0, true, true);
                    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        Set_Numbering_System_ViewState();
                    }
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionNumber);
                }
                else
                {
                    cmbNumberingType.Items.Clear();
                    txtNumberingSystem.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                }

                if (Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value) != 0)
                {
                    txtRefDocNumber.Text = "";
                    txtRefDocDate.SelectedDate = null;
                    hdfRefDocID.Value = "";
                    hdfRefDocReferanceID.Value = "";
                }

                if (Convert.ToInt32(hdfReceivingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOUID.Value) != 0)
                {
                    hdfReceivingOUID.Value = "";
                    txtReceivingOUCode.Text = "";
                    txtReceivingOU.Text = "";
                }

                if (Convert.ToInt32(hdfReceivingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWHID.Value) != 0)
                {
                    hdfReceivingWHID.Value = "";
                    txtReceivingWHCode.Text = "";
                    txtReceivingWHDescription.Text = "";
                    hdfReceivingWHStockIsManagedInSubDivision.Value = "";
                }

                Set_ReceivingControls();
                SetGridControls();
                Set_Focus_To_Next_Control(txtCompanyCode);
            }
        }

        protected void txtShippingOUCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) != 0)
            {
                if (Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value) == 0 && Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value) == 0)
                {
                    DataRow My_DataRow = null;
                    //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtShippingOUCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtShippingOUCode.ID, out My_DataRow, (hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, txtShippingOUCode.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);
                    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtShippingOUCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtShippingOUCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtShippingOUCode.Text.Trim());

                    ViewState["ImageButtonClicked"] = false;

                    hdfShippingOUID.Value = My_DataRow["ID"].ToString();
                    txtShippingOUCode.Text = My_DataRow["Code"].ToString();
                    txtShippingOUDescription.Text = My_DataRow["Description"].ToString();

                    if (hdfShippingOUID.Value != "")
                    {
                        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectOUStockTransfer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value), 0, 0, 0, true, true);
                        if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                        {
                            Set_Numbering_System_ViewState();
                        }
                        //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionNumber);
                    }
                    else
                    {
                        cmbNumberingType.Items.Clear();
                        txtNumberingSystem.Text = "";
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShippingOUCode);
                    }
                    if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectOUStockTransfer), (ViewState["MM_TDirectStockTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        Set_Operation_Button();
                    }
                    ViewState["ShippingOUCode"] = txtShippingOUCode.Text;
                    Set_ShippingControls();
                    SetGridControls();
                    Set_Focus_To_Next_Control(sender as Control);
                }
                else
                {
                    if ((ViewState["MM_TDirectStockTransfer_Detail"] as DataSet).Tables[0].Rows.Count > 0)
                    {
                        BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                        ViewState["ConfirmationPostBack_ShippingOU"] = true;
                        return;
                    }
                    else
                    {
                        DataRow My_DataRow = null;
                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtShippingOUCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtShippingOUCode.ID, out My_DataRow, (hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, txtShippingOUCode.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);
                        ViewState["ImageButtonClicked"] = false;

                        hdfShippingOUID.Value = My_DataRow["ID"].ToString();
                        txtShippingOUCode.Text = My_DataRow["Code"].ToString();
                        txtShippingOUDescription.Text = My_DataRow["Description"].ToString();

                        if (hdfShippingOUID.Value != "")
                        {
                            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectOUStockTransfer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value), 0, 0, 0, true, true);
                            if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                            {
                                Set_Numbering_System_ViewState();
                            }
                            //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionNumber);
                        }
                        else
                        {
                            cmbNumberingType.Items.Clear();
                            txtNumberingSystem.Text = "";
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShippingOUCode);
                        }

                        ViewState["ShippingOUCode"] = txtShippingOUCode.Text;
                        Set_ShippingControls();
                        SetGridControls();
                        Set_Focus_To_Next_Control(sender as Control);
                    }
                }
            }
            else
            {
                ajxmngr.Alert((ViewState["MM_TDirectStockTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
            }
        }

        protected void txtShippingWHCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) != 0)
            {
                if (Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value) == 0 && Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value) == 0)
                {
                    DataRow My_DataRow = null;
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, txtShippingWHCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtShippingWHCode.ID, out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value), txtShippingWHCode.Text.Trim(), 0, false, true, false, true, BL_Common.Common.Enum_SituationID.Three);
                    ViewState["ImageButtonClicked"] = false;
                    hdfShippingWHID.Value = My_DataRow["ID"].ToString();
                    txtShippingWHCode.Text = My_DataRow["Code"].ToString();
                    txtShippingWHDescription.Text = My_DataRow["Description"].ToString();
                    hdfShippingWHStockIsManagedInSubDivision.Value = My_DataRow["StockIsManagedInSubDivison"].ToString();

                    if (hdfShippingWHID.Value != "")
                    {
                        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.WM_TDirectWarehouseStockTransfer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value), 0, true, true);
                        if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                        {
                            Set_Numbering_System_ViewState();
                        }
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionNumber);
                    }
                    else
                    {
                        cmbNumberingType.Items.Clear();
                        txtNumberingSystem.Text = "";
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShippingWHCode);
                    }

                    if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WM_TDirectWarehouseStockTransfer), (ViewState["MM_TDirectStockTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        Set_Operation_Button();
                    }
                    ViewState["ShippingWHCode"] = txtShippingWHCode.Text;
                    if (Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value) != 0)
                    {
                        rqfvShippingOUCode.Enabled = false;
                    }
                    else
                    {

                        rqfvShippingOUCode.Enabled = true;
                    }
                    Set_ShippingControls();
                    SetGridControls();
                    Set_Focus_To_Next_Control(sender as Control);
                }
                else
                {
                    if ((ViewState["MM_TDirectStockTransfer_Detail"] as DataSet).Tables[0].Rows.Count > 0)
                    {
                        BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                        ViewState["ConfirmationPostBack_ShippingWH"] = true;
                        return;
                    }
                    else
                    {
                        DataRow My_DataRow = null;
                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, txtShippingWHCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtShippingWHCode.ID, out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value), txtShippingWHCode.Text.Trim(), 0, false, true, false, true, BL_Common.Common.Enum_SituationID.Three);
                        ViewState["ImageButtonClicked"] = false;
                        hdfShippingWHID.Value = My_DataRow["ID"].ToString();
                        txtShippingWHCode.Text = My_DataRow["Code"].ToString();
                        txtShippingWHDescription.Text = My_DataRow["Description"].ToString();
                        hdfShippingWHStockIsManagedInSubDivision.Value = My_DataRow["StockIsManagedInSubDivison"].ToString();

                        if (hdfShippingWHID.Value != "")
                        {
                            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.WM_TDirectWarehouseStockTransfer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value), 0, true, true);
                            if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                            {
                                Set_Numbering_System_ViewState();
                            }
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionNumber);
                        }
                        else
                        {
                            cmbNumberingType.Items.Clear();
                            txtNumberingSystem.Text = "";
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShippingWHCode);
                        }

                        if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WM_TDirectWarehouseStockTransfer), (ViewState["MM_TDirectStockTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                        {
                            Set_Operation_Button();
                        }

                        ViewState["ShippingWHCode"] = txtShippingWHCode.Text;
                        if (Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value) != 0)
                        {
                            rqfvShippingOUCode.Enabled = false;
                        }
                        else
                        {

                            rqfvShippingOUCode.Enabled = true;
                        }
                        Set_ShippingControls();
                        SetGridControls();
                        Set_Focus_To_Next_Control(sender as Control);
                    }
                }
            }
            else
            {
                ajxmngr.Alert((ViewState["MM_TDirectStockTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
            }
        }

        protected void txtReceivingOUCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if ((ViewState["MM_TDirectStockTransfer_Detail"] as DataSet).Tables[0].Rows.Count > 0)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_ReceivingOU"] = true;
                return;
            }
            else
            {
                DataRow My_DataRow;
                //  Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtReceivingOUCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtReceivingOUCode.ID, out My_DataRow, (hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, txtReceivingOUCode.Text, false, true, BL_Common.Common.Enum_SituationID.None);

                if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectOUStockTransfer))
                {
                    
                    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtShippingOUCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtReceivingOUCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID,
                  objLogin_Information.LoginCompanyID,
                  //0,
                  objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtReceivingOUCode.Text.Trim());
                }
                else
                {
                    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_Without_UserAccess, txtShippingOUCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtReceivingOUCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID,
                   objLogin_Information.LoginCompanyID,
                   //0,
                   objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtReceivingOUCode.Text.Trim());

                }


                ViewState["ImageButtonClicked"] = false;
                hdfReceivingOUID.Value = My_DataRow["ID"].ToString();
                txtReceivingOUCode.Text = My_DataRow["Code"].ToString();
                txtReceivingOU.Text = My_DataRow["Description"].ToString();
                hdfOUCalendarStartingDate.Value = My_DataRow["OUCalendarStartingDate"].ToString();

                ViewState["ReceivingOUCode"] = txtReceivingOUCode.Text;

                Set_ReceivingControls();
                SetGridControls();
                Set_Focus_To_Next_Control(sender as Control);
            }
        }

        protected void txtReceivingWHCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if ((ViewState["MM_TDirectStockTransfer_Detail"] as DataSet).Tables[0].Rows.Count > 0)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_ReceivingWH"] = true;
                return;
            }
            else
            {
                DataRow My_DataRow;
                //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, txtReceivingWHCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtReceivingWHCode.ID, out My_DataRow);
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, txtReceivingWHCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtReceivingWHCode.ID, out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfReceivingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWHID.Value), txtReceivingWHCode.Text.Trim(), 0, false, true, false, true, BL_Common.Common.Enum_SituationID.None);

                ViewState["ImageButtonClicked"] = false;
                hdfReceivingWHID.Value = My_DataRow["ID"].ToString();
                txtReceivingWHCode.Text = My_DataRow["Code"].ToString();
                txtReceivingWHDescription.Text = My_DataRow["Description"].ToString();
                hdfReceivingWHStockIsManagedInSubDivision.Value = My_DataRow["StockIsManagedInSubDivison"].ToString();
                hdfWarehouseCalendarStartingDate.Value = My_DataRow["WHCalendarStartingDate"].ToString();

                ViewState["ReceivingWHCode"] = txtReceivingWHCode.Text;

                Set_ReceivingControls();
                SetGridControls();
                Set_Focus_To_Next_Control(sender as Control);
            }
        }

        protected void txtRefDocNumber_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) != 0)
            {
                if ((Convert.ToBoolean(ViewState["ProperReference_GetDetail"]) == true) && (ViewState["MM_TDirectStockTransfer_Detail"] as DataSet).Tables[0].Rows.Count > 0)
                {
                    BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Changing_Reference_Document]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                    ViewState["ConfirmationPostBack_RefDocNo"] = true;
                    return;
                }
                else
                {
                    DataRow My_DataRow = null;
                    if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectOUStockTransfer))
                    {

                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_OrganizationUnit, txtRefDocNumber.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNumber.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_OrganizationUnit, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value), Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value), 0, objLogin_Information.LoginReferenceID, (byte)BL_Common.Common.Enum_Common_Status.Authorize, txtRefDocNumber.Text.Trim(), Convert.ToByte(BL_Common.Common.Enum_SituationID.Three));
                    }
                    else if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WM_TDirectWarehouseStockTransfer))
                    {
                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_WareHouse, txtRefDocNumber.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNumber.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_WareHouse, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value), Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value), 0, objLogin_Information.LoginReferenceID, (byte)BL_Common.Common.Enum_Common_Status.Authorize, txtRefDocNumber.Text.Trim(), Convert.ToByte(BL_Common.Common.Enum_SituationID.Three));

                    }
                    hdfRefDocID.Value = My_DataRow["ID"].ToString();
                    hdfRefDocReferanceID.Value = My_DataRow["ReferenceID"].ToString();
                    txtRefDocNumber.Text = My_DataRow["TransactionNumber"].ToString();

                    if (My_DataRow["TransactionDate"].ToString() != "")
                    {
                        //txtRefDocDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(My_DataRow["TransactionDate"]).ToShortDateString());
                        txtRefDocDate.SelectedDate = Convert.ToDateTime(My_DataRow["TransactionDate"]);
                    }
                    else
                    {
                        txtRefDocDate.SelectedDate = null;
                    }

                    if (Convert.ToBoolean(ViewState["ImageButtonClicked"]) == true)
                    {
                        if (Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value) != 0)
                        {
                            ViewState["ProperReference_GetDetail"] = false;
                        }
                    }

                    ViewState["ImageButtonClicked"] = false;
                    ViewState["RefDocNumber"] = txtRefDocNumber.Text;
                    Set_Focus_To_Next_Control(sender as Control);
                }
            }
            else
            {
                ajxmngr.Alert((ViewState["MM_TDirectStockTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
            }
        }

        protected void txtGroupTCDCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtGroupTCDCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtGroupTCDCode.ID, out My_DataRow);
            hdfGroupTCDID.Value = My_DataRow["ID"].ToString();
            txtGroupTCDCode.Text = My_DataRow["Code"].ToString();
            txtGroupTCDDescription.Text = My_DataRow["Description"].ToString();

            ViewState["ImageButtonClicked"] = false;
            Set_Focus_To_Next_Control(txtGroupTCDCode);
        }

        protected void txtReversalNumber_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Ten, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, Convert.ToInt16(Request.QueryString["SSCID"]), txtReversalNumber.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtReversalNumber.ID, out My_DataRow);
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

        #endregion

        protected void cmbReferenceDocType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if ((Convert.ToBoolean(ViewState["ProperReference_GetDetail"]) == true) && (ViewState["MM_TDirectStockTransfer_Detail"] as DataSet).Tables[0].Rows.Count > 0)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Changing_Reference_Document]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_RefDocType"] = true;
                return;
            }
            else
            {
                ReferenceDocType_Change();
                Set_Focus_To_Next_Control(sender as Control);
                ViewState["RefDocType"] = cmbRefDocType.SelectedValue;
            }

        }

        protected void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            Reversal_Information_Related();
            Set_Focus_To_Next_Control(cmbStatus);
            if (txtRefDocNumber.Text != "")
            {
                DataSet Sql_MyDataSet = new DataSet();
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                //GetTransactionDetails(txtRefDocNumber.Text, "R");
                Sql_MyDataSet = objWS_MaterialManagement.GetTransactionNoData(txtRefDocNumber.Text);
                ViewState["RequestStockDetails"] = Sql_MyDataSet.Tables[0];

            }
        }

        protected void cmbNumberingType_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtNumberingSystem.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
            if (cmbNumberingType.SelectedValue == Convert.ToString((int)BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionNumber);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpTransactionDate);
            }
            Set_Numbering_System_ViewState();
        }

        #region Set_Numbering_System_ViewState

        private void Set_Numbering_System_ViewState()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //txtNumberingSystem.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
            if ((cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType) || (cmbNumberingType.SelectedValue == ""))
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
            }
            else if (cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ViewState["AutomaticNumberingSystem"] = false;
                lblTransactionNumber.Font.Bold = true;
                lblTransactionNumber.Font.Italic = true;
                rqfvTransactionnumber.Enabled = true;
            }
            else if (Convert.ToInt32(cmbNumberingType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))
            {
                txtNumberingSystem.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                ViewState["AutomaticNumberingSystem"] = false;
                lblTransactionNumber.Font.Bold = true;
                lblTransactionNumber.Font.Italic = true;
                rqfvTransactionnumber.Enabled = true;
            }
            else
            {
                txtNumberingSystem.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                hdfEffectiveFrom.Value = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text;
                hdfEffectiveTo.Value = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text;
                ViewState["AutomaticNumberingSystem"] = true;
                lblTransactionNumber.Font.Bold = false;
                lblTransactionNumber.Font.Italic = false;
                rqfvTransactionnumber.Enabled = false;
            }
            // Set_Focus_To_Next_Control(cmbNumberingType);
        }

        #endregion

        protected void imgbtnCompanyCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCompanyCode_TextChanged(sender, e);
        }

        #region GridEvents

        protected void grdItemInformation_CustomAggregate(object sender, GridCustomAggregateEventArgs e)
        {
            double varTotalBaseAmt = 0;

            if ((ViewState["MM_TDirectStockTransfer_Detail"] as DataSet).Tables[0].Rows.Count > 0)
            {
                foreach (DataRow row in (ViewState["MM_TDirectStockTransfer_Detail"] as DataSet).Tables[0].Rows)
                {
                    if (Convert.ToBoolean(row[pconst_grdItemInformation_Delete]) == false)
                    {
                        varTotalBaseAmt = varTotalBaseAmt + Convert.ToDouble(row[pconst_grdItemInformation_Amount]);
                    }
                }
            }
            if (e.Column.UniqueName == pconst_grdItemInformation_Amount)
            {
                e.Result = varTotalBaseAmt;
            }
        }

        protected void grdItemInformation_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdItemInformation.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdItemInformation, (ViewState["MM_TDirectStockTransfer_Detail"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectStockTransferDetail], pconst_grdItemInformation_Edit, pconst_grdItemInformation_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, null, grdItemInformation, pconst_grdItemInformation_SerialNo, pconst_grdItemInformation_ReceivedUnits, pconst_grdItemInformation_RequiredDate, pconst_grdItemInformation_ReceivingCurrentStock, pconst_grdItemInformation_ShippingCurrentStock, pconst_grdItemInformation_Packing, pconst_grdItemInformation_CreationDate, pconst_grdItemInformation_ModificationDate);
        }

        protected void grdItemInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdItemInformation.DataSource = (DataSet)ViewState["MM_TDirectStockTransfer_Detail"];
            }
        }

        protected void grdItemInformation_ItemCommand(object source, GridCommandEventArgs e)
        {
            hdfSearchComponent.Value = "";
            if (BL_Common.Form_Common_Method.Check_For_Grid_Operation_AllowedOrNot(e, Convert.ToByte(ViewState["StatusID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["StatusID"].ToString()), ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], false) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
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
                    BL_Common.Grid_Common_Function.Set_Serial_Number((ViewState["MM_TDirectStockTransfer_Detail"] as DataSet).Tables[0], pconst_grdItemInformation_Edit, pconst_grdItemInformation_Delete, pconst_grdItemInformation_SerialNo);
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

                if ((e.CommandName == RadGrid.EditCommandName) || (e.CommandName == RadGrid.DeleteCommandName))
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    //if (cmbRefDocType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    //{
                    //    ajxmngr.Alert((ViewState["MM_TDirectStockTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString());
                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                    //    e.Canceled = true;
                    //}
                    //else 
                    if (Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value) == 0 && Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value) == 0)
                    {
                        ajxmngr.Alert((ViewState["MM_TDirectStockTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShippingOUCode);
                        e.Canceled = true;
                    }
                    else if (Convert.ToInt32(hdfReceivingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOUID.Value) == 0 && Convert.ToInt32(hdfReceivingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWHID.Value) == 0)
                    {
                        ajxmngr.Alert((ViewState["MM_TDirectStockTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingOUCode);
                        e.Canceled = true;
                    }
                    else
                    {
                        if (grdItemInformation.EditItems.Count != 0 || grdItemInformation.MasterTableView.IsItemInserted == true)
                        {
                            e.Canceled = true;
                        }
                    }
                }

                if ((e.CommandName == RadGrid.CancelCommandName) || (e.CommandName == RadGrid.InitInsertCommandName))
                {
                    ViewState["DirectStockTransfer_Detail_SerialNo"] = 0;
                }
                if (e.CommandName != RadGrid.PerformInsertCommandName)
                {
                    ViewState["DirectStockTransfer_Detail_SerialNo"] = 0;
                }
                if ((e.CommandName == RadGrid.CancelCommandName))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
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
                int varModuleDetailID, varModuleReferenceID;

                (item[pconst_grdItemInformation_SerialNo].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_SerialNo].Controls[0] as TextBox).TabIndex = -1;
                (item[pconst_grdItemInformation_SerialNo].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).TabIndex = -1;
                (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdItemInformation_SerialNo].Controls[0] as TextBox).Text = (grdItemInformation.Items.Count + 1).ToString();
                (item[pconst_grdItemInformation_ShippingCurrentStock].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_ShippingCurrentStock].Controls[0] as TextBox).TabIndex = -1;
                (item[pconst_grdItemInformation_ShippingCurrentStock].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdItemInformation_ShippingCurrentStock].Controls[0] as TextBox).Text = "0";

                (item[pconst_grdItemInformation_ReceivingCurrentStock].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_ReceivingCurrentStock].Controls[0] as TextBox).TabIndex = -1;
                (item[pconst_grdItemInformation_ReceivingCurrentStock].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdItemInformation_ReceivingCurrentStock].Controls[0] as TextBox).Text = "0";

                (item[pconst_grdItemInformation_Packing].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_Packing].Controls[0] as TextBox).TabIndex = -1;
                (item[pconst_grdItemInformation_Packing].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                if ((item[pconst_grdItemInformation_Packing].Controls[0] as TextBox).Text == "")
                {
                    (item[pconst_grdItemInformation_Packing].Controls[0] as TextBox).Text = "0";
                }

                (item[pconst_grdItemInformation_ConsumableUnits].Controls[0] as RadNumericTextBox).ReadOnly = true; //Srinivas
                (item[pconst_grdItemInformation_ConsumableUnits].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.None; //Srinivas

                //(item[pconst_grdItemInformation_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_CreationDate].Controls[0] as TextBox).TabIndex = -1;
                //(item[pconst_grdItemInformation_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdItemInformation_ModificationDate].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_ModificationDate].Controls[0] as TextBox).TabIndex = -1;
                //(item[pconst_grdItemInformation_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                // (item[pconst_grdItemInformation_RequiredDate].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_RequiredDate].Controls[0] as TextBox).TabIndex = -1;
                //(item[pconst_grdItemInformation_RequiredDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                //New Changes As per Shelves Inventory on 17.10.2018 By Vivek
                (item[pconst_grdItemInformation_ShelvesCode].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_ShelvesCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdItemInformation_Shelves].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_Shelves].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                if (Convert.ToByte((item[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedValue) == 0)
                {
                    (item[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_Itemtype);
                }

                if (Convert.ToByte((item[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedValue) != 0)
                {
                    if (Convert.ToByte((item[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
                    {

                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName = pconst_grdItemInformation_ItemID;
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = pconst_grdItemInformation_Item.Remove(pconst_grdItemInformation_Item.Length - 1);
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName = pconst_grdItemInformation_Item1.Remove(pconst_grdItemInformation_Item1.Length - 1);

                        //(item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = false;
                        //(item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                        //(item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).TabIndex = 0;

                        (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).ReadOnly = true;
                        (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName].Controls[0] as TextBox).ReadOnly = true;

                        (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                        (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                        (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).TabIndex = -1;
                        (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName].Controls[0] as TextBox).TabIndex = -1;

                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockTypeID].UniqueName = pconst_grdItemInformation_StockTypeID;
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockSubTypeID].UniqueName = pconst_grdItemInformation_StockSubTypeID;
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName = pconst_grdItemInformation_StockStatusID;

                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockTypeID].HeaderStyle.Font.Bold = true;
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockSubTypeID].HeaderStyle.Font.Bold = true;
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].HeaderStyle.Font.Bold = true;

                        (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName].Controls[0] as RadComboBox).AutoPostBack = true;

                        //(item[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).Enabled = true;
                        //(item[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).Enabled = true;
                        //(item[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).Enabled = true;

                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdItemInformation_BarcodeNo].Controls[0] as TextBox));

                    }
                    else
                    {
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName = pconst_grdItemInformation_ItemID.Remove(pconst_grdItemInformation_ItemID.Length - 1);
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = pconst_grdItemInformation_Item;

                        if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                        {
                            grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName = pconst_grdItemInformation_Item1;
                        }

                        //(item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = true;
                        //(item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                        //(item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).TabIndex = -1;

                        (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).ReadOnly = false;
                        (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName].Controls[0] as TextBox).ReadOnly = false;

                        (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).TabIndex = 0;
                        (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName].Controls[0] as TextBox).TabIndex = 0;

                        (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                        (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;

                        (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName].Controls[0] as RadComboBox).AutoPostBack = false;

                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockTypeID].UniqueName = pconst_grdItemInformation_StockTypeID.Remove(pconst_grdItemInformation_StockTypeID.Length - 1);
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockSubTypeID].UniqueName = pconst_grdItemInformation_StockSubTypeID.Remove(pconst_grdItemInformation_StockSubTypeID.Length - 1);
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName = pconst_grdItemInformation_StockStatusID.Remove(pconst_grdItemInformation_StockStatusID.Length - 1);

                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockTypeID].HeaderStyle.Font.Bold = false;
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockSubTypeID].HeaderStyle.Font.Bold = false;
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].HeaderStyle.Font.Bold = false;

                        (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockTypeID].UniqueName].Controls[0] as RadComboBox).Enabled = false;
                        (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockSubTypeID].UniqueName].Controls[0] as RadComboBox).Enabled = false;
                        (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName].Controls[0] as RadComboBox).Enabled = false;

                        (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockTypeID].UniqueName].Controls[0] as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                        (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockSubTypeID].UniqueName].Controls[0] as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                        (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName].Controls[0] as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdItemInformation_Item].Controls[0] as TextBox));
                    }
                }
                else
                {
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName = pconst_grdItemInformation_ItemID.Remove(pconst_grdItemInformation_ItemID.Length - 1);
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = pconst_grdItemInformation_Item.Remove(pconst_grdItemInformation_Item.Length - 1);
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName = pconst_grdItemInformation_Item1.Remove(pconst_grdItemInformation_Item1.Length - 1);


                    (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName].Controls[0] as RadNumericTextBox).Text = "";
                    (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = "";
                    (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).Text = "";
                    (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName].Controls[0] as TextBox).Text = "";

                    //(item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = false;
                    (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).ReadOnly = false;
                    (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName].Controls[0] as TextBox).ReadOnly = false;

                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockTypeID].UniqueName = pconst_grdItemInformation_StockTypeID.Remove(pconst_grdItemInformation_StockTypeID.Length - 1);
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockSubTypeID].UniqueName = pconst_grdItemInformation_StockSubTypeID.Remove(pconst_grdItemInformation_StockSubTypeID.Length - 1);
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName = pconst_grdItemInformation_StockStatusID.Remove(pconst_grdItemInformation_StockStatusID.Length - 1);

                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockTypeID].HeaderStyle.Font.Bold = false;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockSubTypeID].HeaderStyle.Font.Bold = false;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].HeaderStyle.Font.Bold = false;

                    (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockTypeID].UniqueName].Controls[0] as RadComboBox).Enabled = false;
                    (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockSubTypeID].UniqueName].Controls[0] as RadComboBox).Enabled = false;
                    (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName].Controls[0] as RadComboBox).Enabled = false;

                    (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockTypeID].UniqueName].Controls[0] as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockSubTypeID].UniqueName].Controls[0] as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName].Controls[0] as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                    (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName].Controls[0] as RadComboBox).AutoPostBack = false;

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox));
                }

                if (Convert.ToByte((item[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedValue) == (byte)BL_Common.Common.Enum_Auto_mm_Itemtype.Regular)
                {
                    if (Convert.ToByte((item[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).SelectedValue) == 0)
                    {
                        (item[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectCompanyStockTransfer, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stocktype);
                        BL_Common.Grid_Common_Function.Set_StockSubType(item, Convert.ToByte((item[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).SelectedValue), pconst_grdItemInformation_StockSubTypeID);
                    }

                    if (Convert.ToByte((item[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue) == 0)
                    {
                        (item[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectCompanyStockTransfer, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_StockSubType);
                    }

                    if (Convert.ToByte((item[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue) == 0)
                    {
                        (item[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectCompanyStockTransfer, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stockstatus);
                    }

                    (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName].Controls[0] as RadComboBox).AutoPostBack = true;
                }
                else
                {
                    (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName].Controls[0] as RadComboBox).AutoPostBack = false;
                }

                (item[pconst_grdItemInformation_Rate].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 2;
                (item[pconst_grdItemInformation_Rate].Controls[0] as RadNumericTextBox).MinValue = 0;
                (item[pconst_grdItemInformation_Rate].Controls[0] as RadNumericTextBox).MaxValue = 922337203685476.5807;

                (item[pconst_grdItemInformation_StandardCost].Controls[0] as RadNumericTextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_StandardCost].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdItemInformation_Amount].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_Amount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdItemInformation_Rate].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptArrowKeys = false;
                (item[pconst_grdItemInformation_Rate].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptMouseWheel = false;

                (item[pconst_grdItemInformation_Rate].Controls[0] as RadNumericTextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_Rate].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.None;

                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (item[pconst_grdItemInformation_BarcodeNo].Controls[0] as TextBox), (item[pconst_grdItemInformation_Remark].Controls[0] as TextBox));


                ViewState["DirectStockTransfer_Detail_SerialNo"] = grdItemInformation.Items.Count + 1;

                varModuleDetailID = Convert.ToInt32((item[pconst_grdItemInformation_DirectStockTransferDetailID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdItemInformation_DirectStockTransferDetailID].Controls[0] as RadNumericTextBox).Text);
                varModuleReferenceID = Convert.ToInt32((item[pconst_grdItemInformation_ReferenceID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdItemInformation_ReferenceID].Controls[0] as RadNumericTextBox).Text);



                if (Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value) != 0)
                {
                    (item[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).Enabled = false;
                    //(item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = true;
                    (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).ReadOnly = true;
                    (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName].Controls[0] as TextBox).ReadOnly = true;
                    (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockTypeID].UniqueName].Controls[0] as RadComboBox).Enabled = false;
                    (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockSubTypeID].UniqueName].Controls[0] as RadComboBox).Enabled = false;
                    (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName].Controls[0] as RadComboBox).Enabled = false;
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdItemInformation_UOM].Controls[0] as TextBox));
                    }
                }

                if ((item[pconst_grdItemInformation_RequiredDate].Controls[0] as TextBox).Text != "")
                {
                    (item[pconst_grdItemInformation_RequiredDate].Controls[0] as TextBox).Text = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (item[pconst_grdItemInformation_RequiredDate].Controls[0] as TextBox).Text)).ToShortDateString();
                }
                DataRow My_DataRow = null; DataSet My_DataSet = new DataSet();

                if ((item[pconst_grdItemInformation_ReceivingStorageLocationCode].Controls[0] as TextBox).Text == "")
                {

                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location, "", false, Convert.ToBoolean(true), HttpUtility.UrlEncode(pconst_grdItemInformation_ReceivingStorageLocationCode.ToString()), out My_DataRow,
                        0, "", Convert.ToInt32(hdfReceivingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOUID.Value), false, false, BL_Common.Common.Enum_SituationID.Two);

                    (item[pconst_grdItemInformation_ReceivingStorageLocationID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                    (item[pconst_grdItemInformation_ReceivingStorageLocationCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                    (item[pconst_grdItemInformation_ReceivingStorageLocation].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
                }

                if ((item[pconst_grdItemInformation_ShippingStorageLocationCode].Controls[0] as TextBox).Text == "")
                {
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location, "", false, Convert.ToBoolean(true), HttpUtility.UrlEncode(pconst_grdItemInformation_ShippingStorageLocationCode.ToString()), out My_DataRow,
                                   0, "", Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value), false, false, BL_Common.Common.Enum_SituationID.Two);

                    (item[pconst_grdItemInformation_ShippingStorageLocationID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                    (item[pconst_grdItemInformation_ShippingStorageLocationCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                    (item[pconst_grdItemInformation_ShippingStorageLocation].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
                }
                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, item, grdItemInformation, pconst_grdItemInformation_SerialNo, pconst_grdItemInformation_ReceivedUnits, pconst_grdItemInformation_RequiredDate, pconst_grdItemInformation_ReceivingCurrentStock, pconst_grdItemInformation_ShippingCurrentStock, pconst_grdItemInformation_Packing, pconst_grdItemInformation_CreationDate, pconst_grdItemInformation_ModificationDate);
            }
            if (e.Item is GridCommandItem)
            {
                //BL_Common.MultiLanguage.Get_OtherLanguage_DetailText(Session, (ViewState["MM_TDirectStockTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], (e.Item as GridCommandItem), (byte)BL_Common.Common.Auto_Commom_ControlState.Zero);
                hdfFixedColumnText1.Value = pconst_grdItemInformation_ItemCode + "," + pconst_grdItemInformation_Item + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            }
        }

        protected void grdItemInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                BL_Common.Grid_Common_Function.Set_Numeric_Fields_Attribute_For_Arabic_Conversion(Session, false, (e.Item as GridEditableItem), grdItemInformation, pconst_grdItemInformation_ReceivedUnits);
                Session["ItemInformationCommon"] = e;
                //((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).AutoPostBack = true;
                //((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtItem_TextChanged); ;
                //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                //((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).AutoPostBack = true;
                //((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbItemType_SelectedIndexChanged);

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    //((e.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).AutoPostBack = true;
                    //((e.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtUOM_TextChanged);
                    //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_UOMCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);


                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ShippingStorageLocationCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ShippingStorageLocationCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtShippingStorageLocationCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location, ((e.Item as GridEditableItem)[pconst_grdItemInformation_ShippingStorageLocationCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_ShippingStorageLocationCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);



                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ShippingStorageSectionCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ShippingStorageSectionCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtShippingStorageSectionCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageSection, ((e.Item as GridEditableItem)[pconst_grdItemInformation_ShippingStorageSectionCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_ShippingStorageSectionCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);


                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ShippingStorageBinCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ShippingStorageBinCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtShippingStorageBinCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageBin, ((e.Item as GridEditableItem)[pconst_grdItemInformation_ShippingStorageBinCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_ShippingStorageBinCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);


                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingStorageLocationCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingStorageLocationCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtReceivingStorageLocationCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location, ((e.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingStorageLocationCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_ReceivingStorageLocationCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingStorageSectionCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingStorageSectionCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtReceivingStorageSectionCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageSection, ((e.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingStorageSectionCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_ReceivingStorageSectionCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);


                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingStorageBinCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingStorageBinCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtReceivingStorageBinCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageBin, ((e.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingStorageBinCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_ReceivingStorageBinCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox).TextChanged += new EventHandler(txtUOM_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_UOMCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ShippingStorageLocation].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ShippingStorageLocation].Controls[0] as TextBox).TextChanged += new EventHandler(txtShippingStorageLocationCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location, ((e.Item as GridEditableItem)[pconst_grdItemInformation_ShippingStorageLocation].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_ShippingStorageLocationCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);



                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ShippingStorageSection].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ShippingStorageSection].Controls[0] as TextBox).TextChanged += new EventHandler(txtShippingStorageSectionCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageSection, ((e.Item as GridEditableItem)[pconst_grdItemInformation_ShippingStorageSection].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_ShippingStorageSectionCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);


                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ShippingStorageBin].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ShippingStorageBin].Controls[0] as TextBox).TextChanged += new EventHandler(txtShippingStorageBinCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageBin, ((e.Item as GridEditableItem)[pconst_grdItemInformation_ShippingStorageBin].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_ShippingStorageBinCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);


                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingStorageLocation].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingStorageLocation].Controls[0] as TextBox).TextChanged += new EventHandler(txtReceivingStorageLocationCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location, ((e.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingStorageLocation].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_ReceivingStorageLocationCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);



                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingStorageSection].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingStorageSection].Controls[0] as TextBox).TextChanged += new EventHandler(txtReceivingStorageSectionCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageSection, ((e.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingStorageSection].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_ReceivingStorageSectionCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);


                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingStorageBin].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingStorageBin].Controls[0] as TextBox).TextChanged += new EventHandler(txtReceivingStorageBinCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageBin, ((e.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingStorageBin].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_ReceivingStorageBinCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                }
                ((e.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockTypeID].UniqueName].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockTypeID].UniqueName].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbStockType_SelectedIndexChanged);

                ((e.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbStockStatus_SelectedIndexChanged);


                ((e.Item as GridEditableItem)[pconst_grdItemInformation_BarcodeNo].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdItemInformation_BarcodeNo].Controls[0] as TextBox).TextChanged += new EventHandler(txtItem_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_BarcodeNo].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, ((e.Item as GridEditableItem)[pconst_grdItemInformation_BarcodeNo].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_BarcodeNo.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                ((e.Item as GridEditableItem)[pconst_grdItemInformation_ReceivedUnits].Controls[0] as RadNumericTextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdItemInformation_ReceivedUnits].Controls[0] as RadNumericTextBox).TextChanged += new EventHandler(txtUnits_TextChanged);

            }

        }

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varRowIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (varColumnUniqueName == pconst_grdItemInformation_ItemNatureID)
                {
                    ajxmngr.Alert((ViewState["MM_TDirectStockTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varRowIndex, pconst_grdItemInformation_ItemNatureID, false);
                }

                if (varColumnUniqueName == pconst_grdItemInformation_ItemID)
                {
                    ajxmngr.Alert((ViewState["MM_TDirectStockTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varRowIndex, pconst_grdItemInformation_ItemCode, false);
                }

                if (varColumnUniqueName == pconst_grdItemInformation_Item)
                {
                    ajxmngr.Alert((ViewState["MM_TDirectStockTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varRowIndex, pconst_grdItemInformation_Item, false);
                }

                if (varColumnUniqueName == pconst_grdItemInformation_UOMID)
                {
                    ajxmngr.Alert((ViewState["MM_TDirectStockTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varRowIndex, pconst_grdItemInformation_UOMCode, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varRowIndex, pconst_grdItemInformation_UOM, false);
                    }
                }

                if (varColumnUniqueName == pconst_grdItemInformation_ReceivedUnits)
                {
                    ajxmngr.Alert((ViewState["MM_TDirectStockTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varRowIndex, pconst_grdItemInformation_ReceivedUnits, false);
                }

                if (varColumnUniqueName == pconst_grdItemInformation_Rate)
                {
                    ajxmngr.Alert((ViewState["MM_TDirectStockTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varRowIndex, pconst_grdItemInformation_Rate, false);
                }

                if (varColumnUniqueName == pconst_grdItemInformation_ShippingStorageLocationID)
                {
                    ajxmngr.Alert((ViewState["MM_TDirectStockTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varRowIndex, pconst_grdItemInformation_ShippingStorageLocationCode, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varRowIndex, pconst_grdItemInformation_ShippingStorageLocation, false);
                    }
                }

                if (varColumnUniqueName == pconst_grdItemInformation_ShippingStorageSectionID)
                {
                    ajxmngr.Alert((ViewState["MM_TDirectStockTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFive]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varRowIndex, pconst_grdItemInformation_ShippingStorageSectionCode, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varRowIndex, pconst_grdItemInformation_ShippingStorageSection, false);
                    }
                }

                if (varColumnUniqueName == pconst_grdItemInformation_ReceivingStorageLocationID)
                {
                    ajxmngr.Alert((ViewState["MM_TDirectStockTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varRowIndex, pconst_grdItemInformation_ReceivingStorageLocationCode, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varRowIndex, pconst_grdItemInformation_ReceivingStorageLocation, false);
                    }
                }

                if (varColumnUniqueName == pconst_grdItemInformation_ReceivingStorageSectionID)
                {
                    ajxmngr.Alert((ViewState["MM_TDirectStockTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyNine]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varRowIndex, pconst_grdItemInformation_ReceivingStorageSectionCode, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varRowIndex, pconst_grdItemInformation_ReceivingStorageSection, false);
                    }
                }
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
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["MM_TDirectStockTransfer_Detail"];
                    ViewState["MM_TDirectStockTransfer_Detail_Dataset_Compare"] = (ViewState["MM_TDirectStockTransfer_Detail"] as DataSet).Copy();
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
                                ViewState["Detail_Info_Changed"] = true;
                                DataSet_Row[pconst_grdItemInformation_Delete] = false;
                                DataSet_Row[pconst_grdItemInformation_DirectStockTransferDetailID] = 0;

                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                                ViewState["MM_TDirectStockTransfer_Detail"] = SQL_MyDataSet_Detail_Information;
                                grdItemInformation.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdItemInformation_Edit] = true;
                                ViewState["MM_TDirectStockTransfer_Detail"] = SQL_MyDataSet_Detail_Information;
                            }
                            if (Convert.ToInt16(cmbRefDocType.SelectedValue) == 0)
                            {
                                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdItemInformation.Items.Count + " );", true);
                            }
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["MM_TDirectStockTransfer_Detail"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdItemInformation_Delete] = !Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdItemInformation_Delete]);
                    ViewState["MM_TDirectStockTransfer_Detail"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch
            {
                e.Canceled = true;
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        protected void cmbInvoice_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            cmbInvoice_Top.SelectedValue = cmbInvoice.SelectedValue;
        }

        protected void cmbInvoice_Top_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            cmbInvoice.SelectedValue = cmbInvoice_Top.SelectedValue;
        }

        protected void cmbItemType_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToByte((sender as RadComboBox).SelectedValue) != 0)
            {
                if (Convert.ToByte((sender as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
                {

                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName = pconst_grdItemInformation_ItemID;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = pconst_grdItemInformation_Item.Remove(pconst_grdItemInformation_Item.Length - 1);
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName = pconst_grdItemInformation_Item1.Remove(pconst_grdItemInformation_Item1.Length - 1);

                    (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = false;
                    (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).ReadOnly = true;
                    (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName].Controls[0] as TextBox).ReadOnly = true;

                    (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                    (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                    (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).TabIndex = 0;
                    (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).TabIndex = -1;
                    (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName].Controls[0] as TextBox).TabIndex = -1;

                    if (Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value) == 0)
                    {
                        (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName].Controls[0] as RadNumericTextBox).Text = "";
                        (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName].Controls[0] as TextBox).Text = "";
                    }

                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockTypeID].UniqueName = pconst_grdItemInformation_StockTypeID;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockSubTypeID].UniqueName = pconst_grdItemInformation_StockSubTypeID;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName = pconst_grdItemInformation_StockStatusID;

                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockTypeID].HeaderStyle.Font.Bold = true;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockSubTypeID].HeaderStyle.Font.Bold = true;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].HeaderStyle.Font.Bold = true;

                    (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName].Controls[0] as RadComboBox).AutoPostBack = true;

                    (varGridEditableItem[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).Enabled = true;
                    (varGridEditableItem[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).Enabled = true;
                    (varGridEditableItem[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).Enabled = true;

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox));

                }
                else
                {
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName = pconst_grdItemInformation_ItemID.Remove(pconst_grdItemInformation_ItemID.Length - 1);
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = pconst_grdItemInformation_Item;

                    if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                    {
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName = pconst_grdItemInformation_Item1;
                    }

                    if (Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value) == 0)
                    {
                        (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName].Controls[0] as RadNumericTextBox).Text = "";
                        (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName].Controls[0] as TextBox).Text = "";
                    }
                    (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = true;
                    (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).ReadOnly = false;
                    (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName].Controls[0] as TextBox).ReadOnly = false;

                    (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                    (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;

                    (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).TabIndex = -1;
                    (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).TabIndex = 0;
                    (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName].Controls[0] as TextBox).TabIndex = 0;

                    (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName].Controls[0] as RadComboBox).AutoPostBack = false;

                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockTypeID].UniqueName = pconst_grdItemInformation_StockTypeID.Remove(pconst_grdItemInformation_StockTypeID.Length - 1);
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockSubTypeID].UniqueName = pconst_grdItemInformation_StockSubTypeID.Remove(pconst_grdItemInformation_StockSubTypeID.Length - 1);
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName = pconst_grdItemInformation_StockStatusID.Remove(pconst_grdItemInformation_StockStatusID.Length - 1);

                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockTypeID].HeaderStyle.Font.Bold = false;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockSubTypeID].HeaderStyle.Font.Bold = false;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].HeaderStyle.Font.Bold = false;

                    (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockTypeID].UniqueName].Controls[0] as RadComboBox).Enabled = false;
                    (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockSubTypeID].UniqueName].Controls[0] as RadComboBox).Enabled = false;
                    (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName].Controls[0] as RadComboBox).Enabled = false;

                    (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockTypeID].UniqueName].Controls[0] as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockSubTypeID].UniqueName].Controls[0] as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName].Controls[0] as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox));
                }
            }
            else
            {
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName = pconst_grdItemInformation_ItemID.Remove(pconst_grdItemInformation_ItemID.Length - 1);
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = pconst_grdItemInformation_Item.Remove(pconst_grdItemInformation_Item.Length - 1);
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName = pconst_grdItemInformation_Item1.Remove(pconst_grdItemInformation_Item1.Length - 1);


                (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName].Controls[0] as TextBox).Text = "";

                (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = false;
                (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).ReadOnly = false;
                (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName].Controls[0] as TextBox).ReadOnly = false;

                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockTypeID].UniqueName = pconst_grdItemInformation_StockTypeID.Remove(pconst_grdItemInformation_StockTypeID.Length - 1);
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockSubTypeID].UniqueName = pconst_grdItemInformation_StockSubTypeID.Remove(pconst_grdItemInformation_StockSubTypeID.Length - 1);
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName = pconst_grdItemInformation_StockStatusID.Remove(pconst_grdItemInformation_StockStatusID.Length - 1);

                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockTypeID].HeaderStyle.Font.Bold = false;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockSubTypeID].HeaderStyle.Font.Bold = false;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].HeaderStyle.Font.Bold = false;

                (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockTypeID].UniqueName].Controls[0] as RadComboBox).Enabled = false;
                (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockSubTypeID].UniqueName].Controls[0] as RadComboBox).Enabled = false;
                (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName].Controls[0] as RadComboBox).Enabled = false;

                (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockTypeID].UniqueName].Controls[0] as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockSubTypeID].UniqueName].Controls[0] as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName].Controls[0] as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName].Controls[0] as RadComboBox).AutoPostBack = false;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox));
            }
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                ViewState["SearchComponentButtonClicked"] = true;
                GridItemEventArgs e1 = (GridItemEventArgs)Session["ItemInformationCommon"];

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem))
                {
                    txtItem_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox), e);
                }

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom))
                {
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
                    if (Convert.ToString(HttpUtility.UrlDecode(varGridSearchComponent[3]) == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : HttpUtility.UrlDecode(varGridSearchComponent[3])) == Convert.ToString(pconst_grdItemInformation_ShippingStorageLocationCode))
                    {
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            txtShippingStorageLocationCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ShippingStorageLocationCode].Controls[0] as TextBox), e);
                        }
                        else
                        {
                            txtShippingStorageLocationCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ShippingStorageLocation].Controls[0] as TextBox), e);
                        }
                    }
                    else
                    {
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            txtReceivingStorageLocationCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingStorageLocationCode].Controls[0] as TextBox), e);
                        }
                        else
                        {
                            txtReceivingStorageLocationCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingStorageLocation].Controls[0] as TextBox), e);
                        }
                    }

                }

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageSection))
                {
                    if (Convert.ToString(HttpUtility.UrlDecode(varGridSearchComponent[3]) == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : HttpUtility.UrlDecode(varGridSearchComponent[3])) == Convert.ToString(pconst_grdItemInformation_ShippingStorageSectionCode))
                    {
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            txtShippingStorageSectionCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ShippingStorageSectionCode].Controls[0] as TextBox), e);
                        }
                        else
                        {
                            txtShippingStorageSectionCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ShippingStorageSection].Controls[0] as TextBox), e);
                        }
                    }
                    else
                    {
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            txtReceivingStorageSectionCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingStorageSectionCode].Controls[0] as TextBox), e);
                        }
                        else
                        {
                            txtReceivingStorageSectionCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingStorageSection].Controls[0] as TextBox), e);
                        }
                    }

                }
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageBin))
                {
                    if (Convert.ToString(HttpUtility.UrlDecode(varGridSearchComponent[3]) == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : HttpUtility.UrlDecode(varGridSearchComponent[3])) == Convert.ToString(pconst_grdItemInformation_ShippingStorageBinCode))
                    {
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            txtShippingStorageBinCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ShippingStorageBinCode].Controls[0] as TextBox), e);
                        }
                        else
                        {
                            txtShippingStorageBinCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ShippingStorageBin].Controls[0] as TextBox), e);
                        }
                    }
                    else
                    {
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            txtReceivingStorageBinCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingStorageBinCode].Controls[0] as TextBox), e);
                        }
                        else
                        {
                            txtReceivingStorageBinCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingStorageBin].Controls[0] as TextBox), e);
                        }
                    }
                }
            }
        }
        private void SearchForStorage(int varItemID, GridEditableItem varGridEditableItem)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow1 = null;
            DataRow My_DataRow2 = null;
            DataRow My_DataRow3 = null;
            DataRow My_DataRow4 = null;

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Eight, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem_Configuration, "", false, true, HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow3, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem_Configuration, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectOUStockTransfer, Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value), 0, Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue), Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text), BL_Common.Common.Enum_SituationID.Eight);
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Eight, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem_Configuration, (sender as TextBox).Text.ToString(), false, true, HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem_Configuration, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, Convert.ToInt16(Request.QueryString["SSCID"]), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue), Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text), BL_Common.Common.Enum_SituationID.Eight);
            (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ShippingStorageLocationID].UniqueName].Controls[0] as RadNumericTextBox).Text = My_DataRow3["PreferedStorageLocationID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_ShippingStorageLocationCode].Controls[0] as TextBox).Text = My_DataRow3["PreferedStorageLocationCode"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_ShippingStorageLocation].Controls[0] as TextBox).Text = My_DataRow3["PreferedStorageLocation"].ToString();

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Eight, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem_Configuration, "", false, true, HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow4, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem_Configuration, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectOUStockTransfer, Convert.ToInt32(hdfReceivingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOUID.Value), 0, Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue), Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text), BL_Common.Common.Enum_SituationID.Eight);

            (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReceivingStorageLocationID].UniqueName].Controls[0] as RadNumericTextBox).Text = My_DataRow4["PreferedStorageLocationID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_ReceivingStorageLocationCode].Controls[0] as TextBox).Text = My_DataRow4["PreferedStorageLocationCode"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_ReceivingStorageLocation].Controls[0] as TextBox).Text = My_DataRow4["PreferedStorageLocation"].ToString();


            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Eight, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, "", false, true, HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow1, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value), 0, 0, 0, Convert.ToByte((varGridEditableItem[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue), varItemID, "", false, false, 0, 0, 0, BL_Common.Common.Enum_SituationID.Eight);
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Eight, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, "", false, true, HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow2, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfReceivingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWHID.Value), 0, 0, 0, Convert.ToByte((varGridEditableItem[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue), varItemID, "", false, false, 0, 0, 0, BL_Common.Common.Enum_SituationID.Eight);

            (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ShippingStorageSectionID].UniqueName].Controls[0] as RadNumericTextBox).Text = My_DataRow1["StorageSectionID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_ShippingStorageSectionCode].Controls[0] as TextBox).Text = My_DataRow1["StorageSectionCode"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_ShippingStorageSection].Controls[0] as TextBox).Text = My_DataRow1["StorageSection"].ToString();

            (varGridEditableItem[pconst_grdItemInformation_ShippingStorageBinID].Controls[0] as RadNumericTextBox).Text = My_DataRow1["StorageBinID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_ShippingStorageBinCode].Controls[0] as TextBox).Text = My_DataRow1["StorageBinCode"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_ShippingStorageBin].Controls[0] as TextBox).Text = My_DataRow1["StorageBin"].ToString();

            (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReceivingStorageSectionID].UniqueName].Controls[0] as RadNumericTextBox).Text = My_DataRow2["StorageSectionID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_ReceivingStorageSectionCode].Controls[0] as TextBox).Text = My_DataRow2["StorageSectionCode"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_ReceivingStorageSection].Controls[0] as TextBox).Text = My_DataRow2["StorageSection"].ToString();

            (varGridEditableItem[pconst_grdItemInformation_ReceivingStorageBinID].Controls[0] as RadNumericTextBox).Text = My_DataRow2["StorageBinID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_ReceivingStorageBinCode].Controls[0] as TextBox).Text = My_DataRow2["StorageBinCode"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_ReceivingStorageBin].Controls[0] as TextBox).Text = My_DataRow2["StorageBin"].ToString();


        }

        #region GridTextChanged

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
            Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_BarcodeshelvesID].Controls[0] as RadNumericTextBox).Text)) == true)
            {
                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varGridEditableItem.ItemIndex, pconst_grdItemInformation_ShippingStorageLocation, true);
            }
        }

        private bool CheckforAvailable_Units(GridEditableItem varGridEditableItem, RadNumericTextBox txt, int varIndex, int varBarcodeID, int varBarcodeDetailID, string BarcodeNo, int varItemID, decimal varUnits
            , int shelvesID, int BarcodeshelvesID)
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["MM_TDirectStockTransfer_Detail"];
                object var;
                //var = SQL_MyDataSet_Detail_Information.Tables[0].Compute("sum(ReceivedUnits)", "Delete = false and BarcodeNo = '" + BarcodeNo + "'");
                var = SQL_MyDataSet_Detail_Information.Tables[0].Compute("sum(ReceivedUnits)", "Delete = false and BarcodeNo = '" + BarcodeNo + "' and BarcodeshelvesID = " + BarcodeshelvesID + "");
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
                    varItemID, 0, shelvesID, BarcodeshelvesID));


                if (varReturnValue == 0 || (varUnits > varReturnValue && varReturnValue != 0))
                {
                    ajxmngr.Alert("Not enough units to consume");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varIndex, pconst_grdItemInformation_ReceivedUnits, true);
                    txt.Text = "";
                    return false;
                }
                else
                {
                    (varGridEditableItem[pconst_grdItemInformation_Amount].Controls[0] as TextBox).Text =
               (
               Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as RadNumericTextBox).Text == "" ? "0" :
               (varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as RadNumericTextBox).Text) *
               Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_ReceivedUnits].Controls[0] as RadNumericTextBox).Text == "" ? "0" :
               (varGridEditableItem[pconst_grdItemInformation_ReceivedUnits].Controls[0] as RadNumericTextBox).Text)
               ).ToString();
                }
            }
            catch
            {
                return false;
            }
            objWS_MaterialManagement.Dispose();
            return true;

        }




        protected void txtItem_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataTable myDataTable;
            DataRow My_DataRow;
            LinkButton lnkbtnAttribute = new LinkButton();
            //added by Sudhir
            string msg1 = BL_Common.Form_Common_Method.MM_Consumption_Check_Barcode(Session, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfShippingOUID.Value == "" ? "0" : hdfShippingOUID.Value),
                 0, (sender as TextBox).Text.Trim(), (int)BL_Common.Common.Enum_SituationID.TwentyFour);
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
                (varGridEditableItem["Item"].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_ConsumedUnits].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_ConsumableUnits].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_UOM].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked = Convert.ToBoolean("false");
                (varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_ReceivedUnits].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_TransactionDate].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_Amount].Controls[0] as TextBox).Text = "0";

                (varGridEditableItem[pconst_grdItemInformation_ShelvesID].Controls[0] as RadNumericTextBox).Text = ""; //New Changes As per Shelves Inventory on 17.10.2018 By Vivek
                (varGridEditableItem[pconst_grdItemInformation_ShelvesCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_Shelves].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_BarcodeshelvesID].Controls[0] as RadNumericTextBox).Text = "";
                return;
            }
            //
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.TwentyFour, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem_Barcode, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow,
            objLogin_Information.LoginCompanyID, 0, Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value), 0, 0, 0, 0, (sender as TextBox).Text.Trim(), false, false, 0, 0, 0, BL_Common.Common.Enum_SituationID.TwentyFour);

            (varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_BarcodeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["BarcodeID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_BarcodeDetailID].Controls[0] as RadNumericTextBox).Text = My_DataRow["BarcodeDetailID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_BarcodeNo].Controls[0] as TextBox).Text = My_DataRow["BarcodeNo"].ToString();
            (varGridEditableItem["Item"].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_ConsumedUnits].Controls[0] as RadNumericTextBox).Text = My_DataRow["ConsumedUnits"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_ConsumableUnits].Controls[0] as RadNumericTextBox).Text = My_DataRow["AvailableUnits"].ToString();//Srinivas
            (varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text = My_DataRow["BaseUOMID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).Text = My_DataRow["BaseUOMCode"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_UOM].Controls[0] as TextBox).Text = My_DataRow["BaseUOM"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["DecimalAllowed"].ToString() == "" ? "false" : My_DataRow["DecimalAllowed"].ToString());
            (varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as RadNumericTextBox).Text = My_DataRow["Rate"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_ReceivedUnits].Controls[0] as RadNumericTextBox).Text = My_DataRow["ConsumableUnits"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_TransactionDate].Controls[0] as TextBox).Text = My_DataRow["TransactionDate1"].ToString();

            (varGridEditableItem[pconst_grdItemInformation_Amount].Controls[0] as TextBox).Text =
               (
               Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as RadNumericTextBox).Text == "" ? "0" :
               (varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as RadNumericTextBox).Text) *
               Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_ReceivedUnits].Controls[0] as RadNumericTextBox).Text == "" ? "0" :
               (varGridEditableItem[pconst_grdItemInformation_ReceivedUnits].Controls[0] as RadNumericTextBox).Text)
               ).ToString();
            //New Changes As per Shelves Inventory on 17.10.2018 By Vivek
            (varGridEditableItem[pconst_grdItemInformation_ShelvesID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ShelvesID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_ShelvesCode].Controls[0] as TextBox).Text = My_DataRow["ShelvesCode"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_Shelves].Controls[0] as TextBox).Text = My_DataRow["Shelves"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_BarcodeshelvesID].Controls[0] as RadNumericTextBox).Text = My_DataRow["BarcodeshelvesID"].ToString();
            ViewState["SearchComponentButtonClicked"] = false;

            //mydataSet = ViewState["RequestStockDetails"];
            //------------Milind Bane -------------------------------------
            if (cmbRefDocType.SelectedValue != "0")
            {
                DataTable dataTableAssign = new DataTable();
                myDataTable = (DataTable)ViewState["RequestStockDetails"];

                var strExpr = "ItemId='" + My_DataRow["ID"].ToString() + "'";
                DataRow[] row = myDataTable.Select(strExpr);
                if (row.Length != 0)
                {
                    int ItemId = Convert.ToInt32(row[0]["ItemId"].ToString());
                    if (Convert.ToInt32(My_DataRow["ID"].ToString()) != ItemId)
                    {

                    }
                    //if (Qty < AvlQty)
                    //{
                    //    ajxmngr.Alert("Requested code's barcode is not Ordered in the Given List");
                    //}
                }
                else
                {
                    ajxmngr.Alert("Requested barcode is not Ordered in the Given List");
                    (sender as TextBox).Text = "";
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varGridEditableItem.ItemIndex, pconst_grdItemInformation_BarcodeNo, false);
                    (varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_BarcodeID].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_BarcodeDetailID].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_BarcodeNo].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem["Item"].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_ConsumedUnits].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_ConsumableUnits].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_UOM].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked = Convert.ToBoolean("false");
                    (varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_ReceivedUnits].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_TransactionDate].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_Amount].Controls[0] as TextBox).Text = "0";

                    (varGridEditableItem[pconst_grdItemInformation_ShelvesID].Controls[0] as RadNumericTextBox).Text = ""; //New Changes As per Shelves Inventory on 17.10.2018 By Vivek
                    (varGridEditableItem[pconst_grdItemInformation_ShelvesCode].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_Shelves].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_BarcodeshelvesID].Controls[0] as RadNumericTextBox).Text = "";
                    return;
                }
            }
            //--------------------------------------- milind -------------------


            if ((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text == "")
            {
                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varGridEditableItem.ItemIndex, pconst_grdItemInformation_BarcodeNo, false);
            }
            else
            {

                //validate FIFO SYSTEM on 4-6-2018 by sanjay
                string msg2 = BL_Common.Form_Common_Method.MM_ValidateBarcode_forFIFOApplicable(Session, Convert.ToInt32(hdfShippingOUID.Value == "" ? "0" : hdfShippingOUID.Value),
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
                    (varGridEditableItem["Item"].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_ConsumedUnits].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_ConsumableUnits].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_UOM].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked = false;
                    (varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_ReceivedUnits].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_Amount].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_TransactionDate].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_ShelvesID].Controls[0] as RadNumericTextBox).Text = ""; //New Changes As per Shelves Inventory on 17.10.2018 By Vivek
                    (varGridEditableItem[pconst_grdItemInformation_ShelvesCode].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_Shelves].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_BarcodeshelvesID].Controls[0] as RadNumericTextBox).Text = "";
                    return;
                }

                BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session, grdItemInformation, (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemCode].UniqueName].Controls[0] as TextBox).Text, (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).Text);
                // BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varGridEditableItem.ItemIndex, pconst_grdItemInformation_Units, false);
                if (Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_ReceivedUnits].Controls[0] as RadNumericTextBox).Text == "" ? "0" : (varGridEditableItem[pconst_grdItemInformation_ReceivedUnits].Controls[0] as RadNumericTextBox).Text) == 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ReceivedUnits].Controls[0] as RadNumericTextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Remark].Controls[0] as TextBox));

                }

                //ViewState["RequestStockDetails"]

            }
            hdfSearchComponent.Value = "";
        }


        //protected void txtItem_TextChanged(object sender, EventArgs e)
        //{
        //    GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

        //    DataRow My_DataRow; DataSet My_DataSet = new DataSet();
        //    if ((varGridEditableItem[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
        //    {
        //        if (Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value) != 0)
        //        {
        //            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Seven, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value), Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value), 0, 0, 0, 0, (sender as TextBox).Text, false, false, 0, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Seven));
        //        }
        //        else
        //        {
        //            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Twelve, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value), Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value), 0, 0, 0, 0, (sender as TextBox).Text, false, false, 0, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Twelve));
        //        }
        //        (varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
        //        (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
        //        (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
        //        (varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text = My_DataRow["BaseUOMID"].ToString();
        //        (varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).Text = My_DataRow["BaseUOMCode"].ToString();
        //        (varGridEditableItem[pconst_grdItemInformation_UOM].Controls[0] as TextBox).Text = My_DataRow["BaseUOM"].ToString();
        //        (varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["DecimalAllowed"].ToString() == "" ? "false" : My_DataRow["DecimalAllowed"].ToString());
        //        (varGridEditableItem[pconst_grdItemInformation_ClassManagementID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ClassManagementID"].ToString();
        //        (varGridEditableItem[pconst_grdItemInformation_StandardCost].Controls[0] as RadNumericTextBox).Text = My_DataRow["StandardCost"].ToString();
        //        (varGridEditableItem[pconst_grdItemInformation_Packing].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, My_DataRow["Packing"].ToString());
        //        if ((varGridEditableItem[pconst_grdItemInformation_Packing].Controls[0] as TextBox).Text == "")
        //        {
        //            (varGridEditableItem[pconst_grdItemInformation_Packing].Controls[0] as TextBox).Text = "0";
        //        }
        //        BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, varGridEditableItem, Convert.ToBoolean((varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked), pconst_grdItemInformation_ReceivedUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
        //        if (Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text) != 0)
        //        {
        //            GetItemCurrentStock(true, varGridEditableItem);
        //            SearchForStorage(Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text), varGridEditableItem);
        //            if (Convert.ToByte((varGridEditableItem[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).SelectedValue) != 0)
        //            {
        //                if (Convert.ToByte((varGridEditableItem[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue) != 0)
        //                {
        //                    if (Convert.ToByte((varGridEditableItem[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue) != 0)
        //                    {
        //                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ReceivedUnits].Controls[0] as TextBox));
        //                    }
        //                    else
        //                    {
        //                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox));
        //                    }
        //                }
        //                else
        //                {
        //                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox));
        //                }
        //            }
        //            else
        //            {

        //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox));
        //            }
        //            BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session, grdItemInformation, (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemCode].UniqueName].Controls[0] as TextBox).Text, (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).Text);
        //        }
        //        else
        //        {
        //            GetItemCurrentStock(false, varGridEditableItem);
        //            ViewState["SearchComponentButtonClicked"] = false;
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
        //        }
        //    }
        //    else
        //    {
        //        ajxmngr.Alert((ViewState["MM_TDirectStockTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox));
        //    }
        //    hdfSearchComponent.Value = "";
        //    ViewState["SearchComponentButtonClicked"] = false;
        //}

        protected void txtUOM_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null; DataSet My_DataSet = new DataSet();

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_UOMCode.ToString()), out My_DataRow, (sender as TextBox).Text, Convert.ToInt32((varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName].Controls[0] as RadNumericTextBox).Text), false, false, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
            (varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_UOM].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["DecimalAllowed"].ToString() == "" ? "false" : My_DataRow["DecimalAllowed"].ToString());

            BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, varGridEditableItem, Convert.ToBoolean((varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked), pconst_grdItemInformation_ReceivedUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
            if (((varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text) != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ReceivedUnits].Controls[0] as TextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
            }
            hdfSearchComponent.Value = "";
            ViewState["SearchComponentButtonClicked"] = false;
        }

        protected void txtShippingStorageLocationCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null; DataSet My_DataSet = new DataSet();
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location, (sender as TextBox).Text.Trim(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_ShippingStorageLocationCode.ToString()), out My_DataRow,
                0, (sender as TextBox).Text, Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value), false, false, BL_Common.Common.Enum_SituationID.None);

            (varGridEditableItem[pconst_grdItemInformation_ShippingStorageLocationID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_ShippingStorageLocationCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_ShippingStorageLocation].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            if (Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ShippingStorageLocationID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_ShippingStorageLocationID].Controls[0] as RadNumericTextBox).Text) == 0)
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ShippingStorageLocationCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ShippingStorageLocation].Controls[0] as TextBox));
                }
            }
            else
            {
                if (Convert.ToInt32(hdfReceivingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOUID.Value) != 0)
                {
                    if (Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ReceivingStorageLocationID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_ReceivingStorageLocationID].Controls[0] as RadNumericTextBox).Text) == 0)
                    {
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ReceivingStorageLocationCode].Controls[0] as TextBox));
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ReceivingStorageLocation].Controls[0] as TextBox));
                        }
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
                    }
                }
                else
                {
                    if (Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ReceivingStorageSectionID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_ReceivingStorageSectionID].Controls[0] as RadNumericTextBox).Text) == 0)
                    {
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ReceivingStorageSectionCode].Controls[0] as TextBox));
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ReceivingStorageSection].Controls[0] as TextBox));
                        }
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
                    }
                }
            }

            ViewState["SearchComponentButtonClicked"] = false;
            hdfSearchComponent.Value = "";
        }

        protected void txtShippingStorageSectionCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null;

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageSection, (sender as TextBox).Text.Trim(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_ShippingStorageSectionCode.ToString()), out My_DataRow,
                0, (sender as TextBox).Text, Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value), false, true, false, false, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
            (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ShippingStorageSectionID].UniqueName].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_ShippingStorageSectionCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_ShippingStorageSection].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            if ((varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ShippingStorageSectionID].UniqueName].Controls[0] as RadNumericTextBox).Text == "")
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ShippingStorageBinCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ShippingStorageBin].Controls[0] as TextBox));
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, objLogin_Information.MultiLanguageSupported == true ? (varGridEditableItem[pconst_grdItemInformation_ShippingStorageBinCode].Controls[0] as TextBox) : (varGridEditableItem[pconst_grdItemInformation_ShippingStorageBin].Controls[0] as TextBox));
            }

            ViewState["SearchComponentButtonClicked"] = false;
            hdfSearchComponent.Value = "";

        }

        protected void txtShippingStorageBinCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            if (Convert.ToInt32((varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ShippingStorageSectionID].UniqueName].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ShippingStorageSectionID].UniqueName].Controls[0] as RadNumericTextBox).Text) != 0)
            {
                DataRow My_DataRow = null;

                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageBin, (sender as TextBox).Text.Trim(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_ShippingStorageBinCode.ToString()), out My_DataRow,
                0, (sender as TextBox).Text, Convert.ToInt32((varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ShippingStorageSectionID].UniqueName].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ShippingStorageSectionID].UniqueName].Controls[0] as RadNumericTextBox).Text), false, false, BL_Common.Common.Enum_SituationID.None);


                (varGridEditableItem[pconst_grdItemInformation_ShippingStorageBinID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                (varGridEditableItem[pconst_grdItemInformation_ShippingStorageBinCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                (varGridEditableItem[pconst_grdItemInformation_ShippingStorageBin].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

                if ((varGridEditableItem[pconst_grdItemInformation_ShippingStorageBinID].Controls[0] as RadNumericTextBox).Text == "")
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ShippingStorageBinCode].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ShippingStorageBin].Controls[0] as TextBox));
                    }
                }
                else
                {
                    if (Convert.ToInt32(hdfReceivingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOUID.Value) != 0)
                    {
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ReceivingStorageLocationCode].Controls[0] as TextBox));
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ReceivingStorageLocation].Controls[0] as TextBox));
                        }
                    }
                    else
                    {
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ReceivingStorageSectionCode].Controls[0] as TextBox));
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ReceivingStorageSection].Controls[0] as TextBox));
                        }
                    }
                }
            }
            else
            {
                ajxmngr.Alert((ViewState["MM_TDirectStockTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFive]["Description"].ToString());
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ShippingStorageBinCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ShippingStorageBin].Controls[0] as TextBox));
                }
            }
            ViewState["SearchComponentButtonClicked"] = false;
            hdfSearchComponent.Value = "";
        }

        protected void txtReceivingStorageLocationCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null; DataSet My_DataSet = new DataSet();
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location, (sender as TextBox).Text.Trim(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_ReceivingStorageLocationCode.ToString()), out My_DataRow,
                0, (sender as TextBox).Text, Convert.ToInt32(hdfReceivingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOUID.Value), false, false, BL_Common.Common.Enum_SituationID.None);

            (varGridEditableItem[pconst_grdItemInformation_ReceivingStorageLocationID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_ReceivingStorageLocationCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_ReceivingStorageLocation].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            if ((varGridEditableItem[pconst_grdItemInformation_ReceivingStorageLocationID].Controls[0] as RadNumericTextBox).Text == "")
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ReceivingStorageLocationCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ReceivingStorageLocation].Controls[0] as TextBox));
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
            }

            ViewState["SearchComponentButtonClicked"] = false;
            hdfSearchComponent.Value = "";
        }

        protected void txtReceivingStorageSectionCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null;

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageSection, (sender as TextBox).Text.Trim(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_ReceivingStorageSectionCode.ToString()), out My_DataRow,
                0, (sender as TextBox).Text, Convert.ToInt32(hdfReceivingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWHID.Value), false, true, false, false, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));

            (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReceivingStorageSectionID].UniqueName].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_ReceivingStorageSectionCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_ReceivingStorageSection].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            if ((varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReceivingStorageSectionID].UniqueName].Controls[0] as RadNumericTextBox).Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, objLogin_Information.MultiLanguageSupported == true ? (varGridEditableItem[pconst_grdItemInformation_ReceivingStorageSectionCode].Controls[0] as TextBox) : (varGridEditableItem[pconst_grdItemInformation_ReceivingStorageSection].Controls[0] as TextBox));
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ReceivingStorageBinCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ReceivingStorageBin].Controls[0] as TextBox));
                }
            }


            ViewState["SearchComponentButtonClicked"] = false;
            hdfSearchComponent.Value = "";

        }

        protected void txtReceivingStorageBinCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            if (Convert.ToInt32((varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReceivingStorageSectionID].UniqueName].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReceivingStorageSectionID].UniqueName].Controls[0] as RadNumericTextBox).Text) != 0)
            {
                DataRow My_DataRow = null;

                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageBin, (sender as TextBox).Text.Trim(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_ReceivingStorageBinCode.ToString()), out My_DataRow,
                0, (sender as TextBox).Text, Convert.ToInt32((varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReceivingStorageSectionID].UniqueName].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReceivingStorageSectionID].UniqueName].Controls[0] as RadNumericTextBox).Text), false, false, BL_Common.Common.Enum_SituationID.None);

                (varGridEditableItem[pconst_grdItemInformation_ReceivingStorageBinID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                (varGridEditableItem[pconst_grdItemInformation_ReceivingStorageBinCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                (varGridEditableItem[pconst_grdItemInformation_ReceivingStorageBin].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

                if ((varGridEditableItem[pconst_grdItemInformation_ReceivingStorageBinID].Controls[0] as RadNumericTextBox).Text == "")
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ReceivingStorageBinCode].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ReceivingStorageBin].Controls[0] as TextBox));
                    }
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
                }
            }
            else
            {
                ajxmngr.Alert((ViewState["MM_TDirectStockTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyNine]["Description"].ToString());
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ReceivingStorageBinCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ReceivingStorageBin].Controls[0] as TextBox));
                }
            }
            ViewState["SearchComponentButtonClicked"] = false;
            hdfSearchComponent.Value = "";

        }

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
            SearchForStorage(Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text), varGridEditableItem);
        }

        #endregion

        #endregion

        #region Search_For_NumberingSystem
        protected void Search_For_NumberingSystem(bool varFromOU)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectCompanyStockTransfer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value), 0, 0, 0, 0, true, true);
            if (varFromOU == true)
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectOUStockTransfer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value), 0, 0, 0, true, true);
            }
            else
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.WM_TDirectWarehouseStockTransfer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value), 0, true, true);
            }

            if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                Set_Numbering_System_ViewState();
            }
            else
            {
                cmbNumberingType.Items.Clear();
                txtNumberingSystem.Text = "";
                ViewState["AutomaticNumberingSystem"] = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
            }

        }
        #endregion

        #region CurrentStock relate

        private void GetItemCurrentStock(bool varSearch, GridEditableItem item)
        {
            if (varSearch == true)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult1;
                BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult2;
                decimal varShippingTotalStock = 0;
                decimal varReceivingTotalStock = 0;
                decimal varCostPerItem = 0;

                int varItemID = Convert.ToInt32((item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName].Controls[0] as RadNumericTextBox).Text);
                int varUOMID = Convert.ToInt32((item[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text);

                byte varStockTypeID = Convert.ToByte((item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockTypeID].UniqueName].Controls[0] as RadComboBox).SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockTypeID].UniqueName].Controls[0] as RadComboBox).SelectedValue);
                byte varStockSubTypeID = Convert.ToByte((item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockSubTypeID].UniqueName].Controls[0] as RadComboBox).SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockSubTypeID].UniqueName].Controls[0] as RadComboBox).SelectedValue);
                byte varStockStatusID = Convert.ToByte((item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName].Controls[0] as RadComboBox).SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName].Controls[0] as RadComboBox).SelectedValue);

                if (varItemID != 0 && varStockTypeID != 0 && varStockSubTypeID != 0 && varStockStatusID != 0)
                {
                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                    SearchResult1 = objWS_MaterialManagement.MM_MItem_ItemInformationAsPerSystem(Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value), Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value), 0, 0, 0, varItemID, varUOMID, varStockTypeID, varStockSubTypeID, varStockStatusID, out varShippingTotalStock, out varCostPerItem);

                    if (SearchResult1 == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        (item[pconst_grdItemInformation_ShippingCurrentStock].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, varShippingTotalStock.ToString());
                    }
                    else
                    {
                        (item[pconst_grdItemInformation_ShippingCurrentStock].Controls[0] as TextBox).Text = "";
                    }

                    SearchResult2 = objWS_MaterialManagement.MM_MItem_ItemInformationAsPerSystem(Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfReceivingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOUID.Value), Convert.ToInt32(hdfReceivingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWHID.Value), 0, 0, 0, varItemID, varUOMID, varStockTypeID, varStockSubTypeID, varStockStatusID, out varReceivingTotalStock, out varCostPerItem);

                    if (SearchResult2 == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        (item[pconst_grdItemInformation_ReceivingCurrentStock].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, varReceivingTotalStock.ToString());
                    }
                    else
                    {
                        (item[pconst_grdItemInformation_ReceivingCurrentStock].Controls[0] as TextBox).Text = "";
                    }
                }
                else
                {
                    (item[pconst_grdItemInformation_ShippingCurrentStock].Controls[0] as TextBox).Text = "";
                    (item[pconst_grdItemInformation_ReceivingCurrentStock].Controls[0] as TextBox).Text = "";
                }
            }
            else
            {
                (item[pconst_grdItemInformation_ShippingCurrentStock].Controls[0] as TextBox).Text = "";
                (item[pconst_grdItemInformation_ReceivingCurrentStock].Controls[0] as TextBox).Text = "";
            }
            objWS_MaterialManagement.Dispose();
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

                        if (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) != 0 && Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value) != 0)
                        {
                            Search_For_NumberingSystem(true);
                        }
                        else if (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) != 0 && Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value) != 0)
                        {
                            Search_For_NumberingSystem(false);
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShippingOUCode);
                        }

                        if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(Request.QueryString["SSCID"]), (ViewState["MM_TDirectStockTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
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
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_RefDocType"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbRefDocType.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                txtRefDocNumber.Text = "";
                                hdfRefDocID.Value = "";
                                hdfRefDocReferanceID.Value = "";
                                txtRefDocDate.SelectedDate = null;
                                ViewState["ProperReference_GetDetail"] = false;
                                cmbReferenceDocType_SelectedIndexChanged(sender, e);
                                rqfvRefDocType_GetDetail.Enabled = false;
                                rqfvRefDocNumber_GetDetail.Enabled = false;
                            }
                            else
                            {
                                cmbRefDocType.SelectedValue = ViewState["RefDocType"].ToString();
                                rqfvRefDocType_GetDetail.Enabled = true;
                                rqfvRefDocNumber_GetDetail.Enabled = true;
                            }
                            ViewState["ConfirmationPostBack_RefDocType"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_RefDocNo"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtRefDocNumber.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                ViewState["ProperReference_GetDetail"] = false;
                                txtRefDocNumber_TextChanged(sender, e);
                            }
                            else
                            {
                                txtRefDocNumber.Text = ViewState["RefDocNumber"].ToString();
                            }
                            ViewState["ConfirmationPostBack_RefDocNo"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Company"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtCompanyCode.ID, false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdItemInformation.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                Set_Grid_Value_From_DataSet(0, 0, false, false, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                                txtCompanyCode_TextChanged(sender, e);
                            }
                            else
                            {
                                txtCompanyCode.Text = ViewState["CompanyCode"].ToString();
                            }
                            ViewState["ConfirmationPostBack_Company"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_ShippingOU"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtShippingOUCode.ID, false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdItemInformation.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                Set_Grid_Value_From_DataSet(0, 0, false, false, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                                txtShippingOUCode_TextChanged(sender, e);
                            }
                            else
                            {
                                txtShippingOUCode.Text = ViewState["ShippingOUCode"].ToString();
                            }
                            ViewState["ConfirmationPostBack_ShippingOU"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_ShippingWH"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtShippingWHCode.ID, false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdItemInformation.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                Set_Grid_Value_From_DataSet(0, 0, false, false, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                                txtShippingWHCode_TextChanged(sender, e);
                            }
                            else
                            {
                                txtShippingWHCode.Text = ViewState["ShippingWHCode"].ToString();
                            }
                            ViewState["ConfirmationPostBack_ShippingWH"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_ReceivingOU"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtReceivingOUCode.ID, false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdItemInformation.ID, false);

                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                Set_Grid_Value_From_DataSet(0, 0, false, false, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                                txtReceivingOUCode_TextChanged(sender, e);
                            }
                            else
                            {
                                txtReceivingOUCode.Text = ViewState["ReceivingOUCode"].ToString();
                            }
                            ViewState["ConfirmationPostBack_ReceivingOU"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_ReceivingWH"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtReceivingWHCode.ID, false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdItemInformation.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                Set_Grid_Value_From_DataSet(0, 0, false, false, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                                txtReceivingWHCode_TextChanged(sender, e);
                            }
                            else
                            {
                                txtReceivingWHCode.Text = ViewState["ReceivingWHCode"].ToString();
                            }
                            ViewState["ConfirmationPostBack_ReceivingWH"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Save"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnSave.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                txtTransactionNumber.Text = ViewState["StockTransferTransactionNumber"].ToString();
                                ViewState["Search_From_TextChange"] = true;
                                btnSearch_Click(sender, e);
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["StockTransferTransactionNumber"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["StockTransferTransactionNumber"];
                                }
                            }
                            else
                            {
                                Clear_Page_Control(true);
                                Set_Operation_Button();
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["StockTransferTransactionNumber"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["StockTransferTransactionNumber"];
                                }
                            }
                            ViewState["StockTransferTransactionNumber"] = "";
                            ViewState["ConfirmationPostBack_Save"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectCompanyStockTransfer));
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
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectCompanyStockTransfer:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectOUStockTransfer:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_TDirectWarehouseStockTransfer:
                                        {
                                            if (varSearchComponent[2].ToString() == txtTransactionNumber.ID.ToString())
                                            {
                                                varControlArrayList.Add(txtTransactionNumber);
                                                varControlArrayList.Add(dtpTransactionDate);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (txtTransactionNumber.Text != "")
                                                {
                                                    ViewState["Search_From_TextChange"] = true;
                                                    btnSearch_Click(sender, e);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionNumber);
                                                }
                                            }

                                            if (varSearchComponent[2].ToString() == txtReversalNumber.ID.ToString())
                                            {
                                                varControlArrayList.Add(txtReversalNumber);
                                                varControlArrayList.Add(dtpReversalDate);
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
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany:
                                        {
                                            if (varSearchComponent[2].ToString() == txtCompanyCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfCompanyID);
                                                varControlArrayList.Add(txtCompanyCode);
                                                varControlArrayList.Add(txtCompany);
                                                varControlArrayList.Add(hdfLocalCurrencyID);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                                ViewState["CompanyCode"] = txtCompanyCode.Text;

                                                if (hdfCompanyID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.WM_TDirectWarehouseStockTransfer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value), 0, 0, Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value), 0, true, true);
                                                    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                    {
                                                        Set_Numbering_System_ViewState();
                                                    }
                                                    else
                                                    {
                                                        cmbNumberingType.Items.Clear();
                                                        txtNumberingSystem.Text = "";
                                                        ViewState["AutomaticNumberingSystem"] = false;
                                                        lblTransactionNumber.Font.Bold = true;
                                                        lblTransactionNumber.Font.Italic = true;
                                                        rqfvTransactionnumber.Enabled = true;
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                                                    }
                                                }
                                                else
                                                {
                                                    cmbNumberingType.Items.Clear();
                                                    txtNumberingSystem.Text = "";
                                                    ViewState["AutomaticNumberingSystem"] = false;
                                                    lblTransactionNumber.Font.Bold = true;
                                                    lblTransactionNumber.Font.Italic = true;
                                                    rqfvTransactionnumber.Enabled = true;
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                                                }
                                                Set_Focus_To_Next_Control(txtCompanyCode);
                                            }
                                        }
                                        break;


                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser:
                                        {
                                            if (varSearchComponent[2].ToString() == txtReceivingOUCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfReceivingOUID);
                                                varControlArrayList.Add(txtReceivingOUCode);
                                                varControlArrayList.Add(txtReceivingOU);
                                                varControlArrayList.Add(hdfOUCalendarStartingDate);

                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                ViewState["ReceivingOUCode"] = txtReceivingOUCode.Text;

                                                Set_ReceivingControls();

                                                Set_Focus_To_Next_Control(txtReceivingOUCode);
                                            }

                                            if (varSearchComponent[2].ToString() == txtShippingOUCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfShippingOUID);
                                                varControlArrayList.Add(txtShippingOUCode);
                                                varControlArrayList.Add(txtShippingOUDescription);

                                                // BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                ViewState["ShippingOUCode"] = txtShippingOUCode.Text;

                                                if (hdfShippingOUID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectOUStockTransfer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value), 0, 0, 0, true, true);
                                                    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                    {
                                                        Set_Numbering_System_ViewState();
                                                    }
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionNumber);
                                                }
                                                else
                                                {
                                                    cmbNumberingType.Items.Clear();
                                                    txtNumberingSystem.Text = "";
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShippingOUCode);
                                                }

                                                if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectOUStockTransfer), (ViewState["MM_TDirectStockTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                {
                                                    Set_Operation_Button();
                                                }

                                                Set_ShippingControls();

                                                Set_Focus_To_Next_Control(txtShippingOUCode);
                                            }
                                            SetGridControls();
                                        }
                                        break;


                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_Without_UserAccess:
                                        {
                                            if (varSearchComponent[2].ToString() == txtReceivingOUCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfReceivingOUID);
                                                varControlArrayList.Add(txtReceivingOUCode);
                                                varControlArrayList.Add(txtReceivingOU);
                                                varControlArrayList.Add(hdfOUCalendarStartingDate);

                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                ViewState["ReceivingOUCode"] = txtReceivingOUCode.Text;

                                                Set_ReceivingControls();

                                                Set_Focus_To_Next_Control(txtReceivingOUCode);
                                            }

                                            if (varSearchComponent[2].ToString() == txtShippingOUCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfShippingOUID);
                                                varControlArrayList.Add(txtShippingOUCode);
                                                varControlArrayList.Add(txtShippingOUDescription);

                                                // BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                ViewState["ShippingOUCode"] = txtShippingOUCode.Text;

                                                if (hdfShippingOUID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectOUStockTransfer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value), 0, 0, 0, true, true);
                                                    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                    {
                                                        Set_Numbering_System_ViewState();
                                                    }
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionNumber);
                                                }
                                                else
                                                {
                                                    cmbNumberingType.Items.Clear();
                                                    txtNumberingSystem.Text = "";
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShippingOUCode);
                                                }

                                                if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectOUStockTransfer), (ViewState["MM_TDirectStockTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                {
                                                    Set_Operation_Button();
                                                }

                                                Set_ShippingControls();

                                                Set_Focus_To_Next_Control(txtShippingOUCode);
                                            }
                                            SetGridControls();
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse:
                                        {
                                            if (varSearchComponent[2].ToString() == txtReceivingWHCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfReceivingWHID);
                                                varControlArrayList.Add(txtReceivingWHCode);
                                                varControlArrayList.Add(txtReceivingWHDescription);
                                                varControlArrayList.Add(hdfWarehouseCalendarStartingDate);
                                                varControlArrayList.Add(hdfReceivingWHStockIsManagedInSubDivision);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_6, varSearchComponent.Length);
                                                ViewState["ReceivingWHCode"] = txtReceivingWHCode.Text;

                                                Set_ReceivingControls();

                                                Set_Focus_To_Next_Control(txtReceivingWHCode);
                                            }

                                            if (varSearchComponent[2].ToString() == txtShippingWHCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfShippingWHID);
                                                varControlArrayList.Add(txtShippingWHCode);
                                                varControlArrayList.Add(txtShippingWHDescription);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                ViewState["ShippingWHCode"] = txtShippingWHCode.Text;

                                                if (hdfShippingWHID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.WM_TDirectWarehouseStockTransfer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value), 0, true, true);
                                                    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                    {
                                                        Set_Numbering_System_ViewState();
                                                    }
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionNumber);
                                                }
                                                else
                                                {
                                                    cmbNumberingType.Items.Clear();
                                                    txtNumberingSystem.Text = "";
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShippingWHCode);
                                                }

                                                if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WM_TDirectWarehouseStockTransfer), (ViewState["MM_TDirectStockTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                {
                                                    Set_Operation_Button();
                                                }

                                                Set_ShippingControls();

                                                Set_Focus_To_Next_Control(txtShippingWHCode);
                                            }
                                            SetGridControls();
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location:
                                        {
                                            if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent_Grid[2] == grdItemInformation.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["ItemInformationCommon"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdItemInformation_ShippingStorageLocationCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ShippingStorageLocationID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ShippingStorageLocationCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ShippingStorageLocation].Controls[0] as TextBox);
                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                        hdfSearchComponent.Value = "";

                                                        if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_ShippingStorageLocationID].Controls[0] as RadNumericTextBox).Text == "")
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ShippingStorageLocationCode].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ShippingStorageLocation].Controls[0] as TextBox));
                                                            }
                                                        }
                                                        else
                                                        {
                                                            if (Convert.ToInt32(hdfReceivingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOUID.Value) != 0)
                                                            {
                                                                if (Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingStorageLocationID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingStorageLocationID].Controls[0] as RadNumericTextBox).Text) == 0)
                                                                {
                                                                    if (objLogin_Information.MultiLanguageSupported == true)
                                                                    {
                                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingStorageLocationCode].Controls[0] as TextBox));
                                                                    }
                                                                    else
                                                                    {
                                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingStorageLocation].Controls[0] as TextBox));
                                                                    }
                                                                }
                                                                else
                                                                {
                                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
                                                                }
                                                            }
                                                            else
                                                            {
                                                                if (Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingStorageSectionID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingStorageSectionID].Controls[0] as RadNumericTextBox).Text) == 0)
                                                                {
                                                                    if (objLogin_Information.MultiLanguageSupported == true)
                                                                    {
                                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingStorageSectionCode].Controls[0] as TextBox));
                                                                    }
                                                                    else
                                                                    {
                                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingStorageSection].Controls[0] as TextBox));
                                                                    }
                                                                }
                                                                else
                                                                {
                                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
                                                                }
                                                            }
                                                        }
                                                        Session["ItemInformationCommon"] = null;
                                                    }


                                                    if (varSearchComponent[2].ToString() == pconst_grdItemInformation_ReceivingStorageLocationCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingStorageLocationID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingStorageLocationCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingStorageLocation].Controls[0] as TextBox);
                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                        hdfSearchComponent.Value = "";

                                                        if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingStorageLocationID].Controls[0] as RadNumericTextBox).Text == "")
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingStorageLocationCode].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingStorageLocation].Controls[0] as TextBox));
                                                            }
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
                                                        }
                                                    }
                                                    Session["ItemInformationCommon"] = null;
                                                }
                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_Main:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_WareHouse:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_OrganizationUnit:
                                        {
                                            if (varSearchComponent[2].ToString() == txtRefDocNumber.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfRefDocID);
                                                varControlArrayList.Add(hdfRefDocReferanceID);
                                                varControlArrayList.Add(txtRefDocNumber);
                                                varControlArrayList.Add(txtRefDocDate);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                if (txtRefDocNumber.Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumber);
                                                }

                                                if (Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value) != 0)
                                                {
                                                    ViewState["ProperReference_GetDetail"] = false;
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
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["ItemInformationCommon"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdItemInformation_UOMCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox);

                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                        BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, (e1.Item as GridEditableItem), Convert.ToBoolean(((e1.Item as GridEditableItem)[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked), pconst_grdItemInformation_ReceivedUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);

                                                        if ((((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text) != "")
                                                        {
                                                            if (Convert.ToByte(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedValue) == (byte)BL_Common.Common.Enum_Auto_mm_Itemtype.Regular)
                                                            {
                                                                if (Convert.ToByte(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).SelectedValue) != 0)
                                                                {
                                                                    if (Convert.ToByte(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue) != 0)
                                                                    {
                                                                        if (Convert.ToByte(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue) != 0)
                                                                        {
                                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivedUnits].Controls[0] as TextBox));
                                                                        }
                                                                        else
                                                                        {
                                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox));
                                                                        }
                                                                    }
                                                                    else
                                                                    {
                                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox));
                                                                    }
                                                                }
                                                                else
                                                                {
                                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox));
                                                                }
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivedUnits].Controls[0] as TextBox));
                                                            }
                                                        }

                                                        else
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox);
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox);
                                                            }
                                                        }

                                                        hdfSearchComponent.Value = "";
                                                    }
                                                    Session["ItemInformationCommon"] = null;
                                                }
                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageSection:
                                        {

                                            if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent_Grid[2] == grdItemInformation.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["ItemInformationCommon"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdItemInformation_ShippingStorageSectionCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ShippingStorageSectionID].UniqueName].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ShippingStorageSectionCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ShippingStorageSection].Controls[0] as TextBox);

                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                        hdfSearchComponent.Value = "";

                                                        if (((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ShippingStorageSectionID].UniqueName].Controls[0] as RadNumericTextBox).Text == "")
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ShippingStorageSectionCode].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ShippingStorageSection].Controls[0] as TextBox));
                                                            }
                                                        }
                                                        else
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ShippingStorageBinCode].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ShippingStorageBin].Controls[0] as TextBox));
                                                            }
                                                        }

                                                    }

                                                    if (varSearchComponent[2].ToString() == pconst_grdItemInformation_ReceivingStorageSectionCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReceivingStorageSectionID].UniqueName].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingStorageSectionCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingStorageSection].Controls[0] as TextBox);
                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                        hdfSearchComponent.Value = "";

                                                        if (((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReceivingStorageSectionID].UniqueName].Controls[0] as RadNumericTextBox).Text == "")
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingStorageSectionCode].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingStorageSection].Controls[0] as TextBox));
                                                            }
                                                        }
                                                        else
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingStorageBinCode].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingStorageBin].Controls[0] as TextBox));
                                                            }
                                                        }
                                                    }
                                                }
                                                Session["ItemInformationCommon"] = null;
                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD:
                                        {
                                            if (varSearchComponent[2].ToString() == txtGroupTCDCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfGroupTCDID);
                                                varControlArrayList.Add(txtGroupTCDCode);
                                                varControlArrayList.Add(txtGroupTCDDescription);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                Set_Focus_To_Next_Control(txtGroupTCDCode);
                                            }
                                        }
                                        break;




                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageBin:
                                        {

                                            if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent_Grid[2] == grdItemInformation.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["ItemInformationCommon"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdItemInformation_ShippingStorageBinCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ShippingStorageBinID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ShippingStorageBinCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ShippingStorageBin].Controls[0] as TextBox);
                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                        hdfSearchComponent.Value = "";

                                                        if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_ShippingStorageBinID].Controls[0] as RadNumericTextBox).Text == "")
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ShippingStorageBinCode].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ShippingStorageBin].Controls[0] as TextBox));
                                                            }
                                                        }
                                                        else
                                                        {
                                                            if (Convert.ToInt32(hdfReceivingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOUID.Value) != 0)
                                                            {
                                                                if (objLogin_Information.MultiLanguageSupported == true)
                                                                {
                                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingStorageLocationCode].Controls[0] as TextBox));
                                                                }
                                                                else
                                                                {
                                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingStorageLocation].Controls[0] as TextBox));
                                                                }
                                                            }
                                                            else
                                                            {
                                                                if (objLogin_Information.MultiLanguageSupported == true)
                                                                {
                                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingStorageSectionCode].Controls[0] as TextBox));
                                                                }
                                                                else
                                                                {
                                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingStorageSection].Controls[0] as TextBox));
                                                                }
                                                            }
                                                        }

                                                    }

                                                    if (varSearchComponent[2].ToString() == pconst_grdItemInformation_ReceivingStorageBinCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingStorageBinID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingStorageBinCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingStorageBin].Controls[0] as TextBox);
                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                        hdfSearchComponent.Value = "";

                                                        if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingStorageBinID].Controls[0] as RadNumericTextBox).Text == "")
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingStorageBinCode].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingStorageBin].Controls[0] as TextBox));
                                                            }
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdItemInformation_Remark].Controls[0] as RadComboBox);
                                                        }
                                                    }
                                                }
                                                Session["ItemInformationCommon"] = null;
                                            }

                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem:
                                        {
                                            if (varSearchComponent_Grid[2] == grdItemInformation.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["ItemInformationCommon"];
                                                if (varSearchComponent[2].ToString() == pconst_grdItemInformation_ItemCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_Packing].Controls[0] as TextBox);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);
                                                    BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, (e1.Item as GridEditableItem), Convert.ToBoolean(((e1.Item as GridEditableItem)[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked), pconst_grdItemInformation_ReceivedUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);

                                                    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Packing].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Packing].Controls[0] as TextBox).Text);
                                                    if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_Packing].Controls[0] as TextBox).Text == "")
                                                    {
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Packing].Controls[0] as TextBox).Text = "0";
                                                    }
                                                    if (Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text) != 0)
                                                    {
                                                        GetItemCurrentStock(true, (e1.Item as GridEditableItem));
                                                        SearchForStorage(Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text), (e1.Item as GridEditableItem));
                                                        if (Convert.ToByte(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).SelectedValue) != 0)
                                                        {
                                                            if (Convert.ToByte(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue) != 0)
                                                            {
                                                                if (Convert.ToByte(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue) != 0)
                                                                {
                                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivedUnits].Controls[0] as TextBox));
                                                                }
                                                                else
                                                                {
                                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox));
                                                                }
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox));
                                                            }
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox));
                                                        }
                                                        BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session, grdItemInformation, ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemCode].UniqueName].Controls[0] as TextBox).Text, ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).Text);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as TextBox));
                                                    }

                                                    hdfSearchComponent.Value = "";
                                                }
                                                Session["ItemInformationCommon"] = null;
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem_Barcode:
                                        {
                                            if (varSearchComponent_Grid[2] == grdItemInformation.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["ItemInformationCommon"];
                                                if (varSearchComponent[2].ToString() == pconst_grdItemInformation_ItemCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_BarcodeshelvesID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_BarcodeDetailID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)["Item"].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_BarcodeID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_BarcodeNo].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ConsumedUnits].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_Rate].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivedUnits].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ConsumableUnits].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_TransactionDate].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ShelvesID].Controls[0] as RadNumericTextBox); //New Changes As per Shelves Inventory on 17.10.2018 By Vivek
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ShelvesCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_Shelves].Controls[0] as TextBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[0]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_7, varSearchComponent.Length);
                                                    //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[0]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);
                                                    //VIvek
                                                    //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);

                                                    if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text == "")
                                                    {
                                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, e1.Item.ItemIndex, pconst_grdItemInformation_ItemCode, false);
                                                    }
                                                    else
                                                    {
                                                        //validate FIFO SYSTEM on 4-6-2018 by sanjay
                                                        string msg2 = BL_Common.Form_Common_Method.MM_ValidateBarcode_forFIFOApplicable(Session, Convert.ToInt32(hdfShippingOUID.Value == "" ? "0" : hdfShippingOUID.Value),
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
                                                            ((e1.Item as GridEditableItem)["Item"].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ConsumedUnits].Controls[0] as RadNumericTextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ConsumableUnits].Controls[0] as RadNumericTextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked = false;
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Rate].Controls[0] as RadNumericTextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivedUnits].Controls[0] as RadNumericTextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Amount].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_TransactionDate].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ShelvesID].Controls[0] as RadNumericTextBox).Text = ""; //New Changes As per Shelves Inventory on 17.10.2018 By Vivek
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ShelvesCode].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Shelves].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_BarcodeshelvesID].Controls[0] as RadNumericTextBox).Text = "";
                                                            return;
                                                        }
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Amount].Controls[0] as TextBox).Text = "0";
                                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, e1.Item.ItemIndex, pconst_grdItemInformation_ReceivedUnits, false);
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
                            Session[BL_Common.Common.Const_Search_Component_Session] = null;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                    }
                    break;
            }
        }

        //protected void ValidateSelectedDate_TextChanged(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        System.DateTime varSelectedDate;
        //        if (System.DateTime.TryParse(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (sender as TextBox).Text), out varSelectedDate) == false)
        //        {
        //            (sender as TextBox).Text = "";
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
        //        }
        //        else
        //        {
        //            (sender as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(varSelectedDate).ToShortDateString());
        //            Set_Focus_To_Next_Control(sender as TextBox);
        //            //Set_Calendar_Property(sender as TextBox, varSelectedDate);
        //        }
        //    }
        //    catch
        //    {
        //        (sender as TextBox).Text = "";
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
        //        throw;
        //    }
        //}

        //private void Set_Calendar_Property(object sender, DateTime varDate)
        //{
        //    if ((sender as TextBox).ID == dtpTransactionDate.ID)
        //    {
        //        calTransactionDate.VisibleDate = varDate;
        //        calTransactionDate.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == dtpEntryDate.ID)
        //    {
        //        calEntryDate.VisibleDate = varDate;
        //        calEntryDate.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == dtpReversalDate.ID)
        //    {
        //        calReversalDate.VisibleDate = varDate;
        //        calReversalDate.SelectedDate = varDate;
        //    }
        //}

        //protected void calTransactionDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceTransactionDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, calTransactionDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(dtpTransactionDate);
        //}

        //protected void calEntryDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceEntryDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, calEntryDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(dtpEntryDate);
        //}

        //protected void calReversalDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceReversalDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, calReversalDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(dtpReversalDate);
        //}

        protected void lnkbtnPrintBarcode_click(object sender, EventArgs e)
        {

            objWS_Report = new WS_DentaSoft.WS_Reports();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            ReportDocument myReportDocument = new ReportDocument();
            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_MM_PrintBarcodeForItem.rpt"));
            if (objWS_Report.Show_RPT_PP_GenerateBarcodeForItem(Session, this, myReportDocument,
                (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectOUStockTransfer,
                Convert.ToInt32(ViewState["DirectStockTransferID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["DirectStockTransferID"]),
                Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]), txtReceivingOU.Text.Trim(), txtTransactionNumber.Text.Trim(), "", ""
                ) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
                return;
            }
            objWS_Report.Dispose();
        }

        //Start...Srinivas
        protected void btnAttached_Click(object sender, EventArgs e)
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
            if (Convert.ToInt32(hdfReceivingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOUID.Value) != 0)
            {
                if (Convert.ToInt32(hdfReceivingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOUID.Value) == Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value))
                {
                    ajxmngr.Alert((ViewState["MM_TDirectStockTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShippingOUCode);
                    return;
                }
            }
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
                        if (strFileName.Remove(strFileName.LastIndexOf("."), 4) != "DirectStockTransferItemBarcodes")
                        {
                            ajxmngr.Alert("File name is not same as dowloaded file name.");
                            return;
                        }
                    }

                    if (varFileExt.ToLower() == ".xlsx")
                    {
                        if (strFileName.Remove(strFileName.LastIndexOf("."), 5) != "DirectStockTransferItemBarcodes")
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
                    ViewState["ScreenInEditModeValidation"] = true;

                    //Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["TransferRequestID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), false, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                    //objWS_Admin = new WS_DentaSoft.WS_Admin();
                    ds_result = objWS_MaterialManagement.MM_TDirectStockTransfer_Import_Information
                                (ViewState["strFileType"].ToString(), ViewState["strNewPath"].ToString(),
                                 Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value),
                                 Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value),
                                 0, 0, 0, "", 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.TwentyFour),
                                 Convert.ToInt32(hdfReceivingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOUID.Value));


                    if (ds_result != null && ds_result.Tables[0].Rows.Count > 0)
                    {

                        int Row = ds_result.Tables[1].Rows.Count;
                        DataSet dt1 = new DataSet();
                        dt1 = ds_result;
                        if (ds_result == null || ds_result.Tables[1].Rows.Count == 0)
                        {
                            ViewState["MM_TDirectStockTransfer_Detail"] = ds_result;
                            ViewState["MM_TDirectStockTransfer_Detail_Original"] = ds_result.Copy();
                            BL_Common.Grid_Common_Function.Clear_Grid(grdItemInformation);
                            BL_Common.Grid_Common_Function.Set_Serial_Number((ViewState["MM_TDirectStockTransfer_Detail"] as DataSet).Tables[0], pconst_grdItemInformation_Edit, pconst_grdItemInformation_Delete, pconst_grdItemInformation_SerialNo);
                            grdItemInformation.DataSource = (DataSet)ViewState["MM_TDirectStockTransfer_Detail"];
                            grdItemInformation.DataBind();

                            ViewState["MM_TDirectStockTransfer_UploadErrorDetails"] = ds_result.Tables[1];
                            lnkbtnViewErrorDetails.Visible = false;
                            grdItemInformation.MasterTableView.GetColumn("Edit").Display = false;
                            GridItem cmdItem = grdItemInformation.MasterTableView.GetItems(GridItemType.CommandItem)[0];
                            cmdItem.Visible = false;
                        }
                        else
                        {
                            ds_result.Tables[0].Rows.Clear();
                            ViewState["MM_TDirectStockTransfer_Detail"] = ds_result;
                            ViewState["MM_TDirectStockTransfer_Detail_Original"] = ds_result.Copy();
                            BL_Common.Grid_Common_Function.Clear_Grid(grdItemInformation);
                            BL_Common.Grid_Common_Function.Set_Serial_Number((ViewState["MM_TDirectStockTransfer_Detail"] as DataSet).Tables[0], pconst_grdItemInformation_Edit, pconst_grdItemInformation_Delete, pconst_grdItemInformation_SerialNo);
                            grdItemInformation.DataSource = (DataSet)ViewState["MM_TDirectStockTransfer_Detail"];
                            grdItemInformation.DataBind();

                            ViewState["MM_TDirectStockTransfer_UploadErrorDetails"] = ds_result.Tables[1];
                            lnkbtnViewErrorDetails.Visible = true;
                            ajxmngr.Alert("Incorrect data found in file.");
                        }
                    }
                    else
                    {
                        ds_result.Tables[0].Rows.Clear();
                        ViewState["MM_TDirectStockTransfer_Detail"] = ds_result;
                        ViewState["MM_TDirectStockTransfer_Detail_Original"] = ds_result.Copy();
                        BL_Common.Grid_Common_Function.Clear_Grid(grdItemInformation);
                        BL_Common.Grid_Common_Function.Set_Serial_Number((ViewState["MM_TDirectStockTransfer_Detail"] as DataSet).Tables[0], pconst_grdItemInformation_Edit, pconst_grdItemInformation_Delete, pconst_grdItemInformation_SerialNo);
                        grdItemInformation.DataSource = (DataSet)ViewState["MM_TDirectStockTransfer_Detail"];
                        grdItemInformation.DataBind();

                        if (ds_result == null || ds_result.Tables[1].Rows.Count > 0)
                        {
                            ViewState["MM_TDirectStockTransfer_UploadErrorDetails"] = ds_result.Tables[1];
                            lnkbtnViewErrorDetails.Visible = true;
                            ajxmngr.Alert("Incorrect data found in file.");
                        }
                        else
                        {
                            ds_result.Tables[1].Rows.Clear();
                            ViewState["MM_TDirectStockTransfer_UploadErrorDetails"] = ds_result.Tables[1];
                            lnkbtnViewErrorDetails.Visible = false;
                            ajxmngr.Alert("No Records Found.");
                        }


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
            objWS_MaterialManagement.Dispose();
            //objWS_Admin.Dispose();
        }

        protected void lnkbtnViewErrorDetails_Click(object sender, EventArgs e)
        {
            grdUploadErrorDetails.DataSource = (DataTable)ViewState["MM_TDirectStockTransfer_UploadErrorDetails"];
            grdUploadErrorDetails.DataBind();
            tltpImportErrorDetails.Show();
        }

        protected void dtpTransactionDate_SelectedDateChanged(object sender, Telerik.Web.UI.Calendar.SelectedDateChangedEventArgs e)
        {
            Page_Locking_Setup();
        }
        protected void Page_Locking_Setup()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (dtpTransactionDate.SelectedDate != null && BL_Common.Form_Common_Method.Check_PageLockingSystem(Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectOUStockTransfer), Convert.ToInt32(objLogin_Information.LoginUserID), dtpTransactionDate.SelectedDate.Value, objLogin_Information.FinancialYearClose) == true)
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
                    btnSave.Enabled = Convert.ToBoolean((ViewState["MM_TDirectStockTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Insert]["Hasprivilege"]) || Convert.ToBoolean((ViewState["MM_TDirectStockTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Granted]["Hasprivilege"]);
                    btnSave_Top.Enabled = Convert.ToBoolean((ViewState["MM_TDirectStockTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Insert]["Hasprivilege"]) || Convert.ToBoolean((ViewState["MM_TDirectStockTransfer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Granted]["Hasprivilege"]);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
            }
        }

        protected void lnkbtnPrintNewBarcode_Top_Click(object sender, EventArgs e)
        {
            objWS_Report = new WS_DentaSoft.WS_Reports();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            ReportDocument myReportDocument = new ReportDocument();
            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_MM_PrintBarcodeForItem_New.rpt"));
            if (objWS_Report.Show_RPT_PP_GenerateBarcodeForItem(Session, this, myReportDocument,
                (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectOUStockTransfer,
                Convert.ToInt32(ViewState["DirectStockTransferID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["DirectStockTransferID"]),
                Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]), txtReceivingOU.Text.Trim(), txtTransactionNumber.Text.Trim(), "", ""
                ) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
                return;
            }
            objWS_Report.Dispose();
        }

        protected void lnkbtnPrintNewBarcode_Click(object sender, EventArgs e)
        {
            objWS_Report = new WS_DentaSoft.WS_Reports();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            ReportDocument myReportDocument = new ReportDocument();
            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_MM_PrintBarcodeForItem_New.rpt"));
            if (objWS_Report.Show_RPT_PP_GenerateBarcodeForItem(Session, this, myReportDocument,
                (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectOUStockTransfer,
                Convert.ToInt32(ViewState["DirectStockTransferID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["DirectStockTransferID"]),
                Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]), txtReceivingOU.Text.Trim(), txtTransactionNumber.Text.Trim(), "", ""
                ) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
                return;
            }
            objWS_Report.Dispose();
        }
    }
}

