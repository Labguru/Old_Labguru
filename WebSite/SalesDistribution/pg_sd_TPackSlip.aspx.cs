using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using System.Data;
using System.Data.SqlClient;
using System.Collections;
using CrystalDecisions.CrystalReports.Engine;
using AjaxControlToolkit;

namespace DentaSoft.SalesDistribution
{
    public partial class pg_sd_TPackSlip : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_SD_TPackSlip = 0;
        const byte pconstDataSet_Table_SD_tpackslipdetail = 0;
        WS_DentaSoft.WS_Reports objWS_Report;
        //*** Changes required if module is different

        const string pconst_grdPackSlipDetail_Edit = "Edit";
        const string pconst_grdPackSlipDetail_Delete = "Delete";
        const string pconst_grdPackSlipDetail_SerialNo = "SerialNo";
        const string pconst_grdPackSlipDetail_PackSlipDetailID = "PackSlipDetailID";
        const string pconst_grdPackSlipDetail_ReferenceID = "ReferenceID";
        const string pconst_grdPackSlipDetail_PackSlipID = "PackSlipID";
        const string pconst_grdPackSlipDetail_DocRefSoftwareSubComponentID = "RefDocSoftwareSubComponentID";
        const string pconst_grdPackSlipDetail_DocRefID = "RefDocID";
        const string pconst_grdPackSlipDetail_DocRefReferenceID = "RefDocReferenceID";
        const string pconst_grdPackSlipDetail_DocRefDetailID = "RefDocDetailID";
        const string pconst_grdPackSlipDetail_DocRefNo = "RefDocInvoiceNo";
        const string pconst_grdPackSlipDetail_DocRefDate = "RefDocInvoiceDate";
        const string pconst_grdPackSlipDetail_ItemTypeID = "ItemNatureID#";
        const string pconst_grdPackSlipDetail_ItemID = "ItemID";
        //const string pconst_grdPackSlipDetail_ItemIDComp = "ItemID#";
        const string pconst_grdPackSlipDetail_ItemCode = "ItemCode";
        const string pconst_grdPackSlipDetail_Item = "Item";
        const string pconst_grdPackSlipDetail_ItemComp = "Item#";
        const string pconst_grdPackSlipDetail_Item1 = "Item1";
        const string pconst_grdPackSlipDetail_Item1Comp = "Item1#";
        const string pconst_grdPackSlipDetail_FromSO = "FromSO";
        const string pconst_grdPackslipDetail_CustomerPONo = "CustomerPONo";
        const string pconst_grdPackslipDetail_CustomerPONo1 = "CustomerPONo1";
        const string pconst_grdPackSlipDetail_UOMID = "UOMID#";
        const string pconst_grdPackSlipDetail_UOMCode = "UOMCode@";
        const string pconst_grdPackSlipDetail_UOM = "UOM";
        const string pconst_grdPackSlipDetail_DecimalAllowed = "DecimalAllowed";
        const string pconst_grdPackSlipDetail_ClassManagementID = "ClassManagementID";
        const string pconst_grdPackSlipDetail_ItemAttribute = "ItemAttribute";
        const string pconst_grdPackSlipDetail_ShippingQuantity = "ShippingUnits";
        const string pconst_grdPackSlipDetail_PackSlipQuantity = "PackSlipUnits#";
        const string pconst_grdPackSlipDetail_PendingQuantity = "PendingUnits";
        const string pconst_grdPackSlipDetail_BaseUOMRate = "BaseUOMRate";
        const string pconst_grdPackSlipDetail_AdhocRate = "AdhocRate";
        const string pconst_grdPackSlipDetail_StandardCost = "Cost";
        const string pconst_grdPackSlipDetail_NoOfCartons = "NoOfCartonOrBags";
        const string pconst_grdPackSlipDetail_Weight = "Weight";
        const string pconst_grdPackSlipDetail_NetWeight = "NetWeight";
        const string pconst_grdPackSlipDetail_GrossWeight = "GrossWeight";
        const string pconst_grdPackSlipDetail_OrganizationUnitID = "OrganizationUnitID";
        const string pconst_grdPackSlipDetail_OrganizationUnitCode = "OrganizationUnitCode@";
        const string pconst_grdPackSlipDetail_OrganizationUnit = "OrganizationUnit$$";
        const string pconst_grdPackSlipDetail_WarehouseID = "WarehouseID";
        const string pconst_grdPackSlipDetail_WarehouseCode = "WarehouseCode@";
        const string pconst_grdPackSlipDetail_Warehouse = "Warehouse$$";
        const string pconst_grdPackSlipDetail_StorageLocationIDComp = "StorageLocationID#";
        const string pconst_grdPackSlipDetail_StorageLocationID = "StorageLocationID";
        const string pconst_grdPackSlipDetail_StorageLocationCode = "StorageLocationCode@";
        const string pconst_grdPackSlipDetail_StorageLocation = "StorageLocation$$";

        const string pconst_grdPackSlipDetail_CustomerBranchID = "CustomerBranchID";
        const string pconst_grdPackSlipDetail_CustomerBranchCode = "CustomerBranchCode@";
        const string pconst_grdPackSlipDetail_CustomerBranch = "CustomerBranch$$";

        const string pconst_grdPackSlipDetail_StockStatusTypeIDComp = "StockStatusID#";
        const string pconst_grdPackSlipDetail_StockSubTypeIDComp = "StockSubTypeID#";
        const string pconst_grdPackSlipDetail_StockTypeIDComp = "StockTypeID#";
        const string pconst_grdPackSlipDetail_StockStatusTypeID = "StockStatusID";
        const string pconst_grdPackSlipDetail_StockSubTypeID = "StockSubTypeID";
        const string pconst_grdPackSlipDetail_StockTypeID = "StockTypeID";


        const string pconst_grdPackSlipDetail_PackWTInKG = "PackWTInKG#";



        const string pconst_grdPackSlipDetail_RequiredDate = "RequiredDate";


        const string pconst_grdPackSlipDetail_RefDocExchangeRate = "RefDocExchangeRate";
        const string pconst_grdPackSlipDetail_Remark = "Remark";
        const string pconst_grdPackSlipDetail_Remark1 = "Remark1";
        const string pconst_grdPackSlipDetail_Createdby = "Createdby";
        const string pconst_grdPackSlipDetail_CreationDate = "CreationDate";
        const string pconst_grdPackSlipDetail_ModifyBy = "ModifyBy";
        const string pconst_grdPackSlipDetail_ModificationDate = "ModificationDate";

        const int pconst_grdPackSlipDetail_ColIndex_Edit = 0;
        const int pconst_grdPackSlipDetail_ColIndex_Delete = 1;
        const int pconst_grdPackSlipDetail_ColIndex_SerialNo = 2;
        const int pconst_grdPackSlipDetail_ColIndex_PackSlipDetailID = 3;
        const int pconst_grdPackSlipDetail_ColIndex_ReferenceID = 4;
        const int pconst_grdPackSlipDetail_ColIndex_PackSlipID = 5;
        const int pconst_grdPackSlipDetail_ColIndex_RefDocSoftwareSubComponentID = 6;
        const int pconst_grdPackSlipDetail_ColIndex_RefDocID = 7;
        const int pconst_grdPackSlipDetail_ColIndex_RefDocReferenceID = 8;
        const int pconst_grdPackSlipDetail_ColIndex_RefDocDetailID = 9;
        const int pconst_grdPackSlipDetail_ColIndex_RefDocNo = 10;
        const int pconst_grdPackSlipDetail_ColIndex_RefDocDate = 11;
        const int pconst_grdPackSlipDetail_COlIndex_ItemTypeID = 12;
        const int pconst_grdPackSlipDetail_COlIndex_ItemType = 13;
        const int pconst_grdPackSlipDetail_ColIndex_ItemID = 14;
        const int pconst_grdPackSlipDetail_ColIndex_ItemCode = 15;
        const int pconst_grdPackSlipDetail_ColIndex_Item = 16;
        const int pconst_grdPackSlipDetail_ColIndex_Item1 = 17;
        const int pconst_grdPackSlipDetail_ColIndex_FromSO = 18;
        const int pconst_grdPackSlipDetail_ColIndex_CustomerPONo = 19;
        const int pconst_grdPackSlipDetail_ColIndex_CustomerPONo1 = 20;

        const int pconst_grdPackSlipDetail_ColIndex_UOMID = 21;
        const int pconst_grdPackSlipDetail_ColIndex_UOMCode = 22;
        const int pconst_grdPackSlipDetail_ColIndex_UOM = 23;
        const int pconst_grdPackSlipDetail_ColIndex_DecimalAllowed = 24;
        const int pconst_grdPackSlipDetail_ColIndex_ClassManagementID = 25;
        const int pconst_grdPackSlipDetail_ColIndex_ItemAttribute = 26;
        const int pconst_grdPackSlipDetail_ColIndex_ShippingQuantity = 27;
        const int pconst_grdPackSlipDetail_ColIndex_PackSlipQuantity = 28;
        const int pconst_grdPackSlipDetail_ColIndex_PendingQuantity = 29;
        //const int pconst_grdPackSlipDetail_ColIndex_PackWTInKG = 23;
        //const int pconst_grdPackSlipDetail_ColIndex_RequiredDate = 24;
        const int pconst_grdItemInformation_ColIndex_BaseUOMRate = 30;
        const int pconst_grdItemInformation_ColIndex_AdhocRate = 31;
        const int pconst_grdPackSlipDetail_ColIndex_Cost = 32;
        const int pconst_grdPackSlipDetail_ColIndex_NoOfCartons = 33;
        const int pconst_grdPackSlipDetail_ColIndex_Weight = 34;
        const int pconst_grdPackSlipDetail_ColIndex_NetWeight = 35;
        const int pconst_grdPackSlipDetail_ColIndex_GrossWeight = 36;

        const int pconst_grdPackSlipDetail_ColIndex_OrganizationUnitID = 37;
        const int pconst_grdPackSlipDetail_ColIndex_OrganizationUnitCode = 38;
        const int pconst_grdPackSlipDetail_ColIndex_OrganizationUnit = 39;
        const int pconst_grdPackSlipDetail_ColIndex_WarehouseID = 40;
        const int pconst_grdPackSlipDetail_ColIndex_WarehouseCode = 41;
        const int pconst_grdPackSlipDetail_ColIndex_Warehouse = 42;
        const int pconst_grdPackSlipDetail_ColIndex_StorageLocationID = 43;
        const int pconst_grdPackSlipDetail_ColIndex_StorageLocationCode = 44;
        const int pconst_grdPackSlipDetail_ColIndex_StorageLocation = 45;
        const int pconst_grdPackSlipDetail_ColIndex_CustomerBranchID = 46;
        const int pconst_grdPackSlipDetail_ColIndex_CustomerBranchCode = 47;
        const int pconst_grdPackSlipDetail_ColIndex_CustomerBranch = 48;
        const int pconst_grdPackSlipDetail_ColIndex_StockTypeID = 49;
        const int pconst_grdPackSlipDetail_ColIndex_StockType = 50;
        const int pconst_grdPackSlipDetail_ColIndex_StockSubTypeID = 51;
        const int pconst_grdPackSlipDetail_ColIndex_StockSubType = 52;
        const int pconst_grdPackSlipDetail_ColIndex_StockStatusTypeID = 53;
        const int pconst_grdPackSlipDetail_ColIndex_StockStatusType = 54;
        const int pconst_grdPackSlipDetail_ColIndex_RefDocExchangeRate = 55;
        const int pconst_grdPackSlipDetail_ColIndex_Remark = 56;
        const int pconst_grdPackSlipDetail_ColIndex_Remark1 = 57;
        const int pconst_grdPackSlipDetail_ColIndex_Createdby = 58;
        const int pconst_grdPackSlipDetail_ColIndex_CreationDate = 59;
        const int pconst_grdPackSlipDetail_ColIndex_ModifyBy = 60;
        const int pconst_grdPackSlipDetail_ColIndex_ModificationDate = 61;

        WS_MetaCube.WS_SalesDistribution objWS_SalesDistribution;
        WS_DentaSoft.WS_Common objWS_Common;
        WS_DentaSoft.WS_MaterialManagement objWS_MaterialManagement;
        int pvarDataSet_RowCounter;

