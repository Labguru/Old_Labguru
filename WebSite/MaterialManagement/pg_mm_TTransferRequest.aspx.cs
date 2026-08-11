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
using System.IO;
namespace DentaSoft.MaterialManagement
{
    public partial class pg_mm_TTransforRequest : System.Web.UI.Page
    {
        //*** Replace MM_TTransferRequest_OrganizationUnit With the your table name
        //*** Replace WS_MaterialManagement With Your Module Name 
        //*** Add Form related Message In Table.

        #region Varibles_Declaration

        const byte pconstDataSet_Table_MM_TTransferRequest = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_MaterialManagement objWS_MaterialManagement;
        WS_DentaSoft.WS_Common objWS_Common;
        WS_DentaSoft.WS_Admin objWS_Admin;
        WS_DentaSoft.WS_Reports objWS_Report;
        int pvarDataSet_RowCounter;

        const string pconst_grdItemInformation_Edit = "Edit";
        const string pconst_grdItemInformation_Delete = "Delete";
        const string pconst_grdItemInformation_TransferRequestDetailID = "StockTransferRequestDetailID";
        const string pconst_grdItemInformation_ReferenceID = "ReferenceID";
        const string pconst_grdItemInformation_TransferRequestID = "StockTransferRequestID";
        const string pconst_grdItemInformation_RefDocDetailID = "RefDocDetailID";
        const string pconst_grdItemInformation_RefDocReferenceID = "RefDocReferenceID";
        const string pconst_grdItemInformation_ItemNatureID = "ItemNatureID#";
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
        const string pconst_grdItemInformation_StockTypeID = "StockTypeID#";
        const string pconst_grdItemInformation_StockType = "StockType";
        const string pconst_grdItemInformation_StockSubTypeID = "StockSubTypeID#";
        const string pconst_grdItemInformation_StockSubType = "StockSubType";
        const string pconst_grdItemInformation_StockStatusID = "StockStatusID#";
        const string pconst_grdItemInformation_StockStatus = "StockStatus";
        const string pconst_grdItemInformation_RequestedQuantity = "RequestedUnits#";
        const string pconst_grdItemInformation_StandardCost = "Cost";
        const string pconst_grdItemInformation_RequiredDate = "RequiredDate";
        const string pconst_grdItemInformation_SerialNo = "SerialNo";
        const string pconst_grdItemInformation_Remark = "Remark";
        const string pconst_grdItemInformation_Remark1 = "Remark1";
        const string pconst_grdItemInformation_Createdby = "Createdby";
        const string pconst_grdItemInformation_CreationDate = "CreationDate";
        const string pconst_grdItemInformation_ModifyBy = "ModifyBy";
        const string pconst_grdItemInformation_ModificationDate = "ModificationDate";
        const string pconst_grdItemInformation_ClosingStock = "ClosingStock";

        const int pconst_grdItemInformation_ColIndex_Edit = 0;
        const int pconst_grdItemInformation_ColIndex_Delete = 1;
        const int pconst_grdItemInformation_ColIndex_SerialNo = 2;
        const int pconst_grdItemInformation_ColIndex_TransferRequestDetailID = 3;
        const int pconst_grdItemInformation_ColIndex_ReferenceID = 4;
        const int pconst_grdItemInformation_ColIndex_TransferRequestID = 5;
        const int pconst_grdItemInformation_ColIndex_RefDocDetailID = 6;
        const int pconst_grdItemInformation_ColIndex_RefDocReferenceID = 7;
        const int pconst_grdItemInformation_ColIndex_ItemNatureID = 8;
        const int pconst_grdItemInformation_ColIndex_ItemNature = 9;
        const int pconst_grdItemInformation_ColIndex_ItemID = 10;
        const int pconst_grdItemInformation_ColIndex_ItemCode = 11;
        const int pconst_grdItemInformation_ColIndex_Item = 12;
        const int pconst_grdItemInformation_ColIndex_Item1 = 13;
        const int pconst_grdItemInformation_ColIndex_UOMID = 14;
        const int pconst_grdItemInformation_ColIndex_UOMCode = 15;
        const int pconst_grdItemInformation_ColIndex_UOM = 16;
        const int pconst_grdItemInformation_ColIndex_DecimalAllowed = 17;
        const int pconst_grdItemInformation_ColIndex_ClassManagementID = 18;
        const int pconst_grdItemInformation_ColIndex_ItemAttribute = 19;
        const int pconst_grdItemInformation_ColIndex_StockTypeID = 20;
        const int pconst_grdItemInformation_ColIndex_StockType = 21;
        const int pconst_grdItemInformation_ColIndex_StockSubTypeID = 22;
        const int pconst_grdItemInformation_ColIndex_StockSubType = 23;
        const int pconst_grdItemInformation_ColIndex_StockStatusID = 24;
        const int pconst_grdItemInformation_ColIndex_StockStatus = 25;
        const int pconst_grdItemInformation_ColIndex_RequestedQuantity = 26;
        const int pconst_grdItemInformation_ColIndex_ClosingStock = 27;
        const int pconst_grdItemInformation_ColIndex_StandardCost = 28;
        const int pconst_grdItemInformation_ColIndex_RequiredDate = 29;
        const int pconst_grdItemInformation_ColIndex_Remark = 30;
        const int pconst_grdItemInformation_ColIndex_Remark1 = 31;
        const int pconst_grdItemInformation_ColIndex_Createdby = 32;
        const int pconst_grdItemInformation_ColIndex_CreationDate = 33;
        const int pconst_grdItemInformation_ColIndex_ModifyBy = 34;
        const int pconst_grdItemInformation_ColIndex_ModificationDate = 35;


        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                rqfvCompanyCode.ErrorMessage = (ViewState["MM_TTransferRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                rqfvNumberingType.ErrorMessage = (ViewState["MM_TTransferRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvTransactionnumber.ErrorMessage = (ViewState["MM_TTransferRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvTransactiondate.ErrorMessage = (ViewState["MM_TTransferRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvEntryDate.ErrorMessage = (ViewState["MM_TTransferRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvReasonType.ErrorMessage = (ViewState["MM_TTransferRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString();
                rqfvStatusID.ErrorMessage = (ViewState["MM_TTransferRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString();
                rqfvReceivingOUCode.ErrorMessage = (ViewState["MM_TTransferRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                //  rqfvRefDocNumber.ErrorMessage = (ViewState["MM_TTransferRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyFive]["Description"].ToString();
                //  rqfvRefDocNumber_GetDetail.ErrorMessage = (ViewState["MM_TTransferRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyFive]["Description"].ToString();
                // rqfvRefDocType_GetDetail.ErrorMessage = (ViewState["MM_TTransferRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyFour]["Description"].ToString();
                rqfvShippingOUCode.ErrorMessage = (ViewState["MM_TTransferRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortySeven]["Description"].ToString();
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

            if (sender == txtCompanyCode)
            {
                if (txtCompanyCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                }
                else
                {
                    Set_Focus_To_Next_Control(cmbNumberingType);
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
                //else if (txtTransactionDate.Text == "")
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionDate);
                //}
                else if (dtpTransactionDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpTransactionDate);
                }
                else
                {
                    Set_Focus_To_Next_Control(cmbStatus);
                }
            }
            //else if (sender == txtTransactionDate)
            //{
            //    if (txtTransactionDate.Text == "")
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionDate);
            //    }
            //    else
            //    {
            //        Set_Focus_To_Next_Control(cmbStatus);
            //    }
            //}
            else if (sender == dtpTransactionDate)
            {
                if (dtpTransactionDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpTransactionDate);
                }
                else
                {
                    Set_Focus_To_Next_Control(cmbStatus);
                }
            }
            else if (sender == cmbStatus)
            {
                if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbStatus.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if ((cmbStatus.SelectedValue == Convert.ToString(Convert.ToUInt16(BL_Common.Common.Enum_Common_Status.ShortClose))))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReasonTypeCode);
                }
                //else if (txtEntryDate.Text == "")
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEntryDate);
                //}
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else
                {
                    Set_Focus_To_Next_Control(cmbRefDocType);
                }
            }
            //else if (sender == txtEntryDate)
            //{
            //    if (txtEntryDate.Text == "")
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEntryDate);
            //    }
            //    else
            //    {
            //        Set_Focus_To_Next_Control(cmbRefDocType);
            //    }
            //}
            else if (sender == dtpEntryDate)
            {
                if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else
                {
                    Set_Focus_To_Next_Control(cmbRefDocType);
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
            else if (sender == txtReceivingOUCode || sender == imgbtnReceivingOUCode)
            {
                if ((Convert.ToInt32(hdfReceivingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOUID.Value) == 0) && (Convert.ToInt32(hdfReceivingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWHID.Value) == 0))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingOUCode);
                }
                else
                {
                    Set_Focus_To_Next_Control(txtShippingOUCode);
                }
            }
            else if (sender == txtReceivingWHCode || sender == imgbtnReceivingWHCode)
            {
                if ((Convert.ToInt32(hdfReceivingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOUID.Value) == 0) && (Convert.ToInt32(hdfReceivingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWHID.Value) == 0))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingWHCode);
                }
                else
                {
                    Set_Focus_To_Next_Control(txtShippingOUCode);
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
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                }
            }
            else if (sender == txtShippingWHCode || sender == imgbtnShippingWHCode)
            {
                if (Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value) == 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShippingWHCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                }
            }
        }

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button((ViewState["MM_TTransferRequest_DataSet"] == null ? null : (ViewState["MM_TTransferRequest_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TTransferRequest]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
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
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["MM_TTransferRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["MM_TTransferRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton, true);
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton, (ViewState["MM_TTransferRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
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
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            objWS_Common = new WS_DentaSoft.WS_Common();
            objWS_Admin = new WS_DentaSoft.WS_Admin();
            DataSet Sql_MyDataSet = new DataSet();
            Sql_MyDataSet = (DataSet)ViewState["MM_TTransferRequest_DataSet"];

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["MM_TTransferRequest_Detail"];
            pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

            DateTime varEffectiveFrom;
            DateTime varEffectiveTo;

            try
            {
                if (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Save || enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize)
                {
                    if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize ? true : false), false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["MM_TTransferRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    varEffectiveFrom = Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text));
                    varEffectiveTo = Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text));

                    // if (BL_Common.Form_Common_Method.TransactionDate_Validation(Session, ajxmngr, lblTransactionDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtTransactionDate.Text)), objLogin_Information.NullDate, Convert.ToInt32(cmbNumberingType.SelectedValue), varEffectiveFrom, varEffectiveTo) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    if (BL_Common.Form_Common_Method.TransactionDate_Validation(Session, ajxmngr, lblTransactionDate,
                        (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages],
                        Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpTransactionDate.SelectedDate.ToString())),
                        objLogin_Information.NullDate, Convert.ToInt32(cmbNumberingType.SelectedValue), varEffectiveFrom, varEffectiveTo) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionDate);
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpTransactionDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    //if (BL_Common.Form_Common_Method.EntryDate_Validation_New(Session, ajxmngr, lblEntryDate, lblTransactionDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEntryDate.Text)), objLogin_Information.NullDate, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtTransactionDate.Text))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    if (BL_Common.Form_Common_Method.EntryDate_Validation_New(Session, ajxmngr, lblEntryDate, lblTransactionDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpEntryDate.SelectedDate.ToString())), objLogin_Information.NullDate, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpTransactionDate.SelectedDate.ToString()))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEntryDate);
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (Convert.ToBoolean(ViewState["ProperReference_GetDetail"]) == false)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GetDetail_NotUsed_Invalid_Reference]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (Convert.ToByte(cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.ShortClose)
                    {
                        //if (Convert.ToInt32(hdfReasonTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReasonTypeID.Value) != 0)
                        //{
                        //    if (objWS_Admin.Check_UserDefineType_Deactivate((short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferRequest_ShortCloseReason_OU, Convert.ToInt32(hdfReasonTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReasonTypeID.Value)) == true)
                        //    {
                        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Short_Close_Reason]["Description"].ToString());
                        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReasonTypeCode);
                        //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //    }
                        //}
                    }

