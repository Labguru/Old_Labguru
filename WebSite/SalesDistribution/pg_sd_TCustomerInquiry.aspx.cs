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
using AjaxControlToolkit;
using CrystalDecisions.CrystalReports.Engine;


namespace DentaSoft.SalesDistribution
{
    public partial class pg_sd_TCustomerInquiry : System.Web.UI.Page
    {
        //*** Replace SD_TCustomerInquiry  With the your table name
        //*** Replace WS_SalesDistribution With Your Module Name 
        //*** Add Form related Message In Table.

        #region Varibles_Declaration
        WS_DentaSoft.WS_Reports objWS_Report;
        const byte pconstDataSet_Table_TCustomerInquiry = 0;
        const byte pconstDataSet_Table_SD_TCustomerInquirydetail = 0;
        const byte pconstDataSet_Table_SchedulingDetail = 1;
        //*** Changes required if module is different
        int pvarDataSet_RowCounter;

        const string pconst_grdItemInformation_Edit = "Edit";
        const string pconst_grdItemInformation_Delete = "Delete";
        const string pconst_grdItemInformation_CustomerInquiryDetailID = "CustomerInquiryDetailID";
        const string pconst_grdItemInformation_ReferenceID = "ReferenceID";
        const string pconst_grdItemInformation_CustomerInquiryID = "CustomerInquiryID#";
        const string pconst_grdItemInformation_SerialNo = "SerialNo";

        const string pconst_grdItemInformation_ItemNatureID = "ItemNatureID#";
        const string pconst_grdItemInformation_ItemNature = "ItemNature";
        const string pconst_grdItemInformation_ItemID = "ItemID#";
        const string pconst_grdItemInformation_ItemCode = "ItemCode";
        const string pconst_grdItemInformation_Item = "Item#";
        const string pconst_grdItemInformation_Item1 = "Item1#";
        const string pconst_grdItemInformation_UOMID = "UOMID#";
        const string pconst_grdItemInformation_UOMCode = "UOMCode@";
        const string pconst_grdItemInformation_UOM = "UOM$";
        const string pconst_grdItemInformation_ClassManagementID = "ClassManagementID";
        const string pconst_grdItemInformation_ItemAttribute = "ItemAttribute";
        const string pconst_grdItemInformation_DecimalAllowed = "DecimalAllowed";
        const string pconst_grdItemInformation_EnquiredUnits = "EnquiredUnits#";
        const string pconst_grdItemInformation_NetQty = "EnquiredQuantity";
        const string pconst_grdItemInformation_RequiredDate = "RequiredDate";
        const string pconst_grdItemInformation_CustomerBranchID = "CustomerBranchID";
        const string pconst_grdItemInformation_CustomerBranchCode = "CustomerBranchCode@";
        const string pconst_grdItemInformation_CustomerBranch = "CustomerBranch$$";
        const string pconst_grdItemInformation_Remark = "Remark";
        const string pconst_grdItemInformation_Remark1 = "Remark1";
        const string pconst_grdItemInformation_Createdby = "Createdby";
        const string pconst_grdItemInformation_CreationDate = "CreationDate";
        const string pconst_grdItemInformation_ModifyBy = "ModifyBy";
        const string pconst_grdItemInformation_ModificationDate = "ModificationDate";

        const string pconst_grdItemInformation_RequiredDate_TextBoxID = "txtRequiredDate";
        const string pconst_grdItemInformation_RequiredDate_CalenderID = "calRequiredDate";

        const int pconst_grdItemInformation_ColIndex_Edit = 0;
        const int pconst_grdItemInformation_ColIndex_Delete = 1;
        const int pconst_grdItemInformation_ColIndex_CustomerInquiryDetailID = 2;
        const int pconst_grdItemInformation_ColIndex_ReferenceID = 3;
        const int pconst_grdItemInformation_ColIndex_CustomerInquiryID = 4;
        const int pconst_grdItemInformation_ColIndex_SerialNo = 5;
        const int pconst_grdItemInformation_ColIndex_ItemNatureID = 6;
        const int pconst_grdItemInformation_ColIndex_ItemNature = 7;
        const int pconst_grdItemInformation_ColIndex_ItemID = 8;
        const int pconst_grdItemInformation_ColIndex_ItemCode = 9;
        const int pconst_grdItemInformation_ColIndex_Item = 10;
        const int pconst_grdItemInformation_ColIndex_Item1 = 11;
        const int pconst_grdItemInformation_ColIndex_UOMID = 12;
        const int pconst_grdItemInformation_ColIndex_UOMCode = 13;
        const int pconst_grdItemInformation_ColIndex_UOM = 14;
        const int pconst_grdItemInformation_ColIndex_ClassManagementID = 15;
        const int pconst_grdItemInformation_ColIndex_ItemAttribute = 16;
        const int pconst_grdItemInformation_ColIndex_DecimalAllowed = 17;
        const int pconst_grdItemInformation_ColIndex_EnquiredUnits = 18;
        const int pconst_grdItemInformation_ColIndex_RequiredDate = 19;
        const int pconst_grdItemInformation_ColIndex_CustomerBranchID = 20;
        const int pconst_grdItemInformation_ColIndex_CustomerBranchCode = 21;
        const int pconst_grdItemInformation_ColIndex_CustomerBranch = 22;
        const int pconst_grdItemInformation_ColIndex_Remark = 23;
        const int pconst_grdItemInformation_ColIndex_Remark1 = 24;
        const int pconst_grdItemInformation_ColIndex_Createdby = 25;
        const int pconst_grdItemInformation_ColIndex_CreationDate = 26;
        const int pconst_grdItemInformation_ColIndex_ModifyBy = 27;
        const int pconst_grdItemInformation_ColIndex_ModificationDate = 28;

        //*** Changes required if module is different

