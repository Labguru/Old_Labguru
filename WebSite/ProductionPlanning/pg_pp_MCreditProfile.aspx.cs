using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Collections;
using Telerik.Web.UI;

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_MCreditProfile : System.Web.UI.Page
    {
        #region Varibles_Declaration
        const byte pconstDataSet_Table_PP_MCreditProfile = 0;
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
                rqfvCode.ErrorMessage = (ViewState["PP_MCreditProfile_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvDescription.ErrorMessage = (ViewState["PP_MCreditProfile_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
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
                BL_Common.Form_Common_Method.Set_Navigate_Button(((ViewState["PP_MCreditProfile_DataSet"] as DataSet) == null ? null : (ViewState["PP_MCreditProfile_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCreditProfile]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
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
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["PP_MCreditProfile_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["PP_MCreditProfile_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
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
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                txtCode.Text = (ViewState["PP_MCreditProfile_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCreditProfile].Rows[pvarDataSet_RowCounter]["Code"].ToString();
                txtDescription.Text = (ViewState["PP_MCreditProfile_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCreditProfile].Rows[pvarDataSet_RowCounter]["Description"].ToString();

                rdCurrentOutstanding.Checked = Convert.ToBoolean((ViewState["PP_MCreditProfile_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCreditProfile].Rows[pvarDataSet_RowCounter]["IsCurrent"]);
                rdPhase1Outstanding.Checked = Convert.ToBoolean((ViewState["PP_MCreditProfile_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCreditProfile].Rows[pvarDataSet_RowCounter]["IsPhase1"]);
                rdPhase2Outstanding.Checked = Convert.ToBoolean((ViewState["PP_MCreditProfile_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCreditProfile].Rows[pvarDataSet_RowCounter]["IsPhase2"]);
                rdPhase3Outstanding.Checked = Convert.ToBoolean((ViewState["PP_MCreditProfile_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCreditProfile].Rows[pvarDataSet_RowCounter]["IsPhase3"]);
                rdPhase4Outstanding.Checked = Convert.ToBoolean((ViewState["PP_MCreditProfile_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCreditProfile].Rows[pvarDataSet_RowCounter]["IsPhase4"]);
                rdPhase5Outstanding.Checked = Convert.ToBoolean((ViewState["PP_MCreditProfile_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCreditProfile].Rows[pvarDataSet_RowCounter]["IsPhase5"]);
                rdPhase6Outstanding.Checked = Convert.ToBoolean((ViewState["PP_MCreditProfile_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCreditProfile].Rows[pvarDataSet_RowCounter]["IsPhase6"]);
                rdPhase7Outstanding.Checked = Convert.ToBoolean((ViewState["PP_MCreditProfile_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCreditProfile].Rows[pvarDataSet_RowCounter]["IsPhase7"]);
                //*** Screen wise changes
                txtCurrentOutstanding.Text = (ViewState["PP_MCreditProfile_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCreditProfile].Rows[pvarDataSet_RowCounter]["CurrentOutstanding"].ToString();
                txtPhase1Outstanding.Text = (ViewState["PP_MCreditProfile_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCreditProfile].Rows[pvarDataSet_RowCounter]["Phase1Outstanding"].ToString();
                txtPhase2Outstanding.Text = (ViewState["PP_MCreditProfile_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCreditProfile].Rows[pvarDataSet_RowCounter]["Phase2Outstanding"].ToString();
                txtPhase3Outstanding.Text = (ViewState["PP_MCreditProfile_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCreditProfile].Rows[pvarDataSet_RowCounter]["Phase3Outstanding"].ToString();
                txtPhase4Outstanding.Text = (ViewState["PP_MCreditProfile_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCreditProfile].Rows[pvarDataSet_RowCounter]["Phase4Outstanding"].ToString();
                txtPhase5Outstanding.Text = (ViewState["PP_MCreditProfile_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCreditProfile].Rows[pvarDataSet_RowCounter]["Phase5Outstanding"].ToString();
                txtPhase6Outstanding.Text = (ViewState["PP_MCreditProfile_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCreditProfile].Rows[pvarDataSet_RowCounter]["Phase6Outstanding"].ToString();
                txtPhase7Outstanding.Text = (ViewState["PP_MCreditProfile_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCreditProfile].Rows[pvarDataSet_RowCounter]["Phase7Outstanding"].ToString();

                lblCreatedBy.Text = (ViewState["PP_MCreditProfile_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCreditProfile].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = (ViewState["PP_MCreditProfile_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCreditProfile].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = (ViewState["PP_MCreditProfile_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCreditProfile].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModificationDate.Text = (ViewState["PP_MCreditProfile_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCreditProfile].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();

                txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord.Text = (ViewState["PP_MCreditProfile_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCreditProfile].Rows.Count.ToString();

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
                Sql_MyDataSet = (DataSet)ViewState["PP_MCreditProfile_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                //*** Screen wise changes
                if ((bool)ViewState["AutomaticNumberingSystem"] == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCreditProfile].Rows[pvarDataSet_RowCounter]["Code"] = txtCode.Text.Trim();
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCreditProfile].Rows[pvarDataSet_RowCounter]["Description"] = txtDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCreditProfile].Rows[pvarDataSet_RowCounter]["IsCurrent"] = rdCurrentOutstanding.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCreditProfile].Rows[pvarDataSet_RowCounter]["CurrentOutstanding"] = Convert.ToDecimal(txtCurrentOutstanding.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtCurrentOutstanding.Text);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCreditProfile].Rows[pvarDataSet_RowCounter]["IsPhase1"] = rdPhase1Outstanding.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCreditProfile].Rows[pvarDataSet_RowCounter]["Phase1Outstanding"] = Convert.ToDecimal(txtPhase1Outstanding.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtPhase1Outstanding.Text);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCreditProfile].Rows[pvarDataSet_RowCounter]["IsPhase2"] = rdPhase2Outstanding.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCreditProfile].Rows[pvarDataSet_RowCounter]["Phase2Outstanding"] = Convert.ToDecimal(txtPhase2Outstanding.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtPhase2Outstanding.Text);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCreditProfile].Rows[pvarDataSet_RowCounter]["IsPhase3"] = rdPhase3Outstanding.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCreditProfile].Rows[pvarDataSet_RowCounter]["Phase3Outstanding"] = Convert.ToDecimal(txtPhase3Outstanding.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtPhase3Outstanding.Text);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCreditProfile].Rows[pvarDataSet_RowCounter]["IsPhase4"] = rdPhase4Outstanding.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCreditProfile].Rows[pvarDataSet_RowCounter]["Phase4Outstanding"] = Convert.ToDecimal(txtPhase4Outstanding.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtPhase4Outstanding.Text);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCreditProfile].Rows[pvarDataSet_RowCounter]["IsPhase5"] = rdPhase5Outstanding.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCreditProfile].Rows[pvarDataSet_RowCounter]["Phase5Outstanding"] = Convert.ToDecimal(txtPhase5Outstanding.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtPhase5Outstanding.Text);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCreditProfile].Rows[pvarDataSet_RowCounter]["IsPhase6"] = rdPhase6Outstanding.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCreditProfile].Rows[pvarDataSet_RowCounter]["Phase6Outstanding"] = Convert.ToDecimal(txtPhase6Outstanding.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtPhase6Outstanding.Text);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCreditProfile].Rows[pvarDataSet_RowCounter]["IsPhase7"] = rdPhase7Outstanding.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCreditProfile].Rows[pvarDataSet_RowCounter]["Phase7Outstanding"] = Convert.ToDecimal(txtPhase7Outstanding.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtPhase7Outstanding.Text);
                //*** Screen wise changes
                Sql_MyDataSet.AcceptChanges();
                ViewState["PP_MCreditProfile_DataSet"] = Sql_MyDataSet;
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCreditProfile].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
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
            try
            {
                //*** Screen wise changes
                txtCode.Text = "";
                txtDescription.Text = "";

                rdCurrentOutstanding.Checked = true;
                txtCurrentOutstanding.Text = "";
                rdPhase1Outstanding.Checked = false;
                txtPhase1Outstanding.Text = "";
                rdPhase2Outstanding.Checked = false;
                txtPhase2Outstanding.Text = "";
                rdPhase3Outstanding.Checked = false;
                txtPhase3Outstanding.Text = "";
                rdPhase4Outstanding.Checked = false;
                txtPhase4Outstanding.Text = "";
                rdPhase5Outstanding.Checked = false;
                txtPhase5Outstanding.Text = "";
                rdPhase6Outstanding.Checked = false;
                txtPhase6Outstanding.Text = "";
                rdPhase7Outstanding.Checked = false;
                txtPhase7Outstanding.Text = "";

                //*** Screen wise changes
                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";

                lblRecord.Text = "";
                txtRecord.Text = "";

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                Session["PP_MCreditProfile_DataAdapter"] = null;
                ViewState["PP_MCreditProfile_DataSet"] = null;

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
                throw ex;
            }
        }

        #endregion

        #region Set_Component_Search_Attribute

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCreditProfile, txtCode, txtCode.ID, imgbtnCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCreditProfile, hlnkHelp);
        }

        #endregion

        #region SavingValidation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SavingValidation()
        {
            if (rdCurrentOutstanding.Checked == true && Convert.ToDecimal(txtCurrentOutstanding.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtCurrentOutstanding.Text) <= 0)
            {
                ajxmngr.Alert((ViewState["PP_MCreditProfile_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCurrentOutstanding);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            else if (rdPhase1Outstanding.Checked == true && Convert.ToDecimal(txtPhase1Outstanding.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtPhase1Outstanding.Text) <= 0)
            {
                ajxmngr.Alert((ViewState["PP_MCreditProfile_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPhase1Outstanding);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            else if (rdPhase2Outstanding.Checked == true && Convert.ToDecimal(txtPhase2Outstanding.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtPhase2Outstanding.Text) <= 0)
            {
                ajxmngr.Alert((ViewState["PP_MCreditProfile_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPhase2Outstanding);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            else if (rdPhase3Outstanding.Checked == true && Convert.ToDecimal(txtPhase3Outstanding.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtPhase3Outstanding.Text) <= 0)
            {
                ajxmngr.Alert((ViewState["PP_MCreditProfile_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPhase3Outstanding);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            else if (rdPhase4Outstanding.Checked == true && Convert.ToDecimal(txtPhase4Outstanding.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtPhase4Outstanding.Text) <= 0)
            {
                ajxmngr.Alert((ViewState["PP_MCreditProfile_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPhase4Outstanding);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            else if (rdPhase5Outstanding.Checked == true && Convert.ToDecimal(txtPhase5Outstanding.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtPhase5Outstanding.Text) <= 0)
            {
                ajxmngr.Alert((ViewState["PP_MCreditProfile_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPhase5Outstanding);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            else if (rdPhase6Outstanding.Checked == true && Convert.ToDecimal(txtPhase6Outstanding.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtPhase6Outstanding.Text) <= 0)
            {
                ajxmngr.Alert((ViewState["PP_MCreditProfile_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPhase6Outstanding);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            else if (rdPhase7Outstanding.Checked == true && Convert.ToDecimal(txtPhase7Outstanding.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtPhase7Outstanding.Text) <= 0)
            {
                ajxmngr.Alert((ViewState["PP_MCreditProfile_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPhase7Outstanding);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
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
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCreditProfile, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_MCreditProfile_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["Search_From_TextChange"] = false;

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                    rdCurrentOutstanding.Checked = true;
                    Set_Validator_Error_Message();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Operation_Button();
                    if (SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows.Count != 0)
                    {
                        if (((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtype"] == false) && ((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtypeIsDefault"] == false))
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

                }
                catch(Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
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

                string varCreditProfileCode;
                int varError_Number = 0;

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                if (SavingValidation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    try
                    {
                        //$$$ If Screen is in edit mode then update record
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                            //*** Screen wise changes for parameters
                            varError_Number = objWS_ProductionPlanning.PP_MCreditProfile_Update(Convert.ToInt32((ViewState["PP_MCreditProfile_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCreditProfile].Rows[pvarDataSet_RowCounter]["CreditProfileID"].ToString()), txtCode.Text.Trim(), txtDescription.Text.Trim(),
                                rdCurrentOutstanding.Checked, Convert.ToDecimal(txtCurrentOutstanding.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtCurrentOutstanding.Text),
                                rdPhase1Outstanding.Checked, Convert.ToDecimal(txtPhase1Outstanding.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtPhase1Outstanding.Text),
                                rdPhase2Outstanding.Checked, Convert.ToDecimal(txtPhase2Outstanding.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtPhase2Outstanding.Text),
                                rdPhase3Outstanding.Checked, Convert.ToDecimal(txtPhase3Outstanding.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtPhase3Outstanding.Text),
                                rdPhase4Outstanding.Checked, Convert.ToDecimal(txtPhase4Outstanding.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtPhase4Outstanding.Text),
                                rdPhase5Outstanding.Checked, Convert.ToDecimal(txtPhase5Outstanding.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtPhase5Outstanding.Text),
                                rdPhase6Outstanding.Checked, Convert.ToDecimal(txtPhase6Outstanding.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtPhase6Outstanding.Text),
                                rdPhase7Outstanding.Checked, Convert.ToDecimal(txtPhase7Outstanding.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtPhase7Outstanding.Text),
                                objLogin_Information.LoginUserID, (bool)ViewState["AutomaticNumberingSystem"]);

                            //$$$ If update into database is sucessful
                            if (varError_Number == 0)
                            {
                                //$$$ If insert into dataset is sucessful
                                if (Update_Into_DataSet() == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                }
                                //$$$ If update into dataset is not sucessful
                                else
                                {
                                    Clear_Page_Control();
                                    Set_Operation_Button();
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                }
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
                            varError_Number = objWS_ProductionPlanning.PP_MCreditProfile_Insert(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCreditProfile, objLogin_Information.LoginLanguageID, txtCode.Text.Trim(), txtDescription.Text.Trim(),
                                rdCurrentOutstanding.Checked, Convert.ToDecimal(txtCurrentOutstanding.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtCurrentOutstanding.Text),
                                rdPhase1Outstanding.Checked, Convert.ToDecimal(txtPhase1Outstanding.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtPhase1Outstanding.Text),
                                rdPhase2Outstanding.Checked, Convert.ToDecimal(txtPhase2Outstanding.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtPhase2Outstanding.Text),
                                rdPhase3Outstanding.Checked, Convert.ToDecimal(txtPhase3Outstanding.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtPhase3Outstanding.Text),
                                rdPhase4Outstanding.Checked, Convert.ToDecimal(txtPhase4Outstanding.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtPhase4Outstanding.Text),
                                rdPhase5Outstanding.Checked, Convert.ToDecimal(txtPhase5Outstanding.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtPhase5Outstanding.Text),
                                rdPhase6Outstanding.Checked, Convert.ToDecimal(txtPhase6Outstanding.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtPhase6Outstanding.Text),
                                rdPhase7Outstanding.Checked, Convert.ToDecimal(txtPhase7Outstanding.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtPhase7Outstanding.Text),
                                objLogin_Information.LoginUserID, objLogin_Information.LoginUserID, (bool)ViewState["AutomaticNumberingSystem"], out varCreditProfileCode);

                            //$$$ If insert into database is sucessful
                            if (varError_Number == 0)
                            {
                                Clear_Page_Control();
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + varCreditProfileCode;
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
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_ProductionPlanning.PP_MCreditProfile_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCreditProfile, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, txtCode.Text.Trim(), txtDescription.Text.Trim(), false, out Sql_MyDataSet, out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {
                    SearchResult = objWS_ProductionPlanning.PP_MCreditProfile_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCreditProfile, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, txtCode.Text.Trim(), txtDescription.Text.Trim(), false, out  Sql_MyDataSet, out SQL_MyDataAdapter);
                }
                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["PP_MCreditProfile_DataSet"] = Sql_MyDataSet;
                    Session["PP_MCreditProfile_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();

                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCreditProfile].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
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
                DataSet Sql_MyDataSet = new DataSet();

                try
                {
                    Sql_MyDataSet = (DataSet)ViewState["PP_MCreditProfile_DataSet"];

                    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCreditProfile].Rows.Count;
                    int varDeletedCreditProfileID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCreditProfile].Rows[(int)ViewState["DataSet_RowCounter"]]["CreditProfileID"].ToString());

                    //$$$ If delete from dataset is successful
                    if (Delete_From_DataSet(Sql_MyDataSet))
                    {
                        //*** Screen wise changes for parameter
                        varError_Number = objWS_ProductionPlanning.PP_MCreditProfile_Delete(varDeletedCreditProfileID);

                        //$$$ If delete from database is successful
                        if (varError_Number == 0)
                        {
                            Sql_MyDataSet.AcceptChanges();
                            ViewState["PP_MCreditProfile_DataSet"] = Sql_MyDataSet;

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

            try
            { //$$$ If Screen in edit mode
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["PP_MCreditProfile_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCreditProfile].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        ViewState["PP_MCreditProfile_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCreditProfile].Rows.Count)
                        {
                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                        }
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();

                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCreditProfile].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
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
                if (((varMoveToRecordCounter + 1) <= (ViewState["PP_MCreditProfile_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCreditProfile].Rows.Count) && ((varMoveToRecordCounter) >= 0))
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

        protected void txtCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCreditProfile, txtCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCode.ID, out My_DataRow);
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

        protected void imgbtnCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCode_TextChanged(sender, e);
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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCreditProfile);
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
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCreditProfile:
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

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

    }
}