                    if (Convert.ToByte(cmbStatus.SelectedValue) != (byte)BL_Common.Common.Enum_Common_Status.Canceled)
                    {
                        if (Convert.ToInt32(hdfReceivingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOUID.Value) != 0)
                        {
                            if (Convert.ToInt32(hdfReceivingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOUID.Value) == Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value))
                            {
                                ajxmngr.Alert((ViewState["MM_TTransferRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingOUCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }

                        if (Convert.ToInt32(hdfReceivingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWHID.Value) != 0)
                        {
                            if (Convert.ToInt32(hdfReceivingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWHID.Value) == Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value))
                            {
                                ajxmngr.Alert((ViewState["MM_TTransferRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingWHCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }


                        if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdItemInformation, false) == false)
                        {
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                        if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information(SQL_MyDataSet_Detail_Information.Tables[0], pconst_grdItemInformation_ItemCode, pconst_grdItemInformation_Delete, false) == false)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                        if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                        {
                            if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdItemInformation, SQL_MyDataSet_Detail_Information.Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdItemInformation_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdItemInformation_ColIndex_ItemNatureID, pconst_grdItemInformation_ColIndex_ItemID, pconst_grdItemInformation_ColIndex_Item, pconst_grdItemInformation_ColIndex_Item1, pconst_grdItemInformation_ColIndex_StockTypeID, pconst_grdItemInformation_ColIndex_StockSubTypeID, pconst_grdItemInformation_ColIndex_StockStatusID, pconst_grdItemInformation_ColIndex_RequiredDate) == false)
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                        else
                        {
                            if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdItemInformation, SQL_MyDataSet_Detail_Information.Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdItemInformation_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdItemInformation_ColIndex_ItemNatureID, pconst_grdItemInformation_ColIndex_ItemID, pconst_grdItemInformation_ColIndex_Item, pconst_grdItemInformation_ColIndex_StockTypeID, pconst_grdItemInformation_ColIndex_StockSubTypeID, pconst_grdItemInformation_ColIndex_StockStatusID, pconst_grdItemInformation_ColIndex_RequiredDate) == false)
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }


                        DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_Main)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_Main)] as DataSet);
                        if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Material_Management), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_Main), Convert.ToInt32(ViewState["TransferRequestID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), 0) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                        {
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                        Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_Main)] = SQL_MyDataSet_MultiLanguage_Information;


                        if ((enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize) || (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Save && (Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize))))
                        {
                            byte varRetVal = 0;

                            //varRetVal = objWS_MaterialManagement.MM_TTransferRequest_SavingValidations(Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtTransactionDate.Text)),
                            varRetVal = objWS_MaterialManagement.MM_TTransferRequest_SavingValidations(Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpTransactionDate.SelectedDate.ToString())),
                            Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value), Convert.ToInt32(hdfRefDocReferanceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferanceID.Value),
                            Convert.ToDateTime(txtRefDocDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtRefDocDate.Text))),
                            Convert.ToInt32(hdfReceivingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOUID.Value), Convert.ToInt32(hdfReceivingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWHID.Value),
                            Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value), Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value));

                            switch (varRetVal)
                            {
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Company:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Company]["Description"].ToString());
                                        if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Warehouse_User))
                                        {
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                                        }
                                        else
                                        {
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionNumber);
                                        }
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Receiving_OrganizationUnit:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Receiving_OrganizationUnit]["Description"].ToString());
                                        if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User))
                                        {
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingOUCode);
                                        }
                                        else
                                        {
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionNumber);
                                        }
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
                                //        if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User))
                                //        {
                                //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingWHCode);
                                //        }
                                //        else
                                //        {
                                //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionNumber);
                                //        }
                                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                //    }
                                //case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Shipping_Warehouse:
                                //    {
                                //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Shipping_Warehouse]["Description"].ToString());
                                //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShippingWHCode);
                                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                //    }

                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Warehouse_Company_Unmapped_Or_Locked:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Warehouse_Company_Unmapped_Or_Locked]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingWHCode);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix:
                                    {
                                        ajxmngr.Alert((ViewState["MM_TTransferRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumber);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySix:
                                    {
                                        ajxmngr.Alert((ViewState["MM_TTransferRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySix]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumber);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                            }

                            int varOutputRowCounter = 0;
                            decimal varMinimumRate = 0;
                            decimal varMaximumRate = 0;
                            //varRetVal = objWS_Common.Saving_Validation(BL_Common.Common.Enum_GridType.EditDelete, BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_Main, (ViewState["MM_TTransferRequest_Detail"] as DataSet).Tables[pconstDataSet_Table_MM_TTransferRequest], true, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtTransactionDate.Text)), Convert.ToByte(objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Warehouse_User) ? Convert.ToByte(hdfLocalCurrencyID.Value) : Convert.ToByte(objLogin_Information.LocalCurrencyID)), Convert.ToInt32(ViewState["ModuleReferenceID"]), 0, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, 0, 0, 0, Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value), Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value), Convert.ToInt32(hdfReceivingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOUID.Value), Convert.ToInt32(hdfReceivingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWHID.Value), 0, false, out varOutputRowCounter, out varMaximumRate, out varMinimumRate);
                            varRetVal = objWS_Common.Saving_Validation(BL_Common.Common.Enum_GridType.EditDelete, BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_Main, (ViewState["MM_TTransferRequest_Detail"] as DataSet).Tables[pconstDataSet_Table_MM_TTransferRequest], true, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpTransactionDate.SelectedDate.ToString())), Convert.ToByte(objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Warehouse_User) ? Convert.ToByte(hdfLocalCurrencyID.Value) : Convert.ToByte(objLogin_Information.LocalCurrencyID)), Convert.ToInt32(ViewState["ModuleReferenceID"]), 0, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, 0, 0, 0, Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value), Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value), Convert.ToInt32(hdfReceivingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOUID.Value), Convert.ToInt32(hdfReceivingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWHID.Value), 0, false, out varOutputRowCounter, out varMaximumRate, out varMinimumRate);

                            switch (varRetVal)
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
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_ReceivingOrgUnit:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_ReceivingOrgUnit]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_ItemCode, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_ReceivingWarehouse:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_ReceivingWarehouse]["Description"].ToString());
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
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFive:
                                    {
                                        ajxmngr.Alert((ViewState["MM_TTransferRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFive]["Description"].ToString());
                                        // BL_Common.Grid_Common_Function.Set_Focus_GridDateColumn(false, ajxmngr, grdItemInformation, varOutputRowCounter, pconst_grdItemInformation_RequiredDate, "txtRequiredDate", true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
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
            finally
            {
                objLogin_Information = null;
                objWS_MaterialManagement.Dispose();
                objWS_Common.Dispose();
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
                DataSet SQL_MyDataSet = (DataSet)ViewState["MM_TTransferRequest_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                ViewState["TransferRequestID"] = SQL_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["StockTransferRequestID"].ToString();
                ViewState["ModuleReferenceID"] = SQL_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();
                ViewState["StatusID"] = SQL_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["StatusID"].ToString();
                ViewState["RecordToBeDeleted"] = false;
                ViewState["ProperReference_GetDetail"] = true;
                hdfCompanyID.Value = SQL_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["CompanyID"].ToString();
                txtCompanyCode.Text = SQL_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["CompanyCode"].ToString();
                txtCompany.Text = SQL_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["Company"].ToString();
                hdfLocalCurrencyID.Value = SQL_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["CurrencyID"].ToString();

                hdfShippingOUID.Value = SQL_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["ShippingOrganizationUnitID"].ToString();
                txtShippingOUCode.Text = SQL_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["ShippingOrganizationUnitCode"].ToString();
                txtShippingOU.Text = SQL_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["ShippingOrganizationUnit"].ToString();

                hdfReceivingWHID.Value = SQL_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["RequestingWarehouseID"].ToString();
                txtReceivingWHCode.Text = SQL_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["RequestingWarehouseCode"].ToString();
                txtReceivingWH.Text = SQL_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["RequestingWarehouse"].ToString();

                hdfReceivingOUID.Value = SQL_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["RequestingOrganizationUnitID"].ToString();
                txtReceivingOUCode.Text = SQL_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["RequestingOrganizationUnitCode"].ToString();
                txtReceivingOU.Text = SQL_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["RequestingOrganizationUnit"].ToString();

                hdfShippingWHID.Value = SQL_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["ShippingWarehouseID"].ToString();
                txtShippingWHCode.Text = SQL_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["ShippingWarehouseCode"].ToString();
                txtShippingWHDescription.Text = SQL_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["ShippingWarehouse"].ToString();

                ViewState["CompanyCode"] = txtCompanyCode.Text;
                ViewState["ReceivingOUCode"] = txtReceivingOUCode.Text;
                ViewState["ReceivingWHCode"] = txtReceivingWHCode.Text;

                //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_Main, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value), 0, 0, 0, 0, true, true);
                //cmbNumberingType.SelectedValue = SQL_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["NumberingsystemID"].ToString();

                if (hdfReceivingOUID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_OrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfReceivingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOUID.Value), 0, 0, 0, true, true);
                }
                else
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_WareHouse, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, Convert.ToInt32(hdfReceivingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWHID.Value), 0, true, true);
                }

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
                cmbNumberingType.SelectedValue = SQL_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["NumberingsystemID"].ToString();
                txtNumberingSystem.Text = SQL_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["Numberingsystem"].ToString();
                Set_Numbering_System_ViewState();

                cmbNumberingType.Enabled = false;

                cmbStatus.SelectedValue = SQL_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["StatusID"].ToString();

                txtTransactionNumber.Text = SQL_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["Transactionnumber"].ToString();
                //txtTransactionDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(SQL_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["Transactiondate"]).ToShortDateString());
                dtpTransactionDate.SelectedDate = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(SQL_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["Transactiondate"]).ToShortDateString()));
                //txtEntryDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(SQL_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["EntryDate"]).ToShortDateString());
                dtpEntryDate.SelectedDate = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(SQL_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["EntryDate"]).ToShortDateString()));
                // Set_Calendar_Property(txtTransactionDate, Convert.ToDateTime(SQL_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["Transactiondate"]));
                // Set_Calendar_Property(txtEntryDate, Convert.ToDateTime(SQL_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["EntryDate"]));

                txtRequestEntryNumber.Text = SQL_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"].ToString();
                txtRemark.Text = SQL_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["Remark"].ToString();

                hdfReasonTypeID.Value = SQL_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["ShortCloseReasonUserDefineTypeID"].ToString();
                txtReasonTypeCode.Text = SQL_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["ShortCloseReasonUserDefineTypeCode"].ToString();
                txtReasonType.Text = SQL_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["ShortCloseReasonUserDefineType"].ToString();

                Status_Changed();
                Set_ReceivingControls();
                Set_ShippingControls();

                cmbRefDocType.SelectedValue = SQL_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["RefDocSoftwareSubComponentID"].ToString();
                ReferenceDocType_Change();
                hdfRefDocID.Value = SQL_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["RefDocID"].ToString();
                hdfRefDocReferanceID.Value = SQL_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["RefDocReferenceID"].ToString();
                txtRefDocNumber.Text = SQL_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["RefDocNo"].ToString();

                txtReceivingOUCode.ReadOnly = true;
                imgbtnReceivingOUCode.Enabled = false;

                txtReceivingWHCode.ReadOnly = true;
                imgbtnReceivingWHCode.Enabled = false;

                if (Convert.ToByte(ViewState["StatusID"]) != (byte)BL_Common.Common.Enum_Common_Status.Fresh)
                {
                    btnGetDetail.Enabled = false;
                    cmbRefDocType.Enabled = false;
                    txtRefDocNumber.ReadOnly = true;
                    imgbtnRefDocNumber.Enabled = false;

                    txtShippingOUCode.ReadOnly = true;
                    imgbtnShippingOUCode.Enabled = false;

                    txtShippingWHCode.ReadOnly = true;
                    imgbtnShippingWHCode.Enabled = false;
                }
                else
                {
                    btnGetDetail.Enabled = true;
                    cmbRefDocType.Enabled = true;
                }

                ViewState["RefDocType"] = cmbRefDocType.SelectedValue;
                ViewState["RefDocNumber"] = txtRefDocNumber.Text;
                if (SQL_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["RefDocDate"] == DBNull.Value)
                {
                    txtRefDocDate.Text = "";
                }
                else
                {
                    txtRefDocDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(SQL_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["RefDocDate"]).ToShortDateString());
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

                ViewState["SetReadOnlyColumn"] = true;
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["TransferRequestID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), false, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));

                ActivateRelatedButtons();
                lblCreatedBy.Text = SQL_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = SQL_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, SQL_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, SQL_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());
                lblAuthorizedBy.Text = SQL_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["AuthorizedBy"].ToString();
                lblAuthorizationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, SQL_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["AuthorizationDate"].ToString());
                lblShortCloseBy.Text = SQL_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["ShortCloseBy"].ToString();
                lblShortCloseDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, SQL_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["ShortCloseDate"].ToString());

                txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, SQL_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows.Count.ToString());

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_Main)] = null;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionNumber);
                
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                throw ex;
            }
            finally
            {
                objLogin_Information = null;
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varTransferRequestID, int varReferenceID, bool varFromPageLoad, byte varSituationID)
        {

            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdItemInformation);
                    ViewState["MM_TTransferRequest_Detail"] = SQL_MyDataSet_Detail_Information;
                    ViewState["MM_TTransferRequest_Detail_Original"] = (ViewState["MM_TTransferRequest_Detail"] as DataSet).Copy();

                }
                else if (varFromPageLoad == false && varTransferRequestID == 0 && varReferenceID == 0)
                {
                    (ViewState["MM_TTransferRequest_Detail"] as DataSet).Tables[0].Rows.Clear();
                    ViewState["MM_TTransferRequest_Detail_Original"] = (ViewState["MM_TTransferRequest_Detail"] as DataSet).Copy();
                }
                else
                {
                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                    SQL_MyDataSet_Detail_Information = objWS_MaterialManagement.MM_TTransferRequest_Search_Detail_Information((BL_Common.Common.Enum_SoftwareSubComponent)(Convert.ToInt16(Request.QueryString["SSCID"])), 0, 0, varTransferRequestID, varReferenceID, Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue), Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value), Convert.ToInt32(hdfRefDocReferanceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferanceID.Value), varSituationID);
                    ViewState["MM_TTransferRequest_Detail"] = SQL_MyDataSet_Detail_Information;
                    ViewState["MM_TTransferRequest_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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
                objLogin_Information = null;
                objWS_MaterialManagement.Dispose();
            }
            return returnVal;
        }

        #endregion

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet(int varTransferRequestID, int varReferenceID, bool varFromPageLoad, byte varSituationID)
        {
            try
            {
                if (Search_Detail_Information(varTransferRequestID, varReferenceID, varFromPageLoad, varSituationID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    BL_Common.Grid_Common_Function.Clear_Grid(grdItemInformation);
                    grdItemInformation.DataSource = (DataSet)ViewState["MM_TTransferRequest_Detail"];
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

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                Sql_MyDataSet = (DataSet)ViewState["MM_TTransferRequest_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["StockTransferRequestID"] = Convert.ToInt32(ViewState["TransferRequestID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["TransferRequestID"]);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["ReferenceID"] = Convert.ToInt32(ViewState["ModuleReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ModuleReferenceID"]);

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["StatusID"] = Convert.ToByte(cmbStatus.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["Status"] = cmbStatus.Text;

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["NumberingsystemID"] = Convert.ToInt32(cmbNumberingType.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["NumberingsystemCode"] = cmbNumberingType.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["Numberingsystem"] = txtNumberingSystem.Text;
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["Transactionnumber"] = txtTransactionNumber.Text;
                }
                // Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["Transactiondate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtTransactionDate.Text));
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["Transactiondate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpTransactionDate.SelectedDate.ToString()));
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"] = txtRequestEntryNumber.Text;
                //Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["EntryDate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEntryDate.Text));
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["EntryDate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpEntryDate.SelectedDate.ToString()));

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["RefDocSoftwareSubComponentID"] = Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["RefDocID"] = Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["RefDocReferenceID"] = Convert.ToInt32(hdfRefDocReferanceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferanceID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["RefDocNo"] = txtRefDocNumber.Text.Trim();
                if (txtRefDocDate.Text == "")
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["RefDocDate"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["RefDocDate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtRefDocDate.Text);
                }

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["RequestingWarehouseID"] = Convert.ToInt32(hdfReceivingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWHID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["RequestingWarehouseCode"] = txtReceivingWHCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["RequestingWarehouse"] = txtReceivingWH.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["RequestingOrganizationUnitID"] = Convert.ToInt32(hdfReceivingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOUID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["RequestingOrganizationUnitCode"] = txtReceivingOUCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["RequestingOrganizationUnit"] = txtReceivingOU.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["ShippingOrganizationUnitID"] = Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["ShippingOrganizationUnitCode"] = txtShippingOUCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["ShippingOrganizationUnit"] = txtShippingOU.Text;

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["ShippingWarehouseID"] = Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["ShippingWarehouseCode"] = txtShippingWHCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["ShippingWarehouse"] = txtShippingWHDescription.Text;

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["ShortCloseReasonUserDefineTypeID"] = Convert.ToInt32(hdfReasonTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReasonTypeID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["ShortCloseReasonUserDefineTypeCode"] = txtReasonTypeCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["ShortCloseReasonUserDefineType"] = txtReasonType.Text;

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemark.Text;

                Sql_MyDataSet.AcceptChanges();
                ViewState["MM_TTransferRequest_DataSet"] = Sql_MyDataSet;
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                varReturnVal = false;
            }
            finally
            {
                Sql_MyDataSet = null;
                objLogin_Information = null;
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[pvarDataSet_RowCounter].Delete();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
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

                cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtNumberingSystem.Text = "";
                cmbNumberingType.Enabled = true;

                hdfShippingOUID.Value = "";
                txtShippingOUCode.Text = "";
                txtShippingOU.Text = "";

                hdfShippingWHID.Value = "";
                txtShippingWHCode.Text = "";
                txtShippingWHDescription.Text = "";

                // txtTransactionDate.Text = "";
                dtpTransactionDate.SelectedDate = null;

                ViewState["ConfirmationPostBack_Company"] = false;
                ViewState["ConfirmationPostBack_ReceivingOrgUnit"] = false;
                ViewState["ConfirmationPostBack_ReceivingWarehouse"] = false;

                ViewState["RecordToBeDeleted"] = false;
                ViewState["ProperReference_GetDetail"] = true;

                btnGetDetail.Enabled = true;
                cmbRefDocType.Enabled = true;

                if (objLogin_Information.LoginRoleTypeID == Convert.ToInt32(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                {
                    hdfReceivingWHID.Value = "";
                    txtReceivingWHCode.Text = "";
                    txtReceivingWH.Text = "";
                    hdfWarehouseCalendarStartingDate.Value = "";
                }

                if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User))
                {
                    hdfReceivingOUID.Value = "";
                    txtReceivingOUCode.Text = "";
                    txtReceivingOU.Text = "";
                    hdfOUCalendarStartingDate.Value = "";

                    hdfReceivingWHID.Value = "";
                    txtReceivingWHCode.Text = "";
                    txtReceivingWH.Text = "";
                    hdfWarehouseCalendarStartingDate.Value = "";

                    cmbNumberingType.Items.Clear();
                }

                if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Warehouse_User))
                {
                    hdfCompanyID.Value = "";
                    txtCompanyCode.Text = "";
                    txtCompany.Text = "";

                    hdfReceivingOUID.Value = "";
                    txtReceivingOUCode.Text = "";
                    txtReceivingOU.Text = "";
                    hdfOUCalendarStartingDate.Value = "";
                }

                if (Convert.ToInt32(hdfReceivingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWHID.Value) != 0)
                {
                    rqfvReceivingOUCode.Enabled = false;
                }
                else
                {
                    rqfvReceivingOUCode.Enabled = true;
                }

                if (Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value) != 0)
                {
                    rqfvShippingOUCode.Enabled = false;
                }
                else
                {
                    rqfvShippingOUCode.Enabled = true;
                }

                ViewState["AutomaticNumberingSystem"] = false;
                lblTransactionNumber.Font.Bold = true;
                lblTransactionNumber.Font.Italic = true;
                rqfvTransactionnumber.Enabled = true;

                hdfTransactionNumber.Value = "";
                txtTransactionNumber.Text = "";
                //txtTransactionDate.Text = "";
                dtpTransactionDate.SelectedDate = null;
                txtRequestEntryNumber.Text = "";

                cmbRefDocType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                hdfRefDocID.Value = "";
                txtRefDocNumber.Text = "";
                hdfRefDocReferanceID.Value = "";
                txtRefDocDate.Text = "";
                ReferenceDocType_Change();

                Set_ReceivingControls();
                Set_ShippingControls();

                //txtEntryDate.Text = "";
                dtpEntryDate.SelectedDate = null;

                hdfReasonTypeID.Value = "";
                txtReasonTypeCode.Text = "";
                txtReasonType.Text = "";
                txtRemark.Text = "";
                Status_Changed();

                ViewState["TransferRequestID"] = 0;
                ViewState["SetReadOnlyColumn"] = true;
                ViewState["ModuleReferenceID"] = objLogin_Information.LoginReferenceID;

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                ViewState["StatusID"] = 0;
                ViewState["TransferRequestID"] = 0;

                Session["MM_TTransferRequest_DataAdapter"] = null;
                ViewState["MM_TTransferRequest_DataSet"] = null;
                ActivateRelatedButtons();
                Session[BL_Common.Common.Const_ItemAttribute_Session + (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_Main] = null;

                ViewState["TransferRequest_Detail_SerialNo"] = 0;
                ViewState["Set_Edit_Delete_Column"] = true;

                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["TransferRequestID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), false, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));

                //Set_Calendar_Property(txtTransactionDate, objLogin_Information.ServerDate);
                //Set_Calendar_Property(txtEntryDate, objLogin_Information.ServerDate);

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";
                lblAuthorizedBy.Text = "";
                lblAuthorizationDate.Text = "";
                lblShortCloseBy.Text = "";
                lblShortCloseDate.Text = "";

                lblRecord.Text = "";
                txtRecord.Text = "";
                //Set_Value_As_Login();
                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    //Set_Value_As_Login();
                    Set_Default_Values_In_Controls(true);
                }
                else
                {
                    cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    txtNumberingSystem.Text = "";

                    if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Warehouse_User))
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                    }
                }

                ViewState["CompanyCode"] = txtCompanyCode.Text;
                ViewState["ReceivingOUCode"] = txtReceivingOUCode.Text;
                ViewState["ReceivingWHCode"] = txtReceivingWHCode.Text;
                ViewState["RefDocNumber"] = txtRefDocNumber.Text;
                ViewState["RefDocType"] = cmbRefDocType.SelectedValue;

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_Main)] = null;
                //srinivas
                lnkbtnViewErrorDetails.Visible = false;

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

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_Main, objLogin_Information.LoginLanguageID, true);

            if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_OrganizationUnit))
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbRefDocType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_RefDocType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_OrganizationUnit, BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_OrganizationUnit, objLogin_Information.LoginLanguageID, true);
            }
        }

        #endregion

        #region Set_MultiLanguage_Attribute
        //protected void Set_MultiLanguage_Attribute()
        //{
        //    // " + ViewState["grdSupplierItemInformation_ItemsCount"].ToString() + ", false, " + grdItemInformation.ID + ")");
        //    btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_Main + ",'" + ViewState["TransferRequestID"].ToString() + "','" + ViewState["ModuleReferenceID"] + "',0,true,0)");
        //}

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareComponent.Material_Management) + "," + (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_Main + ",'" + ViewState["TransferRequestID"].ToString() + "','" + ViewState["ModuleReferenceID"] + "',0,true,0)", true);
        }

        #endregion

        #region Set_Atribute_For_Search_Component_And_Link_Window
        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtReceivingOUCode, txtReceivingOUCode.ID, imgbtnReceivingOUCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (BL_Common.Common.Enum_SoftwareSubComponent)(short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_Main, txtTransactionNumber, txtTransactionNumber.ID, imgbtnTransactionNumber.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.Two, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, txtReceivingWHCode, txtReceivingWHCode.ID, imgbtnReceivingWHCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtShippingOUCode, txtShippingOUCode.ID, imgbtnShippingOUCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, txtShippingWHCode, txtShippingWHCode.ID, imgbtnShippingWHCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtReasonTypeCode, txtReasonTypeCode.ID, imgbtnReasonType.ID, "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferRequest_ShortCloseReason_OU);
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtCompanyCode, txtCompanyCode.ID, imgbtnCompanyCode.ID, "", 0, "");

            // By Vikram
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtNumberingSystem, txtNumberingSystem.ID, "NOBUTTON", "", 0, "", Convert.ToInt16(Request.QueryString["SSCID"]));

        }
        #endregion

        #region Insert_Record

        private int Insert_Record(bool varFromAuthorized, out string varTransferRequestTransactionNumber)
        {

            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            varTransferRequestTransactionNumber = "";
            int varTransferRequestID = 0;
            int varTransferRequestReferenceID = 0;
            int varError_Number = 0;


            try
            {

                varError_Number = objWS_MaterialManagement.MM_TTransferRequest_Insert(BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_Main, Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                                        Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue),
                                        txtTransactionNumber.Text.Trim(),
                                        //Convert.ToDateTime(txtTransactionDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtTransactionDate.Text))),
                                        Convert.ToDateTime(dtpTransactionDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpTransactionDate.SelectedDate.ToString()))),
                                        txtRequestEntryNumber.Text.Trim(),
                                        // Convert.ToDateTime(txtEntryDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEntryDate.Text))),
                                        Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpEntryDate.SelectedDate.ToString()))),
                                        Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue),
                                        Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value),
                                        Convert.ToInt32(hdfRefDocReferanceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferanceID.Value),
                                        Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfReceivingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOUID.Value),
                                        Convert.ToInt32(hdfReceivingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWHID.Value), Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value), Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value),
                                        txtRemark.Text.Trim(),
                                        Convert.ToInt32(hdfReasonTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReasonTypeID.Value),
                                        Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]),
                                        out varTransferRequestTransactionNumber,
                                        out varTransferRequestID,
                                        out varTransferRequestReferenceID,
                                        (ViewState["MM_TTransferRequest_Detail"] as DataSet),
                                        ((Session[BL_Common.Common.Const_ItemAttribute_Session + (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_Main] as DataSet) == null ? null : (Session[BL_Common.Common.Const_ItemAttribute_Session + (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_Main] as DataSet)),
                                        ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_Main)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_Main)] as DataSet)),
                                        varFromAuthorized);
                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    ViewState["FromAuthorized"] = varFromAuthorized;
                    ViewState["TransferRequestTransactionNumber"] = varTransferRequestTransactionNumber;
                    ViewState["TransferRequestID"] = varTransferRequestID;
                    ViewState["ModuleReferenceID"] = varTransferRequestReferenceID;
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
                        }
                        //else if (varError_Number == BL_Common.Common.Const_Primary_Key_Violation)
                        //{
                        //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PrimaryKeyContraintFail]["Description"].ToString());
                        //}
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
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
                objWS_MaterialManagement.Dispose();
                objLogin_Information = null;
            }
            return varError_Number;
        }
        #endregion

        #region Update_Record

        private int Update_Record(bool varFromAuthorized)
        {
            DataSet Sql_MyDataSet = new DataSet();
            Sql_MyDataSet = (DataSet)ViewState["MM_TTransferRequest_DataSet"];
            pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            int varError_Number = 0;
            try
            {
                varError_Number = objWS_MaterialManagement.MM_TTransferRequest_Update(BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_Main,
                                        Convert.ToInt32(ViewState["TransferRequestID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["TransferRequestID"]),
                                        Convert.ToInt32(ViewState["ModuleReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ModuleReferenceID"]),
                                        txtTransactionNumber.Text.Trim(),
                                        //Convert.ToDateTime(txtTransactionDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtTransactionDate.Text))),
                                        Convert.ToDateTime(dtpTransactionDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpTransactionDate.SelectedDate.ToString()))),
                                        txtRequestEntryNumber.Text.Trim(),
                                        //Convert.ToDateTime(txtEntryDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEntryDate.Text))),
                                        Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpEntryDate.SelectedDate.ToString()))),
                                        Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue),
                                        Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value),
                                        Convert.ToInt32(hdfRefDocReferanceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferanceID.Value),
                                        Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value),
                                        Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value),
                                        txtRemark.Text.Trim(),
                                        Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]), Convert.ToBoolean(ViewState["RecordToBeDeleted"]),
                                        (ViewState["MM_TTransferRequest_Detail"] as DataSet),
                                        ((Session[BL_Common.Common.Const_ItemAttribute_Session + (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_Main] as DataSet) == null ? null : (Session[BL_Common.Common.Const_ItemAttribute_Session + (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_Main] as DataSet)),
                                        ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_Main)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_Main)] as DataSet)),
                                        varFromAuthorized);

                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    if (Update_Into_DataSet() == true)
                    {
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                        Session[BL_Common.Common.Const_ItemAttribute_Session + (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_Main] = null;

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
                        }
                        //else if (varError_Number == BL_Common.Common.Const_Primary_Key_Violation)
                        //{
                        //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PrimaryKeyContraintFail]["Description"].ToString());
                        //}
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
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
                objWS_MaterialManagement.Dispose();
            }
            return varError_Number;
        }
        #endregion

        #region Cancel_Record

        protected void Cancel_Record()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_Main, Convert.ToInt32(ViewState["TransferRequestID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["TransferRequestID"]), Convert.ToInt32(ViewState["ModuleReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ModuleReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled), 0, false, 0, null, null) == 0)
            {
                ViewState["StatusID"] = cmbStatus.SelectedValue;
                if (Update_Into_DataSet())
                {
                    Set_Operation_Button();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelSuccessful]["Description"].ToString();
                }
                else
                {
                    Set_Operation_Button();
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                }
            }
            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelFail]["Description"].ToString());
            }
        }

        #endregion

        #region Short_Close

        protected void Short_Close()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_Main, Convert.ToInt32(ViewState["TransferRequestID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.ShortClose), 0, false, Convert.ToInt32(hdfReasonTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReasonTypeID.Value), null, null) == 0)
            {
                ViewState["StatusID"] = cmbStatus.SelectedValue;
                if (Update_Into_DataSet())
                {
                    Set_Operation_Button();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ShortCloseSuccessfully]["Description"].ToString();
                }
                else
                {
                    Set_Operation_Button();
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                }
            }
            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ShortCloseFailed]["Description"].ToString());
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
                txtCompanyCode.Text = objLogin_Information.LoginCompanyCode;
                txtCompany.Text = objLogin_Information.LoginCompany;
                hdfCompanyID.Value = Convert.ToString(objLogin_Information.LoginCompanyID);
                txtCompanyCode.ReadOnly = true;
                imgbtnCompanyCode.Enabled = false;
                rqfvCompanyCode.Enabled = false;
                txtReceivingOUCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                txtReceivingOU.Text = objLogin_Information.LoginOrganizationUnit;
                hdfReceivingOUID.Value = Convert.ToString(objLogin_Information.LoginOrganizationUnitID);
                txtReceivingOUCode.ReadOnly = true;
                imgbtnReceivingOUCode.Enabled = false;
                lblReceivingOUCode.Font.Bold = true;
                rqfvCompanyCode.Enabled = true;
                if (txtReceivingOU.Text != "")
                {
                    txtReceivingWHCode.ReadOnly = true;
                    imgbtnReceivingWHCode.Enabled = false;
                }
                if (hdfCompanyID.Value != "")
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_Main, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value), 0, 0, 0, 0, true, true);
                    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        txtNumberingSystem.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                        Set_Numbering_System_ViewState();
                    }
                    else
                    {
                        cmbNumberingType.Items.Clear();
                        txtNumberingSystem.Text = "";
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                    }
                }
                else
                {
                    cmbNumberingType.Items.Clear();
                    txtNumberingSystem.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                }
                Set_Focus_To_Next_Control(txtCompanyCode);
            }

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Warehouse_User))
            {
                //txtReceivingWHCode.Text = objLogin_Information.LoginWarehouseCode;
                //txtReceivingWH.Text = objLogin_Information.LoginWarehouse;
                hdfReceivingWHID.Value = Convert.ToString(objLogin_Information.LoginWarehouseID);
                txtReceivingWHCode.ReadOnly = true;
                lblReceivingWHCode.Font.Bold = true;
                imgbtnReceivingWHCode.Enabled = false;
                rqfvCompanyCode.Enabled = true;
                rqfvReceivingOUCode.Enabled = false;
                if (txtReceivingWHCode.Text != "")
                {
                    txtReceivingOUCode.ReadOnly = true;
                    imgbtnReceivingOUCode.Enabled = false;
                }

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
            }

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User))
            {
                txtCompanyCode.Text = objLogin_Information.LoginCompanyCode;
                txtCompany.Text = objLogin_Information.LoginCompany;
                hdfCompanyID.Value = Convert.ToString(objLogin_Information.LoginCompanyID);
                txtCompanyCode.ReadOnly = true;
                imgbtnCompanyCode.Enabled = false;
                rqfvCompanyCode.Enabled = false;

                if (hdfCompanyID.Value != "")
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_Main, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value), 0, 0, 0, 0, true, true);
                    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        txtNumberingSystem.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                        Set_Numbering_System_ViewState();
                    }
                    else
                    {
                        cmbNumberingType.Items.Clear();
                        txtNumberingSystem.Text = "";
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                    }
                }
                else
                {
                    cmbNumberingType.Items.Clear();
                    txtNumberingSystem.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                }
                Set_Focus_To_Next_Control(txtCompanyCode);
            }
        }
        #endregion

        #region Activate_Related_Buttons

        private void ActivateRelatedButtons()
        {

            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                lnkbtnUploadDocument.Enabled = true;
                lnkbtnUploadDocument.Attributes.Add("OnClick", "Open_ScanDocument('" + Convert.ToInt32(ViewState["TransferRequestID"]) + "','" + Convert.ToInt32(ViewState["ReferenceID"]) + "'," + (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_Main + "," + 0 + ")");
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
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    //SQL_MyScreenInitialInformation_DataSet = objWS_MaterialManagement.Get_Screen_Initial_Information((BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt32(Request.QueryString["SSCID"]));
                    if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_OrganizationUnit))
                    {
                        SQL_MyScreenInitialInformation_DataSet = objWS_MaterialManagement.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_OrganizationUnit);
                    }
                    else if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_WareHouse))
                    {
                        SQL_MyScreenInitialInformation_DataSet = objWS_MaterialManagement.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_WareHouse);
                    }

                    ViewState["MM_TTransferRequest_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    // BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_Main, HyperLinkScreen_Help);
                    //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmTStockTransferRequest);

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["ImageButtonClicked"] = false;
                    ViewState["AutomaticNumberingSystem"] = false;
                    ViewState["StatusID"] = 0;
                    ViewState["TransferRequestID"] = 0;
                    ViewState["ModuleReferenceID"] = objLogin_Information.LoginReferenceID;
                    ViewState["ReferenceID"] = 0;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["TransferRequest_Detail_SerialNo"] = 0;

                    ViewState["ProperReference_GetDetail"] = true;
                    ViewState["ConfirmationPostBack_Company"] = false;
                    ViewState["ConfirmationPostBack_ReceivingOrgUnit"] = false;
                    ViewState["ConfirmationPostBack_ReceivingWarehouse"] = false;
                    ViewState["RecordToBeDeleted"] = false;
                    ViewState["CompanyCode"] = "";
                    ViewState["ReceivingOUCode"] = "";
                    ViewState["ReceivingWHCode"] = "";

                    Fill_Combo();
                    //Set_Value_As_Login();
                    Set_Validator_Error_Message();
                    Set_Default_Values_In_Controls(true);
                    Set_Atribute_For_Search_Component_And_Link_Window();

                    ActivateRelatedButtons();
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["TransferRequestID"]), Convert.ToInt32(ViewState["ReferenceID"]), true, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                    Set_Operation_Button();
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdItemInformation, null);

                    Set_Focus_To_Next_Control(txtCompanyCode);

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
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    if (Request["TransactionNumber"] != null)
                    {
                        ViewState["Search_From_TextChange"] = true;
                        txtTransactionNumber.Text = Request["TransactionNumber"].ToString();
                        btnSearch_Click(sender, e);
                    }
                    //srinivas
                    lnkbtnViewErrorDetails.Visible = false;
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_MaterialManagement.Dispose();
                    objLogin_Information = null;
                }
            }
        }

        #region Operation Button

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            objWS_Report = new WS_DentaSoft.WS_Reports();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            ReportDocument myReportDocument = new ReportDocument();

            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_mm_TStockTransferRequest.rpt"));
            if (objWS_Report.Stock_Transfer_Request(Session, this, myReportDocument, Convert.ToInt16(Request.QueryString["SSCID"]), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value), Convert.ToInt32(ViewState["TransferRequestID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["TransferRequestID"]), Convert.ToInt32(ViewState["ModuleReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ModuleReferenceID"])) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
                return;
            }
            objWS_Report.Dispose();
        }


        private void ExportToPDF(string varTransferRequestTransactionNumber)
        {
            objWS_Report = new WS_DentaSoft.WS_Reports();
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            ReportDocument myReportDocument = new ReportDocument();
            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_mm_TStockTransferRequest.rpt"));

            string AzurePath = "";

            string varInvoiceNo = varTransferRequestTransactionNumber.Trim().Replace('/', '-'); //txtTransactionNumber.Text

            var serverFolderPath = new BL_Common.Form_Common_Method().GetServerFolderPath((int)BL_Common.Common.Enum_FolderID.Stock_Transfer_Request);
            string folderPath = serverFolderPath.Tables[0].Rows[0]["PhysicalFilePath"].ToString();

            string filName = folderPath + varInvoiceNo.ToUpper() + ".PDF";

            if (!System.IO.Directory.Exists(folderPath))
            {
                System.IO.Directory.CreateDirectory(folderPath);
            }
            if (varInvoiceNo.Trim().Contains("/") == false)
            {
                try
                {
                    myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_mm_TStockTransferRequest.rpt"));
                    if (objWS_Report.Export_Stock_Transfer_Request(Session, this, myReportDocument, Convert.ToInt16(Request.QueryString["SSCID"]), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value), Convert.ToInt32(ViewState["TransferRequestID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["TransferRequestID"]), Convert.ToInt32(ViewState["ModuleReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ModuleReferenceID"])) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
                        return;
                    }
                    if (File.Exists(filName))
                        File.Delete(filName);

                    myReportDocument.Refresh();
                    myReportDocument.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, filName);

                    // Azure Start 
                    new BL_Common.AzureStorage().UploadFileOnAzure((int)BL_Common.Common.Enum_FolderID.Stock_Transfer_Request, filName, AzurePath, "");
                    //Azure End

                    ////sudhir
                    //BL_Common.Document_FilesDTO documentFilesDTO = new BL_Common.Document_FilesDTO();

                    //documentFilesDTO.DocumentID = 0;
                    //documentFilesDTO.VersionNumber = 1;
                    //documentFilesDTO.RelatedVersionID = 1;
                    //documentFilesDTO.RelatedVersionNumber = 1;
                    //documentFilesDTO.FolderId = (int)BL_Common.Common.Enum_FolderID.Customer_Service_Invoice;
                    //documentFilesDTO.StatusID = 1;
                    //documentFilesDTO.Description = null;
                    //documentFilesDTO.FileName = varInvoiceNo;
                    //documentFilesDTO.VirtualFilePath = null;
                    //documentFilesDTO.PhysicalFilePath = folderPath;
                    //documentFilesDTO.CreatedBy = objLogin_Information.LoginUser;
                    //documentFilesDTO.CreatedOn = objLogin_Information.ServerDate;
                    //documentFilesDTO.LastUpdatedBy = objLogin_Information.LoginUser;
                    //documentFilesDTO.LastUpdatedOn = DateTime.Now;
                    //documentFilesDTO.IsDeleted = false;
                    //documentFilesDTO.PublishOn = DateTime.Now;
                    //documentFilesDTO.ExpirationOn = DateTime.Now;
                    //documentFilesDTO.FileSize = "0";
                    //documentFilesDTO.FileType = "pdf";
                    //documentFilesDTO.UploadedFileName = txtTransactionNumber.Text;
                    //documentFilesDTO.TransactionNumber = txtTransactionNumber.Text;
                    //Guid emailAttachmentID = Guid.NewGuid();
                    //documentFilesDTO.EmailAttachmentsID = emailAttachmentID;

                    //new BL_Common.Form_Common_Method().SaveDocumentFiles(documentFilesDTO);

                    //SendMail(emailAttachmentID);
                }
                catch (Exception ex)
                {

                    myReportDocument.Close();
                    myReportDocument.Dispose();
                    ajxmngr.Alert(ex.Message);
                    return;
                }
            }

            myReportDocument.Close();
            myReportDocument.Dispose();
            objWS_MaterialManagement.Dispose();
            objWS_Report.Dispose();
            // ajxmngr.Alert("Email Sent Successfully.");
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionNumber);

        }



        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                Save();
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
                    SearchResult = objWS_MaterialManagement.MM_TTransferRequest_Search((BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(Request.QueryString["SSCID"]), 0, objLogin_Information.LoginReferenceID, 0, 0, txtTransactionNumber.Text.Trim(), objLogin_Information.NullDate, "", objLogin_Information.NullDate, 0, 0, 0, 0, 0, 0, 0, 0, 0, "", out Sql_MyDataSet, out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {

                    SearchResult = objWS_MaterialManagement.MM_TTransferRequest_Search((BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(Request.QueryString["SSCID"]), Convert.ToInt32(ViewState["TransferRequestID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["TransferRequestID"]), objLogin_Information.LoginReferenceID, Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                        Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue),
                        txtTransactionNumber.Text.Trim(),
                        //Convert.ToDateTime(txtTransactionDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtTransactionDate.Text))),
                        Convert.ToDateTime(dtpTransactionDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpTransactionDate.SelectedDate.ToString()))),
                        txtRequestEntryNumber.Text.Trim(),
                        //Convert.ToDateTime(txtEntryDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEntryDate.Text))),
                        Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpEntryDate.SelectedDate.ToString()))),
                        Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue), Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value),
                        Convert.ToInt32(hdfRefDocReferanceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferanceID.Value),
                        Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value),
                        Convert.ToInt32(hdfReceivingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOUID.Value),
                        Convert.ToInt32(hdfReceivingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWHID.Value),
                        Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value),
                        Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value),
                        Convert.ToInt32(hdfReasonTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReasonTypeID.Value),
                        txtRemark.Text.Trim(),
                        out Sql_MyDataSet, out SQL_MyDataAdapter);

                }

                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["MM_TTransferRequest_DataSet"] = Sql_MyDataSet;
                    Session["MM_TTransferRequest_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionNumber);

                    lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows.Count.ToString()) + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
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
            //    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            //    int varError_Number = 0;

            //    DataSet Sql_MyDataSet = new DataSet();

            //    try
            //    {
            //        if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Delete) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            //        {
            //            Sql_MyDataSet = (ViewState["MM_TTransferRequest_DataSet"] as DataSet);
            //            int varTotalCount = (ViewState["MM_TTransferRequest_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TTransferRequest].Rows.Count;
            //            int varDeletedTransferRequestID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[(int)ViewState["DataSet_RowCounter"]]["TransferRequestID"]);
            //            int varDeletedReferenceID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[(int)ViewState["DataSet_RowCounter"]]["ReferenceID"]);
            //            //$$$ If delete from dataset is successful
            //            if (Delete_From_DataSet(Sql_MyDataSet))
            //            {
            //                //*** Screen wise changes for parameter
            //                varError_Number = objWS_MaterialManagement.MM_TTransferRequest_Delete(varDeletedTransferRequestID, varDeletedReferenceID);

            //                //$$$ If delete from database is successful
            //                if (varError_Number == 0)
            //                {
            //                    Sql_MyDataSet.AcceptChanges();
            //                    ViewState["MM_TTransferRequest_DataSet"] = Sql_MyDataSet;

            //                    //$$$ If only one record was present and that was deleted suceessfully.
            //                    if ((varTotalCount == 1) && ((int)ViewState["DataSet_RowCounter"] == BL_Common.Common.Const_On_First_Record))
            //                    {
            //                        Clear_Page_Control();
            //                        Set_Operation_Button();
            //                    }
            //                    else
            //                    {
            //                        //$$$ If last record was deleted and that was deleted suceessfully.
            //                        if (varTotalCount == ((int)ViewState["DataSet_RowCounter"] + 1))
            //                        {
            //                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
            //                        }
            //                        Set_Control_Value_From_DataSet();
            //                        Set_Operation_Button();

            //                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
            //                    }
            //                }
            //                //$$$ If delete from database is not successful
            //                else
            //                {
            //                    if (varError_Number == BL_Common.Common.Const_Foreign_Key_Violation)
            //                    {
            //                        Sql_MyDataSet.RejectChanges();
            //                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteKey]["Description"].ToString());
            //                    }
            //                    else
            //                    {
            //                        Sql_MyDataSet.RejectChanges();
            //                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
            //                    }
            //                }
            //            }
            //            //$$$ If delete from dataset is not successful
            //            else
            //            {
            //                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
            //            }
            //        }
            //    }
            //    catch
            //    {
            //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
            //        Sql_MyDataSet.RejectChanges();
            //        //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
            //    }
            //    finally
            //    {
            //        objWS_MaterialManagement = null;
            //        Sql_MyDataSet = null;
            //    }
            //}
        }

        protected bool Save()
        {
            if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                bool return_value = false;

                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

                string varTransferRequestTransactionNumber = "";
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
                                    ExportToPDF(txtTransactionNumber.Text);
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
                                    varError_Number = Insert_Record(false, out varTransferRequestTransactionNumber);
                                }
                                //Srinivas
                                lnkbtnViewErrorDetails.Visible = false;
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Common_Status.Authorize:
                            {
                                Update_Record(true);
                                ExportToPDF(txtTransactionNumber.Text);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedSuccessfully]["Description"].ToString();
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedFailed]["Description"].ToString());
                                }
                                //Srinivas
                                lnkbtnViewErrorDetails.Visible = false;
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Common_Status.Canceled:
                            {
                                Cancel_Record();
                                //Srinivas
                                lnkbtnViewErrorDetails.Visible = false;
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Common_Status.ShortClose:
                            {
                                Short_Close();
                                //Srinivas
                                lnkbtnViewErrorDetails.Visible = false;
                            }
                            break;
                    }
                    //Set_Focus_As_Per_Login();   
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
                    objWS_MaterialManagement.Dispose();
                }
                return return_value;
            }
            else
            {
                return false;
            }
        }

        protected void btnSaveAndAuthorize_Click(object sender, EventArgs e)
        {

            if (Page.IsValid)
            {
                string varTransferRequestTransactionNumber = "";
                int varError_Number = 0;
                DataSet Sql_MyDataSet = new DataSet();
                Sql_MyDataSet = (DataSet)ViewState["MM_TTransferRequest_DataSet"];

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
                                    varError_Number = Update_Record(true);
                                    ExportToPDF(txtTransactionNumber.Text);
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
                                    varError_Number = Insert_Record(true, out varTransferRequestTransactionNumber);
                                    ExportToPDF(varTransferRequestTransactionNumber);
                                    if (varError_Number == 0)
                                    {
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + varTransferRequestTransactionNumber;
                                    }
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Fail]["Description"].ToString());
                                    }
                                }
                                break;
                            case (byte)BL_Common.Common.Enum_Common_Status.ShortClose:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ShortCloseCannotSaveandAuthorize]["Description"].ToString());
                                }
                                break;
                            case (byte)BL_Common.Common.Enum_Common_Status.Canceled:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelCannotSaveandAuthorize]["Description"].ToString());
                                }
                                break;
                        }
                        //Set_Focus_As_Per_Login();
                    }
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendmentFail]["Description"].ToString());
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
            try
            {
                Clear_Page_Control(false);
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
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["MM_TTransferRequest_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        ViewState["MM_TTransferRequest_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows.Count)
                        {
                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                        }
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();

                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshSuccessful]["Description"].ToString();
                    }
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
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
                varMoveToRecordCounter = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtRecord.Text)) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= (ViewState["MM_TTransferRequest_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TTransferRequest].Rows.Count) && ((varMoveToRecordCounter) >= 0))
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
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnGo);
            }
        }
        #endregion

        protected void cmbItemType_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridEditableItem item = (sender as RadComboBox).NamingContainer as GridEditableItem;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToByte((sender as RadComboBox).SelectedValue) != 0)
            {
                if (Convert.ToByte((sender as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
                {
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName = pconst_grdItemInformation_ItemID;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = pconst_grdItemInformation_Item.Remove(pconst_grdItemInformation_Item.Length - 1);
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName = pconst_grdItemInformation_Item1.Remove(pconst_grdItemInformation_Item1.Length - 1);

                    (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = false;
                    (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;

                    (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).ReadOnly = true;
                    (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName].Controls[0] as TextBox).ReadOnly = true;

                    (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                    (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName].Controls[0] as RadNumericTextBox).Text = "";
                    (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemCode].UniqueName].Controls[0] as TextBox).Text = "";
                    (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).Text = "";
                    (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName].Controls[0] as TextBox).Text = "";

                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockTypeID].UniqueName = pconst_grdItemInformation_StockTypeID;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockSubTypeID].UniqueName = pconst_grdItemInformation_StockSubTypeID;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName = pconst_grdItemInformation_StockStatusID;

                    //Modified as Item Nature will not stocktype,subtype and status bold
                    //grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockTypeID].HeaderStyle.Font.Bold = true;
                    //grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockSubTypeID].HeaderStyle.Font.Bold = true;
                    //grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].HeaderStyle.Font.Bold = true;

                    (item[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).Enabled = true;
                    (item[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).Enabled = true;
                    (item[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).Enabled = true;

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox));

                }
                else
                {
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName = pconst_grdItemInformation_ItemID.Remove(pconst_grdItemInformation_ItemID.Length - 1);
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = pconst_grdItemInformation_Item;

                    if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                    {
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName = pconst_grdItemInformation_Item1;
                    }

                    (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName].Controls[0] as RadNumericTextBox).Text = "";
                    (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemCode].UniqueName].Controls[0] as TextBox).Text = "";
                    (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).Text = "";
                    (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName].Controls[0] as TextBox).Text = "";

                    (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                    (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).ReadOnly = false;
                    (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName].Controls[0] as TextBox).ReadOnly = false;

                    (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                    (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;

                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockTypeID].UniqueName = pconst_grdItemInformation_StockTypeID.Remove(pconst_grdItemInformation_StockTypeID.Length - 1);
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockSubTypeID].UniqueName = pconst_grdItemInformation_StockSubTypeID.Remove(pconst_grdItemInformation_StockSubTypeID.Length - 1);
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName = pconst_grdItemInformation_StockStatusID.Remove(pconst_grdItemInformation_StockStatusID.Length - 1);

                    //Modified as Item Nature will not stocktype,subtype and status bold
                    //grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockTypeID].HeaderStyle.Font.Bold = false;
                    //grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockSubTypeID].HeaderStyle.Font.Bold = false;
                    //grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].HeaderStyle.Font.Bold = false;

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

                (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = false;
                (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).ReadOnly = false;
                (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName].Controls[0] as TextBox).ReadOnly = false;

                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockTypeID].UniqueName = pconst_grdItemInformation_StockTypeID.Remove(pconst_grdItemInformation_StockTypeID.Length - 1);
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockSubTypeID].UniqueName = pconst_grdItemInformation_StockSubTypeID.Remove(pconst_grdItemInformation_StockSubTypeID.Length - 1);
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName = pconst_grdItemInformation_StockStatusID.Remove(pconst_grdItemInformation_StockStatusID.Length - 1);

                //Modified as Item Nature will not stocktype,subtype and status bold
                //grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockTypeID].HeaderStyle.Font.Bold = false;
                //grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockSubTypeID].HeaderStyle.Font.Bold = false;
                //grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].HeaderStyle.Font.Bold = false;

                (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockTypeID].UniqueName].Controls[0] as RadComboBox).Enabled = false;
                (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockSubTypeID].UniqueName].Controls[0] as RadComboBox).Enabled = false;
                (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName].Controls[0] as RadComboBox).Enabled = false;

                (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockTypeID].UniqueName].Controls[0] as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockSubTypeID].UniqueName].Controls[0] as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName].Controls[0] as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox));
            }
        }

        #region Grid grdItemInformation

        protected void grdItemInformation_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["SetReadOnlyColumn"]) == true)
            {
                for (int i = 0; i < grdItemInformation.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdItemInformation, (ViewState["MM_TTransferRequest_Detail"] as DataSet).Tables[pconstDataSet_Table_MM_TTransferRequest], pconst_grdItemInformation_Edit, pconst_grdItemInformation_Delete, i);

                }
                ViewState["SetReadOnlyColumn"] = false;
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, null, grdItemInformation, pconst_grdItemInformation_SerialNo, pconst_grdItemInformation_RequestedQuantity, pconst_grdItemInformation_CreationDate, pconst_grdItemInformation_ModificationDate);
        }

        protected void grdItemInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdItemInformation.DataSource = (DataSet)ViewState["MM_TTransferRequest_Detail"];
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

                if ((item[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || (item[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedValue == "")
                {
                    (item[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_Itemtype);
                }
                (item[pconst_grdItemInformation_SerialNo].Controls[0] as TextBox).Text = (grdItemInformation.Items.Count + 1).ToString();
                (item[pconst_grdItemInformation_SerialNo].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_SerialNo].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdItemInformation_SerialNo].Controls[0] as TextBox).Text = (grdItemInformation.Items.Count + 1).ToString();
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, (item[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_RequestedQuantity, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);

                if (Convert.ToByte((item[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
                {
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName = pconst_grdItemInformation_ItemID;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = pconst_grdItemInformation_Item.Remove(pconst_grdItemInformation_Item.Length - 1);
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName = pconst_grdItemInformation_Item1.Remove(pconst_grdItemInformation_Item1.Length - 1);

                    (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = false;
                    (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).ReadOnly = true;
                    (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName].Controls[0] as TextBox).ReadOnly = true;

                    (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                    (item[pconst_grdItemInformation_ClosingStock].Controls[0] as RadNumericTextBox).ReadOnly = true;
                    (item[pconst_grdItemInformation_ClosingStock].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.None;
                    
                    (item[pconst_grdItemInformation_UOM].Controls[0] as TextBox).ReadOnly = true;// Srinivas
                    (item[pconst_grdItemInformation_UOM].Controls[0] as TextBox).BorderStyle = BorderStyle.None;// Srinivas

                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockTypeID].UniqueName = pconst_grdItemInformation_StockTypeID;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockSubTypeID].UniqueName = pconst_grdItemInformation_StockSubTypeID;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName = pconst_grdItemInformation_StockStatusID;

                    //Modified as Item Nature will not stocktype,subtype and status bold
                    //grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockTypeID].HeaderStyle.Font.Bold = true;
                    //grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockSubTypeID].HeaderStyle.Font.Bold = true;
                    //grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].HeaderStyle.Font.Bold = true;

                    (item[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).Enabled = true;
                    (item[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).Enabled = true;
                    (item[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).Enabled = true;

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox));

                }
                else
                {
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName = pconst_grdItemInformation_ItemID.Remove(pconst_grdItemInformation_ItemID.Length - 1);
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = pconst_grdItemInformation_Item;

                    if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                    {
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName = pconst_grdItemInformation_Item1;
                    }

                    (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                    (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).ReadOnly = false;
                    (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName].Controls[0] as TextBox).ReadOnly = false;




                    (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                    (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;

                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockTypeID].UniqueName = pconst_grdItemInformation_StockTypeID.Remove(pconst_grdItemInformation_StockTypeID.Length - 1);
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockSubTypeID].UniqueName = pconst_grdItemInformation_StockSubTypeID.Remove(pconst_grdItemInformation_StockSubTypeID.Length - 1);
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName = pconst_grdItemInformation_StockStatusID.Remove(pconst_grdItemInformation_StockStatusID.Length - 1);

                    //Modified as Item Nature will not stocktype,subtype and status bold
                    //grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockTypeID].HeaderStyle.Font.Bold = false;
                    //grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockSubTypeID].HeaderStyle.Font.Bold = false;
                    //grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].HeaderStyle.Font.Bold = false;

                    (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockTypeID].UniqueName].Controls[0] as RadComboBox).Enabled = false;
                    (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockSubTypeID].UniqueName].Controls[0] as RadComboBox).Enabled = false;
                    (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName].Controls[0] as RadComboBox).Enabled = false;

                    (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockTypeID].UniqueName].Controls[0] as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockSubTypeID].UniqueName].Controls[0] as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName].Controls[0] as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdItemInformation_Item].Controls[0] as TextBox));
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
                }

                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, (item[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_RequestedQuantity, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);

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
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox), (item[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
                }

                ViewState["TransferRequest_Detail_SerialNo"] = grdItemInformation.Items.Count + 1;

                if ((item[pconst_grdItemInformation_SerialNo].Controls[0] as TextBox).Text != "")
                {
                    ViewState["TransferRequest_Detail_SerialNo"] = (item[pconst_grdItemInformation_SerialNo].Controls[0] as TextBox).Text;
                }

                varModuleDetailID = Convert.ToInt32((item[pconst_grdItemInformation_TransferRequestDetailID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdItemInformation_TransferRequestDetailID].Controls[0] as RadNumericTextBox).Text);
                varModuleReferenceID = Convert.ToInt32((item[pconst_grdItemInformation_ReferenceID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdItemInformation_ReferenceID].Controls[0] as RadNumericTextBox).Text);
                LinkButton lnkbtnAttribute = (LinkButton)item[pconst_grdItemInformation_ItemAttribute].FindControl("lnkbtnAttribute");

                ViewState["TransferRequest_Detail_SerialNo"] = grdItemInformation.Items.Count + 1;

                if ((item[pconst_grdItemInformation_ClassManagementID].Controls[0] as RadNumericTextBox).Text != "" && (item[pconst_grdItemInformation_ClassManagementID].Controls[0] as RadNumericTextBox).Text != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    lnkbtnAttribute.Visible = true;
                    lnkbtnAttribute.Attributes.Add("onclick", "Open_MM_CommonItemAttributeWindow(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_Main + "," + (item[pconst_grdItemInformation_ClassManagementID].Controls[0] as RadNumericTextBox).Text + "," + varModuleDetailID + "," + varModuleReferenceID + "," + ViewState["TransferRequest_Detail_SerialNo"].ToString() + ")");
                }
                else
                {
                    lnkbtnAttribute.Visible = false;
                }

                (item[pconst_grdItemInformation_StandardCost].Controls[0] as RadNumericTextBox).ReadOnly = true;

                if (Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value) != 0)
                {
                    (item[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).Enabled = false;
                    (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).ReadOnly = true;
                    (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName].Controls[0] as TextBox).ReadOnly = true;

                    (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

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
                    // (item[pconst_grdItemInformation_RequiredDate].FindControl("txtRequiredDate") as TextBox).Enabled = false;
                    (item[pconst_grdItemInformation_RequiredDate].Controls[0] as RadDatePicker).Enabled = false;
                }

                //(item[pconst_grdItemInformation_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_CreationDate].Controls[0] as TextBox).TabIndex = -1;
               // (item[pconst_grdItemInformation_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;



                //(item[pconst_grdItemInformation_ModificationDate].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_ModificationDate].Controls[0] as TextBox).TabIndex = -1;
                //(item[pconst_grdItemInformation_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (e.Item as GridEditableItem), grdItemInformation, pconst_grdItemInformation_SerialNo, pconst_grdItemInformation_RequestedQuantity, pconst_grdItemInformation_CreationDate, pconst_grdItemInformation_ModificationDate);

            }
            if (e.Item is GridCommandItem)
            {
                //BL_Common.MultiLanguage.Get_OtherLanguage_DetailText(Session, (ViewState["MM_TTransferRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], (e.Item as GridCommandItem), (byte)BL_Common.Common.Auto_Commom_ControlState.Zero);
                hdfFixedColumnText1.Value = pconst_grdItemInformation_ItemCode + "," + grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            }
        }

        protected void grdItemInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdItemInformation_Row"] = e;
                BL_Common.Grid_Common_Function.Set_Numeric_Fields_Attribute_For_Arabic_Conversion(Session, false, (e.Item as GridEditableItem), grdItemInformation, pconst_grdItemInformation_RequestedQuantity);
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtUOM_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_UOMCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);
                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox).TextChanged += new EventHandler(txtUOM_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_UOM.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);
                }


                ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtItem_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbItemType_SelectedIndexChanged);

                if (grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockTypeID].UniqueName == pconst_grdItemInformation_StockTypeID)
                {
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbStockType_SelectedIndexChanged);
                }
                //BL_Common.Grid_Common_Function.Set_Grid_AttributeForCalculation(BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces,BL_Common.Common.Enum_Operators.Multiply, ((e.Item as GridEditableItem)[pconst_grdItemInformation_RequestedQuantity].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdItemInformation_UnitCost].Controls[0] as RadNumericTextBox), ((e.Item as GridEditableItem)[pconst_grdItemInformation_BaseValue].Controls[0] as TextBox));
            }
        }

        protected void grdItemInformation_ItemCommand(object source, GridCommandEventArgs e)
        {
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
                    BL_Common.Grid_Common_Function.Set_Serial_Number((ViewState["MM_TTransferRequest_Detail"] as DataSet).Tables[0], pconst_grdItemInformation_Edit, pconst_grdItemInformation_Delete, pconst_grdItemInformation_SerialNo);
                }
                ViewState["Enable_Edit_Delete_Column"] = true;
                if (e.CommandName != RadGrid.PerformInsertCommandName)
                {
                    ViewState["TransferRequest_Detail_SerialNo"] = 0;
                }
            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                ViewState["MM_TTransferRequest_Detail"] = null;
                ViewState["MM_TTransferRequest_Detail"] = (ViewState["MM_TTransferRequest_Detail_Original"] as DataSet).Copy();
                ViewState["TransferRequest_Detail_SerialNo"] = 0;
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
                ViewState["SetReadOnlyColumn"] = true;

                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        //ItemType_Changed();
                    }
                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {

                    if (grdItemInformation.EditItems.Count != 0 || grdItemInformation.MasterTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        //if (Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue) != 0)
                        //{
                        //    ajxmngr.Alert((ViewState["MM_TTransferRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortySix]["Description"].ToString());
                        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                        //    e.Canceled = true;
                        //    return;
                        //}

                        if (Convert.ToBoolean(ViewState["ProperReference_GetDetail"]) == false)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GetDetail_NotUsed_Invalid_Reference]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                            e.Canceled = true;
                            return;
                        }

                        if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User) || objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User))
                        {
                            if (Convert.ToInt32(hdfReceivingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOUID.Value) == 0 && Convert.ToInt32(hdfReceivingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWHID.Value) == 0)
                            {
                                //ajxmngr.Alert((ViewState["MM_TTransferRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                                ajxmngr.Alert("Please Provide Requesting Organization Unit.");
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingOUCode);
                                e.Canceled = true;
                                return;
                            }
                        }
                        if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Warehouse_User))
                        {
                            if (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) == 0)
                            {
                                if (Convert.ToInt32(hdfReceivingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOUID.Value) == 0 && Convert.ToInt32(hdfReceivingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWHID.Value) == 0)
                                {
                                    ajxmngr.Alert((ViewState["MM_TTransferRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingOUCode);
                                    e.Canceled = true;
                                    return;
                                }
                                ajxmngr.Alert((ViewState["MM_TTransferRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                                e.Canceled = true;
                                return;
                            }
                        }
                    }
                }
            }
            if ((e.CommandName == RadGrid.CancelCommandName) || (e.CommandName == RadGrid.InitInsertCommandName))
            {
                ViewState["TransferRequest_Detail_SerialNo"] = 0;
            }
            if ((e.CommandName == RadGrid.EditCommandName) || (e.CommandName == "RowClick"))
            {
                ViewState["Enable_Edit_Delete_Column"] = true;
                ViewState["TransferRequest_Detail_SerialNo"] = grdItemInformation.Items[e.Item.ItemIndex][pconst_grdItemInformation_SerialNo].Text;
            }
        }

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

            try
            {
                SQL_MyScreenInitialInformation_DataSet = (DataSet)ViewState["MM_TTransferRequest_Screen_Initial_Information_Session"];

                if (varColumnUniqueName == pconst_grdItemInformation_ItemNatureID)
                {
                    ajxmngr.Alert(SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFive]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varIndex, pconst_grdItemInformation_ItemNatureID, false);
                }

                if (varColumnUniqueName == pconst_grdItemInformation_ItemID)
                {
                    ajxmngr.Alert(SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varIndex, pconst_grdItemInformation_ItemCode, false);
                }
                if (varColumnUniqueName == pconst_grdItemInformation_Item)
                {
                    ajxmngr.Alert(SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varIndex, pconst_grdItemInformation_Item, false);
                }
                if (varColumnUniqueName == pconst_grdItemInformation_Item1)
                {
                    ajxmngr.Alert(SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyTwo]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varIndex, pconst_grdItemInformation_Item1, false);
                }

                if (varColumnUniqueName == pconst_grdItemInformation_StockTypeID)
                {
                    ajxmngr.Alert(SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varIndex, pconst_grdItemInformation_StockTypeID, false);
                }

                if (varColumnUniqueName == pconst_grdItemInformation_StockSubTypeID)
                {
                    ajxmngr.Alert(SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyThree]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varIndex, pconst_grdItemInformation_StockSubTypeID, false);
                }

                if (varColumnUniqueName == pconst_grdItemInformation_StockStatusID)
                {
                    ajxmngr.Alert(SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varIndex, pconst_grdItemInformation_StockStatusID, false);
                }

                if (varColumnUniqueName == pconst_grdItemInformation_RequestedQuantity)
                {
                    ajxmngr.Alert(SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varIndex, pconst_grdItemInformation_RequestedQuantity, false);
                }
                if (varColumnUniqueName == pconst_grdItemInformation_UOMID)
                {
                    ajxmngr.Alert(SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varIndex, pconst_grdItemInformation_UOMCode, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varIndex, pconst_grdItemInformation_UOM, false);
                    }
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
            finally
            {
                SQL_MyScreenInitialInformation_DataSet = null;
            }
        }

        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["MM_TTransferRequest_Detail"];
                    ViewState["MM_TTransferRequest_Detail_Compare"] = (ViewState["MM_TTransferRequest_Detail"] as DataSet).Copy();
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
                        Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, (e.Item.ItemIndex));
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
                                DataSet_Row[pconst_grdItemInformation_TransferRequestDetailID] = 0;
                                DataSet_Row[pconst_grdItemInformation_SerialNo] = grdItemInformation.Items.Count + 1;
                                ViewState["TransferRequest_Detail_SerialNo"] = grdItemInformation.Items.Count + 1;
                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                                ViewState["MM_TTransferRequest_Detail"] = SQL_MyDataSet_Detail_Information;
                                grdItemInformation.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdItemInformation_Edit] = true;
                                ViewState["MM_TTransferRequest_Detail"] = SQL_MyDataSet_Detail_Information;
                            }

                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdItemInformation.Items.Count + " );", true);

                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    ViewState["Detail_Info_Changed"] = true;
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["MM_TTransferRequest_Detail"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdItemInformation_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdItemInformation_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdItemInformation_Delete].ToString()));
                    ViewState["MM_TTransferRequest_Detail"] = SQL_MyDataSet_Detail_Information;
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

        #region Text Change

        protected void txtReceivingOUCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if ((ViewState["MM_TTransferRequest_Detail"] as DataSet).Tables[0].Rows.Count > 0)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_ReceivingOrgUnit"] = true;
                return;
            }
            else
            {
                if (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) != 0)
                {
                    DataRow My_DataRow;
                    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtReceivingOUCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtReceivingOUCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtReceivingOUCode.Text.Trim());

                    ViewState["ImageButtonClicked"] = false;
                    hdfReceivingOUID.Value = My_DataRow["ID"].ToString();
                    txtReceivingOUCode.Text = My_DataRow["Code"].ToString();
                    txtReceivingOU.Text = My_DataRow["Description"].ToString();
                    hdfOUCalendarStartingDate.Value = My_DataRow["OUCalendarStartingDate"].ToString();

                    if (hdfReceivingOUID.Value != "")
                    {
                        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_OrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfReceivingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOUID.Value), 0, 0, 0, true, true);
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
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingOUCode);
                    }

                    if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_OrganizationUnit), (ViewState["MM_TTransferRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        Set_Operation_Button();
                    }

                    Set_Focus_To_Next_Control(sender as Control);
                    Set_ReceivingControls();
                    ViewState["ReceivingOUCode"] = txtReceivingOUCode.Text;
                }
                else
                {
                    ajxmngr.Alert((ViewState["MM_TTransferRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                }
            }
        }

        protected void txtReceivingWHCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if ((ViewState["MM_TTransferRequest_Detail"] as DataSet).Tables[0].Rows.Count > 0)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_ReceivingWarehouse"] = true;
                return;
            }
            else
            {
                if (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) != 0)
                {
                    DataRow My_DataRow;
                    //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, txtReceivingWHCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtReceivingWHCode.ID, out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, txtReceivingWHCode.Text.Trim(), Convert.ToInt32(hdfReceivingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWHID.Value), false, true, false, true, BL_Common.Common.Enum_SituationID.None);
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, txtReceivingWHCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtReceivingWHCode.ID, out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfReceivingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWHID.Value), txtReceivingWHCode.Text.Trim(), 0, false, true, false, true, BL_Common.Common.Enum_SituationID.None);
                    ViewState["ImageButtonClicked"] = false;

                    hdfReceivingWHID.Value = My_DataRow["ID"].ToString();
                    txtReceivingWHCode.Text = My_DataRow["Code"].ToString();
                    txtReceivingWH.Text = My_DataRow["Description"].ToString();
                    hdfWarehouseCalendarStartingDate.Value = My_DataRow["WHCalendarStartingDate"].ToString();

                    if (hdfReceivingWHID.Value != "")
                    {
                        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_WareHouse, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, Convert.ToInt32(hdfReceivingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWHID.Value), 0, true, true);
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
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingWHCode);
                    }

                    if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_WareHouse), (ViewState["MM_TTransferRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        Set_Operation_Button();
                    }

                    Set_Focus_To_Next_Control(sender as Control);
                    Set_ReceivingControls();
                    ViewState["ReceivingWHCode"] = txtReceivingWHCode.Text;

                    if (Convert.ToInt32(hdfReceivingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWHID.Value) != 0)
                    {
                        rqfvReceivingOUCode.Enabled = false;
                    }
                    else
                    {
                        rqfvReceivingOUCode.Enabled = true;
                    }
                }
                else
                {
                    ajxmngr.Alert((ViewState["MM_TTransferRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                }
            }
        }
        protected void txtTransactionNumber_TextChange(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToBoolean(ViewState["ImageButtonClicked"]) == true)
            {
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, Convert.ToInt16(Request.QueryString["SSCID"]), txtTransactionNumber.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtTransactionNumber.ID, out My_DataRow, Convert.ToInt16(Request.QueryString["SSCID"]), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfReceivingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOUID.Value), Convert.ToInt32(hdfReceivingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWHID.Value), 0, objLogin_Information.LoginReferenceID, 0, txtTransactionNumber.Text.Trim(), BL_Common.Common.Enum_SituationID.One);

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
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionNumber);
            }
        }

        protected void txtRefDocNumber_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) != 0)
            {
                if ((Convert.ToBoolean(ViewState["ProperReference_GetDetail"]) == true) && (ViewState["MM_TTransferRequest_Detail"] as DataSet).Tables[0].Rows.Count > 0)
                {
                    BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Changing_Reference_Document]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                    ViewState["ConfirmationPostBack_RefDocNo"] = true;
                    return;
                }
                else
                {
                    DataRow My_DataRow = null;
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemRequest, txtRefDocNumber.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNumber.ID, out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginWarehouseID, 0, Convert.ToInt32(ViewState["ModuleReferenceID"]), (byte)BL_Common.Common.Enum_Common_Status.Authorize, txtRefDocNumber.Text.Trim(), 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));

                    hdfRefDocID.Value = My_DataRow["ID"].ToString();
                    hdfRefDocReferanceID.Value = My_DataRow["ReferenceID"].ToString();
                    txtRefDocNumber.Text = My_DataRow["TransactionNumber"].ToString();
                    if (My_DataRow["TransactionDate"].ToString() != "")
                    {
                        txtRefDocDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(My_DataRow["TransactionDate"]).ToShortDateString());
                    }
                    else
                    {
                        txtRefDocDate.Text = "";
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
                ajxmngr.Alert((ViewState["MM_TTransferRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
            }
        }

        protected void txtReasonTypeCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtReasonTypeCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtReasonTypeCode.ID, out My_DataRow,
                    0, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferRequest_ShortCloseReason_OU, txtReasonTypeCode.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);

                hdfReasonTypeID.Value = My_DataRow["ID"].ToString();
                txtReasonTypeCode.Text = My_DataRow["Code"].ToString();
                txtReasonType.Text = My_DataRow["Description"].ToString();

                if (My_DataRow["ID"].ToString() == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReasonTypeCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
                ViewState["ImageButtonClicked"] = false;
            }
            catch
            {
                hdfReasonTypeID.Value = "";
                txtReasonType.Text = "";
                txtReasonTypeCode.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReasonTypeCode);
            }
        }

        protected void txtShippingOUCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) != 0)
            {
                DataRow My_DataRow;
                //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtShippingOUCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtShippingOUCode.ID, out My_DataRow, (hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, txtShippingOUCode.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.Two);
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_Without_UserAccess, txtShippingOUCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtShippingOUCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtShippingOUCode.Text.Trim());
                //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtShippingOUCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtShippingOUCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtShippingOUCode.Text.Trim());

                ViewState["ImageButtonClicked"] = false;
                hdfShippingOUID.Value = My_DataRow["ID"].ToString();
                txtShippingOUCode.Text = My_DataRow["Code"].ToString();
                txtShippingOU.Text = My_DataRow["Description"].ToString();

                Set_ShippingControls();
                Set_Focus_To_Next_Control(sender as Control);
            }
            else
            {
                ajxmngr.Alert((ViewState["MM_TTransferRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
            }
        }

        protected void txtShippingWHCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) != 0)
            {
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, txtShippingWHCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtShippingWHCode.ID, out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, txtShippingWHCode.Text.Trim(), Convert.ToInt32(hdfReceivingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWHID.Value), false, true, false, true, BL_Common.Common.Enum_SituationID.Three);
                ViewState["ImageButtonClicked"] = false;
                hdfShippingWHID.Value = My_DataRow["ID"].ToString();
                txtShippingWHCode.Text = My_DataRow["Code"].ToString();
                txtShippingWHDescription.Text = My_DataRow["Description"].ToString();

                Set_ShippingControls();
                Set_Focus_To_Next_Control(sender as Control);

                if (Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value) != 0)
                {
                    rqfvShippingOUCode.Enabled = false;
                }
                else
                {
                    rqfvShippingOUCode.Enabled = true;
                }
            }
            else
            {
                ajxmngr.Alert((ViewState["MM_TTransferRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
            }
        }

        protected void txtItem_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            GridEditableItem item = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            int varModuleDetailID, varModuleReferenceID;
            LinkButton lnkbtnAttribute = new LinkButton();

            if (Convert.ToInt32(hdfReceivingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWHID.Value) != 0)
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Twelve, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfReceivingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWHID.Value), Convert.ToInt32(hdfReceivingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOUID.Value), 0, 0, 0, 0, (sender as TextBox).Text.Trim(), false, true, 0, 0, 0, BL_Common.Common.Enum_SituationID.Twelve);
            }
            else
            {
                Search.Quick_Search(Session,
                    (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages],
                    ajxmngr,
                    BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Seven, false,
                    (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem,
                    (sender as TextBox).Text.ToString(), false,
                    Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]),
                    HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow,
                    Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value),
                    Convert.ToInt32(hdfReceivingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWHID.Value),
                    Convert.ToInt32(hdfReceivingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOUID.Value),
                    0, 0, 0, 0, (sender as TextBox).Text.Trim(), false, true, 0, 0, 0, BL_Common.Common.Enum_SituationID.Seven);
            }
            (item[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            (item[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text = My_DataRow["BaseUOMID"].ToString();
            (item[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).Text = My_DataRow["BaseUOMCode"].ToString();
            (item[pconst_grdItemInformation_UOM].Controls[0] as TextBox).Text = My_DataRow["BaseUOM"].ToString();
            (item[pconst_grdItemInformation_ClassManagementID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ClassManagementID"].ToString();
            (item[pconst_grdItemInformation_StandardCost].Controls[0] as RadNumericTextBox).Text = My_DataRow["StandardCost"].ToString();
            (item[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["DecimalAllowed"].ToString() == "" ? "false" : My_DataRow["DecimalAllowed"].ToString());
            (item[pconst_grdItemInformation_ClosingStock].Controls[0] as RadNumericTextBox).Text = "0";
            BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, Convert.ToBoolean((item[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked), pconst_grdItemInformation_RequestedQuantity, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);


            if ((item[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text != "" && ((item[pconst_grdItemInformation_ClassManagementID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdItemInformation_ClassManagementID].Controls[0] as RadNumericTextBox).Text) != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                varModuleDetailID = Convert.ToInt32((item[pconst_grdItemInformation_TransferRequestDetailID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdItemInformation_TransferRequestDetailID].Controls[0] as RadNumericTextBox).Text);
                varModuleReferenceID = Convert.ToInt32((item[pconst_grdItemInformation_ReferenceID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdItemInformation_ReferenceID].Controls[0] as RadNumericTextBox).Text);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdItemInformation_RequestedQuantity].Controls[0] as TextBox));
                lnkbtnAttribute = (LinkButton)item[pconst_grdItemInformation_ItemAttribute].FindControl("lnkbtnAttribute");
                lnkbtnAttribute.Visible = true;
                lnkbtnAttribute.Attributes.Add("onclick", "Open_MM_CommonItemAttributeWindow(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_Main + "," + (item[pconst_grdItemInformation_ClassManagementID].Controls[0] as RadNumericTextBox).Text + "," + varModuleDetailID + "," + varModuleReferenceID + "," + ViewState["TransferRequest_Detail_SerialNo"].ToString() + ")");
            }
            else
            {
                lnkbtnAttribute.Visible = false;
            }
            if ((item[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox));
            }
            else
            {
                int variable = BL_Common.Form_Common_Method.MM_GetItemClosingStock(Session, Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text), objLogin_Information.LoginReferenceID,
            objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfReceivingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOUID.Value), 4);
                (item[pconst_grdItemInformation_ClosingStock].Controls[0] as RadNumericTextBox).Text = variable.ToString();

                if (Convert.ToInt32((item[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text) == 0)
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdItemInformation_UOMCode].Controls[0] as RadTextBox));
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdItemInformation_UOM].Controls[0] as RadTextBox));
                    }
                }
                else
                {
                    if (Convert.ToByte((item[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).SelectedValue) != 0)
                    {
                        if (Convert.ToByte((item[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue) != 0)
                        {
                            if (Convert.ToByte((item[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue) != 0)
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdItemInformation_RequestedQuantity].Controls[0] as TextBox));
                            }
                            else
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox));
                            }
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox));
                        }
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox));
                    }
                }
                BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session, grdItemInformation, (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemCode].UniqueName].Controls[0] as TextBox).Text, (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).Text);
            }
            ViewState["SearchComponentButtonClicked"] = false;
            hdfSearchComponent.Value = "";
        }

        protected void txtCompanyCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if ((ViewState["MM_TTransferRequest_Detail"] as DataSet).Tables[0].Rows.Count > 0)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_Company"] = true;
                return;
            }
            else
            {
                DataRow MyDataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtCompanyCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCompanyCode.ID, out MyDataRow, 0, Convert.ToInt32(hdfReceivingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWHID.Value), txtCompanyCode.Text.Trim(), true, true, 0, 0, BL_Common.Common.Enum_SituationID.Three);
                ViewState["ImageButtonClicked"] = false;
                hdfCompanyID.Value = MyDataRow["ID"].ToString();
                txtCompanyCode.Text = MyDataRow["Code"].ToString();
                txtCompany.Text = MyDataRow["Description"].ToString();
                hdfLocalCurrencyID.Value = MyDataRow["CurrencyID"].ToString();

                if (txtCompanyCode.Text != "")
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_WareHouse, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, Convert.ToInt32(hdfReceivingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWHID.Value), 0, true, true);
                    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        Set_Numbering_System_ViewState();
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                    }
                }
                else
                {
                    cmbNumberingType.Items.Clear();
                    txtNumberingSystem.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                }
                //else
                //{
                //    ViewState["AutomaticNumberingSystem"] = false;
                //    lblTransactionNumber.Font.Bold = true;
                //    lblTransactionNumber.Font.Italic = true;
                //    rqfvTransactionnumber.Enabled = true;
                //    cmbNumberingType.Items.Clear();
                //    cmbNumberingType.SelectedValue = "";
                //    txtNumberingSystem.Text = "";
                //}

                if (Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value) != 0)
                {
                    hdfShippingOUID.Value = "";
                    txtShippingOUCode.Text = "";
                    txtShippingOU.Text = "";
                }

                if (Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value) != 0)
                {
                    hdfShippingWHID.Value = "";
                    txtShippingWHCode.Text = "";
                    txtShippingWHDescription.Text = "";
                }

                Set_ShippingControls();
                ViewState["CompanyCode"] = txtCompanyCode.Text;
                Set_Focus_To_Next_Control(txtCompanyCode);
            }
        }

        protected void txtUOM_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem item = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;

            if (Convert.ToByte((item[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.ADHOC))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_UOMCode.ToString()), out My_DataRow);
            }
            else
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_UOMCode.ToString()), out My_DataRow, (sender as TextBox).Text, Convert.ToInt32((item[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text), false, true, BL_Common.Common.Enum_SituationID.None);
            }

            (item[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (item[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (item[pconst_grdItemInformation_UOM].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            (item[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["DecimalAllowed"].ToString() == "" ? "false" : My_DataRow["DecimalAllowed"].ToString());

            BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, Convert.ToBoolean((item[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked), pconst_grdItemInformation_RequestedQuantity, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);

            if ((item[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text == "")
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdItemInformation_UOM].Controls[0] as TextBox));
                }
            }
            else
            {
                if (Convert.ToByte((item[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.ADHOC))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdItemInformation_RequestedQuantity].Controls[0] as TextBox));
                }
                else
                {
                    if (Convert.ToByte((item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockTypeID].UniqueName].Controls[0] as RadComboBox).SelectedValue) != 0)
                    {
                        if (Convert.ToByte((item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockSubTypeID].UniqueName].Controls[0] as RadComboBox).SelectedValue) != 0)
                        {
                            if (Convert.ToByte((item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName].Controls[0] as RadComboBox).SelectedValue) != 0)
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdItemInformation_RequestedQuantity].Controls[0] as TextBox));
                            }
                            else
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName].Controls[0] as RadComboBox));
                            }
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockSubTypeID].UniqueName].Controls[0] as RadComboBox));
                        }
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockTypeID].UniqueName].Controls[0] as RadComboBox));
                    }
                }
            }

            ViewState["SearchComponentButtonClicked"] = false;
            hdfSearchComponent.Value = "";
        }

        #endregion

        #region imgbtn

        protected void imgbtnTransactionNumber_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtTransactionNumber_TextChange(sender, e);
        }

        protected void imgbtnReasonType_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtReasonTypeCode_TextChanged(sender, e);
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

        protected void imgbtnShippingWHCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtShippingWHCode_TextChanged(sender, e);
        }

        protected void imgbtnReceivingWHCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtReceivingWHCode_TextChanged(sender, e);
        }

        protected void imgbtnCompanyCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCompanyCode_TextChanged(sender, e);
        }

        protected void imgbtnRefDocNumber_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtRefDocNumber_TextChanged(sender, e);
        }

        #endregion

        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            try
            {
                Get_RefDocRelatedData();

                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["TransferRequestID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), false, Convert.ToByte(BL_Common.Common.Enum_SituationID.One));
                ViewState["SetReadOnlyColumn"] = true;
                ViewState["ProperReference_GetDetail"] = true;
                ViewState["RecordToBeDeleted"] = true;
                //rqfvRefDocNumber_GetDetail.Enabled = true;
                //rqfvRefDocType_GetDetail.Enabled = true;
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
            }
        }

        #region btnrdwinclose & btnSearch Component


        #region Search_For_NumberingSystem
        protected void Search_For_NumberingSystem(bool varFromOU)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_Main, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, 0, 0, true, true);
            if (varFromOU == true)
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_OrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfReceivingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOUID.Value), 0, 0, 0, true, true);
            }
            else
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_WareHouse, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, 0, 0, Convert.ToInt32(hdfReceivingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWHID.Value), 0, true, true);
            }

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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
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
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbNumberingType.ID, false);

                        if (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) != 0 && Convert.ToInt32(hdfReceivingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOUID.Value) != 0)
                        {
                            Search_For_NumberingSystem(true);
                        }
                        else if (Convert.ToInt32(hdfReceivingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWHID.Value) != 0)
                        {
                            Search_For_NumberingSystem(false);
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingOUCode);
                        }

                        if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(Request.QueryString["SSCID"]), (ViewState["MM_TTransferRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_Main);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForConfirmationMessage:
                    {
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Company"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtCompanyCode.ID, false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdItemInformation.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                Set_Grid_Value_From_DataSet(0, 0, false, 0);
                                txtCompanyCode_TextChanged(sender, e);
                            }
                            else
                            {
                                txtCompanyCode.Text = ViewState["CompanyCode"].ToString();
                            }
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                            ViewState["ConfirmationPostBack_Company"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_ReceivingOrgUnit"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtReceivingOUCode.ID, false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdItemInformation.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                Set_Grid_Value_From_DataSet(0, 0, false, 0);
                                txtReceivingOUCode_TextChanged(sender, e);
                            }
                            else
                            {
                                txtReceivingOUCode.Text = ViewState["ReceivingOUCode"].ToString();
                            }
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingOUCode);
                            ViewState["ConfirmationPostBack_ReceivingOrgUnit"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_ReceivingWarehouse"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtReceivingWHCode.ID, false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdItemInformation.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                Set_Grid_Value_From_DataSet(0, 0, false, 0);
                                txtReceivingWHCode_TextChanged(sender, e);
                            }
                            else
                            {
                                txtReceivingWHCode.Text = ViewState["ReceivingWHCode"].ToString();
                            }
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingWHCode);
                            ViewState["ConfirmationPostBack_ReceivingWarehouse"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_RefDocType"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbRefDocType.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                txtRefDocNumber.Text = "";
                                hdfRefDocID.Value = "";
                                hdfRefDocReferanceID.Value = "";
                                txtRefDocDate.Text = "";
                                if ((bool)ViewState["ScreenInEditMode"] == true)
                                {
                                    ViewState["RecordToBeDeleted"] = true;
                                }

                                ViewState["ProperReference_GetDetail"] = false;
                                cmbReferenceDocType_SelectedIndexChanged(sender, e);
                                // rqfvRefDocType_GetDetail.Enabled = false;
                                //  rqfvRefDocNumber_GetDetail.Enabled = false;
                            }
                            else
                            {
                                cmbRefDocType.SelectedValue = ViewState["RefDocType"].ToString();
                                //rqfvRefDocType_GetDetail.Enabled = true;
                                //   rqfvRefDocNumber_GetDetail.Enabled = true;
                            }
                            Set_Focus_To_Next_Control(cmbRefDocType);
                            ViewState["ConfirmationPostBack_RefDocType"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_RefDocNo"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtRefDocNumber.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                if ((bool)ViewState["ScreenInEditMode"] == true)
                                {
                                    ViewState["RecordToBeDeleted"] = true;
                                }
                                ViewState["ProperReference_GetDetail"] = false;
                                txtRefDocNumber_TextChanged(sender, e);
                            }
                            else
                            {
                                txtRefDocNumber.Text = ViewState["RefDocNumber"].ToString();
                            }
                            Set_Focus_To_Next_Control(txtRefDocNumber);
                            ViewState["ConfirmationPostBack_RefDocNo"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Save"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnSave.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                txtTransactionNumber.Text = ViewState["TransferRequestTransactionNumber"].ToString();
                                ViewState["Search_From_TextChange"] = true;
                                btnSearch_Click(sender, e);
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["TransferRequestTransactionNumber"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["TransferRequestTransactionNumber"];
                                }
                            }
                            else
                            {
                                Clear_Page_Control(true);
                                Set_Operation_Button();
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["TransferRequestTransactionNumber"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["TransferRequestTransactionNumber"];
                                }
                            }
                            ViewState["TransferRequestTransactionNumber"] = "";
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
                        if (varSearchComponent.Length > 1)
                        {
                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem:
                                    {
                                        if (varSearchComponent_Grid[2] == grdItemInformation.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdItemInformation_ItemCode)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ClassManagementID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_StandardCost].Controls[0] as RadNumericTextBox);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, (e1.Item as GridEditableItem), Convert.ToBoolean(((e1.Item as GridEditableItem)[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked), pconst_grdItemInformation_RequestedQuantity, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);

                                                if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox));
                                                }
                                                else
                                                {
                                                    int variable = BL_Common.Form_Common_Method.MM_GetItemClosingStock(Session, Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text), objLogin_Information.LoginReferenceID,
                                                    objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfReceivingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOUID.Value), 4);
                                                    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ClosingStock].Controls[0] as RadNumericTextBox).Text = variable.ToString();
                                                    if ((((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text) != "")
                                                    {
                                                        if (Convert.ToByte(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).SelectedValue) != 0)
                                                        {
                                                            if (Convert.ToByte(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue) != 0)
                                                            {
                                                                if (Convert.ToByte(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue) != 0)
                                                                {
                                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_RequestedQuantity].Controls[0] as TextBox));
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
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox);
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox);
                                                        }
                                                    }
                                                    BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session, grdItemInformation, ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemCode].UniqueName].Controls[0] as TextBox).Text, ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).Text);

                                                }
                                                hdfSearchComponent.Value = "";
                                            }
                                            Session["grdItemInformation_Row"] = null;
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

                                                    BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, (e1.Item as GridEditableItem), Convert.ToBoolean(((e1.Item as GridEditableItem)[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked), pconst_grdItemInformation_RequestedQuantity, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);

                                                    if ((((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text) != "")
                                                    {
                                                        if (Convert.ToByte(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.ADHOC))
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_RequestedQuantity].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            if (Convert.ToByte(((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockTypeID].UniqueName].Controls[0] as RadComboBox).SelectedValue) != 0)
                                                            {
                                                                if (Convert.ToByte(((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockSubTypeID].UniqueName].Controls[0] as RadComboBox).SelectedValue) != 0)
                                                                {
                                                                    if (Convert.ToByte(((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName].Controls[0] as RadComboBox).SelectedValue) != 0)
                                                                    {
                                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_RequestedQuantity].Controls[0] as TextBox));
                                                                    }
                                                                    else
                                                                    {
                                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockStatusID].UniqueName].Controls[0] as RadComboBox));
                                                                    }
                                                                }
                                                                else
                                                                {
                                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockSubTypeID].UniqueName].Controls[0] as RadComboBox));
                                                                }
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StockTypeID].UniqueName].Controls[0] as RadComboBox));
                                                            }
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
                                                Session["grdItemInformation_Row"] = null;
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_Main:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_OrganizationUnit:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_WareHouse:
                                    {
                                        if (varSearchComponent[2].ToString() == txtTransactionNumber.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfTransactionNumber);
                                            varControlArrayList.Add(txtTransactionNumber);
                                            //varControlArrayList.Add(txtTransactionDate);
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

                                            if (txtCompanyCode.Text != "")
                                            {
                                                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_WareHouse, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, Convert.ToInt32(hdfReceivingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWHID.Value), 0, true, true);
                                                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                {
                                                    Set_Numbering_System_ViewState();
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                                                }
                                            }
                                            else
                                            {
                                                cmbNumberingType.Items.Clear();
                                                txtNumberingSystem.Text = "";
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                                            }
                                            //else
                                            //{
                                            //    ViewState["AutomaticNumberingSystem"] = false;
                                            //    lblTransactionNumber.Font.Bold = true;
                                            //    lblTransactionNumber.Font.Italic = true;
                                            //    rqfvTransactionnumber.Enabled = true;
                                            //    cmbNumberingType.Items.Clear();
                                            //    cmbNumberingType.SelectedValue = "";
                                            //    txtNumberingSystem.Text = "";
                                            //}

                                            if (Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value) != 0)
                                            {
                                                hdfShippingOUID.Value = "";
                                                txtShippingOUCode.Text = "";
                                                txtShippingOU.Text = "";
                                            }

                                            if (Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value) != 0)
                                            {
                                                hdfShippingWHID.Value = "";
                                                txtShippingWHCode.Text = "";
                                                txtShippingWHDescription.Text = "";
                                            }

                                            Set_ShippingControls();
                                            ViewState["CompanyCode"] = txtCompanyCode.Text;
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

                                            // BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            ViewState["ReceivingOUCode"] = txtReceivingOUCode.Text;

                                            if (hdfReceivingOUID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_OrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfReceivingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOUID.Value), 0, 0, 0, true, true);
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
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingOUCode);
                                            }

                                            if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_OrganizationUnit), (ViewState["MM_TTransferRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                            {
                                                Set_Operation_Button();
                                            }

                                            Set_ReceivingControls();

                                            Set_Focus_To_Next_Control(txtReceivingOUCode);
                                        }
                                        
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_Without_UserAccess:
                                    {
                                        if (varSearchComponent[2].ToString() == txtShippingOUCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfShippingOUID);
                                            varControlArrayList.Add(txtShippingOUCode);
                                            varControlArrayList.Add(txtShippingOU);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            ViewState["ShippingOUCode"] = txtShippingOUCode.Text;

                                            //if (hdfShippingOUID.Value != "")
                                            //{
                                            //    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_OrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value), 0, 0, 0, true, true);
                                            //    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                            //    {
                                            //        Set_Numbering_System_ViewState();
                                            //    }
                                            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionNumber);
                                            //}
                                            //else
                                            //{
                                            //    cmbNumberingType.Items.Clear();
                                            //    txtNumberingSystem.Text = "";
                                            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShippingOUCode);
                                            //}

                                            //if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_OrganizationUnit), (ViewState["MM_TTransferRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                            //{
                                            //    Set_Operation_Button();
                                            //}
                                            Set_ShippingControls();

                                            Set_Focus_To_Next_Control(txtShippingOUCode);
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse:
                                    {
                                        if (varSearchComponent[2].ToString() == txtReceivingWHCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfReceivingWHID);
                                            varControlArrayList.Add(txtReceivingWHCode);
                                            varControlArrayList.Add(txtReceivingWH);
                                            varControlArrayList.Add(hdfWarehouseCalendarStartingDate);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_6, varSearchComponent.Length);

                                            ViewState["ReceivingWHCode"] = txtReceivingWHCode.Text;

                                            if (hdfReceivingWHID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_WareHouse, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, Convert.ToInt32(hdfReceivingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWHID.Value), 0, true, true);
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
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingWHCode);
                                            }

                                            if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_WareHouse), (ViewState["MM_TTransferRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                            {
                                                Set_Operation_Button();
                                            }

                                            Set_ReceivingControls();
                                            if (Convert.ToInt32(hdfReceivingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWHID.Value) != 0)
                                            {
                                                rqfvReceivingOUCode.Enabled = false;
                                            }
                                            else
                                            {
                                                rqfvReceivingOUCode.Enabled = true;
                                            }
                                            Set_Focus_To_Next_Control(txtReceivingWHCode);
                                        }
                                        if (varSearchComponent[2].ToString() == txtShippingWHCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfShippingWHID);
                                            varControlArrayList.Add(txtShippingWHCode);
                                            varControlArrayList.Add(txtShippingWHDescription);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            Set_ShippingControls();

                                            if (Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value) != 0)
                                            {
                                                rqfvShippingOUCode.Enabled = false;
                                            }
                                            else
                                            {
                                                rqfvShippingOUCode.Enabled = true;
                                            }

                                            Set_Focus_To_Next_Control(txtShippingWHCode);
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype:
                                    {
                                        if (varSearchComponent[2].ToString() == txtReasonTypeCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfReasonTypeID);
                                            varControlArrayList.Add(txtReasonTypeCode);
                                            varControlArrayList.Add(txtReasonType);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfReasonTypeID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReasonTypeCode);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemRequest:
                                    {
                                        if (varSearchComponent[2].ToString() == txtRefDocNumber.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfRefDocID);
                                            varControlArrayList.Add(hdfRefDocReferanceID);
                                            varControlArrayList.Add(txtRefDocNumber);
                                            varControlArrayList.Add(txtRefDocDate);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                            if (txtRefDocNumber.Text != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumber);
                                            }
                                            ViewState["RefDocNumber"] = txtRefDocNumber.Text;
                                            txtRefDocDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtRefDocDate.Text)).ToShortDateString());
                                            if (Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value) != 0)
                                            {
                                                ViewState["ProperReference_GetDetail"] = false;
                                            }
                                        }
                                    }
                                    break;
                            }
                        }

                        Session[BL_Common.Common.Const_Search_Component_Session] = null;
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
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
            }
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

                if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_OrganizationUnit))
                {
                    txtReceivingWHCode.ReadOnly = true;
                    imgbtnReceivingWHCode.Enabled = false;
                }
                else if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_WareHouse))
                {
                    txtReceivingOUCode.ReadOnly = true;
                    imgbtnReceivingOUCode.Enabled = false;
                }

                //if (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) != 0)
                //{
                //    if (varSearchNumberingSystem == true)
                //    {
                //        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_Main, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, Convert.ToInt32(hdfReceivingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWHID.Value), 0, true, true);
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

                Set_Focus_To_Next_Control(txtCompanyCode);
            }
            else if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                txtCompanyCode.Text = objLogin_Information.LoginCompanyCode;
                txtCompany.Text = objLogin_Information.LoginCompany;
                hdfCompanyID.Value = objLogin_Information.LoginCompanyID.ToString();

                txtReceivingOUCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                txtReceivingOU.Text = objLogin_Information.LoginOrganizationUnit;
                hdfReceivingOUID.Value = objLogin_Information.LoginOrganizationUnitID.ToString();
                hdfOUCalendarStartingDate.Value = objLogin_Information.LoginOUCalenderStartingDate.ToString();

                txtCompanyCode.ReadOnly = true;
                imgbtnCompanyCode.Enabled = false;

                txtReceivingOUCode.ReadOnly = true;
                imgbtnReceivingOUCode.Enabled = false;

                txtReceivingWHCode.ReadOnly = true;
                imgbtnReceivingWHCode.Enabled = false;
                //$$$$rqfvWarehouseCode.Enabled = false;

                if (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) != 0)
                {
                    if (varSearchNumberingSystem == true)
                    {
                        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_OrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfReceivingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOUID.Value), 0, 0, 0, true, true);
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
                    if (Convert.ToInt32(hdfReceivingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOUID.Value) != 0)
                    {
                        //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, true, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, txtSalesOrganizationCode.Text.Trim(), false, true, txtSalesOrganizationCode.ID, out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfReceivingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOUID.Value), 0, "", false, true, BL_Common.Common.Enum_SituationID.None);

                        //hdfSalesOrganizationID.Value = My_DataRow["ID"].ToString();
                        //txtSalesOrganizationCode.Text = My_DataRow["Code"].ToString();
                        //txtSalesOrganization.Text = My_DataRow["Description"].ToString();
                        //BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtSalesOrganizationCode.ID, txtReceivingOUCode.ID, true);

                        //hdfDistributionChannelID.Value = My_DataRow["DistributionChannelID"].ToString();
                        //txtDistributionChannelCode.Text = My_DataRow["DistributionChannelCode"].ToString();
                        //txtDistributionChannel.Text = My_DataRow["DistributionChannel"].ToString();
                        //BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtDistributionChannelCode.ID, txtReceivingOUCode.ID, true);

                        hdfReceivingWHID.Value = "";
                        txtReceivingWHCode.Text = "";
                        txtReceivingWH.Text = "";
                        hdfWarehouseCalendarStartingDate.Value = "";
                        ViewState["SockIsManagedInSubDivision"] = false;
                        txtReceivingWHCode.ReadOnly = true;
                        imgbtnReceivingWHCode.Enabled = false;
                        //$$$$rqfvWarehouseCode.Enabled = false;
                        BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtReceivingWHCode.ID, txtReceivingOUCode.ID, true);

                    }
                    //$$$$SetGridControls();
                    BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, grdItemInformation.ID, txtReceivingOUCode.ID, true);


                }
                Set_Focus_To_Next_Control(txtReceivingOUCode);
            }
            else if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Warehouse_User))
            {
                //txtReceivingWHCode.Text = objLogin_Information.LoginWarehouseCode;
                //txtReceivingWH.Text = objLogin_Information.LoginWarehouse;
                //hdfReceivingWHID.Value = objLogin_Information.LoginWarehouseID.ToString();
                //hdfWarehouseCalendarStartingDate.Value = objLogin_Information.LoginWHCalenderStartingDate.ToString();

                txtReceivingOUCode.ReadOnly = true;
                imgbtnReceivingOUCode.Enabled = false;
                //$$$$rqfvOrganizationUnitCode.Enabled = false;

                if (Convert.ToInt32(hdfReceivingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWHID.Value) != 0)
                {
                    rqfvReceivingOUCode.Enabled = false;
                }
                else
                {
                    rqfvReceivingOUCode.Enabled = true;
                }

                if (varSearchNumberingSystem == true)
                {
                    if (hdfCompanyID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType && hdfCompanyID.Value != "")
                    {
                        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_WareHouse, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, Convert.ToInt32(hdfReceivingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWHID.Value), 0, true, true);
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
                txtReceivingWHCode.ReadOnly = true;
                imgbtnReceivingWHCode.Enabled = false;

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

                txtReceivingOUCode.Text = "";
                txtReceivingOU.Text = "";
                hdfReceivingOUID.Value = "";
                hdfOUCalendarStartingDate.Value = "";

                txtReceivingWHCode.Text = "";
                txtReceivingWH.Text = "";
                hdfReceivingWHID.Value = "";
                hdfWarehouseCalendarStartingDate.Value = "";
                ViewState["SockIsManagedInSubDivision"] = false;
                txtCompanyCode.ReadOnly = false;
                imgbtnCompanyCode.Enabled = true;
                txtReceivingOUCode.ReadOnly = false;
                imgbtnReceivingOUCode.Enabled = true;
                txtReceivingWHCode.ReadOnly = false;
                imgbtnReceivingWHCode.Enabled = true;

                cmbNumberingType.Items.Clear();
                txtNumberingSystem.Text = "";

                Set_Focus_To_Next_Control(txtCompanyCode);
            }
        }

        #endregion

        #region Set_Default_Values_In_Controls

        public void Set_Default_Values_In_Controls(bool varSearchNumberingSystem)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //txtTransactionDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate).ToShortDateString());
            dtpTransactionDate.SelectedDate = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate).ToShortDateString()));
            //txtEntryDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate).ToShortDateString());
            dtpEntryDate.SelectedDate = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate).ToShortDateString()));

            //Set_Calendar_Property(txtTransactionDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));
            //Set_Calendar_Property(txtEntryDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));

            cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
            if (Convert.ToInt16(Request.QueryString["SSCID"]) == (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_OrganizationUnit)
            {
                cmbRefDocType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_Main, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_softwaresubcomponent_refdoctype);
            }
            ReferenceDocType_Change();
            SetLoginOrgUnitWarehouseDetail(varSearchNumberingSystem);
        }

        #endregion

        #region Numbering_Type_Defined

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Numbering_Type_Defined()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (cmbNumberingType.Items.Count == BL_Common.Common.Const_Numberingsystem_ItemCount)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumberingSystemNotExists]["Description"].ToString());
                if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingOUCode);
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

        #endregion

        private void Set_ShippingControls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfShippingOUID.Value != "" && hdfShippingOUID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                hdfShippingWHID.Value = "";
                txtShippingWHCode.Text = "";
                txtShippingWHDescription.Text = "";
                txtShippingWHCode.ReadOnly = true;
                imgbtnShippingWHCode.Enabled = false;
                if (objLogin_Information.LoginRoleTypeID != (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User)
                {
                    txtShippingOUCode.ReadOnly = false;
                    imgbtnShippingOUCode.Enabled = true;
                }
                lblShippingOUCode.Font.Bold = true;
                lblShippingWHCode.Font.Bold = false;
            }
            else if (hdfShippingWHID.Value != "" && hdfShippingWHID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                hdfShippingOUID.Value = "";
                txtShippingOUCode.Text = "";
                txtShippingOU.Text = "";
                txtShippingOUCode.ReadOnly = true;
                imgbtnShippingOUCode.Enabled = false;
                if (objLogin_Information.LoginRoleTypeID != (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Warehouse_User)
                {
                    txtShippingWHCode.ReadOnly = false;
                    imgbtnShippingWHCode.Enabled = true;
                }
                lblShippingOUCode.Font.Bold = false;
                lblShippingWHCode.Font.Bold = true;
            }
            else
            {
                hdfShippingWHID.Value = "";
                txtShippingWHCode.Text = "";
                txtShippingWHDescription.Text = "";
                txtShippingWHCode.ReadOnly = false;
                imgbtnShippingWHCode.Enabled = true;

                lblShippingOUCode.Font.Bold = false;
                lblShippingWHCode.Font.Bold = false;

                hdfShippingOUID.Value = "";
                txtShippingOUCode.Text = "";
                txtShippingOU.Text = "";
                txtShippingOUCode.ReadOnly = false;
                imgbtnShippingOUCode.Enabled = true;
            }
        }

        private void Set_ReceivingControls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfReceivingOUID.Value != "" && hdfReceivingOUID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                hdfReceivingWHID.Value = "";
                txtReceivingWHCode.Text = "";
                txtReceivingWH.Text = "";
                txtReceivingWHCode.ReadOnly = true;
                imgbtnReceivingWHCode.Enabled = false;
                if (objLogin_Information.LoginRoleTypeID != (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User)
                {
                    txtReceivingOUCode.ReadOnly = false;
                    imgbtnReceivingOUCode.Enabled = true;
                }
                lblReceivingOUCode.Font.Bold = true;
                lblReceivingWHCode.Font.Bold = false;
            }
            else if (hdfReceivingWHID.Value != "" && hdfReceivingWHID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                hdfReceivingOUID.Value = "";
                txtReceivingOUCode.Text = "";
                txtReceivingOU.Text = "";
                txtReceivingOUCode.ReadOnly = true;
                imgbtnReceivingOUCode.Enabled = false;
                if (objLogin_Information.LoginRoleTypeID != (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Warehouse_User)
                {
                    txtReceivingWHCode.ReadOnly = false;
                    imgbtnReceivingWHCode.Enabled = true;
                }
                lblReceivingOUCode.Font.Bold = false;
                lblReceivingWHCode.Font.Bold = true;
            }
            else
            {
                hdfReceivingWHID.Value = "";
                txtReceivingWHCode.Text = "";
                txtReceivingWH.Text = "";
                txtReceivingWHCode.ReadOnly = false;
                imgbtnReceivingWHCode.Enabled = true;

                lblReceivingOUCode.Font.Bold = false;
                lblReceivingWHCode.Font.Bold = false;

                hdfReceivingOUID.Value = "";
                txtReceivingOUCode.Text = "";
                txtReceivingOU.Text = "";
                txtReceivingOUCode.ReadOnly = false;
                imgbtnReceivingOUCode.Enabled = true;
            }
            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User))
            {

                if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_OrganizationUnit))
                {
                    txtReceivingWHCode.ReadOnly = true;
                    imgbtnReceivingWHCode.Enabled = false;
                }
                else if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_WareHouse))
                {
                    txtReceivingOUCode.ReadOnly = true;
                    imgbtnReceivingOUCode.Enabled = false;
                }
            }
        }

        private void Set_Numbering_System_ViewState()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            txtNumberingSystem.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
            if (cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ViewState["AutomaticNumberingSystem"] = false;
                lblTransactionNumber.Font.Bold = true;
                lblTransactionNumber.Font.Italic = true;
                rqfvTransactionnumber.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
            }
            else if (Convert.ToInt32(cmbNumberingType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))
            {
                ViewState["AutomaticNumberingSystem"] = false;
                rqfvTransactionnumber.Enabled = true;
                lblTransactionNumber.Font.Bold = true;
                lblTransactionNumber.Font.Italic = true;
                Set_Focus_To_Next_Control(cmbNumberingType);
            }
            else
            {
                hdfEffectiveFrom.Value = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text;
                hdfEffectiveTo.Value = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text;
                ViewState["AutomaticNumberingSystem"] = true;
                rqfvTransactionnumber.Enabled = false;
                lblTransactionNumber.Font.Bold = false;
                lblTransactionNumber.Font.Italic = false;
                Set_Focus_To_Next_Control(cmbNumberingType);
            }
        }

        protected void cmbReferenceDocType_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if ((Convert.ToBoolean(ViewState["ProperReference_GetDetail"]) == true) && (ViewState["MM_TTransferRequest_Detail"] as DataSet).Tables[0].Rows.Count > 0)
            //{
            //    BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Changing_Reference_Document]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
            //    ViewState["ConfirmationPostBack_RefDocType"] = true;
            //    return;
            //}
            //else
            //{
            //    ReferenceDocType_Change();
            //    Set_Focus_To_Next_Control(sender as Control);
            //    ViewState["RefDocType"] = cmbRefDocType.SelectedValue;
            //}
        }

        private void Get_RefDocRelatedData()
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if ((Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemRequest)) && (Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value) != 0))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemRequest, txtRefDocNumber.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNumber.ID, out My_DataRow, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginWarehouseID, Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value), Convert.ToInt32(hdfRefDocReferanceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferanceID.Value), 0, txtRefDocNumber.Text.Trim(), 0, BL_Common.Common.Enum_SituationID.Three);

                if (objLogin_Information.LoginRoleTypeID == (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Company_User)
                {
                    hdfReceivingOUID.Value = My_DataRow["OrganizationUnitID"].ToString();
                    txtReceivingOUCode.Text = My_DataRow["OrganizationUnitCode"].ToString();
                    txtReceivingOU.Text = My_DataRow["OrganizationUnit"].ToString();
                    hdfOUCalendarStartingDate.Value = My_DataRow["OUCalendarStartingDate"].ToString();

                    if (hdfReceivingOUID.Value != "" && hdfReceivingOUID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TTransferRequest_OrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfReceivingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOUID.Value), 0, 0, 0, true, true);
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
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingOUCode);
                    }

                    ViewState["ReceivingOUCode"] = txtReceivingOUCode.Text;
                    ViewState["ReceivingWHCode"] = txtReceivingWHCode.Text;
                }

                if (objLogin_Information.LoginRoleTypeID == (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Warehouse_User)
                {
                    hdfCompanyID.Value = My_DataRow["CompanyID"].ToString();
                    txtCompanyCode.Text = My_DataRow["CompanyCode"].ToString();
                    txtCompany.Text = My_DataRow["Company"].ToString();

                    ViewState["CompanyCode"] = txtCompanyCode.Text;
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
                // rqfvRefDocNumber.Enabled = false;

                if (Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value) != 0)
                {
                    txtRefDocDate.Text = "";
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
                // rqfvRefDocNumber.Enabled = true;

                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemRequest, txtRefDocNumber, txtRefDocNumber.ID, imgbtnRefDocNumber.ID, "", 0, "");
            }
        }

        private void Sett_RefDocRelatedControls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemRequest))
            {
                txtReceivingOUCode.ReadOnly = true;
                imgbtnReceivingOUCode.Enabled = false;

                txtReceivingWHCode.ReadOnly = true;
                imgbtnReceivingWHCode.Enabled = false;

                txtCompanyCode.ReadOnly = true;
                imgbtnCompanyCode.Enabled = false;

                if (Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value) != 0)
                {
                    txtShippingOUCode.ReadOnly = false;
                    imgbtnShippingOUCode.Enabled = true;

                    txtShippingWHCode.ReadOnly = true;
                    imgbtnShippingWHCode.Enabled = false;
                }
                else if (Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value) != 0)
                {
                    txtShippingWHCode.ReadOnly = true;
                    imgbtnShippingWHCode.Enabled = false;

                    txtShippingOUCode.ReadOnly = false;
                    imgbtnShippingOUCode.Enabled = true;
                }
                else
                {
                    txtShippingOUCode.ReadOnly = false;
                    imgbtnShippingOUCode.Enabled = true;

                    txtShippingWHCode.ReadOnly = false;
                    imgbtnShippingWHCode.Enabled = true;
                }
            }
            else
            {
                if (objLogin_Information.LoginRoleTypeID == (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Warehouse_User)
                {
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

                if (Convert.ToInt32(hdfReceivingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOUID.Value) != 0)
                {
                    if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true)
                    {
                        txtReceivingOUCode.ReadOnly = true;
                        imgbtnReceivingOUCode.Enabled = false;
                    }
                    else
                    {
                        if (objLogin_Information.LoginRoleTypeID != (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User)
                        {
                            txtReceivingOUCode.ReadOnly = false;
                            imgbtnReceivingOUCode.Enabled = true;
                        }
                    }

                    txtReceivingWHCode.ReadOnly = true;
                    imgbtnReceivingWHCode.Enabled = false;
                }
                else if (Convert.ToInt32(hdfReceivingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWHID.Value) != 0)
                {
                    if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true)
                    {
                        txtReceivingWHCode.ReadOnly = true;
                        imgbtnReceivingWHCode.Enabled = false;
                    }
                    else
                    {
                        if (objLogin_Information.LoginRoleTypeID != (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Warehouse_User)
                        {
                            txtReceivingWHCode.ReadOnly = false;
                            imgbtnReceivingWHCode.Enabled = true;
                        }
                    }


                    txtReceivingOUCode.ReadOnly = true;
                    imgbtnReceivingOUCode.Enabled = false;
                }
                else
                {
                    txtReceivingOUCode.ReadOnly = false;
                    imgbtnReceivingOUCode.Enabled = true;

                    txtReceivingWHCode.ReadOnly = false;
                    imgbtnReceivingWHCode.Enabled = true;
                }

                if (Convert.ToInt32(hdfShippingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingOUID.Value) != 0)
                {
                    txtShippingOUCode.ReadOnly = false;
                    imgbtnShippingOUCode.Enabled = true;

                    txtShippingWHCode.ReadOnly = true;
                    imgbtnShippingWHCode.Enabled = false;
                }
                else if (Convert.ToInt32(hdfShippingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShippingWHID.Value) != 0)
                {
                    txtShippingWHCode.ReadOnly = true;
                    imgbtnShippingWHCode.Enabled = false;

                    txtShippingOUCode.ReadOnly = false;
                    imgbtnShippingOUCode.Enabled = true;
                }
                else
                {
                    txtShippingOUCode.ReadOnly = false;
                    imgbtnShippingOUCode.Enabled = true;

                    txtShippingWHCode.ReadOnly = false;
                    imgbtnShippingWHCode.Enabled = true;
                }
            }
        }

        protected void cmbNumberingType_SelectedIndexChanged(object sender, EventArgs e)
        {
            Set_Numbering_System_ViewState();
        }

        protected void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            Status_Changed();
            Set_Focus_To_Next_Control(cmbStatus);
        }
        protected void cmbStockType_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridEditableItem item = (sender as RadComboBox).NamingContainer as GridEditableItem;
            BL_Common.Grid_Common_Function.Set_StockSubType(item, Convert.ToByte((item[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).SelectedValue), pconst_grdItemInformation_StockSubTypeID);
            (item[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, item[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox);
        }

        #region Set_Default_ShortCloseReason()

        private void Set_Default_ShortCloseReason()
        {
            objWS_Admin = new WS_DentaSoft.WS_Admin();
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            //BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            //SearchResult = objWS_Admin.Admin_UserDefineCode_QuickSearch(0, BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferRequest_ShortCloseReason_OU, "", true, true, Convert.ToByte(BL_Common.Common.Enum_SituationID.One), out  SQL_MyDataAdapter, out Sql_MyDataSet);
            //if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            //{
            //    hdfReasonTypeID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[0]["UserDefineTypeID"].ToString();
            //    txtReasonTypeCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[0]["Code"].ToString();
            //    txtReasonType.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TTransferRequest].Rows[0]["Description"].ToString();
            //}
            //else
            //{
            //    hdfReasonTypeID.Value = "";
            //    txtReasonTypeCode.Text = "";
            //    txtReasonType.Text = "";
            //}
        }

        #endregion

        private void Status_Changed()
        {
            if (Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.ShortClose))
            {
                rqfvReasonType.Enabled = true;
                lblReasonType.Font.Bold = true;
                txtReasonTypeCode.ReadOnly = false;
                imgbtnReasonType.Enabled = true;
                if (Convert.ToInt32(hdfReasonTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReasonTypeID.Value) == 0)
                {
                    Set_Default_ShortCloseReason();
                }
            }
            else
            {
                rqfvReasonType.Enabled = false;
                lblReasonType.Font.Bold = false;
                txtReasonTypeCode.ReadOnly = true;
                imgbtnReasonType.Enabled = false;
                txtReasonTypeCode.Text = "";
                txtReasonType.Text = "";
                hdfReasonTypeID.Value = "";
            }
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
                    // Set_Calendar_Property(sender as TextBox, varSelectedDate);
                }
            }
            catch
            {
                (sender as TextBox).Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                throw;
            }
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
                    ajxmngr.Alert((ViewState["MM_TTransferRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingOUCode);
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

                    if (strFileName.Remove(strFileName.LastIndexOf("."), 5) != "TransferRequestItems")
                    {
                        ajxmngr.Alert("File name is not same as dowloaded file name.");
                        return;
                    }

                    if (varFileExt.ToLower() == ".xlsx")
                    {
                        strFileType = ".xls";//".xlsx";
                        strFileName = strFileName.Remove(strFileName.LastIndexOf("."), 4) + ".xls";// ".xlsx";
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


                    //Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["TransferRequestID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), false, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                    //objWS_Admin = new WS_DentaSoft.WS_Admin();
                    ds_result = objWS_MaterialManagement.MM_TTransferRequest_Import_Information
                                (ViewState["strFileType"].ToString(), ViewState["strNewPath"].ToString(),
                                 Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value),
                                 Convert.ToInt32(hdfReceivingOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingOUID.Value),
                                 0, 0, 0, "", 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Seven));


                    if (ds_result != null && ds_result.Tables[0].Rows.Count > 0)
                    {
                        if (ds_result == null || ds_result.Tables[1].Rows.Count == 0)
                        {
                            ViewState["MM_TTransferRequest_Detail"] = ds_result;
                            ViewState["MM_TTransferRequest_Detail_Original"] = ds_result.Copy();
                            BL_Common.Grid_Common_Function.Clear_Grid(grdItemInformation);
                            grdItemInformation.DataSource = (DataSet)ViewState["MM_TTransferRequest_Detail"];
                            grdItemInformation.DataBind();

                            ViewState["MM_TTransferRequest_UploadErrorDetails"] = ds_result.Tables[1];
                            lnkbtnViewErrorDetails.Visible = false;
                        }
                        else
                        {
                            ds_result.Tables[0].Rows.Clear();
                            ViewState["MM_TTransferRequest_Detail"] = ds_result;
                            ViewState["MM_TTransferRequest_Detail_Original"] = ds_result.Copy();
                            BL_Common.Grid_Common_Function.Clear_Grid(grdItemInformation);
                            grdItemInformation.DataSource = (DataSet)ViewState["MM_TTransferRequest_Detail"];
                            grdItemInformation.DataBind();

                            ViewState["MM_TTransferRequest_UploadErrorDetails"] = ds_result.Tables[1];
                            lnkbtnViewErrorDetails.Visible = true;
                            ajxmngr.Alert("Incorrect data found in file.");
                        }
                    }
                    else
                    {
                        ds_result.Tables[0].Rows.Clear();
                        ViewState["MM_TTransferRequest_Detail"] = ds_result;
                        ViewState["MM_TTransferRequest_Detail_Original"] = ds_result.Copy();
                        BL_Common.Grid_Common_Function.Clear_Grid(grdItemInformation);
                        grdItemInformation.DataSource = (DataSet)ViewState["MM_TTransferRequest_Detail"];
                        grdItemInformation.DataBind();

                        if (ds_result == null || ds_result.Tables[1].Rows.Count > 0)
                        {
                           

                            ViewState["MM_TTransferRequest_UploadErrorDetails"] = ds_result.Tables[1];
                            lnkbtnViewErrorDetails.Visible = true;
                            ajxmngr.Alert("Incorrect data found in file.");
                        }
                        else
                        {                        
                            ds_result.Tables[1].Rows.Clear();                         
                            ViewState["MM_TTransferRequest_UploadErrorDetails"] = ds_result.Tables[1];
                            lnkbtnViewErrorDetails.Visible = false;
                            ajxmngr.Alert("No Records Found.");
                        }

                    }

                    

                    //if(ds_result != null && ds_result.Tables[1].Rows.Count > 0)
                    //{
                    //    ViewState["MM_TTransferRequest_UploadErrorDetails"] = ds_result.Tables[1];
                    //    lnkbtnViewErrorDetails.Visible = true;
                    //}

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
            grdUploadErrorDetails.DataSource = (DataTable)ViewState["MM_TTransferRequest_UploadErrorDetails"];
            grdUploadErrorDetails.DataBind();
            tltpImportErrorDetails.Show();
        }
        //End...Srinivas

        //private void Set_Calendar_Property(object sender, DateTime varDate)
        //{
        //    if ((sender as TextBox).ID == txtTransactionDate.ID)
        //    {
        //        calTransactionDate.VisibleDate = varDate;
        //        calTransactionDate.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == txtEntryDate.ID)
        //    {
        //        calEntryDate.VisibleDate = varDate;
        //        calEntryDate.SelectedDate = varDate;
        //    }
        //}


        //protected void calTransactionDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceTransactionDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, calTransactionDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(txtTransactionDate);
        //}

        //protected void calEntryDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceEntryDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, calEntryDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(txtEntryDate);
        //}

    }
}

