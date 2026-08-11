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
using CrystalDecisions.CrystalReports.Engine;
namespace DentaSoft.MaterialManagement
{
    public partial class pg_lo_TStockTransferReceipt : System.Web.UI.Page
    {

        #region Varibles_Declaration

        //*** Changes required if module is different
        WS_DentaSoft.WS_MaterialManagement objWS_MaterialManagement;
        WS_DentaSoft.WS_Reports objWS_Report;
        const byte pconstDataSet_Table_MM_TStockTransferReciept = 0;
        const byte pconstDataSet_Table_MM_TStockTransferRecieptDetail = 0;
        int pvarDataSet_RowCounter;
        WS_DentaSoft.WS_Common objWS_Common;

        const string pconst_grdItemInformation_Select = "Select";
        const string pconst_grdItemInformation_SerialNo = "SerialNo";
        const string pconst_grdItemInformation_StockTransferNoteTypeSoftwareSubComponentID = "StockTransferNoteTypeSoftwareSubComponentID";
        const string pconst_grdItemInformation_StockTransferNoteDetailID = "StockTransferNoteDetailID";
        const string pconst_grdItemInformation_ReferenceID = "ReferenceID";
        const string pconst_grdItemInformation_StockTransferNoteID = "StockTransferNoteID";
        const string pconst_grdItemInformation_StockTransferOrderSoftwareSubComponentID = "StockTransferOrderSoftwareSubComponentID";
        const string pconst_grdItemInformation_StockTransferOrderDetailID = "StockTransferOrderDetailID";
        const string pconst_grdItemInformation_StockTransfereNoteReferenceID = "StockTransfereNoteReferenceID";
        const string pconst_grdItemInformation_ItemNatureID = "ItemNatureID";
        const string pconst_grdItemInformation_ItemNature = "ItemNature";
        const string pconst_grdItemInformation_ItemID = "ItemID";
        const string pconst_grdItemInformation_ItemCode = "ItemCode";
        const string pconst_grdItemInformation_Item = "Item";
        const string pconst_grdItemInformation_Item1 = "Item1";
        const string pconst_grdItemInformation_ClassManagementID = "ClassManagementID";
        const string pconst_grdItemInformation_UOMID = "UOMID";
        const string pconst_grdItemInformation_UOMCode = "UOMCode@";
        const string pconst_grdItemInformation_UOM = "UOM$$";
        const string pconst_grdItemInformation_DecimalAllowed = "DecimalAllowed";
        const string pconst_grdItemInformation_NetQuantity = "NetQuantity";
        const string pconst_grdItemInformation_StockTypeID = "StockTypeID";
        const string pconst_grdItemInformation_StockSubTypeID = "StockSubTypeID";
        const string pconst_grdItemInformation_StockStatusID = "StockStatusID";
        const string pconst_grdItemInformation_ReceivedUnits = "ReceivedUnits";
        const string pconst_grdItemInformation_Cost = "Cost";
        const string pconst_grdItemInformation_StorageLocationID = "StorageLocationID";
        const string pconst_grdItemInformation_StorageLocationCode = "StorageLocationCode@";
        const string pconst_grdItemInformation_StorageLocation = "StorageLocation$$";
        const string pconst_grdItemInformation_StorageSectionID = "StorageSectionID";
        const string pconst_grdItemInformation_StorageSectionCode = "StorageSectionCode@";
        const string pconst_grdItemInformation_StorageSection = "StorageSection$$";
        const string pconst_grdItemInformation_StockIsManagedInStorageBin = "StockIsManagedInStorageBin";
        const string pconst_grdItemInformation_StorageBinID = "StorageBinID";
        const string pconst_grdItemInformation_StorageBinCode = "StorageBinCode@";
        const string pconst_grdItemInformation_StorageBin = "StorageBin$$";
        const string pconst_grdItemInformation_Remark = "Remark";
        const string pconst_grdItemInformation_Remark1 = "Remark1";
        const string pconst_grdItemInformation_Createdby = "Createdby";
        const string pconst_grdItemInformation_CreationDate = "CreationDate";
        const string pconst_grdItemInformation_ModifyBy = "ModifyBy";
        const string pconst_grdItemInformation_ModificationDate = "ModificationDate";
        const string pconst_grdItemInformation_RequiredDate = "RequiredDate";

        const int pconst_grdItemInformation_ColIndex_Select = 0;
        const int pconst_grdItemInformation_ColIndex_SerialNo = 1;
        const int pconst_grdItemInformation_ColIndex_StockTransferReceiptDetailID = 2;
        const int pconst_grdItemInformation_ColIndex_ReferenceID = 3;
        const int pconst_grdItemInformation_ColIndex_StockTransferReceiptID = 4;
        const int pconst_grdItemInformation_ColIndex_StockTransferNoteTypeSoftwareSubComponentID = 5;
        const int pconst_grdItemInformation_ColIndex_StockTransferNoteDetailID = 6;
        const int pconst_grdItemInformation_ColIndex_StockTransfereNoteReferenceID = 7;
        const int pconst_grdItemInformation_ColIndex_ItemNatureID = 8;
        const int pconst_grdItemInformation_ColIndex_ItemNature = 9;
        const int pconst_grdItemInformation_ColIndex_ItemID = 10;
        const int pconst_grdItemInformation_ColIndex_ItemCode = 11;
        const int pconst_grdItemInformation_ColIndex_Item = 12;
        const int pconst_grdItemInformation_ColIndex_Item1 = 13;
        const int pconst_grdItemInformation_ColIndex_ClassManagementID = 14;
        const int pconst_grdItemInformation_ColIndex_UOMID = 15;
        const int pconst_grdItemInformation_ColIndex_UOMCode = 16;
        const int pconst_grdItemInformation_ColIndex_UOM = 17;
        const int pconst_grdItemInformation_ColIndex_DecimalAllowed = 18;
        const int pconst_grdItemInformation_ColIndex_StockTypeID = 19;
        const int pconst_grdItemInformation_ColIndex_StockType = 20;
        const int pconst_grdItemInformation_ColIndex_StockSubTypeID = 21;
        const int pconst_grdItemInformation_ColIndex_StockSubType = 22;
        const int pconst_grdItemInformation_ColIndex_StockStatusID = 23;
        const int pconst_grdItemInformation_ColIndex_StockStatus = 24;
        const int pconst_grdItemInformation_ColIndex_ReceivedUnits = 25;
        const int pconst_grdItemInformation_ColIndex_StorageLocationID = 26;
        const int pconst_grdItemInformation_ColIndex_StorageLocationCode = 27;
        const int pconst_grdItemInformation_ColIndex_StorageLocation = 28;
        const int pconst_grdItemInformation_ColIndex_StorageSectionID = 29;
        const int pconst_grdItemInformation_ColIndex_StorageSectionCode = 30;
        const int pconst_grdItemInformation_ColIndex_StorageSection = 31;
        const int pconst_grdItemInformation_ColIndex_StorageBinID = 32;
        const int pconst_grdItemInformation_ColIndex_StorageBinCode = 33;
        const int pconst_grdItemInformation_ColIndex_StorageBin = 34;
        const int pconst_grdItemInformation_ColIndex_Cost = 35;
        const int pconst_grdItemInformation_ColIndex_RequiredDate = 36;
        const int pconst_grdItemInformation_ColIndex_Remark = 37;
        const int pconst_grdItemInformation_ColIndex_Remark1 = 38;
        const int pconst_grdItemInformation_ColIndex_Createdby = 39;
        const int pconst_grdItemInformation_ColIndex_CreationDate = 40;
        const int pconst_grdItemInformation_ColIndex_ModifyBy = 41;
        const int pconst_grdItemInformation_ColIndex_ModificationDate = 42;

        #endregion

        #region Set_Default_Value_In_Controls

