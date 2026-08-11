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
using System.IO;

namespace DentaSoft.Admin
{
    public partial class pg_Admin_MOrganizationUnit : System.Web.UI.Page
    {
        //*** Replace Admin_MOrganizationUnit With the your table name
        //*** Replace WS_Admin With Your Module Name 
        //*** Add Form related Message In Table.

        #region Varibles_Declaration

        //*** Changes required if module is different
        WS_DentaSoft.WS_Admin objWS_Admin;
        int pvarDataSet_RowCounter;
        const byte pconstDataSet_Table_Admin_MOrganizationUnit = 0;
        string FolderPath = string.Empty;
        byte[] LogoImage;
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
                rqfvCode.ErrorMessage = (Session["Admin_MOrganizationUnit_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvDescription.ErrorMessage = (Session["Admin_MOrganizationUnit_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvCalendar.ErrorMessage = (Session["Admin_MOrganizationUnit_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvRegionalLanguageID.ErrorMessage = (Session["Admin_MOrganizationUnit_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvOrganizationunittype.ErrorMessage = (Session["Admin_MOrganizationUnit_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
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
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["Admin_MOrganizationUnit_DataSet"] == null ? null : (Session["Admin_MOrganizationUnit_DataSet"] as DataSet).Tables[pconstDataSet_Table_Admin_MOrganizationUnit]), Convert.ToInt32(ViewState["DataSet_RowCounter"]), pnlNavigationButton);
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
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["Admin_MOrganizationUnit_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["Admin_MOrganizationUnit_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToBoolean(ViewState["ScreenInEditMode"]), false, pnlOperationButton, true);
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
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                ViewState["OrganizationUnitID"] = (Session["Admin_MOrganizationUnit_DataSet"] as DataSet).Tables[pconstDataSet_Table_Admin_MOrganizationUnit].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"];
                if (objLogin_Information.LoginRoleTypeID != (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Organization_User)
                {
                    hdfCompanyID.Value = (Session["Admin_MOrganizationUnit_DataSet"] as DataSet).Tables[pconstDataSet_Table_Admin_MOrganizationUnit].Rows[pvarDataSet_RowCounter]["CompanyID"].ToString();
                    txtCompanyCode.Text = (Session["Admin_MOrganizationUnit_DataSet"] as DataSet).Tables[pconstDataSet_Table_Admin_MOrganizationUnit].Rows[pvarDataSet_RowCounter]["CompanyCode"].ToString();
                    txtCompanyDescription.Text = (Session["Admin_MOrganizationUnit_DataSet"] as DataSet).Tables[pconstDataSet_Table_Admin_MOrganizationUnit].Rows[pvarDataSet_RowCounter]["Company"].ToString();
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCalendar, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompanyFinancialYear, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToByte(objLogin_Information.LoginRoleTypeID), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), true);
                }
                txtCode.Text = (Session["Admin_MOrganizationUnit_DataSet"] as DataSet).Tables[pconstDataSet_Table_Admin_MOrganizationUnit].Rows[pvarDataSet_RowCounter]["Code"].ToString();
                txtDescription.Text = (Session["Admin_MOrganizationUnit_DataSet"] as DataSet).Tables[pconstDataSet_Table_Admin_MOrganizationUnit].Rows[pvarDataSet_RowCounter]["Description"].ToString();
                cmbRegionalLanguageID.SelectedValue = (Session["Admin_MOrganizationUnit_DataSet"] as DataSet).Tables[pconstDataSet_Table_Admin_MOrganizationUnit].Rows[pvarDataSet_RowCounter]["RegionalLanguageID"].ToString();
                cmbCalendar.SelectedValue = (Session["Admin_MOrganizationUnit_DataSet"] as DataSet).Tables[pconstDataSet_Table_Admin_MOrganizationUnit].Rows[pvarDataSet_RowCounter]["CalendarID"].ToString();
                txtCalendar.Text = (Session["Admin_MOrganizationUnit_DataSet"] as DataSet).Tables[pconstDataSet_Table_Admin_MOrganizationUnit].Rows[pvarDataSet_RowCounter]["Calendar"].ToString();
                cmbOrganizationunittype.SelectedValue = (Session["Admin_MOrganizationUnit_DataSet"] as DataSet).Tables[pconstDataSet_Table_Admin_MOrganizationUnit].Rows[pvarDataSet_RowCounter]["OrganizationUnitTypeID"].ToString();
                txtLegacyCode.Text = (Session["Admin_MOrganizationUnit_DataSet"] as DataSet).Tables[pconstDataSet_Table_Admin_MOrganizationUnit].Rows[pvarDataSet_RowCounter]["LegacyCode"].ToString();
                txtOrganizationUnit_GroupName.Text = (Session["Admin_MOrganizationUnit_DataSet"] as DataSet).Tables[pconstDataSet_Table_Admin_MOrganizationUnit].Rows[pvarDataSet_RowCounter]["OrganizationUnit_GroupName"].ToString();
                txtGSTName.Text= (Session["Admin_MOrganizationUnit_DataSet"] as DataSet).Tables[pconstDataSet_Table_Admin_MOrganizationUnit].Rows[pvarDataSet_RowCounter]["GSTName"].ToString();
                txtShortCode.Text = (Session["Admin_MOrganizationUnit_DataSet"] as DataSet).Tables[pconstDataSet_Table_Admin_MOrganizationUnit].Rows[pvarDataSet_RowCounter]["ShortCode"].ToString();
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbWorkState, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerArea, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 0, 6);
                cmbWorkState.SelectedValue= (Session["Admin_MOrganizationUnit_DataSet"] as DataSet).Tables[pconstDataSet_Table_Admin_MOrganizationUnit].Rows[pvarDataSet_RowCounter]["StateID"].ToString();
                chkIsDeactivate.Checked = Convert.ToBoolean((Session["Admin_MOrganizationUnit_DataSet"] as DataSet).Tables[pconstDataSet_Table_Admin_MOrganizationUnit].Rows[pvarDataSet_RowCounter]["IsDeactivate"].ToString());

                //VivEk
                // Session["ScanImage"] = (Session["Admin_MOrganizationUnit_DataSet"] as DataSet).Tables[pconstDataSet_Table_Admin_MOrganizationUnit].Rows[pvarDataSet_RowCounter]["Logo"] as byte[];
                Session["ScanImage"] = null;

                LogoImage = GetOU_LogoImage();
                if(LogoImage ==null)
                {
                    rbimgCompanyLogo.DataValue = null;
                    rbimgCompanyLogo.DataBind();
                    rbimgCompanyLogo.Visible = false;
                }
                else
                {
                    rbimgCompanyLogo.Visible = true;
                    rbimgCompanyLogo.DataValue = LogoImage;
                    rbimgCompanyLogo.DataBind();
                }
               
                //if ((Session["Admin_MOrganizationUnit_DataSet"] as DataSet).Tables[pconstDataSet_Table_Admin_MOrganizationUnit].Rows[pvarDataSet_RowCounter]["Logo"] as byte[] == null)
                //{
                //    rbimgCompanyLogo.DataValue = null;
                //    rbimgCompanyLogo.DataBind();
                //    rbimgCompanyLogo.Visible = false;
                //}
                //else
                //{
                //    rbimgCompanyLogo.Visible = true;
                //    rbimgCompanyLogo.DataValue = (Session["Admin_MOrganizationUnit_DataSet"] as DataSet).Tables[pconstDataSet_Table_Admin_MOrganizationUnit].Rows[pvarDataSet_RowCounter]["Logo"] as byte[];
                //    rbimgCompanyLogo.DataBind();
                //}
                if (LogoImage != null)
                {
                    chkRemoveLogo.Enabled = true;
                }
                else
                {
                    chkRemoveLogo.Checked = false;
                    chkRemoveLogo.Enabled = false;
                }
                //if (Convert.ToBoolean((Session["Admin_MOrganizationUnit_DataSet"] as DataSet).Tables[pconstDataSet_Table_Admin_MOrganizationUnit].Rows[pvarDataSet_RowCounter]["CalendarID"]) == true)
                //{
                //    chkMntainindependentstandardcost.Checked = true;
                //}
                //else
                //{
                //    chkMntainindependentstandardcost.Checked = false;
                //}

                cmbCalendar.Enabled = false;

                imgbtnOrganizationUnit.Enabled = false;
                chkMntainindependentstandardcost.Enabled = false;
                cmbRegionalLanguageID.Enabled = false;
                cmbWorkState.Enabled = false;
                ActiveReletedButtons();
                Fill_Combo();

                //*** Address Contact Grid
                Set_Grid_Value_From_DataSet_For_ClassInformation();

                BL_Common.Common_Admin_ClassDetailInformation.Deselect_For_Repeated_Infosubtype(cmbAddress);

                Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit)] = null;
                //*** Address Contact Grid

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                //*** Screen wise changes

