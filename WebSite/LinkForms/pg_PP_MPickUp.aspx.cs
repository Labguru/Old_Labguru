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


namespace DentaSoft.LinkForms
{
    public partial class pg_PP_MPickUp : System.Web.UI.Page
    {
        #region Varibles_Declaration
        const byte pconstDataSet_Table_PP_TPickUp = 0;
        string varPickUpDate;
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;

        int pvarDataSet_RowCounter;

        #endregion

        #region Set_Validator_Message


        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                //BL_Common.Form_Common_Method.Set_Navigate_Button((ViewState["PP_TPickUp_DataSet"] == null ? null : (ViewState["PP_TPickUp_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TPickUp]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        //#region //Set_Operation_Button

        //private void //Set_Operation_Button()
        //{
        //    try
        //    {
        //        BL_Common.Form_Common_Method.//Set_Operation_Button(Session, ajxmngr, (ViewState["PP_TPickUp_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["PP_TPickUp_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
        //        Set_Navigate_Button();
        //    }
        //    catch (Exception ex)
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
        //        throw ex;
        //    }
        //}

        //#endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            try
            {
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                //*** Screen wise changes
                ViewState["CustomerGroupID"] = (ViewState["PP_TPickUp_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TPickUp].Rows[pvarDataSet_RowCounter]["CustomerGroupID"].ToString();

                //txtCode.Text = (ViewState["PP_TPickUp_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TPickUp].Rows[pvarDataSet_RowCounter]["Code"].ToString();
                //txtDescription.Text = (ViewState["PP_TPickUp_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TPickUp].Rows[pvarDataSet_RowCounter]["Description"].ToString();
                //hdfCustomerGroupID.Value = (ViewState["PP_TPickUp_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TPickUp].Rows[pvarDataSet_RowCounter]["CustomerGroupID"].ToString();

                //hdfParentCustomerGroupID.Value = (ViewState["PP_TPickUp_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TPickUp].Rows[pvarDataSet_RowCounter]["ParentCustomerGroupID"].ToString();
                //txtParentCustomerGroupCode.Text = (ViewState["PP_TPickUp_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TPickUp].Rows[pvarDataSet_RowCounter]["ParentCustomerGroupCode"].ToString();
                //txtParentCustomerGroupDescription.Text = (ViewState["PP_TPickUp_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TPickUp].Rows[pvarDataSet_RowCounter]["ParentCustomerGroup"].ToString();

                //chkIsPrimary.Checked = (bool)(ViewState["PP_TPickUp_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TPickUp].Rows[pvarDataSet_RowCounter]["IsPrimary"];

                //if (chkIsPrimary.Checked == true)
                //{
                //    txtParentCustomerGroupCode.ReadOnly = true;
                //    imgbtnParentCustomerGroupCode.Enabled = false;
                //    lblParentCustomerGroupCode.Font.Bold = false;
                //    rqfvParentCustomerGroupCode.Enabled = false;
                //}
                //else
                //{
                //    txtParentCustomerGroupCode.ReadOnly = false;
                //    imgbtnParentCustomerGroupCode.Enabled = true;
                //    lblParentCustomerGroupCode.Font.Bold = true;
                //    rqfvParentCustomerGroupCode.Enabled = true;
                //}

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TPickUp)] = null;

                //*** Screen wise changes

                lblCreatedBy.Text = (ViewState["PP_TPickUp_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TPickUp].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = (ViewState["PP_TPickUp_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TPickUp].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (ViewState["PP_TPickUp_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TPickUp].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (ViewState["PP_TPickUp_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TPickUp].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());

                //txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                //lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (ViewState["PP_TPickUp_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TPickUp].Rows.Count.ToString());

                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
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
                Sql_MyDataSet = (DataSet)ViewState["PP_TPickUp_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                if ((bool)ViewState["AutomaticNumberingSystem"] == false)
                {
                    //Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TPickUp].Rows[pvarDataSet_RowCounter]["Code"] = txtCode.Text.Trim();
                }
                //Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TPickUp].Rows[pvarDataSet_RowCounter]["Description"] = txtDescription.Text.Trim();
                //Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TPickUp].Rows[pvarDataSet_RowCounter]["CustomerGroupID"] = Convert.ToInt32(hdfCustomerGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerGroupID.Value);
                //Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TPickUp].Rows[pvarDataSet_RowCounter]["IsPrimary"] = chkIsPrimary.Checked;

                //Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TPickUp].Rows[pvarDataSet_RowCounter]["ParentCustomerGroupID"] = Convert.ToInt32(hdfParentCustomerGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentCustomerGroupID.Value);
                //Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TPickUp].Rows[pvarDataSet_RowCounter]["ParentCustomerGroupCode"] = txtParentCustomerGroupCode.Text;
                //  Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TPickUp].Rows[pvarDataSet_RowCounter]["ParentCustomerGroup"] = txtParentCustomerGroupDescription.Text;

                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                ViewState["PP_TPickUp_DataSet"] = Sql_MyDataSet;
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
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TPickUp].Rows[pvarDataSet_RowCounter].Delete();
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
            try
            {
                ViewState["CustomerGroupID"] = 0;
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TPickUp)] = null;

                rbType.SelectedValue = "";
                rbToday.Checked = false;
                rbTomorrow.Checked = false;
                tmpkr.SelectedDate = null;

                //cmbCustomer.SelectedValue = "0";
                hdfCustomerID.Value = "0";
                txtCode.Text = "";
                txtCustomerDescription.Text = "";
                cmbOffice.SelectedValue = "0";
                //cmbOU.SelectedValue = "0";
                //if (cmbOU.Items[0].Text == "~All~")
                //{
                //    cmbOU.Items[0].Text = "";
                //}
                for (int i = 0; i < rbType.Items.Count; i++)
                {
                    rbType.Items[i].Selected = false;
                }

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Session["PP_TPickUp_DataAdapter"] = null;
                ViewState["PP_TPickUp_DataSet"] = null;

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button btn)
        {
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            try
            {
                if (cmbOU.SelectedValue == "0")
                {
                    ajxmngr.Alert("Please Select Organization Unit");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if ((hdfCustomerID.Value == "" ? "0" : hdfCustomerID.Value) == "0")
                {
                    ajxmngr.Alert("Please Select Customer");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (cmbOffice.SelectedValue == "0")
                {
                    ajxmngr.Alert("Please Select Customer's Office");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (rbToday.Checked == false && rbTomorrow.Checked == false)
                {
                    ajxmngr.Alert("Please Select Today or Tomorrow");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                int RdbtnSelected = 0;
                for (int i = 0; i < rbType.Items.Count; i++)
                {
                    if (rbType.Items[i].Selected == false)
                    {
                        RdbtnSelected++;
                    }
                }
                if (RdbtnSelected == 10 && tmpkr.SelectedDate == null)
                {
                    ajxmngr.Alert("Please Select PickUp Time");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            ScriptManager.RegisterStartupScript(this, this.GetType(), "SetDefault", "SelectToday_Default();", true);
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Radiocheck", "Radiocheck();", true);
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
        }

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TPickUp) + ",'" + ViewState["CustomerGroupID"].ToString() + "',0,0,true,0)", true);
        }



        #endregion

        #region Page_Load

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TPickUp, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_TPickUp_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["Search_From_TextChange"] = false;
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    ////Set_Operation_Button();

                    {
                        BL_Common.Form_Common_Method.Set_Screen_Control_Text(SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmCustomerGroup);
                    }
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    //if (SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows.Count != 0)
                    //{
                    //    if (((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtype"] == false) && ((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtypeIsDefault"] == false))
                    //    {
                    //        ViewState["AutomaticNumberingSystem"] = true;
                    //    }
                    //    else
                    //    {
                    //        ViewState["AutomaticNumberingSystem"] = false;
                    //    }
                    //}
                    //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCustomer, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginOrganizationUnitID, "", 0, objLogin_Information.LoginUserID, 0, 0, 1);
                    //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbOffice, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, BL_Common.Common.Enum_ComboListType.Clt_Boundcode, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, cmbCustomer.SelectedValue, 0, 2);
                    
                    //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbOU, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, BL_Common.Common.Enum_ComboListType.Clt_Boundid,objLogin_Information.LoginUserID);
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbOU, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, BL_Common.Common.Enum_ComboListType.Clt_Boundid,
                        (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID,
                        0, objLogin_Information.LoginUserID, false, true);
                    cmbOU.SelectedValue = objLogin_Information.LoginOrganizationUnitID.ToString();
                    if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                    {
                        cmbOU.Enabled = false;
                    }
                    if (cmbOU.Items[0].Text == "~All~")
                    {
                        cmbOU.Items[0].Text = "";
                    }
                    rbToday.Checked = true;
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "SetDefault", "SelectToday_Default();", true);
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Radiocheck", "Radiocheck();", true);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCode, txtCode.ID, imgbtnCode.ID, "", 0, "");
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                    objLogin_Information = null;
                }
            }
        }

