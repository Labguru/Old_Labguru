using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using Telerik.Web.UI;
using System.Collections;
using System.Text.RegularExpressions;
using RestSharp;
using System.Configuration;

namespace DentaSoft.Admin
{
    public partial class pg_Admin_MUser : System.Web.UI.Page
    {
        //*** Replace Admin_MUser With the your table name
        //*** Replace WS_Admin With Your Module Name 
        //*** Add Form related Message In Table.

        #region Varibles_Declaration

        const byte pconstDataSet_Table_User = 0;

        const byte pconstDataSet_Table_User_OrganizationUnitMapping = 0;
        const byte pconstDataSet_Table_User_CompanyMapping = 1;
        const byte pconstDataSet_Table_User_Territory = 2;
        const byte pconstDataSet_Table_User_SO = 3;
        const byte pconstDataSet_Table_User_PO = 4;
        const byte pconstDataSet_Table_User_CustomerArea = 0;

        const string pconst_Password = "sanjayrulz";

        //Grid New Code
        //*** Changes required grid column uniquename constants
        //1st Grid
        const string pconst_grdOrganizationUnitInfo_Select = "Select";
        const string pconst_grdOrganizationUnitInfo_OrganizationUnit = "OrganizationUnit";
        const string pconst_grdOrganizationUnitInfo_Company = "Company";
        const string pconst_grdOrganizationUnitInfo_RoleCode = "RoleCode@";
        const string pconst_grdOrganizationUnitInfo_Role = "Role$";
        const string pconst_grdOrganizationUnitInfo_UserID = "UserID";
        const string pconst_grdOrganizationUnitInfo_OrganizationUnitID = "OrganizationUnitID";
        const string pconst_grdOrganizationUnitInfo_RoleID = "RoleID#";
        const string pconst_grdOrganizationUnitInfo_CreatedBy = "CreatedBy";
        const string pconst_grdOrganizationUnitInfo_CreationDate = "CreationDate";
        const string pconst_grdOrganizationUnitInfo_ModifyBy = "ModifyBy";
        const string pconst_grdOrganizationUnitInfo_ModificationDate = "ModificationDate";
        //New Added Code

        const int pconst_grdOrganizationUnitInfo_ColIndex_Select = 0;
        const int pconst_grdOrganizationUnitInfo_ColIndex_OrganizationUnit = 2;
        const int pconst_grdOrganizationUnitInfo_ColIndex_Company = 3;
        const int pconst_grdOrganizationUnitInfo_ColIndex_RoleCode = 4;
        const int pconst_grdOrganizationUnitInfo_ColIndex_Role = 5;
        const int pconst_grdOrganizationUnitInfo_ColIndex_UserID = 6;
        const int pconst_grdOrganizationUnitInfo_ColIndex_OrganizationUnitID = 7;
        const int pconst_grdOrganizationUnitInfo_ColIndex_RoleID = 8;
        const int pconst_grdOrganizationUnitInfo_ColIndex_Createdby = 9;
        const int pconst_grdOrganizationUnitInfo_ColIndex_CreationDate = 10;
        const int pconst_grdOrganizationUnitInfo_ColIndex_ModifyBy = 11;
        const int pconst_grdOrganizationUnitInfo_ColIndex_ModificationDate = 12;

        //2nd Grid
        const string pconst_grdCompanyUserInfo_Select = "Select";
        const string pconst_grdCompanyUserInfo_Company = "Company";
        const string pconst_grdCompanyUserInfo_RoleCode = "RoleCode@";
        const string pconst_grdCompanyUserInfo_Role = "Role$";
        const string pconst_grdCompanyUserInfo_UserID = "UserID";
        const string pconst_grdCompanyUserInfo_CompanyID = "CompanyID";
        const string pconst_grdCompanyUserInfo_RoleID = "RoleID#";
        const string pconst_grdCompanyUserInfo_CreatedBy = "CreatedBy";
        const string pconst_grdCompanyUserInfo_CreationDate = "CreationDate";
        const string pconst_grdCompanyUserInfo_ModifyBy = "ModifyBy";
        const string pconst_grdCompanyUserInfo_ModificationDate = "ModificationDate";
        //New Added Code
        const int pconst_grdCompanyUserInfo_ColIndex_Select = 0;
        const int pconst_grdCompanyUserInfo_ColIndex_Company = 2;
        const int pconst_grdCompanyUserInfo_ColIndex_RoleCode = 3;
        const int pconst_grdCompanyUserInfo_ColIndex_Role = 4;
        const int pconst_grdCompanyUserInfo_ColIndex_UserID = 5;
        const int pconst_grdCompanyUserInfo_ColIndex_CompanyID = 6;
        const int pconst_grdCompanyUserInfo_ColIndex_RoleID = 7;
        const int pconst_grdCompanyUserInfo_ColIndex_Createdby = 8;
        const int pconst_grdCompanyUserInfo_ColIndex_CreationDate = 9;
        const int pconst_grdCompanyUserInfo_ColIndex_ModifyBy = 10;
        const int pconst_grdCompanyUserInfo_ColIndex_ModificationDate = 11;
        //
        const string pconst_grdTerritoryInfo_Select = "Select";
        const string pconst_grdTerritoryInfo_Code = "Code";
        const string pconst_grdTerritoryInfo_Territory = "Territory";
        const string pconst_grdTerritoryInfo_TerritoryID = "TerritoryID";
        //Customer Area 
        const string pconst_grdCustomerArea_Select = "Select";
        const string pconst_grdCustomerArea_CustomerAreaCode = "CustomerAreaCode";
        const string pconst_grdCustomerArea_CustomerArea = "CustomerArea";
        const string pconst_grdCustomerArea_CustomerAreaID = "CustomerAreaID";
        //*** Changes required if module is different
        WS_DentaSoft.WS_Admin objWS_Admin;
        int pvarDataSet_RowCounter;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvCode.ErrorMessage = (Session["Admin_MUser_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvDescription.ErrorMessage = (Session["Admin_MUser_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                //rqfvPassword.ErrorMessage = (Session["Admin_MUser_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                //rqfvConfirmPassword.ErrorMessage = (Session["Admin_MUser_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                comvConfirmPassword.ErrorMessage = (Session["Admin_MUser_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                //*** Screen wise changes
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ErrorMsgSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["Admin_MUser_DataSet"] == null ? null : (Session["Admin_MUser_DataSet"] as DataSet).Tables[pconstDataSet_Table_User]), Convert.ToInt32(ViewState["DataSet_RowCounter"]), pnlNavigationButton);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NavigationButtonSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["Admin_MUser_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["Admin_MUser_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToBoolean(ViewState["ScreenInEditMode"]), false, pnlOperationButton, true);
                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                ViewState["UserID"] = (Session["Admin_MUser_DataSet"] as DataSet).Tables[pconstDataSet_Table_User].Rows[pvarDataSet_RowCounter]["UserID"].ToString(); //Grid New Code
                txtCode.Text = (Session["Admin_MUser_DataSet"] as DataSet).Tables[pconstDataSet_Table_User].Rows[pvarDataSet_RowCounter]["Code"].ToString();
                txtDescription.Text = (Session["Admin_MUser_DataSet"] as DataSet).Tables[pconstDataSet_Table_User].Rows[pvarDataSet_RowCounter]["Description"].ToString();
                txtEmailID.Text = (Session["Admin_MUser_DataSet"] as DataSet).Tables[pconstDataSet_Table_User].Rows[pvarDataSet_RowCounter]["EmailID"].ToString();//VivEk
                chkIsFixedUser.Checked = Convert.ToBoolean((Session["Admin_MUser_DataSet"] as DataSet).Tables[pconstDataSet_Table_User].Rows[pvarDataSet_RowCounter]["IsFixedUser"]);
                chkDeactivate.Checked = Convert.ToBoolean((Session["Admin_MUser_DataSet"] as DataSet).Tables[pconstDataSet_Table_User].Rows[pvarDataSet_RowCounter]["Deactivate"]);

                txtPassword.Text = pconst_Password;
                txtConfirmPassword.Text = pconst_Password;

                //rqfvPassword.Visible = false;
                // rqfvConfirmPassword.Visible = false;

