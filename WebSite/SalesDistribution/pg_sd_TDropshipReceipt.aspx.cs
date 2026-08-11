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
using AjaxControlToolkit;

namespace DentaSoft.SalesDistribution
{
    public partial class pg_sd_TDropshipReceipt : System.Web.UI.Page
    {
        //*** Replace SD_TDropshipReceipt With the your table name
        //*** Replace WS_SalesDistribution With Your Module Name
        //*** Add Form related Message In Table.
        #region Varibles_Declaration

        const byte pconstDataSet_Table_SD_TDropshipReceipt = 0;
        const byte pconstDataSet_Table_SD_tdropshipreceiptdetail = 0;

        //*** Changes required if module is different
        WS_MetaCube.WS_SalesDistribution objWS_SalesDistribution;
        //WS_DentaSoft.WS_Admin objWS_Admin;
        WS_DentaSoft.WS_Reports objWS_Report;
        int pvarDataSet_RowCounter;

        const string pconst_grdItemInformation_Edit = "Edit";
        const string pconst_grdItemInformation_Delete = "Delete";
        const string pconst_grdItemInformation_SerialNo = "SerialNo";
        const string pconst_grdItemInformation_DropshipReceiptDetailID = "DropshipReceiptDetailID";
        const string pconst_grdItemInformation_ReferenceID = "ReferenceID";
        const string pconst_grdItemInformation_DropshipReceiptID = "DropshipReceiptID";
        const string pconst_grdItemInformation_PurchaseOrderDetailID = "PurchaseOrderDetailID";
        const string pconst_grdItemInformation_PurchaseOrderReferenceID = "PurchaseOrderReferenceID";
        const string pconst_grdItemInformation_ItemNatureID = "ItemNatureID";
        const string pconst_grdItemInformation_ItemNature = "ItemNature";
        const string pconst_grdItemInformation_ItemID = "ItemID";
        const string pconst_grdItemInformation_ItemCode = "ItemCode";
        const string pconst_grdItemInformation_Item = "Item";
        const string pconst_grdItemInformation_Item1 = "Item1";
        const string pconst_grdItemInformation_DropshipReceiptUnits = "DropshipReceiptUnits#";
        const string pconst_grdItemInformation_NetRate = "NetRate#";
        const string pconst_grdItemInformation_AdhocRate = "AdhocRate";
        const string pconst_grdItemInformation_Amount = "Amount";
        const string pconst_grdItemInformation_CurrencyID = "PurchaseOrderCurrencyID";
        const string pconst_grdItemInformation_Exchangerate = "PurchaseOrderExchangeRate";
        const string pconst_grdItemInformation_AmountInLocal = "AmountInLocal";
        const string pconst_grdItemInformation_PendingUnits = "PendingUnits";
        const string pconst_grdItemInformation_Cost = "Cost";
        const string pconst_grdItemInformation_PONumber = "PONumber";
        const string pconst_grdItemInformation_UOMID = "UOMID";
        const string pconst_grdItemInformation_POUOMCode = "POUOMCode";
        const string pconst_grdItemInformation_POUOM = "POUOM";
        const string pconst_grdItemInformation_DecimalAllowed = "DecimalAllowed";
        const string pconst_grdItemInformation_PurchaseUnits = "PurchaseUnits";
        const string pconst_grdItemInformation_Remark = "Remark";
        const string pconst_grdItemInformation_Remark1 = "Remark1";
        const string pconst_grdItemInformation_Createdby = "Createdby";
        const string pconst_grdItemInformation_CreationDate = "CreationDate";
        const string pconst_grdItemInformation_ModifyBy = "ModifyBy";
        const string pconst_grdItemInformation_ModificationDate = "ModificationDate";