        WS_MetaCube.WS_SalesDistribution objWS_SalesDistribution;
        WS_DentaSoft.WS_Common objWS_Common;


        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvOrganizationUnit.ErrorMessage = (ViewState["SD_TCustomerInquiry_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvNumberingType.ErrorMessage = (ViewState["SD_TCustomerInquiry_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvSOcode.ErrorMessage = (ViewState["SD_TCustomerInquiry_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                rqfvRFQNo.ErrorMessage = (ViewState["SD_TCustomerInquiry_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvRequestforquotationDate.ErrorMessage = (ViewState["SD_TCustomerInquiry_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvStatus.ErrorMessage = (ViewState["SD_TCustomerInquiry_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree]["Description"].ToString();
                rqfvEntryDate.ErrorMessage = (ViewState["SD_TCustomerInquiry_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                rqfvCustomertype.ErrorMessage = (ViewState["SD_TCustomerInquiry_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString();
                rqfvCustomername.ErrorMessage = (ViewState["SD_TCustomerInquiry_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString();
                rqfvCustomerCode.ErrorMessage = (ViewState["SD_TCustomerInquiry_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString();
                //*** Screen wise changes
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button(((Session["SD_TCustomerInquiry_DataSet"] as DataSet) == null ? null : (Session["SD_TCustomerInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_TCustomerInquiry]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInquiryno);
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["SD_TCustomerInquiry_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["SD_TCustomerInquiry_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
                Set_Navigate_Button();
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton, (ViewState["SD_TCustomerInquiry_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button enum_Operation_Button)
        {

            DataSet SQL_MyDataSet_Detail_Information;
            DataSet SQL_MyDataSet_Costcenter_Detail_Information = new DataSet();

            DateTime varEffectiveFrom;
            DateTime varEffectiveTo;

            SQL_MyDataSet_Detail_Information = (DataSet)Session["SD_TCustomerInquirydetail_Dataset"];
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            objWS_Common = new WS_DentaSoft.WS_Common();
            try
            {
                if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize ? true : false), false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["SD_TCustomerInquiry_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                varEffectiveFrom = Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text));
                varEffectiveTo = Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text));// == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)

                if (BL_Common.Form_Common_Method.TransactionDate_Validation(Session, ajxmngr, lblInquirydate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpInquirydate.SelectedDate.ToString())), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToInt32(cmbNumberingType.SelectedValue), varEffectiveFrom, varEffectiveTo) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInquirydate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Form_Common_Method.EntryDate_Validation_New(Session, ajxmngr, lblEntryDate, lblInquirydate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpEntryDate.SelectedDate.ToString())), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpInquirydate.SelectedDate.ToString()))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdItemInformation, false) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if ((grdItemInformation.EditItems.Count != 0) || (grdItemInformation.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["SD_TCustomerInquirydetail_Dataset"] as DataSet).Tables[0], pconst_grdItemInformation_ItemCode, pconst_grdItemInformation_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                {
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdItemInformation, (Session["SD_TCustomerInquirydetail_Dataset"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdItemInformation_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdItemInformation_ColIndex_ItemNatureID, pconst_grdItemInformation_ColIndex_ItemID, pconst_grdItemInformation_ColIndex_Item, pconst_grdItemInformation_ColIndex_Item1, pconst_grdItemInformation_ColIndex_RequiredDate, pconst_grdItemInformation_ColIndex_CustomerBranchID) == false)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                else
                {
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdItemInformation, (Session["SD_TCustomerInquirydetail_Dataset"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdItemInformation_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdItemInformation_ColIndex_ItemNatureID, pconst_grdItemInformation_ColIndex_ItemID, pconst_grdItemInformation_ColIndex_Item, pconst_grdItemInformation_ColIndex_RequiredDate, pconst_grdItemInformation_ColIndex_CustomerBranchID) == false)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }


                if ((cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize))) || (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize))
                {
                    if (dtpCustomerRFQDate.SelectedDate != null)
                    {
                        if (Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   false, dtpCustomerRFQDate.SelectedDate.ToString())).Date < objLogin_Information.LoginFinYearStartingDate.Date || dtpCustomerRFQDate.SelectedDate > objLogin_Information.LoginFinYearEndingDate.Date)
                        {
                            ajxmngr.Alert(lblRFQDate.Text + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_FinacialYearDateViolation]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpCustomerRFQDate);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                        if (Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpCustomerRFQDate.SelectedDate.ToString())).Date > Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpInquirydate.SelectedDate.ToString())).Date)
                        {
                            ajxmngr.Alert((ViewState["SD_TCustomerInquiry_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyTwo]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpCustomerRFQDate);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }

                    if (dtpRFQValidTill.SelectedDate != null)
                    {
                        if (Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpRFQValidTill.SelectedDate.ToString())).Date < objLogin_Information.LoginFinYearStartingDate.Date || Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpRFQValidTill.SelectedDate.ToString())).Date > objLogin_Information.LoginFinYearEndingDate.Date)
                        {
                            ajxmngr.Alert(lblRFQValidTill.Text + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_FinacialYearDateViolation]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpRFQValidTill);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                        if (Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpRFQValidTill.SelectedDate.ToString())).Date < Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpInquirydate.SelectedDate.ToString())).Date)
                        {
                            ajxmngr.Alert((ViewState["SD_TCustomerInquiry_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpRFQValidTill);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }



                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                    {
                        if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_ColIndex_RequiredDate] != DBNull.Value)
                        {
                            if (Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_ColIndex_RequiredDate]).Date < Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpInquirydate.SelectedDate.ToString())).Date)
                            {
                                ajxmngr.Alert((ViewState["SD_TCustomerInquiry_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_RequiredDate, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                        if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_ColIndex_RequiredDate] != DBNull.Value && dtpRFQValidTill.SelectedDate != null)
                        {
                            if (Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_ColIndex_RequiredDate]).Date > dtpRFQValidTill.SelectedDate)
                            {
                                ajxmngr.Alert((ViewState["SD_TCustomerInquiry_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySix]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_RequiredDate, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                    }

                    objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
                    int varReturnValue = 0;


                    if (Convert.ToInt32(hdfSalespersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalespersonID.Value) != 0)
                    {
                        varReturnValue = objWS_Common.Saving_Validation_For_Employee(Convert.ToInt32(hdfSalespersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalespersonID.Value), Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(hdfCustBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustBranchID.Value), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpInquirydate.SelectedDate.ToString())), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));

                        switch (varReturnValue)
                        {
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_Seperated:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_Seperated]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalespersoncode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotAssigned:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotAssigned]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalespersoncode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }

                        }
                    }

                    // << Check for item is deactivated or not ...............
                    varReturnValue = objWS_SalesDistribution.SD_TCustomerInquiry_SavingValidations(Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfSoID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSoID.Value), Convert.ToInt32(cmbAddresstemplate.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAddresstemplate.SelectedValue), Convert.ToInt32(cmbContacttemplate.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbContacttemplate.SelectedValue), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value));
                    switch (varReturnValue)
                    {
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_HundredTwentySix:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_HundredFortyOne:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Sales_Organization]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesOrganizationCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyThree:
                            {
                                ajxmngr.Alert((ViewState["SD_TCustomerInquiry_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyThree]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbAddresstemplate);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFour:
                            {
                                ajxmngr.Alert((ViewState["SD_TCustomerInquiry_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFour]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbContacttemplate);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFive:
                            {
                                ajxmngr.Alert((ViewState["SD_TCustomerInquiry_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFive]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                    }

                    if (Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value) != Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType))
                    {
                        varReturnValue = objWS_Common.Saving_Validation_For_Customer
                          (BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry,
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
                                //break;
                        }

                    }
                    // << Check for item is deactivated or not ...............

                    objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_Delete]) == false)
                        {
                            int varValue = 0;
                            varValue = (objWS_SalesDistribution.SD_TCustomerInquiry_SavingValidations_Grid(Session, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpInquirydate.SelectedDate.ToString())), objLogin_Information.LoginReferenceID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemNatureID"]), objLogin_Information.LoginCompanyID, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemID"]), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UOMID"])));
                            switch (varValue)
                            {
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_HundredThirtySix:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Item]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_ItemCode, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_HundredFiftySix:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_UserRights_For_Item]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_ItemCode, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_HundredFiftyEight:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_OrgUnit]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_ItemCode, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_HundredFiftySeven:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemLocked]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_ItemCode, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_HundredSixty:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UOM_NotConvertible]["Description"].ToString());
                                        if (objLogin_Information.MultiLanguageSupported == true)
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_UOMCode, true);
                                        }
                                        else
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_UOM, true);
                                        }
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_HundredThirtySeven:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Unit_Of_Measure]["Description"].ToString());
                                        if (objLogin_Information.MultiLanguageSupported == true)
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_UOMCode, true);
                                        }
                                        else
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_UOM, true);
                                        }
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }

                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySeven:
                                    {
                                        ajxmngr.Alert((ViewState["SD_TCustomerInquiry_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySeven]["Description"].ToString());
                                        if (objLogin_Information.MultiLanguageSupported == true)
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_UOMCode, true);
                                        }
                                        else
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_UOM, true);
                                        }
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }

                            }
                        }

                    }
                }


                SQL_MyDataSet_Detail_Information = (Session["SD_TCustomerInquirydetail_Dataset"] as DataSet);
                
                byte varSituationID = (byte)BL_Common.Common.Enum_SituationID.None;
                if (Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time)
                {
                    varSituationID = (byte)BL_Common.Common.Enum_SituationID.One;
                }

                DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry)] as DataSet);
                if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry), Convert.ToInt32(ViewState["CustomerInquiryID"]), Convert.ToInt32(ViewState["ReferenceID"]), varSituationID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnLanguage);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry)] = SQL_MyDataSet_MultiLanguage_Information;
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet(DataSet Sql_MyDataSet, int varRowCounter)
        {
            try
            {
                Sql_MyDataSet = (DataSet)Session["SD_TCustomerInquiry_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                //*** Screen wise changes

                ViewState["CustomerInquiryID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["CustomerInquiryID"].ToString();
                ViewState["ReferenceID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();
                cmbNumberingType.SelectedValue = (Session["SD_TCustomerInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["NumberingSystemID"].ToString();
                hdfOrganizationUnitID.Value = (Session["SD_TCustomerInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                txtOrganizationUnitCode.Text = (Session["SD_TCustomerInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"].ToString();
                txtOrganizationUnit.Text = (Session["SD_TCustomerInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["OrganizationUnit"].ToString();
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnit.Enabled = false;

                txtSalesOrganizationCode.ReadOnly = true;
                imgbtnSOcode.Enabled = false;

                cmbCustomerType.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["OneTimeRegularID"].ToString();
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                cmbNumberingType.SelectedValue = (Session["SD_TCustomerInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["NumberingsystemID"].ToString();
                txtNumberingDescription.Text = (Session["SD_TCustomerInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["Numberingsystem"].ToString();
                cmbNumberingType.Enabled = false;
                cmbStatus.SelectedValue = (Session["SD_TCustomerInquiry_DataSet"] as DataSet).Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["StatusID"].ToString();
                ViewState["StatusID"] = Convert.ToByte(cmbStatus.SelectedValue);
                if (cmbStatus.SelectedValue == (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString())
                {
                    cmbCustomerType.Enabled = false;
                }
                else
                {
                    cmbCustomerType.Enabled = true;
                }
                Set_Numbering_System_ViewState();
                txtInquiryno.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["Transactionnumber"].ToString();
                hdfSoID.Value = txtSalesOrganizationCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["SalesOrganizationID"].ToString();
                txtSalesOrganizationCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["SalesOrganizationCode"].ToString();
                txtSODesc.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["SalesOrganization"].ToString();
                hdfCustBranchID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["CustomerBranchID"].ToString();
                txtCustBranchCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["CustomerBranchCode"].ToString();
                txtCustBranchDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["CustomerBranch"].ToString();
                txtContactperson.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["ContactPerson"].ToString();
                if (Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["CustomerReferenceDate"] == DBNull.Value)
                {
                    dtpCustomerRFQDate.SelectedDate = null;
                }
                else
                {
                    dtpCustomerRFQDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["CustomerReferenceDate"]);
                    //Set_Calendar_Property(txtCustomerRFQDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["CustomerReferenceDate"]));
                }

                txtCustinquiryno.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"].ToString();
                if ((Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["EntryDate"]).ToString() == objLogin_Information.NullDate.ToString())
                {
                    dtpEntryDate.SelectedDate=null;
                }
                else
                {
                    dtpEntryDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["EntryDate"]);
                    //Set_Calendar_Property(txtEntryDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["EntryDate"]));
                }
                hdfCustomerID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["CustomerID"].ToString();
                txtCustomerCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["CustomerCode"].ToString();
                ViewState["PreviousCustomerCode"] = txtCustomerCode.Text;
                if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
                {
                    txtCustomername.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["Customer"].ToString();
                    txtCustomerDescription.Text = "";
                }
                else if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular))
                {
                    txtCustomerDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["Customer"].ToString();
                    txtCustomername.Text = "";
                }
                SetCustomerControl();

                hdfSalespersonID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["SalesPersonEmployeeID"].ToString();
                txtSalespersoncode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["SalesPersonEmployeeCode"].ToString();
                txtSalesperson.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["SalesPersonEmployee"].ToString();
                txtCustomerRFQNo.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["CustomerReferenceNo"].ToString();
                if (Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["TransactionDate"] == DBNull.Value)
                {
                    dtpInquirydate.SelectedDate=null;
                }
                else
                {
                    //sudhir
                    dtpInquirydate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["TransactionDate"]);
                    //Set_Calendar_Property(txtInquirydate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["TransactionDate"]));
                }
                if (Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["CustomerInquiryValidTill"] == DBNull.Value)
                {
                    dtpRFQValidTill.SelectedDate = null;
                }
                else
                {
                    dtpRFQValidTill.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["CustomerInquiryValidTill"]);
                    //Set_Calendar_Property(txtRFQValidTill, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["CustomerInquiryValidTill"]));
                }

                cmbCurrency.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["CurrencyID"].ToString();
                cmbModeOfInquiry.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["CrosscorrespondencemodeID"].ToString();
                txtParticulars.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["Remark"].ToString();
              //  Fill_Combo();
                //cmbAddresstemplate.SelectedValue = "";
                //btnSaveAddressDetail.Enabled = false;

                //cmbContacttemplate.SelectedValue = "";
                //btnSaveContactDetail.Enabled = false;
                //Grid New Code
                ////ViewState["Set_Edit_Delete_Column_Scheduling"] = true;
                ViewState["Set_Edit_Delete_Column"] = true;
                ActivateRelatedButtons();
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["CustomerInquiryID"]), Convert.ToInt32(ViewState["ReferenceID"]), false);
                //Grid New Code

                //*** Address Contact Grid

                Session[BL_Common.Common.Const_AddressContactInformation_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry)] = null;

                //*** Address Contact Grid

                //*** Screen wise changes

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry)] = null;
                //Session[BL_Common.Common.Const_ItemAttribute_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry)] = null;
                
                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblAuthorizedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["AuthorizedBy"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());
                lblAuthorizationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["AuthorizationDate"].ToString());

                txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows.Count.ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInquiryno);
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInquiryno);
            }
            finally
            {
                Sql_MyDataSet = null;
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
                Sql_MyDataSet = (DataSet)Session["SD_TCustomerInquiry_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                //*** Screen wise changes
                cmbNumberingType.Enabled = false;
                Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"] = hdfOrganizationUnitID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"] = txtOrganizationUnitCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["OrganizationUnit"] = txtOrganizationUnit.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["NumberingsystemID"] = cmbNumberingType.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["Transactionnumber"] = txtInquiryno.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["TransactionDate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpInquirydate.SelectedDate.ToString());
                Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["SalesOrganizationID"] = hdfSoID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSoID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["SalesOrganizationCode"] = txtSalesOrganizationCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["SalesOrganization"] = txtSODesc.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["CustomerBranchID"] = hdfCustBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustBranchID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["CustomerBranchCode"] = txtCustBranchCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["CustomerBranch"] = txtCustBranchDescription.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["SalesPersonEmployeeID"] = hdfSalespersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalespersonID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["SalesPersonEmployeeCode"] = txtSalespersoncode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["SalesPersonEmployee"] = txtSalesperson.Text;
                if (Convert.ToByte(Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["OneTimeRegularID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["Customer"] = txtCustomername.Text;
                }
                else if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular))
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["Customer"] = txtCustomerDescription.Text;
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"] = txtCustinquiryno.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["EntryDate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   false, dtpEntryDate.SelectedDate.ToString());
                Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["OneTimeRegularID"] = cmbCustomerType.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["CustomerCode"] = txtCustomerCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["CustomerReferenceNo"] = txtCustomerRFQNo.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["ContactPerson"] = txtContactperson.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["ContactPerson"] = txtContactperson.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);
                if (dtpCustomerRFQDate.SelectedDate == null)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["CustomerReferenceDate"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["CustomerReferenceDate"] = dtpCustomerRFQDate.SelectedDate;
                }
                if (dtpRFQValidTill.SelectedDate == null)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["CustomerInquiryValidTill"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["CustomerInquiryValidTill"] = dtpRFQValidTill.SelectedDate;
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["CurrencyID"] = cmbCurrency.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["CrosscorrespondencemodeID"] = cmbModeOfInquiry.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["Remark"] = txtParticulars.Text;
                if ((bool)ViewState["AutomaticNumberingSystem"] == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["Transactionnumber"] = txtInquiryno.Text;
                }
                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                Session["SD_TCustomerInquiry_DataSet"] = Sql_MyDataSet;
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInquiryno);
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
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter].Delete();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInquiryno);
                varReturnVal = false;
            }
            return varReturnVal;
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varCustomerInquiryID, int varReferenceID, bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (varFromPageLoad == true && varCustomerInquiryID == 0)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdItemInformation);
                    Session["SD_TCustomerInquirydetail_Dataset"] = SQL_MyDataSet_Detail_Information;
                    Session["SD_TCustomerInquirydetail_Dataset_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varFromPageLoad == false && varCustomerInquiryID == 0)
                {
                    (Session["SD_TCustomerInquirydetail_Dataset"] as DataSet).Tables[0].Rows.Clear();
                    Session["SD_TCustomerInquirydetail_Dataset_Original"] = (Session["SD_TCustomerInquirydetail_Dataset"] as DataSet).Copy();
                }
                else
                {
                    objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();

                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_SalesDistribution.SD_TCustomerInquiry_Search_Detail_Information(0, varReferenceID, varCustomerInquiryID);
                    Session["SD_TCustomerInquirydetail_Dataset"] = SQL_MyDataSet_Detail_Information;
                    Session["SD_TCustomerInquirydetail_Dataset_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                    BL_Common.Grid_Common_Function.Set_Serial_Number((Session["SD_TCustomerInquirydetail_Dataset"] as DataSet).Tables[pconstDataSet_Table_SD_TCustomerInquirydetail], pconst_grdItemInformation_Edit, pconst_grdItemInformation_Delete, pconst_grdItemInformation_SerialNo);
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

        private void Set_Grid_Value_From_DataSet(int varCustomerInquiryID, int varReferenceID, bool varFromPageLoad)
        {
            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdItemInformation);
                if (Search_Detail_Information(varCustomerInquiryID, varReferenceID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdItemInformation.DataSource = (DataSet)Session["SD_TCustomerInquirydetail_Dataset"];
                    grdItemInformation.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInquiryno);
                throw ex;
            }
        }

        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            try
            {
                //*** Screen wise changes
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                ViewState["StatusID"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                txtCustomerRFQNo.Text = "";
                dtpInquirydate.SelectedDate = null;
                txtCustinquiryno.Text = "";
                dtpEntryDate.SelectedDate = null;
                txtNumberingDescription.Text = "";
                hdfCustomerID.Value = "";
                txtCustomerCode.Text = "";
                txtCustomerDescription.Text = "";
                txtCustomerCode.Text = "";
                txtCustomerDescription.Text = "";
                txtCustomerRFQNo.Text = "";
                txtInquiryno.Text = "";
                hdfInquiryID.Value = "";
                dtpCustomerRFQDate.SelectedDate = null;
                dtpRFQValidTill.SelectedDate = null;
                txtContactperson.Text = "";
                txtParticulars.Text = "";
                txtCustBranchCode.Text = "";
                txtCustBranchDescription.Text = "";
                hdfCustBranchID.Value = "";
                hdfSoID.Value = "";
                txtSalesOrganizationCode.Text = "";
                txtSODesc.Text = "";
                hdfEffectiveFrom.Value = "";
                hdfEffectiveTo.Value = "";
                lblCustomerCode.Font.Bold = false;
                //cmbAddresstemplate.Enabled = false;
                //btnSaveAddressDetail.Enabled = false;
                txtSalespersoncode.Text = "";
                txtSalesperson.Text = "";
                hdfSalespersonID.Value = "";
                ViewState["PreviousCustomerCode"] = "";
                txtOrganizationUnitCode.ReadOnly = false;
                imgbtnOrganizationUnit.Enabled = true;
                txtOrganizationUnitCode.Text = "";
                txtOrganizationUnit.Text = "";
                hdfOrganizationUnitID.Value = "";
                hdfDeactivate.Value = "";
                lblInquiryno.Font.Bold = true;

                //Set_Calendar_Property(txtInquirydate, objLogin_Information.ServerDate);
                //Set_Calendar_Property(txtEntryDate, objLogin_Information.ServerDate);
               //Set_Calendar_Property(txtCustomerRFQDate, objLogin_Information.ServerDate);
                //Set_Calendar_Property(txtRFQValidTill, objLogin_Information.ServerDate);

                cmbCustomerType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbModeOfInquiry.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbCurrency.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                SetCustomerControl();

                cmbAddresstemplate.Items.Clear();
                cmbContacttemplate.Items.Clear();

                //*** Address Contact Grid
                Session[BL_Common.Common.Const_AddressContactInformation_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry)] = null;
                // Session[BL_Common.Common.Const_ItemAttribute_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry)] = null;
                //*** Address Contact Grid

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry)] = null;
                

                //*** Screen wise changes
                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";
                lblAuthorizedBy.Text = "";
                lblAuthorizationDate.Text = "";

                lblRecord.Text = "";
                txtRecord.Text = "";
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                Session["SD_TCustomerInquiry_DataAdapter"] = null;
                Session["SD_TCustomerInquiry_DataSet"] = null;
                ViewState["CustomerInquiryID"] = 0;
                ViewState["ReferenceID"] = 0;
                ViewState["pconst_grdItemInformation_DetailSerialNo"] = 0;
                ActivateRelatedButtons();
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["CustomerInquiryID"]), Convert.ToInt32(ViewState["ReferenceID"]), false);

                hdfSearchComponent.Value = "";
                //*** Screen wise changes set focus on first control of page.
                //$$$ If code generation setting is automatic.

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Default_Value_In_Controls();
                }
                else
                {
                    cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    txtNumberingDescription.Text = "";
                }

                if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                {
                    SetLoginOrganizationUnitDetail();
                  //  cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                 //   cmbNumberingType.Enabled = true;
                 //   txtNumberingDescription.Text = "";

                }
                else if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Sales_Organization_User))
                {
                    SetLoginOrganizationUnitDetail();
                    txtOrganizationUnitCode.ReadOnly = false;
                    imgbtnOrganizationUnit.Enabled = true;
                    hdfOrganizationUnitID.Value = "";
                    txtOrganizationUnitCode.Text = "";
                    txtOrganizationUnit.Text = "";
                    cmbNumberingType.Items.Clear();
                    cmbNumberingType.Enabled = true;
                    txtNumberingDescription.Text = "";
                }
                else
                {
                    txtOrganizationUnitCode.ReadOnly = false;
                    imgbtnOrganizationUnit.Enabled = true;
                    hdfOrganizationUnitID.Value = "";
                    txtOrganizationUnitCode.Text = "";
                    txtOrganizationUnit.Text = "";
                    cmbNumberingType.Items.Clear();
                    cmbNumberingType.Enabled = true;
                    txtNumberingDescription.Text = "";
                    hdfSoID.Value = "";
                    txtSalesOrganizationCode.Text = "";
                    txtSODesc.Text = "";
                    txtSalesOrganizationCode.ReadOnly = false;
                    imgbtnSOcode.Enabled = true;
                }

                cmbCustomerType.Enabled = true;
                Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                ViewState["AutomaticNumberingSystem"] = false;
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
            }
            finally
            {

            }
        }

        #endregion

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False",null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry, txtInquiryno, txtInquiryno.ID, imgbtnIq.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnit.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, txtSalesOrganizationCode, txtSalesOrganizationCode.ID, imgbtnSOcode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode, txtCustomerCode.ID, imgbtnCustomer.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustBranchCode, txtCustBranchCode.ID, imgbtnCustBranchCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtSalespersoncode, txtSalespersoncode.ID, imgbtnSalesperson.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, txtSalespersoncode, txtSalespersoncode.ID, imgbtnSalesperson.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomername, txtCustomername.ID, imgbtnCustomerName.ID, "", 0, "");
            // By Vikram
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtNumberingDescription, txtNumberingDescription.ID, "NOBUTTON", "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry);

        }

        //protected void Set_MultiLanguage_Attribute()
        //{
        //    if (cmbCustomerType.SelectedValue != "" && cmbCustomerType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType && Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
        //    {
        //        btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry) + ",'" + ViewState["CustomerInquiryID"].ToString() + "',  '" + ViewState["ReferenceID"].ToString() + "' ,0,true, '" + Convert.ToByte(BL_Common.Common.Enum_SoftwareSubComponent_Functions.SD_TCustomerInquiry_CustomerName) + "')");
        //    }
        //    else
        //    {
        //        btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry) + ",'" + ViewState["CustomerInquiryID"].ToString() + "',  '" + ViewState["ReferenceID"].ToString() + "' ,0,true, '" + Convert.ToByte(BL_Common.Common.Enum_SoftwareSubComponent_Functions.SD_TCustomerInquiry_Customer) + "')");
        //    }

        //}

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;

            byte varSituationID = (byte)BL_Common.Common.Enum_SituationID.None;
            if (Convert.ToByte(cmbCustomerType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerType.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time)
            {
                varSituationID = (byte)BL_Common.Common.Enum_SituationID.One;
            }

            ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry) + ",'" + ViewState["CustomerInquiryID"].ToString() + "',  '" + ViewState["ReferenceID"].ToString() + "' ,0,true," + varSituationID + ")", true);
        }

        protected void Set_Default_Value_In_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            //txtInquirydate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate).ToShortDateString());
            dtpEntryDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            dtpInquirydate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            //Set_Calendar_Property(txtInquirydate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));
            //Set_Calendar_Property(txtEntryDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));
            cmbCurrency.SelectedValue = Convert.ToInt32(objLogin_Information.LocalCurrencyID).ToString();
            cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
            cmbModeOfInquiry.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry, BL_Common.Common.Enum_SoftwareSubComponent.Auto_comman_crosscorrespondencemode);
            //cmbCustomerType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Onetimeregular);
            cmbCustomerType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Onetimeregular);
            SetCustomerControl();
            SetLoginOrganizationUnitDetail();
        }

        protected void Set_Focus_To_Next_Control(object sender)
        {
            if (sender == txtOrganizationUnitCode || sender == imgbtnOrganizationUnit)
            {
                if (txtOrganizationUnitCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                else if (cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingType.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                }
                else if (txtSalesOrganizationCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesOrganizationCode);
                }
                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtInquiryno.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInquiryno);
                }
                else if (dtpInquirydate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInquirydate);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (txtParticulars.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtParticulars);
                }
                else if (cmbCustomerType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType && Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
                {
                    if (txtCustomername.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomername);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation.MasterTableView.FindControl("lnkbtnAddRecord"));
                    }
                }
                else if (cmbCustomerType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType && Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular))
                {
                    if (txtCustomerCode.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                    }
                    else if (txtCustBranchCode.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustBranchCode);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation.MasterTableView.FindControl("lnkbtnAddRecord"));
                    }

                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation.MasterTableView.FindControl("lnkbtnAddRecord"));
                }
            }
            else if (sender == cmbNumberingType)
            {
                if (cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingType.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                }
                else if (txtSalesOrganizationCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesOrganizationCode);
                }
                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtInquiryno.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInquiryno);
                }
                else if (dtpInquirydate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInquirydate);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (txtParticulars.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtParticulars);
                }
                else if (cmbCustomerType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType && Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
                {
                    if (txtCustomername.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomername);
                    }
                }
                else if (cmbCustomerType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType && Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular))
                {
                    if (txtCustomerCode.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                    }
                    else if (txtCustBranchCode.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustBranchCode);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation.MasterTableView.FindControl("lnkbtnAddRecord"));
                    }

                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation.MasterTableView.FindControl("lnkbtnAddRecord"));
                }
            }
            else if (sender == txtSalesOrganizationCode || sender == imgbtnSOcode)
            {
                if (txtSalesOrganizationCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesOrganizationCode);
                }
                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtInquiryno.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInquiryno);
                }
                else if (dtpInquirydate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInquirydate);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (txtParticulars.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtParticulars);
                }
                else if (cmbCustomerType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType && Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
                {
                    if (txtCustomername.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomername);
                    }
                }
                else if (cmbCustomerType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType && Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular))
                {
                    if (txtCustomerCode.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                    }
                    else if (txtCustBranchCode.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustBranchCode);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                    }

                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                }
            }
            else if (sender == txtSalespersoncode || sender == imgbtnSalesperson)
            {
                if (txtSalespersoncode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalespersoncode);
                }
                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtInquiryno.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInquiryno);
                }
                else if (dtpInquirydate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInquirydate);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (txtParticulars.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtParticulars);
                }
                else if (cmbCustomerType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType && Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
                {
                    if (txtCustomername.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomername);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation.MasterTableView.FindControl("lnkbtnAddRecord"));
                    }
                }
                else if (cmbCustomerType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType && Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular))
                {
                    if (txtCustomerCode.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                    }
                    else if (txtCustBranchCode.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustBranchCode);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation.MasterTableView.FindControl("lnkbtnAddRecord"));
                    }

                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation.MasterTableView.FindControl("lnkbtnAddRecord"));
                }
            }
            else if (sender == txtInquiryno || sender == imgbtnIq)
            {
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtInquiryno.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInquiryno);
                }
                else if (dtpInquirydate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInquirydate);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (txtParticulars.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtParticulars);
                }
                else if (cmbCustomerType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType && Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
                {
                    if (txtCustomername.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomername);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation.MasterTableView.FindControl("lnkbtnAddRecord"));
                    }
                }
                else if (cmbCustomerType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType && Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular))
                {
                    if (txtCustomerCode.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                    }
                    else if (txtCustBranchCode.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustBranchCode);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation.MasterTableView.FindControl("lnkbtnAddRecord"));
                    }

                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation.MasterTableView.FindControl("lnkbtnAddRecord"));
                }
            }
            else if (sender == dtpInquirydate)
            {
                if (dtpInquirydate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInquirydate);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (txtParticulars.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtParticulars);
                }
                else if (cmbCustomerType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType && Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
                {
                    if (txtCustomername.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomername);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation.MasterTableView.FindControl("lnkbtnAddRecord"));
                    }
                }
                else if (cmbCustomerType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType && Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular))
                {
                    if (txtCustomerCode.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                    }
                    else if (txtCustBranchCode.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustBranchCode);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation.MasterTableView.FindControl("lnkbtnAddRecord"));
                    }

                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation.MasterTableView.FindControl("lnkbtnAddRecord"));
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
                else if (txtParticulars.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtParticulars);
                }
                else if (cmbCustomerType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType && Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
                {
                    if (txtCustomername.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomername);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation.MasterTableView.FindControl("lnkbtnAddRecord"));
                    }
                }
                else if (cmbCustomerType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType && Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular))
                {
                    if (txtCustomerCode.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                    }
                    else if (txtCustBranchCode.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustBranchCode);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation.MasterTableView.FindControl("lnkbtnAddRecord"));
                    }

                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation.MasterTableView.FindControl("lnkbtnAddRecord"));
                }
            }
            else if (sender == dtpEntryDate)
            {
                if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (txtParticulars.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtParticulars);
                }
                else if (cmbCustomerType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType && Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
                {
                    if (txtCustomername.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomername);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation.MasterTableView.FindControl("lnkbtnAddRecord"));
                    }
                }
                else if (cmbCustomerType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType && Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular))
                {
                    if (txtCustomerCode.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                    }
                    else if (txtCustBranchCode.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustBranchCode);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation.MasterTableView.FindControl("lnkbtnAddRecord"));
                    }

                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation.MasterTableView.FindControl("lnkbtnAddRecord"));
                }
            }
            else if (sender == cmbCustomerType)
            {
                if (cmbCustomerType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbCustomerType.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerType);
                }
                else if (cmbCustomerType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType && Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
                {
                    if (txtCustomername.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomername);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation.MasterTableView.FindControl("lnkbtnAddRecord"));
                    }
                }
                else if (cmbCustomerType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType && Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular))
                {
                    if (txtCustomerCode.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                    }
                    else if (txtCustBranchCode.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustBranchCode);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation.MasterTableView.FindControl("lnkbtnAddRecord"));
                    }

                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation.MasterTableView.FindControl("lnkbtnAddRecord"));
                }
            }
            else if (sender == dtpCustomerRFQDate)
            {
                if (dtpCustomerRFQDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpCustomerRFQDate);
                }
                else if (cmbCustomerType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType && Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
                {
                    if (txtCustomername.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomername);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation.MasterTableView.FindControl("lnkbtnAddRecord"));
                    }
                }
                else if (cmbCustomerType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType && Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular))
                {
                    if (txtCustomerCode.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                    }
                    else if (txtCustBranchCode.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustBranchCode);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation.MasterTableView.FindControl("lnkbtnAddRecord"));
                    }
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation.MasterTableView.FindControl("lnkbtnAddRecord"));
                }
            }
            else if (sender == dtpRFQValidTill)
            {
                if (dtpRFQValidTill.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpRFQValidTill);
                }
                else if (cmbCustomerType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType && Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
                {
                    if (txtCustomername.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomername);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation.MasterTableView.FindControl("lnkbtnAddRecord"));
                    }
                }
                else if (cmbCustomerType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType && Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular))
                {
                    if (txtCustomerCode.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                    }
                    else if (txtCustBranchCode.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustBranchCode);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation.MasterTableView.FindControl("lnkbtnAddRecord"));
                    }
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation.MasterTableView.FindControl("lnkbtnAddRecord"));
                }
            }
            else if (sender == txtCustomername || sender == imgbtnCustomerName)
            {
                if (cmbCustomerType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType && Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
                {
                    if (txtCustomername.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomername);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation.MasterTableView.FindControl("lnkbtnAddRecord"));
                    }
                }
                else if (cmbCustomerType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType && Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular))
                {
                    if (txtCustomerCode.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                    }
                    else if (txtCustBranchCode.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustBranchCode);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation.MasterTableView.FindControl("lnkbtnAddRecord"));
                    }
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation.MasterTableView.FindControl("lnkbtnAddRecord"));
                }
            }
            else if (sender == txtCustomerCode || sender == imgbtnCustomer)
            {
                if (cmbCustomerType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType && Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular))
                {
                    if (txtCustomerCode.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                    }
                    else if (txtCustBranchCode.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustBranchCode);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation.MasterTableView.FindControl("lnkbtnAddRecord"));
                    }
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation.MasterTableView.FindControl("lnkbtnAddRecord"));
                }
            }
            else if (sender == txtCustBranchCode || sender == imgbtnCustBranchCode)
            {
                if (cmbCustomerType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType && Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular))
                {
                    if (txtCustBranchCode.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustBranchCode);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation.MasterTableView.FindControl("lnkbtnAddRecord"));
                    }
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation.MasterTableView.FindControl("lnkbtnAddRecord"));
                }
            }

        }

        private void ActivateRelatedButtons()
        {

            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                //lnkbtnUploadDocument.Enabled = true;
                //lnkbtnUploadDocument.Attributes.Add("OnClick", "Open_ScanDocument('" + Convert.ToInt32(ViewState["CustomerInquiryID"]) + "','" + Convert.ToInt32(ViewState["ReferenceID"]) + "'," + (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry + "," + 0 + ")");
            }
            else
            {
                //lnkbtnUploadDocument.Enabled = false;
                //lnkbtnUploadDocument.Attributes.Remove("OnClick");
            }
        }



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
                    SQL_MyScreenInitialInformation_DataSet = objWS_SalesDistribution.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["SD_TCustomerInquiry_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry, HyperLinkScreen_Help);
                    
                    Fill_Combo();

                    //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmTCustomerInquiry);
                    Set_Validator_Error_Message();
                    ViewState["CustomerInquiryID"] = 0;
                    ViewState["ReferenceID"] = 0;
                    ViewState["PreviousCustomerID"] = 0;
                    ViewState["PreviousCustomerCode"] = "";
                    ViewState["PreviousCustomerDescription"] = "";
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Default_Value_In_Controls();
                    ViewState["StatusID"] = cmbStatus.SelectedValue;
                    ViewState["CustomerID"] = 0;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdItemInformation, null);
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
                    ViewState["Set_Edit_Delete_Column"] = false;
                    //ViewState["Set_Edit_Delete_Column_Scheduling"] = true;
                    ViewState["CustomerInquiryID"] = 0;
                    ViewState["ReferenceID"] = 0;
                    ViewState["SerialNo"] = 0;
                    ViewState["pconst_grdItemInformation_CustomerInquiryDetailID"] = 0;
                    ViewState["pconst_grdItemInformation_DetailSerialNo"] = 0;
                    ActivateRelatedButtons();
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["CustomerInquiryID"]), Convert.ToInt32(ViewState["ReferenceID"]), true);
                   // cmbCustomerType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Onetimeregular);
                    ViewState["CustomerType"] = cmbCustomerType.SelectedValue;
                    //*** Address Contact Grid
                    //Set_Grid_Value_From_DataSet_For_ClassInformation();
                    //if (
                    //    objLogin_Information.MultiLanguageSupported == false
                    //    ||
                    //    (objLogin_Information.OrganizationLanguageID == objLogin_Information.LoginLanguageID)
                    //    )
                    //{
                    //    grdAddressInformation.Columns[pconst_grd_ColIndex_Attribute1].Visible = false;
                    //    grdAddressInformation.Columns[pconst_grd_ColIndex_Description1].Visible = false;
                    //    grdAddressInformation.Columns[pconst_grd_ColIndex_OtherLanguage].Visible = true;

                    //    grdContactInformation.Columns[pconst_grd_ColIndex_Attribute1].Visible = false;
                    //    grdContactInformation.Columns[pconst_grd_ColIndex_Description1].Visible = false;
                    //    grdContactInformation.Columns[pconst_grd_ColIndex_OtherLanguage].Visible = true;

                    //    grdTaxInformation.Columns[pconst_grd_ColIndex_Attribute1].Visible = false;
                    //    grdTaxInformation.Columns[pconst_grd_ColIndex_Description1].Visible = false;
                    //    grdTaxInformation.Columns[pconst_grd_ColIndex_OtherLanguage].Visible = true;
                    //}
                    //*** Address Contact Grid

                    //*** Screen wise changes set focus on first control of page.
                    //$$$ If code generation setting is automatic.
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                    if (Request["TransactionNumber"] != null)
                    {
                        ViewState["Search_From_TextChange"] = true;
                        txtInquiryno.Text = Request["TransactionNumber"].ToString();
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

        #region Update_Record
        private int Update_Record(bool varFromAuthorized, object sender)
        {
            objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataSet Sql_MyDataSet = new DataSet();
            Sql_MyDataSet = (Session["SD_TCustomerInquiry_DataSet"] as DataSet);
            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
            int varError_Number = 0;
            try
            {
                //*** Screen wise changes for parameters
                varError_Number = objWS_SalesDistribution.SD_TCustomerInquiry_Update(
                              (int)Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["CustomerInquiryID"],
                              (int)Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["ReferenceID"], txtInquiryno.Text.Trim(),
                              Convert.ToDateTime(dtpInquirydate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   false, dtpInquirydate.SelectedDate.ToString()))),
                              txtCustinquiryno.Text.Trim(),
                              Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   false, dtpEntryDate.SelectedDate.ToString()))),
                              Convert.ToInt32(hdfSoID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSoID.Value),
                              Convert.ToInt32(hdfSalespersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalespersonID.Value),
                              Convert.ToByte((cmbCustomerType.SelectedValue == "" ? 0 : (Convert.ToByte(cmbCustomerType.SelectedValue)))),
                              Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                              txtCustomername.Text.Trim(), txtContactperson.Text.Trim(),
                              Convert.ToInt32(hdfCustBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustBranchID.Value),
                              txtCustomerRFQNo.Text.Trim(),
                              Convert.ToDateTime(dtpCustomerRFQDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   false, dtpCustomerRFQDate.SelectedDate.ToString()))),
                              Convert.ToDateTime(dtpRFQValidTill.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   false, dtpRFQValidTill.SelectedDate.ToString()))),
                              Convert.ToByte((cmbCurrency.SelectedValue == "" ? 0 : (Convert.ToByte(cmbCurrency.SelectedValue)))),
                              Convert.ToByte((cmbModeOfInquiry.SelectedValue == "" ? 0 : (Convert.ToByte(cmbModeOfInquiry.SelectedValue)))),
                              txtParticulars.Text.Trim(),
                              (bool)(ViewState["AutomaticNumberingSystem"]),
                              Convert.ToInt32(cmbAddresstemplate.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAddresstemplate.SelectedValue),
                              Convert.ToInt32(cmbContacttemplate.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbContacttemplate.SelectedValue),
                              (Session["SD_TCustomerInquirydetail_Dataset"] as DataSet),
                              ((Session[BL_Common.Common.Const_AddressContactInformation_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_AddressContactInformation_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry)] as DataSet)),
                              ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry)] as DataSet).Copy()),
                               varFromAuthorized);//Convert.ToInt32(hdfDivisionID.Value.Trim());
                //$$$ If update into database is sucessful

                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                        Set_Operation_Button();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedSuccessfully]["Description"].ToString();
                    }
                    //$$$ If insert into dataset is sucessful
                    if (Update_Into_DataSet())
                    {
                        //Grid New Code
                        //$$$ If update suceesful then search for detail information again.
                        Set_Control_Value_From_DataSet(Sql_MyDataSet, pvarDataSet_RowCounter);
                        Set_Operation_Button();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                    }
                    //$$$ If update into dataset is not sucessful
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                    }
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));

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

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                }
            }
            catch
            {
                varError_Number = -1;
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
            }
            finally
            {
                objWS_SalesDistribution = null;
            }
            return varError_Number;
        }
        #endregion

        #region Insert_Record
        private int Insert_Record(bool varFromAuthorized, out string varTransactionnumberout, out int varCustomerInquiryID, object sender)
        {
            objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            int varError_Number = 0;
            varCustomerInquiryID = 0;
            varTransactionnumberout = "";
            int varCustomerInquiryReferenceID = 0;
            try
            {
                //*** Screen wise changes for parameters
                varError_Number = objWS_SalesDistribution.SD_TCustomerInquiry_Insert(
                             Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                             Convert.ToInt32((cmbNumberingType.SelectedValue == "" ? 0 : (Convert.ToInt32(cmbNumberingType.SelectedValue)))), txtInquiryno.Text.Trim(),
                             Convert.ToDateTime(dtpInquirydate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   false, dtpInquirydate.SelectedDate.ToString()))),
                             txtCustinquiryno.Text.Trim(),
                             Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   false, dtpEntryDate.SelectedDate.ToString()))),
                             Convert.ToInt32(hdfSoID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSoID.Value),
                             Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                             Convert.ToInt32(hdfSalespersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalespersonID.Value),
                             Convert.ToInt32(hdfCustBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustBranchID.Value),
                             Convert.ToByte((cmbCustomerType.SelectedValue == "" ? 0 : (Convert.ToByte(cmbCustomerType.SelectedValue)))),
                             Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), txtCustomername.Text.Trim(), txtContactperson.Text.Trim(), txtCustomerRFQNo.Text.Trim(),
                             Convert.ToDateTime(dtpCustomerRFQDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   false, dtpCustomerRFQDate.SelectedDate.ToString()))),
                             Convert.ToDateTime(dtpRFQValidTill.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   false, dtpRFQValidTill.SelectedDate.ToString()))),
                             Convert.ToByte((cmbCurrency.SelectedValue == "" ? 0 : (Convert.ToByte(cmbCurrency.SelectedValue)))),
                             Convert.ToByte((cmbModeOfInquiry.SelectedValue == "" ? 0 : (Convert.ToByte(cmbModeOfInquiry.SelectedValue)))),
                             txtParticulars.Text.Trim(),
                             (bool)ViewState["AutomaticNumberingSystem"],
                             Convert.ToInt32(cmbAddresstemplate.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAddresstemplate.SelectedValue),
                             Convert.ToInt32(cmbContacttemplate.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbContacttemplate.SelectedValue),
                             (Session["SD_TCustomerInquirydetail_Dataset"] as DataSet),
                            ((Session[BL_Common.Common.Const_AddressContactInformation_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_AddressContactInformation_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry)] as DataSet)),
                             ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry)] as DataSet).Copy()),
                              varFromAuthorized, out varTransactionnumberout, out varCustomerInquiryID, out varCustomerInquiryReferenceID);

                //$$$ If insert into database is sucessful
                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                        Set_Operation_Button();
                    }
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                        // Update_Into_DataSet();
                    }

                    ViewState["FromAuthorized"] = varFromAuthorized;
                    ViewState["CustomerInquiryNo"] = varTransactionnumberout;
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
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                    }
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());

                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                    }
                }
            }
            catch
            {
                varError_Number = -1;
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
            }
            finally
            {
                objWS_SalesDistribution = null;
            }
            return varError_Number;
        }
        #endregion

        #region Cancel_Record

        protected void Cancel_Record(object sender)
        {
            objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
            DataSet Sql_MyDataSet = new DataSet();
            Sql_MyDataSet = (Session["SD_TCustomerInquiry_DataSet"] as DataSet);
            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry, Convert.ToInt32(ViewState["CustomerInquiryID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled), 0, false, 0, null, null) == 0)
            {
                ViewState["StatusID"] = cmbStatus.SelectedValue;
                if (Update_Into_DataSet())
                {
                    Set_Control_Value_From_DataSet(Sql_MyDataSet, pvarDataSet_RowCounter);
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelSuccessful]["Description"].ToString();
                }
                Set_Operation_Button();
            }
            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
            }
        }

        #endregion


        protected void btnPrint_Click(object sender, EventArgs e)
        {

            objWS_Report = new WS_DentaSoft.WS_Reports();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            ReportDocument myReportDocument = new ReportDocument();
            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_sd_TCustomerInquiry.rpt"));
            if (objWS_Report.Customer_Inquiry(Session, this, myReportDocument, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(ViewState["CustomerInquiryID"]), Convert.ToInt32(ViewState["ReferenceID"])) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
                return;
            }

        }


        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                int varCustomerInquiryID = 0;
                int varError_Number = 0;
                string varTransactionNumber = "";
                switch (Convert.ToByte(cmbStatus.SelectedValue))
                {
                    case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                        {
                            if ((bool)ViewState["ScreenInEditMode"] == true)
                            {
                                varError_Number = Update_Record(false, sender);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                                }
                            }
                            else
                            {
                                varError_Number = Insert_Record(false, out varTransactionNumber, out varCustomerInquiryID, sender);
                            }
                        }
                        break;
                    case (byte)BL_Common.Common.Enum_Common_Status.Authorize:
                        {
                            Update_Record(true, sender);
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
                            Cancel_Record(sender);
                        }
                        break;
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
                    int varCustomerInquiryID = 0;
                    string varTransactionNumber = "";
                    switch (Convert.ToByte(cmbStatus.SelectedValue))
                    {
                        case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                            if ((bool)ViewState["ScreenInEditMode"] == true)
                            {
                                varError_Number = Update_Record(true, sender);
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
                                varError_Number = Insert_Record(true, out varTransactionNumber, out varCustomerInquiryID, sender);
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
                    SearchResult = objWS_SalesDistribution.SD_TCustomerInquiry_Search(0, 0, 0, txtInquiryno.Text.Trim(),
                    objLogin_Information.NullDate, "", 0, 0, 0, 0, objLogin_Information.NullDate, 0, 0, "", "", "",
                    objLogin_Information.NullDate, objLogin_Information.NullDate, 0, 0, "",
                    out Sql_MyDataSet, out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {
                    SearchResult = objWS_SalesDistribution.SD_TCustomerInquiry_Search(Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                    0, Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue), txtInquiryno.Text.Trim(),
                    Convert.ToDateTime(dtpInquirydate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   false, dtpInquirydate.SelectedDate.ToString()))), txtCustinquiryno.Text.Trim(), Convert.ToInt32(hdfSoID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSoID.Value),
                    Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                    Convert.ToInt32(hdfSalespersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalespersonID.Value),
                    Convert.ToInt32(hdfCustBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustBranchID.Value), Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   false, dtpEntryDate.SelectedDate.ToString()))),
                    Convert.ToByte((cmbCustomerType.SelectedValue == "" ? 0 : (Convert.ToByte(cmbCustomerType.SelectedValue)))), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), txtCustomername.Text.Trim(), txtContactperson.Text.Trim(), txtCustomerRFQNo.Text.Trim(),
                    Convert.ToDateTime(dtpCustomerRFQDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   false, dtpCustomerRFQDate.SelectedDate.ToString()))), Convert.ToDateTime(dtpRFQValidTill.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   false, dtpRFQValidTill.SelectedDate.ToString()))),
                    Convert.ToByte((cmbCurrency.SelectedValue == "" ? 0 : (Convert.ToByte(cmbCurrency.SelectedValue)))), Convert.ToByte((cmbModeOfInquiry.SelectedValue == "" ? 0 : (Convert.ToByte(cmbModeOfInquiry.SelectedValue)))), txtParticulars.Text.Trim(),
                   out Sql_MyDataSet, out SQL_MyDataAdapter);
                }

                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["SD_TCustomerInquiry_DataSet"] = Sql_MyDataSet;
                    Session["SD_TCustomerInquiry_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet((Session["SD_TCustomerInquiry_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
                    Set_Operation_Button();

                    lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows.Count.ToString()) + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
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

        //protected void btnDelete_Click(object sender, EventArgs e)
        //{
        //    objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();

        //    int varError_Number = 0;

        //    DataSet Sql_MyDataSet = new DataSet();
        //    try
        //    {
        //        Sql_MyDataSet = (DataSet)Session["SD_TCustomerInquiry_DataSet"];
        //        pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
        //        int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows.Count;
        //        int varDeletedCustomerInquiryID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["CustomerInquiryID"];
        //        int varDeletedReferenceID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows[pvarDataSet_RowCounter]["ReferenceID"];
        //        //$$$ If delete from dataset is successful
        //        if (Delete_From_DataSet(Sql_MyDataSet))
        //        {
        //            //*** Screen wise changes for parameter
        //            varError_Number = objWS_SalesDistribution.SD_TCustomerInquiry_Delete(varDeletedCustomerInquiryID, varDeletedReferenceID);

        //            //$$$ If delete from database is successful
        //            if (varError_Number == 0)
        //            {
        //                Sql_MyDataSet.AcceptChanges();
        //                Session["SD_TCustomerInquiry_DataSet"] = Sql_MyDataSet;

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
        //                    //Set_Control_Value_From_DataSet();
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
        //    catch
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInquiryno);
        //        Sql_MyDataSet.RejectChanges();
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
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] - 1);

                Set_Control_Value_From_DataSet((Session["SD_TCustomerInquiry_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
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
                Set_Control_Value_From_DataSet((Session["SD_TCustomerInquiry_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
                //Set_Navigate_Button();
                Set_Operation_Button();
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveNext]["Description"].ToString();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnNext);
            }
            finally
            {

            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            DataSet Sql_MyDataSet = new DataSet();

            try
            {
                Sql_MyDataSet = (DataSet)Session["SD_TCustomerInquiry_DataSet"];
                varMoveToRecordCounter = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   false, txtRecord.Text)) - 1;
                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   false, txtRecord.Text)) - 1;
                    Set_Control_Value_From_DataSet((Session["SD_TCustomerInquiry_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
                    //Set_Navigate_Button();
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
            finally
            {
                Sql_MyDataSet = null;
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
            //$$$ If Screen in edit mode
            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                DataSet Sql_MyDataSet = new DataSet();
                SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                try
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["SD_TCustomerInquiry_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);
                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["SD_TCustomerInquiry_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_TCustomerInquiry].Rows.Count)
                        {
                            pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                            ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                        }
                        Set_Control_Value_From_DataSet((Session["SD_TCustomerInquiry_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
                        Set_Operation_Button();

                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshSuccessful]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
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

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbModeOfInquiry, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_comman_crosscorrespondencemode, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCustomerType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Onetimeregular, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (byte)objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry, objLogin_Information.LoginLanguageID, true);
            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbAddresstemplate, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry, Convert.ToInt32(ViewState["CustomerInquiryID"]), 0, false, true, false, true);
            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbContacttemplate, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_Auto_admin_infotype.Contact, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry, Convert.ToInt32(ViewState["CustomerInquiryID"]), 0, false, true, false, true);
        }

        #region Set_Numbering_System_ViewState

        private void Set_Numbering_System_ViewState()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            txtNumberingDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
            if (cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                Set_Focus_To_Next_Control(cmbNumberingType);
            }
            else if (Convert.ToInt32(cmbNumberingType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))
            {
                ViewState["AutomaticNumberingSystem"] = false;
                lblInquiryno.Font.Bold = true;
                lblInquiryno.Font.Italic = true;
                rqfvRFQNo.Enabled = true;
            }
            else
            {
                hdfEffectiveFrom.Value = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text;
                hdfEffectiveTo.Value = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text;
                ViewState["AutomaticNumberingSystem"] = true;
                lblInquiryno.Font.Bold = false;
                lblInquiryno.Font.Italic = false;
                rqfvRFQNo.Enabled = false;
            }
            Set_Focus_To_Next_Control(cmbNumberingType);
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

                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnit.Enabled = false;

                DataRow My_DataRow;

                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, true, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, txtSalesOrganizationCode.Text.Trim(), false, true, txtSalesOrganizationCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, txtSalesOrganizationCode.Text.Trim(), false, false, BL_Common.Common.Enum_SituationID.None);

                hdfSoID.Value = My_DataRow["ID"].ToString();
                txtSalesOrganizationCode.Text = My_DataRow["Code"].ToString();
                txtSODesc.Text = My_DataRow["Description"].ToString();

                txtSalesOrganizationCode.ReadOnly = true;
                imgbtnSOcode.Enabled = false;

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Set_Numbering_System_ViewState();
                }
                else
                {
                    cmbNumberingType.Items.Clear();
                    txtNumberingDescription.Text = "";
                }

            }

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Sales_Organization_User))
            {
                hdfSoID.Value = objLogin_Information.LoginSalesOrganizationID.ToString();
                txtSalesOrganizationCode.Text = objLogin_Information.LoginSalesOrganizationCode;
                txtSODesc.Text = objLogin_Information.LoginSalesOrganization;

                txtSalesOrganizationCode.ReadOnly = true;
                imgbtnSOcode.Enabled = false;
            }
        }

        protected void cmbNumberingType_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtNumberingDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
            Set_Numbering_System_ViewState();
        }
        //<<<<< grid coding
        //Grid New Code
        //$$$ In this readonly column information is getting set as well as if user deletes or remove delete checked any record based on this then edit column image should changed.

        protected void grdItemInformation_PreRender(object source, EventArgs e)
        {
           if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdItemInformation.Items.Count; i++)
                {
                    //grdItemInformation.Items[i][pconst_grdItemInformation_SerialNo].Text = Convert.ToString((i + 1));
                    //for (int j = 0; j < (grdItemInformation.Items[i][pconst_grdItemInformation_RequiredDate].Controls.Count); j++)
                    //{
                    //    if ((grdItemInformation.Items[i][pconst_grdItemInformation_RequiredDate].Controls[j] is TextBox))
                    //    {
                    //        if ((grdItemInformation.Items[i][pconst_grdItemInformation_RequiredDate].Controls[j] as TextBox).Text != "")
                    //        {
                    //            (grdItemInformation.Items[i][pconst_grdItemInformation_RequiredDate].Controls[j] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   false, (grdItemInformation.Items[i][pconst_grdItemInformation_RequiredDate].Controls[j] as TextBox).Text)).ToShortDateString());
                    //        }
                    //    }
                    //}
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdItemInformation, (Session["SD_TCustomerInquirydetail_Dataset"] as DataSet).Tables[pconstDataSet_Table_SD_TCustomerInquirydetail], pconst_grdItemInformation_Edit, pconst_grdItemInformation_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces,Session, false, null, grdItemInformation,
                    pconst_grdItemInformation_SerialNo,
                    pconst_grdItemInformation_EnquiredUnits,
                    pconst_grdItemInformation_CreationDate,
                    pconst_grdItemInformation_ModificationDate);
        }
        //Grid New Code

        protected void grdItemInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdItemInformation.DataSource = (DataSet)Session["SD_TCustomerInquirydetail_Dataset"];
            }
        }

        //Grid New Code
        //$$$ Sets edit grid row controls style property as per requirement.
        protected void grdItemInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution);
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdItemInformation, e);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                if (grdItemInformation.MasterTableView.IsItemInserted == true)
                {
                    if ((item[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        (item[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_Itemtype);
                    }

                    //grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName = pconst_grdItemInformation_ItemID;
                    //grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = pconst_grdItemInformation_Item.Remove(pconst_grdItemInformation_Item.Length - 1);
                    //grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName = pconst_grdItemInformation_Item1.Remove(pconst_grdItemInformation_Item1.Length - 1);

                    (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).ReadOnly = true;
                    (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName].Controls[0] as TextBox).ReadOnly = true;

                    (item[pconst_grdItemInformation_CustomerBranchID].Controls[0] as RadNumericTextBox).Text = hdfCustBranchID.Value;
                    (item[pconst_grdItemInformation_CustomerBranchCode].Controls[0] as TextBox).Text = txtCustBranchCode.Text;
                    (item[pconst_grdItemInformation_CustomerBranch].Controls[0] as TextBox).Text = txtCustBranchDescription.Text;
                }

                if ((item[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedValue != "" && (item[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType.ToString())
                {
                    if (Convert.ToByte((item[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.ADHOC))
                    {
                        if (grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName.Contains("#"))
                        {
                            grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName = grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName.Remove(grdItemInformation.MasterTableView.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName.IndexOf("#"));
                        }

                        if ((grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName.Contains("#")) == false)
                        {
                            grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = pconst_grdItemInformation_Item;
                        }



                        //grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName = pconst_grdItemInformation_ItemID.Remove(pconst_grdItemInformation_ItemID.Length - 1);
                        //grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = pconst_grdItemInformation_Item;

                        if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                        {
                            grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName = pconst_grdItemInformation_Item1;
                        }
                        else
                        {
                            grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName = pconst_grdItemInformation_Item1.Remove(pconst_grdItemInformation_Item1.Length - 1);
                        }
                        (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = true;
                        (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).ReadOnly = false;
                        (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName].Controls[0] as TextBox).ReadOnly = false;

                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox));
                    }
                    else if (Convert.ToByte((item[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
                    {
                        //grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName = pconst_grdItemInformation_ItemID;
                        //grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = pconst_grdItemInformation_Item.Remove(pconst_grdItemInformation_Item.Length - 1);
                        //grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName = pconst_grdItemInformation_Item1.Remove(pconst_grdItemInformation_Item1.Length - 1);

                        if ((grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName.Contains("#")) == false)
                        {
                            grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName = pconst_grdItemInformation_ItemID;
                        }

                        if ((grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName.Contains("#")))
                        {
                            grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName.Remove(grdItemInformation.MasterTableView.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName.IndexOf("#"));
                        }


                        (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = false;
                        (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).ReadOnly = true;
                        (item[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName].Controls[0] as TextBox).ReadOnly = true;

                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox));
                    }
                }


                if (Convert.ToByte(cmbCustomerType.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time)
                {
                    (item[pconst_grdItemInformation_CustomerBranchCode].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdItemInformation_CustomerBranch].Controls[0] as TextBox).ReadOnly = true;

                    (item[pconst_grdItemInformation_CustomerBranchID].Controls[0] as RadNumericTextBox).Text = "";
                    (item[pconst_grdItemInformation_CustomerBranchCode].Controls[0] as TextBox).Text = "";
                    (item[pconst_grdItemInformation_CustomerBranch].Controls[0] as TextBox).Text = "";
                }
                else
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        (item[pconst_grdItemInformation_CustomerBranchCode].Controls[0] as TextBox).ReadOnly = false;
                    }
                    else
                    {
                        (item[pconst_grdItemInformation_CustomerBranch].Controls[0] as TextBox).ReadOnly = false;
                    }
                }

                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, (item[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_EnquiredUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);

                int varModuleDetailID, varReferenceID;
                varModuleDetailID = Convert.ToInt32((item[pconst_grdItemInformation_CustomerInquiryDetailID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdItemInformation_CustomerInquiryDetailID].Controls[0] as RadNumericTextBox).Text);
                varReferenceID = Convert.ToInt32((item[pconst_grdItemInformation_ReferenceID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdItemInformation_ReferenceID].Controls[0] as RadNumericTextBox).Text);
                LinkButton lnkbtnAttribute = (LinkButton)item[pconst_grdItemInformation_ItemAttribute].FindControl("lnkbtnAttribute");
                if ((item[pconst_grdItemInformation_ClassManagementID].Controls[0] as RadNumericTextBox).Text != "" && (item[pconst_grdItemInformation_ClassManagementID].Controls[0] as RadNumericTextBox).Text != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    lnkbtnAttribute.Visible = true;
                    lnkbtnAttribute.Attributes.Add("onclick", "Open_MM_CommonItemAttributeWindow(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry) + "," + (item[pconst_grdItemInformation_ClassManagementID].Controls[0] as RadNumericTextBox).Text + "," + varModuleDetailID + "," + varReferenceID + "," + ViewState["pconst_grdItemInformation_DetailSerialNo"].ToString() + ")");
                }
                else
                {
                    lnkbtnAttribute.Visible = false;
                }
                ViewState["pconst_grdItemInformation_DetailSerialNo"] = grdItemInformation.Items.Count + 1;

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    if (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox), (item[pconst_grdItemInformation_Remark1].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox), (item[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
                    }
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox), (item[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
                }

                (item[pconst_grdItemInformation_SerialNo].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_SerialNo].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdItemInformation_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdItemInformation_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdItemInformation_ModificationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdItemInformation_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //BL_Common.Grid_Common_Function.Set_Grid_Calender_Property(Session, item, grdItemInformation, pconst_grdItemInformation_RequiredDate, pconst_grdItemInformation_RequiredDate_TextBoxID, pconst_grdItemInformation_RequiredDate_CalenderID);

                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces,Session, false, (e.Item as GridEditableItem), grdItemInformation,
                    pconst_grdItemInformation_SerialNo,
                    pconst_grdItemInformation_EnquiredUnits,
                    pconst_grdItemInformation_CreationDate,
                    pconst_grdItemInformation_ModificationDate);
            }

            //if (e.Item is GridCommandItem)
            //{
            //    BL_Common.MultiLanguage.Get_OtherLanguage_DetailText(Session, (ViewState["SD_TCustomerInquiry_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], (e.Item as GridCommandItem), (byte)BL_Common.Common.Auto_Commom_ControlState.Zero);

            //   // hdfFixedColumnText1.Value = pconst_grdItemInformation_Item + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            //    hdfFixedColumnText1.Value = pconst_grdItemInformation_ItemCode + "," + grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            //}
        }

        //Grid New Code
        //$$$ binds dropdown columns combo with event.
        protected void grdItemInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                Session["grdItemInformation_Row"] = e;
                ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtItem_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_CustomerBranchCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_CustomerBranchCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtCustBranchCodeItem_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info, ((e.Item as GridEditableItem)[pconst_grdItemInformation_CustomerBranchCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_CustomerBranchCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtUOM_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_UOMCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);
                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_CustomerBranch].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_CustomerBranch].Controls[0] as TextBox).TextChanged += new EventHandler(txtCustBranchCodeItem_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info, ((e.Item as GridEditableItem)[pconst_grdItemInformation_CustomerBranch].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_CustomerBranch.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox).TextChanged += new EventHandler(txtUOM_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_UOM.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);
                }
                ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbItemType_SelectedIndexChanged);

                BL_Common.Grid_Common_Function.Set_Numeric_Fields_Attribute_For_Arabic_Conversion(Session, false, (e.Item as GridEditableItem), grdItemInformation, pconst_grdItemInformation_EnquiredUnits);
            }
        }

        protected void txtUOM_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null;
            int varItemID;
            if (Convert.ToByte(((varGridEditableItem[pconst_grdItemInformation_ItemNatureID].Controls[0]) as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
            {
                varItemID = Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text);
            }
            else
            {
                varItemID = 0;
            }

            if (Convert.ToByte(((varGridEditableItem[pconst_grdItemInformation_ItemNatureID].Controls[0]) as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular) && varItemID == 0)
            {
                ajxmngr.Alert((ViewState["SD_TCustomerInquiry_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox));
            }
            else
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_UOMCode.ToString()), out My_DataRow, (sender as TextBox).Text, varItemID, false, true, BL_Common.Common.Enum_SituationID.Two);
                (varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                (varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                (varGridEditableItem[pconst_grdItemInformation_UOM].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
                (varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["DecimalAllowed"].ToString() == "" ? false : My_DataRow["DecimalAllowed"]);

                //if ((varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked == true)
                //{
                //    (varGridEditableItem[pconst_grdItemInformation_EnquiredUnits].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 2;
                //    (varGridEditableItem[pconst_grdItemInformation_EnquiredUnits].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = false;
                //    (varGridEditableItem[pconst_grdItemInformation_EnquiredUnits].Controls[0] as RadNumericTextBox).NumberFormat.DecimalSeparator = ".";
                //}
                //else
                //{
                //    (varGridEditableItem[pconst_grdItemInformation_EnquiredUnits].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 0;
                //    (varGridEditableItem[pconst_grdItemInformation_EnquiredUnits].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = true;
                //    (varGridEditableItem[pconst_grdItemInformation_EnquiredUnits].Controls[0] as RadNumericTextBox).NumberFormat.DecimalSeparator = " ";
                //}

                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, varGridEditableItem, (varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_EnquiredUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);

                if ((varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_EnquiredUnits].Controls[0] as TextBox));
                }
                else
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
            }
        }

        protected void cmbItemType_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if ((sender as RadComboBox).SelectedValue != "" && (sender as RadComboBox).SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                if (Convert.ToByte((sender as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
                {
                    if ((grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName.Contains("#")) == false)
                    {
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName = pconst_grdItemInformation_ItemID;
                    }

                    if ((grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName.Contains("#")))
                    {
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName.Remove(grdItemInformation.MasterTableView.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName.IndexOf("#"));
                    }
                    //grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName = pconst_grdItemInformation_ItemID;
                    //grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = pconst_grdItemInformation_Item.Remove(pconst_grdItemInformation_Item.Length - 1);
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName = pconst_grdItemInformation_Item1.Remove(pconst_grdItemInformation_Item1.Length - 1);

                    (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = false;
                    (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).ReadOnly = true;
                    (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).Text = "";

                    (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName].Controls[0] as TextBox).ReadOnly = true;
                    (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName].Controls[0] as TextBox).Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox));
                }
                else
                {

                    if (grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName.Contains("#"))
                    {
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName = grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName.Remove(grdItemInformation.MasterTableView.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName.IndexOf("#"));
                    }
                    if ((grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName.Contains("#")) == false)
                    {
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = pconst_grdItemInformation_Item;
                    }


                    // grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName = pconst_grdItemInformation_ItemID.Remove(pconst_grdItemInformation_ItemID.Length - 1);
                    (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName].Controls[0] as RadNumericTextBox).Text = "";
                    //  grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = pconst_grdItemInformation_Item;

                    if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                    {
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName = pconst_grdItemInformation_Item1;
                    }
                    else
                    {
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName = pconst_grdItemInformation_Item1.Remove(pconst_grdItemInformation_Item1.Length - 1);
                    }
                    (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = true;
                    (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).ReadOnly = false;
                    (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName].Controls[0] as TextBox).ReadOnly = false;

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox));
                }
            }
            else
            {
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName = pconst_grdItemInformation_ItemID.Remove(pconst_grdItemInformation_ItemID.Length - 1);
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = pconst_grdItemInformation_Item.Remove(pconst_grdItemInformation_Item.Length - 1);
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName = pconst_grdItemInformation_Item1.Remove(pconst_grdItemInformation_Item1.Length - 1);

                (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = true;
                (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).ReadOnly = true;
                (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName].Controls[0] as TextBox).ReadOnly = true;
                (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].UniqueName].Controls[0] as TextBox).Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ItemNatureID].Controls[0] as RadComboBox));
            }

        }

        protected void txtSalespersoncode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Four, false, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtSalespersoncode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSalespersoncode.ID, out My_DataRow);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtSalespersoncode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSalespersoncode.ID, out My_DataRow);
            hdfSalespersonID.Value = My_DataRow["ID"].ToString();
            txtSalespersoncode.Text = My_DataRow["Code"].ToString();
            txtSalesperson.Text = My_DataRow["Description"].ToString();
           if (hdfSalespersonID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInquiryno);
            }
            else
           {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalespersoncode);
            }
            ViewState["ImageButtonClicked"] = false;
            Set_Focus_To_Next_Control(sender as Control);
        }

        protected void txtItem_TextChanged(object sender, EventArgs e)
        {
            int varModuleDetailID, varReferenceID;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            LinkButton lnkbtnAttribute = new LinkButton();
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null;

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfSoID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSoID.Value), 0, 0, 0, (sender as TextBox).Text.Trim(), false, false, 0, 0, 0, BL_Common.Common.Enum_SituationID.Three);

            (varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            (varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text = My_DataRow["SalesUOMID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).Text = My_DataRow["SalesUOMCode"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_UOM].Controls[0] as TextBox).Text = My_DataRow["SalesUOM"].ToString();

            (varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["DecimalAllowed"].ToString() == "" ? "false" : My_DataRow["DecimalAllowed"].ToString());

            //if ((varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked == true)
            //{
            //    (varGridEditableItem[pconst_grdItemInformation_EnquiredUnits].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 2;
            //    (varGridEditableItem[pconst_grdItemInformation_EnquiredUnits].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = false;
            //    (varGridEditableItem[pconst_grdItemInformation_EnquiredUnits].Controls[0] as RadNumericTextBox).NumberFormat.DecimalSeparator = ".";
            //}
            //else
            //{
            //    (varGridEditableItem[pconst_grdItemInformation_EnquiredUnits].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 0;
            //    (varGridEditableItem[pconst_grdItemInformation_EnquiredUnits].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = true;
            //    (varGridEditableItem[pconst_grdItemInformation_EnquiredUnits].Controls[0] as RadNumericTextBox).NumberFormat.DecimalSeparator = " ";
            //}

            BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, varGridEditableItem, (varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_EnquiredUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);

            (varGridEditableItem[pconst_grdItemInformation_ClassManagementID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ClassManagementID"].ToString();
            if ((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text != "" && ((varGridEditableItem[pconst_grdItemInformation_ClassManagementID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_ClassManagementID].Controls[0] as RadNumericTextBox).Text) != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                varModuleDetailID = Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_CustomerInquiryDetailID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_CustomerInquiryDetailID].Controls[0] as RadNumericTextBox).Text);
                varReferenceID = Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ReferenceID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_ReferenceID].Controls[0] as RadNumericTextBox).Text);

                lnkbtnAttribute = (LinkButton)varGridEditableItem[pconst_grdItemInformation_ItemAttribute].FindControl("lnkbtnAttribute");
                lnkbtnAttribute.Visible = true;
                lnkbtnAttribute.Attributes.Add("onclick", "Open_MM_CommonItemAttributeWindow(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry) + "," + (varGridEditableItem[pconst_grdItemInformation_ClassManagementID].Controls[0] as RadNumericTextBox).Text + "," + varModuleDetailID + "," + varReferenceID + "," + ViewState["pconst_grdItemInformation_DetailSerialNo"].ToString() + ")");
            }
            else
            {
                lnkbtnAttribute.Visible = false;
            }
            if (((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text) == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox));
            }
            else
            {
                if (((varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text) == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_EnquiredUnits].Controls[0] as TextBox));
                }
                BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session,grdItemInformation, (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemCode].UniqueName].Controls[0] as TextBox).Text, (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).Text);
            }
            ViewState["SearchComponentButtonClicked"] = false;
        }

        //Grid New Code
        protected void grdItemInformation_ItemCommand(object source, GridCommandEventArgs e)
        {
            hdfSearchComponent.Value = "";

            if (hdfOrganizationUnitID.Value == "")
            {
                ajxmngr.Alert((ViewState["SD_TCustomerInquiry_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                e.Canceled = true;
                return;
            }

            if (cmbCustomerType.SelectedValue == "")
            {
                ajxmngr.Alert((ViewState["SD_TCustomerInquiry_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerType);
                e.Canceled = true;
                return;
            }
            else if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular) && hdfCustomerID.Value == "")
            {
                ajxmngr.Alert((ViewState["SD_TCustomerInquiry_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                e.Canceled = true;
                return;
            }
            else if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time) && txtCustomername.Text == "")
            {
                ajxmngr.Alert((ViewState["SD_TCustomerInquiry_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomername);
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
                ViewState["Set_Edit_Delete_Column"] = true;

                if (e.CommandName == RadGrid.DeleteCommandName || e.CommandName == RadGrid.PerformInsertCommandName)
                {
                    BL_Common.Grid_Common_Function.Set_Serial_Number((Session["SD_TCustomerInquirydetail_Dataset"] as DataSet).Tables[0], pconst_grdItemInformation_Edit, pconst_grdItemInformation_Delete, pconst_grdItemInformation_SerialNo);
                }
                if (e.CommandName != RadGrid.PerformInsertCommandName)
                {
                    ViewState["pconst_grdItemInformation_DetailSerialNo"] = grdItemInformation.Items[e.Item.ItemIndex][pconst_grdItemInformation_SerialNo].Text;
                }

            }
            if ((e.CommandName == RadGrid.CancelCommandName) || (e.CommandName == RadGrid.InitInsertCommandName))
            {
                ViewState["pconst_grdItemInformation_DetailSerialNo"] = 0;
            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                Session["SD_TCustomerInquirydetail_Dataset"] = null;
                Session["SD_TCustomerInquirydetail_Dataset"] = (Session["SD_TCustomerInquirydetail_Dataset_Original"] as DataSet).Copy();
                ViewState["pconst_grdItemInformation_DetailSerialNo"] = 0;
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
                    ViewState["pconst_grdItemInformation_DetailSerialNo"] = grdItemInformation.Items[e.Item.ItemIndex][pconst_grdItemInformation_SerialNo].Text;
                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdItemInformation, true) == false)
                    {
                        e.Canceled = true;
                    }
                }
            }
            if ((e.CommandName == RadGrid.EditCommandName) || (e.CommandName == "RowClick"))
            {
                ViewState["Set_Edit_Delete_Column"] = true;
            }

        }

        //Grid New Code
        //$$$ Rebinds the grid. And sets a falag to true so that the readonly or any previously deleted row information user gets as it is.        

        //Grid New Code

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                if (varColumnUniqueName == pconst_grdItemInformation_ItemID)
                {
                    ajxmngr.Alert((ViewState["SD_TCustomerInquiry_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_ItemCode, false);
                }
                if (varColumnUniqueName == pconst_grdItemInformation_EnquiredUnits)
                {
                    ajxmngr.Alert((ViewState["SD_TCustomerInquiry_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_EnquiredUnits, false);
                }
                if (varColumnUniqueName == pconst_grdItemInformation_Item)
                {
                    ajxmngr.Alert((ViewState["SD_TCustomerInquiry_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_Item, false);
                }

                if (varColumnUniqueName == pconst_grdItemInformation_ItemNatureID)
                {
                    ajxmngr.Alert((ViewState["SD_TCustomerInquiry_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_ItemNatureID, false);
                }

                if (varColumnUniqueName == pconst_grdItemInformation_Item1)
                {
                    ajxmngr.Alert((ViewState["SD_TCustomerInquiry_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_Item1, false);
                }

                if (varColumnUniqueName == pconst_grdItemInformation_UOMID)
                {
                    ajxmngr.Alert((ViewState["SD_TCustomerInquiry_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_UOMCode, false);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                throw ex;
            }
        }

        //Grid New Code
        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["SD_TCustomerInquirydetail_Dataset"];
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
                                DataSet_Row[pconst_grdItemInformation_CustomerInquiryDetailID] = 0;
                                DataSet_Row[pconst_grdItemInformation_ReferenceID] = 0;
                                DataSet_Row[pconst_grdItemInformation_SerialNo] = grdItemInformation.Items.Count + 1;
                                ViewState["pconst_grdItemInformation_DetailSerialNo"] = grdItemInformation.Items.Count + 1;
                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                                Session["SD_TCustomerInquirydetail_Dataset"] = SQL_MyDataSet_Detail_Information;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdItemInformation_Edit] = true;
                                Session["SD_TCustomerInquirydetail_Dataset"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdItemInformation.Items.Count + " );", true);
                            ViewState["Detail_Info_Changed"] = true;
                        }
                    }
                }
                else
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["SD_TCustomerInquirydetail_Dataset"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdItemInformation_Delete] = !Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdItemInformation_Delete]);
                    Session["SD_TCustomerInquirydetail_Dataset"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch
            {
                e.Canceled = true;
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString();
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        protected void txtCustBranchCodeItem_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            System.Text.StringBuilder strModalWin = new System.Text.StringBuilder();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_CustomerBranchCode.ToString()), out My_DataRow, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), 0, (sender as TextBox).Text.ToString(), objLogin_Information.NullDate, BL_Common.Common.Enum_SituationID.None);
            (varGridEditableItem[pconst_grdItemInformation_CustomerBranchID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_CustomerBranchCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_CustomerBranch].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            if (((varGridEditableItem[pconst_grdItemInformation_CustomerBranchID].Controls[0] as RadNumericTextBox).Text) != "")
            {
                if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Remark1].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
                }
            }
            else
            {
                if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_CustomerBranchCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_CustomerBranch].Controls[0] as TextBox));
                }
            }
            ViewState["SearchComponentButtonClicked"] = false;

        }

        protected void dsItemNature_Init(object sender, EventArgs e)
        {
            try
            {
                BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsItemNature, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_Itemtype);
            }
            catch
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustinquiryno);
            }
        }

        private void SetCustomerControl()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
            {
                hdfCustomerID.Value = "";
                hdfCustBranchID.Value = "";
                lblCustomerCode.Font.Bold = false;
                txtCustomerCode.Text = "";
                txtCustomerDescription.Text = "";
                txtCustBranchCode.Text = "";
                txtCustBranchDescription.Text = "";
                txtCustomerCode.ReadOnly = true;
                txtCustBranchCode.ReadOnly = true;
                imgbtnCustomer.Enabled = false;
                imgbtnCustBranchCode.Enabled = false;

                lblCustomername.Font.Bold = true;
                txtCustomername.ReadOnly = false;
                imgbtnCustomerName.Enabled = true;
                rqfvCustomerCode.Enabled = false;
                rqfvCustomername.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomername);


                cmbAddresstemplate.Enabled = true;
                cmbContacttemplate.Enabled = true;

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbAddresstemplate, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry, Convert.ToInt32(ViewState["CustomerInquiryID"]), Convert.ToInt32(ViewState["ReferenceID"]), false, false, false, true);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbContacttemplate, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_Auto_admin_infotype.Contact, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry, Convert.ToInt32(ViewState["CustomerInquiryID"]), Convert.ToInt32(ViewState["ReferenceID"]), false, false, false, true);
                if (cmbAddresstemplate.SelectedValue != "" && cmbAddresstemplate.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    btnSaveAddressDetail.Attributes.Add("onclick", "Open_CommonAddressDetailWindow(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry) + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Address) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry) + "," + Convert.ToInt32(cmbAddresstemplate.SelectedValue) + "," + Convert.ToInt32(ViewState["CustomerInquiryID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["CustomerInquiryID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]) + "," + 1 + "," + cmbCustomerType.SelectedValue + ",'" + (cmbAddresstemplate.Items[cmbAddresstemplate.SelectedIndex].FindControl("lblCode") as Label).Text.Trim() + "','" + (cmbAddresstemplate.Items[cmbAddresstemplate.SelectedIndex].FindControl("lblDescription") as Label).Text.Trim() + "')");
                    // btnBillingAddressDetail.Attributes.Add("onclick", "Open_CommonAddressDetailWindow(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder) + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Address) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder) + "," + Convert.ToInt32(cmbBillingAddress.SelectedValue) + "," + Convert.ToInt32(ViewState["SaleOrderID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["SaleOrderID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]) + "," + 1 + "," + cmbCustomerType.SelectedValue + ",'" + (cmbBillingAddress.Items[cmbBillingAddress.SelectedIndex].FindControl("lblCode") as Label).Text.Trim() + "','" + (cmbBillingAddress.Items[cmbBillingAddress.SelectedIndex].FindControl("lblDescription") as Label).Text.Trim() + "')");

                    btnSaveAddressDetail.Enabled = true;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomername);
                }
                else
                {
                    btnSaveAddressDetail.Enabled = false;
                    btnSaveAddressDetail.Attributes.Remove("onclick");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomername);
                }

                if (cmbContacttemplate.SelectedValue != "" && cmbContacttemplate.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    btnSaveContactDetail.Attributes.Add("onclick", "Open_CommonAddressDetailWindow(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry) + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Contact) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry) + "," + Convert.ToInt32(cmbContacttemplate.SelectedValue) + "," + Convert.ToInt32(ViewState["CustomerInquiryID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["CustomerInquiryID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]) + "," + 1 + "," + cmbCustomerType.SelectedValue + ",'" + (cmbContacttemplate.Items[cmbContacttemplate.SelectedIndex].FindControl("lblCode") as Label).Text.Trim() + "','" + (cmbContacttemplate.Items[cmbContacttemplate.SelectedIndex].FindControl("lblDescription") as Label).Text.Trim() + "')");

                    btnSaveContactDetail.Enabled = true;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomername);
                }
                else
                {
                    btnSaveContactDetail.Enabled = false;
                    btnSaveContactDetail.Attributes.Remove("onclick");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomername);
                }
            }
            else if (Convert.ToByte(cmbCustomerType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular))
            {
                lblCustomerCode.Font.Bold = true;

                txtCustomerCode.ReadOnly = false;
                txtCustBranchCode.ReadOnly = false;
                imgbtnCustomer.Enabled = true;
                imgbtnCustBranchCode.Enabled = true;

                txtCustomername.Text = "";
                txtCustomername.ReadOnly = true;
                imgbtnCustomerName.Enabled = false;
                lblCustomername.Font.Bold = false;

                rqfvCustomerCode.Enabled = true;
                rqfvCustomername.Enabled = false;
                cmbContacttemplate.Enabled = false;
                cmbAddresstemplate.Enabled = false;
                cmbContacttemplate.Items.Clear();
                cmbAddresstemplate.Items.Clear();
                btnSaveAddressDetail.Enabled = false;
                btnSaveContactDetail.Enabled = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);

            }
            else
            {

                hdfCustomerID.Value = "";
                hdfCustBranchID.Value = "";
                txtCustomerCode.Text = "";
                txtCustomerDescription.Text = "";
                txtCustBranchCode.Text = "";
                txtCustBranchDescription.Text = "";
                txtCustomerCode.ReadOnly = true;
                txtCustBranchCode.ReadOnly = true;
                imgbtnCustomer.Enabled = false;
                imgbtnCustBranchCode.Enabled = false;
                lblCustomerCode.Font.Bold = false;

                txtCustomername.Text = "";
                txtCustomername.ReadOnly = true;
                imgbtnCustomerName.Enabled = false;
                lblCustomername.Font.Bold = false;
                rqfvCustomerCode.Enabled = false;
                rqfvCustomername.Enabled = false;
                cmbAddresstemplate.Items.Clear();
                cmbContacttemplate.Items.Clear();
                cmbContacttemplate.Enabled = false;
                cmbAddresstemplate.Enabled = false;
                btnSaveAddressDetail.Enabled = false;
                btnSaveContactDetail.Enabled = false;
            }
        }

        protected void cmbCustomerType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Convert.ToByte(cmbCustomerType.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time && (grdItemInformation.Items.Count > 0 || grdItemInformation.MasterTableView.IsItemInserted == true))
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_CustomerType"] = true;
                return;
            }
            else
            {
                ViewState["CustomerType"] = cmbCustomerType.SelectedValue;
                SetCustomerControl();
                btnLanguage.Attributes.Remove("onclick");
                Set_Focus_To_Next_Control(cmbCustomerType);
            }
        }

        protected void cmbAddresstemplate_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbAddresstemplate.SelectedValue != "" && cmbAddresstemplate.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                btnSaveAddressDetail.Attributes.Add("onclick", "Open_CommonAddressDetailWindow(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry) + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Address) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info) + "," + Convert.ToInt32(cmbAddresstemplate.SelectedValue) + "," + Convert.ToInt32(ViewState["CustomerInquiryID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["CustomerInquiryID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]) + "," + 1 + "," + cmbCustomerType.SelectedValue + ",'" + (cmbAddresstemplate.Items[cmbAddresstemplate.SelectedIndex].FindControl("lblCode") as Label).Text.Trim() + "','" + (cmbAddresstemplate.Items[cmbAddresstemplate.SelectedIndex].FindControl("lblDescription") as Label).Text.Trim() + "'," + rdwinOpen.ID + ")");
                btnSaveAddressDetail.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSaveAddressDetail);
            }
            else
            {
                btnSaveAddressDetail.Enabled = false;
                btnSaveAddressDetail.Attributes.Remove("onclick");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbAddresstemplate);
            }
        }

        protected void imgbtnOrganizationUnit_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
        }

        protected void imgbtnCustomer_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerCode_TextChanged(sender, e);
        }

        protected void imgbtnCustomerName_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomername_TextChanged(sender, e);
        }

        protected void imgbtnSalesperson_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSalespersoncode_TextChanged(sender, e);
        }

        protected void imgbtnSOcode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSalesOrganizationCode_TextChanged(sender, e);
        }

        protected void imgbtnCustBranchCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustBranchCode_TextChanged(sender, e);
        }

        protected void imgbtnIq_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtInquiryno_TextChanged(sender, e);
        }

        protected void txtInquiryno_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (Convert.ToBoolean(ViewState["ImageButtonClicked"]) == true)
            {
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry, txtInquiryno.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtInquiryno.ID, out My_DataRow, objLogin_Information.LoginOrganizationUnitID, 0, objLogin_Information.LoginReferenceID, 0, 0, txtInquiryno.Text.Trim(), BL_Common.Common.Enum_SituationID.One);
                ViewState["ImageButtonClicked"] = false;
                if (My_DataRow["Transactionnumber"].ToString() != "")
                {
                    txtInquiryno.Text = My_DataRow["Transactionnumber"].ToString();
                    ViewState["Search_From_TextChange"] = true;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInquiryno);
                    btnSearch_Click(sender, e);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInquiryno);
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInquiryno);
            }
        }

        protected void txtCustomerCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow;
            if (hdfOrganizationUnitID.Value != "")
            {
                if (((sender as Control).ID != btnrdwinClose.ID) && ((hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value) != BL_Common.Common.Const_Zero_Value_In_String_DataType) && grdItemInformation.Items.Count > 0 || grdItemInformation.MasterTableView.IsItemInserted == true)
                {
                    BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                    ViewState["ConfirmationPostBack_Customer"] = true;
                    return;
                }
                else
                {
                    //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, txtCustomerCode.Text.Trim(), 0, 0, 0, 0, false, true, BL_Common.Common.Enum_SituationID.None);
                    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, txtCustomerCode.Text.Trim(), false, false, true, 0, 0, (byte)BL_Common.Common.Enum_Auto_sd_natureofbusiness.Trader_Sale);
                    hdfCustomerID.Value = My_DataRow["ID"].ToString();
                    txtCustomerCode.Text = My_DataRow["Code"].ToString();
                    txtCustomerDescription.Text = My_DataRow["Description"].ToString();
                    hdfCustBranchID.Value = My_DataRow["BranchID"].ToString();
                    txtCustBranchCode.Text = My_DataRow["BranchCode"].ToString();
                    txtCustBranchDescription.Text = My_DataRow["Branch"].ToString();
                    cmbCurrency.SelectedValue = My_DataRow["CurrencyID"].ToString();
                    txtContactperson.Text = My_DataRow["ContactPerson"].ToString();
                    ViewState["ImageButtonClicked"] = false;

                    ViewState["PreviousCustomerCode"] = txtCustomerCode.Text;
                }
            }
            else
            {
                ajxmngr.Alert((ViewState["SD_TCustomerInquiry_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                
            }
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
            if (cmbCurrency.SelectedValue != null)
            {
                cmbCurrency.Enabled = false;
            }
            else
            {
                cmbCurrency.Enabled = true;
            }
        }

        protected void txtCustomername_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, txtCustomername.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomername.ID, out My_DataRow, objLogin_Information.LoginCompanyID, 0, 0, txtCustomername.Text.Trim(), 0, 0, 0, 0, true, true, BL_Common.Common.Enum_SituationID.Two);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtCustomername.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomername.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, txtCustomerCode.Text.Trim(), false, false, true, 0, 0, (byte)BL_Common.Common.Enum_Auto_sd_natureofbusiness.Trader_Sale);
            txtCustomername.Text = My_DataRow["Description"].ToString();
            Set_Focus_To_Next_Control(txtCustomername);
            ViewState["CustomerName"] = txtCustomername.Text.ToString();
            ViewState["ImageButtonClicked"] = false;

            Set_Focus_To_Next_Control(txtCustomername);
        }

        #region Numbering_Type_Defined

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Numbering_Type_Defined()
        {
            if (cmbNumberingType.Items.Count == BL_Common.Common.Const_Numberingsystem_ItemCount)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumberingSystemNotExists]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            else
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
        }

        #endregion

        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {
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
                DataRow My_DataRow;
                //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow);
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtOrganizationUnitCode.Text.Trim());
                hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
                txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
                txtOrganizationUnit.Text = My_DataRow["Description"].ToString();
                hdfOUCalendarStartingDate.Value = My_DataRow["OUCalendarStartingDate"].ToString();

                ViewState["OrganizationUnitCode"] = txtOrganizationUnitCode.Text;

                if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                {
                    if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Sales_Organization_User))
                    {

                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, true, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, txtSalesOrganizationCode.Text.Trim(), false, true, txtSalesOrganizationCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, "", false, true, BL_Common.Common.Enum_SituationID.None);
                        hdfSoID.Value = My_DataRow["ID"].ToString();
                        txtSalesOrganizationCode.Text = My_DataRow["Code"].ToString();
                        txtSODesc.Text = My_DataRow["Description"].ToString();
                    }
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        Set_Numbering_System_ViewState();
                    }
                    else
                    {
                        cmbNumberingType.Items.Clear();
                        txtNumberingDescription.Text = "";
                        ViewState["AutomaticNumberingSystem"] = false;
                        lblInquiryno.Font.Bold = true;
                        lblInquiryno.Font.Italic = true;
                        rqfvRFQNo.Enabled = true;
                    }
                }
                else
                {
                    cmbNumberingType.Items.Clear();
                    txtNumberingDescription.Text = "";
                    ViewState["AutomaticNumberingSystem"] = false;
                    lblInquiryno.Font.Bold = true;
                    lblInquiryno.Font.Italic = true;
                    rqfvRFQNo.Enabled = true;
                    if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Sales_Organization_User))
                    {
                        hdfSoID.Value = "";
                        txtSalesOrganizationCode.Text = "";
                        txtSODesc.Text = "";
                    }

                }

                if (Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value) != 0)
                {
                    hdfCustomerID.Value = "";
                    txtCustomerCode.Text = "";
                    txtCustomerDescription.Text = "";

                    cmbCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
                    hdfCustBranchID.Value = "";
                    txtCustBranchCode.Text = "";
                    txtCustBranchDescription.Text = "";

                    BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtCustomerCode.ID, (sender as Control).ID, true);
                }

                ViewState["ImageButtonClicked"] = false;
                ViewState["ConfirmationPostBack_OU"] = false;
                Set_Focus_To_Next_Control(txtOrganizationUnitCode);
            }
        }

        protected void txtCustBranchCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info, txtCustBranchCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustBranchCode.ID, out My_DataRow, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), 0, txtCustBranchCode.Text.Trim(), objLogin_Information.NullDate, BL_Common.Common.Enum_SituationID.None);
            hdfCustBranchID.Value = My_DataRow["ID"].ToString();
            txtCustBranchCode.Text = My_DataRow["Code"].ToString();
            txtCustBranchDescription.Text = My_DataRow["Description"].ToString();

            if (Convert.ToInt32(hdfCustBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustBranchID.Value) != 0)
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, true, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info, txtCustBranchCode.Text.Trim(), false, true, txtCustBranchCode.ID, out My_DataRow, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(hdfCustBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustBranchID.Value), txtCustBranchCode.Text.Trim(), objLogin_Information.NullDate, BL_Common.Common.Enum_SituationID.Two);
                if (My_DataRow["CurrencyID"].ToString() != "" && My_DataRow["CurrencyID"].ToString() != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    cmbCurrency.SelectedValue = My_DataRow["CurrencyID"].ToString();
                    BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, cmbCurrency.ID, (sender as Control).ID, true);
                }

                if (My_DataRow["ContactPerson"].ToString() != "")
                {
                    txtContactperson.Text = My_DataRow["ContactPerson"].ToString();
                    BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtContactperson.ID, (sender as Control).ID, true);
                }
            }
            ViewState["ImageButtonClicked"] = false;
            Set_Focus_To_Next_Control(sender as Control);
        }

        protected void txtSalesOrganizationCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (hdfOrganizationUnitID.Value != "")
            {
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, txtSalesOrganizationCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSalesOrganizationCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfSoID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSoID.Value), txtSalesOrganizationCode.Text.Trim(), false, false, BL_Common.Common.Enum_SituationID.None);

                hdfSoID.Value = My_DataRow["ID"].ToString();
                txtSalesOrganizationCode.Text = My_DataRow["Code"].ToString();
                txtSODesc.Text = My_DataRow["Description"].ToString();
                ViewState["ImageButtonClicked"] = false;
            }
            else
            {
                ajxmngr.Alert((ViewState["SD_TCustomerInquiry_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
            Set_Focus_To_Next_Control(sender as Control);
        }

        protected void cmbContacttemplate_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbContacttemplate.SelectedValue != "" && cmbContacttemplate.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                btnSaveContactDetail.Attributes.Add("onclick", "Open_CommonAddressDetailWindow(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry) + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Contact) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info) + "," + Convert.ToInt32(cmbContacttemplate.SelectedValue) + "," + Convert.ToInt32(ViewState["CustomerInquiryID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["CustomerInquiryID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]) + "," + 1 + "," + cmbCustomerType.SelectedValue + ",'" + (cmbContacttemplate.Items[cmbContacttemplate.SelectedIndex].FindControl("lblCode") as Label).Text.Trim() + "','" + (cmbContacttemplate.Items[cmbContacttemplate.SelectedIndex].FindControl("lblDescription") as Label).Text.Trim() + "'," + rdwinOpen.ID + ")");
                btnSaveContactDetail.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSaveContactDetail);
            }
            else
            {
                btnSaveContactDetail.Enabled = false;
                btnSaveContactDetail.Attributes.Remove("onclick");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbContacttemplate);
            }
        }

        #region Search_For_NumberingSystem
        protected void Search_For_NumberingSystem()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
            if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                txtNumberingDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                Set_Numbering_System_ViewState();
            }
            else
            {
                cmbNumberingType.Items.Clear();
                txtNumberingDescription.Text = "";
                ViewState["AutomaticNumberingSystem"] = false;
                Set_Focus_To_Next_Control(txtOrganizationUnitCode);
            }

        }
        #endregion

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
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
                        if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry), (ViewState["SD_TCustomerInquiry_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                        {
                            Set_Operation_Button();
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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry);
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
                                txtInquiryno.Text = ViewState["CustomerInquiryNo"].ToString();
                                ViewState["Search_From_TextChange"] = true;
                                btnSearch_Click(sender, e);
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["CustomerInquiryNo"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["CustomerInquiryNo"];
                                }
                            }
                            else
                            {
                                Clear_Page_Control(true);
                                Set_Operation_Button();
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["CustomerInquiryNo"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["CustomerInquiryNo"];
                                }
                            }
                            ViewState["CustomerInquiryNo"] = "";
                            ViewState["ConfirmationPostBack_Save"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_CustomerType"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbCustomerType.ID.ToString(), false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdItemInformation.ID.ToString(), false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                ViewState["CustomerType"] = cmbCustomerType.SelectedValue;
                                
                                for (int i = 0; i < (Session["SD_TCustomerInquirydetail_Dataset"] as DataSet).Tables[pconstDataSet_Table_SD_TCustomerInquirydetail].Rows.Count; i++)
                                {
                                    (Session["SD_TCustomerInquirydetail_Dataset"] as DataSet).Tables[pconstDataSet_Table_SD_TCustomerInquirydetail].Rows[i]["CustomerBranchID"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                                    (Session["SD_TCustomerInquirydetail_Dataset"] as DataSet).Tables[pconstDataSet_Table_SD_TCustomerInquirydetail].Rows[i]["CustomerBranchCode"] = "";
                                    (Session["SD_TCustomerInquirydetail_Dataset"] as DataSet).Tables[pconstDataSet_Table_SD_TCustomerInquirydetail].Rows[i]["CustomerBranch"] = "";
                                }
                                grdItemInformation.Rebind();
                            }
                            else
                            {
                                cmbCustomerType.SelectedValue = ViewState["CustomerType"].ToString();
                            }
                            SetCustomerControl();
                            
                            Set_Focus_To_Next_Control(cmbCustomerType);
                            ViewState["ConfirmationPostBack_CustomerType"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Customer"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtCustomerCode.ID, false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdItemInformation.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                txtCustomerCode_TextChanged(sender, e);
                                for (int i = 0; i < (Session["SD_TCustomerInquirydetail_Dataset"] as DataSet).Tables[pconstDataSet_Table_SD_TCustomerInquirydetail].Rows.Count; i++)
                                {
                                    (Session["SD_TCustomerInquirydetail_Dataset"] as DataSet).Tables[pconstDataSet_Table_SD_TCustomerInquirydetail].Rows[i]["CustomerBranchID"] = (hdfCustBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustBranchID.Value);
                                    (Session["SD_TCustomerInquirydetail_Dataset"] as DataSet).Tables[pconstDataSet_Table_SD_TCustomerInquirydetail].Rows[i]["CustomerBranchCode"] = txtCustBranchCode.Text;
                                    (Session["SD_TCustomerInquirydetail_Dataset"] as DataSet).Tables[pconstDataSet_Table_SD_TCustomerInquirydetail].Rows[i]["CustomerBranch"] = txtCustBranchDescription.Text;
                                }
                                grdItemInformation.Rebind();
                            }
                            else
                            {
                                txtCustomerCode.Text = ViewState["PreviousCustomerCode"].ToString();
                            }
                            Set_Focus_To_Next_Control(txtCustomerCode);
                            ViewState["ConfirmationPostBack_Customer"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_OU"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtOrganizationUnitCode.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                Set_Grid_Value_From_DataSet(0, 0, false);
                                txtOrganizationUnitCode_TextChanged(sender, e);
                            }
                            else
                            {
                                txtOrganizationUnitCode.Text = ViewState["OrganizationUnitCode"].ToString();
                            }
                            Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                            ViewState["ConfirmationPostBack_OU"] = false;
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
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry:
                                    {
                                        if (varSearchComponent[2].ToString() == txtInquiryno.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfInquiryID);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(txtInquiryno);
                                            varControlArrayList.Add(dtpInquirydate);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                            if (hdfInquiryID.Value != "")
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                btnSearch_Click(sender, e);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInquiryno);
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

                                            //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            ViewState["OrganizationUnitCode"] = txtOrganizationUnitCode.Text;

                                            DataRow My_DataRow;
                                            if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                                            {
                                                if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Sales_Organization_User))
                                                {
                                                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, true, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, txtSalesOrganizationCode.Text.Trim(), false, true, txtSalesOrganizationCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, "", false, true, BL_Common.Common.Enum_SituationID.None);
                                                    hdfSoID.Value = My_DataRow["ID"].ToString();
                                                    txtSalesOrganizationCode.Text = My_DataRow["Code"].ToString();
                                                    txtSODesc.Text = My_DataRow["Description"].ToString();
                                                }
                                                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                                                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                {
                                                    Set_Numbering_System_ViewState();
                                                }
                                                else
                                                {
                                                    cmbNumberingType.Items.Clear();
                                                    txtNumberingDescription.Text = "";
                                                    ViewState["AutomaticNumberingSystem"] = false;
                                                    lblInquiryno.Font.Bold = true;
                                                    lblInquiryno.Font.Italic = true;
                                                    rqfvRFQNo.Enabled = true;
                                                }
                                            }
                                            else
                                            {
                                                cmbNumberingType.Items.Clear();
                                                txtNumberingDescription.Text = "";
                                                ViewState["AutomaticNumberingSystem"] = false;
                                                lblInquiryno.Font.Bold = true;
                                                lblInquiryno.Font.Italic = true;
                                                rqfvRFQNo.Enabled = true;
                                                if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Sales_Organization_User))
                                                {
                                                    hdfSoID.Value = "";
                                                    txtSalesOrganizationCode.Text = "";
                                                    txtSODesc.Text = "";
                                                }

                                            }

                                            if (Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value) != 0)
                                            {
                                                hdfCustomerID.Value = "";
                                                txtCustomerCode.Text = "";
                                                txtCustomerDescription.Text = "";

                                                cmbCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
                                                hdfCustBranchID.Value = "";
                                                txtCustBranchCode.Text = "";
                                                txtCustBranchDescription.Text = "";

                                                BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtCustomerCode.ID, (sender as Control).ID, true);
                                            }
                                            Set_Focus_To_Next_Control(txtOrganizationUnitCode);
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

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            Set_Focus_To_Next_Control(txtSalesOrganizationCode);
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCustomerCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCustomerID);
                                            varControlArrayList.Add(txtCustomerCode);
                                            varControlArrayList.Add(txtCustomerDescription);
                                            varControlArrayList.Add(hdfCustBranchID);
                                            varControlArrayList.Add(txtCustBranchCode);
                                            varControlArrayList.Add(txtCustBranchDescription);
                                            varControlArrayList.Add(cmbCurrency);
                                            varControlArrayList.Add(txtContactperson);

                                       //     BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_6, varSearchComponent.Length);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_16, varSearchComponent.Length);
                                        
                                            ViewState["PreviousCustomerCode"] = txtCustomerCode.Text;
                                            Set_Focus_To_Next_Control(txtCustomerCode);
                                            if (cmbCurrency.SelectedValue != null)
                                            {
                                                cmbCurrency.Enabled = false;
                                            }
                                            else
                                            {
                                                cmbCurrency.Enabled = true;
                                            }
                                        }

                                        if (varSearchComponent[2].ToString() == txtCustomername.ID.ToString())
                                        {
                                            varControlArrayList.Add(txtCustomername);
                                            //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                            Set_Focus_To_Next_Control(txtCustomername);
                                        }
                                    }
                                    break;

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
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox);

                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ClassManagementID].Controls[0] as RadNumericTextBox);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    hdfSearchComponent.Value = "";
                                                    ///int varModuleDetailID, varReferenceID;
                                                    LinkButton lnkbtnAttribute = new LinkButton();

                                                    BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, (e1.Item as GridEditableItem), Convert.ToBoolean(((e1.Item as GridEditableItem)[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked), pconst_grdItemInformation_EnquiredUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);

                                                    if ((((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text) != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_EnquiredUnits].Controls[0] as TextBox));
                                                        BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session,grdItemInformation, ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemCode].UniqueName].Controls[0] as TextBox).Text, ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).Text);
            
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox));
                                                    }
                                                }
                                                Session["grdItemInformation_Row"] = null;
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info:
                                    {
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdItemInformation.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdItemInformation_CustomerBranchCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_CustomerBranchID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_CustomerBranchCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_CustomerBranch].Controls[0] as TextBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.Two);
                                                    hdfSearchComponent.Value = "";
                                                    if ((((e1.Item as GridEditableItem)[pconst_grdItemInformation_CustomerBranchID].Controls[0] as RadNumericTextBox).Text) != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_CustomerBranchCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_CustomerBranch].Controls[0] as TextBox));
                                                        }
                                                    }

                                                }
                                                Session["grdItemInformation_Row"] = null;
                                            }
                                        }
                                        if (varSearchComponent[2].ToString() == txtCustBranchCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCustBranchID);
                                            varControlArrayList.Add(txtCustBranchCode);
                                            varControlArrayList.Add(txtCustBranchDescription);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                            if (Convert.ToInt32(hdfCustBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustBranchID.Value) != 0)
                                            {
                                                DataRow My_DataRow;
                                                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, true, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info, txtCustBranchCode.Text.Trim(), false, true, txtCustBranchCode.ID, out My_DataRow, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(hdfCustBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustBranchID.Value), txtCustBranchCode.Text.Trim(), objLogin_Information.NullDate, BL_Common.Common.Enum_SituationID.Two);
                                                if (My_DataRow["CurrencyID"].ToString() != "" && My_DataRow["CurrencyID"].ToString() != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                                {
                                                    cmbCurrency.SelectedValue = My_DataRow["CurrencyID"].ToString();
                                                    BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, cmbCurrency.ID, (sender as Control).ID, true);
                                                }

                                                if (My_DataRow["ContactPerson"].ToString() != "")
                                                {
                                                    txtContactperson.Text = My_DataRow["ContactPerson"].ToString();
                                                    BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtContactperson.ID, (sender as Control).ID, true);
                                                }
                                            }

                                            Set_Focus_To_Next_Control(txtCustBranchCode);
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                    {
                                        if (varSearchComponent[2].ToString() == txtSalespersoncode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfSalespersonID);
                                            varControlArrayList.Add(txtSalespersoncode);
                                            varControlArrayList.Add(txtSalesperson);
                                            //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfSalespersonID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInquiryno);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalespersoncode);
                                            }
                                        }
                                    }
                                    break;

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

                                                if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_EnquiredUnits].Controls[0] as TextBox));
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

                                                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, (e1.Item as GridEditableItem), Convert.ToBoolean(((e1.Item as GridEditableItem)[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked), pconst_grdItemInformation_EnquiredUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
                                            }

                                            Session["AccountDefinationInformationCommon"] = null;
                                        }

                                    }
                                    break;
                            }
                            Session[BL_Common.Common.Const_Search_Component_Session] = null;
                            hdfSoftwareSubComponentID.Value = "";
                            hdfSearchComponent.Value = "";
                        }
                        break;

                    }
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

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];

                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        if (varGridSearchComponent[3] == HttpUtility.UrlEncode(pconst_grdItemInformation_CustomerBranchCode.ToString()))
                        {
                            txtCustBranchCodeItem_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_CustomerBranchCode].Controls[0] as TextBox), e);
                        }
                    }
                    else
                    {
                        if (varGridSearchComponent[3] == HttpUtility.UrlEncode(pconst_grdItemInformation_CustomerBranch.ToString()))
                        {
                            txtCustBranchCodeItem_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_CustomerBranch].Controls[0] as TextBox), e);
                        }
                    }
                }

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        if (varGridSearchComponent[3] == HttpUtility.UrlEncode(pconst_grdItemInformation_UOMCode.ToString()))
                        {
                            txtUOM_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox), e);
                        }
                    }
                    else
                    {
                        if (varGridSearchComponent[3] == HttpUtility.UrlEncode(pconst_grdItemInformation_UOM.ToString()))
                        {
                            txtUOM_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox), e);
                        }
                    }
                }
            }
        }
        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        //>>

        //protected void calInquirydate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceInquirydate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, calInquirydate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(txtInquirydate);
        //}

        //protected void calEntryDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceEntryDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, calEntryDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(txtEntryDate);
        //}

        //protected void calCustomerRFQDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceCustomerRFQDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, calCustomerRFQDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(txtCustomerRFQDate);
        //}

        //protected void calRFQValidTill_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceRFQValidTill.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, calRFQValidTill.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(txtRFQValidTill);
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


        //protected void calRequiredDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    GridEditableItem itm = (sender as Calendar).NamingContainer as GridEditableItem;
        //    PopupControlExtender pceRequiredDate = (PopupControlExtender)(sender as Calendar).Parent.FindControl("pceRequiredDate");
        //    pceRequiredDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, (sender as Calendar).SelectedDate.ToShortDateString()));

        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (itm[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_CustomerBranchCode].UniqueName].Controls[0] as TextBox));

        //}
        //protected void txtRequiredDate_TextChanged(object sender, EventArgs e)
        //{
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    try
        //    {
        //        GridEditableItem itm = (sender as TextBox).NamingContainer as GridEditableItem;

        //        System.DateTime varSelectedDate;
        //        if (System.DateTime.TryParse(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   false, (sender as TextBox).Text), out varSelectedDate) == false)
        //        {
        //            (sender as TextBox).Text = "";

        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
        //        }
        //        else
        //        {
        //            (sender as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, Convert.ToDateTime(varSelectedDate).ToShortDateString());
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (itm[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_CustomerBranchCode].UniqueName].Controls[0] as TextBox));
        //            (itm[pconst_grdItemInformation_RequiredDate].FindControl("calRequiredDate") as Calendar).SelectedDate = varSelectedDate;
        //            (itm[pconst_grdItemInformation_RequiredDate].FindControl("calRequiredDate") as Calendar).VisibleDate = varSelectedDate;
        //        }
        //    }
        //    catch
        //    {
        //        (sender as TextBox).Text = "";
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
        //        throw;
        //    }
        //}

        //protected void calRequiredDate_VisibleMonthChanged(object sender, MonthChangedEventArgs e)
        //{
        //    Page page = HttpContext.Current.CurrentHandler as Page;

        //    GridEditableItem itm = (sender as Calendar).NamingContainer as GridEditableItem;
        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (itm[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_RequiredDate].UniqueName].FindControl("txtRequiredDate") as TextBox));

        //}

        //private void Set_Calendar_Property(object sender, DateTime varDate)
        //{
        //    if ((sender as TextBox).ID == txtInquirydate.ID)
        //    {
        //        calInquirydate.VisibleDate = varDate;
        //        calInquirydate.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == txtEntryDate.ID)
        //    {
        //        calEntryDate.VisibleDate = varDate;
        //        calEntryDate.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == txtRFQValidTill.ID)
        //    {
        //        calRFQValidTill.VisibleDate = varDate;
        //        calRFQValidTill.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == txtCustomerRFQDate.ID)
        //    {
        //        calCustomerRFQDate.VisibleDate = varDate;
        //        calCustomerRFQDate.SelectedDate = varDate;
        //    }
        //}

    }
}