        protected void Set_Default_Value_In_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
            txtReceiptDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate).ToShortDateString());
            txtEntryDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate).ToShortDateString());

            Set_Calendar_Property(txtReceiptDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));
            Set_Calendar_Property(txtEntryDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));

        }

        #endregion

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

        #region Set_Numbering_System_ViewState

        private void Set_Numbering_System_ViewState()
        {
            if (cmbNumberingSystem.Items.Count != 0)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                if (cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    ViewState["AutomaticNumberingSystem"] = false;
                    lblReceiptNumber.Font.Bold = true;
                    lblReceiptNumber.Font.Italic = true;
                    rqfReceiptNumber.Enabled = true;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }
                else if (Convert.ToInt32(cmbNumberingSystem.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))
                {
                    ViewState["AutomaticNumberingSystem"] = false;
                    lblReceiptNumber.Font.Bold = true;
                    lblReceiptNumber.Font.Italic = true;
                    rqfReceiptNumber.Enabled = true;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceiptNumber);
                }
                else
                {
                    hdfEffectiveFrom.Value = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text;
                    hdfEffectiveTo.Value = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text;
                    ViewState["AutomaticNumberingSystem"] = true;
                    lblReceiptNumber.Font.Bold = false;
                    lblReceiptNumber.Font.Italic = false;
                    rqfReceiptNumber.Enabled = false;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceiptDate);
                }
            }
        }

        #endregion

        #region Fill_Combo

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.LO_TStockTransferReceipt, objLogin_Information.LoginLanguageID, true);
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            try
            {
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                //*** Screen wise changes

                ViewState["StockTransferRecieptID"] = (Session["MM_TStockTransferReceipt"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["StockTransferReceiptID"].ToString();
                ViewState["StockTransferRecieptReferenceID"] = (Session["MM_TStockTransferReceipt"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();

                hdfCompanyID.Value = (Session["MM_TStockTransferReceipt"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["CompanyID"].ToString();
                txtCompanycode.Text = (Session["MM_TStockTransferReceipt"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["CompanyCode"].ToString();
                txtCompany.Text = (Session["MM_TStockTransferReceipt"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["Company"].ToString();
                hdfLocalCurrencyID.Value = (Session["MM_TStockTransferReceipt"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["CurrencyID"].ToString();
                txtCompanycode.ReadOnly = true;
                imgbtnCompanyCode.Enabled = false;

                txtReceiptNumber.Text = (Session["MM_TStockTransferReceipt"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["Transactionnumber"].ToString();
                txtReceiptDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime((Session["MM_TStockTransferReceipt"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["Transactiondate"]).ToShortDateString());
                
                Set_Calendar_Property(txtReceiptDate, Convert.ToDateTime((Session["MM_TStockTransferReceipt"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["Transactiondate"]));

                txtReferenceEntryNumber.Text = (Session["MM_TStockTransferReceipt"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"].ToString();
                txtEntryDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime((Session["MM_TStockTransferReceipt"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["EntryDate"]).ToShortDateString());

                Set_Calendar_Property(txtEntryDate, Convert.ToDateTime((Session["MM_TStockTransferReceipt"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["EntryDate"]));

                cmbStatus.SelectedValue = (Session["MM_TStockTransferReceipt"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["StatusID"].ToString();
                ViewState["StatusID"] = cmbStatus.SelectedValue;

                hdfStockTransferNoteID.Value = (Session["MM_TStockTransferReceipt"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["StockTransferNoteID"].ToString();
                hdfStockTransferNoteReferenceID.Value = (Session["MM_TStockTransferReceipt"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["StockTransferNoteReferenceID"].ToString();

                txtStocktransfereNote.Text = (Session["MM_TStockTransferReceipt"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["StockTransferNoteTransactionNumber"].ToString();

                if ((Session["MM_TStockTransferReceipt"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["StockTransferNoteTransactionDate"].ToString() == "")
                {
                    txtStockTransferNoteDate.Text = "";
                }
                else
                {
                    txtStockTransferNoteDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime((Session["MM_TStockTransferReceipt"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["StockTransferNoteTransactionDate"]).ToShortDateString());
                }
                ViewState["StockTransferNoteNumber"] = txtStocktransfereNote.Text;

                txtReversalNumber.Text = (Session["MM_TStockTransferReceipt"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["ReversalTransactionnumber"].ToString();

                if (((Session["MM_TStockTransferReceipt"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["ReversalTransactiondate"]).ToString() == "")
                {
                    txtReversalDate.Text = "";
                    Set_Calendar_Property(txtReversalDate, objLogin_Information.ServerDate);
                }
                else
                {
                    txtReversalDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime((Session["MM_TStockTransferReceipt"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["ReversalTransactiondate"]).ToShortDateString());
                    Set_Calendar_Property(txtReversalDate, Convert.ToDateTime((Session["MM_TStockTransferReceipt"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["ReversalTransactiondate"]));
                }
                txtReversalDate.Enabled = false;
                txtReversalRemark.Enabled = false;
                rqfvReversalDate.Enabled = false;
                ////*** Screen wise changes

                hdfShippingWarehouseID.Value = (Session["MM_TStockTransferReceipt"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["ShippingWarehouseID"].ToString();
                txtShippingWarehouseCode.Text = (Session["MM_TStockTransferReceipt"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["ShippingWarehouseCode"].ToString();
                txtShippingWarehouse.Text = (Session["MM_TStockTransferReceipt"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["ShippingWarehouse"].ToString();

                hdfReceivingWarehouseID.Value = (Session["MM_TStockTransferReceipt"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["ReceivingWarehouseID"].ToString();
                txtReceivingWarehouseCode.Text = (Session["MM_TStockTransferReceipt"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["ReceivingWarehouseCode"].ToString();
                txtReceivingWarehouse.Text = (Session["MM_TStockTransferReceipt"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["ReceivingWarehouse"].ToString();
                hdfStockIsManagedInSubDivision.Value = (Session["MM_TStockTransferReceipt"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["StockIsManagedInSubDivison"].ToString();

                hdfShippingOrganizationUnitID.Value = (Session["MM_TStockTransferReceipt"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["ShippingOrganizationUnitID"].ToString();
                txtShippingOrganizationUnitCode.Text = (Session["MM_TStockTransferReceipt"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["ShippingOrganizationUnitCode"].ToString();
                txtShippingOrganizationUnit.Text = (Session["MM_TStockTransferReceipt"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["ShippingOrganizationUnit"].ToString();
                rqfvReversalDate.Enabled = false;

                hdfReceivingOrganizationUnitID.Value = (Session["MM_TStockTransferReceipt"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["ReceivingOrganizationUnitID"].ToString();
                txtReceivingOrganizationUnitCode.Text = (Session["MM_TStockTransferReceipt"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["ReceivingOrganizationUnitCode"].ToString();
                txtReceivingOrganizationUnit.Text = (Session["MM_TStockTransferReceipt"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["ReceivingOrganizationUnit"].ToString();

                if (Convert.ToInt32(hdfReceivingOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOrganizationUnitID.Value) != 0)
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferReceipt_OU, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfReceivingOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOrganizationUnitID.Value), 0, 0, 0, true, true);
                }
                else
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.WH_TStockTransferReceipt_WH, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, Convert.ToInt32(hdfReceivingWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWarehouseID.Value), 0, true, true);
                }

                cmbNumberingSystem.SelectedValue = (Session["MM_TStockTransferReceipt"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["NumberingsystemID"].ToString();
                Set_Numbering_System_ViewState();
                cmbNumberingSystem.Enabled = false;

                txtReceivingOrganizationUnitCode.ReadOnly = true;
                imgbtnReceivingOrganizationUnit.Enabled = false;

                txtReceivingWarehouseCode.ReadOnly = true;
                imgbtnReceivingWarehouse.Enabled = false;

                txtShippingOrganizationUnitCode.ReadOnly = true;
                imgbtnShippingOrganizationUnit.Enabled = false;

                txtShippingWarehouseCode.ReadOnly = true;
                imgbtnShippingWarehouse.Enabled = false;

                hdfGroupTCDID.Value = (Session["MM_TStockTransferReceipt"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["GroupTCDID"].ToString();
                txtGroupTCDCode.Text = (Session["MM_TStockTransferReceipt"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["GroupTCDCode"].ToString();
                txtGroupTCDDescription.Text = (Session["MM_TStockTransferReceipt"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["GroupTCD"].ToString();

                txtRemark.Text = (Session["MM_TStockTransferReceipt"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["Remark"].ToString();
                txtReversalRemark.Text = (Session["MM_TStockTransferReceipt"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["ReversalRemark"].ToString();

                lblCreatedBy.Text = (Session["MM_TStockTransferReceipt"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (Session["MM_TStockTransferReceipt"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                lblModifyBy.Text = (Session["MM_TStockTransferReceipt"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (Session["MM_TStockTransferReceipt"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());
                lblAuthorizedBy.Text = (Session["MM_TStockTransferReceipt"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["AuthorizedBy"].ToString();
                lblAuthorizationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (Session["MM_TStockTransferReceipt"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["AuthorizationDate"].ToString());
                lblReversedBy.Text = (Session["MM_TStockTransferReceipt"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["ReversedBy"].ToString();
                lblReversedDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (Session["MM_TStockTransferReceipt"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["ReversedDate"].ToString());

                ViewState["RecordToBeDeleted"] = false;
                ViewState["ProperReference_GetDetail"] = true;
                //Grid New Code
                ViewState["Set_Edit_Delete_Column"] = true;

                ActivateRelatedButtons();

                if (Convert.ToByte(cmbStatus.SelectedValue) != (byte)BL_Common.Common.Enum_Common_Status.Fresh)
                {
                    txtStocktransfereNote.ReadOnly = true;
                    imgbtnStocktransfereNote.Enabled = false;
                    btnGetDetail.Enabled = false;
                }
                else
                {
                    txtStocktransfereNote.ReadOnly = false;
                    imgbtnStocktransfereNote.Enabled = true;
                    btnGetDetail.Enabled = true;
                }

                Set_Grid_Value_From_DataSet(Convert.ToByte(BL_Common.Common.Enum_SituationID.None), Convert.ToInt32(ViewState["StockTransferRecieptID"]), Convert.ToInt32(ViewState["StockTransferRecieptReferenceID"]), Convert.ToInt32(hdfStockTransferNoteID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStockTransferNoteID.Value), Convert.ToInt32(hdfStockTransferNoteReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStockTransferNoteReferenceID.Value), false);
                ////Grid New Code
                SetGridColumnsAsPerAvailableInformation();
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.LO_TStockTransferReceipt)] = null;
                txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (Session["MM_TStockTransferReceipt"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows.Count.ToString());
                txtRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (Session["MM_TStockTransferReceipt"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows.Count.ToString());

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceiptNumber);

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Component_Search_Attribute

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtShippingOrganizationUnitCode, txtShippingOrganizationUnitCode.ID, imgbtnShippingOrganizationUnit.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.Two, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, txtShippingWarehouseCode, txtShippingWarehouseCode.ID, imgbtnShippingWarehouse.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtReceivingOrganizationUnitCode, txtReceivingOrganizationUnitCode.ID, imgbtnReceivingOrganizationUnit.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.Two, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, txtReceivingWarehouseCode, txtReceivingWarehouseCode.ID, imgbtnReceivingWarehouse.ID, "", 0, "");

            if ((BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt32(Request.QueryString["SSCID"]) == BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferReceipt_OU)
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote_OU, txtStocktransfereNote, txtStocktransfereNote.ID, imgbtnStocktransfereNote.ID, "", 0, "");
            }
            else
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote_Warehouse, txtStocktransfereNote, txtStocktransfereNote.ID, imgbtnStocktransfereNote.ID, "", 0, "");
            }

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtGroupTCDCode, txtGroupTCDCode.ID, imgbtnGroupTCD.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtCompanycode, txtCompanycode.ID, imgbtnCompanyCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.LO_TStockTransferReceipt, txtReceiptNumber, txtReceiptNumber.ID, imgbtnReceiptNumber.ID, "", 0, "");

            // By Vikram
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtNumberingSystem, txtNumberingSystem.ID, "NOBUTTON", "", 0, "", Convert.ToInt16(Request.QueryString["SSCID"]));

            if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferReceipt_OU))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "True", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtReversalNumber, txtReversalNumber.ID, imgbtnReversalNumber.ID, "", 0, "", Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.OU_TStockTransferReceipt_Reversal));
            }
            else if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WH_TStockTransferReceipt_WH))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "True", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtReversalNumber, txtReversalNumber.ID, imgbtnReversalNumber.ID, "", 0, "", Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WH_StockTransferReceipt_Reversal));
            }



        }
        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                rqfvStatus.ErrorMessage = (Session["LO_TStockTransferReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvReceiptDate.ErrorMessage = (Session["LO_TStockTransferReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyThree]["Description"].ToString();
                rqfvEntryDate.ErrorMessage = (Session["LO_TStockTransferReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvNumberingSystem.ErrorMessage = (Session["LO_TStockTransferReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvStocktransfereNoteNo.ErrorMessage = (Session["LO_TStockTransferReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString();
                rqfvCompanyCode.ErrorMessage = (Session["LO_TStockTransferReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree]["Description"].ToString();
                rqfReceiptNumber.ErrorMessage = (Session["LO_TStockTransferReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven]["Description"].ToString();
                rqfvReversalDate.ErrorMessage = (Session["LO_TStockTransferReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFour]["Description"].ToString();
                rqfvStocktransferNoteNo_GetDetail.ErrorMessage = (Session["LO_TStockTransferReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString();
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
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["MM_TStockTransferReceipt"] == null ? null : (Session["MM_TStockTransferReceipt"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferReciept]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["MM_TStockTransferReceipt"] == null ? null : (Session["MM_TStockTransferReceipt"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferReciept]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton_Top);
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["LO_TStockTransferReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["LO_TStockTransferReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton, true);
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["LO_TStockTransferReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["LO_TStockTransferReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton_Top, true);

                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton, (Session["LO_TStockTransferReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton_Top, (Session["LO_TStockTransferReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));

                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Insert_Record

        private int Insert_Record(bool varFromAuthorized, out string varStockTransferReceiptTransactionNumber, out int varStockTransferReceiptID, out int varStockTransferReceiptReferenceID)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            varStockTransferReceiptID = 0;
            varStockTransferReceiptReferenceID = 0;
            varStockTransferReceiptTransactionNumber = "";
            int varError_Number = 0;
            try
            {

                //*** Screen wise changes for parameters
                varError_Number = objWS_MaterialManagement.LO_TStockTransferReceipt_Insert(Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfReceivingOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOrganizationUnitID.Value), Convert.ToInt32(hdfReceivingWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWarehouseID.Value),
                    Convert.ToInt32(hdfShippingOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOrganizationUnitID.Value), Convert.ToInt32(hdfShippingWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWarehouseID.Value), Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue),
                    txtReceiptNumber.Text.Trim(), Convert.ToDateTime(txtReceiptDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtReceiptDate.Text))),
                    txtReferenceEntryNumber.Text.Trim(), Convert.ToDateTime(txtEntryDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEntryDate.Text))), "",
                    objLogin_Information.NullDate,
                    (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote, Convert.ToInt32(hdfStockTransferNoteID.Value.ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStockTransferNoteID.Value), Convert.ToInt32(hdfStockTransferNoteReferenceID.Value.ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStockTransferNoteReferenceID.Value),
                    Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value), txtRemark.Text.Trim(), "",
                    Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]), Convert.ToBoolean(varFromAuthorized), ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.LO_TStockTransferReceipt)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.LO_TStockTransferReceipt)] as DataSet).Copy()),
                    (Session["MM_TStockTransferReceipt_Detail_DataSet"] as DataSet), out varStockTransferReceiptTransactionNumber, out varStockTransferReceiptID, out varStockTransferReceiptReferenceID);
                //$$$ If insert into database is sucessful
                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    ViewState["FromAuthorized"] = varFromAuthorized;
                    ViewState["StockTransferReceiptTransactionNumber"] = varStockTransferReceiptTransactionNumber;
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
                    }
                    else
                    {
                        if (varFromAuthorized == false)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                        }
                    }
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceiptNumber);
                }
            }
            catch
            {
                varError_Number = -1;
                if (varFromAuthorized == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceiptNumber);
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

        protected void Cancel_Record(object sender)
        {
            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TStockTransferReceipt, Convert.ToInt32(ViewState["StockTransferRecieptID"]), Convert.ToInt32(ViewState["StockTransferRecieptReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled), 0, false, 0, null, null) == 0)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelSuccessful]["Description"].ToString();
                ViewState["StatusID"] = cmbStatus.SelectedValue;
                Set_Operation_Button();
            }
            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
            }
        }

        #endregion

        #region Reverse_Record

        protected void Reverse_Record(object sender)
        {
            string varOutputReversalTransactionNumber = "";
            int varError_Number = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToInt32(hdfReceivingOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOrganizationUnitID.Value) != 0)
            {
                varError_Number = BL_Common.Form_Common_Method.Update_Record_Status_Reverse(Session, Convert.ToByte(BL_Common.Common.Enum_SituationID.None), (short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TStockTransferReceipt, (short)BL_Common.Common.Enum_SoftwareSubComponent.OU_TStockTransferReceipt_Reversal, 0, Convert.ToInt32(ViewState["StockTransferRecieptID"]), Convert.ToInt32(ViewState["StockTransferRecieptReferenceID"]), 0, 0, "", Convert.ToDateTime(txtReversalDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtReversalDate.Text))), txtReversalRemark.Text.Trim(), true, out varOutputReversalTransactionNumber, ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.LO_TStockTransferReceipt)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.LO_TStockTransferReceipt)] as DataSet)));
            }
            else
            {
                varError_Number = BL_Common.Form_Common_Method.Update_Record_Status_Reverse(Session, Convert.ToByte(BL_Common.Common.Enum_SituationID.None), (short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TStockTransferReceipt, (short)BL_Common.Common.Enum_SoftwareSubComponent.WH_StockTransferReceipt_Reversal, 0, Convert.ToInt32(ViewState["StockTransferRecieptID"]), Convert.ToInt32(ViewState["StockTransferRecieptReferenceID"]), 0, 0, "", Convert.ToDateTime(txtReversalDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtReversalDate.Text))), txtReversalRemark.Text.Trim(), true, out varOutputReversalTransactionNumber, ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.LO_TStockTransferReceipt)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.LO_TStockTransferReceipt)] as DataSet)));
            }

            if (varError_Number == 0)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReversedSuccessfully_WithTransaction]["Description"].ToString() + varOutputReversalTransactionNumber;
                txtReversalNumber.Text = varOutputReversalTransactionNumber;
                ViewState["StatusID"] = cmbStatus.SelectedValue;
                ((DataSet)Session["MM_TStockTransferReceipt"]).Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[(int)ViewState["DataSet_RowCounter"]]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);
                ((DataSet)Session["MM_TStockTransferReceipt"]).Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[(int)ViewState["DataSet_RowCounter"]]["ReversalTransactionNumber"] = varOutputReversalTransactionNumber;
                ((DataSet)Session["MM_TStockTransferReceipt"]).Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[(int)ViewState["DataSet_RowCounter"]]["ReversalTransactionDate"] = txtReversalDate.Text;
                ((DataSet)Session["MM_TStockTransferReceipt"]).Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[(int)ViewState["DataSet_RowCounter"]]["ReversalRemark"] = txtReversalRemark.Text.Trim();
                txtReversalNumber.Text = varOutputReversalTransactionNumber;

                Set_Operation_Button();
            }
            else if (varError_Number == BL_Common.Common.Const_DataSet_Table_Exceed_InvoiceNo)
            {
                ajxmngr.Alert(lblReversalNumber.Text + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Exceed_InvoiceNo]["Description"].ToString());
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

        #region Update_Into_DataSet

        protected bool Update_Into_DataSet()
        {
            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (Session["MM_TStockTransferReceipt"] as DataSet);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"] = txtReferenceEntryNumber.Text.Trim();
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["Transactionnumber"] = txtReceiptNumber.Text.Trim();
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["Transactiondate"] = txtReceiptDate.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["EntryDate"] = txtEntryDate.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["ReversalTransactionnumber"] = txtReversalNumber.Text.Trim();
                if (txtReversalDate.Text != null)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["ReversalTransactiondate"] = txtReversalDate.Text;
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["CompanyID"] = Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["CompanyCode"] = txtCompanycode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["Company"] = txtCompany.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["ShippingWarehouseID"] = Convert.ToInt32(hdfShippingWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWarehouseID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["ShippingWarehouseCode"] = txtShippingWarehouseCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["ShippingWarehouse"] = txtShippingWarehouse.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["ReceivingWarehouseID"] = Convert.ToInt32(hdfReceivingWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWarehouseID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["ReceivingWarehouseCode"] = txtReceivingWarehouseCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["ReceivingWarehouse"] = txtReceivingWarehouse.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["ShippingOrganizationUnitID"] = Convert.ToInt32(hdfShippingOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOrganizationUnitID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["ShippingOrganizationUnitCode"] = txtShippingOrganizationUnitCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["ShippingOrganizationUnit"] = txtShippingOrganizationUnit.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["ReceivingOrganizationUnitID"] = Convert.ToInt32(hdfReceivingOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOrganizationUnitID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["ReceivingOrganizationUnitCode"] = txtReceivingOrganizationUnitCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["ReceivingOrganizationUnit"] = txtReceivingOrganizationUnit.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["StockTransferNoteTransactionNumber"] = txtStocktransfereNote.Text.Trim();

                if (txtStockTransferNoteDate.Text != null)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["StockTransferNoteTransactionDate"] = txtStockTransferNoteDate.Text;
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["StockTransferNoteID"] = Convert.ToInt32(hdfStockTransferNoteID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStockTransferNoteID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["StockTransferNoteReferenceID"] = Convert.ToInt32(hdfStockTransferNoteReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStockTransferNoteReferenceID.Value);

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["GroupTCDID"] = Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["GroupTCDCode"] = txtGroupTCDCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["GroupTCD"] = txtGroupTCDDescription.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemark.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["ReversalRemark"] = txtReversalRemark.Text.Trim();

                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                Session["MM_TStockTransferReceipt"] = Sql_MyDataSet;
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

        #region Update_Into_Detail_DataSet

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            try
            {
                SQL_MyDataSet_Detail_Information = (DataSet)Session["MM_TStockTransferReceipt_Detail_DataSet"];

                for (int i = 0; i < grdItemInformation.Items.Count; i++)
                {
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_Select] = (grdItemInformation.Items[i][pconst_grdItemInformation_Select].FindControl("chkSelectAll") as CheckBox).Checked;

                    if ((grdItemInformation.Items[i][pconst_grdItemInformation_Select].FindControl("chkSelectAll") as CheckBox).Checked == true)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TStockTransferRecieptDetail].Rows[i][pconst_grdItemInformation_StorageLocationID] = (grdItemInformation.Items[i][grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationID].UniqueName].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdItemInformation.Items[i][grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationID].UniqueName].Controls[0] as RadNumericTextBox).Text;
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TStockTransferRecieptDetail].Rows[i][pconst_grdItemInformation_StorageLocationCode.Remove(pconst_grdItemInformation_StorageLocationCode.Length - 1)] = (grdItemInformation.Items[i][pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox).Text;
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TStockTransferRecieptDetail].Rows[i][pconst_grdItemInformation_StorageLocation.Remove(pconst_grdItemInformation_StorageLocation.Length - 2)] = (grdItemInformation.Items[i][pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox).Text;

                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TStockTransferRecieptDetail].Rows[i][pconst_grdItemInformation_StorageBinID] = (grdItemInformation.Items[i][grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageBinID].UniqueName].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdItemInformation.Items[i][grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageBinID].UniqueName].Controls[0] as RadNumericTextBox).Text;
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TStockTransferRecieptDetail].Rows[i][pconst_grdItemInformation_StorageBinCode.Remove(pconst_grdItemInformation_StorageBinCode.Length - 1)] = (grdItemInformation.Items[i][pconst_grdItemInformation_StorageBinCode].Controls[0] as TextBox).Text;
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TStockTransferRecieptDetail].Rows[i][pconst_grdItemInformation_StorageBin.Remove(pconst_grdItemInformation_StorageBin.Length - 2)] = (grdItemInformation.Items[i][pconst_grdItemInformation_StorageBin].Controls[0] as TextBox).Text;

                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TStockTransferRecieptDetail].Rows[i][pconst_grdItemInformation_StorageSectionID] = (grdItemInformation.Items[i][grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageSectionID].UniqueName].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdItemInformation.Items[i][grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageSectionID].UniqueName].Controls[0] as RadNumericTextBox).Text;
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TStockTransferRecieptDetail].Rows[i][pconst_grdItemInformation_StorageSectionCode.Remove(pconst_grdItemInformation_StorageSectionCode.Length - 1)] = (grdItemInformation.Items[i][pconst_grdItemInformation_StorageSectionCode].Controls[0] as TextBox).Text;
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TStockTransferRecieptDetail].Rows[i][pconst_grdItemInformation_StorageSection.Remove(pconst_grdItemInformation_StorageSection.Length - 2)] = (grdItemInformation.Items[i][pconst_grdItemInformation_StorageSection].Controls[0] as TextBox).Text;

                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TStockTransferRecieptDetail].Rows[i][pconst_grdItemInformation_StockIsManagedInStorageBin] = (grdItemInformation.Items[i][pconst_grdItemInformation_StockIsManagedInStorageBin].Controls[0] as CheckBox).Checked;

                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TStockTransferRecieptDetail].Rows[i][pconst_grdItemInformation_ReceivedUnits] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (grdItemInformation.Items[i][pconst_grdItemInformation_ReceivedUnits].Controls[0] as TextBox).Text);
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TStockTransferRecieptDetail].Rows[i][pconst_grdItemInformation_Remark] = (grdItemInformation.Items[i][pconst_grdItemInformation_Remark].Controls[0] as TextBox).Text;
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TStockTransferRecieptDetail].Rows[i][pconst_grdItemInformation_Remark1] = (grdItemInformation.Items[i][pconst_grdItemInformation_Remark1].Controls[0] as TextBox).Text;

                    }
                }
                Session["MM_TStockTransferReceipt_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        #endregion

        #region Update_Record

        private int Update_Record(bool varFromAuthorized)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            int varError_Number = 0;
            DataSet Sql_MyDataSet = new DataSet();
            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
            try
            {

                varError_Number = objWS_MaterialManagement.LO_TStockTransferReceipt_Update(Convert.ToInt32(ViewState["StockTransferRecieptReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["StockTransferRecieptReferenceID"]),
                Convert.ToInt32(ViewState["StockTransferRecieptID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["StockTransferRecieptID"]),
                txtReceiptNumber.Text.Trim(), Convert.ToDateTime(txtReceiptDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtReceiptDate.Text))), txtReferenceEntryNumber.Text.Trim(),
                Convert.ToDateTime(txtEntryDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEntryDate.Text))), (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote,
                Convert.ToInt32(hdfStockTransferNoteID.Value.ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStockTransferNoteID.Value), Convert.ToInt32(hdfStockTransferNoteReferenceID.Value.ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStockTransferNoteReferenceID.Value.ToString()),
                Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value), txtRemark.Text.Trim(),
                Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]),
                Convert.ToBoolean(ViewState["RecordToBeDeleted"]),
                (Session["MM_TStockTransferReceipt_Detail_DataSet"] as DataSet), ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.LO_TStockTransferReceipt)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.LO_TStockTransferReceipt)] as DataSet).Copy()), varFromAuthorized);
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
                objWS_MaterialManagement = null;
            }
            return varError_Number;
        }
        #endregion

        #region Update_Record_Status

        protected void Update_Record_Status()
        {
            try
            {
                if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TStockTransferReceipt, Convert.ToInt32(ViewState["StockTransferRecieptID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["StockTransferRecieptID"].ToString()), Convert.ToInt32(ViewState["StockTransferRecieptReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["StockTransferRecieptReferenceID"]), Convert.ToByte(cmbStatus.SelectedValue), 0, false, 0, null, null) == 0)
                {
                    ViewState["StatusID"] = cmbStatus.SelectedValue;
                    Set_Operation_Button();
                    if (Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled))
                    {
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelSuccessful]["Description"].ToString();

                    }
                    if (Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse))
                    {
                       // lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReversedSuccessfully]["Description"].ToString();

                    }
                }
                else
                {
                    if (Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled))
                    {
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelFail]["Description"].ToString();

                    }
                    if (Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse))
                    {
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReversedFailed]["Description"].ToString();

                    }
                }

            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
            }
            finally
            {

            }

        }

        #endregion

        #region Stock_transfer_Note_value

        protected void SetRelatedInformation()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;

            // Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote, txtStocktransfereNote.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtStocktransfereNote.ID, out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfReceivingOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOrganizationUnitID.Value), Convert.ToInt32(hdfReceivingWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWarehouseID.Value), Convert.ToInt32(hdfStockTransferNoteID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStockTransferNoteID.Value), Convert.ToInt32(hdfStockTransferNoteReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStockTransferNoteReferenceID.Value), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtStocktransfereNote.Text.Trim(), BL_Common.Common.Enum_SituationID.Three);
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote, txtStocktransfereNote.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtStocktransfereNote.ID, out My_DataRow, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfReceivingOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOrganizationUnitID.Value), Convert.ToInt32(hdfReceivingWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWarehouseID.Value), Convert.ToInt32(hdfStockTransferNoteID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStockTransferNoteID.Value), Convert.ToInt32(hdfStockTransferNoteReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStockTransferNoteReferenceID.Value), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtStocktransfereNote.Text.Trim(), BL_Common.Common.Enum_SituationID.Three);

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User))
            {
                if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == false)
                {
                    hdfReceivingOrganizationUnitID.Value = My_DataRow["ReceivingOrganizationUnitID"].ToString();
                    txtReceivingOrganizationUnitCode.Text = My_DataRow["ReceivingOrganizationUnitCode"].ToString();
                    txtReceivingOrganizationUnit.Text = My_DataRow["ReceivingOrganizationUnit"].ToString();
                    hdfReceivingWarehouseID.Value = My_DataRow["ReceivingWarehouseID"].ToString();
                    txtReceivingWarehouseCode.Text = My_DataRow["ReceivingWarehouseCode"].ToString();
                    txtReceivingWarehouse.Text = My_DataRow["ReceivingWarehouse"].ToString();
                    hdfStockIsManagedInSubDivision.Value = My_DataRow["StockIsManagedInSubDivison"].ToString();

                    if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == false)
                    {
                        if (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) != 0 && Convert.ToInt32(hdfReceivingOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOrganizationUnitID.Value) != 0)
                        {
                            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferReceipt_OU, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfReceivingOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOrganizationUnitID.Value), 0, 0, 0, true, true);
                            if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                            {
                                Set_Numbering_System_ViewState();
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceiptNumber);
                            }
                        }
                        else if (Convert.ToInt32(hdfReceivingWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWarehouseID.Value) != 0)
                        {
                            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.WH_TStockTransferReceipt_WH, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, Convert.ToInt32(hdfReceivingWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWarehouseID.Value), 0, true, true);
                            if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                            {
                                Set_Numbering_System_ViewState();
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceiptNumber);
                            }
                        }
                        else
                        {
                            cmbNumberingSystem.Items.Clear();
                            txtNumberingSystem.Text = "";
                            ViewState["AutomaticNumberingSystem"] = false;
                            lblReceiptNumber.Font.Bold = true;
                            lblReceiptNumber.Font.Italic = true;
                            rqfReceiptNumber.Enabled = true;
                        }
                    }
                    if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(Request.QueryString["SSCID"]), (Session["LO_TStockTransferReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        Set_Operation_Button();
                    }

                }
            }

            hdfShippingOrganizationUnitID.Value = My_DataRow["ShippingOrganizationUnitID"].ToString();
            txtShippingOrganizationUnitCode.Text = My_DataRow["ShippingOrganizationUnitCode"].ToString();
            txtShippingOrganizationUnit.Text = My_DataRow["ShippingOrganizationUnit"].ToString();

            hdfShippingWarehouseID.Value = My_DataRow["ShippingWarehouseID"].ToString();
            txtShippingWarehouseCode.Text = My_DataRow["ShippingWarehouseCode"].ToString();
            txtShippingWarehouse.Text = My_DataRow["ShippingWarehouse"].ToString();

        }

        #endregion

        #region Delete_From_DataSet

        protected bool Delete_From_DataSet(DataSet Sql_MyDataSet)
        {
            bool varReturnVal = true;
            try
            {
                // Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                varReturnVal = false;
            }
            return varReturnVal;
        }

        #endregion

        #region Saving Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button enum_Operation_Button, object sender)
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)Session["MM_TStockTransferReceipt_Detail_DataSet"];
            try
            {
                DateTime varEffectiveFrom;
                DateTime varEffectiveTo;

                varEffectiveFrom = Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text));
                varEffectiveTo = Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text));// == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)

                if (BL_Common.Form_Common_Method.TransactionDate_Validation(Session, ajxmngr, lblReceiptdate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtReceiptDate.Text)), objLogin_Information.NullDate, Convert.ToInt32(cmbNumberingSystem.SelectedValue), varEffectiveFrom, varEffectiveTo) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceiptDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Form_Common_Method.EntryDate_Validation_New(Session, ajxmngr, lblEntryDate, lblReceiptdate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEntryDate.Text)), objLogin_Information.NullDate, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtReceiptDate.Text))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEntryDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }


                if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize ? true : false), false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["LO_TStockTransferReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected(SQL_MyDataSet_Detail_Information.Tables[0], pconst_grdItemInformation_Select) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    DataSet Sql_MyDataSet = new DataSet();
                    Sql_MyDataSet = (Session["MM_TStockTransferReceipt"] as DataSet);
                    if ((Convert.ToInt32(hdfStockTransferNoteID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStockTransferNoteID.Value) != Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[(int)ViewState["DataSet_RowCounter"]]["StockTransferNoteID"])
                        || Convert.ToInt32(hdfStockTransferNoteReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStockTransferNoteReferenceID.Value) != Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[(int)ViewState["DataSet_RowCounter"]]["StockTransferNoteReferenceID"])))
                    {
                        ViewState["RecordToBeDeleted"] = true;
                    }
                    else
                    {
                        ViewState["RecordToBeDeleted"] = false;
                    }
                }


                if ((cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse))))
                {

                    if (BL_Common.Form_Common_Method.EntryDate_Validation_New(Session, ajxmngr, lblReversalDate, lblReceiptdate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtReversalDate.Text)), objLogin_Information.NullDate, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtReceiptDate.Text))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReversalDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    int varReturnValue = 0;
                    int varOutputRowCounter = 0;
                    objWS_Common = new WS_DentaSoft.WS_Common();
                    varReturnValue = objWS_Common.Saving_Validation_For_Allow_Negative_Stock(BL_Common.Common.Enum_GridType.Select, BL_Common.Common.Enum_SoftwareSubComponent.LO_TStockTransferReceipt_Reversal, (Session["MM_TStockTransferReceipt_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferRecieptDetail], Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfReceivingOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOrganizationUnitID.Value), Convert.ToInt32(hdfReceivingWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWarehouseID.Value), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtReceiptDate.Text)), out varOutputRowCounter);

                    switch (varReturnValue)
                    {
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NotAllow_NegativeStock:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NotAllow_NegativeStock]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_ReceivedUnits, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }

                    }
                }

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_Select]) == true)
                    {
                        if (Convert.ToDouble(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_ReceivedUnits]) == 0)
                        {
                            ajxmngr.Alert((Session["LO_TStockTransferReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString() + (i + 1).ToString());
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_ReceivedUnits, false);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                        if (hdfReceivingOrganizationUnitID.Value != "" && hdfReceivingOrganizationUnitID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                        {
                            if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_StorageLocationID]) == 0)
                            {
                                ajxmngr.Alert((Session["LO_TStockTransferReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyNine]["Description"].ToString() + (i + 1).ToString());
                                if (objLogin_Information.MultiLanguageSupported == true)
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_StorageLocationCode, false);
                                }
                                else
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_StorageLocation, false);
                                }
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                        else if (hdfReceivingWarehouseID.Value != "" && hdfReceivingWarehouseID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType && Convert.ToBoolean(hdfStockIsManagedInSubDivision.Value == "" ? false.ToString() : hdfStockIsManagedInSubDivision.Value) == true)
                        {
                            if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_StorageSectionID]) == 0 && (Convert.ToBoolean(hdfStockIsManagedInSubDivision.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStockIsManagedInSubDivision.Value) == true))
                            {
                                ajxmngr.Alert((Session["LO_TStockTransferReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirty]["Description"].ToString() + (i + 1).ToString());
                                if (objLogin_Information.MultiLanguageSupported == true)
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_StorageSectionCode, false);
                                }
                                else
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_StorageSection, false);
                                }
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                            if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_StockIsManagedInStorageBin]) == true && Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_StorageBinID]) == 0)
                            {
                                ajxmngr.Alert((Session["LO_TStockTransferReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne]["Description"].ToString() + (i + 1).ToString());
                                if (objLogin_Information.MultiLanguageSupported == true)
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_StorageBinCode, false);
                                }
                                else
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_StorageBin, false);
                                }
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }

                        }
                    }
                }

                if ((enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Save && cmbStatus.SelectedValue == Convert.ToString((byte)BL_Common.Common.Enum_Common_Status.Authorize)) || enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize)
                {
                    if (hdfShippingOrganizationUnitID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType && hdfReceivingOrganizationUnitID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        if (Convert.ToInt32(hdfShippingOrganizationUnitID.Value) == Convert.ToInt32(hdfReceivingOrganizationUnitID.Value))
                        {
                            ajxmngr.Alert((Session["LO_TStockTransferReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShippingOrganizationUnitCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                    if (hdfShippingWarehouseID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType && hdfReceivingWarehouseID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        if (Convert.ToInt32(hdfShippingWarehouseID.Value) == Convert.ToInt32(hdfReceivingWarehouseID.Value))
                        {
                            ajxmngr.Alert((Session["LO_TStockTransferReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFive]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShippingWarehouseCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                    int varReturnValue = 0;
                    varReturnValue = objWS_MaterialManagement.MM_TStockTransfereReceipt_SavingValidations(Convert.ToInt32(ViewState["StockTransferRecieptReferenceID"]), objLogin_Information.LoginFinancialYearID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfReceivingOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOrganizationUnitID.Value), Convert.ToInt32(hdfShippingOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOrganizationUnitID.Value), Convert.ToInt32(hdfReceivingWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWarehouseID.Value), Convert.ToInt32(hdfShippingWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWarehouseID.Value), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtReceiptDate.Text)), objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Warehouse_User) ? Convert.ToByte(hdfLocalCurrencyID.Value) : Convert.ToByte(objLogin_Information.LocalCurrencyID), Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value), Convert.ToInt32(hdfStockTransferNoteID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStockTransferNoteID.Value), Convert.ToInt32(hdfStockTransferNoteReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStockTransferNoteReferenceID.Value), Convert.ToDateTime(txtStockTransferNoteDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtStockTransferNoteDate.Text))),
                        0);
                    switch (varReturnValue)
                    {
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Receiving_OrganizationUnit:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Receiving_OrganizationUnit]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingOrganizationUnitCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Shipping_OrganizationUnit:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Shipping_OrganizationUnit]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShippingOrganizationUnitCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }

                        //case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Receiving_Warehouse:
                        //    {
                        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Receiving_Warehouse]["Description"].ToString());
                        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingWarehouseCode);
                        //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //    }
                        //case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Shipping_Warehouse:
                        //    {
                        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Shipping_Warehouse]["Description"].ToString());
                        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShippingWarehouseCode);
                        //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //    }

                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Company:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Company]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanycode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Group_TCD:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Group_TCD]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCDCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Warehouse_Company_Unmapped_Or_Locked:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Warehouse_Company_Unmapped_Or_Locked]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingWarehouseCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFive:
                            {
                                ajxmngr.Alert((Session["LO_TStockTransferReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFive]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStocktransfereNote);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                    }

                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_Select]) == true)
                        {
                            varReturnValue = 0;
                            varReturnValue = (objWS_MaterialManagement.MM_TStockReceiptDetail_SavingValidations_Detail(objLogin_Information.LoginReferenceID, objLogin_Information.LoginFinancialYearID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfReceivingOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOrganizationUnitID.Value), Convert.ToInt32(hdfReceivingWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWarehouseID.Value), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_ItemID]), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_UOMID]), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_StorageLocationID]), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_StorageSectionID]), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_StorageBinID]), (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MItemAccountDefination, objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Warehouse_User) ? Convert.ToByte(hdfLocalCurrencyID.Value) : Convert.ToByte(objLogin_Information.LocalCurrencyID), Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_ItemNatureID]), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtReceiptDate.Text)), (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Stock_Account, 0, Convert.ToInt32(hdfStockTransferNoteID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStockTransferNoteID.Value), Convert.ToInt32(hdfStockTransferNoteReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStockTransferNoteReferenceID.Value), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_StockTransferNoteDetailID]), Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_ReceivedUnits]),
                                0));
                            switch (varReturnValue)
                            {
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Item:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Item]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_Select, false);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_UserRights_For_Item:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_UserRights_For_Item]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_Select, false);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemLocked:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemLocked]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_Select, false);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_OrgUnit:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_OrgUnit]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_Select, false);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_Warehouse:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_Warehouse]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_Select, false);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Unit_Of_Measure:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Unit_Of_Measure]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_Select, false);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UOM_NotConvertible:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UOM_NotConvertible]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_Select, false);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Account_For_Item:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Account_For_Item]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_Select, false);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }

                                //case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Storage_Location:
                                //    {
                                //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Storage_Location]["Description"].ToString());
                                //        if (objLogin_Information.MultiLanguageSupported == true)
                                //        {
                                //            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_StorageLocationCode, false);
                                //        }
                                //        else
                                //        {
                                //            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_StorageLocation, false);
                                //        }

                                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                //    }
                                //case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Storage_Section:
                                //    {
                                //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Storage_Section]["Description"].ToString());
                                //        if (objLogin_Information.MultiLanguageSupported == true)
                                //        {
                                //            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_StorageSectionCode, false);
                                //        }
                                //        else
                                //        {
                                //            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_StorageSection, false);
                                //        }

                                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                //    }
                                //case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_StockMaintained_StorageSection:
                                //    {
                                //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_StockMaintained_StorageSection]["Description"].ToString());
                                //        if (objLogin_Information.MultiLanguageSupported == true)
                                //        {
                                //            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_StorageSectionCode, false);
                                //        }
                                //        else
                                //        {
                                //            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_StorageSection, false);
                                //        }

                                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                //    }
                                //case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Storage_Bin:
                                //    {
                                //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Storage_Bin]["Description"].ToString());
                                //        if (objLogin_Information.MultiLanguageSupported == true)
                                //        {
                                //            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_StorageBinCode, false);
                                //        }
                                //        else
                                //        {
                                //            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_StorageBin, false);
                                //        }
                                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                //    }
                                //case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_StockMaintained_StorageBin:
                                //    {
                                //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_StockMaintained_StorageBin]["Description"].ToString());
                                //        if (objLogin_Information.MultiLanguageSupported == true)
                                //        {
                                //            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_StorageBinCode, false);
                                //        }
                                //        else
                                //        {
                                //            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_StorageBin, false);
                                //        }
                                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                //    }
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyTwo:
                                    {
                                        ajxmngr.Alert((Session["LO_TStockTransferReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyTwo]["Description"].ToString() + (i + 1).ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_ReceivedUnits, false);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                            }
                        }
                    }
                }
            }
            catch  
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }

            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }
        #endregion

        //protected void Set_MultiLanguage_Attribute()
        //{
        //    btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.LO_TStockTransferReceipt) + ",'" + ViewState["StockTransferRecieptID"].ToString() + "','" + ViewState["StockTransferRecieptReferenceID"].ToString() + "',0,true,0)");
        //    btnLanguage_Top.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.LO_TStockTransferReceipt) + ",'" + ViewState["StockTransferRecieptID"].ToString() + "','" + ViewState["StockTransferRecieptReferenceID"].ToString() + "',0,true,0)");

        //    if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse)))
        //    {
        //        btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.LO_TStockTransferReceipt) + ",'" + ViewState["StockTransferRecieptID"].ToString() + "','" + ViewState["StockTransferRecieptReferenceID"].ToString() + "',0,true, '" + Convert.ToByte(BL_Common.Common.Enum_SoftwareSubComponent_Functions.Stock_Transfere_Reversal) + "')");
        //        btnLanguage_Top.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.LO_TStockTransferReceipt) + ",'" + ViewState["StockTransferRecieptID"].ToString() + "','" + ViewState["StockTransferRecieptReferenceID"].ToString() + "',0,true, '" + Convert.ToByte(BL_Common.Common.Enum_SoftwareSubComponent_Functions.Stock_Transfere_Reversal) + "')");
        //    }
        //    else
        //    {
        //        btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.LO_TStockTransferReceipt) + ",'" + ViewState["StockTransferRecieptID"].ToString() + "','" + ViewState["StockTransferRecieptReferenceID"].ToString() + "',0,true,0)");
        //        btnLanguage_Top.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.LO_TStockTransferReceipt) + ",'" + ViewState["StockTransferRecieptID"].ToString() + "','" + ViewState["StockTransferRecieptReferenceID"].ToString() + "',0,true,0)");
        //    }

        //}

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;

            byte varSituationID = Convert.ToByte(BL_Common.Common.Enum_SituationID.None);
            if (Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse))
            {
                varSituationID = Convert.ToByte(BL_Common.Common.Enum_SituationID.One);
            }
            ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Material_Management) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.LO_TStockTransferReceipt) + ",'" + ViewState["StockTransferRecieptID"].ToString() + "','" + ViewState["StockTransferRecieptReferenceID"].ToString() + "',0,true," + varSituationID + ")", true);
        }


        #region Set_Value_As_Login

        protected void Set_Value_As_Login()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                txtCompanycode.Text = objLogin_Information.LoginCompanyCode;
                txtCompany.Text = objLogin_Information.LoginCompany;
                hdfCompanyID.Value = Convert.ToString(objLogin_Information.LoginCompanyID);
                txtCompanycode.ReadOnly = true;
                imgbtnCompanyCode.Enabled = false;
                txtReceivingOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                txtReceivingOrganizationUnit.Text = objLogin_Information.LoginOrganizationUnit;
                hdfReceivingOrganizationUnitID.Value = Convert.ToString(objLogin_Information.LoginOrganizationUnitID);

                txtReceivingOrganizationUnitCode.ReadOnly = true;
                imgbtnReceivingOrganizationUnit.Enabled = false;
                txtReceivingWarehouseCode.ReadOnly = true;
                imgbtnReceivingWarehouse.Enabled = false;

                if (Convert.ToInt32(hdfReceivingOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOrganizationUnitID.Value) != 0)
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferReceipt_OU, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value), Convert.ToInt32(hdfReceivingOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOrganizationUnitID.Value), 0, 0, 0, true, true);
                    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                        Set_Numbering_System_ViewState();
                    }
                    else
                    {
                        cmbNumberingSystem.Items.Clear();
                        txtNumberingSystem.Text = "";
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanycode);
                    }

                }
                else
                {
                    cmbNumberingSystem.Items.Clear();
                    txtNumberingSystem.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanycode);
                }

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceiptNumber);
            }

            //if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Warehouse_User))
            //{
            //    txtReceivingWarehouseCode.Text = objLogin_Information.LoginWarehouseCode;
            //    txtReceivingWarehouse.Text = objLogin_Information.LoginWarehouse;
            //    hdfReceivingWarehouseID.Value = Convert.ToString(objLogin_Information.LoginWarehouseID);
            //    hdfStockIsManagedInSubDivision.Value = objLogin_Information.LoginWareHouseStockManagedInStorageSection.ToString();
            //    txtReceivingWarehouseCode.ReadOnly = true;
            //    imgbtnReceivingWarehouse.Enabled = false;

            //    txtReceivingOrganizationUnitCode.ReadOnly = true;
            //    imgbtnReceivingOrganizationUnit.Enabled = false;

            //    if (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) != 0)
            //    {
            //        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.WH_TStockTransferReceipt_WH, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, Convert.ToInt32(hdfReceivingWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWarehouseID.Value), 0, true, true);
            //        if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            //        {
            //            txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
            //            Set_Numbering_System_ViewState();
            //        }
            //        else
            //        {
            //            cmbNumberingSystem.Items.Clear();
            //            txtNumberingSystem.Text = "";
            //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanycode);
            //        }

            //    }
            //    else
            //    {
            //        cmbNumberingSystem.Items.Clear();
            //        txtNumberingSystem.Text = "";
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanycode);
            //    }

            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanycode);
            //}
            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User))
            {
                txtCompanycode.Text = objLogin_Information.LoginCompanyCode;
                txtCompany.Text = objLogin_Information.LoginCompany;
                hdfCompanyID.Value = Convert.ToString(objLogin_Information.LoginCompanyID);
                txtCompanycode.ReadOnly = true;
                imgbtnCompanyCode.Enabled = false;
                rqfvCompanyCode.Enabled = false;


                if (Convert.ToInt16(Request.QueryString["SSCID"]) == (short)BL_Common.Common.Enum_SoftwareSubComponent.WH_TStockTransferReceipt_WH)
                {
                    txtReceivingOrganizationUnitCode.ReadOnly = true;
                    imgbtnReceivingOrganizationUnit.Enabled = false;
                }

                if (Convert.ToInt16(Request.QueryString["SSCID"]) == (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferReceipt_OU)
                {
                    txtReceivingWarehouseCode.ReadOnly = true;
                    imgbtnReceivingWarehouse.Enabled = false;
                }
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceiptNumber);
            }
        }



        #endregion

        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes            
                if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Warehouse_User))
                {
                    hdfCompanyID.Value = "";
                    txtCompanycode.Text = "";
                    txtCompany.Text = "";
                    txtCompanycode.ReadOnly = false;
                    imgbtnCompanyCode.Enabled = true;
                }

                hdfShippingOrganizationUnitID.Value = "";
                txtShippingOrganizationUnitCode.Text = "";
                txtShippingOrganizationUnit.Text = "";

                hdfReceivingOrganizationUnitID.Value = "";
                txtReceivingOrganizationUnitCode.Text = "";
                txtReceivingOrganizationUnit.Text = "";

                hdfShippingWarehouseID.Value = "";
                txtShippingWarehouseCode.Text = "";
                txtShippingWarehouse.Text = "";

                hdfReceivingWarehouseID.Value = "";
                txtReceivingWarehouseCode.Text = "";
                txtReceivingWarehouse.Text = "";
                hdfStockIsManagedInSubDivision.Value = "";

                txtNumberingSystem.Text = "";
                txtShippingOrganizationUnitCode.Text = "";
                txtShippingOrganizationUnit.Text = "";
                txtRemark.Text = "";
                txtReceiptNumber.Text = "";

                txtReferenceEntryNumber.Text = "";

                txtRecord.Text = "";
                txtStocktransfereNote.Text = "";
                txtReferenceEntryNumber.Text = "";
                txtEntryDate.Text = "";
                txtReversalNumber.Text = "";
                txtReversalDate.Text = "";

                txtReversalDate.Enabled = true;
                txtReversalRemark.Enabled = true;
                txtReversalRemark.Text = "";
                rqfvReversalDate.Enabled = false;
                lblReversalDate.Font.Bold = false;

                txtReceiptDate.Text = "";
                txtStockTransferNoteDate.Text = "";
                hdfGroupTCDID.Value = "";
                txtGroupTCDCode.Text = "";
                txtGroupTCDDescription.Text = "";

                cmbNumberingSystem.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                Set_Calendar_Property(txtReceiptDate, objLogin_Information.ServerDate);
                Set_Calendar_Property(txtEntryDate, objLogin_Information.ServerDate);
                Set_Calendar_Property(txtReversalDate, objLogin_Information.ServerDate);

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";
                lblAuthorizedBy.Text = "";
                lblAuthorizationDate.Text = "";
                lblReversedBy.Text = "";
                lblReversedDate.Text = "";

                lblRecord.Text = "";
                lblRecord_Top.Text = "";
                txtRecord.Text = "";
                txtRecord_Top.Text = "";

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                ViewState["ImageButtonClicked"] = false;
                ViewState["ScreenInEditMode"] = false;
                ViewState["Search_From_TextChange"] = false;
                ViewState["StockTransferRecieptID"] = 0;
                ViewState["StockTransferRecieptReferenceID"] = objLogin_Information.LoginReferenceID;
                ViewState["Set_Edit_Delete_Column"] = true;
                ViewState["StatusID"] = 0;
                ViewState["ConfirmationPostBack"] = false;
                ViewState["RecordToBeDeleted"] = false;

                ActivateRelatedButtons();

                txtStocktransfereNote.ReadOnly = false;
                imgbtnStocktransfereNote.Enabled = true;
                btnGetDetail.Enabled = true;

                hdfStockTransferNoteID.Value = "";
                cmbNumberingSystem.Enabled = true;
                hdfStockTransferNoteReferenceID.Value = "";

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Default_Value_In_Controls();
                    if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Warehouse_User))
                    {
                        cmbNumberingSystem.SelectedValue = Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual).ToString();
                    }
                    else
                    {
                        cmbNumberingSystem.Items.Clear();
                    }
                    Set_Value_As_Login();
                }

                if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User))
                {
                    Set_Value_As_Login();
                }
                // rqfvReversalDate.Enabled = false;

                SetGridColumnsAsPerAvailableInformation();

                if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                {
                    txtReceivingOrganizationUnitCode.ReadOnly = true;
                    imgbtnReceivingOrganizationUnit.Enabled = false;
                    txtReceivingWarehouseCode.ReadOnly = true;
                    imgbtnReceivingWarehouse.Enabled = false;
                }
                if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Warehouse_User))
                {
                    txtReceivingWarehouseCode.ReadOnly = true;
                    imgbtnReceivingWarehouse.Enabled = false;

                    txtReceivingOrganizationUnitCode.ReadOnly = true;
                    imgbtnReceivingOrganizationUnit.Enabled = false;
                }
                (Session["MM_TStockTransferReceipt_Detail_DataSet"] as DataSet).Tables[0].Rows.Clear();
                grdItemInformation.DataSource = (Session["MM_TStockTransferReceipt_Detail_DataSet"] as DataSet);
                grdItemInformation.DataBind();
                Session["MM_TStockTransferReceipt"] = null;
                Session["MM_TStockTransferReceipt_DataAdapter"] = null;
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.LO_TStockTransferReceipt)] = null;

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceiptNumber);
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
            }
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(byte varSituationID, int varStockTransferRecieptID, int varStockTransfereReferenceID, int varStockTransferNoteID, int varStockTransfereNoteReferenceID, bool varFromClearScreen)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            DataSet SQL_MyDataSet_Detail_Information_Warehouse = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            try
            {
                if (varFromClearScreen == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdItemInformation);
                    Session["MM_TStockTransferReceipt_Detail_DataSet"] = SQL_MyDataSet_Detail_Information.Copy();
                    Session["MM_TStockTransferReceipt_Detail_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else
                {
                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                    //*** Screen wise changes for parameterConvert.ToInt32(hdfReceivingOrganizationUnitID.Value=="" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOrganizationUnitID.Value)
                    SQL_MyDataSet_Detail_Information = objWS_MaterialManagement.LO_TStockTransferReceipt_Search_Detail_Information(Convert.ToInt16(Request.QueryString["SSCID"]), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfReceivingOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOrganizationUnitID.Value), Convert.ToInt32(hdfReceivingWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWarehouseID.Value), 0, varStockTransfereReferenceID, varStockTransferRecieptID, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote, varStockTransferNoteID, varStockTransfereNoteReferenceID, varSituationID);
                    Session["MM_TStockTransferReceipt_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                    Session["MM_TStockTransferReceipt_Detail_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        private void Set_Grid_Value_From_DataSet(byte varSituationID, int varStockTransferRecieptID, int varStockTransfereReference, int varStockTransferNoteID, int varStockTransfereNoteReferenceID, bool varFromClearScreen)
        {
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                if ((Search_Detail_Information(varSituationID, varStockTransferRecieptID, varStockTransfereReference, varStockTransferNoteID, varStockTransfereNoteReferenceID, varFromClearScreen)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdItemInformation.DataSource = (DataSet)Session["MM_TStockTransferReceipt_Detail_DataSet"];
                    grdItemInformation.DataBind();
                }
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

        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            if (txtStocktransfereNote.Text == "")
            {
                ajxmngr.Alert((Session["LO_TStockTransferReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStocktransfereNote);
            }
            else
            {
                ViewState["Set_Edit_Delete_Column"] = true;
                Set_Grid_Value_From_DataSet(Convert.ToByte(BL_Common.Common.Enum_SituationID.One), Convert.ToInt32(ViewState["StockTransferRecieptID"]), Convert.ToInt32(ViewState["StockTransferRecieptReferenceID"]), Convert.ToInt32(hdfStockTransferNoteID.Value.ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStockTransferNoteID.Value), Convert.ToInt32(hdfStockTransferNoteReferenceID.Value.ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStockTransferNoteReferenceID.Value), false);
            }

        }

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        #region Activate_Related_Buttons

        private void ActivateRelatedButtons()
        {
            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                lnkbtnUploadDocument.Enabled = true;
                lnkbtnUploadDocument.Attributes.Add("OnClick", "Open_ScanDocument('" + Convert.ToInt32(ViewState["StockTransferRecieptID"]) + "','" + Convert.ToInt32(ViewState["StockTransferRecieptReferenceID"]) + "'," + (short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TStockTransferReceipt + "," + 0 + ")");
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
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                try
                {
                    //*** Screen wise changes for softwaresubcomponent
                    if (Request.QueryString["SSCID"] != null)
                    {
                        if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferReceipt_OU))
                        {
                            SQL_MyScreenInitialInformation_DataSet = objWS_MaterialManagement.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferReceipt_OU);
                        }
                        else if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WH_TStockTransferReceipt_WH))
                        {
                            SQL_MyScreenInitialInformation_DataSet = objWS_MaterialManagement.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.WH_TStockTransferReceipt_WH);
                        }

                        Session["LO_TStockTransferReceipt_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                        //_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.LO_TStockTransferReceipt, hlnkHelp);
                        ViewState["ImageButtonClicked"] = false;
                        ViewState["ScreenInEditMode"] = false;
                        ViewState["Search_From_TextChange"] = false;

                        ViewState["DataSet_RowCounter"] = -1;
                        ViewState["StockTransferRecieptID"] = 0;

                        ViewState["StockTransferRecieptReferenceID"] = objLogin_Information.LoginReferenceID;

                        ViewState["Set_Edit_Delete_Column"] = true;
                        ViewState["StatusID"] = 0;
                        ViewState["ConfirmationPostBack"] = false;
                        ViewState["RecordToBeDeleted"] = false;

                        ActivateRelatedButtons();
                        Fill_Combo();
                        Set_Default_Value_In_Controls();

                        Set_Operation_Button();

                        Set_Atribute_For_Search_Component_And_Link_Window();
                        Set_Value_As_Login();
                        Set_Grid_Value_From_DataSet(Convert.ToByte(BL_Common.Common.Enum_SituationID.None), Convert.ToInt32(ViewState["StockTransferRecieptID"]), Convert.ToInt32(ViewState["StockTransferRecieptReferenceID"]), 0, 0, true);
                        Set_Validator_Error_Message();

                        //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, (Session["LO_TStockTransferReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmTStockTransferReceipt);

                        if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                        {
                            grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Remark1].Visible = true;
                            grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].Visible = true;
                        }
                        else
                        {
                            grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Remark1].Visible = false;
                            grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].Visible = false;
                        }

                        btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                        if (Request["TransactionNumber"] != null)
                        {
                            ViewState["Search_From_TextChange"] = true;
                            txtReceiptNumber.Text = Request["TransactionNumber"].ToString();
                            btnSearch_Click(sender, e);
                        }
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

        protected void txtRecord_Top_TextChanged(object sender, EventArgs e)
        {
            txtRecord_Top.Text = txtRecord.Text;
        }

        protected void txtRecord_TextChanged(object sender, EventArgs e)
        {
            txtRecord_Top.Text = txtRecord.Text;
        }

        protected void cmbNumberingSystem_SelectedIndexChanged(object sender, EventArgs e)
        {
            Set_Numbering_System_ViewState();
        }

        protected void txtCompanycode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow MyDataRow;

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtCompanycode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCompanycode.ID, out MyDataRow, 0, Convert.ToInt32(hdfReceivingWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWarehouseID.Value), txtCompanycode.Text.Trim(), false, true, 0, 0, BL_Common.Common.Enum_SituationID.Three);
            ViewState["ImageButtonClicked"] = false;
            hdfCompanyID.Value = MyDataRow["ID"].ToString();
            txtCompanycode.Text = MyDataRow["Code"].ToString();
            txtCompany.Text = MyDataRow["Description"].ToString();
            hdfLocalCurrencyID.Value = MyDataRow["CurrencyID"].ToString();

            if (hdfCompanyID.Value != "")
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.WH_TStockTransferReceipt_WH, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, Convert.ToInt32(hdfReceivingWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWarehouseID.Value), 0, true, true);
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Set_Numbering_System_ViewState();
                }
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceiptNumber);
            }
            else
            {
                cmbNumberingSystem.Items.Clear();
                txtNumberingSystem.Text = "";

            }
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanycode);

        }

        protected void imgbtnCompanyCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCompanycode_TextChanged(sender, e);
        }

        protected void txtShippingWarehouseCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, txtShippingWarehouseCode.Text.Trim(), false, (bool)ViewState["ImageButtonClicked"], txtShippingWarehouseCode.ID, out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, txtShippingWarehouseCode.Text.Trim(), 0, false, true, false, true, BL_Common.Common.Enum_SituationID.Three);
            ViewState["ImageButtonClicked"] = false;
            hdfShippingWarehouseID.Value = My_DataRow["ID"].ToString();
            txtShippingWarehouseCode.Text = My_DataRow["Code"].ToString();
            txtShippingWarehouse.Text = My_DataRow["Description"].ToString();

            if (Convert.ToInt32(hdfShippingWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWarehouseID.Value) != 0)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShippingWarehouseCode);
            }

            if (Convert.ToInt32(hdfShippingWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWarehouseID.Value) != 0)
            {
                txtShippingOrganizationUnitCode.ReadOnly = true;
                imgbtnShippingOrganizationUnit.Enabled = false;
                txtShippingWarehouseCode.ReadOnly = false;
                imgbtnShippingWarehouse.Enabled = true;
            }
            else
            {
                txtShippingOrganizationUnitCode.ReadOnly = false;
                imgbtnShippingOrganizationUnit.Enabled = true;
                txtShippingWarehouseCode.ReadOnly = false;
                imgbtnShippingWarehouse.Enabled = true;
            }
        }

        protected void imgbtnShippingWarehouse_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtShippingWarehouseCode_TextChanged(sender, e);
        }

        protected void imgbtnReceivingWarehouse_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtReceivingWarehouseCode_TextChanged(sender, e);
        }

        protected void txtReceivingWarehouseCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, txtReceivingWarehouseCode.Text.Trim(), false, (bool)ViewState["ImageButtonClicked"], txtReceivingWarehouseCode.ID, out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, txtReceivingWarehouseCode.Text.Trim(), 0, false, true, false, true, BL_Common.Common.Enum_SituationID.None);
            ViewState["ImageButtonClicked"] = false;

            hdfReceivingWarehouseID.Value = My_DataRow["ID"].ToString();
            txtReceivingWarehouseCode.Text = My_DataRow["Code"].ToString();
            txtReceivingWarehouse.Text = My_DataRow["Description"].ToString();

            if (hdfReceivingWarehouseID.Value != "")
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.WH_TStockTransferReceipt_WH, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, Convert.ToInt32(hdfReceivingWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWarehouseID.Value), 0, true, true);
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Set_Numbering_System_ViewState();
                }
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceiptNumber);
            }
            else
            {
                cmbNumberingSystem.Items.Clear();
                txtNumberingSystem.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingWarehouseCode);
            }

            if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WH_TStockTransferReceipt_WH), (Session["LO_TStockTransferReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                Set_Operation_Button();
            }

            if (Convert.ToInt32(hdfReceivingWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWarehouseID.Value) != 0)
            {
                if (Convert.ToInt32(hdfShippingOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOrganizationUnitID.Value) != 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                }
                else if (Convert.ToInt32(hdfShippingWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWarehouseID.Value) != 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShippingOrganizationUnitCode);
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingWarehouseCode);
            }

            if (Convert.ToInt32(hdfReceivingWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWarehouseID.Value) != 0)
            {
                txtReceivingOrganizationUnitCode.ReadOnly = true;
                imgbtnReceivingOrganizationUnit.Enabled = false;
                txtReceivingWarehouseCode.ReadOnly = false;
                imgbtnReceivingWarehouse.Enabled = true;
            }
            else
            {
                txtReceivingOrganizationUnitCode.ReadOnly = false;
                imgbtnReceivingOrganizationUnit.Enabled = true;
                txtReceivingWarehouseCode.ReadOnly = false;
                imgbtnReceivingWarehouse.Enabled = true;
            }
        }

        protected void imgbtnShippingOrganizationUnit_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtShippingOrganizationUnitCode_TextChanged(sender, e);
        }

        protected void imgbtnReceivingOrganizationUnit_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtReceivingOrganizationUnitCode_TextChanged(sender, e);
        }

        protected void imgbtnReversalNumber_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtReversalNumber_TextChanged(sender, e);
        }

        protected void txtShippingOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow;

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtShippingOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtShippingOrganizationUnitCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtShippingOrganizationUnitCode.Text.Trim());
            ViewState["ImageButtonClicked"] = false;
            hdfShippingOrganizationUnitID.Value = My_DataRow["ID"].ToString();
            txtShippingOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            txtShippingOrganizationUnit.Text = My_DataRow["Description"].ToString();

            if (Convert.ToInt32(hdfShippingOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOrganizationUnitID.Value) != 0)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShippingOrganizationUnitCode);
            }

            if (Convert.ToInt32(hdfShippingOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOrganizationUnitID.Value) != 0)
            {
                txtShippingOrganizationUnitCode.ReadOnly = false;
                imgbtnShippingOrganizationUnit.Enabled = true;
                txtShippingWarehouseCode.ReadOnly = true;
                imgbtnShippingWarehouse.Enabled = false;
            }
            else
            {
                txtShippingOrganizationUnitCode.ReadOnly = false;
                imgbtnShippingOrganizationUnit.Enabled = true;
                txtShippingWarehouseCode.ReadOnly = false;
                imgbtnShippingWarehouse.Enabled = true;
            }
        }

        protected void txtStorageLocationCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow = null;
            string[] varItemIndex = hdfSearchComponent.Value.Split(new Char[] { ',' });
            if (hdfSearchComponent.Value != "")
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location, (sender as TextBox).Text.Trim(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_StorageLocationCode.ToString()), out My_DataRow,
                    0, (sender as TextBox).Text, Convert.ToInt32(hdfReceivingOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOrganizationUnitID.Value), false, false, BL_Common.Common.Enum_SituationID.None);

                (grdItemInformation.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                (grdItemInformation.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                (grdItemInformation.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
                if ((grdItemInformation.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdItemInformation.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdItemInformation_Remark].Controls[0] as TextBox));
                }
            }

            ViewState["SearchComponentButtonClicked"] = false;
            hdfSearchComponent.Value = "";
        }

        protected void txtStorageSectionCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow = null;
            string[] varItemIndex = hdfSearchComponent.Value.Split(new Char[] { ',' });
            if (hdfSearchComponent.Value != "")
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageSection, (sender as TextBox).Text.Trim(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_StorageSectionCode.ToString()), out My_DataRow, 0, (sender as TextBox).Text.Trim(), Convert.ToInt32(hdfReceivingWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWarehouseID.Value), false, true, false, false, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                (grdItemInformation.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdItemInformation_StorageSectionID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                (grdItemInformation.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdItemInformation_StorageSectionCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                (grdItemInformation.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdItemInformation_StorageSection].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

                if ((grdItemInformation.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdItemInformation_StorageSectionID].Controls[0] as RadNumericTextBox).Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        (grdItemInformation.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdItemInformation_StorageBinCode].Controls[0] as TextBox).ReadOnly = false;
                    }
                    else
                    {
                        (grdItemInformation.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdItemInformation_StorageBin].Controls[0] as TextBox).ReadOnly = false;
                    }
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageBinCode].HeaderStyle.Font.Bold = true;
                }
                else
                {
                    (grdItemInformation.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdItemInformation_StockIsManagedInStorageBin].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["StockIsManagedInStorageBin"]);
                    if ((grdItemInformation.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdItemInformation_StockIsManagedInStorageBin].Controls[0] as CheckBox).Checked == false)
                    {
                        (grdItemInformation.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdItemInformation_StorageBinCode].Controls[0] as TextBox).ReadOnly = true;
                        (grdItemInformation.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdItemInformation_StorageBin].Controls[0] as TextBox).ReadOnly = true;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdItemInformation.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdItemInformation_Remark].Controls[0] as TextBox));
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageBinCode].HeaderStyle.Font.Bold = false;
                    }
                    else
                    {
                        if ((grdItemInformation.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdItemInformation_StockIsManagedInStorageBin].Controls[0] as CheckBox).Checked == false)
                        {
                            (grdItemInformation.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdItemInformation_StorageBinCode].Controls[0] as RadNumericTextBox).ReadOnly = true;
                            (grdItemInformation.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdItemInformation_StorageBin].Controls[0] as TextBox).ReadOnly = true;
                            grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageBinCode].HeaderStyle.Font.Bold = false;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdItemInformation.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdItemInformation_Remark].Controls[0] as TextBox));
                        }
                        else
                        {
                            if (objLogin_Information.MultiLanguageSupported == true)
                            {
                                (grdItemInformation.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdItemInformation_StorageBinCode].Controls[0] as TextBox).ReadOnly = false;
                            }
                            else
                            {
                                (grdItemInformation.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdItemInformation_StorageBin].Controls[0] as TextBox).ReadOnly = false;
                            }
                            grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageBinCode].HeaderStyle.Font.Bold = true;
                        }
                    }
                }
            }
            ViewState["SearchComponentButtonClicked"] = false;
            hdfSearchComponent.Value = "";

        }

        protected void txtStorageBinCode_TextChanged(object sender, EventArgs e)
        {
            if (Convert.ToBoolean(hdfStockIsManagedInSubDivision.Value == "" ? false.ToString() : hdfStockIsManagedInSubDivision.Value) == true)
            {
                DataRow My_DataRow = null;
                string[] varItemIndex = hdfSearchComponent.Value.Split(new Char[] { ',' });
                if (hdfSearchComponent.Value != "")
                {
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageBin, (sender as TextBox).Text.Trim(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_StorageBinCode.ToString()), out My_DataRow,
                    0, (sender as TextBox).Text, Convert.ToInt32((grdItemInformation.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdItemInformation_StorageSectionID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdItemInformation.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdItemInformation_StorageSectionID].Controls[0] as RadNumericTextBox).Text), false, false, BL_Common.Common.Enum_SituationID.None);

                    (grdItemInformation.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdItemInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                    (grdItemInformation.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdItemInformation_StorageBinCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                    (grdItemInformation.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdItemInformation_StorageBin].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
                    if ((grdItemInformation.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdItemInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdItemInformation.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdItemInformation_StorageBinCode].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdItemInformation.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdItemInformation_Remark].Controls[0] as TextBox));
                    }
                }
            }
            ViewState["SearchComponentButtonClicked"] = false;
            hdfSearchComponent.Value = "";
        }

        protected void txtReceivingOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow;

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtReceivingOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtReceivingOrganizationUnitCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtReceivingOrganizationUnitCode.Text.Trim());
            hdfReceivingOrganizationUnitID.Value = My_DataRow["ID"].ToString();
            txtReceivingOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            txtReceivingOrganizationUnit.Text = My_DataRow["Description"].ToString();



            if (Convert.ToInt32(hdfReceivingOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOrganizationUnitID.Value) != 0)
            {
                txtReceivingOrganizationUnitCode.ReadOnly = false;
                imgbtnReceivingOrganizationUnit.Enabled = true;
                txtReceivingWarehouseCode.ReadOnly = true;
                imgbtnReceivingWarehouse.Enabled = false;
            }
            else
            {
                txtReceivingOrganizationUnitCode.ReadOnly = false;
                imgbtnReceivingOrganizationUnit.Enabled = true;
                txtReceivingWarehouseCode.ReadOnly = false;
                imgbtnReceivingWarehouse.Enabled = true;
            }

            if (Convert.ToInt32(hdfReceivingOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOrganizationUnitID.Value) != 0)
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferReceipt_OU, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfReceivingOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOrganizationUnitID.Value), 0, 0, 0, true, true);
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                    Set_Numbering_System_ViewState();
                }
                else
                {
                    ViewState["AutomaticNumberingSystem"] = false;
                    lblReceiptNumber.Font.Bold = true;
                    lblReceiptNumber.Font.Italic = true;
                    rqfReceiptNumber.Enabled = true;
                    cmbNumberingSystem.Items.Clear();
                    txtNumberingSystem.Text = "";
                }
            }
            else
            {
                ViewState["AutomaticNumberingSystem"] = false;
                lblReceiptNumber.Font.Bold = true;
                lblReceiptNumber.Font.Italic = true;
                rqfReceiptNumber.Enabled = true;
                cmbNumberingSystem.Items.Clear();
                txtNumberingSystem.Text = "";
            }

            if (Convert.ToInt32(hdfReceivingOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOrganizationUnitID.Value) != 0)
            {
                if (Convert.ToInt32(hdfShippingOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOrganizationUnitID.Value) != 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                }
                else if (Convert.ToInt32(hdfShippingWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWarehouseID.Value) != 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShippingOrganizationUnitCode);
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingOrganizationUnitCode);
            }
        }

        protected void txtReversalNumber_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Ten, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TStockTransferReceipt, txtReversalNumber.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtReversalNumber.ID, out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfReceivingOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOrganizationUnitID.Value), Convert.ToInt32(hdfReceivingWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWarehouseID.Value), 0, 0, txtReversalNumber.Text, BL_Common.Common.Enum_SituationID.Ten);

            if (My_DataRow["ID"].ToString() != "")
            {
                txtReversalNumber.Text = My_DataRow["ReversalTransactionnumber"].ToString();
                if (Convert.ToDateTime(My_DataRow["ReversalTransactiondate"].ToString() == "" ? objLogin_Information.NullDate : Convert.ToDateTime(My_DataRow["ReversalTransactiondate"].ToString())) == objLogin_Information.NullDate)
                {
                    txtReversalDate.Text = "";
                }
                else
                {
                    txtReversalDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(My_DataRow["ReversalTransactiondate"].ToString() == "" ? objLogin_Information.NullDate : Convert.ToDateTime(My_DataRow["ReversalTransactiondate"].ToString())).ToShortDateString());
                }

                ViewState["Search_From_TextChange"] = true;
                btnSearch_Click(sender, e);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReversalNumber);
            }
            ViewState["ImageButtonClicked"] = false;

        }

        protected void cmbStatus_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse)))
            {
                txtReversalDate.Enabled = true;
                txtReversalRemark.Enabled = true;
                lblReversalDate.Font.Bold = true;
                lblReversalRemark.Enabled = true;
                rqfvReversalDate.Enabled = true;
            }
            else
            {
                txtReversalDate.Enabled = false;
                txtReversalRemark.Enabled = false;
                lblReversalDate.Font.Bold = false;
                lblReversalRemark.Enabled = true;
                rqfvReversalDate.Enabled = false;
            }
        }

        protected void imgbtnReceiptNumber_Click(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TStockTransferReceipt, txtReceiptNumber.Text.Trim(), false, true, txtReceiptNumber.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["TransactionNumber"].ToString() != "")
            {
                txtReceiptNumber.Text = My_DataRow["TransactionNumber"].ToString();
                ViewState["Search_From_TextChange"] = true;
                btnSearch_Click(sender, e);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceiptNumber);
            }

        }
        protected void grdItemInformation_ItemCommand(object source, GridCommandEventArgs e)
        {
            if (e.CommandName == RadGrid.CancelCommandName)
            {
                e.Canceled = true;
            }
        }

        protected void grdItemInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {

            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdItemInformation, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management,BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, (item[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_ReceivedUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);

                (item[pconst_grdItemInformation_SerialNo].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_SerialNo].Controls[0] as TextBox).TabIndex = -1;
                (item[pconst_grdItemInformation_SerialNo].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdItemInformation_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdItemInformation_CreationDate].Controls[0] as TextBox).TabIndex = -1;
                //(item[pconst_grdItemInformation_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdItemInformation_ModificationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdItemInformation_ModificationDate].Controls[0] as TextBox).TabIndex = -1;
                //(item[pconst_grdItemInformation_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdItemInformation_RequiredDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdItemInformation_RequiredDate].Controls[0] as TextBox).TabIndex = -1;
                //(item[pconst_grdItemInformation_RequiredDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                if (hdfReceivingWarehouseID.Value != "" && hdfReceivingWarehouseID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType && Convert.ToBoolean(hdfStockIsManagedInSubDivision.Value == "" ? false.ToString() : hdfStockIsManagedInSubDivision.Value) == false)
                {
                    (item[pconst_grdItemInformation_StorageSectionCode].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdItemInformation_StorageBinCode].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdItemInformation_StorageSection].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdItemInformation_StorageBin].Controls[0] as TextBox).ReadOnly = true;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageSectionCode].HeaderStyle.Font.Bold = false;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageBinCode].HeaderStyle.Font.Bold = false;
                }
                if ((item[pconst_grdItemInformation_StockIsManagedInStorageBin].Controls[0] as CheckBox).Checked == true)
                {
                    (item[pconst_grdItemInformation_StorageBinCode].Controls[0] as TextBox).ReadOnly = false;
                    (item[pconst_grdItemInformation_StorageBin].Controls[0] as TextBox).ReadOnly = false;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageBinCode].HeaderStyle.Font.Bold = true;
                }
                else
                {
                    (item[pconst_grdItemInformation_StorageBinCode].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdItemInformation_StorageBin].Controls[0] as TextBox).ReadOnly = true;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageBinCode].HeaderStyle.Font.Bold = false;
                }
                if (BL_Common.Form_Common_Method.Check_For_Grid_Operation_AllowedOrNot_ForSelect(Convert.ToByte(ViewState["StatusID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["StatusID"].ToString()), ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], true) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    (item[pconst_grdItemInformation_ReceivedUnits].Controls[0] as TextBox).ReadOnly = true;
                }

                //if ((item[pconst_grdItemInformation_RequiredDate].Controls[0] as TextBox).Text != "")
                //{
                //    (item[pconst_grdItemInformation_RequiredDate].Controls[0] as TextBox).Text = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (item[pconst_grdItemInformation_RequiredDate].Controls[0] as TextBox).Text)).ToShortDateString();
                //}
                //BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces,Session, false, item, grdItemInformation, pconst_grdItemInformation_SerialNo, pconst_grdItemInformation_ReceivedUnits, pconst_grdItemInformation_RequiredDate, pconst_grdItemInformation_CreationDate, pconst_grdItemInformation_ModificationDate);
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
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtStorageLocationCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location, ((e.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_StorageLocationCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_StorageSectionCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_StorageSectionCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtStorageSectionCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageSection, ((e.Item as GridEditableItem)[pconst_grdItemInformation_StorageSectionCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_StorageSectionCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_StorageBinCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_StorageBinCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtStorageBinCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageBin, ((e.Item as GridEditableItem)[pconst_grdItemInformation_StorageBinCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_StorageBinCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);
                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox).TextChanged += new EventHandler(txtStorageLocationCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location, ((e.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_StorageLocationCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_StorageSection].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_StorageSection].Controls[0] as TextBox).TextChanged += new EventHandler(txtStorageSectionCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageSection, ((e.Item as GridEditableItem)[pconst_grdItemInformation_StorageSection].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_StorageSectionCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_StorageBin].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_StorageBin].Controls[0] as TextBox).TextChanged += new EventHandler(txtStorageBinCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageBin, ((e.Item as GridEditableItem)[pconst_grdItemInformation_StorageBin].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_StorageBinCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);
                }

            }
        }

        protected void grdItemInformation_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        }

        protected void grdItemInformation_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdItemInformation.MasterTableView.Items)
                {
                    if ((dataItem.FindControl("chkSelectAll") as CheckBox).Enabled == true)
                    {
                        (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                        dataItem.Selected = true;
                    }
                }
            }
            else
            {
                foreach (GridDataItem dataItem in grdItemInformation.MasterTableView.Items)
                {
                    if ((dataItem.FindControl("chkSelectAll") as CheckBox).Enabled == true)
                    {
                        (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                        dataItem.Selected = false;
                    }
                }
            }
        }

        protected void grdItemInformation_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Set_Edit_Delete_Column"]) == true)
            {
                for (int i = 0; i < grdItemInformation.Items.Count; i++)
                {
                    if (i < grdItemInformation.Items.Count)
                    {
                        grdItemInformation.Items[i].Edit = true;
                    }
                }
                grdItemInformation.Rebind();
                //SetSelectColumn();
                ViewState["Set_Edit_Delete_Column"] = false;
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces,Session, false, null, grdItemInformation, pconst_grdItemInformation_SerialNo, pconst_grdItemInformation_ReceivedUnits, pconst_grdItemInformation_RequiredDate, pconst_grdItemInformation_CreationDate, pconst_grdItemInformation_ModificationDate);
        }

        protected void SetSelectColumn()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = Session["MM_TStockTransferReceipt_Detail_DataSet"] as DataSet;
            for (int i = 0; i < grdItemInformation.MasterTableView.Items.Count; i++)
            {
                (grdItemInformation.Items[i][pconst_grdItemInformation_Select].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_Select]);
            }
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {

                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtStorageLocationCode_TextChanged((grdItemInformation.MasterTableView.Items[Convert.ToInt32(varGridSearchComponent[0])][pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtStorageLocationCode_TextChanged((grdItemInformation.MasterTableView.Items[Convert.ToInt32(varGridSearchComponent[0])][pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox), e);
                    }
                }

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageSection))
                {
                    ViewState["SearchComponentButtonClicked"] = true;

                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtStorageSectionCode_TextChanged((grdItemInformation.MasterTableView.Items[Convert.ToInt32(varGridSearchComponent[0])][pconst_grdItemInformation_StorageSectionCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtStorageSectionCode_TextChanged((grdItemInformation.MasterTableView.Items[Convert.ToInt32(varGridSearchComponent[0])][pconst_grdItemInformation_StorageSection].Controls[0] as TextBox), e);
                    }
                }
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageBin))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtStorageBinCode_TextChanged((grdItemInformation.MasterTableView.Items[Convert.ToInt32(varGridSearchComponent[0])][pconst_grdItemInformation_StorageBinCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtStorageBinCode_TextChanged((grdItemInformation.MasterTableView.Items[Convert.ToInt32(varGridSearchComponent[0])][pconst_grdItemInformation_StorageBin].Controls[0] as TextBox), e);
                    }
                }

            }
        }

        protected void grdItemInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdItemInformation.DataSource = (DataSet)Session["MM_TStockTransferReceipt_Detail_DataSet"];
            }
        }

        protected void imgbtnGroupTCD_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtGroupTCDCode_TextChanged(sender, e);
        }

        protected void txtGroupTCDCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtGroupTCDCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtGroupTCDCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfGroupTCDID.Value = My_DataRow["ID"].ToString();
            txtGroupTCDCode.Text = My_DataRow["Code"].ToString();
            txtGroupTCDDescription.Text = My_DataRow["Description"].ToString();
            if (txtGroupTCDCode.Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
            }
            else
            {

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCDCode);
            }
        }

        protected void txtStocktransfereNoteNumber_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfCompanyID.Value == "" || hdfCompanyID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ajxmngr.Alert((Session["LO_TStockTransferReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree]["Description"].ToString());
                txtStocktransfereNote.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanycode);
                return;
            }

            if (Convert.ToInt32(hdfStockTransferNoteID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStockTransferNoteID.Value) != 0 && grdItemInformation.Items.Count > 0)
            {
                BL_Common.Error_Message.ShowConfirm((Session["LO_TStockTransferReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack"] = true;
                return;
            }
            DataRow My_DataRow = null;
            if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferReceipt_OU))
            {

                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote_OU, txtStocktransfereNote.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtStocktransfereNote.ID, out My_DataRow, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote_OU), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfReceivingOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOrganizationUnitID.Value), Convert.ToInt32(hdfReceivingWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWarehouseID.Value), 0, objLogin_Information.LoginReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtStocktransfereNote.Text.Trim(), BL_Common.Common.Enum_SituationID.Two);
            }
            else if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WH_TStockTransferReceipt_WH))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote_Warehouse, txtStocktransfereNote.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtStocktransfereNote.ID, out My_DataRow, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote_Warehouse), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfReceivingOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOrganizationUnitID.Value), Convert.ToInt32(hdfReceivingWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWarehouseID.Value), 0, objLogin_Information.LoginReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtStocktransfereNote.Text.Trim(), BL_Common.Common.Enum_SituationID.Two);
            }
            // Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote, txtStocktransfereNote.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtStocktransfereNote.ID, out My_DataRow, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfReceivingOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOrganizationUnitID.Value), Convert.ToInt32(hdfReceivingWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWarehouseID.Value), 0, objLogin_Information.LoginReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtStocktransfereNote.Text.Trim(), BL_Common.Common.Enum_SituationID.Two);
            ViewState["ImageButtonClicked"] = false;

            hdfStockTransferNoteID.Value = My_DataRow["ID"].ToString();
            hdfStockTransferNoteReferenceID.Value = My_DataRow["ReferenceID"].ToString();
            txtStocktransfereNote.Text = My_DataRow["Transactionnumber"].ToString();
            if (txtStocktransfereNote.Text != "")
            {
                txtStockTransferNoteDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(My_DataRow["Transactiondate"]).ToShortDateString());
                ViewState["txtStocktransfereNote"] = txtStocktransfereNote.Text;
                SetRelatedInformation();
                SetGridColumnsAsPerAvailableInformation();
                SetControlProperty(false);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
            }
            else
            {
                txtStockTransferNoteDate.Text = "";
                hdfStockTransferNoteID.Value = "";
                hdfStockTransferNoteReferenceID.Value = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStocktransfereNote);
                // SetControlProperty(false);
            }
        }

        private void SetGridColumnsAsPerAvailableInformation()
        {
            if (hdfReceivingOrganizationUnitID.Value != "" && hdfReceivingOrganizationUnitID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationCode].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocation].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationCode].HeaderStyle.Font.Bold = true;

                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageSectionCode].Visible = false;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageSectionCode].HeaderStyle.Font.Bold = false;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageSection].Visible = false;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageBinCode].Visible = false;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageBinCode].HeaderStyle.Font.Bold = false;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageBin].Visible = false;

            }
            else if (hdfReceivingWarehouseID.Value != "" && hdfReceivingWarehouseID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationCode].Visible = false;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocation].Visible = false;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageSectionCode].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageSection].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageBinCode].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageBin].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationCode].HeaderStyle.Font.Bold = false;
                if (Convert.ToBoolean(hdfStockIsManagedInSubDivision.Value == "" ? false.ToString() : hdfStockIsManagedInSubDivision.Value) == true)
                {
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageSectionCode].HeaderStyle.Font.Bold = true;
                }
                //grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageBinCode].HeaderStyle.Font.Bold = true;
            }
            else
            {
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationCode].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocation].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageSectionCode].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageSection].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageBinCode].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageBin].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationCode].HeaderStyle.Font.Bold = false;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageSectionCode].HeaderStyle.Font.Bold = false;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageBinCode].HeaderStyle.Font.Bold = false;
            }
        }

        private void SetControlProperty(bool varDesable)
        {
            if (varDesable == true)
            {
                imgbtnShippingOrganizationUnit.Enabled = false;
                txtShippingOrganizationUnitCode.ReadOnly = true;

                imgbtnReceivingOrganizationUnit.Enabled = false;
                txtReceivingOrganizationUnitCode.ReadOnly = true;

                imgbtnShippingWarehouse.Enabled = false;
                txtShippingWarehouseCode.ReadOnly = true;

                imgbtnReceivingWarehouse.Enabled = false;
                txtReceivingWarehouseCode.ReadOnly = true;

                //rqfOrganizationUnitReceving.Enabled = false;
                //rqfwarehouseReceving.Enabled = false;
            }
            else
            {
                imgbtnShippingOrganizationUnit.Enabled = true;
                txtShippingOrganizationUnitCode.ReadOnly = false;

                imgbtnReceivingOrganizationUnit.Enabled = false;
                txtReceivingOrganizationUnitCode.ReadOnly = true;

                imgbtnShippingWarehouse.Enabled = true;
                txtShippingWarehouseCode.ReadOnly = false;

                imgbtnReceivingWarehouse.Enabled = false;
                txtReceivingWarehouseCode.ReadOnly = true;

                // rqfOrganizationUnitReceving.Enabled = true;
                // rqfwarehouseReceving.Enabled = true;
            }
        }

        protected void imgbtnStocktransfereNoteNumber_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtStocktransfereNoteNumber_TextChanged(sender, e);
        }

        #region Button

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            objWS_Report = new WS_DentaSoft.WS_Reports();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            ReportDocument myReportDocument = new ReportDocument();

            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_mm_TStockTransferReceipt.rpt"));
            if (objWS_Report.Stock_Transfer_Receipt(Session, this, myReportDocument, Convert.ToInt16(Request.QueryString["SSCID"]), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfReceivingOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOrganizationUnitID.Value), Convert.ToInt32(ViewState["StockTransferRecieptID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["StockTransferRecieptID"]), Convert.ToInt32(ViewState["StockTransferRecieptReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["StockTransferRecieptReferenceID"]), (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote, Convert.ToInt32(hdfStockTransferNoteID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStockTransferNoteID.Value), Convert.ToInt32(hdfStockTransferNoteReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStockTransferNoteReferenceID.Value)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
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
                    if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful))
                    {
                        if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save, sender) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                        {
                            int varError_Number = 0;
                            int varStockTransferReceiptID = 0;
                            int varStockTransferReceiptReferenceID = 0;
                            string varTransactionNumber = "";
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
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShippingOrganizationUnitCode);
                                            }
                                        }
                                        else
                                        {
                                            varError_Number = Insert_Record(false, out varTransactionNumber, out varStockTransferReceiptID, out varStockTransferReceiptReferenceID);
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
                                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedFailed]["Description"].ToString());
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShippingOrganizationUnitCode);
                                            }
                                        }
                                    }
                                    break;

                                case (byte)BL_Common.Common.Enum_Common_Status.Reverse:
                                    {
                                        Reverse_Record(sender);
                                    }
                                    break;
                                case (byte)BL_Common.Common.Enum_Common_Status.Canceled:
                                    {
                                        Cancel_Record(sender);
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
                    objWS_MaterialManagement = null;
                }

            }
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
                SearchResult = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {   //*** Screen wise changes for parameter
                    SearchResult = objWS_MaterialManagement.LO_TStockTransferReceipt_Search(0, 0, 0, 0, 0, 0, 0, 0, txtReceiptNumber.Text.Trim(), objLogin_Information.NullDate, "", objLogin_Information.NullDate, txtReversalNumber.Text, objLogin_Information.NullDate, 0, 0, 0, 0, "", "", objLogin_Information.NullDate, out SQL_MyDataAdapter, out Sql_MyDataSet);
                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {
                    SearchResult = objWS_MaterialManagement.LO_TStockTransferReceipt_Search(0,
                    Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                    Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfReceivingOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOrganizationUnitID.Value), Convert.ToInt32(hdfReceivingWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWarehouseID.Value), Convert.ToInt32(hdfShippingOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOrganizationUnitID.Value), Convert.ToInt32(hdfShippingWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWarehouseID.Value), Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue),
                    txtReceiptNumber.Text.Trim(), Convert.ToDateTime(txtReceiptDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtReceiptDate.Text))), txtReferenceEntryNumber.Text.Trim(), Convert.ToDateTime(txtEntryDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEntryDate.Text))),
                    txtReversalNumber.Text.Trim(), Convert.ToDateTime(txtReversalDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtReversalDate.Text))), (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote, Convert.ToInt32(hdfStockTransferNoteID.Value.ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStockTransferNoteID.Value.ToString()), Convert.ToInt32(hdfStockTransferNoteReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStockTransferNoteReferenceID.Value), Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value), txtRemark.Text.Trim(), txtReversalRemark.Text.Trim(), Convert.ToDateTime(txtReversalDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtReversalDate.Text))),
                    out SQL_MyDataAdapter, out Sql_MyDataSet);
                }
                //*** Screen wise changes for parameter
                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["MM_TStockTransferReceipt"] = Sql_MyDataSet;
                    Session["MM_TStockTransferReceipt_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();
                    lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows.Count.ToString()) + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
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
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

                int varError_Number = 0;

                DataSet Sql_MyDataSet = new DataSet();


                try
                {
                    Sql_MyDataSet = (DataSet)Session["MM_TStockTransferReceipt"];


                    pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                    //int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows.Count;

                    int varDropShipSaleOrderID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["DropShipSaleOrderID"]; ;
                    int varDeletedReferenceID = (int)(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows[pvarDataSet_RowCounter]["ReferenceID"]);
                    ////$$$ If delete from dataset is successful
                    if (Delete_From_DataSet(Sql_MyDataSet) == true)
                    {
                        //*** Screen wise changes for parameter
                        varError_Number = objWS_MaterialManagement.LO_TStockTransferReceipt_Delete(Convert.ToInt32(ViewState["StockTransferRecieptID"]), Convert.ToInt32(ViewState["StockTransferRecieptReferenceID"]), (short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TStockTransferReceipt);

                        //$$$ If delete from database is successful
                        if (varError_Number == 0)
                        {
                            Sql_MyDataSet.AcceptChanges();
                            Session["MM_TStockTransferReceipt"] = Sql_MyDataSet;

                            //$$$ If only one record was present and that was deleted suceessfully.
                            //if ((varTotalCount == 1) && (pvarDataSet_RowCounter == BL_Common.Common.Const_On_First_Record))
                            //{
                            //    Clear_Page_Control();
                            //    Set_Operation_Button();
                            //}
                            //else
                            //{
                            //    //$$$ If last record was deleted and that was deleted suceessfully.
                            //    if (varTotalCount == (pvarDataSet_RowCounter + 1))
                            //    {
                            //        ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                            //    }
                            //    Set_Control_Value_From_DataSet();
                            //    Set_Navigate_Button();

                            //    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                            //}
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
                }
                finally
                {
                    objWS_MaterialManagement = null;
                    Sql_MyDataSet = null;

                }
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {

            Clear_Page_Control();
            Set_Operation_Button();
        }

        protected void btnSaveAndAuthorize_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful))
                {
                    if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize, sender) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        int varError_Number = 0;
                        string varTransactionNumber = ""; ;
                        int varStockTransferReciptID = 0;
                        int varStockTransferReceiptReferenceID = 0;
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
                                    varError_Number = Insert_Record(true, out varTransactionNumber, out varStockTransferReciptID, out varStockTransferReceiptReferenceID);
                                    if (varError_Number == 0)
                                    {
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + varTransactionNumber;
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
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["MM_TStockTransferReceipt_DataAdapter"];

                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["MM_TStockTransferReceipt"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows.Count)
                        {
                            pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                            ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                        }
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();

                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshSuccessful]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString();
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

        #endregion

        #region link button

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
                Sql_MyDataSet = (DataSet)Session["MM_TStockTransferReceipt"];


                varMoveToRecordCounter = Convert.ToInt32(txtRecord.Text) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferReciept].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(txtRecord.Text) - 1;
                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveDesiredRecord]["Description"].ToString();
                }
                //$$$ If provided record count information is not valid.
                else
                {

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TotalCountExceed]["Description"].ToString();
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

        #endregion

        #region Search_For_NumberingSystem

        protected void Search_For_NumberingSystem(bool varFromOU)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (varFromOU == true)
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferReceipt_OU, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfReceivingOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOrganizationUnitID.Value), 0, 0, 0, true, true);
            }
            else
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.WH_TStockTransferReceipt_WH, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, Convert.ToInt32(hdfReceivingWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWarehouseID.Value), 0, true, true);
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanycode);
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

                        if (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) != 0 && Convert.ToInt32(hdfReceivingOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOrganizationUnitID.Value) != 0)
                        {
                            Search_For_NumberingSystem(true);
                        }
                        else if (Convert.ToInt32(hdfReceivingWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWarehouseID.Value) != 0)
                        {
                            Search_For_NumberingSystem(false);
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                        }

                        if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(Request.QueryString["SSCID"]), (Session["LO_TStockTransferReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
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
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TStockTransferReceipt);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForConfirmationMessage:
                    {
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Save"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnSave.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                txtReceiptNumber.Text = ViewState["StockTransferReceiptTransactionNumber"].ToString();
                                ViewState["Search_From_TextChange"] = true;
                                btnSearch_Click(sender, e);
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["StockTransferReceiptTransactionNumber"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["StockTransferReceiptTransactionNumber"];
                                }
                            }
                            else
                            {
                                Clear_Page_Control(true);
                                Set_Operation_Button();
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["StockTransferReceiptTransactionNumber"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["StockTransferReceiptTransactionNumber"];
                                }
                            }
                            ViewState["StockTransferReceiptTransactionNumber"] = "";
                            ViewState["ConfirmationPostBack_Save"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                (Session["MM_TStockTransferReceipt_Detail_DataSet"] as DataSet).Tables[0].Rows.Clear();
                                grdItemInformation.DataSource = (Session["MM_TStockTransferReceipt_Detail_DataSet"] as DataSet);
                                grdItemInformation.Rebind();
                                hdfShippingOrganizationUnitID.Value = "";
                                txtShippingOrganizationUnitCode.Text = "";
                                txtShippingOrganizationUnit.Text = "";

                                if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                                {
                                    hdfReceivingOrganizationUnitID.Value = "";
                                    txtReceivingOrganizationUnitCode.Text = "";
                                    txtReceivingOrganizationUnit.Text = "";
                                }
                                hdfShippingWarehouseID.Value = "";
                                txtShippingWarehouseCode.Text = "";
                                txtShippingWarehouse.Text = "";

                                if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Warehouse_User))
                                {
                                    hdfReceivingWarehouseID.Value = "";
                                    txtReceivingWarehouseCode.Text = "";
                                    txtReceivingWarehouse.Text = "";
                                    hdfStockIsManagedInSubDivision.Value = "";
                                }
                                if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferReceipt_OU))
                                {
                                    imgbtnReceivingOrganizationUnit.Enabled = true;
                                    txtReceivingOrganizationUnitCode.ReadOnly = false;
                                }
                                else
                                {
                                    imgbtnReceivingWarehouse.Enabled = true;
                                    txtReceivingWarehouseCode.ReadOnly = false;
                                }
                                txtStocktransfereNoteNumber_TextChanged(sender, e);

                            }
                            else
                            {
                                txtStocktransfereNote.Text = ViewState["txtStocktransfereNote"].ToString();
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStocktransfereNote);
                            }
                            ViewState["ConfirmationPostBack"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtStocktransfereNote.ID.ToString(), false);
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
                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser:
                                    {
                                        if (varSearchComponent[2].ToString() == txtShippingOrganizationUnitCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfShippingOrganizationUnitID);
                                            varControlArrayList.Add(txtShippingOrganizationUnitCode);
                                            varControlArrayList.Add(txtShippingOrganizationUnit);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                          
                                            if (hdfShippingOrganizationUnitID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingWarehouseCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShippingOrganizationUnitCode);
                                            }
                                        }
                                        if (varSearchComponent[2].ToString() == txtReceivingOrganizationUnitCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfReceivingOrganizationUnitID);
                                            varControlArrayList.Add(txtReceivingOrganizationUnitCode);
                                            varControlArrayList.Add(txtReceivingOrganizationUnit);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                          
                                            if (Convert.ToInt32(hdfReceivingOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOrganizationUnitID.Value) != 0)
                                            {
                                                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferReceipt_OU, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfReceivingOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOrganizationUnitID.Value), 0, 0, 0, true, true);
                                                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                {
                                                    txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                                                    Set_Numbering_System_ViewState();
                                                }
                                                else
                                                {
                                                    ViewState["AutomaticNumberingSystem"] = false;
                                                    lblReceiptNumber.Font.Bold = true;
                                                    lblReceiptNumber.Font.Italic = true;
                                                    rqfReceiptNumber.Enabled = true;
                                                    cmbNumberingSystem.Items.Clear();
                                                    txtNumberingSystem.Text = "";
                                                }
                                            }
                                            else
                                            {
                                                ViewState["AutomaticNumberingSystem"] = false;
                                                lblReceiptNumber.Font.Bold = true;
                                                lblReceiptNumber.Font.Italic = true;
                                                rqfReceiptNumber.Enabled = true;
                                                cmbNumberingSystem.Items.Clear();
                                                txtNumberingSystem.Text = "";
                                            }

                                            if (hdfReceivingOrganizationUnitID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShippingOrganizationUnitCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingOrganizationUnitCode);
                                            }

                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse:
                                    {
                                        if (varSearchComponent[2].ToString() == txtShippingWarehouseCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfShippingWarehouseID);
                                            varControlArrayList.Add(txtShippingWarehouseCode);
                                            varControlArrayList.Add(txtShippingWarehouse);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfShippingWarehouseID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShippingWarehouseCode);
                                            }
                                        }
                                        if (varSearchComponent[2].ToString() == txtReceivingWarehouseCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfReceivingWarehouseID);
                                            varControlArrayList.Add(txtReceivingWarehouseCode);
                                            varControlArrayList.Add(txtReceivingWarehouse);
                                            varControlArrayList.Add(hdfStockIsManagedInSubDivision);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                            if (hdfReceivingWarehouseID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.WH_TStockTransferReceipt_WH, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, Convert.ToInt32(hdfReceivingWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWarehouseID.Value), 0, true, true);
                                                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                {
                                                    Set_Numbering_System_ViewState();
                                                }
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceiptNumber);
                                            }
                                            else
                                            {
                                                cmbNumberingSystem.Items.Clear();
                                                txtNumberingSystem.Text = "";
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingWarehouseCode);
                                            }

                                            if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WH_TStockTransferReceipt_WH), (Session["LO_TStockTransferReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                            {
                                                Set_Operation_Button();
                                            }
                                            //if (hdfReceivingWarehouseID.Value != "")
                                            //{
                                            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShippingWarehouseCode);
                                            //}
                                            //else
                                            //{
                                            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingWarehouseCode);
                                            //}
                                        }

                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location:
                                    {
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdItemInformation.ID)
                                            {
                                                if (varSearchComponent[2].ToString() == pconst_grdItemInformation_StorageLocationCode)
                                                {
                                                    varControlArrayList.Add(grdItemInformation.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add(grdItemInformation.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add(grdItemInformation.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    hdfSearchComponent.Value = "";

                                                    if ((grdItemInformation.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text == "")
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdItemInformation.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdItemInformation.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox));
                                                        }
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdItemInformation.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdItemInformation_Remark].Controls[0] as TextBox));

                                                    }
                                                }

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
                                                if (varSearchComponent[2].ToString() == pconst_grdItemInformation_StorageSectionCode)
                                                {
                                                    varControlArrayList.Add(grdItemInformation.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdItemInformation_StorageSectionID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add(grdItemInformation.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdItemInformation_StorageSectionCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add(grdItemInformation.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdItemInformation_StorageSection].Controls[0] as TextBox);
                                                    varControlArrayList.Add(grdItemInformation.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdItemInformation_StockIsManagedInStorageBin].Controls[0] as CheckBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_11, varSearchComponent.Length);
                                                    hdfSearchComponent.Value = "";

                                                    if ((grdItemInformation.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdItemInformation_StorageSectionID].Controls[0] as RadNumericTextBox).Text == "")
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdItemInformation.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdItemInformation_StorageSectionCode].Controls[0] as TextBox));
                                                            (grdItemInformation.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdItemInformation_StorageBinCode].Controls[0] as TextBox).ReadOnly = false;
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdItemInformation.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdItemInformation_StorageSection].Controls[0] as TextBox));
                                                            (grdItemInformation.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdItemInformation_StorageBin].Controls[0] as TextBox).ReadOnly = false;
                                                        }
                                                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageBinCode].HeaderStyle.Font.Bold = true;

                                                    }
                                                    else
                                                    {
                                                        if ((grdItemInformation.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdItemInformation_StockIsManagedInStorageBin].Controls[0] as CheckBox).Checked == false)
                                                        {
                                                            (grdItemInformation.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdItemInformation_StorageBinCode].Controls[0] as TextBox).ReadOnly = true;
                                                            (grdItemInformation.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdItemInformation_StorageBin].Controls[0] as TextBox).ReadOnly = true;
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdItemInformation.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdItemInformation_Remark].Controls[0] as TextBox));
                                                            grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageBinCode].HeaderStyle.Font.Bold = false;
                                                        }
                                                        else
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                (grdItemInformation.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdItemInformation_StorageBinCode].Controls[0] as TextBox).ReadOnly = false;
                                                            }
                                                            else
                                                            {
                                                                (grdItemInformation.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdItemInformation_StorageBin].Controls[0] as TextBox).ReadOnly = false;
                                                            }
                                                            grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageBinCode].HeaderStyle.Font.Bold = true;
                                                        }
                                                    }
                                                }

                                            }

                                        }

                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageBin:
                                    {
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdItemInformation.ID)
                                            {
                                                if (varSearchComponent[2].ToString() == pconst_grdItemInformation_StorageBinCode)
                                                {
                                                    varControlArrayList.Add(grdItemInformation.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdItemInformation_StorageBinID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add(grdItemInformation.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdItemInformation_StorageBinCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add(grdItemInformation.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdItemInformation_StorageBin].Controls[0] as TextBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    hdfSearchComponent.Value = "";
                                                    if ((grdItemInformation.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdItemInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdItemInformation.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdItemInformation_ReceivedUnits].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdItemInformation.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdItemInformation_StorageBinCode].Controls[0] as TextBox));
                                                    }

                                                    if ((grdItemInformation.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdItemInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text == "")
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdItemInformation.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdItemInformation_StorageBinCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdItemInformation.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdItemInformation_StorageBin].Controls[0] as TextBox));
                                                        }
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdItemInformation_Remark].Controls[0] as TextBox);
                                                    }

                                                }
                                            }

                                        }

                                    }
                                    break;



                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCompanycode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCompanyID);
                                            varControlArrayList.Add(txtCompanycode);
                                            varControlArrayList.Add(txtCompany);
                                            varControlArrayList.Add(hdfLocalCurrencyID);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                            if (hdfCompanyID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.WH_TStockTransferReceipt_WH, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, Convert.ToInt32(hdfReceivingWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWarehouseID.Value), 0, true, true);
                                                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                {
                                                    txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                                                    Set_Numbering_System_ViewState();
                                                }
                                                else
                                                {
                                                    cmbNumberingSystem.Items.Clear();
                                                    txtNumberingSystem.Text = "";
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanycode);
                                                }

                                            }
                                            else
                                            {
                                                cmbNumberingSystem.Items.Clear();
                                                txtNumberingSystem.Text = "";
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanycode);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote_OU:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote_Warehouse:
                                    {
                                        if (varSearchComponent[2].ToString() == txtStocktransfereNote.ID.ToString())
                                        {

                                            varControlArrayList.Add(hdfStockTransferNoteID);
                                            varControlArrayList.Add(hdfStockTransferNoteReferenceID);
                                            varControlArrayList.Add(txtStocktransfereNote);
                                            varControlArrayList.Add(txtStockTransferNoteDate);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.None);

                                            if (txtStocktransfereNote.Text != "")
                                            {
                                                ViewState["txtStocktransfereNote"] = txtStocktransfereNote.Text;
                                                SetRelatedInformation();
                                                SetGridColumnsAsPerAvailableInformation();
                                                SetControlProperty(false);
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStocktransfereNote);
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
                                            varControlArrayList.Add(txtGroupTCDDescription);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (txtGroupTCDDescription.Text != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCDCode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TStockTransferReceipt:
                                    {
                                        if (varSearchComponent[2].ToString() == txtReceiptNumber.ID.ToString())
                                        {
                                            varControlArrayList.Add(txtReceiptNumber);
                                            varControlArrayList.Add(txtReceiptDate);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            if (txtReceiptNumber.Text != "")
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                btnSearch_Click(sender, e);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceiptNumber);
                                            }
                                        }
                                        if (varSearchComponent[2].ToString() == txtReversalNumber.ID.ToString())
                                        {
                                            varControlArrayList.Add(txtReversalNumber);
                                            varControlArrayList.Add(txtReversalDate);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            if (txtReversalNumber.Text != "")
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                btnSearch_Click(sender, e);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceiptNumber);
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

        protected void dsStockStatus_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsStockStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stockstatus);
        }

        protected void dsStockType_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsStockType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stocktype);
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
                    //Set_Focus_To_Next_Control(sender as TextBox);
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
            if ((sender as TextBox).ID == txtReceiptDate.ID)
            {
                calReceiptDate.VisibleDate = varDate;
                calReceiptDate.SelectedDate = varDate;
            }
            else if ((sender as TextBox).ID == txtEntryDate.ID)
            {
                calEntryDate.VisibleDate = varDate;
                calEntryDate.SelectedDate = varDate;
            }
            else if ((sender as TextBox).ID == txtReversalDate.ID)
            {
                calReversalDate.VisibleDate = varDate;
                calReversalDate.SelectedDate = varDate;
            }
        }

        protected void calReceiptDate_SelectionChanged(object sender, EventArgs e)
        {
            pceReceiptDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, calReceiptDate.SelectedDate.ToShortDateString()));
            //Set_Focus_To_Next_Control(txtReceiptDate);
        }

        protected void calEntryDate_SelectionChanged(object sender, EventArgs e)
        {
            pceEntryDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, calEntryDate.SelectedDate.ToShortDateString()));
            //Set_Focus_To_Next_Control(txtEntryDate);
        }

        protected void calReversalDate_SelectionChanged(object sender, EventArgs e)
        {
            pceReversalDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, calReversalDate.SelectedDate.ToShortDateString()));
            //Set_Focus_To_Next_Control(txtReversalDate);
        }
    }
}