        const int pconst_grdItemInformation_ColIndex_Edit = 0;
        const int pconst_grdItemInformation_ColIndex_Delete = 1;
        const int pconst_grdItemInformation_ColIndex_SerialNo = 2;
        const int pconst_grdItemInformation_ColIndex_DropshipReceiptDetailID = 3;
        const int pconst_grdItemInformation_ColIndex_ReferenceID = 4;
        const int pconst_grdItemInformation_ColIndex_DropshipReceiptID = 5;
        const int pconst_grdItemInformation_ColIndex_PurchaseOrderDetailID = 6;
        const int pconst_grdItemInformation_ColIndex_PurchaseOrderReferenceID = 7;
        const int pconst_grdItemInformation_ColIndex_ItemNatureID = 8;
        const int pconst_grdItemInformation_ColIndex_ItemNature = 9;
        const int pconst_grdItemInformation_ColIndex_ItemID = 10;
        const int pconst_grdItemInformation_ColIndex_ItemCode = 11;
        const int pconst_grdItemInformation_ColIndex_Item = 12;
        const int pconst_grdItemInformation_ColIndex_Item1 = 13;
        const int pconst_grdItemInformation_ColIndex_DropshipReceiptUnits = 14;
        const int pconst_grdItemInformation_ColIndex_AdhocRate = 15;
        const int pconst_grdItemInformation_ColIndex_NetRate = 16;
        const int pconst_grdItemInformation_ColIndex_Amount = 17;
        const int pconst_grdItemInformation_ColIndex_CurrencyID = 18;
        const int pconst_grdItemInformation_ColIndex_Exchangerate = 19;
        const int pconst_grdItemInformation_ColIndex_AmountInLocal = 20;
        const int pconst_grdItemInformation_ColIndex_PendingUnits = 21;
        const int pconst_grdItemInformation_ColIndex_Cost = 22;
        const int pconst_grdItemInformation_ColIndex_PONumber = 23;
        const int pconst_grdItemInformation_ColIndex_UOMID = 24;
        const int pconst_grdItemInformation_ColIndex_POUOMCode = 25;
        const int pconst_grdItemInformation_ColIndex_POUOM = 26;
        const int pconst_grdItemInformation_ColIndex_DecimalAllowed = 27;
        const int pconst_grdItemInformation_ColIndex_PurchaseUnits = 28;
        const int pconst_grdItemInformation_ColIndex_Remark = 29;
        const int pconst_grdItemInformation_ColIndex_Remark1 = 30;
        const int pconst_grdItemInformation_ColIndex_Createdby = 31;
        const int pconst_grdItemInformation_ColIndex_CreationDate = 32;
        const int pconst_grdItemInformation_ColIndex_ModifyBy = 33;
        const int pconst_grdItemInformation_ColIndex_ModificationDate = 34;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvOrganizationUnitCode.ErrorMessage = (ViewState["SD_TDropshipReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvNumberingSystem.ErrorMessage = (ViewState["SD_TDropshipReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvSaleOrganization.ErrorMessage = (ViewState["SD_TDropshipReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvDistributionChannel.ErrorMessage = (ViewState["SD_TDropshipReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvReceiptNumber.ErrorMessage = (ViewState["SD_TDropshipReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                rqfvReceiptDate.ErrorMessage = (ViewState["SD_TDropshipReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                rqfvEntryDate.ErrorMessage = (ViewState["SD_TDropshipReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString();
                rqfvStatus.ErrorMessage = (ViewState["SD_TDropshipReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString();
                rqfvCurrency.ErrorMessage = (ViewState["SD_TDropshipReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirty]["Description"].ToString();
                rqfvSONumber.ErrorMessage = (ViewState["SD_TDropshipReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString();
                rqfvSupplierType.ErrorMessage = (ViewState["SD_TDropshipReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString();
                rqfvSupplierType_GetDetail.ErrorMessage = (ViewState["SD_TDropshipReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString();
                rqfvSupplierCode.ErrorMessage = (ViewState["SD_TDropshipReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString();
                rqfvSupplierCode_GetDetail.ErrorMessage = (ViewState["SD_TDropshipReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString();
                rqfvSupplierName.ErrorMessage = (ViewState["SD_TDropshipReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString();
                rqfvSupplierName_GetDetail.ErrorMessage = (ViewState["SD_TDropshipReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString();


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
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["SD_TDropshipReceipt_DataSet"] == null ? null : (Session["SD_TDropshipReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TDropshipReceipt]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["SD_TDropshipReceipt_DataSet"] == null ? null : (Session["SD_TDropshipReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TDropshipReceipt]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton_Top);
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
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["SD_TDropshipReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["SD_TDropshipReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton, true);
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["SD_TDropshipReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["SD_TDropshipReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton_Top, true);
                Set_Navigate_Button();
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton, (ViewState["SD_TDropshipReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton_Top, (ViewState["SD_TDropshipReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Saving Validations

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button enum_Operation_Button, object sender)
        {
            DataSet SQL_MyDataSet_Detail_Information;
            SQL_MyDataSet_Detail_Information = (DataSet)Session["SD_TDropShipReceiptDetail_Dataset"];

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                DateTime varEffectiveFrom;
                DateTime varEffectiveTo;

                varEffectiveFrom = Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text));
                varEffectiveTo = Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text));// == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)

                if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize ? true : false), false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["SD_TDropshipReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdItemInformation, false) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["SD_TDropShipReceiptDetail_Dataset"] as DataSet).Tables[0], pconst_grdItemInformation_ItemCode, pconst_grdItemInformation_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());

                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_Delete]) == false)
                    {

                        if (Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemNatureID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.ADHOC))
                        {
                            if (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_AdhocRate]) == 0)
                            {
                                ajxmngr.Alert((ViewState["SD_TDropshipReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_AdhocRate, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                            }
                        }

                    }
                }

                if ((enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Save && cmbStatus.SelectedValue == Convert.ToString((byte)BL_Common.Common.Enum_Common_Status.Authorize)) || enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize)
                {
                    if (BL_Common.Form_Common_Method.TransactionDate_Validation(Session, ajxmngr, lblReceiptDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   false, dtpReceiptDate.SelectedDate.ToString())), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToInt32(cmbNumberingSystem.SelectedValue), varEffectiveFrom, varEffectiveTo) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReceiptDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (BL_Common.Form_Common_Method.EntryDate_Validation_New(Session, ajxmngr, lblEntryDate, lblReceiptDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   false, dtpEntryDate.SelectedDate.ToString())), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   false, dtpReceiptDate.SelectedDate.ToString()))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    if (Convert.ToBoolean(ViewState["ProperReference_GetDetail"]) == false)
                    {
                       
                        ajxmngr.Alert((ViewState["SD_TDropshipReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyNine]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSONumber);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    if (Convert.ToBoolean(ViewState["ProperRefAccordingToCurrency"]) == false)
                    {
                        //*** Common Message Will come 
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GetDetail_NotUsed_Invalid_Reference]["Description"].ToString());
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    //if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(grdItemInformation, (Session["SD_TDropShipReceiptDetail_Dataset"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdItemInformation_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdItemInformation_ColIndex_ItemNatureID, pconst_grdItemInformation_ColIndex_ItemID, pconst_grdItemInformation_ColIndex_Item, pconst_grdItemInformation_ColIndex_UomID, pconst_grdItemInformation_ColIndex_RequiredDate) == false)
                    //{
                    //    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString();
                    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //}

                    // << Check for item is deactivated or not ...............
                    objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
                    int varReturnValue = 0;

                    varReturnValue = objWS_SalesDistribution.SD_TDropShipReceipt_SavingValidations(Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value), Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), objLogin_Information.LoginReferenceID,Convert.ToByte( objLogin_Information.LocalCurrencyID), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   false, dtpReceiptDate.SelectedDate.ToString())), Convert.ToInt32(hdfSOID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSOID.Value), Convert.ToInt32(hdfSOReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSOReferenceID.Value), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder), 0, 0, Convert.ToDateTime(objLogin_Information.NullDate),
                        Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value));
                    switch (varReturnValue)
                    {
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve:
                            {
                                ajxmngr.Alert((ViewState["SD_TDropshipReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen:
                            {
                                ajxmngr.Alert((ViewState["SD_TDropshipReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesOrganizationCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen:
                            {
                                ajxmngr.Alert((ViewState["SD_TDropshipReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour:
                            {
                                ajxmngr.Alert((ViewState["SD_TDropshipReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceiptNumber);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFive:
                            {
                                ajxmngr.Alert((ViewState["SD_TDropshipReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFive]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceiptNumber);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix:
                            {
                                ajxmngr.Alert((ViewState["SD_TDropshipReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSONumber);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }


                    }

                    // << Check for item is deactivated or not ...............

                    objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_Delete]) == false)
                        {
                            int varValue = 0;
                            varValue = (objWS_SalesDistribution.SD_TDropShipReceipt_SavingValidations_Grid(
                                objLogin_Information.LoginReferenceID,
                                objLogin_Information.LoginCompanyID,
                                Convert.ToInt32((Session["SD_TDropShipReceiptDetail_Dataset"] as DataSet).Tables[0].Rows[i]["ItemID"]),
                                Convert.ToInt32((Session["SD_TDropShipReceiptDetail_Dataset"] as DataSet).Tables[0].Rows[i]["UOMID"]),
                                Convert.ToDecimal((Session["SD_TDropShipReceiptDetail_Dataset"] as DataSet).Tables[0].Rows[i]["DropshipReceiptUnits"]),
                                Convert.ToDecimal((Session["SD_TDropShipReceiptDetail_Dataset"] as DataSet).Tables[0].Rows[i]["PurchaseUnits"]),
                                (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MItemAccountDefination, Convert.ToByte(objLogin_Information.LocalCurrencyID), Convert.ToByte((Session["SD_TDropShipReceiptDetail_Dataset"] as DataSet).Tables[0].Rows[i]["ItemNatureID"]), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   false, dtpReceiptDate.SelectedDate.ToString())), 
                                (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.COGS_Account_Credit,
                                Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)));

                            switch (varValue)
                            {
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Item:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Item]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_ItemCode, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty:
                                    {
                                        ajxmngr.Alert((ViewState["SD_TDropshipReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString());
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen:
                                    {
                                        ajxmngr.Alert((ViewState["SD_TDropshipReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString());
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne:
                                    {
                                        ajxmngr.Alert((ViewState["SD_TDropshipReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString());
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Account_For_Item_COGSAccount:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Account_For_Item_COGSAccount]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_ItemCode, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven:
                                    {
                                        ajxmngr.Alert((ViewState["SD_TDropshipReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_PONumber, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight:
                                    {
                                        ajxmngr.Alert((ViewState["SD_TDropshipReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_DropshipReceiptUnits, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Account_For_Item:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_Account_For_Item]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_ItemCode, true);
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

        #region Clear_Page_Control

        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes
                ViewState["DropShipReceiptID"] = 0;
                ViewState["ReferenceID"] = 0;
                ViewState["RecordToBeDeleted"] = false;
                ViewState["Amount"] = 0;
                ViewState["ProperReference_GetDetail"] = true;
                cmbCurrency.SelectedValue = "";
                cmbCurrency.Enabled = true;
                hdfSaleOrganizationID.Value = "";
                txtSalesOrganizationCode.Text = "";
                txtSalesOrganization.Text = "";
                hdfDistributionChannelID.Value = "";
                txtDistributionChannelCode.Text = "";
                txtDistributionChannel.Text = "";
                txtSalesOrganizationCode.ReadOnly = false;
                imgbtnSalesOrganization.Enabled = true;
                txtDistributionChannelCode.ReadOnly = false;
                imgbtnDistributionChannel.Enabled = true;
                cmbNumberingSystem.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbNumberingSystem.Items.Clear();
                txtNumberingSystem.Text = "";
                txtReceiptNumber.Text = "";
                rqfvReceiptNumber.Enabled = false;
                dtpReceiptDate.SelectedDate = null;
                txtReferenceEntryNumber.Text = "";
                dtpEntryDate.SelectedDate = null;
                cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbSupplierType.SelectedValue = "";
                ViewState["StatusID"] = 0;
                cmbNumberingSystem.Enabled = true;
                cmbSupplierType.Enabled = true;
                hdfSupplierID.Value = "";
                txtSupplierCode.Text = "";
                txtSupplier.Text = "";
                txtSupplierName.Text = "";
                txtRemark.Text = "";

                //Set_Calendar_Property(txtReceiptDate, objLogin_Information.ServerDate);
                //Set_Calendar_Property(txtEntryDate, objLogin_Information.ServerDate);

                hdfSOID.Value = "";
                hdfSOReferenceID.Value = "";
                txtSONumber.ReadOnly = false;
                imgbtnSONumber.Enabled = true;
                cmbSupplierType.Enabled = true;
                SetSupplierTypeControls(false);
                txtSONumber.Text = "";
                lblReceiptNumber.Font.Bold = false;
                lblSupplierName.Font.Bold = false;
                lblSupplier.Font.Bold = false;

                txtRefDocDate.Text = "";
                btnGetDetail.Enabled = true;
                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Default_Value_In_Controls();
                }
                if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                {
                    Set_Default_Value_In_Controls();
                }
                else
                {
                    hdfOrganizationUnitID.Value = "";
                    txtOrganizationUnitCode.Text = "";
                    txtOrganizationUnit.Text = "";
                    txtNumberingSystem.Text = "";
                    hdfOUCalendarStartingDate.Value = "";
                    txtOrganizationUnitCode.ReadOnly = false;
                    imgbtnOrganizationUnitCode.Enabled = true;
                }

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";
                lblAuthorizedBy.Text = "";
                lblAuthorizationDate.Text = "";

                lblRecord.Text = "";
                lblRecord_Top.Text = "";
                txtRecord.Text = "";
                txtRecord_Top.Text = "";

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                Session["SD_TDropShipReceipt_Dataset"] = null;
                Session["SD_TDropShipReceipt_DataAdapter"] = null;
                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                ViewState["ConfirmationPostBack"] = false;
                ViewState["DSODetail"] = "";

                ViewState["ConfirmationPostBack_OU"] = false;
                ViewState["ConfirmationPostBack_SO"] = false;
                ViewState["ConfirmationPostBack_DC"] = false;

                ViewState["Remember_OU"] = "";
                ViewState["Remember_SO"] = "";
                ViewState["Remember_DC"] = "";
                ViewState["ProperRefAccordingToCurrency"] = true;
                ActivateRelatedButtons();
                Set_Grid_Value_From_DataSet(0, Convert.ToInt32(ViewState["DropShipReceiptID"]), Convert.ToInt32(ViewState["ReferenceID"]), 0, 0, 0, "", false, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipReceipt)] = null;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);

            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
            }
            finally
            {

            }
        }

        #region Fill_Combo

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSupplierType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Onetimeregular, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipReceipt, objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
        }

        #endregion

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
                ViewState["DropShipReceiptID"] = (Session["SD_TDropShipReceipt_Dataset"] as DataSet).Tables[pconstDataSet_Table_SD_TDropshipReceipt].Rows[pvarDataSet_RowCounter]["DropshipReceiptID"].ToString();
                ViewState["ReferenceID"] = (Session["SD_TDropShipReceipt_Dataset"] as DataSet).Tables[pconstDataSet_Table_SD_TDropshipReceipt].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();

                hdfOrganizationUnitID.Value = (Session["SD_TDropShipReceipt_Dataset"] as DataSet).Tables[pconstDataSet_Table_SD_TDropshipReceipt].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                txtOrganizationUnitCode.Text = (Session["SD_TDropShipReceipt_Dataset"] as DataSet).Tables[pconstDataSet_Table_SD_TDropshipReceipt].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"].ToString();
                txtOrganizationUnit.Text = (Session["SD_TDropShipReceipt_Dataset"] as DataSet).Tables[pconstDataSet_Table_SD_TDropshipReceipt].Rows[pvarDataSet_RowCounter]["OrganizationUnit"].ToString();
                hdfOUCalendarStartingDate.Value = (Session["SD_TDropShipReceipt_Dataset"] as DataSet).Tables[pconstDataSet_Table_SD_TDropshipReceipt].Rows[pvarDataSet_RowCounter]["OUCalendarStartingDate"].ToString();

                hdfSaleOrganizationID.Value = (Session["SD_TDropShipReceipt_Dataset"] as DataSet).Tables[pconstDataSet_Table_SD_TDropshipReceipt].Rows[pvarDataSet_RowCounter]["SalesOrganizationID"].ToString();
                txtSalesOrganizationCode.Text = (Session["SD_TDropShipReceipt_Dataset"] as DataSet).Tables[pconstDataSet_Table_SD_TDropshipReceipt].Rows[pvarDataSet_RowCounter]["SalesOrganizationCode"].ToString();
                txtSalesOrganization.Text = (Session["SD_TDropShipReceipt_Dataset"] as DataSet).Tables[pconstDataSet_Table_SD_TDropshipReceipt].Rows[pvarDataSet_RowCounter]["SalesOrganization"].ToString();

                hdfDistributionChannelID.Value = (Session["SD_TDropShipReceipt_Dataset"] as DataSet).Tables[pconstDataSet_Table_SD_TDropshipReceipt].Rows[pvarDataSet_RowCounter]["DistributionChannelID"].ToString();
                txtDistributionChannelCode.Text = (Session["SD_TDropShipReceipt_Dataset"] as DataSet).Tables[pconstDataSet_Table_SD_TDropshipReceipt].Rows[pvarDataSet_RowCounter]["DistributionChannelCode"].ToString();
                txtDistributionChannel.Text = (Session["SD_TDropShipReceipt_Dataset"] as DataSet).Tables[pconstDataSet_Table_SD_TDropshipReceipt].Rows[pvarDataSet_RowCounter]["DistributionChannel"].ToString();

                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnitCode.Enabled = false;
                txtSalesOrganizationCode.ReadOnly = true;
                imgbtnSalesOrganization.Enabled = false;
                txtDistributionChannelCode.ReadOnly = true;
                imgbtnDistributionChannel.Enabled = false;


                cmbNumberingSystem.SelectedValue = (Session["SD_TDropShipReceipt_Dataset"] as DataSet).Tables[pconstDataSet_Table_SD_TDropshipReceipt].Rows[pvarDataSet_RowCounter]["NumberingsystemID"].ToString();
                txtReceiptNumber.Text = (Session["SD_TDropShipReceipt_Dataset"] as DataSet).Tables[pconstDataSet_Table_SD_TDropshipReceipt].Rows[pvarDataSet_RowCounter]["Transactionnumber"].ToString();
                
                dtpReceiptDate.SelectedDate = Convert.ToDateTime((Session["SD_TDropShipReceipt_Dataset"] as DataSet).Tables[pconstDataSet_Table_SD_TDropshipReceipt].Rows[pvarDataSet_RowCounter]["Transactiondate"]);
                //Set_Calendar_Property(txtReceiptDate, Convert.ToDateTime((Session["SD_TDropShipReceipt_Dataset"] as DataSet).Tables[pconstDataSet_Table_SD_TDropshipReceipt].Rows[pvarDataSet_RowCounter]["Transactiondate"]));

                txtReferenceEntryNumber.Text = (Session["SD_TDropShipReceipt_Dataset"] as DataSet).Tables[pconstDataSet_Table_SD_TDropshipReceipt].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"].ToString();
                
                dtpEntryDate.SelectedDate = Convert.ToDateTime((Session["SD_TDropShipReceipt_Dataset"] as DataSet).Tables[pconstDataSet_Table_SD_TDropshipReceipt].Rows[pvarDataSet_RowCounter]["EntryDate"]);
                //Set_Calendar_Property(txtEntryDate, Convert.ToDateTime((Session["SD_TDropShipReceipt_Dataset"] as DataSet).Tables[pconstDataSet_Table_SD_TDropshipReceipt].Rows[pvarDataSet_RowCounter]["EntryDate"]));

                cmbStatus.SelectedValue = (Session["SD_TDropShipReceipt_Dataset"] as DataSet).Tables[pconstDataSet_Table_SD_TDropshipReceipt].Rows[pvarDataSet_RowCounter]["StatusID"].ToString();

                cmbSupplierType.SelectedValue = (Session["SD_TDropShipReceipt_Dataset"] as DataSet).Tables[pconstDataSet_Table_SD_TDropshipReceipt].Rows[pvarDataSet_RowCounter]["OnetimeRegularID"].ToString();
                ViewState["SupplierType"] = cmbSupplierType.SelectedValue;
                ViewState["StatusID"] = Convert.ToByte(cmbStatus.SelectedValue);

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipReceipt, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                Set_Numbering_System_ViewState();
                cmbNumberingSystem.Enabled = false;
                cmbSupplierType.Enabled = false;
                SetSupplierTypeControls(false);

                hdfSOID.Value = (Session["SD_TDropShipReceipt_Dataset"] as DataSet).Tables[pconstDataSet_Table_SD_TDropshipReceipt].Rows[pvarDataSet_RowCounter]["DropShipSaleOrderID"].ToString();
                hdfSOReferenceID.Value = (Session["SD_TDropShipReceipt_Dataset"] as DataSet).Tables[pconstDataSet_Table_SD_TDropshipReceipt].Rows[pvarDataSet_RowCounter]["DropShipSaleOrderReferenceID"].ToString();
                txtSONumber.Text = (Session["SD_TDropShipReceipt_Dataset"] as DataSet).Tables[pconstDataSet_Table_SD_TDropshipReceipt].Rows[pvarDataSet_RowCounter]["DropshipSaleOrderNo"].ToString();
                txtRefDocDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, Convert.ToDateTime((Session["SD_TDropShipReceipt_Dataset"] as DataSet).Tables[pconstDataSet_Table_SD_TDropshipReceipt].Rows[pvarDataSet_RowCounter]["DropshipSaleOrderDate"].ToString()).ToShortDateString());
                ViewState["DSODetail"] = "";
                ViewState["DSODetail"] = ViewState["DSODetail"] + "," + hdfSOID.Value;
                ViewState["DSODetail"] = ViewState["DSODetail"] + "," + hdfSOReferenceID.Value;
                ViewState["DSODetail"] = ViewState["DSODetail"] + "," + txtSONumber.Text;
                ViewState["DSODetail"] = ViewState["DSODetail"] + "," + txtRefDocDate.Text;
                ViewState["RefDocNo"] = txtSONumber.Text;
                cmbCurrency.SelectedValue = (Session["SD_TDropShipReceipt_Dataset"] as DataSet).Tables[pconstDataSet_Table_SD_TDropshipReceipt].Rows[pvarDataSet_RowCounter]["CurrencyID"].ToString();
                ViewState["DocumentCurrencyID"] = cmbCurrency.SelectedValue;

                hdfSupplierID.Value = (Session["SD_TDropShipReceipt_Dataset"] as DataSet).Tables[pconstDataSet_Table_SD_TDropshipReceipt].Rows[pvarDataSet_RowCounter]["SupplierID"].ToString();
                txtSupplierCode.Text = (Session["SD_TDropShipReceipt_Dataset"] as DataSet).Tables[pconstDataSet_Table_SD_TDropshipReceipt].Rows[pvarDataSet_RowCounter]["SupplierCode"].ToString();
                txtSupplier.Text = (Session["SD_TDropShipReceipt_Dataset"] as DataSet).Tables[pconstDataSet_Table_SD_TDropshipReceipt].Rows[pvarDataSet_RowCounter]["Supplier"].ToString();
                txtSupplierName.Text = (Session["SD_TDropShipReceipt_Dataset"] as DataSet).Tables[pconstDataSet_Table_SD_TDropshipReceipt].Rows[pvarDataSet_RowCounter]["SupplierName"].ToString();

                ViewState["SupplierCode"] = txtSupplierCode.Text;
                ViewState["SupplierName"] = txtSupplierName.Text;
                txtRemark.Text = (Session["SD_TDropShipReceipt_Dataset"] as DataSet).Tables[pconstDataSet_Table_SD_TDropshipReceipt].Rows[pvarDataSet_RowCounter]["Remark"].ToString();
                Set_Control_Status_Wise();
                ActivateRelatedButtons();
                ViewState["ProperReference_GetDetail"] = true;
                ViewState["ProperRefAccordingToCurrency"] = true;
                lblCreatedBy.Text = (Session["SD_TDropShipReceipt_Dataset"] as DataSet).Tables[pconstDataSet_Table_SD_TDropshipReceipt].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, (Session["SD_TDropShipReceipt_Dataset"] as DataSet).Tables[pconstDataSet_Table_SD_TDropshipReceipt].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                lblModifyBy.Text = (Session["SD_TDropShipReceipt_Dataset"] as DataSet).Tables[pconstDataSet_Table_SD_TDropshipReceipt].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, (Session["SD_TDropShipReceipt_Dataset"] as DataSet).Tables[pconstDataSet_Table_SD_TDropshipReceipt].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());
                lblAuthorizedBy.Text = (Session["SD_TDropShipReceipt_Dataset"] as DataSet).Tables[pconstDataSet_Table_SD_TDropshipReceipt].Rows[pvarDataSet_RowCounter]["AuthorizedBy"].ToString();
                lblAuthorizationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, (Session["SD_TDropShipReceipt_Dataset"] as DataSet).Tables[pconstDataSet_Table_SD_TDropshipReceipt].Rows[pvarDataSet_RowCounter]["AuthorizationDate"].ToString());

                //Grid New Code
                ViewState["Set_Edit_Delete_Column"] = true;
                Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(ViewState["DropShipReceiptID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(hdfSOID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSOID.Value), Convert.ToInt32(hdfSOReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSOReferenceID.Value), Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), txtSupplierName.Text.Trim(), false, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipReceipt)] = null;

                //Grid New Code


                txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, (Session["SD_TDropShipReceipt_Dataset"] as DataSet).Tables[pconstDataSet_Table_SD_TDropshipReceipt].Rows.Count.ToString());
                txtRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, (Session["SD_TDropShipReceipt_Dataset"] as DataSet).Tables[pconstDataSet_Table_SD_TDropshipReceipt].Rows.Count.ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceiptNumber);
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
                Sql_MyDataSet = (Session["SD_TDropShipReceipt_Dataset"] as DataSet);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes

                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TDropshipReceipt].Rows[pvarDataSet_RowCounter]["Transactionnumber"] = txtReceiptNumber.Text.Trim();
                }

                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TDropshipReceipt].Rows[pvarDataSet_RowCounter]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TDropshipReceipt].Rows[pvarDataSet_RowCounter]["Transactiondate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   false, dtpReceiptDate.SelectedDate.ToString()));
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TDropshipReceipt].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"] = txtReferenceEntryNumber.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TDropshipReceipt].Rows[pvarDataSet_RowCounter]["EntryDate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   false, dtpEntryDate.SelectedDate.ToString()));

                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TDropshipReceipt].Rows[pvarDataSet_RowCounter]["SupplierID"] = Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TDropshipReceipt].Rows[pvarDataSet_RowCounter]["SupplierCode"] = txtSupplierCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TDropshipReceipt].Rows[pvarDataSet_RowCounter]["Supplier"] = txtSupplier.Text.Trim();


                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TDropshipReceipt].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemark.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TDropshipReceipt].Rows[pvarDataSet_RowCounter]["OnetimeRegularID"] = cmbSupplierType.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TDropshipReceipt].Rows[pvarDataSet_RowCounter]["SupplierName"] = txtSupplierName.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TDropshipReceipt].Rows[pvarDataSet_RowCounter]["DropShipSaleOrderID"] = hdfSOID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TDropshipReceipt].Rows[pvarDataSet_RowCounter]["DropShipSaleOrderReferenceID"] = hdfSOReferenceID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TDropshipReceipt].Rows[pvarDataSet_RowCounter]["DropshipSaleOrderNo"] = txtSONumber.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TDropshipReceipt].Rows[pvarDataSet_RowCounter]["DropshipSaleOrderDate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   false, txtRefDocDate.Text));


                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                Session["SD_TDropShipReceipt_Dataset"] = Sql_MyDataSet;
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

        #region Activate_Related_Buttons

        private void ActivateRelatedButtons()
        {
            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                //lnkbtnUploadDocument.Enabled = true;
                //lnkbtnUploadDocument.Attributes.Add("OnClick", "Open_ScanDocument('" + Convert.ToInt32(ViewState["DropShipReceiptID"]) + "','" + Convert.ToInt32(ViewState["ReferenceID"]) + "'," + (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipReceipt + "," + 0 + ")");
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
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_SalesDistribution.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipReceipt, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["SD_TDropshipReceipt_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipReceipt, hlnkHelp);
                    Fill_Combo();
                    Set_Validator_Error_Message();

                    //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, (ViewState["SD_TDropshipReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmTDropshipReceipt);

                    ViewState["DropShipReceiptID"] = 0;
                    ViewState["ReferenceID"] = 0;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["Search_From_TextChange"] = false;
                    ViewState["StatusID"] = 0;
                    ViewState["DSODetail"] = "";
                    ViewState["RecordToBeDeleted"] = false;
                    ViewState["Amount"] = 0;
                    ViewState["ConfirmationPostBack"] = false;
                    ViewState["ConfirmationPostBack_OU"] = false;
                    ViewState["ConfirmationPostBack_SO"] = false;
                    ViewState["ConfirmationPostBack_DC"] = false;
                    ViewState["ProperReference_GetDetail"] = true;
                    ViewState["Remember_OU"] = "";
                    ViewState["Remember_SO"] = "";
                    ViewState["Remember_DC"] = "";
                    ViewState["ProperRefAccordingToCurrency"] = true;

                    Set_Default_Value_In_Controls();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Grid_Value_From_DataSet(0, Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(ViewState["DropShipReceiptID"]), 0, 0, 0, "", true, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                    ActivateRelatedButtons();
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdItemInformation, null);
                    if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                    {
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].Visible = true;
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Remark1].Visible = true;
                    }
                    else
                    {
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].Visible = false;
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Remark1].Visible = false;
                    }
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    Set_Operation_Button();
                    //BL_Common.Form_Common_Method.InsertPageContolLableInMultiLanguage(frmTDropshipReceipt, 3021, 2, "Ar", "Metacube", "Common_i18N");
                    if (Request["TransactionNumber"] != null)
                    {
                        ViewState["Search_From_TextChange"] = true;
                        txtReceiptNumber.Text = Request["TransactionNumber"].ToString();
                        btnSearch_Click(sender, e);
                    }
                }
                catch(Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                }
                finally
                {
                    objWS_SalesDistribution = null;

                }
            }
        }

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipReceipt, txtReceiptNumber, txtReceiptNumber.ID, imgbtnReceiptNumber.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnitCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, txtSalesOrganizationCode, txtSalesOrganizationCode.ID, imgbtnSalesOrganization.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MDistributionChannel, txtDistributionChannelCode, txtDistributionChannelCode.ID, imgbtnDistributionChannel.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtSupplierCode, txtSupplierCode.ID, imgSupplierCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtSupplierName, txtSupplierName.ID, imgbtnSupplierName.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder, txtSONumber, txtSONumber.ID, imgbtnSONumber.ID, "", 0, "");

            // By Vikram
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtNumberingSystem, txtNumberingSystem.ID, "NOBUTTON", "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipReceipt);
        }

        protected void Set_Default_Value_In_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            dtpReceiptDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            dtpEntryDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);

            //Set_Calendar_Property(txtReceiptDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));
            //Set_Calendar_Property(txtEntryDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));

            cmbSupplierType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Onetimeregular);
            cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
            SetSupplierTypeControls(false);
            SetLoginOrganizationUnitDetail();
            cmbCurrency.SelectedValue = Convert.ToString(objLogin_Information.LocalCurrencyID);
            ViewState["DocumentCurrencyID"] = Convert.ToByte(cmbCurrency.SelectedValue);
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
        }

        protected void Set_Focus_To_Next_Control(object sender)
        {
            if (sender == txtOrganizationUnitCode)
            {
                if (txtOrganizationUnitCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                else if (cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingSystem.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }
                else if (txtSalesOrganizationCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesOrganizationCode);
                }
                else if (txtDistributionChannelCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDistributionChannelCode);
                }

                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtReceiptNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceiptNumber);
                }
                else if (dtpReceiptDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReceiptDate);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (txtSONumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSONumber);
                }
                else if (cmbSupplierType.SelectedValue == "" || cmbSupplierType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSupplierType);
                }


            }
            else if (sender == cmbNumberingSystem)
            {
                if (cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingSystem.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }
                else if (txtSalesOrganizationCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesOrganizationCode);
                }
                else if (txtDistributionChannelCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDistributionChannelCode);
                }

                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtReceiptNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceiptNumber);
                }
                else if (dtpReceiptDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReceiptDate);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (txtSONumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSONumber);
                }
                else if (cmbSupplierType.SelectedValue == "" || cmbSupplierType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSupplierType);
                }

            }
            else if (sender == txtSalesOrganizationCode)
            {
                if (txtSalesOrganizationCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesOrganizationCode);
                }
                else if (txtDistributionChannelCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDistributionChannelCode);
                }

                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtReceiptNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceiptNumber);
                }
                else if (dtpReceiptDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReceiptDate);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (txtSONumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSONumber);
                }
                else if (cmbSupplierType.SelectedValue == "" || cmbSupplierType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSupplierType);
                }

            }
            else if (sender == txtDistributionChannelCode)
            {
                if (txtDistributionChannelCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDistributionChannelCode);
                }

                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtReceiptNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceiptNumber);
                }
                else if (dtpReceiptDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReceiptDate);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (txtSONumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSONumber);
                }
                else if (cmbSupplierType.SelectedValue == "" || cmbSupplierType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSupplierType);
                }

            }
            else if (sender == dtpReceiptDate)
            {
                if (dtpReceiptDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReceiptDate);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (txtSONumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSONumber);
                }
                else if (cmbSupplierType.SelectedValue == "" || cmbSupplierType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSupplierType);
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
                else if (txtSONumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSONumber);
                }
                else if (cmbSupplierType.SelectedValue == "" || cmbSupplierType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSupplierType);
                }
            }
            else if (sender == dtpEntryDate)
            {
                if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (txtSONumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSONumber);
                }
                else if (cmbSupplierType.SelectedValue == "" || cmbSupplierType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSupplierType);
                }

            }
            else if (sender == txtSONumber)
            {
                if (txtSONumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSONumber);
                }
                else if (cmbSupplierType.SelectedValue == "" || cmbSupplierType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSupplierType);
                }
                else if (hdfSupplierID.Value == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
            }

        }

        #region Set_Control_Status_Wise
        protected void Set_Control_Status_Wise()
        {
            if (Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize))
            {
                txtSONumber.ReadOnly = true;
                imgbtnSONumber.Enabled = false;
                cmbSupplierType.Enabled = false;
                txtSupplierCode.ReadOnly = true;
                imgSupplierCode.Enabled = false;
                txtSupplier.ReadOnly = true;
                btnGetDetail.Enabled = false;
                cmbCurrency.Enabled = false;
            }
            else
            {
                txtSONumber.ReadOnly = false;
                imgbtnSONumber.Enabled = true;
                cmbSupplierType.Enabled = true;
                btnGetDetail.Enabled = true;
                cmbCurrency.Enabled = true;
                SetSupplierTypeControls(false);
            }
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
                hdfSaleOrganizationID.Value = My_DataRow["ID"].ToString();
                txtSalesOrganizationCode.Text = My_DataRow["Code"].ToString();
                txtSalesOrganization.Text = My_DataRow["Description"].ToString();

                hdfDistributionChannelID.Value = My_DataRow["DistributionChannelID"].ToString();
                txtDistributionChannelCode.Text = My_DataRow["DistributionChannelCode"].ToString();
                txtDistributionChannel.Text = My_DataRow["DistributionChannel"].ToString();

                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnitCode.Enabled = false;
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipReceipt, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                    Set_Numbering_System_ViewState();
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
            }
            else if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Sales_Organization_User))
            {
                hdfSaleOrganizationID.Value = objLogin_Information.LoginSalesOrganizationID.ToString();
                txtSalesOrganizationCode.Text = objLogin_Information.LoginSalesOrganizationCode;
                txtSalesOrganization.Text = objLogin_Information.LoginSalesOrganization;

                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, true, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, txtSalesOrganizationCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSalesOrganizationCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, txtSalesOrganizationCode.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);
                hdfDistributionChannelID.Value = My_DataRow["DistributionChannelID"].ToString();
                txtDistributionChannelCode.Text = My_DataRow["DistributionChannelCode"].ToString();
                txtDistributionChannel.Text = My_DataRow["DistributionChannel"].ToString();

                txtSalesOrganizationCode.ReadOnly = true;
                imgbtnSalesOrganization.Enabled = false;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
            else
            {
                txtOrganizationUnitCode.Text = "";
                txtOrganizationUnit.Text = "";
                hdfOrganizationUnitID.Value = "";
                txtOrganizationUnitCode.ReadOnly = false;
                imgbtnOrganizationUnitCode.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        #region Set_Numbering_System_ViewState

        private void Set_Numbering_System_ViewState()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
            if (cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingSystem.SelectedValue == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
            }
            else if (Convert.ToInt32(cmbNumberingSystem.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))
            {
                ViewState["AutomaticNumberingSystem"] = false;
                lblReceiptNumber.Font.Bold = true;
                rqfvReceiptNumber.Enabled = true;
            }
            else
            {
                hdfEffectiveFrom.Value = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text;
                hdfEffectiveTo.Value = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text;
                ViewState["AutomaticNumberingSystem"] = true;
                lblReceiptNumber.Font.Bold = false;
                rqfvReceiptNumber.Enabled = false;
            }
            Set_Focus_To_Next_Control(cmbNumberingSystem);
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varOrganizationUnitID, int varDropshipReceiptID, int varReferenceID, int varDropshipSaleOrderID, int varDropshipSaleOrderReferenceID, int varSupplierID, string varSupplierName, bool varFromPageLoad, byte varCurrencyID, byte varSituationID)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdItemInformation);
                if (varFromPageLoad == true && varDropshipReceiptID == 0)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdItemInformation);
                    Session["SD_TDropShipReceiptDetail_Dataset"] = SQL_MyDataSet_Detail_Information;
                    Session["SD_TDropShipReceiptDetail_Dataset_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else
                {
                    objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();

                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_SalesDistribution.SD_TDropShipReceipt_Search_Detail_Information(varOrganizationUnitID, 0, varDropshipReceiptID, varReferenceID, varDropshipSaleOrderID, varDropshipSaleOrderReferenceID, varSupplierID, varSupplierName, Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), varSituationID);
                    Session["SD_TDropShipReceiptDetail_Dataset"] = SQL_MyDataSet_Detail_Information;
                    Session["SD_TDropShipReceiptDetail_Dataset_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                    BL_Common.Grid_Common_Function.Set_Serial_Number((Session["SD_TDropShipReceiptDetail_Dataset"] as DataSet).Tables[0], pconst_grdItemInformation_Edit, pconst_grdItemInformation_Delete, pconst_grdItemInformation_SerialNo);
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

        private void Set_Grid_Value_From_DataSet(int varOrganizationUnitID, int varDropshipReceiptID, int varReferenceID, int varDropshipSaleOrderID, int vardropshipSaleOrderReferenceID, int varSupplierID, string varSupplierName, bool varFromPageLoad, byte varCurrencyID, byte varSituationID)
        {
            try
            {
                if (Search_Detail_Information(varOrganizationUnitID, varDropshipReceiptID, varReferenceID, varDropshipSaleOrderID, vardropshipSaleOrderReferenceID, varSupplierID, varSupplierName, varFromPageLoad, varCurrencyID, varSituationID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdItemInformation.DataSource = (DataSet)Session["SD_TDropShipReceiptDetail_Dataset"];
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

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                try
                {
                    if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save, sender) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        string varDropshipReceiptTransactionNumber = "";
                        int varError_Number = 0;
                        int varDropshipReceiptID = 0;
                        int varDropshipReceiptReferenceID = 0;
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
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                        }
                                    }
                                    else
                                    {
                                        varError_Number = Insert_Record(false, out varDropshipReceiptTransactionNumber, out varDropshipReceiptID, out varDropshipReceiptReferenceID);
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
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                        }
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
                finally
                {
                    objWS_SalesDistribution = null;
                }
            }

        }

        #region Insert_Record

        private int Insert_Record(bool varFromAuthorized, out string varDropShipReceiptTransactionNumber, out int varDropShipReceiptID, out int varDropShipReceiptReferenceID)
        {
            objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
            varDropShipReceiptTransactionNumber = "";
            varDropShipReceiptID = 0;
            varDropShipReceiptReferenceID = 0;
            int varError_Number = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {

                //*** Screen wise changes for parameters
                varError_Number = objWS_SalesDistribution.SD_TDropShipReceipt_Insert(
                            Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                            Convert.ToByte(cmbStatus.SelectedValue),
                            Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue),
                            txtReceiptNumber.Text.Trim(),
                            Convert.ToDateTime(dtpReceiptDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   false, dtpReceiptDate.SelectedDate.ToString()))),
                            txtReferenceEntryNumber.Text.Trim(),
                            Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   false, dtpEntryDate.SelectedDate.ToString()))),
                            Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value),
                            Convert.ToInt32(hdfDistributionChannelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannelID.Value),
                            Convert.ToInt32(hdfSOID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSOID.Value),
                            Convert.ToInt32(hdfSOReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSOReferenceID.Value),
                            Convert.ToByte(cmbSupplierType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSupplierType.SelectedValue),
                            Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value),
                            txtSupplierName.Text.Trim(), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                            Convert.ToDecimal(ViewState["Amount"]),
                            txtRemark.Text.Trim(),
                             Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]),
                            (DataSet)Session["SD_TDropShipReceiptDetail_Dataset"],
                            ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipReceipt)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipReceipt)] as DataSet).Copy()),
                            varFromAuthorized,
                            out varDropShipReceiptTransactionNumber,
                            out varDropShipReceiptID, out varDropShipReceiptReferenceID
                            );
                //$$$ If insert into database is sucessful
                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    ViewState["FromAuthorized"] = varFromAuthorized;
                    ViewState["DropShipReceiptTransactionNumber"] = varDropShipReceiptTransactionNumber;
                    BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Additional_Info]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                    ViewState["ConfirmationPostBack_Save"] = true;


                    Set_Operation_Button();
                }
                //$$$ If insert into database is not sucessful
                else
                {
                    //$$$ If Unique Key Violation 
                    if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                    }
                    //else if (varError_Number == BL_Common.Common.Const_Primary_Key_Violation)
                    //{
                    //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PrimaryKeyContraintFail]["Description"].ToString());
                    //}

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
            }
            catch
            {
                varError_Number = -1;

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
            objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
            int varError_Number = 0;
            DataSet Sql_MyDataSet = new DataSet();
            Sql_MyDataSet = (Session["SD_TDropShipReceipt_Dataset"] as DataSet);
            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                varError_Number = objWS_SalesDistribution.SD_TDropShipReceipt_Update(
                            (int)Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TDropshipReceipt].Rows[pvarDataSet_RowCounter]["DropshipReceiptID"],
                            (int)Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TDropshipReceipt].Rows[pvarDataSet_RowCounter]["ReferenceID"],
                             txtReceiptNumber.Text.Trim(),
                            Convert.ToDateTime(dtpReceiptDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   false, dtpReceiptDate.SelectedDate.ToString()))),
                            txtReferenceEntryNumber.Text.Trim(),
                            Convert.ToDateTime(dtpEntryDate.SelectedDate ==null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   false, dtpEntryDate.SelectedDate.ToString()))),
                            Convert.ToInt32(hdfSOID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSOID.Value),
                            Convert.ToInt32(hdfSOReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSOReferenceID.Value),
                            Convert.ToByte(cmbSupplierType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSupplierType.SelectedValue),
                            Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value),
                            txtSupplierName.Text.Trim(), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                            Convert.ToDecimal(ViewState["Amount"]),
                            txtRemark.Text.Trim(),
                            Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]), (bool)ViewState["RecordToBeDeleted"], varFromAuthorized,
                            (DataSet)Session["SD_TDropShipReceiptDetail_Dataset"],
                            (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipReceipt)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipReceipt)] as DataSet).Copy());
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
                    //else if (varError_Number == BL_Common.Common.Const_Primary_Key_Violation)
                    //{
                    //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PrimaryKeyContraintFail]["Description"].ToString());
                    //}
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
                objWS_SalesDistribution = null;
            }
            return varError_Number;
        }
        #endregion

        #region Cancel_Record

        protected void Cancel_Record()
        {
            objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
            DataSet Sql_MyDataSet = new DataSet();
            Sql_MyDataSet = (Session["SD_tdropshipsaleorder_DataSet"] as DataSet);
            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipReceipt), Convert.ToInt32(ViewState["DropShipReceiptID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled), 0, false, 0, null, null) == 0)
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

        protected void btnSaveAndAuthorize_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize, sender) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    string varDropshipReceiptTransactionNumber = "";
                    int varError_Number = 0;
                    int varDropshipReceiptID = 0;
                    int varDropshipReceiptReferenceID = 0;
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
                                varError_Number = Insert_Record(true, out varDropshipReceiptTransactionNumber, out varDropshipReceiptID, out varDropshipReceiptReferenceID);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + varDropshipReceiptTransactionNumber;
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
            objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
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
                    SearchResult = objWS_SalesDistribution.SD_TDropShipReceipt_Search(0, 0, 0, 0, txtReceiptNumber.Text.Trim(), objLogin_Information.NullDate, "", objLogin_Information.NullDate, 0, 0, 0, 0, 0, 0, "", 0, "", out Sql_MyDataSet, out  SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {
                    SearchResult = objWS_SalesDistribution.SD_TDropShipReceipt_Search(
                            Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                           0,
                           Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),

                           Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue),
                            txtReceiptNumber.Text.Trim(),
                            Convert.ToDateTime(dtpReceiptDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   false, dtpReceiptDate.SelectedDate.ToString()))),
                            txtReferenceEntryNumber.Text.Trim(),
                            Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   false, dtpEntryDate.SelectedDate.ToString()))),
                            Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value),
                            Convert.ToInt32(hdfDistributionChannelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannelID.Value),
                             Convert.ToInt32(hdfSOID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSOID.Value),
                            Convert.ToInt32(hdfSOReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSOReferenceID.Value),
                            Convert.ToByte(cmbSupplierType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSupplierType.SelectedValue),
                            Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value),
                            txtSupplierName.Text.Trim(), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                            txtRemark.Text.Trim(),
                           out Sql_MyDataSet,
                      out SQL_MyDataAdapter);
                }
                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["SD_TDropShipReceipt_Dataset"] = Sql_MyDataSet;
                    Session["SD_TDropShipReceipt_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();

                    lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TDropshipReceipt].Rows.Count.ToString()) + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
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
                objWS_SalesDistribution = null;
                Sql_MyDataSet = null;

                SQL_MyDataAdapter = null;
            }
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            //$$$ If Screen in edit mode
            if ((bool)ViewState["ScreenInEditMode"] == true)
            {

                DataSet Sql_MyDataSet = new DataSet();

                SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

                try
                {

                    SQL_MyDataAdapter = (SqlDataAdapter)Session["SD_TDropShipReceipt_DataAdapter"];

                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TDropshipReceipt].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["SD_TDropShipReceipt_Dataset"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TDropshipReceipt].Rows.Count)
                        {
                            pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                            ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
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
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString();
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
            //$$$ If Screen in insert mode
            else
            {
                Clear_Page_Control(true);
                Set_Operation_Button();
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

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            objWS_Report = new WS_DentaSoft.WS_Reports();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            ReportDocument myReportDocument = new ReportDocument();
            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_sd_TDropship_Receipt.rpt"));
            if (objWS_Report.Dropship_Receipt(Session, this, myReportDocument, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipReceipt, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(ViewState["DropShipReceiptID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["DropShipReceiptID"]), Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"])) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
                return;
            }

        }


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
                Sql_MyDataSet = (DataSet)Session["SD_TDropShipReceipt_Dataset"];


                varMoveToRecordCounter = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   false, txtRecord.Text)) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TDropshipReceipt].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   false, txtRecord.Text)) - 1;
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

        //Grid New Code

        protected void grdItemInformation_CustomAggregate(object sender, GridCustomAggregateEventArgs e)
        {
            decimal varTotalNetAmount = 0;
            if ((Session["SD_TDropShipReceiptDetail_Dataset"] as DataSet).Tables.Count > 0)
            {
                foreach (DataRow row in (Session["SD_TDropShipReceiptDetail_Dataset"] as DataSet).Tables[0].Rows)
                {
                    if (Convert.ToBoolean(row[pconst_grdItemInformation_Delete]) == false)
                    {
                        varTotalNetAmount = varTotalNetAmount + Convert.ToDecimal(row[pconst_grdItemInformation_Amount]);
                    }
                }
            }
            if (e.Column.UniqueName == pconst_grdItemInformation_Amount)
            {
                e.Result = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, varTotalNetAmount.ToString());
            }
            ViewState["Amount"] = varTotalNetAmount.ToString() == "0" ? "" : varTotalNetAmount.ToString();

        }

        protected void grdItemInformation_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdItemInformation.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdItemInformation, (Session["SD_TDropShipReceiptDetail_Dataset"] as DataSet).Tables[pconstDataSet_Table_SD_tdropshipreceiptdetail], pconst_grdItemInformation_Edit, pconst_grdItemInformation_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;

                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces,Session, false, null, grdItemInformation,
                    pconst_grdItemInformation_SerialNo,
                    pconst_grdItemInformation_DropshipReceiptUnits,
                    pconst_grdItemInformation_AdhocRate,
                    pconst_grdItemInformation_Amount,
                    pconst_grdItemInformation_NetRate,
                    pconst_grdItemInformation_Exchangerate,
                    pconst_grdItemInformation_AmountInLocal,
                    pconst_grdItemInformation_PendingUnits,
                    pconst_grdItemInformation_PONumber,
                    pconst_grdItemInformation_PurchaseUnits,
                    pconst_grdItemInformation_CreationDate,
                    pconst_grdItemInformation_ModificationDate);
            }
        }
        protected void dsCurrencyID_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsCurrencyID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency, true);
        }

        protected void grdItemInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdItemInformation.DataSource = (DataSet)Session["SD_TDropShipReceiptDetail_Dataset"];
            }
        }

        protected void grdItemInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdItemInformation, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, (item[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_DropshipReceiptUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);

                (item[pconst_grdItemInformation_Amount].Controls[0] as TextBox).Enabled = false;
                (item[pconst_grdItemInformation_NetRate].Controls[0] as TextBox).Enabled = false;
                (item[pconst_grdItemInformation_CurrencyID].Controls[0] as RadComboBox).Enabled = false;


                if (Convert.ToByte((item[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.ADHOC))
                {
                    (item[pconst_grdItemInformation_AdhocRate].Controls[0] as TextBox).ReadOnly = false;
                    (item[pconst_grdItemInformation_AdhocRate].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                }
                else
                {
                    (item[pconst_grdItemInformation_AdhocRate].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdItemInformation_AdhocRate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                }

                if (txtSONumber.Text != "")
                {
                    (item[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).Enabled = false;
                }

                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdItemInformation_DropshipReceiptUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdItemInformation_AdhocRate, BL_Common.Common.Enum_TypeOfDecimalColumns.Rate);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdItemInformation_NetRate, BL_Common.Common.Enum_TypeOfDecimalColumns.Rate);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdItemInformation_Amount, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdItemInformation_Exchangerate, BL_Common.Common.Enum_TypeOfDecimalColumns.ExchangeRate);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdItemInformation_AmountInLocal, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdItemInformation_PendingUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdItemInformation_PurchaseUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);

                (item[pconst_grdItemInformation_SerialNo].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_SerialNo].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdItemInformation_NetRate].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_NetRate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdItemInformation_Exchangerate].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_Exchangerate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdItemInformation_AmountInLocal].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_AmountInLocal].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdItemInformation_PendingUnits].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_PendingUnits].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdItemInformation_PONumber].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_PONumber].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdItemInformation_PurchaseUnits].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_PurchaseUnits].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdItemInformation_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdItemInformation_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdItemInformation_ModificationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdItemInformation_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces,Session, false, (e.Item as GridEditableItem), grdItemInformation,
                    pconst_grdItemInformation_SerialNo,
                    pconst_grdItemInformation_DropshipReceiptUnits,
                    pconst_grdItemInformation_AdhocRate,
                    pconst_grdItemInformation_Amount,
                    pconst_grdItemInformation_NetRate,
                    pconst_grdItemInformation_Exchangerate,
                    pconst_grdItemInformation_AmountInLocal,
                    pconst_grdItemInformation_PendingUnits,
                    pconst_grdItemInformation_PONumber,
                    pconst_grdItemInformation_PurchaseUnits,
                    pconst_grdItemInformation_CreationDate,
                    pconst_grdItemInformation_ModificationDate);

                if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID)
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (item[pconst_grdItemInformation_DropshipReceiptUnits].Controls[0] as TextBox), (item[pconst_grdItemInformation_Remark1].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (item[pconst_grdItemInformation_DropshipReceiptUnits].Controls[0] as TextBox), (item[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
                }
            }
            //if (e.Item is GridCommandItem)
            //{
            //    hdfFixedColumnText1.Value = pconst_grdItemInformation_ItemCode + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;

            //}

        }

        protected void grdItemInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdItemInformation_Row"] = e;
                //BL_Common.Grid_Common_Function.Set_Grid_AttributeForCalculation(BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, BL_Common.Common.Enum_Operators.Multiply, ((e.Item as GridEditableItem)[pconst_grdItemInformation_NetRate].Controls[0] as RadNumericTextBox), ((e.Item as GridEditableItem)[pconst_grdItemInformation_DropshipReceiptUnits].Controls[0] as RadNumericTextBox), null, null, ((e.Item as GridEditableItem)[pconst_grdItemInformation_Amount].Controls[0] as TextBox), null);
                BL_Common.Grid_Common_Function.Set_Grid_AttributeForCalculationOFAmount(Session, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, ((e.Item as GridEditableItem)[pconst_grdItemInformation_DropshipReceiptUnits].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdItemInformation_NetRate].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdItemInformation_Amount].Controls[0] as TextBox));
                //BL_Common.Grid_Common_Function.Set_Numeric_Fields_Attribute_For_Arabic_Conversion(Session, false, (e.Item as GridEditableItem), grdItemInformation, grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_AdhocRate].UniqueName, pconst_grdItemInformation_FreeUnits);
            }
        }

        protected void grdItemInformation_ItemCommand(object source, GridCommandEventArgs e)
        {
            //$$$ If New row or exiting row information confirmed by user
            if (hdfOrganizationUnitID.Value == "")
            {
                ajxmngr.Alert((ViewState["SD_TDropshipReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                e.Canceled = true;
                return;
            }
            if (hdfSaleOrganizationID.Value == "")
            {
                ajxmngr.Alert((ViewState["SD_TDropshipReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesOrganizationCode);
                e.Canceled = true;
                return;
            }
            if (hdfDistributionChannelID.Value == "")
            {
                ajxmngr.Alert((ViewState["SD_TDropshipReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDistributionChannelCode);
                e.Canceled = true;
                return;
            }

            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset_ItemGrid(e);
                if (e.CommandName == RadGrid.DeleteCommandName || e.CommandName == RadGrid.PerformInsertCommandName || e.CommandName == RadGrid.UpdateCommandName)
                {
                    BL_Common.Grid_Common_Function.Set_Serial_Number((Session["SD_TDropShipReceiptDetail_Dataset"] as DataSet).Tables[0], pconst_grdItemInformation_Edit, pconst_grdItemInformation_Delete, pconst_grdItemInformation_SerialNo);
                }
            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                Session["SD_TDropShipReceiptDetail_Dataset"] = null;
                Session["SD_TDropShipReceiptDetail_Dataset"] = (Session["SD_TDropShipReceiptDetail_Dataset_Original"] as DataSet).Copy();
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
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdItemInformation, true) == false)
                    {
                        e.Canceled = true;
                    }
                }
            }
        }

        private void Display_Message_For_Compulsary_Column_ItemGrid(string varColumnUniqueName, int varItemIndex)
        {
            try
            {

                if (varColumnUniqueName == pconst_grdItemInformation_DropshipReceiptUnits)
                {
                    ajxmngr.Alert((ViewState["SD_TDropshipReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_DropshipReceiptUnits, false);
                }
                if (varColumnUniqueName == pconst_grdItemInformation_NetRate)
                {
                    ajxmngr.Alert((ViewState["SD_TDropshipReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_NetRate, false);
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                throw ex;
            }
        }

        //Grid New Code
        private void Update_Single_Row_In_Dataset_ItemGrid(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["SD_TDropShipReceiptDetail_Dataset"];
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
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                DataSet_Row[pconst_grdItemInformation_Delete] = false;
                                DataSet_Row[pconst_grdItemInformation_DropshipReceiptDetailID] = 0;
                                DataSet_Row[pconst_grdItemInformation_SerialNo] = grdItemInformation.Items.Count + 1;
                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                                Session["SD_TDropShipReceiptDetail_Dataset"] = SQL_MyDataSet_Detail_Information;
                                grdItemInformation.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdItemInformation_Edit] = true;
                                Session["SD_TDropShipReceiptDetail_Dataset"] = SQL_MyDataSet_Detail_Information;
                            }
                        }
                    }
                }
                else
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["SD_TDropShipReceiptDetail_Dataset"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdItemInformation_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdItemInformation_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdItemInformation_Delete].ToString()));
                    Session["SD_TDropShipReceiptDetail_Dataset"] = SQL_MyDataSet_Detail_Information;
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

        protected void dsItemNature_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsItemNature, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_Itemtype);
        }

        protected void txtRecord_Top_TextChanged(object sender, EventArgs e)
        {
            txtRecord.Text = txtRecord_Top.Text;

        }

        protected void txtRecord_TextChanged(object sender, EventArgs e)
        {
            txtRecord_Top.Text = txtRecord.Text;

        }

        protected void imgbtnOUCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
        }

        protected void imgbtnSalesOrganization_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSalesOrganizationCode_TextChanged(sender, e);
        }

        protected void imgbtnDistributionChannel_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDistributionChannelCode_TextChanged(sender, e);
        }

        protected void imgbtnReceiptNumber_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtReceiptNumber_TextChanged(sender, e);
        }

        protected void imgbtnSONumber_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSONumber_TextChanged(sender, e);
        }

        protected void imgSupplierCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSupplierCode_TextChanged(sender, e);
        }
        protected void imgbtnSupplierName_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSupplierName_TextChanged(sender, e);
        }
        protected void txtSONumber_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0 && Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value) != 0)
            {
                if ((Convert.ToBoolean(ViewState["ProperReference_GetDetail"]) == true) && grdItemInformation.Items.Count > 0 || grdItemInformation.MasterTableView.IsItemInserted == true)
                {
                    BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                    ViewState["ConfirmationPostBack_RefDocNo"] = true;
                    return;
                }
                else
                {
                    ViewState["ProperReference_GetDetail"] = false;
                    DataRow My_DataRow;
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder, txtSONumber.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSONumber.ID, out My_DataRow, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value), Convert.ToInt32(hdfDistributionChannelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannelID.Value), 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, 0, "", txtSONumber.Text.Trim(), BL_Common.Common.Enum_SituationID.None);
                    ViewState["ImageButtonClicked"] = false;
                    txtSONumber.Text = My_DataRow["TransactionNumber"].ToString();
                    hdfSOID.Value = My_DataRow["ID"].ToString();
                    hdfSOReferenceID.Value = My_DataRow["ReferenceID"].ToString();
                    if ((My_DataRow["TransactionDate"]).ToString() == "" || Convert.ToDateTime(My_DataRow["TransactionDate"]) == objLogin_Information.NullDate)
                    {
                        txtRefDocDate.Text = "";
                    }
                    else
                    {
                        txtRefDocDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, Convert.ToDateTime(My_DataRow["TransactionDate"]).ToShortDateString());
                    }
                    ViewState["RefDocNo"] = txtSONumber.Text;
                    ViewState["ConfirmationPostBack_RefDocNo"] = false;
                    if (My_DataRow["TransactionNumber"].ToString() != "")
                    {
                        ViewState["DSODetail"] = "";
                        ViewState["DSODetail"] = ViewState["DSODetail"] + "," + hdfSOID.Value;
                        ViewState["DSODetail"] = ViewState["DSODetail"] + "," + hdfSOReferenceID.Value;
                        ViewState["DSODetail"] = ViewState["DSODetail"] + "," + txtSONumber.Text;
                        ViewState["DSODetail"] = ViewState["DSODetail"] + "," + txtRefDocDate.Text;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSupplierType);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSONumber);
                    }
                }
            }
            else
            {
                if (hdfOrganizationUnitID.Value == "")
                {
                    ajxmngr.Alert((ViewState["SD_TDropshipReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                else if (hdfSaleOrganizationID.Value == "")
                {
                    ajxmngr.Alert((ViewState["SD_TDropshipReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesOrganizationCode);
                }
                else if (hdfDistributionChannelID.Value == "")
                {
                    ajxmngr.Alert((ViewState["SD_TDropshipReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDistributionChannelCode);
                }
            }
        }

        protected void txtSupplierCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (((sender as Control).ID != btnrdwinClose.ID && (sender as Control).ID != imgSupplierCode.ID) && (grdItemInformation.Items.Count > 0 || grdItemInformation.MasterTableView.IsItemInserted == true))
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_Supplier"] = true;
                return;
            }
            else
            {
                if (txtOrganizationUnitCode.Text != "")
                {
                    DataRow My_DataRow;
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtSupplierCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSupplierCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), txtSupplierCode.Text, true, true, 0, 0, 0, 0, BL_Common.Common.Enum_SituationID.None);
                    hdfSupplierID.Value = My_DataRow["ID"].ToString();
                    txtSupplierCode.Text = My_DataRow["Code"].ToString();
                    txtSupplier.Text = My_DataRow["Description"].ToString();
                    ViewState["SupplierCode"] = txtSupplierCode.Text;
                    ViewState["ImageButtonClicked"] = false;
                    if (My_DataRow["Code"].ToString() != "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                    }
                }

                else
                {
                    ajxmngr.Alert((ViewState["SD_TDropshipReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
            }
        }

        protected void txtSupplierName_TextChanged(object sender, EventArgs e)
        {
            if (((sender as Control).ID != btnrdwinClose.ID && (sender as Control).ID != imgSupplierCode.ID) && (grdItemInformation.Items.Count > 0 || grdItemInformation.MasterTableView.IsItemInserted == true))
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_SupplierName"] = true;
                return;
            }
            else
            {
                if (hdfOrganizationUnitID.Value != "")
                {
                    DataRow My_DataRow;
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtSupplierName.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSupplierName.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), txtSupplierName.Text.Trim(), true, true, 0, 0, 0, 0, BL_Common.Common.Enum_SituationID.Two);
                    txtSupplierName.Text = My_DataRow["SupplierName"].ToString();
                    //Set_Focus_To_Next_Control(txtSupplierName);
                    ViewState["SupplierName"] = txtSupplierName.Text.ToString();
                    ViewState["ImageButtonClicked"] = false;

                    if (txtSupplierName.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierName);
                    }
                    else
                    {
                        Set_Focus_To_Next_Control(txtSupplierName);
                    }
                }
                else
                {
                    txtSupplierName.Text = "";
                    ajxmngr.Alert((ViewState["SD_TDropshipReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
            }
        }
        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (grdItemInformation.Items.Count != 0)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_OU"] = true;
                return;
            }

            DataRow My_DataRow;
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtOrganizationUnitCode.Text.Trim());
            hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            txtOrganizationUnit.Text = My_DataRow["Description"].ToString();
            hdfOUCalendarStartingDate.Value = My_DataRow["OUCalendarStartingDate"].ToString();

            ViewState["ImageButtonClicked"] = false;

            if (hdfOrganizationUnitID.Value != "")
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipReceipt, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                }
                else
                {
                    txtNumberingSystem.Text = "";
                }

            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                cmbNumberingSystem.Items.Clear();
                cmbNumberingSystem.SelectedValue = "";
                txtNumberingSystem.Text = "";
                hdfSaleOrganizationID.Value = "";
                txtSalesOrganizationCode.Text = "";
                txtSalesOrganization.Text = "";

            }
            if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, txtSalesOrganizationCode.Text.Trim(), false, true, txtSalesOrganizationCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, "", false, true, BL_Common.Common.Enum_SituationID.None);
                hdfSaleOrganizationID.Value = My_DataRow["ID"].ToString();
                txtSalesOrganizationCode.Text = My_DataRow["Code"].ToString();
                txtSalesOrganization.Text = My_DataRow["Description"].ToString();
                hdfDistributionChannelID.Value = My_DataRow["DistributionChannelID"].ToString();
                txtDistributionChannelCode.Text = My_DataRow["DistributionChannelCode"].ToString();
                txtDistributionChannel.Text = My_DataRow["DistributionChannel"].ToString();
            }
            else
            {
                cmbNumberingSystem.Items.Clear();
                txtNumberingSystem.Text = "";
                ViewState["AutomaticNumberingSystem"] = false;
                lblReceiptNumber.Font.Bold = true;
                lblReceiptNumber.Font.Italic = true;
                rqfvReceiptNumber.Enabled = true;

                hdfSaleOrganizationID.Value = "";
                txtSalesOrganizationCode.Text = "";
                txtSalesOrganization.Text = "";

                hdfDistributionChannelID.Value = "";
                txtDistributionChannelCode.Text = "";
                txtDistributionChannel.Text = "";
            }
            Set_Numbering_System_ViewState();
            if (Convert.ToInt32(hdfSOID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSOID.Value) != 0)
            {
                hdfSOID.Value = "";
                hdfSOReferenceID.Value = "";
                txtSONumber.Text = "";
                txtRefDocDate.Text = "";
                BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtSONumber.ID, (sender as Control).ID, true);
            }
            ViewState["Remember_OU"] = txtOrganizationUnitCode.Text;
            ViewState["Remember_SO"] = txtSalesOrganizationCode.Text;
            ViewState["Remember_DC"] = txtDistributionChannelCode.Text;
        }

        protected void txtSalesOrganizationCode_TextChanged(object sender, EventArgs e)
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (grdItemInformation.Items.Count != 0)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_SO"] = true;
                return;
            }
            if (hdfOrganizationUnitID.Value != "")
            {
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, txtSalesOrganizationCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSalesOrganizationCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, txtSalesOrganizationCode.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);
                hdfSaleOrganizationID.Value = My_DataRow["ID"].ToString();
                txtSalesOrganizationCode.Text = My_DataRow["Code"].ToString();
                txtSalesOrganization.Text = My_DataRow["Description"].ToString();
                hdfDistributionChannelID.Value = My_DataRow["DistributionChannelID"].ToString();
                txtDistributionChannelCode.Text = My_DataRow["DistributionChannelCode"].ToString();
                txtDistributionChannel.Text = My_DataRow["DistributionChannel"].ToString();
                ViewState["ImageButtonClicked"] = false;
                ViewState["Remember_SO"] = txtSalesOrganizationCode.Text;
                ViewState["Remember_DC"] = txtDistributionChannelCode.Text;
                Set_Focus_To_Next_Control(txtSalesOrganizationCode);
            }
            else
            {
                txtSalesOrganizationCode.Text = "";
                ajxmngr.Alert((ViewState["SD_TDropshipReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }


        }

        protected void txtDistributionChannelCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (grdItemInformation.Items.Count != 0)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_DC"] = true;
                return;
            }
            if (hdfSaleOrganizationID.Value != "")
            {
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MDistributionChannel, txtDistributionChannelCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDistributionChannelCode.ID, out My_DataRow, txtDistributionChannelCode.Text.Trim(), 0, Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value), BL_Common.Common.Enum_SituationID.None);
                hdfDistributionChannelID.Value = My_DataRow["ID"].ToString();
                txtDistributionChannelCode.Text = My_DataRow["Code"].ToString();
                txtDistributionChannel.Text = My_DataRow["Description"].ToString();
                ViewState["ImageButtonClicked"] = false;
                ViewState["Remember_DC"] = txtDistributionChannelCode.Text;
                Set_Focus_To_Next_Control(txtDistributionChannelCode);
            }
            else
            {
                //txtSalepersonCode.Text = "";
                ajxmngr.Alert((ViewState["SD_TDropshipReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesOrganizationCode);
            }

        }

        private void SetSupplierTypeControls(bool varDesableAll)
        {
            if (varDesableAll == false)
            {
                if (cmbSupplierType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType && cmbSupplierType.SelectedValue != "")
                {
                    if (Convert.ToByte(cmbSupplierType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
                    {
                        txtSupplierName.ReadOnly = false;
                        imgbtnSupplierName.Enabled = true;
                        imgSupplierCode.Enabled = false;
                        txtSupplierCode.Text = "";
                        txtSupplier.Text = "";
                        hdfSupplierID.Value = "";
                        txtSupplierCode.ReadOnly = true;
                        rqfvSupplierCode.Enabled = false;
                        lblSupplier.Font.Bold = false;
                        lblSupplierName.Font.Bold = true;
                        rqfvSupplierCode_GetDetail.Enabled = false;
                        rqfvSupplierName.Enabled = true;
                        rqfvSupplierName_GetDetail.Enabled = true;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierName);
                        //Set_MultiLanguage_Attribute(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent_Functions.SundryReceipt_Supplier));
                    }
                    else
                    {
                        txtSupplierName.ReadOnly = true;
                        imgSupplierCode.Enabled = true;
                        imgbtnSupplierName.Enabled = false;
                        txtSupplierName.Text = "";
                        txtSupplierCode.ReadOnly = false;
                        rqfvSupplierCode.Enabled = true;
                        lblSupplier.Font.Bold = true;
                        lblSupplierName.Font.Bold = false;
                        rqfvSupplierCode_GetDetail.Enabled = true;
                        rqfvSupplierName.Enabled = false;
                        rqfvSupplierName_GetDetail.Enabled = false;
                        BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtSupplierCode, txtSupplierCode.ID, imgSupplierCode.ID, "", 0, "");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);

                    }
                }
                else
                {
                    txtSupplierName.ReadOnly = true;
                    imgSupplierCode.Enabled = false;
                    imgbtnSupplierName.Enabled = false;
                    txtSupplierName.Text = "";
                    txtSupplierCode.Text = "";
                    txtSupplier.Text = "";
                    hdfSupplierID.Value = "";
                    txtSupplierCode.ReadOnly = true;
                    rqfvSupplierType_GetDetail.Enabled = true;
                    rqfvSupplierCode.Enabled = false;
                    rqfvSupplierCode_GetDetail.Enabled = false;
                    rqfvSupplierName.Enabled = false;
                    rqfvSupplierName_GetDetail.Enabled = false;


                }
            }
            else
            {
                txtSupplierName.ReadOnly = true;
                imgSupplierCode.Enabled = false;
                txtSupplierCode.ReadOnly = true;

            }

        }

        protected void txtReceiptNumber_TextChanged(object sender, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["ImageButtonClicked"]) == true)
            {
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipReceipt, txtReceiptNumber.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtReceiptNumber.ID, out My_DataRow);
                ViewState["ImageButtonClicked"] = false;
                if (My_DataRow["Transactionnumber"].ToString() != "")
                {
                    txtReceiptNumber.Text = My_DataRow["Transactionnumber"].ToString();
                    ViewState["Search_From_TextChange"] = true;
                    btnSearch_Click(sender, e);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceiptNumber);
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReceiptDate);
            }
        }

        protected void cmbSupplierType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Convert.ToByte(cmbSupplierType.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time && (grdItemInformation.Items.Count > 0 || grdItemInformation.MasterTableView.IsItemInserted == true))
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_SupplierType"] = true;
                return;
            }
            else
            {
                ViewState["SupplierType"] = cmbSupplierType.SelectedValue;
                SetSupplierTypeControls(false);
            }

        }
        protected void cmbCurrency_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            ViewState["ProperRefAccordingToCurrency"] = false;
            if (grdItemInformation.Items.Count > 0)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_CurrencyChanged"] = true;
                return;
            }

        }

        //protected void Set_MultiLanguage_Attribute(short varSoftwareSubComponentFunctions)
        //{
        //    btnLanguage_Top.Attributes.Remove("onclick");
        //    btnLanguage_Top.Attributes.Remove("onclick");
        //    btnLanguage_Top.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipReceipt) + ",'" + ViewState["DropShipReceiptID"].ToString() + "','" + ViewState["ReferenceID"] + "',0,true," + varSoftwareSubComponentFunctions + ")");
        //    btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipReceipt) + ",'" + ViewState["DropShipReceiptID"].ToString() + "','" + ViewState["ReferenceID"] + "',0,true," + varSoftwareSubComponentFunctions + ")");
        //}

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            byte varSituationID = (byte)BL_Common.Common.Enum_SituationID.None;
            if (cmbSupplierType.SelectedValue != "" && cmbSupplierType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType && Convert.ToByte(cmbSupplierType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
            {
                varSituationID = (byte)BL_Common.Common.Enum_SituationID.One;
            }

            ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipReceipt) + ",'" + ViewState["DropShipReceiptID"].ToString() + "','" + ViewState["ReferenceID"] + "',0,true," + varSituationID + ")", true);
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

        protected void cmbNumberingSystem_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
            Set_Numbering_System_ViewState();
        }

        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            ViewState["DocumentCurrencyID"] = Convert.ToByte(cmbCurrency.SelectedValue);
            if (hdfOrganizationUnitID.Value == "")
            {
                ajxmngr.Alert((ViewState["SD_TDropshipReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
            else if (hdfSaleOrganizationID.Value == "")
            {
                ajxmngr.Alert((ViewState["SD_TDropshipReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSONumber);
            }
            else if (hdfDistributionChannelID.Value == "")
            {
                ajxmngr.Alert((ViewState["SD_TDropshipReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSONumber);
            }
            else if (hdfSOID.Value == "")
            {
                ajxmngr.Alert((ViewState["SD_TDropshipReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSONumber);
            }

            //if (cmbSupplierType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType && cmbSupplierType.SelectedValue != "")
            //{
            //    if (Convert.ToByte(cmbSupplierType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
            //    {
            //        ajxmngr.Alert((ViewState["SD_TDropshipReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierName);
            //    }
            //    else
            //    {
            //        ajxmngr.Alert((ViewState["SD_TDropshipReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
            //    }
            //}
            else
            {
                ViewState["ProperReference_GetDetail"] = true;
                Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, objLogin_Information.LoginReferenceID, Convert.ToInt32(hdfSOID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSOID.Value), Convert.ToInt32(hdfSOReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSOReferenceID.Value), Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), txtSupplierName.Text.Trim(), false, Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), Convert.ToByte(BL_Common.Common.Enum_SituationID.One));
            }
        }

        #region Search_For_NumberingSystem
        protected void Search_For_NumberingSystem()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipReceipt, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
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

                        if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                        {
                            Search_For_NumberingSystem();
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                        }
                        if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipReceipt), (ViewState["SD_TDropshipReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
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
                                txtReceiptNumber.Text = ViewState["DropShipReceiptTransactionNumber"].ToString();
                                ViewState["Search_From_TextChange"] = true;
                                btnSearch_Click(sender, e);
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["DropShipReceiptTransactionNumber"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["DropShipReceiptTransactionNumber"];
                                }
                            }
                            else
                            {
                                Clear_Page_Control(true);
                                Set_Operation_Button();
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["DropShipReceiptTransactionNumber"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["DropShipReceiptTransactionNumber"];
                                }
                            }
                            ViewState["DropShipReceiptTransactionNumber"] = "";
                            ViewState["ConfirmationPostBack_Save"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_OU"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                Set_Grid_Value_From_DataSet(0, 0, 0, 0, 0, 0, "", true, 0, 0);
                                txtOrganizationUnitCode_TextChanged(sender, e);
                            }
                            else
                            {
                                txtOrganizationUnitCode.Text = ViewState["Remember_OU"].ToString();
                            }
                            ViewState["ConfirmationPostBack_OU"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtOrganizationUnitCode.ID.ToString(), false);
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_SO"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                Set_Grid_Value_From_DataSet(0, 0, 0, 0, 0, 0, "", true, 0, 0);
                                txtSalesOrganizationCode_TextChanged(sender, e);
                            }
                            else
                            {
                                txtSalesOrganizationCode.Text = ViewState["Remember_SO"].ToString();
                            }
                            ViewState["ConfirmationPostBack_SO"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtSalesOrganizationCode.ID.ToString(), false);
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_DC"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                Set_Grid_Value_From_DataSet(0, 0, 0, 0, 0, 0, "", true, 0, 0);
                                txtDistributionChannelCode_TextChanged(sender, e);
                            }
                            else
                            {
                                txtDistributionChannelCode.Text = ViewState["Remember_DC"].ToString();
                            }
                            ViewState["ConfirmationPostBack_DC"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtDistributionChannelCode.ID.ToString(), false);
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_RefDocNo"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtSONumber.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                ViewState["ProperReference_GetDetail"] = false;
                                if ((bool)ViewState["ScreenInEditMode"] == true)
                                {
                                    ViewState["RecordToBeDeleted"] = true;
                                }
                                //DataRow My_DataRow; DataSet My_DataSet = new DataSet();
                                //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder, txtSONumber.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSONumber.ID, out My_DataRow, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value), Convert.ToInt32(hdfDistributionChannelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannelID.Value), 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtSONumber.Text.Trim(), BL_Common.Common.Enum_SituationID.None);
                                //hdfSOID.Value = My_DataRow["ID"].ToString();
                                //hdfSOReferenceID.Value = My_DataRow["ReferenceID"].ToString();
                                //txtSONumber.Text = My_DataRow["TransactionNumber"].ToString();
                                //if (My_DataRow["TransactionDate"].ToString() != "")
                                //{
                                //    dtpRefDocDate.Text = Convert.ToDateTime(My_DataRow["TransactionDate"].ToString());
                                //}
                                //else
                                //{
                                //    dtpRefDocDate.Text = "";
                                //}

                                //ViewState["RefDocNo"] = txtSONumber.Text;

                                txtSONumber.Text = "";
                                txtRefDocDate.Text = "";
                                hdfSOID.Value = "";
                                hdfSOReferenceID.Value = "";
                                ViewState["ConfirmationPostBack_RefDocNo"] = false;
                            }
                            else
                            {
                                txtSONumber.Text = ViewState["RefDocNo"].ToString();
                            }

                            if (txtSONumber.Text == "")
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSONumber);
                            }
                            else
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                            }

                            ViewState["ConfirmationPostBack_RefDocNo"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_CurrencyChanged"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnGetDetail.ID, false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbCurrency.ID, false);

                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                ViewState["ProperRefAccordingToCurrency"] = false;
                                Set_Grid_Value_From_DataSet(0, 0, objLogin_Information.LoginReferenceID, 0, 0, 0, "", true, Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), (byte)BL_Common.Common.Enum_SituationID.None);
                                hdfSOID.Value = "";
                                hdfSOReferenceID.Value = "";
                                txtSONumber.Text = "";
                                hdfSupplierID.Value = "";
                                txtSupplierCode.Text = "";
                                txtSupplier.Text = "";
                                txtSupplierName.Text = "";
                                txtRefDocDate.Text = "";
                            }
                            else
                            {
                                //Set_Grid_Value_From_DataSet(0, 0, objLogin_Information.LoginReferenceID, 0, 0, 0, "", false, Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), (byte)BL_Common.Common.Enum_SituationID.One);
                                cmbCurrency.SelectedValue = ViewState["DocumentCurrencyID"].ToString();

                            }
                            ViewState["ConfirmationPostBack_CurrencyChanged"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_SupplierType"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbSupplierType.ID, false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdItemInformation.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                Set_Grid_Value_From_DataSet(0, 0, 0, 0, 0, 0, "", true, 0, 0);
                                SetSupplierTypeControls(false);

                            }
                            else
                            {
                                cmbSupplierType.SelectedValue = ViewState["SupplierType"].ToString();
                            }
                            Set_Focus_To_Next_Control(cmbSupplierType);
                            ViewState["ConfirmationPostBack_SupplierType"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Supplier"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtSupplierCode.ID, false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdItemInformation.ID, false);

                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                Set_Grid_Value_From_DataSet(0, 0, 0, 0, 0, 0, "", true, 0, 0);
                                txtSupplierCode_TextChanged(sender, e);
                            }
                            else
                            {
                                txtSupplierCode.Text = ViewState["SupplierCode"].ToString();

                            }
                            ViewState["ConfirmationPostBack_Supplier"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtSupplierCode.ID.ToString(), false);
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_SupplierName"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtSupplierName.ID, false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdItemInformation.ID, false);

                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                Set_Grid_Value_From_DataSet(0, 0, 0, 0, 0, 0, "", true, 0, 0);
                                txtSupplierName_TextChanged(sender, e);
                            }
                            else
                            {
                                txtSupplierCode.Text = ViewState["SupplierName"].ToString();

                            }
                            ViewState["ConfirmationPostBack_SupplierName"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtSupplierCode.ID.ToString(), false);
                        }

                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipReceipt);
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

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser:
                                    {
                                        if (varSearchComponent[2].ToString() == txtOrganizationUnitCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfOrganizationUnitID);
                                            varControlArrayList.Add(txtOrganizationUnitCode);
                                            varControlArrayList.Add(txtOrganizationUnit);
                                            varControlArrayList.Add(hdfOUCalendarStartingDate);
                                            //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                                            {
                                                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipReceipt, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                                                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                {
                                                    txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                                                }
                                                else
                                                {
                                                    txtNumberingSystem.Text = "";
                                                }

                                                DataRow My_DataRow;
                                                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, txtSalesOrganizationCode.Text.Trim(), false, true, txtSalesOrganizationCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, "", false, true, BL_Common.Common.Enum_SituationID.None);
                                                hdfSaleOrganizationID.Value = My_DataRow["ID"].ToString();
                                                txtSalesOrganizationCode.Text = My_DataRow["Code"].ToString();
                                                txtSalesOrganization.Text = My_DataRow["Description"].ToString();
                                                hdfDistributionChannelID.Value = My_DataRow["DistributionChannelID"].ToString();
                                                txtDistributionChannelCode.Text = My_DataRow["DistributionChannelCode"].ToString();
                                                txtDistributionChannel.Text = My_DataRow["DistributionChannel"].ToString();
                                            }
                                            else
                                            {
                                                hdfSaleOrganizationID.Value = "";
                                                txtSalesOrganizationCode.Text = "";
                                                txtSalesOrganization.Text = "";
                                                hdfDistributionChannelID.Value = "";
                                                txtDistributionChannelCode.Text = "";
                                                txtDistributionChannel.Text = "";
                                            }
                                            Set_Numbering_System_ViewState();
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization:
                                    {
                                        if (varSearchComponent[2].ToString() == txtSalesOrganizationCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfSaleOrganizationID);
                                            varControlArrayList.Add(txtSalesOrganizationCode);
                                            varControlArrayList.Add(txtSalesOrganization);
                                            varControlArrayList.Add(hdfDistributionChannelID);
                                            varControlArrayList.Add(txtDistributionChannelCode);
                                            varControlArrayList.Add(txtDistributionChannel);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_6, varSearchComponent.Length);

                                            Set_Focus_To_Next_Control(txtSalesOrganizationCode);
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

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier:
                                    {
                                        if (varSearchComponent[2].ToString() == txtSupplierCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfSupplierID);
                                            varControlArrayList.Add(txtSupplierCode);
                                            varControlArrayList.Add(txtSupplier);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                            if (txtSupplierCode.Text != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                                            }
                                            ViewState["SupplierCode"] = txtSupplierCode.Text;
                                        }
                                        if (varSearchComponent[2].ToString() == txtSupplierName.ID.ToString())
                                        {
                                            varControlArrayList.Add(txtSupplierName);

                                            ViewState["SupplierName"] = txtSupplierName.Text;

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.None);

                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipReceipt:
                                    {
                                        if (varSearchComponent[2].ToString() == txtReceiptNumber.ID.ToString())
                                        {
                                            varControlArrayList.Add(txtReceiptNumber);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (txtReceiptNumber.Text != "")
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                btnSearch_Click(sender, e);
                                            }
                                            else
                                            {
                                                Set_Focus_To_Next_Control(txtReceiptNumber);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder:
                                    {
                                        if (varSearchComponent[2].ToString() == txtSONumber.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfSOID);
                                            varControlArrayList.Add(hdfSOReferenceID);
                                            varControlArrayList.Add(txtSONumber);
                                            varControlArrayList.Add(txtRefDocDate);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            
                                            txtRefDocDate.Text = txtRefDocDate.Text == "" ? "" : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, txtRefDocDate.Text);
                                            
                                            ViewState["ProperReference_GetDetail"] = false;
                                            ViewState["RefDocNo"] = txtSONumber.Text;
                                            Set_Focus_To_Next_Control(txtSONumber);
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
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {

        }
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }


        //protected void calReceiptDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceReceiptDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, calReceiptDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(txtReceiptDate);
        //}

        //protected void calEntryDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceEntryDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, calEntryDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(txtEntryDate);
        //}

        //protected void ValidateSelectedDate_TextChanged(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        System.DateTime varSelectedDate;
        //        if (System.DateTime.TryParse(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   false, (sender as TextBox).Text), out varSelectedDate) == false)
        //        {
        //            (sender as TextBox).Text = "";
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
        //        }
        //        else
        //        {
        //            (sender as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, Convert.ToDateTime(varSelectedDate).ToShortDateString());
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

        //private void Set_Calendar_Property(object sender, DateTime varDate)
        //{
        //    if ((sender as TextBox).ID == txtReceiptDate.ID)
        //    {
        //        calReceiptDate.VisibleDate = varDate;
        //        calReceiptDate.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == txtEntryDate.ID)
        //    {
        //        calEntryDate.VisibleDate = varDate;
        //        calEntryDate.SelectedDate = varDate;
        //    }
        //}




    }
}
