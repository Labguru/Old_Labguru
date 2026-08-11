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
using System.Net;
using System.Web.Script.Serialization;
using System.Text;
using System.IO;
using CrystalDecisions.CrystalReports.Engine;

namespace DentaSoft.HR
{
    public partial class pg_HR_TEmployeebenefits : System.Web.UI.Page
    {

        #region Varibles_Declaration

        const byte pconstDataSet_Table_TVoucher = 0;
        const byte pconstDataSet_Table_FI_aa_tjournalvoucherdetail = 0;

        //*** Changes required if module is different
        WS_MetaCube.WS_HR objWS_HR;
        WS_DentaSoft.WS_Account objWS_Account;
        WS_DentaSoft.WS_Reports objWS_Report;
        int pvarDataSet_RowCounter;

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvNumberingType.ErrorMessage = (ViewState["HR_TEmployeebenefits_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvVoucherno.ErrorMessage = (ViewState["HR_TEmployeebenefits_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvVoucherdate.ErrorMessage = (ViewState["HR_TEmployeebenefits_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvReferenceEntryDate.ErrorMessage = (ViewState["HR_TEmployeebenefits_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvVoucherType.ErrorMessage = (ViewState["HR_TEmployeebenefits_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString();
                rqfvOrganizationUnitCode.ErrorMessage = (ViewState["HR_TEmployeebenefits_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString();
                //$$$ If code generation setting is automatic.
                //*** Screen wise changes
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ErrorMsgSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button(((ViewState["HR_TEmployeebenefits_DataSet"] as DataSet) == null ? null : (ViewState["HR_TEmployeebenefits_DataSet"] as DataSet).Tables[pconstDataSet_Table_TVoucher]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NavigationButtonSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["HR_TEmployeebenefits_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["HR_TEmployeebenefits_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton, false);
                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                Sql_MyDataSet = (DataSet)ViewState["HR_TEmployeebenefits_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                ViewState["EmployeebenefitsID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["EmployeebenefitsID"].ToString();
                ViewState["ReferenceID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();
                ViewState["VoucherType"] = Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["TypeID"].ToString();
                cmbReportType.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["TypeID"].ToString();
                cmbReportType.Enabled = false;

                hdfOrganizationUnitID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                txtOrganizationUnitCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"].ToString();
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnit.Enabled = false;
                txtOrganizationUnit.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["OrganizationUnit"].ToString();
                hdfOUCalendarStartingDate.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["OUCalendarStartingDate"].ToString();

                cmbNumberingType.Items.Clear();
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeebenefits, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);

                cmbNumberingType.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["NumberingsystemDetailID"].ToString();
                cmbNumberingType.Enabled = false;
                Set_Numbering_System_ViewState();
                btnAccountEffect.Visible = true;
                txtNumberingType.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["NumberingsystemDetail"].ToString();
                txtVoucherno.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["Transactionnumber"].ToString();
                dtpVoucherdate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["TransactionDate"].ToString());
                dtpOperationalDate.Value = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["TransactionDate"]).ToString();

                txtReferenceEntryNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["ReferenceEntryNo"].ToString();
                dtpReferenceEntryDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["ReferenceEntryDate"].ToString());
                txtParticulars.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["Particulars"].ToString();
                ViewState["Set_Edit_Delete_Column"] = true;
                //*** Screen wise changes

                cmbMonth.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["Month"].ToString();

                txtBaseamount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["Amount"].ToString();


                cmbMonth.Enabled = false;



                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModificationDate.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();
                txtVoucherno1.ReadOnly = true;
                imgbtnVoucherNo1.Enabled = false;

                lblVoucher1.Font.Bold = false;
                txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows.Count.ToString();

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtVoucherno);
                Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeebenefits)] = null;

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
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
                Sql_MyDataSet = (DataSet)ViewState["HR_TEmployeebenefits_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                //Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["TypeID"] = cmbVoucherType.SelectedValue;
                if ((bool)ViewState["AutomaticNumberingSystem"] == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["Transactionnumber"] = txtVoucherno.Text.Trim();
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["TransactionDate"] = dtpVoucherdate.SelectedDate;
                Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["ReferenceEntryNo"] = txtReferenceEntryNumber.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["ReferenceEntryDate"] = dtpReferenceEntryDate.SelectedDate;
                Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["Particulars"] = txtParticulars.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["Month"] = cmbMonth.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["Amount"] = txtBaseamount.Text.Trim();

                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                ViewState["HR_TEmployeebenefits_DataSet"] = Sql_MyDataSet;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                varReturnVal = false;
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbVoucherType);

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
                Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter].Delete();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                varReturnVal = false;
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbVoucherType);

            }
            return varReturnVal;
        }
        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            try
            {
                //*** Screen wise changes
                ViewState["EmployeebenefitsID"] = 0;
                ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;
                ViewState["varBaseAmount"] = 0;
                // cmbVoucherType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                //cmbVoucherType.Enabled = true;
                btnAccountEffect.Visible = false;

                if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                {
                    Set_Default_Value_In_Controls();
                }
                else
                {
                    hdfOrganizationUnitID.Value = "";
                    txtOrganizationUnitCode.Text = "";
                    txtOrganizationUnit.Text = "";
                    txtNumberingType.Text = "";
                    hdfOUCalendarStartingDate.Value = "";
                    txtOrganizationUnitCode.ReadOnly = false;
                    imgbtnOrganizationUnit.Enabled = true;
                }
                cmbNumberingType.Items.Clear();
                cmbNumberingType.Enabled = true;

                txtNumberingType.Text = "";
                txtVoucherno.Text = "";
                txtReferenceEntryNumber.Text = "";
                txtParticulars.Text = "";
                txtBaseamount.Text = "";

                //*** Screen wise changes
                Set_Numbering_System_ViewState();

                dtpReferenceEntryDate.SelectedDate = null;
                dtpVoucherdate.SelectedDate = null;

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";
                ViewState["RefDocAmount"] = "";
                lblRecord.Text = "";
                txtRecord.Text = "";
                txtVoucherno1.Text = "";
                hdfVoucherNo1.Value = "";
                hdfReferenceID.Value = "";
                txtVoucherno1.ReadOnly = false;


                cmbMonth.SelectedValue = "0";

                txtBaseamount.Text = "0";

                cmbMonth.Enabled = true;

                cmbReportType.Enabled = true;

                imgbtnVoucherNo1.Enabled = true;
                lblVoucher1.Font.Bold = true;
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    SetDateCulture();
                    Set_Default_Value_In_Controls();
                }

                Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeebenefits)] = null;
                hdfSearchComponent.Value = "";
                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Session["HR_TEmployeebenefits_DataAdapter"] = null;
                ViewState["HR_TEmployeebenefits_DataSet"] = null;

