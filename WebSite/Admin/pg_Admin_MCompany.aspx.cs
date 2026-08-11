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
using System.Globalization;

namespace DentaSoft.Admin
{
    public partial class pg_Admin_MCompany : System.Web.UI.Page
    {
        //*** Replace FI_MCompany With the your table name
        //*** Replace WS_Admin With Your Module Name 
        //*** Add Form related Message In Table.
        #region Varibles_Declaration

        const byte pconstDataSet_Table_Admin_MCompany = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_Admin objWS_Admin;
        int pvarDataSet_RowCounter;

        //*** Address Contact Grid
        const string pconst_grd_Code = "Code";
        const string pconst_grd_Attribute = "Attribute";
        const string pconst_grd_Attribute1 = "Attribute1";
        const string pconst_grd_Description = "Description";
        const string pconst_grd_OtherLanguage = "Language";
        const string pconst_grd_Description1 = "Description1";
        const string pconst_grd_AttributeID = "AttributeID";
        const string pconst_grd_ValidRange = "ValidRange";
        const string pconst_grd_AttributeFormatTypeID = "AttributeFormatTypeID";
        const string pconst_grd_InfoTypeID = "InfoTypeID";
        const string pconst_grd_Compulsory = "Compulsory";
        const string pconst_grd_AttributeValidRangeID = "AttributeValidRangeID";
        const string pconst_grd_ClassManagementID = "ClassManagementID";
        const string pconst_grd_ClassAttributeID = "ClassAttributeID";

        const int pconst_grd_ColIndex_Code = 0;
        const int pconst_grd_ColIndex_Attribute = 1;
        const int pconst_grd_ColIndex_Attribute1 = 2;
        const int pconst_grd_ColIndex_Description = 3;
        const int pconst_grd_ColIndex_OtherLanguage = 4;
        const int pconst_grd_ColIndex_Description1 = 5;
        const int pconst_grd_ColIndex_AttributeID = 6;
        const int pconst_grd_ColIndex_ValidRange = 7;
        const int pconst_grd_ColIndex_AttributeFormatTypeID = 8;
        const int pconst_grd_ColIndex_InfoTypeID = 9;
        const int pconst_grd_ColIndex_Compulsory = 10;
        const int pconst_grd_ColIndex_AttributeValidRangeID = 11;
        const int pconst_grd_ColIndex_ClassManagementID = 12;
        const int pconst_grd_ColIndex_ClassAttributeID = 13;
        //*** Address Contact Grid

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvCode.ErrorMessage = (Session["Admin_MCompany_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvDescription.ErrorMessage = (Session["Admin_MCompany_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvChartOfAccount.ErrorMessage = (Session["Admin_MCompany_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvCalendar.ErrorMessage = (Session["Admin_MCompany_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvCompanyCurrency.ErrorMessage = (Session["Admin_MCompany_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                rqfvNatureOfBusiness.ErrorMessage = (Session["Admin_MCompany_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                //*** Screen wise changes
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["Admin_MCompany_DataSet"] == null ? null : (Session["Admin_MCompany_DataSet"] as DataSet).Tables[pconstDataSet_Table_Admin_MCompany]), Convert.ToInt32(ViewState["DataSet_RowCounter"]), pnlNavigationButton);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["Admin_MCompany_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["Admin_MCompany_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToBoolean(ViewState["ScreenInEditMode"]), false, pnlOperationButton, true);
                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            try
            {
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                ViewState["CompanyID"] = (Session["Admin_MCompany_DataSet"] as DataSet).Tables[pconstDataSet_Table_Admin_MCompany].Rows[pvarDataSet_RowCounter]["CompanyID"].ToString();
                txtCode.Text = (Session["Admin_MCompany_DataSet"] as DataSet).Tables[pconstDataSet_Table_Admin_MCompany].Rows[pvarDataSet_RowCounter]["Code"].ToString();
                txtDescription.Text = (Session["Admin_MCompany_DataSet"] as DataSet).Tables[pconstDataSet_Table_Admin_MCompany].Rows[pvarDataSet_RowCounter]["Description"].ToString();
                hdfChartOfAccountID.Value = (Session["Admin_MCompany_DataSet"] as DataSet).Tables[pconstDataSet_Table_Admin_MCompany].Rows[pvarDataSet_RowCounter]["ChartofaccountID"].ToString();
                txtChartOfAccountCode.Text = (Session["Admin_MCompany_DataSet"] as DataSet).Tables[pconstDataSet_Table_Admin_MCompany].Rows[pvarDataSet_RowCounter]["Chartofaccountcode"].ToString();
                txtChartOfAccount.Text = (Session["Admin_MCompany_DataSet"] as DataSet).Tables[pconstDataSet_Table_Admin_MCompany].Rows[pvarDataSet_RowCounter]["Chartofaccount"].ToString();
                hdfCalendarID.Value = (Session["Admin_MCompany_DataSet"] as DataSet).Tables[pconstDataSet_Table_Admin_MCompany].Rows[pvarDataSet_RowCounter]["CalendarID"].ToString();
                txtCalendarCode.Text = (Session["Admin_MCompany_DataSet"] as DataSet).Tables[pconstDataSet_Table_Admin_MCompany].Rows[pvarDataSet_RowCounter]["CalendarCode"].ToString();
                txtCalendar.Text = (Session["Admin_MCompany_DataSet"] as DataSet).Tables[pconstDataSet_Table_Admin_MCompany].Rows[pvarDataSet_RowCounter]["Calendar"].ToString();
                cmbCompanyCurrency.SelectedValue = (Session["Admin_MCompany_DataSet"] as DataSet).Tables[pconstDataSet_Table_Admin_MCompany].Rows[pvarDataSet_RowCounter]["CurrencyID"].ToString();
                cmbNatureOfBusiness.SelectedValue = (Session["Admin_MCompany_DataSet"] as DataSet).Tables[pconstDataSet_Table_Admin_MCompany].Rows[pvarDataSet_RowCounter]["NatureOfBusinessID"].ToString();

                Session["ScanImage"] = (Session["Admin_MCompany_DataSet"] as DataSet).Tables[pconstDataSet_Table_Admin_MCompany].Rows[pvarDataSet_RowCounter]["CompanyLogo"] as byte[];

                if ((Session["Admin_MCompany_DataSet"] as DataSet).Tables[pconstDataSet_Table_Admin_MCompany].Rows[pvarDataSet_RowCounter]["CompanyLogo"] as byte[] == null)
                {
                    rbimgCompanyLogo.DataValue = null;
                    rbimgCompanyLogo.DataBind();
                    rbimgCompanyLogo.Visible = false;
                }
                else
                {
                    rbimgCompanyLogo.Visible = true;
                    rbimgCompanyLogo.DataValue = (Session["Admin_MCompany_DataSet"] as DataSet).Tables[pconstDataSet_Table_Admin_MCompany].Rows[pvarDataSet_RowCounter]["CompanyLogo"] as byte[];
                    rbimgCompanyLogo.DataBind();
                }
                if ((Session["Admin_MCompany_DataSet"] as DataSet).Tables[pconstDataSet_Table_Admin_MCompany].Rows[pvarDataSet_RowCounter]["CompanyLogo"] as byte[] != null)
                {
                    chkRemoveLogo.Enabled = true;
                }
                else
                {
                    chkRemoveLogo.Checked = false;
                    chkRemoveLogo.Enabled = false;
                }

                txtCalendar.ReadOnly = true;
                txtChartOfAccount.ReadOnly = true;
                imgbtnCalendar.Enabled = false;
                imgbtnChartOfAccount.Enabled = false;
                rqfvCalendar.Enabled = false;
                rqfvChartOfAccount.Enabled = false;
                txtChartOfAccountCode.ReadOnly = true;
                txtCalendarCode.ReadOnly = true;
                cmbCompanyCurrency.Enabled = false;

                ActiveReletedButtons();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbAddress, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, objLogin_Information.LoginLanguageID, Convert.ToInt32(ViewState["CompanyID"]), 0, false, true, false, true);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbContact, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_Auto_admin_infotype.Contact, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, objLogin_Information.LoginLanguageID, Convert.ToInt32(ViewState["CompanyID"]), 0, false, true, false, true);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbTax, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_Auto_admin_infotype.Tax, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, objLogin_Information.LoginLanguageID, Convert.ToInt32(ViewState["CompanyID"]), 0, false, true, false, true);
           

                //*** Address Contact Grid
                Set_Grid_Value_From_DataSet_For_ClassInformation();
                BL_Common.Common_Admin_ClassDetailInformation.Deselect_For_Repeated_Infosubtype(cmbAddress);
                Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany)] = null;
                //*** Address Contact Grid