        #endregion

        #region Operation Button Events

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {

                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                    int varError_Number = 0;
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Radiocheck", "Radiocheck();", true);
                    for (int i = 0; i < rbType.Items.Count; i++)
                    {
                        if (rbType.Items[i].Selected == true)
                        {
                            var currDate = DateTime.Today;

                            if (rbToday.Checked == true)
                            {
                                currDate = DateTime.Today;
                            }
                            else
                            {
                                currDate = DateTime.Today.AddDays(1);
                            }

                            currDate = currDate.AddHours(Convert.ToDouble(rbType.Items[i].Value));
                            varPickUpDate = currDate.ToString();
                        }
                    }

                    if (varPickUpDate == null && rbTomorrow.Checked == false)
                        varPickUpDate = tmpkr.SelectedDate.ToString();
                    else if (varPickUpDate == null && rbTomorrow.Checked == true)
                        varPickUpDate = tmpkr.SelectedDate.Value.AddDays(1).ToString();

                    try
                    {
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            DataSet Sql_MyDataSet = new DataSet();
                            Sql_MyDataSet = (DataSet)ViewState["PP_TPickUp_DataSet"];

                            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                            //*** Screen wise changes for parameters
                            varError_Number = objWS_ProductionPlanning.PP_TPickUp_Update(Convert.ToInt32(hdfCustomerID.Value == "" ? "0" : hdfCustomerID.Value), Convert.ToInt32(cmbOffice.SelectedValue == "0" ? "0" : cmbOffice.SelectedValue), Convert.ToDateTime(varPickUpDate), objLogin_Information.LoginUserID);

                            Sql_MyDataSet = null;

                            //$$$ If update into database is sucessful
                            if (varError_Number == 0)
                            {
                                //$$$ If insert into dataset is sucessful
                                if (Update_Into_DataSet() == true)
                                {
                                    Set_Control_Value_From_DataSet();
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                }
                                //$$$ If update into dataset is not sucessful
                                else
                                {
                                    Clear_Page_Control();
                                    //Set_Operation_Button();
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
                            }
                        }
                        else
                        {
                            varError_Number = objWS_ProductionPlanning.PP_TPickUp_Insert(Convert.ToInt32(hdfCustomerID.Value == "" ? "0" : hdfCustomerID.Value), Convert.ToInt32(cmbOffice.SelectedValue == "0" ? "0" : cmbOffice.SelectedValue), Convert.ToDateTime(varPickUpDate), objLogin_Information.LoginUserID, Convert.ToInt32(cmbOU.SelectedValue == "0" ? "0" : cmbOU.SelectedValue));
                            if (varError_Number == 0)
                            {
                                Clear_Page_Control();
                            }
                            else
                            {
                                if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                                }
                            }
                        }
                        //chkIsPrimary.Checked = true;
                        chkIsPrimary_CheckedChanged(null, null);

                    }
                    catch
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
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    }
                    finally
                    {
                        objWS_ProductionPlanning = null;
                    }
                    
                }
            }
            ScriptManager.RegisterStartupScript(this, this.GetType(), "SetDefault", "SelectToday_Default();", true);
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Radiocheck", "Radiocheck();", true);
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            //BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
            try
            {
                //Search_Component
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    //SearchResult = objWS_ProductionPlanning.PP_TPickUp_Search(txtCode.Text.Trim(), txtDescription.Text.Trim(), 0, false, true, out Sql_MyDataSet, out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                //Search_Component
                else
                {
                    //*** Screen wise changes for parameter
                    //SearchResult = objWS_ProductionPlanning.PP_TPickUp_Search(txtCode.Text.Trim(), txtDescription.Text.Trim(), Convert.ToInt32(hdfParentCustomerGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentCustomerGroupID.Value),chkIsPrimary.Checked , false, out Sql_MyDataSet, out SQL_MyDataAdapter);
                }

                //$$$ If in search system found records
                //if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                //{
                ViewState["PP_TPickUp_DataSet"] = Sql_MyDataSet;
                Session["PP_TPickUp_DataAdapter"] = SQL_MyDataAdapter;

                pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                ViewState["ScreenInEditMode"] = true;

                Set_Control_Value_From_DataSet();
                //Set_Operation_Button();

                lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TPickUp].Rows.Count.ToString()) + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                // }
                //$$$ If in search system not found record
                //else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSearch);
            }
            finally
            {
                objWS_ProductionPlanning = null;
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
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                int varError_Number = 0;
                DataSet Sql_MyDataSet = new DataSet();

                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Delete) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    try
                    {
                        Sql_MyDataSet = (DataSet)ViewState["PP_TPickUp_DataSet"];
                        pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                        int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TPickUp].Rows.Count;

                        int varPickUpID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TPickUp].Rows[pvarDataSet_RowCounter]["CustomerGroupID"]; ;

                        //$$$ If delete from dataset is successful
                        if (Delete_From_DataSet(Sql_MyDataSet))
                        {
                            //*** Screen wise changes for parameter
                            varError_Number = objWS_ProductionPlanning.PP_TPickUp_Delete(varPickUpID);

                            //$$$ If delete from database is successful
                            if (varError_Number == 0)
                            {
                                Sql_MyDataSet.AcceptChanges();
                                ViewState["PP_TPickUp_DataSet"] = Sql_MyDataSet;

                                //$$$ If only one record was present and that was deleted suceessfully.
                                if ((varTotalCount == 1) && (pvarDataSet_RowCounter == BL_Common.Common.Const_On_First_Record))
                                {
                                    Clear_Page_Control();
                                    //Set_Operation_Button();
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
                                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                            }
                        }
                        //$$$ If delete from dataset is not successful
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                            //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                        }
                    }
                    catch
                    {
                        Sql_MyDataSet.RejectChanges();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
                    }
                    finally
                    {
                        objWS_ProductionPlanning = null;
                        Sql_MyDataSet = null;
                    }
                }
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
                //Set_Operation_Button();
                ScriptManager.RegisterStartupScript(this, this.GetType(), "SetDefault", "SelectToday_Default();", true);
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Radiocheck", "Radiocheck();", true);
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

            try
            {
                //$$$ If Screen in edit mode
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["PP_TPickUp_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TPickUp].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        ViewState["PP_TPickUp_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TPickUp].Rows.Count)
                        {
                            pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                            ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                        }
                        Set_Control_Value_From_DataSet();
                        //Set_Operation_Button();

                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshSuccessful]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        //Set_Operation_Button();
                    }
                }
                //$$$ If Screen in insert mode
                else
                {
                    Clear_Page_Control();
                    //Set_Operation_Button();
                    //chkIsPrimary.Checked = true;
                    chkIsPrimary_CheckedChanged(null, null);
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

        #endregion

        #region Navigation Button Events

        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] - 1);
                Set_Control_Value_From_DataSet();
                Set_Navigate_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MovePrevious]["Description"].ToString();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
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
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            //int varMoveToRecordCounter;
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (DataSet)ViewState["PP_TPickUp_DataSet"];
                //varMoveToRecordCounter = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtRecord.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtRecord.Text)) - 1;

                //$$$ If provided record count information valid.
                //if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TPickUp].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                //{
                //    //ViewState["DataSet_RowCounter"] = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtRecord.Text)) - 1;
                //    Set_Control_Value_From_DataSet();
                //    Set_Navigate_Button();

                //    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveDesiredRecord]["Description"].ToString();
                //}
                ////$$$ If provided record count information is not valid.
                //else
                //{
                //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TotalCountExceed]["Description"].ToString());
                //    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRecord);
                //}
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
            finally
            {
                Sql_MyDataSet = null;
            }
        }

        #endregion

        //Search_Component
        #region Text Changed Events


        //protected void imgbtnCode_Click(object sender, EventArgs e)
        //{
        //    //DataRow My_DataRow;
        //    //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TPickUp, txtCode.Text.Trim(), true, true, txtCode.ID, out My_DataRow);

        //    //if (My_DataRow["Code"].ToString() != "")
        //    //{
        //    //txtCode.Text = My_DataRow["Code"].ToString();
        //    //txtDescription.Text = My_DataRow["Description"].ToString();
        //    //hdfCustomerGroupID.Value = My_DataRow["ID"].ToString();
        //    ViewState["Search_From_TextChange"] = true;
        //    btnSearch_Click(sender, e);
        //    //}
        //    //else
        //    {
        //        //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
        //    }
        //}

        protected void imgbtnParentCustomerGroupCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtParentCustomerGroupCode_TextChanged(sender, e);
        }

        protected void txtParentCustomerGroupCode_TextChanged(object sender, EventArgs e)
        {
            //DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TPickUp, txtParentCustomerGroupCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtParentCustomerGroupCode.ID, out My_DataRow,
            //txtParentCustomerGroupCode.Text.Trim(), Convert.ToInt32(hdfCustomerGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerGroupID.Value), BL_Common.Common.Enum_SituationID.Two);

            ViewState["ImageButtonClicked"] = false;

            //hdfParentCustomerGroupID.Value = My_DataRow["ID"].ToString();
            //txtParentCustomerGroupCode.Text = My_DataRow["Code"].ToString();
            //txtParentCustomerGroupDescription.Text = My_DataRow["Description"].ToString();

            //if (hdfParentCustomerGroupID.Value != "")
            //{
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            //}
            //else
            //{
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtParentCustomerGroupCode);
            //}
        }

        #endregion

        #region chkIsPrimary_CheckedChanged

        protected void chkIsPrimary_CheckedChanged(object sender, EventArgs e)
        {
            //if (chkIsPrimary.Checked == true)
            //{
            //    rqfvParentCustomerGroupCode.Enabled = false;
            //    txtParentCustomerGroupCode.Text = "";
            //    txtParentCustomerGroupDescription.Text = "";
            //    hdfParentCustomerGroupID.Value = "";
            //    txtParentCustomerGroupCode.ReadOnly = true;
            //    imgbtnParentCustomerGroupCode.Enabled = false;
            //    lblParentCustomerGroupCode.Font.Bold = false;
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            //}
            //else
            //{
            //    txtParentCustomerGroupCode.ReadOnly = false;
            //    imgbtnParentCustomerGroupCode.Enabled = true;
            //    lblParentCustomerGroupCode.Font.Bold = true;
            //    rqfvParentCustomerGroupCode.Enabled = true;
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtParentCustomerGroupCode);
            //}
        }

        #endregion

        #region btnrdwinClose_Click

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
            switch (Convert.ToInt16(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.GlobalKeyPress:
                    {
                        BL_Common.Form_Common_Method.Open_Global_Page(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TPickUp);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            if (varSearchComponent_Grid.Length == 1)
                            {
                                BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);
                            }
                            else
                            {
                                BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent_Grid[2].ToString(), false);
                            }
                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TPickUp:
                                    {
                                        //if (varSearchComponent[2].ToString() == txtCode.ID.ToString())
                                        //{
                                        //    varControlArrayList.Add(hdfCustomerGroupID);
                                        //    varControlArrayList.Add(txtCode);
                                        //    varControlArrayList.Add(txtDescription);

                                        //    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                        //    if (txtCode.Text != "")
                                        //    {
                                        //        ViewState["Search_From_TextChange"] = true;
                                        //        btnSearch_Click(sender, e);
                                        //    }
                                        //    else
                                        //    {
                                        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                                        //    }
                                        //}

                                        //if (varSearchComponent[2].ToString() == txtParentCustomerGroupCode.ID.ToString())
                                        //{
                                        //    varControlArrayList.Add(hdfParentCustomerGroupID);
                                        //    varControlArrayList.Add(txtParentCustomerGroupCode);
                                        //    varControlArrayList.Add(txtParentCustomerGroupDescription);

                                        //    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                        //    if (hdfParentCustomerGroupID.Value != "")
                                        //    {
                                        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                        //    }
                                        //    else
                                        //    {
                                        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtParentCustomerGroupCode);
                                        //    }
                                        //}

                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCustomerID);
                                            varControlArrayList.Add(txtCode);
                                            varControlArrayList.Add(txtCustomerDescription);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_19, varSearchComponent.Length);
                                            if (hdfCustomerID.Value != "")
                                            {
                                                cmbCustomer_SelectedIndexChanged(null, null);
                                            }
                                            else
                                            {
                                                cmbCustomer_SelectedIndexChanged(null, null);
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                                            }
                                        }
                                        ScriptManager.RegisterStartupScript(this, this.GetType(), "SetDefault", "SelectToday_Default();", true);
                                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Radiocheck", "Radiocheck();", true);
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

        #endregion

        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void cmbCustomer_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbOffice.SelectedValue = "";

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbOffice, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, BL_Common.Common.Enum_ComboListType.Clt_Boundcode, objLogin_Information.LoginOrganizationUnitID, "", 0, objLogin_Information.LoginUserID, (hdfCustomerID.Value == "" ? "0" : hdfCustomerID.Value), 0, 2);
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Radiocheck", "Radiocheck();", true);

            int varOffice = cmbOffice.Items.Count;
            if (varOffice == 2)
            {
                cmbOffice.SelectedValue = cmbOffice.Items[1].Value;
            }
        }
        protected void cmbOU_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbOffice.SelectedValue = "";
            //cmbCustomer.SelectedValue = "";
            //cmbCustomer.Text = "";

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCustomer, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt32(cmbOU.SelectedValue == "" ? "" : cmbOU.SelectedValue), "", 0, objLogin_Information.LoginUserID, 0, 0, 1);
            //ScriptManager.RegisterStartupScript(this, this.GetType(), "Radiocheck", "Radiocheck();", true);
            ScriptManager.RegisterStartupScript(this, this.GetType(), "SetDefault", "SelectToday_Default();", true);
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Radiocheck", "Radiocheck();", true);
        }
        protected void txtCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (cmbOU.SelectedValue != "0")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "SetDefault", "SelectToday_Default();", true);
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Radiocheck", "Radiocheck();", true);
                DataRow My_DataRow;

                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning,
                    (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCode.ID, out My_DataRow,
                    (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID,
                    Convert.ToInt32(cmbOU.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbOU.SelectedValue), objLogin_Information.LoginUserID, txtCode.Text.Trim(), false, false, true, 0, 0,
                    (byte)BL_Common.Common.Enum_Auto_sd_natureofbusiness.Dental_Lab);

                hdfCustomerID.Value = My_DataRow["ID"].ToString();
                txtCode.Text = My_DataRow["Code"].ToString();
                txtCustomerDescription.Text = My_DataRow["Description"].ToString();

                ViewState["ImageButtonClicked"] = false;
                if (hdfCustomerID.Value != "")
                {
                    cmbCustomer_SelectedIndexChanged(null, null);
                }
                else
                {
                    cmbCustomer_SelectedIndexChanged(null, null);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Radiocheck", "Radiocheck();", true);
            }
            else
            {
                ajxmngr.Alert("Please Select Organization Unit.");
                hdfCustomerID.Value = "0";
                txtCustomerDescription.Text = "";
                txtCode.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbOU);
            }

        }

        protected void imgbtnCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCode_TextChanged(sender, e);
        }
    }
}