        const byte varConstNewRow = 0;
        const byte varConstOrganizationUnit = 1;
        const byte varConstWarehouse = 2;
        const byte varConstStorageLocation = 3;
        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                rqfvOrganizationUnit.ErrorMessage = (ViewState["SD_TPackSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                rqfvOrganizationUnit1.ErrorMessage = (ViewState["SD_TPackSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                rqfvNumbeingType.ErrorMessage = (ViewState["SD_TPackSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvSaleOrganization.ErrorMessage = (ViewState["SD_TPackSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirty]["Description"].ToString();
                rqfvDistributionChannel.ErrorMessage = (ViewState["SD_TPackSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortySeven]["Description"].ToString();
                rqfvPackSlipNumber.ErrorMessage = (ViewState["SD_TPackSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvPackSlipDate.ErrorMessage = (ViewState["SD_TPackSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvstatus.ErrorMessage = (ViewState["SD_TPackSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString();
                rqfvRefDocType.ErrorMessage = (ViewState["SD_TPackSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString();
                rqfvRefDocType1.ErrorMessage = (ViewState["SD_TPackSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString();
                rqfvEntryDate.ErrorMessage = (ViewState["SD_TPackSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvCustomerCode.ErrorMessage = (ViewState["SD_TPackSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString();
                rqfvCustomerName.ErrorMessage = (ViewState["SD_TPackSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString();
                rqfvCustomertype.ErrorMessage = (ViewState["SD_TPackSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString();
                rqfvCurrency.ErrorMessage = (ViewState["SD_TPackSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyTwo]["Description"].ToString();
                rqfvReversalDate.ErrorMessage = (ViewState["SD_TPackSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forty]["Description"].ToString();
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
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["SD_TPackSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["SD_TPackSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton_Top, true);
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["SD_TPackSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["SD_TPackSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton, true);
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton, (ViewState["SD_TPackSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton_Top, (ViewState["SD_TPackSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
                Set_Navigate_Button();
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
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["SD_TPackSlip_DataSet"] == null ? null : (Session["SD_TPackSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TPackSlip]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["SD_TPackSlip_DataSet"] == null ? null : (Session["SD_TPackSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TPackSlip]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton_Top);

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }
        #endregion

        #region Saving_Validation


        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation_Print()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
            DataSet SQL_MyDataSet_Detail_Information;
            SQL_MyDataSet_Detail_Information = (DataSet)Session["SD_TPackSlip_DocumentDetail_Dataset"];

            byte varRetVal = 0;

            for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
            {
                if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPackSlipDetail_Delete]) == false)
                {

                    varRetVal = objWS_SalesDistribution.SD_TPackSlip_SavingValidations_Print(
                        Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemID"]),
                        Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UOMID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UOMID"]),
                        Convert.ToInt32(objLogin_Information.LoginCompanyID)
                        );

                    switch (varRetVal)
                    {
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyEight:
                            {
                                ajxmngr.Alert((ViewState["SD_TPackSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyEight]["Description"].ToString() +
                                    (ViewState["SD_TPackSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyNine]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdPackSlipDetail);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                    }
                }
            }

            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button enum_Operation_Button)
        {
            DataSet SQL_MyDataSet_Detail_Information;
            DataSet Sql_MyDataSet = (DataSet)Session["SD_TPackSlip_DataSet"];
            SQL_MyDataSet_Detail_Information = (DataSet)Session["SD_TPackSlip_DocumentDetail_Dataset"];
            objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
            objWS_Common = new WS_DentaSoft.WS_Common();
            DateTime varEffectiveFrom;
            DateTime varEffectiveTo;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize ? true : false), false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["SD_TPackSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                varEffectiveFrom = Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text));
                varEffectiveTo = Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text));

                byte varSituationID = (byte)BL_Common.Common.Enum_SituationID.None;
                if (Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time)
                {
                    varSituationID = (byte)BL_Common.Common.Enum_SituationID.One;
                }
                if (Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.Reverse)
                {
                    varSituationID = (byte)BL_Common.Common.Enum_SituationID.Two;
                }

                DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip)] as DataSet);
                if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip), Convert.ToInt32(ViewState["PackSlipID"]), Convert.ToInt32(ViewState["PackSlipReferenceID"]), varSituationID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnLanguage);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip)] = SQL_MyDataSet_MultiLanguage_Information;

                if (BL_Common.Form_Common_Method.TransactionDate_Validation(Session, ajxmngr, lblPackSlipDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpPackSlipDate.SelectedDate.ToString())), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToInt32(cmbNumberingType.SelectedValue), varEffectiveFrom, varEffectiveTo) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpPackSlipDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Form_Common_Method.EntryDate_Validation_New(Session, ajxmngr, lblEntryDate, lblPackSlipDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpEntryDate.SelectedDate.ToString())), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpPackSlipDate.SelectedDate.ToString()))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if ((enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Delete && Convert.ToByte(Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TPackSlip].Rows[(int)ViewState["DataSet_RowCounter"]]["StatusID"]) != Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh)))
                {
                    ajxmngr.Alert((ViewState["SD_TPackSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (Convert.ToBoolean(ViewState["ProperReference_GetDetail"]) == false)
                {
                    //*** Common Message Will come 
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GetDetail_NotUsed_Invalid_Reference]["Description"].ToString());
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (Convert.ToBoolean(ViewState["ProperRefAccordingToCurrency"]) == false)
                {
                    //*** Common Message Will come 
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GetDetail_NotUsed_Invalid_Reference]["Description"].ToString());
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPackSlipDetail_Delete]) == false)
                    {
                        if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPackSlipDetail_StorageLocationID]) == 0 || Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPackSlipDetail_StorageLocationID]).ToString() == null) && (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPackSlipDetail_OrganizationUnitID]) == 0 || Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPackSlipDetail_OrganizationUnitID]).ToString() == null) && (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPackSlipDetail_WarehouseID]) == 0 || Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPackSlipDetail_WarehouseID]).ToString() == null))
                        {
                            ajxmngr.Alert((ViewState["SD_TPackSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour]["Description"].ToString());
                            if (objLogin_Information.MultiLanguageSupported == true)
                            {
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdPackSlipDetail, i, pconst_grdPackSlipDetail_StorageLocationCode, true);
                            }
                            else
                            {
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdPackSlipDetail, i, pconst_grdPackSlipDetail_StorageLocation, true);
                            }
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                        if (Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemNatureID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.ADHOC))
                        {
                            if (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPackSlipDetail_AdhocRate]) == 0)
                            {
                                ajxmngr.Alert((ViewState["SD_TPackSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyThree]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdPackSlipDetail, i, pconst_grdPackSlipDetail_AdhocRate, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                            }
                        }

                    }
                }
                if (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Save || enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize)
                {

                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdPackSlipDetail, false) == false)
                    {
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["SD_TPackSlip_DocumentDetail_Dataset"] as DataSet).Tables[0], pconst_grdPackSlipDetail_ItemCode, pconst_grdPackSlipDetail_Delete, false) == false)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                        grdPackSlipDetail.Focus();
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdPackSlipDetail, SQL_MyDataSet_Detail_Information.Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdPackSlipDetail_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdPackSlipDetail_ColIndex_RefDocID, pconst_grdPackSlipDetail_ColIndex_RefDocSoftwareSubComponentID, pconst_grdPackSlipDetail_ColIndex_RefDocDetailID) == false)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdPackSlipDetail);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }



                    if ((enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize) || (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Save && (Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize))))
                    {
                        byte varRetVal = 0;
                        //int varIndex = 0;
                        varRetVal = objWS_SalesDistribution.SD_TPackSlip_SavingValidations(
                            Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                            Convert.ToInt32(hdfSoID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSoID.Value),
                            Convert.ToInt32(cmbBillingAddress.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbBillingAddress.SelectedValue),
                            Convert.ToInt32(cmbDeliveryAdd.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDeliveryAdd.SelectedValue)
                            );

                        switch (varRetVal)
                        {
                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen:
                                {
                                    ajxmngr.Alert((ViewState["SD_TPackSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString());
                                    if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                                    {
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPackSlipNumber);
                                    }
                                    else
                                    {
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                    }
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                                //break;

                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFour:
                                {
                                    ajxmngr.Alert((ViewState["SD_TPackSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFour]["Description"].ToString());
                                    if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                                    {
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesOrganizationCode);
                                    }
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                                //break;
                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySeven:
                                {
                                    ajxmngr.Alert((ViewState["SD_TPackSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySeven]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbBillingAddress);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyEight:
                                {
                                    ajxmngr.Alert((ViewState["SD_TPackSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyEight]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDeliveryAdd);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }

                        }
                        // new checking related to customer;
                        objWS_Common = new WS_DentaSoft.WS_Common();
                        if (Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value) != 0)
                        {

                            varRetVal = objWS_Common.Saving_Validation_For_Customer(BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value));

                            switch (varRetVal)
                            {
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Customer:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Customer]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomer);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                    //break;
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Customer_Delivery_Block:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Customer_Delivery_Block]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomer);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                    //break;
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomer);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                    //break;
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Customer_InvalidUser_Rights:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Customer_InvalidUser_Rights]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomer);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                    //break;
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Customer_Unavailable_OrgUnit:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Customer_Unavailable_OrgUnit]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomer);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                    //break;

                            }

                            if (Convert.ToInt32(hdfManufacturerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfManufacturerID.Value) != 0)
                            {
                                varRetVal = objWS_Common.Saving_Validation_For_Supplier(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment, Convert.ToInt32(hdfManufacturerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfManufacturerID.Value), Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value));

                                switch (varRetVal)
                                {
                                    case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Supplier:
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Supplier]["Description"].ToString());
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtManufacturerCode);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                    case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Supplier_InvalidUser_Rights:
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Supplier_InvalidUser_Rights]["Description"].ToString());
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtManufacturerCode);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                    case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Supplier_Unavailable_OrgUnit:
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Supplier_Unavailable_OrgUnit]["Description"].ToString());
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtManufacturerCode);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                }

                            }
                            ////<<<<<< check for customer credit limit
                            //objWS_Common = new WS_MetaCube.WS_Common();
                            //bool varValid;
                            //byte varOutPutSituationID = 0;
                            //decimal varAvaialableAmount = 0;
                            //objWS_Common.Check_Customer_Credit_Allowed(objLogin_Information.LoginCompanyID,
                            //Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                            //Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value),
                            //0,
                            //0,
                            //Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                            //BL_Common.Common.Const_Local_Exchange_Rate,
                            //0,
                            //Convert.ToByte(BL_Common.Common.Enum_SituationID.None), out varValid, out varAvaialableAmount, out varOutPutSituationID);


                            //switch (varOutPutSituationID)
                            //{
                            //    case (byte)BL_Common.Common.Enum_SituationID.One:
                            //        {
                            //            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CustomerCreditLimitExceeded_Company]["Description"].ToString() + varAvaialableAmount);
                            //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                            //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            //        }
                            //    case (byte)BL_Common.Common.Enum_SituationID.Two:
                            //        {
                            //            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CustomerCreditLimitExceeded_CG]["Description"].ToString() + varAvaialableAmount);
                            //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                            //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            //        }
                            //    case (byte)BL_Common.Common.Enum_SituationID.Three:
                            //        {
                            //            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CustomerCreditLimitExceeded_CC]["Description"].ToString() + varAvaialableAmount);
                            //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                            //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            //        }
                            //    case (byte)BL_Common.Common.Enum_SituationID.Four:
                            //        {
                            //            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CustomerCreditLimitExceeded_CG_CC]["Description"].ToString() + varAvaialableAmount);
                            //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                            //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            //        }
                            //    case (byte)BL_Common.Common.Enum_SituationID.Five:
                            //        {
                            //            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CustomerCreditLimitExceeded_Company_Customer]["Description"].ToString() + varAvaialableAmount);
                            //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                            //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                            //        }
                            //    case (byte)BL_Common.Common.Enum_SituationID.Six:
                            //        {
                            //            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CustomerCreditLimitExceeded_DC]["Description"].ToString() + varAvaialableAmount);
                            //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                            //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                            //        }
                            //    case (byte)BL_Common.Common.Enum_SituationID.Seven:
                            //        {
                            //            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(short)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CustomerCreditLimitExceeded_SO]["Description"].ToString() + varAvaialableAmount);
                            //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                            //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                            //        }
                            //    case (byte)BL_Common.Common.Enum_SituationID.Eight:
                            //        {
                            //            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(short)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CustomerCreditLimitExceeded_SO_DC]["Description"].ToString() + varAvaialableAmount);
                            //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                            //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                            //        }
                            //    case (byte)BL_Common.Common.Enum_SituationID.Nine:
                            //        {
                            //            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(short)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CustomerCreditLimitExceeded_CustomerBranch]["Description"].ToString() + varAvaialableAmount);
                            //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                            //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                            //        }
                            //    case (byte)BL_Common.Common.Enum_SituationID.Ten:
                            //        {
                            //            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(short)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CustomerCreditLimitExceeded_CustomerBranch_DC]["Description"].ToString() + varAvaialableAmount);
                            //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                            //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                            //        }
                            //    case (byte)BL_Common.Common.Enum_SituationID.Eleven:
                            //        {
                            //            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(short)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CustomerCreditLimitExceeded_CustomerBranch_SO]["Description"].ToString() + varAvaialableAmount);
                            //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                            //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                            //        }
                            //    case (byte)BL_Common.Common.Enum_SituationID.Twelve:
                            //        {
                            //            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(short)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CustomerCreditLimitExceeded_CustomerBranch_SO_DC]["Description"].ToString() + varAvaialableAmount);
                            //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                            //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            //        }
                            //    case (byte)BL_Common.Common.Enum_SituationID.Thirteen:
                            //        {
                            //            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(short)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CustomerCreditLimitExceeded_Customer]["Description"].ToString() + varAvaialableAmount);
                            //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                            //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            //        }
                            //}
                        }

                        //>>>>>>>

                        int varOutputRowCounter = 0;
                        decimal varMinimumRate = 0;
                        decimal varMaximumRate = 0;

                        varRetVal = objWS_Common.Saving_Validation(BL_Common.Common.Enum_GridType.EditDelete, BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip, (Session["SD_TPackSlip_DocumentDetail_Dataset"] as DataSet).Tables[pconstDataSet_Table_SD_tpackslipdetail], true, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpPackSlipDate.SelectedDate.ToString())), Convert.ToByte(objLogin_Information.LocalCurrencyID), Convert.ToInt32(ViewState["PackSlipReferenceID"]), 0, Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value), Convert.ToInt32(hdfSoID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSoID.Value), 0, 0, 0, 0, 0, 0, false, out varOutputRowCounter, out varMaximumRate, out varMinimumRate);

                        switch (varRetVal)
                        {
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Item:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Item]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdPackSlipDetail, varOutputRowCounter, pconst_grdPackSlipDetail_ItemCode, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_UserRights_For_Item:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_UserRights_For_Item]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdPackSlipDetail, varOutputRowCounter, pconst_grdPackSlipDetail_ItemCode, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemLocked:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemLocked]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdPackSlipDetail, varOutputRowCounter, pconst_grdPackSlipDetail_ItemCode, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                                //break;
                            //case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_ReceivingOrgUnit:
                            //    {
                            //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_ReceivingOrgUnit]["Description"].ToString());
                            //        BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdPackSlipDetail, varOutputRowCounter, pconst_grdPackSlipDetail_ItemCode, true);
                            //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            //    }
                            //case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_ReceivingWarehouse:
                            //    {
                            //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_ReceivingWarehouse]["Description"].ToString());
                            //        BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdPackSlipDetail, varOutputRowCounter, pconst_grdPackSlipDetail_ItemCode, true);
                            //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            //    }
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Unit_Of_Measure:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Unit_Of_Measure]["Description"].ToString());
                                    if (objLogin_Information.MultiLanguageSupported == true)
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdPackSlipDetail, varOutputRowCounter, pconst_grdPackSlipDetail_UOMCode, true);
                                    }
                                    else
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdPackSlipDetail, varOutputRowCounter, pconst_grdPackSlipDetail_UOM, true);
                                    }
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                               // break;

                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UOM_NotConvertible:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UOM_NotConvertible]["Description"].ToString());
                                    if (objLogin_Information.MultiLanguageSupported == true)
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdPackSlipDetail, varOutputRowCounter, pconst_grdPackSlipDetail_UOMCode, true);
                                    }
                                    else
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdPackSlipDetail, varOutputRowCounter, pconst_grdPackSlipDetail_UOM, true);
                                    }
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                                //break;

                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NotAllow_NegativeStock:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NotAllow_NegativeStock]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdPackSlipDetail, varOutputRowCounter, pconst_grdPackSlipDetail_PackSlipQuantity, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                                //reak;

                        }

                        // credit limit for all

                        objWS_Common = new WS_DentaSoft.WS_Common();
                        bool varValid;
                        byte varOutPutSituationID = 0;
                        decimal varAvaialableAmount = 0;
                        objWS_Common.Check_Customer_Credit_Allowed(objLogin_Information.LoginCompanyID,
                        Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                        Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value),
                        Convert.ToInt32(hdfSoID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSoID.Value),
                        Convert.ToInt32(hdfDistributionChannelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannelID.Value),
                        0,
                        1,
                        Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text),
                        Convert.ToByte(BL_Common.Common.Enum_SituationID.None), out varValid, out varAvaialableAmount, out varOutPutSituationID);


                        switch (varOutPutSituationID)
                        {
                            case (byte)BL_Common.Common.Enum_SituationID.One:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CustomerCreditLimitExceeded_Company]["Description"].ToString() + varAvaialableAmount);
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Common.Enum_SituationID.Two:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CustomerCreditLimitExceeded_CG]["Description"].ToString() + varAvaialableAmount);
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Common.Enum_SituationID.Three:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CustomerCreditLimitExceeded_CC]["Description"].ToString() + varAvaialableAmount);
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Common.Enum_SituationID.Four:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CustomerCreditLimitExceeded_CG_CC]["Description"].ToString() + varAvaialableAmount);
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Common.Enum_SituationID.Five:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CustomerCreditLimitExceeded_Company_Customer]["Description"].ToString() + varAvaialableAmount);
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                                }
                            case (byte)BL_Common.Common.Enum_SituationID.Six:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CustomerCreditLimitExceeded_DC]["Description"].ToString() + varAvaialableAmount);
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                                }
                            case (byte)BL_Common.Common.Enum_SituationID.Seven:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(short)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CustomerCreditLimitExceeded_SO]["Description"].ToString() + varAvaialableAmount);
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                                }
                            case (byte)BL_Common.Common.Enum_SituationID.Eight:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(short)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CustomerCreditLimitExceeded_SO_DC]["Description"].ToString() + varAvaialableAmount);
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                                }
                            case (byte)BL_Common.Common.Enum_SituationID.Nine:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(short)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CustomerCreditLimitExceeded_CustomerBranch]["Description"].ToString() + varAvaialableAmount);
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                                }
                            case (byte)BL_Common.Common.Enum_SituationID.Ten:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(short)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CustomerCreditLimitExceeded_CustomerBranch_DC]["Description"].ToString() + varAvaialableAmount);
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                                }
                            case (byte)BL_Common.Common.Enum_SituationID.Eleven:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(short)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CustomerCreditLimitExceeded_CustomerBranch_SO]["Description"].ToString() + varAvaialableAmount);
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                                }
                            case (byte)BL_Common.Common.Enum_SituationID.Twelve:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(short)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CustomerCreditLimitExceeded_CustomerBranch_SO_DC]["Description"].ToString() + varAvaialableAmount);
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Common.Enum_SituationID.Thirteen:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(short)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CustomerCreditLimitExceeded_Customer]["Description"].ToString() + varAvaialableAmount);
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                        }

                        bool varValidCredit;
                        byte varOutPutSituationIDCredit = 0;
                        decimal varAvaialableAmountCredit = 0;

                        // checking for customer and organization unit's single transaction amount limit..
                        if (objWS_Common.Check_Single_Transaction_Credit_Allowed(Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                            Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                            1,
                            Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text),
                            Convert.ToByte(BL_Common.Common.Enum_Auto_RM_ACC_CreditDocumentType.PackSlip),
                            out varValidCredit, out varOutPutSituationIDCredit, out varAvaialableAmountCredit) == false)
                        {
                            if (varOutPutSituationIDCredit == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                            {
                                // customer credit term has less limit for order invoice than net amount...   
                                ajxmngr.Alert((ViewState["SD_TPackSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyFour]["Description"].ToString() + " " + varAvaialableAmountCredit);
                            }
                            else if (varOutPutSituationIDCredit == Convert.ToByte(BL_Common.Common.Enum_SituationID.Two))
                            {
                                // OU credit term has less limit for order invoice than net amount...   
                                ajxmngr.Alert((ViewState["SD_TPackSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyFive]["Description"].ToString() + " " + varAvaialableAmountCredit);
                            }
                            else if (varOutPutSituationIDCredit == Convert.ToByte(BL_Common.Common.Enum_SituationID.Three))
                            {
                                // OU credit limit 
                                ajxmngr.Alert((ViewState["SD_TPackSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortySix]["Description"].ToString() + " " + varAvaialableAmountCredit);
                            }
                            //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNetAmount);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                        for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                        {
                            if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPackSlipDetail_Delete]) == false)
                            {
                                if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPackSlipDetail_StorageLocationID]) == 0 || Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPackSlipDetail_StorageLocationID]).ToString() == null) && (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPackSlipDetail_OrganizationUnitID]) == 0 || Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPackSlipDetail_OrganizationUnitID]).ToString() == null) && (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPackSlipDetail_WarehouseID]) == 0 || Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPackSlipDetail_WarehouseID]).ToString() == null))
                                {
                                    ajxmngr.Alert((ViewState["SD_TPackSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour]["Description"].ToString());
                                    if (objLogin_Information.MultiLanguageSupported == true)
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdPackSlipDetail, i, pconst_grdPackSlipDetail_StorageLocationCode, false);
                                    }
                                    else
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdPackSlipDetail, i, pconst_grdPackSlipDetail_StorageLocation, false);
                                    }
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }

                                varRetVal = objWS_SalesDistribution.SD_TPackSlip_SavingValidations_detail(
                                    Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                                    Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OrganizationUnitID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OrganizationUnitID"]),
                                    Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["WarehouseID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["WarehouseID"]),
                                    Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StorageLocationID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StorageLocationID"]),
                                    Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemID"]),
                                    Convert.ToInt32(ViewState["PackSlipReferenceID"].ToString() == "" ? objLogin_Information.LoginReferenceID : ViewState["PackSlipReferenceID"]),
                                    Convert.ToByte(objLogin_Information.LocalCurrencyID),
                                    Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_tpackslipdetail].Rows[i]["ItemNatureID"]),
                                    Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpPackSlipDate.SelectedDate.ToString())),
                                    Convert.ToInt32(ViewState["PackSlipID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["PackSlipID"]),
                                    Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue),
                                    Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocID"]),
                                    Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocReferenceID"]),
                                    Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocDetailID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocDetailID"]),
                                    Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UOMID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UOMID"]),
                                    Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PackSlipUnits"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PackSlipUnits"]),
                                    Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                                    Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue),
                                    Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)
                                     );

                                switch (varRetVal)
                                {
                                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen:
                                        {
                                            ajxmngr.Alert((ViewState["SD_TPackSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString());
                                            if (objLogin_Information.MultiLanguageSupported == true)
                                            {
                                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdPackSlipDetail, i, pconst_grdPackSlipDetail_OrganizationUnitCode, true);
                                            }
                                            else
                                            {
                                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdPackSlipDetail, i, pconst_grdPackSlipDetail_OrganizationUnit, true);
                                            }
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                        //break;
                                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven:
                                        {
                                            ajxmngr.Alert((ViewState["SD_TPackSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven]["Description"].ToString());
                                            if (objLogin_Information.MultiLanguageSupported == true)
                                            {
                                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdPackSlipDetail, i, pconst_grdPackSlipDetail_WarehouseCode, true);
                                            }
                                            else
                                            {
                                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdPackSlipDetail, i, pconst_grdPackSlipDetail_Warehouse, true);
                                            }
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                        //break;
                                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight:
                                        {
                                            ajxmngr.Alert((ViewState["SD_TPackSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight]["Description"].ToString());
                                            if (objLogin_Information.MultiLanguageSupported == true)
                                            {
                                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdPackSlipDetail, i, pconst_grdPackSlipDetail_StorageLocationCode, true);
                                            }
                                            else
                                            {
                                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdPackSlipDetail, i, pconst_grdPackSlipDetail_StorageLocation, true);
                                            }
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                        //break;

                                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne:
                                        {
                                            ajxmngr.Alert((ViewState["SD_TPackSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne]["Description"].ToString());
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdPackSlipDetail, i, pconst_grdPackSlipDetail_ItemCode, true);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                       // break;

                                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyTwo:
                                        {
                                            ajxmngr.Alert((ViewState["SD_TPackSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyTwo]["Description"].ToString());
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdPackSlipDetail, i, pconst_grdPackSlipDetail_ItemCode, true);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                       // break;

                                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyThree:
                                        {
                                            ajxmngr.Alert((ViewState["SD_TPackSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyThree]["Description"].ToString());
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdPackSlipDetail, i, pconst_grdPackSlipDetail_ItemCode, true);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                       // break;

                                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFive:
                                        {

                                            ajxmngr.Alert((ViewState["SD_TPackSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFive]["Description"].ToString());
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                        //break;
                                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySix:
                                        {
                                            ajxmngr.Alert((ViewState["SD_TPackSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySix]["Description"].ToString());
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdPackSlipDetail, i, pconst_grdPackSlipDetail_PackSlipQuantity, true);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                       // break;
                                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyNine:
                                        {
                                            ajxmngr.Alert((ViewState["SD_TPackSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyNine]["Description"].ToString());
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPackSlipNumber);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                        //break;
                                }
                            }
                        }
                    }


                    if ((cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse))))
                    {

                        if (dtpReversalDate.SelectedDate == null)
                        {
                            ajxmngr.Alert((ViewState["SD_TPackSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forty]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReversalDate);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                        if (BL_Common.Form_Common_Method.EntryDate_Validation_New(Session, ajxmngr, lblReversalDate, lblPackSlipDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpReversalDate.SelectedDate.ToString())), objLogin_Information.NullDate, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpPackSlipDate.SelectedDate.ToString()))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReversalDate);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                        if (BL_Common.Form_Common_Method.Check_Admin_MInformationLocking_For_Date(Convert.ToDateTime(dtpReversalDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpReversalDate.SelectedDate.ToString()))).Date, objLogin_Information.LoginReferenceID) == true)
                        {
                            ajxmngr.Alert(lblReversalDate.Text + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InformationLocking_Date_Clash]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReversalDate);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                        int varRetVal = 0;
                        varRetVal = objWS_SalesDistribution.SD_TPackSlip_SavingValidations_Reverse(Convert.ToInt32(ViewState["PackSlipID"]), Convert.ToInt32(ViewState["PackSlipReferenceID"]));
                        switch (varRetVal)
                        {
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Reference_Found_For_Invoice_Reverse:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Reference_Found_For_Invoice_Reverse]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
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
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }

        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varPackSlipID, int varReferenceID, string varFromRefDocNo, string varToRefDocNo, DateTime varFromRefDocDate, DateTime varToRefDocDate, byte varSituationID, bool varFromPageLoad, byte varCurrencyID)
        {                                                                                        //int varPackSlipID, int varReferenceID, short varRefDocSofwareSubComponentID, string varFromRefDocNo, string varToRefDocNo, DateTime varFromRefDocDate, DateTime varToRefDocDate, int varRefDocReferenceID, int varCustomerID, bool varFromPageLoad, bool varIsGetDetail)

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            try
            {
                //BL_Common.Grid_Common_Function.Clear_Grid(grdPackSlipDetail);
                if (varFromPageLoad == true && varPackSlipID == 0 && varSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdPackSlipDetail);
                    Session["SD_TPackSlip_DocumentDetail_Dataset"] = SQL_MyDataSet_Detail_Information;
                    Session["SD_TPackSlip_DocumentDetail_Dataset_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varPackSlipID == 0 && varFromPageLoad == false && varSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.None))
                {
                    (Session["SD_TPackSlip_DocumentDetail_Dataset"] as DataSet).Tables[0].Rows.Clear();
                    Session["SD_TPackSlip_DocumentDetail_Dataset_Original"] = (Session["SD_TPackSlip_DocumentDetail_Dataset"] as DataSet).Copy();
                }
                else
                {
                    objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();

                    returnVal = objWS_SalesDistribution.SD_TPackSlip_Search_Detail_Information(
                    Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                    0, varPackSlipID, varReferenceID,
                    Convert.ToInt16(cmbRefDocType.SelectedValue),
                    Convert.ToByte(cmbCustomerType.SelectedValue),
                    Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                    txtCustomerName.Text, Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                    txtDocumentNoFrom.Text, txtDocumentNoTo.Text,
                    varFromRefDocDate, varToRefDocDate, varSituationID, out SQL_MyDataSet_Detail_Information, out SQL_MyDataAdapter
                    );

                    if (returnVal == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        if (varSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                        {
                            CheckForExistingDataAndAddNew(SQL_MyDataSet_Detail_Information);
                        }
                        else
                        {
                            Session["SD_TPackSlip_DocumentDetail_Dataset"] = SQL_MyDataSet_Detail_Information;
                            Session["SD_TPackSlip_DocumentDetail_Dataset_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                        }
                    }
                    BL_Common.Grid_Common_Function.Set_Serial_Number((Session["SD_TPackSlip_DocumentDetail_Dataset"] as DataSet).Tables[0], pconst_grdPackSlipDetail_Edit, pconst_grdPackSlipDetail_Delete, pconst_grdPackSlipDetail_SerialNo);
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

        private void CheckForExistingDataAndAddNew(DataSet SQL_MyDataSet_Detail_Information)
        {
            DataRow dr_Old;
            DataRow[] dr_New = null;
            short varRefDocSoftwareSubComponentID;
            int varRefDocId, varRefDocRefID, varRefDocDetailID;
            DataSet SQL_MyDataSet_Detail_Information_Old = (Session["SD_TPackSlip_DocumentDetail_Dataset"] as DataSet).Copy();
            if (SQL_MyDataSet_Detail_Information_Old.Tables[0].Rows.Count > 0)//&& SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {

                    varRefDocSoftwareSubComponentID = Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPackSlipDetail_DocRefSoftwareSubComponentID]);
                    varRefDocId = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPackSlipDetail_DocRefID]);
                    varRefDocRefID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPackSlipDetail_DocRefReferenceID]);
                    varRefDocDetailID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPackSlipDetail_DocRefDetailID]);

                    if (SQL_MyDataSet_Detail_Information_Old.Tables[0].Select("RefDocSoftwareSubComponentID =" + varRefDocSoftwareSubComponentID + " and RefDocID=" + varRefDocId + " and RefDocReferenceID=" + varRefDocRefID + " and RefDocDetailID=" + varRefDocDetailID).Length == 0)
                    {
                        dr_New = SQL_MyDataSet_Detail_Information.Tables[0].Select("RefDocSoftwareSubComponentID =" + varRefDocSoftwareSubComponentID + " and RefDocID=" + varRefDocId + " and RefDocReferenceID=" + varRefDocRefID + " and RefDocDetailID=" + varRefDocDetailID);
                        dr_Old = SQL_MyDataSet_Detail_Information_Old.Tables[0].NewRow();
                        for (int j = 0; j < dr_New[0].ItemArray.Length; j++)
                        {
                            dr_Old[j] = dr_New[0].ItemArray[j];
                        }
                        SQL_MyDataSet_Detail_Information_Old.Tables[0].Rows.Add(dr_Old);
                    }
                }
                Session["SD_TPackSlip_DocumentDetail_Dataset"] = SQL_MyDataSet_Detail_Information_Old;
            }
            else
            {
                Session["SD_TPackSlip_DocumentDetail_Dataset"] = SQL_MyDataSet_Detail_Information;
            }


        }

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet(int varPackSlipID, int varReferenceID, string varFromRefDocNo, string varToRefDocNo, DateTime varFromRefDocDate, DateTime varToRefDocDate, byte varSituationID, bool varFromPageLoad, byte varCurrencyID)
        {
            try
            {
                if (Search_Detail_Information(varPackSlipID, varReferenceID, varFromRefDocNo, varToRefDocNo, varFromRefDocDate, varToRefDocDate, varSituationID, varFromPageLoad, varCurrencyID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdPackSlipDetail.DataSource = (DataSet)Session["SD_TPackSlip_DocumentDetail_Dataset"];
                    grdPackSlipDetail.DataBind();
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
                Sql_MyDataSet = (Session["SD_TPackSlip_DataSet"] as DataSet);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes

                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["StatusID"] = ViewState["StatusID"].ToString();
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["Transactionnumber"] = txtPackSlipNumber.Text.Trim();
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["Transactiondate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpPackSlipDate.SelectedDate.ToString()));
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"] = txtReferenceEntryNumber.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["EntryDate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpEntryDate.SelectedDate.ToString()));
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["CarrierDetail"] = txtCarrier.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["PackingDetail"] = txtPackingInfo.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["ContactPerson"] = txtContactPerson.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["OneTimeRegularID"] = Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue);
                if (Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["CustomerID"] = Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value);
                    Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["CustomerCode"] = txtCustomerCode.Text.Trim();
                    Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["Customer"] = txtCustomer.Text.Trim();

                    Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["CustomerBranchID"] = Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value);
                    Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["CustomerBranchCode"] = txtCustomerBranchCode.Text.Trim();
                    Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["CustomerBranch"] = txtCustomerBranch.Text.Trim();
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["Customer"] = txtCustomerName.Text.Trim();
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["CurrencyID"] = Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["RefDocSoftwaresubcomponentID"] = Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemark.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["VesselNo"] = txtVesselNo.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["PlaceOrPortOfLoading"] = txtPlaceOrPortOfLoading.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["PortOfDestination"] = txtPortOfDestination.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["FinalDestination"] = txtFinalDestination.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["TypesOfGoods"] = txtTypesOfGoods.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["BankDetailID"] = Convert.ToInt32(hdfBankID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["ManufacturerSupplierID"] = Convert.ToInt32(hdfManufacturerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfManufacturerID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["ManufacturerSupplierCode"] = txtManufacturerCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["ManufacturerSupplier"] = txtManufacturer.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["ShipperAsManufacturer"] = Convert.ToBoolean(chkShipperAsManufacturer.Checked);


                Sql_MyDataSet.AcceptChanges();
                Session["SD_TPackSlip_DataSet"] = Sql_MyDataSet;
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

                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, true, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, txtSalesOrganizationCode.Text.Trim(), false, true, txtSalesOrganizationCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, 0, txtSalesOrganizationCode.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);
                // test
                hdfSoID.Value = My_DataRow["ID"].ToString();
                txtSalesOrganizationCode.Text = My_DataRow["Code"].ToString();
                txtSODesc.Text = My_DataRow["Description"].ToString();

                hdfDistributionChannelID.Value = My_DataRow["DistributionChannelID"].ToString();
                txtDistributionChannelCode.Text = My_DataRow["DistributionChannelCode"].ToString();
                txtDistributionChannel.Text = My_DataRow["DistributionChannel"].ToString();

                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnitCode.Enabled = false;

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    txtNumberingSystem.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                }
                else
                {
                    txtNumberingSystem.Text = "";
                }
                Set_Numbering_System_ViewState();
                Set_Focus_To_Next_Control(txtOrganizationUnitCode);
            }
            else if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Sales_Organization_User))
            {
                hdfSoID.Value = objLogin_Information.LoginSalesOrganizationID.ToString();
                txtSalesOrganizationCode.Text = objLogin_Information.LoginSalesOrganizationCode;
                txtSODesc.Text = objLogin_Information.LoginSalesOrganization;

                txtSalesOrganizationCode.ReadOnly = false;
                imgbtnSOcode.Enabled = false;
            }
            else
            {
                txtOrganizationUnitCode.Text = "";
                txtOrganizationUnit.Text = "";
                hdfOrganizationUnitID.Value = "";
                hdfOUCalendarStartingDate.Value = "";
                txtOrganizationUnitCode.ReadOnly = false;
                imgbtnOrganizationUnitCode.Enabled = true;
                cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbNumberingType.Items.Clear();
                txtNumberingSystem.Text = "";

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        #region Clear_Page_Control

        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                ViewState["PackSlipID"] = 0;
                ViewState["PackSlipReferenceID"] = objLogin_Information.LoginReferenceID;
                ViewState["ConfirmationPostBack_GetDetail"] = true;
                ViewState["StatusID"] = 0;
                ViewState["ProperReference_GetDetail"] = false;

                cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                {
                    txtOrganizationUnitCode.Text = "";
                    txtOrganizationUnit.Text = "";
                    hdfOrganizationUnitID.Value = "";
                    hdfOUCalendarStartingDate.Value = "";
                    txtOrganizationUnitCode.ReadOnly = false;
                    imgbtnOrganizationUnitCode.Enabled = true;
                    cmbNumberingType.Items.Clear();
                }

                hdfNumberingID.Value = "";
                cmbNumberingType.Enabled = true;
                txtNumberingSystem.Text = "";
                cmbCurrency.SelectedValue = "";
                hdfSoID.Value = "";
                txtSalesOrganizationCode.Text = "";
                txtSODesc.Text = "";

                txtSalesOrganizationCode.ReadOnly = false;
                imgbtnSOcode.Enabled = true;

                hdfDistributionChannelID.Value = "";
                txtDistributionChannelCode.Text = "";
                txtDistributionChannel.Text = "";
                txtDistributionChannelCode.ReadOnly = false;
                imgbtnDistributionChannel.Enabled = true;

                hdfPackSlipNumber.Value = "";
                txtPackSlipNumber.Text = "";
                dtpPackSlipDate.SelectedDate = null;

                txtReferenceEntryNumber.Text = "";
                dtpEntryDate.SelectedDate = null;

                cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbRefDocType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbCustomerType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbCurrency.Enabled = true;
                hdfCustomerID.Value = "";
                txtCustomerCode.Text = "";
                txtCustomer.Text = "";

                hdfCustomerBranchID.Value = "";
                txtCustomerBranchCode.Text = "";
                txtCustomerBranch.Text = "";

                txtContactPerson.Text = "";
                txtCustomerName.Text = "";
                txtCarrier.Text = "";
                txtPackingInfo.Text = "";
                txtRemark.Text = "";

                hdfRefDocReferenceID.Value = "";
                hdfFromRefDocID.Value = "";
                txtDocumentNoFrom.Text = "";
                hdfToRefDocID.Value = "";
                txtDocumentNoTo.Text = "";
                dtpDocumentDateFrom.SelectedDate = null;
                dtpDocumentDateTo.SelectedDate = null;

                txtReversalNumber.Text = "";
                dtpReversalDate.SelectedDate = null;
                txtReversalRemark.Text = "";
                cmbRefDocType.Enabled = true;
                pnlCustomerInformation.Enabled = true;

                //Set_Calendar_Property(txtPackSlipDate, objLogin_Information.ServerDate);
                //Set_Calendar_Property(txtEntryDate, objLogin_Information.ServerDate);
                //Set_Calendar_Property(txtDocumentDateFrom, objLogin_Information.ServerDate);
                //Set_Calendar_Property(txtDocumentDateTo, objLogin_Information.ServerDate);
                //Set_Calendar_Property(txtReversalDate, objLogin_Information.ServerDate);

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModifyBy.Text = "";
                lblModificationDate.Text = "";
                lblAuthorizedBy.Text = "";
                lblAuthorizationDate.Text = "";
                lblReversedBy.Text = "";
                lblReversedDate.Text = "";

                txtVesselNo.Text = "";
                txtPortOfDestination.Text = "";
                txtPlaceOrPortOfLoading.Text = "";
                txtTypesOfGoods.Text = "";
                txtFinalDestination.Text = "";

                hdfBankID.Value = "";
                txtBankCode.Text = "";
                txtBank.Text = "";

                hdfManufacturerID.Value = "";
                txtManufacturerCode.Text = "";
                txtManufacturer.Text = "";

                chkShipperAsManufacturer.Checked = false;

                lblRecord.Text = "";
                txtRecord.Text = "";
                lblRecord_Top.Text = "";
                txtRecord_Top.Text = "";

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Value_To_DateTime_Controls();
                    Set_Default_Value_In_Controls();
                }
                else
                {
                    cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    txtNumberingSystem.Text = "";
                }

                SetLoginOrganizationUnitDetail();
                ReferenceDocType_Change();
                Set_Blank_Values();
                statusChanged();
                SetCustomerControl();
                Set_Control_Status_Wise();
                Session["SD_TPackSlip_DocumentDetail_Dataset"] = null;
                Session["SD_TPackSlip_DocumentDetail_Dataset_Original"] = null;
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["PackSlipID"]), Convert.ToInt32(ViewState["PackSlipReferenceID"]), "", "", objLogin_Information.NullDate, objLogin_Information.NullDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.None), true, 0);

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                ViewState["DocumentCurrencyID"] = "";
                ViewState["ProperRefAccordingToCurrency"] = true;
                //pnlReversalInfo.Enabled = true;

                Session["SD_TPackSlip_DataAdapter"] = null;
                Session["SD_TPackSlip_DataSet"] = null;
                ActivateRelatedButtons();
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip)] = null;
                Session[BL_Common.Common.Const_AddressContactInformation_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip)] = null;


                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip)] = null;
                Set_Focus_Page_Load();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                ViewState["StatusID"] = (Session["SD_TPackSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["StatusID"].ToString();
                ViewState["PackSlipID"] = (Session["SD_TPackSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["PackSlipID"].ToString();
                ViewState["PackSlipReferenceID"] = (Session["SD_TPackSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();
                cmbStatus.SelectedValue = ViewState["StatusID"].ToString();
                hdfOrganizationUnitID.Value = (Session["SD_TPackSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                txtOrganizationUnitCode.Text = (Session["SD_TPackSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"].ToString();
                txtOrganizationUnit.Text = (Session["SD_TPackSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["OrganizationUnit"].ToString();
                hdfOUCalendarStartingDate.Value = (Session["SD_TPackSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["OUCalendarStartingDate"].ToString();

                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnitCode.Enabled = false;

                hdfSoID.Value = (Session["SD_TPackSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["SalesOrganizationID"].ToString();
                txtSalesOrganizationCode.Text = (Session["SD_TPackSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["SalesOrganizationCode"].ToString();
                txtSODesc.Text = (Session["SD_TPackSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["SalesOrganization"].ToString();

                txtSalesOrganizationCode.ReadOnly = true;
                imgbtnSOcode.Enabled = false;

                hdfDistributionChannelID.Value = (Session["SD_TPackSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["DistributionChannelID"].ToString();
                txtDistributionChannelCode.Text = (Session["SD_TPackSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["DistributionChannelCode"].ToString();
                txtDistributionChannel.Text = (Session["SD_TPackSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["DistributionChannel"].ToString();

                txtDistributionChannelCode.ReadOnly = true;
                imgbtnDistributionChannel.Enabled = false;

                txtPackSlipNumber.Text = (Session["SD_TPackSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["TransactionNumber"].ToString();

                dtpPackSlipDate.SelectedDate = Convert.ToDateTime((Session["SD_TPackSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["TransactionDate"]);
                //Set_Calendar_Property(txtPackSlipDate, Convert.ToDateTime((Session["SD_TPackSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["TransactionDate"]));

                txtReferenceEntryNumber.Text = (Session["SD_TPackSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"].ToString();

                dtpEntryDate.SelectedDate = Convert.ToDateTime((Session["SD_TPackSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["EntryDate"]);
                //Set_Calendar_Property(txtEntryDate, Convert.ToDateTime((Session["SD_TPackSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["EntryDate"]));

                txtCarrier.Text = (Session["SD_TPackSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["CarrierDetail"].ToString();
                txtPackingInfo.Text = (Session["SD_TPackSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["PackingDetail"].ToString();

                cmbCustomerType.SelectedValue = (Session["SD_TPackSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["OneTimeRegularID"].ToString();
                ViewState["CustomerType"] = cmbCustomerType.SelectedValue;
                hdfCustomerID.Value = (Session["SD_TPackSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["CustomerID"].ToString();
                txtCustomerCode.Text = (Session["SD_TPackSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["CustomerCode"].ToString();
                cmbCurrency.SelectedValue = (Session["SD_TPackSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["CurrencyID"].ToString();
                ViewState["DocumentCurrencyID"] = cmbCurrency.SelectedValue;
                hdfCustomerBranchID.Value = (Session["SD_TPackSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["CustomerBranchID"].ToString();
                txtCustomerBranchCode.Text = (Session["SD_TPackSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["CustomerBranchCode"].ToString();
                txtCustomerBranch.Text = (Session["SD_TPackSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["CustomerBranch"].ToString();

                if (Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
                {
                    txtCustomerName.Text = (Session["SD_TPackSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["Customer"].ToString();
                    txtCustomer.Text = "";
                }
                else
                {
                    txtCustomer.Text = (Session["SD_TPackSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["Customer"].ToString();
                    txtCustomerName.Text = "";
                }

                txtContactPerson.Text = (Session["SD_TPackSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["ContactPerson"].ToString();

                cmbRefDocType.SelectedValue = (Session["SD_TPackSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["RefDocSoftwaresubcomponentID"].ToString();
                ViewState["RefDocumentType"] = cmbRefDocType.SelectedValue;
                ViewState["ProperReference_GetDetail"] = true;
                ViewState["ProperRefAccordingToCurrency"] = true;
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Set_Numbering_System_ViewState();
                }

                cmbNumberingType.SelectedValue = (Session["SD_TPackSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["NumberingsystemID"].ToString();
                txtNumberingSystem.Text = (Session["SD_TPackSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["Numberingsystem"].ToString();
                txtRemark.Text = (Session["SD_TPackSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["Remark"].ToString();

                txtVesselNo.Text = (Session["SD_TPackSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["VesselNo"].ToString();
                txtPlaceOrPortOfLoading.Text = (Session["SD_TPackSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["PlaceOrPortOfLoading"].ToString();
                txtPortOfDestination.Text = (Session["SD_TPackSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["PortOfDestination"].ToString();
                txtFinalDestination.Text = (Session["SD_TPackSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["FinalDestination"].ToString();
                txtTypesOfGoods.Text = (Session["SD_TPackSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["TypesOfGoods"].ToString();
                hdfBankID.Value = (Session["SD_TPackSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["BankDetailID"].ToString();
                txtBankCode.Text = (Session["SD_TPackSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["BankDetailCode"].ToString();
                txtBank.Text = (Session["SD_TPackSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["BankDetail"].ToString();

                hdfManufacturerID.Value = (Session["SD_TPackSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["ManufacturerSupplierID"].ToString();
                txtManufacturerCode.Text = (Session["SD_TPackSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["ManufacturerSupplierCode"].ToString();
                txtManufacturer.Text = (Session["SD_TPackSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["ManufacturerSupplier"].ToString();

                chkShipperAsManufacturer.Checked = Convert.ToBoolean((Session["SD_TPackSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["ShipperAsManufacturer"].ToString());
                //cmbNumberingType.Enabled = false;

                txtReversalNumber.Text = (Session["SD_TPackSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["ReversalTransactionnumber"].ToString();
                if ((Session["SD_TPackSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["ReversalTransactiondate"] == DBNull.Value)
                {
                    dtpReversalDate.SelectedDate = null;
                }
                else
                {
                    dtpReversalDate.SelectedDate = Convert.ToDateTime((Session["SD_TPackSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["ReversalTransactiondate"]);
                    //Set_Calendar_Property(txtReversalDate, Convert.ToDateTime((Session["SD_TPackSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["ReversalTransactiondate"]));
                }
                txtReversalRemark.Text = (Session["SD_TPackSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["ReversalRemark"].ToString();


                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip)] = null;


                SetCustomerControl();
                ReferenceDocType_Change();
                Set_Blank_Values();

                statusChanged();
                pnlCustomerInformation.Enabled = false;
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip)] = null;
                Session[BL_Common.Common.Const_AddressContactInformation_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip)] = null;
                ActivateRelatedButtons();
                Set_Control_Status_Wise();
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["PackSlipID"]), Convert.ToInt32(ViewState["PackSlipReferenceID"]), "", "", objLogin_Information.NullDate, objLogin_Information.NullDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.None), false, 0);

                lblCreatedBy.Text = (Session["SD_TPackSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (Session["SD_TPackSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                lblModifyBy.Text = (Session["SD_TPackSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (Session["SD_TPackSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());
                lblAuthorizedBy.Text = (Session["SD_TPackSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["AuthorizedBy"].ToString();
                lblAuthorizationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (Session["SD_TPackSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["AuthorizationDate"].ToString());
                lblReversedBy.Text = (Session["SD_TPackSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["ReversedBy"].ToString();
                lblReversedDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (Session["SD_TPackSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TPackSlip].Rows[pvarDataSet_RowCounter]["ReversedDate"].ToString());

                txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (Session["SD_TPackSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TPackSlip].Rows.Count.ToString());

                txtRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (Session["SD_TPackSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TPackSlip].Rows.Count.ToString());

                ViewState["ScreenInEditMode"] = true;
                //pnlReversalInfo.Enabled = false;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPackSlipNumber);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Delete_From_DataSet

        protected bool Delete_From_DataSet(DataSet Sql_MyDataSet)
        {
            bool varReturnVal = true;
            try
            {
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TPackSlip].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                varReturnVal = false;
            }
            return varReturnVal;
        }

        #endregion

        #region Numbering_Type_Defined

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Numbering_Type_Defined()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (cmbNumberingType.Items.Count == BL_Common.Common.Const_Numberingsystem_ItemCount)
            {
                txtNumberingSystem.Text = "";
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumberingSystemNotExists]["Description"].ToString());
                if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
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

        #region Set_Numbering_System_ViewState
        private void Set_Numbering_System_ViewState()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType ||
                cmbNumberingType.SelectedValue == "")
            {
                txtNumberingSystem.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
            }
            else if (Convert.ToInt32(cmbNumberingType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))
            {
                txtNumberingSystem.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                ViewState["AutomaticNumberingSystem"] = false;
                lblPackSlipNumber.Font.Bold = true;
                lblPackSlipNumber.Font.Italic = true;
                rqfvPackSlipNumber.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPackSlipNumber);
            }
            else
            {
                hdfEffectiveFrom.Value = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text;
                hdfEffectiveTo.Value = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text;
                txtNumberingSystem.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                ViewState["AutomaticNumberingSystem"] = true;
                lblPackSlipNumber.Font.Bold = false;
                lblPackSlipNumber.Font.Italic = false;
                rqfvPackSlipNumber.Enabled = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceEntryNumber);
            }
        }
        #endregion

        #region Set_Component_Search_Attribute

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip, txtPackSlipNumber, txtPackSlipNumber.ID, imgbtnPackSlipNumber.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "True", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtReversalNumber, txtReversalNumber.ID, imgbtnReversalNumber.ID, "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip_Reverse);
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnitCode.ID, "", 0, "");

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode, txtCustomerCode.ID, imgbtnCustomer.ID, "", 0, "");

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerBranchCode, txtCustomerBranchCode.ID, imgbtnCustomerBranch.ID, "", 0, "");


            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, txtSalesOrganizationCode, txtSalesOrganizationCode.ID, imgbtnSOcode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MDistributionChannel, txtDistributionChannelCode, txtDistributionChannelCode.ID, imgbtnDistributionChannel.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerName, txtCustomerName.ID, imgbtnCustomerName.ID, "", 0, "");

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, txtBankCode, txtBankCode.ID, imgbtnBank.ID, "", 0, "");
            // By Vikram
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtManufacturerCode, txtManufacturerCode.ID, imgbtnManufacturer.ID, "", 0, "");


            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtNumberingSystem, txtNumberingSystem.ID, "NOBUTTON", "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip);
        }
        #endregion

        #region Set_Attribute_For_Reference_Doc_Type
        protected void Set_Attribute_For_Reference_Doc_Type()
        {
            if (Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(cmbRefDocType.SelectedValue), txtDocumentNoFrom, txtDocumentNoFrom.ID, imgbtnDocumentFrom.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(cmbRefDocType.SelectedValue), txtDocumentNoTo, txtDocumentNoTo.ID, imgbtnDocumentTo.ID, "", 0, "");
            }
            else if (Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(cmbRefDocType.SelectedValue), txtDocumentNoFrom, txtDocumentNoFrom.ID, imgbtnDocumentFrom.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(cmbRefDocType.SelectedValue), txtDocumentNoTo, txtDocumentNoTo.ID, imgbtnDocumentTo.ID, "", 0, "");
            }
            else if (Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TItemLossInTransit))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(cmbRefDocType.SelectedValue), txtDocumentNoFrom, txtDocumentNoFrom.ID, imgbtnDocumentFrom.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(cmbRefDocType.SelectedValue), txtDocumentNoTo, txtDocumentNoTo.ID, imgbtnDocumentTo.ID, "", 0, "");
            }
        }
        #endregion

        #region Set_MultiLanguage_Attribute
        //protected void Set_MultiLanguage_Attribute()
        //{
        //    btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip) + ",'" + ViewState["PackSlipID"].ToString() + "','" + ViewState["PackSlipReferenceID"] + "',0,true,0)");
        //    btnLanguage_Top.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip) + ",'" + ViewState["PackSlipID"].ToString() + "','" + ViewState["PackSlipReferenceID"] + "',0,true,0)");
        //}

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            byte varSituationID = (byte)BL_Common.Common.Enum_SituationID.None;
            if (Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time)
            {
                varSituationID = (byte)BL_Common.Common.Enum_SituationID.One;
            }
            if (Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.Reverse)
            {
                varSituationID = (byte)BL_Common.Common.Enum_SituationID.Two;
            }
            //if (Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time && Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.Reverse)
            //{
            //    varSituationID = (byte)BL_Common.Common.Enum_SituationID.Three;
            //}
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip) + ",'" + ViewState["PackSlipID"].ToString() + "','" + ViewState["PackSlipReferenceID"] + "',0,true," + varSituationID + ")", true);
        }

        #endregion

        #region Fill_Combo

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReportType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip, objLogin_Information.LoginLanguageID, false);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReportType_Top, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip, objLogin_Information.LoginLanguageID, false);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbRefDocType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_RefDocType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip, objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCustomerType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Onetimeregular, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (byte)objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip), objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
        }

        #endregion

        #region Insert_Record

        private int Insert_Record(bool varFromAuthorized, out string varPackslipTransactionNumber)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();

            int varPackslipID = 0;
            int varPackslipReferenceID = 0;
            int varError_Number = 0;
            varPackslipTransactionNumber = "";

            try
            {

                varError_Number = objWS_SalesDistribution.SD_TPackSlip_Insert(
                    Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                    Convert.ToByte(cmbStatus.SelectedValue),
                    Convert.ToInt32(cmbNumberingType.SelectedValue),
                    Convert.ToInt32(hdfSoID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSoID.Value),
                    Convert.ToInt32(hdfDistributionChannelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannelID.Value),
                    txtPackSlipNumber.Text,
                    Convert.ToDateTime(dtpPackSlipDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpPackSlipDate.SelectedDate.ToString()))),
                    txtReferenceEntryNumber.Text, Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpEntryDate.SelectedDate.ToString()))),
                    txtReversalNumber.Text, Convert.ToDateTime(dtpReversalDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpReversalDate.SelectedDate.ToString()))),
                    Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue),
                    Convert.ToByte(cmbCustomerType.SelectedValue),
                    Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                    txtCustomerName.Text, Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                    Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value),
                    Convert.ToInt32(cmbBillingAddress.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbBillingAddress.SelectedValue),
                    Convert.ToInt32(cmbDeliveryAdd.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDeliveryAdd.SelectedValue),
                    chkSameAsBillingAdd.Checked,
                    txtContactPerson.Text,
                    txtCarrier.Text, txtPackingInfo.Text,
                    txtRemark.Text, txtReversalRemark.Text,
                    txtVesselNo.Text.Trim(), txtPlaceOrPortOfLoading.Text.Trim(), txtPortOfDestination.Text.Trim(), txtFinalDestination.Text.Trim(), txtTypesOfGoods.Text.Trim(),
                    Convert.ToInt32(hdfBankID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankID.Value),
                    Convert.ToInt32(hdfManufacturerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfManufacturerID.Value),
                    chkShipperAsManufacturer.Checked,
                    Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]),
                    out varPackslipTransactionNumber, out varPackslipID, out varPackslipReferenceID,
                    (Session["SD_TPackSlip_DocumentDetail_Dataset"] as DataSet),
                    Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip)] as DataSet,
                    ((Session[BL_Common.Common.Const_AddressContactInformation_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_AddressContactInformation_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip)] as DataSet)),
                    varFromAuthorized);

                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    ViewState["FromAuthorized"] = varFromAuthorized;
                    ViewState["PackslipTransactionNumber"] = varPackslipTransactionNumber;
                    BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Additional_Info]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                    ViewState["ConfirmationPostBack_Save"] = true;
                }
                else
                {
                    if (varFromAuthorized == false)
                    {
                        if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPackSlipNumber);
                        }
                        //else if (varError_Number == BL_Common.Common.Const_Primary_Key_Violation)
                        //{
                        //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PrimaryKeyContraintFail]["Description"].ToString());
                        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPackSlipNumber);
                        //}
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                        }
                    }
                }
            }
            catch
            {
                varError_Number = -1;
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
            }
            finally
            {
                objWS_SalesDistribution = null;
            }
            return varError_Number;
        }
        #endregion

        #region Update_Record

        private int Update_Record(bool varFromAuthorized)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
            int varError_Number = 0;
            DataSet Sql_MyDataSet = new DataSet();
            Sql_MyDataSet = (Session["SD_TPackSlip_DataSet"] as DataSet);

            try
            {
                varError_Number = objWS_SalesDistribution.SD_TPackSlip_Update(
                    Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                    Convert.ToInt32(ViewState["PackSlipID"].ToString()),
                    Convert.ToInt32(ViewState["PackSlipReferenceID"].ToString()),
                    txtPackSlipNumber.Text, Convert.ToDateTime(dtpPackSlipDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpPackSlipDate.SelectedDate.ToString()))),
                    txtReferenceEntryNumber.Text, Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpEntryDate.SelectedDate.ToString()))),
                    Convert.ToByte(cmbCustomerType.SelectedValue),
                    Convert.ToInt16(cmbRefDocType.SelectedValue),
                    Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                    txtCustomerName.Text, Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                    Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value),
                    Convert.ToInt32(cmbBillingAddress.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbBillingAddress.SelectedValue),
                    Convert.ToInt32(cmbDeliveryAdd.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDeliveryAdd.SelectedValue),
                    chkSameAsBillingAdd.Checked,
                    txtContactPerson.Text, txtCarrier.Text, txtPackingInfo.Text,
                    txtRemark.Text,
                    txtVesselNo.Text.Trim(), txtPlaceOrPortOfLoading.Text.Trim(), txtPortOfDestination.Text.Trim(), txtFinalDestination.Text.Trim(), txtTypesOfGoods.Text.Trim(),
                    Convert.ToInt32(hdfBankID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankID.Value),
                    Convert.ToInt32(hdfManufacturerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfManufacturerID.Value),
                    chkShipperAsManufacturer.Checked,
                    Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]),
                    (Session["SD_TPackSlip_DocumentDetail_Dataset"] as DataSet),
                    Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip)] as DataSet,
                    ((Session[BL_Common.Common.Const_AddressContactInformation_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_AddressContactInformation_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip)] as DataSet)),
                    varFromAuthorized);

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
                        Set_Operation_Button();
                        Session[BL_Common.Common.Const_ItemAttribute_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip)] = null;
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();

                    }
                    //$$$ If update into dataset is not sucessful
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
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPackSlipNumber);
                        }
                        //else if (varError_Number == BL_Common.Common.Const_Primary_Key_Violation)
                        //{
                        //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PrimaryKeyContraintFail]["Description"].ToString());
                        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPackSlipNumber);
                        //}
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                        }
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
                objWS_SalesDistribution = null;
            }
            return varError_Number;
        }

        #endregion

        #region Cancel_Record

        protected void Cancel_Record()
        {
            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip, Convert.ToInt32(ViewState["PackSlipID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["PackSlipID"]), Convert.ToInt32(ViewState["PackSlipReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["PackSlipReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled), 0, false, 0, null, null) == 0)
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

        #region Reverse_Record

        protected void Reverse_Record(object sender)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            string varOutputReversalTransactionNumber = "";
            int varError_Number = 0;
            varError_Number = BL_Common.Form_Common_Method.Update_Record_Status_Reverse(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip_Reverse, 0, Convert.ToInt32(ViewState["PackSlipID"]), Convert.ToInt32(ViewState["PackSlipReferenceID"]), 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), "", Convert.ToDateTime(dtpReversalDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpReversalDate.SelectedDate.ToString()))), txtReversalRemark.Text.Trim(), true, out varOutputReversalTransactionNumber, ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip)] as DataSet)));
            if (varError_Number == 0)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReversedSuccessfully_WithTransaction]["Description"].ToString();
                ((DataSet)Session["SD_TPackSlip_DataSet"]).Tables[pconstDataSet_Table_SD_TPackSlip].Rows[(int)ViewState["DataSet_RowCounter"]]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);
                ((DataSet)Session["SD_TPackSlip_DataSet"]).Tables[pconstDataSet_Table_SD_TPackSlip].Rows[(int)ViewState["DataSet_RowCounter"]]["ReversalTransactionNumber"] = varOutputReversalTransactionNumber;
                txtReversalNumber.Text = varOutputReversalTransactionNumber;
                ViewState["StatusID"] = cmbStatus.SelectedValue;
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

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        #region Activate_Related_Buttons

        private void ActivateRelatedButtons()
        {
            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                //lnkbtnUploadDocument.Enabled = true;
                //lnkbtnUploadDocument.Attributes.Add("OnClick", "Open_ScanDocument('" + Convert.ToInt32(ViewState["PackSlipID"]) + "','" + Convert.ToInt32(ViewState["PackSlipReferenceID"]) + "'," + (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip + "," + 0 + ")");
            }
            else
            {
                //lnkbtnUploadDocument.Enabled = false;
                //lnkbtnUploadDocument.Attributes.Remove("OnClick");
            }
        }
        #endregion


        protected void Page_Load(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Set_Date_In_Other_Language(Session, this);
            if (!Page.IsPostBack)
            {
                objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    SQL_MyScreenInitialInformation_DataSet = objWS_SalesDistribution.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["SD_TPackSlip_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    {
                        //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmTPackSlip);
                    }

                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip, hlnkHelp);

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    ViewState["IsGetDetail"] = false;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["PackSlipID"] = 0;
                    ViewState["PackSlipReferenceID"] = objLogin_Information.LoginReferenceID;
                    ViewState["ConfirmationPostBack_GetDetail"] = true;
                    ViewState["StatusID"] = 0;
                    ViewState["ProperReference_GetDetail"] = false;
                    ViewState["ProperRefAccordingToCurrency"] = true;
                    Fill_Combo();
                    Set_Validator_Error_Message();
                    //Set_Ref_Doc_Value_Customer_Wise();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Default_Value_In_Controls();
                    SetCustomerControl();
                    //Status_Changed();
                    statusChanged();
                    ReferenceDocType_Change();
                    Set_Blank_Values();
                    Set_Attribute_For_Reference_Doc_Type();

                    ActivateRelatedButtons();
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["PackSlipID"]), Convert.ToInt32(ViewState["PackSlipReferenceID"]), "", "", objLogin_Information.NullDate, objLogin_Information.NullDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.None), true, 0);
                    Set_Operation_Button();

                    if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                    {
                        grdPackSlipDetail.Columns[pconst_grdPackSlipDetail_ColIndex_Remark1].Visible = true;
                        grdPackSlipDetail.Columns[pconst_grdPackSlipDetail_ColIndex_CustomerPONo1].Visible = false;
                    }
                    else
                    {
                        grdPackSlipDetail.Columns[pconst_grdPackSlipDetail_ColIndex_Remark1].Visible = false;
                        grdPackSlipDetail.Columns[pconst_grdPackSlipDetail_ColIndex_CustomerPONo1].Visible = false;
                    }
                    Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                    if (Request["TransactionNumber"] != null)
                    {
                        ViewState["Search_From_TextChange"] = true;
                        txtPackSlipNumber.Text = Request["TransactionNumber"].ToString();
                        btnSearch_Click(sender, e);
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                }
                finally
                {
                    objWS_SalesDistribution = null;
                }
            }
        }

        #region Set_Focus_Page_Load

        private void Set_Focus_Page_Load()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPackSlipNumber);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        #endregion

        #region Operation Button

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            objWS_Report = new WS_DentaSoft.WS_Reports();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            ReportDocument myReportDocument = new ReportDocument();
            if (Convert.ToByte(cmbReportType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_MM_ReportType.Format1))
            {
                if (Saving_Validation_Print() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_sd_TPackslip_Format1.rpt"));
                    if (objWS_Report.Pack_Slip(Session, this, myReportDocument, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(ViewState["PackSlipID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["PackSlipID"]),
                Convert.ToByte(cmbReportType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReportType.SelectedValue), Convert.ToInt32(ViewState["PackSlipReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["PackSlipReferenceID"])) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
                        return;
                    }
                }
            }
            else
            {
                myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_sd_TPack_Slip.rpt"));
                if (objWS_Report.Pack_Slip(Session, this, myReportDocument, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(ViewState["PackSlipID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["PackSlipID"]),
                Convert.ToByte(cmbReportType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReportType.SelectedValue), Convert.ToInt32(ViewState["PackSlipReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["PackSlipReferenceID"])) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
                    return;
                }
            }
            //if (objWS_Report.Pack_Slip(Session, this, myReportDocument, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(ViewState["PackSlipID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["PackSlipID"]),
            //    Convert.ToByte(cmbReportType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReportType.SelectedValue), Convert.ToInt32(ViewState["PackSlipReferenceID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["PackSlipReferenceID"])) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            //{
            //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
            //    return;
            //}

        }


        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();

                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    string varPackslipTransactionNumber;
                    int varError_Number = 0;

                    try
                    {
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
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPackSlipNumber);
                                        }
                                        Set_Focus_Page_Load();
                                    }
                                    else
                                    {
                                        varError_Number = Insert_Record(false, out varPackslipTransactionNumber);
                                    }
                                }
                                break;
                            //case (byte)BL_Common.Common.Enum_Common_Status.Reverse:
                            //    {
                            //        if ((bool)ViewState["ScreenInEditMode"] == true)
                            //        {
                            //            varError_Number = Update_Record(false);
                            //            if (varError_Number == 0)
                            //            {
                            //                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReversedSuccessfully]["Description"].ToString();
                            //            }
                            //            else
                            //            {
                            //                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReversedFailed]["Description"].ToString());
                            //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPackSlipNumber);
                            //            }
                            //        }
                            //        else
                            //        {
                            //            varError_Number = Insert_Record(false, out varPackslipTransactionNumber);
                            //        }
                            //    }
                            //    break;

                            case (byte)BL_Common.Common.Enum_Common_Status.Reverse:
                                {
                                    Reverse_Record(sender);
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

                        }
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
                        objWS_SalesDistribution = null;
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
                    string varPackSlipTransactionNumber = "";
                    try
                    {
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
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPackSlipNumber);
                                    }
                                }
                                else
                                {
                                    varError_Number = Insert_Record(true, out varPackSlipTransactionNumber);
                                    if (varError_Number == 0)
                                    {
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + varPackSlipTransactionNumber;
                                    }
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Fail]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPackSlipNumber);
                                    }
                                }
                                break;

                        }
                    }
                    catch
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendmentFail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSaveAndAuthorize);
                    }
                    finally
                    {
                        objWS_SalesDistribution = null;
                    }
                }
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();

            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {

                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_SalesDistribution.SD_TPackSlip_Search(0, 0, 0, 0, 0, 0, txtPackSlipNumber.Text, objLogin_Information.NullDate, "", objLogin_Information.NullDate, "", objLogin_Information.NullDate, 0, 0, 0, "", 0, 0, "", "", "", "", "", "", "", "", "", "", 0, 0, out Sql_MyDataSet, out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                else if (Convert.ToBoolean(ViewState["Search_From_Reversal_TextChange"]) == true)
                {
                    SearchResult = objWS_SalesDistribution.SD_TPackSlip_Search(0, 0, 0, 0, 0, 0, "", objLogin_Information.NullDate, "", objLogin_Information.NullDate, txtReversalNumber.Text.Trim(), objLogin_Information.NullDate, 0, 0, 0, "", 0, 0, "", "", "", "", "", "", "", "", "", "", 0, 0, out Sql_MyDataSet, out SQL_MyDataAdapter);
                    ViewState["Search_From_Reversal_TextChange"] = false;
                }
                else
                {

                    SearchResult = objWS_SalesDistribution.SD_TPackSlip_Search(
                        Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                        0, Convert.ToByte(cmbStatus.SelectedValue),
                        Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue),
                        Convert.ToInt32(hdfSoID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSoID.Value),
                        Convert.ToInt32(hdfDistributionChannelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannelID.Value),
                        txtPackSlipNumber.Text, Convert.ToDateTime(dtpPackSlipDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpPackSlipDate.SelectedDate.ToString()))),
                        txtReferenceEntryNumber.Text, Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpEntryDate.SelectedDate.ToString()))),
                        txtReversalNumber.Text, objLogin_Information.NullDate,
                        Convert.ToInt16(cmbRefDocType.SelectedValue),
                        Convert.ToByte(cmbCustomerType.SelectedValue),
                        Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                        txtCustomerName.Text, Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                        Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value),
                        txtContactPerson.Text, txtCarrier.Text, txtPackingInfo.Text,
                        txtRemark.Text, txtReversalRemark.Text,
                        txtVesselNo.Text.Trim(), txtPlaceOrPortOfLoading.Text.Trim(), txtPortOfDestination.Text.Trim(), txtFinalDestination.Text.Trim(), txtTypesOfGoods.Text.Trim(),
                        Convert.ToInt32(hdfBankID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankID.Value),
                        Convert.ToInt32(hdfManufacturerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfManufacturerID.Value),
                        out Sql_MyDataSet, out SQL_MyDataAdapter);
                }

                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["SD_TPackSlip_DataSet"] = Sql_MyDataSet;
                    Session["SD_TPackSlip_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();

                    lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TPackSlip].Rows.Count.ToString()) + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPackSlipNumber);
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSearch);
            }
            finally
            {
                objWS_SalesDistribution = null;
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
                objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
                int varError_Number = 0;

                DataSet Sql_MyDataSet = new DataSet();

                try
                {
                    Sql_MyDataSet = (Session["SD_TPackSlip_DataSet"] as DataSet);
                    int varTotalCount = (Session["SD_TPackSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TPackSlip].Rows.Count;
                    int varDeletedPackSlipID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TPackSlip].Rows[(int)ViewState["DataSet_RowCounter"]]["PackSlipID"]);
                    int varDeletedReferenceID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TPackSlip].Rows[(int)ViewState["DataSet_RowCounter"]]["ReferenceID"]);


                    if (Delete_From_DataSet(Sql_MyDataSet))
                    {
                        varError_Number = objWS_SalesDistribution.SD_TPackSlip_Delete(varDeletedPackSlipID, varDeletedReferenceID);

                        if (varError_Number == 0)
                        {
                            Sql_MyDataSet.AcceptChanges();
                            Session["SD_TPackSlip_DataSet"] = Sql_MyDataSet;

                            if ((varTotalCount == 1) && ((int)ViewState["DataSet_RowCounter"] == BL_Common.Common.Const_On_First_Record))
                            {
                                Clear_Page_Control();
                                Set_Operation_Button();
                            }
                            else
                            {
                                if (varTotalCount == ((int)ViewState["DataSet_RowCounter"] + 1))
                                {
                                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                                }
                                Set_Control_Value_From_DataSet();
                                Set_Navigate_Button();
                            }
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                        }
                        else
                        {
                            if (varError_Number == BL_Common.Common.Const_Foreign_Key_Violation)
                            {
                                Sql_MyDataSet.RejectChanges();
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteKey]["Description"].ToString());
                            }
                            else
                            {
                                Sql_MyDataSet.RejectChanges();
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                            }
                        }
                    }
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                    }
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                }
                finally
                {
                    objWS_SalesDistribution = null;
                    Sql_MyDataSet = null;
                }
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
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["SD_TPackSlip_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);


                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TPackSlip].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["SD_TPackSlip_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TPackSlip].Rows.Count)
                        {
                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                        }
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();

                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TPackSlip].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                    }
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    }
                }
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

        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                ViewState["DocumentCurrencyID"] = Convert.ToByte(cmbCurrency.SelectedValue);
                if ((Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value) != 0) || (txtCustomerName.Text != ""))
                {
                    ViewState["ProperReference_GetDetail"] = true;
                    ViewState["ProperRefAccordingToCurrency"] = true;
                    Set_Grid_Value_From_DataSet(0, objLogin_Information.LoginReferenceID,
                            txtDocumentNoFrom.Text.Trim(), txtDocumentNoTo.Text.Trim(),
                            Convert.ToDateTime(dtpDocumentDateFrom.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpDocumentDateFrom.SelectedDate.ToString()))),
                            Convert.ToDateTime(dtpDocumentDateTo.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpDocumentDateTo.SelectedDate.ToString()))),
                            Convert.ToByte(BL_Common.Common.Enum_SituationID.One), false, Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue));

                    ViewState["RefDocumentType"] = cmbRefDocType.SelectedValue;
                    ViewState["RefDocIDFrom"] = hdfFromRefDocID.Value;
                    ViewState["RefDocRefID"] = hdfRefDocReferenceID.Value;
                    ViewState["RefDocumentNoFrom"] = txtDocumentNoFrom.Text;
                    ViewState["RefDocumentDateFrom"] = dtpDocumentDateFrom.SelectedDate;

                    ViewState["RefDocIDTo"] = hdfToRefDocID.Value;
                    ViewState["RefDocRefID"] = hdfRefDocReferenceID.Value;
                    ViewState["RefDocumentNoTo"] = txtDocumentNoTo.Text;
                    ViewState["RefDocumentToDate"] = dtpDocumentDateTo.SelectedDate;

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);

                    ////if (hdfFromRefDocID.Value != "" || hdfToRefDocID.Value != "" || hdfRefDocReferenceID.Value != "" || dtpDocumentDateFrom.Text != "" || dtpDocumentDateTo.Text != "")
                    //{
                    //    if (hdfRefDocReferenceID.Value == "")
                    //    {
                    //        hdfRefDocReferenceID.Value = Convert.ToInt32(objLogin_Information.LoginReferenceID).ToString();
                    //    }
                    //    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["PackSlipID"]), Convert.ToInt32(ViewState["PackSlipReferenceID"]), Convert.ToInt16(cmbRefDocType.SelectedValue), txtDocumentNoFrom.Text.Trim(), txtDocumentNoTo.Text.Trim(), Convert.ToDateTime(dtpDocumentDateFrom.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(dtpDocumentDateFrom.Text)), Convert.ToDateTime(dtpDocumentDateTo.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(dtpDocumentDateTo.Text)), Convert.ToInt32(hdfRefDocReferenceID.Value), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), false, true);
                    //    grdPackSlipDetail.Rebind();
                    //}
                }
                else
                {
                    ajxmngr.Alert((ViewState["SD_TPackSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);

                }
            }
            catch
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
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
            try
            {
                varMoveToRecordCounter = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtRecord.Text)) - 1;


                if (((varMoveToRecordCounter + 1) <= (Session["SD_TPackSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TPackSlip].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtRecord.Text)) - 1;
                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveDesiredRecord]["Description"].ToString();
                }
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
        #endregion

        #region Combo SelectedIndexChanged
        protected void cmbNumberingType_SelectedIndexChanged(object sender, EventArgs e)
        {
            //txtNumberingSystem.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
            //if (cmbNumberingType.SelectedValue == Convert.ToString((int)BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))
            //{
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPackSlipNumber);
            //}
            //else
            //{
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPackSlipDate);
            //}
            Set_Numbering_System_ViewState();
        }

        protected void cmbItemType_SelectedIndexChanged(object sender, EventArgs e)
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;

            if ((sender as RadComboBox).SelectedValue != "" && (sender as RadComboBox).SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                if (Convert.ToByte((sender as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
                {
                    //grdPackSlipDetail.Columns[pconst_grdPackSlipDetail_ColIndex_ItemID].UniqueName = pconst_grdPackSlipDetail_ItemIDComp;
                    grdPackSlipDetail.Columns[pconst_grdPackSlipDetail_ColIndex_Item].UniqueName = pconst_grdPackSlipDetail_Item;
                    grdPackSlipDetail.Columns[pconst_grdPackSlipDetail_ColIndex_Item1].UniqueName = pconst_grdPackSlipDetail_Item1;
                    grdPackSlipDetail.Columns[pconst_grdPackSlipDetail_ColIndex_StockStatusTypeID].UniqueName = pconst_grdPackSlipDetail_StockStatusTypeIDComp;
                    grdPackSlipDetail.Columns[pconst_grdPackSlipDetail_ColIndex_StockSubTypeID].UniqueName = pconst_grdPackSlipDetail_StockSubTypeIDComp;
                    grdPackSlipDetail.Columns[pconst_grdPackSlipDetail_ColIndex_StockTypeID].UniqueName = pconst_grdPackSlipDetail_StockTypeIDComp;

                    (varGridEditableItem[pconst_grdPackSlipDetail_ItemCode].Controls[0] as TextBox).ReadOnly = false;
                    (varGridEditableItem[pconst_grdPackSlipDetail_Item].Controls[0] as TextBox).ReadOnly = true;
                    (varGridEditableItem[pconst_grdPackSlipDetail_Item].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdPackSlipDetail_Item1].Controls[0] as TextBox).ReadOnly = true;
                    (varGridEditableItem[pconst_grdPackSlipDetail_Item1].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdPackSlipDetail_ItemCode].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                    (varGridEditableItem[pconst_grdPackSlipDetail_Item].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    (varGridEditableItem[pconst_grdPackSlipDetail_Item1].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    (varGridEditableItem[pconst_grdPackSlipDetail_StockTypeIDComp].Controls[0] as RadComboBox).Enabled = true;
                    (varGridEditableItem[pconst_grdPackSlipDetail_StockSubTypeIDComp].Controls[0] as RadComboBox).Enabled = true;
                    (varGridEditableItem[pconst_grdPackSlipDetail_StockStatusTypeIDComp].Controls[0] as RadComboBox).Enabled = true;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdPackSlipDetail_ItemCode].Controls[0] as TextBox));

                    if ((varGridEditableItem[pconst_grdPackSlipDetail_StockSubTypeIDComp].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || (varGridEditableItem[pconst_grdPackSlipDetail_StockSubTypeIDComp].Controls[0] as RadComboBox).SelectedValue == "")
                    {
                        (varGridEditableItem[pconst_grdPackSlipDetail_StockSubTypeIDComp].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stocktype_stocksubtype_mapping);
                    }
                    if ((varGridEditableItem[pconst_grdPackSlipDetail_StockStatusTypeIDComp].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || (varGridEditableItem[pconst_grdPackSlipDetail_StockStatusTypeIDComp].Controls[0] as RadComboBox).SelectedValue == "")
                    {
                        (varGridEditableItem[pconst_grdPackSlipDetail_StockStatusTypeIDComp].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stockstatus);
                    }
                    if ((varGridEditableItem[pconst_grdPackSlipDetail_StockTypeIDComp].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || (varGridEditableItem[pconst_grdPackSlipDetail_StockTypeIDComp].Controls[0] as RadComboBox).SelectedValue == "")
                    {
                        (varGridEditableItem[pconst_grdPackSlipDetail_StockTypeIDComp].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stocktype);
                    }
                }
                else
                {
                    grdPackSlipDetail.Columns[pconst_grdPackSlipDetail_ColIndex_ItemID].UniqueName = pconst_grdPackSlipDetail_ItemID;
                    grdPackSlipDetail.Columns[pconst_grdPackSlipDetail_ColIndex_StockStatusTypeID].UniqueName = pconst_grdPackSlipDetail_StockStatusTypeID;
                    grdPackSlipDetail.Columns[pconst_grdPackSlipDetail_ColIndex_StockSubTypeID].UniqueName = pconst_grdPackSlipDetail_StockSubTypeID;
                    grdPackSlipDetail.Columns[pconst_grdPackSlipDetail_ColIndex_StockTypeID].UniqueName = pconst_grdPackSlipDetail_StockTypeID;

                    (varGridEditableItem[pconst_grdPackSlipDetail_ItemID].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdPackSlipDetail_ItemCode].Controls[0] as TextBox).Text = "";

                    (varGridEditableItem[pconst_grdPackSlipDetail_StockTypeID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    (varGridEditableItem[pconst_grdPackSlipDetail_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    (varGridEditableItem[pconst_grdPackSlipDetail_StockStatusTypeID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                    (varGridEditableItem[pconst_grdPackSlipDetail_ItemCode].Controls[0] as TextBox).ReadOnly = true;
                    (varGridEditableItem[pconst_grdPackSlipDetail_StockTypeID].Controls[0] as RadComboBox).Enabled = false;
                    (varGridEditableItem[pconst_grdPackSlipDetail_StockSubTypeID].Controls[0] as RadComboBox).Enabled = false;
                    (varGridEditableItem[pconst_grdPackSlipDetail_StockStatusTypeID].Controls[0] as RadComboBox).Enabled = false;
                    (varGridEditableItem[pconst_grdPackSlipDetail_ItemCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                    {//Arabic
                        grdPackSlipDetail.Columns[pconst_grdPackSlipDetail_ColIndex_Item].UniqueName = pconst_grdPackSlipDetail_Item;
                        grdPackSlipDetail.Columns[pconst_grdPackSlipDetail_ColIndex_Item1].UniqueName = pconst_grdPackSlipDetail_Item1Comp;


                        (varGridEditableItem[pconst_grdPackSlipDetail_Item].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[pconst_grdPackSlipDetail_Item1Comp].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[pconst_grdPackSlipDetail_Item].Controls[0] as TextBox).ReadOnly = false;
                        (varGridEditableItem[pconst_grdPackSlipDetail_Item1Comp].Controls[0] as TextBox).ReadOnly = false;
                        (varGridEditableItem[pconst_grdPackSlipDetail_Item].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                        (varGridEditableItem[pconst_grdPackSlipDetail_Item1Comp].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdPackSlipDetail_Item].Controls[0] as TextBox));
                    }
                    else
                    {
                        grdPackSlipDetail.Columns[pconst_grdPackSlipDetail_ColIndex_Item].UniqueName = pconst_grdPackSlipDetail_ItemComp;
                        grdPackSlipDetail.Columns[pconst_grdPackSlipDetail_ColIndex_Item1].UniqueName = pconst_grdPackSlipDetail_Item1;

                        (varGridEditableItem[pconst_grdPackSlipDetail_ItemComp].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[pconst_grdPackSlipDetail_Item1].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[pconst_grdPackSlipDetail_ItemComp].Controls[0] as TextBox).ReadOnly = false;
                        (varGridEditableItem[pconst_grdPackSlipDetail_Item1].Controls[0] as TextBox).ReadOnly = false;
                        (varGridEditableItem[pconst_grdPackSlipDetail_ItemComp].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                        (varGridEditableItem[pconst_grdPackSlipDetail_Item1].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdPackSlipDetail_ItemComp].Controls[0] as TextBox));
                    }

                }
            }
            else
            {
                grdPackSlipDetail.Columns[pconst_grdPackSlipDetail_ColIndex_ItemID].UniqueName = pconst_grdPackSlipDetail_ItemID;
                grdPackSlipDetail.Columns[pconst_grdPackSlipDetail_ColIndex_Item].UniqueName = pconst_grdPackSlipDetail_Item;
                grdPackSlipDetail.Columns[pconst_grdPackSlipDetail_ColIndex_Item1].UniqueName = pconst_grdPackSlipDetail_Item1;
                grdPackSlipDetail.Columns[pconst_grdPackSlipDetail_ColIndex_StockStatusTypeID].UniqueName = pconst_grdPackSlipDetail_StockStatusTypeID;
                grdPackSlipDetail.Columns[pconst_grdPackSlipDetail_ColIndex_StockSubTypeID].UniqueName = pconst_grdPackSlipDetail_StockSubTypeID;
                grdPackSlipDetail.Columns[pconst_grdPackSlipDetail_ColIndex_StockTypeID].UniqueName = pconst_grdPackSlipDetail_StockTypeID;

                (varGridEditableItem[pconst_grdPackSlipDetail_ItemCode].Controls[0] as TextBox).ReadOnly = true;
                (varGridEditableItem[pconst_grdPackSlipDetail_Item].Controls[0] as TextBox).ReadOnly = true;
                (varGridEditableItem[pconst_grdPackSlipDetail_Item1].Controls[0] as TextBox).ReadOnly = true;
                (varGridEditableItem[pconst_grdPackSlipDetail_ItemCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (varGridEditableItem[pconst_grdPackSlipDetail_Item].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (varGridEditableItem[pconst_grdPackSlipDetail_Item1].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (varGridEditableItem[pconst_grdPackSlipDetail_ItemID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdPackSlipDetail_ItemCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdPackSlipDetail_Item].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdPackSlipDetail_Item1].Controls[0] as TextBox).Text = "";
                //if (Convert.ToBoolean((varGridEditableItem[pconst_grdPackSlipDetail_ProductStructerDetailWise].Controls[0] as CheckBox).Checked) == true)
                //{
                //    (varGridEditableItem[pconst_grdPackSlipDetail_PackSlipQuantity].Controls[0] as RadNumericTextBox).Text = "";
                //    (varGridEditableItem[pconst_grdPackSlipDetail_ProductStructerDetailWise].Controls[0] as CheckBox).Checked = false;
                //}
                (varGridEditableItem[pconst_grdPackSlipDetail_StockTypeID].Controls[0] as RadComboBox).SelectedValue = "";
                (varGridEditableItem[pconst_grdPackSlipDetail_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue = "";
                (varGridEditableItem[pconst_grdPackSlipDetail_StockStatusTypeID].Controls[0] as RadComboBox).SelectedValue = "";
                (varGridEditableItem[pconst_grdPackSlipDetail_StockTypeID].Controls[0] as RadComboBox).Enabled = false;
                (varGridEditableItem[pconst_grdPackSlipDetail_StockSubTypeID].Controls[0] as RadComboBox).Enabled = false;
                (varGridEditableItem[pconst_grdPackSlipDetail_StockStatusTypeID].Controls[0] as RadComboBox).Enabled = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdPackSlipDetail_ItemTypeID].Controls[0] as RadComboBox));
            }
        }

        private void ItemType_Changed()
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdPackSlipDetail_Row"];
            GridEditableItem item = (GridEditableItem)e1.Item;

            if (Convert.ToByte((item[pconst_grdPackSlipDetail_ItemTypeID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
            {
                grdPackSlipDetail.Columns[pconst_grdPackSlipDetail_ColIndex_StockStatusTypeID].UniqueName = pconst_grdPackSlipDetail_StockStatusTypeIDComp;
                grdPackSlipDetail.Columns[pconst_grdPackSlipDetail_ColIndex_StockSubTypeID].UniqueName = pconst_grdPackSlipDetail_StockSubTypeIDComp;
                grdPackSlipDetail.Columns[pconst_grdPackSlipDetail_ColIndex_StockTypeID].UniqueName = pconst_grdPackSlipDetail_StockTypeIDComp;

                (item[pconst_grdPackSlipDetail_StockSubTypeIDComp].Controls[0] as RadComboBox).Enabled = true;
                (item[pconst_grdPackSlipDetail_StockTypeIDComp].Controls[0] as RadComboBox).Enabled = true;
                (item[pconst_grdPackSlipDetail_StockStatusTypeIDComp].Controls[0] as RadComboBox).Enabled = true;

                if ((item[pconst_grdPackSlipDetail_StockSubTypeIDComp].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || (item[pconst_grdPackSlipDetail_StockSubTypeIDComp].Controls[0] as RadComboBox).SelectedValue == "")
                {
                    (item[pconst_grdPackSlipDetail_StockSubTypeIDComp].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stocktype_stocksubtype_mapping);
                }
                if ((item[pconst_grdPackSlipDetail_StockStatusTypeIDComp].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || (item[pconst_grdPackSlipDetail_StockStatusTypeIDComp].Controls[0] as RadComboBox).SelectedValue == "")
                {
                    (item[pconst_grdPackSlipDetail_StockStatusTypeIDComp].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stockstatus);
                }
                if ((item[pconst_grdPackSlipDetail_StockTypeIDComp].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || (item[pconst_grdPackSlipDetail_StockTypeIDComp].Controls[0] as RadComboBox).SelectedValue == "")
                {
                    (item[pconst_grdPackSlipDetail_StockTypeIDComp].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stocktype);
                }
                BL_Common.Grid_Common_Function.Set_StockSubType(item, Convert.ToByte((item[pconst_grdPackSlipDetail_StockTypeIDComp].Controls[0] as RadComboBox).SelectedValue), pconst_grdPackSlipDetail_StockSubTypeIDComp);


            }
            else if (Convert.ToByte((item[pconst_grdPackSlipDetail_ItemTypeID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.ADHOC))
            {
                grdPackSlipDetail.Columns[pconst_grdPackSlipDetail_ColIndex_StockStatusTypeID].UniqueName = pconst_grdPackSlipDetail_StockStatusTypeID;
                grdPackSlipDetail.Columns[pconst_grdPackSlipDetail_ColIndex_StockSubTypeID].UniqueName = pconst_grdPackSlipDetail_StockSubTypeID;
                grdPackSlipDetail.Columns[pconst_grdPackSlipDetail_ColIndex_StockTypeID].UniqueName = pconst_grdPackSlipDetail_StockTypeID;

                (item[pconst_grdPackSlipDetail_StockTypeID].Controls[0] as RadComboBox).Enabled = false;
                (item[pconst_grdPackSlipDetail_StockSubTypeID].Controls[0] as RadComboBox).Enabled = false;
                (item[pconst_grdPackSlipDetail_StockStatusTypeID].Controls[0] as RadComboBox).Enabled = false;
            }
            else
            {
                grdPackSlipDetail.Columns[pconst_grdPackSlipDetail_ColIndex_StockStatusTypeID].UniqueName = pconst_grdPackSlipDetail_StockStatusTypeID;
                grdPackSlipDetail.Columns[pconst_grdPackSlipDetail_ColIndex_StockSubTypeID].UniqueName = pconst_grdPackSlipDetail_StockSubTypeID;
                grdPackSlipDetail.Columns[pconst_grdPackSlipDetail_ColIndex_StockTypeID].UniqueName = pconst_grdPackSlipDetail_StockTypeID;

                (item[pconst_grdPackSlipDetail_StockTypeID].Controls[0] as RadComboBox).Enabled = false;
                (item[pconst_grdPackSlipDetail_StockSubTypeID].Controls[0] as RadComboBox).Enabled = false;
                (item[pconst_grdPackSlipDetail_StockStatusTypeID].Controls[0] as RadComboBox).Enabled = false;
            }
        }

        protected void cmbStockType_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;
            BL_Common.Grid_Common_Function.Set_StockSubType(varGridEditableItem, Convert.ToByte((varGridEditableItem[pconst_grdPackSlipDetail_StockTypeIDComp].Controls[0] as RadComboBox).SelectedValue), pconst_grdPackSlipDetail_StockSubTypeIDComp);
            (varGridEditableItem[pconst_grdPackSlipDetail_StockSubTypeIDComp].Controls[0] as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, varGridEditableItem[pconst_grdPackSlipDetail_StockSubTypeIDComp].Controls[0] as RadComboBox);
        }

        protected void cmbRefDocType_SelectedIndexChanged(object sender, EventArgs e)
        {
            ReferenceDocType_Change();
            ViewState["DocumentCurrencyID"] = Convert.ToByte(cmbCurrency.SelectedValue);
            SetReferenceDocument();
            ViewState["ProperReference_GetDetail"] = false;
            Set_Attribute_For_Reference_Doc_Type();

            if (cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNoFrom);
            }
        }

        protected void SetReferenceDocument()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            dtpDocumentDateFrom.SelectedDate = null;
            dtpDocumentDateTo.SelectedDate = null;
            txtDocumentNoFrom.Text = "";
            txtDocumentNoTo.Text = "";
            hdfToRefDocID.Value = "";
            hdfFromRefDocID.Value = "";

            if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder, txtDocumentNoFrom, txtDocumentNoFrom.ID, imgbtnDocumentFrom.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder, txtDocumentNoTo, txtDocumentNoTo.ID, imgbtnDocumentTo.ID, "", 0, "");
                cmbCurrency.Enabled = true;
                ViewState["RefDocumentType"] = cmbRefDocType.SelectedValue;
            }
            else if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn, txtDocumentNoFrom, txtDocumentNoFrom.ID, imgbtnDocumentFrom.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn, txtDocumentNoTo, txtDocumentNoTo.ID, imgbtnDocumentTo.ID, "", 0, "");
                cmbCurrency.Enabled = true;
                ViewState["RefDocumentType"] = cmbRefDocType.SelectedValue;
            }
            else if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TItemLossInTransit))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_TItemLossInTransit, txtDocumentNoFrom, txtDocumentNoFrom.ID, imgbtnDocumentFrom.ID, "", 0, "");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_TItemLossInTransit, txtDocumentNoTo, txtDocumentNoTo.ID, imgbtnDocumentTo.ID, "", 0, "");
                cmbCurrency.Enabled = false;
                if (ViewState["DocumentCurrencyID"].ToString() != Convert.ToString(objLogin_Information.LocalCurrencyID))
                {
                    if (grdPackSlipDetail.Items.Count > 0)
                    {
                        BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                        ViewState["ConfirmationPostBack_NotLocalCurrency"] = true;
                        return;
                    }

                }
                cmbCurrency.SelectedValue = Convert.ToString(objLogin_Information.LocalCurrencyID);
            }

        }

        protected void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            statusChanged();
            btnLanguage.Attributes.Remove("onclick");
            btnLanguage_Top.Attributes.Remove("onclick");

            Set_Focus_To_Next_Control(cmbStatus);
        }

        protected void cmbCustomerType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (grdPackSlipDetail.Items.Count > 0 || grdPackSlipDetail.MasterTableView.IsItemInserted == true)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_CustomerType"] = true;
                return;
            }
            else
            {
                ViewState["CustomerType"] = cmbCustomerType.SelectedValue;
                SetCustomerControl();
            }
            Set_Focus_To_Next_Control(cmbCustomerType);


        }

        protected void cmbCurrency_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            //ViewState["DocumentCurrencyID"] = Convert.ToByte(cmbCurrency.SelectedValue);
            ViewState["ProperRefAccordingToCurrency"] = false;
            if (grdPackSlipDetail.Items.Count > 0)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_CurrencyChanged"] = true;
                return;
            }

        }

        protected void cmbStockTypeID_SelectedIndexChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            RadComboBox cmbStockType = sender as RadComboBox;
            GridEditableItem item = (GridEditableItem)cmbStockType.NamingContainer;
            (item[pconst_grdPackSlipDetail_StockSubTypeID].Controls[0].FindControl("cmbStockSubTypeID") as RadComboBox).Items.Clear();
            BL_Common.Form_Common_Method.Combo_Fill(Session, (item[pconst_grdPackSlipDetail_StockSubTypeID].Controls[0].FindControl("cmbStockSubTypeID") as RadComboBox), BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stocktype_stocksubtype_mapping, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, Convert.ToByte(cmbStockType.SelectedValue), false, false);
        }

        //private void SetCustomerControl()
        //{
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
        //    if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
        //    {
        //        hdfCustomerID.Value = "";
        //        hdfCustomerBranchID.Value = "";
        //        lblCustomerCode.Font.Bold = false;
        //        lblCustomerBranch.Font.Bold = false;
        //        txtCustomerCode.Text = "";
        //        txtCustomer.Text = "";
        //        txtCustomerBranchCode.Text = "";
        //        txtCustomerBranch.Text = "";
        //        txtCustomerCode.ReadOnly = true;                
        //        txtCustomerBranchCode.ReadOnly = true;
        //        imgbtnCustomer.Enabled = false;
        //        imgbtnCustomerBranch.Enabled = false;                

        //        txtCustomerName.ReadOnly = false;
        //        lblCustomerName.Font.Bold = true;

        //        rqfvCustomerCode.Enabled = false;
        //    }
        //    else if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular))
        //    {
        //        lblCustomerCode.Font.Bold = true;
        //        lblCustomerBranch.Font.Bold = true;

        //        txtCustomerCode.ReadOnly = false;
        //        txtCustomerBranchCode.ReadOnly = false;
        //        imgbtnCustomer.Enabled = true;
        //        imgbtnCustomerBranch.Enabled = true;                

        //        txtCustomerName.Text = "";
        //        txtCustomerName.ReadOnly = true;
        //        lblCustomerName.Font.Bold = false;

        //        rqfvCustomerCode.Enabled = true;
        //        rqfvCustomerName.Enabled = false;
        //    }
        //    else
        //    {
        //        hdfCustomerID.Value = "";
        //        hdfCustomerBranchID.Value = "";
        //        txtCustomerCode.Text = "";
        //        txtCustomer.Text = "";
        //        txtCustomerBranchCode.Text = "";
        //        txtCustomerBranch.Text = "";
        //        txtCustomerCode.ReadOnly = true;                
        //        txtCustomerBranchCode.ReadOnly = true;
        //        imgbtnCustomer.Enabled = false;
        //        imgbtnCustomerBranch.Enabled = false;
        //        lblCustomerCode.Font.Bold = false;
        //        lblCustomerBranch.Font.Bold = false;

        //        txtCustomerName.Text = "";
        //        txtCustomerName.ReadOnly = true;
        //        lblCustomerName.Font.Bold = false;

        //        rqfvCustomerCode.Enabled = false;
        //        rqfvCustomerName.Enabled = false;
        //    }
        //}

        private void SetCustomerControl()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            cmbCustomerType.Enabled = true;
            if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
            {
                hdfCustomerID.Value = "";
                hdfCustomerBranchID.Value = "";
                lblCustomerCode.Font.Bold = false;
                txtCustomerCode.Text = "";
                txtCustomer.Text = "";
                txtCustomerBranchCode.Text = "";
                txtCustomerBranch.Text = "";
                txtCustomerCode.ReadOnly = true;
                txtCustomerBranchCode.ReadOnly = true;
                imgbtnCustomer.Enabled = false;
                imgbtnCustomerBranch.Enabled = false;
                chkSameAsBillingAdd.Enabled = true;

                txtCustomerName.ReadOnly = false;
                imgbtnCustomerName.Enabled = true;

                lblCustomerName.Font.Bold = true;
                rqfvCustomerCode.Enabled = false;
                rqfvCustomerName.Enabled = true;

                cmbDeliveryAdd.Enabled = true;
                cmbBillingAddress.Enabled = true;

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbBillingAddress, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip, Convert.ToInt32(ViewState["PackSlipID"]), Convert.ToInt32(ViewState["PackSlipReferenceID"]), false, true, false, true);

                if (cmbBillingAddress.SelectedValue != "" && cmbBillingAddress.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    btnBillingAddressDetail.Attributes.Add("onclick", "Open_CommonAddressDetailWindow(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip) + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Address) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip) + "," + Convert.ToInt32(cmbBillingAddress.SelectedValue) + "," + Convert.ToInt32(ViewState["PackSlipID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["PackSlipID"]) + "," + Convert.ToInt32(ViewState["PackSlipReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["PackSlipReferenceID"]) + "," + 1 + "," + cmbCustomerType.SelectedValue + ",'" + (cmbBillingAddress.Items[cmbBillingAddress.SelectedIndex].FindControl("lblCode") as Label).Text.Trim() + "','" + (cmbBillingAddress.Items[cmbBillingAddress.SelectedIndex].FindControl("lblDescription") as Label).Text.Trim() + "')");
                    btnBillingAddressDetail.Enabled = true;
                }
                else
                {
                    btnBillingAddressDetail.Enabled = false;
                    btnBillingAddressDetail.Attributes.Remove("onclick");
                }

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDeliveryAdd, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip, Convert.ToInt32(ViewState["PackSlipID"]), Convert.ToInt32(ViewState["PackSlipReferenceID"]), false, true, false, true);

                if (cmbDeliveryAdd.SelectedValue != "" && cmbDeliveryAdd.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    btnDeliveryAddressDetail.Attributes.Add("onclick", "Open_CommonAddressDetailWindow(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip) + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Address) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip) + "," + Convert.ToInt32(cmbDeliveryAdd.SelectedValue) + "," + Convert.ToInt32(ViewState["PackSlipID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["PackSlipID"]) + "," + Convert.ToInt32(ViewState["PackSlipReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["PackSlipReferenceID"]) + "," + 2 + "," + cmbCustomerType.SelectedValue + ",'" + (cmbDeliveryAdd.Items[cmbDeliveryAdd.SelectedIndex].FindControl("lblCode") as Label).Text.Trim() + "','" + (cmbDeliveryAdd.Items[cmbDeliveryAdd.SelectedIndex].FindControl("lblDescription") as Label).Text.Trim() + "')");
                    btnDeliveryAddressDetail.Enabled = true;
                }
                else
                {
                    btnDeliveryAddressDetail.Enabled = false;
                    btnDeliveryAddressDetail.Attributes.Remove("onclick");
                }
            }
            else if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular))
            {
                lblCustomerCode.Font.Bold = true;


                txtCustomerCode.ReadOnly = false;
                txtCustomerBranchCode.ReadOnly = false;
                imgbtnCustomer.Enabled = true;
                imgbtnCustomerBranch.Enabled = true;

                txtCustomerName.Text = "";
                txtCustomerName.ReadOnly = true;
                imgbtnCustomerName.Enabled = false;
                lblCustomerName.Font.Bold = false;

                rqfvCustomerCode.Enabled = true;
                rqfvCustomerName.Enabled = false;
                cmbDeliveryAdd.Enabled = false;
                cmbBillingAddress.Enabled = false;
                cmbDeliveryAdd.Items.Clear();
                cmbBillingAddress.Items.Clear();
                btnBillingAddressDetail.Enabled = false;
                btnDeliveryAddressDetail.Enabled = false;
                chkSameAsBillingAdd.Enabled = false;


            }
            else
            {

                hdfCustomerID.Value = "";
                hdfCustomerBranchID.Value = "";
                txtCustomerCode.Text = "";
                txtCustomer.Text = "";
                txtCustomerBranchCode.Text = "";
                txtCustomerBranch.Text = "";
                txtCustomerCode.ReadOnly = true;
                txtCustomerBranchCode.ReadOnly = true;
                imgbtnCustomer.Enabled = false;
                imgbtnCustomerBranch.Enabled = false;
                lblCustomerCode.Font.Bold = false;
                lblCustomerBranch.Font.Bold = false;

                txtCustomerName.Text = "";
                txtCustomerName.ReadOnly = true;
                imgbtnCustomerName.Enabled = false;
                lblCustomerName.Font.Bold = false;
                rqfvCustomerCode.Enabled = false;
                rqfvCustomerName.Enabled = false;
                cmbBillingAddress.Items.Clear();
                cmbDeliveryAdd.Items.Clear();
                cmbDeliveryAdd.Enabled = false;
                cmbBillingAddress.Enabled = false;
                btnBillingAddressDetail.Enabled = false;
                btnDeliveryAddressDetail.Enabled = false;
                chkSameAsBillingAdd.Enabled = false;
            }

        }

        private void ReferenceDocType_Change()
        {
            if (cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                txtDocumentNoFrom.ReadOnly = true;
                dtpDocumentDateFrom.Enabled = true;
                imgbtnDocumentFrom.Enabled = false;
                // lblDocumentNoFrom.Font.Bold = false;

                txtDocumentNoTo.ReadOnly = true;
                dtpDocumentDateTo.Enabled = true;
                imgbtnDocumentTo.Enabled = false;
                //lblDocumentNoTO.Font.Bold = false;

                txtDocumentNoFrom.Text = "";
                hdfFromRefDocID.Value = "";
                hdfRefDocReferenceID.Value = "";
                dtpDocumentDateFrom.SelectedDate = null;
                txtDocumentNoTo.Text = "";
                hdfToRefDocID.Value = "";
                dtpDocumentDateTo.SelectedDate = null;
            }
            else
            {
                txtDocumentNoFrom.ReadOnly = false;
                imgbtnDocumentFrom.Enabled = true;
                // lblDocumentNoFrom.Font.Bold = true;
                dtpDocumentDateFrom.Enabled = true;//sudhir

                txtDocumentNoTo.ReadOnly = false;
                imgbtnDocumentTo.Enabled = true;
                //lblDocumentNoTO.Font.Bold = true;
                dtpDocumentDateTo.Enabled = true;//sudhir
            }
        }

        #region Set_Control_Status_Wise
        protected void Set_Control_Status_Wise()
        {
            if (Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize) || Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse))
            {
                cmbRefDocType.Enabled = false;
                txtDocumentNoFrom.ReadOnly = true;
                imgbtnDocumentFrom.Enabled = false;
                txtDocumentNoTo.ReadOnly = true;
                imgbtnDocumentTo.Enabled = false;
                dtpDocumentDateFrom.Enabled = true;
                dtpDocumentDateTo.Enabled = true;
                cmbCurrency.Enabled = false;
                btnGetDetail.Enabled = false;
                //txtContactPerson.ReadOnly = true;
            }
            else
            {

                cmbRefDocType.Enabled = true;
                txtDocumentNoFrom.ReadOnly = false;
                imgbtnDocumentFrom.Enabled = true;
                txtDocumentNoTo.ReadOnly = false;
                imgbtnDocumentTo.Enabled = true;
                dtpDocumentDateFrom.Enabled = true;
                dtpDocumentDateTo.Enabled = false;
                if (Convert.ToInt16(cmbRefDocType.SelectedValue) != Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TItemLossInTransit))
                {
                    cmbCurrency.Enabled = true;
                }
                else
                {
                    cmbCurrency.Enabled = false;
                }
                btnGetDetail.Enabled = true;
            }
        }

        #endregion

        private void Set_Focus()
        {
            if (cmbNumberingType.Items.Count == 0 || cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
            }
            else
            {
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == true)
                {
                    if (dtpPackSlipDate.SelectedDate == null)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpPackSlipDate);
                    }
                    else
                    {
                        if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                        }
                        else
                        {
                            if (dtpEntryDate.SelectedDate == null)
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                            }
                            else
                            {
                                if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
                                {
                                    if (txtCustomerCode.Text != "")
                                    {
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtContactPerson);
                                    }
                                    else
                                    {
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                    }
                                }
                                else
                                {
                                    if (txtCustomerName.Text != "")
                                    {
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtContactPerson);
                                    }
                                    else
                                    {
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
                                    }
                                }

                            }
                        }
                    }
                }
                else
                {
                    if (txtPackSlipNumber.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPackSlipNumber);
                    }
                    else
                    {
                        if (dtpPackSlipDate.SelectedDate == null)
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpPackSlipDate);
                        }
                        else
                        {
                            if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                            }
                            else
                            {
                                if (dtpEntryDate.SelectedDate == null)
                                {
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                                }
                                else
                                {
                                    if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
                                    {
                                        if (txtCustomerCode.Text != "")
                                        {
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtContactPerson);
                                        }
                                        else
                                        {
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                        }
                                    }
                                    else
                                    {
                                        if (txtCustomerName.Text != "")
                                        {
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtContactPerson);
                                        }
                                        else
                                        {
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
                                        }
                                    }

                                }
                            }
                        }
                    }

                }
            }
        }

        private void Set_RefDoc_Focus()
        {
            if (cmbRefDocType.Items.Count == 0 || cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
            }
            else
            {
                if (txtDocumentNoFrom.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNoFrom);
                }
                else
                {
                    if (txtDocumentNoTo.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNoTo);
                    }
                    else
                    {
                        if (dtpDocumentDateFrom.SelectedDate == null)
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentDateFrom);
                        }
                        else
                        {
                            if (dtpDocumentDateTo.SelectedDate == null)
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentDateTo);
                            }
                            else
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                            }
                        }
                    }
                }
            }
        }

        #endregion

        #region Set_Value_To_DateTime_Controls
        public void Set_Value_To_DateTime_Controls()
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            dtpPackSlipDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            dtpEntryDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);

            //Set_Calendar_Property(txtPackSlipDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));
            //Set_Calendar_Property(txtEntryDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));

            cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);

            cmbReportType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], (BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip), BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType);
            cmbReportType_Top.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], (BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip), BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType);

            cmbRefDocType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_softwaresubcomponent_refdoctype);
            cmbCustomerType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Onetimeregular);
            cmbCurrency.SelectedValue = Convert.ToString(objLogin_Information.LocalCurrencyID);
            ViewState["DocumentCurrencyID"] = Convert.ToByte(cmbCurrency.SelectedValue);
            ViewState["StatusID"] = cmbStatus.SelectedValue;
        }
        #endregion

        #region Set_Default_Value_In_Controls
        protected void Set_Default_Value_In_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Set_Value_To_DateTime_Controls();
            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                txtOrganizationUnit.Text = objLogin_Information.LoginOrganizationUnit;
                hdfOrganizationUnitID.Value = objLogin_Information.LoginOrganizationUnitID.ToString();
                hdfOUCalendarStartingDate.Value = objLogin_Information.LoginOUCalenderStartingDate.ToString();

                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnitCode.Enabled = false;
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Set_Numbering_System_ViewState();
                    txtNumberingSystem.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                }
                else
                {
                    txtNumberingSystem.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                }
            }
            else if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Sales_Organization_User))
            {
                hdfSoID.Value = objLogin_Information.LoginSalesOrganizationID.ToString();
                txtSalesOrganizationCode.Text = objLogin_Information.LoginSalesOrganizationCode;
                txtSODesc.Text = objLogin_Information.LoginSalesOrganization;

                txtSalesOrganizationCode.ReadOnly = true;
                imgbtnSOcode.Enabled = false;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
            else
            {
                txtOrganizationUnitCode.Text = "";
                txtOrganizationUnit.Text = "";
                hdfOrganizationUnitID.Value = "";
                hdfOUCalendarStartingDate.Value = "";
                txtOrganizationUnitCode.ReadOnly = false;
                imgbtnOrganizationUnitCode.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }

            SetLoginOrganizationUnitDetail();

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, true, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, txtSalesOrganizationCode.Text.Trim(), false, true, txtSalesOrganizationCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, "", false, true, BL_Common.Common.Enum_SituationID.None);
                hdfSoID.Value = My_DataRow["ID"].ToString();
                txtSalesOrganizationCode.Text = My_DataRow["Code"].ToString();
                txtSODesc.Text = My_DataRow["Description"].ToString();
            }
        }
        #endregion

        #region Set_Ref_Doc_Value_Customer_Wise

        protected void Set_Ref_Doc_Value_Customer_Wise()
        {
            foreach (RadComboBoxItem item in cmbRefDocType.Items)
            {
                if ((hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value) != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    if (Convert.ToInt16(item.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TStockTransferOrder))
                    {
                        item.Enabled = false;
                    }
                    else
                    {
                        item.Enabled = true;
                        item.Selected = true;
                    }
                }
                else
                {
                    if (Convert.ToInt16(item.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TStockTransferOrder))
                    {
                        item.Enabled = true;
                        item.Selected = true;
                    }
                    else
                    {
                        item.Enabled = false;
                    }
                }

            }

        }

        #endregion

        #region Text Change
        protected void txtRecord_Top_TextChanged(object sender, EventArgs e)
        {
            txtRecord.Text = txtRecord_Top.Text;

        }

        protected void txtRecord_TextChanged(object sender, EventArgs e)
        {
            txtRecord_Top.Text = txtRecord.Text;
        }

        //protected void Set_Focus_To_Next_Control(object sender)
        //{
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    if (sender == txtOrganizationUnitCode || sender == imgbtnOrganizationUnitCode)
        //    {
        //        if (txtOrganizationUnitCode.Text == "")
        //        {
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
        //        }
        //        else
        //        {
        //            Set_Focus_To_Next_Control(cmbNumberingType);
        //        }
        //    }

        //    else if (sender == cmbNumberingType)
        //    {
        //        if ((cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingType.SelectedValue == "") && (objLogin_Information.RoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User)))
        //        {
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
        //        }
        //        else if (cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingType.SelectedValue == "")
        //        {
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
        //        }
        //        else
        //        {
        //            Set_Focus_To_Next_Control(txtSaleOrganizationCode);
        //        }
        //    }
        //    else if (sender == txtSaleOrganizationCode || sender == imgbtnSaleOrganization)
        //    {
        //        if (txtSaleOrganizationCode.Text == "")
        //        {
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleOrganizationCode);
        //        }
        //        else
        //        {
        //            Set_Focus_To_Next_Control(txtDistributionChannelCode);
        //        }
        //    }
        //    else if (sender == txtDistributionChannelCode || sender == imgbtnDistributionChannel)
        //    {
        //        if (txtDistributionChannelCode.Text == "")
        //        {
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDistributionChannelCode);
        //        }
        //        else
        //        {
        //            Set_Focus_To_Next_Control(txtSaleReturnNumber);
        //        }
        //    }

        //    else if (sender == txtSaleReturnNumber || sender == imgbtnSaleReturnNumber)
        //    {
        //        if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtSaleReturnNumber.Text == "")
        //        {
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleReturnNumber);
        //        }
        //        else if (dtpSaleReturnDate.Text == "")
        //        {
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleReturnDate);
        //        }
        //        else
        //        {
        //            Set_Focus_To_Next_Control(cmbStatus);
        //        }
        //    }
        //    else if (sender == cmbStatus)
        //    {
        //        if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
        //        {
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
        //        }
        //        else if (dtpSaleReturnDate.Text == "")
        //        {
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleReturnDate);
        //        }
        //        else if (dtpEntryDate.Text == "")
        //        {
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEntryDate);
        //        }
        //        else
        //        {
        //            Set_Focus_To_Next_Control(cmbRefDocType);
        //        }
        //    }
        //    else if (sender == cmbRefDocType)
        //    {
        //        if (cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
        //        {
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
        //        }
        //        else
        //        {
        //            Set_Focus_To_Next_Control(txtRefDocNumber);
        //        }
        //    }
        //    else if (sender == txtRefDocNumber || sender == imgbtnRefDocNo)
        //    {
        //        if (txtRefDocNumber.Text == "")
        //        {
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumber);
        //        }
        //        else
        //        {
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
        //        }
        //    }
        //    else if (sender == cmbCustomerType)
        //    {
        //        if (cmbCustomerType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
        //        {
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerType);
        //        }
        //        else if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
        //        {
        //            Set_Focus_To_Next_Control(txtCustomerName);
        //        }
        //        else
        //        {
        //            Set_Focus_To_Next_Control(txtCustomerCode);
        //        }
        //    }
        //    else if (sender == txtCustomerCode || sender == imgbtnCustomer)
        //    {
        //        if (txtCustomerCode.Text == "")
        //        {
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
        //        }
        //        else
        //        {
        //            Set_Focus_To_Next_Control(txtCustomerBranchCode);
        //        }
        //    }
        //    else if (sender == txtCustomerName)
        //    {
        //        if (txtCustomerName.Text == "")
        //        {
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
        //        }
        //        else
        //        {
        //            Set_Focus_To_Next_Control(cmbCurrency);
        //        }
        //    }
        //    else if (sender == txtCustomerBranchCode || sender == imgbtnCustomerBranch)
        //    {
        //        if (txtCustomerBranchCode.Text == "")
        //        {
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerBranchCode);
        //        }
        //        else
        //        {
        //            Set_Focus_To_Next_Control(cmbCurrency);
        //        }
        //    }


        //    else if (sender == cmbCurrency)
        //    {

        //        if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
        //        {
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
        //        }
        //        else if (txtExchangeRate.Text == "")
        //        {
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
        //        }
        //        else
        //        {
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCD);
        //        }
        //    }
        //    else if (sender == txtGroupTCD || sender == imgbtnGroupTCD)
        //    {

        //        if (txtGroupTCD.Text == "")
        //        {
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCD);
        //        }
        //        else
        //        {
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
        //        }
        //    }

        //}


        protected void Set_Focus_To_Next_Control(object sender)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (sender == txtOrganizationUnitCode || sender == imgbtnOrganizationUnitCode)
            {
                if (txtOrganizationUnitCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                else
                {
                    Set_Focus_To_Next_Control(cmbNumberingType);
                }
            }

            else if (sender == cmbNumberingType)
            {
                if ((cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingType.SelectedValue == "") && (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User)))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                }
                else if (cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingType.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                else
                {
                    Set_Focus_To_Next_Control(txtSalesOrganizationCode);
                }
            }
            else if (sender == txtSalesOrganizationCode || sender == imgbtnSOcode)
            {
                if (txtSalesOrganizationCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesOrganizationCode);
                }
                else
                {
                    Set_Focus_To_Next_Control(txtDistributionChannelCode);
                }
            }
            else if (sender == txtDistributionChannelCode || sender == imgbtnDistributionChannel)
            {
                if (txtDistributionChannelCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDistributionChannelCode);
                }
                else if (dtpPackSlipDate.SelectedDate == null)
                {
                    Set_Focus_To_Next_Control(dtpPackSlipDate);
                }
                else
                {
                    Set_Focus_To_Next_Control(cmbStatus);
                }
            }
            else if (sender == txtPackSlipNumber || sender == imgbtnPackSlipNumber)
            {
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtPackSlipNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPackSlipNumber);
                }
                else if (dtpPackSlipDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpPackSlipDate);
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
                    Set_Focus_To_Next_Control(cmbCustomerType);
                }
            }

            else if (sender == dtpPackSlipDate)
            {
                if (dtpPackSlipDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpPackSlipDate);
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
                    Set_Focus_To_Next_Control(cmbCustomerType);
                }
            }
            else if (sender == cmbStatus)
            {
                if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else
                {
                    Set_Focus_To_Next_Control(cmbCustomerType);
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
                    Set_Focus_To_Next_Control(cmbCustomerType);
                }
            }
            else if (sender == cmbCustomerType)
            {
                if (cmbCustomerType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerType);
                }
                else if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
                {
                    Set_Focus_To_Next_Control(txtCustomerName);
                }
                else
                {
                    Set_Focus_To_Next_Control(txtCustomerCode);
                }
            }
            else if (sender == txtCustomerCode || sender == imgbtnCustomer)
            {
                if (txtCustomerCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                else
                {
                    Set_Focus_To_Next_Control(txtCustomerBranchCode);
                }
            }
            else if (sender == txtCustomerName)
            {
                if (txtCustomerName.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
                }
                else
                {
                    Set_Focus_To_Next_Control(cmbBillingAddress);
                }
            }
            else if (sender == txtCustomerBranchCode || sender == imgbtnCustomerBranch)
            {
                if (txtCustomerBranchCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerBranchCode);
                }
                else
                {
                    Set_Focus_To_Next_Control(cmbBillingAddress);
                }
            }

            else if (sender == cmbBillingAddress)
            {
                if (cmbBillingAddress.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbBillingAddress);
                }
                else
                {
                    Set_Focus_To_Next_Control(cmbDeliveryAdd);
                }
            }

            else if (sender == cmbDeliveryAdd)
            {
                if (cmbDeliveryAdd.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDeliveryAdd);
                }
                else
                {
                    Set_Focus_To_Next_Control(cmbRefDocType);
                }
            }
            else if (sender == cmbRefDocType)
            {
                if (cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                }
                else
                {
                    Set_Focus_To_Next_Control(txtDocumentNoFrom);
                }
            }
            else if (sender == txtDocumentNoFrom || sender == imgbtnDocumentFrom)
            {
                if (txtDocumentNoFrom.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNoFrom);
                }
                else
                {
                    Set_Focus_To_Next_Control(txtDocumentNoTo);
                }
            }
            else if (sender == txtDocumentNoTo || sender == imgbtnDocumentTo)
            {
                if (txtDocumentNoTo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNoTo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == dtpDocumentDateFrom)
            {
                if (dtpDocumentDateFrom.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentDateFrom);
                }
                else
                {
                    Set_Focus_To_Next_Control(dtpDocumentDateTo);
                }
            }
            else if (sender == dtpDocumentDateTo)
            {
                if (dtpDocumentDateTo.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentDateTo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == txtReversalNumber || sender == imgbtnReversalNumber)
            {
                if (txtReversalNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReversalNumber);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReversalRemark);
                }
            }
            else if (sender == dtpReversalDate)
            {
                if (dtpReversalDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReversalDate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReversalRemark);
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
        }


        protected void Set_Blank_Values()
        {
            ViewState["CustomerCode"] = txtCustomerCode.Text;
        }

        private void statusChanged()
        {
            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse)))
                {
                    pnlReversalInfo.Enabled = true;
                    lblReversalDate.Font.Bold = true;
                    rqfvReversalDate.Enabled = true;
                }
                else
                {
                    pnlReversalInfo.Enabled = false;
                    lblReversalDate.Font.Bold = false;
                    rqfvReversalDate.Enabled = false;
                }
            }
            else
            {
                pnlReversalInfo.Enabled = true;
                lblReversalDate.Font.Bold = false;
                rqfvReversalDate.Enabled = false;
            }
        }

        //protected void txtCustomerCode_TextChanged(object sender, EventArgs e)
        //{
        //    DataRow My_DataRow;
        //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, txtCustomerCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow);

        //    hdfCustomerID.Value = My_DataRow["ID"].ToString();
        //    txtCustomerCode.Text = My_DataRow["Code"].ToString();
        //    txtCustomer.Text = My_DataRow["Description"].ToString();

        //    hdfCustomerBranchID.Value = My_DataRow["CustomerBranchID"].ToString();
        //    txtCustomerBranchCode.Text = My_DataRow["CustomerBranchCode"].ToString();
        //    txtCustomerBranch.Text = My_DataRow["CustomerBranch"].ToString();

        //    ViewState["ImageButtonClicked"] = false;

        //    if (txtCustomerCode.Text != "")
        //    {
        //        if (txtCustomerBranchCode.Text == "")
        //        {
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerBranchCode);
        //        }
        //        else
        //        {
        //            Set_RefDoc_Focus();
        //        }
        //    }
        //    else
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
        //        hdfCustomerBranchID.Value = "";
        //        txtCustomerBranchCode.Text = "";
        //        txtCustomerBranch.Text = "";
        //    }
        //    //Set_Ref_Doc_Value_Customer_Wise();
        //}


        protected void txtCustomerCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow;
            if (((sender as Control).ID != btnrdwinClose.ID && (sender as Control).ID != imgbtnCustomer.ID) && (grdPackSlipDetail.Items.Count > 0 || grdPackSlipDetail.MasterTableView.IsItemInserted == true))
            {
                //      BL_Common.Error_Message.ShowConfirm((ViewState["SD_TPackSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyNine]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);

                ViewState["ConfirmationPostBack_Customer"] = true;
                return;
            }

            if (hdfOrganizationUnitID.Value != "")
            {
                //if (grdPackSlipDetail.Items.Count > 0 || grdPackSlipDetail.MasterTableView.IsItemInserted == true)
                //{
                //    //      BL_Common.Error_Message.ShowConfirm((ViewState["SD_TPackSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyNine]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                //    BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);

                //    ViewState["ConfirmationPostBack_Customer"] = true;
                //    return;
                //}

                //sudhir
                //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, txtCustomerCode.Text.Trim(), 0, 0, 0, 0, false, true, BL_Common.Common.Enum_SituationID.None);
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, txtCustomerCode.Text.Trim(), false, false, true, 0, 0, (byte)BL_Common.Common.Enum_Auto_sd_natureofbusiness.Trader_Sale);

                hdfCustomerID.Value = My_DataRow["ID"].ToString();
                txtCustomerCode.Text = My_DataRow["Code"].ToString();
                txtCustomer.Text = My_DataRow["Description"].ToString();
                hdfCustomerBranchID.Value = My_DataRow["BranchID"].ToString();
                txtCustomerBranchCode.Text = My_DataRow["BranchCode"].ToString();
                txtCustomerBranch.Text = My_DataRow["Branch"].ToString();
                txtContactPerson.Text = My_DataRow["ContactPerson"].ToString();
                cmbCurrency.SelectedValue = My_DataRow["CurrencyID"].ToString();
                //if (txtCustomerBranchCode.Text != "")
                //{
                //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info, txtCustomerBranchCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerBranchCode.ID, out My_DataRow,
                //        Convert.ToInt32(hdfCustomerID.Value), 0, txtCustomerBranchCode.Text, objLogin_Information.NullDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                //    txtContactPerson.Text = My_DataRow["ContactPerson"].ToString();
                //}
                ViewState["ImageButtonClicked"] = false;

                ViewState["CustomerCode"] = txtCustomerCode.Text;

                Set_Focus_To_Next_Control(sender as Control);
                Set_Cmb(cmbCurrency.SelectedValue);
            }
            else
            {
                ajxmngr.Alert((ViewState["SD_TPackSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }

        }

        protected void txtCustomerBranchCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if ((hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value) != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                DataRow My_DataRow;
                //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info, txtCustomerBranchCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerBranchCode.ID, out My_DataRow,
                //    Convert.ToInt32(hdfCustomerID.Value), 0, txtCustomerBranchCode.Text, objLogin_Information.NullDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, txtCustomerBranchCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerBranchCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), 0, "", txtCustomerBranchCode.Text.Trim(), 0, false, 0, true);

                hdfCustomerBranchID.Value = My_DataRow["ID"].ToString();
                txtCustomerBranchCode.Text = My_DataRow["Code"].ToString();
                txtCustomerBranch.Text = My_DataRow["Description"].ToString();
                //txtContactPerson.Text = My_DataRow["ContactPerson"].ToString();
                cmbCurrency.SelectedValue = My_DataRow["CurrencyID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_DataRow["CurrencyID"].ToString();

                ViewState["ImageButtonClicked"] = false;

                if (txtCustomerBranchCode.Text != "")
                {
                    Set_RefDoc_Focus();
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerBranchCode);
                }
            }
            else
            {
                ajxmngr.Alert((ViewState["SD_TPackSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
        }

        protected void txtCustomername_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, txtCustomerName.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerName.ID, out My_DataRow, objLogin_Information.LoginCompanyID, 0, 0, txtCustomerName.Text.Trim(), 0, 0, 0, 0, true, true, BL_Common.Common.Enum_SituationID.Two);
            txtCustomerName.Text = My_DataRow["CustomerName"].ToString();
            Set_Focus_To_Next_Control(txtCustomerName);
            ViewState["CustomerName"] = txtCustomerName.Text.ToString();
            ViewState["ImageButtonClicked"] = false;
        }

        protected void txtDocumentNoFrom_TextChanged(object sender, EventArgs e)
        {
            try
            {
                BL_Common.Login_Information objLogin_Information;
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                if (cmbRefDocType.SelectedValue != "" && cmbRefDocType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    if (hdfCustomerID.Value != "" || txtCustomerName.Text != "")
                    {

                        DataRow My_DataRow = null;
                        if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder))
                        {
                            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, Convert.ToInt16(cmbRefDocType.SelectedValue), txtDocumentNoFrom.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDocumentNoFrom.ID, out My_DataRow,
                                objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfSoID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSoID.Value), 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), Convert.ToByte(cmbCustomerType.SelectedValue), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), txtCustomerName.Text.Trim(), txtDocumentNoFrom.Text.Trim(), BL_Common.Common.Enum_SituationID.None);


                            hdfFromRefDocID.Value = My_DataRow["ID"].ToString();
                            hdfRefDocReferenceID.Value = My_DataRow["ReferenceID"].ToString();
                            txtDocumentNoFrom.Text = My_DataRow["TransactionNumber"].ToString();
                            if (My_DataRow["Transactiondate"].ToString() != "")
                            {
                                dtpDocumentDateFrom.SelectedDate = Convert.ToDateTime(My_DataRow["Transactiondate"].ToString());
                            }
                            else
                            {
                                dtpDocumentDateFrom.SelectedDate = null;
                            }
                        }
                        else if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn))
                        {
                            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, Convert.ToInt16(cmbRefDocType.SelectedValue), txtDocumentNoFrom.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDocumentNoFrom.ID, out My_DataRow,
                                    objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, Convert.ToInt32(hdfSoID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSoID.Value), 0, objLogin_Information.LoginReferenceID, BL_Common.Common.Enum_Common_Status.Authorize, txtDocumentNoFrom.Text.Trim(), BL_Common.Common.Enum_SituationID.None);

                            hdfFromRefDocID.Value = My_DataRow["ID"].ToString();
                            hdfRefDocReferenceID.Value = My_DataRow["ReferenceID"].ToString();
                            txtDocumentNoFrom.Text = My_DataRow["TransactionNumber"].ToString();
                            if (My_DataRow["Transactiondate"].ToString() != "")
                            {
                                dtpDocumentDateFrom.SelectedDate = Convert.ToDateTime(My_DataRow["Transactiondate"].ToString());
                            }
                            else
                            {
                                dtpDocumentDateFrom.SelectedDate = null;
                            }
                        }
                        else if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TItemLossInTransit))
                        {
                            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, Convert.ToInt16(cmbRefDocType.SelectedValue), txtDocumentNoFrom.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDocumentNoFrom.ID, out My_DataRow,
                                    objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, BL_Common.Common.Enum_SoftwareSubComponent.SD_TItemLossInTransit, 0, BL_Common.Common.Enum_Common_Status.Authorize, txtDocumentNoFrom.Text.Trim(), BL_Common.Common.Enum_SituationID.None);

                            hdfFromRefDocID.Value = My_DataRow["ID"].ToString();
                            hdfRefDocReferenceID.Value = My_DataRow["ReferenceID"].ToString();
                            txtDocumentNoFrom.Text = My_DataRow["TransactionNumber"].ToString();
                            if (My_DataRow["Transactiondate"].ToString() != "")
                            {
                                dtpDocumentDateFrom.SelectedDate = Convert.ToDateTime(My_DataRow["Transactiondate"].ToString());
                            }
                            else
                            {
                                dtpDocumentDateFrom.SelectedDate = null;
                            }
                        }


                        if (hdfFromRefDocID.Value != "")
                        {
                            //dtpDocumentDateFrom.Text = Convert.ToDateTime(My_DataRow["TransactionDate"].ToString());
                            ViewState["Set_Readonly_Columns_RefDoc"] = true;
                            ViewState["RefDocIDFrom"] = hdfFromRefDocID.Value;
                            ViewState["RefDocRefID"] = hdfRefDocReferenceID.Value;
                            ViewState["RefDocumentNoFrom"] = txtDocumentNoFrom.Text;
                            ViewState["RefDocumentDateFrom"] = dtpDocumentDateFrom.SelectedDate;
                            ViewState["RefDocumentType"] = cmbRefDocType.SelectedValue;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNoTo);
                        }
                        else
                        {
                            hdfFromRefDocID.Value = "";
                            hdfRefDocReferenceID.Value = "";
                            txtDocumentNoFrom.Text = "";
                            dtpDocumentDateFrom.SelectedDate = null;
                            ViewState["Set_Readonly_Columns_RefDoc"] = false;
                            ViewState["RefDocDetailSearch"] = false;
                            //  Set_Grid_Value_From_DataSet(0, 0, false, "", "", objLogin_Information.NullDate, objLogin_Information.NullDate, false);
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNoFrom);
                        }
                        ViewState["ImageButtonClicked"] = false;

                    }
                    else
                    {
                        if (((cmbCustomerType.SelectedValue) != BL_Common.Common.Const_Zero_Value_In_String_DataType) && (hdfCustomerID.Value == "" || txtCustomerName.Text == ""))
                        {
                            ajxmngr.Alert((ViewState["SD_TPackSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString());
                            Set_Focus_To_Next_Control(txtCustomerCode);
                        }
                        else
                        {
                            ajxmngr.Alert((ViewState["SD_TPackSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                            Set_Focus_To_Next_Control(cmbCustomerType);

                        }

                    }
                }
                else
                {
                    txtDocumentNoFrom.Text = "";
                    hdfFromRefDocID.Value = "";
                    hdfRefDocReferenceID.Value = "";
                    dtpDocumentDateFrom.SelectedDate = null;
                    ajxmngr.Alert((ViewState["SD_TPackSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString());
                    // Set_Grid_Value_From_DataSet(0, 0, false, "", "", objLogin_Information.NullDate, objLogin_Information.NullDate, false);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                }



            }
            catch
            {
                ViewState["Set_Readonly_Columns_RefDoc"] = false;
                ViewState["Set_Edit_Delete_Column"] = true;
                ViewState["ImageButtonClicked"] = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
            }
        }

        protected void txtDocumentNoTo_TextChanged(object sender, EventArgs e)
        {
            try
            {
                BL_Common.Login_Information objLogin_Information;
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


                if (cmbRefDocType.SelectedValue != "" && cmbRefDocType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    if (hdfCustomerID.Value != "" || txtCustomerName.Text != "")
                    {

                        DataRow My_DataRow = null;
                        if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder))
                        {
                            //sudhir
                            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, Convert.ToInt16(cmbRefDocType.SelectedValue), txtDocumentNoTo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDocumentNoTo.ID, out My_DataRow,
                                objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfSoID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSoID.Value), 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), Convert.ToByte(cmbCustomerType.SelectedValue), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), txtCustomerName.Text.Trim(), txtDocumentNoTo.Text.Trim(), BL_Common.Common.Enum_SituationID.None);


                            hdfToRefDocID.Value = My_DataRow["ID"].ToString();
                            hdfRefDocReferenceID.Value = My_DataRow["ReferenceID"].ToString();
                            txtDocumentNoTo.Text = My_DataRow["TransactionNumber"].ToString();
                            if (My_DataRow["Transactiondate"].ToString() != "")
                            {
                                dtpDocumentDateTo.SelectedDate = Convert.ToDateTime(My_DataRow["Transactiondate"].ToString());
                            }
                            else
                            {
                                dtpDocumentDateTo.SelectedDate = null;
                            }
                        }
                        else if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn))
                        {
                            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, Convert.ToInt16(cmbRefDocType.SelectedValue), txtDocumentNoTo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDocumentNoTo.ID, out My_DataRow,
                                     objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, Convert.ToInt32(hdfSoID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSoID.Value), 0, objLogin_Information.LoginReferenceID, BL_Common.Common.Enum_Common_Status.Authorize, txtDocumentNoTo.Text.Trim(), BL_Common.Common.Enum_SituationID.None);

                            hdfToRefDocID.Value = My_DataRow["ID"].ToString();
                            hdfRefDocReferenceID.Value = My_DataRow["ReferenceID"].ToString();
                            txtDocumentNoTo.Text = My_DataRow["TransactionNumber"].ToString();
                            if (My_DataRow["Transactiondate"].ToString() != "")
                            {
                                dtpDocumentDateTo.SelectedDate =Convert.ToDateTime(My_DataRow["Transactiondate"].ToString());
                            }
                            else
                            {
                                dtpDocumentDateTo.SelectedDate = null;
                            }
                        }
                        else if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TItemLossInTransit))
                        {
                            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, Convert.ToInt16(cmbRefDocType.SelectedValue), txtDocumentNoTo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDocumentNoTo.ID, out My_DataRow,
                            //        objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit, 0, BL_Common.Common.Enum_Common_Status.Authorize, txtDocumentNoTo.Text.Trim(), BL_Common.Common.Enum_SituationID.None);

                            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, Convert.ToInt16(cmbRefDocType.SelectedValue), txtDocumentNoTo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDocumentNoTo.ID, out My_DataRow,
                                    objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, BL_Common.Common.Enum_SoftwareSubComponent.SD_TItemLossInTransit, 0, 0, BL_Common.Common.Enum_Common_Status.Authorize, txtDocumentNoTo.Text.Trim(), BL_Common.Common.Enum_SituationID.None);

                            hdfToRefDocID.Value = My_DataRow["ID"].ToString();
                            hdfRefDocReferenceID.Value = My_DataRow["ReferenceID"].ToString();
                            txtDocumentNoTo.Text = My_DataRow["TransactionNumber"].ToString();
                            if (My_DataRow["Transactiondate"].ToString() != "")
                            {
                                dtpDocumentDateTo.SelectedDate = Convert.ToDateTime(My_DataRow["Transactiondate"].ToString());
                            }
                            else
                            {
                                dtpDocumentDateTo.SelectedDate = null;
                            }
                        }


                        if (hdfToRefDocID.Value != "")
                        {
                            //dtpDocumentDateTo.Text = Convert.ToDateTime(My_DataRow["TransactionDate"].ToString());
                            ViewState["Set_Readonly_Columns_RefDoc"] = true;
                            ViewState["RefDocIDTo"] = hdfToRefDocID.Value;
                            ViewState["RefDocRefID"] = hdfRefDocReferenceID.Value;
                            ViewState["RefDocumentNoTo"] = txtDocumentNoTo.Text;
                            ViewState["RefDocumentDateTo"] = dtpDocumentDateTo.SelectedDate;
                            ViewState["RefDocumentType"] = cmbRefDocType.SelectedValue;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                        }
                        else
                        {
                            hdfToRefDocID.Value = "";
                            hdfRefDocReferenceID.Value = "";
                            txtDocumentNoTo.Text = "";
                            dtpDocumentDateTo.SelectedDate = null;
                            ViewState["Set_Readonly_Columns_RefDoc"] = false;
                            ViewState["RefDocDetailSearch"] = false;
                            // Set_Grid_Value_From_DataSet(0, 0, false, "", "", objLogin_Information.NullDate, objLogin_Information.NullDate, false);
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNoTo);
                        }
                        ViewState["ImageButtonClicked"] = false;
                    }
                    else
                    {
                        if (((cmbCustomerType.SelectedValue) != BL_Common.Common.Const_Zero_Value_In_String_DataType) && (hdfCustomerID.Value == "" || txtCustomerName.Text == ""))
                        {
                            ajxmngr.Alert((ViewState["SD_TPackSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString());
                            Set_Focus_To_Next_Control(txtCustomerCode);
                        }
                        else
                        {
                            ajxmngr.Alert((ViewState["SD_TPackSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                            Set_Focus_To_Next_Control(txtCustomerCode);

                        }

                    }

                }
                else
                {
                    txtDocumentNoTo.Text = "";
                    hdfToRefDocID.Value = "";
                    hdfRefDocReferenceID.Value = "";
                    dtpDocumentDateTo.SelectedDate = null;
                    ajxmngr.Alert((ViewState["SD_TPackSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString());
                    //  Set_Grid_Value_From_DataSet(0, 0, false, "", "", objLogin_Information.NullDate, objLogin_Information.NullDate, false);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                }


            }
            catch
            {
                ViewState["Set_Readonly_Columns_RefDoc"] = false;
                ViewState["Set_Edit_Delete_Column"] = true;
                ViewState["ImageButtonClicked"] = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
            }
        }

        protected void txtItem_TextChanged(object sender, EventArgs e)
        {
            //objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            //DataRow My_DataRow;
            //int varModuleDetailID, varModuleReferenceID;
            //System.Text.StringBuilder strModalWin = new System.Text.StringBuilder();
            //LinkButton lnkbtnAttribute = new LinkButton();

            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdPackSlipDetail_ItemCode.ToString()), out My_DataRow,
            //    objLogin_Information.LoginCompanyID, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, (sender as TextBox).Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);

            //(varGridEditableItem[pconst_grdPackSlipDetail_ItemIDComp].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            //(varGridEditableItem[pconst_grdPackSlipDetail_ItemCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            //(varGridEditableItem[pconst_grdPackSlipDetail_Item].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            //(varGridEditableItem[pconst_grdPackSlipDetail_UOMID].Controls[0] as RadNumericTextBox).Text = My_DataRow["BaseUOMID"].ToString();
            //(varGridEditableItem[pconst_grdPackSlipDetail_UOMCode].Controls[0] as TextBox).Text = My_DataRow["BaseUOMCode"].ToString();
            //(varGridEditableItem[pconst_grdPackSlipDetail_UOM].Controls[0] as TextBox).Text = My_DataRow["BaseUOM"].ToString();
            //(varGridEditableItem[pconst_grdPackSlipDetail_ClassManagementID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ClassManagementID"].ToString();
            ////(varGridEditableItem[pconst_grdPackSlipDetail_StandardCost].Controls[0] as RadNumericTextBox).Text = My_DataRow["StandardCost"].ToString();
            //(varGridEditableItem[pconst_grdPackSlipDetail_DecimalAllowed].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["DecimalAllowed"].ToString() == "" ? "false" : My_DataRow["DecimalAllowed"].ToString());

            //BL_Common.Grid_Common_Function.SetNumberFormat(varGridEditableItem, (varGridEditableItem[pconst_grdPackSlipDetail_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdPackSlipDetail_PackSlipQuantity, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);

            //if ((varGridEditableItem[pconst_grdPackSlipDetail_ItemIDComp].Controls[0] as RadNumericTextBox).Text != 0.ToString() && My_DataRow["ClassManagementID"].ToString() != 0.ToString() && My_DataRow["ClassManagementID"].ToString() != "")
            //{
            //    varModuleDetailID = Convert.ToInt32((varGridEditableItem[pconst_grdPackSlipDetail_ItemRequestDetailID].Controls[0] as RadNumericTextBox).Text == "" ? 0.ToString() : (varGridEditableItem[pconst_grdPackSlipDetail_ItemRequestDetailID].Controls[0] as RadNumericTextBox).Text);
            //    varModuleReferenceID = Convert.ToInt32((varGridEditableItem[pconst_grdPackSlipDetail_ReferenceID].Controls[0] as RadNumericTextBox).Text == "" ? 0.ToString() : (varGridEditableItem[pconst_grdPackSlipDetail_ReferenceID].Controls[0] as RadNumericTextBox).Text);
            //    hdfModuleDetailID.Value = varModuleDetailID.ToString();
            //    hdfModuleReferenceID.Value = varModuleReferenceID.ToString();
            //    hdfClassID.Value = My_DataRow["ClassManagementID"].ToString();

            //    if (varModuleDetailID != 0)
            //    {
            //        ViewState["PackSlip_Detail_SerialNo"] = 0;
            //    }
            //    lnkbtnAttribute = (LinkButton)varGridEditableItem[pconst_grdPackSlipDetail_ItemAttribute].FindControl("lnkbtnAttribute");
            //    lnkbtnAttribute.Visible = true;
            //    lnkbtnAttribute.Attributes.Add("onclick", "Open_MM_CommonItemAttributeWindow(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemRequest) + "," + My_DataRow["ClassManagementID"].ToString() + "," + varModuleDetailID + "," + varModuleReferenceID + "," + ViewState["PackSlip_Detail_SerialNo"].ToString() + ")");
            //}
            //else
            //{
            //    lnkbtnAttribute.Visible = false;
            //}
            //ViewState["SearchComponentButtonClicked"] = false;

            //if ((varGridEditableItem[pconst_grdPackSlipDetail_ItemIDComp].Controls[0] as RadNumericTextBox).Text == "")
            //{
            //    BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdPackSlipDetail, varGridEditableItem.ItemIndex, pconst_grdPackSlipDetail_ItemCode, false);
            //}
            //else
            //{
            //    BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdPackSlipDetail, varGridEditableItem.ItemIndex, pconst_grdPackSlipDetail_PackSlipQuantity, false);
            //}


        }

        protected void txtUOM_TextChanged(object sender, EventArgs e)
        {

            //objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            //DataRow My_DataRow; DataSet My_DataSet = new DataSet();
            ////Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdPackSlipDetail_UOMCode.ToString()), out My_DataRow);
            ////Session, (sender as TextBox).Text.Trim(), 0, false, BL_Common.Common.Enum_SituationID.None);

            //if (Convert.ToByte((varGridEditableItem[pconst_grdPackSlipDetail_ItemTypeID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
            //{
            //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdPackSlipDetail_UOMCode.ToString()), out My_DataRow,
            //        (sender as TextBox).Text.Trim(), ((varGridEditableItem[pconst_grdPackSlipDetail_ItemIDComp].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdPackSlipDetail_ItemIDComp].Controls[0] as RadNumericTextBox).Text), false, true, BL_Common.Common.Enum_SituationID.None);
            //}
            //else
            //{
            //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdPackSlipDetail_UOMCode.ToString()), out My_DataRow,
            //        (sender as TextBox).Text.Trim(), ((varGridEditableItem[pconst_grdPackSlipDetail_ItemID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdPackSlipDetail_ItemID].Controls[0] as RadNumericTextBox).Text), false, true, BL_Common.Common.Enum_SituationID.None);
            //}

            //(varGridEditableItem[pconst_grdPackSlipDetail_UOMID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            //(varGridEditableItem[pconst_grdPackSlipDetail_UOMCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            //(varGridEditableItem[pconst_grdPackSlipDetail_UOM].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            //(varGridEditableItem[pconst_grdPackSlipDetail_DecimalAllowed].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["DecimalAllowed"].ToString() == "" ? "false" : My_DataRow["DecimalAllowed"].ToString());

            //BL_Common.Grid_Common_Function.SetNumberFormat(varGridEditableItem, (varGridEditableItem[pconst_grdPackSlipDetail_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdPackSlipDetail_PackSlipQuantity, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);

            //ViewState["SearchComponentButtonClicked"] = false;
            //if (My_DataRow["ID"].ToString() == "")
            //{
            //    if (objLogin_Information.MultiLanguageSupported == true)
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdPackSlipDetail_UOMCode].Controls[0] as TextBox));
            //    }
            //    else
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdPackSlipDetail_UOM].Controls[0] as TextBox));
            //    }
            //}
            //else
            //{
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdPackSlipDetail_PackSlipQuantity].Controls[0] as RadNumericTextBox));
            //}
        }

        #region Clear_Controls_On_Change
        protected void Clear_Controls_On_Change(bool varDeleteOUinfo, bool varFromSalesOrganization, bool varDeleteSOInfo, bool varFromCustomer, bool varDeleteCustomerInfo)
        {
            if (varDeleteOUinfo)
            {
                hdfOrganizationUnitID.Value = "";
                hdfOUCalendarStartingDate.Value = "";
                txtOrganizationUnitCode.Text = "";
                txtOrganizationUnit.Text = "";
            }

            if (varFromSalesOrganization == true)
            {
                if (varDeleteSOInfo == true)
                {
                    hdfSoID.Value = "";
                    txtSalesOrganizationCode.Text = "";
                    txtSODesc.Text = "";
                }
                hdfDistributionChannelID.Value = "";
                txtDistributionChannelCode.Text = "";
                txtDistributionChannel.Text = "";
                hdfRefDocReferenceID.Value = "";

                txtDocumentNoFrom.Text = "";
                txtDocumentNoTo.Text = "";
                dtpDocumentDateFrom.SelectedDate = null;
                dtpDocumentDateTo.SelectedDate = null;
            }

            if (varFromCustomer == true)
            {
                if (varDeleteCustomerInfo == true)
                {
                    hdfCustomerID.Value = "";
                    txtCustomerCode.Text = "";
                    txtCustomer.Text = "";
                }
                hdfCustomerBranchID.Value = "";
                txtCustomerBranchCode.Text = "";
                txtCustomerBranch.Text = "";
            }
        }
        #endregion


        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //if ((grdPackSlipDetail.Items.Count != 0))
            //{
            //   // BL_Common.Error_Message.ShowConfirm((ViewState["SD_TPackSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
            //    BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
            //    ViewState["ConfirmationPostBack_OrganizationUnit"] = true;
            //    return;
            //}

            DataRow My_DataRow;
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow);
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtOrganizationUnitCode.Text.Trim());
            hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            txtOrganizationUnit.Text = My_DataRow["Description"].ToString();
            hdfOUCalendarStartingDate.Value = My_DataRow["OUCalendarStartingDate"].ToString();

            ViewState["OrganizationUnitID"] = hdfOrganizationUnitID.Value;
            ViewState["OrganizationUnitCode"] = txtOrganizationUnitCode.Text;
            ViewState["OrganizationUnit"] = txtOrganizationUnit.Text;
            ViewState["OUCalendarStartingDate"] = hdfOUCalendarStartingDate.Value;

            if (hdfOrganizationUnitID.Value != "" && hdfOrganizationUnitID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, true, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, txtSalesOrganizationCode.Text.Trim(), false, true, txtSalesOrganizationCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, "", false, true, BL_Common.Common.Enum_SituationID.None);
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtSalesOrganizationCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSalesOrganizationCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, "", false, true, BL_Common.Common.Enum_SituationID.None);
                hdfSoID.Value = My_DataRow["ID"].ToString();
                txtSalesOrganizationCode.Text = My_DataRow["Code"].ToString();
                txtSODesc.Text = My_DataRow["Description"].ToString();
                hdfDistributionChannelID.Value = My_DataRow["DistributionChannelID"].ToString();
                txtDistributionChannelCode.Text = My_DataRow["DistributionChannelCode"].ToString();
                txtDistributionChannel.Text = My_DataRow["DistributionChannel"].ToString();

                Set_Numbering_System_Sales_organization();
                Clear_Controls_On_Change(false, false, false, true, true);
            }
            else
            {
                cmbNumberingType.Items.Clear();
                txtNumberingSystem.Text = "";
                Clear_Controls_On_Change(true, true, true, true, true);
            }
            Set_Focus_To_Next_Control(txtOrganizationUnitCode);
            ViewState["ImageButtonClicked"] = false;
            ViewState["ConfirmationFrom_Organization_Unit"] = false;
        }

        protected void txtSalesOrganizationCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (hdfOrganizationUnitID.Value != "")
            {



                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, txtSalesOrganizationCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSalesOrganizationCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfSoID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSoID.Value), txtSalesOrganizationCode.Text.Trim(), false, false, BL_Common.Common.Enum_SituationID.None);

                Clear_Controls_On_Change(false, true, false, false, false);

                hdfSoID.Value = My_DataRow["ID"].ToString();
                txtSalesOrganizationCode.Text = My_DataRow["Code"].ToString();
                txtSODesc.Text = My_DataRow["Description"].ToString();

                hdfDistributionChannelID.Value = My_DataRow["DistributionChannelID"].ToString();
                txtDistributionChannelCode.Text = My_DataRow["DistributionChannelCode"].ToString();
                txtDistributionChannel.Text = My_DataRow["DistributionChannel"].ToString();
                ViewState["ImageButtonClicked"] = false;
            }
            else
            {
                ajxmngr.Alert((ViewState["SD_TPackSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
            // Set_Focus_To_Next_Control(sender as Control);
        }

        protected void imgbtnDistributionChannel_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDistributionChannel_TextChanged(sender, e);
        }
        protected void txtDistributionChannel_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToInt32(hdfSoID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSoID.Value) != 0)
            {
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MDistributionChannel, txtDistributionChannelCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDistributionChannelCode.ID, out My_DataRow, txtDistributionChannelCode.Text.Trim(), 0, Convert.ToInt32(hdfSoID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSoID.Value), BL_Common.Common.Enum_SituationID.None);
                hdfDistributionChannelID.Value = My_DataRow["ID"].ToString();
                txtDistributionChannelCode.Text = My_DataRow["Code"].ToString();
                txtDistributionChannel.Text = My_DataRow["Description"].ToString();

                Set_Focus_To_Next_Control(sender as Control);
            }
            else
            {
                //ajxmngr.Alert((Session["SD_TSaleQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesOrganizationCode);
            }
            ViewState["ImageButtonClicked"] = false;
        }

        protected void txtPackSlipNumber_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip, txtPackSlipNumber.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPackSlipNumber.ID, out My_DataRow);

            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["TransactionNumber"].ToString() != "")
            {
                txtPackSlipNumber.Text = My_DataRow["TransactionNumber"].ToString();
                ViewState["Search_From_TextChange"] = true;
                btnSearch_Click(sender, e);
            }
            else
            {
                if (dtpPackSlipDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpPackSlipDate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceEntryNumber);
                }
            }
        }

        protected void txtReversalNumber_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Ten, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip, txtReversalNumber.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtReversalNumber.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfSoID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSoID.Value), 0, objLogin_Information.LoginReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse), txtReversalNumber.Text.Trim(), 0, 0, "", Convert.ToByte(BL_Common.Common.Enum_SituationID.Ten));


            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["TransactionNumber"].ToString() != "")
            {
                txtReversalNumber.Text = My_DataRow["TransactionNumber"].ToString();
                ViewState["Search_From_Reversal_TextChange"] = true;
                btnSearch_Click(sender, e);
            }
            else
            {
                if (dtpReversalDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReversalDate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReversalRemark);
                }
            }
        }
        protected void txtBank_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //sudhir
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, txtBankCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtBankCode.ID, out My_DataRow, 0, 0, txtBankCode.Text, false, false, 0, BL_Common.Common.Enum_SituationID.None);

            hdfBankID.Value = My_DataRow["ID"].ToString();
            txtBankCode.Text = My_DataRow["Code"].ToString();
            txtBank.Text = My_DataRow["Description"].ToString();

            ViewState["ImageButtonClicked"] = false;

            if (txtBankCode.Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }

        }
        protected void imgbtnBank_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtBank_TextChanged(sender, e);
        }

        protected void imgbtnManufacturer_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtManufacturer_TextChanged(sender, e);
        }

        protected void txtManufacturer_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, txtBankCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtBankCode.ID, out My_DataRow,
            //    0, 0, txtBankCode.Text, false, false, 0, BL_Common.Common.Enum_SituationID.None);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtManufacturerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtManufacturerCode.ID, out My_DataRow);


            hdfManufacturerID.Value = My_DataRow["ID"].ToString();
            txtManufacturerCode.Text = My_DataRow["Code"].ToString();
            txtManufacturer.Text = My_DataRow["Description"].ToString();

            ViewState["ImageButtonClicked"] = false;

            if (txtManufacturerCode.Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtManufacturerCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
        }


        protected void Set_Numbering_System_Sales_organization()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
            ViewState["NumberingSyatem_DefaultValue"] = cmbNumberingType.SelectedValue;
            if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                if (cmbNumberingType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    txtNumberingSystem.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                    Set_Numbering_System_ViewState();
                }
                else
                {
                    txtNumberingSystem.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }

        }

        private void Set_Issueing_Locations(GridEditableItem varGridItem, byte varCase)
        {
            BL_Common.Login_Information objLogin_Information;
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            switch (varCase)
            {
                case varConstOrganizationUnit:
                    {
                        if (
                            (varGridItem[pconst_grdPackSlipDetail_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text == "" ||
                            (varGridItem[pconst_grdPackSlipDetail_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text == BL_Common.Common.Const_Zero_Value_In_String_DataType
                            )
                        {
                            grdPackSlipDetail.Columns[pconst_grdPackSlipDetail_ColIndex_StorageLocationID].UniqueName = pconst_grdPackSlipDetail_StorageLocationIDComp;

                            if (objLogin_Information.MultiLanguageSupported == true)
                            {
                                (varGridItem[pconst_grdPackSlipDetail_WarehouseCode].Controls[0] as TextBox).ReadOnly = false;
                                (varGridItem[pconst_grdPackSlipDetail_WarehouseCode].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                                (varGridItem[pconst_grdPackSlipDetail_StorageLocationCode].Controls[0] as TextBox).ReadOnly = false;
                                (varGridItem[pconst_grdPackSlipDetail_StorageLocationCode].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;

                                //else
                                //{
                                //    (varGridItem[pconst_grdPackSlipDetail_StorageLocationCode].Controls[0] as TextBox).ReadOnly = true;
                                //    (varGridItem[pconst_grdPackSlipDetail_StorageLocationCode].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;

                                //}
                            }
                            else
                            {
                                (varGridItem[pconst_grdPackSlipDetail_Warehouse].Controls[0] as TextBox).ReadOnly = false;
                                (varGridItem[pconst_grdPackSlipDetail_Warehouse].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                                (varGridItem[pconst_grdPackSlipDetail_StorageLocation].Controls[0] as TextBox).ReadOnly = false;
                                (varGridItem[pconst_grdPackSlipDetail_StorageLocation].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;

                            }
                        }
                        else
                        //{   if(Convert.ToInt32((varGridItem[pconst_grdPackSlipDetail_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridItem[pconst_grdPackSlipDetail_OrganizationUnitID].Controls) )
                        {
                            grdPackSlipDetail.Columns[pconst_grdPackSlipDetail_ColIndex_StorageLocationID].UniqueName = pconst_grdPackSlipDetail_StorageLocationID;
                            if (objLogin_Information.MultiLanguageSupported == true)
                            {
                                (varGridItem[pconst_grdPackSlipDetail_WarehouseCode].Controls[0] as TextBox).ReadOnly = true;
                                (varGridItem[pconst_grdPackSlipDetail_WarehouseCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                                if (Convert.ToInt32((varGridItem[pconst_grdPackSlipDetail_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridItem[pconst_grdPackSlipDetail_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text) != Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value))
                                {
                                    (varGridItem[pconst_grdPackSlipDetail_StorageLocationCode].Controls[0] as TextBox).ReadOnly = true;
                                    (varGridItem[pconst_grdPackSlipDetail_StorageLocationCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                                }
                                else
                                {
                                    grdPackSlipDetail.Columns[pconst_grdPackSlipDetail_ColIndex_StorageLocationID].UniqueName = pconst_grdPackSlipDetail_StorageLocationIDComp;

                                }
                            }
                            else
                            {
                                (varGridItem[pconst_grdPackSlipDetail_Warehouse].Controls[0] as TextBox).ReadOnly = true;
                                (varGridItem[pconst_grdPackSlipDetail_Warehouse].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                                if (Convert.ToInt32((varGridItem[pconst_grdPackSlipDetail_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridItem[pconst_grdPackSlipDetail_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text) != Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value))
                                {
                                    (varGridItem[pconst_grdPackSlipDetail_StorageLocation].Controls[0] as TextBox).ReadOnly = true;
                                    (varGridItem[pconst_grdPackSlipDetail_StorageLocation].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                                }
                                else
                                {
                                    grdPackSlipDetail.Columns[pconst_grdPackSlipDetail_ColIndex_StorageLocationID].UniqueName = pconst_grdPackSlipDetail_StorageLocationIDComp;

                                }
                            }
                            //  }
                        }
                    }
                    break;

                case varConstWarehouse:
                    {
                        if (
                             (varGridItem[pconst_grdPackSlipDetail_WarehouseID].Controls[0] as RadNumericTextBox).Text == "" ||
                             (varGridItem[pconst_grdPackSlipDetail_WarehouseID].Controls[0] as RadNumericTextBox).Text == BL_Common.Common.Const_Zero_Value_In_String_DataType
                             )
                        {
                            grdPackSlipDetail.Columns[pconst_grdPackSlipDetail_ColIndex_StorageLocationID].UniqueName = pconst_grdPackSlipDetail_StorageLocationIDComp;
                            if (objLogin_Information.MultiLanguageSupported == true)
                            {
                                (varGridItem[pconst_grdPackSlipDetail_OrganizationUnitCode].Controls[0] as TextBox).ReadOnly = false;
                                (varGridItem[pconst_grdPackSlipDetail_OrganizationUnitCode].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                                (varGridItem[pconst_grdPackSlipDetail_StorageLocationCode].Controls[0] as TextBox).ReadOnly = false;
                                (varGridItem[pconst_grdPackSlipDetail_StorageLocationCode].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                            }
                            else
                            {
                                (varGridItem[pconst_grdPackSlipDetail_OrganizationUnit].Controls[0] as TextBox).ReadOnly = false;
                                (varGridItem[pconst_grdPackSlipDetail_OrganizationUnit].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                                (varGridItem[pconst_grdPackSlipDetail_StorageLocation].Controls[0] as TextBox).ReadOnly = false;
                                (varGridItem[pconst_grdPackSlipDetail_StorageLocation].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                            }
                        }
                        else
                        {
                            grdPackSlipDetail.Columns[pconst_grdPackSlipDetail_ColIndex_StorageLocationID].UniqueName = pconst_grdPackSlipDetail_StorageLocationID;
                            if (objLogin_Information.MultiLanguageSupported == true)
                            {
                                (varGridItem[pconst_grdPackSlipDetail_OrganizationUnitCode].Controls[0] as TextBox).ReadOnly = true;
                                (varGridItem[pconst_grdPackSlipDetail_OrganizationUnitCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                                (varGridItem[pconst_grdPackSlipDetail_StorageLocationCode].Controls[0] as TextBox).ReadOnly = true;
                                (varGridItem[pconst_grdPackSlipDetail_StorageLocationCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                            }
                            else
                            {
                                (varGridItem[pconst_grdPackSlipDetail_OrganizationUnit].Controls[0] as TextBox).ReadOnly = true;
                                (varGridItem[pconst_grdPackSlipDetail_OrganizationUnit].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                                (varGridItem[pconst_grdPackSlipDetail_StorageLocation].Controls[0] as TextBox).ReadOnly = true;
                                (varGridItem[pconst_grdPackSlipDetail_StorageLocation].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                            }
                        }
                    }
                    break;
                case varConstStorageLocation:
                    {
                        if (
                            (varGridItem[grdPackSlipDetail.Columns[pconst_grdPackSlipDetail_ColIndex_StorageLocationID].UniqueName].Controls[0] as RadNumericTextBox).Text == "" ||
                            (varGridItem[grdPackSlipDetail.Columns[pconst_grdPackSlipDetail_ColIndex_StorageLocationID].UniqueName].Controls[0] as RadNumericTextBox).Text == BL_Common.Common.Const_Zero_Value_In_String_DataType
                            )
                        {
                            if (objLogin_Information.MultiLanguageSupported == true)
                            {
                                (varGridItem[pconst_grdPackSlipDetail_WarehouseCode].Controls[0] as TextBox).ReadOnly = false;
                                (varGridItem[pconst_grdPackSlipDetail_WarehouseCode].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                                (varGridItem[pconst_grdPackSlipDetail_OrganizationUnitCode].Controls[0] as TextBox).ReadOnly = false;
                                (varGridItem[pconst_grdPackSlipDetail_OrganizationUnitCode].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                            }
                            else
                            {
                                (varGridItem[pconst_grdPackSlipDetail_Warehouse].Controls[0] as TextBox).ReadOnly = false;
                                (varGridItem[pconst_grdPackSlipDetail_Warehouse].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                                (varGridItem[pconst_grdPackSlipDetail_OrganizationUnit].Controls[0] as TextBox).ReadOnly = false;
                                (varGridItem[pconst_grdPackSlipDetail_OrganizationUnit].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                            }
                        }
                        else
                        {
                            if (objLogin_Information.MultiLanguageSupported == true)
                            {
                                (varGridItem[pconst_grdPackSlipDetail_WarehouseCode].Controls[0] as TextBox).ReadOnly = true;
                                (varGridItem[pconst_grdPackSlipDetail_WarehouseCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                                (varGridItem[pconst_grdPackSlipDetail_OrganizationUnitCode].Controls[0] as TextBox).ReadOnly = true;
                                (varGridItem[pconst_grdPackSlipDetail_OrganizationUnitCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                            }
                            else
                            {
                                (varGridItem[pconst_grdPackSlipDetail_Warehouse].Controls[0] as TextBox).ReadOnly = true;
                                (varGridItem[pconst_grdPackSlipDetail_Warehouse].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                                (varGridItem[pconst_grdPackSlipDetail_OrganizationUnit].Controls[0] as TextBox).ReadOnly = true;
                                (varGridItem[pconst_grdPackSlipDetail_OrganizationUnit].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                            }
                        }
                    }
                    break;

                case varConstNewRow:
                    {
                        grdPackSlipDetail.Columns[pconst_grdPackSlipDetail_ColIndex_StorageLocationID].UniqueName = pconst_grdPackSlipDetail_StorageLocationIDComp;
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            (varGridItem[pconst_grdPackSlipDetail_WarehouseCode].Controls[0] as TextBox).ReadOnly = false;
                            (varGridItem[pconst_grdPackSlipDetail_WarehouseCode].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                            (varGridItem[pconst_grdPackSlipDetail_OrganizationUnitCode].Controls[0] as TextBox).ReadOnly = false;
                            (varGridItem[pconst_grdPackSlipDetail_OrganizationUnitCode].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                            (varGridItem[pconst_grdPackSlipDetail_StorageLocationCode].Controls[0] as TextBox).ReadOnly = false;
                            (varGridItem[pconst_grdPackSlipDetail_StorageLocationCode].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                        }
                        else
                        {
                            (varGridItem[pconst_grdPackSlipDetail_Warehouse].Controls[0] as TextBox).ReadOnly = false;
                            (varGridItem[pconst_grdPackSlipDetail_Warehouse].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                            (varGridItem[pconst_grdPackSlipDetail_OrganizationUnit].Controls[0] as TextBox).ReadOnly = false;
                            (varGridItem[pconst_grdPackSlipDetail_OrganizationUnit].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                            (varGridItem[pconst_grdPackSlipDetail_StorageLocation].Controls[0] as TextBox).ReadOnly = false;
                            (varGridItem[pconst_grdPackSlipDetail_StorageLocation].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                        }
                    }
                    break;
            }







            //if (
            //    ((varGridItem[pconst_grdPackSlipDetail_WarehouseID].Controls[0] as RadNumericTextBox).Text == "" ||
            //    (varGridItem[pconst_grdPackSlipDetail_WarehouseID].Controls[0] as RadNumericTextBox).Text == BL_Common.Common.Const_Zero_Value_In_String_DataType) &&
            //    ((varGridItem[pconst_grdPackSlipDetail_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text == "" ||
            //    (varGridItem[pconst_grdPackSlipDetail_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            //    )
            //{
            //    (varGridItem[pconst_grdPackSlipDetail_StorageLocationCode].Controls[0] as TextBox).ReadOnly = false;
            //    (varGridItem[pconst_grdPackSlipDetail_StorageLocation].Controls[0] as TextBox).ReadOnly = false;
            //    (varGridItem[pconst_grdPackSlipDetail_StorageLocationCode].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
            //    (varGridItem[pconst_grdPackSlipDetail_StorageLocation].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
            //}
            //else
            //{
            //    (varGridItem[pconst_grdPackSlipDetail_StorageLocationCode].Controls[0] as TextBox).ReadOnly = true;
            //    (varGridItem[pconst_grdPackSlipDetail_StorageLocation].Controls[0] as TextBox).ReadOnly = true;
            //    (varGridItem[pconst_grdPackSlipDetail_StorageLocationCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
            //    (varGridItem[pconst_grdPackSlipDetail_StorageLocation].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
            //}

        }

        //private void Set_Issueing_OUWH(GridEditableItem varGridItem)
        //{

        //    if (
        //        ((varGridItem[pconst_grdPackSlipDetail_StorageLocationID].Controls[0] as RadNumericTextBox).Text == "" ||
        //        (varGridItem[pconst_grdPackSlipDetail_StorageLocationID].Controls[0] as RadNumericTextBox).Text == BL_Common.Common.Const_Zero_Value_In_String_DataType)
        //        )
        //    {
        //        (varGridItem[pconst_grdPackSlipDetail_OrganizationUnitCode].Controls[0] as TextBox).ReadOnly = false;
        //        (varGridItem[pconst_grdPackSlipDetail_OrganizationUnit].Controls[0] as TextBox).ReadOnly = false;
        //        (varGridItem[pconst_grdPackSlipDetail_WarehouseCode].Controls[0] as TextBox).ReadOnly = false;
        //        (varGridItem[pconst_grdPackSlipDetail_Warehouse].Controls[0] as TextBox).ReadOnly = false;
        //    }
        //    else
        //    {
        //        (varGridItem[pconst_grdPackSlipDetail_OrganizationUnitCode].Controls[0] as TextBox).ReadOnly = true;
        //        (varGridItem[pconst_grdPackSlipDetail_OrganizationUnit].Controls[0] as TextBox).ReadOnly = true;
        //        (varGridItem[pconst_grdPackSlipDetail_WarehouseCode].Controls[0] as TextBox).ReadOnly = true;
        //        (varGridItem[pconst_grdPackSlipDetail_Warehouse].Controls[0] as TextBox).ReadOnly = true;
        //    }

        //}

        protected void txtPackSlipUnits_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information;
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

            if (((varGridEditableItem[pconst_grdPackSlipDetail_Weight].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdPackSlipDetail_Weight].Controls[0] as TextBox).Text) == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                (varGridEditableItem[pconst_grdPackSlipDetail_NetWeight].Controls[0] as TextBox).Text = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                (varGridEditableItem[pconst_grdPackSlipDetail_GrossWeight].Controls[0] as TextBox).Text = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            }
            else
            {
                (varGridEditableItem[pconst_grdPackSlipDetail_NetWeight].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (varGridEditableItem[pconst_grdPackSlipDetail_PackSlipQuantity].Controls[0] as TextBox).Text)) * Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (varGridEditableItem[pconst_grdPackSlipDetail_Weight].Controls[0] as TextBox).Text))).ToString());
                (varGridEditableItem[pconst_grdPackSlipDetail_GrossWeight].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (varGridEditableItem[pconst_grdPackSlipDetail_PackSlipQuantity].Controls[0] as TextBox).Text)) * Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (varGridEditableItem[pconst_grdPackSlipDetail_Weight].Controls[0] as TextBox).Text))).ToString());
            }

            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdPackSlipDetail_NoOfCartons].Controls[0] as TextBox));


        }

        protected void txtOrganizationUnit_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information;
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, (sender as TextBox).Text.Trim(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdPackSlipDetail_OrganizationUnitCode.ToString()), out My_DataRow,
                objLogin_Information.LoginCompanyID, 0, (sender as TextBox).Text, false, true, BL_Common.Common.Enum_SituationID.Two);

            if (grdPackSlipDetail.Columns[pconst_grdPackSlipDetail_ColIndex_StorageLocationID].UniqueName.Contains("#"))
            {
                (varGridEditableItem[pconst_grdPackSlipDetail_StorageLocationIDComp].Controls[0] as RadNumericTextBox).Text = "";
            }
            else
            {
                (varGridEditableItem[pconst_grdPackSlipDetail_StorageLocationID].Controls[0] as RadNumericTextBox).Text = "";
            }
            (varGridEditableItem[pconst_grdPackSlipDetail_StorageLocationCode].Controls[0] as TextBox).Text = "";
            (varGridEditableItem[pconst_grdPackSlipDetail_StorageLocation].Controls[0] as TextBox).Text = "";
            (varGridEditableItem[pconst_grdPackSlipDetail_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdPackSlipDetail_OrganizationUnitCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdPackSlipDetail_OrganizationUnit].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            Set_Issueing_Locations(varGridEditableItem, varConstOrganizationUnit);

            if ((varGridEditableItem[pconst_grdPackSlipDetail_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text == "")
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdPackSlipDetail_OrganizationUnitCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdPackSlipDetail_OrganizationUnit].Controls[0] as TextBox));
                }
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdPackSlipDetail_WarehouseCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdPackSlipDetail_Warehouse].Controls[0] as TextBox));
                }
            }
            ViewState["SearchComponentButtonClicked"] = false;
        }

        protected void txtWareHouse_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information;
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, (sender as TextBox).Text.Trim(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdPackSlipDetail_WarehouseCode.ToString()), out My_DataRow,
                objLogin_Information.LoginCompanyID, 0, (sender as TextBox).Text, 0, false, true, false, true, BL_Common.Common.Enum_SituationID.Three);


            (varGridEditableItem[pconst_grdPackSlipDetail_WarehouseID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdPackSlipDetail_WarehouseCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdPackSlipDetail_Warehouse].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            Set_Issueing_Locations(varGridEditableItem, varConstWarehouse);
            if ((varGridEditableItem[pconst_grdPackSlipDetail_WarehouseID].Controls[0] as RadNumericTextBox).Text == "")
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdPackSlipDetail_WarehouseCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdPackSlipDetail_Warehouse].Controls[0] as TextBox));
                }
            }
            else
            {

                if (Convert.ToByte((varGridEditableItem[pconst_grdPackSlipDetail_ItemTypeID].Controls[0] as RadComboBox).SelectedValue) == (Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular)))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdPackSlipDetail_StockTypeIDComp].Controls[0] as RadComboBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdPackSlipDetail_StockTypeID].Controls[0] as RadComboBox));
                }
            }
            ViewState["SearchComponentButtonClicked"] = false;
        }

        protected void txtStorageLocation_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information;
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location, (sender as TextBox).Text.Trim(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdPackSlipDetail_StorageLocationCode.ToString()), out My_DataRow,
                0, (sender as TextBox).Text, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), false, true, BL_Common.Common.Enum_SituationID.None);

            //if (Convert.ToInt32((varGridEditableItem[pconst_grdPackSlipDetail_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdPackSlipDetail_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text) == Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)
            //    || ((((varGridEditableItem[pconst_grdPackSlipDetail_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdPackSlipDetail_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text) == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            //    && (((varGridEditableItem[pconst_grdPackSlipDetail_WarehouseID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdPackSlipDetail_WarehouseID].Controls[0] as RadNumericTextBox).Text) == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            //    // &&(((varGridEditableItem[pconst_grdPackSlipDetail_StorageLocationID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdPackSlipDetail_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text) == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            //    ))
            //{
            //    (varGridEditableItem[pconst_grdPackSlipDetail_StorageLocationIDComp].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            //}
            //else
            //{
            //    (varGridEditableItem[pconst_grdPackSlipDetail_StorageLocationID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            //}
            (varGridEditableItem[grdPackSlipDetail.Columns[pconst_grdPackSlipDetail_ColIndex_StorageLocationID].UniqueName].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdPackSlipDetail_StorageLocationCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdPackSlipDetail_StorageLocation].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            Set_Issueing_Locations(varGridEditableItem, varConstStorageLocation);
            if ((varGridEditableItem[grdPackSlipDetail.Columns[pconst_grdPackSlipDetail_ColIndex_StorageLocationID].UniqueName].Controls[0] as RadNumericTextBox).Text == "")
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdPackSlipDetail_StorageLocationCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdPackSlipDetail_StorageLocation].Controls[0] as TextBox));
                }

            }
            else
            {
                if (Convert.ToByte((varGridEditableItem[pconst_grdPackSlipDetail_ItemTypeID].Controls[0] as RadComboBox).SelectedValue) == (Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular)))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdPackSlipDetail_StockTypeIDComp].Controls[0] as RadComboBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdPackSlipDetail_StockTypeID].Controls[0] as RadComboBox));
                }
            }
            ViewState["SearchComponentButtonClicked"] = false;
        }

        protected void txtCustomerBranch_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information;
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info, (sender as TextBox).Text.Trim(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdPackSlipDetail_CustomerBranchCode.ToString()), out My_DataRow,
             Convert.ToInt32(hdfCustomerID.Value), 0, (sender as TextBox).Text, objLogin_Information.NullDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));

            (varGridEditableItem[pconst_grdPackSlipDetail_CustomerBranchID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdPackSlipDetail_CustomerBranchCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdPackSlipDetail_CustomerBranch].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            if ((varGridEditableItem[pconst_grdPackSlipDetail_CustomerBranchID].Controls[0] as RadNumericTextBox).Text == "")
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdPackSlipDetail_CustomerBranchCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdPackSlipDetail_CustomerBranch].Controls[0] as TextBox));
                }

            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdPackSlipDetail_Remark].Controls[0] as TextBox));
            }
            ViewState["SearchComponentButtonClicked"] = false;
        }

        #endregion

        #region grdPackSlipDetail

        protected void grdPackSlipDetail_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdPackSlipDetail.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdPackSlipDetail, (Session["SD_TPackSlip_DocumentDetail_Dataset"] as DataSet).Tables[pconstDataSet_Table_SD_tpackslipdetail], pconst_grdPackSlipDetail_Edit, pconst_grdPackSlipDetail_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;

                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, null, grdPackSlipDetail,
                            pconst_grdPackSlipDetail_SerialNo,
                            pconst_grdPackSlipDetail_DocRefDate,
                            pconst_grdPackSlipDetail_ShippingQuantity,
                            pconst_grdPackSlipDetail_PackSlipQuantity,
                            pconst_grdPackSlipDetail_PendingQuantity,
                            pconst_grdPackSlipDetail_AdhocRate,
                            pconst_grdPackSlipDetail_NoOfCartons,
                            pconst_grdPackSlipDetail_NetWeight,
                            pconst_grdPackSlipDetail_GrossWeight,
                            pconst_grdPackSlipDetail_CreationDate,
                            pconst_grdPackSlipDetail_ModificationDate);
            }//sudhir
        }

        protected void grdPackSlipDetail_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdPackSlipDetail.DataSource = (DataSet)Session["SD_TPackSlip_DocumentDetail_Dataset"];
            }
        }

        protected void grdPackSlipDetail_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdPackSlipDetail, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdPackSlipDetail, e, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution);
            //BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdPackSlipDetail);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            //int varModuleDetailID, varModuleReferenceID;

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                if ((item[pconst_grdPackSlipDetail_ItemTypeID].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || (item[pconst_grdPackSlipDetail_ItemTypeID].Controls[0] as RadComboBox).SelectedValue == "")
                {
                    (item[pconst_grdPackSlipDetail_ItemTypeID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_Itemtype);
                }
                ItemType_Changed();
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, (item[pconst_grdPackSlipDetail_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdPackSlipDetail_PackSlipQuantity, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);



                (item[pconst_grdPackSlipDetail_DocRefNo].Controls[0] as TextBox).ReadOnly = true;

                //(item[pconst_grdPackSlipDetail_DocRefDate].FindControl("txtRefDocInvoiceDate") as TextBox).ReadOnly = true;
                (item[pconst_grdPackSlipDetail_DocRefDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdPackSlipDetail_DocRefDate].Controls[0] as TextBox).Enabled = false;

                (item[pconst_grdPackSlipDetail_ItemTypeID].Controls[0] as RadComboBox).Enabled = false;
                (item[pconst_grdPackSlipDetail_ItemTypeID].Controls[0] as RadComboBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdPackSlipDetail_ItemCode].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdPackSlipDetail_ItemCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdPackSlipDetail_Item].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdPackSlipDetail_Item].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdPackSlipDetail_UOMCode].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdPackSlipDetail_UOMCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdPackSlipDetail_UOM].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdPackSlipDetail_UOM].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdPackSlipDetail_ShippingQuantity].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdPackSlipDetail_ShippingQuantity].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdPackSlipDetail_PendingQuantity].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdPackSlipDetail_PendingQuantity].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdPackSlipDetail_CustomerBranchCode].Controls[0] as TextBox).ReadOnly = true;

                (item[pconst_grdPackSlipDetail_CustomerBranchCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdPackSlipDetail_CustomerBranch].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdPackSlipDetail_CustomerBranch].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                if (Convert.ToByte((item[pconst_grdPackSlipDetail_ItemTypeID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.ADHOC))
                {
                    (item[pconst_grdPackSlipDetail_AdhocRate].Controls[0] as TextBox).ReadOnly = false;
                    (item[pconst_grdPackSlipDetail_AdhocRate].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                }
                else
                {
                    (item[pconst_grdPackSlipDetail_AdhocRate].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdPackSlipDetail_AdhocRate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                }


                if (
                    ((item[pconst_grdPackSlipDetail_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text != "") &&
                    ((item[pconst_grdPackSlipDetail_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    )
                {
                    Set_Issueing_Locations(item, varConstOrganizationUnit);
                }
                else if (
                    ((item[pconst_grdPackSlipDetail_WarehouseID].Controls[0] as RadNumericTextBox).Text != "") &&
                    ((item[pconst_grdPackSlipDetail_WarehouseID].Controls[0] as RadNumericTextBox).Text != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    )
                {
                    Set_Issueing_Locations(item, varConstWarehouse);
                }
                else if (grdPackSlipDetail.Columns[pconst_grdPackSlipDetail_ColIndex_StorageLocationID].UniqueName.Contains("#"))
                {
                    if (
                    ((item[pconst_grdPackSlipDetail_StorageLocationIDComp].Controls[0] as RadNumericTextBox).Text != "") &&
                    ((item[pconst_grdPackSlipDetail_StorageLocationIDComp].Controls[0] as RadNumericTextBox).Text != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    )
                    {
                        Set_Issueing_Locations(item, varConstStorageLocation);
                    }
                }
                else if (grdPackSlipDetail.Columns[pconst_grdPackSlipDetail_ColIndex_StorageLocationID].UniqueName.Contains("#") == false)
                {
                    if (
                    ((item[pconst_grdPackSlipDetail_StorageLocationID].Controls[0] as RadNumericTextBox).Text != "") &&
                    ((item[pconst_grdPackSlipDetail_StorageLocationID].Controls[0] as RadNumericTextBox).Text != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    )
                    {
                        Set_Issueing_Locations(item, varConstStorageLocation);
                    }
                }
                else
                {
                    Set_Issueing_Locations(item, varConstNewRow);
                }
                if (chkShowDetailInfo.Checked)
                {
                    (item[pconst_grdPackSlipDetail_NoOfCartons].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                    (item[pconst_grdPackSlipDetail_NetWeight].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                    (item[pconst_grdPackSlipDetail_GrossWeight].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                    if (Convert.ToBoolean((item[pconst_grdPackSlipDetail_FromSO].Controls[0] as TextBox).Text == "" ? "false" : (item[pconst_grdPackSlipDetail_FromSO].Controls[0] as TextBox).Text) && (item[pconst_grdPackslipDetail_CustomerPONo].Controls[0] as TextBox).Text != "")
                    {
                        (item[pconst_grdPackslipDetail_CustomerPONo].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                        (item[pconst_grdPackslipDetail_CustomerPONo].Controls[0] as TextBox).ReadOnly = true;
                    }
                    else
                    {
                        (item[pconst_grdPackslipDetail_CustomerPONo].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                    }
                }


                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdPackSlipDetail_ShippingQuantity, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdPackSlipDetail_PackSlipQuantity, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdPackSlipDetail_PendingQuantity, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdPackSlipDetail_AdhocRate, BL_Common.Common.Enum_TypeOfDecimalColumns.Rate);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdPackSlipDetail_NoOfCartons, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdPackSlipDetail_NetWeight, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdPackSlipDetail_GrossWeight, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);

                (item[pconst_grdPackSlipDetail_Item1].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdPackSlipDetail_Item1].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdPackSlipDetail_SerialNo].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdPackSlipDetail_SerialNo].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdPackSlipDetail_ShippingQuantity].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdPackSlipDetail_ShippingQuantity].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdPackSlipDetail_PendingQuantity].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdPackSlipDetail_PendingQuantity].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdPackSlipDetail_AdhocRate].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdPackSlipDetail_AdhocRate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdPackSlipDetail_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdPackSlipDetail_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdPackSlipDetail_ModificationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdPackSlipDetail_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdPackSlipDetail_DocRefDate].FindControl("txtRefDocInvoiceDate") as TextBox).ReadOnly = true;
                //(item[pconst_grdPackSlipDetail_DocRefDate].FindControl("txtRefDocInvoiceDate") as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdPackSlipDetail_DocRefDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (e.Item as GridEditableItem), grdPackSlipDetail,
                        pconst_grdPackSlipDetail_SerialNo,
                        pconst_grdPackSlipDetail_DocRefDate,
                        pconst_grdPackSlipDetail_ShippingQuantity,
                        pconst_grdPackSlipDetail_PackSlipQuantity,
                        pconst_grdPackSlipDetail_PendingQuantity,
                        pconst_grdPackSlipDetail_AdhocRate,
                        pconst_grdPackSlipDetail_NoOfCartons,
                        pconst_grdPackSlipDetail_NetWeight,
                        pconst_grdPackSlipDetail_GrossWeight,
                        pconst_grdPackSlipDetail_CreationDate,
                        pconst_grdPackSlipDetail_ModificationDate);

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    if (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID)
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdPackSlipDetail, e, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (item[pconst_grdPackslipDetail_CustomerPONo].Controls[0] as TextBox), (item[pconst_grdPackSlipDetail_Remark1].Controls[0] as TextBox));
                    }
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdPackSlipDetail, e, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (item[pconst_grdPackslipDetail_CustomerPONo].Controls[0] as TextBox), (item[pconst_grdPackSlipDetail_Remark].Controls[0] as TextBox));
                }
            }
            //if (e.Item is GridCommandItem)
            //{
            //    //hdfFixedColumnText1.Value = pconst_grdPackSlipDetail_Item + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            //}
        }

        protected void grdPackSlipDetail_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdPackSlipDetail_Row"] = e;

                ((e.Item as GridEditableItem)[pconst_grdPackSlipDetail_ItemCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdPackSlipDetail_ItemCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtItem_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, ((e.Item as GridEditableItem)[pconst_grdPackSlipDetail_ItemCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdPackSlipDetail_ItemCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdPackSlipDetail.ID);

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdPackSlipDetail_UOMCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdPackSlipDetail_UOMCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtUOM_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, ((e.Item as GridEditableItem)[pconst_grdPackSlipDetail_UOMCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdPackSlipDetail_UOMCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdPackSlipDetail.ID);

                    ((e.Item as GridEditableItem)[pconst_grdPackSlipDetail_PackSlipQuantity].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdPackSlipDetail_PackSlipQuantity].Controls[0] as TextBox).TextChanged += new EventHandler(txtPackSlipUnits_TextChanged);

                    ((e.Item as GridEditableItem)[pconst_grdPackSlipDetail_OrganizationUnitCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdPackSlipDetail_OrganizationUnitCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtOrganizationUnit_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, ((e.Item as GridEditableItem)[pconst_grdPackSlipDetail_OrganizationUnitCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdPackSlipDetail_OrganizationUnitCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdPackSlipDetail.ID);

                    ((e.Item as GridEditableItem)[pconst_grdPackSlipDetail_WarehouseCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdPackSlipDetail_WarehouseCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtWareHouse_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, ((e.Item as GridEditableItem)[pconst_grdPackSlipDetail_WarehouseCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdPackSlipDetail_WarehouseCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdPackSlipDetail.ID);

                    ((e.Item as GridEditableItem)[pconst_grdPackSlipDetail_StorageLocationCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdPackSlipDetail_StorageLocationCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtStorageLocation_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location, ((e.Item as GridEditableItem)[pconst_grdPackSlipDetail_StorageLocationCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdPackSlipDetail_StorageLocationCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdPackSlipDetail.ID);

                    ((e.Item as GridEditableItem)[pconst_grdPackSlipDetail_CustomerBranchCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdPackSlipDetail_CustomerBranchCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtCustomerBranch_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info, ((e.Item as GridEditableItem)[pconst_grdPackSlipDetail_CustomerBranchCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdPackSlipDetail_CustomerBranchCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdPackSlipDetail.ID);
                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdPackSlipDetail_UOM].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdPackSlipDetail_UOM].Controls[0] as TextBox).TextChanged += new EventHandler(txtUOM_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, ((e.Item as GridEditableItem)[pconst_grdPackSlipDetail_UOM].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdPackSlipDetail_UOM.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdPackSlipDetail.ID);

                    ((e.Item as GridEditableItem)[pconst_grdPackSlipDetail_OrganizationUnit].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdPackSlipDetail_OrganizationUnit].Controls[0] as TextBox).TextChanged += new EventHandler(txtOrganizationUnit_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, ((e.Item as GridEditableItem)[pconst_grdPackSlipDetail_OrganizationUnit].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdPackSlipDetail_OrganizationUnit.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdPackSlipDetail.ID);

                    ((e.Item as GridEditableItem)[pconst_grdPackSlipDetail_Warehouse].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdPackSlipDetail_Warehouse].Controls[0] as TextBox).TextChanged += new EventHandler(txtWareHouse_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, ((e.Item as GridEditableItem)[pconst_grdPackSlipDetail_Warehouse].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdPackSlipDetail_Warehouse.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdPackSlipDetail.ID);

                    ((e.Item as GridEditableItem)[pconst_grdPackSlipDetail_StorageLocation].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdPackSlipDetail_StorageLocation].Controls[0] as TextBox).TextChanged += new EventHandler(txtStorageLocation_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location, ((e.Item as GridEditableItem)[pconst_grdPackSlipDetail_StorageLocation].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdPackSlipDetail_StorageLocation.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdPackSlipDetail.ID);

                    ((e.Item as GridEditableItem)[pconst_grdPackSlipDetail_CustomerBranch].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdPackSlipDetail_CustomerBranch].Controls[0] as TextBox).TextChanged += new EventHandler(txtCustomerBranch_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info, ((e.Item as GridEditableItem)[pconst_grdPackSlipDetail_CustomerBranch].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdPackSlipDetail_CustomerBranch.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdPackSlipDetail.ID);
                }
                //((e.Item as GridEditableItem)[pconst_grdPackSlipDetail_StockTypeID].Controls[0] as RadComboBox).AutoPostBack = true;
                //((e.Item as GridEditableItem)[pconst_grdPackSlipDetail_StockTypeID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbStockTypeID_SelectedIndexChanged);
                if (grdPackSlipDetail.Columns[pconst_grdPackSlipDetail_ColIndex_StockTypeID].UniqueName == pconst_grdPackSlipDetail_StockTypeIDComp)
                {
                    ((e.Item as GridEditableItem)[pconst_grdPackSlipDetail_StockTypeIDComp].Controls[0] as RadComboBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdPackSlipDetail_StockTypeIDComp].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbStockType_SelectedIndexChanged);
                }
            }
        }

        protected void grdPackSlipDetail_ItemCommand(object source, GridCommandEventArgs e)
        {
            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset_ItemGrid(e);
                if (e.CommandName == RadGrid.DeleteCommandName || e.CommandName == RadGrid.PerformInsertCommandName)
                {
                    BL_Common.Grid_Common_Function.Set_Serial_Number((Session["SD_TPackSlip_DocumentDetail_Dataset"] as DataSet).Tables[0], pconst_grdPackSlipDetail_Edit, pconst_grdPackSlipDetail_Delete, pconst_grdPackSlipDetail_SerialNo);
                }
            }

            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                Session["SD_TPackSlip_DocumentDetail_Dataset"] = null;
                Session["SD_TPackSlip_DocumentDetail_Dataset"] = (Session["SD_TPackSlip_DocumentDetail_Dataset_Original"] as DataSet).Copy();
                ViewState["PackSlip_Detail_SerialNo"] = 0;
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
                    ajxmngr.Alert((ViewState["SD_TPackSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFive]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                    e.Canceled = true;

                    //if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdPackSlipDetail, true) == false)
                    //{
                    //    e.Canceled = true;
                    //}                    
                    //if (hdfOrganizationUnitID.Value == "")
                    //{
                    //    ajxmngr.Alert((ViewState["SD_TPackSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    //    e.Canceled = true;
                    //}
                }
            }
        }

        private void Display_Message_For_Compulsary_Column_ItemGrid(string varColumnUniqueName, int varRowIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            try
            {
                if (varColumnUniqueName == pconst_grdPackSlipDetail_StorageLocationIDComp)
                {
                    ajxmngr.Alert((ViewState["SD_TPackSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdPackSlipDetail, varRowIndex, pconst_grdPackSlipDetail_StorageLocationCode, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdPackSlipDetail, varRowIndex, pconst_grdPackSlipDetail_StorageLocation, false);
                    }
                }
                if (varColumnUniqueName == pconst_grdPackSlipDetail_StockTypeIDComp)
                {
                    ajxmngr.Alert((ViewState["SD_TPackSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdPackSlipDetail, varRowIndex, pconst_grdPackSlipDetail_StockTypeIDComp, false);
                }
                if (varColumnUniqueName == pconst_grdPackSlipDetail_StockSubTypeIDComp)
                {
                    ajxmngr.Alert((ViewState["SD_TPackSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdPackSlipDetail, varRowIndex, pconst_grdPackSlipDetail_StockSubTypeIDComp, false);
                }
                if (varColumnUniqueName == pconst_grdPackSlipDetail_StockStatusTypeIDComp)
                {
                    ajxmngr.Alert((ViewState["SD_TPackSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdPackSlipDetail, varRowIndex, pconst_grdPackSlipDetail_StockStatusTypeIDComp, false);
                }
                if (varColumnUniqueName == pconst_grdPackSlipDetail_PackSlipQuantity)
                {
                    ajxmngr.Alert((ViewState["SD_TPackSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdPackSlipDetail, varRowIndex, pconst_grdPackSlipDetail_PackSlipQuantity, false);
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
        }

        private void Update_Single_Row_In_Dataset_ItemGrid(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["SD_TPackSlip_DocumentDetail_Dataset"];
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
                        Display_Message_For_Compulsary_Column_ItemGrid(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Canceled == false)
                        {
                            ViewState["Detail_Info_Changed"] = true;
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                DataSet_Row[pconst_grdPackSlipDetail_Delete] = false;
                                DataSet_Row[pconst_grdPackSlipDetail_PackSlipDetailID] = 0;

                                DataSet_Row[pconst_grdPackSlipDetail_SerialNo] = grdPackSlipDetail.Items.Count + 1;
                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                                Session["SD_TPackSlip_DocumentDetail_Dataset"] = SQL_MyDataSet_Detail_Information;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdPackSlipDetail_Edit] = true;
                                Session["SD_TPackSlip_DocumentDetail_Dataset"] = SQL_MyDataSet_Detail_Information;
                            }
                        }
                    }
                }
                else
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["SD_TPackSlip_DocumentDetail_Dataset"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdPackSlipDetail_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdPackSlipDetail_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdPackSlipDetail_Delete].ToString()));
                    Session["SD_TPackSlip_DocumentDetail_Dataset"] = SQL_MyDataSet_Detail_Information;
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

        protected void grdPackSlipDetail_CustomAggregate(object sender, GridCustomAggregateEventArgs e)
        {
            //decimal varTotalReferenceQuantity = 0;
            decimal varNetAmount = 0;
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            if ((Session["SD_TPackSlip_DocumentDetail_Dataset"] as DataSet).Tables.Count > 0)
            {
                foreach (DataRow row in (Session["SD_TPackSlip_DocumentDetail_Dataset"] as DataSet).Tables[0].Rows)
                {
                    if (Convert.ToBoolean(row[pconst_grdPackSlipDetail_Delete]) == false)
                    {
                        // varTotalNetQuantity = varTotalNetQuantity + Convert.ToDouble(row[pconst_grdPackSlipDetail_PackSlipQuantity]);
                        //varTotalReferenceQuantity = varTotalReferenceQuantity + Convert.ToDecimal(row[pconst_grdPackSlipDetail_PackSlipQuantity]);

                        // varTotalReferenceQuantity = varTotalReferenceQuantity + Convert.ToDecimal(row[pconst_grdPackSlipDetail_PackSlipQuantity.Remove(pconst_grdPackSlipDetail_PackSlipQuantity.Length-1)]) * (objWS_MaterialManagement.Get_BaseUOMUnits(Convert.ToInt32(row["ItemID"]), Convert.ToInt32(row["UOMID"])));

                        varNetAmount = varNetAmount + (Convert.ToDecimal(row[pconst_grdPackSlipDetail_PackSlipQuantity.Remove(pconst_grdPackSlipDetail_PackSlipQuantity.Length - 1)]) * (objWS_MaterialManagement.Get_BaseUOMUnits(Convert.ToInt32(row["ItemID"]), Convert.ToInt32(row["UOMID"])))) * Convert.ToDecimal(row[pconst_grdPackSlipDetail_BaseUOMRate]) * Convert.ToDecimal(row[pconst_grdPackSlipDetail_RefDocExchangeRate]);
                    }
                }

            }
            if (e.Column.UniqueName == pconst_grdPackSlipDetail_PackSlipQuantity)
            {
                //e.Result = varTotalReferenceQuantity;
                e.Result = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, varNetAmount.ToString());
                txtNetAmount.Text = varNetAmount.ToString();
            }

        }
        #endregion

        #region   Address templet

        protected void cmbBillingAddress_SelectedIndexChanged(object sender, EventArgs e)
        {
            SetBillingAddressAttrubute();
        }

        protected void cmbDeliveryAdd_SelectedIndexChanged(object sender, EventArgs e)
        {
            SetDeliveryAddAttrubute();
        }

        protected void cmbReportType_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbReportType_Top.SelectedValue = cmbReportType.SelectedValue;
        }

        protected void cmbReportType_Top_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbReportType.SelectedValue = cmbReportType_Top.SelectedValue;
        }

        private void SetBillingAddressAttrubute()
        {
            if (cmbBillingAddress.SelectedValue != "" && cmbBillingAddress.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                btnBillingAddressDetail.Attributes.Add("onclick", "Open_CommonAddressDetailWindow(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip) + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Address) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip) + "," + Convert.ToInt32(cmbBillingAddress.SelectedValue) + "," + Convert.ToInt32(ViewState["PackSlipID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["PackSlipID"].ToString()) + "," + Convert.ToInt32(ViewState["PackSlipReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["PackSlipReferenceID"].ToString()) + "," + 1 + "," + cmbCustomerType.SelectedValue + ",'" + (cmbBillingAddress.Items[cmbBillingAddress.SelectedIndex].FindControl("lblCode") as Label).Text.Trim() + "','" + (cmbBillingAddress.Items[cmbBillingAddress.SelectedIndex].FindControl("lblDescription") as Label).Text.Trim() + "')");
                btnBillingAddressDetail.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnBillingAddressDetail);
            }
            else
            {
                btnBillingAddressDetail.Enabled = false;
                btnBillingAddressDetail.Attributes.Remove("onclick");
                chkSameAsBillingAdd.Checked = false;
                btnDeliveryAddressDetail.Enabled = false;
                btnDeliveryAddressDetail.Attributes.Remove("onclick");
                cmbDeliveryAdd.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnBillingAddressDetail);
            }
        }

        private void SetDeliveryAddAttrubute()
        {
            if (cmbDeliveryAdd.SelectedValue != "" && cmbDeliveryAdd.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                btnDeliveryAddressDetail.Attributes.Add("onclick", "Open_CommonAddressDetailWindow(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip) + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Address) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip) + "," + Convert.ToInt32(cmbDeliveryAdd.SelectedValue) + "," + Convert.ToInt32(ViewState["PackSlipID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["PackSlipID"]) + "," + Convert.ToInt32(ViewState["PackSlipReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["PackSlipReferenceID"]) + "," + 2 + "," + cmbCustomerType.SelectedValue + ",'" + (cmbDeliveryAdd.Items[cmbDeliveryAdd.SelectedIndex].FindControl("lblCode") as Label).Text.Trim() + "','" + (cmbDeliveryAdd.Items[cmbDeliveryAdd.SelectedIndex].FindControl("lblDescription") as Label).Text.Trim() + "')");
                btnDeliveryAddressDetail.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDeliveryAddressDetail);
            }
            else
            {
                btnDeliveryAddressDetail.Enabled = false;
                btnDeliveryAddressDetail.Attributes.Remove("onclick");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDeliveryAddressDetail);
            }
        }

        protected void chkSameAsBillingAdd_CheckedChanged(object sender, EventArgs e)
        {
            if (chkSameAsBillingAdd.Checked == true)
            {
                cmbDeliveryAdd.SelectedValue = cmbBillingAddress.SelectedValue;
                btnDeliveryAddressDetail.Attributes.Add("onclick", "Open_CommonAddressDetailWindow(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip) + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Address) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip) + "," + Convert.ToInt32(cmbDeliveryAdd.SelectedValue) + "," + Convert.ToInt32(ViewState["PackSlipID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["PackSlipID"]) + "," + Convert.ToInt32(ViewState["PackSlipReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["PackSlipReferenceID"]) + "," + 1 + "," + cmbCustomerType.SelectedValue + ",'" + (cmbDeliveryAdd.Items[cmbDeliveryAdd.SelectedIndex].FindControl("lblCode") as Label).Text.Trim() + "','" + (cmbDeliveryAdd.Items[cmbDeliveryAdd.SelectedIndex].FindControl("lblDescription") as Label).Text.Trim() + "')");
                btnDeliveryAddressDetail.Enabled = true;
                cmbDeliveryAdd.Enabled = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDeliveryAddressDetail);
            }
            else
            {
                cmbDeliveryAdd.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                btnDeliveryAddressDetail.Attributes.Remove("onclick");
                btnDeliveryAddressDetail.Enabled = false;
                cmbDeliveryAdd.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDeliveryAdd);
            }
        }

        protected void chkShowDetailInfo_CheckedChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (chkShowDetailInfo.Checked)
            {
                grdPackSlipDetail.Columns[pconst_grdPackSlipDetail_ColIndex_CustomerPONo].Visible = true;
                if (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID)
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        grdPackSlipDetail.Columns[pconst_grdPackSlipDetail_ColIndex_CustomerPONo1].Visible = true;
                    }
                }
                else
                {
                    grdPackSlipDetail.Columns[pconst_grdPackSlipDetail_ColIndex_CustomerPONo1].Visible = false;
                }

                grdPackSlipDetail.Columns[pconst_grdPackSlipDetail_ColIndex_NoOfCartons].Visible = true;
                grdPackSlipDetail.Columns[pconst_grdPackSlipDetail_ColIndex_NetWeight].Visible = true;
                grdPackSlipDetail.Columns[pconst_grdPackSlipDetail_ColIndex_GrossWeight].Visible = true;
            }
            else
            {
                grdPackSlipDetail.Columns[pconst_grdPackSlipDetail_ColIndex_CustomerPONo].Visible = false;
                grdPackSlipDetail.Columns[pconst_grdPackSlipDetail_ColIndex_CustomerPONo1].Visible = false;
                grdPackSlipDetail.Columns[pconst_grdPackSlipDetail_ColIndex_NoOfCartons].Visible = false;
                grdPackSlipDetail.Columns[pconst_grdPackSlipDetail_ColIndex_NetWeight].Visible = false;
                grdPackSlipDetail.Columns[pconst_grdPackSlipDetail_ColIndex_GrossWeight].Visible = false;
            }
            grdPackSlipDetail.Rebind();
        }

        #endregion

        #region btnrdwinclose // btnSearchComponent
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
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdPackSlipDetail_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtItem_TextChanged(((e1.Item as GridEditableItem)[pconst_grdPackSlipDetail_ItemCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtItem_TextChanged(((e1.Item as GridEditableItem)[pconst_grdPackSlipDetail_Item].Controls[0] as TextBox), e);
                    }
                }

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdPackSlipDetail_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtCustomerBranchCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdPackSlipDetail_CustomerBranchCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtCustomerBranchCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdPackSlipDetail_CustomerBranch].Controls[0] as TextBox), e);
                    }
                }

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdPackSlipDetail_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtOrganizationUnit_TextChanged(((e1.Item as GridEditableItem)[pconst_grdPackSlipDetail_OrganizationUnitCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtOrganizationUnit_TextChanged(((e1.Item as GridEditableItem)[pconst_grdPackSlipDetail_OrganizationUnit].Controls[0] as TextBox), e);
                    }
                }

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdPackSlipDetail_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtWareHouse_TextChanged(((e1.Item as GridEditableItem)[pconst_grdPackSlipDetail_WarehouseCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtWareHouse_TextChanged(((e1.Item as GridEditableItem)[pconst_grdPackSlipDetail_Warehouse].Controls[0] as TextBox), e);
                    }
                }

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdPackSlipDetail_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {

                        txtUOM_TextChanged(((e1.Item as GridEditableItem)[pconst_grdPackSlipDetail_UOMCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtUOM_TextChanged(((e1.Item as GridEditableItem)[pconst_grdPackSlipDetail_UOM].Controls[0] as TextBox), e);
                    }
                }
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdPackSlipDetail_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {

                        txtStorageLocation_TextChanged(((e1.Item as GridEditableItem)[pconst_grdPackSlipDetail_StorageLocationCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtStorageLocation_TextChanged(((e1.Item as GridEditableItem)[pconst_grdPackSlipDetail_StorageLocation].Controls[0] as TextBox), e);
                    }
                }
            }
        }

        #region Search_For_NumberingSystem
        protected void Search_For_NumberingSystem()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
            if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                txtNumberingSystem.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                Set_Numbering_System_ViewState();
            }
            else
            {
                cmbNumberingType.Items.Clear();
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
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbNumberingType.ID, false);

                        if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                        {
                            Search_For_NumberingSystem();
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                        }
                        if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip), (ViewState["SD_TPackSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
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
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Save"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnSave.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                txtPackSlipNumber.Text = ViewState["PackslipTransactionNumber"].ToString();
                                ViewState["Search_From_TextChange"] = true;
                                btnSearch_Click(sender, e);
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["PackslipTransactionNumber"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["PackslipTransactionNumber"];
                                }
                            }
                            else
                            {
                                Clear_Page_Control(true);
                                Set_Operation_Button();
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["PackslipTransactionNumber"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["PackslipTransactionNumber"];
                                }
                            }
                            ViewState["PackslipTransactionNumber"] = "";
                            ViewState["ConfirmationPostBack_Save"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_OrganizationUnit"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                hdfFromRefDocID.Value = "";
                                txtDocumentNoFrom.Text = "";
                                dtpDocumentDateFrom.SelectedDate = null;
                                hdfRefDocReferenceID.Value = "";
                                hdfToRefDocID.Value = "";
                                txtDocumentNoTo.Text = "";
                                dtpDocumentDateTo.SelectedDate = null;
                                ViewState["RefDocDetailSearch"] = false;
                                //Set_Grid_Value_From_DataSet(0, 0, false, "", "", objLogin_Information.NullDate, objLogin_Information.NullDate, false);
                                hdfOrganizationUnitID.Value = "";
                                txtOrganizationUnitCode.Text = "";
                                txtOrganizationUnitCode_TextChanged(sender, e);
                            }
                            else
                            {
                                hdfOrganizationUnitID.Value = ViewState["OrganizationUnitID"].ToString();
                                hdfOUCalendarStartingDate.Value = ViewState["OrganizationUnitStartingDate"].ToString();
                                txtOrganizationUnitCode.Text = ViewState["OrganizationUnitCode"].ToString();
                                txtOrganizationUnit.Text = ViewState["OrganizationUnit"].ToString();
                            }
                            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                            }
                            else
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                            }
                            ViewState["ConfirmationPostBack_OrganizationUnit"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtOrganizationUnitCode.ID.ToString(), false);
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Customer"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtCustomerCode.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                // (Session["SD_TPackSlip_DocumentDetail_Dataset"] as DataSet).Tables[0].Rows.Clear();
                                // BL_Common.Grid_Common_Function.Clear_Grid(grdPackSlipDetail);
                                // grdPackSlipDetail.Rebind();
                                txtCustomerCode_TextChanged(sender, e);
                            }
                            else
                            {
                                hdfCustomerID.Value = ViewState["CustomerID"].ToString();
                                cmbCustomerType.SelectedValue = Convert.ToByte(ViewState["CustomerType"]).ToString();

                            }
                            ViewState["ConfirmationPostBack_Customer"] = false;
                            hdfSoftwareSubComponentID.Value = "";

                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtCustomerCode.ID.ToString(), false);

                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_CustomerType"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbCustomerType.ID, false);
                            //  BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdItemInformation.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                SetCustomerControl();
                            }
                            else
                            {
                                cmbCustomerType.SelectedValue = ViewState["CustomerType"].ToString();
                            }
                            Set_Focus_To_Next_Control(cmbCustomerType);
                            ViewState["ConfirmationPostBack_CustomerType"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_CurrencyChanged"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnGetDetail.ID, false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbCurrency.ID, false);

                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                ViewState["ProperRefAccordingToCurrency"] = false;
                                Set_Grid_Value_From_DataSet(0, objLogin_Information.LoginReferenceID, "", "", objLogin_Information.NullDate, objLogin_Information.NullDate, (byte)BL_Common.Common.Enum_SituationID.None, true, Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue));
                                SetReferenceDocument();
                            }
                            else
                            {
                                Set_Grid_Value_From_DataSet(0, objLogin_Information.LoginReferenceID, "", "", objLogin_Information.NullDate, objLogin_Information.NullDate, (byte)BL_Common.Common.Enum_SituationID.One, false, Convert.ToByte(ViewState["DocumentCurrencyID"]));
                                cmbCurrency.SelectedValue = ViewState["DocumentCurrencyID"].ToString();

                            }
                            ViewState["ConfirmationPostBack_CurrencyChanged"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_NotLocalCurrency"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnGetDetail.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                Set_Grid_Value_From_DataSet(0, objLogin_Information.LoginReferenceID, "", "", objLogin_Information.NullDate, objLogin_Information.NullDate, (byte)BL_Common.Common.Enum_SituationID.None, true, Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue));
                                SetReferenceDocument();
                            }
                            else
                            {
                                Set_Grid_Value_From_DataSet(0, objLogin_Information.LoginReferenceID, "", "", objLogin_Information.NullDate, objLogin_Information.NullDate, (byte)BL_Common.Common.Enum_SituationID.One, false, Convert.ToByte(ViewState["DocumentCurrencyID"]));
                                cmbCurrency.SelectedValue = ViewState["DocumentCurrencyID"].ToString();
                                cmbRefDocType.SelectedValue = ViewState["RefDocumentType"].ToString();
                                cmbCurrency.Enabled = true;
                            }
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbRefDocType.ID, false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbCurrency.ID, false);

                            ViewState["ConfirmationPostBack_NotLocalCurrency"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }



                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip);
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
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser:
                                        {

                                            if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent_Grid[2] == grdPackSlipDetail.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdPackSlipDetail_Row"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdPackSlipDetail_OrganizationUnitCode)
                                                    {
                                                        if (grdPackSlipDetail.Columns[pconst_grdPackSlipDetail_ColIndex_StorageLocationID].UniqueName.Contains("#"))
                                                        {
                                                            ((e1.Item as GridEditableItem)[pconst_grdPackSlipDetail_StorageLocationIDComp].Controls[0] as RadNumericTextBox).Text = "";
                                                        }
                                                        else
                                                        {
                                                            ((e1.Item as GridEditableItem)[pconst_grdPackSlipDetail_StorageLocationID].Controls[0] as RadNumericTextBox).Text = "";
                                                        }
                                                        ((e1.Item as GridEditableItem)[pconst_grdPackSlipDetail_StorageLocationCode].Controls[0] as TextBox).Text = "";
                                                        ((e1.Item as GridEditableItem)[pconst_grdPackSlipDetail_StorageLocation].Controls[0] as TextBox).Text = "";
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdPackSlipDetail_OrganizationUnitID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdPackSlipDetail_OrganizationUnitCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdPackSlipDetail_OrganizationUnit].Controls[0] as TextBox);
                                                        //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                        hdfSearchComponent.Value = "";
                                                        Set_Issueing_Locations((e1.Item as GridEditableItem), varConstOrganizationUnit);
                                                        if (((e1.Item as GridEditableItem)[pconst_grdPackSlipDetail_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text == "")
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdPackSlipDetail_OrganizationUnitCode].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdPackSlipDetail_OrganizationUnit].Controls[0] as TextBox));
                                                            }
                                                        }
                                                        else
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdPackSlipDetail_StorageLocationCode].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdPackSlipDetail_StorageLocation].Controls[0] as TextBox));
                                                            }
                                                        }
                                                    }
                                                    Session["grdPackSlipDetail_Row"] = null;
                                                }
                                            }

                                            if (varSearchComponent[2].ToString() == txtOrganizationUnitCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfOrganizationUnitID);
                                                varControlArrayList.Add(txtOrganizationUnitCode);
                                                varControlArrayList.Add(txtOrganizationUnit);
                                                varControlArrayList.Add(hdfOUCalendarStartingDate);

                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                if (hdfOrganizationUnitID.Value != "" && hdfOrganizationUnitID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                                {
                                                    DataRow My_DataRow;

                                                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, txtSalesOrganizationCode.Text.Trim(), false, true, txtSalesOrganizationCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, "", false, true, BL_Common.Common.Enum_SituationID.None);
                                                    hdfSoID.Value = My_DataRow["ID"].ToString();
                                                    txtSalesOrganizationCode.Text = My_DataRow["Code"].ToString();
                                                    txtSODesc.Text = My_DataRow["Description"].ToString();
                                                    hdfDistributionChannelID.Value = My_DataRow["DistributionChannelID"].ToString();
                                                    txtDistributionChannelCode.Text = My_DataRow["DistributionChannelCode"].ToString();
                                                    txtDistributionChannel.Text = My_DataRow["DistributionChannel"].ToString();
                                                    Set_Numbering_System_Sales_organization();
                                                    // Clear_Controls_On_Change(false, false, false, true, true);
                                                }
                                                else
                                                {
                                                    //  Clear_Controls_On_Change(true, true, true, true, true);
                                                    cmbNumberingType.Items.Clear();
                                                    txtNumberingSystem.Text = "";
                                                }
                                                ViewState["OrganizationUnitID"] = hdfOrganizationUnitID.Value;
                                                ViewState["OrganizationUnitCode"] = txtOrganizationUnitCode.Text;
                                                ViewState["OrganizationUnit"] = txtOrganizationUnit.Text;
                                                ViewState["OUCalendarStartingDate"] = hdfOUCalendarStartingDate.Value;

                                                Set_Focus_To_Next_Control(txtOrganizationUnitCode);

                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier:
                                        {
                                            if (varSearchComponent[2].ToString() == txtManufacturerCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfManufacturerID);
                                                varControlArrayList.Add(txtManufacturerCode);
                                                varControlArrayList.Add(txtManufacturer);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (txtManufacturerCode.Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtManufacturerCode);
                                                }
                                            }


                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip:
                                        {
                                            if (varSearchComponent[2].ToString() == txtPackSlipNumber.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfPackSlipNumber);
                                                varControlArrayList.Add(txtPackSlipNumber);
                                                varControlArrayList.Add(dtpPackSlipDate);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);

                                                if (txtPackSlipNumber.Text != "")
                                                {
                                                    dtpPackSlipDate.SelectedDate =  dtpPackSlipDate.SelectedDate;
                                                    ViewState["Search_From_TextChange"] = true;
                                                    btnSearch_Click(sender, e);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPackSlipNumber);
                                                }
                                            }


                                            if (varSearchComponent[2].ToString() == txtReversalNumber.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfRevarsalPackSlipID);
                                                varControlArrayList.Add(txtReversalNumber);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.One);
                                                if (hdfRevarsalPackSlipID.Value != "")
                                                {
                                                    ViewState["Search_From_TextChange"] = true;
                                                    btnSearch_Click(sender, e);
                                                }
                                                else
                                                {
                                                    Set_Focus_To_Next_Control(txtReversalNumber);
                                                }
                                            }


                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization:
                                        {
                                            if (varSearchComponent[2].ToString() == txtSalesOrganizationCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfSoID);
                                                varControlArrayList.Add(txtSalesOrganizationCode);
                                                varControlArrayList.Add(txtSODesc);
                                                varControlArrayList.Add(hdfDistributionChannelID);
                                                varControlArrayList.Add(txtDistributionChannelCode);
                                                varControlArrayList.Add(txtDistributionChannel);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                
                                                // Set_Focus_To_Next_Control(txtSalesOrganizationCode);
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MDistributionChannel:
                                        {
                                            if (varSearchComponent[2].ToString() == txtDistributionChannelCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfDistributionChannelID);
                                                varControlArrayList.Add(txtDistributionChannelCode);
                                                varControlArrayList.Add(txtDistributionChannel);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                Set_Focus_To_Next_Control(txtDistributionChannelCode);
                                            }

                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TItemLossInTransit:
                                        // case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TStockTransferOrder:
                                        {
                                            if (varSearchComponent[2].ToString() == txtDocumentNoFrom.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfFromRefDocID);
                                                varControlArrayList.Add(hdfRefDocReferenceID);
                                                varControlArrayList.Add(txtDocumentNoFrom);
                                                varControlArrayList.Add(dtpDocumentDateFrom);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (txtDocumentNoFrom.Text != "")
                                                {
                                                    dtpDocumentDateFrom.SelectedDate = dtpDocumentDateFrom.SelectedDate;
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNoTo);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNoFrom);
                                                    hdfFromRefDocID.Value = "";
                                                    txtDocumentNoFrom.Text = "";
                                                    hdfRefDocReferenceID.Value = "";
                                                    // dtpDocumentDateFrom.Text = DBNull();
                                                }
                                            }
                                            if (varSearchComponent[2].ToString() == txtDocumentNoTo.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfToRefDocID);
                                                varControlArrayList.Add(hdfRefDocReferenceID);
                                                varControlArrayList.Add(txtDocumentNoTo);
                                                varControlArrayList.Add(dtpDocumentDateTo);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                if (txtDocumentNoTo.Text != "")
                                                {
                                                    dtpDocumentDateTo.SelectedDate = dtpDocumentDateTo.SelectedDate;
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNoTo);
                                                    hdfToRefDocID.Value = "";
                                                    hdfRefDocReferenceID.Value = "";
                                                    txtDocumentNoTo.Text = "";
                                                }
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails:
                                        {
                                            if (varSearchComponent[2].ToString() == txtBankCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfBankID);
                                                varControlArrayList.Add(txtBankCode);
                                                varControlArrayList.Add(txtBank);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (txtBankCode.Text == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                                }
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder:
                                        {
                                            if (varSearchComponent[2].ToString() == txtDocumentNoFrom.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfFromRefDocID);
                                                varControlArrayList.Add(hdfRefDocReferenceID);
                                                varControlArrayList.Add(txtDocumentNoFrom);
                                                varControlArrayList.Add(dtpDocumentDateFrom);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (txtDocumentNoFrom.Text != "")
                                                {
                                                    dtpDocumentDateFrom.SelectedDate = dtpDocumentDateFrom.SelectedDate;//sudhir
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNoTo);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNoFrom);
                                                    hdfFromRefDocID.Value = "";
                                                    txtDocumentNoFrom.Text = "";
                                                    hdfRefDocReferenceID.Value = "";
                                                    //  dtpDocumentDateFrom.Text = DBNull();
                                                }
                                            }
                                            if (varSearchComponent[2].ToString() == txtDocumentNoTo.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfToRefDocID);
                                                varControlArrayList.Add(hdfRefDocReferenceID);
                                                varControlArrayList.Add(txtDocumentNoTo);
                                                varControlArrayList.Add(dtpDocumentDateTo);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.None);

                                                if (txtDocumentNoTo.Text != "")
                                                {
                                                    dtpDocumentDateTo.SelectedDate =  dtpDocumentDateTo.SelectedDate;
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNoTo);
                                                    hdfToRefDocID.Value = "";
                                                    txtDocumentNoTo.Text = "";
                                                }
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch:
                                        {
                                            if (varSearchComponent[2].ToString() == txtCustomerCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfCustomerID);
                                                varControlArrayList.Add(txtCustomerCode);
                                                varControlArrayList.Add(txtCustomer);
                                                varControlArrayList.Add(hdfCustomerBranchID);
                                                varControlArrayList.Add(txtCustomerBranchCode);
                                                varControlArrayList.Add(txtCustomerBranch);
                                                varControlArrayList.Add(cmbCurrency);
                                                varControlArrayList.Add(txtContactPerson);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_16, varSearchComponent.Length);

                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                                //if (txtCustomerBranchCode.Text != "")
                                                //{
                                                //DataRow My_DataRow;
                                                //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info, txtCustomerBranchCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerBranchCode.ID, out My_DataRow,
                                                //    Convert.ToInt32(hdfCustomerID.Value), 0, txtCustomerBranchCode.Text, objLogin_Information.NullDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));

                                                //txtContactPerson.Text = My_DataRow["ContactPerson"].ToString();
                                                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerBranchCode);
                                                //}
                                                Set_Focus_To_Next_Control(txtCustomerCode);
                                            }

                                            if (varSearchComponent[2].ToString() == txtCustomerName.ID.ToString())
                                            {
                                                varControlArrayList.Add(txtCustomerName);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                ViewState["CustomerName"] = txtCustomerName.Text.ToString();
                                                Set_Cmb(cmbCurrency.SelectedValue);
                                                Set_Focus_To_Next_Control(txtCustomerName);
                                            }

                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info:
                                        {
                                            if (varSearchComponent[2].ToString() == txtCustomerBranchCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfCustomerBranchID);
                                                varControlArrayList.Add(txtCustomerBranchCode);
                                                varControlArrayList.Add(txtCustomerBranch);
                                                varControlArrayList.Add(cmbCurrency);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);

                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                
                                                Set_Focus_To_Next_Control(txtCustomerBranchCode);
                                            }

                                            if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent_Grid[2] == grdPackSlipDetail.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdPackSlipDetail_Row"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdPackSlipDetail_CustomerBranchCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdPackSlipDetail_CustomerBranchID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdPackSlipDetail_CustomerBranchCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdPackSlipDetail_CustomerBranch].Controls[0] as TextBox);

                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                        Session["grdPackSlipDetail_Row"] = null;
                                                        hdfSearchComponent.Value = "";

                                                        if (((e1.Item as GridEditableItem)[pconst_grdPackSlipDetail_CustomerBranchID].Controls[0] as RadNumericTextBox).Text != "")
                                                        {

                                                            if (Convert.ToByte(((e1.Item as GridEditableItem)[pconst_grdPackSlipDetail_ItemTypeID].Controls[0] as RadComboBox).SelectedValue) == (Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular)))
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdPackSlipDetail_StockTypeIDComp].Controls[0] as RadComboBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdPackSlipDetail_StockTypeID].Controls[0] as RadComboBox));
                                                            }
                                                        }
                                                        else
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdPackSlipDetail_CustomerBranchCode].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdPackSlipDetail_CustomerBranch].Controls[0] as TextBox));
                                                            }
                                                        }
                                                    }
                                                    Session["grdPackSlipDetail_Row"] = null;
                                                }
                                            }

                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem:
                                        {
                                            if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent_Grid[2] == grdPackSlipDetail.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdPackSlipDetail_Row"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdPackSlipDetail_ItemCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdPackSlipDetail_ItemID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdPackSlipDetail_ItemCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdPackSlipDetail_Item].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdPackSlipDetail_UOMID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdPackSlipDetail_UOMCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdPackSlipDetail_UOM].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdPackSlipDetail_DecimalAllowed].Controls[0] as CheckBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdPackSlipDetail_ClassManagementID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdPackSlipDetail_StandardCost].Controls[0] as RadNumericTextBox);

                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                        BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, (e1.Item as GridEditableItem), ((e1.Item as GridEditableItem)[pconst_grdPackSlipDetail_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdPackSlipDetail_PackSlipQuantity, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
                                                        if (((e1.Item as GridEditableItem)[pconst_grdPackSlipDetail_ItemID].Controls[0] as RadNumericTextBox).Text == "")
                                                        {
                                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdPackSlipDetail, e1.Item.ItemIndex, pconst_grdPackSlipDetail_ItemCode, false);
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdPackSlipDetail, e1.Item.ItemIndex, pconst_grdPackSlipDetail_PackSlipQuantity, false);
                                                        }
                                                        hdfSearchComponent.Value = "";
                                                    }
                                                    Session["grdPackSlipDetail_Row"] = null;
                                                }
                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom:
                                        {
                                            if (varSearchComponent_Grid[2] == grdPackSlipDetail.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdPackSlipDetail_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdPackSlipDetail_UOMCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdPackSlipDetail_UOMID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdPackSlipDetail_UOMCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdPackSlipDetail_UOM].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdPackSlipDetail_DecimalAllowed].Controls[0] as CheckBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                    hdfSearchComponent.Value = "";

                                                    BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, (e1.Item as GridEditableItem), ((e1.Item as GridEditableItem)[pconst_grdPackSlipDetail_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdPackSlipDetail_PackSlipQuantity, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);

                                                    if (((e1.Item as GridEditableItem)[pconst_grdPackSlipDetail_UOMID].Controls[0] as RadNumericTextBox).Text != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdPackSlipDetail_PackSlipQuantity].Controls[0] as RadNumericTextBox);
                                                    }
                                                    else
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdPackSlipDetail_UOMCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdPackSlipDetail_UOM].Controls[0] as TextBox));
                                                        }
                                                    }
                                                }
                                                Session["grdPackSlipDetail_Row"] = null;
                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location:
                                        {
                                            if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent_Grid[2] == grdPackSlipDetail.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdPackSlipDetail_Row"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdPackSlipDetail_StorageLocationCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[grdPackSlipDetail.Columns[pconst_grdPackSlipDetail_ColIndex_StorageLocationID].UniqueName].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdPackSlipDetail_StorageLocationCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdPackSlipDetail_StorageLocation].Controls[0] as TextBox);
                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);
                                                        hdfSearchComponent.Value = "";
                                                        Set_Issueing_Locations((e1.Item as GridEditableItem), varConstStorageLocation);
                                                        if (((e1.Item as GridEditableItem)[grdPackSlipDetail.Columns[pconst_grdPackSlipDetail_ColIndex_StorageLocationID].UniqueName].Controls[0] as RadNumericTextBox).Text == "")
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdPackSlipDetail_StorageLocationCode].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdPackSlipDetail_StorageLocation].Controls[0] as TextBox));
                                                            }
                                                        }
                                                        else
                                                        {
                                                            if (Convert.ToByte(((e1.Item as GridEditableItem)[pconst_grdPackSlipDetail_ItemTypeID].Controls[0] as RadComboBox).SelectedValue) == (Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular)))
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdPackSlipDetail_StockTypeIDComp].Controls[0] as RadComboBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdPackSlipDetail_StockTypeID].Controls[0] as RadComboBox));
                                                            }
                                                        }
                                                    }
                                                    Session["grdPackSlipDetail_Row"] = null;
                                                }

                                            }

                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse:
                                        {
                                            if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent_Grid[2] == grdPackSlipDetail.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdPackSlipDetail_Row"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdPackSlipDetail_WarehouseCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdPackSlipDetail_WarehouseID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdPackSlipDetail_WarehouseCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdPackSlipDetail_Warehouse].Controls[0] as TextBox);
                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                        hdfSearchComponent.Value = "";
                                                        Set_Issueing_Locations((e1.Item as GridEditableItem), varConstWarehouse);
                                                        if (((e1.Item as GridEditableItem)[pconst_grdPackSlipDetail_WarehouseID].Controls[0] as RadNumericTextBox).Text == "")
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdPackSlipDetail_WarehouseCode].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdPackSlipDetail_Warehouse].Controls[0] as TextBox));
                                                            }
                                                        }
                                                        else
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdPackSlipDetail_StorageLocationCode].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdPackSlipDetail_StorageLocation].Controls[0] as TextBox));
                                                            }
                                                        }
                                                    }
                                                    Session["grdPackSlipDetail_Row"] = null;
                                                }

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
        #endregion

        #region imgnbtn Click // Componnet Search
        protected void imgbtnOrganizationUnitCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
        }
        protected void imgbtnSOcode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSalesOrganizationCode_TextChanged(sender, e);
        }

        protected void imgbtnPackSlipNumber_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPackSlipNumber_TextChanged(sender, e);
        }

        protected void imgbtnReversalNumber_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtReversalNumber_TextChanged(sender, e);
        }
        protected void imgbtnCustomer_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerCode_TextChanged(sender, e);
        }
        protected void imgbtnCustomerBranch_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerBranchCode_TextChanged(sender, e);
        }

        protected void imgbtnCustomerName_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomername_TextChanged(sender, e);
        }


        protected void imgbtnDocumentFrom_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDocumentNoFrom_TextChanged(sender, e);

        }
        protected void imgbtnDocumentTo_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDocumentNoTo_TextChanged(sender, e);

        }
        #endregion

        #region DataSource // Grid Combo
        protected void dsStockStatusID_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsStockStatusID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stockstatus);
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
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsStockType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stocktype, objLogin_Information.LoginLanguageID, false, true);
        }
        #endregion

        //protected void calEntryDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceEntryDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, calEntryDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(txtEntryDate);
        //}

        //protected void calPackSlipDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pcePackSlipDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, calPackSlipDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(txtPackSlipDate);
        //}

        //protected void calDocumentDateFrom_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceDocumentDateFrom.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, calDocumentDateFrom.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(txtDocumentDateFrom);
        //}

        //protected void calDocumentDateTo_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceDocumentDateTo.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, calDocumentDateTo.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(txtDocumentDateTo);
        //}

        //protected void calReversalDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceReversalDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, calReversalDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(txtReversalDate);
        //}

        //protected void ValidateSelectedDate_TextChanged(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        System.DateTime varSelectedDate;
        //        if (System.DateTime.TryParse(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (sender as TextBox).Text), out varSelectedDate) == false)
        //        {
        //            (sender as TextBox).Text = "";
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
        //        }
        //        else
        //        {
        //            (sender as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(varSelectedDate).ToShortDateString());
        //            Set_Calendar_Property(sender as TextBox, varSelectedDate);
        //            Set_Focus_To_Next_Control(sender as TextBox);
        //        }
        //    }
        //    catch
        //    {
        //        (sender as TextBox).Text = "";
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
        //        throw;
        //    }
        //}


        //protected void calRefDocInvoiceDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    GridEditableItem itm = (sender as Calendar).NamingContainer as GridEditableItem;
        //    PopupControlExtender pceRefDocInvoiceDate = (PopupControlExtender)(sender as Calendar).Parent.FindControl("pceRefDocInvoiceDate");
        //    pceRefDocInvoiceDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (sender as Calendar).SelectedDate.ToShortDateString()));
        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (itm[pconst_grdPackSlipDetail_ItemCode].Controls[0] as TextBox));
        //}

        //protected void txtRefDocInvoiceDate_TextChanged(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        GridEditableItem itm = (sender as TextBox).NamingContainer as GridEditableItem;

        //        System.DateTime varSelectedDate;
        //        if (System.DateTime.TryParse(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (sender as TextBox).Text), out varSelectedDate) == false)
        //        {
        //            (sender as TextBox).Text = "";

        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
        //        }
        //        else
        //        {
        //            (sender as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(varSelectedDate).ToShortDateString());
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (itm[pconst_grdPackSlipDetail_ItemCode].Controls[0] as TextBox));
        //        }
        //    }
        //    catch
        //    {
        //        (sender as TextBox).Text = "";
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
        //        throw;
        //    }
        //}

        //protected void calRefDocInvoiceDate_VisibleMonthChanged(object sender, MonthChangedEventArgs e)
        //{
        //    Page page = HttpContext.Current.CurrentHandler as Page;
        //    GridEditableItem itm = (sender as Calendar).NamingContainer as GridEditableItem;
        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (itm[pconst_grdPackSlipDetail_DocRefDate].Controls[0] as TextBox));
        //}

        //private void Set_Calendar_Property(object sender, DateTime varDate)
        //{
        //    if ((sender as TextBox).ID == txtPackSlipDate.ID)
        //    {
        //        calPackSlipDate.VisibleDate = varDate;
        //        calPackSlipDate.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == txtEntryDate.ID)
        //    {
        //        calEntryDate.VisibleDate = varDate;
        //        calEntryDate.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == txtDocumentDateFrom.ID)
        //    {
        //        calDocumentDateFrom.VisibleDate = varDate;
        //        calDocumentDateFrom.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == txtDocumentDateTo.ID)
        //    {
        //        calDocumentDateTo.VisibleDate = varDate;
        //        calDocumentDateTo.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == txtReversalDate.ID)
        //    {
        //        calReversalDate.VisibleDate = varDate;
        //        calReversalDate.SelectedDate = varDate;
        //    }
        //}
        protected void Set_Cmb(string varCurrency)
        {
            if (varCurrency != null)
            {
                cmbCurrency.Enabled = false;
            }
            else
            {
                cmbCurrency.Enabled = true;
            }
        }
    }
}
