using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using System.Web.Security;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Data;
using System.Data.SqlClient;
using Telerik.Web.UI;
using System.Net;
using System.Net.Sockets;
using System.Net.NetworkInformation;

namespace DentaSoft
{
    public partial class Index : System.Web.UI.Page
    {
        WS_DentaSoft.WS_Admin objWS_Admin;
        const string pconst_UserName = "DentaSoft_UserName";
        const string pconst_RememberMe = "DentaSoft_RememberMe";
        const string pconst_UserRoleType = "DentaSoft_UserRoleType";
        const string pconst_Organization = "DentaSoft_Organization";
        const string pconst_Company = "DentaSoft_Company";
        const string pconst_OrganizationUnit = "DentaSoft_OrganizationUnit";
        const string pconst_FinancialYear = "DentaSoft_FinancialYear";
        const string pconst_Language = "DentaSoft_Language";

        const string pconst_CP_UserName = "DentaSoft_CP_UserName";
        const string pconst_CP_RememberMe = "DentaSoft_CP_RememberMe";
        const string pconst_CP_UserRoleType = "DentaSoft_CP_UserRoleType";
        const string pconst_CP_Organization = "DentaSoft_CP_Organization";
        const string pconst_CP_Company = "DentaSoft_CP_Company";
        const string pconst_CP_OrganizationUnit = "DentaSoft_CP_OrganizationUnit";
        const string pconst_CP_FinancialYear = "DentaSoft_CP_FinancialYear";
        const string pconst_CP_Language = "DentaSoft_Language";


