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
using System.IO;
using System.Text.RegularExpressions;

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_MCity : System.Web.UI.Page
    {
        //*** Replace PP_MCity With the your table name
        //*** Replace WS_ProductionPlanning With Your Module Name
        //*** Add Form related Message In Table.

        #region Varibles_Declaration
        const byte pconstDataSet_Table_PP_MCity = 0;
        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        int pvarDataSet_RowCounter;
        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvCode.ErrorMessage = (ViewState["PP_MCity_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvDescription.ErrorMessage = (ViewState["PP_MCity_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();

            }
            catch (Exception ex)
            {

                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                throw ex;
            }
        }

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button(((ViewState["PP_MCity_DataSet"] as DataSet) == null ? null : (ViewState["PP_MCity_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCity]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                throw ex;
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["PP_MCity_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["PP_MCity_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                throw ex;
            }
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            try
            {
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                txtCode.Text = (ViewState["PP_MCity_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCity].Rows[pvarDataSet_RowCounter]["Code"].ToString();
                txtDescription.Text = (ViewState["PP_MCity_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCity].Rows[pvarDataSet_RowCounter]["Description"].ToString();
                txtEmailId.Text = (ViewState["PP_MCity_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCity].Rows[pvarDataSet_RowCounter]["EmailID"].ToString();//adDed bY vIvEK
                txtMobileNo.Text = (ViewState["PP_MCity_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCity].Rows[pvarDataSet_RowCounter]["MobileNo"].ToString();// adDed bY vIvEK
                txtSMSFormatforJobdispatch.Text = (ViewState["PP_MCity_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCity].Rows[pvarDataSet_RowCounter]["SMSFormatForJobDispatch"].ToString();// adDed bY vIvEK
                txtSMSFormatforJobEntry.Text = (ViewState["PP_MCity_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCity].Rows[pvarDataSet_RowCounter]["SMSFormatForJobEntry"].ToString();// adDed bY vIvEK
                txtAlignerCommEmailId.Text = (ViewState["PP_MCity_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCity].Rows[pvarDataSet_RowCounter]["CC_EmailID"].ToString();
                txtAlignerCommMobileNo.Text = (ViewState["PP_MCity_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCity].Rows[pvarDataSet_RowCounter]["CC_MobileNo"].ToString();
                txtDeliveryDay.Text = (ViewState["PP_MCity_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCity].Rows[pvarDataSet_RowCounter]["Delivery_Days"].ToString();
                chkIsDeactivate.Checked = Convert.ToBoolean((ViewState["PP_MCity_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCity].Rows[pvarDataSet_RowCounter]["IsDeactivate"].ToString());
                cmbSkill.SelectedValue = (ViewState["PP_MCity_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCity].Rows[pvarDataSet_RowCounter]["SkillID"].ToString();
                txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();

                lblRecord.Text = (ViewState["PP_MCity_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCity].Rows.Count.ToString();

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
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
                Sql_MyDataSet = (DataSet)ViewState["PP_MCity_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                //*** Screen wise changes
                if ((bool)ViewState["AutomaticNumberingSystem"] == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCity].Rows[pvarDataSet_RowCounter]["Code"] = txtCode.Text.Trim();
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCity].Rows[pvarDataSet_RowCounter]["Description"] = txtDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCity].Rows[pvarDataSet_RowCounter]["EmailID"] = txtEmailId.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCity].Rows[pvarDataSet_RowCounter]["MobileNo"] = txtMobileNo.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCity].Rows[pvarDataSet_RowCounter]["SMSFormatForJobDispatch"] = txtSMSFormatforJobdispatch.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCity].Rows[pvarDataSet_RowCounter]["SMSFormatForJobEntry"] = txtSMSFormatforJobEntry.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCity].Rows[pvarDataSet_RowCounter]["CC_EmailID"] = txtAlignerCommEmailId.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCity].Rows[pvarDataSet_RowCounter]["CC_MobileNo"] = txtAlignerCommMobileNo.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCity].Rows[pvarDataSet_RowCounter]["Delivery_Days"] = txtDeliveryDay.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCity].Rows[pvarDataSet_RowCounter]["IsDeactivate"] = chkIsDeactivate.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCity].Rows[pvarDataSet_RowCounter]["SkillID"] = cmbSkill.SelectedValue;
                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                ViewState["PP_MCity_DataSet"] = Sql_MyDataSet;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCity].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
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
                //*** Screen wise changes
                txtCode.Text = "";
                txtDescription.Text = "";

                txtEmailId.Text = "";
                txtMobileNo.Text = "";
                txtAlignerCommMobileNo.Text = "";
                txtAlignerCommEmailId.Text = "";
                txtSMSFormatforJobdispatch.Text = "";
                txtSMSFormatforJobEntry.Text = "";
                txtDeliveryDay.Text = "";
                //*** Screen wise changes
                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";

                lblRecord.Text = "";
                txtRecord.Text = "";

                chkIsDeactivate.Checked = false;
                chkIsDeactivate.Enabled = false;

                cmbSkill.ClearSelection();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                Session["PP_MCity_DataAdapter"] = null;
                ViewState["PP_MCity_DataSet"] = null;

                //*** Screen wise changes set focus on first control of page.
                //$$$ If code generation setting is automatic.
                if ((bool)ViewState["AutomaticNumberingSystem"] == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                throw ex;
            }
        }

        #endregion

        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCity, txtCode, txtCode.ID, imgbtnCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCity, hlnkHelp);
        }

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCity, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_MCity_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    Set_Validator_Error_Message();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["Search_From_TextChange"] = false;

                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSkill, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_VCDial_Skill, BL_Common.Common.Enum_ComboListType.Clt_Boundid);

                    Set_Operation_Button();
                    if (SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows.Count != 0)
                    {
                        if (((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtype"] == false) && ((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtypeIsDefault"] == false))
                        {
                            rqfvCode.Enabled = false;
                            ViewState["AutomaticNumberingSystem"] = true;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                        }
                        else
                        {
                            ViewState["AutomaticNumberingSystem"] = false;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                        }
                    }

                    chkIsDeactivate.Enabled = false;

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                  



                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {

                
               
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                string varCityCode; ;
                int varError_Number = 0;
                string varMessage = "";
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                if (txtAlignerCommMobileNo.Text.Trim() == "0")
                {
                    txtAlignerCommMobileNo.Text = "";
                    ajxmngr.Alert("Please Provide Aligner Communication Team Mobile No ..!");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAlignerCommMobileNo);
                    return;
                }
                if (txtAlignerCommMobileNo.Text.Trim().Length < 10 || txtAlignerCommMobileNo.Text.Trim().Length > 10)
                {
                    txtAlignerCommMobileNo.Text = "";
                    ajxmngr.Alert("Mobile No. is not valid, Please Enter 10 Digit Mobile No.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAlignerCommMobileNo);
                    return;
                   
                }
                if (txtDeliveryDay.Text.Trim()=="0")
                {
                    txtDeliveryDay.Text = "";
                    ajxmngr.Alert("Please Provide Delivery Day.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeliveryDay);
                    return;

                }
                if (cmbSkill.SelectedValue == "0")
                {
                    cmbSkill.ClearSelection();
                    ajxmngr.Alert("Please Provide Skill.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSkill);
                    return;

                }

                try
                {
                    //$$$ If Screen is in edit mode then update record
                    if ((bool)ViewState["ScreenInEditMode"] == true)
                    {
                        pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                        if (chkIsDeactivate.Checked)
                        {
                            BL_Common.Form_Common_Method.Check_For_Employee_Mapping((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCity,
                                Convert.ToInt32((ViewState["PP_MCity_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCity].Rows[pvarDataSet_RowCounter]["CityID"].ToString()), out varMessage);

                            if (varMessage != "")
                            {
                                ajxmngr.Alert(varMessage);
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                return;
                            }
                        }

                        //*** Screen wise changes for parameters
                        varError_Number = objWS_ProductionPlanning.PP_MCity_Update(
                            Convert.ToInt32((ViewState["PP_MCity_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCity].Rows[pvarDataSet_RowCounter]["CityID"].ToString()), txtCode.Text.Trim(), txtDescription.Text.Trim(),
                            txtEmailId.Text.Trim(), txtMobileNo.Text.Trim(), txtSMSFormatforJobdispatch.Text.Trim(), (bool)ViewState["AutomaticNumberingSystem"], txtSMSFormatforJobEntry.Text.Trim(),
                            txtAlignerCommEmailId.Text.Trim(), txtAlignerCommMobileNo.Text.Trim(), Convert.ToInt32(txtDeliveryDay.Text.Trim()), chkIsDeactivate.Checked, Convert.ToInt32(cmbSkill.SelectedValue));

                        //$$$ If update into database is sucessful
                        if (varError_Number == 0)
                        {
                            //$$$ If insert into dataset is sucessful
                            if (Update_Into_DataSet() == true)
                            {
                                Set_Control_Value_From_DataSet();
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                            }
                            //$$$ If update into dataset is not sucessful
                            else
                            {
                                Clear_Page_Control();
                                Set_Operation_Button();
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                            }
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                        }
                        //$$$ If update into database is not sucessful
                        else
                        {
                            //$$$ If Unique Key Violation 
                            if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                            }
                            //$$$ If Other than Unique Key Violation 
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                            }
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);

                        }
                    }
                    //$$$ If Screen is in insert mode then insert record
                    else
                    {
                        //*** Screen wise changes for parameters
                        varError_Number = objWS_ProductionPlanning.PP_MCity_Insert(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCity, txtCode.Text.Trim(), txtDescription.Text.Trim(),
                            txtEmailId.Text.Trim(), txtMobileNo.Text.Trim(), txtSMSFormatforJobdispatch.Text.Trim(), (bool)ViewState["AutomaticNumberingSystem"], out varCityCode,
                            txtSMSFormatforJobEntry.Text.Trim(), txtAlignerCommEmailId.Text.Trim(), txtAlignerCommMobileNo.Text.Trim(),
                            Convert.ToInt32(txtDeliveryDay.Text.Trim()), Convert.ToInt32(cmbSkill.SelectedValue));

                        //$$$ If insert into database is sucessful
                        if (varError_Number == 0)
                        {
                            Clear_Page_Control();
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + varCityCode;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                        }
                        //$$$ If insert into database is not sucessful
                        else
                        {
                            //$$$ If Unique Key Violation 
                            if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                            }
                            //$$$ If Other than Unique Key Violation 
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                            }
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                        }
                    }
                }
                catch (Exception ex)
                {
                    //$$$ If Screen is in edit mode
                    if ((bool)ViewState["ScreenInEditMode"] == true)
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
                    objWS_ProductionPlanning = null;
                }
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes for parameter
                SearchResult = objWS_ProductionPlanning.PP_MCity_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCity, objLogin_Information.LoginOrganizationUnitID, txtCode.Text.Trim(), txtDescription.Text.Trim(),
                    txtEmailId.Text.Trim(), txtMobileNo.Text.Trim(), txtSMSFormatforJobdispatch.Text.Trim(), false, out Sql_MyDataSet, out SQL_MyDataAdapter, 
                    txtSMSFormatforJobEntry.Text.Trim(),
                    txtAlignerCommEmailId.Text.Trim(),
                    txtAlignerCommMobileNo.Text.Trim(),
                    Convert.ToInt32(txtDeliveryDay.Text.Trim()==""?"0": txtDeliveryDay.Text.Trim()));

                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["PP_MCity_DataSet"] = Sql_MyDataSet;
                    Session["PP_MCity_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                    ViewState["ScreenInEditMode"] = true;

                    chkIsDeactivate.Enabled = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();

                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCity].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    chkIsDeactivate.Enabled = false;

                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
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
                bool varIsExist = false;
                DataSet Sql_MyDataSet = new DataSet();

                try
                {
                    Sql_MyDataSet = (DataSet)ViewState["PP_MCity_DataSet"];

                    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCity].Rows.Count;
                    int varDeletedCityID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCity].Rows[(int)ViewState["DataSet_RowCounter"]]["CityID"].ToString());

                    objWS_ProductionPlanning.City_Station_IsExist(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCity, txtCode.Text, "", out varIsExist);
                    if (varIsExist)
                    {
                        ajxmngr.Alert("City Is Mapped With Territory And Station So Can Not Delete.");
                        return;
                    }

                    //$$$ If delete from dataset is successful
                    if (Delete_From_DataSet(Sql_MyDataSet))
                    {
                        //*** Screen wise changes for parameter
                        varError_Number = objWS_ProductionPlanning.PP_MCity_Delete(varDeletedCityID);

                        //$$$ If delete from database is successful
                        if (varError_Number == 0)
                        {
                            Sql_MyDataSet.AcceptChanges();
                            ViewState["PP_MCity_DataSet"] = Sql_MyDataSet;

                            //$$$ If only one record was present and that was deleted suceessfully.
                            if ((varTotalCount == 1) && ((int)ViewState["DataSet_RowCounter"] == BL_Common.Common.Const_On_First_Record))
                            {
                                Clear_Page_Control();
                                Set_Operation_Button();
                            }
                            else
                            {
                                //$$$ If last record was deleted and that was deleted suceessfully.
                                if (varTotalCount == ((int)ViewState["DataSet_RowCounter"] + 1))
                                {
                                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                                }
                                Set_Control_Value_From_DataSet();
                                Set_Navigate_Button();
                            }
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                        }
                        //$$$ If delete from database is not successful
                        else
                        {
                            if (varError_Number == BL_Common.Common.Const_Foreign_Key_Violation)
                            {
                                Sql_MyDataSet.RejectChanges();
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteKey]["Description"].ToString());
                            }
                            else
                            {
                                Sql_MyDataSet.RejectChanges();
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                            }
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                        }
                    }
                    //$$$ If delete from dataset is not successful
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                    }
                }
                catch (Exception ex)
                {
                    Sql_MyDataSet.RejectChanges();
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                    Sql_MyDataSet = null;
                }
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



            // calculation test start

            //double lat1 = Convert.ToDouble(txtlat1.Text);
            //double lon1 = Convert.ToDouble(txtlon1.Text);
            //double lat2 = Convert.ToDouble(txtlat2.Text);
            //double lon2 = Convert.ToDouble(txtlon2.Text);
            //char unit = Convert.ToChar(txtunit.Text);
            //double Distance = BL_Common.Common.Distance(lat1, lon1, lat2, lon2, unit);
            //txtdistance.Text = Convert.ToString(Math.Round(Distance,4));
            // calculation test end

            try
            { //$$$ If Screen in edit mode
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["PP_MCity_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCity].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        ViewState["PP_MCity_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCity].Rows.Count)
                        {
                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                        }
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();

                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCity].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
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

        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] - 1);

                Set_Control_Value_From_DataSet();
                Set_Navigate_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MovePrevious]["Description"].ToString();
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

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveNext]["Description"].ToString();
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
            try
            {
                varMoveToRecordCounter = Convert.ToInt32(txtRecord.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtRecord.Text) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= (ViewState["PP_MCity_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCity].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(txtRecord.Text) - 1;
                    Set_Control_Value_From_DataSet();
                    Set_Navigate_Button();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveDesiredRecord]["Description"].ToString();
                }
                //$$$ If provided record count information is not valid.
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TotalCountExceed]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRecord);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
        }

        protected void imgbtnCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCode_TextChanged(sender, e);
        }

        protected void txtCode_TextChanged(object sender, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["ImageButtonClicked"]) == true)
            {
                DataRow My_DataRow;
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCity, txtCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCode.ID, out My_DataRow);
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
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
            }
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            //Exit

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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCity);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);
                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCity:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(txtCode);
                                            varControlArrayList.Add(txtDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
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
                            Session[BL_Common.Common.Const_Search_Component_Session] = null;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                    }
                    break;
            }
        }
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void txtEmailId_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            string[] values = txtEmailId.Text.Trim().Split(',');
            if (values == null || values.Length == 0 || values[0] == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmailId);
                ajxmngr.Alert("Please Enter Email ID ");
                return;
            }
            
            else
            {
                for (int i = 0; i < values.Length; i++)
                {
                    string email = values[i];
                    Regex regex = new Regex(@"^([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)$");
                    Match match = regex.Match(email);
                    if (!match.Success)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmailId);
                        ajxmngr.Alert("Please Enter Valid Email ID : " + values[i]);
                        txtEmailId.Text = "";
                        return;
                    }
                    //if (BL_Common.Form_Common_Method.Email_Validation_API(values[i], objLogin_Information.MailBoxLayerApiKey) == false)
                    //{
                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmailId);
                    //    ajxmngr.Alert("Please Enter Valid Email ID : " + values[i]);
                    //    txtEmailId.Text = "";
                    //    return;
                    //}
                    //else
                    //{
                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmailId);
                    //}
                }
            }
        }
        protected void txtAlignerCommEmailId_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            string[] values = txtAlignerCommEmailId.Text.Trim().Split(',');
            if (values == null || values.Length == 0 || values[0] == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAlignerCommEmailId);
                ajxmngr.Alert("Please Enter Aligner Communication Email ID ");
                return;
            }
            else
            {
                for (int i = 0; i < values.Length; i++)
                {
                    string email = values[i];
                    Regex regex = new Regex(@"^([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)$");
                    Match match = regex.Match(email);
                    if (!match.Success)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAlignerCommEmailId);
                        ajxmngr.Alert("Please Enter Valid  Aligner Communication Email ID: " + values[i]);
                        txtAlignerCommEmailId.Text = "";
                        return;
                    }
                    //if (BL_Common.Form_Common_Method.Email_Validation_API(values[i], objLogin_Information.MailBoxLayerApiKey) == false)
                    //{
                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAlignerCommEmailId);
                    //    ajxmngr.Alert("Please Enter Valid  Aligner Communication Email ID: " + values[i]);
                    //    txtAlignerCommEmailId.Text = "";
                    //    return;
                    //}
                    //else
                    //{
                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAlignerCommEmailId);
                    //}
                }
            }
        }

    }
}

