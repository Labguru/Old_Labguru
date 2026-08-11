using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Configuration;
using System.Data.SqlClient;
using System.Configuration;
using Telerik.Web.UI;
using Telerik.Web.UI.Grid;
using System.Data;
using System.Collections;
using CrystalDecisions.CrystalReports.Engine;

namespace DentaSoft.SalesDistribution
{
    public partial class pg_sd_TSaleTarget : System.Web.UI.Page
    {
        //*** Replace FI_MChartOfAccount With the your table name
        //*** Replace WS_SalesDistribution With Your Module Name 
        //*** Add Form related Message In Table.

        #region Varibles_Declaration

        const byte pconstDataSet_Table_SalesTarget = 0;

        //*** Changes required if module is different
        WS_MetaCube.WS_SalesDistribution objWS_SalesDistribution;
        WS_DentaSoft.WS_Common objWS_Common;
        WS_DentaSoft.WS_Reports objWS_Report;

        int pvarDataSet_RowCounter;

        const byte pconstDataSet_Table_SD_TSalesTarget_Detail = 0;

        const string pconst_grdSaleTargetDetailInformation_Edit = "Edit";
        const string pconst_grdSaleTargetDetailInformation_Delete = "Delete";
        const string pconst_grdSaleTargetDetailInformation_SalesTargetDetailID = "SalesTargetDetailID";
        const string pconst_grdSaleTargetDetailInformation_ReferenceID = "ReferenceID";
        const string pconst_grdSaleTargetDetailInformation_SalesTargetID = "SalesTargetID";
        const string pconst_grdSaleTargetDetailInformation_CustomerID = "CustomerID";
        const string pconst_grdSaleTargetDetailInformation_CustomerCode = "CustomerCode";
        const string pconst_grdSaleTargetDetailInformation_Customer = "Customer";
        const string pconst_grdSaleTargetDetailInformation_SalesOrganizationID = "SalesOrganizationID";
        const string pconst_grdSaleTargetDetailInformation_SalesOrganizationCode = "SalesOrganizationCode@";
        const string pconst_grdSaleTargetDetailInformation_SalesOrganization = "SalesOrganization";
        const string pconst_grdSaleTargetDetailInformation_SalesPersonEmployeeID = "SalesPersonEmployeeID";
        const string pconst_grdSaleTargetDetailInformation_SalesPersonEmployeeCode = "SalesPersonEmployeeCode@";
        const string pconst_grdSaleTargetDetailInformation_SalesPersonEmployee = "SalesPersonEmployee";
        const string pconst_grdSaleTargetDetailInformation_ItemID = "ItemID";
        const string pconst_grdSaleTargetDetailInformation_ItemCode = "ItemCode";
        const string pconst_grdSaleTargetDetailInformation_Item = "Item";
        const string pconst_grdSaleTargetDetailInformation_UOMID = "UOMID";
        const string pconst_grdSaleTargetDetailInformation_UOMCode = "UOMCode@";
        const string pconst_grdSaleTargetDetailInformation_UOM = "UOM";
        const string pconst_grdSaleTargetDetailInformation_DecimalAllowed = "DecimalAllowed";
        const string pconst_grdSaleTargetDetailInformation_AmendmentNo = "AmendmentNo";
        const string pconst_grdSaleTargetDetailInformation_IsLastAmendment = "IsLastAmendment";
        const string pconst_grdSaleTargetDetailInformation_AmmendTrue = "AmmendTrue";
        const string pconst_grdSaleTargetDetailInformation_TargetQuantity = "TargetQuantity";
        const string pconst_grdSaleTargetDetailInformation_CurrencyID = "CurrencyID#";
        const string pconst_grdSaleTargetDetailInformation_Currency = "Currency";
        const string pconst_grdSaleTargetDetailInformation_TargetRevenue = "TargetRevenue";
        const string pconst_grdSaleTargetDetailInformation_Remark = "Remark";
        const string pconst_grdSaleTargetDetailInformation_Remark1 = "Remark1";
        const string pconst_grdSaleTargetDetailInformation_CreatedBy = "CreatedBy";
        const string pconst_grdSaleTargetDetailInformation_CreationDate = "CreationDate";
        const string pconst_grdSaleTargetDetailInformation_ModifyBy = "ModifyBy";
        const string pconst_grdSaleTargetDetailInformation_ModificationDate = "ModificationDate";

