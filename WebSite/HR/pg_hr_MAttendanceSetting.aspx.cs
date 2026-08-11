using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;


namespace DentaSoft.HR
{
    public partial class pg_hr_MAttendanceSetting : System.Web.UI.Page
    {
        //*** Replace HR_MAttendanceSetting With the your table name
        //*** Replace WS_HR With Your Module Name 
        //*** Add Form related Message In Table.
        #region Varibles_Declaration

        const byte pconstDataSet_Table_AttendanceSetting = 0;

        //*** Changes required if module is different
        WS_MetaCube.WS_HR objWS_HR;

        int pvarDataSet_RowCounter;
        
        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvCode.ErrorMessage = (Session["HR_MAttendanceSetting_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvDescription.ErrorMessage = (Session["HR_MAttendanceSetting_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvSalaryCalculation.ErrorMessage = (Session["HR_MAttendanceSetting_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvAttendanceType.ErrorMessage = (Session["HR_MAttendanceSetting_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvOverTimeForDayAttendance.ErrorMessage = (Session["HR_MAttendanceSetting_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                rqfvAllotmentType.ErrorMessage = (Session["HR_MAttendanceSetting_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                rqfvSalaryCalendarDays.ErrorMessage = (Session["HR_MAttendanceSetting_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString();       
                
                //$$$ If code generation setting is automatic.
                if ((bool)ViewState["AutomaticNumberingSystem"] == true)
                {
                    rqfvCode.Enabled = false;
                }
                //*** Screen wise changes
            }
            catch(Exception ex)
            {
                
                

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString();
                
                throw ex;
            }
        }

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button(((Session["HR_MAttendanceSetting_DataSet"] as DataSet)==null?null:(Session["HR_MAttendanceSetting_DataSet"] as DataSet).Tables[pconstDataSet_Table_AttendanceSetting]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
            }
            catch(Exception ex)
            {
                
                

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString();

                
                throw ex;
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr,(Session["HR_MAttendanceSetting_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["HR_MAttendanceSetting_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
                Set_Navigate_Button();
            }
            catch(Exception ex)
            {
                
                

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString();

                
                throw ex;
            }
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (DataSet)Session["HR_MAttendanceSetting_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                txtCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_AttendanceSetting].Rows[pvarDataSet_RowCounter]["Code"].ToString();
                txtDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_AttendanceSetting].Rows[pvarDataSet_RowCounter]["Description"].ToString();
                cmbSalaryCalculation.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_AttendanceSetting].Rows[pvarDataSet_RowCounter]["SalaryCalculationID"].ToString();
                cmbAttendanceType.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_AttendanceSetting].Rows[pvarDataSet_RowCounter]["AttendanceTypeID"].ToString();
                cmbOverTimeForDayAttendance.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_AttendanceSetting].Rows[pvarDataSet_RowCounter]["OverTimeForDayAttendanceID"].ToString();
                cmbAllotmentType.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_AttendanceSetting].Rows[pvarDataSet_RowCounter]["AllotmentTypeID"].ToString();
                cmbSalaryCalendarDays.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_AttendanceSetting].Rows[pvarDataSet_RowCounter]["SalaryCalendarDaysID"].ToString();
                //*** Screen wise changes

                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_AttendanceSetting].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_AttendanceSetting].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_AttendanceSetting].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModificationDate.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_AttendanceSetting].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();

                txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_AttendanceSetting].Rows.Count.ToString();
            }
            catch(Exception ex)
            {
                
                
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString();

                
                throw ex;
            }
            finally
            {
                Sql_MyDataSet = null;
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
                Sql_MyDataSet = (DataSet)Session["HR_MAttendanceSetting_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                Sql_MyDataSet.Tables[pconstDataSet_Table_AttendanceSetting].Rows[pvarDataSet_RowCounter]["Code"] = txtCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_AttendanceSetting].Rows[pvarDataSet_RowCounter]["Description"] = txtDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_AttendanceSetting].Rows[pvarDataSet_RowCounter]["SalaryCalculationID"] = cmbSalaryCalculation.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_AttendanceSetting].Rows[pvarDataSet_RowCounter]["AttendanceTypeID"] = cmbAttendanceType.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_AttendanceSetting].Rows[pvarDataSet_RowCounter]["OverTimeForDayAttendanceID"] = cmbOverTimeForDayAttendance.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_AttendanceSetting].Rows[pvarDataSet_RowCounter]["AllotmentTypeID"] = cmbAllotmentType.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_AttendanceSetting].Rows[pvarDataSet_RowCounter]["SalaryCalendarDaysID"] = cmbSalaryCalendarDays.SelectedValue;
                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                Session["HR_MAttendanceSetting_DataSet"] = Sql_MyDataSet;
            }
            catch
            {
                
                

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString();
                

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
                Sql_MyDataSet.Tables[pconstDataSet_Table_AttendanceSetting].Rows[pvarDataSet_RowCounter].Delete();
            }
            catch
            {
                
                

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString();

                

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
                cmbSalaryCalculation.Text = "";
                cmbAttendanceType.Text = "";
                cmbOverTimeForDayAttendance.Text = "";
                cmbAllotmentType.Text = "";
                cmbSalaryCalendarDays.Text = "";
                //*** Screen wise changes

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";

                lblRecord.Text = "";
                txtRecord.Text = "";

                
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Session["HR_MAttendanceSetting_DataAdapter"] = null;
                Session["HR_MAttendanceSetting_DataSet"] = null;

                //*** Screen wise changes set focus on first control of page.
                //$$$ If code generation setting is automatic.
                if ((bool)ViewState["AutomaticNumberingSystem"] == true)
                {
                    txtCode.ReadOnly = true;
                    txtDescription.Focus();
                }
                else
                {
                    txtCode.Focus();
                }
            }
            catch 
            {
                
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString();
            }
            finally
            {
                
            }
        }

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {   
                //objWS_HR = new MetaCube.WebRef_Ctrl.WS_HR();
                objWS_HR = new WS_MetaCube.WS_HR();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                

                try
                {
                    
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_HR.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.HR_MAttendanceSetting, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["HR_MAttendanceSetting_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    Fill_Combo();
                    if (((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtype"] == false) && ((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtypeIsDefault"] == false))
                    {
                        ViewState["AutomaticNumberingSystem"] = true;
                    }
                    else
                    {
                        ViewState["AutomaticNumberingSystem"] = false;
                    }

                    Set_Validator_Error_Message();

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;

                    Set_Operation_Button();

                    //*** Screen wise changes set focus on first control of page.
                    //$$$ If code generation setting is automatic.
                    if ((bool)ViewState["AutomaticNumberingSystem"] == true)
                    {
                        txtCode.ReadOnly = true;
                        txtDescription.Focus();
                    }
                    else
                    {
                        txtCode.Focus();
                    }
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch
                {
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString();
                }
                finally
                {
                    objWS_HR = null;
                    
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            //objWS_HR = new MetaCube.WebRef_WS_HR();
            objWS_HR = new WS_MetaCube.WS_HR();
            

            string varAttendanceSettingCode;
            int varError_Number = 0;

            try
            {
                

                //$$$ If Screen is in edit mode then update record
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    DataSet Sql_MyDataSet = new DataSet();
                    Sql_MyDataSet = (DataSet)Session["HR_MAttendanceSetting_DataSet"];

                    pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                    //*** Screen wise changes for parameters
                    varError_Number = objWS_HR.HR_MAttendanceSetting_Update((int)Sql_MyDataSet.Tables[pconstDataSet_Table_AttendanceSetting].Rows[pvarDataSet_RowCounter]["AttendanceSettingID"], txtCode.Text.Trim(), txtDescription.Text.Trim(), Convert.ToByte(cmbSalaryCalculation.SelectedValue), Convert.ToByte(cmbAttendanceType.SelectedValue), Convert.ToByte(cmbOverTimeForDayAttendance.SelectedValue), Convert.ToByte(cmbAllotmentType.SelectedValue), Convert.ToByte(cmbSalaryCalendarDays.SelectedValue), (bool)ViewState["AutomaticNumberingSystem"]);

                    Sql_MyDataSet = null;

                    //$$$ If update into database is sucessful
                    if (varError_Number == 0)
                    {
                        //$$$ If insert into dataset is sucessful
                        if (Update_Into_DataSet())
                        {
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                        }
                        //$$$ If update into dataset is not sucessful
                        else
                        {
                            Clear_Page_Control();
                            Set_Operation_Button();

                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString();
                        }
                    }
                    //$$$ If update into database is not sucessful
                    else
                    {
                        //$$$ If Unique Key Violation 
                        if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                        {
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString();
                        }
                        //$$$ If Other than Unique Key Violation 
                        else
                        {
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString();
                        }
                    }
                }
                //$$$ If Screen is in insert mode then inseert record
                else
                {
                    //*** Screen wise changes for parameters
                    varError_Number = objWS_HR.HR_MAttendanceSetting_Insert(txtCode.Text.Trim(), txtDescription.Text.Trim(), Convert.ToByte(cmbSalaryCalculation.SelectedValue), Convert.ToByte(cmbAttendanceType.SelectedValue), Convert.ToByte(cmbOverTimeForDayAttendance.SelectedValue), Convert.ToByte(cmbAllotmentType.SelectedValue), Convert.ToByte(cmbSalaryCalendarDays.SelectedValue), (bool)ViewState["AutomaticNumberingSystem"], out varAttendanceSettingCode);

                    //$$$ If insert into database is sucessful
                    if (varError_Number == 0)
                    {
                        Clear_Page_Control();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + varAttendanceSettingCode;
                    }
                    //$$$ If insert into database is not sucessful
                    else
                    {
                        //$$$ If Unique Key Violation 
                        if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                        {
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString();
                        }
                        //$$$ If Other than Unique Key Violation 
                        else
                        {
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString();
                        }
                    }
                }
            }
            catch
            {
                //$$$ If Screen is in edit mode
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString();
                }
                //$$$ If Screen is in insert mode
                else
                {
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString(); 
                }
            }
            finally
            {
                objWS_HR = null;
                
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            objWS_HR = new WS_MetaCube.WS_HR();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            

            try
            {
                

                //*** Screen wise changes for parameter
                Sql_MyDataSet = objWS_HR.HR_MAttendanceSetting_Search(txtCode.Text.Trim(), txtDescription.Text.Trim(), Convert.ToByte(cmbSalaryCalculation.SelectedValue), Convert.ToByte(cmbAttendanceType.SelectedValue), Convert.ToByte(cmbOverTimeForDayAttendance.SelectedValue), Convert.ToByte(cmbAllotmentType.SelectedValue), Convert.ToByte(cmbSalaryCalendarDays.SelectedValue), out SQL_MyDataAdapter);

                //$$$ If in search system found records
                if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_AttendanceSetting].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                {
                    Session["HR_MAttendanceSetting_DataSet"] = Sql_MyDataSet;
                    Session["HR_MAttendanceSetting_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();

                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_AttendanceSetting].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString();
                }
            }
            catch
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString();
            }
            finally
            {
                objWS_HR = null;
                Sql_MyDataSet = null;
                
                SQL_MyDataAdapter = null;
            }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            //if (Convert.ToBoolean(ViewState["Delete_Confirmation"]) == false)
            //{
            //    BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteConfirmation]["Description"].ToString(), btnDelete.ID, hdfSoftwareSubComponentID.ID);
            //    ViewState["Delete_Confirmation"] = true;
            //    return;
            //}
            //if (Convert.ToBoolean(ViewState["Delete_Confirmation"]) == true)
            //{
            //    ViewState["Delete_Confirmation"] = false;
            //    if ((hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' })[1] == "" ? false : Convert.ToBoolean(hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' })[1])) == false)
            //    {
            //        hdfSoftwareSubComponentID.Value = "";
            //        return;
            //    }
            //    hdfSoftwareSubComponentID.Value = "";
            //    //objWS_HR = new MetaCube.WebRef_Ctrl.WS_HR();
            //    objWS_HR = new WS_MetaCube.WS_HR();

            //    int varError_Number = 0;

            //    DataSet Sql_MyDataSet = new DataSet();


            //    try
            //    {
            //        Sql_MyDataSet = (DataSet)Session["HR_MAttendanceSetting_DataSet"];


            //        pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
            //        int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_AttendanceSetting].Rows.Count;

            //        int varDeletedAttendanceSettingID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_AttendanceSetting].Rows[pvarDataSet_RowCounter]["AttendanceSettingID"]; ;

            //        //$$$ If delete from dataset is successful
            //        if (Delete_From_DataSet(Sql_MyDataSet))
            //        {
            //            //*** Screen wise changes for parameter
            //            varError_Number = objWS_HR.HR_MAttendanceSetting_Delete(varDeletedAttendanceSettingID);

            //            //$$$ If delete from database is successful
            //            if (varError_Number == 0)
            //            {
            //                Sql_MyDataSet.AcceptChanges();
            //                Session["HR_MAttendanceSetting_DataSet"] = Sql_MyDataSet;

            //                //$$$ If only one record was present and that was deleted suceessfully.
            //                if ((varTotalCount == 1) && (pvarDataSet_RowCounter == BL_Common.Common.Const_On_First_Record))
            //                {
            //                    Clear_Page_Control();
            //                    Set_Operation_Button();
            //                }
            //                else
            //                {
            //                    //$$$ If last record was deleted and that was deleted suceessfully.
            //                    if (varTotalCount == (pvarDataSet_RowCounter + 1))
            //                    {
            //                        ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
            //                    }
            //                    Set_Control_Value_From_DataSet();
            //                    Set_Navigate_Button();

            //                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
            //                }
            //            }
            //            //$$$ If delete from database is not successful
            //            else
            //            {
            //                if (varError_Number == BL_Common.Common.Const_Foreign_Key_Violation)
            //                {
            //                    Sql_MyDataSet.RejectChanges();
            //                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteKey]["Description"].ToString();
            //                }
            //                else
            //                {
            //                    Sql_MyDataSet.RejectChanges();
            //                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString();
            //                }
            //            }
            //        }
            //        //$$$ If delete from dataset is not successful
            //        else
            //        {
            //            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString();
            //        }
            //    }
            //    catch
            //    {
            //        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString();
            //    }
            //    finally
            //    {
            //        objWS_HR = null;
            //        Sql_MyDataSet = null;

            //    }
            //}
        }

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
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString();
            }
            finally
            {
                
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
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString();
            }
            finally
            {
                
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            DataSet Sql_MyDataSet = new DataSet();
            

            try
            {
                Sql_MyDataSet = (DataSet)Session["HR_MAttendanceSetting_DataSet"];
                

                varMoveToRecordCounter = Convert.ToInt32(txtRecord.Text) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_AttendanceSetting].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(txtRecord.Text) - 1;
                    Set_Control_Value_From_DataSet();
                    Set_Navigate_Button();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveDesiredRecord]["Description"].ToString();
                }
                //$$$ If provided record count information is not valid.
                else
                {
                    
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TotalCountExceed]["Description"].ToString();
                }
            }
            catch
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString();
            }
            finally
            {
                Sql_MyDataSet = null;
                
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            Clear_Page_Control();
            Set_Operation_Button();
        }

        protected void btnExit_Click(object sender, EventArgs e)
        {
            Response.Redirect("pg_Exit.aspx");
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            //$$$ If Screen in edit mode
            if ((bool)ViewState["ScreenInEditMode"] == true)
            {

                DataSet Sql_MyDataSet = new DataSet();
                
                SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

                try
                {
                    
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["HR_MAttendanceSetting_DataAdapter"];

                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_AttendanceSetting].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["HR_MAttendanceSetting_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_AttendanceSetting].Rows.Count)
                        {
                            pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                            ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                        }
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();

                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_AttendanceSetting].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString();
                    }
                }
                catch
                {
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString();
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

        protected void imgbtnSearchCode_Click(object sender, ImageClickEventArgs e)
        {
            string sSearchText = string.Empty;
            string windowsize = string.Empty;
            //if (this.ddlHospitals.SelectedValue != GeneralConstants.SELECT)
            //{
            //    sSearchText = this.ddlHospitals.SelectedItem.Text;
            //}

            windowsize = "width=632,height=386";
            //BL_Common.Common.PopUpWindow(this, txtCode.Text, "1", sSearchText, windowsize, "YES", "NO");
        }
        protected void Fill_Combo()
        {
            //Commented by trupti
            //BL_Common.Form_Common_Method.Combo_Fill(Session,  cmbSalaryCalculation, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_hr_salarycalculation, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            //BL_Common.Form_Common_Method.Combo_Fill(Session,  cmbAttendanceType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_hr_attendancetype, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            //BL_Common.Form_Common_Method.Combo_Fill(Session,  cmbOverTimeForDayAttendance, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_duration, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 9012, BL_Common.Login_Information.LoginLanguageID);
            //BL_Common.Form_Common_Method.Combo_Fill(Session,  cmbAllotmentType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_hr_allotmenttype, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.HR_MAttendanceSetting, BL_Common.Login_Information.LoginLanguageID, true);
            //BL_Common.Form_Common_Method.Combo_Fill(Session,  cmbSalaryCalendarDays, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_hr_salarycalendardays, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
        }
    }
}