                lblCreatedBy.Text = (Session["Admin_MOrganizationUnit_DataSet"] as DataSet).Tables[pconstDataSet_Table_Admin_MOrganizationUnit].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = (Session["Admin_MOrganizationUnit_DataSet"] as DataSet).Tables[pconstDataSet_Table_Admin_MOrganizationUnit].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = (Session["Admin_MOrganizationUnit_DataSet"] as DataSet).Tables[pconstDataSet_Table_Admin_MOrganizationUnit].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModificationDate.Text = (Session["Admin_MOrganizationUnit_DataSet"] as DataSet).Tables[pconstDataSet_Table_Admin_MOrganizationUnit].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();

                txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord.Text = (Session["Admin_MOrganizationUnit_DataSet"] as DataSet).Tables[pconstDataSet_Table_Admin_MOrganizationUnit].Rows.Count.ToString();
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
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                Sql_MyDataSet = (DataSet)Session["Admin_MOrganizationUnit_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_Admin_MOrganizationUnit].Rows[pvarDataSet_RowCounter]["Code"] = txtCode.Text.Trim();
                }
                if (objLogin_Information.LoginRoleTypeID == (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Organization_User)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_Admin_MOrganizationUnit].Rows[pvarDataSet_RowCounter]["CompanyID"] = Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value);
                    Sql_MyDataSet.Tables[pconstDataSet_Table_Admin_MOrganizationUnit].Rows[pvarDataSet_RowCounter]["CompanyCode"] = txtCompanyCode.Text.Trim();
                    Sql_MyDataSet.Tables[pconstDataSet_Table_Admin_MOrganizationUnit].Rows[pvarDataSet_RowCounter]["Company"] = txtCompanyDescription.Text.Trim();
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_Admin_MOrganizationUnit].Rows[pvarDataSet_RowCounter]["Description"] = txtDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_Admin_MOrganizationUnit].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"] = ViewState["OrganizationUnitID"];
                Sql_MyDataSet.Tables[pconstDataSet_Table_Admin_MOrganizationUnit].Rows[pvarDataSet_RowCounter]["Code"] = txtCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Admin_MOrganizationUnit].Rows[pvarDataSet_RowCounter]["Description"] = txtDescription.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Admin_MOrganizationUnit].Rows[pvarDataSet_RowCounter]["RegionalLanguageID"] = cmbRegionalLanguageID.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Admin_MOrganizationUnit].Rows[pvarDataSet_RowCounter]["CalendarID"] = cmbCalendar.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Admin_MOrganizationUnit].Rows[pvarDataSet_RowCounter]["OrganizationUnitTypeID"] = cmbOrganizationunittype.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Admin_MOrganizationUnit].Rows[pvarDataSet_RowCounter]["LegacyCode"] = txtLegacyCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Admin_MOrganizationUnit].Rows[pvarDataSet_RowCounter]["OrganizationUnit_GroupName"] = txtOrganizationUnit_GroupName.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Admin_MOrganizationUnit].Rows[pvarDataSet_RowCounter]["GSTName"] = txtGSTName.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Admin_MOrganizationUnit].Rows[pvarDataSet_RowCounter]["ShortCode"] = txtShortCode.Text;
                // Sql_MyDataSet.Tables[pconstDataSet_Table_Admin_MOrganizationUnit].Rows[pvarDataSet_RowCounter]["Logo"] = Session["ScanImage"] as byte[];//VivEk
                Sql_MyDataSet.Tables[pconstDataSet_Table_Admin_MOrganizationUnit].Rows[pvarDataSet_RowCounter]["Logo"] = null;
                //Sql_MyDataSet.Tables[pconstDataSet_Table_Admin_MOrganizationUnit].Rows[pvarDataSet_RowCounter]["MaintainIndependentStandardCost"] = chkMntainindependentstandardcost.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Admin_MOrganizationUnit].Rows[pvarDataSet_RowCounter]["IsDeactivate"] = chkIsDeactivate.Checked;
                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                Session["Admin_MOrganizationUnit_DataSet"] = Sql_MyDataSet;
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

        #region Delete_From_DataSet

        protected bool Delete_From_DataSet(DataSet Sql_MyDataSet)
        {
            bool varReturnVal = true;
            try
            {
                Sql_MyDataSet.Tables[pconstDataSet_Table_Admin_MOrganizationUnit].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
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

            try
            {
                //*** Screen wise changes
                txtCode.Text = "";
                txtDescription.Text = "";

                if (objLogin_Information.LoginRoleTypeID == (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Organization_User)
                {
                    hdfCompanyID.Value = "";
                    txtCompanyCode.Text = "";
                    txtCompanyDescription.Text = "";
                    cmbCalendar.Items.Clear();
                }

                cmbRegionalLanguageID.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbWorkState.SelectedValue= BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbCalendar.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbCalendar.Enabled = true;
                txtCalendar.Text = "";
                //chkMntainindependentstandardcost.Checked = false;

                txtLegacyCode.Text = "";
                txtOrganizationUnit_GroupName.Text = "";
                txtGSTName.Text = "";
                txtShortCode.Text = "";

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                Session["Admin_MOrganizationUnit_DataSet"] = null;
                Session["Admin_MOrganizationUnit_DataAdapter"] = null;

                chkMntainindependentstandardcost.Enabled = true;
                imgbtnOrganizationUnit.Enabled = true;
                cmbRegionalLanguageID.Enabled = true;
                cmbWorkState.Enabled = true;
                Fill_Combo();
                //*** Address Contact Grid
                Set_Grid_Value_From_DataSet_For_ClassInformation();
                Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit)] = null;
                //*** Address Contact Grid

                //*** Screen wise changes

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";

                lblRecord.Text = "";
                txtRecord.Text = "";

                chkIsDeactivate.Checked = false;
                chkIsDeactivate.Enabled = false;

                Session["ScanImage"] = null;
                //rbimgCompanyLogo.ImageUrl = DBNull.Value.ToString();
                //rbimgCompanyLogo.DataValue = Session["ScanImage"] as byte[];
                //rbimgCompanyLogo.DataBind();
                //rbimgCompanyLogo.Visible = false;

                LogoImage = null;
                rbimgCompanyLogo.ImageUrl = DBNull.Value.ToString();
                rbimgCompanyLogo.DataValue = LogoImage;
                rbimgCompanyLogo.DataBind();
                rbimgCompanyLogo.Visible = false;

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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                throw ex;
            }
        }

        #endregion

        #region Fill_Combo

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

           
            if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true)
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbAddress, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.LoginLanguageID, Convert.ToInt32(ViewState["OrganizationUnitID"]), 0, false, true, false, true);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbContact, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_Auto_admin_infotype.Contact, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.LoginLanguageID, Convert.ToInt32(ViewState["OrganizationUnitID"]), 0, false, true, false, true);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbTax, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_Auto_admin_infotype.Tax, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.LoginLanguageID, Convert.ToInt32(ViewState["OrganizationUnitID"]), 0, false, true, false, true);
                //  BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDocument, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_Auto_admin_infotype.Document, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.LoginLanguageID, Convert.ToInt32(ViewState["OrganizationUnitID"]), 0, false, true, false, true);
            }
            else
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbAddress, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.LoginLanguageID, 0, 0, false, false, false, true);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbContact, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_Auto_admin_infotype.Contact, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.LoginLanguageID, 0, 0, false, false, false, true);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbTax, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_Auto_admin_infotype.Tax, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.LoginLanguageID, 0, 0, false, false, false, true);
                // BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDocument, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_Auto_admin_infotype.Document, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.LoginLanguageID, 0, 0, false, false, false, true);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbRegionalLanguageID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Language, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbOrganizationunittype, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Admin_OrganizationUnitType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);

            }
        }

        #endregion

        #region Set_Component_Search_Attribute

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtCompanyCode, txtCompanyCode.ID, imgbtnCompanyCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtCode, txtCode.ID, imgbtnOrganizationUnit.ID, "", 0, "");
            BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, hlnkHelp);
        }
        #endregion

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
                    SQL_MyScreenInitialInformation_DataSet = objWS_Admin.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["Admin_MOrganizationUnit_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    ViewState["OrganizationUnitID"] = 0;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["Search_From_TextChange"] = false;

                    if (objLogin_Information.LoginRoleTypeID != (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Organization_User)
                    {
                        txtCompanyCode.ReadOnly = true;
                        txtCompanyCode.Text = objLogin_Information.LoginCompanyCode;
                        txtCompanyDescription.Text = objLogin_Information.LoginCompany;
                        hdfCompanyID.Value = objLogin_Information.LoginCompanyID.ToString();
                        imgbtnCompanyCode.Visible = false;
                        imgbtnCompanyCode.Enabled = false;
                        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCalendar, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompanyFinancialYear, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToByte(objLogin_Information.LoginRoleTypeID), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), true);
                    }
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbWorkState, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerArea, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 0, 6);
                    Fill_Combo();
                    Set_Validator_Error_Message();
                    ActiveReletedButtons();
                    Set_Operation_Button();
                    Set_Atribute_For_Search_Component_And_Link_Window();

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
                        //grdDocumentInformation.Columns[pconst_grd_ColIndex_Description1].Visible = false;

                        if (objLogin_Information.MultiLanguageSupported == false)
                        {
                            grdAddressInformation.Columns[pconst_grd_ColIndex_Code].Visible = false;
                            grdContactInformation.Columns[pconst_grd_ColIndex_Code].Visible = false;
                            grdTaxInformation.Columns[pconst_grd_ColIndex_Code].Visible = false;
                            //grdDocumentInformation.Columns[pconst_grd_ColIndex_Code].Visible = false;

                            grdAddressInformation.Columns[pconst_grd_ColIndex_OtherLanguage].Visible = false;
                            grdContactInformation.Columns[pconst_grd_ColIndex_OtherLanguage].Visible = false;
                            grdTaxInformation.Columns[pconst_grd_ColIndex_OtherLanguage].Visible = false;
                            //grdDocumentInformation.Columns[pconst_grd_ColIndex_OtherLanguage].Visible = false;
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

                    chkIsDeactivate.Enabled = false;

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

        protected void ActiveReletedButtons()//VivEk
        {
            LogoImage = GetOU_LogoImage();  //rupesh
            if (LogoImage == null)
            {
                Session["ScanImage"] = null;
            }
            else
            {
                Session["ScanImage"] = LogoImage;
            }

            btnUpload.Attributes.Add("onclick", "Open_ImageDetailWindow(" + 0 + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany) + ")");
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                objWS_Admin = new WS_DentaSoft.WS_Admin();
                string varMOrganizationUnitCode = "";
                int varError_Number = 0;
                string varMessage = "";
                //*** Address Contact Grid
                if (Check_And_Update_Address_Contact_Information(BL_Common.Common.Enum_Auto_admin_infotype.All) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                    try
                    {
                        if (chkRemoveLogo.Checked == true)
                        {
                            FolderPath = "/OULogo/";
                            string vaOUName = txtCode.Text;
                            string path = "";
                            path = (Context.Server.MapPath(Context.Request.ApplicationPath + FolderPath) + (vaOUName) + ".jpg");
                            bool isFileExists = File.Exists(path);
                            if (isFileExists)
                            {
                                File.Delete(path);
                            }
                            else
                            {
                                ajxmngr.Alert("Unable To Remove Logo Kindly Contact To Administrator.");
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                            }


                            Session["ScanImage"] = "";
                        }
                        //$$$ If Screen is in edit mode then update record
                        if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true)
                        {
                            if (chkIsDeactivate.Checked)
                            {
                                BL_Common.Form_Common_Method.Check_For_Employee_Mapping((short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit,
                                    Convert.ToInt32((Session["Admin_MOrganizationUnit_DataSet"] as DataSet).Tables[pconstDataSet_Table_Admin_MOrganizationUnit].Rows[(int)ViewState["DataSet_RowCounter"]]["OrganizationUnitID"]), out varMessage);

                                if (varMessage != "")
                                {
                                    ajxmngr.Alert(varMessage);
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                    return;
                                }
                            }

                            //*** Screen wise changes for parameters
                            varError_Number = objWS_Admin.Admin_MOrganizationUnit_Update(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.LoginLanguageID, Convert.ToInt32((Session["Admin_MOrganizationUnit_DataSet"] as DataSet).Tables[pconstDataSet_Table_Admin_MOrganizationUnit].Rows[(int)ViewState["DataSet_RowCounter"]]["OrganizationUnitID"]), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), txtCode.Text.Trim(), txtDescription.Text.Trim(), chkMntainindependentstandardcost.Checked, Convert.ToByte(cmbOrganizationunittype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbOrganizationunittype.SelectedValue), objLogin_Information.LoginUserID, Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]), null, (DataSet)Session["Admin_MOrganizationUnit_InfoType_DataSet"], txtLegacyCode.Text.Trim(),txtOrganizationUnit_GroupName.Text.Trim(),
                                txtGSTName.Text.Trim(),txtShortCode.Text.Trim(),chkIsDeactivate.Checked);

                            //$$$ If update into database is sucessful
                            if (varError_Number == 0)
                            {
                                 
                                 SaveOULogoImage();  //add by rupesh
                                //$$$ If insert into dataset is sucessful
                                if (Update_Into_DataSet())
                                {
                                    Set_Control_Value_From_DataSet();
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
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
                            varError_Number = objWS_Admin.Admin_MOrganizationUnit_Insert(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), txtCode.Text.Trim(), txtDescription.Text.Trim(), Convert.ToInt32(cmbCalendar.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCalendar.SelectedValue), Convert.ToByte(cmbRegionalLanguageID.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRegionalLanguageID.SelectedValue), chkMntainindependentstandardcost.Checked, Convert.ToByte(cmbOrganizationunittype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbOrganizationunittype.SelectedValue), objLogin_Information.LoginUserID, objLogin_Information.LoginUserID, null, Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]), (DataSet)Session["Admin_MOrganizationUnit_InfoType_DataSet"], out varMOrganizationUnitCode, txtLegacyCode.Text.Trim(), txtOrganizationUnit_GroupName.Text.Trim(),
                                Convert.ToByte(cmbWorkState.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbWorkState.SelectedValue),
                                txtGSTName.Text.Trim(), txtShortCode.Text.Trim());

                            //$$$ If insert into database is sucessful
                            if (varError_Number == 0)
                            {
                                SaveOULogoImage();  //add by rupesh
                                Clear_Page_Control();
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + varMOrganizationUnitCode;
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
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
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_Admin.Admin_MOrganizationUnit_Search(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.LoginUserID, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, txtCode.Text.Trim(), txtDescription.Text.Trim(), 0, 0, 0,0, false,
                    out Sql_MyDataSet, out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                   
                }
                else
                {
                    SearchResult = objWS_Admin.Admin_MOrganizationUnit_Search(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.LoginUserID, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), txtCode.Text.Trim(), txtDescription.Text.Trim(), Convert.ToInt32(cmbCalendar.SelectedValue), Convert.ToByte(cmbRegionalLanguageID.SelectedValue), Convert.ToByte(cmbOrganizationunittype.SelectedValue),
                       0, false,
                        out Sql_MyDataSet, out SQL_MyDataAdapter);
                    
                }
                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["Admin_MOrganizationUnit_DataSet"] = Sql_MyDataSet;
                    Session["Admin_MOrganizationUnit_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;

                    chkIsDeactivate.Enabled = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();

                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Admin_MOrganizationUnit].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    chkIsDeactivate.Enabled = false;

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

        //protected void btnDelete_Click(object sender, EventArgs e)
        //{
        //    if (Convert.ToBoolean(ViewState["Delete_Confirmation"]) == false)
        //    {
        //        BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteConfirmation]["Description"].ToString(), btnDelete.ID, hdfSoftwareSubComponentID.ID);
        //        ViewState["Delete_Confirmation"] = true;
        //        return;
        //    }
        //    if (Convert.ToBoolean(ViewState["Delete_Confirmation"]) == true)
        //    {
        //        ViewState["Delete_Confirmation"] = false;
        //        if ((hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' })[1] == "" ? false : Convert.ToBoolean(hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' })[1])) == false)
        //        {
        //            hdfSoftwareSubComponentID.Value = "";
        //            return;
        //        }
        //        hdfSoftwareSubComponentID.Value = "";
        //        objWS_Admin = new WS_DentaSoft.WS_Admin();
        //        int varError_Number = 0;
        //        DataSet Sql_MyDataSet = new DataSet();

        //        try
        //        {
        //            Sql_MyDataSet = (DataSet)Session["Admin_MOrganizationUnit_DataSet"];

        //            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
        //            int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_Admin_MOrganizationUnit].Rows.Count;
        //            int varDeletedMOrganizationUnitID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_Admin_MOrganizationUnit].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"]; ;

        //            //$$$ If delete from dataset is successful
        //            if (Delete_From_DataSet(Sql_MyDataSet))
        //            {
        //                //*** Screen wise changes for parameter
        //                varError_Number = objWS_Admin.Admin_MOrganizationUnit_Delete(varDeletedMOrganizationUnitID);

        //                //$$$ If delete from database is successful
        //                if (varError_Number == 0)
        //                {
        //                    Sql_MyDataSet.AcceptChanges();
        //                    Session["Admin_MOrganizationUnit_DataSet"] = Sql_MyDataSet;

        //                    //$$$ If only one record was present and that was deleted suceessfully.
        //                    if ((varTotalCount == 1) && (pvarDataSet_RowCounter == BL_Common.Common.Const_On_First_Record))
        //                    {
        //                        Clear_Page_Control();
        //                        Set_Operation_Button();
        //                    }
        //                    //$$$ If last record was deleted and that was deleted suceessfully.
        //                    else
        //                    {
        //                        if (varTotalCount == (pvarDataSet_RowCounter + 1))
        //                        {
        //                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
        //                        }
        //                        Set_Control_Value_From_DataSet();
        //                        Set_Navigate_Button();
        //                    }
        //                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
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
        //                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
        //                }
        //            }
        //            //$$$ If delete from dataset is not successful
        //            else
        //            {
        //                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
        //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
        //            }
        //        }
        //        catch
        //        {
        //            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
        //        }
        //        finally
        //        {
        //            objWS_Admin = null;
        //            Sql_MyDataSet = null;
        //        }
        //    }
        //}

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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            DataSet Sql_MyDataSet = new DataSet();

            try
            {
                Sql_MyDataSet = (DataSet)Session["Admin_MOrganizationUnit_DataSet"];
                varMoveToRecordCounter = Convert.ToInt32(txtRecord.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtRecord.Text) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_Admin_MOrganizationUnit].Rows.Count) && ((varMoveToRecordCounter) >= 0))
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
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["Admin_MOrganizationUnit_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_Admin_MOrganizationUnit].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["Admin_MOrganizationUnit_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_Admin_MOrganizationUnit].Rows.Count)
                        {
                            pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                            ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                        }
                        Set_Control_Value_From_DataSet();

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

        protected void txtCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["Code"].ToString() != "")
            {
                txtCode.Text = My_DataRow["Code"].ToString();
                hdfOrganizationUnitID.Value =ViewState["OrganizationUnitID"].ToString();
                txtDescription.Text = My_DataRow["Description"].ToString();
                ViewState["Search_From_TextChange"] = true;
                btnSearch_Click(sender, e);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
            }
        }

        protected void imgbtnCompanyCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCompanyCode_TextChanged(sender, e);
        }

        protected void imgbtnOrganizationUnit_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCode_TextChanged(sender, e);
        }

        protected void txtCompanyCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtCompanyCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCompanyCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfCompanyID.Value = My_DataRow["ID"].ToString();
            txtCompanyCode.Text = My_DataRow["Code"].ToString();
            txtCompanyDescription.Text = My_DataRow["Description"].ToString();
            if (My_DataRow["Description"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCalendar, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompanyFinancialYear, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToByte(objLogin_Information.LoginRoleTypeID), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), true);
            }
            else
            {
                cmbCalendar.Items.Clear();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
            }
        }

        protected void cmbCalendar_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbCalendar.SelectedIndex != -1)
            {
                txtCalendar.Text = (cmbCalendar.Items[cmbCalendar.SelectedIndex].FindControl("lblDescription") as Label).Text;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRegionalLanguageID);
            }
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromLinkPage://VivEk
                    {

                        LogoImage = GetOU_LogoImage();
                        if (Convert.ToInt16(varSearchComponent[1]) == 0)
                        {
                            //if (Session["ScanImage"] != null)
                            //{
                            //    rbimgCompanyLogo.Visible = true;
                            //    rbimgCompanyLogo.ImageUrl = DBNull.Value.ToString();
                            //    rbimgCompanyLogo.DataValue = Session["ScanImage"] as byte[];
                            //    rbimgCompanyLogo.DataBind();
                            //    BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, rbimgCompanyLogo.ID, false);
                            //    hdfSoftwareSubComponentID.Value = "";

                            //}
                            //else
                            //{
                            //    rbimgCompanyLogo.Visible = false;
                            //}
                            if (LogoImage != null)
                            {
                                rbimgCompanyLogo.Visible = true;
                                rbimgCompanyLogo.ImageUrl = DBNull.Value.ToString();
                                rbimgCompanyLogo.DataValue = LogoImage;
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
                                        if (varSearchComponent[2].ToString() == txtCompanyCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCompanyID);
                                            varControlArrayList.Add(txtCompanyCode);
                                            varControlArrayList.Add(txtCompanyDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfCompanyID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                                                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCalendar, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompanyFinancialYear, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToByte(objLogin_Information.LoginRoleTypeID), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), true);
                                            }
                                            else
                                            {
                                                cmbCalendar.Items.Clear();
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit:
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
                            }
                        }
                        Session[BL_Common.Common.Const_Search_Component_Session] = null;
                        hdfSoftwareSubComponentID.Value = "";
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
                grdAddressInformation.DataSource = (Session["Admin_MOrganizationUnit_InfoType_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Address_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_Class_ID"].ToString()));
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
                BL_Common.Common_Admin_ClassDetailInformation.Reset_GridAndDataSet_AddressContactInfo((Session["Admin_MOrganizationUnit_InfoType_DataSet"] as DataSet), (Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit)] as DataSet), Convert.ToInt32(ViewState["Address_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_Class_ID"]), false);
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
                if (BL_Common.Common_Admin_ClassDetailInformation.Set_AddressContact_Value_From_Datail_DataSet(Session, (DataSet)Session["Admin_MOrganizationUnit_InfoType_DataSet"], grdAddressInformation, Convert.ToInt32(cmbAddress.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAddress.SelectedValue)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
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
                btnOtherLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window_ForAddCont(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit) + ",'" + ViewState["OrganizationUnitID"].ToString() + "'," + 0 + ", " + (item[pconst_grd_ClassAttributeID].Controls[0] as TextBox).Text + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Address) + ")");
            }
        }

        protected void grdAddressInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdAddressInformation.DataSource = (Session["Admin_MOrganizationUnit_InfoType_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Address_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_Class_ID"]));//txtAddressClassCode.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAddressClassCode.Text));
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
                grdContactInformation.DataSource = (Session["Admin_MOrganizationUnit_InfoType_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Contact_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_Class_ID"].ToString()));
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
                BL_Common.Common_Admin_ClassDetailInformation.Reset_GridAndDataSet_AddressContactInfo((Session["Admin_MOrganizationUnit_InfoType_DataSet"] as DataSet), (Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit)] as DataSet), Convert.ToInt32(ViewState["Contact_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_Class_ID"]), false);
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
                if (BL_Common.Common_Admin_ClassDetailInformation.Set_AddressContact_Value_From_Datail_DataSet(Session, (DataSet)Session["Admin_MOrganizationUnit_InfoType_DataSet"], grdContactInformation, Convert.ToInt32(cmbContact.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbContact.SelectedValue)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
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
                btnOtherLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window_ForAddCont(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit) + ",'" + ViewState["OrganizationUnitID"].ToString() + "'," + 0 + ", " + (item[pconst_grd_ClassAttributeID].Controls[0] as TextBox).Text + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Contact) + ")");
            }
        }

        protected void grdContactInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdContactInformation.DataSource = (Session["Admin_MOrganizationUnit_InfoType_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Contact_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_Class_ID"]));//txtContactClassCode.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtContactClassCode.Text));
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
                grdTaxInformation.DataSource = (Session["Admin_MOrganizationUnit_InfoType_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Tax_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Tax_Class_ID"].ToString()));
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
                BL_Common.Common_Admin_ClassDetailInformation.Reset_GridAndDataSet_AddressContactInfo((Session["Admin_MOrganizationUnit_InfoType_DataSet"] as DataSet), (Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit)] as DataSet), Convert.ToInt32(ViewState["Tax_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Tax_Class_ID"]), false);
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
                if (BL_Common.Common_Admin_ClassDetailInformation.Set_AddressContact_Value_From_Datail_DataSet(Session, (DataSet)Session["Admin_MOrganizationUnit_InfoType_DataSet"], grdTaxInformation, Convert.ToInt32(cmbTax.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbTax.SelectedValue)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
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
                btnOtherLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window_ForAddCont(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit) + ",'" + ViewState["OrganizationUnitID"].ToString() + "'," + 0 + ", " + (item[pconst_grd_ClassAttributeID].Controls[0] as TextBox).Text + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Tax) + ")");
            }
        }

        protected void grdTaxInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdTaxInformation.DataSource = (Session["Admin_MOrganizationUnit_InfoType_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Tax_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Tax_Class_ID"]));//txtTaxClassCode.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTaxClassCode.Text));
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
        //        grdDocumentInformation.DataSource = (Session["Admin_MOrganizationUnit_InfoType_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Document_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Document_Class_ID"].ToString()));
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
        //        BL_Common.Common_Admin_ClassDetailInformation.Reset_GridAndDataSet_AddressContactInfo((Session["Admin_MOrganizationUnit_InfoType_DataSet"] as DataSet), (Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit)] as DataSet), Convert.ToInt32(ViewState["Document_Class_ID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Document_Class_ID"]), false);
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
        //        if (BL_Common.Common_Admin_ClassDetailInformation.Set_AddressContact_Value_From_Datail_DataSet(Session, (DataSet)Session["Admin_MOrganizationUnit_InfoType_DataSet"], grdDocumentInformation, Convert.ToInt32(cmbDocument.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDocument.SelectedValue)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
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
        //        btnOtherLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window_ForAddCont(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit) + ",'" + ViewState["OrganizationUnitID"].ToString() + "'," + 0 + ", " + (item[pconst_grd_ClassAttributeID].Controls[0] as TextBox).Text + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Document) + ")");
        //    }
        //}

        //protected void grdDocumentInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        //{
        //    if (e.RebindReason == GridRebindReason.ExplicitRebind)
        //    {
        //        grdDocumentInformation.DataSource = (Session["Admin_MOrganizationUnit_InfoType_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Document_Class_ID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Document_Class_ID"]));//txtDocumentClassCode.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDocumentClassCode.Text));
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
                        SQL_MyDataSet_Address_Information = (Session["Admin_MOrganizationUnit_InfoType_DataSet"] as DataSet);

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
                        Session["Admin_MOrganizationUnit_InfoType_DataSet"] = SQL_MyDataSet_Address_Information;
                        grdAddressInformation.DataSource = (Session["Admin_MOrganizationUnit_InfoType_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Address_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_Class_ID"].ToString()));
                        grdAddressInformation.Rebind();
                    }
                }

                if ((enuminfotype == BL_Common.Common.Enum_Auto_admin_infotype.Contact || enuminfotype == BL_Common.Common.Enum_Auto_admin_infotype.All) && cmbContact.SelectedIndex != -1)
                {
                    if (Convert.ToBoolean((cmbContact.Items[cmbContact.SelectedIndex].FindControl("hdfIsDeactivate") as HiddenField).Value == "" ? "false" : (cmbContact.Items[cmbContact.SelectedIndex].FindControl("hdfIsDeactivate") as HiddenField).Value) == false)
                    {

                        DataSet SQL_MyDataSet_Contact_Information = new DataSet();
                        SQL_MyDataSet_Contact_Information = (Session["Admin_MOrganizationUnit_InfoType_DataSet"] as DataSet);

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
                        Session["Admin_MOrganizationUnit_InfoType_DataSet"] = SQL_MyDataSet_Contact_Information;
                        grdContactInformation.DataSource = (Session["Admin_MOrganizationUnit_InfoType_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Contact_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_Class_ID"].ToString()));
                        grdContactInformation.Rebind();
                    }
                }

                if ((enuminfotype == BL_Common.Common.Enum_Auto_admin_infotype.Tax || enuminfotype == BL_Common.Common.Enum_Auto_admin_infotype.All) && cmbTax.SelectedIndex != -1)
                {
                    if (Convert.ToBoolean((cmbTax.Items[cmbTax.SelectedIndex].FindControl("hdfIsDeactivate") as HiddenField).Value == "" ? "false" : (cmbTax.Items[cmbTax.SelectedIndex].FindControl("hdfIsDeactivate") as HiddenField).Value) == false)
                    {

                        DataSet SQL_MyDataSet_Tax_Information = new DataSet();
                        SQL_MyDataSet_Tax_Information = (Session["Admin_MOrganizationUnit_InfoType_DataSet"] as DataSet);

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
                                rdtabDetailInformation.SelectedIndex = 2;
                                rdmulpageDetailInformation.SelectedIndex = 2;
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
                        Session["Admin_MOrganizationUnit_InfoType_DataSet"] = SQL_MyDataSet_Tax_Information;
                        grdTaxInformation.DataSource = (Session["Admin_MOrganizationUnit_InfoType_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Tax_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Tax_Class_ID"].ToString()));
                        grdTaxInformation.Rebind();
                    }
                }

                //if ((enuminfotype == BL_Common.Common.Enum_Auto_admin_infotype.Document || enuminfotype == BL_Common.Common.Enum_Auto_admin_infotype.All) && cmbDocument.SelectedIndex != -1)
                //{
                //    if (Convert.ToBoolean((cmbDocument.Items[cmbDocument.SelectedIndex].FindControl("hdfIsDeactivate") as HiddenField).Value == "" ? "false" : (cmbDocument.Items[cmbDocument.SelectedIndex].FindControl("hdfIsDeactivate") as HiddenField).Value) == false)
                //    {

                //        DataSet SQL_MyDataSet_Document_Information = new DataSet();
                //        SQL_MyDataSet_Document_Information = (Session["Admin_MOrganizationUnit_InfoType_DataSet"] as DataSet);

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
                //                rdtabDetailInformation.SelectedIndex = 3;
                //                rdmulpageDetailInformation.SelectedIndex = 3;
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
                //        Session["Admin_MOrganizationUnit_InfoType_DataSet"] = SQL_MyDataSet_Document_Information;
                //        grdDocumentInformation.DataSource = (Session["Admin_MOrganizationUnit_InfoType_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Document_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Document_Class_ID"].ToString()));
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
                SQL_MyDataSet_Info_Information = BL_Common.Common_Admin_ClassDetailInformation.Search_Detail_Information(objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, 0, Convert.ToInt32(ViewState["OrganizationUnitID"]), 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit));
                Session["Admin_MOrganizationUnit_InfoType_DataSet"] = SQL_MyDataSet_Info_Information;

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
                    grdAddressInformation.DataSource = (Session["Admin_MOrganizationUnit_InfoType_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Address_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_Class_ID"].ToString()));
                    grdAddressInformation.DataBind();

                    grdContactInformation.DataSource = (Session["Admin_MOrganizationUnit_InfoType_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Contact_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_Class_ID"].ToString()));
                    grdContactInformation.DataBind();

                    grdTaxInformation.DataSource = (Session["Admin_MOrganizationUnit_InfoType_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Tax_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Tax_Class_ID"].ToString()));
                    grdTaxInformation.DataBind();

                    //grdDocumentInformation.DataSource = (Session["Admin_MOrganizationUnit_InfoType_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Document_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Document_Class_ID"].ToString()));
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

        public byte[] GetOU_LogoImage()  // add by rupesg
        {
            byte[] LogoImage;
            FolderPath = "/OULogo/";
            string vaOUName = txtCode.Text;
            string path = "";
            if (vaOUName=="")
            {
                path = "";
                LogoImage = null;
            }
            else
            {
                 path = (Context.Server.MapPath(Context.Request.ApplicationPath + FolderPath) + (vaOUName) + ".jpg");
               bool isFileExists= File.Exists(path);
                if(isFileExists)
                {
                    LogoImage = File.ReadAllBytes(path);
                }
                else
                {
                    path = "";
                    LogoImage = null;
                }
               
            }
            
            return LogoImage;
        }

        public void SaveOULogoImage()  // add by rupesh
        {
            
            string varOUName = txtCode.Text.Trim();
            byte[] byteArrayIn;
            FolderPath = "/OULogo/";
            try
            {
                byteArrayIn = Session["ScanImage"] as byte[];
                if (byteArrayIn != null)
                {
                    using (MemoryStream mStream = new MemoryStream(byteArrayIn))
                    {
                        if (!System.IO.Directory.Exists(FolderPath))
                        {
                            System.IO.Directory.CreateDirectory(FolderPath);
                        }

                        System.Drawing.Image img = System.Drawing.Image.FromStream(mStream);
                        img.Save(Context.Server.MapPath(Context.Request.ApplicationPath + FolderPath) + varOUName + ".jpg", System.Drawing.Imaging.ImageFormat.Jpeg);
                        
                    }
                }
                
            }
            catch (Exception ex)
            {
                if (System.IO.File.Exists(Context.Server.MapPath(Context.Request.ApplicationPath + FolderPath) + varOUName + ".jpg"))
                {
                    System.IO.File.Delete(Context.Server.MapPath(Context.Request.ApplicationPath + FolderPath) + varOUName + ".jpg");
                }
                ajxmngr.Alert(ex.Message);
            }

  

        }
    }
}