                chkOrganizationUnitInfo.Checked = Convert.ToBoolean((Session["Admin_MUser_DataSet"] as DataSet).Tables[pconstDataSet_Table_User].Rows[pvarDataSet_RowCounter]["OrganizationUnitUser"]);
                chkCompanyUser.Checked = Convert.ToBoolean((Session["Admin_MUser_DataSet"] as DataSet).Tables[pconstDataSet_Table_User].Rows[pvarDataSet_RowCounter]["CompanyUser"]);
                chkChangePrice.Checked = Convert.ToBoolean((Session["Admin_MUser_DataSet"] as DataSet).Tables[pconstDataSet_Table_User].Rows[pvarDataSet_RowCounter]["ChangePrice"]);
                //sudhir
                //  chkSalesOrganizationUser.Checked = Convert.ToBoolean((Session["Admin_MUser_DataSet"] as DataSet).Tables[pconstDataSet_Table_User].Rows[pvarDataSet_RowCounter]["SalesOrganizationUser"]);
                // chkPurchasingOrganizationUser.Checked = Convert.ToBoolean((Session["Admin_MUser_DataSet"] as DataSet).Tables[pconstDataSet_Table_User].Rows[pvarDataSet_RowCounter]["PurchasingOrganizationUser"]);
                //*** Screen wise changes
                chkCustomerArea.Checked = Convert.ToBoolean((Session["Admin_MUser_DataSet"] as DataSet).Tables[pconstDataSet_Table_User].Rows[pvarDataSet_RowCounter]["TerritoryUserAssign"]);
                chkIsGroupUser.Checked = Convert.ToBoolean((Session["Admin_MUser_DataSet"] as DataSet).Tables[pconstDataSet_Table_User].Rows[pvarDataSet_RowCounter]["IsGroupUser"]);
                ChkAllowCaseDiscard.Checked = Convert.ToBoolean((Session["Admin_MUser_DataSet"] as DataSet).Tables[pconstDataSet_Table_User].Rows[pvarDataSet_RowCounter]["CanCaseDiscard"]);
                chkIsNotEmployee.Checked = Convert.ToBoolean((Session["Admin_MUser_DataSet"] as DataSet).Tables[pconstDataSet_Table_User].Rows[pvarDataSet_RowCounter]["IsNotEmployee"]);
                ViewState["IsGroupUser"] = Convert.ToBoolean((Session["Admin_MUser_DataSet"] as DataSet).Tables[pconstDataSet_Table_User].Rows[pvarDataSet_RowCounter]["IsGroupUser"]);
                txtPhoneNo.Text = (Session["Admin_MUser_DataSet"] as DataSet).Tables[pconstDataSet_Table_User].Rows[pvarDataSet_RowCounter]["MobileNumber"].ToString();
                cmbLanguage.SelectedValue = (Session["Admin_MUser_DataSet"] as DataSet).Tables[pconstDataSet_Table_User].Rows[pvarDataSet_RowCounter]["Language"].ToString();
                chkIPAddress.Checked = Convert.ToBoolean((Session["Admin_MUser_DataSet"] as DataSet).Tables[pconstDataSet_Table_User].Rows[pvarDataSet_RowCounter]["IPADDRESS"]);
                cmbLoginType.SelectedValue = Convert.ToString((Session["Admin_MUser_DataSet"] as DataSet).Tables[pconstDataSet_Table_User].Rows[pvarDataSet_RowCounter]["LoginTypeID"]);
                cmbLoginType.Enabled = false;
                //string varMode = (ViewState["MM_DirectSale_Dataset"] as DataSet).Tables[pconstDataSet_Table_MM_TDirectSale].Rows[pvarDataSet_RowCounter]["Mode"].ToString();
                //cmbMode.Items.FindItemByText(varMode).Selected = true;
                //Grid New Code
                ViewState["SetReadOnlyColumn_OrganizationUnitUser"] = true;
                ViewState["SetReadOnlyColumn_CompanyUser"] = true;
                ViewState["SetReadOnlyColumn_Territory"] = true;
                ViewState["SetReadOnlyColumn_CustomerArea"] = false;

                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["UserID"]), objLogin_Information.LoginLanguageID, 0, 0, 0, 0, false);
                //Grid New Code
                txtCode.ReadOnly = true;
                if (chkDeactivate.Checked == true)
                {
                    txtPassword.ReadOnly = true;
                    txtConfirmPassword.ReadOnly = true;
                    chkOrganizationUnitInfo.Enabled = false;
                    chkCompanyUser.Enabled = false;
                    chkCustomerArea.Enabled = false;
                }
                else
                {
                    txtPassword.ReadOnly = true;
                    txtConfirmPassword.ReadOnly = true;
                    chkOrganizationUnitInfo.Enabled = true;
                    chkCompanyUser.Enabled = true;
                    chkCustomerArea.Enabled = true;
                }

                lblCreatedBy.Text = (Session["Admin_MUser_DataSet"] as DataSet).Tables[pconstDataSet_Table_User].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = (Session["Admin_MUser_DataSet"] as DataSet).Tables[pconstDataSet_Table_User].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = (Session["Admin_MUser_DataSet"] as DataSet).Tables[pconstDataSet_Table_User].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModificationDate.Text = (Session["Admin_MUser_DataSet"] as DataSet).Tables[pconstDataSet_Table_User].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();

                lblPassWord1.Text = "NA";// (Session["Admin_MUser_DataSet"] as DataSet).Tables[pconstDataSet_Table_User].Rows[pvarDataSet_RowCounter]["Password"].ToString();
                txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord.Text = (Session["Admin_MUser_DataSet"] as DataSet).Tables[pconstDataSet_Table_User].Rows.Count.ToString();

                rdTabUserMapping.SelectedIndex = 0;
                rdMulPageUserMapping.SelectedIndex = 0;

                lnkbtnSalesAreaMapping.Attributes.Add("OnClick", "Open_SalesAreaMapping(" + Convert.ToInt32(ViewState["UserID"]) + " ,'" + Server.UrlEncode(txtCode.Text.Trim()).Replace("'", "\\'") + "','" + Server.UrlEncode(txtDescription.Text.Trim()).Replace("'", "\\'") + "')");
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }

                CustomerArea(chkCustomerArea.Checked);
                ActivateRelatedButtons();
                Customer_Area_Find(false, 0);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                /*ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());*/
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
                Sql_MyDataSet = (DataSet)Session["Admin_MUser_DataSet"];
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_User].Rows[pvarDataSet_RowCounter]["Code"] = txtCode.Text.Trim();
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_User].Rows[pvarDataSet_RowCounter]["Description"] = txtDescription.Text.Trim();
                // Sql_MyDataSet.Tables[pconstDataSet_Table_User].Rows[pvarDataSet_RowCounter]["Password"] = txtPassword.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_User].Rows[pvarDataSet_RowCounter]["Deactivate"] = chkDeactivate.Checked;

                Sql_MyDataSet.Tables[pconstDataSet_Table_User].Rows[pvarDataSet_RowCounter]["OrganizationUnitUser"] = chkOrganizationUnitInfo.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_User].Rows[pvarDataSet_RowCounter]["CompanyUser"] = chkCompanyUser.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_User].Rows[pvarDataSet_RowCounter]["ChangePrice"] = chkChangePrice.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_User].Rows[pvarDataSet_RowCounter]["TerritoryUserAssign"] = chkCustomerArea.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_User].Rows[pvarDataSet_RowCounter]["EmailID"] = txtEmailID.Text.Trim();//VivEk
                Sql_MyDataSet.Tables[pconstDataSet_Table_User].Rows[pvarDataSet_RowCounter]["IsGroupUser"] = chkIsGroupUser.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_User].Rows[pvarDataSet_RowCounter]["CanCaseDiscard"] = ChkAllowCaseDiscard.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_User].Rows[pvarDataSet_RowCounter]["IsNotEmployee"] = chkIsNotEmployee.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_User].Rows[pvarDataSet_RowCounter]["MobileNumber"] = txtPhoneNo.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_User].Rows[pvarDataSet_RowCounter]["Language"] = cmbLanguage.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_User].Rows[pvarDataSet_RowCounter]["IPADDRESS"] = chkIPAddress.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_User].Rows[pvarDataSet_RowCounter]["LoginTypeID"] = cmbLoginType.SelectedValue;

                // Sql_MyDataSet.Tables[pconstDataSet_Table_User].Rows[pvarDataSet_RowCounter]["SalesOrganizationUser"] = chkOrganizationUnitInfo.Checked;
                // Sql_MyDataSet.Tables[pconstDataSet_Table_User].Rows[pvarDataSet_RowCounter]["PurchasingOrganizationUser"] = chkOrganizationUnitInfo.Checked;

                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                Session["Admin_MUser_DataSet"] = Sql_MyDataSet;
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_User].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])].Delete();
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

        private void Clear_Page_Control()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataSet SQL_MyDataSet_CustomerArea_Information = new DataSet();
            try
            {
                txtCode.ReadOnly = false;
                //*** Screen wise changes
                txtCode.Text = "";
                txtDescription.Text = "";

                txtPassword.Text = "";
                txtConfirmPassword.Text = "";
                chkDeactivate.Checked = false;
                chkIsFixedUser.Checked = false;
                //*** Screen wise changes

                txtPassword.ReadOnly = false;
                txtConfirmPassword.ReadOnly = false;
                chkChangePrice.Checked = false;
                chkTerritoryUser.Checked = false;
                chkOrganizationUnitInfo.Enabled = true;
                chkCompanyUser.Enabled = true;
                chkCustomerArea.Checked = false;
                chkOrganizationUnitInfo.Checked = false;
                chkCompanyUser.Checked = false;
                cmbLanguage.SelectedValue = "1";
                txtPhoneNo.Text = "";

                cmbCity.SelectedIndex = 0;
                cmbStation.SelectedIndex = 0;
                cmbState.SelectedIndex = 0;
                txtEmailID.Text = "";//VivEk
                // rqfvPassword.Visible = true;
                //rqfvConfirmPassword.Visible = true;

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";
                lblPassWord1.Text = "";
                lblRecord.Text = "";
                txtRecord.Text = "";
                chkIsGroupUser.Checked = false;
                ChkAllowCaseDiscard.Checked = false;
                chkIsNotEmployee.Checked = false;
                chkIPAddress.Checked = false;
                cmbLoginType.SelectedValue = "0";
                cmbLoginType.Enabled = true;
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                ViewState["IsGroupUser"] = false;
                txtPassword.ReadOnly = true;
                txtConfirmPassword.ReadOnly = true;
                Session["Admin_MUser_DataAdapter"] = null;
                Session["Admin_MUser_DataSet"] = null;

                SQL_MyDataSet_CustomerArea_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdCustomerArea);
                Session["SQL_MyDataSet_CustomerArea"] = SQL_MyDataSet_CustomerArea_Information.Copy();
                grdCustomerArea.DataSource = SQL_MyDataSet_CustomerArea_Information;
                grdCustomerArea.DataBind();

                //Grid New Code
                ViewState["UserID"] = 0;

                ViewState["SetReadOnlyColumn_OrganizationUnitUser"] = true;
                ViewState["SetReadOnlyColumn_CompanyUser"] = true;
                ViewState["SetReadOnlyColumn_Territory"] = true;
                ViewState["SetReadOnlyColumn_CustomerArea"] = true;
                Session[BL_Common.Common.Const_Admin_City_Mapping] = null;
                Session[BL_Common.Common.Const_Admin_Station_Mapping] = null;

                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["UserID"]), objLogin_Information.LoginLanguageID, 0, 0, 0, 0, false);
                //Grid New Code

                //*** Screen wise changes set focus on first control of page.
                //$$$ If code generation setting is automatic.
                rdTabUserMapping.SelectedIndex = 0;
                rdMulPageUserMapping.SelectedIndex = 0;
                hdfSearchComponent.Value = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varUserID, byte varLoginLanguageID, int varState, int varCity, int varStation, int varArea, bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                objWS_Admin = new WS_DentaSoft.WS_Admin();

                //*** Screen wise changes for parameter
                //if (varFromPageLoad == true)
                //{
                //    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdCustomerArea);
                //    Session["Admin_MUser_Mapping"] = SQL_MyDataSet_Detail_Information;
                //    Session["Admin_MUser_Mapping_Original"] = (Session["Admin_MUser_Mapping"] as DataSet).Copy();
                //}
                //else
                {
                    SQL_MyDataSet_Detail_Information = objWS_Admin.Admin_MUser_Search_Detail_Information(objLogin_Information.OrganizationLanguageID, varLoginLanguageID, varUserID, varState, varCity, varStation, varArea);
                    Session["Admin_MUser_Mapping"] = SQL_MyDataSet_Detail_Information;
                    Session["Admin_MUser_Mapping_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        private void Set_Grid_Value_From_DataSet(int varUserID, byte varLoginLanguageID, int varState, int varCity, int varStation, int varArea, bool varFromPageLoad)
        {
            try
            {
                if (Search_Detail_Information(varUserID, varLoginLanguageID, varState, varCity, varStation, varArea, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdOrganizationUnitInfo.DataSource = (Session["Admin_MUser_Mapping"] as DataSet).Tables[pconstDataSet_Table_User_OrganizationUnitMapping];
                    grdOrganizationUnitInfo.VirtualItemCount = (Session["Admin_MUser_Mapping"] as DataSet).Tables[pconstDataSet_Table_User_OrganizationUnitMapping].Rows.Count;
                    grdOrganizationUnitInfo.DataBind();

                    grdCompanyUserInfo.DataSource = (Session["Admin_MUser_Mapping"] as DataSet).Tables[pconstDataSet_Table_User_CompanyMapping];
                    grdCompanyUserInfo.VirtualItemCount = (Session["Admin_MUser_Mapping"] as DataSet).Tables[pconstDataSet_Table_User_CompanyMapping].Rows.Count;
                    grdCompanyUserInfo.DataBind();

                    grdTerritory.DataSource = (Session["Admin_MUser_Mapping"] as DataSet).Tables[pconstDataSet_Table_User_Territory];
                    grdTerritory.VirtualItemCount = (Session["Admin_MUser_Mapping"] as DataSet).Tables[pconstDataSet_Table_User_Territory].Rows.Count;
                    //ViewState["RowIndex"] = grdTerritory.Items.Count;
                    Session["User_Territory"] = (Session["Admin_MUser_Mapping"] as DataSet).Tables[pconstDataSet_Table_User_Territory];
                    grdTerritory.DataBind();

                    grdPurchasingOrganizationUser.DataSource = (Session["Admin_MUser_Mapping"] as DataSet).Tables[pconstDataSet_Table_User_PO];
                    grdPurchasingOrganizationUser.VirtualItemCount = (Session["Admin_MUser_Mapping"] as DataSet).Tables[pconstDataSet_Table_User_PO].Rows.Count;
                    grdPurchasingOrganizationUser.DataBind();

                    grdSalesOrganizationUser.DataSource = (Session["Admin_MUser_Mapping"] as DataSet).Tables[pconstDataSet_Table_User_SO];
                    grdSalesOrganizationUser.VirtualItemCount = (Session["Admin_MUser_Mapping"] as DataSet).Tables[pconstDataSet_Table_User_SO].Rows.Count;
                    grdSalesOrganizationUser.DataBind();

                    Session[BL_Common.Common.Const_Admin_City_Mapping] = null;
                    Session[BL_Common.Common.Const_Admin_Station_Mapping] = null;
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            objWS_Admin = new WS_DentaSoft.WS_Admin();
            try
            {   //VivEk
                if (!string.IsNullOrEmpty(txtEmailID.Text.Trim()))
                {
                    bool isEmail = Regex.IsMatch(txtEmailID.Text.Trim(), @"\A(?:[A-Za-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[A-Za-z0-9!#$%&'*+/=?^_`{|}~-]+)*@(?:[A-Za-z0-9](?:[A-Za-z0-9-]*[A-Za-z0-9])?\.)+[A-Za-z0-9](?:[A-Za-z0-9-]*[A-Za-z0-9])?)\Z");
                    if (!isEmail)
                    {
                        ajxmngr.Alert("Enter Valid Email ID..");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmailID);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                if (chkOrganizationUnitInfo.Checked == false && chkCompanyUser.Checked == false && Convert.ToInt32(cmbLoginType.SelectedValue == "" ? "0" : cmbLoginType.SelectedValue) == 1)
                {
                    ajxmngr.Alert((Session["Admin_MUser_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                    rdTabUserMapping.SelectedIndex = 0;
                    rdMulPageUserMapping.SelectedIndex = 0;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdOrganizationUnitInfo);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (chkOrganizationUnitInfo.Checked == true)
                {
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["Admin_MUser_Mapping"] as DataSet).Tables[pconstDataSet_Table_User_OrganizationUnitMapping], pconst_grdOrganizationUnitInfo_Select) == false)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                        rdTabUserMapping.SelectedIndex = 0;
                        rdMulPageUserMapping.SelectedIndex = 0;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdOrganizationUnitInfo);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }

                if (chkCompanyUser.Checked == true)
                {
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["Admin_MUser_Mapping"] as DataSet).Tables[pconstDataSet_Table_User_CompanyMapping], pconst_grdCompanyUserInfo_Select) == false)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                        rdTabUserMapping.SelectedIndex = 1;
                        rdMulPageUserMapping.SelectedIndex = 1;
                        grdCompanyUserInfo.Focus();
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                if (chkCustomerArea.Checked == true)
                {
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["SQL_MyDataSet_CustomerArea"] as DataSet).Tables[pconstDataSet_Table_User_CustomerArea], pconst_grdCompanyUserInfo_Select) == false)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                        rdTabUserMapping.SelectedIndex = 3;
                        rdMulPageUserMapping.SelectedIndex = 3;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCustomerArea);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                bool varIsExist;
                if (chkIsGroupUser.Checked == true)
                {

                    varIsExist = objWS_Admin.Check_UserCodeInCustomerPortal(txtCode.Text, 0);

                    if (varIsExist == true)
                    {
                        ajxmngr.Alert("Please UnCheck IsGroupUser. Provided User Code is already exists in Customer Portal Info.");
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                if (chkIsGroupUser.Checked == false && Convert.ToBoolean(ViewState["IsGroupUser"].ToString() == "" ? "false" : ViewState["IsGroupUser"].ToString()) == true)
                {
                    varIsExist = objWS_Admin.Check_UserCodeInCustomerPortal(txtCode.Text, 1);
                    if (varIsExist == true)
                    {
                        ajxmngr.Alert("This User Already Mapped Customer.");
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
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

        #region Set_Search_Component_And_Language_Attribute

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MUser, txtCode, txtCode.ID, imgbtnCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MUser, hlnkHelp);
        }

        #endregion

        //set link button 
        private void ActivateRelatedButtons()
        {
            lnkbtnProcessMapping.Attributes.Add("OnClick", "Open_Admin_Muser_ProcessMapping(" + Convert.ToInt32(ViewState["UserID"]) + " ,'" + Server.UrlEncode(txtCode.Text.Trim()).Replace("'", "\\'") + "','" + Server.UrlEncode(txtDescription.Text.Trim()).Replace("'", "\\'") + "')");//rupesh
            lnkbtnAddAdditionalInformation.Attributes.Add("OnClick", "Open_Common_AddAdditionalInformationUser(" + Convert.ToInt32(ViewState["UserID"]) + " ,'" + Server.UrlEncode(txtCode.Text.Trim()).Replace("'", "\\'") + "','" + Server.UrlEncode(txtDescription.Text.Trim()).Replace("'", "\\'") + "'," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MUser) + ")");//Added by Rupesh
            lnkbtnIPADDRESSMapping.Attributes.Add("OnClick", "Open_Admin_MUser_IPADDRESSMapping(" + Convert.ToInt32(ViewState["UserID"]) + " ,'" + Server.UrlEncode(txtCode.Text.Trim()).Replace("'", "\\'") + "','" + Server.UrlEncode(txtDescription.Text.Trim()).Replace("'", "\\'") + "'," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MUser) + ")");//Added by Rupesh
            lnkbtnUserConfigration.Attributes.Add("OnClick", "Open_Admin_muser_UserConfigration(" + Convert.ToInt32(ViewState["UserID"]) + " ,'" + Server.UrlEncode(txtCode.Text.Trim()).Replace("'", "\\'") + "','" + Server.UrlEncode(txtDescription.Text.Trim()).Replace("'", "\\'") + "')");//rupesh

            lnkMappOffice.Attributes.Add("OnClick", "Open_Common_MapOffice(" + Convert.ToInt32(ViewState["UserID"]) + " ,'" + Server.UrlEncode(txtCode.Text.Trim()).Replace("'", "\\'") + "','" + Server.UrlEncode(txtDescription.Text.Trim()).Replace("'", "\\'") + "'," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MUser) + ")");//Added by Rupesh
            set_Link_Button_Information();
        }
        private void DeActivateRelatedButtons()
        {
            lnkbtnProcessMapping.Attributes.Remove("Onclick");// rupesh
            lnkbtnAddAdditionalInformation.Attributes.Remove("Onclick");// rupesh
            lnkbtnIPADDRESSMapping.Attributes.Remove("Onclick");// rupesh
            lnkbtnUserConfigration.Attributes.Remove("Onclick");
            lnkMappOffice.Attributes.Remove("Onclick");
        }
        protected void set_Link_Button_Information()
        {
            if ((bool)ViewState["ScreenInEditMode"])
            {
              
                lnkbtnAddAdditionalInformation.Enabled = true;
                lnkbtnIPADDRESSMapping.Enabled = true;
                lnkbtnUserConfigration.Enabled = true;
                lnkUserLoginstatus.Enabled = true;
                if (Convert.ToInt32(cmbLoginType.SelectedValue == "" ? "0" : cmbLoginType.SelectedValue) == 1)//Labguru
                {
                    lnkbtnProcessMapping.Enabled = true;
                }
                else
                {
                    lnkbtnProcessMapping.Attributes.Remove("Onclick");// rupesh
                    lnkbtnProcessMapping.Enabled = false;
                }
                if (Convert.ToInt32(cmbLoginType.SelectedValue == "" ? "0" : cmbLoginType.SelectedValue) == 2)//customer
                {
                    lnkMappOffice.Enabled = true;
                }
                else
                {
                    lnkMappOffice.Attributes.Remove("Onclick");// rupesh
                    lnkMappOffice.Enabled = false;
                }
            }
            else
            {
                DeActivateRelatedButtons();
                lnkbtnAddAdditionalInformation.Enabled = false;
                lnkbtnIPADDRESSMapping.Enabled = false;
                lnkbtnProcessMapping.Enabled = false;
                lnkbtnUserConfigration.Enabled = false;
                lnkUserLoginstatus.Enabled = false;
                lnkMappOffice.Enabled = false;
            }
            if ((bool)ViewState["ScreenInEditMode"] && (chkIPAddress.Checked == true))
            {

                lnkbtnIPADDRESSMapping.Enabled = true;
            }
            else
            {
                lnkbtnIPADDRESSMapping.Attributes.Remove("Onclick");// rupesh
                lnkbtnIPADDRESSMapping.Enabled = false;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_Admin = new WS_DentaSoft.WS_Admin();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                DataSet SQL_MyDataSet_CustomerArea_Information = new DataSet();
                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_Admin.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MUser, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["Admin_MUser_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["IsGroupUser"] = false;
                    Set_Operation_Button();
                    Set_Validator_Error_Message();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbLanguage, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MUser, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                    //Grid New Code
                    ViewState["UserID"] = 0;
                    ViewState["SetReadOnlyColumn_OrganizationUnitUser"] = true;
                    ViewState["SetReadOnlyColumn_CompanyUser"] = true;
                    ViewState["SetReadOnlyColumn_Territory"] = true;
                    ViewState["SetReadOnlyColumn_CustomerArea"] = false;
                    ViewState["SetReadOnlyColumn_PO"] = true;
                    ViewState["SetReadOnlyColumn_SO"] = true;
                    SQL_MyDataSet_CustomerArea_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdCustomerArea);
                    Session["SQL_MyDataSet_CustomerArea"] = SQL_MyDataSet_CustomerArea_Information.Copy();
                    grdCustomerArea.DataSource = SQL_MyDataSet_CustomerArea_Information;
                    grdCustomerArea.DataBind();

                    CustomerArea(false);

                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbState, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerArea, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 0, 0);
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbArea, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerArea, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbLoginType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Admin_LoginType, BL_Common.Common.Enum_ComboListType.Clt_Boundid);

                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["UserID"]), objLogin_Information.LoginLanguageID, 0, 0, 0, 0, true);
                    //Grid New Code

                    //multilanguage
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdOrganizationUnitInfo, null);
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdCompanyUserInfo, null);
                    //sudhir
                    //txtDescription.Text = "";
                    //sudhir
                    if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                    {
                        BL_Common.Form_Common_Method.Set_Screen_Control_Text(SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmMUser);
                    }
                    if (SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows.Count > 0)
                    {
                        if ((Convert.ToBoolean(SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtype"]) == false) && (Convert.ToBoolean(SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtypeIsDefault"]) == false))
                        {
                            rqfvCode.Enabled = false;
                            ViewState["AutomaticNumberingSystem"] = true;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
                        }
                        else
                        {
                            ViewState["AutomaticNumberingSystem"] = false;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                        }
                    }

                    SQL_MyDataSet_CustomerArea_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdCustomerArea);
                    Session["SQL_MyDataSet_CustomerArea"] = SQL_MyDataSet_CustomerArea_Information.Copy();
                    grdCustomerArea.DataSource = SQL_MyDataSet_CustomerArea_Information;
                    grdCustomerArea.DataBind();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    set_Link_Button_Information();
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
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
                if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful) && (Session["Admin_MUser_Mapping"] != null))
                {
                    if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        objWS_Admin = new WS_DentaSoft.WS_Admin();

                        string varUserCode;
                        int varError_Number = 0;
                        BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                        objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                        try
                        {
                            //$$$ If Screen is in edit mode then update record
                            //for (int i = 0; i < (Session["Admin_MUser_DataSet"] as DataSet).Tables[0].Rows.Count; i++)
                            //{
                            //    int varCity = 0;
                            //    int varStaion = 0;
                            //    string varUserName = txtDescription.Text.Trim();
                            //    int UserID = Convert.ToInt16((Session["Admin_MUser_DataSet"] as DataSet).Tables[pconstDataSet_Table_User].Rows[pvarDataSet_RowCounter]["UserID"]);

                            //    if ((Session[BL_Common.Common.Const_Admin_City_Mapping] as DataSet) != null && (Session[BL_Common.Common.Const_Admin_City_Mapping] as DataSet).Tables.Contains(i.ToString()))
                            //    {
                            //        varCity = (Session[BL_Common.Common.Const_Admin_City_Mapping] as DataSet) == null ? 0 : (Session[BL_Common.Common.Const_Admin_City_Mapping] as DataSet).Tables[i.ToString()].Select("Select = true").Length;

                            //        if ((Session[BL_Common.Common.Const_Admin_Station_Mapping] as DataSet) != null)
                            //        {
                            //            for (int j = 0; j < (Session[BL_Common.Common.Const_Admin_City_Mapping] as DataSet).Tables.Count; j++)
                            //            {
                            //                if (varStaion == 0)
                            //                {
                            //                    varStaion = (Session[BL_Common.Common.Const_Admin_Station_Mapping] as DataSet) == null ? 0 : (Session[BL_Common.Common.Const_Admin_Station_Mapping] as DataSet).Tables[j].Select("Select = true").Length;
                            //                }
                            //            }
                            //        }
                            //    }
                            //    if (UserID == 0)
                            //    {
                            //        if (varCity == 0 || varStaion == 0)
                            //        {
                            //            ajxmngr.Alert("Please select atleast one Office and/or one Doctor.");
                            //            BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdTerritory, i, pconst_grdTerritoryInfo_Territory);
                            //            return;
                            //        }

                            //    }
                            //}
                            if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true)
                            {
                                DataSet Sql_MyDataSet = new DataSet();
                                Sql_MyDataSet = (DataSet)Session["Admin_MUser_DataSet"];

                                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                                //*** Screen wise changes for parameters
                                //if (txtPassword.Text == pconst_Password)
                                //{
                                varError_Number = objWS_Admin.Admin_MUser_Update(Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_User].Rows[pvarDataSet_RowCounter]["UserID"]), txtCode.Text.Trim(), txtDescription.Text.Trim(), Sql_MyDataSet.Tables[pconstDataSet_Table_User].Rows[pvarDataSet_RowCounter]["Password"].ToString(), chkDeactivate.Checked, objLogin_Information.LoginUserID, Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]), Session["Admin_MUser_Mapping"] as DataSet, chkOrganizationUnitInfo.Checked, chkCompanyUser.Checked, Convert.ToBoolean(Sql_MyDataSet.Tables[pconstDataSet_Table_User].Rows[pvarDataSet_RowCounter]["OrganizationUnitUser"]), Convert.ToBoolean(Sql_MyDataSet.Tables[pconstDataSet_Table_User].Rows[pvarDataSet_RowCounter]["CompanyUser"]), chkChangePrice.Checked,
                                  txtEmailID.Text.Trim(), chkCustomerArea.Checked, (Session[BL_Common.Common.Const_Admin_City_Mapping] as DataSet), Session["SQL_MyDataSet_CustomerArea"] as DataSet, (Session[BL_Common.Common.Const_Admin_Station_Mapping] as DataSet)
                                  , chkIsGroupUser.Checked, cmbLanguage.SelectedValue, txtPhoneNo.Text,
                                  ChkAllowCaseDiscard.Checked, chkIsNotEmployee.Checked, chkIPAddress.Checked, Convert.ToInt32(cmbLoginType.SelectedValue == "" ? "0" : cmbLoginType.SelectedValue));
                                //}
                                //else
                                //{
                                //    varError_Number = objWS_Admin.Admin_MUser_Update(Convert.ToInt16(Sql_MyDataSet.Tables[pconstDataSet_Table_User].Rows[pvarDataSet_RowCounter]["UserID"]), txtCode.Text.Trim(), txtDescription.Text.Trim(), txtPassword.Text.Trim(), chkDeactivate.Checked, objLogin_Information.LoginUserID, Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]), Session["Admin_MUser_Mapping"] as DataSet, chkOrganizationUnitInfo.Checked, chkCompanyUser.Checked, Convert.ToBoolean(Sql_MyDataSet.Tables[pconstDataSet_Table_User].Rows[pvarDataSet_RowCounter]["OrganizationUnitUser"]), Convert.ToBoolean(Sql_MyDataSet.Tables[pconstDataSet_Table_User].Rows[pvarDataSet_RowCounter]["CompanyUser"]), chkChangePrice.Checked);
                                //}
                              

                                //$$$ If update into database is sucessful
                                if (varError_Number == 0)
                                {


                                    if (Convert.ToBoolean(ConfigurationManager.AppSettings["Chat_21Applicable"]) == true)
                                    {
                                        try
                                        {
                                            if (Sql_MyDataSet.Tables[pconstDataSet_Table_User].Rows[pvarDataSet_RowCounter]["Description"].ToString() != txtDescription.Text.Trim())
                                            {
                                                CometChat_Login(txtCode.Text.Trim(), 2);
                                            }
                                            if (Convert.ToBoolean(Sql_MyDataSet.Tables[pconstDataSet_Table_User].Rows[pvarDataSet_RowCounter]["Deactivate"]) != chkDeactivate.Checked)
                                            {
                                                CometChat_Login(txtCode.Text.Trim(), chkDeactivate.Checked == true ? 3 : 4);
                                            }
                                        }
                                        catch (Exception ex)
                                        {
                                            ajxmngr.Alert(ex.Message);
                                            //
                                            throw;
                                        }
                                    }
                                    Sql_MyDataSet = null;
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

                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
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
                            //$$$ If Screen is in insert mode then insert record
                            else
                            {
                                //*** Screen wise changes for parameters
                                string varPassword = System.Web.Security.Membership.GeneratePassword(8, 2);
                                varError_Number = objWS_Admin.Admin_MUser_Insert(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MUser, objLogin_Information.LoginLanguageID, txtCode.Text.Trim(), txtDescription.Text.Trim(),
                                    //txtPassword.Text.Trim(),
                                    varPassword, chkIsFixedUser.Checked, chkDeactivate.Checked, objLogin_Information.LoginUserID, objLogin_Information.LoginUserID, Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]), chkCustomerArea.Checked, Session["Admin_MUser_Mapping"] as DataSet, out varUserCode, chkOrganizationUnitInfo.Checked, chkCompanyUser.Checked, chkChangePrice.Checked, txtEmailID.Text.Trim(),
                                    (Session[BL_Common.Common.Const_Admin_City_Mapping] as DataSet), (Session[BL_Common.Common.Const_Admin_Station_Mapping] as DataSet), Session["SQL_MyDataSet_CustomerArea"] as DataSet
                                    , chkIsGroupUser.Checked, cmbLanguage.SelectedValue, txtPhoneNo.Text,
                                    ChkAllowCaseDiscard.Checked, chkIsNotEmployee.Checked, chkIPAddress.Checked, Convert.ToInt32(cmbLoginType.SelectedValue == "" ? "0" : cmbLoginType.SelectedValue));

                                //$$$ If insert into database is sucessful
                                if (varError_Number == 0)
                                {
                                    if (Convert.ToInt32(cmbLoginType.SelectedValue == "" ? "0" : cmbLoginType.SelectedValue) == 2)
                                    {
                                        SendNewUserCreationMailToUser_Customer(txtCode.Text.Trim(), varPassword, txtDescription.Text.Trim());
                                    }
                                    else
                                    {
                                        SendNewUserCreationMailToUser(varPassword);
                                    }


                                    if (Convert.ToBoolean(ConfigurationManager.AppSettings["Chat_21Applicable"]) == true)
                                    {
                                        try
                                        {

                                            CometChat_Login(varUserCode, 1);
                                        }
                                        catch (Exception ex)
                                        {
                                            ajxmngr.Alert(ex.Message);
                                            //
                                            throw;
                                        }
                                    }


                                    Clear_Page_Control();
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + varUserCode + " " + " Also Email and SMS Sent To The User ";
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
                        catch
                        {
                            //$$$ If Screen is in edit mode
                            if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                            }
                            //$$$ If Screen is in insert mode
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                            }
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                        }
                        finally
                        {
                            objWS_Admin = null;

                        }
                    }
                }
            }
        }


        public void CometChat_Login(string UserCode, int FlagID)
        {

            var client = new RestClient(Convert.ToString(ConfigurationManager.AppSettings["API_URL"]) + "/Mobile/Cometchat_Login");
            //var client = new RestClient(Convert.ToString("https://localhost:44354/api") + "/Mobile/Cometchat_Login");

            client.Timeout = -1;
            var request = new RestRequest(Method.POST);
            request.AlwaysMultipartFormData = true;
            request.AddParameter("Cometchat", "{\"TransactionNumber\":\"" + UserCode + "\",\"FlagID\":\"" + FlagID + "\"}");
            IRestResponse response = client.Execute(request);
            Console.WriteLine(response.Content);

        }
        // ViVEk
        protected BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SendNewUserCreationMailToUser(string varPassword)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);


            string ToEmailID = txtEmailID.Text.Trim();

            string varBody = "";
            string varPortalURL = "#", varRegards = "", varCSRNo = "";
            varRegards = "<tr><td>" + objLogin_Information.LoginOrganizationUnit + "</td></tr></table>";

            if (objLogin_Information.LoginCompanyCode == "Laxmi Dental")
            {
                varPortalURL = "<tr><td> <a href='https://Labguru.laxmidental.com' 'target=_blank' >1. Click at: Labguru.laxmidental.com</a></td></tr>";
                varCSRNo = "7045917699" + "," + "8087465527" + "," + "9076498770";//varCSRNo = "9076498770";
            }
            else if (objLogin_Information.LoginCompanyCode == "CH Pro")
            {
                varPortalURL = "<tr><td> <a href='https://Labguru.laxmidental.com' 'target=_blank' >1. Click at: Labguru.laxmidental.com</a></td></tr>";
                varCSRNo = "7045917699" + "," + "8087465527" + "," + "9076498770";//varCSRNo = "9076498770";
            }
            else if (objLogin_Information.LoginCompanyCode == "Laxmi-USA")
            {
                varPortalURL = "<tr><td> <a href='https://Labguru.laxmidental.com' 'target=_blank' >1. Click at: Labguru.laxmidental.com</a></td></tr>";
                varCSRNo = "7045917699" + "," + "8087465527" + "," + "9076498770";//varCSRNo = "9076498770";
            }
            else if (objLogin_Information.LoginCompanyCode == "Solitaire Smile")
            {
                varPortalURL = "<tr><td> <a href='https://Labguru.laxmidental.com' 'target=_blank' >1. Click at: Labguru.laxmidental.com</a></td></tr>";
                varCSRNo = "7045917699" + "," + "8087465527" + "," + "9076498770";//varCSRNo = "9076498770";
            }
            else if (objLogin_Information.LoginCompanyCode == "IDL")
            {
                varPortalURL = "<tr><td> <a href='https://labguru.illusiondentallab.com' 'target=_blank' >1. Click at: Labguru.illusiondentallab.com</a></td></tr>";
            }
            else if (objLogin_Information.LoginCompanyCode == "Bizdent")
            {
                varPortalURL = "<tr><td> <a href='https://bizdent.illusiondentallab.com/Labguru/' 'target=_blank' >1. Click at: bizdent.illusiondentallab.com</a></td></tr>";
            }
            else if (objLogin_Information.LoginCompanyCode == "CUSP")
            {
                varPortalURL = "<tr><td> <a href='https://labguru.cuspdentalstudio.com/' 'target=_blank' >1. Click at: labguru.cuspdentalstudio.com</a></td></tr>";
            }
            else if (objLogin_Information.LoginCompanyCode == "RSD")
            {
                varPortalURL = "<tr><td> <a href='https://labguru.richsmiledesign.com/' 'target=_blank' >1. Click at: labguru.richsmiledesign.com</a></td></tr>";
            }


            varBody = "<table><tr><td>Dear " + txtDescription.Text.Trim() + ", </td></tr>" +
              "<tr><td><br/></td></tr>             " +
              "<tr><td style='font-weight:bold;'>Below is the info for online access to the system:</td></tr>                 " +
              varPortalURL +
              "<tr><td>2. Click on Office Login</td></tr>                 " +

              "<tr><td>3. Enter User Id: " + txtCode.Text.Trim() + " and Password: " + varPassword + "  and click on Login</td></tr>                 " +
              "<tr><td>4. Next Window: click on Login</td></tr>                 " +
              "<tr><td>5. Once you get the access, please change the password.</td></tr>                 " +
              "<tr><td><br/></td></tr>                 " +
                "<tr><td>If you have any other questions, please call customer service: " + varCSRNo + "</td></tr>                 " +
                  "<tr><td>We look forward to working for you.</td></tr>                 " +
                  "<tr><td><br/></td></tr>                 " +
                    "<tr><td>Sincerely,</td></tr>                 " + varRegards;

            BL_Common.EmailTransactionDTO objEmailTransactionDTO = new BL_Common.EmailTransactionDTO();
            objEmailTransactionDTO.EmailAttachmentsID = Guid.Empty;
            objEmailTransactionDTO.EmailFrom = objLogin_Information.LaxmiDentalEmailID;
            objEmailTransactionDTO.EmailFromName = objLogin_Information.LoginCompany;
            objEmailTransactionDTO.EmailCC = ToEmailID;
            objEmailTransactionDTO.EmailBcc = "";
            //objEmailTransactionDTO.EmailTo = ToEmailID;
            objEmailTransactionDTO.Subject = "";
            objEmailTransactionDTO.MessageText = varBody;
            objEmailTransactionDTO.ScheduledOn = objLogin_Information.ServerDate;
            objEmailTransactionDTO.CreatedBy = objLogin_Information.LoginUser;
            objEmailTransactionDTO.Status = 0;//0:Not Sent; 1: Sent
            objEmailTransactionDTO.EmailTypeID = 6; // Portal Login Mail
            objEmailTransactionDTO.SituationCode = 3061; // customer portal info
            objEmailTransactionDTO.OrganisationUnitID = objLogin_Information.LoginOrganizationUnitID;
            objEmailTransactionDTO.SituationDescription = "Labguru Login";
            objEmailTransactionDTO.TransactionNumber = txtCode.Text.Trim();
            objEmailTransactionDTO.CustomerID = 0;
            objEmailTransactionDTO.BranchID = 0;
            objEmailTransactionDTO.JobEntryNo = "";
            objEmailTransactionDTO.DoctorID = 0;

            BL_Common.Form_Common_Method.Save_EmailTransaction(objEmailTransactionDTO, null);


            BL_Common.SMSTransationDTO objSMSTransactionDTO = new BL_Common.SMSTransationDTO();
            objSMSTransactionDTO.TransactionNumber = txtCode.Text.Trim();
            objSMSTransactionDTO.CustomerID = 0;
            objSMSTransactionDTO.OrganisationUnitID = objLogin_Information.LoginOrganizationUnitID;
            objSMSTransactionDTO.MobileNumber = txtPhoneNo.Text.Trim();
            objSMSTransactionDTO.SituationDescription = "New User Creation SMS";
            objSMSTransactionDTO.ScheduledOn = DateTime.Now;
            objSMSTransactionDTO.SMSTypeID = 1;
            objSMSTransactionDTO.MessageText = "";//Get the message from SMS Template Table
            objSMSTransactionDTO.SentStatus = false;
            objSMSTransactionDTO.CreatedBy = objLogin_Information.LoginUser;
            objSMSTransactionDTO.SituationCode = Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MUser);
            objSMSTransactionDTO.BranchID = 0;
            objSMSTransactionDTO.JobEntryNo = txtCode.Text.Trim();
            objSMSTransactionDTO.DoctorID = 0;
            BL_Common.Form_Common_Method.Save_SMSTransaction(objSMSTransactionDTO, null);

            //#region New SMS Transaction 2020
            //BL_Common.SMSTransation_NewDTO smsTransation_NewDTO = new BL_Common.SMSTransation_NewDTO();
            //smsTransation_NewDTO.SoftwareSubComponentID = (int)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MUser;
            //smsTransation_NewDTO.ModuleNumber = txtCode.Text.Trim();             
            //smsTransation_NewDTO.EventID = (int)BL_Common.Common.Enum_SMS_Event_ID.AdminUser;           

            //BL_Common.Form_Common_Method.Save_SMSTransaction_New(smsTransation_NewDTO, null);  //New SMS Transaction 2020

            //#endregion

            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;

        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            objWS_Admin = new WS_DentaSoft.WS_Admin();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes for parameter
                SearchResult = objWS_Admin.Admin_MUser_Search(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MUser, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, txtCode.Text.Trim(), txtDescription.Text.Trim(), chkDeactivate.Checked, true, false, out Sql_MyDataSet, out SQL_MyDataAdapter);

                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["Admin_MUser_DataSet"] = Sql_MyDataSet;
                    Session["Admin_MUser_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();

                    Set_Operation_Button();
                    set_Link_Button_Information();

                    if (chkIsFixedUser.Checked == true)
                    {
                        btnSave.Enabled = false;
                        btnDelete.Enabled = false;
                    }
                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_User].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                    set_Link_Button_Information();
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
            finally
            {
                objWS_Admin = null;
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
                objWS_Admin = new WS_DentaSoft.WS_Admin();
                int varError_Number = 0;
                DataSet Sql_MyDataSet = new DataSet();
                try
                {
                    Sql_MyDataSet = (DataSet)Session["Admin_MUser_DataSet"];

                    pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                    if (Convert.ToBoolean(Sql_MyDataSet.Tables[pconstDataSet_Table_User].Rows[pvarDataSet_RowCounter]["Deactivate"]) == false)
                    {
                        if (Convert.ToBoolean((Session["Admin_MUser_DataSet"] as DataSet).Tables[pconstDataSet_Table_User].Rows[pvarDataSet_RowCounter]["IsFixedUser"]) == false)  // true
                        {
                            int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_User].Rows.Count;
                            int varDeletedUserID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_User].Rows[pvarDataSet_RowCounter]["UserID"]);

                            //$$$ If delete from dataset is successful
                            if (Delete_From_DataSet(Sql_MyDataSet))
                            {
                                //*** Screen wise changes for parameter
                                varError_Number = objWS_Admin.Admin_MUser_Delete(varDeletedUserID);

                                //$$$ If delete from database is successful
                                if (varError_Number == 0)
                                {
                                    Sql_MyDataSet.AcceptChanges();
                                    Session["Admin_MUser_DataSet"] = Sql_MyDataSet;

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
                                    }
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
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
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                                }
                            }
                            //$$$ If delete from dataset is not successful
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                            }
                        }
                        else
                        {
                            ajxmngr.Alert((Session["Admin_MUser_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                        }
                    }
                    else
                    {
                        ajxmngr.Alert((Session["Admin_MUser_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkDeactivate);
                    }
                }
                catch
                {
                    Sql_MyDataSet.RejectChanges();
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }
                finally
                {
                    objWS_Admin = null;
                    Sql_MyDataSet = null;
                }
            }
        }

        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = (Convert.ToInt32(ViewState["DataSet_RowCounter"]) - 1);

                Set_Control_Value_From_DataSet();
                Set_Navigate_Button();
                if (chkIsFixedUser.Checked == true)
                {
                    btnSave.Enabled = false;
                    btnDelete.Enabled = false;
                }
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MovePrevious]["Description"].ToString();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
        }

        protected void grdTerritory_ToggleRowSelection(object sender, EventArgs e)
        {
            if (chkTerritoryUser.Checked == true)
            {
                ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
                Update_Into_Detail_DataSet();
            }
            else
            {
                ((sender as CheckBox).Parent.Parent as GridItem).Selected = false;
                ((sender as CheckBox).Parent.Parent as GridItem).Enabled = false;
                //Update_Into_Detail_DataSet();
            }
        }



        protected void grdCustomerArea_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
            Update_Into_Detail_DataSet();
        }

        protected void grdTerritory_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                if (chkTerritoryUser.Checked == true)
                {
                    if (Session["Admin_MUser_Mapping"] != null)
                    {
                        foreach (DataRow row in (Session["Admin_MUser_Mapping"] as DataSet).Tables[pconstDataSet_Table_User_Territory].Rows)
                        {
                            row[pconst_grdTerritoryInfo_Select] = true;
                        }

                    }
                    foreach (GridDataItem dataItem in grdTerritory.MasterTableView.Items)
                    {
                        (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                        dataItem.Selected = true;
                        (dataItem.FindControl("chkSelectAll") as CheckBox).Enabled = true;
                    }
                }
                else
                {
                    if (Session["Admin_MUser_Mapping"] != null)
                    {
                        foreach (DataRow row in (Session["Admin_MUser_Mapping"] as DataSet).Tables[pconstDataSet_Table_User_Territory].Rows)
                        {
                            row[pconst_grdTerritoryInfo_Select] = true;
                        }

                    }
                    foreach (GridDataItem dataItem in grdTerritory.MasterTableView.Items)
                    {
                        (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                        dataItem.Selected = false;
                        (dataItem.FindControl("chkSelectAll") as CheckBox).Enabled = false;
                    }
                }
            }
            else
            {
                if (Session["Admin_MUser_Mapping"] != null)
                {
                    foreach (DataRow row in (Session["Admin_MUser_Mapping"] as DataSet).Tables[pconstDataSet_Table_User_Territory].Rows)
                    {
                        row[pconst_grdTerritoryInfo_Select] = false;
                    }
                }

                foreach (GridDataItem dataItem in grdTerritory.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                    dataItem.Selected = false;
                }
            }
            Update_Into_Detail_DataSet();
        }


        protected void grdCustomerArea_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {

                if (Session["SQL_MyDataSet_CustomerArea"] != null)
                {
                    foreach (DataRow row in (Session["SQL_MyDataSet_CustomerArea"] as DataSet).Tables[pconstDataSet_Table_User_CustomerArea].Rows)
                    {
                        row[pconst_grdCustomerArea_Select] = true;
                    }

                }
                foreach (GridDataItem dataItem in grdCustomerArea.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                    dataItem.Selected = true;
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Enabled = true;
                }

            }
            else
            {
                if (Session["SQL_MyDataSet_CustomerArea"] != null)
                {
                    foreach (DataRow row in (Session["SQL_MyDataSet_CustomerArea"] as DataSet).Tables[pconstDataSet_Table_User_CustomerArea].Rows)
                    {
                        row[pconst_grdCustomerArea_Select] = false;
                    }
                }

                foreach (GridDataItem dataItem in grdCustomerArea.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                    dataItem.Selected = false;
                }
            }
            Update_Into_Detail_DataSet();
        }

        protected void lnkbtnNext_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = (Convert.ToInt32(ViewState["DataSet_RowCounter"]) + 1);
                Set_Control_Value_From_DataSet();
                Set_Navigate_Button();
                if (chkIsFixedUser.Checked == true)
                {
                    btnSave.Enabled = false;
                    btnDelete.Enabled = false;
                }
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveNext]["Description"].ToString();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            DataSet Sql_MyDataSet = new DataSet();

            try
            {
                Sql_MyDataSet = (DataSet)Session["Admin_MUser_DataSet"];
                varMoveToRecordCounter = Convert.ToInt32(txtRecord.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtRecord.Text) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_User].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(txtRecord.Text) - 1;
                    Set_Control_Value_From_DataSet();
                    Set_Navigate_Button();
                    if (chkIsFixedUser.Checked == true)
                    {
                        btnSave.Enabled = false;
                        btnDelete.Enabled = false;
                    }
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
                set_Link_Button_Information();

            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            //$$$ If Screen in edit mode
            if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true)
            {
                DataSet Sql_MyDataSet = new DataSet();
                SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                try
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["Admin_MUser_DataAdapter"];

                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_User].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["Admin_MUser_DataSet"] = Sql_MyDataSet;

                        if (Convert.ToInt32(ViewState["DataSet_RowCounter"]) >= Sql_MyDataSet.Tables[pconstDataSet_Table_User].Rows.Count)
                        {
                            pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                            ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                        }
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();

                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_User].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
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
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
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
                Clear_Page_Control();
                Set_Operation_Button();
            }
        }

        //1st
        //New Added Code
        #region Update_Into_Detail_DataSet //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            DataSet SQL_MyDataSet_CustomerArea_Information = new DataSet();
            try
            {
                SQL_MyDataSet_Detail_Information = (Session["Admin_MUser_Mapping"] as DataSet);
                SQL_MyDataSet_CustomerArea_Information = (Session["SQL_MyDataSet_CustomerArea"] as DataSet);

                for (int i = 0; i < grdOrganizationUnitInfo.Items.Count; i++)
                {
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_OrganizationUnitMapping].Rows[i][pconst_grdOrganizationUnitInfo_Select] = (grdOrganizationUnitInfo.Items[i][pconst_grdOrganizationUnitInfo_Select].Controls[0] as CheckBox).Checked;

                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_OrganizationUnitMapping].Rows[i][pconst_grdOrganizationUnitInfo_Role.Remove(pconst_grdOrganizationUnitInfo_Role.IndexOf("$"))] = (grdOrganizationUnitInfo.Items[i][pconst_grdOrganizationUnitInfo_Role].Controls[0] as TextBox).Text;
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_OrganizationUnitMapping].Rows[i][pconst_grdOrganizationUnitInfo_RoleCode.Remove(pconst_grdOrganizationUnitInfo_RoleCode.IndexOf("@"))] = (grdOrganizationUnitInfo.Items[i][pconst_grdOrganizationUnitInfo_RoleCode].Controls[0] as TextBox).Text;
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_OrganizationUnitMapping].Rows[i][pconst_grdOrganizationUnitInfo_RoleID.Remove(pconst_grdOrganizationUnitInfo_RoleID.IndexOf("#"))] = Convert.ToInt32((grdOrganizationUnitInfo.Items[i][pconst_grdOrganizationUnitInfo_RoleID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdOrganizationUnitInfo.Items[i][pconst_grdOrganizationUnitInfo_RoleID].Controls[0] as RadNumericTextBox).Text);

                    //if ((grdOrganizationUnitInfo.Items[i][pconst_grdOrganizationUnitInfo_Select].Controls[0] as CheckBox).Checked == false && Convert.ToInt32((grdOrganizationUnitInfo.Items[i][pconst_grdOrganizationUnitInfo_RoleID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdOrganizationUnitInfo.Items[i][pconst_grdOrganizationUnitInfo_RoleID].Controls[0] as RadNumericTextBox).Text) != 0)
                    //{
                    //    ajxmngr.Alert((Session["Admin_MUser_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                    //    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdOrganizationUnitInfo, i, pconst_grdOrganizationUnitInfo_Select);
                    //    rdTabUserMapping.SelectedIndex = 0;
                    //    rdMulPageUserMapping.SelectedIndex = 0;
                    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //}
                    if ((grdOrganizationUnitInfo.Items[i][pconst_grdOrganizationUnitInfo_Select].Controls[0] as CheckBox).Checked == true && Convert.ToInt32((grdOrganizationUnitInfo.Items[i][pconst_grdOrganizationUnitInfo_RoleID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdOrganizationUnitInfo.Items[i][pconst_grdOrganizationUnitInfo_RoleID].Controls[0] as RadNumericTextBox).Text) == 0)
                    {
                        ajxmngr.Alert((Session["Admin_MUser_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdOrganizationUnitInfo, i, pconst_grdOrganizationUnitInfo_RoleCode);
                        rdTabUserMapping.SelectedIndex = 0;
                        rdMulPageUserMapping.SelectedIndex = 0;
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }

                for (int i = 0; i < grdCompanyUserInfo.Items.Count; i++)
                {
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_CompanyMapping].Rows[i][pconst_grdCompanyUserInfo_Select] = (grdCompanyUserInfo.Items[i][pconst_grdCompanyUserInfo_Select].Controls[0] as CheckBox).Checked;

                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_CompanyMapping].Rows[i][pconst_grdCompanyUserInfo_Role.Remove(pconst_grdCompanyUserInfo_Role.IndexOf("$"))] = (grdCompanyUserInfo.Items[i][pconst_grdCompanyUserInfo_Role].Controls[0] as TextBox).Text;
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_CompanyMapping].Rows[i][pconst_grdCompanyUserInfo_RoleCode.Remove(pconst_grdCompanyUserInfo_RoleCode.IndexOf("@"))] = (grdCompanyUserInfo.Items[i][pconst_grdCompanyUserInfo_RoleCode].Controls[0] as TextBox).Text;
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_CompanyMapping].Rows[i][pconst_grdCompanyUserInfo_RoleID.Remove(pconst_grdCompanyUserInfo_RoleID.IndexOf("#"))] = Convert.ToInt32((grdCompanyUserInfo.Items[i][pconst_grdCompanyUserInfo_RoleID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdCompanyUserInfo.Items[i][pconst_grdCompanyUserInfo_RoleID].Controls[0] as RadNumericTextBox).Text);

                    //if ((grdCompanyUserInfo.Items[i][pconst_grdCompanyUserInfo_Select].Controls[0] as CheckBox).Checked == false && Convert.ToInt32((grdCompanyUserInfo.Items[i][pconst_grdCompanyUserInfo_RoleID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdCompanyUserInfo.Items[i][pconst_grdCompanyUserInfo_RoleID].Controls[0] as RadNumericTextBox).Text) != 0)
                    //{
                    //    ajxmngr.Alert((Session["Admin_MUser_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                    //    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdCompanyUserInfo, i, pconst_grdCompanyUserInfo_Select);
                    //    rdTabUserMapping.SelectedIndex = 1;
                    //    rdMulPageUserMapping.SelectedIndex = 1;
                    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //}
                    if ((grdCompanyUserInfo.Items[i][pconst_grdCompanyUserInfo_Select].Controls[0] as CheckBox).Checked == true && Convert.ToInt32((grdCompanyUserInfo.Items[i][pconst_grdCompanyUserInfo_RoleID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdCompanyUserInfo.Items[i][pconst_grdCompanyUserInfo_RoleID].Controls[0] as RadNumericTextBox).Text) == 0)
                    {
                        ajxmngr.Alert((Session["Admin_MUser_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdCompanyUserInfo, i, pconst_grdCompanyUserInfo_RoleCode);
                        rdTabUserMapping.SelectedIndex = 1;
                        rdMulPageUserMapping.SelectedIndex = 1;
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                for (int i = 0; i < grdTerritory.Items.Count; i++)
                {
                    // SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_Territory].Rows[i][pconst_grdCompanyUserInfo_Select] = (grdTerritory.Items[i][pconst_grdCompanyUserInfo_Select].Controls[0] as CheckBox).Checked;                    
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_Territory].Rows[(grdTerritory.PageSize * grdTerritory.CurrentPageIndex) + i][pconst_grdTerritoryInfo_Select] = (grdTerritory.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked;

                }

                for (int i = 0; i < grdCustomerArea.Items.Count; i++)
                {
                    SQL_MyDataSet_CustomerArea_Information.Tables[pconstDataSet_Table_User_CustomerArea].Rows[(grdCustomerArea.PageSize * grdCustomerArea.CurrentPageIndex) + i][pconst_grdCustomerArea_Select] = (grdCustomerArea.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked;
                }

                for (int i = 0; i < grdPurchasingOrganizationUser.Items.Count; i++)
                {
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_PO].Rows[i][pconst_grdCompanyUserInfo_Select] = (grdPurchasingOrganizationUser.Items[i][pconst_grdCompanyUserInfo_Select].Controls[0] as CheckBox).Checked;

                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_PO].Rows[i][pconst_grdCompanyUserInfo_Role.Remove(pconst_grdCompanyUserInfo_Role.IndexOf("$"))] = (grdPurchasingOrganizationUser.Items[i][pconst_grdCompanyUserInfo_Role].Controls[0] as TextBox).Text;
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_PO].Rows[i][pconst_grdCompanyUserInfo_RoleCode.Remove(pconst_grdCompanyUserInfo_RoleCode.IndexOf("@"))] = (grdPurchasingOrganizationUser.Items[i][pconst_grdCompanyUserInfo_RoleCode].Controls[0] as TextBox).Text;
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_PO].Rows[i][pconst_grdCompanyUserInfo_RoleID.Remove(pconst_grdCompanyUserInfo_RoleID.IndexOf("#"))] = Convert.ToInt32((grdPurchasingOrganizationUser.Items[i][pconst_grdCompanyUserInfo_RoleID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdPurchasingOrganizationUser.Items[i][pconst_grdCompanyUserInfo_RoleID].Controls[0] as RadNumericTextBox).Text);


                    if ((grdPurchasingOrganizationUser.Items[i][pconst_grdCompanyUserInfo_Select].Controls[0] as CheckBox).Checked == true && Convert.ToInt32((grdPurchasingOrganizationUser.Items[i][pconst_grdCompanyUserInfo_RoleID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdPurchasingOrganizationUser.Items[i][pconst_grdCompanyUserInfo_RoleID].Controls[0] as RadNumericTextBox).Text) == 0)
                    {
                        ajxmngr.Alert((Session["Admin_MUser_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdPurchasingOrganizationUser, i, pconst_grdCompanyUserInfo_RoleCode);
                        rdTabUserMapping.SelectedIndex = 1;
                        rdMulPageUserMapping.SelectedIndex = 1;
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }

                for (int i = 0; i < grdSalesOrganizationUser.Items.Count; i++)
                {
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_SO].Rows[i][pconst_grdCompanyUserInfo_Select] = (grdSalesOrganizationUser.Items[i][pconst_grdCompanyUserInfo_Select].Controls[0] as CheckBox).Checked;

                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_SO].Rows[i][pconst_grdCompanyUserInfo_Role.Remove(pconst_grdCompanyUserInfo_Role.IndexOf("$"))] = (grdSalesOrganizationUser.Items[i][pconst_grdCompanyUserInfo_Role].Controls[0] as TextBox).Text;
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_SO].Rows[i][pconst_grdCompanyUserInfo_RoleCode.Remove(pconst_grdCompanyUserInfo_RoleCode.IndexOf("@"))] = (grdSalesOrganizationUser.Items[i][pconst_grdCompanyUserInfo_RoleCode].Controls[0] as TextBox).Text;
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_SO].Rows[i][pconst_grdCompanyUserInfo_RoleID.Remove(pconst_grdCompanyUserInfo_RoleID.IndexOf("#"))] = Convert.ToInt32((grdSalesOrganizationUser.Items[i][pconst_grdCompanyUserInfo_RoleID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdSalesOrganizationUser.Items[i][pconst_grdCompanyUserInfo_RoleID].Controls[0] as RadNumericTextBox).Text);


                    if ((grdSalesOrganizationUser.Items[i][pconst_grdCompanyUserInfo_Select].Controls[0] as CheckBox).Checked == true && Convert.ToInt32((grdSalesOrganizationUser.Items[i][pconst_grdCompanyUserInfo_RoleID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdSalesOrganizationUser.Items[i][pconst_grdCompanyUserInfo_RoleID].Controls[0] as RadNumericTextBox).Text) == 0)
                    {
                        ajxmngr.Alert((Session["Admin_MUser_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdSalesOrganizationUser, i, pconst_grdCompanyUserInfo_RoleCode);
                        rdTabUserMapping.SelectedIndex = 1;
                        rdMulPageUserMapping.SelectedIndex = 1;
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }

                Session["Admin_MUser_Mapping"] = SQL_MyDataSet_Detail_Information;
                (Session["Admin_MUser_Mapping"] as DataSet).AcceptChanges();

                Session["SQL_MyDataSet_CustomerArea"] = SQL_MyDataSet_CustomerArea_Information;
                (Session["SQL_MyDataSet_CustomerArea"] as DataSet).AcceptChanges();

                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
            return returnVal;
        }

        #endregion

        //New Added Code
        protected void grdOrganizationUnitInfo_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["SetReadOnlyColumn_OrganizationUnitUser"]) == true)
            {
                for (int i = 0; i < grdOrganizationUnitInfo.Items.Count; i++)
                {
                    grdOrganizationUnitInfo.Items[i].Edit = true;
                }
                grdOrganizationUnitInfo.Rebind();
                ViewState["SetReadOnlyColumn_OrganizationUnitUser"] = false;
            }
        }

        protected void grdOrganizationUnitInfo_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdOrganizationUnitInfo.DataSource = (Session["Admin_MUser_Mapping"] as DataSet).Tables[pconstDataSet_Table_User_OrganizationUnitMapping];
            }
        }

        protected void grdOrganizationUnitInfo_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdOURole_Row"] = e;
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdOrganizationUnitInfo_RoleCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdOrganizationUnitInfo_RoleCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtOURole_TextChanged);

                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MRole, ((e.Item as GridEditableItem)[pconst_grdOrganizationUnitInfo_RoleCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdOrganizationUnitInfo_RoleCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdOrganizationUnitInfo.ID);
                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdOrganizationUnitInfo_Role].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdOrganizationUnitInfo_Role].Controls[0] as TextBox).TextChanged += new EventHandler(txtOURole_TextChanged);

                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MRole, ((e.Item as GridEditableItem)[pconst_grdOrganizationUnitInfo_Role].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdOrganizationUnitInfo_Role.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdOrganizationUnitInfo.ID);
                }
            }
        }

        protected void grdOrganizationUnitInfo_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdOrganizationUnitInfo, e, BL_Common.Common.Enum_SoftwareComponent.Administrator);
                BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdOrganizationUnitInfo, e);

                if (chkDeactivate.Checked == false)
                {
                    if (chkOrganizationUnitInfo.Checked == false)
                    {
                        (item[pconst_grdOrganizationUnitInfo_Select].Controls[0] as CheckBox).Enabled = false;
                        (item[pconst_grdOrganizationUnitInfo_Select].Controls[0] as CheckBox).Checked = false;
                        (item[pconst_grdOrganizationUnitInfo_RoleCode].Controls[0] as TextBox).Text = "";
                        (item[pconst_grdOrganizationUnitInfo_Role].Controls[0] as TextBox).Text = "";
                        (item[pconst_grdOrganizationUnitInfo_RoleID].Controls[0] as RadNumericTextBox).Text = "";
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            (item[pconst_grdOrganizationUnitInfo_RoleCode].Controls[0] as TextBox).ReadOnly = true;
                        }
                        else
                        {
                            (item[pconst_grdOrganizationUnitInfo_Role].Controls[0] as TextBox).ReadOnly = true;
                        }
                    }
                    else
                    {
                        (item[pconst_grdOrganizationUnitInfo_Select].Controls[0] as CheckBox).Enabled = true;
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            (item[pconst_grdOrganizationUnitInfo_RoleCode].Controls[0] as TextBox).ReadOnly = false;
                        }
                        else
                        {
                            (item[pconst_grdOrganizationUnitInfo_Role].Controls[0] as TextBox).ReadOnly = false;
                        }
                    }
                }
                else
                {
                    (item[pconst_grdOrganizationUnitInfo_Select].Controls[0] as CheckBox).Enabled = false;
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        (item[pconst_grdOrganizationUnitInfo_RoleCode].Controls[0] as TextBox).ReadOnly = true;
                    }
                    else
                    {
                        (item[pconst_grdOrganizationUnitInfo_Role].Controls[0] as TextBox).ReadOnly = true;
                    }
                }
            }
        }

        //New Added Code
        protected void grdCompanyUserInfo_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["SetReadOnlyColumn_CompanyUser"]) == true)
            {
                for (int i = 0; i < grdCompanyUserInfo.Items.Count; i++)
                {
                    grdCompanyUserInfo.Items[i].Edit = true;
                }
                grdCompanyUserInfo.Rebind();
                ViewState["SetReadOnlyColumn_CompanyUser"] = false;
            }
        }

        protected void grdCompanyUserInfo_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdCompanyUserInfo.DataSource = (Session["Admin_MUser_Mapping"] as DataSet).Tables[pconstDataSet_Table_User_CompanyMapping];
            }
        }

        protected void grdCompanyUserInfo_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdCompanyRole_Row"] = e;
                //Multilanguage
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdCompanyUserInfo_RoleCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdCompanyUserInfo_RoleCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtCompanyRole_TextChanged);

                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MRole, ((e.Item as GridEditableItem)[pconst_grdCompanyUserInfo_RoleCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdCompanyUserInfo_RoleCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdCompanyUserInfo.ID);
                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdCompanyUserInfo_Role].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdCompanyUserInfo_Role].Controls[0] as TextBox).TextChanged += new EventHandler(txtCompanyRole_TextChanged);

                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MRole, ((e.Item as GridEditableItem)[pconst_grdCompanyUserInfo_Role].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdCompanyUserInfo_Role.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdCompanyUserInfo.ID);
                }
            }
        }

        protected void grdCompanyUserInfo_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdCompanyUserInfo, e, BL_Common.Common.Enum_SoftwareComponent.Administrator);
                BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdCompanyUserInfo, e);
                if (chkDeactivate.Checked == false)
                {
                    if (chkCompanyUser.Checked == false)
                    {
                        (item[pconst_grdCompanyUserInfo_Select].Controls[0] as CheckBox).Enabled = false;
                        (item[pconst_grdCompanyUserInfo_Select].Controls[0] as CheckBox).Checked = false;
                        (item[pconst_grdCompanyUserInfo_RoleCode].Controls[0] as TextBox).Text = "";
                        (item[pconst_grdCompanyUserInfo_Role].Controls[0] as TextBox).Text = "";
                        (item[pconst_grdCompanyUserInfo_RoleID].Controls[0] as RadNumericTextBox).Text = "";
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            (item[pconst_grdCompanyUserInfo_RoleCode].Controls[0] as TextBox).ReadOnly = true;
                        }
                        else
                        {
                            (item[pconst_grdCompanyUserInfo_Role].Controls[0] as TextBox).ReadOnly = true;
                        }
                    }
                    else
                    {
                        (item[pconst_grdCompanyUserInfo_Select].Controls[0] as CheckBox).Enabled = true;
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            (item[pconst_grdCompanyUserInfo_RoleCode].Controls[0] as TextBox).ReadOnly = false;
                        }
                        else
                        {
                            (item[pconst_grdCompanyUserInfo_Role].Controls[0] as TextBox).ReadOnly = false;
                        }
                    }
                }
                else
                {
                    (item[pconst_grdCompanyUserInfo_Select].Controls[0] as CheckBox).Enabled = false;
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        (item[pconst_grdCompanyUserInfo_RoleCode].Controls[0] as TextBox).ReadOnly = true;
                    }
                    else
                    {
                        (item[pconst_grdCompanyUserInfo_Role].Controls[0] as TextBox).ReadOnly = true;
                    }
                }
            }
        }

        protected void txtOURole_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MRole, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdOrganizationUnitInfo_RoleCode.ToString()), out My_DataRow, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MRole), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, "", (sender as TextBox).Text, BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User, true);

            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
            (grdOrganizationUnitInfo.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdOrganizationUnitInfo_RoleID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (grdOrganizationUnitInfo.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdOrganizationUnitInfo_RoleCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (grdOrganizationUnitInfo.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdOrganizationUnitInfo_Role].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();


            ViewState["SearchComponentButtonClicked"] = false;
        }

        protected void txtCompanyRole_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MRole, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdCompanyUserInfo_RoleCode.ToString()), out My_DataRow, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MRole), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, "", (sender as TextBox).Text, BL_Common.Common.Enum_Auto_admin_userroletype.Company_User, true);

            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
            (grdCompanyUserInfo.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdCompanyUserInfo_RoleID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (grdCompanyUserInfo.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdCompanyUserInfo_RoleCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (grdCompanyUserInfo.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdCompanyUserInfo_Role].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            ViewState["SearchComponentButtonClicked"] = false;
        }

        protected void chkOrganizationUnitInfo_CheckedChanged(object sender, EventArgs e)
        {
            if (chkOrganizationUnitInfo.Checked == true)
            {
                grdOrganizationUnitInfo.DataSource = (Session["Admin_MUser_Mapping_Original"] as DataSet).Tables[pconstDataSet_Table_User_OrganizationUnitMapping];
                grdOrganizationUnitInfo.DataBind();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdOrganizationUnitInfo);
            }
            else
            {
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["Admin_MUser_Mapping_Original"] as DataSet).Tables[pconstDataSet_Table_User_OrganizationUnitMapping], pconst_grdOrganizationUnitInfo_Select) == true)
                {
                    BL_Common.Error_Message.ShowConfirm((Session["Admin_MUser_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                    ViewState["ConfirmationPostBack_OrganizationUnit"] = true;
                }
                else
                {
                    grdOrganizationUnitInfo.DataSource = (Session["Admin_MUser_Mapping"] as DataSet).Tables[pconstDataSet_Table_User_OrganizationUnitMapping];
                    grdOrganizationUnitInfo.DataBind();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkOrganizationUnitInfo);
                }
            }
        }

        protected void chkCompanyUser_CheckedChanged(object sender, EventArgs e)
        {
            if (chkCompanyUser.Checked == true)
            {
                grdCompanyUserInfo.DataSource = (Session["Admin_MUser_Mapping_Original"] as DataSet).Tables[pconstDataSet_Table_User_CompanyMapping];
                grdCompanyUserInfo.DataBind();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCompanyUserInfo);
            }
            else
            {
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["Admin_MUser_Mapping_Original"] as DataSet).Tables[pconstDataSet_Table_User_CompanyMapping], pconst_grdCompanyUserInfo_Select) == true)
                {
                    BL_Common.Error_Message.ShowConfirm((Session["Admin_MUser_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                    ViewState["ConfirmationPostBack_Company"] = true;
                }
                else
                {
                    grdCompanyUserInfo.DataSource = (Session["Admin_MUser_Mapping"] as DataSet).Tables[pconstDataSet_Table_User_CompanyMapping];
                    grdCompanyUserInfo.DataBind();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkCompanyUser);
                }
            }
        }

        protected void chkDeactivate_CheckedChanged(object sender, EventArgs e)
        {
            if (chkDeactivate.Checked == true)
            {
                txtPassword.ReadOnly = true;
                txtConfirmPassword.ReadOnly = true;

                chkOrganizationUnitInfo.Enabled = false;
                chkCompanyUser.Enabled = false;
            }
            else
            {
                txtPassword.ReadOnly = false;
                txtConfirmPassword.ReadOnly = false;

                chkOrganizationUnitInfo.Enabled = true;
                chkCompanyUser.Enabled = true;
            }
        }

        protected void imgbtnCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCode_TextChanged(sender, e);
        }


        protected void txtCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MUser, txtCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCode.ID, out My_DataRow);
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

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MRole))
                {
                    if (varGridSearchComponent[2] == grdOrganizationUnitInfo.ClientID)
                    {
                        ViewState["SearchComponentButtonClicked"] = true;
                        GridItemEventArgs e1 = (GridItemEventArgs)Session["grdOURole_Row"];
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            txtOURole_TextChanged(((e1.Item as GridEditableItem)[pconst_grdOrganizationUnitInfo_RoleCode].Controls[0] as TextBox), e);
                        }
                        else
                        {
                            txtOURole_TextChanged(((e1.Item as GridEditableItem)[pconst_grdOrganizationUnitInfo_Role].Controls[0] as TextBox), e);
                        }
                    }
                    if (varGridSearchComponent[2] == grdCompanyUserInfo.ClientID)
                    {
                        ViewState["SearchComponentButtonClicked"] = true;
                        GridItemEventArgs e1 = (GridItemEventArgs)Session["grdCompanyRole_Row"];
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            txtCompanyRole_TextChanged(((e1.Item as GridEditableItem)[pconst_grdCompanyUserInfo_RoleCode].Controls[0] as TextBox), e);
                        }
                        else
                        {
                            txtCompanyRole_TextChanged(((e1.Item as GridEditableItem)[pconst_grdCompanyUserInfo_Role].Controls[0] as TextBox), e);
                        }
                    }
                    if (varGridSearchComponent[2] == grdPurchasingOrganizationUser.ClientID)
                    {
                        ViewState["SearchComponentButtonClicked"] = true;
                        GridItemEventArgs e1 = (GridItemEventArgs)Session["grdCompanyRole_Row"];
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            txtCompanyRole_PO_TextChanged(((e1.Item as GridEditableItem)[pconst_grdCompanyUserInfo_RoleCode].Controls[0] as TextBox), e);
                        }
                        else
                        {
                            txtCompanyRole_PO_TextChanged(((e1.Item as GridEditableItem)[pconst_grdCompanyUserInfo_Role].Controls[0] as TextBox), e);
                        }
                    }
                    if (varGridSearchComponent[2] == grdSalesOrganizationUser.ClientID)
                    {
                        ViewState["SearchComponentButtonClicked"] = true;
                        GridItemEventArgs e1 = (GridItemEventArgs)Session["grdCompanyRole_Row"];
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            txtCompanyRole_SO_TextChanged(((e1.Item as GridEditableItem)[pconst_grdCompanyUserInfo_RoleCode].Controls[0] as TextBox), e);
                        }
                        else
                        {
                            txtCompanyRole_SO_TextChanged(((e1.Item as GridEditableItem)[pconst_grdCompanyUserInfo_Role].Controls[0] as TextBox), e);
                        }
                    }
                }
            }
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

            switch (Convert.ToByte(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.GlobalKeyPress:
                    {
                        BL_Common.Form_Common_Method.Open_Global_Page(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForConfirmationMessage:
                    {
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_OrganizationUnit"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, chkOrganizationUnitInfo.ID.ToString(), false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                DataTable Sql_MyDataTable = ((DataTable)(Session["Admin_MUser_Mapping"] as DataSet).Tables[pconstDataSet_Table_User_OrganizationUnitMapping]);

                                for (int i = 0; i < Sql_MyDataTable.Rows.Count; i++)
                                {
                                    Sql_MyDataTable.Rows[i][pconst_grdOrganizationUnitInfo_Select] = false;
                                    Sql_MyDataTable.Rows[i][pconst_grdOrganizationUnitInfo_RoleCode.Trim('@')] = "";
                                    Sql_MyDataTable.Rows[i][pconst_grdOrganizationUnitInfo_Role.Trim('$')] = "";
                                    Sql_MyDataTable.Rows[i][pconst_grdOrganizationUnitInfo_RoleID.Trim('#')] = 0;
                                }
                                ViewState["SetReadOnlyColumn_OrganizationUnitUser"] = true;
                                grdOrganizationUnitInfo.Rebind();
                            }
                            else
                            {
                                chkOrganizationUnitInfo.Checked = true;
                            }
                            ViewState["ConfirmationPostBack_OrganizationUnit"] = false;
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Company"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, chkCompanyUser.ID.ToString(), false);

                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                DataTable Sql_MyDataTable = ((DataTable)(Session["Admin_MUser_Mapping"] as DataSet).Tables[pconstDataSet_Table_User_CompanyMapping]);

                                for (int i = 0; i < Sql_MyDataTable.Rows.Count; i++)
                                {
                                    Sql_MyDataTable.Rows[i][pconst_grdCompanyUserInfo_Select] = false;
                                    Sql_MyDataTable.Rows[i][pconst_grdCompanyUserInfo_RoleCode.Trim('@')] = "";
                                    Sql_MyDataTable.Rows[i][pconst_grdCompanyUserInfo_Role.Trim('$')] = "";
                                    Sql_MyDataTable.Rows[i][pconst_grdCompanyUserInfo_RoleID.Trim('#')] = 0;
                                }
                                ViewState["SetReadOnlyColumn_CompanyUser"] = true;
                                grdCompanyUserInfo.Rebind();
                            }
                            else
                            {
                                chkCompanyUser.Checked = true;
                            }
                            ViewState["ConfirmationPostBack_Company"] = false;
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Territory"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, chkTerritoryUser.ID.ToString(), false);

                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                DataTable Sql_MyDataTable = ((DataTable)(Session["Admin_MUser_Mapping"] as DataSet).Tables[pconstDataSet_Table_User_Territory]);

                                for (int i = 0; i < Sql_MyDataTable.Rows.Count; i++)
                                {
                                    Sql_MyDataTable.Rows[i][pconst_grdTerritoryInfo_Select] = false;
                                    //Sql_MyDataTable.Rows[i][pconst_grdTerritoryInfo_Code.Trim('@')] = "";
                                    //Sql_MyDataTable.Rows[i][pconst_grdTerritoryInfo_Territory.Trim('$')] = "";
                                    //Sql_MyDataTable.Rows[i][pconst_grdTerritoryInfo_TerritoryID.Trim('#')] = 0;

                                }
                                ViewState["SetReadOnlyColumn_Territory"] = true;
                                grdTerritory.Rebind();
                            }
                            else
                            {
                                chkTerritoryUser.Checked = true;
                            }
                            ViewState["ConfirmationPostBack_Territory"] = false;
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_CustomerArea"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, chkCustomerArea.ID.ToString(), false);

                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                DataTable Sql_MyDataTable = ((DataTable)(Session["SQL_MyDataSet_CustomerArea"] as DataSet).Tables[pconstDataSet_Table_User_CustomerArea]);

                                for (int i = 0; i < Sql_MyDataTable.Rows.Count; i++)
                                {
                                    Sql_MyDataTable.Rows[i][pconst_grdCustomerArea_Select] = false;
                                }
                                ViewState["SetReadOnlyColumn_CustomerArea"] = true;
                                grdCustomerArea.Enabled = false;
                                grdCustomerArea.Rebind();
                            }
                            else
                            {
                                chkCustomerArea.Checked = true;
                            }
                            ViewState["ConfirmationPostBack_CustomerArea"] = false;
                        }
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MUser);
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
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MUser:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(txtCode);
                                            varControlArrayList.Add(txtDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            if (txtCode.Text != "" && txtDescription.Text != "")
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
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MRole:
                                    {
                                        if (varSearchComponent_Grid[2] == grdOrganizationUnitInfo.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdOURole_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdOrganizationUnitInfo_RoleCode)
                                            {
                                                varControlArrayList.Add(grdOrganizationUnitInfo.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdOrganizationUnitInfo_RoleID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add(grdOrganizationUnitInfo.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdOrganizationUnitInfo_RoleCode].Controls[0] as TextBox);
                                                varControlArrayList.Add(grdOrganizationUnitInfo.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdOrganizationUnitInfo_Role].Controls[0] as TextBox);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                hdfSearchComponent.Value = "";
                                            }
                                            Session["grdOURole_Row"] = null;
                                        }
                                        if (varSearchComponent_Grid[2] == grdCompanyUserInfo.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdCompanyRole_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdCompanyUserInfo_RoleCode)
                                            {
                                                varControlArrayList.Add(grdCompanyUserInfo.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdCompanyUserInfo_RoleID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add(grdCompanyUserInfo.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdCompanyUserInfo_RoleCode].Controls[0] as TextBox);
                                                varControlArrayList.Add(grdCompanyUserInfo.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdCompanyUserInfo_Role].Controls[0] as TextBox);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                hdfSearchComponent.Value = "";
                                            }
                                            Session["grdCompanyRole_Row"] = null;
                                        }
                                        if (varSearchComponent_Grid[2] == grdPurchasingOrganizationUser.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdCompanyRole_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdCompanyUserInfo_RoleCode)
                                            {
                                                varControlArrayList.Add(grdPurchasingOrganizationUser.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdCompanyUserInfo_RoleID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add(grdPurchasingOrganizationUser.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdCompanyUserInfo_RoleCode].Controls[0] as TextBox);
                                                varControlArrayList.Add(grdPurchasingOrganizationUser.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdCompanyUserInfo_Role].Controls[0] as TextBox);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                hdfSearchComponent.Value = "";
                                            }
                                            Session["grdCompanyRole_Row"] = null;
                                        }
                                        if (varSearchComponent_Grid[2] == grdSalesOrganizationUser.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdCompanyRole_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdCompanyUserInfo_RoleCode)
                                            {
                                                varControlArrayList.Add(grdSalesOrganizationUser.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdCompanyUserInfo_RoleID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add(grdSalesOrganizationUser.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdCompanyUserInfo_RoleCode].Controls[0] as TextBox);
                                                varControlArrayList.Add(grdSalesOrganizationUser.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdCompanyUserInfo_Role].Controls[0] as TextBox);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                hdfSearchComponent.Value = "";
                                            }
                                            Session["grdCompanyRole_Row"] = null;
                                        }
                                    }
                                    break;
                            }
                            Session[BL_Common.Common.Const_Search_Component_Session] = null;
                            hdfSoftwareSubComponentID.Value = "";
                            hdfSearchComponent.Value = "";
                        }
                    }
                    break;
            }
        }
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        # region  // Customer teritory

        protected void grdTerritory_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["SetReadOnlyColumn_Territory"]) == true)
            {
                for (int i = 0; i < grdTerritory.Items.Count; i++)
                {
                    grdTerritory.Items[i].Edit = true;
                }
                grdTerritory.Rebind();
                ViewState["SetReadOnlyColumn_Territory"] = false;
            }
            SetSelectColumn();
        }

        protected void grdCustomerArea_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["SetReadOnlyColumn_CustomerArea"]) == true)
            {
                for (int i = 0; i < grdCustomerArea.Items.Count; i++)
                {
                    grdCustomerArea.Items[i].Edit = true;
                }
                grdCustomerArea.Rebind();
                ViewState["SetReadOnlyColumn_CustomerArea"] = false;
            }
            SetSelectColumn_Ca();
        }


        private void SetSelectColumn()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = Session["Admin_MUser_Mapping"] as DataSet;
            if (SQL_MyDataSet_Detail_Information != null)
            {
                for (int i = 0; i < grdTerritory.MasterTableView.Items.Count; i++)
                {
                    (grdTerritory.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_Territory].Rows[(grdTerritory.PageSize * grdTerritory.CurrentPageIndex) + i][pconst_grdOrganizationUnitInfo_Select]);
                }
            }
        }

        private void SetSelectColumn_Ca()
        {
            DataSet SQL_MyDataSet_CustomerArea_Information = new DataSet();
            SQL_MyDataSet_CustomerArea_Information = Session["SQL_MyDataSet_CustomerArea"] as DataSet;
            if (SQL_MyDataSet_CustomerArea_Information != null)
            {
                for (int i = 0; i < grdCustomerArea.MasterTableView.Items.Count; i++)
                {
                    (grdCustomerArea.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_CustomerArea_Information.Tables[pconstDataSet_Table_User_CustomerArea].Rows[(grdCustomerArea.PageSize * grdCustomerArea.CurrentPageIndex) + i][pconst_grdOrganizationUnitInfo_Select]);
                }
            }
        }

        protected void grdTerritory_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdTerritory.DataSource = (Session["Admin_MUser_Mapping"] as DataSet).Tables[pconstDataSet_Table_User_Territory];
            }
        }


        protected void grdCustomerArea_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdCustomerArea.DataSource = (Session["Admin_MUser_Mapping"] as DataSet).Tables[pconstDataSet_Table_User_CustomerArea];
            }
        }


        protected void grdTerritory_ItemDataBound(object sender, GridItemEventArgs e)
        {

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdTerritory, e, BL_Common.Common.Enum_SoftwareComponent.Administrator);
                BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdTerritory, e);

                //if (chkTerritoryUser.Checked == false)
                //{
                //    (item[pconst_grdTerritoryInfo_Select].Controls[0] as CheckBox).Enabled = false;
                //    (item[pconst_grdTerritoryInfo_Select].Controls[0] as CheckBox).Checked = false;
                //}
                //else
                //{
                //    (item[pconst_grdTerritoryInfo_Select].Controls[0] as CheckBox).Enabled = true;
                //}
            }

            if (e.Item is GridEditableItem)
            {
                //ViewState["RowIndex"] = grdTerritory.Items.Count;
            }
            //if (Session["Admin_MUser_Mapping"] != null)
            //{
            //    foreach (DataRow row in (Session["Admin_MUser_Mapping"] as DataSet).Tables[pconstDataSet_Table_User_Territory].Rows)
            //    {
            //        row[pconst_grdTerritoryInfo_Select] = true;
            //    }

            //}
        }




        protected void grdCustomerArea_ItemDataBound(object sender, GridItemEventArgs e)
        {

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdCustomerArea, e, BL_Common.Common.Enum_SoftwareComponent.Administrator);
                BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdCustomerArea, e);
            }
            if (e.Item is GridEditableItem)
            {
            }
        }

        #endregion
        //sudhir 
        protected void grdPurchasingOrganizationUser_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["SetReadOnlyColumn_PO"]) == true)
            {
                for (int i = 0; i < grdPurchasingOrganizationUser.Items.Count; i++)
                {
                    grdPurchasingOrganizationUser.Items[i].Edit = true;
                }
                grdPurchasingOrganizationUser.Rebind();
                ViewState["SetReadOnlyColumn_PO"] = false;
            }
            SetSelectColumn_PO();
        }
        private void SetSelectColumn_PO()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = Session["Admin_MUser_Mapping"] as DataSet;
            if (SQL_MyDataSet_Detail_Information != null)
            {
                for (int i = 0; i < grdPurchasingOrganizationUser.MasterTableView.Items.Count; i++)
                {
                    (grdPurchasingOrganizationUser.Items[i]["Select"].Controls[0] as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_PO].Rows[(grdPurchasingOrganizationUser.PageSize * grdPurchasingOrganizationUser.CurrentPageIndex) + i][pconst_grdOrganizationUnitInfo_Select]);
                }
            }
        }

        protected void grdPurchasingOrganizationUser_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdPurchasingOrganizationUser.DataSource = (Session["Admin_MUser_Mapping"] as DataSet).Tables[pconstDataSet_Table_User_PO];
            }
        }

        protected void grdPurchasingOrganizationUser_ItemDataBound(object sender, GridItemEventArgs e)
        {

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdPurchasingOrganizationUser, e, BL_Common.Common.Enum_SoftwareComponent.Administrator);
                BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdPurchasingOrganizationUser, e);
            }
        }

        //sudhir

        protected void grdSalesOrganizationUser_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["SetReadOnlyColumn_SO"]) == true)
            {
                for (int i = 0; i < grdSalesOrganizationUser.Items.Count; i++)
                {
                    grdSalesOrganizationUser.Items[i].Edit = true;
                }
                grdSalesOrganizationUser.Rebind();
                ViewState["SetReadOnlyColumn_SO"] = false;
            }
            SetSelectColumn_SO();
        }
        private void SetSelectColumn_SO()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = Session["Admin_MUser_Mapping"] as DataSet;
            if (SQL_MyDataSet_Detail_Information != null)
            {
                for (int i = 0; i < grdSalesOrganizationUser.MasterTableView.Items.Count; i++)
                {
                    (grdSalesOrganizationUser.Items[i]["Select"].Controls[0] as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_SO].Rows[(grdSalesOrganizationUser.PageSize * grdSalesOrganizationUser.CurrentPageIndex) + i][pconst_grdOrganizationUnitInfo_Select]);
                }
            }
        }

        protected void grdSalesOrganizationUser_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdSalesOrganizationUser.DataSource = (Session["Admin_MUser_Mapping"] as DataSet).Tables[pconstDataSet_Table_User_SO];
            }
        }

        protected void grdSalesOrganizationUser_ItemDataBound(object sender, GridItemEventArgs e)
        {

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdSalesOrganizationUser, e, BL_Common.Common.Enum_SoftwareComponent.Administrator);
                BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdSalesOrganizationUser, e);
            }
        }

        //sudhir 
        protected void grdSalesOrganizationUser_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdCompanyRole_Row"] = e;
                //Multilanguage
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdCompanyUserInfo_RoleCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdCompanyUserInfo_RoleCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtCompanyRole_SO_TextChanged);

                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MRole, ((e.Item as GridEditableItem)[pconst_grdCompanyUserInfo_RoleCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdCompanyUserInfo_RoleCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdSalesOrganizationUser.ID);
                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdCompanyUserInfo_Role].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdCompanyUserInfo_Role].Controls[0] as TextBox).TextChanged += new EventHandler(txtCompanyRole_SO_TextChanged);

                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MRole, ((e.Item as GridEditableItem)[pconst_grdCompanyUserInfo_Role].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdCompanyUserInfo_Role.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdSalesOrganizationUser.ID);
                }
            }
        }

        protected void grdPurchasingOrganizationUser_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdCompanyRole_Row"] = e;
                //Multilanguage
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdCompanyUserInfo_RoleCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdCompanyUserInfo_RoleCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtCompanyRole_PO_TextChanged);

                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MRole, ((e.Item as GridEditableItem)[pconst_grdCompanyUserInfo_RoleCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdCompanyUserInfo_RoleCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdPurchasingOrganizationUser.ID);
                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdCompanyUserInfo_Role].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdCompanyUserInfo_Role].Controls[0] as TextBox).TextChanged += new EventHandler(txtCompanyRole_PO_TextChanged);

                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MRole, ((e.Item as GridEditableItem)[pconst_grdCompanyUserInfo_Role].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdCompanyUserInfo_Role.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdPurchasingOrganizationUser.ID);
                }
            }
        }

        protected void txtCompanyRole_PO_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MRole, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdCompanyUserInfo_RoleCode.ToString()), out My_DataRow, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MRole), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, "", (sender as TextBox).Text, BL_Common.Common.Enum_Auto_admin_userroletype.Purchasing_Organization_User, true);

            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
            (grdPurchasingOrganizationUser.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdCompanyUserInfo_RoleID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (grdPurchasingOrganizationUser.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdCompanyUserInfo_RoleCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (grdPurchasingOrganizationUser.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdCompanyUserInfo_Role].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            ViewState["SearchComponentButtonClicked"] = false;
        }
        protected void txtCompanyRole_SO_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MRole, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdCompanyUserInfo_RoleCode.ToString()), out My_DataRow, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MRole), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, "", (sender as TextBox).Text, BL_Common.Common.Enum_Auto_admin_userroletype.Sales_Organization_User, true);

            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
            (grdSalesOrganizationUser.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdCompanyUserInfo_RoleID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (grdSalesOrganizationUser.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdCompanyUserInfo_RoleCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (grdSalesOrganizationUser.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdCompanyUserInfo_Role].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            ViewState["SearchComponentButtonClicked"] = false;
        }

        protected void lnkbtnMap_Cities_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            ViewState["RowIndex"] = item.ItemIndex.ToString();
            int varUserID, varTerritoryID;
            string varTerritory, varTerritoryCode;
            varUserID = Convert.ToInt32(ViewState["UserID"]);
            varTerritory = (item[pconst_grdTerritoryInfo_Territory].Controls[0] as TextBox).Text;
            varTerritoryCode = (item[pconst_grdTerritoryInfo_Code].Controls[0] as TextBox).Text;
            varTerritoryID = Convert.ToInt32((item[pconst_grdTerritoryInfo_TerritoryID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdTerritoryInfo_TerritoryID].Controls[0] as RadNumericTextBox).Text);
            string varRowIndex = ViewState["RowIndex"].ToString();

            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_CityMap_Window(" + Convert.ToInt32(varRowIndex) + "," + varTerritoryID + "," + varUserID + ",'" + Server.UrlEncode(varTerritory).Replace("'", "\\'") + "','" + Server.UrlEncode(varTerritoryCode).Replace("'", "\\'") + "')", true);
        }

        protected void chkTerritoryUser_CheckedChanged(object sender, EventArgs e)
        {
            if (chkTerritoryUser.Checked == true)
            {
                grdTerritory.DataSource = (Session["Admin_MUser_Mapping_Original"] as DataSet).Tables[pconstDataSet_Table_User_Territory];
                grdTerritory.DataBind();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdTerritory);
            }
            else
            {
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["Admin_MUser_Mapping_Original"] as DataSet).Tables[pconstDataSet_Table_User_Territory], pconst_grdTerritoryInfo_Select) == true)
                {
                    BL_Common.Error_Message.ShowConfirm((Session["Admin_MUser_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                    ViewState["ConfirmationPostBack_Territory"] = true;
                }
                else
                {
                    grdTerritory.DataSource = (Session["Admin_MUser_Mapping"] as DataSet).Tables[pconstDataSet_Table_User_Territory];
                    grdTerritory.Rebind();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkTerritoryUser);
                }
            }
        }



        protected void chkCustomerArea_CheckedChanged(object sender, EventArgs e)
        {
            if (chkCustomerArea.Checked == true)
            {
                CustomerArea(true);
            }
            else
            {
                CustomerArea(false);
            }

        }



        protected void cmbState_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            cmbCity.SelectedValue = "0";
            cmbCity.Text = "";
            cmbCity.Items.Clear();
            cmbStation.Items.Clear();
            if (cmbState.SelectedValue != "0")
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCity, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerArea, BL_Common.Common.Enum_ComboListType.Clt_Boundid, cmbState.SelectedValue, 1);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCity);
            }
            else
            {
                cmbState.SelectedValue = "0";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbState);
            }
            ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
        }

        protected void cmbCity_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            cmbStation.SelectedValue = "0";
            cmbStation.Text = "";
            cmbStation.Items.Clear();
            if (cmbCity.SelectedValue != "0")
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStation, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerArea, BL_Common.Common.Enum_ComboListType.Clt_Boundid, cmbCity.SelectedValue == "" ? "0" : cmbCity.SelectedValue, 2);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStation);
            }
            else
            {
                cmbCity.SelectedValue = "0";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCity);
            }
            ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
        }

        protected void btnGetDetails_Click(object sender, EventArgs e)
        {
            if (Convert.ToInt32(ViewState["UserID"]) != 0)
            {
                Customer_Area_Find(true, 1);
            }
            else
            {
                Customer_Area_Find(true, 0);
            }
        }

        private void Customer_Area_Find(bool varGetDetail, int varSitutionID)
        {
            if (varGetDetail == true && cmbState.SelectedValue == "0")
            {
                ajxmngr.Alert("Please Select State");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbState);
                return;
            }
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataSet SQL_MyDataSet_CustomerArea_Information = new DataSet();
            objWS_Admin = new WS_DentaSoft.WS_Admin();

            if (cmbState.SelectedValue == "0")
            {
                cmbCity.SelectedValue = "0";
            }
            //if (cmbState.SelectedValue != "0")
            //{
            SQL_MyDataSet_CustomerArea_Information = objWS_Admin.Admin_MUser_CustomerArea_Search_Detail_Information(objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(ViewState["UserID"]), Convert.ToInt32(cmbState.SelectedValue == "0" ? "0" : cmbState.SelectedValue), Convert.ToInt32(cmbCity.SelectedValue == "0" || cmbCity.SelectedValue == "" ? "0" : cmbCity.SelectedValue),
                Convert.ToInt32(cmbStation.SelectedValue == "" ? "0" : cmbStation.SelectedValue), varSitutionID);

            if (SQL_MyDataSet_CustomerArea_Information != null)
            {
                Session["SQL_MyDataSet_CustomerArea"] = SQL_MyDataSet_CustomerArea_Information;
                grdCustomerArea.DataSource = Session["SQL_MyDataSet_CustomerArea"];
                grdCustomerArea.VirtualItemCount = (Session["SQL_MyDataSet_CustomerArea"] as DataSet).Tables[0].Rows.Count;
                Session["User_CustomerArea"] = SQL_MyDataSet_CustomerArea_Information;
                grdCustomerArea.DataBind();

                ViewState["SetReadOnlyColumn_CustomerArea"] = true;
            }
            //}
            //else 
            //{
            //    ajxmngr.Alert("Please Select State");
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbState);
            //}
        }
        private void CustomerArea(bool varCuatomerAreChange)
        {
            if (chkCustomerArea.Checked == true)
            {
                grdCustomerArea.Enabled = true;
                grdCustomerArea.DataSource = (Session["SQL_MyDataSet_CustomerArea"] as DataSet).Tables[pconstDataSet_Table_User_CustomerArea];
                grdCustomerArea.DataBind();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCustomerArea);
                cmbCity.Enabled = true;
                cmbState.Enabled = true;
                cmbStation.Enabled = true;
                btnGetDetails.Enabled = true;
            }
            else
            {
                DataTable Sql_MyDataTable = ((DataTable)(Session["SQL_MyDataSet_CustomerArea"] as DataSet).Tables[pconstDataSet_Table_User_CustomerArea]);

                for (int i = 0; i < Sql_MyDataTable.Rows.Count; i++)
                {
                    Sql_MyDataTable.Rows[i][pconst_grdCustomerArea_Select] = false;
                }
                ViewState["SetReadOnlyColumn_CustomerArea"] = true;
                grdCustomerArea.DataSource = (Session["SQL_MyDataSet_CustomerArea"] as DataSet);
                grdCustomerArea.Enabled = false;
                grdCustomerArea.DataBind();
                cmbCity.Enabled = false;
                cmbState.Enabled = false;
                cmbStation.Enabled = false;
                btnGetDetails.Enabled = false;
            }
        }

        protected void txtEmailID_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (BL_Common.Form_Common_Method.Email_Validation_API(txtEmailID.Text.Trim(), objLogin_Information.MailBoxLayerApiKey) == false)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmailID);
                ajxmngr.Alert("Please Enter Valid Email ID : " + txtEmailID.Text);
                txtEmailID.Text = "";
                return;
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkIsGroupUser);
            }

        }

        protected void lnkUserLoginstatus_Click(object sender, EventArgs e)
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = new BL_Common.Form_Common_Method().Get_LoginUserStatus(Convert.ToInt32(ViewState["UserID"]));
                grdLoginUserStatus.DataSource = SQL_MyDataSet_Detail_Information.Tables[0];
                grdLoginUserStatus.DataBind();
                tltpLoginUserStatus.Visible = true;
                tltpLoginUserStatus.Show();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }

        }

        protected void lnkMappOffice_Click(object sender, EventArgs e)
        {

        }

        protected BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SendNewUserCreationMailToUser_Customer
        (
           string UserCode,
           string Password,
           string DisplayName
        )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            //for (int i = 0; i < MyDataSet_PortalInformation_Detail.Tables[0].Rows.Count; i++)
            {
                //if ((Convert.ToInt32(MyDataSet_PortalInformation_Detail.Tables[0].Rows[i]["CustomerPortalID"]) == 0) && (Convert.ToBoolean((ViewState["PP_MCustomer_PortalInformation_Detail_DataSet"] as DataSet).Tables[0].Rows[i]["Delete"]) == false))
                {

                    string ToEmailID = txtEmailID.Text.Trim();

                    string varBody = "";

                    string varPortalURL = "", varRegards = "", varWelcomeMsg = "", varCSRNo = "";
                    varRegards = "<tr><td> Illusion Dental </td></tr></table>";

                    varWelcomeMsg = "<tr><td style='font-weight:bold;'>WELCOME to Illusion Dental App Program.</td></tr>";
                    if (objLogin_Information.LoginCompany == "Laxmi Dental Exports Pvt. Ltd.")
                    {
                        varPortalURL = "<tr><td> 1. Download the Illusion App from App store/Play store.</a></td></tr>";
                        varCSRNo = "8087465527/7506864671";
                    }
                    else if (objLogin_Information.LoginCompany == "Laxmi Dental Lab USA Inc")
                    {
                        varPortalURL = "<tr><td> 1. Download the Illusion App from App store/Play store.</a></td></tr>";
                        varCSRNo = "8087465527/7506864671";
                    }
                    else if (objLogin_Information.LoginCompany == "Illusion")
                    {
                        varPortalURL = "<tr><td> 1. Download the Illusion App from App store/Play store.</a></td></tr>";
                    }
                    else if (objLogin_Information.LoginCompany == "Solitaire Smile Dental Studio LLC")
                    {
                        varPortalURL = "<tr><td> 1. Download the Illusion App from App store/Play store.</a></td></tr>";
                        varCSRNo = "8087465527/7506864671";
                    }
                    else
                    {
                        varPortalURL = "<tr><td> 1. Download the Illusion Dental App from your app store/Play store.</a></td></tr>";
                        varCSRNo = "8087465527/7506864671";
                    }

                    varBody = "<table><tr><td>Dear " + DisplayName + ", </td></tr>" +
                      "<tr><td><br/></td></tr>                 " +
                      //"<tr><td style='font-weight:bold;'>WELCOME to Laxmi Dental Online Program.</td></tr>" +
                      varWelcomeMsg +
                      "<tr><td>Tracking your or to access your account just got easier!</td></tr>" +
                      "<tr><td><br/></td></tr>                 " +
                      "<tr><td style='font-weight:bold;'>Below is the info for getting started with the new Illusion App:</td></tr>                 " +
                      //"<tr><td> <a href='http://customerportal.laxmidental.com' 'target=_blank' >1. Click at: customerportal.laxmidental.com</a></td></tr>" +
                      varPortalURL +

                      "<tr><td>2. Enter User Id: " + UserCode + " and Password: " + Password + "  and click on Login</td></tr>                 " +
                      "<tr><td>3. Once you get the access, please change the password. You are now ready to start.</td></tr>                 " +

                      "<tr><td><br/></td></tr>                 " +
                        "<tr><td>If you have any other questions, please call customer service: " + varCSRNo + "</td></tr>                 " +
                          "<tr><td>We look forward to working for you.</td></tr>                 " +
                          "<tr><td><br/></td></tr>                 " +
                            "<tr><td>Sincerely,</td></tr>                 " +
                             //"<tr><td>Laxmi Dental</td></tr></table>";
                             varRegards;





                    BL_Common.EmailTransactionDTO objEmailTransactionDTO = new BL_Common.EmailTransactionDTO();
                    objEmailTransactionDTO.EmailAttachmentsID = Guid.Empty;
                    objEmailTransactionDTO.EmailFrom = objLogin_Information.LaxmiDentalEmailID;
                    objEmailTransactionDTO.EmailFromName = objLogin_Information.LoginCompany;
                    objEmailTransactionDTO.EmailCC = ToEmailID;
                    objEmailTransactionDTO.EmailBcc = "";
                    //objEmailTransactionDTO.EmailTo = ToEmailID;
                    objEmailTransactionDTO.Subject = "Customer Portal Login created.";
                    objEmailTransactionDTO.MessageText = varBody;
                    objEmailTransactionDTO.ScheduledOn = objLogin_Information.ServerDate;
                    objEmailTransactionDTO.CreatedBy = objLogin_Information.LoginUser;
                    objEmailTransactionDTO.Status = 0;//0:Not Sent; 1: Sent
                    objEmailTransactionDTO.EmailTypeID = 6; // Portal Login Mail
                    objEmailTransactionDTO.SituationCode = 3061; // customer portal info
                    objEmailTransactionDTO.OrganisationUnitID = objLogin_Information.LoginOrganizationUnitID;
                    objEmailTransactionDTO.SituationDescription = "Portal Login";
                    objEmailTransactionDTO.TransactionNumber = DisplayName;//txtCustomerCode.Text.Trim();
                    objEmailTransactionDTO.CustomerID = 0;//Convert.ToInt32(hdfCustomerID.Value);
                    objEmailTransactionDTO.BranchID = 0;
                    objEmailTransactionDTO.JobEntryNo = Convert.ToString("");
                    objEmailTransactionDTO.DoctorID = Convert.ToInt32(0);

                    BL_Common.Form_Common_Method.Save_EmailTransaction(objEmailTransactionDTO, null);
                }
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;

        }
    }
}
