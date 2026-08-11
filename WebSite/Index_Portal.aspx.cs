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
using System.Collections;
using System.Net.Mail;
using Pop3;



namespace DentaSoft
{
    public partial class Index_Portal : System.Web.UI.Page
    {
        WS_DentaSoft.WS_Admin objWS_Admin;



        protected void Page_PreLoad(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                

            }
        }




        protected void Customer_Login()
        {
            ViewState["LoginCount"] = 0;
            ViewState["LastLoginUser1"] = "";
            ViewState["CustomerLogin"] = true;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    Session["Login_Information"] = objLogin_Information;

                    objWS_Admin = new WS_DentaSoft.WS_Admin();
                    try
                    {
                        SQL_MyScreenInitialInformation_DataSet = objWS_Admin.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.Login_Details, Convert.ToByte(BL_Common.Common.Enum_Auto_Common_Language.English), 0, 0);
                        ViewState["LoginDetails_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                        ViewState["Client_LoginType"] = 1;
                        Customer_Login();

                    }
                    catch (Exception ex)
                    {
                        lblMessage.Text = ex.Message;

                    }
                    finally
                    {
                        objWS_Admin = null;
                        SQL_MyScreenInitialInformation_DataSet = null;
                    }
                }
                catch
                {
                    objWS_Admin = null;
                }
            }
        }

        private void Set_User_Login_Count()
        {
            if (Convert.ToInt32(ViewState["LoginCount"]) == 0)
            {
                ViewState["LastLoginUser1"] = txtCPUser.Value.Trim();
            }
            if (Convert.ToInt32(ViewState["LoginCount"]) > 0)
            {
                if (ViewState["LastLoginUser1"].ToString() != txtCPUser.Value.Trim())
                {
                    ViewState["LoginCount"] = 0;
                    ViewState["LastLoginUser1"] = txtCPUser.Value.Trim(); 
                }
            }
        }

        protected void btnCPUserLogin_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                lblMessage.Text = "";
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                if (Convert.ToBoolean(ViewState["CustomerLogin"]) == true)
                {

                    objWS_Admin = new WS_DentaSoft.WS_Admin();
                    objLogin_Information.LoginApplicationID = Convert.ToByte(BL_Common.Common.Enum_Auto_MenuItem_Application.Client_Portal);

                    try
                    {
                        bool varIsdeactivate;
                        int varCustomerPortalID;
                        bool varIncorrectLoginInformation;
                        int varCustomerID;
                        string varCustomerCode, varCompanyName, varEmailIDForQualityFeedBack;
                        string varCustomer;
                        int varPreferenceFeedBackID;
                        bool varNewlyCreated, varLoginAvailable, varParentCustomer;
                        int LoginCompanyID, LoginOUID;
                        string LoginCompany, LoginOU;

                        if (objWS_Admin.Authenticate_Customer_Information(txtCPUser.Value.Trim(), txtCPPassword.Value.Trim(),
                            Convert.ToByte(ViewState["Client_LoginType"]), out varIsdeactivate, out varCustomerPortalID,
                            out varIncorrectLoginInformation, out varCustomerID, out varCustomerCode, out varCustomer,
                            out varPreferenceFeedBackID, out varNewlyCreated, out varCompanyName, out varLoginAvailable,
                            out varEmailIDForQualityFeedBack,
                           out LoginCompanyID, out LoginOUID, out LoginCompany, out LoginOU, out varParentCustomer) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                        {
                            if (varIsdeactivate == true)
                            {
                                lblMessage.Text = ((ViewState["LoginDetails_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                                
                                return;
                            }
                            else if (varLoginAvailable == false && (Convert.ToByte(ViewState["Client_LoginType"]) == (byte)BL_Common.Common.Enum_Auto_Admin_Client_LoginType.Branch_Login || Convert.ToByte(ViewState["Client_LoginType"]) == (byte)BL_Common.Common.Enum_Auto_Admin_Client_LoginType.Doctor_Login))
                            {
                                lblMessage.Text = ((ViewState["LoginDetails_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyThree]["Description"].ToString());
                                 
                                return;
                            }
                            else if (varIncorrectLoginInformation == true)
                            {
                                ViewState["LoginCount"] = (Convert.ToInt32(ViewState["LoginCount"]) + 1);
                                lblMessage.Text = ((ViewState["LoginDetails_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                             
                                 return;
                            }
                            else if (varNewlyCreated == true)
                            {
                                ViewState["Password"] = txtCPPassword.Value.Trim();
                                ViewState["LoginCustomerCode"] = varCustomerCode;
                                ViewState["LoginCustomer"] = varCustomer;
                                ViewState["LoginCustomerID"] = varCustomerID;
                                ViewState["PreferenceFeedBackID"] = varPreferenceFeedBackID;
                                ViewState["LoginUserID"] = varCustomerPortalID;
                                ViewState["LoginUser"] = txtCPUser.Value;
                                ViewState["CompanyName"] = varCompanyName;
                                ViewState["EmailIDForQualityFeedBack"] = varEmailIDForQualityFeedBack;

                                ViewState["LoginCompanyID"] = LoginCompanyID;
                                ViewState["LoginOUID"] = LoginOUID;
                                ViewState["LoginCompany"] = LoginCompany;
                                ViewState["LoginOU"] = LoginOU;

                                 ViewState["UserRoleTypeID"] = BL_Common.Common.Enum_Auto_admin_userroletype.Customer_User;
                                 lblMessage.Text =((ViewState["LoginDetails_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString());
                                  
                            }
                            else
                            {
                                ViewState["LoginCustomerCode"] = varCustomerCode;
                                ViewState["LoginCustomer"] = varCustomer;
                                ViewState["LoginCustomerID"] = varCustomerID;
                                ViewState["PreferenceFeedBackID"] = varPreferenceFeedBackID;
                                ViewState["LoginUserID"] = varCustomerPortalID;
                                ViewState["LoginUser"] = txtCPUser.Value;

                                ViewState["LoginCompanyID"] = LoginCompanyID;
                                ViewState["LoginOUID"] = LoginOUID;
                                ViewState["LoginCompany"] = LoginCompany;
                                ViewState["LoginOU"] = LoginOU;
                                ViewState["ParentCustomer"] = varParentCustomer;//Vikash

                                ViewState["UserRoleTypeID"] = BL_Common.Common.Enum_Auto_admin_userroletype.Customer_User;
                                ViewState["CompanyName"] = varCompanyName;
                                ViewState["EmailIDForQualityFeedBack"] = varEmailIDForQualityFeedBack;
                                MoveToNextLevel(Convert.ToInt32(ViewState["LoginCustomerID"]));


                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        lblMessage.Text = ex.Message;
                    }
                    finally
                    {
                        objWS_Admin = null;
                    }

                }
            }
        }

        private void MoveToNextLevel(int varCustomerID)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            Set_Login_Property_For_Customer();

            BL_Common.Common clsCommon = new BL_Common.Common();
            Session[BL_Common.Common.Const_Application_Initial_Information] = clsCommon.Select_Application_Initial_Information(Convert.ToByte(objLogin_Information.LoginLanguageID));
            clsCommon = null;

            Response.Redirect("WebForm1.aspx", true);
            
        }
         
        protected void btnCPUserRoleTypeLogin_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    Set_Login_Property_For_Customer();
                    BL_Common.Common clsCommon = new BL_Common.Common();
                    Session[BL_Common.Common.Const_Application_Initial_Information] = clsCommon.Select_Application_Initial_Information(Convert.ToByte(objLogin_Information.LoginLanguageID));
                    clsCommon = null;
                    Response.Redirect("WebForm1.aspx");
                }
                catch
                {
                }
            }
        }

        protected void btnBackToLogin_Click(object sender, EventArgs e)
        {
            Customer_Login();
        }

        private void Set_Login_Property_For_Customer()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                objLogin_Information.OrganizationLanguageID = Convert.ToByte((ViewState["LoginDetails_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[0]["OrganizationLanguageID"]);

                objLogin_Information.LoginUserID = Convert.ToInt16(ViewState["LoginUserID"]);
                objLogin_Information.LoginUser = txtCPUser.Value;

                objLogin_Information.LoginRoleTypeID = Convert.ToByte(ViewState["UserRoleTypeID"]);
                objLogin_Information.LoginCustomerID = Convert.ToInt32(ViewState["LoginCustomerID"]);
                objLogin_Information.LoginCustomerCode = ViewState["LoginCustomerCode"].ToString();
                objLogin_Information.LoginCustomer = ViewState["LoginCustomer"].ToString();
                objLogin_Information.LoginPreferenceFeedBackID = Convert.ToInt32(ViewState["PreferenceFeedBackID"]);
                objLogin_Information.LoginLanguageID =1;
                 objLogin_Information.EmailIDForQualityFeedBack = ViewState["EmailIDForQualityFeedBack"].ToString();

                objLogin_Information.LoginCompanyID = Convert.ToInt32(ViewState["LoginCompanyID"]);
                objLogin_Information.LoginCompany = Convert.ToString(ViewState["LoginCompany"]);
                objLogin_Information.LoginOrganizationUnitID = Convert.ToInt32(ViewState["LoginOUID"]);
                objLogin_Information.LoginOrganizationUnit = Convert.ToString(ViewState["LoginOU"]);
                objLogin_Information.IsParentCustomer = Convert.ToBoolean(ViewState["ParentCustomer"]);//Vikash

                objLogin_Information.LoginTypeID = Convert.ToByte(ViewState["Client_LoginType"]);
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
                    objLogin_Information.LoginLanguageID = Convert.ToByte(1);
                }
                Set_Advance_Login_Property(objLogin_Information);
                if ((Session["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["CompanyLogo"] != System.DBNull.Value)
                {
                    objLogin_Information.LoginCompanyLogo = (byte[])(Session["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["CompanyLogo"];
                }
                objLogin_Information.LoginReferenceID = Convert.ToInt32((Session["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["LoginReferenceID"]);
                objLogin_Information.NullDate = Convert.ToDateTime((Session["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["NullDate"]);
                objLogin_Information.ServerDate = Convert.ToDateTime((Session["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["ServerDate"]);
                objLogin_Information.MultiLanguageSupported = Convert.ToBoolean((Session["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["MultiLanguageSupported"]);
                objLogin_Information.AmendmentIsCompulsory = Convert.ToBoolean((Session["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["AmendmentIsCompulsary"]);

                objLogin_Information.Sessiontimeout = Convert.ToInt32((Session["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["SessionTimeout"]);
                objLogin_Information.FeedbackEmailContent = Convert.ToString((Session["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["FeedBackEmailContents"]);

                objLogin_Information.CompanyFirstPhaseFrom = Convert.ToInt32((Session["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["CompanyFirstPhaseFrom"]);
                objLogin_Information.CompanyFirstPhaseTo = Convert.ToInt32((Session["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["CompanyFirstPhaseTo"]);

                objLogin_Information.LaxmiDentalEmailID = (Session["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["EmailAddress"].ToString();
                objLogin_Information.Password = (Session["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["Password"].ToString();
                objLogin_Information.LoginRoleID = Convert.ToInt32((Session["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["LoginRoleID"]);

                if (
                        Convert.ToByte(ViewState["UserRoleTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User)
                        || Convert.ToByte(ViewState["UserRoleTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User)
                    )
                {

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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginCompanyID", Convert.ToInt32(ViewState["LoginCompanyID"]));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", 0);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginCalendarID", 0);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);

                SQL_MyDataAdapter.Fill(SQL_MyDataSet);
                Session["Set_Advance_Login_Property"] = SQL_MyDataSet;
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



        protected void MoveNext(object sender, EventArgs e)
        {

            Customer_Login();

        }










    }
}