                //*** Screen wise changes set focus on first control of page.
                //$$$ If code generation setting is automatic.
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }

        }

        #endregion



        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {

            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["HR_TEmployeebenefits_Detail"];
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            objWS_Account = new WS_DentaSoft.WS_Account();
            DataSet SQL_MyDataSet_CostCenterDetail_Information = new DataSet();
            try
            {

                DateTime varEffectiveFrom;
                DateTime varEffectiveTo;

                varEffectiveFrom = Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text));
                varEffectiveTo = Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text));
                //.. Allow Future Tran. Date Start
                if (BL_Common.Form_Common_Method.TransactionDate_Validation_New(Session, ajxmngr, lblVoucherdate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(dtpVoucherdate.SelectedDate), objLogin_Information.NullDate, Convert.ToInt32(cmbNumberingType.SelectedValue), varEffectiveFrom, varEffectiveTo) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpVoucherdate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Form_Common_Method.EntryDate_Validation(Session, ajxmngr, lblReferenceEntryDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(dtpReferenceEntryDate.SelectedDate), objLogin_Information.NullDate) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReferenceEntryDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                //End               


                int typeID = Convert.ToInt32(cmbReportType.SelectedValue == "" ? "0" : cmbReportType.SelectedValue);
                string Month = cmbMonth.Text;


                if (typeID == 0)
                {
                    ajxmngr.Alert("Please Select Type ..!");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReportType);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (Month == "")
                {
                    ajxmngr.Alert("Please Select Month ..!");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbMonth);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (txtBaseamount.Text == "0.0000" || txtBaseamount.Text == "")
                {
                    ajxmngr.Alert("Please Provide Amount ..!");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBaseamount);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                //  <<<<<<<<<<<cost center related validations                
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion





        #region SetDateCulture

        private void SetDateCulture()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (objLogin_Information.LoginLanguageID == objLogin_Information.OrganizationLanguageID)
            {
                dtpVoucherdate.Calendar.CultureInfo = new System.Globalization.CultureInfo("en-US");
                dtpReferenceEntryDate.Calendar.CultureInfo = new System.Globalization.CultureInfo("en-US");
                dtpVoucherdate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
                dtpReferenceEntryDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);

            }
            else
            {
                dtpVoucherdate.Calendar.CultureInfo = new System.Globalization.CultureInfo("ar-SA");
                dtpReferenceEntryDate.Calendar.CultureInfo = new System.Globalization.CultureInfo("ar-SA");
                dtpVoucherdate.SelectedDate = Convert.ToDateTime(BL_Common.Form_Common_Method.ToCultureDate(BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate)));
                dtpReferenceEntryDate.SelectedDate = Convert.ToDateTime(BL_Common.Form_Common_Method.ToCultureDate(BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate)));

            }


        }

        #endregion

        #region Set_Default_Value_In_Controls

        protected void Set_Default_Value_In_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                txtOrganizationUnit.Text = objLogin_Information.LoginOrganizationUnit;
                hdfOrganizationUnitID.Value = objLogin_Information.LoginOrganizationUnitID.ToString();
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnit.Enabled = false;
                hdfOUCalendarStartingDate.Value = objLogin_Information.LoginOUCalenderStartingDate.ToString();
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeebenefits, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);

                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    txtNumberingType.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                    Set_Numbering_System_ViewState();
                }
                else
                {
                    txtNumberingType.Text = "";
                }
            }
            else
            {
                txtOrganizationUnitCode.Text = "";
                txtOrganizationUnit.Text = "";
                hdfOrganizationUnitID.Value = "";
                txtOrganizationUnitCode.ReadOnly = false;
                imgbtnOrganizationUnit.Enabled = true;
                hdfOUCalendarStartingDate.Value = "";
            }
        }

        #endregion

        #region Numbering_Type_Defined

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Numbering_Type_Defined()
        {
            if (cmbNumberingType.Items.Count == BL_Common.Common.Const_Numberingsystem_ItemCount)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumberingSystemNotExists]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            else
            {
                if (cmbNumberingType.Items.Count == 1 && cmbNumberingType.Items[0].Text == "")
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumberingSystemNotExists]["Description"].ToString());
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
        }

        #endregion
        #region Set_Numbering_System_ViewState

        private void Set_Numbering_System_ViewState()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if ((cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType) || (cmbNumberingType.SelectedValue == ""))
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
            }
            else if (Convert.ToInt32(cmbNumberingType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))
            {
                txtNumberingType.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                ViewState["AutomaticNumberingSystem"] = false;
                lblVoucherNo.Font.Bold = true;
                lblVoucherNo.Font.Italic = true;
                rqfvVoucherno.Enabled = true;
            }
            else
            {
                txtNumberingType.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                ViewState["AutomaticNumberingSystem"] = true;
                lblVoucherNo.Font.Bold = false;
                lblVoucherNo.Font.Italic = false;
                rqfvVoucherno.Enabled = false;
                Set_Focus_To_Next_Control(cmbNumberingType);
            }
        }

        #endregion



        protected void cmbNumberingType_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtNumberingType.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
            Set_Numbering_System_ViewState();
        }

        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtOrganizationUnitCode.Text.Trim());
            hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            txtOrganizationUnit.Text = My_DataRow["Description"].ToString();
            hdfOUCalendarStartingDate.Value = My_DataRow["OUCalendarStartingDate"].ToString();

            ViewState["ImageButtonClicked"] = false;

            if (My_DataRow["Description"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                cmbNumberingType.Items.Clear();
                txtNumberingType.Text = "";
                Set_Numbering_System_ViewState();
                Set_Focus_To_Next_Control(txtOrganizationUnitCode);
            }
            else
            {
                //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(cmbVoucherType.SelectedValue), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);
                //if (cmbNumberingType.Items.Count == 0)
                //{
                //    txtNumberingType.Text = "";
                //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumberingSystemNotExists]["Description"].ToString());
                //    Set_Numbering_System_ViewState();

                //}
                //else
                //{
                //    txtNumberingType.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                //    Set_Numbering_System_ViewState();

                //}

            }
        }

        protected void txtVoucherno_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeebenefits, txtVoucherno.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtVoucherno.ID,
            //    out My_DataRow, 
            //    BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeebenefits, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, txtVoucherno.Text.Trim(),
            //    "", Convert.ToInt16((BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeebenefits)), 0, 0, 0);


            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeebenefits, txtVoucherno.Text.Trim(),
                true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtVoucherno.ID, out My_DataRow,
                BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeebenefits, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, 0, objLogin_Information.LoginReferenceID,
                0, 0, txtVoucherno.Text.Trim(),
                Convert.ToDateTime(dtpVoucherdate.SelectedDate == null ? objLogin_Information.NullDate : dtpVoucherdate.SelectedDate), "",
                Convert.ToDateTime(dtpReferenceEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpReferenceEntryDate.SelectedDate), "");

            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["TransactionNumber"].ToString() != "")
            {
                hdfVoucherNo.Value = My_DataRow["ID"].ToString();
                txtVoucherno.Text = My_DataRow["TransactionNumber"].ToString();
                dtpVoucherdate.SelectedDate = Convert.ToDateTime(My_DataRow["TransactionDate"].ToString());
                ViewState["Search_From_TextChange"] = true;
                btnSearch_Click(sender, e);
            }
            else
            {
                Set_Focus_To_Next_Control(txtVoucherno);
            }
        }

        protected void imgbtnVoucherNo_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtVoucherno_TextChanged(sender, e);
        }

        protected void imgbtnOrganizationUnit_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
        }

        protected void Set_Focus_To_Next_Control(object sender)
        {
            if (sender == txtOrganizationUnitCode)
            {
                if (txtOrganizationUnitCode.Text == "" && txtOrganizationUnitCode.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                else if (cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingType.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                }

                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtVoucherno.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtVoucherno);
                }
                else if (dtpVoucherdate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpVoucherdate);
                }

                else if (dtpReferenceEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReferenceEntryDate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtParticulars);
                }

            }
            else if (sender == cmbNumberingType)
            {
                if (cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingType.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                }

                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtVoucherno.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtVoucherno);
                }
                else if (dtpVoucherdate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpVoucherdate);
                }

                else if (dtpReferenceEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReferenceEntryDate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtParticulars);
                }
            }

            else if (sender == txtVoucherno)
            {
                if (txtVoucherno.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtVoucherno);
                }
                else if (dtpVoucherdate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpVoucherdate);
                }

                else if (dtpReferenceEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReferenceEntryDate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtParticulars);
                }
            }

        }



        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            // BL_Common.Form_Common_Method.Combo_Fill(Session, cmbVoucherType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SoftwareSubcomponent_usage, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (byte)objLogin_Information.LoginLanguageID, (short)BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.Voucher_Type, false, true);

        }

        //Grid New Code

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeebenefits, txtVoucherno, txtVoucherno.ID, imgbtnVoucherNo.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeebenefits, txtVoucherno1, txtVoucherno1.ID, imgbtnVoucherNo1.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnit.ID, "", 0, "");
            BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeebenefits, hlnkHelp);

        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_HR = new WS_MetaCube.WS_HR();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    Fill_Combo();
                    //cmbVoucherType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_HR.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeebenefits, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["HR_TEmployeebenefits_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    Set_Validator_Error_Message();

                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["EmployeebenefitsID"] = 0;
                    ViewState["varBaseAmount"] = 0;
                    ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;
                    ViewState["PartyID"] = 0;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["Search_From_TextChange"] = false;
                    ViewState["VoucherTypeID_Old"] = 0;
                    ViewState["VoucherType"] = 0;

                    SetDateCulture();
                    Set_Default_Value_In_Controls();
                    Set_Operation_Button();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Page_Locking_Setup();
                    btnAccountEffect.Visible = false;

                    if (Request["TransactionNumber"] != null)
                    {
                        ViewState["Search_From_TextChange"] = true;
                        txtVoucherno.Text = Request["TransactionNumber"].ToString();
                        btnSearch_Click(sender, e);
                    }
                    else
                    {
                        //cmbVoucherType.SelectedValue = "1024";
                        //ViewState["VoucherType"] = "1024";
                        //cmbVoucherType_SelectedIndexChanged(null, null);
                    }
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReportType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_LabTechnicianPerformance_Report, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.HR_TBonus_and_LeaveSalary), objLogin_Information.LoginRoleID, 0);
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbMonth, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.HR_Track_Pay_Slip, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 2);


                    cmbMonth.SelectedValue = System.DateTime.Now.Month.ToString();


                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());

                }
                finally
                {
                    objWS_HR = null;

                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            objWS_HR = new WS_MetaCube.WS_HR();

            if (Page.IsValid)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                string varTransactionnumber;
                int varEmployeebenefitsID;
                int varJournalvoucherReferenceID;
                int varError_Number = 0;

                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {

                    try
                    {
                        string[] varArr = cmbMonth.Text.Split('-');

                        string Month = varArr[0].ToString().Trim();
                        int Year = Convert.ToInt32(varArr[1].ToString() == "" ? "0" : varArr[1].ToString().Trim());

                        //$$$ If Screen is in edit mode then update record
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            DataSet Sql_MyDataSet = new DataSet();
                            Sql_MyDataSet = (DataSet)ViewState["HR_TEmployeebenefits_DataSet"];

                            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                            //*** Screen wise changes for parameters
                            varError_Number = objWS_HR.HR_TEmployeebenefits_Update(Session, BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeebenefits,
                                (int)Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["EmployeebenefitsID"],
                                (int)Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["ReferenceID"],
                                txtVoucherno.Text.Trim(), Convert.ToDateTime(dtpVoucherdate.SelectedDate), txtReferenceEntryNumber.Text.Trim(),
                                Convert.ToDateTime(dtpReferenceEntryDate.SelectedDate), txtParticulars.Text, objLogin_Information.LoginUserID,
                                (bool)ViewState["AutomaticNumberingSystem"], Convert.ToInt16(cmbReportType.SelectedValue == "" ? "0" : cmbReportType.SelectedValue),
                                Month, Year,
                                Convert.ToDecimal(txtBaseamount.Text == "" ? "0" : txtBaseamount.Text));

                            Sql_MyDataSet = null;

                            //$$$ If update into database is sucessful
                            if (varError_Number == 0)
                            {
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
                                    Set_Operation_Button();

                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                }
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
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                            }
                        }
                        //$$$ If Screen is in insert mode then inseert record
                        else
                        {
                            //*** Screen wise changes for parameters
                            varError_Number = objWS_HR.HR_TEmployeebenefits_Insert(Session, BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeebenefits, Convert.ToByte(objLogin_Information.LoginRoleTypeID), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginReferenceID, Convert.ToByte(objLogin_Information.LoginLanguageID), Convert.ToInt16(cmbReportType.SelectedValue == "" ? "0" : cmbReportType.SelectedValue), Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? "0" : cmbNumberingType.SelectedValue), txtVoucherno.Text.Trim(), Convert.ToDateTime(dtpVoucherdate.SelectedDate), txtReferenceEntryNumber.Text.Trim(), Convert.ToDateTime(dtpReferenceEntryDate.SelectedDate), txtParticulars.Text.Trim(), objLogin_Information.LoginUserID, objLogin_Information.LoginUserID, (bool)ViewState["AutomaticNumberingSystem"], (ViewState["HR_TEmployeebenefits_Detail"] as DataSet), out varTransactionnumber, out varEmployeebenefitsID, out varJournalvoucherReferenceID,
                                Month, Year,
                                Convert.ToDecimal(txtBaseamount.Text == "" ? "0" : txtBaseamount.Text));

                            //$$$ If insert into database is sucessful--
                            if (varError_Number == 0)
                            {
                                ViewState["Transactionnumber"] = varTransactionnumber;
                                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Additional_Info]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                                ViewState["ConfirmationPostBack_Save"] = true;
                                Set_Operation_Button();
                                //Clear_Page_Control(true);
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + varTransactionnumber;
                                // lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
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
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        //$$$ If Screen is in edit mode
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                        }
                        //$$$ If Screen is in insert mode
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                        }
                        ajxmngr.Alert(ex.Message);
                    }
                    finally
                    {
                        objWS_HR = null;

                    }
                }

            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            objWS_HR = new WS_MetaCube.WS_HR();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_HR.HR_TEmployeebenefits_Search(BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeebenefits, Convert.ToByte(objLogin_Information.OrganizationLanguageID),
                        objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID,
                        Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                        objLogin_Information.LoginUserID, 0, Convert.ToInt32(objLogin_Information.LoginReferenceID), 0, 0,
                        txtVoucherno.Text.Trim(), objLogin_Information.NullDate, "", objLogin_Information.NullDate, "",
                        out Sql_MyDataSet, out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {
                    //*** Screen wise changes for parameter
                    SearchResult = objWS_HR.HR_TEmployeebenefits_Search(BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeebenefits, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, 0, objLogin_Information.LoginReferenceID,
                        //Convert.ToInt16(cmbVoucherType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbVoucherType.SelectedValue),
                        0,
                        Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? "0" : cmbNumberingType.SelectedValue), txtVoucherno.Text.Trim(), Convert.ToDateTime(dtpVoucherdate.SelectedDate == null ? objLogin_Information.NullDate : dtpVoucherdate.SelectedDate), txtReferenceEntryNumber.Text.Trim(), Convert.ToDateTime(dtpReferenceEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpReferenceEntryDate.SelectedDate), txtParticulars.Text.Trim(), out Sql_MyDataSet, out SQL_MyDataAdapter);
                }
                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["HR_TEmployeebenefits_DataSet"] = Sql_MyDataSet;
                    Session["HR_TEmployeebenefits_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();


                    decimal vatDebit = 0;
                    decimal varCredit = 0;
                    decimal varTotalDebitCredit = 0;
                    varTotalDebitCredit = vatDebit - varCredit;

                    //if (varTotalDebitCredit != 0)
                    //{
                    //    ajxmngr.Alert("Please reverify entry as debit and credit amount is mismatched");
                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    //}

                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
            }
            finally
            {
                objWS_HR = null;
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
                objWS_HR = new WS_MetaCube.WS_HR();
                int varError_Number = 0;
                DataSet Sql_MyDataSet = new DataSet();

                try
                {
                    Sql_MyDataSet = (DataSet)ViewState["HR_TEmployeebenefits_DataSet"];


                    pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows.Count;
                    int varDeletedEmployeebenefitsID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["EmployeebenefitsID"].ToString());
                    int varReferenceID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows[pvarDataSet_RowCounter]["ReferenceID"]);
                    //$$$ If delete from dataset is successful

                    if (Delete_From_DataSet(Sql_MyDataSet))
                    {
                        //*** Screen wise changes for parameter
                        varError_Number = objWS_HR.HR_TEmployeebenefits_Delete(varDeletedEmployeebenefitsID, varReferenceID, (int)BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeebenefits);

                        //$$$ If delete from database is successful
                        if (varError_Number == 0)
                        {
                            Sql_MyDataSet.AcceptChanges();
                            ViewState["HR_TEmployeebenefits_DataSet"] = Sql_MyDataSet;

                            //$$$ If only one record was present and that was deleted suceessfully.
                            if ((varTotalCount == 1) && (pvarDataSet_RowCounter == BL_Common.Common.Const_On_First_Record))
                            {
                                Clear_Page_Control();
                                Set_Operation_Button();
                            }
                            else
                            {
                                //$$$ If last record was deleted and that was deleted suceessfully.
                                if (varTotalCount == (pvarDataSet_RowCounter + 1))
                                {
                                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                                }
                                Set_Control_Value_From_DataSet();
                                Set_Navigate_Button();
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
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
                            //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbVoucherType);
                        }
                    }
                    //$$$ If delete from dataset is not successful
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                        //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbVoucherType);
                    }
                }
                catch (Exception ex)
                {
                    Sql_MyDataSet.RejectChanges();
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbVoucherType);
                }
                finally
                {
                    objWS_HR = null;
                    Sql_MyDataSet = null;

                }
            }
        }

        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] - 1);

                Set_Control_Value_From_DataSet();
                Set_Navigate_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MovePrevious]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbVoucherType);
            }
        }

        protected void lnkbtnNext_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] + 1);
                Set_Control_Value_From_DataSet();
                Set_Navigate_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveNext]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbVoucherType);
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            DataSet Sql_MyDataSet = new DataSet();

            try
            {
                Sql_MyDataSet = (DataSet)ViewState["HR_TEmployeebenefits_DataSet"];


                varMoveToRecordCounter = Convert.ToInt16(txtRecord.Text) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt16(txtRecord.Text) - 1;
                    Set_Control_Value_From_DataSet();
                    Set_Navigate_Button();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveDesiredRecord]["Description"].ToString();
                }
                //$$$ If provided record count information is not valid.
                else
                {

                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TotalCountExceed]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRecord);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbVoucherType);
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
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbVoucherType);
            }
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            try
            { //$$$ If Screen in edit mode
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["HR_TEmployeebenefits_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_TVoucher].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        ViewState["HR_TEmployeebenefits_DataSet"] = Sql_MyDataSet;

                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    }
                }
                //$$$ If Screen in insert mode
                else
                {
                    Clear_Page_Control(true);
                    Set_Operation_Button();
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbVoucherType);
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
            }
        }
        #region Search_For_NumberingSystem
        protected void Search_For_NumberingSystem()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeebenefits, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
            if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                txtNumberingType.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                Set_Numbering_System_ViewState();
            }
            else
            {
                cmbNumberingType.Items.Clear();
                txtNumberingType.Text = "";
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
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            switch (Convert.ToByte(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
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
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_RefDocCode"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                if ((bool)ViewState["ScreenInEditMode"] == true)
                                {
                                    ViewState["RecordToBeDeleted"] = true;
                                }
                                Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeebenefits)] = null;
                            }
                            else
                            {
                                //cmbVoucherType.SelectedValue = ViewState["VoucherType"].ToString();
                                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbVoucherType);
                            }
                            ViewState["ConfirmationPostBack_RefDocCode"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                            //BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbVoucherType.ID.ToString(), false);
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Save"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnSave.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                txtVoucherno.Text = ViewState["Transactionnumber"].ToString();
                                ViewState["Search_From_TextChange"] = true;
                                btnSearch_Click(sender, e);
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["Transactionnumber"];

                            }
                            else
                            {
                                Clear_Page_Control(true);
                                Set_Operation_Button();
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["Transactionnumber"];

                            }
                            ViewState["Transactionnumber"] = "";
                            ViewState["ConfirmationPostBack_Save"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeebenefits);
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
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser:
                                        {
                                            if (varSearchComponent[2].ToString() == txtOrganizationUnitCode.ID.ToString())
                                                if (varSearchComponent[2].ToString() == txtOrganizationUnitCode.ID.ToString())
                                                {
                                                    varControlArrayList.Add(hdfOrganizationUnitID);
                                                    varControlArrayList.Add(txtOrganizationUnitCode);
                                                    varControlArrayList.Add(txtOrganizationUnit);
                                                    varControlArrayList.Add(hdfOUCalendarStartingDate);
                                                    //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                    if (hdfOrganizationUnitID.Value != "")
                                                    {
                                                        ViewState["OrganizationUnitID"] = hdfOrganizationUnitID.Value;
                                                        ViewState["OrganizationUnitCode"] = txtOrganizationUnitCode.Text;
                                                        ViewState["OrganizationUnit"] = txtOrganizationUnit.Text;
                                                        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeebenefits, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                                                        if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                        {
                                                            txtNumberingType.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                                                        }
                                                        else
                                                        {
                                                            txtNumberingType.Text = "";
                                                        }
                                                        Set_Numbering_System_ViewState();
                                                    }
                                                    else
                                                    {
                                                        Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                                                        cmbNumberingType.Items.Clear();
                                                        cmbNumberingType.SelectedValue = "";
                                                        txtNumberingType.Text = "";
                                                    }
                                                }
                                        }
                                        break;//case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeebenefits:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeebenefits:
                                        {
                                            if (varSearchComponent[2].ToString() == txtVoucherno.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfVoucherNo);
                                                //varControlArrayList.Add(hdfReferenceID);
                                                varControlArrayList.Add(txtVoucherno);
                                                varControlArrayList.Add(dtpVoucherdate);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_8, varSearchComponent.Length);
                                                if (txtVoucherno.Text != "")
                                                {
                                                    ViewState["Search_From_TextChange"] = true;
                                                    btnSearch_Click(sender, e);
                                                }
                                                else
                                                {
                                                    Set_Focus_To_Next_Control(txtVoucherno);
                                                }
                                            }
                                        }
                                        break;
                                }
                            }
                            Session[BL_Common.Common.Const_Search_Component_Session] = null;
                            hdfSoftwareSubComponentID.Value = "";
                            hdfSearchComponent.Value = "";
                        }
                        break;
                    }
            }
        }

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        protected void lnkbtnVoucher_Click(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as LinkButton).NamingContainer as GridEditableItem;
            string varCustAdvNo;
            varCustAdvNo = (sender as LinkButton).Text;
            if (varCustAdvNo != "")
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_TInvoiceReceiptBulk();", true);
            }
        }
        private void SetRelatedButtonsAttributes()
        {
            lnkbtnCustomerAdvance.Attributes.Add("OnClick", "Open_Customer_Advance()");
            lnkbtnCustomerDebitCreditNote.Attributes.Add("OnClick", "Open_Customer_DebitCredit_Note()");
            lnkbtnCustomerAdjustmentVoucher.Attributes.Add("OnClick", "Open_Customer_AdjustmentVoucher()");
            ActivateDeactivateRelatedButtons();
        }
        private void ActivateDeactivateRelatedButtons()
        {
            string varUrl_Advance = "";
            short varSoftwareSubComponentID_Advance = Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt);
            BL_Common.Form_Common_Method.Search_Auto_menuitem_url_Information(Session, ref varSoftwareSubComponentID_Advance, ref varUrl_Advance);

            if (varUrl_Advance != "")
            {
                lnkbtnCustomerAdvance.Enabled = true;
            }
            else
            {
                lnkbtnCustomerAdvance.Enabled = false;
                lnkbtnCustomerAdvance.Attributes.Remove("OnClick");
            }

            string varUrl_Note = "";
            short varSoftwareSubComponentID_Note = Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote);
            BL_Common.Form_Common_Method.Search_Auto_menuitem_url_Information(Session, ref varSoftwareSubComponentID_Note, ref varUrl_Note);

            if (varUrl_Note != "")
            {
                lnkbtnCustomerDebitCreditNote.Enabled = true;
            }
            else
            {
                lnkbtnCustomerDebitCreditNote.Enabled = false;
                lnkbtnCustomerDebitCreditNote.Attributes.Remove("OnClick");
            }

            string varUrl_Voucher = "";
            short varSoftwareSubComponentID_Voucher = Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher);
            BL_Common.Form_Common_Method.Search_Auto_menuitem_url_Information(Session, ref varSoftwareSubComponentID_Voucher, ref varUrl_Voucher);

            if (varUrl_Voucher != "")
            {
                lnkbtnCustomerAdjustmentVoucher.Enabled = true;
            }
            else
            {
                lnkbtnCustomerAdjustmentVoucher.Enabled = false;
                lnkbtnCustomerAdjustmentVoucher.Attributes.Remove("OnClick");
            }
        }

        protected void btnAccountEffect_Click(object sender, EventArgs e)//04/09/2017 Vivek
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = new BL_Common.Form_Common_Method().Get_AccountEffect_Information(Convert.ToInt16((BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeebenefits)), txtVoucherno.Text, 0);
                grdAccountEffect.DataSource = SQL_MyDataSet_Detail_Information.Tables[0];
                grdCostCenterEffect.DataSource = SQL_MyDataSet_Detail_Information.Tables[1];
                DataTable table, table1;

                table = SQL_MyDataSet_Detail_Information.Tables[0];
                table1 = SQL_MyDataSet_Detail_Information.Tables[1];
                object sumObject, sumObject1, costCenterCredit, costCenterDebit;
                sumObject = table.Compute("Sum(LocalAmount)", "LocalAmount<0");
                sumObject1 = table.Compute("Sum(LocalAmount)", "LocalAmount>0");
                txtgrdTotalCreditAmount.Text = (Math.Round(Convert.ToDecimal(sumObject), 0)).ToString();
                txtgrdTotalDebitAmount.Text = (Math.Round(Convert.ToDecimal(sumObject1), 0)).ToString();
                if (table1.Rows.Count != 0)
                {
                    costCenterCredit = table1.Compute("Sum(LocalAmount)", "LocalAmount<0");
                    costCenterDebit = table1.Compute("Sum(LocalAmount)", "LocalAmount>0");
                    txtgrdCostCenterCreditAmount.Text = Math.Round(Convert.ToDecimal(costCenterCredit.ToString() == "" ? "0" : costCenterCredit), 2).ToString();
                    txtgrdCostCenterDebitAmount.Text = Math.Round(Convert.ToDecimal(costCenterDebit.ToString() == "" ? "0" : costCenterDebit), 2).ToString();
                }
                grdAccountEffect.DataBind();
                grdCostCenterEffect.DataBind();
                tltpAccountEffect.Visible = true;
                tltpAccountEffect.Show();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
        }

        protected string Delete_Confirm_From_DataSet(DataSet Sql_MyDataSet)
        {
            string varReturnVal = string.Empty;
            objWS_HR = new WS_MetaCube.WS_HR();
            try
            {
                for (int i = 0; i < Sql_MyDataSet.Tables[0].Rows.Count; i++)
                {
                    //if (Sql_MyDataSet.Tables[0].Rows[i]["PartyNature"].ToString() == "12098")
                    //{
                    //    varReturnVal = objWS_HR.HR_TEmployeebenefits_Confirm_From_DataSet(Session, Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i]["EmployeebenefitsID"].ToString()), Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i]["ReferenceID"].ToString()), 2, "", Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i]["ReceiptCategory"].ToString() == "" ? "0" : Sql_MyDataSet.Tables[0].Rows[i]["ReceiptCategory"].ToString()), Convert.ToInt32(cmbVoucherType.SelectedValue), Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i]["JVProvisionDetailID"].ToString() == "" ? "0" : Sql_MyDataSet.Tables[0].Rows[i]["JVProvisionDetailID"].ToString()));
                    //}
                    //else if (Sql_MyDataSet.Tables[0].Rows[i]["ReceiptCategory"].ToString() == "12210")
                    //{
                    //    varReturnVal = objWS_HR.HR_TEmployeebenefits_Confirm_From_DataSet(Session, Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i]["EmployeebenefitsID"].ToString()), Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i]["ReferenceID"].ToString()), 2, "", Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i]["ReceiptCategory"].ToString() == "" ? "0" : Sql_MyDataSet.Tables[0].Rows[i]["ReceiptCategory"].ToString()), Convert.ToInt32(cmbVoucherType.SelectedValue), Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i]["JVProvisionDetailID"].ToString() == "" ? "0" : Sql_MyDataSet.Tables[0].Rows[i]["JVProvisionDetailID"].ToString()));
                    //}
                    //else
                    //{
                    //    varReturnVal = objWS_HR.HR_TEmployeebenefits_Confirm_From_DataSet(Session, Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i]["EmployeebenefitsID"].ToString()), Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i]["ReferenceID"].ToString()), 1, "", Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i]["ReceiptCategory"].ToString() == "" ? "0" : Sql_MyDataSet.Tables[0].Rows[i]["ReceiptCategory"].ToString()), Convert.ToInt32(cmbVoucherType.SelectedValue), Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i]["JVProvisionDetailID"].ToString() == "" ? "0" : Sql_MyDataSet.Tables[0].Rows[i]["JVProvisionDetailID"].ToString()));
                    //}
                }
            }
            catch (Exception ex)
            {
                varReturnVal = "";
                ajxmngr.Alert(ex.Message);

                // BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbVoucherType);
            }
            return varReturnVal;
        }


        protected void btnPrint_Click(object sender, EventArgs e)
        {
            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                objWS_Report = new WS_DentaSoft.WS_Reports();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                ReportDocument myReportDocument = new ReportDocument();
                myReportDocument.Load(Server.MapPath(@"~/Reports1/rpt_HR_TEmployeebenefits.rpt"));
                if (objWS_Report.Voucher(Session, this, myReportDocument, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(ViewState["EmployeebenefitsID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["EmployeebenefitsID"]), Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]),
                    Convert.ToInt32(ViewState["VoucherType"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["VoucherType"])) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    return;
                }
            }
            else
            {
                ajxmngr.Alert("No record found !!");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
            }
        }


        protected void Page_Locking_Setup()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            //Check for Lock setup

            if (dtpVoucherdate.SelectedDate != null && BL_Common.Form_Common_Method.Check_PageLockingSystem(Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeebenefits), Convert.ToInt32(objLogin_Information.LoginUserID), dtpVoucherdate.SelectedDate.Value, objLogin_Information.FinancialYearClose) == true)
            {
                btnSave.Enabled = false;
                //btnSave_Top.Enabled = false;
                dtpVoucherdate.SelectedDate = null;
                ajxmngr.Alert(BL_Common.Common.Const_PageLock_Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpVoucherdate);
                return;

            }
            else
            {
                if (objLogin_Information.FinancialYearClose == false)
                {
                    btnSave.Enabled = Convert.ToBoolean((ViewState["HR_TEmployeebenefits_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Insert]["Hasprivilege"]) || Convert.ToBoolean((ViewState["HR_TEmployeebenefits_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Granted]["Hasprivilege"]); ;
                    //btnSave_Top.Enabled = Convert.ToBoolean((ViewState["HR_TEmployeebenefits_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Insert]["Hasprivilege"]) || Convert.ToBoolean((ViewState["PP_TCustomerInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Granted]["Hasprivilege"]); ;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReferenceEntryDate);
                }
            }
            //
        }

        protected void dtpVoucherdate_SelectedDateChanged(object sender, Telerik.Web.UI.Calendar.SelectedDateChangedEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            Page_Locking_Setup();
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceEntryNumber);
        }

        protected void cmbReportType_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            objWS_HR = new WS_MetaCube.WS_HR();

            int typeID = Convert.ToInt32(cmbReportType.SelectedValue == "" ? "0" : cmbReportType.SelectedValue);

            if (cmbMonth.Text == "")
            {
                ajxmngr.Alert("Please Select Month ..!");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbMonth);
                return;
            }

            string[] varArr = cmbMonth.Text.Split('-');

            string Month = varArr[0].ToString().Trim();
            int Year = Convert.ToInt32(varArr[1].ToString() == "" ? "0" : varArr[1].ToString().Trim());

            decimal varAmt = objWS_HR.Get_HR_TGratuity_Amount(typeID, Month, Year);
            txtBaseamount.Text = varAmt.ToString();
        }
    }
}