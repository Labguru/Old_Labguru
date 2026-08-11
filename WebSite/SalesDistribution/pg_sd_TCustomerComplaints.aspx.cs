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
    public partial class pg_sd_TCustomerComplaints : System.Web.UI.Page
    {
        //*** Replace SD_tcustomercomplaintdetail With the your table name
        //*** Replace WS_SalesDistribution With Your Module Name
        //*** Add Form related Message In Table.

        #region Varibles_Declaration

        const byte pconstDataSet_Table_SD_TcustomerComplaints = 0;
        const byte pconstDataSet_Table_pconstDataSet_Table_SD_TcustomerComplaints = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_MaterialManagement objWS_MaterialManagement;
        WS_DentaSoft.WS_Admin objWS_Admin;
        // WS_MetaCube.WS_Logistic objWS_Logistic;
        WS_MetaCube.WS_SalesDistribution objWS_SalesDistribution;
        WS_DentaSoft.WS_Common objWS_Common;
        WS_DentaSoft.WS_Reports objWS_Report;

        int pvarDataSet_RowCounter;

        const string pconst_grdItemInformation_Edit = "Edit";
        const string pconst_grdItemInformation_Delete = "Delete";
        const string pconst_grdItemInformation_CustomerComplaintDetailID = "CustomerComplaintDetailID";
        const string pconst_grdItemInformation_ReferenceID = "ReferenceID";
        const string pconst_grdItemInformation_CustomerComplaintID = "CustomerComplaintID";
        const string pconst_grdItemInformation_ModuleDetailID = "RefDocDetailID";
        const string pconst_grdItemInformation_ModuleReferenceID = "RefDocReferenceID";
        const string pconst_grdItemInformation_SerialNo = "SerialNo";
        const string pconst_grdItemInformation_ItemNatureID = "ItemNatureID#";
        const string pconst_grdItemInformation_ItemNature = "ItemNature";
        const string pconst_grdItemInformation_ItemID = "ItemID#";
        const string pconst_grdItemInformation_ItemID_nonComp = "ItemID";
        const string pconst_grdItemInformation_ItemCode = "ItemCode";
        const string pconst_grdItemInformation_Item = "Item#";
        const string pconst_grdItemInformation_Item_nonComp = "Item";
        const string pconst_grdItemInformation_Item1 = "Item1#";
        const string pconst_grdItemInformation_UOMID = "UOMID#";
        const string pconst_grdItemInformation_UOMCode = "UOMCode@";
        const string pconst_grdItemInformation_UOM = "UOM$";
        const string pconst_grdItemInformation_DecimalAllowed = "DecimalAllowed";
        const string pconst_grdItemInformation_StockTypeID = "StockTypeID";
        const string pconst_grdItemInformation_StockType = "StockType";
        const string pconst_grdItemInformation_StockSubTypeID = "StockSubTypeID";
        const string pconst_grdItemInformation_StockSubType = "StockSubType";
        const string pconst_grdItemInformation_StockStatusID = "StockStatusID";
        const string pconst_grdItemInformation_StockStatus = "StockStatus";
        const string pconst_grdItemInformation_RefDocUnits = "RefDocUnits";
        const string pconst_grdItemInformation_Units = "Units#";
        const string pconst_grdItemInformation_ComplainTypeUserDefineTypeID = "ComplainTypeUserDefineTypeID";
        const string pconst_grdItemInformation_ComplainTypeUserDefineTypeCode = "ComplainTypeUserDefineTypeCode@";
        const string pconst_grdItemInformation_ComplainTypeUserDefineType = "ComplainTypeUserDefineType";
        const string pconst_grdItemInformation_CriticalityID = "CriticalityID#";
        const string pconst_grdItemInformation_Criticality = "Criticality";
        const string pconst_grdItemInformation_ProblemSinceDate = "ProblemSinceDate";
        const string pconst_grdItemInformation_SalePersonEmployeeID = "SalePersonEmployeeID";
        const string pconst_grdItemInformation_SalePersonEmployeeCode = "SalePersonEmployeeCode@";
        const string pconst_grdItemInformation_SalePersonEmployee = "SalePersonEmployee$$";
        const string pconst_grdItemInformation_RefDocLineNo = "RefDocLineNo";
        const string pconst_grdItemInformation_Remark = "Remark";
        const string pconst_grdItemInformation_Remark1 = "Remark1";
        const string pconst_grdItemInformation_Createdby = "Createdby";
        const string pconst_grdItemInformation_CreationDate = "CreationDate";
        const string pconst_grdItemInformation_ModifyBy = "ModifyBy";
        const string pconst_grdItemInformation_ModificationDate = "ModificationDate";

        const string pconst_grdItemInformation_ProblemSinceDate_TextBoxID = "txtProblemSinceDate";
        const string pconst_grdItemInformation_ProblemSinceDate_CalenderID = "calProblemSinceDate";

        const int pconst_grdItemInformation_ColIndex_Edit = 0;
        const int pconst_grdItemInformation_ColIndex_Delete = 1;
        const int pconst_grdItemInformation_ColIndex_CustomerComplaintDetailID = 2;
        const int pconst_grdItemInformation_ColIndex_ReferenceID = 3;
        const int pconst_grdItemInformation_ColIndex_CustomerComplaintID = 4;
        const int pconst_grdItemInformation_ColIndex_ModuleDetailID = 5;
        const int pconst_grdItemInformation_ColIndex_ModuleReferenceID = 6;
        const int pconst_grdItemInformation_ColIndex_SerialNo = 7;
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
        const int pconst_grdItemInformation_ColIndex_StockTypeID = 18;
        const int pconst_grdItemInformation_ColIndex_StockType = 19;
        const int pconst_grdItemInformation_ColIndex_StockSubTypeID = 20;
        const int pconst_grdItemInformation_ColIndex_StockSubType = 21;
        const int pconst_grdItemInformation_ColIndex_StockStatusID = 22;
        const int pconst_grdItemInformation_ColIndex_StockStatus = 23;
        const int pconst_grdItemInformation_ColIndex_RefDocUnits = 24;
        const int pconst_grdItemInformation_ColIndex_Quantity = 25;
        const int pconst_grdItemInformation_ColIndex_ComplainTypeUserDefineTypeID = 26;
        const int pconst_grdItemInformation_ColIndex_ComplainTypeUserDefineTypeCode = 27;
        const int pconst_grdItemInformation_ColIndex_ComplainTypeUserDefineType = 28;
        const int pconst_grdItemInformation_ColIndex_CriticalityID = 29;
        const int pconst_grdItemInformation_ColIndex_Criticality = 30;
        const int pconst_grdItemInformation_ColIndex_ProblemSinceDate = 31;
        const int pconst_grdItemInformation_ColIndex_SalePersonEmployeeID = 32;
        const int pconst_grdItemInformation_ColIndex_SalePersonEmployeeCode = 33;
        const int pconst_grdItemInformation_ColIndex_SalePersonEmployee = 34;
        const int pconst_grdItemInformation_ColIndex_RefDocLineNo = 35;
        const int pconst_grdItemInformation_ColIndex_Remark = 36;
        const int pconst_grdItemInformation_ColIndex_Remark1 = 37;
        const int pconst_grdItemInformation_ColIndex_Createdby = 38;
        const int pconst_grdItemInformation_ColIndex_CreationDate = 39;
        const int pconst_grdItemInformation_ColIndex_ModifyBy = 40;
        const int pconst_grdItemInformation_ColIndex_ModificationDate = 41;

        #endregion

        #region Set_Validator_Message
        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvOrganizationUnitCode.ErrorMessage = (ViewState["SD_TCustomerComplaints_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString();
                rqfvNumberingSystem.ErrorMessage = (ViewState["SD_TCustomerComplaints_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvSaleOrganization.ErrorMessage = (ViewState["SD_TCustomerComplaints_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvComplaintNo.ErrorMessage = (ViewState["SD_TCustomerComplaints_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvComplaintDate.ErrorMessage = (ViewState["SD_TCustomerComplaints_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvStatus.ErrorMessage = (ViewState["SD_TCustomerComplaints_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFive]["Description"].ToString();
                rqfvCustomerCode.ErrorMessage = (ViewState["SD_TCustomerComplaints_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString(); ;
                rqfvRefEntryDate.ErrorMessage = (ViewState["SD_TCustomerComplaints_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                rqfvCustomerName.ErrorMessage = (ViewState["SD_TCustomerComplaints_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix]["Description"].ToString();
                //rqfvCustomerBranch.ErrorMessage = (ViewState["SD_TCustomerComplaints_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven]["Description"].ToString();
                rqfvCustomertype.ErrorMessage = (ViewState["SD_TCustomerComplaints_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight]["Description"].ToString();
                rqfvRefDocNumber.ErrorMessage = (ViewState["SD_TCustomerComplaints_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyNine]["Description"].ToString();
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
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["SD_TCustomerComplaints_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["SD_TCustomerComplaints_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton, true);
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["SD_TCustomerComplaints_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["SD_TCustomerComplaints_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton_Top, true);
                Set_Navigate_Button();
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton, (ViewState["SD_TCustomerComplaints_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton_Top, (ViewState["SD_TCustomerComplaints_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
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
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["SD_TCustomerComplaint_DataSet"] == null ? null : (Session["SD_TCustomerComplaint_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TcustomerComplaints]), Convert.ToInt32(ViewState["DataSet_RowCounter"]), pnlNavigationButton);
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["SD_TCustomerComplaint_DataSet"] == null ? null : (Session["SD_TCustomerComplaint_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TcustomerComplaints]), Convert.ToInt32(ViewState["DataSet_RowCounter"]), pnlNavigationButton_Top);

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }
        #endregion

        #region refDoc_Validation
        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful refDoc_Validation()
        {
            if ((cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue) == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ajxmngr.Alert((ViewState["SD_TCustomerComplaints_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            if (txtRefDocNumber.Text == "")
            {
                ajxmngr.Alert((ViewState["SD_TCustomerComplaints_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyNine]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumber);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }
        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button enum_Operation_Button)
        {

            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            objWS_Admin = new WS_DentaSoft.WS_Admin();
            //objWS_Finance = new WS_DentaSoft.WS_Finance();
            objWS_Common = new WS_DentaSoft.WS_Common();
            objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)Session["SD_TCustomerComplaintsDetail"];
            DateTime varEffectiveFrom;
            DateTime varProblemSinceDate;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                //$$ Check Privileges
                if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize ? true : false), false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["SD_TCustomerComplaints_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                //$$ Check Privileges

                varEffectiveFrom = Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text));
                varProblemSinceDate = Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text));// == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)

                if (BL_Common.Form_Common_Method.TransactionDate_Validation(Session, ajxmngr, lblComplaintDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpComplaintDate.SelectedDate.ToString())), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToInt32(cmbNumberingSystem.SelectedValue), varEffectiveFrom, varProblemSinceDate) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpComplaintDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Form_Common_Method.EntryDate_Validation_New(Session, ajxmngr, lblRefEntryDate, lblComplaintDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpRefEntryDate.SelectedDate.ToString())), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpComplaintDate.SelectedDate.ToString()))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpRefEntryDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                byte varSituationID = (byte)BL_Common.Common.Enum_SituationID.None;

                if (Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time)
                {
                    varSituationID = (byte)BL_Common.Common.Enum_SituationID.One;
                }

                DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints)] as DataSet);
                if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints), Convert.ToInt32(ViewState["CustomerComplaintID"]), Convert.ToInt32(ViewState["ReferenceID"]), varSituationID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints)] = SQL_MyDataSet_MultiLanguage_Information;


                if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdItemInformation, false) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["SD_TCustomerComplaintsDetail"] as DataSet).Tables[pconstDataSet_Table_pconstDataSet_Table_SD_TcustomerComplaints], pconst_grdItemInformation_ItemCode, pconst_grdItemInformation_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdItemInformation, (Session["SD_TCustomerComplaintsDetail"] as DataSet).Tables[pconstDataSet_Table_pconstDataSet_Table_SD_TcustomerComplaints], BL_Common.Common.Enum_Column_DataType.String, pconst_grdItemInformation_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdItemInformation_ColIndex_ItemCode, pconst_grdItemInformation_ColIndex_StockTypeID, pconst_grdItemInformation_ColIndex_StockSubTypeID, pconst_grdItemInformation_ColIndex_StockStatusID, pconst_grdItemInformation_ColIndex_CriticalityID) == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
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
                    Sql_MyDataSet = (Session["SD_TCustomerComplaint_DataSet"] as DataSet);

                    //DataSet Sql_MyDataSetDetail = new DataSet();
                    //Sql_MyDataSetDetail =(Session["SD_TCustomerComplaintsDetail"] as DataSet);

                    //for (int i = 0; i < Sql_MyDataSetDetail.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows.Count; i++)
                    //{
                    //    if (objWS_SalesDistribution.Check_SD_TCustomerComplaint(Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["CustomerComplaintID"].ToString()), Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["ReferenceID"].ToString()),
                    //        Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["Transactionnumber"].ToString(), Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["Transactiondate"]),
                    //        Convert.ToInt16(Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["RefDocSoftwareSubComponentID"].ToString()), Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["RefDocID"].ToString()), Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["RefDocReferenceID"].ToString()),
                    //        Convert.ToInt32(Sql_MyDataSetDetail.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[i]["RefDocDetailID"].ToString()), Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == false)
                    //    {
                    //        ajxmngr.Alert((ViewState["SD_TCustomerComplaints_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyTwo]["Description"].ToString())
                    //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //    }
                    //}

                    if (
                        (Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue) != Convert.ToInt16(Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[(int)ViewState["DataSet_RowCounter"]]["RefDocSoftwareSubComponentID"]))
                        || (Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value) != Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[(int)ViewState["DataSet_RowCounter"]]["RefDocID"]) || Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value) != Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[(int)ViewState["DataSet_RowCounter"]]["RefDocReferenceID"])))
                    {
                        ViewState["RecordToBeDeleted"] = true;
                    }
                    else
                    {
                        ViewState["RecordToBeDeleted"] = false;
                    }
                }

                if (objWS_SalesDistribution.Check_SD_TCustomerComplaint(Convert.ToInt16(cmbRefDocType.SelectedValue), Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value),
                            Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value), 0, 0, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) != 0)
                {
                    ajxmngr.Alert((ViewState["SD_TCustomerComplaints_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFour]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumber);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }


                if ((cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)) || (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize)))
                {

                    int varReturnValue = 0;
                    varReturnValue = objWS_SalesDistribution.SD_TCustomerComplaint_SavingValidations(Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value), Convert.ToInt32(cmbAddress.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAddress.SelectedValue));
                    switch (varReturnValue)
                    {
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Sales_Organization:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Sales_Organization]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleOrganizationCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyTwo:
                            {
                                ajxmngr.Alert((ViewState["SD_TCustomerComplaints_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyTwo]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbAddress);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                    }

                    if (Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value) != Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType))
                    {
                        varReturnValue = objWS_Common.Saving_Validation_For_Customer
                          (BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints,
                          Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                          objLogin_Information.LoginCompanyID,
                          Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value));

                        switch (varReturnValue)
                        {
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Customer:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Customer]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Customer_InvalidUser_Rights:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Customer_InvalidUser_Rights]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Customer_Unavailable_OrgUnit:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Customer_Unavailable_OrgUnit]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                               // break;
                        }

                    }

                    int varOutputRowCounter = 0;
                    decimal varMinimumRate = 0;
                    decimal varMaximumRate = 0;
                    varReturnValue = objWS_Common.Saving_Validation(BL_Common.Common.Enum_GridType.EditDelete, BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints, (Session["SD_TCustomerComplaintsDetail"] as DataSet).Tables[pconstDataSet_Table_SD_TcustomerComplaints], true, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false,dtpComplaintDate.SelectedDate.ToString())), 0, Convert.ToInt32(ViewState["ReferenceID"]), 0, Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value), Convert.ToInt32(hdfSaleOrganizationID.Value), 0, 0, 0, 0, 0, 0, false, out varOutputRowCounter, out varMaximumRate, out varMinimumRate);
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

                    //if (objWS_Admin.Check_MCompany_Deactivate(objLogin_Information.LoginCompanyID) == true)
                    //{
                    //    ajxmngr.Alert((ViewState["SD_TCustomerComplaints_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo]["Description"].ToString());
                    //    //Setting_Focust_To_First_Possible_Control(btnSave);
                    //    Setting_Focust_To_First_Possible_Control();
                    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //}

                }

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if ((cmbRefDocType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType) && (cmbRefDocType.SelectedValue.ToString() != ""))
                    {
                        if (objWS_SalesDistribution.Check_SD_TCustomerComplaint(Convert.ToInt16(cmbRefDocType.SelectedValue), Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value),
                            Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[i]["RefDocDetailID"].ToString()),
                            Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[i]["ItemID"].ToString()), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[i]["UOMID"].ToString()),
                            Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[i]["Units"].ToString()), Convert.ToByte(BL_Common.Common.Enum_SituationID.Two)) != 0)
                        {
                            ajxmngr.Alert((ViewState["SD_TCustomerComplaints_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyThree]["Description"].ToString());
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_Units, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }

                    //if (((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_ProblemSinceDate]) != DBNull.Value))
                    //{
                    //    if (Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_ProblemSinceDate]) > objLogin_Information.ServerDate.Date)
                    //    {
                    //        ajxmngr.Alert((ViewState["SD_TCustomerComplaints_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                    //        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_ProblemSinceDate, true);
                    //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //    }

                    //}
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_Delete]) != true)
                    {
                        if ((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_CriticalityID.Remove(pconst_grdItemInformation_CriticalityID.Length - 1)].ToString()) == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                        {
                            ajxmngr.Alert((ViewState["SD_TCustomerComplaints_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_CriticalityID, true);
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

        //protected void Set_MultiLanguage_Attribute(short varSoftwareSubComponent_FunctionID)
        //{
        //    btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints) + ",'" + ViewState["CustomerComplaintID"].ToString() + "','" + ViewState["ReferenceID"].ToString() + "',0,true,'" + varSoftwareSubComponent_FunctionID + "')");
        //    btnLanguage_Top.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints) + ",'" + ViewState["CustomerComplaintID"].ToString() + "','" + ViewState["ReferenceID"].ToString() + "',0,true,'" + varSoftwareSubComponent_FunctionID + "')");

        //    //btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints) + ",'" + ViewState["CustomerComplaintID"].ToString() + "',0,0,true,'" + varSoftwareSubComponent_FunctionID + "')");
        //    //btnLanguage_Top.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints) + ",'" + ViewState["CustomerComplaintID"].ToString() + "',0,0,true,'" + varSoftwareSubComponent_FunctionID + "')");
        //}

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            byte varSituationID = (byte)BL_Common.Common.Enum_SituationID.None;

            if (Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time)
            {
                varSituationID = (byte)BL_Common.Common.Enum_SituationID.One;
            }

            ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints) + ",'" + ViewState["CustomerComplaintID"].ToString() + "','" + ViewState["ReferenceID"] + "',0,true," + varSituationID + ")", true);
        }

        private void setReferenceControl()
        {
            if (Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue) != Convert.ToInt16(BL_Common.Common.Const_Zero_Value_In_String_DataType))
            {
                lblRefDocnumber.Font.Bold = true;
                rqfvRefDocNumber.Enabled = true;
                txtRefDocNumber.ReadOnly = false;

                if (Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value) == Convert.ToInt16(BL_Common.Common.Const_Zero_Value_In_String_DataType))
                {
                    txtRefDocNumber.Text = "";
                    txtRefDocDate.Text = "";
                }
            }
            else
            {
                lblRefDocnumber.Font.Bold = false;
                rqfvRefDocNumber.Enabled = false;
                txtRefDocNumber.ReadOnly = true;
                txtRefDocNumber.Text = "";
                txtRefDocDate.Text = "";
            }
        }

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
                lblCustomerBranch.Font.Bold = false;
                txtCustomerCode.Text = "";
                txtCustomer.Text = "";
                txtCustomerBranchCode.Text = "";
                txtCustomerBranch.Text = "";
                txtCustomerCode.ReadOnly = true;
                txtCustomerBranchCode.ReadOnly = true;
                imgbtnCustomer.Enabled = false;
                imgbtnCustomerBranch.Enabled = false;

                txtCustomerName.ReadOnly = false;
                lblCustomerName.Font.Bold = true;
                imgbtnCustomerName.Enabled = true;
                rqfvCustomerCode.Enabled = false;
                rqfvCustomerBranch.Enabled = false;
                rqfvCustomerName.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
                //Set_MultiLanguage_Attribute(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent_Functions.GateEntry_Purchase_Order));
                cmbAddress.Enabled = true;

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbAddress, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints, Convert.ToInt32(ViewState["CustomerComplaintID"]), Convert.ToInt32(ViewState["ReferenceID"]), false, true, false, true);

                if (cmbAddress.SelectedValue != "" && cmbAddress.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    btnAddressDetail.Attributes.Add("onclick", "Open_CommonAddressDetailWindow(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints) + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Address) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints) + "," + Convert.ToInt32(cmbAddress.SelectedValue) + "," + Convert.ToInt32(ViewState["CustomerComplaintID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["CustomerComplaintID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]) + "," + 1 + "," + cmbCustomerType.SelectedValue + ",'" + (cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("lblCode") as Label).Text.Trim() + "','" + (cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("lblDescription") as Label).Text.Trim() + "')");
                    btnAddressDetail.Enabled = true;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
                }
                else
                {
                    btnAddressDetail.Enabled = false;
                    btnAddressDetail.Attributes.Remove("onclick");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
                }

            }
            else if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular))
            {
                lblCustomerCode.Font.Bold = true;
                //lblCustomerBranch.Font.Bold = true;

                txtCustomerCode.ReadOnly = false;
                txtCustomerBranchCode.ReadOnly = false;
                imgbtnCustomer.Enabled = true;
                imgbtnCustomerBranch.Enabled = true;

                txtCustomerName.Text = "";
                txtCustomerName.ReadOnly = true;
                lblCustomerName.Font.Bold = false;
                imgbtnCustomerName.Enabled = false;
                rqfvCustomerCode.Enabled = true;
                rqfvCustomerBranch.Enabled = false;
                rqfvCustomerName.Enabled = false;
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);

                cmbAddress.Enabled = false;
                cmbAddress.Items.Clear();
                btnAddressDetail.Enabled = false;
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
                lblCustomerName.Font.Bold = false;
                imgbtnCustomerName.Enabled = false;
                rqfvCustomerCode.Enabled = false;
                rqfvCustomerBranch.Enabled = false;
                rqfvCustomerName.Enabled = false;
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerType);

                cmbAddress.Enabled = false;
                cmbAddress.Items.Clear();
                btnAddressDetail.Enabled = false;
            }
        }

        #region Update_Record

        private int Update_Record(bool varFromAuthorized, BL_Common.Common.Enum_Operation_Button enum_Operation_Button)
        {
            objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            int varError_Number = 0;
            try
            {
                //$$$ If Screen is in edit mode then update record

                DataSet Sql_MyDataSet = new DataSet();
                Sql_MyDataSet = (DataSet)Session["SD_TCustomerComplaint_DataSet"];

                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes for parameters
                varError_Number = objWS_SalesDistribution.SD_TCustomerComplaints_Update(
                                Convert.ToInt32((Session["SD_TCustomerComplaint_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[pvarDataSet_RowCounter]["CustomerComplaintID"]),
                                Convert.ToInt32((Session["SD_TCustomerComplaint_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[pvarDataSet_RowCounter]["ReferenceID"]),
                                Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value),
                                txtComplaintNo.Text.Trim(),
                                Convert.ToDateTime(dtpComplaintDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpComplaintDate.SelectedDate.ToString()))),
                                txtRefEntryNo.Text.Trim(),
                                Convert.ToDateTime(dtpRefEntryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpRefEntryDate.SelectedDate.ToString()))),
                                Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue),
                                Convert.ToString(txtCustomerName.Text),
                                Convert.ToString(txtContactPerson.Text),
                                Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value),
                                Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                                Convert.ToInt32(cmbAddress.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAddress.SelectedValue),
                                Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue),
                                Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value),
                                Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value),
                                txtRemark.Text.Trim(),
                                (bool)ViewState["AutomaticNumberingSystem"], (bool)ViewState["RecordToBeDeleted"], varFromAuthorized,
                                (Session["SD_TCustomerComplaintsDetail"] as DataSet),
                                ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints)] as DataSet).Copy()),
                                ((Session[BL_Common.Common.Const_AddressContactInformation_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_AddressContactInformation_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints)] as DataSet)));

                Sql_MyDataSet = null;

                //$$$ If update into database is sucessful
                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    //$$$ If update into dataset is sucessful
                    if (Update_Into_DataSet())
                    {
                        Set_Control_Value_From_DataSet((Session["SD_TCustomerComplaint_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                    }
                    //$$$ If update into dataset is not sucessful
                    else
                    {
                        Clear_Page_Control();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                    }
                    Set_Operation_Button();
                }
                //$$$ If update into database is not sucessful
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
                    if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleOrganizationCode);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    }
                }
            }
            catch
            {
                varError_Number = -1;
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                if (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSaveAndAuthorize);
                }
                else if (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Save)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
            }
            finally
            {
                objWS_SalesDistribution = null;
                objLogin_Information = null;
            }
            return varError_Number;
        }
        #endregion

        #region Insert_Record
        private int Insert_Record(bool varFromAuthorized, BL_Common.Common.Enum_Operation_Button enum_Operation_Button, out string varCustomerComplaintTransactionNo)
        {
            objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();

            varCustomerComplaintTransactionNo = "";
            int varError_Number = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //string varCustomerComplaintTransactionNo;
            try
            {
                //$$$ If Screen is in insert mode then insert record
                //*** Screen wise changes for parameters
                varError_Number = objWS_SalesDistribution.SD_TCustomerComplaints_Insert(
                            Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                            Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value),
                            Convert.ToInt32(cmbNumberingSystem.SelectedValue), Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                            txtComplaintNo.Text.Trim(),
                            Convert.ToDateTime(dtpComplaintDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpComplaintDate.SelectedDate.ToString()))),
                            txtRefEntryNo.Text.Trim(),
                            Convert.ToDateTime(dtpRefEntryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpRefEntryDate.SelectedDate.ToString()))),
                            Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue),
                            Convert.ToString(txtCustomerName.Text),
                            Convert.ToString(txtContactPerson.Text),
                            Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value),
                            Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                            Convert.ToInt32(cmbAddress.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAddress.SelectedValue),
                            Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue),
                            Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value),
                            Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value),
                            txtRemark.Text.Trim(),
                            (bool)ViewState["AutomaticNumberingSystem"], varFromAuthorized,
                            (Session["SD_TCustomerComplaintsDetail"] as DataSet),
                            ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints)] as DataSet).Copy()),
                            ((Session[BL_Common.Common.Const_AddressContactInformation_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_AddressContactInformation_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints)] as DataSet)),
                            out varCustomerComplaintTransactionNo);

                //$$$ If insert into database is sucessful
                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    Clear_Page_Control(true);
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + varCustomerComplaintTransactionNo;
                }
                //$$$ If insert into database is not sucessful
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
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                    }
                    if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleOrganizationCode);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    }
                }
            }
            catch
            {
                varError_Number = -1;
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                if (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSaveAndAuthorize);
                }
                else if (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Save)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
            }
            finally
            {
                objWS_SalesDistribution = null;
                objLogin_Information = null;
            }
            return varError_Number;
        }
        #endregion

        #region Cancel_Record

        protected void Cancel_Record()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints), Convert.ToInt32(ViewState["CustomerComplaintID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled), 0, false, 0, null, null) == 0)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelSuccessful]["Description"].ToString();
                ViewState["StatusID"] = cmbStatus.SelectedValue;

                ((DataSet)Session["SD_TCustomerComplaint_DataSet"]).Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[(int)ViewState["DataSet_RowCounter"]]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);
                Set_Control_Value_From_DataSet((Session["SD_TCustomerComplaint_DataSet"] as DataSet), Convert.ToInt32(ViewState["DataSet_RowCounter"]));
                Set_Operation_Button();
            }
            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelFail]["Description"].ToString());
            }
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
                //*** Screen wise changes

                ViewState["CustomerComplaintID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[pvarDataSet_RowCounter]["CustomerComplaintID"].ToString();
                ViewState["ReferenceID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();
                hdfOrganizationUnitID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                txtOrganizationUnitCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"].ToString();
                txtOrganizationUnitCode.ReadOnly = true;
                txtOrganizationUnit.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[pvarDataSet_RowCounter]["OrganizationUnit"].ToString();
                hdfOUCalendarStartingDate.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[pvarDataSet_RowCounter]["OUCalendarStartingDate"].ToString();
                hdfSaleOrganizationID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[pvarDataSet_RowCounter]["SalesOrganizationID"].ToString();
                txtSaleOrganizationCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[pvarDataSet_RowCounter]["SalesOrganizationCode"].ToString();
                txtSaleOrganizationDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[pvarDataSet_RowCounter]["SalesOrganization"].ToString();

                cmbStatus.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[pvarDataSet_RowCounter]["StatusID"].ToString();
                ViewState["StatusID"] = Convert.ToByte(cmbStatus.SelectedValue);

                txtNumberingSystem.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[pvarDataSet_RowCounter]["Numberingsystem"].ToString();
                txtComplaintNo.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[pvarDataSet_RowCounter]["Transactionnumber"].ToString();

                dtpComplaintDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[pvarDataSet_RowCounter]["Transactiondate"]);
                //Set_Calendar_Property(txtComplaintDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[pvarDataSet_RowCounter]["Transactiondate"]));

                txtRefEntryNo.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"].ToString();

                dtpRefEntryDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[pvarDataSet_RowCounter]["EntryDate"]);
                //Set_Calendar_Property(txtRefEntryDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[pvarDataSet_RowCounter]["EntryDate"]));

                hdfCustomerID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[pvarDataSet_RowCounter]["CustomerID"].ToString();
                txtCustomerCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[pvarDataSet_RowCounter]["CustomerCode"].ToString();

                //txtCustomer.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[pvarDataSet_RowCounter]["Customer"].ToString();
                txtCustomerCode.ReadOnly = true;
                hdfCustomerBranchID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[pvarDataSet_RowCounter]["CustomerBranchID"].ToString();
                txtCustomerBranchCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[pvarDataSet_RowCounter]["CustomerBranchCode"].ToString();
                txtCustomerBranch.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[pvarDataSet_RowCounter]["CustomerBranch"].ToString();
                txtCustomerBranchCode.ReadOnly = true;
                txtContactPerson.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[pvarDataSet_RowCounter]["ContactPerson"].ToString();
                ViewState["CustomerID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[pvarDataSet_RowCounter]["CustomerID"].ToString();
                ViewState["CustomervalueID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[pvarDataSet_RowCounter]["CustomerID"].ToString();
                cmbRefDocType.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[pvarDataSet_RowCounter]["RefDocSoftwareSubComponentID"].ToString();
                hdfRefDocID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[pvarDataSet_RowCounter]["RefDocID"].ToString();
                hdfRefDocReferenceID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[pvarDataSet_RowCounter]["RefDocReferenceID"].ToString();
                ViewState["RefDocID"] = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[pvarDataSet_RowCounter]["RefDocID"].ToString());
                ViewState["RefDocReferenceID"] = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[pvarDataSet_RowCounter]["RefDocReferenceID"].ToString());

                txtRefDocNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[pvarDataSet_RowCounter]["RefDocNo"].ToString();
                ViewState["RefDocNo"] = txtRefDocNumber.Text;
                ViewState["RefDocType"] = cmbRefDocType.SelectedValue;
                ViewState["ProperReference_GetDetail"] = true;
                cmbCustomerType.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[pvarDataSet_RowCounter]["OneTimeRegularID"].ToString();
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                cmbNumberingSystem.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[pvarDataSet_RowCounter]["NumberingsystemID"].ToString();
                if (Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
                {
                    txtCustomerName.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[pvarDataSet_RowCounter]["Customer"].ToString();
                    txtCustomer.Text = "";
                }
                else
                {
                    txtCustomer.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[pvarDataSet_RowCounter]["Customer"].ToString();
                    txtCustomerName.Text = "";
                }
                Set_Numbering_System_ViewState();
                cmbNumberingSystem.Enabled = false;
                SetCustomerControl();
                Set_Default_UDT();
                if (Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[pvarDataSet_RowCounter]["RefDocDate"] == DBNull.Value)
                {
                    txtRefDocDate.Text = "";

                }
                else
                {
                    txtRefDocDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[pvarDataSet_RowCounter]["RefDocDate"]).ToShortDateString());
                }
                txtRemark.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[pvarDataSet_RowCounter]["Remark"].ToString();
                ViewState["Set_Edit_Delete_Column"] = true;
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["CustomerComplaintID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_SituationID.None), false);
                //Grid New Code
                setReferenceControl();
                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());
                lblAuthorizedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[pvarDataSet_RowCounter]["AuthorizedBy"].ToString();
                lblAuthorizationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[pvarDataSet_RowCounter]["AuthorizationDate"].ToString());

                txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                txtRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows.Count.ToString());
                lblRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows.Count.ToString());

                if ((hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value) != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    setDisableEnableControls(false);
                    //btnGetDetail.Enabled = true;
                }
                else
                {
                    setDisableEnableControls(true);
                    //btnGetDetail.Enabled = false;
                }
                ActivateRelatedButtons();
                cmbRefDocType.Enabled = false;
                txtRefDocNumber.ReadOnly = true;
                btnGetDetail.Enabled = false;
                cmbNumberingSystem.Enabled = false;
                //cmbRefDocType.Enabled = false;
                //txtRefDocNumber.ReadOnly = true;
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints)] = null;
                Session[BL_Common.Common.Const_AddressContactInformation_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints)] = null;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtComplaintNo);

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code
        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varCustomerComplaintsID, int varReferenceID, byte varSituationID, bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdItemInformation);
                if (varFromPageLoad == true && varCustomerComplaintsID == 0)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdItemInformation);
                    Session["SD_TCustomerComplaintsDetail"] = SQL_MyDataSet_Detail_Information;
                    Session["SD_TCustomerComplaintsDetail_Original"] = (Session["SD_TCustomerComplaintsDetail"] as DataSet).Copy();
                }

                else
                {
                    objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();

                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_SalesDistribution.SD_TCustomerComplaints_Search_Detail_Information(
                        0, varReferenceID, varCustomerComplaintsID, Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue), Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value), Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value), varSituationID);

                    Session["SD_TCustomerComplaintsDetail"] = SQL_MyDataSet_Detail_Information;
                    Session["SD_TCustomerComplaintsDetail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                    BL_Common.Grid_Common_Function.Set_Serial_Number((Session["SD_TCustomerComplaintsDetail"] as DataSet).Tables[0], pconst_grdItemInformation_Edit, pconst_grdItemInformation_Delete, pconst_grdItemInformation_SerialNo);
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

        #region Set_Grid_Value_From_DataSet
        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Set_Grid_Value_From_DataSet_FirstTime(int varCustomerComplaintID, int varReferenceID, bool varFromPageLoad)
        {
            DataSet SQL_My_DataSet;
            try
            {
                SQL_My_DataSet = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdItemInformation);
                Session["SD_TCustomerComplaintsDetail"] = SQL_My_DataSet;
                grdItemInformation.DataSource = (DataSet)Session["SD_TCustomerComplaintsDetail"];
                grdItemInformation.VirtualItemCount = (Session["SD_TCustomerComplaintsDetail"] as DataSet).Tables[0].Rows.Count;
                grdItemInformation.DataBind();
            }
            catch (Exception ex)
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                throw ex;
            }
            finally
            {
                SQL_My_DataSet = null;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        private void Set_Grid_Value_From_DataSet(int varCustomerComplaintsID, int varReferenceID, byte varSituationID, bool varFromClearScreen)
        {
            try
            {
                if (Search_Detail_Information(varCustomerComplaintsID, varReferenceID, varSituationID, varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdItemInformation.DataSource = null;
                    grdItemInformation.DataSource = (DataSet)Session["SD_TCustomerComplaintsDetail"];
                    grdItemInformation.VirtualItemCount = (Session["SD_TCustomerComplaintsDetail"] as DataSet).Tables[0].Rows.Count;
                    //grdItemInformation.DataBind();
                    grdItemInformation.DataBind();
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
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
                Sql_MyDataSet = (Session["SD_TCustomerComplaint_DataSet"] as DataSet);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes

                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[pvarDataSet_RowCounter]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[pvarDataSet_RowCounter]["SalesOrganizationID"] = Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[pvarDataSet_RowCounter]["SalesOrganizationCode"] = txtSaleOrganizationCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[pvarDataSet_RowCounter]["SalesOrganization"] = txtSaleOrganizationDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[pvarDataSet_RowCounter]["NumberingsystemID"] = Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[pvarDataSet_RowCounter]["Numberingsystem"] = txtNumberingSystem.Text.Trim();
                if ((bool)ViewState["AutomaticNumberingSystem"] == false)
                {

                    Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[pvarDataSet_RowCounter]["Transactionnumber"] = txtComplaintNo.Text.Trim();
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[pvarDataSet_RowCounter]["Transactiondate"] = Convert.ToDateTime(dtpComplaintDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpComplaintDate.SelectedDate.ToString())));
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"] = txtRefEntryNo.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[pvarDataSet_RowCounter]["EntryDate"] = Convert.ToDateTime(dtpRefEntryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpRefEntryDate.SelectedDate.ToString())));
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[pvarDataSet_RowCounter]["OneTimeRegularID"] = Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[pvarDataSet_RowCounter]["ContactPerson"] = txtContactPerson.Text.Trim();
                //Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[pvarDataSet_RowCounter]["CustomerID"] = Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value);
                //Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[pvarDataSet_RowCounter]["CustomerCode"] = txtCustomerCode.Text.Trim();
                //Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[pvarDataSet_RowCounter]["Customer"] = txtCustomer.Text.Trim();

                if (Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[pvarDataSet_RowCounter]["CustomerID"] = Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value);
                    Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[pvarDataSet_RowCounter]["CustomerCode"] = txtCustomerCode.Text.Trim();
                    Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[pvarDataSet_RowCounter]["Customer"] = txtCustomer.Text.Trim();

                    Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[pvarDataSet_RowCounter]["CustomerBranchID"] = Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value);
                    Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[pvarDataSet_RowCounter]["CustomerBranchCode"] = txtCustomerBranchCode.Text.Trim();
                    Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[pvarDataSet_RowCounter]["CustomerBranch"] = txtCustomerBranch.Text.Trim();
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[pvarDataSet_RowCounter]["Customer"] = txtCustomerName.Text.Trim();
                }

                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[pvarDataSet_RowCounter]["RefDocSoftwareSubComponentID"] = Convert.ToInt32(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[pvarDataSet_RowCounter]["RefDocID"] = Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[pvarDataSet_RowCounter]["RefDocReferenceID"] = Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[pvarDataSet_RowCounter]["RefDocNo"] = txtRefDocNumber.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemark.Text.Trim();

                Sql_MyDataSet.AcceptChanges();
                Session["SD_TCustomerComplaint_DataSet"] = Sql_MyDataSet;

                Session[BL_Common.Common.Const_AddressContactInformation_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints)] = null;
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

        #region Delete_From_DataSet
        protected bool Delete_From_DataSet(DataSet Sql_MyDataSet)
        {
            bool varReturnVal = true;
            try
            {
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])].Delete();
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
                //*** Screen wise changes
                ViewState["CustomerComplaintID"] = 0;
                ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;

                if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User) || objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Sales_Organization_User))
                {
                    txtOrganizationUnitCode.ReadOnly = false;
                    imgbtnOrganizationUnit.Enabled = true;

                    hdfOrganizationUnitID.Value = "";
                    txtOrganizationUnitCode.Text = "";
                    txtOrganizationUnit.Text = "";
                    cmbNumberingSystem.Items.Clear();
                    txtNumberingSystem.Text = "";

                    if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User))
                    {
                        txtSaleOrganizationCode.Text = "";
                        txtSaleOrganizationDescription.Text = "";
                        hdfSaleOrganizationID.Value = "";
                        txtSaleOrganizationCode.ReadOnly = false;
                        imgbtnSaleOrganization.Enabled = true;
                    }

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }


                ViewState["RefDocID"] = 0;
                ViewState["RefDocReferenceID"] = 0;
                cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                ViewState["StatusID"] = cmbStatus.SelectedValue;

                hdfComplaintTypeID.Value = "";
                hdfComplaintTypeCode.Value = "";
                hdfComplaintType.Value = "";
                hdfCustomerID.Value = "";

                hdfComplaintNo.Value = "";
                lblComplaintNo.Font.Bold = true;
                txtComplaintNo.Text = "";
                dtpComplaintDate.SelectedDate = null;

                hdfCustomerID.Value = "";
                txtCustomer.Text = "";
                txtCustomerCode.Text = "";
                txtContactPerson.Text = "";
                txtCustomerBranch.Text = "";
                txtCustomerBranchCode.Text = "";
                txtCustomerName.Text = "";
                hdfCustomerBranchID.Value = "";
                txtCustomerCode.ReadOnly = false;
                txtRefDocDate.Text = "";
                dtpRefEntryDate.SelectedDate = null;
                dtpComplaintDate.SelectedDate = null;
                hdfRefDocID.Value = "";
                hdfRefDocReferenceID.Value = "";
                txtRefDocNumber.Text = "";
                cmbRefDocType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                rqfvRefDocNumber.Enabled = false;
                cmbCustomerType.Enabled = true;
                cmbCustomerType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                ViewState["CustomerType"] = cmbCustomerType.SelectedValue;
                txtRefEntryNo.Text = "";
                txtRemark.Text = "";
                setDisableEnableControls(true);
                setReferenceControl();
                btnGetDetail.Enabled = true;
                cmbRefDocType.Enabled = true;

                //Set_Calendar_Property(txtComplaintDate, objLogin_Information.NullDate);
                //Set_Calendar_Property(txtRefEntryDate, objLogin_Information.NullDate);

                SetCustomerControl();

                ViewState["CustomerComplaint_Detail_SerialNo"] = 0;
                ViewState["ProperReference_GetDetail"] = true;
                txtRefDocNumber.ReadOnly = false;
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
                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Date_Value_In_Controls();
                    Set_Default_Value_In_Controls();
                }
                SetReferenceDocument();
                ActivateRelatedButtons();
                // Set_Customer_And_Branch_Readonly();


                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                hdfDecimalAllowed.Value = "";
                ViewState["DecimalAllowed"] = false;

                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["CustomerComplaintsID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_SituationID.None), true);
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints)] = null;
                //btnLanguage_Top.Attributes.Remove("onclick");
                //btnLanguage.Attributes.Remove("onclick");

                Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints) + BL_Common.Common.Const_Zero_Value_In_String_DataType] = null;
                Session[BL_Common.Common.Const_AddressContactInformation_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints)] = null;
                Session["SD_TCustomerComplaints_DataAdapter"] = null;
                Session["SD_TCustomerComplaint_DataSet"] = null;
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        protected void SetReferenceDocument()
        {
            if (cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                if (txtRefDocNumber.Text == "")
                {
                    txtRefDocDate.Text = "";
                    txtRefDocNumber.Text = "";
                    hdfRefDocID.Value = "";
                    hdfRefDocReferenceID.Value = "";
                    BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtRefDocNumber.ID, cmbRefDocType.ID, true);
                }

                lblRefDocnumber.Font.Bold = false;
                rqfvRefDocNumber.Enabled = false;
                //  rqfvRefDocNumber_.Enabled = false;
                txtRefDocNumber.ReadOnly = true;
                imgbtnRefDocNumber.Enabled = false;
            }
            else
            {
                lblRefDocnumber.Font.Bold = true;
                rqfvRefDocNumber.Enabled = true;
                // rqfvRefDocNumber_GetDetail.Enabled = true;
                txtRefDocNumber.ReadOnly = false;
                imgbtnRefDocNumber.Enabled = true;
            }

        }

        protected void Set_Customer_And_Branch_Readonly()
        {
            if (Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value) != 0)
            {
                cmbCustomerType.Enabled = false;
                txtCustomerCode.ReadOnly = true;
                imgbtnCustomer.Enabled = false;
                imgbtnCustomerName.Enabled = false;
                txtCustomerName.ReadOnly = true;
            }
            else
            {
                cmbCustomerType.Enabled = true;
                if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular))
                {
                    txtCustomerCode.ReadOnly = false;
                    imgbtnCustomer.Enabled = true;
                    imgbtnCustomerName.Enabled = false;
                    txtCustomerName.ReadOnly = true;
                }
                else
                {
                    txtCustomerCode.ReadOnly = true;
                    imgbtnCustomer.Enabled = false;
                    imgbtnCustomerName.Enabled = true;
                    txtCustomerName.ReadOnly = false;
                }
            }
        }


        #region Fill_combo

        protected void Fill_combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints), objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbRefDocType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_RefDocType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints, BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints, objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCustomerType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Onetimeregular, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (byte)objLogin_Information.LoginLanguageID, true);
        }

        #endregion

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints, txtComplaintNo, txtComplaintNo.ID, imgbtnComplaintNo.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnit.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode, txtCustomerCode.ID, imgbtnCustomer.ID, "", 0, "");

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, txtSaleOrganizationCode, txtSaleOrganizationCode.ID, imgbtnSaleOrganization.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerBranchCode, txtCustomerBranchCode.ID, imgbtnCustomerBranch.ID, "", 0, "");

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip, txtRefDocNumber, txtRefDocNumber.ID, imgbtnRefDocNumber.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerName, txtCustomerName.ID, imgbtnCustomerName.ID, "", 0, "");


            // By Vikram
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtNumberingSystem, txtNumberingSystem.ID, "NOBUTTON", "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints);

        }

        protected void Set_Date_Value_In_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            dtpComplaintDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            dtpRefEntryDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);

            //Set_Calendar_Property(txtComplaintDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));
            //Set_Calendar_Property(txtRefEntryDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));

            //cmbRefDocType.Enabled = true;
            cmbRefDocType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints, BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip);
            ViewState["RefDocType"] = cmbRefDocType.SelectedValue;
            lblRefDocnumber.Font.Bold = true;
            cmbCustomerType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Onetimeregular);
            SetCustomerControl();
            Set_Default_UDT();
        }

        protected void Set_Default_Value_In_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                txtOrganizationUnit.Text = objLogin_Information.LoginOrganizationUnit;
                hdfOrganizationUnitID.Value = objLogin_Information.LoginOrganizationUnitID.ToString();
                hdfOUCalendarStartingDate.Value = objLogin_Information.LoginOUCalenderStartingDate.ToString();

                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, true, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, txtSaleOrganizationCode.Text.Trim(), false, true, txtSaleOrganizationCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, 0, txtSaleOrganizationCode.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);
                // test
                hdfSaleOrganizationID.Value = My_DataRow["ID"].ToString();
                txtSaleOrganizationCode.Text = My_DataRow["Code"].ToString();
                txtSaleOrganizationDescription.Text = My_DataRow["Description"].ToString();
                
                txtOrganizationUnitCode.ReadOnly = true;
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                //cmbNumberingSystem.SelectedValue = Convert.ToString(Convert.ToInt32((BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual)));
                //cmbNumberingSystem.Enabled = true;
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                }
                Set_Numbering_System_ViewState();
            }
            else if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Sales_Organization_User))
            {
                hdfSaleOrganizationID.Value = objLogin_Information.LoginSalesOrganizationID.ToString();
                txtSaleOrganizationCode.Text = objLogin_Information.LoginSalesOrganizationCode;
                txtSaleOrganizationDescription.Text = objLogin_Information.LoginSalesOrganization;

                txtSaleOrganizationCode.ReadOnly = true;
                imgbtnSaleOrganization.Enabled = false;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
            else
            {

                hdfOrganizationUnitID.Value = "";
                hdfOUCalendarStartingDate.Value = "";
                txtOrganizationUnitCode.ReadOnly = false;
                imgbtnOrganizationUnit.Enabled = true;
                txtOrganizationUnitCode.Text = "";
                txtOrganizationUnit.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                cmbNumberingSystem.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbNumberingSystem.Items.Clear();
                cmbNumberingSystem.Enabled = true;
                txtNumberingSystem.Text = "";
                Set_Numbering_System_ViewState();
            }

        }

        private void Set_Numbering_System_ViewState()
        {
            if (cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                //Setting_Focust_To_First_Possible_Control(cmbNumberingSystem);
                Setting_Focust_To_First_Possible_Control();
            }
            else if (cmbNumberingSystem.SelectedValue == Convert.ToString(Convert.ToInt32((BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))))
            {
                ViewState["AutomaticNumberingSystem"] = false;
                rqfvComplaintNo.Enabled = true;
                lblComplaintNo.Font.Bold = true;
                lblComplaintNo.Font.Italic = true;
                // BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtComplaintNo);
            }
            else
            {
                ViewState["AutomaticNumberingSystem"] = true;
                rqfvComplaintNo.Enabled = false;
                lblComplaintNo.Font.Bold = false;
                lblComplaintNo.Font.Italic = false;
                // BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleOrganizationCode);
            }
            //Setting_Focust_To_First_Possible_Control(cmbNumberingSystem);
            Setting_Focust_To_First_Possible_Control();
        }

        protected void Setting_Focust_To_First_Possible_Control()
        {
            if (txtOrganizationUnitCode.Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
            else if (txtSaleOrganizationCode.Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleOrganizationCode);
            }
            else if (cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingSystem.SelectedValue == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
            }
            else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtComplaintNo.Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtComplaintNo);
            }

            else if (dtpComplaintDate.SelectedDate == null)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpComplaintDate);
            }

            else if (dtpRefEntryDate.SelectedDate == null)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpRefEntryDate);
            }


            else if (txtRemark.Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
            }
            else if ((cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbRefDocType.SelectedValue == "") && (cmbRefDocType.Enabled))
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
            }
            else if (txtRefDocNumber.Text == "" && txtRefDocNumber.Enabled)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumber);
            }
            else if ((cmbCustomerType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbCustomerType.SelectedValue == "") && (cmbCustomerType.Enabled))
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerType);
            }
            else if ((txtCustomerCode.Text == "") && (txtCustomerCode.Enabled))
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
            else if ((txtCustomerName.Text == "") && (txtCustomerName.Enabled))
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
            }
            else if ((txtCustomerBranchCode.Text == "") && (txtCustomerBranchCode.Enabled))
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerBranchCode);
            }
            else if (txtContactPerson.Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtContactPerson);
            }


        }

        protected void cmbNumberingSystem_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
            Set_Numbering_System_ViewState();
        }

        protected void cmbStockType_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;
            BL_Common.Grid_Common_Function.Set_StockSubType(varGridEditableItem, Convert.ToByte((varGridEditableItem[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).SelectedValue), pconst_grdItemInformation_StockSubTypeID);
            (varGridEditableItem[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, varGridEditableItem[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox);
        }

        protected void txtRecord_Top_TextChanged(object sender, EventArgs e)
        {
            txtRecord.Text = txtRecord_Top.Text;
        }

        protected void txtRecord_TextChanged(object sender, EventArgs e)
        {
            txtRecord_Top.Text = txtRecord.Text;
        }
        #region Activate_Related_Buttons

        private void ActivateRelatedButtons()
        {
            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                //lnkbtnUploadDocument.Enabled = true;
                //lnkbtnUploadDocument.Attributes.Add("OnClick", "Open_ScanDocument('" + Convert.ToInt32(ViewState["CustomerComplaintID"]) + "','" + Convert.ToInt32(ViewState["ReferenceID"]) + "'," + (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints + "," + 0 + ")");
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
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_SalesDistribution.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["SD_TCustomerComplaints_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints, hlnkHelp);
                    {
                        //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmTCustomerComplaints);
                    }
                    Set_Validator_Error_Message();
                    Fill_combo();
                    ViewState["CustomerComplaintID"] = 0;
                    ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;
                    ViewState["RefDocID"] = 0;
                    ViewState["RefDocReferenceID"] = 0;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["DecimalAllowed"] = false;
                    ViewState["ConfirmationPostBack_RefDocType"] = false;
                    ViewState["ConfirmationPostBack_RefDocNo"] = false;
                    ViewState["CustomerComplaint_Detail_SerialNo"] = 0;
                    ViewState["ProperReference_GetDetail"] = true;

                    Set_Operation_Button();
                    Set_Date_Value_In_Controls();
                    Set_Default_Value_In_Controls();
                    ViewState["StatusID"] = cmbStatus.SelectedValue;

                    Set_Atribute_For_Search_Component_And_Link_Window();
                    ActivateRelatedButtons();
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["CustomerComplaintsID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_SituationID.None), true);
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
                    //btnLanguage_Top.Attributes.Remove("onclick");
                    //btnLanguage.Attributes.Remove("onclick");
                    //   Set_MultiLanguage_Attribute();
                    SetCustomerControl();
                    setReferenceControl();
                    btnGetDetail.Enabled = true;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                    if (Request["TransactionNumber"] != null)
                    {
                        ViewState["Search_From_TextChange"] = true;
                        txtComplaintNo.Text = Request["TransactionNumber"].ToString();
                        btnSearch_Click(sender, e);
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                finally
                {
                    objWS_SalesDistribution = null;
                    objLogin_Information = null;
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Page.IsValid)
            {
                int varError_Number = 0;
                string varTransactionNumber = "";
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    switch (Convert.ToByte(cmbStatus.SelectedValue))
                    {
                        case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                            {
                                if ((bool)ViewState["ScreenInEditMode"] == true)
                                {
                                    varError_Number = Update_Record(false, BL_Common.Common.Enum_Operation_Button.Save);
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
                                    varError_Number = Insert_Record(false, BL_Common.Common.Enum_Operation_Button.Save, out varTransactionNumber);
                                }
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Common_Status.Authorize:
                            {
                                Update_Record(true, BL_Common.Common.Enum_Operation_Button.Save);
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
            }
        }



        //protected void btnSave_Click(object sender, EventArgs e)
        //{
        //    if (Page.IsValid)
        //    {
        //        objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
        //        BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //        objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
        //        string CustomerComplaintsCode;
        //        int CustomerComplaintID;
        //        int varError_Number = 0;

        //        //Grid New Code
        //        if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
        //        {
        //            try
        //            {

        //                //$$$ If update into database is not sucessful
        //                if ((bool)ViewState["ScreenInEditMode"] == true)
        //                {
        //                    DataSet Sql_MyDataSet = new DataSet();
        //                    pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

        //                    //*** Screen wise changes for parameters
        //                    varError_Number = objWS_SalesDistribution.SD_TCustomerComplaints_Update(
        //                        Convert.ToInt32((Session["SD_TCustomerComplaint_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[pvarDataSet_RowCounter]["CustomerComplaintID"]),
        //                        Convert.ToInt32((Session["SD_TCustomerComplaint_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[pvarDataSet_RowCounter]["ReferenceID"]),
        //                        Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value),
        //                        txtComplaintNo.Text.Trim(),
        //                        Convert.ToDateTime(dtpComplaintDate.Text == "" ? objLogin_Information.NullDate : dtpComplaintDate.Text),
        //                        txtRefEntryNo.Text.Trim(),
        //                        Convert.ToDateTime(dtpRefEntryDate.Text == "" ? objLogin_Information.NullDate : dtpRefEntryDate.Text),
        //                        Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue),
        //                        Convert.ToString(txtCustomerName.Text),
        //                        Convert.ToString(txtContactPerson.Text),
        //                        Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value),
        //                        Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
        //                        Convert.ToInt32(cmbAddress.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAddress.SelectedValue),
        //                        Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue),
        //                        Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value),
        //                        Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value),
        //                        txtRemark.Text.Trim(),
        //                        (bool)ViewState["AutomaticNumberingSystem"], (bool)ViewState["RecordToBeDeleted"],
        //                        (Session["SD_TCustomerComplaintsDetail"] as DataSet),
        //                        ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints)] as DataSet).Copy()),
        //                        ((Session[BL_Common.Common.Const_AddressContactInformation_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_AddressContactInformation_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints)] as DataSet)));

        //                    //$$$ If update into database is sucessful
        //                    if (varError_Number == 0)
        //                    {
        //                        //$$$ If insert into dataset is sucessful
        //                        if (Update_Into_DataSet() == true)
        //                        {
        //                            Set_Control_Value_From_DataSet((DataSet)Session["SD_TCustomerComplaint_DataSet"],);
        //                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
        //                        }
        //                        //$$$ If update into dataset is not sucessful
        //                        else
        //                        {
        //                            Clear_Page_Control();
        //                            Set_Operation_Button();

        //                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
        //                        }
        //                    }
        //                    //$$$ If Screen is in insert mode then inseert record
        //                    else
        //                    {
        //                        //$$$ If Unique Key Violation 
        //                        if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
        //                        {
        //                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
        //                        }
        //                        //$$$ If Other than Unique Key Violation 
        //                        else
        //                        {
        //                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
        //                        }
        //                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
        //                    }
        //                }
        //                //$$$ If Screen is in edit mode then update record
        //                else
        //                {
        //                    //*** Screen wise changes for parameters
        //                    varError_Number = objWS_SalesDistribution.SD_TCustomerComplaints_Insert(
        //                    Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
        //                    Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value),
        //                    Convert.ToInt32(cmbNumberingSystem.SelectedValue),
        //                    txtComplaintNo.Text.Trim(),
        //                    Convert.ToDateTime(dtpComplaintDate.Text == "" ? objLogin_Information.NullDate : dtpComplaintDate.Text),
        //                    txtRefEntryNo.Text.Trim(),
        //                    Convert.ToDateTime(dtpRefEntryDate.Text == "" ? objLogin_Information.NullDate : dtpRefEntryDate.Text),
        //                    Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue),
        //                    Convert.ToString(txtCustomerName.Text),
        //                    Convert.ToString(txtContactPerson.Text),
        //                    Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value),
        //                    Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
        //                    Convert.ToInt32(cmbAddress.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAddress.SelectedValue),
        //                    Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue),
        //                    Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value),
        //                    Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value),
        //                    txtRemark.Text.Trim(),
        //                    (bool)ViewState["AutomaticNumberingSystem"],
        //                    (Session["SD_TCustomerComplaintsDetail"] as DataSet),
        //                    ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints)] as DataSet).Copy()),
        //                    ((Session[BL_Common.Common.Const_AddressContactInformation_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_AddressContactInformation_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints)] as DataSet)),
        //                    out CustomerComplaintsCode);

        //                    //$$$ If insert into database is sucessful
        //                    if (varError_Number == 0)
        //                    {
        //                        ViewState["CustomerComplaintsCode"] = CustomerComplaintsCode;
        //                        BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Additional_Info]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
        //                        ViewState["ConfirmationPostBack_Save"] = true;
        //                    }
        //                    //$$$ If insert into database is not sucessful
        //                    else
        //                    {
        //                        //$$$ If Unique Key Violation 
        //                        if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
        //                        {
        //                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
        //                        }
        //                        //$$$ If Other than Unique Key Violation 
        //                        else
        //                        {
        //                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
        //                        }
        //                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
        //                    }
        //                }
        //            }
        //            catch
        //            {
        //                //$$$ If Screen is in edit mode
        //                if ((bool)ViewState["ScreenInEditMode"] == true)
        //                {
        //                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
        //                }
        //                //$$$ If Screen is in insert mode
        //                else
        //                {
        //                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
        //                }
        //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
        //            }
        //            finally
        //            {
        //                objWS_SalesDistribution = null;

        //            }
        //        }
        //    }
        //}

        protected void btnSaveAndAuthorize_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                    int varError_Number = 0;
                    string varTransactionNumber = "";
                    switch (Convert.ToByte(cmbStatus.SelectedValue))
                    {
                        case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                            if ((bool)ViewState["ScreenInEditMode"] == true)
                            {
                                varError_Number = Update_Record(true, BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize);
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
                                varError_Number = Insert_Record(true, BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize, out varTransactionNumber);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + varTransactionNumber;
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Fail]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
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
                    SearchResult = objWS_SalesDistribution.SD_TCustomerComplaints_Search(
                       0, 0, 0,
                       0, 0,
                       txtComplaintNo.Text.Trim(),
                       objLogin_Information.NullDate,
                       "",
                       objLogin_Information.NullDate, 0,
                       0, "", 0, "", 0, 0, 0,
                       "", out Sql_MyDataSet, out SQL_MyDataAdapter);
                }

                else
                {
                    SearchResult = objWS_SalesDistribution.SD_TCustomerComplaints_Search(
                        Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                        0, Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value),
                        Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                        Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue),
                        txtComplaintNo.Text.Trim(),
                        Convert.ToDateTime(dtpComplaintDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpComplaintDate.SelectedDate.ToString()))),
                        txtRefDocNumber.Text,
                        Convert.ToDateTime(dtpRefEntryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpRefEntryDate.SelectedDate.ToString()))),
                        Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue),
                        Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                        Convert.ToString(txtCustomerName.Text.Trim()),
                        Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value),
                        Convert.ToString(txtContactPerson.Text.Trim()),
                        Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue),
                        Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value),
                        Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value),
                        txtRemark.Text.Trim(), out Sql_MyDataSet, out SQL_MyDataAdapter);
                }
                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["SD_TCustomerComplaint_DataSet"] = Sql_MyDataSet;
                    Session["SD_TCustomerComplaints_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                    ViewState["ScreenInEditMode"] = true;


                    Set_Control_Value_From_DataSet((DataSet)Session["SD_TCustomerComplaint_DataSet"], (int)ViewState["DataSet_RowCounter"]);
                    Set_Operation_Button();

                    lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows.Count.ToString()) + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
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
                objWS_SalesDistribution = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
                objLogin_Information = null;
            }
        }

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            objWS_Report = new WS_DentaSoft.WS_Reports();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            ReportDocument myReportDocument = new ReportDocument();
            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_sd_Customer_Complaints.rpt"));
            if (objWS_Report.Customer_Complaints(Session, this, myReportDocument, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(ViewState["CustomerComplaintID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["CustomerComplaintID"]), Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"])) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
                return;
            }
        }


        //protected void btnDelete_Click(object sender, EventArgs e)
        //{
        //    objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
        //    int varError_Number = 0;

        //    DataSet Sql_MyDataSet = new DataSet();

        //    try
        //    {
        //        Sql_MyDataSet = (Session["SD_TCustomerComplaint_DataSet"] as DataSet);
        //        int varTotalCount = (Session["SD_TCustomerComplaint_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows.Count;
        //        int varDeletedCustomerComplaintID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["CustomerComplaintID"]);
        //        int varDeletedReferenceID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["ReferenceID"]);

        //        //$$$ If delete from dataset is successful
        //        if (Delete_From_DataSet(Sql_MyDataSet))
        //        {
        //            //*** Screen wise changes for parameter
        //            varError_Number = objWS_SalesDistribution.SD_TCustomerComplaints_Delete(varDeletedCustomerComplaintID, varDeletedReferenceID);

        //            //$$$ If delete from database is successful
        //            if (varError_Number == 0)
        //            {
        //                Sql_MyDataSet.AcceptChanges();
        //                Session["SD_TCustomerComplaint_DataSet"] = Sql_MyDataSet;

        //                //$$$ If only one record was present and that was deleted suceessfully.
        //                if ((varTotalCount == 1) && (Convert.ToInt32(ViewState["DataSet_RowCounter"]) == BL_Common.Common.Const_On_First_Record))
        //                {
        //                    Clear_Page_Control();
        //                    Set_Operation_Button();
        //                }
        //                else
        //                {
        //                    //$$$ If last record was deleted and that was deleted suceessfully.
        //                    if (varTotalCount == (Convert.ToInt32(ViewState["DataSet_RowCounter"]) + 1))
        //                    {
        //                        ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
        //                    }
        //                    Set_Control_Value_From_DataSet((DataSet)Session["SD_TCustomerComplaint_DataSet"], (int)ViewState["DataSet_RowCounter"]);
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
        //                }
        //                else
        //                {
        //                    Sql_MyDataSet.RejectChanges();
        //                }
        //                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteKey]["Description"].ToString());
        //            }
        //        }
        //        //$$$ If delete from dataset is not successful
        //        else
        //        {
        //            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
        //        }
        //    }
        //    catch
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
        //    }
        //    finally
        //    {
        //        objWS_SalesDistribution = null;
        //        Sql_MyDataSet = null;
        //    }
        //}

        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = (Convert.ToInt32(ViewState["DataSet_RowCounter"]) - 1);

                Set_Control_Value_From_DataSet((DataSet)Session["SD_TCustomerComplaint_DataSet"], (int)ViewState["DataSet_RowCounter"]);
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
                Set_Control_Value_From_DataSet((DataSet)Session["SD_TCustomerComplaint_DataSet"], (int)ViewState["DataSet_RowCounter"]);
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

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= (Session["SD_TCustomerComplaint_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtRecord.Text)) - 1;
                    Set_Control_Value_From_DataSet((DataSet)Session["SD_TCustomerComplaint_DataSet"], (int)ViewState["DataSet_RowCounter"]);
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRecord);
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
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["SD_TCustomerComplaints_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["SD_TCustomerComplaint_DataSet"] = Sql_MyDataSet;

                        if (Convert.ToInt32(ViewState["DataSet_RowCounter"]) >= Sql_MyDataSet.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows.Count)
                        {
                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                        }
                        Set_Control_Value_From_DataSet((DataSet)Session["SD_TCustomerComplaint_DataSet"], (int)ViewState["DataSet_RowCounter"]);
                        Set_Operation_Button();

                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshSuccessful]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();

                        dtpComplaintDate.SelectedDate = null;
                        dtpRefEntryDate.SelectedDate = null;

                        //Set_Calendar_Property(txtComplaintDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));
                        //Set_Calendar_Property(txtRefEntryDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));

                        Set_Operation_Button();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString();
                        //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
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
                        if (grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName.Contains("#"))
                        {
                            txtItem_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_Item].Controls[0] as TextBox), e);
                        }
                        else
                        {
                            txtItem_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_Item_nonComp].Controls[0] as TextBox), e);
                        }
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
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtSalePerson_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_SalePersonEmployeeCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtSalePerson_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_SalePersonEmployee].Controls[0] as TextBox), e);
                    }
                }
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtComplainTypeUserDefineType_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ComplainTypeUserDefineTypeCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtComplainTypeUserDefineType_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ComplainTypeUserDefineType].Controls[0] as TextBox), e);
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
                if (e.CommandName == RadGrid.DeleteCommandName || e.CommandName == RadGrid.PerformInsertCommandName)
                {
                    BL_Common.Grid_Common_Function.Set_Serial_Number((Session["SD_TCustomerComplaintsDetail"] as DataSet).Tables[0], pconst_grdItemInformation_Edit, pconst_grdItemInformation_Delete, pconst_grdItemInformation_SerialNo);
                }
                //if (e.CommandName != RadGrid.PerformInsertCommandName)
                //{
                //    ViewState["CustomerComplaint_Detail_SerialNo"] = 0;
                //}
            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                Session["SD_TCustomerComplaintsDetail"] = null;
                Session["SD_TCustomerComplaintsDetail"] = (Session["SD_TCustomerComplaintsDetail_Original"] as DataSet).Copy();
                //ViewState["CustomerComplaint_Detail_SerialNo"] = 0;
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
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["SD_TCustomerComplaintsDetail"];

                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdItemInformation, true) == false)
                    {
                        e.Canceled = true;
                    }
                    ViewState["OrganizationUnitID"] = Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value);

                    if (Convert.ToInt32(ViewState["OrganizationUnitID"]) == 0)
                    {
                        e.Canceled = true;
                        ajxmngr.Alert((ViewState["SD_TCustomerComplaints_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);

                    }
                    else if (cmbRefDocType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        e.Canceled = true;
                        ajxmngr.Alert((ViewState["SD_TCustomerComplaints_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirty]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                    }
                    else
                    {
                        e.Canceled = false;
                    }

                    ViewState["IsInitInsertMode"] = true;

                }
            }
        }

        protected void grdItemInformation_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdItemInformation.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdItemInformation, (Session["SD_TCustomerComplaintsDetail"] as DataSet).Tables[pconstDataSet_Table_SD_TcustomerComplaints], pconst_grdItemInformation_Edit, pconst_grdItemInformation_Delete, i);
                    //for (int j = 0; j < (grdItemInformation.Items[i][grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ProblemSinceDate].UniqueName].Controls.Count); j++)
                    //{
                    //    if ((grdItemInformation.Items[i][grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ProblemSinceDate].UniqueName].Controls[j] is TextBox))
                    //    {
                    //        if ((grdItemInformation.Items[i][grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ProblemSinceDate].UniqueName].Controls[j] as TextBox).Text != "")
                    //        {
                    //            (grdItemInformation.Items[i][grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ProblemSinceDate].UniqueName].Controls[j] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (grdItemInformation.Items[i][grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ProblemSinceDate].UniqueName].Controls[j] as TextBox).Text)).ToShortDateString());
                    //        }
                    //    }

                    //}
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, null, grdItemInformation,
                    pconst_grdItemInformation_SerialNo,
                    pconst_grdItemInformation_RefDocUnits,
                    pconst_grdItemInformation_Units,
                    pconst_grdItemInformation_CreationDate,
                    pconst_grdItemInformation_ModificationDate);
        }

        protected void grdItemInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdItemInformation.DataSource = (DataSet)Session["SD_TCustomerComplaintsDetail"];
            }
        }

        protected void grdItemInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdItemInformation, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                if (grdItemInformation.MasterTableView.IsItemInserted == true)
                {
                    if (((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_Itemtype); ;

                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox);
                    }
                    if (((e.Item as GridEditableItem)[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || ((e.Item as GridEditableItem)[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue == "")
                    {
                        ((e.Item as GridEditableItem)[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stocktype_stocksubtype_mapping);
                    }
                    if (((e.Item as GridEditableItem)[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || ((e.Item as GridEditableItem)[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue == "")
                    {
                        ((e.Item as GridEditableItem)[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stockstatus);
                    }
                    if (((e.Item as GridEditableItem)[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || ((e.Item as GridEditableItem)[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).SelectedValue == "")
                    {
                        ((e.Item as GridEditableItem)[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stocktype);
                    }
                    BL_Common.Grid_Common_Function.Set_StockSubType((e.Item as GridEditableItem), Convert.ToByte(((e.Item as GridEditableItem)[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).SelectedValue), pconst_grdItemInformation_StockSubTypeID);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox);

                }

                if (((e.Item as GridEditableItem)[pconst_grdItemInformation_ComplainTypeUserDefineTypeID].Controls[0] as RadNumericTextBox).Text == BL_Common.Common.Const_Zero_Value_In_String_DataType || ((e.Item as GridEditableItem)[pconst_grdItemInformation_ComplainTypeUserDefineTypeID].Controls[0] as RadNumericTextBox).Text == "")
                {
                    (item[pconst_grdItemInformation_ComplainTypeUserDefineTypeID].Controls[0] as RadNumericTextBox).Text = hdfComplaintTypeID.Value;
                    (item[pconst_grdItemInformation_ComplainTypeUserDefineTypeCode].Controls[0] as TextBox).Text = hdfComplaintTypeCode.Value;
                    (item[pconst_grdItemInformation_ComplainTypeUserDefineType].Controls[0] as TextBox).Text = hdfComplaintType.Value;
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
                    (item[pconst_grdItemInformation_Item_nonComp].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdItemInformation_Item_nonComp].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                    (item[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                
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
                    (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;

                    if ((grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName.Contains("#")) == false)
                    {
                        (item[pconst_grdItemInformation_Item_nonComp].Controls[0] as TextBox).ReadOnly = true;
                        (item[pconst_grdItemInformation_Item_nonComp].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    }
                    else
                    {
                        (item[pconst_grdItemInformation_Item].Controls[0] as TextBox).ReadOnly = true;
                        (item[pconst_grdItemInformation_Item].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    }
                    if ((grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName.Contains("#")))
                    {
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName = grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName.Remove(grdItemInformation.MasterTableView.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName.IndexOf("#"));
                    }
                }

                //(item[pconst_grdItemInformation_Units].Controls[0] as RadNumericTextBox).MinValue = 0;
                //(item[pconst_grdItemInformation_Units].Controls[0] as RadNumericTextBox).MaxValue = 922337203685477;

                //if ((item[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked == true)
                //{
                //    (item[pconst_grdItemInformation_Units].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 2;
                //    (item[pconst_grdItemInformation_Units].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = false;
                //}
                //else
                //{
                //    (item[pconst_grdItemInformation_Units].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 0;
                //    (item[pconst_grdItemInformation_Units].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = true;
                //}

                //(item[pconst_grdItemInformation_Units].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptArrowKeys = false;
                //(item[pconst_grdItemInformation_Units].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptMouseWheel = false;

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    (item[pconst_grdItemInformation_ComplainTypeUserDefineType].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdItemInformation_ComplainTypeUserDefineType].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ComplainTypeUserDefineType].HeaderStyle.Font.Italic = true;
                }
                else
                {
                    (item[pconst_grdItemInformation_ComplainTypeUserDefineType].Controls[0] as TextBox).ReadOnly = false;
                    (item[pconst_grdItemInformation_ComplainTypeUserDefineType].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ComplainTypeUserDefineType].HeaderStyle.Font.Italic = false;
                }

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    (item[pconst_grdItemInformation_SalePersonEmployee].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdItemInformation_SalePersonEmployee].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_SalePersonEmployee].HeaderStyle.Font.Italic = true;
                }
                else
                {
                    (item[pconst_grdItemInformation_SalePersonEmployee].Controls[0] as TextBox).ReadOnly = false;
                    (item[pconst_grdItemInformation_SalePersonEmployee].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_SalePersonEmployee].HeaderStyle.Font.Italic = false;
                }
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    (item[pconst_grdItemInformation_UOM].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdItemInformation_UOM].Controls[0] as TextBox).BorderStyle = BorderStyle.None;


                }
                else
                {
                    (item[pconst_grdItemInformation_UOM].Controls[0] as TextBox).ReadOnly = false;

                }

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
                //ViewState["CustomerComplaint_Detail_SerialNo"] = grdItemInformation.Items.Count+1;
                //if ((item[pconst_grdItemInformation_SerialNo].Controls[0] as RadNumericTextBox).Text != "")
                //{
                //    ViewState["CustomerComplaint_Detail_SerialNo"] = (item[pconst_grdItemInformation_SerialNo].Controls[0] as RadNumericTextBox).Text;
                //}
                //if (Convert.ToInt32((item[pconst_grdItemInformation_CustomerComplaintDetailID].Controls[0] as RadNumericTextBox).Text == "" ? 0.ToString() : (item[pconst_grdItemInformation_CustomerComplaintDetailID].Controls[0] as RadNumericTextBox).Text) != 0)
                //{
                //    ViewState["CustomerComplaint_Detail_SerialNo"] = 0;
                //}
                //(item[pconst_grdItemInformation_RefDocUnits].Controls[0] as RadNumericTextBox).ReadOnly = true;

                if (cmbRefDocType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    if (cmbRefDocType.SelectedValue == Convert.ToString((Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip))))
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
                            (item[pconst_grdItemInformation_Item1].Controls[0] as TextBox).ReadOnly = true;
                        }
                        else
                        {
                            (item[pconst_grdItemInformation_Item1.Remove(pconst_grdItemInformation_Item1.Length - 1)].Controls[0] as TextBox).ReadOnly = true;
                        }
                        //(item[pconst_grdItemInformation_Item1].Controls[0] as TextBox).ReadOnly = true;
                        //(item[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).ReadOnly = true;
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

                        if ((grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemCode].UniqueName.Contains("#")) == true)
                        {
                            grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemCode].UniqueName = grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemCode].UniqueName.Remove(grdItemInformation.MasterTableView.Columns[pconst_grdItemInformation_ColIndex_ItemCode].UniqueName.IndexOf("#"));
                            (item[pconst_grdItemInformation_ItemCode.Remove(pconst_grdItemInformation_ItemCode.Length - 1)].Controls[0] as TextBox).ReadOnly = true;

                        }
                        else
                        {
                            (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = true;
                            (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                        }


                        (item[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).Enabled = false;
                        (item[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).Enabled = false;
                        (item[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).Enabled = false;
                    }

                }

                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdItemInformation_RefDocUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, (item[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_Units, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);

                (item[pconst_grdItemInformation_SerialNo].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_SerialNo].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdItemInformation_RefDocUnits].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_RefDocUnits].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdItemInformation_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdItemInformation_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdItemInformation_ModificationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdItemInformation_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;


                //BL_Common.Grid_Common_Function.Set_Grid_Calender_Property(Session, item, grdItemInformation, pconst_grdItemInformation_ProblemSinceDate, pconst_grdItemInformation_ProblemSinceDate_TextBoxID, pconst_grdItemInformation_ProblemSinceDate_CalenderID);

                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (e.Item as GridEditableItem), grdItemInformation,
                    pconst_grdItemInformation_SerialNo,
                    pconst_grdItemInformation_RefDocUnits,
                    pconst_grdItemInformation_Units,
                    pconst_grdItemInformation_CreationDate,
                    pconst_grdItemInformation_ModificationDate);
            }

            if (e.Item is GridCommandItem)
            {
                //BL_Common.MultiLanguage.Get_OtherLanguage_DetailText(Session, (ViewState["SD_TCustomerComplaints_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], (e.Item as GridCommandItem), (byte)BL_Common.Common.Auto_Commom_ControlState.Zero);

                // hdfFixedColumnText1.Value = pconst_grdItemInformation_ItemCode + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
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
                Session["grdItemInformation_Row"] = e;
                if (objLogin_Information.MultiLanguageSupported == true)
                {

                    BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, (item[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_Units, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);

                    //(item[pconst_grdItemInformation_Units].Controls[0] as RadNumericTextBox).MinValue = 0;
                    //(item[pconst_grdItemInformation_Units].Controls[0] as RadNumericTextBox).MaxValue = 922337203685477;

                    //if ((item[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked == true)
                    //{
                    //    (item[pconst_grdItemInformation_Units].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 2;
                    //    (item[pconst_grdItemInformation_Units].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = false;
                    //}
                    //else
                    //{
                    //    (item[pconst_grdItemInformation_Units].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 0;
                    //    (item[pconst_grdItemInformation_Units].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = true;
                    //}

                    //(item[pconst_grdItemInformation_Units].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptArrowKeys = false;
                    //(item[pconst_grdItemInformation_Units].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptMouseWheel = false;


                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtItem_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtUOM_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_UOMCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ComplainTypeUserDefineTypeCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ComplainTypeUserDefineTypeCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtComplainTypeUserDefineType_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, ((e.Item as GridEditableItem)[pconst_grdItemInformation_ComplainTypeUserDefineTypeCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_ComplainTypeUserDefineTypeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID, (short)BL_Common.Common.Enum_SoftwareSubComponent.Customer_Complaints_Type);

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_SalePersonEmployeeCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_SalePersonEmployeeCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtSalePerson_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, ((e.Item as GridEditableItem)[pconst_grdItemInformation_SalePersonEmployeeCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_SalePersonEmployeeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);
                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtItem_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox).TextChanged += new EventHandler(txtUOM_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_UOM.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ComplainTypeUserDefineType].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ComplainTypeUserDefineType].Controls[0] as TextBox).TextChanged += new EventHandler(txtComplainTypeUserDefineType_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, ((e.Item as GridEditableItem)[pconst_grdItemInformation_ComplainTypeUserDefineType].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_ComplainTypeUserDefineType.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID, (short)BL_Common.Common.Enum_SoftwareSubComponent.Customer_Complaints_Type);

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_SalePersonEmployee].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_SalePersonEmployee].Controls[0] as TextBox).TextChanged += new EventHandler(txtSalePerson_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, ((e.Item as GridEditableItem)[pconst_grdItemInformation_SalePersonEmployee].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_SalePersonEmployee.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);
                }

                ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbItemNature_SelectedIndexChanged);
                ((e.Item as GridEditableItem)[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbStockType_SelectedIndexChanged);

                BL_Common.Grid_Common_Function.Set_Numeric_Fields_Attribute_For_Arabic_Conversion(Session, false, (e.Item as GridEditableItem), grdItemInformation, pconst_grdItemInformation_Units);
            }
        }

        protected void grdItemInformation_CustomAggregate(object sender, GridCustomAggregateEventArgs e)
        {
            double varTotalNetQuantity = 0;

            if ((Session["SD_TCustomerComplaintsDetail"] as DataSet).Tables.Count > 0)
            {
                foreach (DataRow row in (Session["SD_TCustomerComplaintsDetail"] as DataSet).Tables[0].Rows)
                {
                    if (Convert.ToBoolean(row[pconst_grdItemInformation_Delete]) == false)
                    {
                        varTotalNetQuantity = varTotalNetQuantity + Convert.ToDouble(row[pconst_grdItemInformation_Units.Remove(pconst_grdItemInformation_Units.Length - 1)]);
                    }
                }

            }
            if (e.Column.UniqueName == pconst_grdItemInformation_Units)
            {
                e.Result = varTotalNetQuantity;
            }

        }

        protected void cmbItemNature_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;

            if (Convert.ToByte((sender as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
            {
                (varGridEditableItem[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).Enabled = true;
                (varGridEditableItem[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).Enabled = true;
                (varGridEditableItem[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).Enabled = true;
                if ((grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName.Contains("#")) == false)
                {
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName = pconst_grdItemInformation_ItemID;
                }

                if ((grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName.Contains("#")))
                {
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName.Remove(grdItemInformation.MasterTableView.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName.IndexOf("#"));
                }

                if ((varGridEditableItem[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || (varGridEditableItem[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue == "")
                {
                    (varGridEditableItem[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stocktype_stocksubtype_mapping);
                }
                if ((varGridEditableItem[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || (varGridEditableItem[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue == "")
                {
                    (varGridEditableItem[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stockstatus);
                }
                if ((varGridEditableItem[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || (varGridEditableItem[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).SelectedValue == "")
                {
                    (varGridEditableItem[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stocktype);
                }
                BL_Common.Grid_Common_Function.Set_StockSubType(varGridEditableItem, Convert.ToByte((varGridEditableItem[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).SelectedValue), pconst_grdItemInformation_StockSubTypeID);


                (varGridEditableItem[pconst_grdItemInformation_Item_nonComp].Controls[0] as TextBox).Text = "";
                if ((grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName.Contains("#")) == false)
                {
                    (varGridEditableItem[pconst_grdItemInformation_Item1.Remove(pconst_grdItemInformation_Item1.IndexOf("#"))].Controls[0] as TextBox).Text = "";
                }
                else
                {
                    (varGridEditableItem[pconst_grdItemInformation_Item1].Controls[0] as TextBox).Text = "";
                }
                (varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_UOM].Controls[0] as TextBox).Text = "";

                (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = false;
                (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;

                (varGridEditableItem[pconst_grdItemInformation_Item_nonComp].Controls[0] as TextBox).ReadOnly = true;
                (varGridEditableItem[pconst_grdItemInformation_Item_nonComp].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (varGridEditableItem[pconst_grdItemInformation_Item_nonComp].Controls[0] as TextBox).Text = "";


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
                (varGridEditableItem[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).Enabled = false;
                (varGridEditableItem[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).Enabled = false;
                (varGridEditableItem[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).Enabled = false;
                (varGridEditableItem[pconst_grdItemInformation_ItemID.Remove(pconst_grdItemInformation_ItemID.IndexOf("#"))].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).Text = "";
                //(varGridEditableItem[pconst_grdItemInformation_Item1].Controls[0] as TextBox).Text = "";
                if ((grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName.Contains("#")) == false)
                {
                    (varGridEditableItem[pconst_grdItemInformation_Item1.Remove(pconst_grdItemInformation_Item1.IndexOf("#"))].Controls[0] as TextBox).Text = "";
                }
                else
                {
                    (varGridEditableItem[pconst_grdItemInformation_Item1].Controls[0] as TextBox).Text = "";
                }
                (varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_UOM].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                (varGridEditableItem[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                (varGridEditableItem[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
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

                (varGridEditableItem[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).Enabled = false;
                (varGridEditableItem[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).Enabled = false;
                (varGridEditableItem[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).Enabled = false;

                (varGridEditableItem[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                (varGridEditableItem[pconst_grdItemInformation_StockSubTypeID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                (varGridEditableItem[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                if ((grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName.Contains("#")) == false)
                {
                    (varGridEditableItem[pconst_grdItemInformation_Item_nonComp].Controls[0] as TextBox).ReadOnly = true;
                    (varGridEditableItem[pconst_grdItemInformation_Item_nonComp].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                }
                else
                {
                    (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).ReadOnly = true;
                    (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                }
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox));
            }
        }

        protected void txtItem_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, (hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value, 0, 0, 0, (sender as TextBox).Text.Trim(), 0, 0);
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow,
            //objLogin_Information.LoginCompanyID, objLogin_Information.LoginWarehouseID, (hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value), 0, 0, 0, (sender as TextBox).Text.Trim(), true, true, 0, 0, BL_Common.Common.Enum_SituationID.Three);
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow,
            //   objLogin_Information.LoginCompanyID, objLogin_Information.LoginWarehouseID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value), 0, 0, 0, (sender as TextBox).Text.Trim(), true, true, 0, 0, BL_Common.Common.Enum_SituationID.Three);
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow,
               objLogin_Information.LoginCompanyID, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value), 0, 0, 0, (sender as TextBox).Text.Trim(), false, true, 0, 0, 0, BL_Common.Common.Enum_SituationID.Three);

            (varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            if ((grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName.Contains("#")) == false)
            {
                (varGridEditableItem[pconst_grdItemInformation_Item_nonComp].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            }
            else
            {
                (varGridEditableItem[pconst_grdItemInformation_Item.Remove(pconst_grdItemInformation_Item.IndexOf("#"))].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            }
            (varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text = My_DataRow["salesUOMID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).Text = My_DataRow["SalesUOMCode"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_UOM].Controls[0] as TextBox).Text = My_DataRow["SalesUOM"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["DecimalAllowed"].ToString() == "" ? "false" : My_DataRow["DecimalAllowed"].ToString());

            //if ((varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked == true)
            //{
            //    (varGridEditableItem[pconst_grdItemInformation_Units].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 2;
            //    (varGridEditableItem[pconst_grdItemInformation_Units].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = false;
            //}
            //else
            //{
            //    (varGridEditableItem[pconst_grdItemInformation_Units].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 0;
            //    (varGridEditableItem[pconst_grdItemInformation_Units].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = true;
            //}

            //(varGridEditableItem[pconst_grdItemInformation_Units].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptArrowKeys = false;
            //(varGridEditableItem[pconst_grdItemInformation_Units].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptMouseWheel = false;

            BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, varGridEditableItem, (varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_Units, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);

            ViewState["SearchComponentButtonClicked"] = false;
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
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox));
                }
                BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session, grdItemInformation, (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemCode].UniqueName].Controls[0] as TextBox).Text, (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).Text);
            }

        }

        protected void txtUOM_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName.Contains("#"))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_UOMCode.ToString()), out My_DataRow, (sender as TextBox).Text.Trim(), ((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text), false, true, BL_Common.Common.Enum_SituationID.Two);
            }
            else
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_UOMCode.ToString()), out My_DataRow, (sender as TextBox).Text.Trim(), ((varGridEditableItem[pconst_grdItemInformation_ItemID_nonComp].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_ItemID_nonComp].Controls[0] as RadNumericTextBox).Text), false, true, BL_Common.Common.Enum_SituationID.Two);
            }
            (varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_UOM].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString(); ViewState["SearchComponentButtonClicked"] = false;
            (varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["DecimalAllowed"].ToString() == "" ? "false" : My_DataRow["DecimalAllowed"].ToString());

            //(varGridEditableItem[pconst_grdItemInformation_Units].Controls[0] as RadNumericTextBox).MinValue = 0;
            //(varGridEditableItem[pconst_grdItemInformation_Units].Controls[0] as RadNumericTextBox).MaxValue = 922337203685477;

            //if ((varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked == true)
            //{
            //    (varGridEditableItem[pconst_grdItemInformation_Units].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 2;
            //    (varGridEditableItem[pconst_grdItemInformation_Units].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = false;
            //}
            //else
            //{
            //    (varGridEditableItem[pconst_grdItemInformation_Units].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 0;
            //    (varGridEditableItem[pconst_grdItemInformation_Units].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = true;
            //}

            //(varGridEditableItem[pconst_grdItemInformation_Units].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptArrowKeys = false;
            //(varGridEditableItem[pconst_grdItemInformation_Units].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptMouseWheel = false;

            BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, varGridEditableItem, (varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_Units, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);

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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox));

            }

        }

        protected void txtComplainTypeUserDefineType_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_ComplainTypeUserDefineTypeCode.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Customer_Complaints_Type, (sender as  TextBox).Text.Trim(), false, false, BL_Common.Common.Enum_SituationID.None);
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_ComplainTypeUserDefineTypeCode.ToString()), out My_DataRow, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, BL_Common.Common.Enum_SoftwareSubComponent.Customer_Complaints_Type, (sender as TextBox).Text.Trim(), true, true, BL_Common.Common.Enum_SituationID.None);
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_ComplainTypeUserDefineTypeCode.ToString()), out My_DataRow, 0, BL_Common.Common.Enum_SoftwareSubComponent.Customer_Complaints_Type, (sender as TextBox).Text.Trim(), false, false, BL_Common.Common.Enum_SituationID.None);
            (varGridEditableItem[pconst_grdItemInformation_ComplainTypeUserDefineTypeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_ComplainTypeUserDefineTypeCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_ComplainTypeUserDefineType].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString(); if ((varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text == "")
                ViewState["SearchComponentButtonClicked"] = false;
            if ((varGridEditableItem[pconst_grdItemInformation_ComplainTypeUserDefineTypeID].Controls[0] as RadNumericTextBox).Text == "")
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ComplainTypeUserDefineTypeCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ComplainTypeUserDefineType].Controls[0] as TextBox));
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_CriticalityID].Controls[0] as RadComboBox));

            }

        }

        protected void txtSalePerson_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Four, false, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_SalePersonEmployeeCode.ToString()), out My_DataRow);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_SalePersonEmployeeCode.ToString()), out My_DataRow);
            (varGridEditableItem[pconst_grdItemInformation_SalePersonEmployeeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_SalePersonEmployeeCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_SalePersonEmployee].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["SearchComponentButtonClicked"] = false;
            if ((varGridEditableItem[pconst_grdItemInformation_SalePersonEmployeeID].Controls[0] as RadNumericTextBox).Text == "")
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_SalePersonEmployeeCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_SalePersonEmployee].Controls[0] as TextBox));
                }

            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Remark].Controls[0] as TextBox));

            }

        }

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (varColumnUniqueName == pconst_grdItemInformation_ItemNatureID)
                {
                    ajxmngr.Alert((ViewState["SD_TCustomerComplaints_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_ItemNatureID, false);
                }

                if (varColumnUniqueName == pconst_grdItemInformation_ItemID)
                {
                    ajxmngr.Alert((ViewState["SD_TCustomerComplaints_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_ItemCode, false);
                }

                if (varColumnUniqueName == pconst_grdItemInformation_Item)
                {

                    ajxmngr.Alert((ViewState["SD_TCustomerComplaints_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_UOMCode, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_Item, false);
                    }
                }


                if (varColumnUniqueName == pconst_grdItemInformation_UOMID)
                {
                    ajxmngr.Alert((ViewState["SD_TCustomerComplaints_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_UOMCode, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_UOM, false);
                    }

                }
                if (varColumnUniqueName == pconst_grdItemInformation_StockSubTypeID)
                {
                    ajxmngr.Alert((ViewState["SD_TCustomerComplaints_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_StockSubTypeID, false);

                }
                if (varColumnUniqueName == pconst_grdItemInformation_StockStatusID)
                {
                    ajxmngr.Alert((ViewState["SD_TCustomerComplaints_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_StockStatusID, false);

                }
                if (varColumnUniqueName == pconst_grdItemInformation_Units)
                {
                    ajxmngr.Alert((ViewState["SD_TCustomerComplaints_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_Units, false);
                }
                if (varColumnUniqueName == pconst_grdItemInformation_CriticalityID)
                {
                    ajxmngr.Alert((ViewState["SD_TCustomerComplaints_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_CriticalityID, false);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                throw ex;
            }
        }

        protected void cmbAddress_SelectedIndexChanged(object sender, EventArgs e)
        {
            SetAddressAttrubute();
        }

        private void SetAddressAttrubute()
        {
            if (cmbAddress.SelectedValue != "" && cmbAddress.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                btnAddressDetail.Attributes.Add("onclick", "Open_CommonAddressDetailWindow(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints) + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Address) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints) + "," + Convert.ToInt32(cmbAddress.SelectedValue) + "," + Convert.ToInt32(ViewState["CustomerComplaintID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["CustomerComplaintID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]) + "," + 1 + "," + cmbCustomerType.SelectedValue + ",'" + (cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("lblCode") as Label).Text.Trim() + "','" + (cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("lblDescription") as Label).Text.Trim() + "')");
                btnAddressDetail.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnAddressDetail);
            }
            else
            {
                btnAddressDetail.Enabled = false;
                btnAddressDetail.Attributes.Remove("onclick");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnAddressDetail);
            }
        }


        protected void cmbCustomerType_SelectedIndexChanged(object sender, EventArgs e)
        {
            SetCustomerControl();
            if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
                //Set_MultiLanguage_Attribute(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent_Functions.GateEntry_Purchase_Order));
            }
            else if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular))
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerType);
            }
        }
        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["SD_TCustomerComplaintsDetail"];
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
                                DataSet_Row[pconst_grdItemInformation_Delete] = false;
                                DataSet_Row[pconst_grdItemInformation_CustomerComplaintDetailID] = 0;
                                //DataSet_Row[pconst_grdItemInformation_SerialNo] = grdItemInformation.Items.Count + 1;
                                //ViewState["CustomerComplaint_Detail_SerialNo"] = grdItemInformation.Items.Count + 1;
                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);
                                Session["SD_TCustomerComplaintsDetail"] = SQL_MyDataSet_Detail_Information;
                                grdItemInformation.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdItemInformation_Edit] = true;
                                Session["SD_TCustomerComplaintsDetail"] = SQL_MyDataSet_Detail_Information;
                            }
                            if ((cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue) == BL_Common.Common.Const_Zero_Value_In_String_DataType || txtRefDocNumber.Text == "")
                            {
                                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdItemInformation.Items.Count + " );", true);
                            }
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["SD_TCustomerComplaintsDetail"];
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[e.Item.ItemIndex][pconst_grdItemInformation_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[e.Item.ItemIndex][pconst_grdItemInformation_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows[e.Item.ItemIndex][pconst_grdItemInformation_Delete].ToString()));
                    Session["SD_TCustomerComplaintsDetail"] = SQL_MyDataSet_Detail_Information;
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

        protected void txtCustomerCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (grdItemInformation.Items.Count != 0)
            {
                if ((Convert.ToBoolean(ViewState["ProperReference_GetDetail"]) == true) && ((Session["SD_TCustomerComplaintsDetail"] as DataSet).Tables[pconstDataSet_Table_SD_TcustomerComplaints].Rows.Count > 0))
                {
                    BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                    ViewState["ConfirmationPostBack_Customer"] = true;
                    return;
                }
            }
            if (hdfOrganizationUnitID.Value != "")
            {

                DataRow My_DataRow = null;
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, txtCustomerCode.Text.Trim(), false, false, true, 0, 0, (byte)BL_Common.Common.Enum_Auto_sd_natureofbusiness.Trader_Sale);
                //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow, objLogin_Information.LoginLanguageID, objLogin_Information.OrganizationLanguageID, 0, txtCustomerCode.Text, 0,0,false, false,(short)BL_Common.Common.Enum_SoftwareSubComponent_Functions.None);
                //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, txtCustomerCode.Text.Trim(), 0, 0, 0, 0, false, true, BL_Common.Common.Enum_SituationID.None);
                hdfCustomerID.Value = My_DataRow["ID"].ToString();
                txtCustomerCode.Text = My_DataRow["Code"].ToString();
                txtCustomer.Text = My_DataRow["Description"].ToString();
                hdfCustomerBranchID.Value = My_DataRow["BranchID"].ToString();
                txtCustomerBranchCode.Text = My_DataRow["BranchCode"].ToString();
                txtCustomerBranch.Text = My_DataRow["Branch"].ToString();
                txtContactPerson.Text = My_DataRow["ContactPerson"].ToString();
                
                ViewState["ImageButtonClicked"] = false;
                ViewState["CustomerID"] = hdfCustomerID.Value;
                ViewState["CustomerCode"] = txtCustomerCode.Text;
                //Setting_Focust_To_First_Possible_Control(sender as Control);
                //Setting_Focust_To_First_Possible_Control();

            }
            else
            {
                ajxmngr.Alert((ViewState["SD_TCustomerComplaints_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }

            if (hdfCustomerID.Value != "")
            {
                if (hdfCustomerBranchID.Value != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerBranchCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
        }

        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (refDoc_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                try
                {
                    setRefDocDetail(Convert.ToInt16(cmbRefDocType.SelectedValue));
                    ViewState["ProperReference_GetDetail"] = true;
                    Set_Grid_Value_From_DataSet(0, objLogin_Information.LoginReferenceID, Convert.ToByte(BL_Common.Common.Enum_SituationID.One), false);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);

                }
                catch
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
        }

        protected void txtRefDocNumber_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


            if (hdfOrganizationUnitID.Value != "")
            {
                if ((Convert.ToBoolean(ViewState["ProperReference_GetDetail"]) == true) && grdItemInformation.Items.Count > 0 || grdItemInformation.MasterTableView.IsItemInserted == true)
                {
                    BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                    ViewState["ConfirmationPostBack_RefDocNo"] = true;
                    return;
                }
                if ((cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue) == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    ajxmngr.Alert((ViewState["SD_TCustomerComplaints_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                }
                else
                {
                    Search_Ref_Doc_No();
                    //Setting_Focust_To_First_Possible_Control(sender as Control);
                    //Setting_Focust_To_First_Possible_Control();
                }
            }
            else
            {
                txtRefDocNumber.Text = "";
                hdfRefDocID.Value = "";
                hdfRefDocReferenceID.Value = "";
                txtRefDocDate.Text = "";
                ajxmngr.Alert((ViewState["SD_TCustomerComplaints_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }


        private void Search_Ref_Doc_No()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow = null; DataSet My_DataSet = new DataSet(); //SqlDataAdapter My_SqlDataAdapter;
            if (Convert.ToInt16(cmbRefDocType.SelectedValue) == (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip)
            {
                ViewState["ProperReference_GetDetail"] = false;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Five, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip, txtRefDocNumber.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNumber.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value), 0, objLogin_Information.LoginReferenceID, BL_Common.Common.Enum_Common_Status.Closed, txtRefDocNumber.Text.Trim(), 0, 0, "", BL_Common.Common.Enum_SituationID.Five);
              // Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Five, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip, txtRefDocNumber.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNumber.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value), 0, objLogin_Information.LoginReferenceID, BL_Common.Common.Enum_Common_Status.Closed, txtRefDocNumber.Text.Trim(), 0, 0, "", BL_Common.Common.Enum_SituationID.Four);
                hdfRefDocID.Value = My_DataRow["ID"].ToString();
                hdfRefDocReferenceID.Value = My_DataRow["ReferenceID"].ToString();
                txtRefDocNumber.Text = My_DataRow["TransactionNumber"].ToString();
                if ((My_DataRow["TransactionDate"]).ToString() == "" || Convert.ToDateTime(My_DataRow["TransactionDate"]) == objLogin_Information.NullDate)
                {
                    txtRefDocDate.Text = "";
                }
                else
                {
                    txtRefDocDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(My_DataRow["TransactionDate"]).ToShortDateString());
                }
                ViewState["RefDocNo"] = txtRefDocNumber.Text;
                ViewState["ConfirmationPostBack_RefDocNo"] = false;
            }
            else if (Convert.ToInt16(cmbRefDocType.SelectedValue) == (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice)
            {
                ViewState["ProperReference_GetDetail"] = false;

                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice, txtRefDocNumber.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNumber.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, objLogin_Information.LoginReferenceID, BL_Common.Common.Enum_Common_Status.Authorize, txtRefDocNumber.Text.Trim(), Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToString(txtCustomerName.Text.Trim()), 0, 0, BL_Common.Common.Enum_SituationID.None);
                //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice, txtRefDocNumber.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNumber.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice_ItemBased, objLogin_Information.LoginReferenceID, BL_Common.Common.Enum_Common_Status.Authorize, txtRefDocNumber.Text.Trim(), 0, 0, "", 0, 0, BL_Common.Common.Enum_SituationID.None);
                //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Five, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip, txtRefDocNumber.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNumber.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value), 0, objLogin_Information.LoginReferenceID, BL_Common.Common.Enum_Common_Status.Closed, txtRefDocNumber.Text.Trim(), 0, 0, "", BL_Common.Common.Enum_SituationID.Five);
                hdfRefDocID.Value = My_DataRow["ID"].ToString();
                hdfRefDocReferenceID.Value = My_DataRow["ReferenceID"].ToString();
                txtRefDocNumber.Text = My_DataRow["TransactionNumber"].ToString();
                if ((My_DataRow["TransactionDate"]).ToString() == "" || Convert.ToDateTime(My_DataRow["TransactionDate"]) == objLogin_Information.NullDate)
                {
                    txtRefDocDate.Text = "";
                }
                else
                {
                    txtRefDocDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(My_DataRow["TransactionDate"]).ToShortDateString());
                }
                ViewState["RefDocNo"] = txtRefDocNumber.Text;
                ViewState["ConfirmationPostBack_RefDocNo"] = false;
            }
            else if (Convert.ToInt16(cmbRefDocType.SelectedValue) == (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice)
            {
                ViewState["ProperReference_GetDetail"] = false;

                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice, txtRefDocNumber.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNumber.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, objLogin_Information.LoginReferenceID, BL_Common.Common.Enum_Common_Status.Authorize, txtRefDocNumber.Text.Trim(), 0, 0, "", 0, BL_Common.Common.Enum_SituationID.None);
                hdfRefDocID.Value = My_DataRow["ID"].ToString();
                hdfRefDocReferenceID.Value = My_DataRow["ReferenceID"].ToString();
                txtRefDocNumber.Text = My_DataRow["TransactionNumber"].ToString();
                //dtpRefDocDate.Text = Convert.ToDateTime(My_DataRow["TransactionDate"]);
                if ((My_DataRow["TransactionDate"]).ToString() == "" || Convert.ToDateTime(My_DataRow["TransactionDate"]) == objLogin_Information.NullDate)
                {
                    txtRefDocDate.Text = "";
                }
                else
                {
                    txtRefDocDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(My_DataRow["TransactionDate"]).ToShortDateString());
                }
                ViewState["RefDocNo"] = txtRefDocNumber.Text;
                ViewState["ConfirmationPostBack_RefDocNo"] = false;
            }
            if (hdfRefDocID.Value == "")
            {
                hdfRefDocID.Value = "";
                hdfRefDocReferenceID.Value = "";
                txtRefDocNumber.Text = "";
                txtRefDocDate.Text = "";
                //cmbCustomerType.SelectedValue = "";
                hdfCustomerID.Value = "";
                txtCustomerCode.Text = "";
                txtCustomer.Text = "";

                hdfCustomerBranchID.Value = "";
                txtCustomerBranch.Text = "";
                txtCustomerBranchCode.Text = "";

                txtCustomerName.Text = "";
                txtContactPerson.Text = "";

                //  setDisableEnableControls(true);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumber);
            }
            else
            {
                setRefDocDetail(Convert.ToInt16(cmbRefDocType.SelectedValue));
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
            }
            ViewState["ImageButtonClicked"] = false;
        }
        private void setDisableEnableControls(bool setValue)
        {
            cmbCustomerType.Enabled = false;
            txtCustomerCode.ReadOnly = true;
            txtCustomer.ReadOnly = true;
            txtCustomerBranchCode.ReadOnly = true;
            txtCustomerBranch.ReadOnly = true;
            txtCustomerName.ReadOnly = true;
            txtContactPerson.ReadOnly = true;
        }

        private void setRefDocDetail(short cmbSelectedValue)
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow = null;
            if (cmbSelectedValue == (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip)
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip, txtRefDocNumber.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNumber.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value), Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value), Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value), BL_Common.Common.Enum_Common_Status.Authorize, txtRefDocNumber.Text.Trim(), 0, 0, "", BL_Common.Common.Enum_SituationID.Two);

                //  Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Five, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip, txtRefDocNumber.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNumber.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value), 0, objLogin_Information.LoginReferenceID, BL_Common.Common.Enum_Common_Status.Closed, txtRefDocNumber.Text.Trim(), 0, 0, "", BL_Common.Common.Enum_SituationID.Five);

                cmbCustomerType.SelectedValue = My_DataRow["OneTimeRegularID"].ToString();
                hdfCustomerID.Value = My_DataRow["CustomerID"].ToString();
                txtCustomerCode.Text = My_DataRow["CustomerCode"].ToString();
                txtCustomer.Text = My_DataRow["Customer"].ToString();
                hdfCustomerBranchID.Value = My_DataRow["CustomerBranchID"].ToString();
                txtCustomerBranchCode.Text = My_DataRow["CustomerBranchCode"].ToString();
                txtCustomerBranch.Text = My_DataRow["CustomerBranch"].ToString();
                txtContactPerson.Text = My_DataRow["ContactPerson"].ToString();
                txtCustomerName.Text = My_DataRow["CustomerName"].ToString();

                setDisableEnableControls(false);

                //Setting_Focust_To_First_Possible_Control(txtContractPONo);
                //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbPOAmendment, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.Common_Amendment, BL_Common.Common.Enum_ComboListType.Clt_Boundcode, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TContract, txtContractPONo.Text.Trim(), (byte)BL_Common.Common.Enum_SituationID.None);
            }

            else if (cmbSelectedValue == (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice)
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice, txtRefDocNumber.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNumber.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value), Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value), BL_Common.Common.Enum_Common_Status.Authorize, txtRefDocNumber.Text.Trim(), 0, 0, "", 0, BL_Common.Common.Enum_SituationID.Two);

                // Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice, txtRefDocNumber.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNumber.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, BL_Common.Common.Enum_Common_Status.Authorize, txtRefDocNumber.Text.Trim(), 0, BL_Common.Common.Enum_SituationID.None);



                cmbCustomerType.SelectedValue = My_DataRow["OneTimeRegularID"].ToString();
                if (Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
                {
                    hdfCustomerID.Value = My_DataRow["CustomerID"].ToString();
                    txtCustomerCode.Text = My_DataRow["CustomerCode"].ToString();
                    txtCustomer.Text = My_DataRow["Customer"].ToString();
                    hdfCustomerBranchID.Value = My_DataRow["CustomerBranchID"].ToString();
                    txtCustomerBranchCode.Text = My_DataRow["CustomerBranchCode"].ToString();
                    txtCustomerBranch.Text = My_DataRow["CustomerBranch"].ToString();
                    //txtContactPerson.Text = My_DataRow["ContactPerson"].ToString();
                }
                else
                {
                    txtCustomerName.Text = My_DataRow["Customer"].ToString();
                }
                setDisableEnableControls(false);
            }

            else if (cmbSelectedValue == (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice)
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice, txtRefDocNumber.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNumber.ID, out My_DataRow, objLogin_Information.LocalCurrencyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value), BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice_ItemBased, Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value), BL_Common.Common.Enum_Common_Status.Authorize, txtRefDocNumber.Text.Trim(), 0, 0, "", 0, 0, BL_Common.Common.Enum_SituationID.Two);

                //  Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice, txtRefDocNumber.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNumber.ID, out My_DataRow, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice_ItemBased, BL_Common.Common.Enum_Common_Status.Authorize, txtRefDocNumber.Text.Trim(), 0, 0, "", BL_Common.Common.Enum_SituationID.None);

                cmbCustomerType.SelectedValue = My_DataRow["OneTimeRegularID"].ToString();
                if (Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
                {
                    hdfCustomerID.Value = My_DataRow["CustomerID"].ToString();
                    txtCustomerCode.Text = My_DataRow["CustomerCode"].ToString();
                    txtCustomer.Text = My_DataRow["Customer"].ToString();
                    hdfCustomerBranchID.Value = My_DataRow["CustomerBranchID"].ToString();
                    txtCustomerBranchCode.Text = My_DataRow["CustomerBranchCode"].ToString();
                    txtCustomerBranch.Text = My_DataRow["CustomerBranch"].ToString();
                    txtContactPerson.Text = My_DataRow["ContactPerson"].ToString();
                }
                else
                {
                    txtCustomerName.Text = My_DataRow["Customer"].ToString();
                }
                setDisableEnableControls(false);
            }

            //Setting_Focust_To_First_Possible_Control(txtRefDocNumber);
            SetCustomerControl();
            //Setting_Focust_To_First_Possible_Control();

        }

        protected void txtSaleOrganizationCode_TextChanged(object sender, EventArgs e)
        {
            if (hdfOrganizationUnitID.Value != "")
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, txtSaleOrganizationCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSaleOrganizationCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, txtSaleOrganizationCode.Text.Trim(), true, true, BL_Common.Common.Enum_SituationID.None);

                hdfSaleOrganizationID.Value = My_DataRow["ID"].ToString();
                txtSaleOrganizationCode.Text = My_DataRow["Code"].ToString();
                txtSaleOrganizationDescription.Text = My_DataRow["Description"].ToString();
                ViewState["ImageButtonClicked"] = false;
                //Setting_Focust_To_First_Possible_Control(sender as Control);
                Setting_Focust_To_First_Possible_Control();
            }
            else
            {
                ajxmngr.Alert((ViewState["SD_TCustomerComplaints_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }

        }

        protected void txtCustomerName_TextChanged(object sender, EventArgs e)
        {
            if (hdfOrganizationUnitID.Value != "")
            {
                DataRow My_DataRow;
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, txtCustomerName.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerName.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, txtCustomerName.Text.Trim(), 0, 0, 0, 0, true, true, BL_Common.Common.Enum_SituationID.Two);
                txtCustomerName.Text = My_DataRow["CustomerName"].ToString();
                ViewState["CustomerName"] = txtCustomerName.Text.ToString();
                if (txtCustomerName.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbAddress);
                }
                ViewState["ImageButtonClicked"] = false;
            }
            else
            {
                ajxmngr.Alert((ViewState["SD_TCustomerComplaints_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString());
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
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info, txtCustomerBranchCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerBranchCode.ID, out My_DataRow,
                    Convert.ToInt32(hdfCustomerID.Value), 0, txtCustomerBranchCode.Text, objLogin_Information.NullDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));



                hdfCustomerBranchID.Value = My_DataRow["ID"].ToString();
                txtCustomerBranchCode.Text = My_DataRow["Code"].ToString();
                txtCustomerBranch.Text = My_DataRow["Description"].ToString();

                ViewState["ImageButtonClicked"] = false;

                if (txtCustomerBranchCode.Text != "")
                {
                    //Set_RefDoc_Focus();
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerBranchCode);
                }
            }
            else
            {
                ajxmngr.Alert((ViewState["SD_TCustomerComplaints_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
        }

        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (grdItemInformation.Items.Count > 0 || grdItemInformation.MasterTableView.IsItemInserted == true)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_OU"] = true;
                return;
            }
            else
            {
                //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow);
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtOrganizationUnitCode.Text.Trim());
                hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
                txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
                txtOrganizationUnit.Text = My_DataRow["Description"].ToString();
                hdfOUCalendarStartingDate.Value = My_DataRow["OUCalendarStartingDate"].ToString();
                ViewState["ImageButtonClicked"] = false;

                if (My_DataRow["ID"].ToString() != "")
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);

                    if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Sales_Organization_User))
                    {
                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, true, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, txtSaleOrganizationCode.Text.Trim(), false, true, txtSaleOrganizationCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, "", false, true, BL_Common.Common.Enum_SituationID.None);
                        hdfSaleOrganizationID.Value = My_DataRow["ID"].ToString();
                        txtSaleOrganizationCode.Text = My_DataRow["Code"].ToString();
                        txtSaleOrganizationDescription.Text = My_DataRow["Description"].ToString();

                        //hdfDistributionChannelID.Value = My_DataRow["DistributionChannelID"].ToString();
                        //txtDistributionChannelCode.Text = My_DataRow["DistributionChannelCode"].ToString();
                        //txtDistributionChannel.Text = My_DataRow["DistributionChannel"].ToString();
                    }

                    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                        Set_Numbering_System_ViewState();
                    }
                    else
                    {
                        txtNumberingSystem.Text = "";
                        Setting_Focust_To_First_Possible_Control();
                    }
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                    cmbNumberingSystem.Items.Clear();
                    cmbNumberingSystem.SelectedValue = "";
                    txtNumberingSystem.Text = "";
                    hdfSaleOrganizationID.Value = "";
                    txtSaleOrganizationCode.Text = "";
                    txtSaleOrganizationDescription.Text = "";

                }
                if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                {
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, txtSaleOrganizationCode.Text.Trim(), false, true, txtSaleOrganizationCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, "", false, true, BL_Common.Common.Enum_SituationID.None);
                    hdfSaleOrganizationID.Value = My_DataRow["ID"].ToString();
                    txtSaleOrganizationCode.Text = My_DataRow["Code"].ToString();
                    txtSaleOrganizationDescription.Text = My_DataRow["Description"].ToString();
                    Setting_Focust_To_First_Possible_Control();
                    //hdfDistributionChannelID.Value = My_DataRow["DistributionChannelID"].ToString();
                    //txtDistributionChannelCode.Text = My_DataRow["DistributionChannelCode"].ToString();
                    //txtDistributionChannel.Text = My_DataRow["DistributionChannel"].ToString();
                }

                if (Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value) != 0)
                {
                    hdfRefDocID.Value = "";
                    hdfRefDocReferenceID.Value = "";
                    txtRefDocNumber.Text = "";
                    txtRefDocDate.Text = "";
                    BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtRefDocNumber.ID, (sender as Control).ID, true);
                }

                if (Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value) != 0)
                {
                    hdfCustomerID.Value = "";
                    txtCustomerCode.Text = "";
                    txtCustomer.Text = "";


                    hdfCustomerBranchID.Value = "";
                    txtCustomerBranchCode.Text = "";
                    txtCustomerBranch.Text = "";
                    BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtCustomerCode.ID, (sender as Control).ID, true);
                }
            }

            ViewState["Remember_OU"] = txtOrganizationUnitCode.Text;
            //ViewState["Remember_SO"] = txtSaleOrganizationCode.Text;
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

        protected void txtComplaintNo_TextChanged(object sender, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["ImageButtonClicked"]) == true)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                DataRow My_DataRow;
                //                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints, txtComplaintNo.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtComplaintNo.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.RoleTypeID, objLogin_Information.LoginUserID, 0, objLogin_Information.LoginReferenceID, 0, txtComplaintNo.Text.Trim(), BL_Common.Common.Enum_SituationID.One);
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints, txtComplaintNo.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtComplaintNo.ID, out My_DataRow, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, objLogin_Information.LoginReferenceID, BL_Common.Common.Enum_Common_Status.Authorize, txtComplaintNo.Text.Trim(), BL_Common.Common.Enum_SituationID.One);
                ViewState["ImageButtonClicked"] = false;
                if (My_DataRow["TransactionNumber"].ToString() != "")
                {
                    hdfComplaintNo.Value = My_DataRow["ID"].ToString();
                    txtComplaintNo.Text = My_DataRow["TransactionNumber"].ToString();
                    dtpComplaintDate.SelectedDate = Convert.ToDateTime(My_DataRow["TransactionDate"].ToString());
                    ViewState["Search_From_TextChange"] = true;
                    btnSearch_Click(sender, e);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtComplaintNo);
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpComplaintDate);
            }
        }

        #region imageButton Click

        protected void imgbtnComplaintNo_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtComplaintNo_TextChanged(sender, e);
        }

        protected void imgbtnOrganizationUnit_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
        }

        protected void imgbtnSaleOrganization_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSaleOrganizationCode_TextChanged(sender, e);
        }

        protected void imgbtnRefDocNumber_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtRefDocNumber_TextChanged(sender, e);
        }
        protected void imgbtnCustomerName_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerName_TextChanged(sender, e);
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
        #endregion

        protected void dsCriticalityID_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsCriticalityID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_sd_criticality, objLogin_Information.LoginLanguageID, true);
        }

        protected void dsItemNature_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsItemNature, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_Itemtype);
        }

        protected void dsStockSubType_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsStockSubType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stocktype_stocksubtype_mapping, objLogin_Information.LoginLanguageID, Convert.ToByte(BL_Common.Common.Enum_StockTpe.Valueated_Stock), false, true);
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
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsStockStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stockstatus, objLogin_Information.LoginLanguageID, false, true);
        }

        protected void cmbRefDocType_SelectedIndexChanged(object sender, EventArgs e)
        {
            // ViewState["RefDocumentType"] = cmbRefDocType.SelectedValue;
            if (grdItemInformation.Items.Count > 0 || grdItemInformation.MasterTableView.IsItemInserted == true)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_RefDocType"] = true;
                return;
            }
            else
            {
                if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice))
                {
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice, txtRefDocNumber, txtRefDocNumber.ID, imgbtnRefDocNumber.ID, "", 0, "");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumber);
                }
                else if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice))
                {
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice, txtRefDocNumber, txtRefDocNumber.ID, imgbtnRefDocNumber.ID, "", 0, "");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumber);
                }
                else if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip))
                {
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip, txtRefDocNumber, txtRefDocNumber.ID, imgbtnRefDocNumber.ID, "", 0, "");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumber);
                }
                else
                {
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip, txtRefDocNumber, txtRefDocNumber.ID, imgbtnRefDocNumber.ID, "", 0, "");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                }
                setReferenceControl();
                ViewState["RefDocType"] = cmbRefDocType.SelectedValue;
                if (cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                }
                else if (txtRefDocNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumber);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }


            //txtRefDocNumber.Text = "";
            //hdfRefDocID.Value = "";
            //hdfRefDocReferenceID.Value = "";
            //dtpRefDocDate.Text = "";
        }

        #region Search_For_NumberingSystem
        protected void Search_For_NumberingSystem()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }
        #endregion


        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
            //Exit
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
                        if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints), (ViewState["SD_TCustomerComplaints_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints);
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
                                txtComplaintNo.Text = ViewState["CustomerComplaintsCode"].ToString();
                                ViewState["Search_From_TextChange"] = true;
                                btnSearch_Click(sender, e);


                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + ViewState["CustomerComplaintsCode"];

                            }
                            else
                            {
                                Clear_Page_Control(true);
                                Set_Operation_Button();

                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + ViewState["CustomerComplaintsCode"];

                            }
                            ViewState["CustomerComplaintsCode"] = "";
                            ViewState["ConfirmationPostBack_Save"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_OU"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtOrganizationUnitCode.ID, false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnGetDetail.ID.ToString(), false);

                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                Set_Grid_Value_From_DataSet(0, 0, 0, true);
                                txtOrganizationUnitCode_TextChanged(sender, e);

                                SetCustomerControl();
                            }
                            else
                            {
                                txtOrganizationUnitCode.Text = ViewState["Remember_OU"].ToString();
                            }
                            ViewState["ConfirmationPostBack_OU"] = false;
                            hdfSoftwareSubComponentID.Value = "";

                            Setting_Focust_To_First_Possible_Control();

                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Customer"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtCustomerCode.ID, false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdItemInformation.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                txtCustomerCode_TextChanged(sender, e);

                            }
                            else
                            {
                                txtCustomerCode.Text = ViewState["CustomerCode"].ToString();
                            }
                            Setting_Focust_To_First_Possible_Control();
                            ViewState["ProperReference_GetDetail"] = false;
                            ViewState["ConfirmationPostBack_Customer"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_RefDocType"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbRefDocType.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                ViewState["ProperReference_GetDetail"] = false;
                                if (cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                {
                                    if (txtRefDocNumber.Text != "")
                                    {
                                        txtRefDocDate.Text = "";
                                        txtRefDocNumber.Text = "";
                                        hdfRefDocID.Value = "";
                                        hdfRefDocReferenceID.Value = "";
                                        ViewState["RefDocNo"] = txtRefDocNumber.Text;
                                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtRefDocNumber.ID, false);
                                    }

                                    lblRefDocnumber.Font.Bold = false;
                                    txtRefDocNumber.ReadOnly = true;
                                    imgbtnRefDocNumber.Enabled = false;
                                    rqfvRefDocNumber.Enabled = false;
                                }
                                else if (cmbRefDocType.SelectedValue != ViewState["RefDocType"].ToString())
                                {
                                    lblRefDocnumber.Font.Bold = true;
                                    txtRefDocNumber.ReadOnly = false;
                                    imgbtnRefDocNumber.Enabled = true;
                                    rqfvRefDocNumber.Enabled = true;
                                    txtRefDocNumber.Text = "";
                                    txtRefDocDate.Text = "";
                                }
                                else
                                {
                                    lblRefDocnumber.Font.Bold = true;
                                    txtRefDocNumber.ReadOnly = false;
                                    imgbtnRefDocNumber.Enabled = true;
                                    rqfvRefDocNumber.Enabled = true;
                                }
                                ViewState["RefDocType"] = cmbRefDocType.SelectedValue;

                                if (cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                {
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                                }
                                else if (txtRefDocNumber.Text == "")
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
                                cmbRefDocType.SelectedValue = ViewState["RefDocType"].ToString();
                            }
                            //Setting_Focust_To_First_Possible_Control(cmbRefDocType);
                            ViewState["ProperReference_GetDetail"] = false;
                            ViewState["ConfirmationPostBack_RefDocType"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_RefDocNo"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnSave.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {

                                ViewState["ProperReference_GetDetail"] = false;
                                Search_Ref_Doc_No();

                                SetCustomerControl();
                            }
                            else
                            {
                                txtRefDocNumber.Text = ViewState["RefDocNo"].ToString();
                            }


                            if (txtRefDocNumber.Text == "")
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumber);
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
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints:
                                    {
                                        if (varSearchComponent[2].ToString() == txtComplaintNo.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfComplaintNo);
                                            varControlArrayList.Add(txtComplaintNo);
                                            varControlArrayList.Add(dtpComplaintDate);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.One);
                                            if (txtComplaintNo.Text != "")
                                            {
                                                dtpComplaintDate.SelectedDate = dtpComplaintDate.SelectedDate;
                                                ViewState["Search_From_TextChange"] = true;
                                                btnSearch_Click(sender, e);
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefEntryNo);
                                            }
                                            else
                                            {

                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtComplaintNo);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip:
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
                                                txtRefDocDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, txtRefDocDate.Text);
                                                ViewState["ProperReference_GetDetail"] = false;
                                                ViewState["RefDocNo"] = txtRefDocNumber.Text;
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                                            }
                                            else
                                            {
                                                setDisableEnableControls(true);
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumber);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice:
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
                                                txtRefDocDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, txtRefDocDate.Text);
                                                ViewState["ProperReference_GetDetail"] = false;
                                                ViewState["RefDocNo"] = txtRefDocNumber.Text;
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                                            }
                                            else
                                            {
                                                setDisableEnableControls(true);
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumber);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice:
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
                                                txtRefDocDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, txtRefDocDate.Text);
                                                ViewState["ProperReference_GetDetail"] = false;
                                                ViewState["RefDocNo"] = txtRefDocNumber.Text;
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                                            }
                                            else
                                            {
                                                setDisableEnableControls(true);
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumber);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization:
                                    {
                                        if (varSearchComponent[2].ToString() == txtSaleOrganizationCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfSaleOrganizationID);
                                            varControlArrayList.Add(txtSaleOrganizationCode);
                                            varControlArrayList.Add(txtSaleOrganizationDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.None);
                                            if (hdfSaleOrganizationID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                            }
                                            else
                                            {
                                                //Setting_Focust_To_First_Possible_Control(txtSaleOrganizationCode);
                                                Setting_Focust_To_First_Possible_Control();
                                            }

                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser:
                                    {
                                        if (varSearchComponent[2].ToString() == txtOrganizationUnitCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfOrganizationUnitID);
                                            varControlArrayList.Add(txtOrganizationUnitCode);
                                            varControlArrayList.Add(txtOrganizationUnit);
                                            varControlArrayList.Add(hdfOUCalendarStartingDate);
                                            //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.None);\
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            //Set_Value_ForCombo_OnTextChanged();
                                            if (hdfOrganizationUnitID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                                                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                {

                                                    txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;

                                                }
                                                DataRow My_DataRow;
                                                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, txtSaleOrganizationCode.Text.Trim(), false, true, txtSaleOrganizationCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, "", false, true, BL_Common.Common.Enum_SituationID.None);
                                                hdfSaleOrganizationID.Value = My_DataRow["ID"].ToString();
                                                txtSaleOrganizationCode.Text = My_DataRow["Code"].ToString();
                                                txtSaleOrganizationDescription.Text = My_DataRow["Description"].ToString();
                                                Set_Numbering_System_ViewState();
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                                            }
                                            else
                                            {
                                                //Setting_Focust_To_First_Possible_Control(txtOrganizationUnitCode);
                                                Setting_Focust_To_First_Possible_Control();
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
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(txtContactPerson);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_16, varSearchComponent.Length);
                                            //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.None);
                                            ViewState["CustomerID"] = hdfCustomerID.Value;

                                            if (hdfCustomerID.Value != "")
                                            {
                                                //if (grdItemInformation.MasterTableView.Items.Count > 0 && Convert.ToInt32(hdfCustomerID.Value) != Convert.ToInt32(ViewState["CustomerID"]))
                                                //{
                                                //    BL_Common.Error_Message.ShowConfirm((ViewState["SD_TCustomerComplaints_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                                                //    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                                                //    (Session["SD_TCustomerComplaintsDetail"] as DataSet).Tables[0].Rows.Clear();
                                                //    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdItemInformation);
                                                //    Session["SD_TCustomerComplaintsDetail"] = SQL_MyDataSet_Detail_Information;
                                                //    grdItemInformation.DataSource = SQL_MyDataSet_Detail_Information;
                                                //    grdItemInformation.Rebind();
                                                //}

                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtContactPerson);
                                            }
                                            else
                                            {
                                                //Setting_Focust_To_First_Possible_Control() code is modified 
                                                //Setting_Focust_To_First_Possible_Control(txtRemark);
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                            }

                                            if (hdfCustomerID.Value != "")
                                            {
                                                if (hdfCustomerBranchID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerBranchCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                                                }
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                            }
                                        }
                                        if (varSearchComponent[2].ToString() == txtCustomerName.ID.ToString())
                                        {
                                            varControlArrayList.Add(txtCustomerName);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (txtCustomerName.Text == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerName);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbAddress);
                                            }
                                            ViewState["CustomerName"] = txtCustomerName.Text.ToString();
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCustomerBranchCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCustomerBranchID);
                                            varControlArrayList.Add(txtCustomerBranchCode);
                                            varControlArrayList.Add(txtCustomerBranch);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.None);
                                            //ViewState["CustomerID"] = hdfCustomerID.Value;

                                            if (hdfCustomerBranchID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtContactPerson);
                                            }
                                            else
                                            {
                                                //Setting_Focust_To_First_Possible_Control() code is modified 
                                                //Setting_Focust_To_First_Possible_Control(txtRemark);
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerBranchCode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem:
                                    {

                                        if (varSearchComponent_Grid[2] == grdItemInformation.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdItemInformation_ItemCode)
                                            {
                                                if (grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName.Contains("#"))
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox);
                                                }
                                                else
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID_nonComp].Controls[0] as RadNumericTextBox);
                                                }
                                                //                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox);
                                                if (grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName.Contains("#"))
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_Item].Controls[0] as TextBox);
                                                }
                                                else
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_Item_nonComp].Controls[0] as TextBox);
                                                }
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, (e1.Item as GridEditableItem), ((e1.Item as GridEditableItem)[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_Units, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);

                                                //if ((Convert.ToBoolean(((e1.Item as GridEditableItem)[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked)) == false)
                                                //{
                                                //    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Units].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 0;
                                                //}
                                                //else
                                                //{
                                                //    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Units].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 2;
                                                //}
                                                hdfSearchComponent.Value = "";
                                                if (grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName.Contains("#"))
                                                {
                                                    if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text == "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox);

                                                    }
                                                    BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session, grdItemInformation, ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemCode].UniqueName].Controls[0] as TextBox).Text, ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).Text);

                                                }
                                                else if (grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName.Contains("#") == false)
                                                {
                                                    if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID_nonComp].Controls[0] as RadNumericTextBox).Text == "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox);

                                                    }
                                                    BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session, grdItemInformation, ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemCode].UniqueName].Controls[0] as TextBox).Text, ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).Text);

                                                }
                                                else
                                                {
                                                    if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text == "")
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
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdItemInformation_StockTypeID].Controls[0] as RadComboBox);

                                                    }
                                                }

                                            }
                                            Session["grdItemInformation_Row"] = null;

                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom:
                                    {
                                        //string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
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

                                                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, (e1.Item as GridEditableItem), ((e1.Item as GridEditableItem)[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_Units, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);

                                                //if ((Convert.ToBoolean(((e1.Item as GridEditableItem)[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked)) == false)
                                                //{
                                                //    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Units].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 0;
                                                //}
                                                //else
                                                //{
                                                //    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Units].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 2;
                                                //}
                                                hdfSearchComponent.Value = "";

                                                if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdItemInformation_Units].Controls[0] as TextBox);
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
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype:
                                    {
                                        //string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
                                        if (varSearchComponent_Grid[2] == grdItemInformation.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdItemInformation_ComplainTypeUserDefineTypeCode)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ComplainTypeUserDefineTypeID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ComplainTypeUserDefineTypeCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ComplainTypeUserDefineType].Controls[0] as TextBox);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.None);
                                                hdfSearchComponent.Value = "";

                                                if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_ComplainTypeUserDefineTypeID].Controls[0] as RadNumericTextBox).Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdItemInformation_CriticalityID].Controls[0] as RadComboBox);
                                                }
                                                else
                                                {
                                                    if (objLogin_Information.MultiLanguageSupported == true)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ComplainTypeUserDefineTypeCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ComplainTypeUserDefineType].Controls[0] as TextBox));
                                                    }
                                                }
                                            }
                                            Session["grdItemInformation_Row"] = null;
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                    {
                                        //string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
                                        if (varSearchComponent_Grid[2] == grdItemInformation.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdItemInformation_SalePersonEmployeeCode)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_SalePersonEmployeeID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_SalePersonEmployeeCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_SalePersonEmployee].Controls[0] as TextBox);
                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                hdfSearchComponent.Value = "";

                                                if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_SalePersonEmployeeID].Controls[0] as RadNumericTextBox).Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdItemInformation_Remark].Controls[0] as TextBox);
                                                }
                                                else
                                                {
                                                    if (objLogin_Information.MultiLanguageSupported == true)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_SalePersonEmployeeCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_SalePersonEmployee].Controls[0] as TextBox));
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
                    break;
            }
            Session[BL_Common.Common.Const_Search_Component_Session] = null;
            hdfSoftwareSubComponentID.Value = "";
            hdfSearchComponent.Value = "";
        }

        public void Set_Default_UDT()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;

            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_ComplainTypeUserDefineTypeCode.ToString()), out My_DataRow, 0, BL_Common.Common.Enum_SoftwareSubComponent.Customer_Complaints_Type, (sender as TextBox).Text.Trim(), false, false, BL_Common.Common.Enum_SituationID.None);

            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, "", false, true, "", out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Customer_Complaints_Type, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, "", "", false, true);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype,"", false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), "", out My_DataRow,
                  (short)BL_Common.Common.Enum_SoftwareSubComponent.Customer_Complaints_Type,
                   1, 1, 0, "", 0, 1,
                   BL_Common.Common.Enum_SituationID.One);
            hdfComplaintTypeID.Value = My_DataRow["ID"].ToString();
            hdfComplaintTypeCode.Value = My_DataRow["Code"].ToString();
            hdfComplaintType.Value = My_DataRow["Description"].ToString();


        }
        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        //>>

        //protected void calComplaintDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceComplaintDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, calComplaintDate.SelectedDate.ToShortDateString()));
        //    if (txtComplaintDate.Text == "")
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtComplaintDate);
        //    }
        //    else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
        //    }
        //    else if (txtRefDocDate.Text == "")
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocDate);
        //    }
        //    else
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
        //    }
        //}

        //protected void calRefEntryDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceRefEntryDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, calRefEntryDate.SelectedDate.ToShortDateString()));
        //    if (txtRefDocDate.Text == "")
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocDate);
        //    }
        //    else
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
        //    }
        //}

        protected void ValidateSelectedDate_TextChanged(object sender, EventArgs e)
        {
            try
            {
                System.DateTime varSelectedDate;
                if (System.DateTime.TryParse(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (sender as TextBox).Text), out varSelectedDate) == false)
                {
                    (sender as TextBox).Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                }
                else
                {
                    (sender as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(varSelectedDate).ToShortDateString());
                    //Set_Calendar_Property(sender as TextBox, varSelectedDate);
                    //if (sender == txtComplaintDate)
                    //{
                    //    //if (txtComplaintDate.Text == "")
                    //    //{
                    //     //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtComplaintDate);
                    //    //}
                    //     if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    //    {
                    //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                    //    }
                    //    else if (txtRefDocDate.Text == "")
                    //    {
                    //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocDate);
                    //    }
                    //    else
                    //    {
                    //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                    //    }
                    //}
                    if (sender == txtRefDocDate)
                    {
                        if (txtRefDocDate.Text == "")
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocDate);
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                        }
                    }
                }
            }
            catch
            {
                (sender as TextBox).Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                throw;
            }
        }


        protected void calProblemSinceDate_SelectionChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem itm = (sender as Calendar).NamingContainer as GridEditableItem;
            PopupControlExtender pceProblemSinceDate = (PopupControlExtender)(sender as Calendar).Parent.FindControl("pceProblemSinceDate");
            pceProblemSinceDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (sender as Calendar).SelectedDate.ToShortDateString()));
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (itm[pconst_grdItemInformation_SalePersonEmployeeCode].Controls[0] as TextBox));

        }

        //protected void txtProblemSinceDate_TextChanged(object sender, EventArgs e)
        //{
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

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
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (itm[pconst_grdItemInformation_SalePersonEmployeeCode].Controls[0] as TextBox));
        //            (itm[pconst_grdItemInformation_ProblemSinceDate].FindControl("calProblemSinceDate") as Calendar).SelectedDate = varSelectedDate;
        //            (itm[pconst_grdItemInformation_ProblemSinceDate].FindControl("calProblemSinceDate") as Calendar).VisibleDate = varSelectedDate;
        //        }
        //    }
        //    catch
        //    {
        //        (sender as TextBox).Text = "";
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
        //        throw;
        //    }
        //}

        protected void calProblemSinceDate_VisibleMonthChanged(object sender, MonthChangedEventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;

            GridEditableItem itm = (sender as Calendar).NamingContainer as GridEditableItem;
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (itm[pconst_grdItemInformation_ProblemSinceDate].FindControl("txtProblemSinceDate") as RadDateTimePicker));

        }

        //commented region by ajit 

        //Set_Grid_Value_From_DataSet(0, objLogin_Information.LoginReferenceID, true,
        //        txtDocumentNoFrom.Text.Trim(), txtDocumentNoTo.Text.Trim(),
        //        Convert.ToDateTime(dtpDocumentDateFrom.Text == "" ? objLogin_Information.NullDate : dtpDocumentDateFrom.Text),
        //        Convert.ToDateTime(dtpDocumentDateTo.Text == "" ? objLogin_Information.NullDate : dtpDocumentDateTo.Text),
        //        false);

        //ViewState["RefDocumentType"] = cmbRefDocType.SelectedValue;
        //ViewState["RefDocIDFrom"] = hdfFromRefDocID.Value;
        //ViewState["RefDocRefID"] = hdfRefDocReferenceID.Value;
        //ViewState["RefDocumentNoFrom"] = txtDocumentNoFrom.Text;
        //ViewState["RefDocumentDateFrom"] = dtpDocumentDateFrom.Text;

        //ViewState["RefDocIDTo"] = hdfToRefDocID.Value;
        //ViewState["RefDocRefID"] = hdfRefDocReferenceID.Value;
        //ViewState["RefDocumentNoTo"] = txtDocumentNoTo.Text;
        //ViewState["RefDocumentToDate"] = dtpDocumentDateTo.Text;

        //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);

        ////if (hdfFromRefDocID.Value != "" || hdfToRefDocID.Value != "" || hdfRefDocReferenceID.Value != "" || dtpDocumentDateFrom.Text != "" || dtpDocumentDateTo.Text != "")
        //{
        //    if (hdfRefDocReferenceID.Value == "")
        //    {
        //        hdfRefDocReferenceID.Value = Convert.ToInt32(objLogin_Information.LoginReferenceID).ToString();
        //    }
        //    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["PackSlipID"]), Convert.ToInt32(ViewState["PackSlipReferenceID"]), Convert.ToInt16(cmbRefDocType.SelectedValue), txtDocumentNoFrom.Text.Trim(), txtDocumentNoTo.Text.Trim(), Convert.ToDateTime(dtpDocumentDateFrom.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(dtpDocumentDateFrom.Text)), Convert.ToDateTime(dtpDocumentDateTo.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(dtpDocumentDateTo.Text)), Convert.ToInt32(hdfRefDocReferenceID.Value), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), false, true);
        //    grdPackSlipDetail.Rebind();
        //}

        //private void Set_Calendar_Property(object sender, DateTime varDate)
        //{
        //    if ((sender as TextBox).ID == txtComplaintDate.ID)
        //    {
        //        calComplaintDate.VisibleDate = varDate;
        //        calComplaintDate.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == txtRefEntryDate.ID)
        //    {
        //        calRefEntryDate.VisibleDate = varDate;
        //        calRefEntryDate.SelectedDate = varDate;
        //    }
        //}

    }
}