                //*** Screen wise changes

                lblCreatedBy.Text = (Session["Admin_MCompany_DataSet"] as DataSet).Tables[pconstDataSet_Table_Admin_MCompany].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = (Session["Admin_MCompany_DataSet"] as DataSet).Tables[pconstDataSet_Table_Admin_MCompany].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = (Session["Admin_MCompany_DataSet"] as DataSet).Tables[pconstDataSet_Table_Admin_MCompany].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModificationDate.Text = (Session["Admin_MCompany_DataSet"] as DataSet).Tables[pconstDataSet_Table_Admin_MCompany].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();

                txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord.Text = (Session["Admin_MCompany_DataSet"] as DataSet).Tables[pconstDataSet_Table_Admin_MCompany].Rows.Count.ToString();

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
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
                Sql_MyDataSet = (DataSet)Session["Admin_MCompany_DataSet"];
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_Admin_MCompany].Rows[pvarDataSet_RowCounter]["Code"] = txtCode.Text.Trim();
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_Admin_MCompany].Rows[pvarDataSet_RowCounter]["Description"] = txtDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_Admin_MCompany].Rows[pvarDataSet_RowCounter]["ChartofaccountID"] = hdfChartOfAccountID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Admin_MCompany].Rows[pvarDataSet_RowCounter]["ChartofaccountCode"] = txtChartOfAccountCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Admin_MCompany].Rows[pvarDataSet_RowCounter]["Chartofaccount"] = txtChartOfAccount.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Admin_MCompany].Rows[pvarDataSet_RowCounter]["CalendarID"] = hdfCalendarID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Admin_MCompany].Rows[pvarDataSet_RowCounter]["CalendarCode"] = txtCalendarCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Admin_MCompany].Rows[pvarDataSet_RowCounter]["Calendar"] = txtCalendar.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Admin_MCompany].Rows[pvarDataSet_RowCounter]["CurrencyID"] = cmbCompanyCurrency.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Admin_MCompany].Rows[pvarDataSet_RowCounter]["CompanyLogo"] = Session["ScanImage"] as byte[];
                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                Session["Admin_MCompany_DataSet"] = Sql_MyDataSet;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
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

        private void Clear_Page_Control()
        {
            try
            {
                //*** Screen wise changes
                ViewState["CompanyID"] = 0;

                txtCode.Text = "";
                txtDescription.Text = "";
                hdfCalendarID.Value = "";
                txtCalendar.Text = "";
                txtCalendarCode.Text = "";
                hdfChartOfAccountID.Value = "";
                txtChartOfAccount.Text = "";
                txtChartOfAccountCode.Text = "";
                cmbCompanyCurrency.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbNatureOfBusiness.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                Session[BL_Common.Common.Const_Languagewise_Data_Session + BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany] = null;
                Session["Admin_MCompany_DataAdapter"] = null;
                Session["Admin_MCompany_DataSet"] = null;

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                imgbtnCalendar.Enabled = true;
                imgbtnChartOfAccount.Enabled = true;
                cmbCompanyCurrency.Enabled = true;
                rqfvChartOfAccount.Enabled = true;
                txtCalendar.ReadOnly = false;
                txtChartOfAccount.ReadOnly = false;
                rqfvCalendar.Enabled = true;
                txtChartOfAccountCode.ReadOnly = false;
                txtCalendarCode.ReadOnly = false;
                Session["ScanImage"] = null;
                rbimgCompanyLogo.ImageUrl = DBNull.Value.ToString();
                rbimgCompanyLogo.DataValue = Session["ScanImage"] as byte[];
                rbimgCompanyLogo.DataBind();
                rbimgCompanyLogo.Visible = false;
                Fill_Combo();
                //*** Address Contact Grid
                Set_Grid_Value_From_DataSet_For_ClassInformation();
                Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany)] = null;
                //*** Address Contact Grid

                //*** Screen wise changes

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";

                lblRecord.Text = "";
                txtRecord.Text = "";

                //*** Screen wise changes set focus on first control of page.
                //$$$ If code generation setting is automatic.
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        #region Fill_Combo

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCompanyCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNatureOfBusiness, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_FI_NatureOfBusiness, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true)
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbAddress, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, objLogin_Information.LoginLanguageID, Convert.ToInt32(ViewState["CompanyID"]), 0, false, true, false, true);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbContact, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_Auto_admin_infotype.Contact, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, objLogin_Information.LoginLanguageID, Convert.ToInt32(ViewState["CompanyID"]), 0, false, true, false, true);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbTax, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_Auto_admin_infotype.Tax, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, objLogin_Information.LoginLanguageID, Convert.ToInt32(ViewState["CompanyID"]), 0, false, true, false, true);
                // BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDocument, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_Auto_admin_infotype.Document, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, objLogin_Information.LoginLanguageID, Convert.ToInt32(ViewState["CompanyID"]), 0, false, true, false, true);
            }
            else
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbAddress, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, objLogin_Information.LoginLanguageID, 0, 0, false, false, false, true);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbContact, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_Auto_admin_infotype.Contact, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, objLogin_Information.LoginLanguageID, 0, 0, false, false, false, true);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbTax, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_Auto_admin_infotype.Tax, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, objLogin_Information.LoginLanguageID, 0, 0, false, false, false, true);
                // BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDocument, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_Auto_admin_infotype.Document, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, objLogin_Information.LoginLanguageID, 0, 0, false, false, false, true);
            }
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            if (Check_And_Update_Address_Contact_Information(BL_Common.Common.Enum_Auto_admin_infotype.All) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
           
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtCode, txtCode.ID, imgbtnCompanyCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MChartOfAccount, txtChartOfAccountCode, txtChartOfAccountCode.ID, imgbtnChartOfAccount.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCalendar, txtCalendarCode, txtCalendarCode.ID, imgbtnCalendar.ID, "", 0, "");
            BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, hlnkHelp);
        }

        #endregion


        protected void ActiveReletedButtons()
        {
            btnUpload.Attributes.Add("onclick", "Open_ImageDetailWindow(" + 0 + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany) + ")");
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_Admin = new WS_DentaSoft.WS_Admin();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_Admin.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["Admin_MCompany_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    ViewState["CompanyID"] = 0;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["Search_From_TextChange"] = false;

                    Set_Validator_Error_Message();
                    Set_Operation_Button();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Fill_Combo();

                    ActiveReletedButtons();

                    txtOrganizationDesc.Text = objLogin_Information.LoginOrganization;
                    hdfOrganizationID.Value = Convert.ToString(objLogin_Information.LoginOrganizationID);

                    if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.LoginLanguageID != (byte)BL_Common.Common.Enum_Auto_Common_Language.English))
                    {
                        BL_Common.Form_Common_Method.Set_Screen_Control_Text(SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmMCompany);
                    }

                    //*** Address Contact Grid
                    Set_Grid_Value_From_DataSet_For_ClassInformation();
                    if (
                        objLogin_Information.MultiLanguageSupported == false
                        ||
                        (objLogin_Information.OrganizationLanguageID == objLogin_Information.LoginLanguageID)
                        )
                    {
                        grdAddressInformation.Columns[pconst_grd_ColIndex_Attribute1].Visible = false;
                        grdContactInformation.Columns[pconst_grd_ColIndex_Attribute1].Visible = false;
                        grdTaxInformation.Columns[pconst_grd_ColIndex_Attribute1].Visible = false;
                        //grdDocumentInformation.Columns[pconst_grd_ColIndex_Attribute1].Visible = false;

                        grdAddressInformation.Columns[pconst_grd_ColIndex_Description1].Visible = false;
                        grdContactInformation.Columns[pconst_grd_ColIndex_Description1].Visible = false;
                        grdTaxInformation.Columns[pconst_grd_ColIndex_Description1].Visible = false;
                        // grdDocumentInformation.Columns[pconst_grd_ColIndex_Description1].Visible = false;

                        if (objLogin_Information.MultiLanguageSupported == false)
                        {
                            grdAddressInformation.Columns[pconst_grd_ColIndex_Code].Visible = false;
                            grdContactInformation.Columns[pconst_grd_ColIndex_Code].Visible = false;
                            grdTaxInformation.Columns[pconst_grd_ColIndex_Code].Visible = false;
                            //grdDocumentInformation.Columns[pconst_grd_ColIndex_Code].Visible = false;

                            grdAddressInformation.Columns[pconst_grd_ColIndex_OtherLanguage].Visible = false;
                            grdContactInformation.Columns[pconst_grd_ColIndex_OtherLanguage].Visible = false;
                            grdTaxInformation.Columns[pconst_grd_ColIndex_OtherLanguage].Visible = false;
                            // grdDocumentInformation.Columns[pconst_grd_ColIndex_OtherLanguage].Visible = false;
                        }
                    }
                    //*** Address Contact Grid

                    if (SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows.Count != 0)
                    {
                        if ((Convert.ToBoolean(SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtype"]) == false) && (Convert.ToBoolean(SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtypeIsDefault"]) == false))
                        {
                            ViewState["AutomaticNumberingSystem"] = true;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
                            rqfvCode.Enabled = false;
                        }
                        else
                        {
                            ViewState["AutomaticNumberingSystem"] = false;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                        }
                    }

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }
                finally
                {
                    objWS_Admin = null;
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                objWS_Admin = new WS_DentaSoft.WS_Admin();
                string varCompanyCode = "";
                int varError_Number = 0;

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    //*** Address Contact Grid
                    if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        //$$$ If Screen is in edit mode then update record
                        if (chkRemoveLogo.Checked == true)
                        {
                            Session["ScanImage"] = "";
                        }

                        if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true)
                        {
                            DataSet Sql_MyDataSet = new DataSet();
                            Sql_MyDataSet = (DataSet)Session["Admin_MCompany_DataSet"];

                            pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                            //*** Screen wise changes for parameters
                            varError_Number = objWS_Admin.Admin_MCompany_Update(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, objLogin_Information.LoginLanguageID, Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_Admin_MCompany].Rows[pvarDataSet_RowCounter]["CompanyID"]), txtCode.Text.Trim(), txtDescription.Text.Trim(), Convert.ToByte(cmbCompanyCurrency.SelectedValue), Convert.ToInt32(hdfChartOfAccountID.Value), objLogin_Information.OrganizationLanguageID, Convert.ToInt32(hdfCalendarID.Value), Session["ScanImage"] as byte[], Convert.ToByte(cmbNatureOfBusiness.SelectedValue), objLogin_Information.LoginUserID, Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]), (DataSet)Session["Admin_MCompany_InfoType_DataSet"]);
                            Sql_MyDataSet = null;

                            //$$$ If update into database is sucessful
                            if (varError_Number == 0)
                            {
                                //$$$ If insert into dataset is sucessful
                                if (Update_Into_DataSet() == true)
                                {
                                    //ViewState["IsUpdatedLogo"] = true;
                                    Set_Control_Value_From_DataSet();
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                }
                                //$$$ If update into dataset is not sucessful
                                else
                                {
                                    Clear_Page_Control();
                                    Set_Operation_Button();

                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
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
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                            }
                        }
                        //$$$ If Screen is in insert mode then inseert record
                        else
                        {
                            //*** Screen wise changes for parameters
                            varError_Number = objWS_Admin.Admin_MCompany_Insert(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, objLogin_Information.LoginLanguageID, txtCode.Text.Trim(), txtDescription.Text.Trim(), Convert.ToByte(cmbCompanyCurrency.SelectedValue), Convert.ToInt32(hdfChartOfAccountID.Value), objLogin_Information.OrganizationLanguageID, Convert.ToInt32(hdfCalendarID.Value), Session["ScanImage"] as byte[], Convert.ToByte(cmbNatureOfBusiness.SelectedValue), objLogin_Information.LoginUserID, objLogin_Information.LoginUserID, Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]), (DataSet)Session["Admin_MCompany_InfoType_DataSet"], out varCompanyCode);

                            //$$$ If insert into database is sucessful
                            if (varError_Number == 0)
                            {
                                Clear_Page_Control();
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + varCompanyCode;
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
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    //$$$ If Screen is in edit mode
                    if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true)
                    {
                        ajxmngr.Alert(ex.Message);
                    }
                    //$$$ If Screen is in insert mode
                    else
                    {
                        ajxmngr.Alert(ex.Message);
                    }
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }
                finally
                {
                    objWS_Admin = null;
                }
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            objWS_Admin = new WS_DentaSoft.WS_Admin();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchReasult;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes for parameter
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchReasult = objWS_Admin.Admin_MCompany_Search(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, txtCode.Text.Trim(), txtDescription.Text.Trim(), 0, 0, 0, 0, 0, 0, false, out Sql_MyDataSet, out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {
                    SearchReasult = objWS_Admin.Admin_MCompany_Search(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, txtCode.Text.Trim(), txtDescription.Text.Trim(), Convert.ToByte(cmbCompanyCurrency.SelectedValue), Convert.ToInt32(hdfChartOfAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartOfAccountID.Value), Convert.ToInt32(hdfOrganizationID.Value), Convert.ToInt32(hdfCalendarID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCalendarID.Value), 0, Convert.ToByte(cmbNatureOfBusiness.SelectedValue), false, out Sql_MyDataSet, out SQL_MyDataAdapter);
                }
                //$$$ If in search system found records
                if (SearchReasult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["Admin_MCompany_DataSet"] = Sql_MyDataSet;
                    Session["Admin_MCompany_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();


                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Admin_MCompany].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
            finally
            {
                objWS_Admin = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = (Convert.ToInt32(ViewState["DataSet_RowCounter"]) - 1);

                Set_Control_Value_From_DataSet();
                Set_Navigate_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MovePrevious]["Description"].ToString();
            }
            catch (Exception ex)
            { 
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
        }

        protected void lnkbtnNext_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = (Convert.ToInt32(ViewState["DataSet_RowCounter"]) + 1);
                Set_Control_Value_From_DataSet();
                Set_Navigate_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveNext]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            DataSet Sql_MyDataSet = new DataSet();

            try
            {
                Sql_MyDataSet = (DataSet)Session["Admin_MCompany_DataSet"];


                varMoveToRecordCounter = Convert.ToInt32(txtRecord.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtRecord.Text) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_Admin_MCompany].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(txtRecord.Text) - 1;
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            try
            {
                //$$$ If Screen in edit mode
                if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["Admin_MCompany_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_Admin_MCompany].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["Admin_MCompany_DataSet"] = Sql_MyDataSet;

                        if (Convert.ToInt32(ViewState["DataSet_RowCounter"]) >= Sql_MyDataSet.Tables[pconstDataSet_Table_Admin_MCompany].Rows.Count)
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
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                    }

                }
                //$$$ If Screen in insert mode
                else
                {
                    Clear_Page_Control();
                    Set_Operation_Button();
                }
            }
            catch (Exception ex)

            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        protected void imgbtnCompanyCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCode_TextChanged(sender, e);
        }

        protected void txtCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["Code"].ToString() != "")
            {
                txtCode.Text = My_DataRow["Code"].ToString();
                txtDescription.Text = My_DataRow["Description"].ToString();
                ViewState["Search_From_TextChange"] = true;
                btnSearch_Click(sender, e);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
            }
        }

        protected void imgbtnChartOfAccount_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtChartofAccountCode_TextChanged(sender, e);
        }

        protected void txtChartofAccountCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MChartOfAccount, txtChartOfAccountCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtChartOfAccountCode.ID, out My_DataRow);
            hdfChartOfAccountID.Value = My_DataRow["ID"].ToString();
            txtChartOfAccountCode.Text = My_DataRow["Code"].ToString();
            txtChartOfAccount.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;

            if (hdfChartOfAccountID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCalendarCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtChartOfAccountCode);
            }
        }

        protected void imgbtnCalendar_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCalendarCode_TextChanged(sender, e);
        }

        protected void txtCalendarCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCalendar, txtCalendarCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCalendarCode.ID, out My_DataRow);
            hdfCalendarID.Value = My_DataRow["ID"].ToString();
            txtCalendarCode.Text = My_DataRow["Code"].ToString();
            txtCalendar.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (hdfCalendarID.Value == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCalendarCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbAddress);
            }
        }


        //for (int i = 0; i < rdtabDetailInformation.Tabs.Count; i++)
        //{
        //    if (rdtabDetailInformation.Tabs[i].Selected == true)
        //    {
        //        if (rdtabDetailInformation.Tabs.Count > (i + 1))
        //        {
        //            rdtabDetailInformation.Tabs[i + 1].Selected = true;
        //            rdtabDetailInformation.Tabs[i + 1].PageView.Selected = true;
        //            rdtabDetailInformation.Tabs[i + 1].Focus();
        //            return;
        //        }
        //        else
        //        {
        //            rdtabDetailInformation.Tabs[0].Selected = true;
        //            rdtabDetailInformation.Tabs[0].PageView.Selected = true;
        //            rdtabDetailInformation.Tabs[0].Focus();
        //            return;
        //        }
        //    }
        //}
        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });

            switch (Convert.ToByte(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.GlobalKeyPress:
                    {
                        BL_Common.Form_Common_Method.Open_Global_Page(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromLinkPage:
                    {
                        if (Convert.ToInt16(varSearchComponent[1]) == 0)
                        {
                            if (Session["ScanImage"] != null)
                            {
                                rbimgCompanyLogo.Visible = true;
                                rbimgCompanyLogo.ImageUrl = DBNull.Value.ToString();
                                rbimgCompanyLogo.DataValue = Session["ScanImage"] as byte[];
                                rbimgCompanyLogo.DataBind();
                                BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, rbimgCompanyLogo.ID, false);
                                hdfSoftwareSubComponentID.Value = "";

                            }
                            else
                            {
                                rbimgCompanyLogo.Visible = false;
                            }
                        }
                        else if (Convert.ToInt16(varSearchComponent[1]) == 1)
                        {
                            Session["ScanImage"] = null;
                            rbimgCompanyLogo.ImageUrl = DBNull.Value.ToString();
                            rbimgCompanyLogo.DataValue = null;
                            rbimgCompanyLogo.DataBind();
                            rbimgCompanyLogo.Visible = false;
                        }
                        hdfSoftwareSubComponentID.Value = "";
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                        return;
                    }
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);
                        
                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(txtCode);
                                            varControlArrayList.Add(txtDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            if ((txtCode.Text != "") && (txtDescription.Text != ""))
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                btnSearch_Click(sender, e);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MChartOfAccount:
                                    {
                                        if (varSearchComponent[2].ToString() == txtChartOfAccountCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfChartOfAccountID);
                                            varControlArrayList.Add(txtChartOfAccountCode);
                                            varControlArrayList.Add(txtChartOfAccount);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfChartOfAccountID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCalendarCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtChartOfAccountCode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCalendar:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCalendarCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCalendarID);
                                            varControlArrayList.Add(txtCalendarCode);
                                            varControlArrayList.Add(txtCalendar);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfCalendarID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCalendarCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbAddress);
                                            }
                                        }
                                    }
                                    break;
                            }

                            Session[BL_Common.Common.Const_Search_Component_Session] = null;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                    }
                    break;
            }
        }

        //*** Address, Contact, Tax, Document
        #region Address_Grid_Related_Code

        protected void cmbAddress_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbAddress.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                txtAddressClassDescription.Text = (cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("lblDescription") as Label).Text;

                ViewState["Edit_Address_GridRow"] = true;
                ViewState["Set_Address_Grid_ControlWise_Information"] = true;

                ViewState["Address_SelectedIndex"] = cmbAddress.SelectedIndex;
                ViewState["Address_Class_ID"] = cmbAddress.SelectedValue;
                ViewState["Address_SelectedIndex_IsDeactivate"] = (cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("hdfIsDeactivate") as HiddenField).Value;
                grdAddressInformation.DataSource = (Session["Admin_MCompany_InfoType_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Address_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_Class_ID"].ToString()));
                grdAddressInformation.Rebind();
            }
            else
            {
                txtAddressClassDescription.Text = "";

                ViewState["Address_SelectedIndex"] = 0;
                ViewState["Address_Class_ID"] = 0;
                grdAddressInformation.Rebind();
            }
        }

        protected void imgbtnAddressClassCancel_OnClick(object sender, EventArgs e)
        {
            if (cmbAddress.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ViewState["Set_Address_Grid_ControlWise_Information"] = true;
                BL_Common.Common_Admin_ClassDetailInformation.Reset_GridAndDataSet_AddressContactInfo((Session["Admin_MCompany_InfoType_DataSet"] as DataSet), (Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany)] as DataSet), Convert.ToInt32(ViewState["Address_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_Class_ID"]), false);
                grdAddressInformation.Rebind();
                (cmbAddress.Items[Convert.ToInt32(ViewState["Address_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_SelectedIndex"])].FindControl("ckInfoAvailable") as CheckBox).Checked = false;
                BL_Common.Common_Admin_ClassDetailInformation.Select_For_Repeated_Infosubtype(cmbAddress);
            }
        }

        protected void imgbtnAddressClassConfirm_OnClick(object sender, EventArgs e)
        {
            if (cmbAddress.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                Check_And_Update_Address_Contact_Information(BL_Common.Common.Enum_Auto_admin_infotype.Address);
            }
        }

        protected void grdAddressInformation_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Edit_Address_GridRow"]) == true)
            {
                for (int i = 0; i < grdAddressInformation.Items.Count; i++)
                {
                    grdAddressInformation.Items[i].Edit = true;
                }
                grdAddressInformation.Rebind();
                ViewState["Edit_Address_GridRow"] = false;
            }

            if (Convert.ToBoolean(ViewState["Set_Address_Grid_ControlWise_Information"]) == true)
            {
                if (BL_Common.Common_Admin_ClassDetailInformation.Set_AddressContact_Value_From_Datail_DataSet(Session, (DataSet)Session["Admin_MCompany_InfoType_DataSet"], grdAddressInformation, Convert.ToInt32(cmbAddress.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAddress.SelectedValue)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["Set_Address_Grid_ControlWise_Information"] = false;
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetAddressContactDetail]["Description"].ToString());
                }
            }
        }

        protected void grdAddressInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Common_Admin_ClassDetailInformation.Set_Grid_Control(Session, grdAddressInformation, cmbAddress, imgbtnAddressClassCancel, imgbtnAddressClassConfirm, pconst_grd_OtherLanguage, e);
            if (e.Item.IsInEditMode == true)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                ImageButton btnOtherLanguage = (ImageButton)item[pconst_grd_OtherLanguage].FindControl("imgbtnLanguage");
                btnOtherLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window_ForAddCont(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany) + ",'" + ViewState["CompanyID"].ToString() + "'," + 0 + ", " + (item[pconst_grd_ClassAttributeID].Controls[0] as TextBox).Text + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Address) + ")");
            }
        }

        protected void grdAddressInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdAddressInformation.DataSource = (Session["Admin_MCompany_InfoType_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Address_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_Class_ID"]));//txtAddressClassCode.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAddressClassCode.Text));
            }
        }

        #endregion

        #region Contact_Grid_Related_Code

        protected void cmbContact_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbContact.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                txtContactClassDescription.Text = (cmbContact.Items[cmbContact.SelectedIndex].FindControl("lblDescription") as Label).Text;

                ViewState["Edit_Contact_GridRow"] = true;
                ViewState["Set_Contact_Grid_ControlWise_Information"] = true;

                ViewState["Contact_SelectedIndex"] = cmbContact.SelectedIndex;
                ViewState["Contact_Class_ID"] = cmbContact.SelectedValue;
                ViewState["Contact_SelectedIndex_IsDeactivate"] = (cmbContact.Items[cmbContact.SelectedIndex].FindControl("hdfIsDeactivate") as HiddenField).Value;
                grdContactInformation.DataSource = (Session["Admin_MCompany_InfoType_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Contact_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_Class_ID"].ToString()));
                grdContactInformation.Rebind();
            }
            else
            {
                txtContactClassDescription.Text = "";

                ViewState["Contact_SelectedIndex"] = 0;
                ViewState["Contact_Class_ID"] = 0;
                grdContactInformation.Rebind();
            }
        }

        protected void imgbtnContactClassCancel_OnClick(object sender, EventArgs e)
        {
            if (cmbContact.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ViewState["Set_Contact_Grid_ControlWise_Information"] = true;
                BL_Common.Common_Admin_ClassDetailInformation.Reset_GridAndDataSet_AddressContactInfo((Session["Admin_MCompany_InfoType_DataSet"] as DataSet), (Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany)] as DataSet), Convert.ToInt32(ViewState["Contact_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_Class_ID"]), false);
                grdContactInformation.Rebind();
                (cmbContact.Items[Convert.ToInt32(ViewState["Contact_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_SelectedIndex"])].FindControl("ckInfoAvailable") as CheckBox).Checked = false;
            }
        }

        protected void imgbtnContactClassConfirm_OnClick(object sender, EventArgs e)
        {
            if (cmbContact.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                Check_And_Update_Address_Contact_Information(BL_Common.Common.Enum_Auto_admin_infotype.Contact);
            }
        }

        protected void grdContactInformation_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Edit_Contact_GridRow"]) == true)
            {
                for (int i = 0; i < grdContactInformation.Items.Count; i++)
                {
                    grdContactInformation.Items[i].Edit = true;
                }
                grdContactInformation.Rebind();
                ViewState["Edit_Contact_GridRow"] = false;
            }

            if (Convert.ToBoolean(ViewState["Set_Contact_Grid_ControlWise_Information"]) == true)
            {
                if (BL_Common.Common_Admin_ClassDetailInformation.Set_AddressContact_Value_From_Datail_DataSet(Session, (DataSet)Session["Admin_MCompany_InfoType_DataSet"], grdContactInformation, Convert.ToInt32(cmbContact.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbContact.SelectedValue)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["Set_Contact_Grid_ControlWise_Information"] = false;
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetAddressContactDetail]["Description"].ToString());
                }
            }
        }

        protected void grdContactInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Common_Admin_ClassDetailInformation.Set_Grid_Control(Session, grdContactInformation, cmbContact, imgbtnContactClassCancel, imgbtnContactClassConfirm, pconst_grd_OtherLanguage, e);
            if (e.Item.IsInEditMode == true)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                ImageButton btnOtherLanguage = (ImageButton)item[pconst_grd_OtherLanguage].FindControl("imgbtnLanguage");
                btnOtherLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window_ForAddCont(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany) + ",'" + ViewState["CompanyID"].ToString() + "'," + 0 + ", " + (item[pconst_grd_ClassAttributeID].Controls[0] as TextBox).Text + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Contact) + ")");
            }
        }

        protected void grdContactInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdContactInformation.DataSource = (Session["Admin_MCompany_InfoType_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Contact_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_Class_ID"]));//txtContactClassCode.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtContactClassCode.Text));
            }
        }

        #endregion

        #region Tax_Grid_Related_Code

        protected void cmbTax_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbTax.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                txtTaxClassDescription.Text = (cmbTax.Items[cmbTax.SelectedIndex].FindControl("lblDescription") as Label).Text;

                ViewState["Edit_Tax_GridRow"] = true;
                ViewState["Set_Tax_Grid_ControlWise_Information"] = true;

                ViewState["Tax_SelectedIndex"] = cmbTax.SelectedIndex;
                ViewState["Tax_Class_ID"] = cmbTax.SelectedValue;
                ViewState["Tax_SelectedIndex_IsDeactivate"] = (cmbTax.Items[cmbTax.SelectedIndex].FindControl("hdfIsDeactivate") as HiddenField).Value;
                grdTaxInformation.DataSource = (Session["Admin_MCompany_InfoType_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Tax_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Tax_Class_ID"].ToString()));
                grdTaxInformation.Rebind();
            }
            else
            {
                txtTaxClassDescription.Text = "";

                ViewState["Tax_SelectedIndex"] = 0;
                ViewState["Tax_Class_ID"] = 0;
                grdTaxInformation.Rebind();
            }
        }

        protected void imgbtnTaxClassCancel_OnClick(object sender, EventArgs e)
        {
            if (cmbTax.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ViewState["Set_Tax_Grid_ControlWise_Information"] = true;
                BL_Common.Common_Admin_ClassDetailInformation.Reset_GridAndDataSet_AddressContactInfo((Session["Admin_MCompany_InfoType_DataSet"] as DataSet), (Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany)] as DataSet), Convert.ToInt32(ViewState["Tax_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Tax_Class_ID"]), false);
                grdTaxInformation.Rebind();
                (cmbTax.Items[Convert.ToInt32(ViewState["Tax_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Tax_SelectedIndex"])].FindControl("ckInfoAvailable") as CheckBox).Checked = false;
            }
        }

        protected void imgbtnTaxClassConfirm_OnClick(object sender, EventArgs e)
        {
            if (cmbTax.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                Check_And_Update_Address_Contact_Information(BL_Common.Common.Enum_Auto_admin_infotype.Tax);
            }
        }

        protected void grdTaxInformation_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Edit_Tax_GridRow"]) == true)
            {
                for (int i = 0; i < grdTaxInformation.Items.Count; i++)
                {
                    grdTaxInformation.Items[i].Edit = true;
                }
                grdTaxInformation.Rebind();
                ViewState["Edit_Tax_GridRow"] = false;
            }

            if (Convert.ToBoolean(ViewState["Set_Tax_Grid_ControlWise_Information"]) == true)
            {
                if (BL_Common.Common_Admin_ClassDetailInformation.Set_AddressContact_Value_From_Datail_DataSet(Session, (DataSet)Session["Admin_MCompany_InfoType_DataSet"], grdTaxInformation, Convert.ToInt32(cmbTax.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbTax.SelectedValue)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["Set_Tax_Grid_ControlWise_Information"] = false;
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetAddressContactDetail]["Description"].ToString());
                }
            }
        }

        protected void grdTaxInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Common_Admin_ClassDetailInformation.Set_Grid_Control(Session, grdTaxInformation, cmbTax, imgbtnTaxClassCancel, imgbtnTaxClassConfirm, pconst_grd_OtherLanguage, e);
            if (e.Item.IsInEditMode == true)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                ImageButton btnOtherLanguage = (ImageButton)item[pconst_grd_OtherLanguage].FindControl("imgbtnLanguage");
                btnOtherLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window_ForAddCont(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany) + ",'" + ViewState["CompanyID"].ToString() + "'," + 0 + ", " + (item[pconst_grd_ClassAttributeID].Controls[0] as TextBox).Text + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Tax) + ")");
            }
        }

        protected void grdTaxInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdTaxInformation.DataSource = (Session["Admin_MCompany_InfoType_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Tax_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Tax_Class_ID"]));//txtTaxClassCode.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTaxClassCode.Text));
            }
        }

        #endregion

        //#region Document_Grid_Related_Code

        //protected void cmbDocument_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    if (cmbDocument.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
        //    {
        //        txtDocumentClassDescription.Text = (cmbDocument.Items[cmbDocument.SelectedIndex].FindControl("lblDescription") as Label).Text;

        //        ViewState["Edit_Document_GridRow"] = true;
        //        ViewState["Set_Document_Grid_ControlWise_Information"] = true;

        //        ViewState["Document_SelectedIndex"] = cmbDocument.SelectedIndex;
        //        ViewState["Document_Class_ID"] = cmbDocument.SelectedValue;
        //        ViewState["Document_SelectedIndex_IsDeactivate"] = (cmbDocument.Items[cmbDocument.SelectedIndex].FindControl("hdfIsDeactivate") as HiddenField).Value;
        //        grdDocumentInformation.DataSource = (Session["Admin_MCompany_InfoType_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Document_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Document_Class_ID"].ToString()));
        //        grdDocumentInformation.Rebind();
        //    }
        //    else
        //    {
        //        txtDocumentClassDescription.Text = "";

        //        ViewState["Document_SelectedIndex"] = 0;
        //        ViewState["Document_Class_ID"] = 0;
        //        grdDocumentInformation.Rebind();
        //    }
        //}

        //protected void imgbtnDocumentClassCancel_OnClick(object sender, EventArgs e)
        //{
        //    if (cmbDocument.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
        //    {
        //        ViewState["Set_Document_Grid_ControlWise_Information"] = true;
        //        BL_Common.Common_Admin_ClassDetailInformation.Reset_GridAndDataSet_AddressContactInfo((Session["Admin_MCompany_InfoType_DataSet"] as DataSet), (Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany)] as DataSet), Convert.ToInt32(ViewState["Document_Class_ID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Document_Class_ID"]), false);
        //        grdDocumentInformation.Rebind();
        //        (cmbDocument.Items[Convert.ToInt32(ViewState["Document_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Document_SelectedIndex"])].FindControl("ckInfoAvailable") as CheckBox).Checked = false;
        //    }
        //}

        //protected void imgbtnDocumentClassConfirm_OnClick(object sender, EventArgs e)
        //{
        //    if (cmbDocument.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
        //    {
        //        Check_And_Update_Address_Contact_Information(BL_Common.Common.Enum_Auto_admin_infotype.Document);
        //    }
        //}

        //protected void grdDocumentInformation_PreRender(object source, EventArgs e)
        //{
        //    if (Convert.ToBoolean(ViewState["Edit_Document_GridRow"]) == true)
        //    {
        //        for (int i = 0; i < grdDocumentInformation.Items.Count; i++)
        //        {
        //            grdDocumentInformation.Items[i].Edit = true;
        //        }
        //        grdDocumentInformation.Rebind();
        //        ViewState["Edit_Document_GridRow"] = false;
        //    }

        //    if (Convert.ToBoolean(ViewState["Set_Document_Grid_ControlWise_Information"]) == true)
        //    {
        //        if (BL_Common.Common_Admin_ClassDetailInformation.Set_AddressContact_Value_From_Datail_DataSet(Session, (DataSet)Session["Admin_MCompany_InfoType_DataSet"], grdDocumentInformation, Convert.ToInt32(cmbDocument.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDocument.SelectedValue)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
        //        {
        //            ViewState["Set_Document_Grid_ControlWise_Information"] = false;
        //        }
        //        else
        //        {
        //            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetAddressContactDetail]["Description"].ToString());
        //        }
        //    }
        //}

        //protected void grdDocumentInformation_ItemDataBound(object sender, GridItemEventArgs e)
        //{
        //    BL_Common.Common_Admin_ClassDetailInformation.Set_Grid_Control(Session, grdDocumentInformation, cmbDocument, imgbtnDocumentClassCancel, imgbtnDocumentClassConfirm, pconst_grd_OtherLanguage, e);
        //    if (e.Item.IsInEditMode == true)
        //    {
        //        GridEditableItem item = (GridEditableItem)e.Item;
        //        ImageButton btnOtherLanguage = (ImageButton)item[pconst_grd_OtherLanguage].FindControl("imgbtnLanguage");
        //        btnOtherLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window_ForAddCont(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany) + ",'" + ViewState["CompanyID"].ToString() + "'," + 0 + ", " + (item[pconst_grd_ClassAttributeID].Controls[0] as TextBox).Text + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Document) + ")");
        //    }
        //}

        //protected void grdDocumentInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        //{
        //    if (e.RebindReason == GridRebindReason.ExplicitRebind)
        //    {
        //        grdDocumentInformation.DataSource = (Session["Admin_MCompany_InfoType_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Document_Class_ID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Document_Class_ID"]));//txtDocumentClassCode.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDocumentClassCode.Text));
        //    }
        //}

        //#endregion

        protected BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Check_And_Update_Address_Contact_Information(BL_Common.Common.Enum_Auto_admin_infotype enuminfotype)
        {
            try
            {
                if ((enuminfotype == BL_Common.Common.Enum_Auto_admin_infotype.Address || enuminfotype == BL_Common.Common.Enum_Auto_admin_infotype.All) && cmbAddress.SelectedIndex != -1)
                {
                    if (Convert.ToBoolean((cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("hdfIsDeactivate") as HiddenField).Value == "" ? "false" : (cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("hdfIsDeactivate") as HiddenField).Value) == false)
                    {
                        DataSet SQL_MyDataSet_Address_Information = new DataSet();
                        SQL_MyDataSet_Address_Information = (Session["Admin_MCompany_InfoType_DataSet"] as DataSet);

                        ViewState["Edit_Address_GridRow"] = true;
                        ViewState["Set_Address_Grid_ControlWise_Information"] = true;

                        BL_Common.Common_Admin_ClassDetailInformation.Update_AddressContactInfo_Into_DataSet(Session, SQL_MyDataSet_Address_Information, grdAddressInformation, Convert.ToInt32(ViewState["Address_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_Class_ID"].ToString()));
                        if (BL_Common.Common_Admin_ClassDetailInformation.AddreessContact_Information_Exists(Session, SQL_MyDataSet_Address_Information, Convert.ToInt32(ViewState["Address_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_Class_ID"].ToString())))
                        {
                            if (BL_Common.Common_Admin_ClassDetailInformation.AddressContact_Saving_Validation(Session, SQL_MyDataSet_Address_Information, Convert.ToInt32(ViewState["Address_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_Class_ID"].ToString())) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                            {
                                cmbAddress.SelectedValue = ViewState["Address_Class_ID"].ToString();
                                txtAddressClassDescription.Text = (cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("lblDescription") as Label).Text;

                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CompulsaryField]["Description"].ToString());
                                rdtabDetailInformation.SelectedIndex = 0;
                                rdmulpageDetailInformation.SelectedIndex = 0;
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }

                            (cmbAddress.Items[Convert.ToInt32(ViewState["Address_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_SelectedIndex"].ToString())].FindControl("ckInfoAvailable") as CheckBox).Checked = true;
                            BL_Common.Common_Admin_ClassDetailInformation.Deselect_For_Repeated_Infosubtype(cmbAddress);
                        }
                        else
                        {
                            (cmbAddress.Items[Convert.ToInt32(ViewState["Address_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_SelectedIndex"].ToString())].FindControl("ckInfoAvailable") as CheckBox).Checked = false;
                            BL_Common.Common_Admin_ClassDetailInformation.Select_For_Repeated_Infosubtype(cmbAddress);
                        }
                        ViewState["Address_SelectedIndex"] = cmbAddress.SelectedIndex;
                        ViewState["Address_Class_ID"] = cmbAddress.SelectedValue;
                        ViewState["Address_SelectedIndex_IsDeactivate"] = (cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("hdfIsDeactivate") as HiddenField).Value;
                        Session["Admin_MCompany_InfoType_DataSet"] = SQL_MyDataSet_Address_Information;
                        grdAddressInformation.DataSource = (Session["Admin_MCompany_InfoType_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Address_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_Class_ID"].ToString()));
                        grdAddressInformation.Rebind();
                    }
                }

                if ((enuminfotype == BL_Common.Common.Enum_Auto_admin_infotype.Contact || enuminfotype == BL_Common.Common.Enum_Auto_admin_infotype.All) && cmbContact.SelectedIndex != -1)
                {
                    if (Convert.ToBoolean((cmbContact.Items[cmbContact.SelectedIndex].FindControl("hdfIsDeactivate") as HiddenField).Value == "" ? "false" : (cmbContact.Items[cmbContact.SelectedIndex].FindControl("hdfIsDeactivate") as HiddenField).Value) == false)
                    {

                        DataSet SQL_MyDataSet_Contact_Information = new DataSet();
                        SQL_MyDataSet_Contact_Information = (Session["Admin_MCompany_InfoType_DataSet"] as DataSet);

                        ViewState["Edit_Contact_GridRow"] = true;
                        ViewState["Set_Contact_Grid_ControlWise_Information"] = true;

                        BL_Common.Common_Admin_ClassDetailInformation.Update_AddressContactInfo_Into_DataSet(Session, SQL_MyDataSet_Contact_Information, grdContactInformation, Convert.ToInt32(ViewState["Contact_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_Class_ID"].ToString()));
                        if (BL_Common.Common_Admin_ClassDetailInformation.AddreessContact_Information_Exists(Session, SQL_MyDataSet_Contact_Information, Convert.ToInt32(ViewState["Contact_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_Class_ID"].ToString())))
                        {
                            if (BL_Common.Common_Admin_ClassDetailInformation.AddressContact_Saving_Validation(Session, SQL_MyDataSet_Contact_Information, Convert.ToInt32(ViewState["Contact_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_Class_ID"].ToString())) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                            {
                                cmbContact.SelectedValue = ViewState["Contact_Class_ID"].ToString();
                                txtContactClassDescription.Text = (cmbContact.Items[cmbContact.SelectedIndex].FindControl("lblDescription") as Label).Text;
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CompulsaryField]["Description"].ToString());
                                rdtabDetailInformation.SelectedIndex = 1;
                                rdmulpageDetailInformation.SelectedIndex = 1;
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                            (cmbContact.Items[Convert.ToInt32(ViewState["Contact_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_SelectedIndex"].ToString())].FindControl("ckInfoAvailable") as CheckBox).Checked = true;

                        }
                        else
                        {
                            (cmbContact.Items[Convert.ToInt32(ViewState["Contact_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_SelectedIndex"].ToString())].FindControl("ckInfoAvailable") as CheckBox).Checked = false;
                        }
                        ViewState["Contact_SelectedIndex"] = cmbContact.SelectedIndex;
                        ViewState["Contact_Class_ID"] = cmbContact.SelectedValue;
                        ViewState["Contact_SelectedIndex_IsDeactivate"] = (cmbContact.Items[cmbContact.SelectedIndex].FindControl("hdfIsDeactivate") as HiddenField).Value;
                        Session["Admin_MCompany_InfoType_DataSet"] = SQL_MyDataSet_Contact_Information;
                        grdContactInformation.DataSource = (Session["Admin_MCompany_InfoType_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Contact_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_Class_ID"].ToString()));
                        grdContactInformation.Rebind();
                    }
                }

                if ((enuminfotype == BL_Common.Common.Enum_Auto_admin_infotype.Tax || enuminfotype == BL_Common.Common.Enum_Auto_admin_infotype.All) && cmbTax.SelectedIndex != -1)
                {
                    if (Convert.ToBoolean((cmbTax.Items[cmbTax.SelectedIndex].FindControl("hdfIsDeactivate") as HiddenField).Value == "" ? "false" : (cmbTax.Items[cmbTax.SelectedIndex].FindControl("hdfIsDeactivate") as HiddenField).Value) == false)
                    {

                        DataSet SQL_MyDataSet_Tax_Information = new DataSet();
                        SQL_MyDataSet_Tax_Information = (Session["Admin_MCompany_InfoType_DataSet"] as DataSet);

                        ViewState["Edit_Tax_GridRow"] = true;
                        ViewState["Set_Tax_Grid_ControlWise_Information"] = true;

                        BL_Common.Common_Admin_ClassDetailInformation.Update_AddressContactInfo_Into_DataSet(Session, SQL_MyDataSet_Tax_Information, grdTaxInformation, Convert.ToInt32(ViewState["Tax_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Tax_Class_ID"].ToString()));
                        if (BL_Common.Common_Admin_ClassDetailInformation.AddreessContact_Information_Exists(Session, SQL_MyDataSet_Tax_Information, Convert.ToInt32(ViewState["Tax_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Tax_Class_ID"].ToString())))
                        {
                            if (BL_Common.Common_Admin_ClassDetailInformation.AddressContact_Saving_Validation(Session, SQL_MyDataSet_Tax_Information, Convert.ToInt32(ViewState["Tax_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Tax_Class_ID"].ToString())) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                            {
                                cmbTax.SelectedValue = ViewState["Tax_Class_ID"].ToString();
                                txtTaxClassDescription.Text = (cmbTax.Items[cmbTax.SelectedIndex].FindControl("lblDescription") as Label).Text;
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CompulsaryField]["Description"].ToString());
                                rdtabDetailInformation.SelectedIndex = 1;
                                rdmulpageDetailInformation.SelectedIndex = 1;
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                            (cmbTax.Items[Convert.ToInt32(ViewState["Tax_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Tax_SelectedIndex"].ToString())].FindControl("ckInfoAvailable") as CheckBox).Checked = true;

                        }
                        else
                        {
                            (cmbTax.Items[Convert.ToInt32(ViewState["Tax_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Tax_SelectedIndex"].ToString())].FindControl("ckInfoAvailable") as CheckBox).Checked = false;
                        }
                        ViewState["Tax_SelectedIndex"] = cmbTax.SelectedIndex;
                        ViewState["Tax_Class_ID"] = cmbTax.SelectedValue;
                        ViewState["Tax_SelectedIndex_IsDeactivate"] = (cmbTax.Items[cmbTax.SelectedIndex].FindControl("hdfIsDeactivate") as HiddenField).Value;
                        Session["Admin_MCompany_InfoType_DataSet"] = SQL_MyDataSet_Tax_Information;
                        grdTaxInformation.DataSource = (Session["Admin_MCompany_InfoType_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Tax_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Tax_Class_ID"].ToString()));
                        grdTaxInformation.Rebind();
                    }
                }

                //if ((enuminfotype == BL_Common.Common.Enum_Auto_admin_infotype.Document || enuminfotype == BL_Common.Common.Enum_Auto_admin_infotype.All) && cmbDocument.SelectedIndex != -1)
                //{
                //    if (Convert.ToBoolean((cmbDocument.Items[cmbDocument.SelectedIndex].FindControl("hdfIsDeactivate") as HiddenField).Value == "" ? "false" : (cmbDocument.Items[cmbDocument.SelectedIndex].FindControl("hdfIsDeactivate") as HiddenField).Value) == false)
                //    {

                //        DataSet SQL_MyDataSet_Document_Information = new DataSet();
                //        SQL_MyDataSet_Document_Information = (Session["Admin_MCompany_InfoType_DataSet"] as DataSet);

                //        ViewState["Edit_Document_GridRow"] = true;
                //        ViewState["Set_Document_Grid_ControlWise_Information"] = true;

                //        BL_Common.Common_Admin_ClassDetailInformation.Update_AddressContactInfo_Into_DataSet(Session, SQL_MyDataSet_Document_Information, grdDocumentInformation, Convert.ToInt32(ViewState["Document_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Document_Class_ID"].ToString()));
                //        if (BL_Common.Common_Admin_ClassDetailInformation.AddreessContact_Information_Exists(Session, SQL_MyDataSet_Document_Information, Convert.ToInt32(ViewState["Document_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Document_Class_ID"].ToString())))
                //        {
                //            if (BL_Common.Common_Admin_ClassDetailInformation.AddressContact_Saving_Validation(Session, SQL_MyDataSet_Document_Information, Convert.ToInt32(ViewState["Document_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Document_Class_ID"].ToString())) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                //            {
                //                cmbDocument.SelectedValue = ViewState["Document_Class_ID"].ToString();
                //                txtDocumentClassDescription.Text = (cmbDocument.Items[cmbDocument.SelectedIndex].FindControl("lblDescription") as Label).Text;
                //                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CompulsaryField]["Description"].ToString());
                //                rdtabDetailInformation.SelectedIndex = 1;
                //                rdmulpageDetailInformation.SelectedIndex = 1;
                //                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //            }
                //            (cmbDocument.Items[Convert.ToInt32(ViewState["Document_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Document_SelectedIndex"].ToString())].FindControl("ckInfoAvailable") as CheckBox).Checked = true;

                //        }
                //        else
                //        {
                //            (cmbDocument.Items[Convert.ToInt32(ViewState["Document_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Document_SelectedIndex"].ToString())].FindControl("ckInfoAvailable") as CheckBox).Checked = false;
                //        }
                //        ViewState["Document_SelectedIndex"] = cmbDocument.SelectedIndex;
                //        ViewState["Document_Class_ID"] = cmbDocument.SelectedValue;
                //        ViewState["Document_SelectedIndex_IsDeactivate"] = (cmbDocument.Items[cmbDocument.SelectedIndex].FindControl("hdfIsDeactivate") as HiddenField).Value;
                //        Session["Admin_MCompany_InfoType_DataSet"] = SQL_MyDataSet_Document_Information;
                //        grdDocumentInformation.DataSource = (Session["Admin_MCompany_InfoType_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Document_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Document_Class_ID"].ToString()));
                //        grdDocumentInformation.Rebind();
                //    }
                //}

                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch  
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
        }

        #region Search_Detail_Information_For_ClassInformation //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_For_ClassInformation()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Info_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataSet_Info_Information = BL_Common.Common_Admin_ClassDetailInformation.Search_Detail_Information(objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, 0, Convert.ToInt32(ViewState["CompanyID"]), 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany));
                Session["Admin_MCompany_InfoType_DataSet"] = SQL_MyDataSet_Info_Information;

                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Info_Information = null;
            }
            return returnVal;
        }

        #endregion

        #region Set_Grid_Value_From_DataSet_For_ClassInformation//Grid New Code

        private void Set_Grid_Value_From_DataSet_For_ClassInformation()
        {
            try
            {
                ViewState["Address_SelectedIndex"] = 0;
                ViewState["Address_Class_ID"] = cmbAddress.SelectedValue;
                if (cmbAddress.SelectedIndex != -1)
                {
                    txtAddressClassDescription.Text = (cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("lblDescription") as Label).Text;
                }
                else
                {
                    txtAddressClassDescription.Text = "";
                }

                ViewState["Contact_SelectedIndex"] = 0;
                ViewState["Contact_Class_ID"] = cmbContact.SelectedValue;
                if (cmbContact.SelectedIndex != -1)
                {
                    txtContactClassDescription.Text = (cmbContact.Items[cmbContact.SelectedIndex].FindControl("lblDescription") as Label).Text;
                }
                else
                {
                    txtContactClassDescription.Text = "";
                }

                ViewState["Tax_SelectedIndex"] = 0;
                ViewState["Tax_Class_ID"] = cmbTax.SelectedValue;
                if (cmbTax.SelectedIndex != -1)
                {
                    txtTaxClassDescription.Text = (cmbTax.Items[cmbTax.SelectedIndex].FindControl("lblDescription") as Label).Text;
                }
                else
                {
                    txtTaxClassDescription.Text = "";
                }

                //ViewState["Document_SelectedIndex"] = 0;
                //ViewState["Document_Class_ID"] = cmbDocument.SelectedValue;
                //if (cmbDocument.SelectedIndex != -1)
                //{
                //    txtDocumentClassDescription.Text = (cmbDocument.Items[cmbDocument.SelectedIndex].FindControl("lblDescription") as Label).Text;
                //}
                //else
                //{
                //    txtDocumentClassDescription.Text = "";
                //}

                ViewState["Edit_Address_GridRow"] = true;
                ViewState["Set_Address_Grid_ControlWise_Information"] = true;

                ViewState["Edit_Contact_GridRow"] = true;
                ViewState["Set_Contact_Grid_ControlWise_Information"] = true;

                ViewState["Edit_Tax_GridRow"] = true;
                ViewState["Set_Tax_Grid_ControlWise_Information"] = true;

                //ViewState["Edit_Document_GridRow"] = true;
                //ViewState["Set_Document_Grid_ControlWise_Information"] = true;

                if (Search_Detail_Information_For_ClassInformation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdAddressInformation.DataSource = (Session["Admin_MCompany_InfoType_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Address_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_Class_ID"].ToString()));
                    grdAddressInformation.DataBind();

                    grdContactInformation.DataSource = (Session["Admin_MCompany_InfoType_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Contact_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_Class_ID"].ToString()));
                    grdContactInformation.DataBind();

                    grdTaxInformation.DataSource = (Session["Admin_MCompany_InfoType_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Tax_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Tax_Class_ID"].ToString()));
                    grdTaxInformation.DataBind();

                    //grdDocumentInformation.DataSource = (Session["Admin_MCompany_InfoType_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Document_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Document_Class_ID"].ToString()));
                    //grdDocumentInformation.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion
        //*** Address, Contact, Tax, Document

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

    }
}
