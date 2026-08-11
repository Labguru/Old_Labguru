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

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_MDepartment : System.Web.UI.Page
    {
        //*** Replace PP_MDepartment With the your table name
        //*** Replace WS_ProductionPlanning With Your Module Name
        //*** Add Form related Message In Table.

        #region Varibles_Declaration

        const byte pconstDataSet_Table_PP_MDepartment = 0;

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
                rqfvCode.ErrorMessage = (ViewState["PP_MDepartment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvDescription.ErrorMessage = (ViewState["PP_MDepartment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvDepartmentType.ErrorMessage = ("Please Select Department Type.");
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ErrorMsgSettingProblem]["Description"].ToString());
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
                BL_Common.Form_Common_Method.Set_Navigate_Button(((ViewState["PP_MDepartment_DataSet"] as DataSet) == null ? null : (ViewState["PP_MDepartment_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MDepartment]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NavigationButtonSettingProblem]["Description"].ToString());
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
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["PP_MDepartment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["PP_MDepartment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString());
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
                hdfDepartmentID.Value = (ViewState["PP_MDepartment_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MDepartment].Rows[pvarDataSet_RowCounter]["DepartmentID"].ToString();
                txtCode.Text = (ViewState["PP_MDepartment_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MDepartment].Rows[pvarDataSet_RowCounter]["Code"].ToString();
                txtDescription.Text = (ViewState["PP_MDepartment_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MDepartment].Rows[pvarDataSet_RowCounter]["Description"].ToString();
                txtRemark.Text = (ViewState["PP_MDepartment_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MDepartment].Rows[pvarDataSet_RowCounter]["Remark"].ToString();
                txtSequenceNo.Text = (ViewState["PP_MDepartment_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MDepartment].Rows[pvarDataSet_RowCounter]["SequenceNumber"].ToString();
                
                //*** Screen wise changes

                hdfParentDepartmentID.Value = (ViewState["PP_MDepartment_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MDepartment].Rows[pvarDataSet_RowCounter]["ParentDepartmentID"].ToString();
                txtParentDepartmentCode.Text = (ViewState["PP_MDepartment_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MDepartment].Rows[pvarDataSet_RowCounter]["ParentDepartmentCode"].ToString();
                txtParentDepartmentDescription.Text = (ViewState["PP_MDepartment_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MDepartment].Rows[pvarDataSet_RowCounter]["ParentDepartment"].ToString();

                chkIsParent.Checked = Convert.ToBoolean((ViewState["PP_MDepartment_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MDepartment].Rows[pvarDataSet_RowCounter]["IsParent"].ToString());
                chkIsMandatory.Checked = Convert.ToBoolean((ViewState["PP_MDepartment_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MDepartment].Rows[pvarDataSet_RowCounter]["IsMandatory"].ToString());
                cmbDepartmentType.SelectedValue = (ViewState["PP_MDepartment_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MDepartment].Rows[pvarDataSet_RowCounter]["DepartmentTypeID"].ToString();
                lblCreatedBy.Text = (ViewState["PP_MDepartment_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MDepartment].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = (ViewState["PP_MDepartment_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MDepartment].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = (ViewState["PP_MDepartment_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MDepartment].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModificationDate.Text = (ViewState["PP_MDepartment_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MDepartment].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();
                chkIsDeactivate.Checked = Convert.ToBoolean((ViewState["PP_MDepartment_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MDepartment].Rows[pvarDataSet_RowCounter]["IsDeactivate"].ToString());

                if ((Convert.ToInt32(cmbDepartmentType.SelectedValue)) == 2)
                {
                    chkIsMandatory.Enabled = false;
                    chkIsMandatory.Checked = false;
                }
                else
                {
                    chkIsMandatory.Enabled = true;
                }

                if (chkIsParent.Checked == true)
                {
                    rqfvParentDepartmentCode.Enabled = false;
                    txtParentDepartmentCode.Text = "";
                    txtParentDepartmentDescription.Text = "";
                    hdfParentDepartmentID.Value = "";
                    txtParentDepartmentCode.ReadOnly = true;
                    imgbtnParentDepartmentCode.Enabled = false;
                    lblParentDepartmentCode.Font.Bold = false;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
                else
                {
                    txtParentDepartmentCode.ReadOnly = false;
                    imgbtnParentDepartmentCode.Enabled = true;
                    lblParentDepartmentCode.Font.Bold = true;
                    rqfvParentDepartmentCode.Enabled = true;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtParentDepartmentCode);
                }

                txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord.Text = (ViewState["PP_MDepartment_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MDepartment].Rows.Count.ToString();

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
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
                Sql_MyDataSet = (DataSet)ViewState["PP_MDepartment_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                if ((bool)ViewState["AutomaticNumberingSystem"] == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MDepartment].Rows[pvarDataSet_RowCounter]["Code"] = txtCode.Text.Trim();
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MDepartment].Rows[pvarDataSet_RowCounter]["DepartmentID"] = hdfDepartmentID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MDepartment].Rows[pvarDataSet_RowCounter]["Description"] = txtDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MDepartment].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemark.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MDepartment].Rows[pvarDataSet_RowCounter]["ParentDepartmentID"] = hdfParentDepartmentID.Value == "" ? "0" : hdfParentDepartmentID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MDepartment].Rows[pvarDataSet_RowCounter]["ParentDepartmentCode"] = txtParentDepartmentCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MDepartment].Rows[pvarDataSet_RowCounter]["ParentDepartment"] = txtParentDepartmentDescription.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MDepartment].Rows[pvarDataSet_RowCounter]["IsParent"] = chkIsParent.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MDepartment].Rows[pvarDataSet_RowCounter]["IsMandatory"] = chkIsMandatory.Checked;


                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MDepartment].Rows[pvarDataSet_RowCounter]["DepartmentTypeID"] = cmbDepartmentType.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MDepartment].Rows[pvarDataSet_RowCounter]["SequenceNumber"] = txtSequenceNo.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MDepartment].Rows[pvarDataSet_RowCounter]["IsDeactivate"] = chkIsDeactivate.Checked;

                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                ViewState["PP_MDepartment_DataSet"] = Sql_MyDataSet;
            }
            catch(Exception a)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MDepartment].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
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
                txtRemark.Text = "";
                hdfDepartmentID.Value = "";

                txtParentDepartmentCode.Text = "";
                txtParentDepartmentDescription.Text = "";
                hdfParentDepartmentID.Value = "";
                //*** Screen wise changes
                cmbDepartmentType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";
                txtSequenceNo.Text = "";
                chkIsParent.Checked = false;

                chkIsDeactivate.Checked = false;
                chkIsDeactivate.Enabled = false;

                if ((Convert.ToInt32(cmbDepartmentType.SelectedValue)) == 0)
                {
                    chkIsMandatory.Checked = false;
                }
                else
                {
                    if ((Convert.ToInt32(cmbDepartmentType.SelectedValue)) == 2)
                    {
                        chkIsMandatory.Enabled = false;
                        chkIsMandatory.Checked = false;
                    }
                    else
                    {
                        chkIsMandatory.Enabled = true;
                    }
                }
                lblRecord.Text = "";
                txtRecord.Text = "";
                if (chkIsParent.Checked == true)
                {
                    rqfvParentDepartmentCode.Enabled = false;
                    txtParentDepartmentCode.Text = "";
                    txtParentDepartmentDescription.Text = "";
                    hdfParentDepartmentID.Value = "";
                    txtParentDepartmentCode.ReadOnly = true;
                    imgbtnParentDepartmentCode.Enabled = false;
                    lblParentDepartmentCode.Font.Bold = false;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
                else
                {
                    txtParentDepartmentCode.ReadOnly = false;
                    imgbtnParentDepartmentCode.Enabled = true;
                    lblParentDepartmentCode.Font.Bold = true;
                    rqfvParentDepartmentCode.Enabled = true;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtParentDepartmentCode);
                }
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Session["PP_MDepartment_DataAdapter"] = null;
                ViewState["PP_MDepartment_DataSet"] = null;

                //*** Screen wise changes set focus on first control of page.
                //$$$ If code generation setting is automatic.
                if (((bool)ViewState["AutomaticNumberingSystem"]) == true)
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
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                throw ex;
            }
        }

        #endregion

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MDepartment, txtCode, txtCode.ID, imgbtnCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_MDepartment, hlnkHelp);
        }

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
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_MDepartment, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_MDepartment_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    Set_Validator_Error_Message();

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["Search_From_TextChange"] = false;                    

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
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDepartmentType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MDepartmentType, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MDepartment, txtParentDepartmentCode, txtParentDepartmentCode.ID, imgbtnParentDepartmentCode.ID, "", 0, "");
                    if (chkIsParent.Checked == true)
                    {
                        rqfvParentDepartmentCode.Enabled = false;
                        txtParentDepartmentCode.Text = "";
                        txtParentDepartmentDescription.Text = "";
                        hdfParentDepartmentID.Value = "";
                        txtParentDepartmentCode.ReadOnly = true;
                        imgbtnParentDepartmentCode.Enabled = false;
                        lblParentDepartmentCode.Font.Bold = false;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    }
                    else
                    {
                        txtParentDepartmentCode.ReadOnly = false;
                        imgbtnParentDepartmentCode.Enabled = true;
                        lblParentDepartmentCode.Font.Bold = true;
                        rqfvParentDepartmentCode.Enabled = true;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtParentDepartmentCode);
                    }

                    chkIsDeactivate.Enabled = false;

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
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

                string varDepartmentCode;
                int varError_Number = 0;
                string varMessage = "";

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {

                    if (objWS_ProductionPlanning.Check_SequenceNumber_repeat_In_Depatrment(Convert.ToInt32(txtSequenceNo.Text.Trim())) == true && (bool)ViewState["ScreenInEditMode"] == false)
                    {
                        ajxmngr.Alert("Sequence no. Already Exist For Other Department");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSequenceNo);
                        return;
                    }
                    //$$$ If Screen is in edit mode then update record
                    if ((bool)ViewState["ScreenInEditMode"] == true)
                    {
                        pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                        if (chkIsDeactivate.Checked)
                        {
                            BL_Common.Form_Common_Method.Check_For_Employee_Mapping((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MDepartment,
                                Convert.ToInt32((ViewState["PP_MDepartment_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MDepartment].Rows[pvarDataSet_RowCounter]["DepartmentID"].ToString()), out varMessage);

                            if (varMessage != "")
                            {
                                ajxmngr.Alert(varMessage);
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                return;
                            }
                        }

                        //*** Screen wise changes for parameters
                        varError_Number = objWS_ProductionPlanning.PP_MDepartment_Update(
                            Convert.ToInt32((ViewState["PP_MDepartment_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MDepartment].Rows[pvarDataSet_RowCounter]["DepartmentID"].ToString()), txtCode.Text.Trim(), txtDescription.Text.Trim(), txtRemark.Text.Trim(), objLogin_Information.LoginUserID, (bool)ViewState["AutomaticNumberingSystem"], chkIsParent.Checked, Convert.ToInt32(hdfParentDepartmentID.Value == "" ? "0" : hdfParentDepartmentID.Value),
                            Convert.ToInt32(cmbDepartmentType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDepartmentType.SelectedValue),chkIsMandatory.Checked,
                             Convert.ToInt32(txtSequenceNo.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtSequenceNo.Text.Trim()), chkIsDeactivate.Checked);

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
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);

                            }
                        }
                        //$$$ If update into database is not sucessful
                        else
                        {
                            //$$$ If Unique Key Violation 
                            if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);

                            }
                            //$$$ If Other than Unique Key Violation 
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);

                            }
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                        }
                    }
                    //$$$ If Screen is in insert mode then insert record
                    else
                    {
                        //*** Screen wise changes for parameters
                        varError_Number = objWS_ProductionPlanning.PP_MDepartment_Insert(BL_Common.Common.Enum_SoftwareSubComponent.PP_MDepartment, objLogin_Information.LoginLanguageID, txtCode.Text.Trim(), txtDescription.Text.Trim(), txtRemark.Text.Trim(), objLogin_Information.LoginUserID, objLogin_Information.LoginUserID, (bool)ViewState["AutomaticNumberingSystem"], out varDepartmentCode, chkIsParent.Checked, Convert.ToInt32(hdfParentDepartmentID.Value == "" ? "0" : hdfParentDepartmentID.Value),
                            Convert.ToInt32(cmbDepartmentType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDepartmentType.SelectedValue), chkIsMandatory.Checked,
                            Convert.ToInt32(txtSequenceNo.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtSequenceNo.Text.Trim()));

                        //$$$ If insert into database is sucessful
                        if (varError_Number == 0)
                        {
                            Clear_Page_Control();
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + varDepartmentCode;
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
                catch
                {
                    //$$$ If Screen is in edit mode
                    if ((bool)ViewState["ScreenInEditMode"] == true)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);

                    }
                    //$$$ If Screen is in insert mode
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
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
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchReasult;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes for parameter
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchReasult = objWS_ProductionPlanning.PP_MDepartment_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_MDepartment, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, txtCode.Text.Trim(), txtDescription.Text.Trim(), "", false, out Sql_MyDataSet, out SQL_MyDataAdapter, 0, 0, Convert.ToInt32(cmbDepartmentType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDepartmentType.SelectedValue));
                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {
                    SearchReasult = objWS_ProductionPlanning.PP_MDepartment_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_MDepartment, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, txtCode.Text.Trim(), txtDescription.Text.Trim(), txtRemark.Text.Trim(), false, out Sql_MyDataSet, out SQL_MyDataAdapter, 0, 0, Convert.ToInt32(cmbDepartmentType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDepartmentType.SelectedValue));
                }
                //$$$ If in search system found records
                if (SearchReasult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["PP_MDepartment_DataSet"] = Sql_MyDataSet;
                    Session["PP_MDepartment_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;

                    ViewState["ScreenInEditMode"] = true;

                    chkIsDeactivate.Enabled = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();

                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MDepartment].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    chkIsDeactivate.Enabled = false;

                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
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
                    Sql_MyDataSet = (DataSet)ViewState["PP_MDepartment_DataSet"];

                    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MDepartment].Rows.Count;
                    int varDeletedDepartmentID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MDepartment].Rows[(int)ViewState["DataSet_RowCounter"]]["DepartmentID"].ToString());

                    //$$$ If delete from dataset is successful
                    if (Delete_From_DataSet(Sql_MyDataSet))
                    {
                        //*** Screen wise changes for parameter
                        varError_Number = objWS_ProductionPlanning.PP_MDepartment_Delete(varDeletedDepartmentID);

                        //$$$ If delete from database is successful
                        if (varError_Number == 0)
                        {
                            Sql_MyDataSet.AcceptChanges();
                            ViewState["PP_MDepartment_DataSet"] = Sql_MyDataSet;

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
                catch
                {
                    Sql_MyDataSet.RejectChanges();
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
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
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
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
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["PP_MDepartment_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MDepartment].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        ViewState["PP_MDepartment_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MDepartment].Rows.Count)
                        {
                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                        }
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();

                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MDepartment].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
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
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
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
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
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
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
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
                if (((varMoveToRecordCounter + 1) <= (ViewState["PP_MDepartment_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MDepartment].Rows.Count) && ((varMoveToRecordCounter) >= 0))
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
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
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
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MDepartment, txtCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["Code"].ToString() != "")
            {
                hdfDepartmentID.Value = My_DataRow["ID"].ToString();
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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MDepartment);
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
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MDepartment:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfDepartmentID);
                                            varControlArrayList.Add(txtCode);
                                            varControlArrayList.Add(txtDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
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
                                        if (varSearchComponent[2].ToString() == txtParentDepartmentCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfParentDepartmentID);
                                            varControlArrayList.Add(txtParentDepartmentCode);
                                            varControlArrayList.Add(txtParentDepartmentDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfParentDepartmentID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtParentDepartmentCode);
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
        protected void imgbtnParentDepartmentCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtParentDepartmentCode_TextChanged(sender, e);
        }

        protected void txtParentDepartmentCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MDepartment, txtParentDepartmentCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtParentDepartmentCode.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MDepartment, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID,
                txtParentDepartmentCode.Text.Trim(), "", "", false, Convert.ToInt32(hdfDepartmentID.Value == "" ? "0" : hdfDepartmentID.Value), 1,0);

            ViewState["ImageButtonClicked"] = false;
            hdfParentDepartmentID.Value = My_DataRow["ID"].ToString();
            txtParentDepartmentCode.Text = My_DataRow["Code"].ToString();
            txtParentDepartmentDescription.Text = My_DataRow["Description"].ToString();

            if (hdfParentDepartmentID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtParentDepartmentCode);
            }
        }
        protected void chkIsParent_CheckedChanged(object sender, EventArgs e)
        {
            if (chkIsParent.Checked == true)
            {
                rqfvParentDepartmentCode.Enabled = false;
                txtParentDepartmentCode.Text = "";
                txtParentDepartmentDescription.Text = "";
                hdfParentDepartmentID.Value = "";
                txtParentDepartmentCode.ReadOnly = true;
                imgbtnParentDepartmentCode.Enabled = false;
                lblParentDepartmentCode.Font.Bold = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
            else
            {
                txtParentDepartmentCode.ReadOnly = false;
                imgbtnParentDepartmentCode.Enabled = true;
                lblParentDepartmentCode.Font.Bold = true;
                rqfvParentDepartmentCode.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtParentDepartmentCode);
            }
        }



        protected void cmbDepartmentType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if ((Convert.ToInt32(cmbDepartmentType.SelectedValue)) == 0)
            {               
                chkIsMandatory.Checked = false;
            }
            else
            {
                if ((Convert.ToInt32(cmbDepartmentType.SelectedValue)) == 2)
                {
                    chkIsMandatory.Enabled = false;
                    chkIsMandatory.Checked = false;
                }
                else
                {
                    chkIsMandatory.Enabled = true;
                }
            }
        }
       
    }
}