        const int pconst_grdSaleTargetDetailInformation_ColIndex_Edit = 0;
        const int pconst_grdSaleTargetDetailInformation_ColIndex_Delete = 1;
        const int pconst_grdSaleTargetDetailInformation_ColIndex_SalesTargetDetailID = 2;
        const int pconst_grdSaleTargetDetailInformation_ColIndex_ReferenceID = 3;
        const int pconst_grdSaleTargetDetailInformation_ColIndex_SalesTargetID = 4;
        const int pconst_grdSaleTargetDetailInformation_ColIndex_CustomerID = 5;
        const int pconst_grdSaleTargetDetailInformation_ColIndex_CustomerCode = 6;
        const int pconst_grdSaleTargetDetailInformation_ColIndex_Customer = 7;
        const int pconst_grdSaleTargetDetailInformation_ColIndex_SalesOrganizationID = 8;
        const int pconst_grdSaleTargetDetailInformation_ColIndex_SalesOrganizationCode = 9;
        const int pconst_grdSaleTargetDetailInformation_ColIndex_SalesOrganization = 10;
        const int pconst_grdSaleTargetDetailInformation_ColIndex_SalesPersonEmployeeID = 11;
        const int pconst_grdSaleTargetDetailInformation_ColIndex_SalesPersonCode = 12;
        const int pconst_grdSaleTargetDetailInformation_ColIndex_SalesPerson = 13;
        const int pconst_grdSaleTargetDetailInformation_ColIndex_ItemID = 14;
        const int pconst_grdSaleTargetDetailInformation_ColIndex_ItemCode = 15;
        const int pconst_grdSaleTargetDetailInformation_ColIndex_Item = 16;
        const int pconst_grdSaleTargetDetailInformation_ColIndex_UOMID = 17;
        const int pconst_grdSaleTargetDetailInformation_ColIndex_UOMCode = 18;
        const int pconst_grdSaleTargetDetailInformation_ColIndex_UOM = 19;
        const int pconst_grdSaleTargetDetailInformation_ColIndex_DecimalAllowed = 20;
        const int pconst_grdSaleTargetDetailInformation_ColIndex_AmendmentNo = 21;
        const int pconst_grdSaleTargetDetailInformation_ColIndex_IsLastAmendment = 22;
        const int pconst_grdSaleTargetDetailInformation_ColIndex_AmmendTrue = 23;
        const int pconst_grdSaleTargetDetailInformation_ColIndex_TargetQuantity = 24;
        const int pconst_grdSaleTargetDetailInformation_ColIndex_CurrencyID = 25;
        const int pconst_grdSaleTargetDetailInformation_ColIndex_Currency = 26;
        const int pconst_grdSaleTargetDetailInformation_ColIndex_TargetRevenue = 27;
        const int pconst_grdSaleTargetDetailInformation_ColIndex_Remark = 28;
        const int pconst_grdSaleTargetDetailInformation_ColIndex_Remark1 = 29;
        const int pconst_grdSaleTargetDetailInformation_ColIndex_CreatedBy = 30;
        const int pconst_grdSaleTargetDetailInformation_ColIndex_CreationDate = 31;
        const int pconst_grdSaleTargetDetailInformation_ColIndex_ModifyBy = 32;
        const int pconst_grdSaleTargetDetailInformation_ColIndex_ModificationDate = 33;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvYear.ErrorMessage = (ViewState["SD_TSalesTarget_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvPeriod.ErrorMessage = (ViewState["SD_TSalesTarget_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvDocumentno.ErrorMessage = (ViewState["SD_TSalesTarget_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvDocumentdate.ErrorMessage = (ViewState["SD_TSalesTarget_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvEntrydate.ErrorMessage = (ViewState["SD_TSalesTarget_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString();
                rqfvNumberingType.ErrorMessage = (ViewState["SD_TSalesTarget_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                rqfvStatus.ErrorMessage = (ViewState["SD_TSalesTarget_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtYearcode);
                throw ex;
            }
        }

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["SD_TSalesTarget_DataSet"] == null ? null : (Session["SD_TSalesTarget_DataSet"] as DataSet).Tables[pconstDataSet_Table_SalesTarget]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["SD_TSalesTarget_DataSet"] == null ? null : (Session["SD_TSalesTarget_DataSet"] as DataSet).Tables[pconstDataSet_Table_SalesTarget]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton_Top);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtYearcode);
                throw ex;
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                //BL_Common.Form_Common_Method.Set_Operation_Button(ajxmngr, (ViewState["SD_TSalesTarget_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["SD_TSalesTarget_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["SD_TSalesTarget_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["SD_TSalesTarget_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["SD_TSalesTarget_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["SD_TSalesTarget_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton_Top, true);
                Set_Navigate_Button();
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton, (ViewState["SD_TSalesTarget_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton_Top, (ViewState["SD_TSalesTarget_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtYearcode);
                throw ex;
            }
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet(DataSet Sql_MyDataSet, int varRowCounter, bool varIsRecordWise_Max_AmendmentNo)
        {
            try
            {
                pvarDataSet_RowCounter = varRowCounter;

                //*** Screen wise changes
                ViewState["SalesTargetID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_SalesTarget].Rows[pvarDataSet_RowCounter]["SalesTargetID"].ToString();
                ViewState["ReferenceID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_SalesTarget].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();
                cmbStatus.SelectedValue = (Sql_MyDataSet.Tables[pconstDataSet_Table_SalesTarget].Rows[pvarDataSet_RowCounter]["StatusID"]).ToString();
                ViewState["StatusID"] = Convert.ToByte(cmbStatus.SelectedValue);
                cmbNumberingType.SelectedValue = (Sql_MyDataSet.Tables[pconstDataSet_Table_SalesTarget].Rows[pvarDataSet_RowCounter]["NumberingsystemID"]).ToString();
                txtNumberingDescription.Text = (Sql_MyDataSet.Tables[pconstDataSet_Table_SalesTarget].Rows[pvarDataSet_RowCounter]["Numberingsystem"]).ToString();
                cmbNumberingType.Enabled = false;

                if (Convert.ToInt32(cmbNumberingType.SelectedValue) == (int)BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual)
                {
                    lblDocumentno.Font.Bold = true;
                    lblDocumentno.Font.Italic = true;
                    rqfvDocumentno.Enabled = true;
                    ViewState["AutomaticNumberingSystem"] = false;
                }
                else
                {
                    lblDocumentno.Font.Bold = false;
                    lblDocumentno.Font.Italic = false;
                    rqfvDocumentno.Enabled = false;
                    ViewState["AutomaticNumberingSystem"] = true;
                }

                txtDocumentno.Text = (Sql_MyDataSet.Tables[pconstDataSet_Table_SalesTarget].Rows[pvarDataSet_RowCounter]["TransactionNumber"]).ToString();
                dtpDocumentdate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_SalesTarget].Rows[pvarDataSet_RowCounter]["TransactionDate"]);
                //Set_Calendar_Property(dtpDocumentdate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_SalesTarget].Rows[pvarDataSet_RowCounter]["TransactionDate"]));

                txtReferenceentryno.Text = (Sql_MyDataSet.Tables[pconstDataSet_Table_SalesTarget].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"]).ToString();
                dtpEntrydate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_SalesTarget].Rows[pvarDataSet_RowCounter]["EntryDate"]);
                //Set_Calendar_Property(dtpEntrydate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_SalesTarget].Rows[pvarDataSet_RowCounter]["EntryDate"]));

                hdfYearID.Value = (Sql_MyDataSet.Tables[pconstDataSet_Table_SalesTarget].Rows[pvarDataSet_RowCounter]["CalendarID"]).ToString();
                ViewState["Old_YearID"] = (Sql_MyDataSet.Tables[pconstDataSet_Table_SalesTarget].Rows[pvarDataSet_RowCounter]["CalendarID"]).ToString();
                txtYearcode.Text = (Sql_MyDataSet.Tables[pconstDataSet_Table_SalesTarget].Rows[pvarDataSet_RowCounter]["CalendarCode"]).ToString();
                txtYear.Text = (Sql_MyDataSet.Tables[pconstDataSet_Table_SalesTarget].Rows[pvarDataSet_RowCounter]["Calendar"]).ToString();

                hdfPeriodID.Value = (Sql_MyDataSet.Tables[pconstDataSet_Table_SalesTarget].Rows[pvarDataSet_RowCounter]["CalendarDetailID"]).ToString();
                txtPeriodcode.Text = (Sql_MyDataSet.Tables[pconstDataSet_Table_SalesTarget].Rows[pvarDataSet_RowCounter]["CalendarDetailCode"]).ToString();
                txtPeriod.Text = (Sql_MyDataSet.Tables[pconstDataSet_Table_SalesTarget].Rows[pvarDataSet_RowCounter]["CalendarDetail"]).ToString();

                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SalesTarget].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SalesTarget].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SalesTarget].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModificationDate.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SalesTarget].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();

                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["SalesTargetID"]), Convert.ToInt32(ViewState["ReferenceID"]), false, false);

                if (varIsRecordWise_Max_AmendmentNo == true)
                {
                    txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, (pvarDataSet_RowCounter + 1).ToString());
                    lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, Sql_MyDataSet.Tables[pconstDataSet_Table_SalesTarget].Rows.Count.ToString());
                }
                ViewState["Set_Edit_Delete_Column"] = true;
                txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, Sql_MyDataSet.Tables[pconstDataSet_Table_SalesTarget].Rows.Count.ToString());
                txtRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, Sql_MyDataSet.Tables[pconstDataSet_Table_SalesTarget].Rows.Count.ToString());

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesTarget)] = null;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtYearcode);

                //*** Screen wise changes set focus on first control of page.
                //$$$ If code generation setting is automatic.
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtYearcode);
                throw ex;
            }
        }

        #endregion

        #region Set_Numbering_System_ViewState

        private void Set_Numbering_System_ViewState()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //txtNumberingDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
            if (cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
            }
            else if (Convert.ToInt32(cmbNumberingType.SelectedValue) != Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))
            {
                ViewState["AutomaticNumberingSystem"] = true;
                lblDocumentno.Font.Bold = false;
                lblDocumentno.Font.Italic = false;
                rqfvDocumentno.Enabled = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
            }
            else if (Convert.ToInt32(cmbNumberingType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual) && txtDocumentno.Text == "")
            {
                ViewState["AutomaticNumberingSystem"] = false;
                lblDocumentno.Font.Bold = true;
                lblDocumentno.Font.Italic = true;
                rqfvDocumentno.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentno);
            }
            else if (Convert.ToInt32(cmbNumberingType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual) && txtDocumentno.Text != "")
            {
                ViewState["AutomaticNumberingSystem"] = false;
                lblDocumentno.Font.Bold = true;
                lblDocumentno.Font.Italic = true;
                rqfvDocumentno.Enabled = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
            }
            else
            {
                hdfEffectiveFrom.Value = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text;
                hdfEffectiveTo.Value = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text;
                ViewState["AutomaticNumberingSystem"] = true;
                lblDocumentno.Font.Bold = false;
                lblDocumentno.Font.Italic = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
            }
            if (Convert.ToInt32(cmbNumberingType.SelectedValue) != Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual) && cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
            }
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button enum_Operation_Button, object sender)
        {
            int varCustomerID;
            int varSalesOrganizationID;
            int varSalesPersonEmployeeID;
            int varItemID;

            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            DataSet SQL_MyDataSet_Detail_DataSet_Information = new DataSet();

            //SQL_MyDataSet_Detail_Information = (DataSet)Session["SD_TSalesTarget_DataSet"];
            SQL_MyDataSet_Detail_DataSet_Information = (DataSet)Session["SD_TSalesTarget_Detail_DataSet"];

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DateTime varEffectiveFrom;
            DateTime varEffectiveTo;

            try
            {
                objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
                byte varSituationID = 0;
                bool varValid = false;

                if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize ? true : false), false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["SD_TSalesTarget_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                else
                {
                    //DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesTarget)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesTarget)] as DataSet);
                    //if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesTarget), Convert.ToInt32(ViewState["SalesTargetID"]), Convert.ToInt32(ViewState["ReferenceID"]), 0) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    //{
                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnLanguage);
                    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //}
                    //Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesTarget)] = SQL_MyDataSet_MultiLanguage_Information;

                }


                if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdSaleTargetDetailInformation, false) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["SD_TSalesTarget_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TSalesTarget_Detail], pconst_grdSaleTargetDetailInformation_CustomerCode, pconst_grdSaleTargetDetailInformation_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdSaleTargetDetailInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdSaleTargetDetailInformation, (Session["SD_TSalesTarget_Detail_DataSet"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdSaleTargetDetailInformation_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdSaleTargetDetailInformation_ColIndex_CustomerID, pconst_grdSaleTargetDetailInformation_ColIndex_SalesOrganizationID, pconst_grdSaleTargetDetailInformation_ColIndex_SalesPersonEmployeeID, pconst_grdSaleTargetDetailInformation_ColIndex_ItemID) == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdSaleTargetDetailInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                varEffectiveFrom = Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text));
                varEffectiveTo = Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text));

                if (Convert.ToDateTime(dtpDocumentdate.SelectedDate) <= objLogin_Information.LoginFinYearStartingDate || Convert.ToDateTime(dtpDocumentdate.SelectedDate) > objLogin_Information.LoginFinYearEndingDate)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_FinacialYearDateViolation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentdate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Form_Common_Method.TransactionDate_Validation(Session, ajxmngr, lblDocumentdate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(dtpDocumentdate.SelectedDate), objLogin_Information.NullDate, Convert.ToInt32(cmbNumberingType.SelectedValue), varEffectiveFrom, varEffectiveTo) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentdate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Form_Common_Method.EntryDate_Validation_New(Session, ajxmngr, lblEntrydate, lblDocumentdate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime( dtpEntrydate.SelectedDate), objLogin_Information.NullDate, Convert.ToDateTime(dtpDocumentdate.SelectedDate)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntrydate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                int varReturnValue = 0;


                if (
                   (
                       enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Save && (Convert.ToByte(cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.Authorize)
                   )
                   ||
                   (
                       enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize
                   )

                   )
                {



                    int varError_Number = 0;
                    varError_Number = objWS_SalesDistribution.Check_SD_TSalesTarget_SalesCalendar_Combination(objLogin_Information.LoginReferenceID,
                        Convert.ToInt32(hdfYearID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfYearID.Value),
                        Convert.ToInt32(hdfPeriodID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPeriodID.Value),
                        out varValid, out varSituationID);
                    if (varValid == false)
                    {
                        if (varSituationID == 1)
                        {
                            ajxmngr.Alert((ViewState["SD_TSalesTarget_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                        if (varSituationID == 2)
                        {
                            ajxmngr.Alert((ViewState["SD_TSalesTarget_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                    for (int i = 0; i < SQL_MyDataSet_Detail_DataSet_Information.Tables[0].Rows.Count; i++)
                    {
                        objWS_Common = new WS_DentaSoft.WS_Common();

                        varCustomerID = Convert.ToInt32(SQL_MyDataSet_Detail_DataSet_Information.Tables[0].Rows[i][pconst_grdSaleTargetDetailInformation_CustomerID]);
                        varSalesPersonEmployeeID = Convert.ToInt32(SQL_MyDataSet_Detail_DataSet_Information.Tables[0].Rows[i][pconst_grdSaleTargetDetailInformation_SalesPersonEmployeeID]);
                        varSalesOrganizationID = Convert.ToInt32(SQL_MyDataSet_Detail_DataSet_Information.Tables[0].Rows[i][pconst_grdSaleTargetDetailInformation_SalesOrganizationID]);

                        if (Convert.ToBoolean(SQL_MyDataSet_Detail_DataSet_Information.Tables[0].Rows[i][pconst_grdSaleTargetDetailInformation_Delete]) == false)
                        {

                            if (varCustomerID != 0)
                            {
                                varReturnValue = objWS_Common.Saving_Validation_For_Customer(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesTarget, varCustomerID, Convert.ToInt32(objLogin_Information.LoginCompanyID), objLogin_Information.LoginOrganizationUnitID);

                                switch (varReturnValue)
                                {
                                    case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Customer:
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Customer]["Description"].ToString());
                                            BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdSaleTargetDetailInformation, i, pconst_grdSaleTargetDetailInformation_CustomerCode, true);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                    case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Customer_InvalidUser_Rights:
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Customer_InvalidUser_Rights]["Description"].ToString());
                                            BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdSaleTargetDetailInformation, i, pconst_grdSaleTargetDetailInformation_CustomerCode, true);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }

                                }

                            }

                            if (varSalesPersonEmployeeID != 0)
                            {
                                varReturnValue = objWS_Common.Saving_Validation_For_Employee(varSalesPersonEmployeeID, Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToInt32(objLogin_Information.LoginOrganizationUnitID), 0, Convert.ToInt32(varSalesOrganizationID), Convert.ToInt32(varCustomerID), 0, Convert.ToDateTime(dtpDocumentdate.SelectedDate), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));

                                switch (varReturnValue)
                                {
                                    case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_Seperated:
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_Seperated]["Description"].ToString());
                                            BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdSaleTargetDetailInformation, i, pconst_grdSaleTargetDetailInformation_SalesPersonEmployeeCode, true);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                    case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotAssigned:
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotAssigned]["Description"].ToString());
                                            BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdSaleTargetDetailInformation, i, pconst_grdSaleTargetDetailInformation_SalesPersonEmployeeCode, true);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                    case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotSalesman:
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotSalesman]["Description"].ToString());
                                            BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdSaleTargetDetailInformation, i, pconst_grdSaleTargetDetailInformation_SalesPersonEmployeeCode, true);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                    case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Salesman_NotMapped_ToCustomer:
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Salesman_NotMapped_ToCustomer]["Description"].ToString());
                                            BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdSaleTargetDetailInformation, i, pconst_grdSaleTargetDetailInformation_SalesPersonEmployeeCode, true);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                }

                            }

                        }

                    }

                    //varReturnValue = objWS_SalesDistribution.SD_TSalesTargetDetail_SavingValidation(Session["SD_TSalesTarget_Detail_DataSet"] as DataSet);
                    //switch(varReturnValue)
                    //{
                    //     case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Sales_Organization:
                    //    {
                    //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Sales_Organization]["Description"].ToString());
                    //        BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdSaleTargetDetailInformation, 1, pconst_grdSaleTargetDetailInformation_SalesOrganizationCode, true);
                    //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //    }
                    //}


                    int varOutputRowCounter = 0;
                    decimal varMinimumRate = 0;
                    decimal varMaximumRate = 0;
                    varReturnValue = objWS_Common.Saving_Validation(BL_Common.Common.Enum_GridType.EditDelete, BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesTarget, (Session["SD_TSalesTarget_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TSalesTarget_Detail], true, Convert.ToDateTime(dtpDocumentdate.SelectedDate), 0, Convert.ToInt32(ViewState["ReferenceID"]), 0, Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToInt32(objLogin_Information.LoginOrganizationUnitID), 0, 0, 0, 0, 0, 0, 0, 0, 0, false, out varOutputRowCounter, out varMaximumRate, out varMinimumRate);
                    switch (varReturnValue)
                    {
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Item:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Item]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdSaleTargetDetailInformation, varOutputRowCounter, pconst_grdSaleTargetDetailInformation_ItemCode, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_UserRights_For_Item:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_UserRights_For_Item]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdSaleTargetDetailInformation, varOutputRowCounter, pconst_grdSaleTargetDetailInformation_ItemCode, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_OrgUnit:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_OrgUnit]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdSaleTargetDetailInformation, varOutputRowCounter, pconst_grdSaleTargetDetailInformation_ItemCode, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Unit_Of_Measure:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Unit_Of_Measure]["Description"].ToString());
                                if (objLogin_Information.MultiLanguageSupported == true)
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdSaleTargetDetailInformation, varOutputRowCounter, pconst_grdSaleTargetDetailInformation_UOMCode, true);
                                }
                                else
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdSaleTargetDetailInformation, varOutputRowCounter, pconst_grdSaleTargetDetailInformation_UOMCode, true);
                                }
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }

                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UOM_NotConvertible:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UOM_NotConvertible]["Description"].ToString());
                                if (objLogin_Information.MultiLanguageSupported == true)
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdSaleTargetDetailInformation, varOutputRowCounter, pconst_grdSaleTargetDetailInformation_UOMCode, true);
                                }
                                else
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdSaleTargetDetailInformation, varOutputRowCounter, pconst_grdSaleTargetDetailInformation_UOMCode, true);
                                }
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Sales_Organization:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UOM_NotConvertible]["Description"].ToString());
                                if (objLogin_Information.MultiLanguageSupported == true)
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdSaleTargetDetailInformation, varOutputRowCounter, pconst_grdSaleTargetDetailInformation_SalesOrganizationCode, true);
                                }
                                else
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdSaleTargetDetailInformation, varOutputRowCounter, pconst_grdSaleTargetDetailInformation_SalesOrganizationCode, true);
                                }
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                            }
                    }


                }


                for (int i = 0; i < SQL_MyDataSet_Detail_DataSet_Information.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_DataSet_Information.Tables[0].Rows[i][pconst_grdSaleTargetDetailInformation_Delete]) == false)
                    {
                        varCustomerID = Convert.ToInt32(SQL_MyDataSet_Detail_DataSet_Information.Tables[0].Rows[i][pconst_grdSaleTargetDetailInformation_CustomerID]);
                        varSalesPersonEmployeeID = Convert.ToInt32(SQL_MyDataSet_Detail_DataSet_Information.Tables[0].Rows[i][pconst_grdSaleTargetDetailInformation_SalesPersonEmployeeID]);
                        varSalesOrganizationID = Convert.ToInt32(SQL_MyDataSet_Detail_DataSet_Information.Tables[0].Rows[i][pconst_grdSaleTargetDetailInformation_SalesOrganizationID]);
                        varItemID = Convert.ToInt32(SQL_MyDataSet_Detail_DataSet_Information.Tables[0].Rows[i][pconst_grdSaleTargetDetailInformation_ItemID]);
                        if (Convert.ToBoolean(SQL_MyDataSet_Detail_DataSet_Information.Tables[0].Rows[i][pconst_grdSaleTargetDetailInformation_Delete]) == false)
                        {


                            if (Check_For_TargetQuantity(varCustomerID, varSalesOrganizationID, varSalesPersonEmployeeID, varItemID, i) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                            {
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }



                        }

                        if ((SQL_MyDataSet_Detail_DataSet_Information.Tables[0].Rows[i]["CustomerID"].ToString() == "" || Convert.ToInt32(SQL_MyDataSet_Detail_DataSet_Information.Tables[0].Rows[i]["CustomerID"]) == Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType))
                            && (SQL_MyDataSet_Detail_DataSet_Information.Tables[0].Rows[i]["SalesOrganizationID"].ToString() == "" || Convert.ToInt32(SQL_MyDataSet_Detail_DataSet_Information.Tables[0].Rows[i]["SalesOrganizationID"]) == Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType))
                            && (SQL_MyDataSet_Detail_DataSet_Information.Tables[0].Rows[i]["SalesPersonEmployeeID"].ToString() == "" || Convert.ToInt32(SQL_MyDataSet_Detail_DataSet_Information.Tables[0].Rows[i]["SalesPersonEmployeeID"]) == Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType))
                            && (SQL_MyDataSet_Detail_DataSet_Information.Tables[0].Rows[i]["ItemID"].ToString() == "" || Convert.ToInt32(SQL_MyDataSet_Detail_DataSet_Information.Tables[0].Rows[i]["ItemID"]) == Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType))
                            )
                        {
                            ajxmngr.Alert((ViewState["SD_TSalesTarget_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                            BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdSaleTargetDetailInformation, i, pconst_grdSaleTargetDetailInformation_CustomerCode, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }


                        if ((SQL_MyDataSet_Detail_DataSet_Information.Tables[0].Rows[i]["TargetQuantity"].ToString() == "" || Convert.ToInt32(SQL_MyDataSet_Detail_DataSet_Information.Tables[0].Rows[i]["TargetQuantity"]) == Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType))
                            && (SQL_MyDataSet_Detail_DataSet_Information.Tables[0].Rows[i]["TargetRevenue"].ToString() == "" || Convert.ToInt32(SQL_MyDataSet_Detail_DataSet_Information.Tables[0].Rows[i]["TargetRevenue"]) == Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType))
                            )
                        {
                            ajxmngr.Alert((ViewState["SD_TSalesTarget_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                            BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdSaleTargetDetailInformation, i, pconst_grdSaleTargetDetailInformation_TargetQuantity, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                        if (Convert.ToInt32(SQL_MyDataSet_Detail_DataSet_Information.Tables[0].Rows[i]["ItemID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_DataSet_Information.Tables[0].Rows[i]["ItemID"])!=0)
                        {
                            if (Convert.ToInt32(SQL_MyDataSet_Detail_DataSet_Information.Tables[0].Rows[i]["UOMID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_DataSet_Information.Tables[0].Rows[i]["UOMID"]) == 0)
                            {
                                ajxmngr.Alert((ViewState["SD_TSalesTarget_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                                if (objLogin_Information.MultiLanguageSupported == true)
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdSaleTargetDetailInformation, i, pconst_grdSaleTargetDetailInformation_UOMCode, true);
                                }
                                else
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdSaleTargetDetailInformation, i, pconst_grdSaleTargetDetailInformation_UOM, true);
                                }
                              return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                    }
                }


                //if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(ajxmngr, Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_MChartOfAccount)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + BL_Common.Common.Enum_SoftwareSubComponent.FI_MChartOfAccount] as DataSet), (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_MChartOfAccount), Convert.ToInt32(ViewState["SalesTargetID"]), 0, 0) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)


                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
        }

        #endregion

        #region Check_For_TargetQuantity
        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Check_For_TargetQuantity(
            int varCustomer, int varSalesOrganization, int varSalesPerson, int varItem,
            int varRowIndex)
        {
            try
            {
                DataSet Sql_MyDataSet;
                Sql_MyDataSet = (Session["SD_TSalesTarget_Detail_DataSet"] as DataSet);
                decimal varTargetQuantity = 0;
                DataRow[] Sql_MyDataRow;

                 varTargetQuantity = Convert.ToDecimal(Sql_MyDataSet.Tables[0].Rows[varRowIndex][pconst_grdSaleTargetDetailInformation_TargetQuantity]);
                //int varCustomerID = Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[varRowIndex][pconst_grdSaleTargetDetailInformation_CustomerID]);
                //int varSalesOrganizationID = Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[varRowIndex][pconst_grdSaleTargetDetailInformation_SalesOrganizationID]);
                //int varSalesPersonEmployeeID = Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[varRowIndex][pconst_grdSaleTargetDetailInformation_SalesPersonEmployeeID]);
                //int varItemID= Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[varRowIndex][pconst_grdSaleTargetDetailInformation_ItemID]);

                if (varCustomer != 0 && varSalesOrganization != 0 && varSalesPerson != 0 && varItem != 0)
                {
                    Sql_MyDataRow = Sql_MyDataSet.Tables[0].Select(pconst_grdSaleTargetDetailInformation_CustomerID + "=" + varCustomer + " and " + pconst_grdSaleTargetDetailInformation_SalesPersonEmployeeID + "=" + varSalesPerson + " and " + pconst_grdSaleTargetDetailInformation_SalesOrganizationID + "=" + varSalesOrganization + "and " + pconst_grdSaleTargetDetailInformation_ItemID + "=" + varItem + " and " + pconst_grdSaleTargetDetailInformation_Delete + " = False");

                    if (Sql_MyDataRow.Length > 0)
                    {
                        if (varTargetQuantity > Convert.ToInt32(Sql_MyDataRow[0][pconst_grdSaleTargetDetailInformation_ColIndex_TargetQuantity]))
                        {
                            BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdSaleTargetDetailInformation, varRowIndex, pconst_grdSaleTargetDetailInformation_TargetQuantity, true);
                            ajxmngr.Alert((ViewState["SD_TSalesTarget_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour]["Description"].ToString());
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }
                if (varCustomer != 0 && varSalesOrganization != 0 && varSalesPerson != 0)
                {

                    Sql_MyDataRow = Sql_MyDataSet.Tables[0].Select(pconst_grdSaleTargetDetailInformation_CustomerID + "=" + varCustomer + " and " + pconst_grdSaleTargetDetailInformation_SalesPersonEmployeeID + "=" + varSalesPerson + " and " + pconst_grdSaleTargetDetailInformation_SalesOrganizationID + "=" + varSalesOrganization + "and " + pconst_grdSaleTargetDetailInformation_ItemID + "= 0 and " + pconst_grdSaleTargetDetailInformation_Delete + " = False");
                    if (Sql_MyDataRow.Length > 0)
                    {
                        if (varTargetQuantity > Convert.ToInt32(Sql_MyDataRow[0][pconst_grdSaleTargetDetailInformation_ColIndex_TargetQuantity]))
                        {
                            BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdSaleTargetDetailInformation, varRowIndex, pconst_grdSaleTargetDetailInformation_TargetQuantity, true);
                            ajxmngr.Alert((ViewState["SD_TSalesTarget_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree]["Description"].ToString());
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }
                if (varCustomer != 0 && varSalesOrganization != 0 && varItem != 0)
                {
                    Sql_MyDataRow = Sql_MyDataSet.Tables[0].Select(pconst_grdSaleTargetDetailInformation_CustomerID + "=" + varCustomer + " and " + pconst_grdSaleTargetDetailInformation_SalesOrganizationID + "=" + varSalesOrganization + " and " + pconst_grdSaleTargetDetailInformation_ItemID + "=" + varItem + "and " + pconst_grdSaleTargetDetailInformation_SalesPersonEmployeeID + "= 0 and " + pconst_grdSaleTargetDetailInformation_Delete + " = False");
                    if (Sql_MyDataRow.Length > 0)
                    {
                        if (varTargetQuantity > Convert.ToInt32(Sql_MyDataRow[0][pconst_grdSaleTargetDetailInformation_ColIndex_TargetQuantity]))
                        {
                            BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdSaleTargetDetailInformation, varRowIndex, pconst_grdSaleTargetDetailInformation_TargetQuantity, true);
                            ajxmngr.Alert((ViewState["SD_TSalesTarget_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString());
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }


                if (varCustomer != 0 && varSalesOrganization != 0)
                {
                    Sql_MyDataRow = Sql_MyDataSet.Tables[0].Select(pconst_grdSaleTargetDetailInformation_CustomerID + "=" + varCustomer + " and " + pconst_grdSaleTargetDetailInformation_SalesOrganizationID + "=" + varSalesOrganization + " and " + pconst_grdSaleTargetDetailInformation_ItemID + "= 0 and " + pconst_grdSaleTargetDetailInformation_SalesPersonEmployeeID + "= 0 and " + pconst_grdSaleTargetDetailInformation_Delete + " = False");

                    if (Sql_MyDataRow.Length > 0)
                    {
                        if (varTargetQuantity > Convert.ToInt32(Sql_MyDataRow[0][pconst_grdSaleTargetDetailInformation_ColIndex_TargetQuantity]))
                        {
                            BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdSaleTargetDetailInformation, varRowIndex, pconst_grdSaleTargetDetailInformation_TargetQuantity, true);
                            ajxmngr.Alert((ViewState["SD_TSalesTarget_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString());
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }
                if (varCustomer != 0 && varSalesPerson != 0 && varItem != 0)
                {
                    Sql_MyDataRow = Sql_MyDataSet.Tables[0].Select(pconst_grdSaleTargetDetailInformation_CustomerID + "=" + varCustomer + " and " + pconst_grdSaleTargetDetailInformation_SalesPersonEmployeeID + "=" + varSalesPerson + " and " + pconst_grdSaleTargetDetailInformation_ItemID + "=" + varItem + "and " + pconst_grdSaleTargetDetailInformation_SalesOrganizationID + "= 0 and " + pconst_grdSaleTargetDetailInformation_Delete + " = False");

                    if (Sql_MyDataRow.Length > 0)
                    {
                        if (varTargetQuantity > Convert.ToInt32(Sql_MyDataRow[0][pconst_grdSaleTargetDetailInformation_ColIndex_TargetQuantity]))
                        {
                            BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdSaleTargetDetailInformation, varRowIndex, pconst_grdSaleTargetDetailInformation_TargetQuantity, true);
                            ajxmngr.Alert((ViewState["SD_TSalesTarget_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo]["Description"].ToString());
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }
                if (varCustomer != 0 && varSalesPerson != 0)
                {
                    Sql_MyDataRow = Sql_MyDataSet.Tables[0].Select(pconst_grdSaleTargetDetailInformation_CustomerID + "=" + varCustomer + " and " + pconst_grdSaleTargetDetailInformation_SalesPersonEmployeeID + "=" + varSalesPerson + " and " + pconst_grdSaleTargetDetailInformation_ItemID + "= 0 and " + pconst_grdSaleTargetDetailInformation_SalesPersonEmployeeID + "= 0 and " + pconst_grdSaleTargetDetailInformation_Delete + " = False");

                    if (Sql_MyDataRow.Length > 0)
                    {
                        if (varTargetQuantity > Convert.ToInt32(Sql_MyDataRow[0][pconst_grdSaleTargetDetailInformation_ColIndex_TargetQuantity]))
                        {
                            BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdSaleTargetDetailInformation, varRowIndex, pconst_grdSaleTargetDetailInformation_TargetQuantity, true);
                            ajxmngr.Alert((ViewState["SD_TSalesTarget_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString());
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }

                if (varCustomer != 0 && varItem != 0)
                {
                    Sql_MyDataRow = Sql_MyDataSet.Tables[0].Select(pconst_grdSaleTargetDetailInformation_CustomerID + "=" + varCustomer + " and " + pconst_grdSaleTargetDetailInformation_SalesPersonEmployeeID + "= 0 and " + pconst_grdSaleTargetDetailInformation_ItemID + "=" + varItem + "and " + pconst_grdSaleTargetDetailInformation_SalesOrganizationID + "= 0 and " + pconst_grdSaleTargetDetailInformation_Delete + " = False");

                    if (Sql_MyDataRow.Length > 0)
                    {
                        if (varTargetQuantity > Convert.ToInt32(Sql_MyDataRow[0][pconst_grdSaleTargetDetailInformation_ColIndex_TargetQuantity]))
                        {
                            BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdSaleTargetDetailInformation, varRowIndex, pconst_grdSaleTargetDetailInformation_TargetQuantity, true);
                            ajxmngr.Alert((ViewState["SD_TSalesTarget_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString());
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }

                if (varCustomer != 0)
                {
                    Sql_MyDataRow = Sql_MyDataSet.Tables[0].Select(pconst_grdSaleTargetDetailInformation_CustomerID + "=" + varCustomer + " and " + pconst_grdSaleTargetDetailInformation_SalesPersonEmployeeID + "= 0 and " + pconst_grdSaleTargetDetailInformation_ItemID + "=0 and " + pconst_grdSaleTargetDetailInformation_SalesOrganizationID + "= 0 and " + pconst_grdSaleTargetDetailInformation_Delete + " = False");

                    if (Sql_MyDataRow.Length > 0)
                    {
                        if (varTargetQuantity > Convert.ToInt32(Sql_MyDataRow[0][pconst_grdSaleTargetDetailInformation_ColIndex_TargetQuantity]))
                        {
                            BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdSaleTargetDetailInformation, varRowIndex, pconst_grdSaleTargetDetailInformation_TargetQuantity, true);
                            ajxmngr.Alert((ViewState["SD_TSalesTarget_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyNine]["Description"].ToString());
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }
                if (varSalesOrganization != 0 && varSalesPerson != 0 && varItem != 0)
                {
                    Sql_MyDataRow = Sql_MyDataSet.Tables[0].Select(pconst_grdSaleTargetDetailInformation_CustomerID + "=0 and " + pconst_grdSaleTargetDetailInformation_SalesPersonEmployeeID + "=" + varSalesPerson + " and " + pconst_grdSaleTargetDetailInformation_ItemID + "=" + varItem + "and " + pconst_grdSaleTargetDetailInformation_SalesOrganizationID + "=" + varSalesOrganization + "and " + pconst_grdSaleTargetDetailInformation_Delete + " = False");

                    if (Sql_MyDataRow.Length > 0)
                    {
                        if (varTargetQuantity > Convert.ToInt32(Sql_MyDataRow[0][pconst_grdSaleTargetDetailInformation_ColIndex_TargetQuantity]))
                        {
                            BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdSaleTargetDetailInformation, varRowIndex, pconst_grdSaleTargetDetailInformation_TargetQuantity, true);
                            ajxmngr.Alert((ViewState["SD_TSalesTarget_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight]["Description"].ToString());
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }
                if (varSalesOrganization != 0 && varSalesPerson != 0)
                {
                    Sql_MyDataRow = Sql_MyDataSet.Tables[0].Select(pconst_grdSaleTargetDetailInformation_CustomerID + "= 0 and " + pconst_grdSaleTargetDetailInformation_SalesPersonEmployeeID + "=" + varSalesPerson + "and " + pconst_grdSaleTargetDetailInformation_ItemID + "= 0 and " + pconst_grdSaleTargetDetailInformation_SalesOrganizationID + "=" + varSalesOrganization + " and " + pconst_grdSaleTargetDetailInformation_Delete + " = False");

                    if (Sql_MyDataRow.Length > 0)
                    {
                        if (varTargetQuantity > Convert.ToInt32(Sql_MyDataRow[0][pconst_grdSaleTargetDetailInformation_ColIndex_TargetQuantity]))
                        {
                            BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdSaleTargetDetailInformation, varRowIndex, pconst_grdSaleTargetDetailInformation_TargetQuantity, true);
                            ajxmngr.Alert((ViewState["SD_TSalesTarget_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven]["Description"].ToString());
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }
                if (varSalesOrganization != 0 && varItem != 0)
                {
                    Sql_MyDataRow = Sql_MyDataSet.Tables[0].Select(pconst_grdSaleTargetDetailInformation_CustomerID + "= 0 and " + pconst_grdSaleTargetDetailInformation_SalesPersonEmployeeID + "=0 and " + pconst_grdSaleTargetDetailInformation_ItemID + "=" + varItem + "and " + pconst_grdSaleTargetDetailInformation_SalesOrganizationID + "=" + varSalesOrganization + "and " + pconst_grdSaleTargetDetailInformation_Delete + " = False");

                    if (Sql_MyDataRow.Length > 0)
                    {
                        if (varTargetQuantity > Convert.ToInt32(Sql_MyDataRow[0][pconst_grdSaleTargetDetailInformation_ColIndex_TargetQuantity]))
                        {
                            BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdSaleTargetDetailInformation, varRowIndex, pconst_grdSaleTargetDetailInformation_TargetQuantity, true);
                            ajxmngr.Alert((ViewState["SD_TSalesTarget_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix]["Description"].ToString());
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }
                if (varSalesOrganization != 0)
                {
                    Sql_MyDataRow = Sql_MyDataSet.Tables[0].Select(pconst_grdSaleTargetDetailInformation_SalesOrganizationID + "=" + varSalesOrganization + " and " + pconst_grdSaleTargetDetailInformation_SalesPersonEmployeeID + "= 0 and " + pconst_grdSaleTargetDetailInformation_ItemID + "=0 and " + pconst_grdSaleTargetDetailInformation_CustomerID + "= 0 and " + pconst_grdSaleTargetDetailInformation_Delete + " = False");

                    if (Sql_MyDataRow.Length > 0)
                    {
                        if (varTargetQuantity > Convert.ToInt32(Sql_MyDataRow[0][pconst_grdSaleTargetDetailInformation_ColIndex_TargetQuantity]))
                        {
                            BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdSaleTargetDetailInformation, varRowIndex, pconst_grdSaleTargetDetailInformation_TargetQuantity, true);
                            ajxmngr.Alert((ViewState["SD_TSalesTarget_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirty]["Description"].ToString());
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }
                if (varSalesPerson != 0 && varItem != 0)
                {
                    Sql_MyDataRow = Sql_MyDataSet.Tables[0].Select(pconst_grdSaleTargetDetailInformation_CustomerID + "= 0 and " + pconst_grdSaleTargetDetailInformation_SalesPersonEmployeeID + "=" + varSalesPerson + "and " + pconst_grdSaleTargetDetailInformation_ItemID + "=" + varItem + "and " + pconst_grdSaleTargetDetailInformation_SalesOrganizationID + "=0 and " + pconst_grdSaleTargetDetailInformation_Delete + " = False");
                    if (Sql_MyDataRow.Length > 0)
                    {
                        if (varTargetQuantity > Convert.ToInt32(Sql_MyDataRow[0][pconst_grdSaleTargetDetailInformation_ColIndex_TargetQuantity]))
                        {
                            BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdSaleTargetDetailInformation, varRowIndex, pconst_grdSaleTargetDetailInformation_TargetQuantity, true);
                            ajxmngr.Alert((ViewState["SD_TSalesTarget_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFive]["Description"].ToString());
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }
                if (varSalesPerson != 0)
                {
                    Sql_MyDataRow = Sql_MyDataSet.Tables[0].Select(pconst_grdSaleTargetDetailInformation_SalesPersonEmployeeID + "=" + varSalesPerson + " and " + pconst_grdSaleTargetDetailInformation_SalesOrganizationID + "= 0 and " + pconst_grdSaleTargetDetailInformation_ItemID + "=0 and " + pconst_grdSaleTargetDetailInformation_CustomerID + "= 0 and " + pconst_grdSaleTargetDetailInformation_Delete + " = False");

                    if (Sql_MyDataRow.Length > 0)
                    {
                        if (varTargetQuantity > Convert.ToInt32(Sql_MyDataRow[0][pconst_grdSaleTargetDetailInformation_ColIndex_TargetQuantity]))
                        {
                            BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdSaleTargetDetailInformation, varRowIndex, pconst_grdSaleTargetDetailInformation_TargetQuantity, true);
                            ajxmngr.Alert((ViewState["SD_TSalesTarget_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString());
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }
                if (varItem != 0)
                {
                    Sql_MyDataRow = Sql_MyDataSet.Tables[0].Select(pconst_grdSaleTargetDetailInformation_ItemID + "=" + varItem + " and " + pconst_grdSaleTargetDetailInformation_SalesPersonEmployeeID + "= 0 and " + pconst_grdSaleTargetDetailInformation_SalesOrganizationID + "=0 and " + pconst_grdSaleTargetDetailInformation_CustomerID + "= 0 and " + pconst_grdSaleTargetDetailInformation_Delete + " = False");

                    if (Sql_MyDataRow.Length > 0)
                    {
                        if (varTargetQuantity > Convert.ToInt32(Sql_MyDataRow[0][pconst_grdSaleTargetDetailInformation_ColIndex_TargetQuantity]))
                        {
                            BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdSaleTargetDetailInformation, varRowIndex, pconst_grdSaleTargetDetailInformation_TargetQuantity, true);
                            ajxmngr.Alert((ViewState["SD_TSalesTarget_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo]["Description"].ToString());
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }
            }

            //if (varForSalesOrganization == true)
            //{
            //    DataRow[] Sql_MyDataRow = Sql_MyDataSet.Tables[0].Select(pconst_grdSaleTargetDetailInformation_CustomerID + "=" + varCustomerID + " and " + pconst_grdSaleTargetDetailInformation_SalesOrganizationID + "=" + varSalesOrganizationID + "and " + pconst_grdSaleTargetDetailInformation_SalesPersonEmployeeID + "= 0  and " + pconst_grdSaleTargetDetailInformation_ItemID + "= 0 and " + pconst_grdSaleTargetDetailInformation_Delete + " = False");

                //    if (Sql_MyDataRow.Count() > 0)
            //    {
            //        if (varTargetQuantity > Convert.ToInt32(Sql_MyDataRow[0][pconst_grdSaleTargetDetailInformation_ColIndex_TargetQuantity]))
            //        {
            //            BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdSaleTargetDetailInformation, varRowIndex, pconst_grdSaleTargetDetailInformation_TargetQuantity, true);
            //            ajxmngr.Alert((ViewState["SD_TSalesTarget_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
            //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //        }
            //    }
            //}

                //if (varForSalesPerson == true)
            //{
            //    int varSalesPersonID = Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[varRowIndex][pconst_grdSaleTargetDetailInformation_SalesPersonEmployeeID]);
            //    DataRow[] Sql_MyDataRow = Sql_MyDataSet.Tables[0].Select(pconst_grdSaleTargetDetailInformation_CustomerID + "=" + varCustomerID + " and " + pconst_grdSaleTargetDetailInformation_SalesPersonEmployeeID + "=" + varSalesPersonID + "and " + pconst_grdSaleTargetDetailInformation_SalesOrganizationID + "= 0  and " + pconst_grdSaleTargetDetailInformation_ItemID + "= 0 and " + pconst_grdSaleTargetDetailInformation_Delete + " = False");

                //    if (Sql_MyDataRow.Count() > 0)
            //    {
            //        if (varTargetQuantity > Convert.ToInt32(Sql_MyDataRow[0][pconst_grdSaleTargetDetailInformation_ColIndex_TargetQuantity]))
            //        {
            //            BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdSaleTargetDetailInformation, varRowIndex, pconst_grdSaleTargetDetailInformation_TargetQuantity, true);
            //            ajxmngr.Alert((ViewState["SD_TSalesTarget_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
            //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //        }
            //    }
            //}

                //if (varForItem == true)
            //{
            //    int varItemID = Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[varRowIndex][pconst_grdSaleTargetDetailInformation_ItemID]);
            //    DataRow[] Sql_MyDataRow = Sql_MyDataSet.Tables[0].Select(pconst_grdSaleTargetDetailInformation_CustomerID + "=" + varCustomerID + " and " + pconst_grdSaleTargetDetailInformation_SalesPersonEmployeeID + "= 0 and " + pconst_grdSaleTargetDetailInformation_SalesOrganizationID + "= 0 and "  + pconst_grdSaleTargetDetailInformation_ItemID + "=" + varItemID + "and " + pconst_grdSaleTargetDetailInformation_Delete + " = False");

                //    if (Sql_MyDataRow.Count() > 0)
            //    {
            //        if (varTargetQuantity > Convert.ToInt32(Sql_MyDataRow[0][pconst_grdSaleTargetDetailInformation_ColIndex_TargetQuantity]))
            //        {
            //            BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdSaleTargetDetailInformation, varRowIndex, pconst_grdSaleTargetDetailInformation_TargetQuantity, true);
            //            ajxmngr.Alert((ViewState["SD_TSalesTarget_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
            //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //        }
            //    }
            //}
            //}
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }
        #endregion

        #region Update_Into_DataSet

        protected bool Update_Into_DataSet()
        {
            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (DataSet)Session["SD_TSalesTarget_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                Sql_MyDataSet.Tables[pconstDataSet_Table_SalesTarget].Rows[pvarDataSet_RowCounter]["SalesTargetID"] = Convert.ToInt32(ViewState["SalesTargetID"]);

                Sql_MyDataSet.Tables[pconstDataSet_Table_SalesTarget].Rows[pvarDataSet_RowCounter]["StatusID"] = ViewState["StatusID"].ToString();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SalesTarget].Rows[pvarDataSet_RowCounter]["NumberingsystemID"] = cmbNumberingType.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SalesTarget].Rows[pvarDataSet_RowCounter]["Numberingsystem"] = txtNumberingDescription.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SalesTarget].Rows[pvarDataSet_RowCounter]["TransactionDate"] = Convert.ToDateTime(dtpDocumentdate.SelectedDate);

                Sql_MyDataSet.Tables[pconstDataSet_Table_SalesTarget].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"] = txtReferenceentryno.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SalesTarget].Rows[pvarDataSet_RowCounter]["EntryDate"] = Convert.ToDateTime(dtpDocumentdate.SelectedDate);

                Sql_MyDataSet.Tables[pconstDataSet_Table_SalesTarget].Rows[pvarDataSet_RowCounter]["CalendarID"] = hdfYearID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SalesTarget].Rows[pvarDataSet_RowCounter]["CalendarCode"] = txtYearcode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SalesTarget].Rows[pvarDataSet_RowCounter]["Calendar"] = txtYear.Text;

                Sql_MyDataSet.Tables[pconstDataSet_Table_SalesTarget].Rows[pvarDataSet_RowCounter]["CalendarDetailID"] = hdfPeriodID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SalesTarget].Rows[pvarDataSet_RowCounter]["CalendarDetailCode"] = txtPeriodcode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SalesTarget].Rows[pvarDataSet_RowCounter]["CalendarDetail"] = txtPeriod.Text;

                //*** Screen wise changes

                if ((bool)ViewState["AutomaticNumberingSystem"] == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_SalesTarget].Rows[pvarDataSet_RowCounter]["TransactionNumber"] = txtDocumentno.Text;
                }

                Sql_MyDataSet.AcceptChanges();
                Session["SD_TSalesTarget_DataSet"] = Sql_MyDataSet;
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_SalesTarget].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtYearcode);
                varReturnVal = false;
            }
            return varReturnVal;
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

                ViewState["SalesTargetID"] = 0;
                ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;

                txtYearcode.Text = "";
                cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                txtCustomergroupcode.Text = "";
                txtCustomergroup.Text = "";
                hdfCustomerGroupID.Value = "";

                txtCustomercategorycode.Text = "";
                txtCustomercategory.Text = "";
                hdfCustomerCategoryID.Value = "";

                txtCustomercodefrom.Text = "";
                txtCustomerfrom.Text = "";
                hdfCustomerFromID.Value = "";

                txtCustomercodeto.Text = "";
                txtCustomerto.Text = "";
                hdfCustomerToID.Value = "";

                txtItemgroupcode.Text = "";
                txtItemgroup.Text = "";
                hdfItemGroupID.Value = "";

                txtItemcategorycode.Text = "";
                txtItemcategory.Text = "";
                hdfItemCategoryID.Value = "";

                ChkGeneratecustomercombination.Checked = false;
                ChkGenerateitemcombination.Checked = false;
                ChkSalespersoncombination.Checked = false;
                ChkSalespersoncombination.Checked = false;

                txtItemcodefrom.Text = "";
                txtItemfrom.Text = "";
                hdfItemFromID.Value = "";

                txtItemcodeto.Text = "";
                txtItemto.Text = "";
                hdfItemToID.Value = "";

                txtReferenceentryno.Text = "";
                dtpEntrydate.SelectedDate = null;
                //Set_Calendar_Property(dtpEntrydate, objLogin_Information.ServerDate);

                txtSalespersoncodefrom.Text = "";
                txtSalespersonfrom.Text = "";
                hdfSalesPersonFromID.Value = "";

                txtSalespersoncodeto.Text = "";
                txtSalespersonto.Text = "";
                hdfSalesPersonToID.Value = "";

                txtSalesorganizationcode.Text = "";
                txtSalesorganization.Text = "";
                hdfSalesOrganizationID.Value = "";

                txtDocumentno.Text = "";
                hdfDocumentID.Value = "";
                dtpDocumentdate.SelectedDate = null;
                //Set_Calendar_Property(dtpDocumentdate, objLogin_Information.ServerDate);

                hdfPeriodID.Value = "";
                txtPeriodcode.Text = "";
                txtPeriod.Text = "";
                cmbNumberingType.Enabled = true;

                txtYearcode.Text = "";
                txtYear.Text = "";
                hdfYearID.Value = "";
                hdfParentBudgetAccountDefiantionID.Value = "";
                ViewState["StatusID"] = cmbStatus.SelectedValue;
                ViewState["Old_YearID"] = "";

                lblDocumentno.Font.Bold = true;
                lblDocumentno.Font.Italic = true;
                rqfvDocumentno.Enabled = true;

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";

                txtYearcode.Enabled = true;
                imgbtnYear.Enabled = true;
                btnGetDetail.Enabled = true;
                ViewState["TargetQuantity"] = 0;

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Screen_Default_Information();
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesTarget, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, 0, 0, 0, true, true);
                    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        txtNumberingDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                        Set_Numbering_System_ViewState();
                    }
                }
                else
                {
                    cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    txtNumberingDescription.Text = "";
                }

                lblRecord.Text = "";
                txtRecord.Text = "";
                lblRecord_Top.Text = "";
                txtRecord_Top.Text = "";
                ViewState["SalesTargetID"] = 0;
                ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesTarget)] = null;
                Set_Atribute_For_Search_Component_And_Link_Window();

                Session["SD_TSalesTarget_DataAdapter"] = null;
                Session["SD_TSalesTarget_DataSet"] = null;
                ViewState["ScreenInEditMode"] = false;
                ViewState["Detail_Info_Changed"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                ViewState["AutomaticNumberingSystem"] = false;
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["SalesTargetID"]), Convert.ToInt32(ViewState["ReferenceID"]), false, false);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtYearcode);
                //*** Screen wise changes set focus on first control of page.
                //$$$ If code generation setting is automatic.
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtYearcode);
                throw ex;
            }
        }

        #endregion

        #region Set_Screen_Default_Information

        protected void Set_Screen_Default_Information()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
            dtpDocumentdate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            //Set_Calendar_Property(dtpDocumentdate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));
            dtpEntrydate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            //Set_Calendar_Property(dtpEntrydate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));
            //hdfYearID.Value = objLogin_Information.LoginFinancialYearID.ToString();
            //txtYearcode.Text = objLogin_Information.LoginFinancialYearCode;
            //txtYear.Text = objLogin_Information.LoginFinancialYear;
        }

        #endregion

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet(int varSalesTargetID, int varReferenceID, bool varGetDetail, bool varFromClearScreen)
        {
            try
            {
                // BL_Common.Grid_Common_Function.Clear_Grid(grdSaleTargetDetailInformation);
                if (Search_Detail_Information(varSalesTargetID, varReferenceID, varGetDetail, varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    BL_Common.Grid_Common_Function.Clear_Grid(grdSaleTargetDetailInformation);
                    grdSaleTargetDetailInformation.DataSource = (DataSet)Session["SD_TSalesTarget_Detail_DataSet"];
                    grdSaleTargetDetailInformation.VirtualItemCount = (Session["SD_TSalesTarget_Detail_DataSet"] as DataSet).Tables[0].Rows.Count;
                    grdSaleTargetDetailInformation.CurrentPageIndex = 0;
                    grdSaleTargetDetailInformation.DataBind();
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varSalesTargetID, int varReferenceID, bool varGetDetail, bool varFromClearScreen)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (varFromClearScreen == true && varSalesTargetID == 0)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdSaleTargetDetailInformation);
                    Session["SD_TSalesTarget_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                    Session["SD_TSalesTarget_Detail_DataSet"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varFromClearScreen == false && varSalesTargetID == 0 && varGetDetail == false)
                {
                    (Session["SD_TSalesTarget_Detail_DataSet"] as DataSet).Tables[0].Rows.Clear();
                    (Session["SD_TSalesTarget_Detail_DataSet"] as DataSet).Tables[0].AcceptChanges();
                }
                else
                {
                    objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
                    //DataRow[] dr;
                    //dr = (Session["SD_TSalesTarget_Detail_DataSet"] as DataSet).Tables[0].Select("SalesTargetDetailID=" + BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesTarget);
                    //Grid New Code
                    //*** Screen wise changes for parameter
                    returnVal = objWS_SalesDistribution.SD_TSalesTarget_Search_Detail_Information(0, varReferenceID, varSalesTargetID, varGetDetail,
                    Convert.ToInt32(hdfCustomerCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerCategoryID.Value),
                    Convert.ToInt32(hdfCustomerGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerGroupID.Value),
                    txtCustomercodefrom.Text.Trim(), txtCustomercodeto.Text.Trim(),
                    Convert.ToInt32(hdfSalesOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesOrganizationID.Value),
                    Convert.ToInt32(hdfSalesPersonFromID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesPersonFromID.Value),
                    Convert.ToInt32(hdfSalesPersonToID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesPersonToID.Value),
                    Convert.ToInt32(hdfItemCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemCategoryID.Value),
                    Convert.ToInt32(hdfItemGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemGroupID.Value),
                    txtItemcodefrom.Text.Trim(), txtItemcodeto.Text.Trim(), ChkGeneratecustomercombination.Checked, ChkSalesorganizationcombination.Checked,
                    ChkGenerateitemcombination.Checked, ChkSalespersoncombination.Checked,
                    out SQL_MyDataSet_Detail_Information, out SQL_MyDataAdapter);

                    if (returnVal == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        if (varGetDetail == true)
                        {
                            CheckForExistingDataAndAddNew(SQL_MyDataSet_Detail_Information);
                        }
                        else
                        {
                            Session["SD_TSalesTarget_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                        }
                    }
                    
                    //if (returnVal == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    //{
                    //    Session["SD_TSalesTarget_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;

                    //}

                    //Session["SD_TSalesTarget_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                    //Session["SD_TSalesTarget_Detail_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                    //ViewState["TargetQuantity"] = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["TargetQuantity"];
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
            int varCustomerID;
            int varSalesOrganizationID, varSalesPersonID,varItemID;
            DataSet SQL_MyDataSet_Detail_Information_Old = (Session["SD_TSalesTarget_Detail_DataSet"] as DataSet).Copy();
            if (SQL_MyDataSet_Detail_Information_Old.Tables[0].Rows.Count > 0)//&& SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {

                    varCustomerID = Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdSaleTargetDetailInformation_CustomerID]);
                    varSalesOrganizationID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdSaleTargetDetailInformation_SalesOrganizationID]);
                    varSalesPersonID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdSaleTargetDetailInformation_SalesPersonEmployeeID]);
                    varItemID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdSaleTargetDetailInformation_ItemID]);

                    if (SQL_MyDataSet_Detail_Information_Old.Tables[0].Select("CustomerID =" + varCustomerID + " and SalesOrganizationID=" + varSalesOrganizationID + " and SalesPersonEmployeeID=" + varSalesPersonID + " and ItemID=" + varItemID).Length == 0)
                    {
                        dr_New = SQL_MyDataSet_Detail_Information.Tables[0].Select("CustomerID =" + varCustomerID + " and SalesOrganizationID=" + varSalesOrganizationID + " and SalesPersonEmployeeID=" + varSalesPersonID + " and ItemID=" + varItemID);
                        dr_Old = SQL_MyDataSet_Detail_Information_Old.Tables[0].NewRow();
                        for (int j = 0; j < dr_New[0].ItemArray.Length; j++)
                        {
                            dr_Old[j] = dr_New[0].ItemArray[j];
                        }
                        SQL_MyDataSet_Detail_Information_Old.Tables[0].Rows.Add(dr_Old);
                    }
                }
                Session["SD_TSalesTarget_Detail_DataSet"] = SQL_MyDataSet_Detail_Information_Old;
            }
            else
            {
                Session["SD_TSalesTarget_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
            }


        }

        //private void CheckForExistingDataAndAddNew(DataSet SQL_MyDataSet_Detail_Information)
        //{
        //    DataRow dr_Old;
        //    DataRow[] dr_New = null;
        //    int varCustomerID;
        //    int varSalesOrganizationID, varSalesPersonEmployeeID, varItemID, varUOMID;
        //    DataSet SQL_MyDataSet_Detail_Information_Old = (Session["SD_TSalesTarget_Detail_DataSet"] as DataSet).Copy();
        //    if (SQL_MyDataSet_Detail_Information_Old.Tables[0].Rows.Count > 0)//&& SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count > 0)
        //    {
        //        for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
        //        {

        //            varCustomerID = Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdSaleTargetDetailInformation_CustomerID]);
        //            varSalesOrganizationID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdSaleTargetDetailInformation_SalesOrganizationID]);
        //            varSalesPersonEmployeeID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdSaleTargetDetailInformation_SalesPersonEmployeeID]);
        //            varItemID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdSaleTargetDetailInformation_ItemID]);
        //            varUOMID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdSaleTargetDetailInformation_UOMID.Remove(pconst_grdSaleTargetDetailInformation_UOMID.Length - 1)]);

        //            if (SQL_MyDataSet_Detail_Information_Old.Tables[0].Select("CustomerID =" + varCustomerID + " and SalesOrganizationID=" + varSalesOrganizationID + " and SalesPersonEmployeeID=" + varSalesPersonEmployeeID + " and ItemID=" + varItemID + " and UOMID=" + varUOMID).Length == 0)
        //            {
        //                dr_New = SQL_MyDataSet_Detail_Information.Tables[0].Select("CustomerID =" + varCustomerID + " and SalesOrganizationID=" + varSalesOrganizationID + " and SalesPersonEmployeeID=" + varSalesPersonEmployeeID + " and ItemID=" + varItemID + " and UOMID=" + varUOMID);
        //                dr_Old = SQL_MyDataSet_Detail_Information_Old.Tables[0].NewRow();
        //                for (int j = 0; j < dr_New[0].ItemArray.Length; j++)
        //                {
        //                    dr_Old[j] = dr_New[0].ItemArray[j];
        //                }
        //                SQL_MyDataSet_Detail_Information_Old.Tables[0].Rows.Add(dr_Old);
        //            }
        //        }
        //        Session["SD_TSalesTarget_Detail_DataSet"] = SQL_MyDataSet_Detail_Information_Old;
        //    }
        //    else
        //    {
        //        Session["SD_TSalesTarget_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
        //    }


        //}

        #region Check_For_Change_Grid
        private bool Check_For_Change_Grid(DataRow DataSet_Row, GridCommandEventArgs e)
        {
            if (
               (Convert.ToString(DataSet_Row[pconst_grdSaleTargetDetailInformation_CustomerID].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : DataSet_Row[pconst_grdSaleTargetDetailInformation_CustomerID]) != Convert.ToString((Session["SD_TSalesTarget_Detail_DataSet_Compare"] as DataSet).Tables[pconstDataSet_Table_SD_TSalesTarget_Detail].Rows[e.Item.ItemIndex][pconst_grdSaleTargetDetailInformation_CustomerID].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (Session["SD_TSalesTarget_Detail_DataSet_Compare"] as DataSet).Tables[pconstDataSet_Table_SD_TSalesTarget_Detail].Rows[e.Item.ItemIndex][pconst_grdSaleTargetDetailInformation_CustomerID]))
                || (Convert.ToString(DataSet_Row[pconst_grdSaleTargetDetailInformation_SalesOrganizationID].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : DataSet_Row[pconst_grdSaleTargetDetailInformation_SalesOrganizationID]) != Convert.ToString((Session["SD_TSalesTarget_Detail_DataSet_Compare"] as DataSet).Tables[pconstDataSet_Table_SD_TSalesTarget_Detail].Rows[e.Item.ItemIndex][pconst_grdSaleTargetDetailInformation_SalesOrganizationID].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (Session["SD_TSalesTarget_Detail_DataSet_Compare"] as DataSet).Tables[pconstDataSet_Table_SD_TSalesTarget_Detail].Rows[e.Item.ItemIndex][pconst_grdSaleTargetDetailInformation_SalesOrganizationID]))
                || (Convert.ToString(DataSet_Row[pconst_grdSaleTargetDetailInformation_SalesPersonEmployeeID].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : DataSet_Row[pconst_grdSaleTargetDetailInformation_SalesPersonEmployeeID]) != Convert.ToString((Session["SD_TSalesTarget_Detail_DataSet_Compare"] as DataSet).Tables[pconstDataSet_Table_SD_TSalesTarget_Detail].Rows[e.Item.ItemIndex][pconst_grdSaleTargetDetailInformation_SalesPersonEmployeeID].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (Session["SD_TSalesTarget_Detail_DataSet_Compare"] as DataSet).Tables[pconstDataSet_Table_SD_TSalesTarget_Detail].Rows[e.Item.ItemIndex][pconst_grdSaleTargetDetailInformation_SalesPersonEmployeeID]))
                || (Convert.ToString(DataSet_Row[pconst_grdSaleTargetDetailInformation_ItemID].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : DataSet_Row[pconst_grdSaleTargetDetailInformation_ItemID]) != Convert.ToString((Session["SD_TSalesTarget_Detail_DataSet_Compare"] as DataSet).Tables[pconstDataSet_Table_SD_TSalesTarget_Detail].Rows[e.Item.ItemIndex][pconst_grdSaleTargetDetailInformation_ItemID].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (Session["SD_TSalesTarget_Detail_DataSet_Compare"] as DataSet).Tables[pconstDataSet_Table_SD_TSalesTarget_Detail].Rows[e.Item.ItemIndex][pconst_grdSaleTargetDetailInformation_ItemID]))
                || (Convert.ToString(DataSet_Row[pconst_grdSaleTargetDetailInformation_UOMID]) != Convert.ToString((Session["SD_TSalesTarget_Detail_DataSet_Compare"] as DataSet).Tables[pconstDataSet_Table_SD_TSalesTarget_Detail].Rows[e.Item.ItemIndex][pconst_grdSaleTargetDetailInformation_UOMID].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (Session["SD_TSalesTarget_Detail_DataSet_Compare"] as DataSet).Tables[pconstDataSet_Table_SD_TSalesTarget_Detail].Rows[e.Item.ItemIndex][pconst_grdSaleTargetDetailInformation_UOMID]))
                || (Convert.ToString(DataSet_Row[pconst_grdSaleTargetDetailInformation_CurrencyID.Remove(pconst_grdSaleTargetDetailInformation_CurrencyID.Length - 1)].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : DataSet_Row[pconst_grdSaleTargetDetailInformation_CurrencyID.Remove(pconst_grdSaleTargetDetailInformation_CurrencyID.Length - 1)]) != Convert.ToString((Session["SD_TSalesTarget_Detail_DataSet_Compare"] as DataSet).Tables[pconstDataSet_Table_SD_TSalesTarget_Detail].Rows[e.Item.ItemIndex][pconst_grdSaleTargetDetailInformation_CurrencyID.Remove(pconst_grdSaleTargetDetailInformation_CurrencyID.Length - 1)].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (Session["SD_TSalesTarget_Detail_DataSet_Compare"] as DataSet).Tables[pconstDataSet_Table_SD_TSalesTarget_Detail].Rows[e.Item.ItemIndex][pconst_grdSaleTargetDetailInformation_CurrencyID.Remove(pconst_grdSaleTargetDetailInformation_CurrencyID.Length - 1)]))
                || (Convert.ToString(DataSet_Row[pconst_grdSaleTargetDetailInformation_TargetQuantity].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : DataSet_Row[pconst_grdSaleTargetDetailInformation_TargetQuantity]) != Convert.ToString((Session["SD_TSalesTarget_Detail_DataSet_Compare"] as DataSet).Tables[pconstDataSet_Table_SD_TSalesTarget_Detail].Rows[e.Item.ItemIndex][pconst_grdSaleTargetDetailInformation_TargetQuantity].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (Session["SD_TSalesTarget_Detail_DataSet_Compare"] as DataSet).Tables[pconstDataSet_Table_SD_TSalesTarget_Detail].Rows[e.Item.ItemIndex][pconst_grdSaleTargetDetailInformation_TargetQuantity]))
                || (Convert.ToString(DataSet_Row[pconst_grdSaleTargetDetailInformation_Remark].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : DataSet_Row[pconst_grdSaleTargetDetailInformation_Remark]) != Convert.ToString((Session["SD_TSalesTarget_Detail_DataSet_Compare"] as DataSet).Tables[pconstDataSet_Table_SD_TSalesTarget_Detail].Rows[e.Item.ItemIndex][pconst_grdSaleTargetDetailInformation_Remark].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (Session["SD_TSalesTarget_Detail_DataSet_Compare"] as DataSet).Tables[pconstDataSet_Table_SD_TSalesTarget_Detail].Rows[e.Item.ItemIndex][pconst_grdSaleTargetDetailInformation_Remark]))
                || (Convert.ToString(DataSet_Row[pconst_grdSaleTargetDetailInformation_TargetRevenue].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : DataSet_Row[pconst_grdSaleTargetDetailInformation_TargetRevenue]) != Convert.ToString((Session["SD_TSalesTarget_Detail_DataSet_Compare"] as DataSet).Tables[pconstDataSet_Table_SD_TSalesTarget_Detail].Rows[e.Item.ItemIndex][pconst_grdSaleTargetDetailInformation_TargetRevenue].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (Session["SD_TSalesTarget_Detail_DataSet_Compare"] as DataSet).Tables[pconstDataSet_Table_SD_TSalesTarget_Detail].Rows[e.Item.ItemIndex][pconst_grdSaleTargetDetailInformation_TargetRevenue]))
               )
            {
                return true;
            }
            else
            {
                return false;
            }


        }
        #endregion

        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e, BL_Common.Common.Enum_Operation_Button enum_Operation_Button)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    if (BL_Common.Common.Enum_Operation_Button.Search != enum_Operation_Button)
                    {
                        SQL_MyDataSet_Detail_Information = (DataSet)Session["SD_TSalesTarget_Detail_DataSet"];
                        Session["SD_TSalesTarget_Detail_DataSet_Compare"] = (Session["SD_TSalesTarget_Detail_DataSet"] as DataSet).Copy();
                    }
                    else
                    {
                        SQL_MyDataSet_Detail_Information = (DataSet)Session["SD_TSalesTarget_Detail_DataSet"];
                        Session["SD_TSalesTarget_Detail_DataSet_Compare"] = (Session["SD_TSalesTarget_Detail_DataSet"] as DataSet).Copy();
                    }

                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_TSalesTarget_Detail].NewRow();
                    }
                    else
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_TSalesTarget_Detail].Rows[(grdSaleTargetDetailInformation.PageSize * grdSaleTargetDetailInformation.CurrentPageIndex) + e.Item.ItemIndex];
                    }

                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

                    if (varCompulsary_Column_UniqueName != "")
                    {
                        Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, (grdSaleTargetDetailInformation.PageSize * grdSaleTargetDetailInformation.CurrentPageIndex)+ e.Item.ItemIndex);
                        SQL_MyDataSet_Detail_Information = null;
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Canceled == false)
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                ViewState["Detail_Info_Changed"] = true;
                                DataSet_Row[pconst_grdSaleTargetDetailInformation_Delete] = false;
                                DataSet_Row[pconst_grdSaleTargetDetailInformation_SalesTargetDetailID] = 0;
                                DataSet_Row[pconst_grdSaleTargetDetailInformation_SalesTargetID] = Convert.ToInt32(ViewState["SalesTargetID"]);
                                SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_TSalesTarget_Detail].Rows.Add(DataSet_Row);

                                Session["SD_TSalesTarget_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }
                            else
                            {
                                if (Check_For_Change_Grid(DataSet_Row, e) == true)
                                {
                                    DataSet_Row[pconst_grdSaleTargetDetailInformation_Edit] = true;
                                    DataSet_Row[pconst_grdSaleTargetDetailInformation_AmmendTrue] = true;
                                    ViewState["Detail_Info_Changed"] = true;
                                }
                                else
                                {
                                    DataSet_Row[pconst_grdSaleTargetDetailInformation_Edit] = false;
                                    DataSet_Row[pconst_grdSaleTargetDetailInformation_AmmendTrue] = false;
                                    ViewState["Detail_Info_Changed"] = false;
                                }
                                Session["SD_TSalesTarget_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + (grdSaleTargetDetailInformation.PageSize * grdSaleTargetDetailInformation.CurrentPageIndex) + e.Item.ItemIndex + ", " + grdSaleTargetDetailInformation.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["SD_TSalesTarget_Detail_DataSet"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdSaleTargetDetailInformation.PageSize * grdSaleTargetDetailInformation.CurrentPageIndex) + e.Item.ItemIndex][pconst_grdSaleTargetDetailInformation_Delete] = !Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdSaleTargetDetailInformation.PageSize * grdSaleTargetDetailInformation.CurrentPageIndex) + e.Item.ItemIndex][pconst_grdSaleTargetDetailInformation_Delete]);
                    Session["SD_TSalesTarget_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtYearcode);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            try
            {
                if (varColumnUniqueName == pconst_grdSaleTargetDetailInformation_UOMID)
                {
                    ajxmngr.Alert((ViewState["SD_TSalesTarget_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdSaleTargetDetailInformation, varItemIndex, pconst_grdSaleTargetDetailInformation_UOMCode, false);
                }
                if (varColumnUniqueName == pconst_grdSaleTargetDetailInformation_CurrencyID)
                {
                    BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdSaleTargetDetailInformation, varItemIndex, pconst_grdSaleTargetDetailInformation_Currency, false);
                    ajxmngr.Alert((ViewState["SD_TSalesTarget_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtYearcode);
            }
        }

        //Search_Component
        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False",null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesTarget, txtDocumentno, txtDocumentno.ID, imgbntnDocumentno.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCalendar, txtYearcode, txtYearcode.ID, imgbtnYear.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomerGroup, txtCustomergroupcode, txtCustomergroupcode.ID, imgbtnCustomergroup.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomerCategory, txtCustomercategorycode, txtCustomercategorycode.ID, imgbtnCustomercategory.ID, "", 0, "");

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomercodefrom, txtCustomercodefrom.ID, imgbtnCustomerfrom.ID, "", 0, "");
           
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomercodeto, txtCustomercodeto.ID, imgbtnCustomerto.ID, "", 0, "");
            
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemGroup, txtItemgroupcode, txtItemgroupcode.ID, imgbtnItemgroup.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemCategory, txtItemcategorycode, txtItemcategorycode.ID, imgbtnItemcategory.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, txtItemcodefrom, txtItemcodefrom.ID, imgbtnItemcodefrom.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, txtItemcodeto, txtItemcodeto.ID, imgbtnItemto.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtSalespersoncodefrom, txtSalespersoncodefrom.ID, imgbtnSalespersonfrom.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtSalespersoncodeto, txtSalespersoncodeto.ID, imgbtnSalespersonto.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, txtSalesorganizationcode, txtSalesorganizationcode.ID, imgbtnSalesorganization.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCalendar, txtPeriodcode, txtPeriodcode.ID, imgbtnPeriod.ID, "", 0, "");

            // By Vikram
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtNumberingDescription, txtNumberingDescription.ID, "NOBUTTON", "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesTarget);

        }

        //Search_Component
        //protected void Set_MultiLanguage_Attribute()
        //{
        //    btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesTarget) + ",'" + ViewState["SalesTargetID"].ToString() + "',0,0,true,'')");
        //    btnLanguage_Top.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesTarget) + ",'" + ViewState["SalesTargetID"].ToString() + "',0,0,true,'')");
        //}

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesTarget) + ",'" + ViewState["SalesTargetID"].ToString() + "','" + ViewState["ReferenceID"] + "',0,true,0)", true);
        }


        protected void FillCombo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesTarget), objLogin_Information.LoginLanguageID, true);
            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesTarget, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, 0, 0, 0, true, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesTarget, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, 0, 0, 0, 0, true, true);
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
                    SQL_MyScreenInitialInformation_DataSet = objWS_SalesDistribution.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesTarget, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["SD_TSalesTarget_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesTarget, hlnkHelp);

                    if (SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows.Count != 0)
                    {
                        if (((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtype"] == false) && ((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtypeIsDefault"] == false))
                        {
                            ViewState["AutomaticNumberingSystem"] = true;
                        }
                        else
                        {
                            ViewState["AutomaticNumberingSystem"] = false;
                        }
                    }

                    //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmTSaleTarget);

                    ViewState["SalesTargetID"] = 0;
                    ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;
                    ViewState["TargetQuantity"] = 0;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["Set_Edit_Delete_Column"] = false;
                    ViewState["Detail_Info_Changed"] = false;
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["SalesTargetID"]), Convert.ToInt32(ViewState["ReferenceID"]), false, true);
                    //Grid New Code

                    //multilanguage         
                    //hdfYearID.Value = objLogin_Information.LoginFinancialYearID.ToString();
                    //txtYearcode.Text = objLogin_Information.LoginFinancialYearCode.ToString();
                    //txtYear.Text = objLogin_Information.LoginFinancialYear;

                    if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                    {
                        grdSaleTargetDetailInformation.Columns[pconst_grdSaleTargetDetailInformation_ColIndex_Remark1].Visible = true;
                        grdSaleTargetDetailInformation.Columns[pconst_grdSaleTargetDetailInformation_ColIndex_SalesPerson].HeaderStyle.Font.Italic = true;
                        grdSaleTargetDetailInformation.Columns[pconst_grdSaleTargetDetailInformation_ColIndex_SalesOrganization].HeaderStyle.Font.Italic = true;
                        grdSaleTargetDetailInformation.Columns[pconst_grdSaleTargetDetailInformation_ColIndex_UOM].HeaderStyle.Font.Italic = true;
                    }
                    else
                    {
                        grdSaleTargetDetailInformation.Columns[pconst_grdSaleTargetDetailInformation_ColIndex_Remark1].Visible = false;
                        grdSaleTargetDetailInformation.Columns[pconst_grdSaleTargetDetailInformation_ColIndex_SalesPerson].HeaderStyle.Font.Italic = false;
                        grdSaleTargetDetailInformation.Columns[pconst_grdSaleTargetDetailInformation_ColIndex_SalesOrganization].HeaderStyle.Font.Italic = false;
                        grdSaleTargetDetailInformation.Columns[pconst_grdSaleTargetDetailInformation_ColIndex_UOM].HeaderStyle.Font.Italic = false;
                    }
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdSaleTargetDetailInformation, null);
                    FillCombo();
                    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        txtNumberingDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                    }
                    ViewState["StatusID"] = cmbStatus.SelectedValue;
                    ViewState["RecordWise_Max_AmendmentNo"] = 0;
                    hdfParentBudgetAccountDefiantionID.Value = "";
                    Set_Operation_Button();

                    Set_Screen_Default_Information();

                    Set_Validator_Error_Message();
                    dtpDocumentdate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
                    //Set_Calendar_Property(dtpDocumentdate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));
                    dtpEntrydate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
                    //Set_Calendar_Property(dtpEntrydate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch(Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                }
                finally
                {
                    objWS_SalesDistribution = null;
                }
            }
        }

        #region Update_Record

        private int Update_Record(object sender, bool varFromAuthorized)
        {
            objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
            int varError_Number = 0;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataSet Sql_MyDataSet = new DataSet();
            Sql_MyDataSet = (Session["SD_TSalesTarget_DataSet"] as DataSet);
            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

            try
            {
                varError_Number = objWS_SalesDistribution.SD_TSalesTarget_Update(
                Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_SalesTarget].Rows[pvarDataSet_RowCounter]["SalesTargetID"]),
                Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_SalesTarget].Rows[pvarDataSet_RowCounter]["ReferenceID"]),
                txtDocumentno.Text.Trim(), Convert.ToDateTime(dtpDocumentdate.SelectedDate == null ? objLogin_Information.NullDate : dtpDocumentdate.SelectedDate),
                txtReferenceentryno.Text.Trim(), Convert.ToDateTime(dtpEntrydate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntrydate.SelectedDate),
                Convert.ToInt32(hdfYearID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfYearID.Value),
                Convert.ToInt32(hdfPeriodID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPeriodID.Value),
                (bool)ViewState["AutomaticNumberingSystem"], varFromAuthorized,
                (Session["SD_TSalesTarget_Detail_DataSet"] as DataSet), ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesTarget)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesTarget)] as DataSet)));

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
                        Set_Control_Value_From_DataSet((Session["SD_TSalesTarget_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                        //Grid New Code
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                    }
                    //$$$ If update into dataset is not sucessful
                    else
                    {
                        Clear_Page_Control();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtYearcode);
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
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                }
            }
            catch
            {
                varError_Number = -1;
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                if (varFromAuthorized == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSaveAndAuthorize);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
            }
            finally
            {
                objWS_SalesDistribution = null;
            }
            return varError_Number;
        }
        #endregion

        #region Insert_Record

        private int Insert_Record(bool varFromAmendment, bool varFromAuthorized, out int varSalesTargetID, out string varTransactionNumber)
        {
            objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
            varSalesTargetID = 0;
            varTransactionNumber="";
            int varError_Number = 0;

            DataSet Sql_MyDataSet = new DataSet();
            Sql_MyDataSet = (Session["SD_TSalesTarget_DataSet"] as DataSet);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (varFromAmendment == false)
                {
                    //*** Screen wise changes for parameters
                    varError_Number = objWS_SalesDistribution.SD_TSalesTarget_Insert(0,
                        Convert.ToInt32(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                        Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue),
                        txtDocumentno.Text.Trim(), Convert.ToDateTime(dtpDocumentdate.SelectedDate == null ? objLogin_Information.NullDate : dtpDocumentdate.SelectedDate),
                        txtReferenceentryno.Text.Trim(), Convert.ToDateTime(dtpEntrydate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntrydate.SelectedDate),
                        Convert.ToInt32(hdfYearID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfYearID.Value),
                        Convert.ToInt32(hdfPeriodID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPeriodID.Value),
                        (bool)ViewState["AutomaticNumberingSystem"],
                        (Session["SD_TSalesTarget_Detail_DataSet"] as DataSet), ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesTarget)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesTarget)] as DataSet)), varFromAmendment, varFromAuthorized, out varTransactionNumber);
                }
                else
                {
                    varError_Number = objWS_SalesDistribution.SD_TSalesTarget_Insert(Convert.ToInt32(ViewState["SalesTargetID"]),
                    Convert.ToInt32(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                    Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue),
                    txtDocumentno.Text.Trim(), Convert.ToDateTime(dtpDocumentdate.SelectedDate == null ? objLogin_Information.NullDate : dtpDocumentdate.SelectedDate),
                    txtReferenceentryno.Text.Trim(), Convert.ToDateTime(dtpEntrydate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntrydate.SelectedDate),
                    Convert.ToInt32(hdfYearID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfYearID.Value),
                    Convert.ToInt32(hdfPeriodID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPeriodID.Value),
                    (bool)ViewState["AutomaticNumberingSystem"],
                    (Session["SD_TSalesTarget_Detail_DataSet"] as DataSet),
                    ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesTarget)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesTarget)] as DataSet)), 
                    varFromAmendment, varFromAuthorized, out varTransactionNumber);
                }
                //$$$ If insert into database is sucessful
                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activate)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    if (varFromAmendment == false)
                    {
                        Clear_Page_Control();
                        Set_Screen_Default_Information();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + varTransactionNumber;
                    }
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
                    else
                    {
                        if (varFromAmendment == false)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                        }
                    }
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtYearcode);

                }
            }
            catch
            {
                varError_Number = -1;
                if (varFromAmendment == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                }
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);

            }
            finally
            {
                objWS_SalesDistribution = null;
            }
            return varError_Number;
        }
        #endregion

        #region Amend_Record

        protected int Amend_Record(object sender, bool varFromAuthorized)
        {
            int varSalesTargetID = 0;
            string varTransactionNumber = "";
            int varError_Number = 0;

            try
            {
                if (((bool)ViewState["Detail_Info_Changed"] == true))
                {
                    varError_Number = Insert_Record(true, varFromAuthorized, out varSalesTargetID, out varTransactionNumber);

                    //$$$ If amendment is sucessful
                    if (varError_Number == 0)
                    {
                       // ViewState["SalesTargetID"] = varSalesTargetID;
                        ViewState["RecordWise_Max_AmendmentNo"] = Convert.ToByte(Convert.ToByte(ViewState["RecordWise_Max_AmendmentNo"]) + 1);
                        //ViewState["StatusID"] = varFromAuthorized ? Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activate) : Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh);
                        ViewState["StatusID"] = Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize);
                        if (Update_Into_DataSet() == true)
                        {
                            Set_Control_Value_From_DataSet((Session["SD_TSalesTarget_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);

                            if (varFromAuthorized)
                            {
                                cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                                ViewState["StatusID"] = cmbStatus.SelectedValue;
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Amend_Authorized_Sucessful]["Description"].ToString();
                            }
                            else
                            {
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendedSuccessfully]["Description"].ToString();
                            }
                            Set_Operation_Button();
                        }
                        //$$$ If update into dataset is not sucessful
                        else
                        {
                            Clear_Page_Control();
                            Set_Operation_Button();
                            if (varFromAuthorized == true)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Amend_Authorized_Fail]["Description"].ToString());
                            }
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendmentFail]["Description"].ToString());
                            }
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                        }
                    }
                    //$$$ If amend is not sucessful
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
                            if (varFromAuthorized == true)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Amend_Authorized_Fail]["Description"].ToString());
                            }
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendmentFail]["Description"].ToString());
                            }

                        }
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                    }
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UnChangedRecord]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                }
            }
            catch
            {
                varError_Number = -1;
                if (varFromAuthorized == true)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Amend_Authorized_Fail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendmentFail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                }

            }
            finally
            {

            }
            return varError_Number;
        }

        #endregion

        #region Operation Button Events

        #region Authorize_Record

        protected void Authorize_Record()
        {
            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesTarget, Convert.ToInt32(ViewState["SalesTargetID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, false, 0, null, null) == 0)
            //if (BL_Common.Form_Common_Method.Update_Record_Status((short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesTarget, Convert.ToInt32(ViewState["SalesTargetID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), (short)objLogin_Information.LoginUserID, 0, false, 0, null) == 0)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedSuccessfully]["Description"].ToString();
                ViewState["StatusID"] = cmbStatus.SelectedValue;
                Set_Operation_Button();
            }
            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedFailed]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
        }

        #endregion

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            objWS_Report = new WS_DentaSoft.WS_Reports();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            ReportDocument myReportDocument = new ReportDocument();
            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_sd_TSalesTarget.rpt"));
            if (objWS_Report.Sales_Target(Session, this, myReportDocument, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesTarget, Convert.ToInt32(ViewState["SalesTargetID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["SalesTargetID"].ToString()), Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"].ToString())) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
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
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save, sender) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {

                    int varSalesTargetID = 0;
                    string varTransactionNumber = "";
                    int varError_Number = 0;
                    switch (Convert.ToByte(cmbStatus.SelectedValue))
                    {
                        case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                            {
                                if ((bool)ViewState["ScreenInEditMode"] == true)
                                {
                                    varError_Number = Update_Record(sender, false);
                                    if (varError_Number == 0)
                                    {
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                    }
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtYearcode);
                                    }
                                }
                                else
                                {
                                    varError_Number = Insert_Record(false, false, out varSalesTargetID, out varTransactionNumber);
                                }
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Common_Status.Authorize:
                            {
                                Authorize_Record();
                                //Update_Record(sender, true);
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Common_Status.Amend:
                            {
                                if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Amend)
                                {
                                    Update_Record(sender, false);
                                    if (varError_Number == 0)
                                    {
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                    }
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());

                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtYearcode);
                                    }
                                }
                                if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Authorize)
                                {
                                    Amend_Record(sender, false);
                                }
                            }
                            break;
                    }
                }

            }
        }

        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["SalesTargetID"]), Convert.ToInt32(ViewState["ReferenceID"]), true, false);
                ViewState["Set_Edit_Delete_Column"] = true;
            }
            catch
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
            }

        }

        protected void btnSaveAndAuthorize_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize, sender) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    int varError_Number = 0;
                    int varSalesTargetID = 0;
                    string varTransactionNumber = "";
                    switch (Convert.ToByte(cmbStatus.SelectedValue))
                    {
                        case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                            if ((bool)ViewState["ScreenInEditMode"] == true)
                            {
                                varError_Number = Update_Record(sender, true);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Sucessful]["Description"].ToString();
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Fail]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtYearcode);
                                }
                            }
                            else
                            {
                                varError_Number = Insert_Record(false, true, out varSalesTargetID, out varTransactionNumber);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + varTransactionNumber;
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Fail]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtYearcode);
                                }
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Common_Status.Amend:
                            if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Activate)
                            {
                                Amend_Record(sender, true);
                            }
                            else
                            {
                                varError_Number = Update_Record(sender, true);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Sucessful]["Description"].ToString();
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Fail]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtYearcode);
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

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            try
            {
                //*** Screen wise changes for parameter
                //Search_Component
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_SalesDistribution.SD_TSalesTarget_Search(0, 0, 0, txtDocumentno.Text.Trim(),
                    objLogin_Information.NullDate, "", objLogin_Information.NullDate, 0, 0, out Sql_MyDataSet, out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                //Search_Component
                else
                {
                    SearchResult = objWS_SalesDistribution.SD_TSalesTarget_Search(0,
                        Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                        Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue),
                        txtDocumentno.Text.Trim(), Convert.ToDateTime(dtpDocumentdate.SelectedDate == null ? objLogin_Information.NullDate : dtpDocumentdate.SelectedDate),
                        txtReferenceentryno.Text.Trim(), Convert.ToDateTime(dtpEntrydate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntrydate.SelectedDate),
                        Convert.ToByte(hdfYearID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfYearID.Value),
                        Convert.ToByte(hdfPeriodID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPeriodID.Value),
                        out Sql_MyDataSet, out SQL_MyDataAdapter);
                }
                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["SD_TSalesTarget_DataSet"] = Sql_MyDataSet;
                    Session["SD_TSalesTarget_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet(Sql_MyDataSet, (int)ViewState["DataSet_RowCounter"], true);
                    Set_Operation_Button();

                    lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, Sql_MyDataSet.Tables[pconstDataSet_Table_SalesTarget].Rows.Count.ToString()) + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtYearcode);
                }

            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtYearcode);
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
                SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                try
                {
                    Sql_MyDataSet = (DataSet)Session["SD_TSalesTarget_DataSet"];

                    pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_SalesTarget].Rows.Count;

                    int varDeletedSalesTargetID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_SalesTarget].Rows[pvarDataSet_RowCounter]["SalesTargetID"];
                    int varReferenceID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_SalesTarget].Rows[pvarDataSet_RowCounter]["ReferenceID"];
                    //$$$ If delete from dataset is successful
                    //if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Delete, sender) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        if (Delete_From_DataSet(Sql_MyDataSet))
                        {
                            //*** Screen wise changes for parameter
                            varError_Number = objWS_SalesDistribution.SD_TSalesTarget_Delete(varDeletedSalesTargetID, varReferenceID);

                            //$$$ If delete from database is successful
                            if (varError_Number == 0)
                            {
                                Sql_MyDataSet.AcceptChanges();
                                Session["SD_TSalesTarget_DataSet"] = Sql_MyDataSet;
                                //if (cmbAmendmentno.Items.Count == 0)
                                {
                                    //$$$ If only one record was present and that was deleted suceessfully.
                                    if ((varTotalCount == 1) && (pvarDataSet_RowCounter == BL_Common.Common.Const_On_First_Record))
                                    {
                                        Clear_Page_Control();
                                        Set_Operation_Button();
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                                    }
                                    else
                                    {
                                        //$$$ If last record was deleted and that was deleted suceessfully.
                                        if (varTotalCount == (pvarDataSet_RowCounter + 1))
                                        {
                                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                                        }
                                        Set_Control_Value_From_DataSet(Sql_MyDataSet, (int)ViewState["DataSet_RowCounter"], true);
                                        Set_Operation_Button();

                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                                    }
                                }
                            }
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                            }
                        }
                        //$$$ If delete from database is not successful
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
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                        }
                    }
                    //$$$ If delete from dataset is not successful               
                }
                catch
                {
                    Sql_MyDataSet.RejectChanges();
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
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

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                //$$$ If Screen in edit mode
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["SD_TSalesTarget_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_SalesTarget].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["SD_TSalesTarget_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_SalesTarget].Rows.Count)
                        {
                            pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                            ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                        }
                        Set_Control_Value_From_DataSet(Sql_MyDataSet, (int)ViewState["DataSet_RowCounter"], true);
                        Set_Operation_Button();

                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshSuccessful]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtYearcode);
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

        #endregion

        #region Navigation Button Events

        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] - 1);
                //Set_Version_Combo(Convert.ToByte((Session["SD_TSalesTarget_DataSet"] as DataSet).Tables[pconstDataSet_Table_SalesTarget].Rows[(int)ViewState["DataSet_RowCounter"]]["AmendmentNo"]));
                Set_Control_Value_From_DataSet((Session["SD_TSalesTarget_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                Set_Operation_Button();
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MovePrevious]["Description"].ToString();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtYearcode);
            }
        }

        protected void lnkbtnNext_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] + 1);
                //Set_Version_Combo(Convert.ToByte((Session["SD_TSalesTarget_DataSet"] as DataSet).Tables[pconstDataSet_Table_SalesTarget].Rows[(int)ViewState["DataSet_RowCounter"]]["AmendmentNo"]));
                Set_Control_Value_From_DataSet((Session["SD_TSalesTarget_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                Set_Operation_Button();
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveNext]["Description"].ToString();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtYearcode);
            }
        }

        protected void txtRecord_TextChanged(object sender, EventArgs e)
        {
            txtRecord_Top.Text = txtRecord.Text;
        }

        protected void txtRecord_Top_TextChanged(object sender, EventArgs e)
        {
            txtRecord.Text = txtRecord_Top.Text;
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            DataSet Sql_MyDataSet = new DataSet();

            try
            {
                Sql_MyDataSet = (DataSet)Session["SD_TSalesTarget_DataSet"];
                varMoveToRecordCounter = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   false, txtRecord.Text)) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_SalesTarget].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   false, txtRecord.Text)) - 1;
                    Set_Control_Value_From_DataSet(Sql_MyDataSet, (int)ViewState["DataSet_RowCounter"], true);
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtYearcode);
            }
        }

        #endregion

        #region Search_For_NumberingSystem
        protected void Search_For_NumberingSystem()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesTarget, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, 0, 0, 0, true, true);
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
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
                        Search_For_NumberingSystem();
                        if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesTarget), (ViewState["SD_TSalesTarget_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesTarget);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        if (varSearchComponent_Grid.Length == 1)
                        {
                            //BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, varSearchComponent[2].ToString(), "", false);
                        }
                        else
                        {
                            //BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent_Grid[2].ToString(), false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, varSearchComponent_Grid[2].ToString(), "", false);
                        }
                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesTarget:
                                    {
                                        if (varSearchComponent[2].ToString() == txtDocumentno.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfDocumentID);
                                            varControlArrayList.Add(txtDocumentno);
                                            varControlArrayList.Add(dtpDocumentdate);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                            if (hdfDocumentID.Value != "")
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                btnSearch_Click(sender, e);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentdate);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCalendar:
                                    {
                                        if (varSearchComponent[2].ToString() == txtYearcode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfYearID);
                                            varControlArrayList.Add(txtYearcode);
                                            varControlArrayList.Add(txtYear);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfYearID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPeriodcode);
                                            }
                                            else
                                            {
                                                hdfPeriodID.Value = "";
                                                txtPeriodcode.Text = "";
                                                txtPeriod.Text = "";
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtYearcode);
                                            }
                                        }

                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCalendarDetail:
                                    {
                                        if (varSearchComponent[2].ToString() == txtPeriodcode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfPeriodID);
                                            varControlArrayList.Add(txtPeriodcode);
                                            varControlArrayList.Add(txtPeriod);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfPeriodID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentno);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPeriodcode);
                                            }
                                        }

                                    }
                                    break;


                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomerGroup:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCustomergroupcode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCustomerGroupID);
                                            varControlArrayList.Add(txtCustomergroupcode);
                                            varControlArrayList.Add(txtCustomergroup);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfCustomerGroupID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomercategorycode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomergroupcode);
                                            }
                                        }

                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomerCategory:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCustomercategorycode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCustomerCategoryID);
                                            varControlArrayList.Add(txtCustomercategorycode);
                                            varControlArrayList.Add(txtCustomercategory);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfCustomerCategoryID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ChkGenerateitemcombination);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomercategorycode);
                                            }
                                        }

                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCustomercodefrom.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCustomerFromID);
                                            varControlArrayList.Add(txtCustomercodefrom);
                                            varControlArrayList.Add(txtCustomerfrom);

                                            //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_17, varSearchComponent.Length);
                                            if (hdfCustomerFromID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomercodeto);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomercodefrom);
                                            }
                                        }

                                        if (varSearchComponent[2].ToString() == txtCustomercodeto.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCustomerToID);
                                            varControlArrayList.Add(txtCustomercodeto);
                                            varControlArrayList.Add(txtCustomerto);

                                            //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_17, varSearchComponent.Length);
                                            if (hdfCustomerToID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomergroupcode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomercodeto);
                                            }
                                        }

                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdSaleTargetDetailInformation.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdSaleTargetDetailInformation_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdSaleTargetDetailInformation_CustomerCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_CustomerID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_CustomerCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_Customer].Controls[0] as TextBox);

                                                    //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_17, varSearchComponent.Length);
                                                    hdfSearchComponent.Value = "";

                                                    if (((e1.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_CustomerID].Controls[0] as RadNumericTextBox).Text != "")
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_SalesOrganizationCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_SalesOrganization].Controls[0] as TextBox));
                                                        }

                                                        BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session,grdSaleTargetDetailInformation, ((e1.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_CustomerCode].Controls[0] as TextBox).Text, ((e1.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_Customer].Controls[0] as TextBox).Text);
                                                    }
                                                    else
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_CustomerCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_Customer].Controls[0] as TextBox));
                                                        }
                                                    }
                                                }
                                                Session["grdSaleTargetDetailInformation_Row"] = null;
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
                                            varControlArrayList.Add(txtItemgroup);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfItemGroupID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemcategorycode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemgroupcode);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemCategory:
                                    {
                                        if (varSearchComponent[2].ToString() == txtItemcategorycode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfItemCategoryID);
                                            varControlArrayList.Add(txtItemcategorycode);
                                            varControlArrayList.Add(txtItemcategory);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfItemCategoryID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ChkSalespersoncombination);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemcategorycode);
                                            }
                                        }

                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem:
                                    {
                                        if (varSearchComponent[2].ToString() == txtItemcodefrom.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfItemFromID);
                                            varControlArrayList.Add(txtItemcodefrom);
                                            varControlArrayList.Add(txtItemfrom);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            if (hdfItemFromID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemgroupcode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemcodefrom);
                                            }
                                        }

                                        if (varSearchComponent[2].ToString() == txtItemcodeto.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfItemToID);
                                            varControlArrayList.Add(txtItemcodeto);
                                            varControlArrayList.Add(txtItemto);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            if (hdfItemToID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalespersoncodefrom);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemcodeto);
                                            }
                                        }

                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdSaleTargetDetailInformation.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdSaleTargetDetailInformation_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdSaleTargetDetailInformation_ItemCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_ItemID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_ItemCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_Item].Controls[0] as TextBox);

                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_UOMID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_UOMCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_UOM].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_DecimalAllowed].Controls[0] as CheckBox);

                                                    if (((e1.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_DecimalAllowed].Controls[0] as CheckBox).Checked == true)
                                                    {
                                                        ((e1.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_TargetQuantity].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 2;
                                                        ((e1.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_TargetQuantity].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = false;
                                                    }
                                                    else
                                                    {
                                                        //((e1.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_TargetQuantity].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 0;
                                                        //((e1.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_TargetQuantity].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = true;
                                                    }

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                                    hdfSearchComponent.Value = "";

                                                    if (((e1.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_ItemID].Controls[0] as RadNumericTextBox).Text != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_TargetQuantity].Controls[0] as RadNumericTextBox));
                                                    }
                                                    else
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_ItemCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_Item].Controls[0] as TextBox));
                                                        }
                                                    }
                                                }
                                                Session["grdSaleTargetDetailInformation_Row"] = null;
                                            }
                                        }

                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee:
                                    {
                                        if (varSearchComponent[2].ToString() == txtSalespersoncodefrom.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfSalesPersonFromID);
                                            varControlArrayList.Add(txtSalespersoncodefrom);
                                            varControlArrayList.Add(txtSalespersonfrom);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfSalesPersonFromID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalespersoncodeto);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalespersoncodefrom);
                                            }
                                        }

                                        if (varSearchComponent[2].ToString() == txtSalespersoncodeto.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfSalesPersonToID);
                                            varControlArrayList.Add(txtSalespersoncodeto);
                                            varControlArrayList.Add(txtSalespersonto);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfSalesPersonFromID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ChkSalesorganizationcombination);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalespersoncodeto);
                                            }
                                        }

                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdSaleTargetDetailInformation.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdSaleTargetDetailInformation_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdSaleTargetDetailInformation_SalesPersonEmployeeCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_SalesPersonEmployeeID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_SalesPersonEmployeeCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_SalesPersonEmployee].Controls[0] as TextBox);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    hdfSearchComponent.Value = "";

                                                    if (((e1.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_SalesPersonEmployeeID].Controls[0] as RadNumericTextBox).Text != "")
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_ItemCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_ItemCode].Controls[0] as TextBox));
                                                        }
                                                    }
                                                    else
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_SalesPersonEmployeeCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_SalesPersonEmployee].Controls[0] as TextBox));
                                                        }
                                                    }
                                                }
                                                Session["grdSaleTargetDetailInformation_Row"] = null;
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization:
                                    {
                                        if (varSearchComponent[2].ToString() == txtSalesorganizationcode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfSalesOrganizationID);
                                            varControlArrayList.Add(txtSalesorganizationcode);
                                            varControlArrayList.Add(txtSalesorganization);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfSalesOrganizationID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesorganizationcode);
                                            }
                                        }

                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdSaleTargetDetailInformation.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdSaleTargetDetailInformation_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdSaleTargetDetailInformation_SalesOrganizationCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_SalesOrganizationID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_SalesOrganizationCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_SalesOrganization].Controls[0] as TextBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.Two);
                                                    hdfSearchComponent.Value = "";
                                                    if ((((e1.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_SalesOrganizationID].Controls[0] as RadNumericTextBox).Text) != "")
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_SalesPersonEmployeeCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_SalesPersonEmployee].Controls[0] as TextBox));
                                                        }
                                                    }
                                                    else
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_SalesOrganizationCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_SalesOrganization].Controls[0] as TextBox));
                                                        }
                                                    }
                                                }
                                                Session["grdSaleTargetDetailInformation_Row"] = null;
                                            }
                                        }
                                    }
                                    break;


                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom:
                                    {
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdSaleTargetDetailInformation.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdSaleTargetDetailInformation_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdSaleTargetDetailInformation_UOMCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_UOMID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_UOMCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_UOM].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_DecimalAllowed].Controls[0] as CheckBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                    hdfSearchComponent.Value = "";
                                                    if ((((e1.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_UOMID].Controls[0] as RadNumericTextBox).Text) != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_TargetQuantity].Controls[0] as RadNumericTextBox));
                                                    }
                                                    else
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_UOMCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_UOM].Controls[0] as TextBox));
                                                        }
                                                    }
                                                    if (((e1.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_DecimalAllowed].Controls[0] as CheckBox).Checked == true)
                                                    {
                                                        ((e1.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_TargetQuantity].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 2;
                                                        ((e1.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_TargetQuantity].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = false;
                                                    }
                                                    else
                                                    {
                                                        ((e1.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_TargetQuantity].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 0;
                                                        ((e1.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_TargetQuantity].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = true;
                                                    }
                                                }
                                                Session["grdSaleTargetDetailInformation_Row"] = null;
                                            }
                                        }
                                    }
                                    break;


                            }
                        }
                        Session[BL_Common.Common.Const_Search_Component_Session] = null;
                        hdfSoftwareSubComponentID.Value = "";
                        break;
                    }
            }
        }

        protected void dsCurrencyID_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(dsCurrencyID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency, true);
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsCurrencyID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency, true);
        }

        protected void grdSaleTargetDetailInformation_ItemCommand(object source, GridCommandEventArgs e)
        {
            //$$$ If New row or exiting row information confirmed by user
            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset(e, BL_Common.Common.Enum_Operation_Button.Search);
                if (e.CommandName == RadGrid.DeleteCommandName || e.CommandName == RadGrid.PerformInsertCommandName)
                {
                    //BL_Common.Grid_Common_Function.Set_Serial_Number((Session["SD_TSalesTarget_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TSalesTarget_Detail], pconst_grdSaleTargetDetailInformation_Edit, pconst_grdSaleTargetDetailInformation_Delete, pconst_grdSaleTargetDetailInformation_SerialNo);
                }
                ViewState["Enable_Edit_Delete_Column"] = true;
            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                Session["SD_TSalesTarget_Detail_DataSet"] = null;
                Session["SD_TSalesTarget_Detail_DataSet"] = (Session["SD_TSalesTarget_Detail_DataSet_Original"] as DataSet).Copy();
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
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdSaleTargetDetailInformation, true) == false)
                    {
                        e.Canceled = true;
                    }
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
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdSaleTargetDetailInformation_Row"];

                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        if (varGridSearchComponent[3] == HttpUtility.UrlEncode(pconst_grdSaleTargetDetailInformation_SalesOrganizationCode.ToString()))
                        {
                            txtSalesOrganizationCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_SalesOrganizationCode].Controls[0] as TextBox), e);
                        }
                    }
                    else
                    {
                        if (varGridSearchComponent[3] == HttpUtility.UrlEncode(pconst_grdSaleTargetDetailInformation_SalesOrganization.ToString()))
                        {
                            txtSalesOrganizationCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_SalesOrganization].Controls[0] as TextBox), e);
                        }
                    }

                }

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdSaleTargetDetailInformation_Row"];

                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        if (varGridSearchComponent[3] == HttpUtility.UrlEncode(pconst_grdSaleTargetDetailInformation_SalesPersonEmployeeCode.ToString()))
                        {
                            txtSalesPersonCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_SalesPersonEmployeeCode].Controls[0] as TextBox), e);
                        }
                    }
                    else
                    {
                        if (varGridSearchComponent[3] == HttpUtility.UrlEncode(pconst_grdSaleTargetDetailInformation_SalesPersonEmployee.ToString()))
                        {
                            txtSalesPersonCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_SalesPersonEmployee].Controls[0] as TextBox), e);
                        }
                    }
                }

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdSaleTargetDetailInformation_Row"];

                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        if (varGridSearchComponent[3] == HttpUtility.UrlEncode(pconst_grdSaleTargetDetailInformation_UOMCode.ToString()))
                        {
                            txtUOMCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_UOMCode].Controls[0] as TextBox), e);
                        }
                    }
                    else
                    {
                        if (varGridSearchComponent[3] == HttpUtility.UrlEncode(pconst_grdSaleTargetDetailInformation_UOM.ToString()))
                        {
                            txtUOMCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_UOM].Controls[0] as TextBox), e);
                        }
                    }
                }

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdSaleTargetDetailInformation_Row"];

                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        if (varGridSearchComponent[3] == HttpUtility.UrlEncode(pconst_grdSaleTargetDetailInformation_CustomerCode.ToString()))
                        {
                            txtCustomerCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_CustomerCode].Controls[0] as TextBox), e);
                        }
                    }
                    else
                    {
                        if (varGridSearchComponent[3] == HttpUtility.UrlEncode(pconst_grdSaleTargetDetailInformation_CustomerCode.ToString()))
                        {
                            txtCustomerCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_CustomerCode].Controls[0] as TextBox), e);
                        }
                    }
                }

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdSaleTargetDetailInformation_Row"];

                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        if (varGridSearchComponent[3] == HttpUtility.UrlEncode(pconst_grdSaleTargetDetailInformation_ItemCode.ToString()))
                        {
                            txtItemCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_ItemCode].Controls[0] as TextBox), e);
                        }
                    }
                    else
                    {
                        if (varGridSearchComponent[3] == HttpUtility.UrlEncode(pconst_grdSaleTargetDetailInformation_ItemCode.ToString()))
                        {
                            txtItemCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_ItemCode].Controls[0] as TextBox), e);
                        }
                    }
                }
            }
        }

        protected void grdSaleTargetDetailInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    Session["grdSaleTargetDetailInformation_Row"] = e;

                    ((e.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_SalesOrganizationCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_SalesOrganizationCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtSalesOrganizationCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, ((e.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_SalesOrganizationCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdSaleTargetDetailInformation_SalesOrganizationCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdSaleTargetDetailInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_SalesPersonEmployeeCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_SalesPersonEmployeeCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtSalesPersonCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, ((e.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_SalesPersonEmployeeCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdSaleTargetDetailInformation_SalesPersonEmployeeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdSaleTargetDetailInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_UOMCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_UOMCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtUOMCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.Two, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, ((e.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_UOMCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdSaleTargetDetailInformation_UOMCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdSaleTargetDetailInformation.ID);

                }
                else
                {
                    Session["grdSaleTargetDetailInformation_Row"] = e;

                    ((e.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_SalesOrganization].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_SalesOrganization].Controls[0] as TextBox).TextChanged += new EventHandler(txtSalesOrganizationCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, ((e.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_SalesOrganization].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdSaleTargetDetailInformation_SalesOrganization.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdSaleTargetDetailInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_SalesPersonEmployee].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_SalesPersonEmployee].Controls[0] as TextBox).TextChanged += new EventHandler(txtSalesPersonCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, ((e.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_SalesPersonEmployee].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdSaleTargetDetailInformation_SalesPersonEmployee.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdSaleTargetDetailInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_UOM].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_UOM].Controls[0] as TextBox).TextChanged += new EventHandler(txtUOMCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.Two, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, ((e.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_UOM].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdSaleTargetDetailInformation_UOM.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdSaleTargetDetailInformation.ID);

                }
                ((e.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_CustomerCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_CustomerCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtCustomerCode_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdSaleTargetDetailInformation.Columns[pconst_grdSaleTargetDetailInformation_ColIndex_Customer].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, ((e.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_CustomerCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdSaleTargetDetailInformation_CustomerCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdSaleTargetDetailInformation.ID);

                ((e.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_ItemCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_ItemCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtItemCode_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, ((e.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_ItemCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdSaleTargetDetailInformation_ItemCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdSaleTargetDetailInformation.ID);
            }
        }

        protected void txtSalesOrganizationCode_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null;
            System.Text.StringBuilder strModalWin = new System.Text.StringBuilder();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdSaleTargetDetailInformation_SalesOrganizationCode.ToString()), out My_DataRow);

            (varGridEditableItem[pconst_grdSaleTargetDetailInformation_SalesOrganizationID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdSaleTargetDetailInformation_SalesOrganizationCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdSaleTargetDetailInformation_SalesOrganization].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            if (((varGridEditableItem[pconst_grdSaleTargetDetailInformation_SalesOrganizationID].Controls[0] as RadNumericTextBox).Text) != "")
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSaleTargetDetailInformation_SalesPersonEmployeeCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSaleTargetDetailInformation_SalesPersonEmployee].Controls[0] as TextBox));
                }
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSaleTargetDetailInformation_SalesOrganizationCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSaleTargetDetailInformation_SalesOrganization].Controls[0] as TextBox));
                }
            }
            ViewState["SearchComponentButtonClicked"] = false;
            hdfSearchComponent.Value = "";
        }

        protected void txtSalesPersonCode_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null;
            System.Text.StringBuilder strModalWin = new System.Text.StringBuilder();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdSaleTargetDetailInformation_SalesPersonEmployeeCode.ToString()), out My_DataRow);

            (varGridEditableItem[pconst_grdSaleTargetDetailInformation_SalesPersonEmployeeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdSaleTargetDetailInformation_SalesPersonEmployeeCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdSaleTargetDetailInformation_SalesPersonEmployee].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            if (((varGridEditableItem[pconst_grdSaleTargetDetailInformation_SalesPersonEmployeeID].Controls[0] as RadNumericTextBox).Text) != "")
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSaleTargetDetailInformation_ItemCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSaleTargetDetailInformation_ItemCode].Controls[0] as TextBox));
                }
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSaleTargetDetailInformation_SalesPersonEmployeeCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSaleTargetDetailInformation_SalesPersonEmployee].Controls[0] as TextBox));
                }
            }
            ViewState["SearchComponentButtonClicked"] = false;
            hdfSearchComponent.Value = "";
        }

        protected void txtUOMCode_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null;
            System.Text.StringBuilder strModalWin = new System.Text.StringBuilder();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            // Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdSaleTargetDetailInformation_UOMCode.ToString()), out My_DataRow);
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdSaleTargetDetailInformation_UOMCode.ToString()), out My_DataRow,
                    (sender as TextBox).Text.Trim(), ((varGridEditableItem[pconst_grdSaleTargetDetailInformation_ItemID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdSaleTargetDetailInformation_ItemID].Controls[0] as RadNumericTextBox).Text), false, true, BL_Common.Common.Enum_SituationID.None);
            (varGridEditableItem[pconst_grdSaleTargetDetailInformation_UOMID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdSaleTargetDetailInformation_UOMCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdSaleTargetDetailInformation_UOM].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            (varGridEditableItem[pconst_grdSaleTargetDetailInformation_DecimalAllowed].Controls[0] as CheckBox).Text = My_DataRow["DecimalAllowed"].ToString();

            if ((varGridEditableItem[pconst_grdSaleTargetDetailInformation_DecimalAllowed].Controls[0] as CheckBox).Checked == true)
            {
                (varGridEditableItem[pconst_grdSaleTargetDetailInformation_TargetQuantity].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 2;
                (varGridEditableItem[pconst_grdSaleTargetDetailInformation_TargetQuantity].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = false;
            }
            else
            {
                (varGridEditableItem[pconst_grdSaleTargetDetailInformation_TargetQuantity].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 0;
                (varGridEditableItem[pconst_grdSaleTargetDetailInformation_TargetQuantity].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = true;
            }

            if (((varGridEditableItem[pconst_grdSaleTargetDetailInformation_UOMID].Controls[0] as RadNumericTextBox).Text) != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSaleTargetDetailInformation_TargetQuantity].Controls[0] as RadNumericTextBox));
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSaleTargetDetailInformation_UOMCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSaleTargetDetailInformation_UOM].Controls[0] as TextBox));
                }
            }
            ViewState["SearchComponentButtonClicked"] = false;
            hdfSearchComponent.Value = "";
        }

        protected void txtCustomerCode_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            System.Text.StringBuilder strModalWin = new System.Text.StringBuilder();

            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdSaleTargetDetailInformation_CustomerCode.ToString()), out My_DataRow);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, (sender as TextBox).Text.Trim(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdSaleTargetDetailInformation_CustomerCode.ToString()), out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, (sender as TextBox).Text.Trim(), false, false, true, 0, 0, (byte)BL_Common.Common.Enum_Auto_sd_natureofbusiness.Trader_Sale);
            (varGridEditableItem[pconst_grdSaleTargetDetailInformation_CustomerID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdSaleTargetDetailInformation_CustomerCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdSaleTargetDetailInformation_Customer].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            if (((varGridEditableItem[pconst_grdSaleTargetDetailInformation_CustomerID].Controls[0] as RadNumericTextBox).Text) != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSaleTargetDetailInformation_ItemCode].Controls[0] as TextBox));
                BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session,grdSaleTargetDetailInformation, (varGridEditableItem[pconst_grdSaleTargetDetailInformation_CustomerCode].Controls[0] as TextBox).Text, (varGridEditableItem[pconst_grdSaleTargetDetailInformation_Customer].Controls[0] as TextBox).Text);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSaleTargetDetailInformation_CustomerCode].Controls[0] as TextBox));
            }
            ViewState["SearchComponentButtonClicked"] = false;
            hdfSearchComponent.Value = "";
        }

        protected void txtItemCode_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null;
            System.Text.StringBuilder strModalWin = new System.Text.StringBuilder();

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Seven, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdSaleTargetDetailInformation_ItemCode.ToString()), out My_DataRow);

            (varGridEditableItem[pconst_grdSaleTargetDetailInformation_ItemID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdSaleTargetDetailInformation_ItemCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdSaleTargetDetailInformation_Item].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            (varGridEditableItem[pconst_grdSaleTargetDetailInformation_UOMID].Controls[0] as RadNumericTextBox).Text = My_DataRow["BaseUOMID"].ToString();
            (varGridEditableItem[pconst_grdSaleTargetDetailInformation_UOMCode].Controls[0] as TextBox).Text = My_DataRow["BaseUOMCode"].ToString();
            (varGridEditableItem[pconst_grdSaleTargetDetailInformation_UOM].Controls[0] as TextBox).Text = My_DataRow["BaseUOM"].ToString();
            (varGridEditableItem[pconst_grdSaleTargetDetailInformation_DecimalAllowed].Controls[0] as CheckBox).Text = My_DataRow["DecimalAllowed"].ToString();

            if ((varGridEditableItem[pconst_grdSaleTargetDetailInformation_DecimalAllowed].Controls[0] as CheckBox).Checked == true)
            {
                (varGridEditableItem[pconst_grdSaleTargetDetailInformation_TargetQuantity].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 2;
                (varGridEditableItem[pconst_grdSaleTargetDetailInformation_TargetQuantity].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = false;
            }
            else
            {
                //(varGridEditableItem[pconst_grdSaleTargetDetailInformation_TargetQuantity].Controls[0] as RadTextBox).NumberFormat.DecimalDigits = 0;
                //(varGridEditableItem[pconst_grdSaleTargetDetailInformation_TargetQuantity].Controls[0] as RadTextBox).Text.AllowRunding = true;
                //(varGridEditableItem[pconst_grdSaleTargetDetailInformation_TargetQuantity].Controls[0] as RadTextBox).Text = "0";
            }

            if (((varGridEditableItem[pconst_grdSaleTargetDetailInformation_ItemID].Controls[0] as RadNumericTextBox).Text) != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSaleTargetDetailInformation_TargetQuantity].Controls[0] as RadNumericTextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSaleTargetDetailInformation_ItemCode].Controls[0] as TextBox));
            }
            ViewState["SearchComponentButtonClicked"] = false;
            hdfSearchComponent.Value = "";
        }

        protected void grdSaleTargetDetailInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdSaleTargetDetailInformation, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdSaleTargetDetailInformation, e, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    if (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdSaleTargetDetailInformation, e, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (item[pconst_grdSaleTargetDetailInformation_CustomerCode].Controls[0] as TextBox), (item[pconst_grdSaleTargetDetailInformation_Remark1].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdSaleTargetDetailInformation, e, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (item[pconst_grdSaleTargetDetailInformation_CustomerCode].Controls[0] as TextBox), (item[pconst_grdSaleTargetDetailInformation_Remark].Controls[0] as TextBox));
                    }
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdSaleTargetDetailInformation, e, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (item[pconst_grdSaleTargetDetailInformation_CustomerCode].Controls[0] as TextBox), (item[pconst_grdSaleTargetDetailInformation_Remark].Controls[0] as TextBox));
                }

                if ((item[pconst_grdSaleTargetDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    (item[pconst_grdSaleTargetDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
                }

                if (Convert.ToInt32((item[pconst_grdSaleTargetDetailInformation_ItemID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdSaleTargetDetailInformation_ItemID].Controls[0] as RadNumericTextBox).Text) != 0)
                {
                    if ((objLogin_Information.MultiLanguageSupported == true))
                    {
                        (item[pconst_grdSaleTargetDetailInformation_UOMCode].Controls[0] as TextBox).ReadOnly = false;
                        (item[pconst_grdSaleTargetDetailInformation_UOM].Controls[0] as TextBox).ReadOnly = true;
                    
                    }
                    else
                    {
                        (item[pconst_grdSaleTargetDetailInformation_UOM].Controls[0] as TextBox).ReadOnly = false;
                    }
                }
                else
                {
                    if ((objLogin_Information.MultiLanguageSupported == true))
                    {
                        (item[pconst_grdSaleTargetDetailInformation_UOMCode].Controls[0] as TextBox).ReadOnly = true;
                        (item[pconst_grdSaleTargetDetailInformation_UOMCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                        (item[pconst_grdSaleTargetDetailInformation_UOM].Controls[0] as TextBox).ReadOnly = true;
                        (item[pconst_grdSaleTargetDetailInformation_UOM].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    
                    }
                    else
                    {
                        (item[pconst_grdSaleTargetDetailInformation_UOM].Controls[0] as TextBox).ReadOnly = true;
                        (item[pconst_grdSaleTargetDetailInformation_UOM].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    }

                }
                
                if ((objLogin_Information.MultiLanguageSupported == true))
                {
                    grdSaleTargetDetailInformation.Columns[pconst_grdSaleTargetDetailInformation_ColIndex_SalesOrganization].HeaderStyle.Font.Italic = true;
                    (item[pconst_grdSaleTargetDetailInformation_SalesOrganization].Controls[0] as TextBox).ReadOnly = true;
                    grdSaleTargetDetailInformation.Columns[pconst_grdSaleTargetDetailInformation_ColIndex_SalesPerson].HeaderStyle.Font.Italic = true;
                    (item[pconst_grdSaleTargetDetailInformation_SalesPersonEmployee].Controls[0] as TextBox).ReadOnly = true;
                }
                else
                {
                    grdSaleTargetDetailInformation.Columns[pconst_grdSaleTargetDetailInformation_ColIndex_SalesOrganization].HeaderStyle.Font.Italic = false;
                    (item[pconst_grdSaleTargetDetailInformation_SalesOrganization].Controls[0] as TextBox).ReadOnly = false;
                    grdSaleTargetDetailInformation.Columns[pconst_grdSaleTargetDetailInformation_ColIndex_SalesPerson].HeaderStyle.Font.Italic = false;
                    (item[pconst_grdSaleTargetDetailInformation_SalesPersonEmployee].Controls[0] as TextBox).ReadOnly = false;
                }
                (item[pconst_grdSaleTargetDetailInformation_Item].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdSaleTargetDetailInformation_Item].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdSaleTargetDetailInformation_Customer].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdSaleTargetDetailInformation_Item].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdSaleTargetDetailInformation_AmendmentNo].Controls[0] as RadNumericTextBox).ReadOnly = true;
                (item[pconst_grdSaleTargetDetailInformation_CurrencyID].Controls[0] as RadComboBox).Enabled = false;

                //(item[pconst_grdSaleTargetDetailInformation_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdSaleTargetDetailInformation_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdSaleTargetDetailInformation_ModificationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdSaleTargetDetailInformation_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdSaleTargetDetailInformation_AmendmentNo].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdSaleTargetDetailInformation_AmendmentNo].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdSaleTargetDetailInformation_TargetQuantity, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdSaleTargetDetailInformation_TargetRevenue, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);

                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces,Session, false, (e.Item as GridEditableItem), grdSaleTargetDetailInformation, pconst_grdSaleTargetDetailInformation_AmendmentNo, pconst_grdSaleTargetDetailInformation_TargetQuantity, pconst_grdSaleTargetDetailInformation_TargetRevenue, pconst_grdSaleTargetDetailInformation_CreationDate, pconst_grdSaleTargetDetailInformation_ModificationDate);
            }

            if (e.Item is GridCommandItem)
            {
                //if (objLogin_Information.MultiLanguageSupported == true)
                //{
                //    hdfFixedColumnText1.Value = pconst_grdSaleTargetDetailInformation_CustomerCode + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                //}
                //else
                //{
                //    hdfFixedColumnText1.Value = pconst_grdSaleTargetDetailInformation_CustomerCode + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                //}

                //BL_Common.MultiLanguage.Get_OtherLanguage_DetailText(Session, (ViewState["SD_TSalesTarget_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], (e.Item as GridCommandItem), (byte)BL_Common.Common.Auto_Commom_ControlState.Zero);

                hdfFixedColumnText1.Value = pconst_grdSaleTargetDetailInformation_CustomerCode + "," + pconst_grdSaleTargetDetailInformation_Customer + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            }
        }

        protected void grdSaleTargetDetailInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdSaleTargetDetailInformation.DataSource = (DataSet)Session["SD_TSalesTarget_Detail_DataSet"];
            }
        }

        protected void grdSaleTargetDetailInformation_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            if ((grdSaleTargetDetailInformation.EditItems.Count != 0) || (grdSaleTargetDetailInformation.MasterTableView.IsItemInserted == true))
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                e.Canceled = true;
                return;
            }

            ViewState["Set_Edit_Delete_Column"] = true;
            grdSaleTargetDetailInformation.Rebind();
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdSaleTargetDetailInformation);
        }
        protected void grdSaleTargetDetailInformation_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                if (Session["SD_TSalesTarget_Detail_DataSet"] != null)
                {
                    for (int i = 0; i < grdSaleTargetDetailInformation.Items.Count; i++)
                    {
                        BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdSaleTargetDetailInformation, (Session["SD_TSalesTarget_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_TSalesTarget_Detail], pconst_grdSaleTargetDetailInformation_Edit, pconst_grdSaleTargetDetailInformation_Delete, i);
                    }
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces,Session, false, null, grdSaleTargetDetailInformation, pconst_grdSaleTargetDetailInformation_AmendmentNo, pconst_grdSaleTargetDetailInformation_TargetQuantity, pconst_grdSaleTargetDetailInformation_TargetRevenue, pconst_grdSaleTargetDetailInformation_CreationDate, pconst_grdSaleTargetDetailInformation_ModificationDate);
        }

        protected void txtYearcode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow;
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCalendar, txtYearcode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtYearcode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, 0, txtYearcode.Text.Trim(), BL_Common.Common.Enum_Auto_Common_CalendarType.Sales, objLogin_Information.NullDate, BL_Common.Common.Enum_SituationID.None);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCalendar, txtYearcode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtYearcode.ID, out My_DataRow);
            
            hdfYearID.Value = My_DataRow["ID"].ToString();
            txtYearcode.Text = My_DataRow["Code"].ToString();
            txtYear.Text = My_DataRow["Description"].ToString();
            ViewState["Old_YearID"] = My_DataRow["ID"].ToString();

            ViewState["ImageButtonClicked"] = false;

            if (My_DataRow["ID"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPeriodcode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtYearcode);
                hdfPeriodID.Value = "";
                txtPeriodcode.Text = "";
                txtPeriod.Text = "";
            }
        }

        protected void imgbtnYear_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtYearcode_TextChanged(sender, e);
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

        protected void cmbNumberingType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                txtNumberingDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                Set_Numbering_System_ViewState();
            }
        }

        protected void txtCustomergroupcode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomerGroup, txtCustomergroupcode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomergroupcode.ID, out My_DataRow);
            hdfCustomerGroupID.Value = My_DataRow["ID"].ToString();
            txtCustomergroupcode.Text = My_DataRow["Code"].ToString();
            txtCustomergroup.Text = My_DataRow["Description"].ToString();

            if (hdfCustomerGroupID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomercategorycode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomergroupcode);
            }
            ViewState["ImageButtonClicked"] = false;
        }

        protected void imgbtnCustomergroup_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomergroupcode_TextChanged(sender, e);
        }

        protected void txtCustomercategorycode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomerCategory, txtCustomercategorycode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomercategorycode.ID, out My_DataRow);
            hdfCustomerCategoryID.Value = My_DataRow["ID"].ToString();
            txtCustomercategorycode.Text = My_DataRow["Code"].ToString();
            txtCustomercategory.Text = My_DataRow["Description"].ToString();

            if (hdfCustomerCategoryID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ChkGenerateitemcombination);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomercategorycode);
            }
            ViewState["ImageButtonClicked"] = false;
        }

        protected void imgbtnCustomercategory_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomercategorycode_TextChanged(sender, e);
        }

        protected void txtCustomercodefrom_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, txtCustomercodefrom.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomercodefrom.ID, out My_DataRow);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtCustomercodefrom.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomercodefrom.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtCustomercodefrom.Text.Trim(), false, false, true, 0, 0, (byte)BL_Common.Common.Enum_Auto_sd_natureofbusiness.Trader_Sale);
            hdfCustomerFromID.Value = My_DataRow["ID"].ToString();
            txtCustomercodefrom.Text = My_DataRow["Code"].ToString();
            txtCustomerfrom.Text = My_DataRow["Description"].ToString();

            if (hdfCustomerFromID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomercodeto);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomercodefrom);
            }
            ViewState["ImageButtonClicked"] = false;
        }

        protected void imgbtnCustomerfrom_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomercodefrom_TextChanged(sender, e);
        }

        protected void txtCustomercodeto_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, txtCustomercodeto.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomercodeto.ID, out My_DataRow);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtCustomercodeto.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomercodeto.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtCustomercodeto.Text.Trim(), false, false, true, 0, 0, (byte)BL_Common.Common.Enum_Auto_sd_natureofbusiness.Trader_Sale);
            hdfCustomerToID.Value = My_DataRow["ID"].ToString();
            txtCustomercodeto.Text = My_DataRow["Code"].ToString();
            txtCustomerto.Text = My_DataRow["Description"].ToString();

            if (hdfCustomerToID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomergroupcode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomercodeto);
            }
            ViewState["ImageButtonClicked"] = false;
        }

        protected void imgbtnCustomerto_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomercodeto_TextChanged(sender, e);
        }

        protected void txtItemgroupcode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemGroup, txtItemgroupcode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtItemgroupcode.ID, out My_DataRow);
            hdfItemGroupID.Value = My_DataRow["ID"].ToString();
            txtItemgroupcode.Text = My_DataRow["Code"].ToString();
            txtItemgroup.Text = My_DataRow["Description"].ToString();

            if (hdfItemGroupID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemcategorycode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemgroupcode);
            }
            ViewState["ImageButtonClicked"] = false;
        }

        protected void imgbtnItemgroup_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtItemgroupcode_TextChanged(sender, e);
        }

        protected void txtItemcategorycode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemCategory, txtItemcategorycode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtItemcategorycode.ID, out My_DataRow);
            hdfItemCategoryID.Value = My_DataRow["ID"].ToString();
            txtItemcategorycode.Text = My_DataRow["Code"].ToString();
            txtItemcategory.Text = My_DataRow["Description"].ToString();

            if (hdfItemCategoryID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ChkSalespersoncombination);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemcategorycode);
            }
            ViewState["ImageButtonClicked"] = false;
        }

        protected void imgbtnItemcategory_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtItemcategorycode_TextChanged(sender, e);
        }

        protected void txtItemcodefrom_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, txtItemcodefrom.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtItemcodefrom.ID, out My_DataRow);
            hdfItemFromID.Value = My_DataRow["ID"].ToString();
            txtItemcodefrom.Text = My_DataRow["Code"].ToString();
            txtItemfrom.Text = My_DataRow["Description"].ToString();

            if (hdfItemFromID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemcodeto);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemcodefrom);
            }
            ViewState["ImageButtonClicked"] = false;
        }

        protected void imgbtnItemcodefrom_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtItemcodefrom_TextChanged(sender, e);
        }

        protected void txtItemcodeto_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, txtItemcodeto.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtItemcodeto.ID, out My_DataRow);
            hdfItemToID.Value = My_DataRow["ID"].ToString();
            txtItemcodeto.Text = My_DataRow["Code"].ToString();
            txtItemto.Text = My_DataRow["Description"].ToString();

            if (hdfItemToID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalespersoncodefrom);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemgroupcode);
            }
            ViewState["ImageButtonClicked"] = false;
        }

        protected void imgbtnItemto_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtItemcodeto_TextChanged(sender, e);
        }

        protected void txtSalespersoncodefrom_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, txtSalespersoncodefrom.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSalespersoncodefrom.ID, out My_DataRow);
            hdfSalesPersonFromID.Value = My_DataRow["ID"].ToString();
            txtSalespersoncodefrom.Text = My_DataRow["Code"].ToString();
            txtSalespersonfrom.Text = My_DataRow["Description"].ToString();

            if (hdfSalesPersonFromID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalespersoncodeto);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalespersoncodefrom);
            }
            ViewState["ImageButtonClicked"] = false;
        }

        protected void imgbtnSalespersonfrom_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSalespersoncodefrom_TextChanged(sender, e);
        }

        protected void txtSalespersoncodeto_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, txtSalespersoncodeto.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSalespersoncodeto.ID, out My_DataRow);
            hdfSalesPersonToID.Value = My_DataRow["ID"].ToString();
            txtSalespersoncodeto.Text = My_DataRow["Code"].ToString();
            txtSalespersonto.Text = My_DataRow["Description"].ToString();

            if (hdfSalesPersonToID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ChkSalesorganizationcombination);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalespersoncodeto);
            }
            ViewState["ImageButtonClicked"] = false;
        }

        protected void imgbtnSalespersonto_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSalespersoncodeto_TextChanged(sender, e);
        }

        protected void txtSalesorganizationcode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, txtSalesorganizationcode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSalesorganizationcode.ID, out My_DataRow);
            hdfSalesOrganizationID.Value = My_DataRow["ID"].ToString();
            txtSalesorganizationcode.Text = My_DataRow["Code"].ToString();
            txtSalesorganization.Text = My_DataRow["Description"].ToString();

            if (hdfSalesOrganizationID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesorganizationcode);
            }
            ViewState["ImageButtonClicked"] = false;
        }

        protected void imgbtnSalesorganization_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSalesorganizationcode_TextChanged(sender, e);
        }

        protected void txtDocumentno_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToBoolean(ViewState["ImageButtonClicked"]) == true)
            {
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesTarget, txtDocumentno.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDocumentno.ID, out My_DataRow,0, objLogin_Information.LoginReferenceID, 0, txtDocumentno.Text, BL_Common.Common.Enum_SituationID.One);
                ViewState["ImageButtonClicked"] = false;
                if (My_DataRow["TransactionNumber"].ToString() != "")
                {
                    txtDocumentno.Text = My_DataRow["TransactionNumber"].ToString();
                    ViewState["Search_From_TextChange"] = true;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentno);
                    btnSearch_Click(sender, e);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentdate);
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentdate);
            }
        }

        protected void imgbntnDocumentno_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDocumentno_TextChanged(sender, e);
        }

        protected void txtPeriodcode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow = null;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCalendarDetail, txtPeriodcode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPeriodcode.ID, out My_DataRow, Convert.ToInt32(hdfYearID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfYearID.Value), txtPeriodcode.Text.Trim(), 0);
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCalendarDetail, txtPeriodcode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPeriodcode.ID, out My_DataRow, Convert.ToInt32(hdfYearID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfYearID.Value), txtPeriodcode.Text.Trim(), 0);
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCalendarDetail, txtPeriodcode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPeriodcode.ID, out My_DataRow);
            hdfPeriodID.Value = My_DataRow["ID"].ToString();
            txtPeriodcode.Text = My_DataRow["Code"].ToString();
            txtPeriod.Text = My_DataRow["Description"].ToString();

            if (hdfPeriodID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentno);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPeriodcode);
            }
            ViewState["ImageButtonClicked"] = false;
        }

        protected void imgbtnPeriod_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPeriodcode_TextChanged(sender, e);
        }
        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        //>>


        protected void calDocumentdate_SelectionChanged(object sender, EventArgs e)
        {
            //pceDocumentdate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, calDocumentdate.SelectedDate.ToShortDateString()));
            if (dtpDocumentdate.SelectedDate == null)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentdate);
            }
            else if (dtpEntrydate.SelectedDate == null)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntrydate);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
            }
        }

        protected void calEntrydate_SelectionChanged(object sender, EventArgs e)
        {
            //pceEntrydate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, calEntrydate.SelectedDate.ToShortDateString()));

            if (dtpEntrydate.SelectedDate == null)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntrydate);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
            }
        }

        protected void ValidateSelectedDate_TextChanged(object sender, EventArgs e)
        {
            try
            {
                System.DateTime varSelectedDate;
                if (System.DateTime.TryParse(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   false, (sender as TextBox).Text), out varSelectedDate) == false)
                {
                    (sender as TextBox).Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                }
                else
                {
                    (sender as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, Convert.ToDateTime(varSelectedDate).ToShortDateString());
                    //Set_Calendar_Property(sender as TextBox, varSelectedDate);
                    if (sender == dtpDocumentdate)
                    {
                        if (dtpDocumentdate.SelectedDate == null)
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentdate);
                        }
                        else if (dtpEntrydate.SelectedDate == null)
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntrydate);
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                        }
                    }
                    else if (sender == dtpEntrydate)
                    {
                        if (dtpEntrydate.SelectedDate == null)
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntrydate);
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                        }
                    }
                    //Set_Focus_To_Next_Control(sender as TextBox);
                }
            }
            catch
            {
                (sender as TextBox).Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                throw;
            }
        }

        //private void //Set_Calendar_Property(object sender, DateTime varDate)
        //{
        //    if ((sender as TextBox).ID == dtpDocumentdate.ID)
        //    {
        //        calDocumentdate.VisibleDate = varDate;
        //        calDocumentdate.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == dtpEntrydate.ID)
        //    {
        //        calEntrydate.VisibleDate = varDate;
        //        calEntrydate.SelectedDate = varDate;
        //    }
        //}
    }
}
