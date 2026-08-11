using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using CrystalDecisions.CrystalReports.Engine;
using System.IO;
using System.Web.Services;
namespace DentaSoft
{
    public partial class pg_ds_StartUp : System.Web.UI.Page
    {
        private ReportDocument _objReportDocument;
        WS_DentaSoft.WS_Admin objWS_Admin;

        private void CreateMenu(BL_Common.Login_Information objLogin_Information)
        {
            //SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["DentaSoftConnectionString"].ConnectionString);
            //SqlCommand cmd = new SqlCommand();
            //cmd.CommandText = "usp_select_auto_menuitem";
            //cmd.CommandType = System.Data.CommandType.StoredProcedure;
            //cmd.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
            //cmd.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
            //cmd.Parameters.AddWithValue("@RoleTypeID", objLogin_Information.LoginRoleTypeID);
            //cmd.Parameters.AddWithValue("@LoginApplicationID", objLogin_Information.LoginApplicationID);
            //cmd.Parameters.AddWithValue("@CompanyNatureID", objLogin_Information.NatureOfBusinessID);

            //cmd.Connection = con;
            //con.Open();
            //SqlDataReader reader;

            //DataTable MenuDataTable;
            //reader = cmd.ExecuteReader();
            //MenuDataTable = new DataTable("MenuList");
            //MenuDataTable.Load(reader);

            //Session["MenuDataTable"] = MenuDataTable;
            //reader.Close();

            //reader = cmd.ExecuteReader();
            //MainMenu.DataTextField = "Description";
            //MainMenu.DataFieldID = "MenuItemID";
            //MainMenu.DataFieldParentID = "ParentMenuItemID";
            //MainMenu.DataNavigateUrlField = "Url";
            //MainMenu.DataValueField = "ShowMenu";
            //MainMenu.DataSource = reader;
            //MainMenu.DataBind();
            //con.Dispose();

            int varFrenchID = 0;
            if (Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["IsFrench"]) == true)
                varFrenchID = 5;

            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["DentaSoftConnectionString"].ConnectionString))
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "usp_select_auto_menuitem";
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                cmd.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                cmd.Parameters.AddWithValue("@RoleTypeID", objLogin_Information.LoginRoleTypeID);
                cmd.Parameters.AddWithValue("@LoginApplicationID", objLogin_Information.LoginApplicationID);
                cmd.Parameters.AddWithValue("@CompanyNatureID", objLogin_Information.NatureOfBusinessID);
                cmd.Parameters.AddWithValue("@SelectedPagesLanguageID", varFrenchID);


                cmd.Connection = con;
                con.Open();
                SqlDataReader reader;

                DataTable MenuDataTable;
                reader = cmd.ExecuteReader();
                MenuDataTable = new DataTable("MenuList");
                MenuDataTable.Load(reader);

                Session["MenuDataTable"] = MenuDataTable;
                reader.Close();

                reader = cmd.ExecuteReader();
                MainMenu.DataTextField = "Description";
                MainMenu.DataFieldID = "MenuItemID";
                MainMenu.DataFieldParentID = "ParentMenuItemID";
                MainMenu.DataNavigateUrlField = "Url";
                MainMenu.DataValueField = "ShowMenu";
                MainMenu.DataSource = reader;
                MainMenu.DataBind();
            }
        }

        //private void CreateMenu1(BL_Common.Login_Information objLogin_Information)
        //{
        //    SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["DentaSoftConnectionString"].ConnectionString);
        //    SqlCommand cmd = new SqlCommand();
        //    cmd.CommandText = "select * from HR.[dbo].Auto_MenuItem where LanguageID =1";
        //    cmd.CommandType = System.Data.CommandType.Text;

        //    cmd.Connection = con;
        //    con.Open();
        //    SqlDataReader reader;

        //    DataTable MenuDataTable;
        //    reader = cmd.ExecuteReader();
        //    MenuDataTable = new DataTable("MenuList");
        //    MenuDataTable.Load(reader);

        //    Session["MenuDataTable"] = MenuDataTable;
        //    reader.Close();

        //    reader = cmd.ExecuteReader();
        //    RadMenu1.DataTextField = "Description";
        //    RadMenu1.DataFieldID = "MenuItemID";
        //    RadMenu1.DataFieldParentID = "ParentMenuItemID";
        //    RadMenu1.DataNavigateUrlField = "Url";
        //    RadMenu1.DataValueField = "ShowMenu";
        //    RadMenu1.DataSource = reader;
        //    RadMenu1.DataBind();
        //    con.Close();
        //}

        private void CheckSessionTimeoutAndLogOut(string varDefalutPage, string varWorningMsg)
        {
            // string msgSession = "Warning: Within next 3 minutes, if you do not do anything, our system will redirect to the login page. Please save changed data.";
            //time to remind, 3 minutes before session ends
            //    int int_MilliSecondsTimeReminder = (this.Session.Timeout * 60000) - 1 * 60000;
            int int_MilliSecondsTimeReminder = (this.Session.Timeout * 60000);
            //time to redirect, 5 milliseconds before session ends
            int int_MilliSecondsTimeOut = (this.Session.Timeout * 60000) - 5;

            string varScript = @"
            var myTimeReminder, myTimeOut; 
            clearTimeout(myTimeReminder); 
            clearTimeout(myTimeOut); " +
            "var sessionTimeReminder = " +
            int_MilliSecondsTimeReminder.ToString() + "; " +
            "var sessionTimeout = " + int_MilliSecondsTimeOut.ToString() + ";" +
            //"function doReminder(){ alert('" + varWorningMsg + "'); }" +
            "function doReminder(){ if(confirm('" + varWorningMsg + "')){window.location.href='" + varDefalutPage + "';}else{document.getElementById('hdfSoftwareSubComponentID').value = '7';document.getElementById('btnrdwinClose').click();} }"
            //"function doReminder(){ if(alert(confirm('" + varWorningMsg + "'))}" +
            //"function doRedirect(){ window.location.href='" + varDefalutPage + "'; }" 
            + @"
            myTimeReminder=setTimeout('doReminder()', sessionTimeReminder); 
            myTimeOut=setTimeout('doRedirect()', sessionTimeout); ";

            ScriptManager.RegisterClientScriptBlock(this.Page, this.GetType(), "CheckSessionOut", varScript, true);
        }

        private void SetAccessKeysForMenuItems(DataTable dt_MenuItem, Telerik.Web.UI.RadMenuEventArgs e)
        {
            for (int i = 0; i < dt_MenuItem.Rows.Count; i++)
            {
                if (e.Item.Text.ToString() == "Job Entry")
                {
                    e.Item.AccessKey = "J";
                }

                if (e.Item.Text.ToString() == dt_MenuItem.Rows[i]["Description"].ToString())
                {
                    e.Item.AccessKey = "C";
                }
                if (e.Item.Text.ToString() == dt_MenuItem.Rows[i]["Description"].ToString())
                {
                    e.Item.AccessKey = "A";
                }
                if (e.Item.Text.ToString() == dt_MenuItem.Rows[i]["Description"].ToString())
                {
                    e.Item.AccessKey = "I";
                }
                if (e.Item.Text.ToString() == dt_MenuItem.Rows[i]["Description"].ToString())
                {
                    e.Item.AccessKey = "O";
                }
                if (e.Item.Text.ToString() == dt_MenuItem.Rows[i]["Description"].ToString())
                {
                    e.Item.AccessKey = "P";
                }
                if (e.Item.Text.ToString() == dt_MenuItem.Rows[i]["Description"].ToString())
                {
                    e.Item.AccessKey = "D";
                }
                if (e.Item.Text.ToString() == dt_MenuItem.Rows[i]["Description"].ToString())
                {
                    e.Item.AccessKey = "V";
                }
                if (e.Item.Text.ToString() == dt_MenuItem.Rows[i]["Description"].ToString())
                {
                    e.Item.AccessKey = "Q";
                }
            }
        }
        private void SetAccessKeysForMenuItems_Sanjay(Telerik.Web.UI.RadMenuEventArgs e)
        {

            if (e.Item.Text.ToString() == "Setup")
            {
                e.Item.AccessKey = "s";
                e.Item.ExpandMode = Telerik.Web.UI.MenuItemExpandMode.ClientSide;
                //  e.Item.TabIndex = 1;
                // e.Item.Focus();
            }
            else if (e.Item.Text.ToString() == "Job Management")
            {
                e.Item.AccessKey = "j";
                //   e.Item.TabIndex = 2;
                // e.Item.Focus();
            }
            else if (e.Item.Text.ToString() == "Finance")
            {
                e.Item.AccessKey = "f";
                //  e.Item.TabIndex = 3;
                // e.Item.Focus();
            }
            else if (e.Item.Text.ToString() == "Call Center")
            {
                e.Item.AccessKey = "c";
                //  e.Item.TabIndex = 4;
                // e.Item.Focus();
            }
            else if (e.Item.Text.ToString() == "Material Management")
            {
                e.Item.AccessKey = "m";
                //   e.Item.TabIndex = 5;
                // e.Item.Focus();
            }
        }

        private void DisposeRPTFile()
        {
            if (Session["Report"] != null)
            {
                _objReportDocument = (Session["Report"] as ReportDocument);
                _objReportDocument.Close();
                _objReportDocument.Dispose();
            }
            if (Session["Report_LinkReport"] != null)
            {
                _objReportDocument = (Session["Report_LinkReport"] as ReportDocument);
                _objReportDocument.Close();
                _objReportDocument.Dispose();
            }


        }

        [System.Web.Services.WebMethod]
        public static void DisposeAllRpt()
        {
            ReportDocument _objReportDocument = new ReportDocument();
            if (HttpContext.Current.Session["Report"] != null)
            {
                _objReportDocument = (HttpContext.Current.Session["Report"] as ReportDocument);
                _objReportDocument.Close();
                _objReportDocument.Dispose();
                HttpContext.Current.Session["Report"] = null;
            }
            if (HttpContext.Current.Session["Report_LinkReport"] != null)
            {
                _objReportDocument = (HttpContext.Current.Session["Report_LinkReport"] as ReportDocument);
                _objReportDocument.Close();
                _objReportDocument.Dispose();
                HttpContext.Current.Session["Report_LinkReport"] = null;
            }

            try
            {
                if (HttpContext.Current.Session["Repository_Path"] != null && HttpContext.Current.Session["Repository_Files"] != null)
                {
                    string varFilePath = Convert.ToString(HttpContext.Current.Session["Repository_Path"]);
                    string[] varFiles = Convert.ToString(HttpContext.Current.Session["Repository_Files"]).Split(',');
                    for (int j = 0; j < varFiles.Length; j++)
                    {
                        if (File.Exists(varFilePath + "/" + varFiles[j]))
                            File.Delete(varFilePath + "/" + varFiles[j]);
                    }
                }

                if (HttpContext.Current.Session["Repository_Path_D"] != null && HttpContext.Current.Session["Repository_Files_D"] != null)
                {
                    string varFilePath = Convert.ToString(HttpContext.Current.Session["Repository_Path_D"]);
                    string[] varFiles = Convert.ToString(HttpContext.Current.Session["Repository_Files_D"]).Split(',');
                    for (int j = 0; j < varFiles.Length; j++)
                    {
                        if (File.Exists(varFilePath + "/" + varFiles[j]))
                            File.Delete(varFilePath + "/" + varFiles[j]);
                    }
                }
            }
            catch (Exception)
            {
            }
            finally
            {
                HttpContext.Current.Session["Repository_Path"] = null;
                HttpContext.Current.Session["Repository_Files"] = null;
                HttpContext.Current.Session["Repository_Path_D"] = null;
                HttpContext.Current.Session["Repository_Files_D"] = null;
            }

        }
        [System.Web.Services.WebMethod]
        public static string MyTooltip1()
        {
            return BL_Common.Form_Common_Method.Check_Labguru_ReleaseAlert();
        }
        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            try
            {
                DisposeRPTFile();

                try
                {
                    if (Session["Repository_Path"] != null && Session["Repository_Files"] != null)
                    {
                        string varFilePath = Convert.ToString(Session["Repository_Path"]);
                        string[] varFiles = Convert.ToString(Session["Repository_Files"]).Split(',');
                        for (int j = 0; j < varFiles.Length; j++)
                        {
                            if (File.Exists(varFilePath + "/" + varFiles[j]))
                                File.Delete(varFilePath + "/" + varFiles[j]);
                        }
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);

                }
                finally
                {
                    Session["Repository_Path"] = null;
                    Session["Repository_Files"] = null;
                }




                if (objLogin_Information == null)
                {
                    Session.Abandon();
                    Response.Redirect("Index.aspx", false);
                    Response.Clear();
                }

                string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });

                if (Convert.ToByte(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]) == (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.SessionTimeOut)
                {
                    this.Session.Timeout = this.Session.Timeout + 1;
                    if (objLogin_Information.LoginApplicationID == Convert.ToByte(BL_Common.Common.Enum_Auto_MenuItem_Application.Company))
                    {
                        this.CheckSessionTimeoutAndLogOut("index.aspx", (ViewState["Startup_Page_Load"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                    }
                    else
                    {
                        this.CheckSessionTimeoutAndLogOut("Index_Portal.aspx", (ViewState["Startup_Page_Load"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                    }
                }
                else if (Convert.ToByte(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]) == (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.GlobalKeyPress)
                {
                    BL_Common.Form_Common_Method.Open_Global_Page(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                    hdfSoftwareSubComponentID.Value = "";
                }
                else
                {
                    if (hdfPreviousPage.Value != "" && hdfPreviousPage.Value != "WebForm2.aspx")
                    {
                        string varUrl = hdfPreviousPage.Value;
                        short varSoftwareSubComponentID = 0; ;
                        if (hdfPreviousPage.Value.Split(',').Length == 1)
                        {

                            BL_Common.Form_Common_Method.Search_Auto_menuitem_url_Information(Session, ref varSoftwareSubComponentID, ref varUrl);
                            if (varSoftwareSubComponentID != 0)
                            {
                                BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, varSoftwareSubComponentID);
                            }
                        }
                        else
                        {
                            for (int i = 0; i < hdfPreviousPage.Value.Split(',').Length; i++)
                            {
                                varUrl = hdfPreviousPage.Value.Split(',')[i].ToString();
                                BL_Common.Form_Common_Method.Search_Auto_menuitem_url_Information(Session, ref varSoftwareSubComponentID, ref varUrl);
                                if (varSoftwareSubComponentID != 0)
                                {
                                    BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, varSoftwareSubComponentID);
                                }
                            }
                        }
                    }
                    if (hdfMsg2.Value == "SignOut")
                    {
                        DisposeRPTFile();
                        new BL_Common.Form_Common_Method().InsertLoginUserStatus(objLogin_Information.LoginUserID, false, "");
                        if (objLogin_Information.LoginApplicationID == Convert.ToByte(BL_Common.Common.Enum_Auto_MenuItem_Application.Client_Portal))
                        {
                            Page page = HttpContext.Current.CurrentHandler as Page;
                            ScriptManager.RegisterStartupScript(page, page.GetType(), "SignOut", "window.close();window.open('Index_Portal.aspx');", true);
                            Session["FirstTime"] = null;
                        }
                        else
                        {
                            Page page = HttpContext.Current.CurrentHandler as Page;
                            ScriptManager.RegisterStartupScript(page, page.GetType(), "SignOut", "window.close();window.open('Index.aspx');", true);
                            Session["FirstTime"] = null;
                        }
                        Session.Remove("Login_Information");


                    }
                    hdfDataFieldID.Value = "";
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (objLogin_Information == null)
            {
                Session.Abandon();
                Response.Redirect("Index.aspx", false);
                Response.Clear();
            }
            else
            {
                if (objLogin_Information != null && objLogin_Information.LoginUserID > 0)
                {
                    if (!Page.IsPostBack)
                    {
                        DisposeRPTFile();
                        try
                        {
                            DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                            objWS_Admin = new WS_DentaSoft.WS_Admin();

                            if (objLogin_Information.LoginOrganizationUnitID == 0)
                                lblLoginOUName.Text = "  Hi  " + objLogin_Information.LoginUserDescription + ", You have logged into " + objLogin_Information.LoginCompany + " at Company level" + " (" + objLogin_Information.LoginFinancialYearCode + ")";
                            else
                                lblLoginOUName.Text = "  Hi  " + objLogin_Information.LoginUserDescription + ", You have logged into " + objLogin_Information.LoginOULegacyCode + " at OU level" + " (" + objLogin_Information.LoginFinancialYearCode + ")";

                            SQL_MyScreenInitialInformation_DataSet = objWS_Admin.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.Login_Detail_StartUppage, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                            ViewState["Startup_Page_Load"] = SQL_MyScreenInitialInformation_DataSet;




                            if (objLogin_Information.LoginApplicationID == Convert.ToByte(BL_Common.Common.Enum_Auto_MenuItem_Application.Company))
                            {
                                //this.CheckSessionTimeoutAndLogOut("index.aspx", SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());          
                                lblLoginOrganization.Text = objLogin_Information.LoginOrganization;
                                lblLoginUser.Text = objLogin_Information.LoginUser;
                                lblLoginCompany.Text = objLogin_Information.LoginCompany;
                                lblLoginFinancialYear.Text = objLogin_Information.LoginFinancialYear;
                                lblLoginOU.Text = objLogin_Information.LoginOrganizationUnit;
                                lblLastLogindatetimeSet.Text = objLogin_Information.LoginLastDateTime.ToString();
                                lblLoginClient.Visible = false;
                                lblLoginClientCap.Visible = false;
                                tltpLoginInformation_Portal.Visible = false;
                                CreateMenu(objLogin_Information);
                                // CreateMenu1(objLogin_Information);
                                tblMenu2.Visible = false;
                            }
                            else
                            {
                                //this.CheckSessionTimeoutAndLogOut("Index_Portal.aspx",SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                                lblLoginUser_Portal.Text = objLogin_Information.LoginUser;
                                lblLoginCompany_Portal.Text = objLogin_Information.LoginCompany;
                                lblLoginCustomer_Portal.Text = objLogin_Information.LoginCustomerCode;
                                lblLoginOffice_Portal.Text = objLogin_Information.LoginBranchCode;
                                lblLoginDoctor_Portal.Text = objLogin_Information.LoginDoctor;

                                tltpLoginInformation_Portal.Visible = true;
                                imgbtnLoginInformation.Visible = true;
                                btnChangePassword.Visible = false;

                                lblLoginClient.Text = objLogin_Information.LoginCustomer.ToUpper();
                                tblMenu.Visible = false;
                                tblMenu1.Visible = false;
                            }

                            //wheather to Show image or not
                            DataSet ds = new BL_Common.Form_Common_Method().GetQueriesToNotify(objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginFinancialYearID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, 0, 2);
                            if (ds != null && Convert.ToInt32(ds.Tables[0].Rows[0]["QueryCount"]) > 0)
                            {
                                impNQ5.Visible = true;
                                lblNQ.Visible = true;
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "OpenWindow", "SetCount();", true);
                            }
                            else
                            {
                                impNQ5.Visible = false;
                                lblNQ.Visible = false;
                            }

                            if (ds != null && Convert.ToInt32(ds.Tables[0].Rows[0]["Chat"]) > 0)
                            {
                                // imgbtnChat.Visible = true;
                                lblChat.Visible = true;
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "OpenWindow", "SetCount();", true);
                            }
                            else
                            {
                                // imgbtnChat.Visible = false;
                                lblChat.Visible = false;
                            }


                            hdfMsg1.Value = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                            hdfMsg2.Value = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                            hdfMsg3.Value = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                            // System.Windows.Forms.SendKeys.SendWait("{F11}");

                            imgbtnChat.Attributes.Add("UserID", objLogin_Information.LoginUserID.ToString());

                            //if (objLogin_Information.LoginUserID == 1)
                            //{
                            //    Page.ClientScript.RegisterStartupScript(this.GetType(), "alert", "SetCurrency();", true);
                            //}
                            //if (objLogin_Information.LoginUserID == 1)
                            //{
                            //    impSv.Visible = true;
                            //    lblSv.Visible = true;
                            //    LoginInfo.Visible = true;
                            //}

                            if (objLogin_Information.Is_SuperAdmin == true) //add by Rupesh 25Nov2019
                            {   
                                Page.ClientScript.RegisterStartupScript(this.GetType(), "alert", "SetCurrency();", true);
                            }
                            if (objLogin_Information.Is_SuperAdmin ==true)
                            {
                                impSv.Visible = true;
                                lblSv.Visible = true;
                                LoginInfo.Visible = true;
                            }

                        }
                        catch (Exception ex)
                        {
                            ajxmngr.Alert("Failed to load Application. Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                        }
                        finally
                        {
                            objWS_Admin = null;
                        }
                    }
                }
                else
                {
                    Response.Redirect("Index.aspx", false);
                }
            }
        }

        #region Query Notifications - Neha
        public void GetQueriesToNotify()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (HttpContext.Current.Session["Login_Information"] as BL_Common.Login_Information);
            DataSet ds = new BL_Common.Form_Common_Method().GetQueriesToNotify(objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginFinancialYearID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, 0, 0);

            //grdQueriesDetails.DataSource = ds;
            //grdQueriesDetails.DataBind();
            //tltpQueriesDetails.Show();


            //string returnString = DataTableToJSONWithJSONNet(ds.Tables[0]);
            //return returnString;
        }

        [System.Web.Services.WebMethod]
        public static string GetQueriesCount()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (HttpContext.Current.Session["Login_Information"] as BL_Common.Login_Information);
            DataSet ds = new BL_Common.Form_Common_Method().GetQueriesToNotify(objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginFinancialYearID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, 0, 1);

            string returnString = DataTableToJSONWithJSONNet(ds.Tables[0]);
            return returnString;
        }
        public class Currency
        {
            public decimal CurrValue { get; set; }
        }

        [System.Web.Services.WebMethod]
        public static void GetCurrentCurency(List<Currency> CurrencyValue)
        {
            int varLoggedinUserId = Convert.ToInt32(HttpContext.Current.Session["LoginUserId"]);
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (HttpContext.Current.Session["Login_Information"] as BL_Common.Login_Information);
            decimal varTolerencePercentage = 0, varTolerenceLimit = 0, varExchangeRate1 = 0;
            int varFromCurrency = 143, varToCurrency = 59;

            if (CurrencyValue.Count > 0)
            {
                varExchangeRate1 = Convert.ToDecimal(CurrencyValue[0].CurrValue);
                decimal currency = Math.Round(varExchangeRate1, 2, MidpointRounding.AwayFromZero);
                new BL_Common.Form_Common_Method().GetCurrentCurency(objLogin_Information.ServerDate, varFromCurrency, varToCurrency, currency, varTolerencePercentage, varTolerenceLimit, objLogin_Information.LoginUserID);
            }
        }

        public static string DataTableToJSONWithJSONNet(DataTable table)
        {
            string JSONString = string.Empty;
            JSONString = Newtonsoft.Json.JsonConvert.SerializeObject(table);
            return JSONString;
        }
        #endregion

        protected void MainMenu_ItemCreated(object sender, Telerik.Web.UI.RadMenuEventArgs e)
        {
            e.Item.Target = "NavigationWindow";
        }

        protected void imgbtnSignOut_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (objLogin_Information.LoginApplicationID == Convert.ToByte(BL_Common.Common.Enum_Auto_MenuItem_Application.Client_Portal))
            {
                Response.Redirect("~/Index_Portal.aspx");
            }
            else
            {
                Response.Redirect("~/Index.aspx");
            }
        }

        protected void MainMenu_ItemDataBound(object sender, Telerik.Web.UI.RadMenuEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);


            if (e.Item.Text == "-")
            {
                e.Item.IsSeparator = true;
            }
            if (Convert.ToBoolean(e.Item.Value.ToString()) == false)
            {
                e.Item.Visible = false;
            }

            if (objLogin_Information.LoginCompanyID == 4 && objLogin_Information.LoginCompanyCode == "Laxmi-USA") // Laxmi-USA
            {
                if (e.Item.Text == "Invoice[ctrl+shift+I]")
                {
                    e.Item.Text = "Invoice Statement[ctrl+shift+I]";
                }


            }
            if (objLogin_Information.LoginCompanyID == 6 && objLogin_Information.LoginCompanyCode == "Solitaire Smile") // Solitaire Smile
            {
                if (e.Item.Text == "Invoice[ctrl+shift+I]")
                {
                    e.Item.Text = "Invoice Statement[ctrl+shift+I]";
                }

            }
            if (e.Item.NavigateUrl.Contains("Pivot")) //|| e.Item.NavigateUrl.Contains("/Laxmi_PivotReport")
            {
                e.Item.NavigateUrl = e.Item.NavigateUrl + "?ID=" + objLogin_Information.LoginCompanyID;
            }



            //if (objLogin_Information.NatureOfBusinessID == (byte)BL_Common.Common.Enum_Auto_FI_NatureOfBusiness.Client_Service)
            //{
            //    if (e.Item.Text == "Invoice[ctrl+shift+I]")
            //    {
            //        e.Item.Text = "Invoice Statement[ctrl+shift+I]";
            //    }
            //}
            if (e.Item.Text == "Live Query" || e.Item.Text == "Live Query City Group Wise" || e.Item.Text == "Pending Job IN")
            {
                e.Item.Target = "_blank";
            }
            //if (e.Item.NavigateUrl == "" && e.Item.Level ==0)
            //{
            //    SetAccessKeysForMenuItems_Sanjay(e);
            //}
        }

        protected void btnClick_Click(object sender, EventArgs e)
        {
            //GetCurrentCurency();
        }

        protected void Changepassword_Click(object sender, EventArgs e)
        {
            Page page = System.Web.HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "global_key", "Show_Pages('Admin/pg_Admin_ChangePassword.aspx');", true);
        }

        protected void impSv_Click(object sender, ImageClickEventArgs e)
        {
            lblSView.Text = "";
            for (int i = 0; i < Session.Count; i++)
            {
                if (Session.Keys[i] != "Login_Information" && Session.Keys[i] != "MenuDataTable" && Session.Keys[i] != "Application_Initial_Information_DataSet")
                {
                    var crntSession = Session.Keys[i];
                    lblSView.Text += (string.Concat(crntSession) + "<br />");
                }
            }
            if (lblSView.Text != "")
            {
                tltpSessionView.Show();
            }
            else
            {
                ajxmngr.Alert("Session Is Not Active");
            }
        }

        protected void btnSessionKill_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < Session.Count; i++)
            {
                if (Session.Keys[i] != "Login_Information" && Session.Keys[i] != "MenuDataTable" && Session.Keys[i] != "Application_Initial_Information_DataSet")
                {
                    Session.Remove(Session.Keys[i]);
                }
            }
            lblSView.Text = "";
        }
        /*protected void imgbtnChat_Click(object sender, ImageClickEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            Page page = HttpContext.Current.CurrentHandler as Page;

            //var LoginUserID = objLogin_Information.LoginUserID;
            var LoginUser = objLogin_Information.LoginUserDescription;

            ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "window.open('http://localhost:63416/ChatRoom.aspx?LoginUser=" + LoginUser + "');", true);
            //ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "popChatWin(" + LoginUserID + ");", true);
        }*/

        #region   Financialyear change
        protected void FinancialYear_Click(object sender, ImageClickEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User))
            {
                cmbOrganizationUnit.Visible = false;
                lblColon6f.Visible = false;
                lblOrganizationUnit.Visible = false;
                lblLoginOUCapFinance.Visible = false;
                lblColon5f.Visible = false;
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbFinancialYear, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Admin_MCompanyfinancialyear, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginCompanyID, false);
            }
            else
            {
                cmbOrganizationUnit.Visible = true;
                lblColon6f.Visible = true;
                lblOrganizationUnit.Visible = true;
                lblLoginOUCapFinance.Visible = true;
                lblColon5f.Visible = true;

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbFinancialYear, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Admin_MCompanyfinancialyear, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginOrganizationUnitID, false);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbOrganizationUnit, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.LoginLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, 0, objLogin_Information.LoginUserID, false, false);
            }
            cmbFinancialYear.SelectedValue = objLogin_Information.LoginFinancialYearID.ToString();
            lblLoginUserfinance.Text = objLogin_Information.LoginUser;
            lblLoginCompanyfinance.Text = objLogin_Information.LoginCompany;
            lblLoginFinancialYearFinance.Text = objLogin_Information.LoginFinancialYear;
            lblLoginOUFinance.Text = objLogin_Information.LoginOULegacyCode;
            cmbOrganizationUnit.SelectedValue = objLogin_Information.LoginOrganizationUnitID.ToString();
            tltpFinancialYear.Show();
        }

        protected void btnFinancialYear_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            Set_Login_Property();
            if (objLogin_Information.LoginOrganizationUnitID == 0)
                lblLoginOUName.Text = "  Hi  " + objLogin_Information.LoginUserDescription + ", You have logged into " + objLogin_Information.LoginCompany + " at Company level" + " (" + objLogin_Information.LoginFinancialYearCode + ")";
            else
                lblLoginOUName.Text = "  Hi  " + objLogin_Information.LoginUserDescription + ", You have logged into " + objLogin_Information.LoginOULegacyCode + " at OU level" + " (" + objLogin_Information.LoginFinancialYearCode + ")";


            lblLoginFinancialYear.Text = objLogin_Information.LoginFinancialYear;
            ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "CloseAllPage", "CloseAllPage();", true);
            tltpFinancialYear.Dispose();

        }

        private void Set_Login_Property()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            try
            {
                if (
                        objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User)
                        || objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User)
                    )
                {
                    objLogin_Information.LoginFinancialYearID = Convert.ToInt32(cmbFinancialYear.SelectedItem.Value);
                    objLogin_Information.LoginFinancialYear = cmbFinancialYear.SelectedItem.Text;
                    if (cmbOrganizationUnit.Visible != false)
                    {
                        objLogin_Information.LoginOrganizationUnitID = Convert.ToInt32(cmbOrganizationUnit.SelectedItem.Value == "" ? "0" : cmbOrganizationUnit.SelectedItem.Value);
                        objLogin_Information.LoginOrganizationUnit = cmbOrganizationUnit.SelectedItem.Text;
                    }
                }

                Set_Advance_Login_Property(objLogin_Information);

                objLogin_Information.LoginReferenceID = Convert.ToInt32((ViewState["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["LoginReferenceID"]);

                if (
                        objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User)
                        || objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User)
                    )
                {
                    objLogin_Information.CompanyFinYearStartingDate = Convert.ToDateTime((ViewState["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["CompanyFYStartingDate"]);
                    objLogin_Information.CompanyFinYearEndingDate = Convert.ToDateTime((ViewState["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["CompanyFYEndingDate"]);
                    objLogin_Information.LoginFinYearStartingDate = Convert.ToDateTime((ViewState["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["LoginFYStartingDate"]);
                    objLogin_Information.LoginFinYearEndingDate = Convert.ToDateTime((ViewState["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["LoginFYEndingDate"]);
                    objLogin_Information.FinancialYearClose = Convert.ToBoolean((ViewState["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["YearEnd"]);
                    objLogin_Information.LoginFinancialYearCode = Convert.ToString((ViewState["Set_Advance_Login_Property"] as DataSet).Tables[0].Rows[0]["FinYearCode"]);
                    Search_OrganizationUnitDetail(objLogin_Information);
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginCompanyID", objLogin_Information.LoginCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", objLogin_Information.LoginOrganizationUnitID);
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
        #endregion

        protected void cmbOrganizationUnit_SelectedIndexChanged(object o, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbFinancialYear, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Admin_MCompanyfinancialyear, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(cmbOrganizationUnit.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbOrganizationUnit.SelectedValue), false);
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbFinancialYear);
        }
        private void Search_OrganizationUnitDetail(BL_Common.Login_Information objLogin_Information)
        {
            DataRow My_DataRow;
            if (Convert.ToByte(objLogin_Information.LoginRoleTypeID) == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                Search.Quick_Search1(Session, null, ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, cmbOrganizationUnit.SelectedItem.Text, true, false, "", out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, "");

                objLogin_Information.LoginOrganizationUnitCode = My_DataRow["Code"].ToString();
                objLogin_Information.LoginOrganizationUnit = My_DataRow["Description"].ToString();
                objLogin_Information.LoginOUCalenderStartingDate = Convert.ToDateTime(My_DataRow["OUCalendarStartingDate"].ToString());
                objLogin_Information.LoginOULegacyCode = cmbOrganizationUnit.Text;
            }
        }

        protected void LoginInfo_Click(object sender, ImageClickEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            LoginApplicationID.Text = Convert.ToString(objLogin_Information.LoginApplicationID);
            LocalCurrencyID.Text = Convert.ToString(objLogin_Information.LocalCurrencyID);
            LoginReferenceID.Text = Convert.ToString(objLogin_Information.LoginReferenceID);
            LoginLanguageID.Text = Convert.ToString(objLogin_Information.LoginLanguageID);
            FinancialYearClose.Text = Convert.ToString(objLogin_Information.FinancialYearClose);
            FinancialYearClose_New.Text = Convert.ToString(objLogin_Information.FinancialYearClose_New);
            LoginFinancialYearID.Text = Convert.ToString(objLogin_Information.LoginFinancialYearID);
            LoginFinancialYear.Text = Convert.ToString(objLogin_Information.LoginFinancialYear);
            LoginOrganizationUnitID.Text = Convert.ToString(objLogin_Information.LoginOrganizationUnitID);
            LoginOrganizationUnitCode.Text = Convert.ToString(objLogin_Information.LoginOrganizationUnitCode);
            LoginOULegacyCode.Text = Convert.ToString(objLogin_Information.LoginOULegacyCode);
            LoginOrganizationID.Text = Convert.ToString(objLogin_Information.LoginOrganizationID);
            LoginOrganization.Text = Convert.ToString(objLogin_Information.LoginOrganization);
            RoleTypeID.Text = Convert.ToString(objLogin_Information.RoleTypeID);
            LoginRoleTypeID.Text = Convert.ToString(objLogin_Information.LoginRoleTypeID);
            LoginUserRole.Text = Convert.ToString(objLogin_Information.LoginUserRole);
            LoginUserID.Text = Convert.ToString(objLogin_Information.LoginUserID);
            LoginUser.Text = Convert.ToString(objLogin_Information.LoginUser);
            LoginUserDescription.Text = Convert.ToString(objLogin_Information.LoginUserDescription);
            LoginCompanyChartOfAccountID.Text = Convert.ToString(objLogin_Information.LoginCompanyChartOfAccountID);
            LoginCompanyChartOfAccountCode.Text = Convert.ToString(objLogin_Information.LoginCompanyChartOfAccountCode);
            LoginCompanyChartOfAccount.Text = Convert.ToString(objLogin_Information.LoginCompanyChartOfAccount);
            LoginCompanyID.Text = Convert.ToString(objLogin_Information.LoginCompanyID);
            LoginCompanyCode.Text = Convert.ToString(objLogin_Information.LoginCompanyCode);
            LoginCompany.Text = Convert.ToString(objLogin_Information.LoginCompany);
            LoginServerDateSet.Text = Convert.ToString(objLogin_Information.ServerDate);
            LoginLastDateTime.Text = Convert.ToString(objLogin_Information.LoginLastDateTime);
            MailBoxLayerApiKey.Text = Convert.ToString(objLogin_Information.MailBoxLayerApiKey);
            Do_Not_Allow_PastDateEntry.Text = Convert.ToString(objLogin_Information.Do_Not_Allow_PastDateEntry);
            Do_Not_Allow_FutureDateEntry.Text= Convert.ToString(objLogin_Information.Do_Not_Allow_FutureDateEntry);
            Is_SuperAdmin.Text = Convert.ToString(objLogin_Information.Is_SuperAdmin);
            AllowChargeRedoCase.Text = Convert.ToString(objLogin_Information.AllowChargeRedoCase);
            AllowChangePurchaseRate.Text = Convert.ToString(objLogin_Information.AllowChangePurchaseRate);
            tltpLoginInfo.Show();
        }
    }
}