        #region Set_Validator_Error_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvUser.ErrorMessage = (ViewState["LoginDetails_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvPassword.ErrorMessage = (ViewState["LoginDetails_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvUserRoleType.ErrorMessage = (ViewState["LoginDetails_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString();
                rqfvCompany.ErrorMessage = (ViewState["LoginDetails_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                rqfvOrganizationUnit.ErrorMessage = (ViewState["LoginDetails_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString();
                rqfvFinancialYear.ErrorMessage = (ViewState["LoginDetails_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString();
                rqfvLanguage.ErrorMessage = (ViewState["LoginDetails_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString();

                captchaLogin.ErrorMessage = (ViewState["LoginDetails_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString();
                CPcaptchaLogin.ErrorMessage = (ViewState["LoginDetails_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString();

                rqfvRetypePassword.ErrorMessage = "Please confirm password.";
                rqfvNewPassword.ErrorMessage = "Please enter new password";
                rqfvOldPassword.ErrorMessage = "Please enter old password.";

                revNewPassword.ErrorMessage = (ViewState["LoginDetails_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFour]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((ViewState["LoginDetails_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        protected void Page_PreLoad(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                Session.Remove("LoginDetails_Initial_Information_Session");
                Session.Remove("Set_Advance_Login_Property");
            }
        }
        //rr
        private void Set_Cookies()
        {
            try
            {
                if (Request.Browser.Cookies == true)
                {
                    if ((pnlCompanyLogin.Visible == true) && (chkRememberME.Checked == true))
                    {
                        if (pnlUserSelection.Visible == true)
                        {
                            HttpCookie cookieUserName = new HttpCookie(pconst_UserName);
                            cookieUserName[pconst_UserName] = txtUser.Text.Trim();
                            cookieUserName.Expires = DateTime.MaxValue;
                            Response.Cookies.Add(cookieUserName);

                            HttpCookie cookieRememberMe = new HttpCookie(pconst_RememberMe);
                            cookieRememberMe[pconst_RememberMe] = chkRememberME.Checked.ToString();
                            cookieRememberMe.Expires = DateTime.MaxValue;
                            Response.Cookies.Add(cookieRememberMe);
                        }
                        if (pnlUserRoleTypeSelection.Visible == true)
                        {
                            HttpCookie cookieUserRoleType = new HttpCookie(pconst_UserRoleType);
                            cookieUserRoleType[pconst_UserRoleType] = cmbUserRoleType.SelectedValue;
                            cookieUserRoleType.Expires = DateTime.MaxValue;
                            Response.Cookies.Add(cookieUserRoleType);
                        }
                        if (pnlUserCompanyOUSelection.Visible == true)
                        {
                            HttpCookie cookieSelectedOrganization = new HttpCookie(pconst_Organization);
                            cookieSelectedOrganization[pconst_Organization] = cmbOrganization.SelectedValue;
                            cookieSelectedOrganization.Expires = DateTime.MaxValue;
                            Response.Cookies.Add(cookieSelectedOrganization);

                            HttpCookie cookieSelectedCompany = new HttpCookie(pconst_Company);
                            cookieSelectedCompany[pconst_Company] = cmbCompany.SelectedValue;
                            cookieSelectedCompany.Expires = DateTime.MaxValue;
                            Response.Cookies.Add(cookieSelectedCompany);

                            HttpCookie cookieSelectedOrganizationUnit = new HttpCookie(pconst_OrganizationUnit);
                            cookieSelectedOrganizationUnit[pconst_OrganizationUnit] = cmbOrganizationUnit.SelectedValue;
                            cookieSelectedOrganizationUnit.Expires = DateTime.MaxValue;
                            Response.Cookies.Add(cookieSelectedOrganizationUnit);

                            HttpCookie cookieSelectedFinancialYear = new HttpCookie(pconst_FinancialYear);
                            cookieSelectedFinancialYear[pconst_FinancialYear] = cmbFinancialYear.SelectedValue;
                            cookieSelectedFinancialYear.Expires = DateTime.MaxValue;
                            Response.Cookies.Add(cookieSelectedFinancialYear);

                            HttpCookie cookieSelectedLanguage = new HttpCookie(pconst_Language);
                            cookieSelectedLanguage[pconst_Language] = cmbLanguage.SelectedValue;
                            cookieSelectedLanguage.Expires = DateTime.MaxValue;
                            Response.Cookies.Add(cookieSelectedLanguage);
                        }
                    }
                    if ((pnlCustomerLogin.Visible == true) && (chkCPRememberME.Checked == true))
                    {
                        if (pnlCPUserSelection.Visible == true)
                        {
                            HttpCookie cookieCP_UserName = new HttpCookie(pconst_CP_UserName);
                            cookieCP_UserName[pconst_CP_UserName] = txtCPUser.Text.Trim();
                            cookieCP_UserName.Expires = DateTime.MaxValue;
                            Response.Cookies.Add(cookieCP_UserName);

                            HttpCookie cookieCP_RememberMe = new HttpCookie(pconst_CP_RememberMe);
                            cookieCP_RememberMe[pconst_CP_RememberMe] = chkCPRememberME.Checked.ToString();
                            cookieCP_RememberMe.Expires = DateTime.MaxValue;
                            Response.Cookies.Add(cookieCP_RememberMe);
                        }
                        if (pnlCPUserCompanyOUSelection.Visible == true)
                        {
                            HttpCookie cookieCP_SelectedOrganization = new HttpCookie(pconst_CP_Organization);
                            cookieCP_SelectedOrganization[pconst_CP_Organization] = cmbCPCompany.SelectedValue;
                            cookieCP_SelectedOrganization.Expires = DateTime.MaxValue;
                            Response.Cookies.Add(cookieCP_SelectedOrganization);

                            HttpCookie cookieCP_SelectedCompany = new HttpCookie(pconst_CP_Company);
                            cookieCP_SelectedCompany[pconst_CP_Company] = cmbCPCompany.SelectedValue;
                            cookieCP_SelectedCompany.Expires = DateTime.MaxValue;
                            Response.Cookies.Add(cookieCP_SelectedCompany);

                            HttpCookie cookieCP_SelectedOrganizationUnit = new HttpCookie(pconst_CP_OrganizationUnit);
                            cookieCP_SelectedOrganizationUnit[pconst_CP_OrganizationUnit] = cmbCPCompany.SelectedValue;
                            cookieCP_SelectedOrganizationUnit.Expires = DateTime.MaxValue;
                            Response.Cookies.Add(cookieCP_SelectedOrganizationUnit);

                            HttpCookie cookieCP_SelectedFinancialYear = new HttpCookie(pconst_CP_FinancialYear);
                            cookieCP_SelectedFinancialYear[pconst_CP_FinancialYear] = cmbCPFinancialYear.SelectedValue;
                            cookieCP_SelectedFinancialYear.Expires = DateTime.MaxValue;
                            Response.Cookies.Add(cookieCP_SelectedFinancialYear);

                            HttpCookie cookieCP_SelectedLanguage = new HttpCookie(pconst_CP_Language);
                            cookieCP_SelectedLanguage[pconst_CP_Language] = cmbLanguage.SelectedValue;
                            cookieCP_SelectedLanguage.Expires = DateTime.MaxValue;
                            Response.Cookies.Add(cookieCP_SelectedLanguage);
                        }
                    }
                }
                else
                {
                    ajxmngr.Alert((ViewState["LoginDetails_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString());
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void Get_Cookies()
        {
            try
            {
                if (pnlCompanyLogin.Visible == true)
                {
                    if (pnlUserSelection.Visible == true)
                    {
                        HttpCookie cookieUserName = Request.Cookies[pconst_UserName];
                        txtUser.Text = (cookieUserName == null ? "" : cookieUserName[pconst_UserName].ToString());
                        if (txtUser.Text == "")
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtUser);
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPassword);
                        }
                    }
                    if (pnlUserRoleTypeSelection.Visible == true)
                    {
                        HttpCookie cookieUserRoleType = Request.Cookies[pconst_UserRoleType];
                        cmbUserRoleType.SelectedValue = (cookieUserRoleType == null ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cookieUserRoleType[pconst_UserRoleType].ToString());
                        if (cmbUserRoleType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbUserRoleType);
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnRoleTypeLogin);
                        }
                    }
                    if (pnlUserCompanyOUSelection.Visible == true)
                    {
                        HttpCookie cookieSelectedOrganization = Request.Cookies[pconst_Organization];
                        cmbOrganization.SelectedValue = (cookieSelectedOrganization == null ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cookieSelectedOrganization[pconst_Organization].ToString());

                        if (Convert.ToByte(cmbUserRoleType.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Company_User)
                        {
                            HttpCookie cookieSelectedCompany = Request.Cookies[pconst_Company];
                            cmbCompany.SelectedValue = (cookieSelectedCompany == null ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cookieSelectedCompany[pconst_Company].ToString());

                            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbFinancialYear, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Admin_MCompanyfinancialyear, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToByte(cmbUserRoleType.SelectedValue), Convert.ToInt32(cmbCompany.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCompany.SelectedValue), false);
                            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbLanguage, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Language, BL_Common.Common.Enum_ComboListType.Clt_Boundid, true, false);

                            HttpCookie cookieSelectedFinancialYear = Request.Cookies[pconst_FinancialYear];
                            cmbFinancialYear.SelectedValue = (cookieSelectedFinancialYear == null ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cookieSelectedFinancialYear[pconst_FinancialYear].ToString());

                            HttpCookie cookieSelectedLanguage = Request.Cookies[pconst_Language];
                            cmbLanguage.SelectedValue = (cookieSelectedLanguage == null ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cookieSelectedLanguage[pconst_Language].ToString());
                            cmbOrganizationUnit.Items.Clear();
                            cmbOrganizationUnit.SelectedValue = "0";
                        }
                        if ((Convert.ToByte(cmbUserRoleType.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                        {
                            HttpCookie cookieSelectedCompany = Request.Cookies[pconst_Company];
                            cmbCompany.SelectedValue = (cookieSelectedCompany == null ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cookieSelectedCompany[pconst_Company].ToString());

                            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbOrganizationUnit, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, Convert.ToByte((ViewState["LoginDetails_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[0]["OrganizationLanguageID"]), Convert.ToByte((ViewState["LoginDetails_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[0]["OrganizationLanguageID"]), Convert.ToInt32(cmbCompany.SelectedValue), 0, Convert.ToInt32(ViewState["LoginUserID"]), false, false);

                            HttpCookie cookieSelectedOrganizationUnit = Request.Cookies[pconst_OrganizationUnit];
                            cmbOrganizationUnit.SelectedValue = (cookieSelectedOrganizationUnit == null ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cookieSelectedOrganizationUnit[pconst_OrganizationUnit].ToString());

                            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbFinancialYear, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Admin_MCompanyfinancialyear, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToByte(ViewState["UserRoleTypeID"]), Convert.ToInt32(cmbOrganizationUnit.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbOrganizationUnit.SelectedValue), false);
                            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbLanguage, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Language, BL_Common.Common.Enum_ComboListType.Clt_Boundid, true, false);

                            HttpCookie cookieSelectedFinancialYear = Request.Cookies[pconst_FinancialYear];
                            cmbFinancialYear.SelectedValue = (cookieSelectedFinancialYear == null ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cookieSelectedFinancialYear[pconst_FinancialYear].ToString());

                            HttpCookie cookieSelectedLanguage = Request.Cookies[pconst_Language];
                            cmbLanguage.SelectedValue = (cookieSelectedLanguage == null ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cookieSelectedLanguage[pconst_Language].ToString());
                        }
                        if (cmbCompany.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCompany);
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnUserRoleTypeLogin);
                        }
                    }
                }
                if (pnlCustomerLogin.Visible == true)
                {
                    if (pnlCPUserSelection.Visible == true)
                    {
                        HttpCookie cookieCP_UserName = Request.Cookies[pconst_CP_UserName];
                        txtCPUser.Text = (cookieCP_UserName == null ? "" : cookieCP_UserName[pconst_CP_UserName].ToString());
                        if (txtCPUser.Text == "")
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCPUser);
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCPPassword);
                        }
                    }
                    if (pnlCPUserCompanyOUSelection.Visible == true)
                    {
                        HttpCookie cookieCP_SelectedOrganization = Request.Cookies[pconst_CP_Organization];
                        cmbCPCompany.SelectedValue = (cookieCP_SelectedOrganization == null ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cookieCP_SelectedOrganization[pconst_CP_Organization].ToString());

                        HttpCookie cookieCP_SelectedCompany = Request.Cookies[pconst_CP_Company];
                        cmbCPCompany.SelectedValue = (cookieCP_SelectedCompany == null ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cookieCP_SelectedCompany[pconst_CP_Company].ToString());

                        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCPFinancialYear, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Admin_MCompanyfinancialyear, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User), Convert.ToInt32(cmbCPCompany.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCPCompany.SelectedValue), false);
                        HttpCookie cookieCP_SelectedFinancialYear = Request.Cookies[pconst_CP_FinancialYear];
                        cmbCPFinancialYear.SelectedValue = (cookieCP_SelectedFinancialYear == null ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cookieCP_SelectedFinancialYear[pconst_CP_FinancialYear].ToString());

                        HttpCookie cookieCP_SelectedLanguage = Request.Cookies[pconst_CP_Language];
                        cmbCPLanguage.SelectedValue = (cookieCP_SelectedLanguage == null ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cookieCP_SelectedLanguage[pconst_CP_Language].ToString());

                        if (cmbCPCompany.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCPCompany);
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnCPUserRoleTypeLogin);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void Company_Login()
        {
            ViewState["LoginCount"] = 0;
            ViewState["LastLoginUser1"] = "";
            ViewState["CustomerLogin"] = false;
            pnlCompanyLogin.Visible = true;
            pnlUserSelection.Visible = true;
            pnlUserRoleTypeSelection.Visible = false;
            pnlCustomerLogin.Visible = false;
            captchaLogin.Visible = false;
            Get_Cookies();
        }

        protected void Customer_Login()
        {
            ViewState["LoginCount"] = 0;
            ViewState["LastLoginUser1"] = "";
            ViewState["CustomerLogin"] = true;
            pnlCustomerLogin.Visible = true;
            pnlCPUserSelection.Visible = true;
            pnlCPUserCompanyOUSelection.Visible = false;
            pnlCompanyLogin.Visible = false;
            CPcaptchaLogin.Visible = false;
            Get_Cookies();
        }
        
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                Session["Login_Information"] = objLogin_Information;

                try
                {
                   
                    if (Check_Organization_Exists() == true)
                    {
                        objWS_Admin = new WS_DentaSoft.WS_Admin();
                        DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                        try
                        {
                            SQL_MyScreenInitialInformation_DataSet = objWS_Admin.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.Login_Details, Convert.ToByte(BL_Common.Common.Enum_Auto_Common_Language.English), 0, 0);
                            ViewState["LoginDetails_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                            if ((ViewState["LoginDetails_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation].Rows.Count != 0)
                            {
                                if ((Convert.ToByte((ViewState["LoginDetails_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[0]["OrganizationLanguageID"])) != Convert.ToByte(BL_Common.Common.Enum_Auto_Common_Language.English))
                                {
                                    BL_Common.Form_Common_Method.Set_Screen_Control_Text((ViewState["LoginDetails_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmLogin);
                                }
                            }

                            Set_Validator_Error_Message();
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtUser);

                            if (Request["CustomerLogin"] == null)
                            {
                                Company_Login();
                            }
                            else
                            {
                                Customer_Login();
                            }
                            hdfMsg1.Value = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight]["Description"].ToString();

                        }
                        catch (Exception ex)
                        {
                            ajxmngr.Alert(ex.Message);
                        }
                        finally
                        {
                            objWS_Admin = null;
                            SQL_MyScreenInitialInformation_DataSet = null;
                        }
                    }
                    else
                    {
                        Company_Login();
                        btnUserLogin.Enabled = false;
                        captchaLogin.Visible = false;
                        lnkbtnCreateOrganization.Visible = true;
                        objLogin_Information.LoginRoleTypeID = Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_User);
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnCreateOrganization);
                    }

                }
                catch (Exception ex)
                {
                    objLogin_Information = null;
                    ajxmngr.Alert(ex.Message);
                }
            }
        }

        private void Set_User_Login_Count()
        {
            if (Convert.ToInt32(ViewState["LoginCount"]) == 0)
            {
                ViewState["LastLoginUser1"] = txtUser.Text.Trim();
            }
            if (Convert.ToInt32(ViewState["LoginCount"]) > 0)
            {
                if (ViewState["LastLoginUser1"].ToString() != txtUser.Text.Trim())
                {
                    ViewState["LoginCount"] = 0;
                    ViewState["LastLoginUser1"] = txtUser.Text.Trim();
                    captchaLogin.Visible = false;
                    CPcaptchaLogin.Visible = false;
                }
            }
        }

        protected void btnUserLogin_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                if (Convert.ToBoolean(ViewState["CustomerLogin"]) == true)
                {
                    Set_User_Login_Count();
                    //if (Convert.ToInt32(ViewState["LoginCount"]) == 3)
                    //{
                    //    CPcaptchaLogin.Visible = true;
                    //    return;
                    //}
                    if (CPcaptchaLogin.IsValid == true)
                    {
                        objWS_Admin = new WS_DentaSoft.WS_Admin();
                        objLogin_Information.LoginApplicationID = Convert.ToByte(BL_Common.Common.Enum_Auto_MenuItem_Application.Client_Portal);

                        try
                        {
                            //bool varIsdeactivate;
                            //int varCustomerPortalID;
                            //bool varIncorrectLoginInformation;
                            //int varCustomerID;
                            //string varCustomerCode;
                            //string varCustomer;
                            //int varPreferenceFeedBackID;
                            //bool varNewlyCreated;

                            //if (objWS_Admin.Authenticate_Customer_Information(txtCPUser.Text.Trim(), txtCPPassword.Text.Trim(), out varIsdeactivate, out varCustomerPortalID, out varIncorrectLoginInformation, out varCustomerID, out varCustomerCode, out varCustomer, out varPreferenceFeedBackID, out varNewlyCreated) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                            //{
                            //    if (varIsdeactivate == true)
                            //    {
                            //        ajxmngr.Alert((ViewState["LoginDetails_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                            //        return;
                            //    }
                            //    else if (varIncorrectLoginInformation == true)
                            //    {
                            //        ViewState["LoginCount"] = (Convert.ToInt32(ViewState["LoginCount"]) + 1);
                            //        if (Convert.ToInt32(ViewState["LoginCount"]) == 5)
                            //        {
                            //            int returnVal = objWS_Admin.Deactivate_User(txtUser.Text.Trim(), true, Convert.ToInt16(BL_Common.Common.Enum_Auto_MenuItem_Application.Client_Portal));
                            //        }
                            //        ajxmngr.Alert((ViewState["LoginDetails_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                            //        return;
                            //    }
                            //    else
                            //    {
                            //        ViewState["LoginCustomerCode"] = varCustomerCode;
                            //        ViewState["LoginCustomer"] = varCustomer;
                            //        ViewState["LoginCustomerID"] = varCustomerID;
                            //        ViewState["PreferenceFeedBackID"] = varPreferenceFeedBackID;
                            //        ViewState["LoginUserID"] = varCustomerPortalID;
                            //        ViewState["LoginUser"] = txtUser.Text;
                            //        ViewState["UserRoleTypeID"] = BL_Common.Common.Enum_Auto_admin_userroletype.Company_User;

                            //        Set_Cookies();
                            //        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCPCompany, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany_Customer, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToByte((ViewState["LoginDetails_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[0]["OrganizationLanguageID"]), varCustomerID, false, true);

                            //        if (cmbCPCompany.Items.Count == 2)
                            //        {
                            //            cmbCPCompany.SelectedIndex = 1;

                            //            Set_Login_Property_For_Customer(objLogin_Information);

                            //            BL_Common.Common clsCommon = new BL_Common.Common();
                            //            Session[BL_Common.Common.Const_Application_Initial_Information] = clsCommon.Select_Application_Initial_Information(Convert.ToByte(objLogin_Information.LoginLanguageID));
                            //            clsCommon = null;

                            //            Response.Redirect("WebForm1.aspx", true);
                            //        }
                            //        else
                            //        {
                            //            pnlCPUserSelection.Visible = false;
                            //            pnlCPUserCompanyOUSelection.Visible = true;
                            //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCPCompany);
                            //        }
                            //        Get_Cookies();
                            //    }
                            //}
                        }
                        catch
                        {
                            ajxmngr.Alert((ViewState["LoginDetails_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                        }
                        finally
                        {
                            objWS_Admin = null;
                        }
                    }
                }
                else
                {
                    //if (Convert.ToInt32(ViewState["LoginCount"]) < 3)
                    //{
                    Set_User_Login_Count();
                    //}
                    //if ((Convert.ToInt32(ViewState["LoginCount"]) == 3) && (captchaLogin.Visible == false))
                    //{
                    //    captchaLogin.Visible = true;
                    //    return;
                    //}
                    if (captchaLogin.IsValid == true)
                    {
                        DataSet Sql_MyDataSet = new DataSet();
                        Sql_MyDataSet = new DataSet();

                        objWS_Admin = new WS_DentaSoft.WS_Admin();

                        objLogin_Information.LoginApplicationID = Convert.ToByte(BL_Common.Common.Enum_Auto_MenuItem_Application.Company);
                        try
                        {
                            bool varIsdeactivate;
                            bool varRoleNotMap;
                            bool varIncorrectLoginInformation;
                            int varUserID;
                            bool IsFirstTimeLogin;
                            string varMessage = string.Empty;
                            Sql_MyDataSet = new DataSet();
                            if (objWS_Admin.Authenticate_User_Information(txtUser.Text.Trim(), txtPassword.Text.Trim(), out varIsdeactivate, out varRoleNotMap, out varIncorrectLoginInformation, out varUserID, out IsFirstTimeLogin, out varMessage, Request.UserHostAddress) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                            {
                                ViewState["LoginUserID"] = varUserID;
                                if (IsFirstTimeLogin)
                                {
                                    rqfvRetypePassword.Enabled = true;
                                    rqfvRetypePassword.Visible = true;
                                    rqfvNewPassword.Enabled = true;
                                    rqfvNewPassword.Visible = true;
                                    rqfvOldPassword.Enabled = true;
                                    rqfvOldPassword.Visible = true;
                                    revNewPassword.Enabled = true;
                                    revNewPassword.Visible = true;
                                    tltpChangePassword.Show();
                                }
                                else
                                {
                                    if (varRoleNotMap == true)
                                    {
                                        ajxmngr.Alert((ViewState["LoginDetails_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtUser);
                                        return;
                                    }
                                    else if (varIsdeactivate == true)
                                    {
                                        ajxmngr.Alert((ViewState["LoginDetails_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtUser);
                                        return;
                                    }
                                    else if (varMessage != "")
                                    {
                                        ajxmngr.Alert(varMessage);
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtUser);
                                        return;
                                    }
                                    else if (varIncorrectLoginInformation == true)
                                    {
                                        ViewState["LoginCount"] = (Convert.ToInt32(ViewState["LoginCount"]) + 1);
                                        if (Convert.ToInt32(ViewState["LoginCount"]) == 5)
                                        {
                                            int returnVal = objWS_Admin.Deactivate_User(txtUser.Text.Trim(), true, Convert.ToInt16(BL_Common.Common.Enum_Auto_MenuItem_Application.Company));
                                            //ajxmngr.Alert((ViewState["LoginDetails_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                                            ajxmngr.Alert("Hello " + txtUser.Text.Trim() + ", Your Labguru Login ID has been temporarily deactivated due to wrong login attempt.Kindly try after 20 Mins. ");
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtUser);
                                            return;
                                        }
                                        ajxmngr.Alert((ViewState["LoginDetails_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtUser);
                                        return;
                                    }
                                    else
                                    {
                                        ViewState["LoginUserID"] = varUserID;
                                        ViewState["LoginUser"] = txtUser.Text;

                                        Set_Cookies();

                                        pnlUserSelection.Visible = false;
                                        pnlUserRoleTypeSelection.Visible = true;
                                        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbUserRoleType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_muserroletype_mapping, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToByte((ViewState["LoginDetails_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[0]["OrganizationLanguageID"]), txtUser.Text, false);

                                        Get_Cookies();
                                    }
                                }
                            }
                        }
                        catch
                        {
                            ajxmngr.Alert((ViewState["LoginDetails_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                        }
                        finally
                        {
                            Sql_MyDataSet = null;
                            objWS_Admin = null;
                        }
                    }
                }
            }
        }

        #region Change Password if new user
        protected void btnChangePassword_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                objWS_Admin = new WS_DentaSoft.WS_Admin();
                bool varPasswordChanged = false;
                bool result = true;
                objWS_Admin.Admin_ChangePassword(1, Convert.ToInt32(ViewState["LoginUserID"]), txtOldPassword.Text.Trim(), txtNewPassword.Text.Trim(), 0, out varPasswordChanged);
                result = varPasswordChanged;
                if (!result)
                {
                    ajxmngr.Alert("Provided Old password is wrong.");
                    tltpChangePassword.Show();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOldPassword);
                    return;
                }

                if (txtOldPassword.Text.Trim() == txtNewPassword.Text.Trim())
                {
                    ajxmngr.Alert("Old and New passwords can not be same.");
                    tltpChangePassword.Show();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNewPassword);
                    return;
                }

                if (objWS_Admin.Admin_ChangePassword(1, Convert.ToInt32(ViewState["LoginUserID"]), txtOldPassword.Text.Trim(), txtNewPassword.Text.Trim(), 0, out varPasswordChanged) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ajxmngr.Alert("Password changed successfully.");
                    txtCPPassword.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPassword);
                }
                else
                {
                    tltpChangePassword.Show();
                    ajxmngr.Alert((ViewState["LoginDetails_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnChangePassword);
                }
            }
        }
        #endregion

        protected void btnRoleTypeLogin_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                ViewState["UserRoleTypeID"] = Convert.ToByte(cmbUserRoleType.SelectedValue);
                Set_Cookies();

                pnlUserRoleTypeSelection.Visible = false;


                pnlUserCompanyOUSelection.Visible = true;

                Set_Controls(Convert.ToByte(ViewState["UserRoleTypeID"]));
                Get_Cookies();
                if (cmbOrganizationUnit.Items.Count == 1 && cmbCompany.Items.Count == 1)
                {
                    btnUserRoleTypeLogin_Click(null, null);
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                    objLogin_Information.LoginOULegacyCode = cmbOrganizationUnit.SelectedItem.Text;
                }

            }
        }

        protected void btnUserRoleTypeLogin_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (Convert.ToBoolean(ViewState["CustomerLogin"]) == true)
                {
                    Set_Login_Property_For_Customer(objLogin_Information);
                }
                else
                {
                    Set_Login_Property(objLogin_Information);
                }
                Set_Cookies();
                BL_Common.Common clsCommon = new BL_Common.Common();
                Session[BL_Common.Common.Const_Application_Initial_Information] = clsCommon.Select_Application_Initial_Information(Convert.ToByte(objLogin_Information.LoginLanguageID));
                clsCommon = null;
                //string IPAddress = new BL_Common.Form_Common_Method().GetPublicIP();
                new BL_Common.Form_Common_Method().InsertLoginUserStatus(objLogin_Information.LoginUserID, true, Request.UserHostAddress);
                Response.Redirect("WebForm1.aspx", false);

            }
            catch
            {
                ajxmngr.Alert((ViewState["LoginDetails_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
            }
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            pnlUserRoleTypeSelection.Visible = true;
            pnlUserCompanyOUSelection.Visible = false;
            Get_Cookies();
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnRoleTypeLogin);
        }

        protected void btnBackToLogin_Click(object sender, EventArgs e)
        {
            if (Request["CustomerLogin"] == null)
            {
                Company_Login();
            }
            else
            {
                Customer_Login();
            }
        }

        protected void lnkbtnCreateOrganization_OnClick(object sender, EventArgs e)
        {
            Response.Redirect("~/Admin/pg_admin_MOrganization.aspx", false);
        }

        private bool Check_Organization_Exists()
        {
            bool varRetValue = true;
            //SqlCommand SQL_MyCommand = new SqlCommand();
            //try
            //{
            //    SQL_MyCommand.CommandType = CommandType.Text;
            //    SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
            //    if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
            //    {
            //        SQL_MyCommand.Connection.Open();
            //    }
            //    SQL_MyCommand.CommandText = "select [dbo].[Fn_check_organization_exist]()";

            //    varRetValue = Convert.ToBoolean(SQL_MyCommand.ExecuteScalar());
            //}
            //catch (Exception ex)
            //{
            //    varRetValue = false;
            //    throw ex;
            //}
            //finally
            //{
            //    if (SQL_MyCommand.Connection.State == ConnectionState.Open)
            //    {
            //        SQL_MyCommand.Connection.Close();
            //    }
            //}
            return varRetValue;
        }

        private void Set_Controls(byte varUserRoleTypeID)
        {
            try
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbOrganization, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganization, BL_Common.Common.Enum_ComboListType.Clt_Boundid);

                if (varUserRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_User))
                {
                    pnlOrganizationUnit.Visible = false;
                    pnlCompany.Visible = false;
                    pnlFinancialYear.Visible = false;
                    lblLanguage.Visible = false;
                    cmbLanguage.Visible = false;
                    rqfvLanguage.Enabled = false;
                }
                if (varUserRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User))
                {
                    lblOrganizationUnit.Visible = false;
                    cmbOrganizationUnit.Visible = false;
                    rqfvOrganizationUnit.Enabled = false;
                    pnlOrganizationUnit.Visible = false;
                    lblLanguage.Visible = true;
                    cmbLanguage.Visible = true;
                    rqfvLanguage.Enabled = true;
                    pnlCompany.Visible = true;
                    lblCompany.Visible = true;
                    cmbCompany.Visible = true;
                    pnlFinancialYear.Visible = true;
                    // BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCompany, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, Convert.ToByte((ViewState["LoginDetails_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[0]["OrganizationLanguageID"]), Convert.ToByte((ViewState["LoginDetails_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[0]["OrganizationLanguageID"]), 0, 0, Convert.ToInt32(ViewState["LoginUserID"]), "", false, true);
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCompany, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, Convert.ToByte((ViewState["LoginDetails_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[0]["OrganizationLanguageID"]), Convert.ToByte((ViewState["LoginDetails_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[0]["OrganizationLanguageID"]), Convert.ToByte(cmbUserRoleType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbUserRoleType.SelectedValue), 0, 0, Convert.ToInt32(ViewState["LoginUserID"]), "", false, false);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCompany);
                }
                else if (varUserRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                {
                    pnlOrganizationUnit.Visible = true;
                    pnlCompany.Visible = true;
                    pnlFinancialYear.Visible = true;
                    lblOrganizationUnit.Visible = true;
                    cmbOrganizationUnit.Visible = true;
                    rqfvOrganizationUnit.Enabled = true;
                    lblLanguage.Visible = true;
                    cmbLanguage.Visible = true;
                    rqfvLanguage.Enabled = true;
                    lblCompany.Visible = true;
                    cmbCompany.Visible = true;
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCompany, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, Convert.ToByte((ViewState["LoginDetails_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[0]["OrganizationLanguageID"]), Convert.ToByte((ViewState["LoginDetails_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[0]["OrganizationLanguageID"]), Convert.ToByte(cmbUserRoleType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbUserRoleType.SelectedValue), 0, 0, Convert.ToInt32(ViewState["LoginUserID"]), "", false, false);

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCompany);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((ViewState["LoginDetails_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                throw ex;
            }
        }

        private void Set_Login_Property_For_Customer(BL_Common.Login_Information objLogin_Information)
        {
            try
            {
                objLogin_Information.OrganizationLanguageID = Convert.ToByte((ViewState["LoginDetails_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[0]["OrganizationLanguageID"]);

                objLogin_Information.LoginUserID = Convert.ToInt16(ViewState["LoginUserID"]);
                objLogin_Information.LoginUser = txtUser.Text;

                objLogin_Information.LoginRoleTypeID = Convert.ToByte(ViewState["UserRoleTypeID"]);
                objLogin_Information.LoginCustomerID = Convert.ToInt32(ViewState["LoginCustomerID"]);
                objLogin_Information.LoginCustomerCode = ViewState["LoginCustomerCode"].ToString();
                objLogin_Information.LoginCustomer = ViewState["LoginCustomer"].ToString();
                objLogin_Information.LoginPreferenceFeedBackID = Convert.ToInt32(ViewState["PreferenceFeedBackID"]);

                //objLogin_Information.LoginOrganization = cmbOrganization.SelectedItem.Text;

                if (
                       Convert.ToByte(ViewState["UserRoleTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_User))
                {
                    objLogin_Information.LoginLanguageID = Convert.ToByte((ViewState["LoginDetails_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[0]["OrganizationLanguageID"]);
                }

                if (
                        Convert.ToByte(ViewState["UserRoleTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User)
                        || Convert.ToByte(ViewState["UserRoleTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User)
                    )
                {
                    objLogin_Information.LoginLanguageID = objLogin_Information.OrganizationLanguageID;
                    objLogin_Information.LoginFinancialYearID = Convert.ToInt32((cmbCPCompany.Items[cmbCPCompany.SelectedIndex].FindControl("lblCalendarID") as Label).Text);
                    objLogin_Information.LoginFinancialYear = (cmbCPCompany.Items[cmbCPCompany.SelectedIndex].FindControl("lblCalendar") as Label).Text;
                    objLogin_Information.LoginCompanyID = Convert.ToInt32(cmbCPCompany.SelectedValue);
                    objLogin_Information.LoginCompany = cmbCPCompany.SelectedItem.Text;
                }
                if (Convert.ToByte(ViewState["UserRoleTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                {
                    objLogin_Information.LoginOrganizationUnitID = Convert.ToInt32(cmbOrganizationUnit.SelectedValue);
                    objLogin_Information.LoginOrganizationUnit = cmbOrganizationUnit.SelectedItem.Text;
                }
                cmbFinancialYear.SelectedValue = (cmbCPCompany.Items[cmbCPCompany.SelectedIndex].FindControl("lblCalendarID") as Label).Text;
                cmbCompany.SelectedValue = cmbCPCompany.SelectedValue;
                Set_Advance_Login_Property(objLogin_Information);
                objLogin_Information.LoginReferenceID = Convert.ToInt32((ViewState["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["LoginReferenceID"]);
                objLogin_Information.LoginRoleID = Convert.ToInt32((ViewState["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["LoginRoleID"]);
                objLogin_Information.NullDate = Convert.ToDateTime((ViewState["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["NullDate"]);
                objLogin_Information.ServerDate = Convert.ToDateTime((ViewState["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["ServerDate"]);
                objLogin_Information.MultiLanguageSupported = Convert.ToBoolean((ViewState["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["MultiLanguageSupported"]);
                objLogin_Information.Sessiontimeout = Convert.ToInt32((ViewState["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["SessionTimeout"]);
                objLogin_Information.AmendmentIsCompulsory = Convert.ToBoolean((ViewState["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["AmendmentIsCompulsary"]);
                objLogin_Information.LoginShowPendingJobInDuration = Convert.ToInt16((ViewState["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["ShowPendingJobInDuration"]);
                objLogin_Information.ReportInvoiceMessage = (ViewState["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["ReportTextInvoiceMessage"].ToString();
                objLogin_Information.ReportChallanMessage = (ViewState["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["ReportTextChallanMessage"].ToString();
                objLogin_Information.CompanyEmailAddress = (ViewState["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["CompanyEmailAddress"].ToString();
                objLogin_Information.CompanyEmailPassword = (ViewState["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["CompanyEmailPassword"].ToString();
                objLogin_Information.StopSMS = Convert.ToBoolean((ViewState["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["StopSMS"]);



                objLogin_Information.LaxmiDentalEmailID = (ViewState["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["EmailAddress"].ToString();
                objLogin_Information.Password = (ViewState["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["Password"].ToString();

                if (
                        Convert.ToByte(ViewState["UserRoleTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User)
                        || Convert.ToByte(ViewState["UserRoleTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User)
                    )
                {
                    objLogin_Information.CompanyFinYearStartingDate = Convert.ToDateTime((cmbCPCompany.Items[cmbCPCompany.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text);
                    objLogin_Information.CompanyFinYearEndingDate = Convert.ToDateTime((cmbCPCompany.Items[cmbCPCompany.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text);

                    //objLogin_Information.LoginFinYearStartingDate = Convert.ToDateTime((ViewState["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["LoginFYStartingDate"]);
                    //objLogin_Information.LoginFinYearEndingDate = Convert.ToDateTime((ViewState["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["LoginFYEndingDate"]);
                    //objLogin_Information.FinancialYearClose = Convert.ToBoolean((ViewState["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["YearEnd"]);
                    //objLogin_Information.LoginCompanyFinYearReferenceID = Convert.ToInt32((ViewState["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["LoginReferenceID"]);
                    objLogin_Information.LoginCompanyCode = (ViewState["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["LoginCompanyCode"].ToString();
                    //objLogin_Information.LoginOrganizationUnitCode = (ViewState["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["LoginOrganizationUnitCode"].ToString();
                    //Search_OrganizationUnitDetail();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void Set_Login_Property(BL_Common.Login_Information objLogin_Information)
        {
            try
            {
                objLogin_Information.OrganizationLanguageID = Convert.ToByte((ViewState["LoginDetails_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[0]["OrganizationLanguageID"]);

                objLogin_Information.LoginUserID = Convert.ToInt32(ViewState["LoginUserID"]);
                objLogin_Information.LoginUser = txtUser.Text;

                objLogin_Information.LoginRoleTypeID = Convert.ToByte(ViewState["UserRoleTypeID"]);


                objLogin_Information.LoginOrganization = cmbOrganization.SelectedItem.Text;

                if (
                       Convert.ToByte(ViewState["UserRoleTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_User))
                {
                    objLogin_Information.LoginLanguageID = Convert.ToByte((ViewState["LoginDetails_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[0]["OrganizationLanguageID"]);
                }

                if (
                        Convert.ToByte(ViewState["UserRoleTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User)
                        || Convert.ToByte(ViewState["UserRoleTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User)
                    )
                {
                    objLogin_Information.LoginLanguageID = Convert.ToByte(cmbLanguage.SelectedValue);
                    objLogin_Information.LoginFinancialYearID = Convert.ToInt32(cmbFinancialYear.SelectedValue);
                    objLogin_Information.LoginFinancialYear = cmbFinancialYear.SelectedItem.Text;
                    objLogin_Information.LoginCompanyID = Convert.ToInt32(cmbCompany.SelectedValue);
                    objLogin_Information.LoginCompany = cmbCompany.SelectedItem.Text;
                }
                if (Convert.ToByte(ViewState["UserRoleTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                {
                    objLogin_Information.LoginOrganizationUnitID = Convert.ToInt32(cmbOrganizationUnit.SelectedValue);
                    objLogin_Information.LoginOrganizationUnit = cmbOrganizationUnit.SelectedItem.Text;
                }
                Set_Advance_Login_Property(objLogin_Information);
                if ((ViewState["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["CompanyLogo"].ToString() != "")
                {
                    objLogin_Information.LoginCompanyLogo = (byte[])(ViewState["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["CompanyLogo"];//(ViewState["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["CompanyLogo"];
                }
                objLogin_Information.NatureOfBusinessID = (byte)(ViewState["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["NatureOfBusinessID"];//(ViewState["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["CompanyLogo"];
                objLogin_Information.LoginReferenceID = Convert.ToInt32((ViewState["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["LoginReferenceID"]);
                objLogin_Information.LoginRoleID = Convert.ToInt32((ViewState["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["LoginRoleID"]);
                objLogin_Information.NullDate = Convert.ToDateTime((ViewState["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["NullDate"]);
                objLogin_Information.ServerDate = Convert.ToDateTime((ViewState["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["ServerDate"]);
                objLogin_Information.CompanyEmailAddress = (ViewState["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["CompanyEmailAddress"].ToString();
                objLogin_Information.CompanyEmailPassword = (ViewState["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["CompanyEmailPassword"].ToString();
                objLogin_Information.MultiLanguageSupported = Convert.ToBoolean((ViewState["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["MultiLanguageSupported"]);
                objLogin_Information.Sessiontimeout = Convert.ToInt32((ViewState["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["SessionTimeout"]);
                objLogin_Information.AmendmentIsCompulsory = Convert.ToBoolean((ViewState["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["AmendmentIsCompulsary"]);
                objLogin_Information.LoginShowPendingJobInDuration = Convert.ToInt16((ViewState["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["ShowPendingJobInDuration"]);
                objLogin_Information.ReportInvoiceMessage = (ViewState["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["ReportTextInvoiceMessage"].ToString();
                objLogin_Information.ReportChallanMessage = (ViewState["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["ReportTextChallanMessage"].ToString();

                objLogin_Information.CompanyFirstPhaseFrom = Convert.ToInt32((ViewState["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["CompanyFirstPhaseFrom"]);
                objLogin_Information.CompanyFirstPhaseTo = Convert.ToInt32((ViewState["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["CompanyFirstPhaseTo"]);


                objLogin_Information.LaxmiDentalEmailID = (ViewState["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["EmailAddress"].ToString();
                objLogin_Information.Password = (ViewState["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["Password"].ToString();

                objLogin_Information.LoginUserDescription = (ViewState["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["LoginUserDescription"].ToString();
                objLogin_Information.LastSalaryProcessedMonth = Convert.ToInt32((ViewState["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["LastSalaryProcessedMonth"]);
                objLogin_Information.LastSalaryProcessedYear = Convert.ToInt32((ViewState["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["LastSalaryProcessedYear"]);
                objLogin_Information.LoginLastDateTime = Convert.ToString((ViewState["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["LoginLastDateTime"]);
                if (
                        Convert.ToByte(ViewState["UserRoleTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User)
                        || Convert.ToByte(ViewState["UserRoleTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User)
                    )
                {
                    objLogin_Information.CompanyFinYearStartingDate = Convert.ToDateTime((ViewState["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["CompanyFYStartingDate"]);
                    objLogin_Information.CompanyFinYearEndingDate = Convert.ToDateTime((ViewState["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["CompanyFYEndingDate"]);
                    objLogin_Information.LoginFinYearStartingDate = Convert.ToDateTime((ViewState["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["LoginFYStartingDate"]);
                    objLogin_Information.LoginFinYearEndingDate = Convert.ToDateTime((ViewState["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["LoginFYEndingDate"]);
                    objLogin_Information.FinancialYearClose = Convert.ToBoolean((ViewState["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["YearEnd"]);
                    //objLogin_Information.LoginCompanyFinYearReferenceID = Convert.ToInt32((ViewState["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["LoginReferenceID"]);

                    objLogin_Information.ChangePrice = Convert.ToBoolean((ViewState["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["ChangePrice"]);

                    objLogin_Information.LoginCompanyCode = (ViewState["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["LoginCompanyCode"].ToString();
                    objLogin_Information.LoginOrganizationUnitCode = "";
                    objLogin_Information.LoginOrganizationUnit = "";
                    Search_OrganizationUnitDetail(objLogin_Information);
                    Search_CompanyDetail(objLogin_Information);
                    objLogin_Information.LoginFinancialYearCode = Convert.ToString((ViewState["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["FinYearCode"]);
                    
                    objLogin_Information.MailBoxLayerApiKey = Convert.ToString((ViewState["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["MailBoxLayerApiKey"]);
                    objLogin_Information.Do_Not_Allow_PastDateEntry = Convert.ToBoolean((ViewState["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["AllowPastDateEntry"]);
                    objLogin_Information.Do_Not_Allow_FutureDateEntry = Convert.ToBoolean((ViewState["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["AllowFutureDateEntry"]);
                    objLogin_Information.Is_SuperAdmin = Convert.ToBoolean((ViewState["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["IsSuperAdmin"]);
                    objLogin_Information.AllowChargeRedoCase = Convert.ToBoolean((ViewState["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["AllowChargeRedoCase"]);
                    objLogin_Information.AllowChangePurchaseRate = Convert.ToBoolean((ViewState["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["AllowChangePurchaseRate"]);
                 //last
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void Set_Advance_Login_Property(BL_Common.Login_Information objLogin_Information)
        {
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet SQL_MyDataSet = new DataSet();
            try
            {
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_set_login_property";
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginCompanyID", Convert.ToInt32(cmbCompany.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCompany.SelectedValue));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", Convert.ToInt32(cmbOrganizationUnit.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbOrganizationUnit.SelectedValue));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginCalendarID", Convert.ToInt32(cmbFinancialYear.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbFinancialYear.SelectedValue));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);

                SQL_MyDataAdapter.Fill(SQL_MyDataSet);
                ViewState["Set_Advance_Login_Property"] = SQL_MyDataSet;
            }
            catch (Exception ex)
            {
                SQL_MyDataSet = null;
                throw ex;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataSet = null;
            }
        }

        protected void cmbCPCompany_SelectedIndexChanged(object o, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cmbCPCompany.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCPFinancialYear, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Admin_MCompanyfinancialyear, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User), Convert.ToInt32(cmbCPCompany.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCPCompany.SelectedValue), false);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbFinancialYear);
            }
            else
            {
                cmbCPFinancialYear.Items.Clear();
            }
        }

        protected void cmbCompany_SelectedIndexChanged(object o, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cmbCompany.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                if (Convert.ToByte(ViewState["UserRoleTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User))
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbFinancialYear, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Admin_MCompanyfinancialyear, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToByte(ViewState["UserRoleTypeID"]), Convert.ToInt32(cmbCompany.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCompany.SelectedValue), false);
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbLanguage, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Language, BL_Common.Common.Enum_ComboListType.Clt_Boundid, true, false);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbFinancialYear);
                }
                else
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbOrganizationUnit, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, Convert.ToByte((ViewState["LoginDetails_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[0]["OrganizationLanguageID"]), Convert.ToByte((ViewState["LoginDetails_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[0]["OrganizationLanguageID"]), Convert.ToInt32(cmbCompany.SelectedValue), 0, Convert.ToInt32(ViewState["LoginUserID"]), false, false);
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbFinancialYear, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Admin_MCompanyfinancialyear, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToByte(ViewState["UserRoleTypeID"]), Convert.ToInt32(cmbOrganizationUnit.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbOrganizationUnit.SelectedValue), false);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbOrganizationUnit);
                }
            }
            else
            {
                cmbOrganizationUnit.Items.Clear();
                cmbFinancialYear.Items.Clear();
                cmbLanguage.Items.Clear();
            }
        }

        protected void cmbOrganizationUnit_SelectedIndexChanged(object o, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cmbCompany.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbFinancialYear, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Admin_MCompanyfinancialyear, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToByte(ViewState["UserRoleTypeID"]), Convert.ToInt32(cmbOrganizationUnit.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbOrganizationUnit.SelectedValue), false);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbLanguage, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Language, BL_Common.Common.Enum_ComboListType.Clt_Boundid, true, false);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbFinancialYear);
            }
            else
            {
                cmbFinancialYear.Items.Clear();
                cmbLanguage.Items.Clear();
            }
        }

        private void Search_CompanyDetail(BL_Common.Login_Information objLogin_Information)
        {
            DataRow My_DataRow;
            if (Convert.ToBoolean(ViewState["CustomerLogin"]) == true)
            {
                Search.Quick_Search1(Session, null, ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, cmbCPCompany.SelectedItem.Text, false, false, "", out My_DataRow);
            }
            else
            {
                Search.Quick_Search1(Session, null, ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, cmbCompany.SelectedItem.Text, false, false, "", out My_DataRow);
            }
            objLogin_Information.LoginCompanyCode = My_DataRow["Code"].ToString();
            objLogin_Information.LocalCurrencyID = Convert.ToInt32(My_DataRow["CurrencyID"].ToString() == "" ? 0 : My_DataRow["CurrencyID"]);
            objLogin_Information.LoginCompanyChartOfAccountID = Convert.ToInt32(My_DataRow["ChartofaccountID"].ToString() == "" ? 0 : My_DataRow["ChartofaccountID"]);
            objLogin_Information.LoginCompanyChartOfAccountCode = My_DataRow["ChartofaccountCode"].ToString();
            objLogin_Information.LoginCompanyChartOfAccount = My_DataRow["Chartofaccount"].ToString();
        }

        private void Search_OrganizationUnitDetail(BL_Common.Login_Information objLogin_Information)
        {
            DataRow My_DataRow;
            if (Convert.ToByte(ViewState["UserRoleTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                Search.Quick_Search1(Session, null, ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, cmbOrganizationUnit.SelectedItem.Text, true, false, "", out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, "");

                objLogin_Information.LoginOrganizationUnitCode = My_DataRow["Code"].ToString();
                objLogin_Information.LoginOrganizationUnit = My_DataRow["Description"].ToString();
                objLogin_Information.LoginOUCalenderStartingDate = Convert.ToDateTime(My_DataRow["OUCalendarStartingDate"].ToString());
                objLogin_Information.LoginOULegacyCode = cmbOrganizationUnit.Text;//Neha
            }
        }

        protected void btnExit_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "Close_Page", "if (confirm(document.getElementById('hdfMsg1').value)) {window.open('', '_top', 'resizable, maximized');window.top.opener = '_self';window.top.close(); }else {return false;}", true);
        }
        //Added by Sudhir 
        private void CheckInterNetStatus()
        {
            try
            {
                Ping myPing = new Ping();
                String host = "google.com";
                byte[] buffer = new byte[32];
                int timeout = 1000;
                PingOptions pingOptions = new PingOptions();
                PingReply reply = myPing.Send(host, timeout, buffer, pingOptions);
                if (!(reply.Status == IPStatus.Success))
                {
                    string url = "~/Internet.htm";
                    Response.Redirect(url, false);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }

        public static bool CheckForInternetConnection()
        {
            try
            {
                using (var client = new WebClient())
                using (var stream = client.OpenRead("http://labguru.illusiondentallab.com/"))
                {
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }


        protected void lnkbtnAdmin_MUser_ForgotPassword_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;

            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg122", "Open_Admin_MUser_ForgotPassword('" + Server.UrlEncode(txtUser.Text.Trim()).Replace("'", "\\'") + "');", true);


        }

    }
}
