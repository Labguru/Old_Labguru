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
using AjaxControlToolkit;
namespace DentaSoft.MaterialManagement
{
    public partial class pg_mm_TStockTransferNote : System.Web.UI.Page
    {
        #region Varibles_Declaration

        //*** Changes required if module is different
        WS_DentaSoft.WS_MaterialManagement objWS_MaterialManagement;
        WS_DentaSoft.WS_Reports objWS_Report;
        const byte pconstDataSet_Table_MM_TStockTransferNote = 0;
        const byte pconstDataSet_Table_ = 0;
        int pvarDataSet_RowCounter;

        WS_DentaSoft.WS_Common objWS_Common;

        const byte pconstDataSet_Table_LO_tstocktransfernotedetail = 0;
        //*** Changes required if module is different

        const string pconst_grdItemInformation_Edit = "Edit";
        const string pconst_grdItemInformation_Delete = "Delete";
        const string pconst_grdItemInformation_SerialNo = "SerialNo";

        const string pconst_grdItemInformation_StockTransferNoteDetailID = "StockTransferNoteDetailID";
        const string pconst_grdItemInformation_ReferenceID = "ReferenceID";
        const string pconst_grdItemInformation_StockTransferNoteID = "StockTransferNoteID";
        const string pconst_grdItemInformation_RefDocSoftwareSubComponentID = "RefDocSoftwareSubComponentID";
        const string pconst_grdItemInformation_RefDocDetailID = "RefDocDetailID";
        const string pconst_grdItemInformation_RefDocReferenceID = "RefDocReferenceID";
        const string pconst_grdItemInformation_ItemNatureID_Comp = "ItemNatureID#";
        const string pconst_grdItemInformation_ItemNatureID = "ItemNatureID#";
        const string pconst_grdItemInformation_ItemNature = "ItemNature";
        const string pconst_grdItemInformation_ItemComp = "Item#";
        const string pconst_grdItemInformation_ItemIDComp = "ItemID#";
        const string pconst_grdItemInformation_ItemID = "ItemID";
        const string pconst_grdItemInformation_ItemCode = "ItemCode";
        const string pconst_grdItemInformation_Item = "Item";
        const string pconst_grdItemInformation_Item1 = "Item1";
        const string pconst_grdItemInformation_Item1Comp = "Item1#";
        const string pconst_grdItemInformation_ClassManagementID = "ClassManagementID";
        const string pconst_grdItemInformation_UOMIDComp = "UOMID#";
        const string pconst_grdItemInformation_UOMID = "UOMID";
        const string pconst_grdItemInformation_UOMCode = "UOMCode@";
        const string pconst_grdItemInformation_UOM = "UOM$";
        const string pconst_grdItemInformation_DecimalAllowed = "DecimalAllowed";
        const string pconst_grdItemInformation_StockStatusIDComp = "StockStatusID#";
        const string pconst_grdItemInformation_StockSubTypeIDComp = "StockSubTypeID#";
        const string pconst_grdItemInformation_StockTypeIDComp = "StockTypeID#";
        const string pconst_grdItemInformation_StockTypeID = "StockTypeID";
        const string pconst_grdItemInformation_StockSubTypeID = "StockSubTypeID";
        const string pconst_grdItemInformation_StockSubType = "StockSubType";
        const string pconst_grdItemInformation_StockStatusID = "StockStatusID";
        const string pconst_grdItemInformation_StockStatus = "StockStatus";
        const string pconst_grdItemInformation_RefDocUnits = "RefDocUnits";
        const string pconst_grdItemInformation_RefDocBalanceUnits = "RefDocBalanceUnits";
        const string pconst_grdItemInformation_TransferUnits = "TransferUnits#";
        const string pconst_grdItemInformation_StorageLocationID = "StorageLocationID#";
        const string pconst_grdItemInformation_StorageLocationCode = "StorageLocationCode@";
        const string pconst_grdItemInformation_StorageLocation = "StorageLocation$$";
        const string pconst_grdItemInformation_StorageSectionID = "StorageSectionID#";
        const string pconst_grdItemInformation_StorageSectionCode = "StorageSectionCode@";
        const string pconst_grdItemInformation_StorageSection = "StorageSection$$";
        const string pconst_grdItemInformation_StorageBinID = "StorageBinID";
        const string pconst_grdItemInformation_StorageBinCode = "StorageBinCode@";
        const string pconst_grdItemInformation_StorageBin = "StorageBin$$";
        const string pconst_grdItemInformation_AdhocRate = "AdhocRate";
        const string pconst_grdItemInformation_Cost = "Cost";
        const string pconst_grdItemInformation_RequiredDate = "RequiredDate";
        const string pconst_grdItemInformation_Remark = "Remark";
        const string pconst_grdItemInformation_Remark1 = "Remark1";
        const string pconst_grdItemInformation_Createdby = "Createdby";
        const string pconst_grdItemInformation_CreationDate = "CreationDate";
        const string pconst_grdItemInformation_ModifyBy = "ModifyBy";
        const string pconst_grdItemInformation_ModificationDate = "ModificationDate"; 

        const int pconst_grdItemInformation_ColIndex_Edit = 0;
        const int pconst_grdItemInformation_ColIndex_Delete = 1;
        const int pconst_grdItemInformation_ColIndex_SerialNo = 2;
        const int pconst_grdItemInformation_ColIndex_StockTransferNoteDetailID = 3;
        const int pconst_grdItemInformation_ColIndex_ReferenceID = 4;
        const int pconst_grdItemInformation_ColIndex_StockTransferNoteID = 5;
        const int pconst_grdItemInformation_ColIndex_RefDocSoftwareSubComponentID = 6;
        const int pconst_grdItemInformation_ColIndex_RefDocDetailID = 7;
        const int pconst_grdItemInformation_ColIndex_RefDocReferenceID = 8;
        const int pconst_grdItemInformation_ColIndex_ItemNatureID = 9;
        const int pconst_grdItemInformation_ColIndex_ItemNature = 10;
        const int pconst_grdItemInformation_ColIndex_ItemID = 11;
        const int pconst_grdItemInformation_ColIndex_ItemCode = 12;
        const int pconst_grdItemInformation_ColIndex_Item = 13;
        const int pconst_grdItemInformation_ColIndex_Item1 = 14;
        const int pconst_grdItemInformation_ColIndex_ClassManagementID = 15;
        const int pconst_grdItemInformation_ColIndex_UOMID = 16;
        const int pconst_grdItemInformation_ColIndex_UOMCode = 17;
        const int pconst_grdItemInformation_ColIndex_UOM = 18;
        const int pconst_grdItemInformation_ColIndex_DecimalAllowed = 19;
        const int pconst_grdItemInformation_ColIndex_StockTypeID = 20;
        const int pconst_grdItemInformation_ColIndex_StockType = 21;
        const int pconst_grdItemInformation_ColIndex_StockSubTypeID = 22;
        const int pconst_grdItemInformation_ColIndex_StockSubType = 23;
        const int pconst_grdItemInformation_ColIndex_StockStatusID = 24;
        const int pconst_grdItemInformation_ColIndex_StockStatus = 25;
        const int pconst_grdItemInformation_ColIndex_RefDocUnits = 26;
        const int pconst_grdItemInformation_ColIndex_RefDocBalanceUnits = 27;
        const int pconst_grdItemInformation_ColIndex_TransferUnits = 28;
        const int pconst_grdItemInformation_ColIndex_StorageLocationID = 29;
        const int pconst_grdItemInformation_ColIndex_StorageLocationCode = 30;
        const int pconst_grdItemInformation_ColIndex_StorageLocation = 31;
        const int pconst_grdItemInformation_ColIndex_StorageSectionID = 32;
        const int pconst_grdItemInformation_ColIndex_StorageSectionCode = 33;
        const int pconst_grdItemInformation_ColIndex_StorageSection = 34;
        const int pconst_grdItemInformation_ColIndex_StorageBinID = 35;
        const int pconst_grdItemInformation_ColIndex_StorageBinCode = 36;
        const int pconst_grdItemInformation_ColIndex_StorageBin = 37;
        const int pconst_grdItemInformation_ColIndex_AdhocRate = 38;
        const int pconst_grdItemInformation_ColIndex_Cost = 39;
        const int pconst_grdItemInformation_ColIndex_RequiredDate = 40;
        const int pconst_grdItemInformation_ColIndex_Remark = 41;
        const int pconst_grdItemInformation_ColIndex_Remark1 = 42;
        const int pconst_grdItemInformation_ColIndex_Createdby = 43;
        const int pconst_grdItemInformation_ColIndex_CreationDate = 44;
        const int pconst_grdItemInformation_ColIndex_ModifyBy = 45;
        const int pconst_grdItemInformation_ColIndex_ModificationDate = 46;

        #endregion

        #region Set_Numbering_System_ViewState

        private void Set_Numbering_System_ViewState()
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
                lblSTNNumber.Font.Bold = true;
                lblSTNNumber.Font.Italic = true;
                rqfstn.Enabled = true;
                Set_Focus_To_Next_Control(cmbNumberingSystem);
            }
            else
            {
                hdfEffectiveFrom.Value = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text;
                hdfEffectiveTo.Value = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text;
                lblSTNNumber.Font.Bold = false;
                lblSTNNumber.Font.Italic = false;
                rqfstn.Enabled = false;
                ViewState["AutomaticNumberingSystem"] = true;
                Set_Focus_To_Next_Control(cmbNumberingSystem);
            }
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

