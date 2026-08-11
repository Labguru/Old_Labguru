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
    public partial class pg_hr_MShift : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_HR_MShift = 0;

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
                rqfvCode.ErrorMessage = (ViewState["HR_MShift_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvDescription.ErrorMessage = (ViewState["HR_MShift_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvTimeIn.ErrorMessage = (ViewState["HR_MShift_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvTimeOut.ErrorMessage = (ViewState["HR_MShift_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                //*** Screen wise changes
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button((ViewState["HR_MShift_DataSet"] == null ? null : (ViewState["HR_MShift_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MShift]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["HR_MShift_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["HR_MShift_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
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
                ViewState["ShiftID"] = (ViewState["HR_MShift_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MShift].Rows[pvarDataSet_RowCounter]["ShiftID"].ToString();

                txtCode.Text = (ViewState["HR_MShift_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MShift].Rows[pvarDataSet_RowCounter]["Code"].ToString();
                txtDescription.Text = (ViewState["HR_MShift_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MShift].Rows[pvarDataSet_RowCounter]["Description"].ToString();

                dtpTimeIn.SelectedDate = Convert.ToDateTime((ViewState["HR_MShift_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MShift].Rows[pvarDataSet_RowCounter]["TimeIn"]);
                dtpTimeOut.SelectedDate = Convert.ToDateTime((ViewState["HR_MShift_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MShift].Rows[pvarDataSet_RowCounter]["TimeOut"]);
                chkDeactivate.Checked = Convert.ToBoolean((ViewState["HR_MShift_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MShift].Rows[pvarDataSet_RowCounter]["Deactivate"]);
                chkDeactivate.Enabled = true;
                TimeSpan varTimeIn = new TimeSpan();
                //DateTime varShiftTimeIn, varShiftTimeOut;
                TimeSpan varTimeOut = new TimeSpan();
                varTimeIn = Convert.ToDateTime(dtpTimeIn.SelectedDate).TimeOfDay;
                varTimeOut = Convert.ToDateTime(dtpTimeOut.SelectedDate).TimeOfDay;
                if (dtpTimeIn.SelectedDate != null && dtpTimeOut.SelectedDate != null)
                {
                    if (Convert.ToBoolean((ViewState["HR_MShift_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MShift].Rows[pvarDataSet_RowCounter]["IsNightShift"]) == false)
                    {
                        lblTimeIn.Text = "Time In";
                        lblTimeOut.Text = "Time Out";
                        lblTotalHrs.Text = (varTimeOut - varTimeIn).ToString();
                    }
                    else
                    {
                        lblTimeIn.Text = "Day 1 Time In";
                        lblTimeOut.Text = "Day 2 Time Out";
                       
                        TimeSpan varNightEndTime = new TimeSpan();
                        varNightEndTime = Convert.ToDateTime(DateTime.Parse("1900-1-1 23:59:59")).TimeOfDay;

                        TimeSpan varNightStartTime = new TimeSpan();
                        varNightStartTime = Convert.ToDateTime(DateTime.Parse("1900-1-1 00:00:00")).TimeOfDay;

                        {
                            TimeSpan ts = TimeSpan.FromSeconds(1);
                            var newTs = ts.Add(varNightEndTime);

                            string var12HRTimeInFormat = Convert.ToDateTime(dtpTimeIn.SelectedDate).ToString("tt");
                            string var12HRTimeOutFormat = Convert.ToDateTime(dtpTimeOut.SelectedDate).ToString("tt");

                           
                            lblTotalHrs.Text = ((varNightEndTime - varTimeIn) + (varTimeOut - varNightStartTime)).Add(ts).ToString();
                              

                        }
                    }
                }
                //Start...Srinivas
                chkIsNightShift.Checked = Convert.ToBoolean((ViewState["HR_MShift_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MShift].Rows[pvarDataSet_RowCounter]["IsNightShift"]);              
                lblCreatedBy.Text = (ViewState["HR_MShift_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MShift].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = (ViewState["HR_MShift_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MShift].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = (ViewState["HR_MShift_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MShift].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModificationDate.Text = (ViewState["HR_MShift_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MShift].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();

                txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord.Text = (ViewState["HR_MShift_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MShift].Rows.Count.ToString();

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MShift)] = null;


                if (txtCode.Enabled == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
                }

                txtCode.ReadOnly = true;
                txtDescription.ReadOnly = true;
                dtpTimeIn.Enabled = false;
                dtpTimeOut.Enabled = false;
                chkDeactivate.Enabled = false;
                chkIsNightShift.Enabled = false;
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
                Sql_MyDataSet = (DataSet)ViewState["HR_MShift_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                if ((bool)ViewState["AutomaticNumberingSystem"] == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MShift].Rows[pvarDataSet_RowCounter]["Code"] = txtCode.Text;
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MShift].Rows[pvarDataSet_RowCounter]["Description"] = txtDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MShift].Rows[pvarDataSet_RowCounter]["TimeIn"] = dtpTimeIn.SelectedDate;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MShift].Rows[pvarDataSet_RowCounter]["TimeOut"] = dtpTimeOut.SelectedDate;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MShift].Rows[pvarDataSet_RowCounter]["Deactivate"] = chkDeactivate.Checked;

                //Start...Srinivas
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MShift].Rows[pvarDataSet_RowCounter]["IsNightShift"] = chkIsNightShift.Checked;

                //if (dtpNightShiftTimeIn.SelectedDate == null)
                //    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MShift].Rows[pvarDataSet_RowCounter]["NightShiftTimeIn"] = Convert.ToDateTime(DateTime.Parse("1900-1-1"));
                //else
                //    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MShift].Rows[pvarDataSet_RowCounter]["NightShiftTimeIn"] = dtpNightShiftTimeIn.SelectedDate;

                //if (dtpNightShiftTimeOut.SelectedDate == null)
                //    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MShift].Rows[pvarDataSet_RowCounter]["NightShiftTimeOut"] = Convert.ToDateTime(DateTime.Parse("1900-1-1"));
                //else
                //    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MShift].Rows[pvarDataSet_RowCounter]["NightShiftTimeOut"] = dtpNightShiftTimeOut.SelectedDate;
                //End...Srinivas
                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                ViewState["HR_MShift_DataSet"] = Sql_MyDataSet;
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MShift].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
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
                //*** Screen wise changes
                txtCode.Text = "";
                txtDescription.Text = "";

                ViewState["ShiftID"] = 0;

                txtCode.Enabled = true;
                imgbtnSearchCode.Enabled = true;
                dtpTimeIn.SelectedDate = null;
                dtpTimeOut.SelectedDate = null;
                chkDeactivate.Enabled = true;
                chkDeactivate.Checked = false;

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Session["HR_MShift_DataAdapter"] = null;
                ViewState["HR_MShift_DataSet"] = null;

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";
                lblTotalHrs.Text = "";
                lblRecord.Text = "";
                txtRecord.Text = "";

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MShift)] = null;

                //Start...Srinivas
                //trNightShift.Visible = false;
                //trNightShiftWorkingHrs.Visible = false;
                chkIsNightShift.Checked = false;
                //dtpNightShiftTimeIn.SelectedDate = null;
                //dtpNightShiftTimeOut.SelectedDate = null;
                //lblNightTotalHrs.Text = "";
                //Start...End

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
                lblTimeIn.Text = "Time In";
                lblTimeOut.Text = "Time Out";
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button enum_Operation_Button)
        {
            // bool varOutputState;
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);
            //if (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Delete)
            //{
            //    if (Convert.ToBoolean((ViewState["HR_MShift_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MShift].Rows[pvarDataSet_RowCounter]["Deactivate"]) == true)
            //    {
            //        ajxmngr.Alert((ViewState["HR_MShift_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
            //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            //    }
            //}
            //else
            //{
            //    DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MShift)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MShift)] as DataSet);
            //    if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Production_Planning), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MShift), Convert.ToInt32(ViewState["ShiftID"]), 0, 0) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnLanguage);
            //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //    }
            //    Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MShift)] = SQL_MyDataSet_MultiLanguage_Information;


            //}


            TimeSpan varTimeIn = new TimeSpan();
            //DateTime varShiftTimeIn, varShiftTimeOut;
            TimeSpan varTimeOut = new TimeSpan();
            varTimeIn = Convert.ToDateTime(dtpTimeIn.SelectedDate).TimeOfDay;
            varTimeOut = Convert.ToDateTime(dtpTimeOut.SelectedDate).TimeOfDay;
            if (dtpTimeIn.SelectedDate != null && dtpTimeOut.SelectedDate != null)
            {
                if ((varTimeOut - varTimeIn).Hours <= 0 && chkIsNightShift.Checked == false)
                {
                    ajxmngr.Alert("Total Working Hrs. Should be > 0");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }                
            }
           
            //Start...Srinivas

            string var12HRTimeInFormat = Convert.ToDateTime(dtpTimeIn.SelectedDate).ToString("tt");
            string var12HRTimeOutFormat = Convert.ToDateTime(dtpTimeOut.SelectedDate).ToString("tt");

            if (chkIsNightShift.Checked == true)
            {
                if (dtpTimeIn.SelectedDate == null || dtpTimeOut.SelectedDate == null)
                {
                    ajxmngr.Alert("Please enter Night shift Time In or Time Out.");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                else if (dtpTimeIn.SelectedDate == dtpTimeOut.SelectedDate)
                {
                    ajxmngr.Alert("Night shift Time out should be greater than Night Shift Time In.");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                else if (var12HRTimeInFormat.ToUpper() == "AM")
                {
                    ajxmngr.Alert("Night shift Time In cannot be morning timing(AM).");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }              
            }
            //End...Srinivas


            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MShift, txtCode, txtCode.ID, imgbtnSearchCode.ID, "", 0, "");
        }

        //protected void Set_MultiLanguage_Attribute()
        //{
        //    btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MShift) + ",'" + ViewState["ShiftID"].ToString() + "',0,0,true,0)");
        //}

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Production_Planning) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MShift) + ",'" + ViewState["ShiftID"].ToString() + "',0,0,true,0)", true);
        }

        #endregion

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
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_MShift, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["HR_MShift_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    ViewState["ShiftID"] = 0;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;

                    // BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmMShift);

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
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                    }

                    //dtpTimeIn.SelectedDate = DateTime.Now;
                    //dtpTimeOut.SelectedDate = DateTime.Now;

                    Set_Validator_Error_Message();
                    Set_Operation_Button();
                    Set_Atribute_For_Search_Component_And_Link_Window();                  
                    chkIsNightShift.Checked = false;//srinivas

                    lblTimeIn.Text = "Time In";
                    lblTimeOut.Text = "Time Out";

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                    objLogin_Information = null;
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                string varShiftCode;
                int varError_Number = 0;
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {

                    try
                    {
                        BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                        objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                        TimeSpan varTimeIn = new TimeSpan();
                        DateTime varShiftTimeIn, varShiftTimeOut;
                        TimeSpan varTimeOut = new TimeSpan();
                        varTimeIn = Convert.ToDateTime(dtpTimeIn.SelectedDate).TimeOfDay;
                        varTimeOut = Convert.ToDateTime(dtpTimeOut.SelectedDate).TimeOfDay;


                        varShiftTimeIn = objLogin_Information.NullDate;
                        varShiftTimeIn = varShiftTimeIn.AddMinutes(varTimeIn.TotalMinutes);
                        if (chkIsNightShift.Checked == false)
                        {
                            varShiftTimeOut = objLogin_Information.NullDate;
                            varShiftTimeOut = varShiftTimeOut.AddMinutes(varTimeOut.TotalMinutes);
                        }
                        else
                        {
                            varShiftTimeOut = objLogin_Information.NullDate;
                            varShiftTimeOut = varShiftTimeOut.AddDays(1);
                            varShiftTimeOut = varShiftTimeOut.AddMinutes(varTimeOut.TotalMinutes);
                        }
                        //Start...Srinivas
                        //TimeSpan varNightTimeIn = new TimeSpan();
                        //DateTime varNightShiftTimeIn, varNightShiftTimeOut;
                        //TimeSpan varNightTimeOut = new TimeSpan();
                        //varNightTimeIn = Convert.ToDateTime(dtpTimeIn.SelectedDate).TimeOfDay;
                        //varNightTimeOut = Convert.ToDateTime(dtpTimeOut.SelectedDate).TimeOfDay;


                        //varNightShiftTimeIn = objLogin_Information.NullDate;
                        //varNightShiftTimeIn = varNightShiftTimeIn.AddMinutes(varNightTimeIn.TotalMinutes);
                        //varNightShiftTimeOut = objLogin_Information.NullDate;
                        //varNightShiftTimeOut = varNightShiftTimeOut.AddMinutes(varNightTimeOut.TotalMinutes);
                        //End...Srinivas


                        //$$$ If Screen is in edit mode then update record
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            DataSet Sql_MyDataSet = new DataSet();
                            Sql_MyDataSet = (DataSet)ViewState["HR_MShift_DataSet"];

                            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                            //*** Screen wise changes for parameters

                            varError_Number = objWS_ProductionPlanning.HR_MShift_Update((int)Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MShift].Rows[pvarDataSet_RowCounter]["ShiftID"], txtCode.Text.Trim(), txtDescription.Text.Trim(), varShiftTimeIn, varShiftTimeOut, chkDeactivate.Checked,
                                (bool)ViewState["AutomaticNumberingSystem"], ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MShift)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MShift)] as DataSet).Copy()), chkIsNightShift.Checked);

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
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                            }
                        }
                        //$$$ If Screen is in insert mode then inseert record
                        else
                        {
                            //*** Screen wise changes for parameters
                            varError_Number = objWS_ProductionPlanning.HR_MShift_Insert(txtCode.Text.Trim(), txtDescription.Text.Trim(),
                                varShiftTimeIn, varShiftTimeOut, chkDeactivate.Checked, (bool)ViewState["AutomaticNumberingSystem"], ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MShift)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MShift)] as DataSet)), out varShiftCode, chkIsNightShift.Checked);

                            //$$$ If insert into database is sucessful
                            if (varError_Number == 0)
                            {
                                Clear_Page_Control();
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + varShiftCode;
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
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                            }
                        }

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
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes for parameter
                //Search_Component
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_ProductionPlanning.HR_MShift_Search(txtCode.Text.Trim(), "",
                        false, true, out Sql_MyDataSet, out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                //Search_Component
                else
                {
                    SearchResult = objWS_ProductionPlanning.HR_MShift_Search(txtCode.Text.Trim(), txtDescription.Text.Trim(), chkDeactivate.Checked, false, out Sql_MyDataSet, out SQL_MyDataAdapter);
                }
                //$$$ If in search system found records

                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["HR_MShift_DataSet"] = Sql_MyDataSet;
                    Session["HR_MShift_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();
                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MShift].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();

                  
                }
                //$$$ If in search system not found record
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSearch);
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

                //if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Delete) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    try
                    {
                        Sql_MyDataSet = (DataSet)ViewState["HR_MShift_DataSet"];
                        pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                        int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MShift].Rows.Count;
                        int varDeletedShiftID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MShift].Rows[pvarDataSet_RowCounter]["ShiftID"]; ;

                       bool varReturnValue =  objWS_ProductionPlanning.HR_MShift_Check(varDeletedShiftID);
                        if(varReturnValue == true)
                        {

                            ajxmngr.Alert("Reference Of This Record Exists, Cannot Delete.");
                            return;
                        }

                        //$$$ If delete from dataset is successful
                        if (Delete_From_DataSet(Sql_MyDataSet) == true)
                        {
                            //*** Screen wise changes for parameter
                            varError_Number = objWS_ProductionPlanning.HR_MShift_Delete(varDeletedShiftID);

                            //$$$ If delete from database is successful
                            if (varError_Number == 0)
                            {
                                Sql_MyDataSet.AcceptChanges();
                                ViewState["HR_MShift_DataSet"] = Sql_MyDataSet;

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
                                Sql_MyDataSet.RejectChanges();
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
                            }
                        }
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnPrevious);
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnNext);
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (DataSet)ViewState["HR_MShift_DataSet"];
                varMoveToRecordCounter = Convert.ToInt32(txtRecord.Text) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MShift].Rows.Count) && ((varMoveToRecordCounter) >= 0))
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
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnGo);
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
                txtCode.ReadOnly = false;
                txtDescription.ReadOnly = false;
                dtpTimeIn.Enabled = true;
                dtpTimeOut.Enabled = true;
                chkDeactivate.Enabled = true;
                chkIsNightShift.Enabled = true;
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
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
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["HR_MShift_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MShift].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        ViewState["HR_MShift_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MShift].Rows.Count)
                        {
                            pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                            ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                        }
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();

                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshSuccessful]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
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
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnRefresh);
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        //Search_Component 
        protected void imgbtnSearchCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MShift, txtCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCode.ID, out My_DataRow);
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
        }
        //Search_Component 

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });

            switch (Convert.ToByte(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.GlobalKeyPress:
                    {
                        BL_Common.Form_Common_Method.Open_Global_Page(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
                //Exit
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MShift);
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
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MShift:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(txtCode);
                                            varControlArrayList.Add(txtDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            if (txtCode.Text != "")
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

        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, e.Argument.ToString(), "", true);
        }
        //>>


        protected void dtpTimeIn_SelectedDateChanged(object sender, EventArgs e)
        {
            TimeSpan varTimeIn = new TimeSpan();
            //DateTime varShiftTimeIn, varShiftTimeOut;
            TimeSpan varTimeOut = new TimeSpan();
            varTimeIn = Convert.ToDateTime(dtpTimeIn.SelectedDate).TimeOfDay;
            varTimeOut = Convert.ToDateTime(dtpTimeOut.SelectedDate).TimeOfDay;

            string var12HRTimeInFormat = Convert.ToDateTime(dtpTimeIn.SelectedDate).ToString("tt");
            if (var12HRTimeInFormat.ToUpper() == "AM" && dtpTimeIn.SelectedDate !=null && chkIsNightShift.Checked == true)
            {
                lblTotalHrs.Text = "";
                dtpTimeIn.SelectedDate = null;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpTimeIn);
                ajxmngr.Alert("Night shift Time In cannot be morning timing(AM).");
                return;
            }

            if (dtpTimeIn.SelectedDate != null && dtpTimeOut.SelectedDate != null)
            {
                if (chkIsNightShift.Checked == false)
                    lblTotalHrs.Text = (varTimeOut - varTimeIn).ToString();

                else
                {
                    if (chkIsNightShift.Checked == false)
                    {
                        lblTotalHrs.Text = (varTimeOut - varTimeIn).ToString();
                    }
                    else
                    {
                        TimeSpan varNightEndTime = new TimeSpan();
                        varNightEndTime = Convert.ToDateTime(DateTime.Parse("1900-1-1 23:59:59")).TimeOfDay;

                        TimeSpan varNightStartTime = new TimeSpan();
                        varNightStartTime = Convert.ToDateTime(DateTime.Parse("1900-1-1 00:00:00")).TimeOfDay;

                        {
                            TimeSpan ts = TimeSpan.FromSeconds(1);
                            var newTs = ts.Add(varNightEndTime);

                           // string var12HRTimeInFormat = Convert.ToDateTime(dtpTimeIn.SelectedDate).ToString("tt");
                            string var12HRTimeOutFormat = Convert.ToDateTime(dtpTimeOut.SelectedDate).ToString("tt");

                            if (((varNightEndTime - varTimeIn) + (varTimeOut - varNightStartTime)).Add(ts).Days > 0)
                            {
                                lblTotalHrs.Text = "";
                                dtpTimeOut.SelectedDate = null;
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpTimeOut);
                                ajxmngr.Alert("Total Hours Cannot be greater than 24 Hrs.");

                            }
                            else
                            {
                                lblTotalHrs.Text = ((varNightEndTime - varTimeIn) + (varTimeOut - varNightStartTime)).Add(ts).ToString();

                            }

                        }


                    }
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpTimeOut);
                lblTotalHrs.Text = "";
            }
        }


        protected void chkIsNightShift_CheckedChanged(object sender, EventArgs e)
        {

            if (chkIsNightShift.Checked == true)
            {
                lblTimeIn.Text = "Day 1 Time In";
                lblTimeOut.Text = "Day 2 Time Out";

            }
            else
            {
                lblTimeIn.Text = "Time In";
                lblTimeOut.Text = "Time Out";
            }
            lblTotalHrs.Text = "";
            dtpTimeIn.SelectedDate = null;
            dtpTimeOut.SelectedDate = null;
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpTimeIn);

        }

        protected void dtpTimeOut_SelectedDateChanged(object sender, Telerik.Web.UI.Calendar.SelectedDateChangedEventArgs e)
        {
            TimeSpan varTimeIn = new TimeSpan();
            TimeSpan varTimeOut = new TimeSpan();
            varTimeIn = Convert.ToDateTime(dtpTimeIn.SelectedDate).TimeOfDay;
            varTimeOut = Convert.ToDateTime(dtpTimeOut.SelectedDate).TimeOfDay;
            if (dtpTimeIn.SelectedDate != null && dtpTimeOut.SelectedDate != null)
            {
                if (chkIsNightShift.Checked == false)
                {
                    lblTotalHrs.Text = (varTimeOut - varTimeIn).ToString();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkDeactivate);
                }
                else
                {
                    TimeSpan varNightEndTime = new TimeSpan();
                    varNightEndTime = Convert.ToDateTime(DateTime.Parse("1900-1-1 23:59:59")).TimeOfDay;

                    TimeSpan varNightStartTime = new TimeSpan();
                    varNightStartTime = Convert.ToDateTime(DateTime.Parse("1900-1-1 00:00:00")).TimeOfDay;

                    {
                        TimeSpan ts = TimeSpan.FromSeconds(1);
                        var newTs = ts.Add(varNightEndTime);

                        string var12HRTimeInFormat = Convert.ToDateTime(dtpTimeIn.SelectedDate).ToString("tt");
                        string var12HRTimeOutFormat = Convert.ToDateTime(dtpTimeOut.SelectedDate).ToString("tt");

                        if (((varNightEndTime - varTimeIn) + (varTimeOut - varNightStartTime)).Add(ts).Days > 0)
                        {
                            lblTotalHrs.Text = "";
                            dtpTimeOut.SelectedDate = null;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpTimeOut);
                            ajxmngr.Alert("Total Hours Cannot be greater than 24 Hrs.");
                            
                        }
                        else
                        {
                            lblTotalHrs.Text = ((varNightEndTime - varTimeIn) + (varTimeOut - varNightStartTime)).Add(ts).ToString();
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkDeactivate);
                        }
                       
                    }


                }
            }
            else
            {
                lblTotalHrs.Text = "";
            }

        }

    
    }
}