        #region Fill_Combo

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote, objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbRefDocType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_RefDocType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote, objLogin_Information.LoginLanguageID, true);
            //if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User))
            //{
            //    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, 0, 0, 0, 0, true, true);
            //   Set_Numbering_System_ViewState();
            //}
        }

        #endregion

        # region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                ViewState["StockTransferNoteID"] = (Session["MM_TStockTransferNote"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["StockTransferNoteID"].ToString();
                ViewState["ReferenceID"] = (Session["MM_TStockTransferNote"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();
                txtSTNnumber.Text = (Session["MM_TStockTransferNote"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["Transactionnumber"].ToString();
                txtSTNDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime((Session["MM_TStockTransferNote"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["Transactiondate"]).ToShortDateString());

                Set_Calendar_Property(txtSTNDate, Convert.ToDateTime((Session["MM_TStockTransferNote"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["Transactiondate"]));

                hdfCompanyID.Value = (Session["MM_TStockTransferNote"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["CompanyID"].ToString();
                txtCompanycode.Text = (Session["MM_TStockTransferNote"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["CompanyCode"].ToString();
                txtCompany.Text = (Session["MM_TStockTransferNote"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["Company"].ToString();
                txtCompanycode.ReadOnly = true;
                imgCompany.Enabled = false;
                hdfCurrencyID.Value = (Session["MM_TStockTransferNote"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["CurrencyID"].ToString();

                ViewState["ProperReference_GetDetail"] = true;
                txtReferenceEntryNumber.Text = (Session["MM_TStockTransferNote"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"].ToString();
                txtEntryDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime((Session["MM_TStockTransferNote"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["EntryDate"]).ToShortDateString());

                Set_Calendar_Property(txtEntryDate, Convert.ToDateTime((Session["MM_TStockTransferNote"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["EntryDate"]));

                cmbStatus.SelectedValue = (Session["MM_TStockTransferNote"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["StatusID"].ToString();
                ViewState["StatusID"] = Convert.ToByte(cmbStatus.SelectedValue);
                txtReversalNumber.Text = (Session["MM_TStockTransferNote"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["ReversalTransactionnumber"].ToString();
                rqfvReversalDate.Enabled = false;
                cmbRefDocType.SelectedValue = (Session["MM_TStockTransferNote"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["RefDocSoftwaresubcomponentID"].ToString();
                hdfRefDocID.Value = (Session["MM_TStockTransferNote"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["RefDocID"].ToString();
                hdfRefDocReferenceID.Value = (Session["MM_TStockTransferNote"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["RefDocReferenceID"].ToString();
                ViewState["RefDocID"] = Convert.ToInt32((Session["MM_TStockTransferNote"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["RefDocID"].ToString());
                ViewState["RefDocReferenceID"] = Convert.ToInt32((Session["MM_TStockTransferNote"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["RefDocReferenceID"].ToString());
                txtRefDocNumber.Text = (Session["MM_TStockTransferNote"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["RefDocTransactionNumber"].ToString();
                ViewState["RefDocumentNo"] = txtRefDocNumber.Text;
                ViewState["RefDocumentType"] = cmbRefDocType.SelectedValue;
                if (((Session["MM_TStockTransferNote"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["RefDocTransactionDate"]).ToString() == "")
                {
                    txtRefDocDate.Text = "";
                }
                else
                {
                    txtRefDocDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime((Session["MM_TStockTransferNote"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["RefDocTransactionDate"]).ToShortDateString());
                }

                if (((Session["MM_TStockTransferNote"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["ReversedDate"]).ToString() == "")
                {
                    txtReversalDate.Text = "";
                    Set_Calendar_Property(txtReversalDate, objLogin_Information.ServerDate);
                }
                else
                {
                    txtReversalDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime((Session["MM_TStockTransferNote"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["ReversedDate"]).ToShortDateString());
                    Set_Calendar_Property(txtReversalDate, Convert.ToDateTime((Session["MM_TStockTransferNote"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["ReversedDate"]));
                }


                hdfShippingWHID.Value = (Session["MM_TStockTransferNote"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["ShippingWarehouseID"].ToString();
                txtShippingWHCode.Text = (Session["MM_TStockTransferNote"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["ShippingWarehouseCode"].ToString();
                txtShippingWHDescription.Text = (Session["MM_TStockTransferNote"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["ShippingWarehouse"].ToString();


                hdfReceivingWHID.Value = (Session["MM_TStockTransferNote"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["ReceivingWarehouseID"].ToString();
                txtReceivingWHCode.Text = (Session["MM_TStockTransferNote"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["ReceivingWarehouseCode"].ToString();
                txtReceivingWHDescription.Text = (Session["MM_TStockTransferNote"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["ReceivingWarehouse"].ToString();

                hdfShippingOUID.Value = (Session["MM_TStockTransferNote"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["ShippingOrganizationUnitID"].ToString();
                txtShippingOUCode.Text = (Session["MM_TStockTransferNote"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["ShippingOrganizationUnitCode"].ToString();
                txtShippingOUDescription.Text = (Session["MM_TStockTransferNote"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["ShippingOrganizationUnit"].ToString();

                hdfReceivingOUID.Value = (Session["MM_TStockTransferNote"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["ReceivingOrganizationUnitID"].ToString();
                txtReceivingOUCode.Text = (Session["MM_TStockTransferNote"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["ReceivingOrganizationUnitCode"].ToString();
                txtReceivingOU.Text = (Session["MM_TStockTransferNote"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["ReceivingOrganizationUnit"].ToString();


                if (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) != 0 && Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value) != 0)
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote_OU, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value==""?BL_Common.Common.Const_Zero_Value_In_String_DataType:hdfCompanyID.Value), Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value), 0, 0, 0, true, true);
                    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                    }
                    Set_Numbering_System_ViewState();
                }
                else if (Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value) != 0)
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote_Warehouse, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value), 0, true, true);
                    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                    }
                    Set_Numbering_System_ViewState();
                }
                else
                {
                    cmbNumberingSystem.Items.Clear();
                    txtNumberingSystem.Text = "";
                    ViewState["AutomaticNumberingSystem"] = false;
                    lblSTNNumber.Font.Bold = true;
                    lblSTNNumber.Font.Italic = true;
                    rqfstn.Enabled = true;
                }

                cmbNumberingSystem.SelectedValue = (Session["MM_TStockTransferNote"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["NumberingsystemID"].ToString();
                txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                cmbNumberingSystem.Enabled = false;

                ViewState["Remember_Com"] = txtCompanycode.Text;
                ViewState["Remember_ShpOU"] = txtShippingOUCode.Text;
                ViewState["Remember_ShpWH"] = txtShippingWHCode.Text;
                if (hdfShippingOUID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    SetGridColumn(true, false);
                }
                else if (hdfShippingWHID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    SetGridColumn(false, true);
                }
                else
                {
                    SetGridColumn(false, false);
                }

                ReferenceDocType_Change();
                Set_RefDocRelatedControls();
                Set_ShippingControls();
                Set_ReceivingControls();
                Set_Control_Status_Wise();
                ViewState["RecordToBeDeleted"] = false;
                hdfGroupTCDID.Value = (Session["MM_TStockTransferNote"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["GroupTCDID"].ToString();
                txtGroupTCDCode.Text = (Session["MM_TStockTransferNote"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["GroupTCDCode"].ToString();
                txtGroupTCDDescription.Text = (Session["MM_TStockTransferNote"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["GroupTCD"].ToString();

                txtRemark.Text = (Session["MM_TStockTransferNote"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["Remark"].ToString();
                txtReversalRemark.Text = (Session["MM_TStockTransferNote"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["ReversalRemark"].ToString();

                lblCreatedBy.Text = (Session["MM_TStockTransferNote"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (Session["MM_TStockTransferNote"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                lblModifyBy.Text = (Session["MM_TStockTransferNote"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (Session["MM_TStockTransferNote"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());
                lblAuthorizedBy.Text = (Session["MM_TStockTransferNote"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["AuthorizedBy"].ToString();
                lblAuthorizationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (Session["MM_TStockTransferNote"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["AuthorizationDate"].ToString());
                lblReversedBy.Text = (Session["MM_TStockTransferNote"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["ReversedBy"].ToString();
                lblReversedDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (Session["MM_TStockTransferNote"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["ReversedDate"].ToString());

                txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (Session["MM_TStockTransferNote"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows.Count.ToString());
                txtRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (Session["MM_TStockTransferNote"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows.Count.ToString());

                Reversal_Information_Related();
                if (((Session["MM_TStockTransferNote"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["ReversedDate"]).ToString() == "")
                {
                    txtReversalDate.Text = "";
                    Set_Calendar_Property(txtReversalDate, objLogin_Information.ServerDate);
                }
                else
                {
                    txtReversalDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime((Session["MM_TStockTransferNote"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["ReversedDate"]).ToShortDateString());
                    Set_Calendar_Property(txtReversalDate, Convert.ToDateTime((Session["MM_TStockTransferNote"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["ReversedDate"]));
                }

                ViewState["Set_Edit_Delete_Column"] = true;
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["StockTransferNoteID"]), false, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                ActivateRelatedButtons();
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote)] = null;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSTNnumber);

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Default_Value
        protected void Set_Default_Value()
        {
            //txtShippingOUCode.ReadOnly = false;
            //imgbtnShippingOUCode.Enabled = true;
            //txtShippingWHCode.ReadOnly = false;
            //imgbtnShippingWHCode.Enabled = true;
            //txtReceivingOUCode.ReadOnly = false;
            //imgbtnReceivingOUCode.Enabled = true;
            //txtReceivingWHCode.ReadOnly = false;
            //imgbtnReceivingWHCode.Enabled = true;
        }
        #endregion

        #region Set_Control_Status_Wise
        protected void Set_Control_Status_Wise()
        {
            if (Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize) || Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse))
            {
                cmbRefDocType.Enabled = false;
                txtRefDocNumber.ReadOnly = true;
                imgbtnReferenceDocNo.Enabled = false;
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
                imgbtnReferenceDocNo.Enabled = true;
                btnGetDetail.Enabled = true;

                if (Convert.ToInt16(Request.QueryString["SSCID"]) == (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote_OU)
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

                if (Convert.ToInt16(Request.QueryString["SSCID"]) == (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote_Warehouse)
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

                txtReceivingOUCode.ReadOnly = false;
                imgbtnReceivingOUCode.Enabled = true;
                txtReceivingWHCode.ReadOnly = false;
                imgbtnReceivingWHCode.Enabled = true;
            }
        }

        #endregion

        protected void Set_Focus_To_Next_Control(object sender)
        {
            if (sender == txtCompanycode)
            {
                if (txtCompanycode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanycode);
                }
                else if (cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingSystem.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }
                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtSTNnumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSTNnumber);
                }

                else if (txtSTNDate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSTNDate);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (txtEntryDate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEntryDate);
                }
                else if (cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                }
                else if (txtRefDocNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumber);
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

            }
            else if (sender == cmbNumberingSystem)
            {
                if (cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingSystem.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }
                else if (cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingSystem.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }
                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtSTNnumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSTNnumber);
                }

                else if (txtSTNDate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSTNDate);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (txtEntryDate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEntryDate);
                }
                else if (cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                }
                else if (txtRefDocNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumber);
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
            }

            else if (sender == cmbStatus)
            {
                if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (txtSTNDate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSTNDate);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (txtEntryDate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEntryDate);
                }
                else if (cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                }
                else if (txtRefDocNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumber);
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
            }
            else if (sender == cmbRefDocType)
            {
                if (cmbRefDocType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType && cmbRefDocType.SelectedValue != "")
                {
                    if (Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value) == 0)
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
                    Set_Focus_To_Next_Control(txtShippingOUCode);
                }
            }
            else if (sender == txtRefDocNumber || sender == imgbtnReferenceDocNo)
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
            else if (sender == txtShippingOUCode || sender == imgbtnShippingOUCode)
            {
                if ((Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value) == 0) && (Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value) == 0))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShippingOUCode);
                }
                else
                {
                    Set_Focus_To_Next_Control(txtReceivingOUCode);
                }
            }
            else if (sender == txtShippingWHCode || sender == imgbtnShippingWHCode)
            {
                if ((Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value) == 0) && (Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value) == 0))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShippingWHCode);
                }
                else
                {
                    Set_Focus_To_Next_Control(txtReceivingOUCode);
                }
            }
            else if (sender == txtReceivingOUCode || sender == imgbtnReceivingOUCode)
            {
                if ((Convert.ToInt32(hdfReceivingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOUID.Value) == 0) && (Convert.ToInt32(hdfReceivingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWHID.Value) == 0))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingOUCode);
                }
                else if (Convert.ToInt32(hdfReceivingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWHID.Value) == 0)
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
                if ((Convert.ToInt32(hdfReceivingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOUID.Value) == 0) && (Convert.ToInt32(hdfReceivingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWHID.Value) == 0))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingWHCode);
                }
                else if ((Convert.ToInt32(hdfReceivingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWHID.Value) == 0))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingWHCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                }
            }

        }

        #region Clear_Page_Control

        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


            try
            {
                //*** Screen wise changes
                ViewState["StockTransferNoteID"] = 0;
                txtNumberingSystem.Text = "";
                txtRemark.Text = "";
                txtReferenceEntryNumber.Text = "";
                hdfReceivingWHID.Value = "";
                txtReceivingWHCode.Text = "";
                txtReceivingWHDescription.Text = "";
                hdfReceivingOUID.Value = "";
                txtReceivingOUCode.Text = "";
                txtReceivingOU.Text = "";
                txtReceivingWHDescription.Text = "";
                txtShippingWHCode.Text = "";
                txtShippingWHDescription.Text = "";
                hdfShippingWHID.Value = "";
                hdfShippingOUID.Value = "";
                txtShippingOUCode.Text = "";
                txtShippingOUDescription.Text = "";
                //rqfvOrganizationUnitCode.Enabled = true;
                ViewState["ScreenInEditMode"] = false;
                ViewState["ProperReference_GetDetail"] = true;
                if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User) && objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User))
                {
                    hdfShippingOUID.Value = "";
                    txtShippingOUCode.Text = "";
                    txtShippingOUDescription.Text = "";
                    hdfCompanyID.Value = "";
                    txtCompanycode.Text = "";
                    txtCompany.Text = "";
                    txtCompanycode.ReadOnly = false;
                }
                if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Warehouse_User))
                {
                    hdfReceivingWHID.Value = "";
                    txtReceivingWHCode.Text = "";
                    txtReceivingWHDescription.Text = "";
                }
                hdfStockIsManagedInSubDivision.Value = "";
                ViewState["ConfirmationPostBack_Com"] = false;
                ViewState["ConfirmationPostBack_ShpOU"] = false;
                ViewState["ConfirmationPostBack_ShpWH"] = false;
                ViewState["RecordToBeDeleted"] = false;

                ViewState["Remember_Com"] = "";
                ViewState["Remember_ShpOU"] = "";
                ViewState["Remember_ShpWH"] = "";
                txtRecord.Text = "";
                txtSTNnumber.Text = "";
                lblSTNNumber.Font.Bold = true;
                lblSTNNumber.Font.Italic = true;
                rqfstn.Enabled = true;
                txtReferenceEntryNumber.Text = "";
                txtRecord_Top.Text = "";
                txtRecord.Text = "";
                txtGroupTCDCode.Text = "";
                txtGroupTCDDescription.Text = "";
                cmbRefDocType.Enabled = true;
                cmbRefDocType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                hdfRefDocSoftwareSubComponentID.Value = "";
                hdfRefDocReferenceID.Value = "";
                hdfRefDocID.Value = "";
                txtRefDocNumber.Text = "";
                txtRefDocDate.Text = "";
                btnGetDetail.Enabled = true;
                hdfNumberingSystemID.Value = "";
                hdfGroupTCDID.Value = "";
                hdfEffectiveTo.Value = "";
                hdfEffectiveFrom.Value = "";
                //hdfDeactivateIssue.Value = "";
                txtEntryDate.Text = "";
                //txtReversalDate.Text = "";
                cmbRefDocType.SelectedValue = null;
                txtRefDocNumber.Text = "";
                txtRefDocDate.Text = "";

                txtReversalNumber.Text = "";
                txtReversalRemark.Text = "";
                txtReversalDate.Text = "";
                rqfvReversalDate.Enabled = false;

                cmbNumberingSystem.Items.Clear();
                cmbNumberingSystem.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtNumberingSystem.Text = "";

                cmbNumberingSystem.Enabled = true;
                cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtSTNDate.Text = "";
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["StockTransferNoteID"]), true, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));

                Set_Calendar_Property(txtSTNDate, objLogin_Information.ServerDate);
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

                lblRecord_Top.Text = "";
                txtRecord_Top.Text = "";
                lblRecord.Text = "";
                txtRecord.Text = "";
                Set_Value_As_Login();
                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Value_As_Login();
                    Set_Default_Value_In_Controls();
                }
                else
                {
                    cmbNumberingSystem.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    txtNumberingSystem.Text = "";
                }
                ReferenceDocType_Change();
                Get_RefDocRelatedData();
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();


                Session["MM_TStockTransferNote_DataAdapter"] = null;
                Session["MM_TStockTransferNote"] = null;
                ViewState["StockTransferNoteID"] = 0;
                ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;
                ViewState["ImageButtonClicked"] = false;
                ViewState["ScreenInEditMode"] = false;
                ViewState["Search_From_TextChange"] = false;
                ViewState["StockTransferNoteID"] = 0;
                ViewState["RefDocReferenceID"] = 0;
                ViewState["RefDocID"] = 0;

                ViewState["Set_Edit_Delete_Column"] = true;
                ViewState["StatusID"] = 0;
                ViewState["RowIndex"] = 0;
                ActivateRelatedButtons();
                Session[BL_Common.Common.Const_Languagewise_Data_Session] = null;
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote)] = null;

                Set_ShippingControls();
                Set_ReceivingControls();
                hdfSearchComponent.Value = "";

                Set_Focus_To_Next_Control(txtCompanycode);
            }
            catch
            {

                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
            }

        }
        #endregion

        private void Set_ShippingControls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if ((hdfShippingOUID.Value != "" && hdfShippingOUID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType) && ((hdfReceivingOUID.Value != "" && hdfReceivingOUID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)))
            {
                hdfShippingWHID.Value = "";

                txtShippingWHCode.Text = "";

                txtShippingWHDescription.Text = "";
                txtShippingWHCode.ReadOnly = true;

                imgbtnShippingWHCode.Enabled = false;
                hdfReceivingWHID.Value = "";

                txtReceivingWHCode.Text = "";

                txtReceivingWHDescription.Text = "";
                txtReceivingWHCode.ReadOnly = true;

                imgbtnReceivingWHCode.Enabled = false;

                if (txtRefDocNumber.Text != "")
                {
                    if (Convert.ToInt16(cmbRefDocType.SelectedValue) == (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_Main)
                    {
                        //if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true)
                        //{
                        //    txtShippingOUCode.ReadOnly = true;
                        //    imgbtnShippingOUCode.Enabled = false;
                        //}
                        //else
                        //{
                        //    txtShippingOUCode.ReadOnly = false;
                        //    imgbtnShippingOUCode.Enabled = true;
                        //}
                        txtShippingOUCode.ReadOnly = true;
                        imgbtnShippingOUCode.Enabled = true;
                    }
                    else
                    {
                        txtShippingOUCode.ReadOnly = true;
                        imgbtnShippingOUCode.Enabled = false;
                    }

                    lblShippingOUCode.Font.Bold = true;
                    lblShippingWHCode.Font.Bold = false;
                    txtReceivingOUCode.ReadOnly = true;
                    imgbtnReceivingOUCode.Enabled = false;
                    lblReceivingOUCode.Font.Bold = true;
                    lblReceivingWHCode.Font.Bold = false;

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

                    txtReceivingOUCode.ReadOnly = false;
                    imgbtnReceivingOUCode.Enabled = true;

                    lblReceivingOUCode.Font.Bold = true;
                    lblReceivingWHCode.Font.Bold = false;
                }

                //rqfvOrganizationUnitCode.Enabled = true;
                SetGridColumn(true, false);
            }
            else if ((hdfShippingWHID.Value != "" && hdfShippingWHID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType) && (hdfReceivingWHID.Value != "" && hdfReceivingWHID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType))
            {
                hdfShippingOUID.Value = "";

                txtShippingOUCode.Text = "";
                txtShippingOUDescription.Text = "";
                txtShippingOUCode.ReadOnly = true;
                imgbtnShippingOUCode.Enabled = false;
                lblShippingOUCode.Font.Bold = false;
                rqfvShippingOUCode.Enabled = false;
                hdfReceivingOUID.Value = "";

                txtReceivingOUCode.Text = "";
                txtReceivingOU.Text = "";
                txtReceivingOUCode.ReadOnly = true;
                imgbtnReceivingOUCode.Enabled = false;
                lblReceivingOUCode.Font.Bold = false;

                if (txtRefDocNumber.Text != "")
                {
                    txtShippingWHCode.ReadOnly = true;
                    imgbtnShippingWHCode.Enabled = false;
                    lblShippingWHCode.Font.Bold = true;
                    lblShippingOUCode.Font.Bold = false;
                    txtReceivingWHCode.ReadOnly = true;
                    imgbtnReceivingWHCode.Enabled = false;
                    lblReceivingWHCode.Font.Bold = true;
                    lblReceivingOUCode.Font.Bold = false;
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
                    txtReceivingWHCode.ReadOnly = false;
                    imgbtnReceivingWHCode.Enabled = true;
                    lblReceivingOUCode.Font.Bold = false;
                    lblReceivingWHCode.Font.Bold = true;
                }
                //rqfwarehouse.Enabled = true;
                SetGridColumn(false, true);
            }

            else if ((hdfShippingOUID.Value != "" && hdfShippingOUID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType) && ((hdfReceivingWHID.Value != "" && hdfReceivingWHID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)))
            {
                hdfShippingWHID.Value = "";

                txtShippingWHCode.Text = "";

                txtShippingWHDescription.Text = "";
                txtShippingWHCode.ReadOnly = true;

                imgbtnShippingWHCode.Enabled = false;
                hdfReceivingOUID.Value = "";

                txtReceivingOUCode.Text = "";

                txtReceivingOU.Text = "";
                txtReceivingOUCode.ReadOnly = true;

                imgbtnReceivingOUCode.Enabled = false;
                rqfvReceivingOUCode.Enabled = false;
                if (txtRefDocNumber.Text != "")
                {
                    txtShippingOUCode.ReadOnly = true;
                    imgbtnShippingOUCode.Enabled = false;
                    lblShippingOUCode.Font.Bold = true;
                    lblShippingWHCode.Font.Bold = false;
                    txtReceivingWHCode.ReadOnly = true;
                    imgbtnReceivingWHCode.Enabled = false;
                    lblReceivingWHCode.Font.Bold = true;
                    lblReceivingOUCode.Font.Bold = false;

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
                    txtReceivingWHCode.ReadOnly = false;
                    imgbtnReceivingWHCode.Enabled = true;
                    lblReceivingWHCode.Font.Bold = true;
                    lblReceivingOUCode.Font.Bold = false;
                }

                //rqfvOrganizationUnitCode.Enabled = true;
                SetGridColumn(true, false);
            }
            else if ((hdfShippingWHID.Value != "" && hdfShippingWHID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType) && (hdfReceivingOUID.Value != "" && hdfReceivingOUID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType))
            {
                hdfShippingOUID.Value = "";

                txtShippingOUCode.Text = "";
                txtShippingOUDescription.Text = "";
                txtShippingOUCode.ReadOnly = true;
                imgbtnShippingOUCode.Enabled = false;
                lblShippingOUCode.Font.Bold = false;
                hdfReceivingWHID.Value = "";

                txtReceivingWHCode.Text = "";
                txtReceivingWHDescription.Text = "";
                txtReceivingOUCode.ReadOnly = true;
                imgbtnReceivingWHCode.Enabled = false;
                lblReceivingWHCode.Font.Bold = false;

                if (txtRefDocNumber.Text != "")
                {
                    txtShippingWHCode.ReadOnly = true;
                    imgbtnShippingWHCode.Enabled = false;
                    lblShippingWHCode.Font.Bold = true;
                    lblShippingOUCode.Font.Bold = false;
                    txtReceivingOUCode.ReadOnly = true;
                    imgbtnReceivingOUCode.Enabled = false;
                    lblReceivingOUCode.Font.Bold = true;
                    lblReceivingWHCode.Font.Bold = false;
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
                    txtReceivingOUCode.ReadOnly = false;
                    imgbtnReceivingOUCode.Enabled = true;
                    lblReceivingWHCode.Font.Bold = false;
                    lblReceivingOUCode.Font.Bold = true;
                }
                //rqfwarehouse.Enabled = true;
                SetGridColumn(false, true);
            }
            else if ((hdfShippingOUID.Value != "" && hdfShippingOUID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType))
            {
                hdfShippingWHID.Value = "";

                txtShippingWHCode.Text = "";

                txtShippingWHDescription.Text = "";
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

                //rqfvOrganizationUnitCode.Enabled = true;
                SetGridColumn(true, false);
            }
            else if ((hdfShippingWHID.Value != "" && hdfShippingWHID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType))
            {
                hdfShippingOUID.Value = "";

                txtShippingOUCode.Text = "";
                txtShippingOUDescription.Text = "";
                txtShippingOUCode.ReadOnly = true;
                imgbtnShippingOUCode.Enabled = false;
                lblShippingOUCode.Font.Bold = false;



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
                //rqfwarehouse.Enabled = true;
                SetGridColumn(false, true);
            }

            else
            {
                hdfShippingWHID.Value = "";
                txtShippingWHCode.Text = "";
                txtShippingWHDescription.Text = "";

                if (Convert.ToInt16(Request.QueryString["SSCID"]) == (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote_Warehouse)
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

                hdfShippingOUID.Value = "";
                txtShippingOUCode.Text = "";
                txtShippingOUDescription.Text = "";

                if (Convert.ToInt16(Request.QueryString["SSCID"]) == (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote_OU)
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

                //rqfvOrganizationUnitCode.Enabled = true;
                SetGridColumn(false, false);
            }
        }

        private void Set_ReceivingControls()
        {
            if (hdfReceivingOUID.Value != "" && hdfReceivingOUID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                hdfReceivingWHID.Value = "";
                txtReceivingWHCode.Text = "";
                txtReceivingWHDescription.Text = "";
                txtReceivingWHCode.ReadOnly = true;
                imgbtnReceivingWHCode.Enabled = false;
                txtReceivingOUCode.ReadOnly = false;
                imgbtnReceivingOUCode.Enabled = true;
                lblReceivingOUCode.Font.Bold = true;
                lblReceivingWHCode.Font.Bold = false;
                rqfvReceivingOUCode.Enabled = false;

            }
            else if (hdfReceivingWHID.Value != "" && hdfReceivingWHID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                hdfReceivingOUID.Value = "";
                txtReceivingOUCode.Text = "";
                txtReceivingOU.Text = "";
                txtReceivingOUCode.ReadOnly = true;
                imgbtnReceivingOUCode.Enabled = false;
                rqfvReceivingOUCode.Enabled = false;
                txtReceivingWHCode.ReadOnly = false;
                imgbtnReceivingWHCode.Enabled = true;
                lblReceivingOUCode.Font.Bold = false;
                lblReceivingWHCode.Font.Bold = true;

            }
            else
            {
                hdfReceivingWHID.Value = "";
                txtReceivingWHCode.Text = "";
                txtReceivingWHDescription.Text = "";
                txtReceivingWHCode.ReadOnly = false;
                imgbtnReceivingWHCode.Enabled = true;

                hdfReceivingOUID.Value = "";
                txtReceivingOUCode.Text = "";
                txtReceivingOU.Text = "";
                txtReceivingOUCode.ReadOnly = false;
                imgbtnReceivingOUCode.Enabled = true;
                rqfvReceivingOUCode.Enabled = true;
                lblReceivingOUCode.Font.Bold = false;
                lblReceivingWHCode.Font.Bold = false;
            }
        }


        //private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        //{
        //    try
        //    {
        //        if (varColumnUniqueName == pconst_grdCompanyMapping_PurchasingOrganizationID)
        //        {
        //            ajxmngr.Alert((Session["MM_MAssignPurchasingOrganizationToCompany_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
        //            if (objLogin_Information.MultiLanguageSupported == true)
        //            {
        //                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdCompanyMapping_PurchasingOrganizationCode, false);
        //            }
        //            else
        //            {
        //                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdCompanyMapping_PurchasingOrganization, false);
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
        //        throw ex;
        //    }
        //}

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["MM_TStockTransferNote"] == null ? null : (Session["MM_TStockTransferNote"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferNote]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["MM_TStockTransferNote"] == null ? null : (Session["MM_TStockTransferNote"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferNote]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton_Top);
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
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["MM_TStockTransferNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["MM_TStockTransferNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton, true);
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["MM_TStockTransferNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["MM_TStockTransferNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton_Top, true);

                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton, (Session["MM_TStockTransferNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton_Top, (Session["MM_TStockTransferNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));

                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Display_Message_For_Compulsary_Column
        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (varColumnUniqueName == pconst_grdItemInformation_ItemNatureID_Comp)
                {
                    ajxmngr.Alert((Session["MM_TStockTransferNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_ItemNatureID_Comp, false);
                }

                if (varColumnUniqueName == pconst_grdItemInformation_ItemIDComp)
                {
                    ajxmngr.Alert((Session["MM_TStockTransferNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_ItemCode, false);
                }
                if (varColumnUniqueName == pconst_grdItemInformation_UOMIDComp)
                {
                    ajxmngr.Alert((Session["MM_TStockTransferNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_UOM, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_UOMCode, false);
                    }
                }
                if (varColumnUniqueName == pconst_grdItemInformation_TransferUnits)
                {
                    ajxmngr.Alert((Session["MM_TStockTransferNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_TransferUnits, false);
                }

                if (varColumnUniqueName == pconst_grdItemInformation_ItemComp)
                {
                    ajxmngr.Alert((Session["MM_TStockTransferNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_ItemComp, false);
                }
                if (varColumnUniqueName == pconst_grdItemInformation_Item1Comp)
                {
                    ajxmngr.Alert((Session["MM_TStockTransferNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_Item1Comp, false);
                }
                if (varColumnUniqueName == pconst_grdItemInformation_StockTypeIDComp)
                {
                    ajxmngr.Alert((Session["MM_TStockTransferNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_StockTypeIDComp, false);
                }

                if (varColumnUniqueName == pconst_grdItemInformation_StockSubTypeIDComp)
                {
                    ajxmngr.Alert((Session["MM_TStockTransferNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_StockSubTypeIDComp, false);
                }
                if (varColumnUniqueName == pconst_grdItemInformation_StockStatusIDComp)
                {
                    ajxmngr.Alert((Session["MM_TStockTransferNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_StockStatusIDComp, false);
                }

                if (varColumnUniqueName == pconst_grdItemInformation_StorageLocationID)
                {
                    ajxmngr.Alert((Session["MM_TStockTransferNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_StorageLocationCode, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_StorageLocation, false);
                    }
                }
                if (varColumnUniqueName == pconst_grdItemInformation_StorageSectionID)
                {
                    ajxmngr.Alert((Session["MM_TStockTransferNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyNine]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_StorageSectionCode, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_StorageSection, false);
                    }
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                throw ex;
            }
        }
        #endregion

        #region Update_Single_Row_In_Dataset

        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["MM_TStockTransferNote_Detail"];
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
                        if (e.Item.OwnerTableView.IsItemInserted)
                        {
                            DataSet_Row[pconst_grdItemInformation_Delete] = false;
                            DataSet_Row[pconst_grdItemInformation_StockTransferNoteDetailID] = 0;
                            DataSet_Row[pconst_grdItemInformation_SerialNo] = grdItemInformation.Items.Count + 1;

                            SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                            Session["MM_TStockTransferNote_Detail"] = SQL_MyDataSet_Detail_Information;
                            grdItemInformation.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                        }
                        else
                        {
                            DataSet_Row[pconst_grdItemInformation_Edit] = true;
                            Session["MM_TStockTransferNote_Detail"] = SQL_MyDataSet_Detail_Information;
                        }
                        if (cmbRefDocType.SelectedValue == "" || cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                        {
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdItemInformation.Items.Count + " );", true);
                        }
                    }
                }
                else
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["MM_TStockTransferNote_Detail"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdItemInformation_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdItemInformation_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdItemInformation_Delete].ToString()));
                    Session["MM_TStockTransferNote_Detail"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch
            {
                e.Canceled = true;
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        #endregion

        #region Set_Default_Value_In_Controls

        protected void Set_Default_Value_In_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
            txtSTNDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate).ToShortDateString());
            txtEntryDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate).ToShortDateString());

            Set_Calendar_Property(txtSTNDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));
            Set_Calendar_Property(txtEntryDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));

            cmbRefDocType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_softwaresubcomponent_refdoctype);
            ViewState["RefDocType"] = cmbRefDocType.SelectedValue;
            ReferenceDocType_Change();
            Set_RefDocRelatedControls();
            Reversal_Information_Related();
        }

        #endregion

        #region Set_Component_Search_Attribute

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtShippingOUCode, txtShippingOUCode.ID, imgbtnShippingOUCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.Two, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, txtShippingWHCode, txtShippingWHCode.ID, imgbtnShippingWHCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtReceivingOUCode, txtReceivingOUCode.ID, imgbtnReceivingOUCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.Two, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, txtReceivingWHCode, txtReceivingWHCode.ID, imgbtnReceivingWHCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtCompanycode, txtCompanycode.ID, imgCompany.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtGroupTCDCode, txtGroupTCDCode.ID, imgbtnGroupTCD.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False",null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote, txtSTNnumber, txtSTNnumber.ID, imgbtnSTNnumber.ID, "", 0, "");

            // By Vikram
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtNumberingSystem, txtNumberingSystem.ID, "NOBUTTON", "", 0, "", Convert.ToInt16(Request.QueryString["SSCID"]));


            if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote_OU))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "True", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtReversalNumber, txtReversalNumber.ID, imgbtnReversalNumber.ID, "", 0, "", Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.OU_TStockTransferNote_Reversal));
            }
            else if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote_Warehouse))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "True", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtReversalNumber, txtReversalNumber.ID, imgbtnReversalNumber.ID, "", 0, "", Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WH_StockTransferNote_Reversal));
            }

            
        }
        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                rqfcompany.ErrorMessage = (Session["MM_TStockTransferNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString();
                rqfvNumberingSystem.ErrorMessage = (Session["MM_TStockTransferNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfstn.ErrorMessage = (Session["MM_TStockTransferNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFive]["Description"].ToString();
                rqftxt.ErrorMessage = (Session["MM_TStockTransferNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix]["Description"].ToString();
                rqfvStatus.ErrorMessage = (Session["MM_TStockTransferNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvEntryDate.ErrorMessage = (Session["MM_TStockTransferNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvRefDocNumber.ErrorMessage = (Session["MM_TStockTransferNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString();
                rqfvShippingOUCode.ErrorMessage = (Session["MM_TStockTransferNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString();
                rqfvReceivingOUCode.ErrorMessage = (Session["MM_TStockTransferNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven]["Description"].ToString();
                rqfvReversalDate.ErrorMessage = (Session["MM_TStockTransferNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFive]["Description"].ToString();
                //rqfvOrganizationUnitCode.ErrorMessage = (Session["MM_TStockTransferNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                //rqfwarehouse.ErrorMessage = (Session["MM_TStockTransferNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varRefDocID, bool varFromClearScreen, byte varSituationID)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {

                if (varFromClearScreen == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdItemInformation);
                    Session["MM_TStockTransferNote_Detail"] = SQL_MyDataSet_Detail_Information;
                    Session["MM_TStockTransferNote_Detail_Original"] = (Session["MM_TStockTransferNote_Detail"] as DataSet).Copy();
                }
                else
                {
                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();


                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_MaterialManagement.MM_TStockTransferNote_Search_Detail_Information(Convert.ToInt16(Request.QueryString["SSCID"]), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value), Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value), 0, Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]), Convert.ToInt32(ViewState["StockTransferNoteID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["StockTransferNoteID"]), Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue), Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value), Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value), varSituationID);

                    Session["MM_TStockTransferNote_Detail"] = SQL_MyDataSet_Detail_Information;
                    Session["MM_TStockTransferNote_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                    BL_Common.Grid_Common_Function.Set_Serial_Number((Session["MM_TStockTransferNote_Detail"] as DataSet).Tables[0], pconst_grdItemInformation_Edit, pconst_grdItemInformation_Delete, pconst_grdItemInformation_SerialNo);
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

        private void Set_Grid_Value_From_DataSet(int varRefDocID, bool varFromClearScreen, byte varSituationID)
        {
            try
            {
                if (Search_Detail_Information(varRefDocID, varFromClearScreen, varSituationID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    BL_Common.Grid_Common_Function.Clear_Grid(grdItemInformation);
                    grdItemInformation.DataSource = (DataSet)Session["MM_TStockTransferNote_Detail"];
                    grdItemInformation.DataBind();

                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
            }
        }

        #endregion.

        #region Saving Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button enum_Operation_Button)
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)Session["MM_TStockTransferNote_Detail"];


            if (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Delete)
            {
                if (Convert.ToByte(ViewState["StatusID"]) != Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh))
                {
                    ajxmngr.Alert((Session["MM_TStockTransferNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString());
                    // BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }
            else
            {

                DateTime varEffectiveFrom;
                DateTime varEffectiveTo;

                varEffectiveFrom = Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text));
                varEffectiveTo = Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text));// == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)

                if (BL_Common.Form_Common_Method.TransactionDate_Validation(Session, ajxmngr, lblSTNNumber, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtSTNDate.Text)), objLogin_Information.NullDate, Convert.ToInt32(cmbNumberingSystem.SelectedValue), varEffectiveFrom, varEffectiveTo) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSTNDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Form_Common_Method.EntryDate_Validation_New(Session, ajxmngr, lblEntryDate, lblSTNNumber, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEntryDate.Text)), objLogin_Information.NullDate, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtSTNDate.Text))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEntryDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize ? true : false), false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["MM_TStockTransferNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value) != 0)
                {
                    if (hdfShippingOUID.Value == hdfReceivingOUID.Value)
                    {
                        ajxmngr.Alert((Session["MM_TStockTransferNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyThree]["Description"].ToString());
                        txtShippingOUCode.ReadOnly = false;
                        imgbtnShippingOUCode.Enabled = true;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShippingOUCode);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                else if (Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value) != 0)
                {
                    if (hdfShippingWHID.Value == hdfReceivingWHID.Value)
                    {
                        ajxmngr.Alert((Session["MM_TStockTransferNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFour]["Description"].ToString());
                        txtShippingWHCode.ReadOnly = false;
                        imgbtnShippingWHCode.Enabled = true;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShippingWHCode);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                if ((grdItemInformation.EditItems.Count != 0) || (grdItemInformation.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["MM_TStockTransferNote_Detail"] as DataSet).Tables[0], pconst_grdItemInformation_ItemCode, pconst_grdItemInformation_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());

                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if ((Convert.ToString(hdfShippingOUID.Value) == Convert.ToString(BL_Common.Common.Const_Zero_Value_In_String_DataType) || Convert.ToString(hdfShippingOUID.Value) == "") && (Convert.ToString(hdfShippingWHID.Value) == Convert.ToString(BL_Common.Common.Const_Zero_Value_In_String_DataType) || Convert.ToString(hdfShippingWHID.Value) == ""))
                {
                    ajxmngr.Alert((Session["MM_TStockTransferNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShippingOUCode);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if ((Convert.ToString(hdfReceivingWHID.Value) == Convert.ToString(BL_Common.Common.Const_Zero_Value_In_String_DataType) || Convert.ToString(hdfReceivingWHID.Value) == "") && (Convert.ToString(hdfReceivingOUID.Value) == Convert.ToString(BL_Common.Common.Const_Zero_Value_In_String_DataType) || Convert.ToString(hdfReceivingOUID.Value) == ""))
                {
                    ajxmngr.Alert((Session["MM_TStockTransferNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingOUCode);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value) != 0)
                {
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdItemInformation, (Session["MM_TStockTransferNote_Detail"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdItemInformation_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdItemInformation_ColIndex_ItemNatureID, pconst_grdItemInformation_ColIndex_ItemID, pconst_grdItemInformation_ColIndex_Item, pconst_grdItemInformation_ColIndex_Item1, pconst_grdItemInformation_ColIndex_StockTypeID, pconst_grdItemInformation_ColIndex_StockSubTypeID, pconst_grdItemInformation_ColIndex_StockStatusID, pconst_grdItemInformation_ColIndex_StorageLocationID, pconst_grdItemInformation_ColIndex_RequiredDate) == false)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                }

                else if (Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value) != 0)
                {
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdItemInformation, (Session["MM_TStockTransferNote_Detail"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdItemInformation_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdItemInformation_ColIndex_ItemNatureID, pconst_grdItemInformation_ColIndex_ItemID, pconst_grdItemInformation_ColIndex_Item, pconst_grdItemInformation_ColIndex_Item1, pconst_grdItemInformation_ColIndex_StockTypeID, pconst_grdItemInformation_ColIndex_StockSubTypeID, pconst_grdItemInformation_ColIndex_StockStatusID, pconst_grdItemInformation_ColIndex_StorageSectionID, pconst_grdItemInformation_ColIndex_RequiredDate) == false)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }

                if (Convert.ToBoolean(ViewState["ProperReference_GetDetail"]) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GetDetail_NotUsed_Invalid_Reference]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    DataSet Sql_MyDataSet = new DataSet();
                    Sql_MyDataSet = (Session["MM_TStockTransferNote"] as DataSet);
                    if (
                        (Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue) != Convert.ToInt16(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[(int)ViewState["DataSet_RowCounter"]]["RefDocSoftwareSubComponentID"]))
                        || (Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value) != Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[(int)ViewState["DataSet_RowCounter"]]["RefDocID"]) || Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value) != Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[(int)ViewState["DataSet_RowCounter"]]["RefDocReferenceID"])))
                    {
                        ViewState["RecordToBeDeleted"] = true;
                    }
                    else
                    {
                        ViewState["RecordToBeDeleted"] = false;
                    }
                }

                for (int j = 0; j < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; j++)
                {
                    if (Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[j][pconst_grdItemInformation_ItemNatureID.Remove(pconst_grdItemInformation_ItemNatureID.Length - 1)]) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.ADHOC))
                    {
                        if (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[j][pconst_grdItemInformation_AdhocRate].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[j][pconst_grdItemInformation_AdhocRate]) == 0)
                        {
                            ajxmngr.Alert((Session["MM_TStockTransferNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyNine]["Description"].ToString());
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, j, pconst_grdItemInformation_AdhocRate, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }

                if (txtRefDocNumber.Text != "")
                {
                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_Delete]) == false)
                        {
                            if (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_TransferUnits.Remove(pconst_grdItemInformation_TransferUnits.Length - 1)]) == 0)
                            {
                                ajxmngr.Alert((Session["MM_TStockTransferNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_TransferUnits, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }



                            if (Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_ItemNatureID.Remove(pconst_grdItemInformation_ItemNatureID.Length - 1)]) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
                            {
                                if (Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_StockTypeIDComp.Remove(pconst_grdItemInformation_StockTypeIDComp.Length - 1)]) == 0)
                                {
                                    ajxmngr.Alert((Session["MM_TStockTransferNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_StockTypeIDComp, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                                //Convert.ToByte((sender as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular)

                                if (Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_StockSubTypeIDComp.Remove(pconst_grdItemInformation_StockSubTypeIDComp.Length - 1)]) == 0)
                                {
                                    ajxmngr.Alert((Session["MM_TStockTransferNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_StockSubTypeIDComp, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            }
                            if ((hdfShippingOUID.Value != "" || hdfShippingOUID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType) && (hdfShippingWHID.Value == "" || hdfShippingWHID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType))
                            {
                                if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_StorageLocationID.Remove(pconst_grdItemInformation_StorageLocationID.Length - 1)]) == 0)
                                {
                                    ajxmngr.Alert((Session["MM_TStockTransferNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight]["Description"].ToString());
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
                            if ((hdfShippingOUID.Value == "" || hdfShippingOUID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType) && (hdfShippingWHID.Value != "" || hdfShippingWHID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType))
                            {
                                if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_StorageSectionID.Remove(pconst_grdItemInformation_StorageSectionID.Length - 1)]) == 0)
                                {
                                    ajxmngr.Alert((Session["MM_TStockTransferNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyNine]["Description"].ToString());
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
                        }
                    }
                }
                if ((cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse))))
                {

                    if (BL_Common.Form_Common_Method.EntryDate_Validation_New(Session, ajxmngr, lblReversalDate, lblSTNDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtReversalDate.Text)), objLogin_Information.NullDate, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtSTNDate.Text))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReversalDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (BL_Common.Form_Common_Method.Check_Admin_MInformationLocking_For_Date(Convert.ToDateTime(txtReversalDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtReversalDate.Text))).Date, objLogin_Information.LoginReferenceID) == true)
                    {
                        ajxmngr.Alert(lblReversalDate.Text + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InformationLocking_Date_Clash]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReversalDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                if ((enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Save && cmbStatus.SelectedValue == Convert.ToString((byte)BL_Common.Common.Enum_Common_Status.Authorize)) || enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize || cmbStatus.SelectedValue == Convert.ToString((byte)BL_Common.Common.Enum_Common_Status.Reverse))
                {


                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                    int varReturnValue = 0;
                    varReturnValue = objWS_MaterialManagement.MM_TStockTransfereNote_SavingValidations(Convert.ToInt32(ViewState["StockTransferNoteID"]), Convert.ToInt32(ViewState["ReferenceID"]), objLogin_Information.LoginFinancialYearID,
                    Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value),
                    Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value),
                    Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue),
                    Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value), Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value), Convert.ToByte(hdfCurrencyID.Value),
                    Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtSTNDate.Text)), Convert.ToByte(cmbStatus.SelectedValue),
                    Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value),
                    Convert.ToInt32(hdfReceivingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOUID.Value),
                    Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value),
                    0);


                    switch (varReturnValue)
                    {


                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Receiving_OrganizationUnit:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Receiving_OrganizationUnit]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingOUCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Shipping_OrganizationUnit:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Shipping_OrganizationUnit]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShippingOUCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }

                        //case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Receiving_Warehouse:
                        //    {
                        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Receiving_Warehouse]["Description"].ToString());
                        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingWHCode);
                        //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //    }
                        //case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Shipping_Warehouse:
                        //    {
                        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Shipping_Warehouse]["Description"].ToString());
                        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShippingWHCode);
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

                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySix:
                            {
                                ajxmngr.Alert((Session["MM_TStockTransferNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySix]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumber);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySeven:
                            {
                                ajxmngr.Alert((Session["MM_TStockTransferNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySeven]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AutoPostingAccountType_StockInTransit:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AutoPostingAccountType_StockInTransit]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSTNnumber);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Warehouse_Company_Unmapped_Or_Locked:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Warehouse_Company_Unmapped_Or_Locked]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShippingWHCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                    }

                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_Delete]) == false)
                        {
                            varReturnValue = 0;
                            varReturnValue = (objWS_MaterialManagement.MM_TStockTransferNoteDetail_SavingValidations_Detail(objLogin_Information.LoginReferenceID, objLogin_Information.LoginFinancialYearID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value), Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value),
                                Convert.ToInt32((Session["MM_TStockTransferNote_Detail"] as DataSet).Tables[0].Rows[i]["ItemID"]),
                                Convert.ToInt32((Session["MM_TStockTransferNote_Detail"] as DataSet).Tables[0].Rows[i]["UOMID"]),
                                Convert.ToInt32((Session["MM_TStockTransferNote_Detail"] as DataSet).Tables[0].Rows[i]["StorageLocationID"]),
                                Convert.ToInt32((Session["MM_TStockTransferNote_Detail"] as DataSet).Tables[0].Rows[i]["StorageSectionID"]),
                                Convert.ToInt32((Session["MM_TStockTransferNote_Detail"] as DataSet).Tables[0].Rows[i]["StorageBinID"]), Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue), Convert.ToByte(hdfCurrencyID.Value), Convert.ToByte((Session["MM_TStockTransferNote_Detail"] as DataSet).Tables[0].Rows[i]["ItemNatureID"]), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtSTNDate.Text)), (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Stock_Account, 0, Convert.ToDecimal((Session["MM_TStockTransferNote_Detail"] as DataSet).Tables[0].Rows[i]["TransferUnits"]),
                                Convert.ToInt32((Session["MM_TStockTransferNote_Detail"] as DataSet).Tables[0].Rows[i]["RefDocDetailID"]),
                                Convert.ToInt32((Session["MM_TStockTransferNote_Detail"] as DataSet).Tables[0].Rows[i]["RefDocReferenceID"]),
                                0));
                            switch (varReturnValue)
                            {
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Item:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Item]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_ItemCode, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_UserRights_For_Item:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_UserRights_For_Item]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_ItemCode, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemLocked:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemLocked]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_ItemCode, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_OrgUnit:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_OrgUnit]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_ItemCode, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_Warehouse:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_Warehouse]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_ItemCode, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Unit_Of_Measure:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Unit_Of_Measure]["Description"].ToString());
                                        if (objLogin_Information.MultiLanguageSupported == true)
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_UOMCode, true);
                                        }
                                        else
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_UOMCode, true);

                                        }
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UOM_NotConvertible:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UOM_NotConvertible]["Description"].ToString());
                                        if (objLogin_Information.MultiLanguageSupported == true)
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_UOMCode, true);
                                        }
                                        else
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_UOMCode, true);

                                        }
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Account_For_Item:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Account_For_Item]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_ItemCode, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }

                                //case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Storage_Location:
                                //    {
                                //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Storage_Location]["Description"].ToString());
                                //        if (objLogin_Information.MultiLanguageSupported == true)
                                //        {
                                //            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_StorageLocationCode, true);
                                //        }
                                //        else
                                //        {
                                //            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_StorageLocation, true);
                                //        }

                                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                //    }
                                //case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Storage_Section:
                                //    {
                                //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Storage_Section]["Description"].ToString());
                                //        if (objLogin_Information.MultiLanguageSupported == true)
                                //        {
                                //            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_StorageSectionCode, true);
                                //        }
                                //        else
                                //        {
                                //            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_StorageSection, true);
                                //        }

                                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                //    }
                                //case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Storage_Bin:
                                //    {
                                //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Storage_Bin]["Description"].ToString());
                                //        if (objLogin_Information.MultiLanguageSupported == true)
                                //        {
                                //            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_StorageBinCode, true);
                                //        }
                                //        else
                                //        {
                                //            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_StorageBin, true);
                                //        }
                                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                //    }
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyEight:
                                    {
                                        ajxmngr.Alert((Session["MM_TStockTransferNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyEight]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_TransferUnits, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                            }

                            int varOutputRowCounter = 0;
                            objWS_Common = new WS_DentaSoft.WS_Common();
                            varReturnValue = objWS_Common.Saving_Validation_For_Allow_Negative_Stock(BL_Common.Common.Enum_GridType.EditDelete, BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote, (Session["MM_TStockTransferNote_Detail"] as DataSet).Tables[pconstDataSet_Table_LO_tstocktransfernotedetail], Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value), Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtSTNDate.Text)), out varOutputRowCounter);

                            switch (varReturnValue)
                            {
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NotAllow_NegativeStock:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NotAllow_NegativeStock]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_TransferUnits, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }

                            }

                        }
                    }

                }
            }

            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }
        #endregion

        #region Insert_Record

        private int Insert_Record(bool varFromAuthorized, out int varStockTransferNoteID, out int varStockTransferNoteReferenceID, out string varStockTransferNoteNumber)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            varStockTransferNoteID = 0;
            varStockTransferNoteReferenceID = 0;
            varStockTransferNoteNumber = "";
            int varError_Number = 0;
            try
            {

                //*** Screen wise changes for parameters
                varError_Number = objWS_MaterialManagement.MM_TStockTransferNote_Insert(Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfReceivingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOUID.Value), Convert.ToInt32(hdfReceivingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWHID.Value), Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value), Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value), Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue),
                    txtSTNnumber.Text.Trim(), Convert.ToDateTime(txtSTNDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtSTNDate.Text))),
                    txtReferenceEntryNumber.Text.Trim(), Convert.ToDateTime(txtEntryDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEntryDate.Text))), "",
                    objLogin_Information.NullDate,
                    Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue), Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value), Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value),
                    Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value),
                    txtRemark.Text.Trim(), "",
                    Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]), Convert.ToBoolean(varFromAuthorized), ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote)] as DataSet).Copy()), ((Session[BL_Common.Common.Const_MM_Common_StorageSectionWiseInfo + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_MM_Common_StorageSectionWiseInfo + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote)] as DataSet)),
                    (Session["MM_TStockTransferNote_Detail"] as DataSet), out varStockTransferNoteNumber, out varStockTransferNoteID, out varStockTransferNoteReferenceID);
                //$$$ If insert into database is sucessful
                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    ViewState["FromAuthorized"] = varFromAuthorized;
                    ViewState["StockTransferNoteTransactionNumber"] = varStockTransferNoteNumber;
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
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSTNnumber);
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

        #region Update_Into_DataSet

        protected bool Update_Into_DataSet()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = Session["MM_TStockTransferNote"] as DataSet;
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["StockTransferNoteID"] = ViewState["StockTransferNoteID"];
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["ReferenceID"] = ViewState["ReferenceID"];
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["Transactionnumber"] = txtSTNnumber.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["Transactiondate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtSTNDate.Text);

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["ShippingOrganizationUnitID"] = Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["ShippingOrganizationUnitCode"] = txtShippingOUCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["ShippingOrganizationUnit"] = txtShippingOUDescription.Text;

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["ReceivingOrganizationUnitID"] = Convert.ToInt32(hdfReceivingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOUID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["ReceivingOrganizationUnitCode"] = txtReceivingOUCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["ReceivingOrganizationUnit"] = txtReceivingOU.Text;


                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["ShippingWarehouseID"] = Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["ShippingWarehouseCode"] = txtShippingWHCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["ShippingWarehouse"] = txtShippingWHDescription.Text;

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["ReceivingWarehouseID"] = Convert.ToInt32(hdfReceivingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWHID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["ReceivingWarehouseCode"] = txtReceivingWHCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["ReceivingWarehouse"] = txtReceivingWHDescription.Text;

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["NumberingsystemID"] = cmbNumberingSystem.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["Numberingsystem"] = txtNumberingSystem.Text;
                //Set_Numbering_System_ViewState();

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"] = txtReferenceEntryNumber.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["EntryDate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEntryDate.Text);

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["StatusID"] = cmbStatus.SelectedValue;
                //Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["ReversalTransactionnumber"] = txtReversalNumber.Text;

                //(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["ReversalTransactiondate"]) = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtReversalDate.Text));

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["RefDocSoftwaresubcomponentID"] = Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["RefDocID"] = ViewState["RefDocID"];
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["RefDocReferenceID"] = ViewState["RefDocReferenceID"];
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["RefDocTransactionNumber"] = txtRefDocNumber.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["GroupTCDID"] = Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["GroupTCDCode"] = txtGroupTCDCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["GroupTCD"] = txtGroupTCDDescription.Text;

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemark.Text;
                //Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["ReversalRemark"] = txtReversalRemark.Text;

                Sql_MyDataSet.AcceptChanges();
                Session["MM_TStockTransferNote"] = Sql_MyDataSet;
            }
            catch
            {
                Sql_MyDataSet.RejectChanges();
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

        #region Update_Record

        private int Update_Record(bool varFromAuthorized)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            int varError_Number = 0;
            DataSet Sql_MyDataSet = new DataSet();
            Sql_MyDataSet = (Session["MM_TStockTransferNote"] as DataSet);
            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
            try
            {
                varError_Number = objWS_MaterialManagement.MM_TStockTransferNote_Update(Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                    Convert.ToInt32(ViewState["StockTransferNoteID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["StockTransferNoteID"]),
                    Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]),
                    Convert.ToInt32(hdfReceivingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOUID.Value),
                    Convert.ToInt32(hdfReceivingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWHID.Value),
                    Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value),
                    Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value), txtSTNnumber.Text.Trim(),
                    Convert.ToDateTime(txtSTNDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtSTNDate.Text))), txtReferenceEntryNumber.Text.Trim(),
                    Convert.ToDateTime(txtEntryDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEntryDate.Text))),
                    Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue),
                    Convert.ToInt32(ViewState["RefDocID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["RefDocID"]),
                    Convert.ToInt32(ViewState["RefDocReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["RefDocReferenceID"]),
                    Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value), txtRemark.Text.Trim(),
                    Convert.ToBoolean(ViewState["AutomaticNumberingType"]),
                    Convert.ToBoolean(ViewState["RecordToBeDeleted"]),
                    (Session["MM_TStockTransferNote_Detail"] as DataSet), (Session["MM_TStockTransferNote_Detail"] as DataSet), ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote)] as DataSet).Copy()),
                     varFromAuthorized);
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
                    if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSTNnumber);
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
            Sql_MyDataSet = (Session["MM_TRequest_DataSet"] as DataSet);
            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote), Convert.ToInt32(ViewState["StockTransferNoteID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled), 0, false, 0, null, null) == 0)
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

        #region Update_Record_Status

        protected void Update_Record_Status()
        {
            try
            {
                if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote, Convert.ToInt32(ViewState["StockTransferNoteID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["StockTransferNoteID"]), Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]), Convert.ToByte(cmbStatus.SelectedValue), 0, false, 0, null, null) == 0)
                {
                    Set_Operation_Button();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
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

        #region SetLoginOrganizationUnitDetail

        private void SetLoginOrganizationUnitDetail()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                txtShippingOUCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                txtShippingOUDescription.Text = objLogin_Information.LoginOrganizationUnit;
                hdfShippingOUID.Value = objLogin_Information.LoginOrganizationUnitID.ToString();
                txtShippingOUCode.ReadOnly = true;
                imgbtnShippingOUCode.Enabled = false;
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value), 0, 0, 0, true, true);
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Set_Numbering_System_ViewState();
                }
                else
                {
                    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShippingOUCode);
                }
            }
            else
            {
                txtShippingOUCode.Text = "";
                txtShippingOUDescription.Text = "";
                hdfShippingOUID.Value = "";
                txtShippingOUCode.ReadOnly = false;
                imgbtnShippingOUCode.Enabled = true;
            }
        }

        #endregion

        #region Delete_From_DataSet

        protected bool Delete_From_DataSet(DataSet Sql_MyDataSet)
        {
            bool varReturnVal = true;
            try
            {
                // Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                varReturnVal = false;
            }
            return varReturnVal;
        }

        #endregion

        #region GRID COMBO FILL

        protected void dsStockSubType_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            // BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsStockSubType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stocktype_stocksubtype_mapping, objLogin_Information.LoginLanguageID, Convert.ToByte(BL_Common.Common.Enum_StockTpe.Valueated_Stock), false, true);
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsStockSubType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_StockSubType, objLogin_Information.LoginLanguageID, false, true);
        }

        protected void dsStockType_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsStockType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stocktype, objLogin_Information.LoginLanguageID, false, true);
            // BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsStockType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stocktype);
        }

        protected void dsStockStatus_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsStockStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stockstatus);
        }

        protected void dsItemNature_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsItemNature, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_Itemtype);
        }


        #endregion

        #region Set_MultiLanguage_Attribute
        //protected void Set_MultiLanguage_Attribute()
        //{
        //    if (Convert.ToInt16(cmbStatus.SelectedValue) != 0)
        //    {
        //        if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse)))
        //        {
        //            btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote) + ",'" + ViewState["RefDocID"].ToString() + "',0,0,true, '" + Convert.ToByte(BL_Common.Common.Enum_SoftwareSubComponent_Functions.Stock_Transfere_Reversal) + "')");//SundryReceipt_cREDITReversalRemark
        //            btnLanguage_Top.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote) + ",'" + ViewState["RefDocID"].ToString() + "',0,0,true, '" + Convert.ToByte(BL_Common.Common.Enum_SoftwareSubComponent_Functions.Stock_Transfere_Reversal) + "')");
        //        }
        //        else
        //        {
        //            btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote) + ",'" + ViewState["StockTransferNoteID"].ToString() + "','" + ViewState["ReferenceID"] + "',0,true,0)");
        //            btnLanguage_Top.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote) + ",'" + ViewState["StockTransferNoteID"].ToString() + "','" + ViewState["ReferenceID"] + "',0,true,0)");

        //        }
        //    }
        //    else
        //    {
        //        btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote) + ",'" + ViewState["StockTransferNoteID"].ToString() + "','" + ViewState["ReferenceID"] + "',0,true,0)");
        //        btnLanguage_Top.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote) + ",'" + ViewState["StockTransferNoteID"].ToString() + "','" + ViewState["ReferenceID"] + "',0,true,0)");

        //        //btnLanguage_Top.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote) + ",'" + ViewState["RefDocID"].ToString() + "',0,0,true,0)");
        //    }

        //}

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;

            byte varSituationID = (byte)BL_Common.Common.Enum_SituationID.None;
            if (Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.Reverse)
            {
                varSituationID = (byte)BL_Common.Common.Enum_SituationID.One;
            }

            ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Material_Management) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote) + ",'" + ViewState["StockTransferNoteID"].ToString() + "','" + ViewState["ReferenceID"].ToString() + "',0,true,"+ varSituationID +")", true);
        }



        #endregion

        #region Combo SelectedIndex

        protected void cmbRefDocType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if ((Convert.ToBoolean(ViewState["ProperReference_GetDetail"]) == true) && (Session["MM_TStockTransferNote_Detail"] as DataSet).Tables[0].Rows.Count > 0)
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

        protected void cmbNumberingSystem_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
            if (cmbNumberingSystem.SelectedValue != "")
            {
                Set_Numbering_System_ViewState();
            }
        }

        protected void cmbStatus_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            Reversal_Information_Related();
            btnLanguage_Top.Attributes.Remove("onclick");
            btnLanguage.Attributes.Remove("onclick");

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

        protected void cmbItemNature_SelectedIndexChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;

            if ((sender as RadComboBox).SelectedValue != "" && (sender as RadComboBox).SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                if (Convert.ToByte((sender as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
                {
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName = pconst_grdItemInformation_ItemIDComp;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = pconst_grdItemInformation_Item;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName = pconst_grdItemInformation_Item1;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName = pconst_grdItemInformation_StockStatusIDComp;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockSubTypeID].UniqueName = pconst_grdItemInformation_StockSubTypeIDComp;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockTypeID].UniqueName = pconst_grdItemInformation_StockTypeIDComp;

                    (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = false;
                    (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).ReadOnly = true;
                    (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_Item1].Controls[0] as TextBox).ReadOnly = true;
                    (varGridEditableItem[pconst_grdItemInformation_AdhocRate].Controls[0] as RadNumericTextBox).ReadOnly = true;
                    (varGridEditableItem[pconst_grdItemInformation_AdhocRate].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_Item1].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                    (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    (varGridEditableItem[pconst_grdItemInformation_Item1].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                    (varGridEditableItem[pconst_grdItemInformation_StockTypeIDComp].Controls[0] as RadComboBox).Enabled = true;
                    (varGridEditableItem[pconst_grdItemInformation_StockSubTypeIDComp].Controls[0] as RadComboBox).Enabled = true;
                    (varGridEditableItem[pconst_grdItemInformation_StockStatusIDComp].Controls[0] as RadComboBox).Enabled = true;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox));

                    if ((varGridEditableItem[pconst_grdItemInformation_StockSubTypeIDComp].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || (varGridEditableItem[pconst_grdItemInformation_StockSubTypeIDComp].Controls[0] as RadComboBox).SelectedValue == "")
                    {
                        (varGridEditableItem[pconst_grdItemInformation_StockSubTypeIDComp].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stocktype_stocksubtype_mapping);
                    }
                    if ((varGridEditableItem[pconst_grdItemInformation_StockStatusIDComp].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || (varGridEditableItem[pconst_grdItemInformation_StockStatusIDComp].Controls[0] as RadComboBox).SelectedValue == "")
                    {
                        (varGridEditableItem[pconst_grdItemInformation_StockStatusIDComp].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stockstatus);
                    }
                    if ((varGridEditableItem[pconst_grdItemInformation_StockTypeIDComp].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || (varGridEditableItem[pconst_grdItemInformation_StockTypeIDComp].Controls[0] as RadComboBox).SelectedValue == "")
                    {
                        (varGridEditableItem[pconst_grdItemInformation_StockTypeIDComp].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stocktype);
                    }
                }
                else
                {
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName = pconst_grdItemInformation_ItemID;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName = pconst_grdItemInformation_StockStatusID;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockSubTypeID].UniqueName = pconst_grdItemInformation_StockSubTypeID;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockTypeID].UniqueName = pconst_grdItemInformation_StockTypeID;

                    (varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = "";

                    (varGridEditableItem[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    (varGridEditableItem[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    (varGridEditableItem[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                    (varGridEditableItem[pconst_grdItemInformation_AdhocRate].Controls[0] as RadNumericTextBox).ReadOnly = false;
                    (varGridEditableItem[pconst_grdItemInformation_AdhocRate].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_AdhocRate].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.Solid;

                    (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = true;
                    (varGridEditableItem[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).Enabled = false;
                    (varGridEditableItem[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).Enabled = false;
                    (varGridEditableItem[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).Enabled = false;
                    (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                    {//Arabic
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = pconst_grdItemInformation_Item;
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName = pconst_grdItemInformation_Item1Comp;


                        (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[pconst_grdItemInformation_Item1Comp].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).ReadOnly = false;
                        (varGridEditableItem[pconst_grdItemInformation_Item1Comp].Controls[0] as TextBox).ReadOnly = false;
                        (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                        (varGridEditableItem[pconst_grdItemInformation_Item1Comp].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox));
                    }
                    else
                    {
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = pconst_grdItemInformation_ItemComp;
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName = pconst_grdItemInformation_Item1;

                        (varGridEditableItem[pconst_grdItemInformation_ItemComp].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[pconst_grdItemInformation_Item1].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[pconst_grdItemInformation_ItemComp].Controls[0] as TextBox).ReadOnly = false;
                        (varGridEditableItem[pconst_grdItemInformation_Item1].Controls[0] as TextBox).ReadOnly = false;
                        (varGridEditableItem[pconst_grdItemInformation_ItemComp].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                        (varGridEditableItem[pconst_grdItemInformation_Item1].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ItemComp].Controls[0] as TextBox));
                    }

                }
            }
            else
            {
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName = pconst_grdItemInformation_ItemID;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = pconst_grdItemInformation_Item;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName = pconst_grdItemInformation_Item1;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName = pconst_grdItemInformation_StockStatusID;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockSubTypeID].UniqueName = pconst_grdItemInformation_StockSubTypeID;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockTypeID].UniqueName = pconst_grdItemInformation_StockTypeID;

                (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = true;
                (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).ReadOnly = true;
                (varGridEditableItem[pconst_grdItemInformation_Item1].Controls[0] as TextBox).ReadOnly = true;
                (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (varGridEditableItem[pconst_grdItemInformation_Item1].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_Item1].Controls[0] as TextBox).Text = "";

                (varGridEditableItem[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).SelectedValue = "";
                (varGridEditableItem[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue = "";
                (varGridEditableItem[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue = "";
                (varGridEditableItem[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).Enabled = false;
                (varGridEditableItem[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).Enabled = false;
                (varGridEditableItem[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).Enabled = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox));
            }
        }

        protected void cmbStockType_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;
            BL_Common.Grid_Common_Function.Set_StockSubType(varGridEditableItem, Convert.ToByte((varGridEditableItem[pconst_grdItemInformation_StockTypeIDComp].Controls[0] as RadComboBox).SelectedValue), pconst_grdItemInformation_StockSubTypeIDComp);
            (varGridEditableItem[pconst_grdItemInformation_StockSubTypeIDComp].Controls[0] as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, varGridEditableItem[pconst_grdItemInformation_StockSubTypeIDComp].Controls[0] as RadComboBox);
        }

        #endregion

        #region image button



        protected void imgbtnSTNnumber_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, Convert.ToInt16(Request.QueryString["SSCID"]), txtSTNnumber.Text.Trim(), false, true, txtSTNnumber.ID, out My_DataRow,
                Convert.ToInt16(Request.QueryString["SSCID"]), objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginWarehouseID, 0, objLogin_Information.LoginReferenceID, 0, txtSTNnumber.Text, Convert.ToByte(BL_Common.Common.Enum_SituationID.One));

            if (My_DataRow["TransactionNumber"].ToString() != "")
            {
                ViewState["StockTransferNoteID"] = My_DataRow["ID"].ToString();
                txtSTNnumber.Text = My_DataRow["TransactionNumber"].ToString();
                ViewState["ReferenceID"] = My_DataRow["ReferenceID"].ToString();
                txtSTNDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(My_DataRow["Transactiondate"]).ToShortDateString());
                ViewState["Search_From_TextChange"] = true;
                btnSearch_Click(sender, e);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceEntryNumber);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSTNnumber);
            }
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
        protected void imgCompany_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCompanycode_TextChanged(sender, e);
        }

        protected void imgbtnGroupTCD_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtGroupTCDCode_TextChanged(sender, e);
        }

        protected void imgbtnReferenceDocNo_click(object sender, EventArgs e)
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

        #region Text Change

        protected void txtItem_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            int OUID = 0, WHID = 0;
            WHID = Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value);
            OUID = Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value);

            System.Text.StringBuilder strModalWin = new System.Text.StringBuilder();
            if (WHID != 0)
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Twelve, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value), Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value), 0, 0, 0, 0, (sender as TextBox).Text.Trim(), false, false, 0, 0, 0, BL_Common.Common.Enum_SituationID.Twelve);
            }
            else
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Seven, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value), Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value), 0, 0, 0, 0, (sender as TextBox).Text.Trim(), false, false, 0, 0, 0, BL_Common.Common.Enum_SituationID.Seven);
            }
            (varGridEditableItem[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_UOMIDComp].Controls[0] as RadNumericTextBox).Text = My_DataRow["BaseUOMID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).Text = My_DataRow["BaseUOMCode"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_UOM].Controls[0] as TextBox).Text = My_DataRow["BaseUOM"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["DecimalAllowed"].ToString() == "" ? false.ToString() : My_DataRow["DecimalAllowed"].ToString());

            ViewState["SearchComponentButtonClicked"] = false;
            hdfSearchComponent.Value = "";

            BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, varGridEditableItem, (varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_TransferUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);

            if (((varGridEditableItem[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text) != "" && (varGridEditableItem[pconst_grdItemInformation_UOMIDComp].Controls[0] as RadNumericTextBox).Text != "")
            {
                if (Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value) != 0)
                {
                    if (Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text) == 0)
                    {
                        //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Eight, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, (sender as TextBox).Text.ToString(), false, true, HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value), 0, 0, Convert.ToByte((varGridEditableItem[pconst_grdItemInformation_StockStatusIDComp].Controls[0] as RadComboBox).SelectedValue), Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text), (sender as TextBox).Text.Trim(), false, false, 0, 0, 0, BL_Common.Common.Enum_SituationID.Eight);
                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Eight, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem_Configuration, (sender as TextBox).Text.ToString(), false, true, HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem_Configuration, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote_OU, Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value), 0, Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_StockStatusIDComp].Controls[0] as RadComboBox).SelectedValue), Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text), BL_Common.Common.Enum_SituationID.Eight);
                        (varGridEditableItem[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text = My_DataRow["PreferedStorageLocationID"].ToString();
                        (varGridEditableItem[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox).Text = My_DataRow["PreferedStorageLocationCode"].ToString();
                        (varGridEditableItem[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox).Text = My_DataRow["PreferedStorageLocation"].ToString();
                    }
                }

                if (Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value) != 0)
                {
                    if (hdfStockIsManagedInSubDivision.Value == "" ? false : Convert.ToBoolean(hdfStockIsManagedInSubDivision.Value) == true)
                    {
                        if (Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_StorageSectionID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_StorageSectionID].Controls[0] as RadNumericTextBox).Text) == 0)
                        {

                            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Eight, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, (sender as TextBox).Text.ToString(), false, true, HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value), 0, 0, 0, Convert.ToByte((varGridEditableItem[pconst_grdItemInformation_StockStatusIDComp].Controls[0] as RadComboBox).SelectedValue), Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text), (sender as TextBox).Text.Trim(), false, false, 0, 0, 0, BL_Common.Common.Enum_SituationID.Eight);
                            (varGridEditableItem[pconst_grdItemInformation_StorageSectionID].Controls[0] as RadNumericTextBox).Text = My_DataRow["StorageSectionID"].ToString();
                            (varGridEditableItem[pconst_grdItemInformation_StorageSectionCode].Controls[0] as TextBox).Text = My_DataRow["StorageSectionCode"].ToString();
                            (varGridEditableItem[pconst_grdItemInformation_StorageSection].Controls[0] as TextBox).Text = My_DataRow["StorageSection"].ToString();
                            (varGridEditableItem[pconst_grdItemInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text = My_DataRow["StorageBinID"].ToString();
                            (varGridEditableItem[pconst_grdItemInformation_StorageBinCode].Controls[0] as TextBox).Text = My_DataRow["StorageBinCode"].ToString();
                            (varGridEditableItem[pconst_grdItemInformation_StorageBin].Controls[0] as TextBox).Text = My_DataRow["StorageBin"].ToString();
                        }
                    }
                }

                if (Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_TransferUnits].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (varGridEditableItem[pconst_grdItemInformation_TransferUnits].Controls[0] as TextBox).Text)) == 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_TransferUnits].Controls[0] as TextBox));
                }
                else
                {
                    if (Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value) != 0)
                    {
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

                    if (Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value) != 0)
                    {
                        if (Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text) != 0)
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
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
                BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session,grdItemInformation, (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemCode].UniqueName].Controls[0] as TextBox).Text, (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).Text);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
            }
        }

        protected void txtUOM_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_UOMCode.ToString()), out My_DataRow);
            (varGridEditableItem[pconst_grdItemInformation_UOMIDComp].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_UOM].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["DecimalAllowed"].ToString() == "" ? false.ToString() : My_DataRow["DecimalAllowed"].ToString());

            BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, varGridEditableItem, (varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_TransferUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);

            if ((varGridEditableItem[pconst_grdItemInformation_UOMIDComp].Controls[0] as RadNumericTextBox).Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, objLogin_Information.MultiLanguageSupported == true ? (varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox) : (varGridEditableItem[pconst_grdItemInformation_UOM].Controls[0] as TextBox));
            }
            else
            {
                if (Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_TransferUnits].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (varGridEditableItem[pconst_grdItemInformation_TransferUnits].Controls[0] as TextBox).Text)) == 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_TransferUnits].Controls[0] as TextBox));
                }
                else
                {
                    if (Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value) != 0)
                    {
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

                    if (Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value) != 0)
                    {
                        if (Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text) != 0)
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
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
            }
            ViewState["ImageButtonClicked"] = false;
            hdfSearchComponent.Value = "";
        }

        protected void txtRefDocNumber_TextChanged(object sender, EventArgs e)
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (grdItemInformation.Items.Count != 0)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_RefDocNo"] = true;
                return;
            }
            if ((cmbRefDocType.SelectedValue == "") || (cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType))
            {
                ajxmngr.Alert((Session["MM_TStockTransferNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
            }
            else if (cmbRefDocType.SelectedValue != "" && cmbRefDocType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                DataRow My_DataRow = null;
                if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferOrder_Main))
                {
                    //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferOrder_Main, txtRefDocNumber.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNumber.ID, out My_DataRow,
                      //  (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferOrder_Main, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value), Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value), 0, objLogin_Information.LoginReferenceID, BL_Common.Common.Enum_Common_Status.Authorize, txtRefDocNumber.Text.Trim(), BL_Common.Common.Enum_SituationID.None);
                    if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote_OU))
                    {
                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferOrder_OrganizationUnit, txtRefDocNumber.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNumber.ID, out My_DataRow,
                       (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferOrder_OrganizationUnit, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value), Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value), 0, objLogin_Information.LoginReferenceID, BL_Common.Common.Enum_Common_Status.Authorize, txtRefDocNumber.Text.Trim(), BL_Common.Common.Enum_SituationID.None);
                    }
                    else if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote_Warehouse))
                    {
                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferOrder_WareHouse, txtRefDocNumber.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNumber.ID, out My_DataRow,
                       (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferOrder_WareHouse, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value), Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value), 0, objLogin_Information.LoginReferenceID, BL_Common.Common.Enum_Common_Status.Authorize, txtRefDocNumber.Text.Trim(), BL_Common.Common.Enum_SituationID.None);
                    }

                }
                else if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_Main))
                {
                    if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote_OU))
                    {
                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_OrganizationUnit, txtRefDocNumber.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNumber.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_OrganizationUnit, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value), Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value), 0, objLogin_Information.LoginReferenceID, (byte)BL_Common.Common.Enum_Common_Status.Authorize, txtRefDocNumber.Text.Trim(), Convert.ToByte(BL_Common.Common.Enum_SituationID.Three));
                    }
                    else if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote_Warehouse))
                    {
                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_WareHouse, txtRefDocNumber.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNumber.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_WareHouse, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value), Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value), 0, objLogin_Information.LoginReferenceID, (byte)BL_Common.Common.Enum_Common_Status.Authorize, txtRefDocNumber.Text.Trim(), Convert.ToByte(BL_Common.Common.Enum_SituationID.Three));
                    }
                }
                else if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit))
                {
                    if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote_OU))
                    {
                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit_OU, txtRefDocNumber.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNumber.ID, out My_DataRow,
                        Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value), Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value), (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit, 0,0, BL_Common.Common.Enum_Common_Status.Authorize, txtRefDocNumber.Text.Trim(), BL_Common.Common.Enum_SituationID.None);
                    }
                    else if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote_Warehouse))
                    {
                     Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_TItemLossInTransit, txtRefDocNumber.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNumber.ID, out My_DataRow,
                     Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value), Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value), (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit, 0,0, BL_Common.Common.Enum_Common_Status.Authorize, txtRefDocNumber.Text.Trim(), BL_Common.Common.Enum_SituationID.None);
                    }
                    // Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit, txtRefDocNumber.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNumber.ID, out My_DataRow,
                   //Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value), Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value), (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit, 0, BL_Common.Common.Enum_Common_Status.Authorize, txtRefDocNumber.Text.Trim(), BL_Common.Common.Enum_SituationID.None);
                }
                ViewState["ImageButtonClicked"] = false;
                txtRefDocNumber.Text = My_DataRow["TransactionNumber"].ToString();
                hdfRefDocID.Value = My_DataRow["ID"].ToString();
                hdfRefDocReferenceID.Value = My_DataRow["ReferenceID"].ToString();
                if ((My_DataRow["TransactionDate"]).ToString() == "" || Convert.ToDateTime(My_DataRow["TransactionDate"]) == objLogin_Information.NullDate)
                {
                    txtRefDocDate.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumber);
                }
                else
                {
                    txtRefDocDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(My_DataRow["TransactionDate"]).ToShortDateString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }

                ViewState["RefDocID"] = hdfRefDocID.Value;
                ViewState["RefDocumentNo"] = txtRefDocNumber.Text;
                ViewState["ImageButtonClicked"] = false;
                //Set_ShippingControls();
            }
            else
            {
                txtRefDocNumber.Text = "";
                hdfRefDocID.Value = "";
                hdfRefDocReferenceID.Value = "";
                txtRefDocDate.Text = "";
                ajxmngr.Alert((Session["MM_TStockTransferNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven]["Description"].ToString());
                Set_Grid_Value_From_DataSet(0, true, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
            }


        }
        private void Get_RefDocRelatedData()
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if ((Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_Main)) && (Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value) != 0) || (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferOrder_Main)) && (Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value) != 0))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue), txtRefDocNumber.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNumber.ID, out My_DataRow, Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue), 0, 0, 0, Convert.ToInt32(hdfRefDocID.Value), Convert.ToInt32(hdfRefDocReferenceID.Value), 0, txtRefDocNumber.Text.Trim(), BL_Common.Common.Enum_SituationID.Two);
                ViewState["Set_Readonly_Columns_RefDoc"] = true;

                if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_Main))
                {
                    if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User))
                    {
                        if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == false)
                        {
                            if (Convert.ToInt16(Request.QueryString["SSCID"]) == (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote_OU)
                            {
                                hdfShippingOUID.Value = My_DataRow["ShippingOrganizationUnitID"].ToString();
                                txtShippingOUCode.Text = My_DataRow["ShippingOrganizationUnitCode"].ToString();
                                txtShippingOUDescription.Text = My_DataRow["ShippingOrganizationUnit"].ToString();
                            }
                            //hdfShippingOUCalendarStartingDate.Value = My_DataRow["ShippingOUCalendarStartingDate"].ToString();

                            if (Convert.ToInt16(Request.QueryString["SSCID"]) == (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote_Warehouse)
                            {
                                hdfShippingWHID.Value = My_DataRow["ShippingWarehouseID"].ToString();
                                txtShippingWHCode.Text = My_DataRow["ShippingWarehouseCode"].ToString();
                                txtShippingWHDescription.Text = My_DataRow["ShippingWarehouse"].ToString();
                            }
                        }
                        //hdfShippingWHCalendarStartingDate.Value = My_DataRow["ShippingWHCalendarStartingDate"].ToString();
                    }
                    hdfReceivingOUID.Value = My_DataRow["RequestingOrganizationUnitID"].ToString();
                    txtReceivingOUCode.Text = My_DataRow["RequestingOrganizationUnitCode"].ToString();
                    txtReceivingOU.Text = My_DataRow["RequestingOrganizationUnit"].ToString();

                    hdfReceivingWHID.Value = My_DataRow["RequestingWarehouseID"].ToString();
                    txtReceivingWHCode.Text = My_DataRow["RequestingWarehouseCode"].ToString();
                    txtReceivingWHDescription.Text = My_DataRow["RequestingWarehouse"].ToString();

                    ViewState["Remember_shpOU"] = My_DataRow["ShippingOrganizationUnitCode"].ToString();
                    ViewState["Remember_shpWH"] = My_DataRow["ShippingWarehouseCode"].ToString();
                }
                else
                {
                    if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User))
                    {
                        if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == false)
                        {
                            if (Convert.ToInt16(Request.QueryString["SSCID"]) == (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote_OU)
                            {
                                if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == false)
                                {
                                    hdfShippingOUID.Value = My_DataRow["OrderingOrganizationUnitID"].ToString();
                                    txtShippingOUCode.Text = My_DataRow["OrderingOrganizationUnitCode"].ToString();
                                    txtShippingOUDescription.Text = My_DataRow["OrderingOrganizationUnit"].ToString();
                                }

                            }
                            if (Convert.ToInt16(Request.QueryString["SSCID"]) == (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote_Warehouse)
                            {
                                if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == false)
                                {
                                    hdfShippingWHID.Value = My_DataRow["OrderingWarehouseID"].ToString();
                                    txtShippingWHCode.Text = My_DataRow["OrderingWarehouseCode"].ToString();
                                    txtShippingWHDescription.Text = My_DataRow["OrderingWarehouse"].ToString();
                                }
                            }
                        }
                    }


                    hdfReceivingWHID.Value = My_DataRow["ShippingWarehouseID"].ToString();
                    txtReceivingWHCode.Text = My_DataRow["ShippingWarehouseCode"].ToString();
                    txtReceivingWHDescription.Text = My_DataRow["ShippingWarehouseCode"].ToString();





                    hdfReceivingOUID.Value = My_DataRow["ShippingOrganizationUnitID"].ToString();
                    txtReceivingOUCode.Text = My_DataRow["ShippingOrganizationUnitCode"].ToString();
                    txtReceivingOU.Text = My_DataRow["ShippingOrganizationUnit"].ToString();


                }
                if (Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value) != 0)
                    lblShippingOUCode.Font.Bold = true;
                else
                    lblShippingOUCode.Font.Bold = false;
                if (Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value) != 0)
                    lblShippingWHCode.Font.Bold = true;
                else
                    lblShippingWHCode.Font.Bold = false;
                if (Convert.ToInt32(hdfReceivingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOUID.Value) != 0)
                    lblReceivingOUCode.Font.Bold = true;
                else
                    lblReceivingOUCode.Font.Bold = false;
                if (Convert.ToInt32(hdfReceivingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWHID.Value) != 0)
                    lblReceivingWHCode.Font.Bold = true;
                else
                    lblReceivingWHCode.Font.Bold = false;
            }
            else if ((Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit)) && (Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value) != 0))
            {
                //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue), txtRefDocNumber.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNumber.ID, out My_DataRow,
                //Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue), 0, 0, 0, Convert.ToInt32(hdfRefDocID.Value), Convert.ToInt32(hdfRefDocReferenceID.Value), 0, txtRefDocNumber.Text.Trim(), BL_Common.Common.Enum_SituationID.Two);
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue), txtRefDocNumber.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNumber.ID, out My_DataRow,
                     0, 0, 0, Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue), Convert.ToInt32(hdfRefDocID.Value), Convert.ToInt32(hdfRefDocReferenceID.Value), BL_Common.Common.Enum_Common_Status.Authorize, txtRefDocNumber.Text.Trim(), BL_Common.Common.Enum_SituationID.Two);
                
                if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User))
                {
                    if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == false)
                    {
                        if (Convert.ToInt16(Request.QueryString["SSCID"]) == (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote_OU)
                        {
                            if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == false)
                            {
                                hdfShippingOUID.Value = My_DataRow["OrganizationUnitID"].ToString();
                                txtShippingOUCode.Text = My_DataRow["OrganizationUnitCode"].ToString();
                                txtShippingOUDescription.Text = My_DataRow["OrganizationUnit"].ToString();
                            }

                        }
                        if (Convert.ToInt16(Request.QueryString["SSCID"]) == (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote_Warehouse)
                        {
                            if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == false)
                            {
                                hdfShippingWHID.Value = My_DataRow["WarehouseID"].ToString();
                                txtShippingWHCode.Text = My_DataRow["WarehouseCode"].ToString();
                                txtShippingWHDescription.Text = My_DataRow["Warehouse"].ToString();
                            }
                        }
                    }
                }
                hdfReceivingOUID.Value = "";
                txtReceivingOUCode.Text = "";
                txtReceivingOU.Text = "";

                hdfReceivingWHID.Value = "";
                txtReceivingWHCode.Text = "";
                txtReceivingWHDescription.Text = "";

                ViewState["Remember_shpOU"] = "";
                ViewState["Remember_shpWH"] = "";
                lblShippingOUCode.Font.Bold = false;
                lblShippingWHCode.Font.Bold = false;
                lblReceivingOUCode.Font.Bold = false;
                lblReceivingWHCode.Font.Bold = false;
            }
            //if ((Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit)) && (Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value) != 0))
            //{


            //}
            Set_RefDocRelatedControls();
        }
        private void Set_RefDocRelatedControls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_Main) || Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferOrder_Main))
            {
                if (txtShippingOUCode.Text == "" && txtShippingWHCode.Text == "")
                {
                    if (Convert.ToInt16(Request.QueryString["SSCID"]) == (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote_OU)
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
                //txtRefDocNumber.ReadOnly = true;
                //btnGetDetail.Enabled = false;
            }
            else
            {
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
                    }
                    else if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Warehouse_User))
                    {
                        if (Convert.ToInt16(Request.QueryString["SSCID"]) == (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote_OU)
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
                        if (Convert.ToInt16(Request.QueryString["SSCID"]) == (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote_OU)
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
        private void ReferenceDocType_Change()
        {
            if (cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbRefDocType.SelectedValue == "")
            {
                txtRefDocDate.Text = "";
                txtRefDocNumber.Text = "";
                hdfRefDocID.Value = "";
                hdfRefDocReferenceID.Value = "";
                txtRefDocNumber.ReadOnly = true;
                imgbtnReferenceDocNo.Enabled = false;
                lblReferenceDocNo.Font.Bold = false;
                rqfvRefDocNumber.Enabled = false;

                txtRefDocNumber.Attributes.Remove("Onkeydown");
            }
            else
            {
                txtRefDocNumber.ReadOnly = false;
                imgbtnReferenceDocNo.Enabled = true;
                lblReferenceDocNo.Font.Bold = true;
                rqfvRefDocNumber.Enabled = true;

                if ((BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt32(Request.QueryString["SSCID"]) == BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote_OU)
                {
                    if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferOrder_Main))
                    {
                       
                        BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferOrder_OrganizationUnit, txtRefDocNumber, txtRefDocNumber.ID, imgbtnReferenceDocNo.ID, "", 0, "");
                    }
                    else if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_Main))
                    {
                        BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_OrganizationUnit, txtRefDocNumber, txtRefDocNumber.ID, imgbtnReferenceDocNo.ID, "", 0, "");
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit_OU, txtRefDocNumber, txtRefDocNumber.ID, imgbtnReferenceDocNo.ID, "", 0, "");
                    }
                }
                else if ((BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt32(Request.QueryString["SSCID"]) == BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote_Warehouse)
                {
                    if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferOrder_Main))
                    {
                        BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferOrder_WareHouse, txtRefDocNumber, txtRefDocNumber.ID, imgbtnReferenceDocNo.ID, "", 0, "");
                    }


                    else if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_Main))
                    {
                        BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_WareHouse, txtRefDocNumber, txtRefDocNumber.ID, imgbtnReferenceDocNo.ID, "", 0, "");

                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_TItemLossInTransit, txtRefDocNumber, txtRefDocNumber.ID, imgbtnReferenceDocNo.ID, "", 0, "");

                    }
                }
            }
        }

        protected void txtRecord_Top_TextChanged(object sender, EventArgs e)
        {
            txtRecord.Text = txtRecord_Top.Text;
        }

        protected void txtRecord_TextChanged(object sender, EventArgs e)
        {
            txtRecord_Top.Text = txtRecord.Text;
        }

        protected void txtGroupTCDCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtGroupTCDCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtGroupTCDCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfGroupTCDID.Value = My_DataRow["ID"].ToString();
            txtGroupTCDCode.Text = My_DataRow["Code"].ToString();
            txtGroupTCDDescription.Text = My_DataRow["Description"].ToString();
            if (txtGroupTCDCode.Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShippingOUCode);
            }
            else
            {

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCDCode);
            }
        }

        #region shipings

        protected void txtReceivingWHCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, txtReceivingWHCode.Text.Trim(), false, (bool)ViewState["ImageButtonClicked"], txtReceivingWHCode.ID, out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, txtReceivingWHCode.Text.Trim(), Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value), false, true, false, true, BL_Common.Common.Enum_SituationID.Three);
            ViewState["ImageButtonClicked"] = false;
            hdfReceivingWHID.Value = My_DataRow["ID"].ToString();
            txtReceivingWHCode.Text = My_DataRow["Code"].ToString();
            txtReceivingWHDescription.Text = My_DataRow["Description"].ToString();

            if (Convert.ToInt32(hdfReceivingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWHID.Value) == 0)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingWHCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
            }

            Set_Focus_To_Next_Control(sender as Control);
            Set_ReceivingControls();
        }

        protected void txtReceivingOUCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow;
           // Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtReceivingOUCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtReceivingOUCode.ID, out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, txtReceivingOUCode.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.Two);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtReceivingOUCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtReceivingOUCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtReceivingOUCode.Text.Trim());
           
            ViewState["ImageButtonClicked"] = false;
            hdfReceivingOUID.Value = My_DataRow["ID"].ToString();
            txtReceivingOUCode.Text = My_DataRow["Code"].ToString();
            txtReceivingOU.Text = My_DataRow["Description"].ToString();

            if (Convert.ToInt32(hdfReceivingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOUID.Value) == 0)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingOUCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
            }

            Set_Focus_To_Next_Control(sender as Control);
            Set_ReceivingControls();
        }

        protected void txtShippingOUCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (grdItemInformation.Items.Count != 0 && txtRefDocNumber.Text == "")
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_ShpOU"] = true;
                return;
            }
            DataRow My_DataRow;
           // Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtShippingOUCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtShippingOUCode.ID, out My_DataRow, (hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, txtShippingOUCode.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtShippingOUCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtShippingOUCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtShippingOUCode.Text.Trim());
           
            ViewState["ImageButtonClicked"] = false;
            hdfShippingOUID.Value = My_DataRow["ID"].ToString();
            txtShippingOUCode.Text = My_DataRow["Code"].ToString();
            txtShippingOUDescription.Text = My_DataRow["Description"].ToString();

            if (Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value) == 0)
            {
                cmbNumberingSystem.Items.Clear();
                txtNumberingSystem.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr,txtShippingOUCode);
            }
            else
            {

                cmbNumberingSystem.Items.Clear();
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote_OU, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value), 0, 0, 0, true, true);
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                    Set_Numbering_System_ViewState();
                    Set_Focus_To_Next_Control(sender as Control);
                }
                else
                {
                    cmbNumberingSystem.Items.Clear();
                    txtNumberingSystem.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr,cmbNumberingSystem);
                }

                if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote_OU), (Session["MM_TStockTransferNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Set_Operation_Button();
                }
            }

            Set_ShippingControls();
            ViewState["Remember_ShpOUID"] = hdfShippingOUID.Value;
            ViewState["Remember_ShpOUCode"] = txtShippingOUCode.Text;
            ViewState["Remember_ShpOU"] = txtShippingOUDescription.Text;

        }

        protected void txtShippingWHCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (grdItemInformation.Items.Count != 0 && txtRefDocNumber.Text == "")
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_ShpWH"] = true;
                return;
            }
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, txtShippingWHCode.Text.Trim(), false, (bool)ViewState["ImageButtonClicked"], txtShippingWHCode.ID, out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, txtShippingWHCode.Text.Trim(), Convert.ToInt32(hdfReceivingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWHID.Value), false, true, false, true, BL_Common.Common.Enum_SituationID.None);
            ViewState["ImageButtonClicked"] = false;
            hdfShippingWHID.Value = My_DataRow["ID"].ToString();
            txtShippingWHCode.Text = My_DataRow["Code"].ToString();
            txtShippingWHDescription.Text = My_DataRow["Description"].ToString();
            hdfStockIsManagedInSubDivision.Value = My_DataRow["StockIsManagedInSubDivison"].ToString();
            ViewState["StockIsManagedInSubDivision"] = hdfStockIsManagedInSubDivision.Value;

            if (Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value) == 0)
            {
                cmbNumberingSystem.Items.Clear();
                txtNumberingSystem.Text = "";
                rqfvShippingOUCode.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr,txtShippingWHCode);
            }
            else
            {
                rqfvShippingOUCode.Enabled = false;
                cmbNumberingSystem.Items.Clear();
               // BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote_Warehouse, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, 0, 0, Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value), 0, true, true);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote_Warehouse, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value), 0, true, true);
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                    Set_Numbering_System_ViewState();
                    Set_Focus_To_Next_Control(sender as Control);
                }
                else
                {
                    cmbNumberingSystem.Items.Clear();
                    txtNumberingSystem.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr,cmbNumberingSystem);
                }

                if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote_Warehouse), (Session["MM_TStockTransferNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Set_Operation_Button();
                }
            }

            Set_ShippingControls();
            ViewState["Remember_ShpWHID"] = hdfShippingWHID.Value;
            ViewState["Remember_ShpWHCode"] = txtShippingWHCode.Text;
            ViewState["Remember_ShpWH"] = txtShippingWHDescription.Text;
        }

        #endregion


        protected void txtCompanycode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow MyDataRow;

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtCompanycode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCompanycode.ID, out MyDataRow, Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value), Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value), txtCompanycode.Text.Trim(), true, true, 0, 0, BL_Common.Common.Enum_SituationID.Three);
            ViewState["ImageButtonClicked"] = false;
            hdfCompanyID.Value = MyDataRow["ID"].ToString();
            txtCompanycode.Text = MyDataRow["Code"].ToString();
            txtCompany.Text = MyDataRow["Description"].ToString();
            hdfCurrencyID.Value = MyDataRow["CurrencyID"].ToString();

            if (hdfCompanyID.Value != "")
            {
                //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.WM_TDirectWarehouseStockTransfer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value), 0, 0, Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value), 0, true, true);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote_Warehouse, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value), 0, true, true);
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Set_Numbering_System_ViewState();
                }
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSTNnumber);
            }
            else
            {
                cmbNumberingSystem.Items.Clear();
                txtNumberingSystem.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanycode);
            }

            Set_Focus_To_Next_Control(txtCompanycode);
        }



        protected void txtStorageLocationCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null;

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location, (sender as TextBox).Text.Trim(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_StorageLocationCode.ToString()), out My_DataRow,
                0, (sender as TextBox).Text, Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value), false, false, BL_Common.Common.Enum_SituationID.None);

            //(varGridEditableItem[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();

            if ((grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationID].UniqueName.Contains("#")) == false)
            {
                (varGridEditableItem[pconst_grdItemInformation_StorageLocationID.Remove(pconst_grdItemInformation_StorageLocationID.Length - 1)].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            }
            else
            {
                (varGridEditableItem[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            }
            (varGridEditableItem[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["SearchComponentButtonClicked"] = false;


            if ((grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationID].UniqueName.Contains("#")) == false)
            {
                if (((varGridEditableItem[pconst_grdItemInformation_StorageLocationID.Remove(pconst_grdItemInformation_StorageLocationID.Length - 1)].Controls[0] as RadNumericTextBox).Text) != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                }
            }
            else
            {
                if (((varGridEditableItem[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text) != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                }
            }
            hdfSearchComponent.Value = "";
        }

        protected void txtStorageSectionCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageSection, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_StorageSectionCode.ToString()), out My_DataRow, 0, (sender as TextBox).Text.Trim(), Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value), false, true, false, false, BL_Common.Common.Enum_SituationID.None);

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

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageBin, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_StorageBinCode.ToString()), out My_DataRow, 0, (sender as TextBox).Text.Trim(), (varGridEditableItem[pconst_grdItemInformation_StorageSectionID.Remove(pconst_grdItemInformation_StorageSectionID.Length - 1)].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_StorageSectionID.Remove(pconst_grdItemInformation_StorageSectionID.Length - 1)].Controls[0] as RadNumericTextBox).Text, false, false, BL_Common.Common.Enum_SituationID.None);
            (varGridEditableItem[pconst_grdItemInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_StorageBinCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_StorageBin].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["SearchComponentButtonClicked"] = false;

            if (((varGridEditableItem[pconst_grdItemInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text) != "")
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    if (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Remark1].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Remark].Controls[0] as TextBox));

                    }
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
            }
            hdfSearchComponent.Value = "";
        }

        protected void txtReversalNumber_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            //short varSoftwareSubcomponentID;

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Ten, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, Convert.ToInt16(Request.QueryString["SSCID"]), txtReversalNumber.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtReversalNumber.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["TransactionNumber"].ToString() != "")
            {
                ViewState["StockTransferNoteID"] = My_DataRow["ID"].ToString();
                txtReversalNumber.Text = My_DataRow["TransactionNumber"].ToString();
                ViewState["ReferenceID"] = My_DataRow["ReferenceID"].ToString();
                txtReversalDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(My_DataRow["Transactiondate"]).ToShortDateString());
                ViewState["Search_From_TextChange"] = true;
                btnSearch_Click(sender, e);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReversalNumber);
            }
        }

        #endregion

        #region Stock_transfer_Note_value

        protected void Value_Of_Org_Wh()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue), txtRefDocNumber.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNumber.ID, out My_DataRow, Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue), 0, 0, 0, Convert.ToInt32(ViewState["RefDocID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["RefDocID"]), Convert.ToInt32(ViewState["RefDocReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["RefDocReferenceID"]), 0, "", BL_Common.Common.Enum_SituationID.Two);


            if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_Main))
            {

                hdfShippingWHID.Value = My_DataRow["ShippingWarehouseID"].ToString();
                txtShippingWHCode.Text = My_DataRow["ShippingWarehouseCode"].ToString();
                txtShippingWHDescription.Text = My_DataRow["ShippingWarehouse"].ToString();


                hdfReceivingWHID.Value = My_DataRow["RequestingWarehouseID"].ToString();
                txtReceivingWHCode.Text = My_DataRow["RequestingWarehouseCode"].ToString();
                txtReceivingWHDescription.Text = My_DataRow["RequestingWarehouse"].ToString();

                hdfShippingOUID.Value = My_DataRow["ShippingOrganizationUnitID"].ToString();
                txtShippingOUCode.Text = My_DataRow["ShippingOrganizationUnitCode"].ToString();
                txtShippingOUDescription.Text = My_DataRow["ShippingOrganizationUnit"].ToString();

                hdfReceivingOUID.Value = My_DataRow["RequestingOrganizationUnitID"].ToString();
                txtReceivingOUCode.Text = My_DataRow["RequestingOrganizationUnitCode"].ToString();
                txtReceivingOU.Text = My_DataRow["RequestingOrganizationUnit"].ToString();


                if (hdfReceivingOUID.Value != "" && hdfReceivingWHID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    ViewState["IDOrg"] = My_DataRow["RequestingOrganizationUnitID"].ToString();
                    ViewState["CodeOrg"] = My_DataRow["RequestingOrganizationUnitCode"].ToString();
                    ViewState["discriptionOrg"] = My_DataRow["RequestingOrganizationUnit"].ToString();

                }
                if (hdfReceivingWHID.Value != "" && hdfReceivingWHID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    ViewState["IDWH"] = My_DataRow["RequestingWarehouseID"].ToString();
                    ViewState["CodeWH"] = My_DataRow["RequestingWarehouseCode"].ToString();
                    ViewState["discriptionWH"] = My_DataRow["RequestingWarehouse"].ToString();

                }
                if (hdfShippingOUID.Value != "" && hdfShippingOUID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    ViewState["IDOrg"] = My_DataRow["ShippingOrganizationUnitID"].ToString();
                    ViewState["CodeOrg"] = My_DataRow["ShippingOrganizationUnitCode"].ToString();
                    ViewState["discriptionOrg"] = My_DataRow["ShippingOrganizationUnit"].ToString();
                    // rqfwarehouse.Enabled = false;
                }
                if (hdfShippingWHID.Value != "" && hdfShippingWHID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    ViewState["IDWH"] = My_DataRow["ShippingWarehouseID"].ToString();
                    ViewState["CodeWH"] = (Session["MM_TStockTransferNote"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["ShippingWarehouseCode"].ToString();
                    ViewState["discriptionWH"] = (Session["MM_TStockTransferNote"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["ShippingWarehouse"].ToString();
                    //rqfvOrganizationUnitCode.Enabled = false;
                }

            }
            else
            {
                hdfShippingWHID.Value = My_DataRow["ShippingWarehouseID"].ToString();
                txtShippingWHCode.Text = My_DataRow["ShippingWarehouseCode"].ToString();
                txtShippingWHDescription.Text = My_DataRow["ShippingWarehouse"].ToString();


                hdfReceivingWHID.Value = My_DataRow["OrderingWarehouseID"].ToString();
                txtReceivingWHCode.Text = My_DataRow["OrderingWarehouseCode"].ToString();
                txtReceivingWHDescription.Text = My_DataRow["OrderingWarehouse"].ToString();

                hdfShippingOUID.Value = My_DataRow["ShippingOrganizationUnitID"].ToString();
                txtShippingOUCode.Text = My_DataRow["ShippingOrganizationUnitCode"].ToString();
                txtShippingOUDescription.Text = My_DataRow["ShippingOrganizationUnit"].ToString();

                hdfReceivingOUID.Value = My_DataRow["OrderingOrganizationUnitID"].ToString();
                txtReceivingOUCode.Text = My_DataRow["OrderingOrganizationUnitCode"].ToString();
                txtReceivingOU.Text = My_DataRow["OrderingOrganizationUnit"].ToString();


                if (hdfReceivingOUID.Value != "" && hdfReceivingWHID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    ViewState["IDOrg"] = My_DataRow["OrderingOrganizationUnitID"].ToString();
                    ViewState["CodeOrg"] = My_DataRow["OrderingOrganizationUnitCode"].ToString();
                    ViewState["discriptionOrg"] = My_DataRow["OrderingOrganizationUnit"].ToString();

                }
                if (hdfReceivingWHID.Value != "" && hdfReceivingWHID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    ViewState["IDWH"] = My_DataRow["OrderingWarehouseID"].ToString();
                    ViewState["CodeWH"] = My_DataRow["OrderingWarehouseCode"].ToString();
                    ViewState["discriptionWH"] = My_DataRow["OrderingWarehouse"].ToString();

                }
                if (hdfShippingOUID.Value != "" && hdfShippingOUID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    ViewState["IDOrg"] = My_DataRow["ShippingOrganizationUnitID"].ToString();
                    ViewState["CodeOrg"] = My_DataRow["ShippingOrganizationUnitCode"].ToString();
                    ViewState["discriptionOrg"] = My_DataRow["ShippingOrganizationUnit"].ToString();
                    //rqfwarehouse.Enabled = false;
                }
                if (hdfShippingWHID.Value != "" && hdfShippingWHID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    ViewState["IDWH"] = My_DataRow["ShippingWarehouseID"].ToString();
                    ViewState["CodeWH"] = (Session["MM_TStockTransferNote"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["ShippingWarehouseCode"].ToString();
                    ViewState["discriptionWH"] = (Session["MM_TStockTransferNote"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["ShippingWarehouse"].ToString();
                    //rqfvOrganizationUnitCode.Enabled = false;
                }

            }
        }

        #endregion

        #region grdItemInformation

        protected void grdItemInformation_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdItemInformation.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column( grdItemInformation, (Session["MM_TStockTransferNote_Detail"] as DataSet).Tables[pconstDataSet_Table_MM_TStockTransferNote], pconst_grdItemInformation_Edit, pconst_grdItemInformation_Delete, i);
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
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces,Session, false, null, grdItemInformation, pconst_grdItemInformation_SerialNo, pconst_grdItemInformation_TransferUnits, pconst_grdItemInformation_AdhocRate, pconst_grdItemInformation_CreationDate, pconst_grdItemInformation_ModificationDate);
        }

        protected void grdItemInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdItemInformation.DataSource = (DataSet)Session["MM_TStockTransferNote_Detail"];
            }

        }

        protected void grdItemInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["MM_TStockTransferNote_Detail_Row"] = e;
                BL_Common.Grid_Common_Function.Set_Numeric_Fields_Attribute_For_Arabic_Conversion(Session, false, (e.Item as GridEditableItem), grdItemInformation, pconst_grdItemInformation_TransferUnits, pconst_grdItemInformation_AdhocRate);
                ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtItem_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox),true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtUOM_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_UOMCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);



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
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox).TextChanged += new EventHandler(txtUOM_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_UOMCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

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
                ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemNatureID_Comp].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemNatureID_Comp].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbItemNature_SelectedIndexChanged);

                if (grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockTypeID].UniqueName == pconst_grdItemInformation_StockTypeIDComp)
                {
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_StockTypeIDComp].Controls[0] as RadComboBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_StockTypeIDComp].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbStockType_SelectedIndexChanged);
                }
                if (grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName == pconst_grdItemInformation_StockStatusIDComp)
                {
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_StockStatusIDComp].Controls[0] as RadComboBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_StockStatusIDComp].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbStockStatus_SelectedIndexChanged);
                }


            }
        }
        protected void cmbStockStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            if (Convert.ToByte((varGridEditableItem[pconst_grdItemInformation_StockStatusIDComp].Controls[0] as RadComboBox).SelectedValue) != 0)
            {
                if (Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value) != 0)
                {
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Eight, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem_Configuration, "", false, true, HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem_Configuration, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote_OU, Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value), 0, Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_StockStatusIDComp].Controls[0] as RadComboBox).SelectedValue), Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text), BL_Common.Common.Enum_SituationID.Eight);
                    (varGridEditableItem[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text = My_DataRow["PreferedStorageLocationID"].ToString();
                    (varGridEditableItem[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox).Text = My_DataRow["PreferedStorageLocationCode"].ToString();
                    (varGridEditableItem[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox).Text = My_DataRow["PreferedStorageLocation"].ToString();

                    if (Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text) != 0)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_TransferUnits].Controls[0] as TextBox));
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

                //if (Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value) != 0)
                //{
                //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Eight, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text.ToString(), false, true, HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, 0, 0, Convert.ToByte((varGridEditableItem[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue), Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text), (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text.Trim(), false, false, 0, 0, 0, BL_Common.Common.Enum_SituationID.Eight);
                //    (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageSectionID].UniqueName].Controls[0] as RadNumericTextBox).Text = My_DataRow["StorageSectionID"].ToString();
                //    (varGridEditableItem[pconst_grdItemInformation_StorageSectionCode].Controls[0] as TextBox).Text = My_DataRow["StorageSectionCode"].ToString();
                //    (varGridEditableItem[pconst_grdItemInformation_StorageSection].Controls[0] as TextBox).Text = My_DataRow["StorageSection"].ToString();
                //    (varGridEditableItem[pconst_grdItemInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text = My_DataRow["StorageBinID"].ToString();
                //    (varGridEditableItem[pconst_grdItemInformation_StorageBinCode].Controls[0] as TextBox).Text = My_DataRow["StorageBinCode"].ToString();
                //    (varGridEditableItem[pconst_grdItemInformation_StorageBin].Controls[0] as TextBox).Text = My_DataRow["StorageBin"].ToString();

                //    if (Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text) != 0)
                //    {
                //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_OpeningUnits].Controls[0] as TextBox));
                //    }
                //    else
                //    {
                //        if (Convert.ToInt32((varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageSectionID].UniqueName].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageSectionID].UniqueName].Controls[0] as RadNumericTextBox).Text) != 0)
                //        {
                //            if (objLogin_Information.MultiLanguageSupported == true)
                //            {
                //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_StorageBinCode].Controls[0] as TextBox));
                //            }
                //            else
                //            {
                //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_StorageBin].Controls[0] as TextBox));
                //            }
                //        }
                //        else
                //        {
                //            if (objLogin_Information.MultiLanguageSupported == true)
                //            {
                //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_StorageSectionCode].Controls[0] as TextBox));
                //            }
                //            else
                //            {
                //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_StorageSection].Controls[0] as TextBox));
                //            }
                //        }
                //    }
                //}
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox));
            }
        }


        protected void grdItemInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management);
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdItemInformation, e);
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {

                GridEditableItem item = (GridEditableItem)e.Item;
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, (item[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_TransferUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);

                if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID)
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox), (item[pconst_grdItemInformation_Remark1].Controls[0] as TextBox));

                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox), (item[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
                }
                if ((item[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || (item[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedValue == "")
                {
                    (item[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_Itemtype);
                }
                SetItemNatureControls();
                // ((e.Item as GridEditableItem)[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stocktype);

                //(item[pconst_grdItemInformation_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_CreationDate].Controls[0] as TextBox).TabIndex = -1;
                //(item[pconst_grdItemInformation_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdItemInformation_ModificationDate].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_ModificationDate].Controls[0] as TextBox).TabIndex = -1;
                //(item[pconst_grdItemInformation_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdItemInformation_SerialNo].Controls[0] as TextBox).Text = (grdItemInformation.Items.Count + 1).ToString();
                if (Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value) != 0)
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
                else if (Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value) != 0)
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
                if (Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue) != 0)
                {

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
                        (item[pconst_grdItemInformation_Item1Comp].Controls[0] as TextBox).ReadOnly = true;
                    }
                    else
                    {
                        (item[pconst_grdItemInformation_Item1].Controls[0] as TextBox).ReadOnly = true;
                    }

                    if ((grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName.Contains("#")) == true)
                    {
                        (item[pconst_grdItemInformation_ItemComp].Controls[0] as TextBox).ReadOnly = true;

                    }
                    else
                    {
                        (item[pconst_grdItemInformation_Item].Controls[0] as TextBox).ReadOnly = true;
                        (item[pconst_grdItemInformation_Item].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    }

                    if ((grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName.Contains("#")) == true)
                    {
                        (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = true;

                    }
                    else
                    {
                        (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = true;
                        (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    }
                    if (Convert.ToByte((item[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
                    {
                        (item[pconst_grdItemInformation_StockStatusIDComp].Controls[0] as RadComboBox).Enabled = false;
                        (item[pconst_grdItemInformation_StockSubTypeIDComp].Controls[0] as RadComboBox).Enabled = false;
                        (item[pconst_grdItemInformation_StockTypeIDComp].Controls[0] as RadComboBox).Enabled = false;
                        //(item[pconst_grdItemInformation_Item].Controls[0] as TextBox).ReadOnly = true;
                        //(item[pconst_grdItemInformation_Item1].Controls[0] as TextBox).ReadOnly = true;
                    }
                    else
                    {
                        (item[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).Enabled = false;
                        (item[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).Enabled = false;
                        (item[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).Enabled = false;
                        //(item[pconst_grdItemInformation_ItemComp].Controls[0] as TextBox).ReadOnly = true;
                    }
                   // (item[pconst_grdItemInformation_RequiredDate].FindControl("txtRequiredDate") as TextBox).Enabled = false;
                    (item[pconst_grdItemInformation_RequiredDate].Controls[0] as RadDatePicker).Enabled = false;

                }
                
              
                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces,Session, false, item, grdItemInformation, pconst_grdItemInformation_SerialNo, pconst_grdItemInformation_TransferUnits, pconst_grdItemInformation_AdhocRate, pconst_grdItemInformation_CreationDate, pconst_grdItemInformation_ModificationDate);

            }
            if (e.Item is GridCommandItem)
            {
                //BL_Common.MultiLanguage.Get_OtherLanguage_DetailText(Session, (Session["MM_TStockTransferNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], (e.Item as GridCommandItem), (byte)BL_Common.Common.Auto_Commom_ControlState.Zero); 
                hdfFixedColumnText1.Value = pconst_grdItemInformation_ItemCode + "," + pconst_grdItemInformation_Item + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            }
        }

        //protected void grdItemInformation_CustomAggregate(object sender, GridCustomAggregateEventArgs e)
        //{
        //    double varTotalQuantity = 0;
        //    if ((Session["MM_TStockTransferNote_Detail"] as DataSet).Tables.Count > 0)
        //    {
        //        foreach (DataRow row in (Session["MM_TStockTransferNote_Detail"] as DataSet).Tables[0].Rows)
        //        {
        //            if (Convert.ToBoolean(row[pconst_grdItemInformation_Delete]) == false)
        //            {
        //                varTotalQuantity = varTotalQuantity + Convert.ToDouble(row[pconst_grdItemInformation_TransferUnits]);
        //            }
        //        }
        //    }
        //    if (e.Column.UniqueName == pconst_grdItemInformation_TransferUnits)
        //    {
        //        e.Result = varTotalQuantity;
        //    }
        //}

        private void SetItemNatureControls()
        {


            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            GridItemEventArgs e1 = (GridItemEventArgs)Session["MM_TStockTransferNote_Detail_Row"];
            GridEditableItem item = (GridEditableItem)e1.Item;

            if (Convert.ToByte((item[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
            {
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName = pconst_grdItemInformation_ItemIDComp;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = pconst_grdItemInformation_Item;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName = pconst_grdItemInformation_Item1;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName = pconst_grdItemInformation_StockStatusIDComp;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockSubTypeID].UniqueName = pconst_grdItemInformation_StockSubTypeIDComp;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockTypeID].UniqueName = pconst_grdItemInformation_StockTypeIDComp;


                (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = false;
                //(item[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_Item].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_Item1].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                (item[pconst_grdItemInformation_Item].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdItemInformation_Item1].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdItemInformation_StockSubTypeIDComp].Controls[0] as RadComboBox).Enabled = true;
                (item[pconst_grdItemInformation_StockTypeIDComp].Controls[0] as RadComboBox).Enabled = true;
                (item[pconst_grdItemInformation_StockStatusIDComp].Controls[0] as RadComboBox).Enabled = true;

                (item[pconst_grdItemInformation_AdhocRate].Controls[0] as RadNumericTextBox).ReadOnly = true;
                if ((item[pconst_grdItemInformation_StockSubTypeIDComp].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || (item[pconst_grdItemInformation_StockSubTypeIDComp].Controls[0] as RadComboBox).SelectedValue == "")
                {
                    (item[pconst_grdItemInformation_StockSubTypeIDComp].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stocktype_stocksubtype_mapping);
                }
                if ((item[pconst_grdItemInformation_StockStatusIDComp].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || (item[pconst_grdItemInformation_StockStatusIDComp].Controls[0] as RadComboBox).SelectedValue == "")
                {
                    (item[pconst_grdItemInformation_StockStatusIDComp].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stockstatus);
                }
                if ((item[pconst_grdItemInformation_StockTypeIDComp].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || (item[pconst_grdItemInformation_StockTypeIDComp].Controls[0] as RadComboBox).SelectedValue == "")
                {
                    (item[pconst_grdItemInformation_StockTypeIDComp].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stocktype);
                }
                BL_Common.Grid_Common_Function.Set_StockSubType(item, Convert.ToByte((item[pconst_grdItemInformation_StockTypeIDComp].Controls[0] as RadComboBox).SelectedValue), pconst_grdItemInformation_StockSubTypeIDComp);


            }
            else if (Convert.ToByte((item[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.ADHOC))
            {
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName = pconst_grdItemInformation_ItemID;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName = pconst_grdItemInformation_StockStatusID;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockSubTypeID].UniqueName = pconst_grdItemInformation_StockSubTypeID;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockTypeID].UniqueName = pconst_grdItemInformation_StockTypeID;

                if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                {//Arabic
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = pconst_grdItemInformation_Item;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName = pconst_grdItemInformation_Item1Comp;

                    (item[pconst_grdItemInformation_Item].Controls[0] as TextBox).ReadOnly = false;
                    (item[pconst_grdItemInformation_Item1Comp].Controls[0] as TextBox).ReadOnly = false;
                    (item[pconst_grdItemInformation_Item].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                    (item[pconst_grdItemInformation_Item1Comp].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                }
                else
                {
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = pconst_grdItemInformation_ItemComp;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName = pconst_grdItemInformation_Item1;

                    (item[pconst_grdItemInformation_ItemComp].Controls[0] as TextBox).ReadOnly = false;
                    (item[pconst_grdItemInformation_Item1].Controls[0] as TextBox).ReadOnly = false;
                    (item[pconst_grdItemInformation_ItemComp].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                    (item[pconst_grdItemInformation_Item1].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;

                }
                (item[pconst_grdItemInformation_AdhocRate].Controls[0] as RadNumericTextBox).ReadOnly = false;
                (item[pconst_grdItemInformation_AdhocRate].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.Solid;
                (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).Enabled = false;
                (item[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).Enabled = false;
                (item[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).Enabled = false;

            }
            else
            {
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName = pconst_grdItemInformation_ItemID;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = pconst_grdItemInformation_Item;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = pconst_grdItemInformation_Item1;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName = pconst_grdItemInformation_StockStatusID;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockSubTypeID].UniqueName = pconst_grdItemInformation_StockSubTypeID;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockTypeID].UniqueName = pconst_grdItemInformation_StockTypeID;

                (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_Item].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_Item1].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdItemInformation_Item].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdItemInformation_Item1].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).Enabled = false;
                (item[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).Enabled = false;
                (item[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).Enabled = false;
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
            
            if (hdfShippingOUID.Value == "" && hdfShippingWHID.Value == "")
            {
                ajxmngr.Alert((Session["MM_TStockTransferNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShippingOUCode);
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
                if (e.CommandName == RadGrid.DeleteCommandName || e.CommandName == RadGrid.PerformInsertCommandName || e.CommandName == RadGrid.UpdateCommandName)
                {
                    BL_Common.Grid_Common_Function.Set_Serial_Number((Session["MM_TStockTransferNote_Detail"] as DataSet).Tables[0], pconst_grdItemInformation_Edit, pconst_grdItemInformation_Delete, pconst_grdItemInformation_SerialNo);
                }
            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                Session["MM_TStockTransferNote_Detail"] = null;
                Session["MM_TStockTransferNote_Detail"] = (Session["MM_TStockTransferNote_Detail_Original"] as DataSet).Copy();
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
                    if (txtRefDocNumber.Text != "" || Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue) != 0)
                    {
                        ajxmngr.Alert((Session["MM_TStockTransferNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyTwo]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                        e.Canceled = true;
                        return;
                    }

                    if (grdItemInformation.EditItems.Count != 0)
                    {
                        e.Canceled = true;
                    }
                }
            }
            if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true && e.CommandName == RadGrid.EditCommandName)
            {
                if ((grdItemInformation.Items[e.Item.ItemIndex][pconst_grdItemInformation_ItemNatureID_Comp].Controls[0] as RadComboBox) != null)
                {
                    (grdItemInformation.Items[e.Item.ItemIndex][pconst_grdItemInformation_ItemNatureID_Comp].Controls[0] as RadComboBox).Enabled = false;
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

        #region Button

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            objWS_Report = new WS_DentaSoft.WS_Reports();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            ReportDocument myReportDocument = new ReportDocument();

            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_mm_TStockTransferNote.rpt"));
            if (objWS_Report.Stock_Transfer_Note(Session, this, myReportDocument, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value), Convert.ToInt32(ViewState["StockTransferNoteID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["StockTransferNoteID"]), Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"])) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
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
                    int varStockTransferNoteID = 0;
                    int varStockTransferNoteReferenceID = 0;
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
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShippingOUCode);
                                    }
                                }
                                else
                                {
                                    varError_Number = Insert_Record(false, out varStockTransferNoteID, out varStockTransferNoteReferenceID, out varTransactionNumber);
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
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShippingOUCode);
                                    }
                                }
                            }
                            break;

                        //case (byte)BL_Common.Common.Enum_Common_Status.Reverse:
                        case (byte)BL_Common.Common.Enum_Common_Status.Canceled:
                            {
                                //Update_Record_Status();
                                Cancel_Record();
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Common_Status.Reverse:
                            {
                                Reverse_Record(sender);
                            }
                            break;
                    }
                }

            }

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
                varError_Number = BL_Common.Form_Common_Method.Update_Record_Status_Reverse(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote, (short)BL_Common.Common.Enum_SoftwareSubComponent.OU_TStockTransferNote_Reversal, 0, Convert.ToInt32(ViewState["StockTransferNoteID"]), Convert.ToInt32(ViewState["ReferenceID"]), 0, Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value), "", Convert.ToDateTime(txtReversalDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtReversalDate.Text))), txtReversalRemark.Text.Trim(), true, out varOutputReversalTransactionNumber, ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote)] as DataSet)));
            }
            else
            {
                varError_Number = BL_Common.Form_Common_Method.Update_Record_Status_Reverse(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote, (short)BL_Common.Common.Enum_SoftwareSubComponent.WH_StockTransferNote_Reversal, 0, Convert.ToInt32(ViewState["StockTransferNoteID"]), Convert.ToInt32(ViewState["ReferenceID"]), 0, Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value), "", Convert.ToDateTime(txtReversalDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtReversalDate.Text))), txtReversalRemark.Text.Trim(), true, out varOutputReversalTransactionNumber, ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote)] as DataSet)));
            }

            if (varError_Number == 0)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReversedSuccessfully_WithTransaction]["Description"].ToString() + varOutputReversalTransactionNumber;
                ViewState["StatusID"] = cmbStatus.SelectedValue;
                ((DataSet)Session["MM_TStockTransferNote"]).Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[(int)ViewState["DataSet_RowCounter"]]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);
                ((DataSet)Session["MM_TStockTransferNote"]).Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[(int)ViewState["DataSet_RowCounter"]]["ReversalTransactionNumber"] = varOutputReversalTransactionNumber;
                ((DataSet)Session["MM_TStockTransferNote"]).Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[(int)ViewState["DataSet_RowCounter"]]["ReversalTransactionDate"] = txtReversalDate.Text;
                ((DataSet)Session["MM_TStockTransferNote"]).Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[(int)ViewState["DataSet_RowCounter"]]["ReversalRemark"] = txtReversalRemark.Text.Trim();
                txtReversalNumber.Text = varOutputReversalTransactionNumber;
                Set_Operation_Button();
            }
            else if (varError_Number == BL_Common.Common.Const_DataSet_Table_Exceed_InvoiceNo)
            {
                ajxmngr.Alert(lblReversalNumber.Text + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Exceed_InvoiceNo]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
            }
            else if (varError_Number == BL_Common.Common.Const_DataSet_Table_No_NumberingSystem_For_Selected_TranDate)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumbSysNotAvailable_Reversal]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReversalNumber);
            }

            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReversedFailed]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
            }
        }

        #endregion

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
                {        //*** Screen wise changes for parameter
                    SearchResult = objWS_MaterialManagement.MM_TStockTransferNote_Search(Convert.ToInt16(Request.QueryString["SSCID"]), 0, objLogin_Information.LoginReferenceID, 0, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, 0, 0, 0, txtSTNnumber.Text.Trim(), objLogin_Information.NullDate, "", objLogin_Information.NullDate, txtReversalNumber.Text.Trim(), objLogin_Information.NullDate, 0, 0, 0, 0, "", "", objLogin_Information.NullDate, out SQL_MyDataAdapter, out Sql_MyDataSet);
                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {
                    SearchResult = objWS_MaterialManagement.MM_TStockTransferNote_Search(Convert.ToInt16(Request.QueryString["SSCID"]), Convert.ToInt32(ViewState["StockTransferNoteID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["StockTransferNoteID"].ToString()), objLogin_Information.LoginReferenceID,
                    Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                    Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfReceivingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOUID.Value),
                    Convert.ToInt32(hdfReceivingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWHID.Value),
                    Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value),
                    Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value),
                    Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue),
                    txtSTNnumber.Text.Trim(), Convert.ToDateTime(txtSTNDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtSTNDate.Text))),
                    txtReferenceEntryNumber.Text.Trim(), Convert.ToDateTime(txtEntryDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEntryDate.Text))),
                    txtReversalNumber.Text.Trim(), Convert.ToDateTime(txtReversalDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtReversalDate.Text))),
                    Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue),
                    Convert.ToInt32(ViewState["RefDocID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["RefDocID"].ToString()),
                    Convert.ToInt32(ViewState["RefDocReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["RefDocReferenceID"]),
                    Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value), txtRemark.Text.Trim(), txtReversalRemark.Text.Trim(),
                    objLogin_Information.NullDate,
                     out SQL_MyDataAdapter, out Sql_MyDataSet);
                }
                //*** Screen wise changes for parameter
                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["ScreenInEditMode"] = true;
                    Session["MM_TStockTransferNote"] = Sql_MyDataSet;
                    Session["MM_TStockTransferNote_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();
                    lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows.Count.ToString()) + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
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
            //    //objWS_SalesDistribution = new MetaCube.WebRef_Admin.WS_Admin();
            //    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

            //    int varError_Number = 0;
            //    DataSet Sql_MyDataSet = new DataSet();
            //    try
            //    {
            //        Sql_MyDataSet = (DataSet)Session["MM_TStockTransferNote"];


            //        pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
            //        int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows.Count;

            //        //int varDropShipSaleOrderID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["DropShipSaleOrderID"]; ;
            //        //int varDeletedReferenceID = (int)(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows[pvarDataSet_RowCounter]["ReferenceID"]);
            //        ////$$$ If delete from dataset is successful
            //        if (Delete_From_DataSet(Sql_MyDataSet))
            //        {
            //            //*** Screen wise changes for parameter
            //            varError_Number = objWS_MaterialManagement.MM_TStockTransferNote_Delete(Convert.ToInt32(ViewState["StockTransferNoteID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["StockTransferNoteID"].ToString()), Convert.ToInt32(ViewState["ReferenceID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"].ToString()));

            //            //$$$ If delete from database is successful
            //            if (varError_Number == 0)
            //            {
            //                Sql_MyDataSet.AcceptChanges();
            //                Session["MM_TStockTransferNote"] = Sql_MyDataSet;

            //                //$$$ If only one record was present and that was deleted suceessfully.
            //                if ((varTotalCount == 1) && (pvarDataSet_RowCounter == BL_Common.Common.Const_On_First_Record))
            //                {
            //                    Clear_Page_Control();
            //                    Set_Operation_Button();
            //                }
            //                else
            //                {
            //                    //$$$ If last record was deleted and that was deleted suceessfully.
            //                    if (varTotalCount == (pvarDataSet_RowCounter + 1))
            //                    {
            //                        ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
            //                    }
            //                    Set_Control_Value_From_DataSet();
            //                    Set_Navigate_Button();

            //                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
            //                }
            //            }
            //            //$$$ If delete from database is not successful
            //            else
            //            {
            //                if (varError_Number == BL_Common.Common.Const_Foreign_Key_Violation)
            //                {
            //                    Sql_MyDataSet.RejectChanges();
            //                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteKey]["Description"].ToString();
            //                }
            //                else
            //                {
            //                    Sql_MyDataSet.RejectChanges();
            //                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString();
            //                }
            //            }
            //        }
            //        //$$$ If delete from dataset is not successful
            //        else
            //        {
            //            Sql_MyDataSet.RejectChanges();
            //            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
            //        }
            //    }
            //    catch
            //    {
            //        Sql_MyDataSet.RejectChanges();
            //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
            //    }
            //    finally
            //    {
            //        objWS_MaterialManagement = null;
            //        Sql_MyDataSet = null;

            //    }
            //}
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            Clear_Page_Control(false);
            Set_Operation_Button();
        }

        protected void btnSaveAndAuthorize_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    int varError_Number = 0;
                    int varStockTransferNoteID = 0;
                    int varStockTransferNoteReferenceID = 0;
                    string varStockTransferNoteNumber = "";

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
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShippingOUCode);
                                }
                            }
                            else
                            {
                                varError_Number = Insert_Record(true, out varStockTransferNoteID, out varStockTransferNoteReferenceID, out varStockTransferNoteNumber);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + varStockTransferNoteNumber; ;
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Fail]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShippingOUCode);
                                }
                            }
                            break;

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
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["MM_TStockTransferNote_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);
                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["MM_TStockTransferNote"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows.Count)
                        {
                            pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                            ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                        }
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();

                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString();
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

        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Page.IsValid)
            {
                try
                {
                    Get_RefDocRelatedData();
                    Set_ShippingControls();

                    rqfvRefDocType_GetDetail.Enabled = true;
                    rqfvRefDocNumber_GetDetail.Enabled = true;

                    if (objLogin_Information.LoginRoleTypeID == (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Company_User)
                    {
                        if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == false)
                        {
                            if (Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value) != 0)
                            {
                                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote_OU, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value), Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value), 0, 0, 0, true, true);
                                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                {
                                    txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                                }
                                Set_Numbering_System_ViewState();
                            }
                            else if (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) != 0 && Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value) != 0)
                            {
                                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote_Warehouse, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value), 0, true, true);
                                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                {
                                    txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                                }
                                Set_Numbering_System_ViewState();
                            }
                            else
                            {
                                cmbNumberingSystem.Items.Clear();
                                txtNumberingSystem.Text = "";
                                ViewState["AutomaticNumberingSystem"] = false;
                                lblSTNNumber.Font.Bold = true;
                                lblSTNNumber.Font.Italic = true;
                                rqfstn.Enabled = true;
                            }
                        }

                        if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(Request.QueryString["SSCID"]), (Session["MM_TStockTransferNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                        {
                            Set_Operation_Button();
                        }
                    }
                    ViewState["ProperReference_GetDetail"] = true;
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["RefDocID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["RefDocID"]), false, Convert.ToByte(BL_Common.Common.Enum_SituationID.One));
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            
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
            }
        }
        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            DataSet Sql_MyDataSet = new DataSet();


            try
            {
                Sql_MyDataSet = (DataSet)Session["MM_TStockTransferNote"];


                varMoveToRecordCounter = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtRecord.Text)) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtRecord.Text)) - 1;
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
            }
            finally
            {
                Sql_MyDataSet = null;

            }
        }

        #endregion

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
                imgCompany.Enabled = false;
                rqfcompany.Enabled = false;

                lblShippingOUCode.Font.Bold = true;
                lblShippingWHCode.Font.Bold = false;

                txtShippingOUCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                txtShippingOUDescription.Text = objLogin_Information.LoginOrganizationUnit;
                hdfShippingOUID.Value = Convert.ToString(objLogin_Information.LoginOrganizationUnitID);
                txtShippingOUCode.ReadOnly = true;
                imgbtnShippingOUCode.Enabled = false;
                rqfcompany.Enabled = true;
                rqfvShippingOUCode.Enabled = false;
                hdfCurrencyID.Value = Convert.ToString(Convert.ToByte (objLogin_Information.LocalCurrencyID));
                SetGridColumn(true, false);
                if (txtShippingOUDescription.Text != "")
                {
                    txtShippingWHCode.ReadOnly = true;
                    imgbtnShippingWHCode.Enabled = false;
                }
                if (Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value) != 0)
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote_OU, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value), 0, 0, 0, true, true);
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

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Warehouse_User))
            {
                //txtShippingWHCode.Text = objLogin_Information.LoginWarehouseCode;
                //txtShippingWHDescription.Text = objLogin_Information.LoginWarehouse;
                //hdfShippingWHID.Value = Convert.ToString(objLogin_Information.LoginWarehouseID);
                //hdfStockIsManagedInSubDivision.Value = objLogin_Information.LoginWareHouseStockManagedInStorageSection.ToString();
                txtShippingWHCode.ReadOnly = true;
                imgbtnShippingWHCode.Enabled = false;
                rqfcompany.Enabled = true;
                txtShippingOUCode.ReadOnly = true;
                imgbtnShippingOUCode.Enabled = false;
                rqfvShippingOUCode.Enabled = false;

                lblShippingOUCode.Font.Bold = false;
                lblShippingWHCode.Font.Bold = true;

                if (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) != 0)
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote_Warehouse, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value), 0, true, true);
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

                SetGridColumn(false, true);
            }

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User))
            {
                txtCompanycode.Text = objLogin_Information.LoginCompanyCode;
                txtCompany.Text = objLogin_Information.LoginCompany;
                hdfCompanyID.Value = Convert.ToString(objLogin_Information.LoginCompanyID);
                txtCompanycode.ReadOnly = true;
                imgCompany.Enabled = false;
                rqfcompany.Enabled = false;
                hdfCurrencyID.Value = Convert.ToString(Convert.ToByte (objLogin_Information.LocalCurrencyID));

                SetGridColumn(false, false);
            }
        }
        #endregion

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
                lnkbtnUploadDocument.Attributes.Add("OnClick", "Open_ScanDocument('" + Convert.ToInt32(ViewState["StockTransferNoteID"]) + "','" + Convert.ToInt32(ViewState["ReferenceID"]) + "'," + (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote + "," + 0 + ")");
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
                    // SQL_MyScreenInitialInformation_DataSet = objWS_MaterialManagement.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote);
                    if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote_OU))
                    {
                        SQL_MyScreenInitialInformation_DataSet = objWS_MaterialManagement.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote_OU);
                    }
                    else if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote_Warehouse))
                    {
                        SQL_MyScreenInitialInformation_DataSet = objWS_MaterialManagement.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote_Warehouse);
                    }
                    Session["MM_TStockTransferNote_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmTStockTransferNote);

                    ViewState["ImageButtonClicked"] = false;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["Search_From_TextChange"] = false;
                    ViewState["DataSet_RowCounter"] = -1;

                    ViewState["StockTransferNoteID"] = 0;
                    ViewState["RefDocReferenceID"] = 0;
                    ViewState["RefDocID"] = 0;
                    ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["StatusID"] = 0;
                    ViewState["RowIndex"] = 0;
                    ViewState["ConfirmationPostBack_Com"] = false;
                    ViewState["ConfirmationPostBack_ShpOU"] = false;
                    ViewState["ConfirmationPostBack_ShpWH"] = false;
                    ViewState["ConfirmationPostBack_RefDocType"] = false;

                    ViewState["Remember_RefType"] = "";
                    ViewState["Remember_Com"] = "";
                    ViewState["Remember_ShpOU"] = "";
                    ViewState["Remember_ShpWH"] = "";
                    ViewState["RecordToBeDeleted"] = false;

                    ViewState["ProperReference_GetDetail"] = true;
                    Fill_Combo();
                    ActivateRelatedButtons();
                    Set_Validator_Error_Message();
                    Set_Default_Value_In_Controls();

                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Value_As_Login();
                    ReferenceDocType_Change();
                    //Get_RefDocRelatedData();
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["StockTransferNoteID"]), true, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));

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
                    Set_Operation_Button();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                    Set_Focus_To_Next_Control(txtCompanycode);

                    if (Request["TransactionNumber"] != null)
                    {
                        ViewState["Search_From_TextChange"] = true;
                        txtSTNnumber.Text = Request["TransactionNumber"].ToString();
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

        #region Search_For_NumberingSystem

        protected void Search_For_NumberingSystem(bool varFromOU)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (varFromOU == true)
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote_OU, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value), 0, 0, 0, true, true);
            }
            else
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote_Warehouse, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value), 0, true, true);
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
                Set_Focus_To_Next_Control(cmbNumberingSystem);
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

                        if (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) != 0 && Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value) != 0)
                        {
                            Search_For_NumberingSystem(true);

                            if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(Request.QueryString["SSCID"]), (Session["MM_TStockTransferNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                            {
                                Set_Operation_Button();
                            }
                        }
                        else if (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) != 0 && Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value) != 0)
                        {
                            Search_For_NumberingSystem(false);

                            if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(Request.QueryString["SSCID"]), (Session["MM_TStockTransferNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                            {
                                Set_Operation_Button();
                            }
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShippingOUCode);
                        }

                    }
                    break;

                #endregion

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.GlobalKeyPress:
                    {
                        BL_Common.Form_Common_Method.Open_Global_Page(Session,ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemOrganizationUnitConfiguration);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForConfirmationMessage:
                    {
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_RefDocType"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                ViewState["ProperReference_GetDetail"] = false;
                                hdfRefDocID.Value = "";
                                hdfRefDocReferenceID.Value = "";
                                txtRefDocNumber.Text = "";
                                txtRefDocNumber.Text = "";
                                hdfRefDocSoftwareSubComponentID.Value = "";

                                rqfvRefDocType_GetDetail.Enabled = false;
                                rqfvRefDocNumber_GetDetail.Enabled = false;
                                txtRefDocDate.Text = "";
                                cmbRefDocType_SelectedIndexChanged(sender, e);
                                //Set_Grid_Value_From_DataSet(0, false, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                            }
                            else
                            {

                                cmbRefDocType.SelectedValue = ViewState["RefDocType"].ToString();

                                rqfvRefDocType_GetDetail.Enabled = true;
                                rqfvRefDocNumber_GetDetail.Enabled = true;
                                //Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["DirectStockTransferID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value), false);
                            }
                            ViewState["ConfirmationPostBack_RefDocType"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbRefDocType.ID.ToString(), false);
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_RefDocNo"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                hdfRefDocID.Value = "";
                                hdfRefDocReferenceID.Value = "";

                                ViewState["ProperReference_GetDetail"] = false;

                                ViewState["RefDocReferenceID"] = 0;
                                txtRefDocNumber.Text = "";
                                txtRefDocDate.Text = "";
                                //Set_Grid_Value_From_DataSet(0, false, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                                txtRefDocNumber_TextChanged(sender, e);
                                //Set_Grid_Value_From_DataSet(0, false);

                            }
                            else
                            {
                                hdfRefDocID.Value = ViewState["RefDocID"].ToString();
                                hdfRefDocReferenceID.Value = ViewState["RefDocReferenceID"].ToString();
                                txtRefDocNumber.Text = ViewState["RefDocumentNo"].ToString();
                                //Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["DirectStockTransferID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value), false);
                            }
                            ViewState["ConfirmationPostBack_RefDocNo"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtRefDocNumber.ID.ToString(), false);
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_ShpOU"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                Set_Grid_Value_From_DataSet(0, true, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                                txtShippingOUCode_TextChanged(sender, e);
                            }
                            else
                            {
                                txtShippingOUCode.Text = ViewState["Remember_ShpOUCode"].ToString();
                                Set_ShippingControls();
                            }
                            ViewState["ConfirmationPostBack_ShpOU"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtShippingOUCode.ID.ToString(), false);
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_ShpWH"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                Set_Grid_Value_From_DataSet(0, true, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                                txtShippingWHCode_TextChanged(sender, e);
                            }
                            else
                            {
                                txtShippingWHCode.Text = ViewState["Remember_ShpWHCode"].ToString();
                                Set_ShippingControls();
                            }
                            ViewState["ConfirmationPostBack_ShpWH"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtShippingWHCode.ID.ToString(), false);
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Save"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnSave.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                txtSTNnumber.Text = ViewState["StockTransferNoteTransactionNumber"].ToString();
                                ViewState["Search_From_TextChange"] = true;
                                btnSearch_Click(sender, e);
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["StockTransferNoteTransactionNumber"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["StockTransferNoteTransactionNumber"];
                                }
                            }
                            else
                            {
                                Clear_Page_Control(true);
                                Set_Operation_Button();
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["StockTransferNoteTransactionNumber"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["StockTransferNoteTransactionNumber"];
                                }
                            }
                            ViewState["StockTransferNoteTransactionNumber"] = "";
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
                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser:
                                    {

                                        if (varSearchComponent[2].ToString() == txtReceivingOUCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfReceivingOUID);
                                            varControlArrayList.Add(txtReceivingOUCode);
                                            varControlArrayList.Add(txtReceivingOU);
                                            //varControlArrayList.Add(hdfReceivingOUCalendarStartingDate);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            
                                            Set_ReceivingControls();

                                            Set_Focus_To_Next_Control(txtReceivingOUCode);

                                        }

                                        if (varSearchComponent[2].ToString() == txtShippingOUCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfShippingOUID);
                                            varControlArrayList.Add(txtShippingOUCode);
                                            varControlArrayList.Add(txtShippingOUDescription);

                                          //  BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            
                                            ViewState["Remember_ShpOU"] = txtShippingOUCode.Text;
                                            if (Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value) == 0)
                                            {
                                                cmbNumberingSystem.Items.Clear();
                                                txtNumberingSystem.Text = "";
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr,txtShippingOUCode);
                                            }
                                            else
                                            {

                                                cmbNumberingSystem.Items.Clear();
                                                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote_OU, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value), 0, 0, 0, true, true);
                                                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                {
                                                    txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                                                    Set_Numbering_System_ViewState();
                                                    Set_Focus_To_Next_Control(txtShippingOUCode);
                                                }
                                                else
                                                {
                                                    cmbNumberingSystem.Items.Clear();
                                                    txtNumberingSystem.Text = "";
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                                                }

                                                if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote_OU), (Session["MM_TStockTransferNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                {
                                                    Set_Operation_Button();
                                                }
                                            }
                                            Set_ShippingControls();

                                            
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse:
                                    {
                                        if (varSearchComponent[2].ToString() == txtReceivingWHCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfReceivingWHID);
                                            varControlArrayList.Add(txtReceivingWHCode);
                                            varControlArrayList.Add(txtReceivingWHDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                            Set_ReceivingControls();

                                            Set_Focus_To_Next_Control(txtReceivingWHCode);
                                        }

                                        if (varSearchComponent[2].ToString() == txtShippingWHCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfShippingWHID);
                                            varControlArrayList.Add(txtShippingWHCode);
                                            varControlArrayList.Add(txtShippingWHDescription);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(hdfStockIsManagedInSubDivision);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_6, varSearchComponent.Length);
                                            ViewState["StockIsManagedInSubDivision"] = hdfStockIsManagedInSubDivision.Value;

                                            if (Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value) == 0)
                                            {
                                                cmbNumberingSystem.Items.Clear();
                                                txtNumberingSystem.Text = "";
                                                rqfvShippingOUCode.Enabled = true;
                                            }
                                            else
                                            {

                                                cmbNumberingSystem.Items.Clear();
                                                //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote_Warehouse, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, 0, 0, Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value), 0, true, true);
                                                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote_Warehouse, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value), 0, true, true);
                                                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                {
                                                    txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                                                    Set_Numbering_System_ViewState();
                                                    Set_Focus_To_Next_Control(txtShippingWHCode);
                                                }
                                                else
                                                {
                                                    cmbNumberingSystem.Items.Clear();
                                                    txtNumberingSystem.Text = "";
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr,cmbNumberingSystem);
                                                }

                                                if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote_Warehouse), (Session["MM_TStockTransferNote_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                {
                                                    Set_Operation_Button();
                                                }
                                                rqfvShippingOUCode.Enabled = false;
                                            }

                                            ViewState["Remember_ShpWH"] = txtShippingWHCode.Text;
                                            Set_ShippingControls();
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
                                            varControlArrayList.Add(hdfCurrencyID);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            if (hdfCompanyID.Value != "")
                                             {
                                                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote_Warehouse, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value), 0, true, true);
                                                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                {
                                                    Set_Numbering_System_ViewState();
                                                }
                                                else
                                                {
                                                    cmbNumberingSystem.Items.Clear();
                                                    txtNumberingSystem.Text = "";
                                                    ViewState["AutomaticNumberingSystem"] = false;
                                                    lblSTNNumber.Font.Bold = true;
                                                    lblSTNNumber.Font.Italic = true;
                                                    rqfstn.Enabled = true;
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanycode);
                                                }
                                            }
                                            else
                                            {
                                                cmbNumberingSystem.Items.Clear();
                                                txtNumberingSystem.Text = "";
                                                ViewState["AutomaticNumberingSystem"] = false;
                                                lblSTNNumber.Font.Bold = true;
                                                lblSTNNumber.Font.Italic = true;
                                                rqfstn.Enabled = true;
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanycode);
                                            }
                                            
                                            Set_Focus_To_Next_Control(txtCompanycode);
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem:
                                    {

                                        if (varSearchComponent_Grid[2] == grdItemInformation.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["MM_TStockTransferNote_Detail_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdItemInformation_ItemCode)
                                            {

                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_Item].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMIDComp].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_Cost].Controls[0] as RadNumericTextBox);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                DataRow My_DataRow;
                                                if ((((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text) != "" && ((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMIDComp].Controls[0] as RadNumericTextBox).Text != "")
                                                {
                                                    if (Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value) != 0)
                                                    {
                                                        if (Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text) == 0)
                                                        {
                                                            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Eight, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, "", false, true, HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value), 0, 0, Convert.ToByte(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StockStatusIDComp].Controls[0] as RadComboBox).SelectedValue), Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text), "", false, false, 0, 0, 0, BL_Common.Common.Enum_SituationID.Eight);
                                                            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Eight, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem_Configuration, "", false, true, HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem_Configuration, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote_OU, Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value), 0, Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StockStatusIDComp].Controls[0] as RadComboBox).SelectedValue), Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text), BL_Common.Common.Enum_SituationID.Eight);
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text = My_DataRow["PreferedStorageLocationID"].ToString();
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox).Text = My_DataRow["PreferedStorageLocationCode"].ToString();
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox).Text = My_DataRow["PreferedStorageLocation"].ToString();

                                                        }
                                                    }

                                                    if (Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value) != 0)
                                                    {
                                                        if (Convert.ToInt32(((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageSectionID].UniqueName].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageSectionID].UniqueName].Controls[0] as RadNumericTextBox).Text) == 0)
                                                        {
                                                            if (hdfStockIsManagedInSubDivision.Value == "" ? false : Convert.ToBoolean(hdfStockIsManagedInSubDivision.Value) == true)
                                                            {
                                                                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Eight, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, "", false, true, HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value), 0, 0, 0, Convert.ToByte(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StockStatusIDComp].Controls[0] as RadComboBox).SelectedValue), Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text), "", false, false, 0, 0, 0, BL_Common.Common.Enum_SituationID.Eight);
                                                                ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageSectionID].UniqueName].Controls[0] as RadNumericTextBox).Text = My_DataRow["StorageSectionID"].ToString();
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageSectionCode].Controls[0] as TextBox).Text = My_DataRow["StorageSectionCode"].ToString();
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageSection].Controls[0] as TextBox).Text = My_DataRow["StorageSection"].ToString();
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text = My_DataRow["StorageBinID"].ToString();
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageBinCode].Controls[0] as TextBox).Text = My_DataRow["StorageBinCode"].ToString();
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageBin].Controls[0] as TextBox).Text = My_DataRow["StorageBin"].ToString();
                                                            }
                                                        }
                                                    }

                                                    if (Convert.ToDecimal(((e1.Item as GridEditableItem)[pconst_grdItemInformation_TransferUnits].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_TransferUnits].Controls[0] as TextBox).Text)) == 0)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_TransferUnits].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        if (Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value) != 0)
                                                        {
                                                            if (Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text) != 0)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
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

                                                        if (Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value) != 0)
                                                        {
                                                            if (Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text) != 0)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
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
                                                    }
                                                    BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session,grdItemInformation, ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemCode].UniqueName].Controls[0] as TextBox).Text, ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).Text);
                                                }

                                                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, (e1.Item as GridEditableItem), ((e1.Item as GridEditableItem)[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_TransferUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);

                                                hdfSearchComponent.Value = "";

                                            }

                                            Session["MM_TStockTransferNote_Detail_Row"] = null;
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom:
                                    {
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdItemInformation.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["MM_TStockTransferNote_Detail_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdItemInformation_UOMCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMIDComp].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                    hdfSearchComponent.Value = "";
                                                    BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, (e1.Item as GridEditableItem), ((e1.Item as GridEditableItem)[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_TransferUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);

                                                    if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMIDComp].Controls[0] as RadNumericTextBox).Text != "")
                                                    {
                                                        if (Convert.ToDecimal(((e1.Item as GridEditableItem)[pconst_grdItemInformation_TransferUnits].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_TransferUnits].Controls[0] as TextBox).Text)) == 0)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_TransferUnits].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            if (Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value) != 0)
                                                            {
                                                                if (Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text) != 0)
                                                                {
                                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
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

                                                            if (Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value) != 0)
                                                            {
                                                                if (Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text) != 0)
                                                                {
                                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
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
                                                        }
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, objLogin_Information.MultiLanguageSupported == true ? ((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox) : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox));
                                                    }
                                                }
                                                Session["MM_TStockTransferNote_Detail_Row"] = null;
                                            }
                                        }
                                    }
                                    break;
                                //case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_Main:
                                //    {
                                //        if (varSearchComponent[2].ToString() == txtRefDocNumber.ID.ToString())
                                //        {
                                //            varControlArrayList.Add(hdfRefDocID);
                                //            varControlArrayList.Add(hdfRefDocReferenceID);
                                //            varControlArrayList.Add(txtRefDocNumber);
                                //            varControlArrayList.Add(txtRefDocDate);
                                //            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                //            ViewState["RefDocID"] = hdfRefDocID.Value;
                                //            ViewState["RefDocReferenceID"] = hdfRefDocReferenceID.Value;
                                //            if (hdfRefDocID.Value != "")
                                //            {
                                //                Value_Of_Org_Wh();
                                //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShippingWHCode);
                                //            }
                                //            else
                                //            {
                                //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumber);
                                //            }
                                //        }
                                //    }
                                //    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_Main:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_OrganizationUnit:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_WareHouse:
                                    {
                                        if (varSearchComponent[2].ToString() == txtRefDocNumber.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfRefDocID);
                                            varControlArrayList.Add(hdfRefDocReferenceID);
                                            varControlArrayList.Add(txtRefDocNumber);
                                            varControlArrayList.Add(txtRefDocDate);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            txtRefDocDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtRefDocDate.Text)).ToShortDateString());
                                            if (txtRefDocNumber.Text != "")
                                            {
                                                ViewState["ProperReference_GetDetail"] = false;
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                                                ViewState["RefDocID"] = hdfRefDocID.Value;
                                                ViewState["RefDocReferenceID"] = hdfRefDocReferenceID.Value;
                                                ViewState["RefDocumentNo"] = txtRefDocNumber.Text;
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumber);
                                            }
                                            //Get_RefDocRelatedData();
                                            //Set_ShippingControls();
                                            ViewState["ImageButtonClicked"] = false;
                                        }


                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit_OU:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_TItemLossInTransit:
                                    {
                                        if (varSearchComponent[2].ToString() == txtRefDocNumber.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfRefDocID);
                                            varControlArrayList.Add(hdfRefDocReferenceID);
                                            varControlArrayList.Add(txtRefDocNumber);
                                            varControlArrayList.Add(txtRefDocDate);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            txtRefDocDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtRefDocDate.Text)).ToShortDateString());
                                            if (txtRefDocNumber.Text != "")
                                            {
                                                ViewState["ProperReference_GetDetail"] = false;
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                                                ViewState["RefDocID"] = hdfRefDocID.Value;
                                                ViewState["RefDocReferenceID"] = hdfRefDocReferenceID.Value;
                                                ViewState["RefDocumentNo"] = txtRefDocNumber.Text;
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumber);
                                            }
                                            //Get_RefDocRelatedData();
                                            //Set_ShippingControls();
                                            ViewState["ImageButtonClicked"] = false;
                                        }


                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferOrder_Main:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferOrder_OrganizationUnit:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferOrder_WareHouse:
                                    {
                                        if (varSearchComponent[2].ToString() == txtRefDocNumber.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfRefDocID);
                                            varControlArrayList.Add(hdfRefDocReferenceID);
                                            varControlArrayList.Add(txtRefDocNumber);
                                            varControlArrayList.Add(txtRefDocDate);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            if (txtRefDocNumber.Text != "")
                                            {
                                                ViewState["ProperReference_GetDetail"] = false;
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                                                ViewState["RefDocID"] = hdfRefDocID.Value;
                                                ViewState["RefDocReferenceID"] = hdfRefDocReferenceID.Value;
                                                ViewState["RefDocumentNo"] = txtRefDocNumber.Text;
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumber);
                                            }
                                            //Get_RefDocRelatedData();
                                            //Set_ShippingControls();
                                            ViewState["ImageButtonClicked"] = false;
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
                                            if (hdfGroupTCDID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShippingOUCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCDCode);
                                            }
                                        }
                                    }
                                    break;


                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location:
                                    {
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdItemInformation.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["MM_TStockTransferNote_Detail_Row"];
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

                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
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

                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Remark].Controls[0] as TextBox));

                                                        }
                                                    }
                                                }
                                                Session["MM_TStockTransferNote_Detail_Row"] = null;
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
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["MM_TStockTransferNote_Detail_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdItemInformation_StorageSectionCode)
                                                {
                                                    //varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageSectionID].Controls[0] as RadNumericTextBox);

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
                                                    //varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_StockIsManagedInStorageBin].Controls[0] as CheckBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_9, varSearchComponent.Length);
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
                                                Session["MM_TStockTransferNote_Detail_Row"] = null;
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
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["MM_TStockTransferNote_Detail_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdItemInformation_StorageBinCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageBinID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageBinCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageBin].Controls[0] as TextBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    hdfSearchComponent.Value = "";
                                                    if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text != "")
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            if (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Remark1].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Remark].Controls[0] as TextBox));

                                                            }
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
                                                Session["MM_TStockTransferNote_Detail_Row"] = null;
                                            }

                                        }

                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote_OU:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote_Warehouse:
                                    {
                                        if (varSearchComponent[2].ToString() == txtSTNnumber.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfSTNID);
                                            varControlArrayList.Add(hdfReferenceID);
                                            varControlArrayList.Add(txtSTNnumber);
                                            varControlArrayList.Add(txtSTNDate);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            ViewState["StockTransferNoteID"] = hdfSTNID.Value;
                                            ViewState["ReferenceID"] = hdfReferenceID.Value;
                                            if (txtSTNnumber.Text != "")
                                            {
                                                ViewState["Search_From_TextChange"] = true;

                                                btnSearch_Click(sender, e);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCDCode);
                                            }
                                        }
                                        if (varSearchComponent[2].ToString() == txtReversalNumber.ID.ToString())
                                        {
                                            varControlArrayList.Add(txtReversalNumber);
                                            varControlArrayList.Add(txtReversalDate);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            ViewState["StockTransferNoteID"] = hdfSTNID.Value;
                                            ViewState["ReferenceID"] = hdfReferenceID.Value;
                                            if (txtReversalNumber.Text != "")
                                            {
                                                ViewState["Search_From_TextChange"] = true;

                                                btnSearch_Click(sender, e);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCDCode);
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

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                if (varGridSearchComponent[2] == grdItemInformation.ID)
                {
                    if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem))
                    {
                        ViewState["SearchComponentButtonClicked"] = true;
                        GridItemEventArgs e1 = (GridItemEventArgs)Session["MM_TStockTransferNote_Detail_Row"];

                        txtItem_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox), e);

                    }

                    if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom))
                    {
                        ViewState["ImageButtonClicked"] = true;
                        GridItemEventArgs e1 = (GridItemEventArgs)Session["MM_TStockTransferNote_Detail_Row"];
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
                        GridItemEventArgs e1 = (GridItemEventArgs)Session["MM_TStockTransferNote_Detail_Row"];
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
                        GridItemEventArgs e1 = (GridItemEventArgs)Session["MM_TStockTransferNote_Detail_Row"];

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
                        GridItemEventArgs e1 = (GridItemEventArgs)Session["MM_TStockTransferNote_Detail_Row"];
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            txtStorageBinCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageBinCode].Controls[0] as TextBox), e);
                        }
                        else
                        {
                            txtStorageBinCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageBin].Controls[0] as TextBox), e);
                        }


                    }

                }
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
            if ((sender as TextBox).ID == txtSTNDate.ID)
            {
                calSTNDate.VisibleDate = varDate;
                calSTNDate.SelectedDate = varDate;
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

     
        protected void calSTNDate_SelectionChanged(object sender, EventArgs e)
        {
            pceSTNDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, calSTNDate.SelectedDate.ToShortDateString()));
            Set_Focus_To_Next_Control(txtSTNDate);
        }

        protected void calEntryDate_SelectionChanged(object sender, EventArgs e)
        {
            pceEntryDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, calEntryDate.SelectedDate.ToShortDateString()));
            Set_Focus_To_Next_Control(txtEntryDate);
        }

        protected void calReversalDate_SelectionChanged(object sender, EventArgs e)
        {
            pceReversalDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, calReversalDate.SelectedDate.ToShortDateString()));
            Set_Focus_To_Next_Control(txtReversalDate);
        }

      

      
    }
}
