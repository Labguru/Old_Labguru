using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using Telerik.Web.UI;
using Telerik.Web.UI.Grid;
using System.Collections;

namespace DentaSoft.HR
{
    public partial class pg_Hr_TProcess_Attendance : System.Web.UI.Page
    {

        const byte pconstDataSet_Table_PM_ACC_TEmployeePayment = 0;
        const string pconst_grdProcessAttendance_AttendanceProcessed = "AttendanceProcessed";

        WS_DentaSoft.WS_Reports objWS_Report;
        WS_MetaCube.WS_HR objWS_HR;
        int pvarDataSet_RowCounter;

        private void Clear_Page_Control()
        {
            try
            {
                hdfEmployeeID.Value = "";
                txtEmployee.Text = "";
                txtEmployeeDescription.Text = "";
                cmbMonth.SelectedValue = "0";
                txtYear.Text = "";
                txtMonth1.Text = "";
                txtDaysMonth.Text = "";
                txtWorkingDaysMonth.Text = "";
                txtNoOfSundaysMonth.Text = "";
                txtNoOfHolidaysMonth.Text = "";
                hdfOrganizationUnitID.Value = "";
                txtOrganizationUnit.Text = "";
                txtOrganizationUnitCode.Text = "";
                hdfDepartmentID.Value = "";
                txtDepartment.Text = "";
                txtDepartmentCode.Text = "";
                lblRecordCount.Text = "";
                cmbCategory.SelectedValue = "0";

                txtProcessNumber.Text = "";
                DtpProcessDate.SelectedDate = null;
                txtReferenceEntryNumber.Text = "";
                DtpEntryDate.SelectedDate = null;
                txtRemark.Text = "";
                txtRecord.Text = "";
                lblRecord.Text = "";
                txtProcessNumber.ReadOnly = false;
                imgbtnProcessNumber.Enabled = true;
                btnGetDetails.Enabled = true;
                btnSave.Enabled = true;

                Set_Default_Value_In_Controls();
                ViewState["ScreenInEditMode"] = false;
                Session["HR_Process_Attendance_DataAdapter"] = null;
                // ViewState["Hr_TProcess_Attendance_header"] = null;
                //// BL_Common.Grid_Common_Function.Clear_Grid(grdProcessAttendance);
                // (ViewState["HR_Process_Attendance"] as DataSet).Tables[0].Rows.Clear();
                // grdProcessAttendance.DataSource = ViewState["HR_Process_Attendance"] as DataSet;
                // grdProcessAttendance.DataBind();

                lnkbtnViewErrorDetails.Visible = false;
                BL_Common.Grid_Common_Function.Clear_Grid(grdProcessAttendance);
                (ViewState["HR_Process_Attendance"] as DataSet).Tables[0].Rows.Clear();
                if ((ViewState["Hr_TProcess_Attendance_DataSet_Original"] as DataSet) != null)
                {
                    (ViewState["Hr_TProcess_Attendance_DataSet_Original"] as DataSet).Tables[0].Rows.Clear();
                }

                grdProcessAttendance.DataSource = ViewState["HR_Process_Attendance"] as DataSet;
                grdProcessAttendance.DataBind();
                hdfSoftwareSubComponentID.Value = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
                BL_Common.Grid_Common_Function.Clear_Grid(grdProcessAttendance);
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
            finally
            {

            }
        }


        protected void grdProcessAttendance_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            Update_Into_Detail_DataSet();
            grdProcessAttendance.Rebind();
            ViewState["Edit_Row"] = true;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Set_Date_In_Other_Language(Session, this);
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (!Page.IsPostBack)
            {
                objWS_HR = new WS_MetaCube.WS_HR();
                try
                {
                    //if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                    //{
                    //    ViewState["Set_Edit_Delete_Column"] = true;
                    //    ajxmngr.Alert("Process Attendance is available only for 'Company' Login");
                    //    lblMessage.Text = "Process Attendance is available only for 'Company' Login";
                    //    btnGetDetails.Visible = false;
                    //    btnSave.Enabled = false;
                    //    btnClear.Enabled = false;
                    //    btnSearch.Enabled = false;
                    //    btnRefresh.Enabled = false;
                    //    btnDelete.Enabled = false;
                    //    return;
                    //}
                    Set_Default_Value_In_Controls();
                    ViewState["Edit_Row"] = true;
                    ViewState["ScreenInEditMode"] = false;
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    ViewState["DataSet_RowCounter"] = -1;
                    SQL_MyScreenInitialInformation_DataSet = objWS_HR.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.HR_TProcess_Attendance, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["pg_Hr_TProcess_Attendance"] = SQL_MyScreenInitialInformation_DataSet;

                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdProcessAttendance);
                    ViewState["HR_Process_Attendance"] = SQL_MyDataSet_Detail_Information.Copy();
                    grdProcessAttendance.VirtualItemCount = (ViewState["HR_Process_Attendance"] as DataSet).Tables[0].Rows.Count;
                    grdProcessAttendance.Rebind();

                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbMonth, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_Last12Month_Including_Current, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCategory, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCategory, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 1, 0, 0);

                    if (SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows.Count > 0)
                    {
                        if (((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtype"] == false) && ((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtypeIsDefault"] == false))
                        {
                            rqfvProcessNo.Enabled = false;
                            ViewState["AutomaticNumberingSystem"] = true;
                        }
                        else
                        {
                            ViewState["AutomaticNumberingSystem"] = false;
                        }
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
                    }
                    SaveButtonEnableDisable();
                    Set_Operation_Button();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Value_To_DateTime_Controls();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lnkbtnViewErrorDetails.Visible = false;
                    Page_Locking_Setup();
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                }
                finally
                {
                    objWS_HR = null;
                }
            }

        }
        protected void Set_Default_Value_In_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                txtOrganizationUnit.Text = objLogin_Information.LoginOrganizationUnit;
                hdfOrganizationUnitID.Value = objLogin_Information.LoginOrganizationUnitID.ToString();
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnitCode.Enabled = false;

            }

        }
        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployee, txtEmployee.ID, imgbtnEmployee.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MDepartment, txtDepartmentCode, txtDepartmentCode.ID, imgbtnDepartmentCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_TProcess_Attendance, txtProcessNumber, txtProcessNumber.ID, imgbtnProcessNumber.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnitCode.ID, "", 0, "");
        }
        #region Set DateTime Controls
        public void Set_Value_To_DateTime_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DtpProcessDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            DtpEntryDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
        }
        #endregion

        #region Set_Navigate_Button
        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button((ViewState["Hr_TProcess_Attendance_header"] == null ? null : (ViewState["Hr_TProcess_Attendance_header"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }
        #endregion

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            try
            {
                varMoveToRecordCounter = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtRecord.Text)) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= (ViewState["Hr_TProcess_Attendance_header"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtRecord.Text)) - 1;
                    Set_Control_Value_From_DataSet();
                    Set_Navigate_Button();
                    SaveButtonEnableDisable();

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
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnGo);
            }

        }
        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = (Convert.ToInt32(ViewState["DataSet_RowCounter"]) - 1);

                Set_Control_Value_From_DataSet();
                Set_Navigate_Button();
                SaveButtonEnableDisable();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MovePrevious]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnPrevious);
            }
        }
        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["pg_Hr_TProcess_Attendance"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["pg_Hr_TProcess_Attendance"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
                Set_Navigate_Button();

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
            }
        }

        #endregion
        protected void lnkbtnNext_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = (Convert.ToInt32(ViewState["DataSet_RowCounter"]) + 1);
                Set_Control_Value_From_DataSet();
                SaveButtonEnableDisable();
                Set_Operation_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveNext]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnNext);
            }
        }
        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
                SaveButtonEnableDisable();
                Set_Operation_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
            }
        }

        protected void btnGetDetails_Click(object sender, EventArgs e)
        {

            //  ScriptManager.RegisterStartupScript(this, this.GetType(), "OpenWindow113", "ClearIt();", true);
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            string varSelectedMonth = "", varSelectedYear = "";
            varSelectedMonth = (cmbMonth.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbMonth.SelectedValue);
            varSelectedYear = (cmbMonth.Items[cmbMonth.SelectedIndex].FindControl("lblYear") as Label).Text;
            try
            {
                string varGetErrorMsg = "";
                if (cmbMonth.SelectedValue == "0")
                {
                    ajxmngr.Alert("Please Select Month.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbMonth);
                    return;
                }

                //if (cmbCategory.SelectedValue == "0" || cmbCategory.SelectedValue == "")
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCategory);
                //    ajxmngr.Alert("Please Select Type");
                //    return;
                //}


                objWS_HR = new WS_MetaCube.WS_HR();
                WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet ds = new DataSet();
                SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                DataSet Sql_MyDataSet = new DataSet();
                // ScriptManager.RegisterStartupScript(this, this.GetType(), "OpenWindow11", "StartIt();", true);
                ds = objWS_HR.Search_Process_Attendance_GetDetail(Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value), Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value), varSelectedMonth, varSelectedYear, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, out varGetErrorMsg, objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID, Convert.ToByte(cmbCategory.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCategory.SelectedValue));
                if (varGetErrorMsg == "")
                {

                    if (ds != null)
                    {
                        if (ds.Tables[0].Rows.Count == 0)
                        {
                            txtMonth1.Text = "";
                            txtYear.Text = "";
                            txtDaysMonth.Text = "";
                            txtWorkingDaysMonth.Text = "";
                            txtNoOfSundaysMonth.Text = "";
                            txtNoOfHolidaysMonth.Text = "";
                            ajxmngr.Alert("No Record Found");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);

                           // BL_Common.Grid_Common_Function.Clear_Grid(grdProcessAttendance);
                            lblRecordCount.Visible = true;
                            lblRecordCount.Text = "No Records Found";

                            //ViewState["HR_Process_Attendance"] = null;
                            //ViewState["Hr_TProcess_Attendance_DataSet_Original"] = null;
                            ViewState["Edit_Row"] = true;
                            //grdProcessAttendance.DataSource = null;
                            //grdProcessAttendance.VirtualItemCount = 0;

                            ViewState["HR_Process_Attendance"] = ds;
                            ViewState["Hr_TProcess_Attendance_DataSet_Original"] = ds;
                            grdProcessAttendance.DataSource = ds;
                            grdProcessAttendance.Rebind();
                        }
                        else
                        {
                            if (ds.Tables[0].Columns.Contains("FoundInCorrectDetails") == true)
                            {
                                txtMonth1.Text = "";
                                txtYear.Text = "";
                                txtDaysMonth.Text = "";
                                txtWorkingDaysMonth.Text = "";
                                txtNoOfSundaysMonth.Text = "";
                                txtNoOfHolidaysMonth.Text = "";

                                DataSet ds1 = new DataSet();

                                if (ds.Tables.Contains("Table1"))
                                {
                                    DataTable dt = ds.Tables[1].Copy();
                                    ds1.Tables.Add(dt);
                                }
                                ViewState["HR_Process_Attendance_ErrorDetails"] = ds1;
                                lnkbtnViewErrorDetails.Visible = true;
                                ajxmngr.Alert("Incorrect data found in file.");
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);


                                lblRecordCount.Visible = true;
                                lblRecordCount.Text = "No Records Found";
                                //ViewState["HR_Process_Attendance"] = null;
                                //ViewState["Hr_TProcess_Attendance_DataSet_Original"] = null;
                                //ViewState["Edit_Row"] = true;
                                //grdProcessAttendance.DataSource = null;
                                //grdProcessAttendance.VirtualItemCount = 0;

                                ds.Tables[0].Rows.Clear();
                                ViewState["HR_Process_Attendance"] = ds;
                                ViewState["Hr_TProcess_Attendance_DataSet_Original"] = null;
                                ViewState["Edit_Row"] = true;                                
                                grdProcessAttendance.DataSource = ds;
                                grdProcessAttendance.VirtualItemCount = (ViewState["HR_Process_Attendance"] as DataSet).Tables[0].Rows.Count;
                                grdProcessAttendance.Rebind();
                                return;
                            }
                            else
                            {
                                ViewState["HR_Process_Attendance"] = ds;
                                ViewState["Hr_TProcess_Attendance_DataSet_Original"] = ds;
                                string varErrorMsg = "";
                                DataSet dsErrorDetails = new DataSet();

                                dsErrorDetails = objWS_HR.Check_Process_Attendance_Detail((ViewState["HR_Process_Attendance"] as DataSet),
                                                                                          Convert.ToString(((DataSet)ViewState["HR_Process_Attendance"]).DataSetName),
                                                                                          Convert.ToString(((DataSet)ViewState["HR_Process_Attendance"]).Tables[0].TableName),
                                                                                          objLogin_Information.LoginUserID,
                                                                                          0,
                                                                                          out varErrorMsg);


                                if (varErrorMsg == "")
                                {

                                    if (dsErrorDetails.Tables[0].Rows.Count > 0)
                                    {
                                        ViewState["HR_Process_Attendance_ErrorDetails"] = dsErrorDetails;

                                        lnkbtnViewErrorDetails.Visible = true;
                                        ajxmngr.Alert("Incorrect data found in file.");

                                        txtMonth1.Text = "";
                                        txtYear.Text = "";
                                        txtDaysMonth.Text = "";
                                        txtWorkingDaysMonth.Text = "";
                                        txtNoOfSundaysMonth.Text = "";
                                        txtNoOfHolidaysMonth.Text = "";

                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);

                                        ds.Tables[0].Rows.Clear();
                                        lblRecordCount.Visible = true;
                                        lblRecordCount.Text = "No of Record(s) : " + ds.Tables[0].Rows.Count;
                                        ViewState["HR_Process_Attendance"] = ds;
                                        ViewState["Hr_TProcess_Attendance_DataSet_Original"] = ds;
                                        ViewState["Edit_Row"] = true;
                                        grdProcessAttendance.DataSource = ds;
                                        grdProcessAttendance.VirtualItemCount = (ViewState["HR_Process_Attendance"] as DataSet).Tables[0].Rows.Count;
                                        grdProcessAttendance.Rebind();
                                        return;

                                    }
                                    else
                                    {
                                        lnkbtnViewErrorDetails.Visible = false;
                                        txtMonth1.Text = ds.Tables[0].Rows[0]["Month"].ToString();
                                        txtYear.Text = ds.Tables[0].Rows[0]["Year"].ToString();
                                        txtDaysMonth.Text = ds.Tables[0].Rows[0]["Days_Month"].ToString();
                                        txtWorkingDaysMonth.Text = ds.Tables[0].Rows[0]["WorkingDays_Month"].ToString();
                                        txtNoOfSundaysMonth.Text = ds.Tables[0].Rows[0]["NoOfSundays_Month"].ToString();
                                        txtNoOfHolidaysMonth.Text = ds.Tables[0].Rows[0]["NoOfHolidays_Month"].ToString();
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdProcessAttendance);

                                        lblRecordCount.Visible = true;
                                        lblRecordCount.Text = "No of Record(s) : " + ds.Tables[0].Rows.Count;

                                        ViewState["Edit_Row"] = true;
                                        grdProcessAttendance.DataSource = ds;
                                        grdProcessAttendance.VirtualItemCount = (ViewState["HR_Process_Attendance"] as DataSet).Tables[0].Rows.Count;
                                        grdProcessAttendance.Rebind();
                                    }
                                }
                                else
                                {
                                    ajxmngr.Alert(varErrorMsg);
                                    return;
                                }
                            }
                        }
                        //lblRecordCount.Visible = true;
                        //lblRecordCount.Text = "No of Record(s) : " + ds.Tables[0].Rows.Count;
                        //ViewState["HR_Process_Attendance"] = ds;
                        //ViewState["Edit_Row"] = true;
                        //grdProcessAttendance.DataSource = ds;
                        //grdProcessAttendance.VirtualItemCount = (ViewState["HR_Process_Attendance"] as DataSet).Tables[0].Rows.Count;
                        //grdProcessAttendance.Rebind();

                    }
                    else
                    {

                        ajxmngr.Alert("No Record Found.");
                    }
                }
                else
                {
                    ajxmngr.Alert(varGetErrorMsg);
                    return;
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
            }
        }

        protected void imgbtnEmployee_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtEmployee_TextChanged(sender, e);
        }

        protected void txtEmployee_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtEmployee.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployee.ID, out My_DataRow,
                //1, 0, Convert.ToInt32(hdfDepartmentID.Value == "" ? "0" : hdfDepartmentID.Value)
                (byte)BL_Common.Common.Enum_SituationID.One, 0, Convert.ToInt32(hdfDepartmentID.Value == "" ? "0" : hdfDepartmentID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? "0" : hdfOrganizationUnitID.Value)
                , objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID//Ou
                );
            ViewState["ImageButtonClicked"] = false;
            hdfEmployeeID.Value = My_DataRow["ID"].ToString();
            txtEmployee.Text = My_DataRow["Code"].ToString();
            txtEmployeeDescription.Text = My_DataRow["Description"].ToString();
            if (hdfEmployeeID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbMonth);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
            }

            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["ProcessAttendanceID"]), Convert.ToInt32(ViewState["ReferenceID"]), false, Convert.ToByte(BL_Common.Common.Enum_SituationID.None), Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value));

            }
        }

        protected void imgbtnDepartmentCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDepartmentCode_TextChanged(sender, e);
        }

        protected void txtDepartmentCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MDepartment, txtDepartmentCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDepartmentCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfDepartmentID.Value = My_DataRow["ID"].ToString();
            txtDepartmentCode.Text = My_DataRow["Code"].ToString();
            txtDepartment.Text = My_DataRow["Description"].ToString();
            if (My_DataRow["Description"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
            }
        }
        protected void grdProcessAttendance_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdProcessAttendance.DataSource = (ViewState["HR_Process_Attendance"] as DataSet).Tables[0];
            }
        }
        protected void grdProcessAttendance_ExcelExportCellFormatting(object source, ExcelExportCellFormattingEventArgs e)
        {
            GridDataItem item = e.Cell.Parent as GridDataItem;
            if (e.FormattedColumn.UniqueName == "Earning")
            {
                item.FindControl("lnkbtnEarning").Visible = false;
                item.FindControl("lblEarning").Visible = true;
            }
            else if (e.FormattedColumn.UniqueName == "Deduction")
            {
                item.FindControl("lnkbtnDeduction").Visible = false;
                item.FindControl("lblDeduction").Visible = true;
            }

            e.Cell.BorderStyle = BorderStyle.Solid;

            GridCommandItem cmdItem = (GridCommandItem)grdProcessAttendance.MasterTableView.GetItems(GridItemType.CommandItem)[0];
            Button linkBtn1 = (Button)cmdItem.FindControl("gridBtnExcel");
            linkBtn1.Visible = false;
        }
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void lnkbtnDeduction_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            objWS_HR = new WS_MetaCube.WS_HR();
            WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            DataSet DS = new DataSet();

            int varEmployeeID = 0;
            string varSelectedMonth = "", varSelectedYear = "";
            varSelectedMonth = cmbMonth.SelectedItem.Text;
            varSelectedYear = (cmbMonth.Items[cmbMonth.SelectedIndex].FindControl("lblYear") as Label).Text;
            varEmployeeID = Convert.ToInt32((item["EmployeeID"]).Text);
            DS = objWS_HR.Earning_Deduction_Deatil(varEmployeeID, varSelectedMonth, varSelectedYear, 2);
            lblPaymentInformationDetail.Text = "Deducing Information For" + " " + (item["Employee"].Text);
            grdProcessAttendanceDetail.DataSource = DS;
            grdProcessAttendanceDetail.DataBind();
            tltpQueryDetails.Show();
        }
        protected void lnkbtnEarning_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            objWS_HR = new WS_MetaCube.WS_HR();
            WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            DataSet ds = new DataSet();
            int varEmployeeID = 0;
            string varSelectedMonth = "", varSelectedYear = "";
            varSelectedMonth = cmbMonth.SelectedItem.Text;
            varSelectedYear = (cmbMonth.Items[cmbMonth.SelectedIndex].FindControl("lblYear") as Label).Text;
            varEmployeeID = Convert.ToInt32((item["EmployeeID"]).Text);
            ds = objWS_HR.Earning_Deduction_Deatil(varEmployeeID, varSelectedMonth, varSelectedYear, 1);
            lblPaymentInformationDetail.Text = "Earning Information For" + " " + (item["Employee"].Text);
            grdProcessAttendanceDetail.DataSource = ds;
            grdProcessAttendanceDetail.DataBind();
            tltpQueryDetails.Show();
        }
        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            try
            {
                string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
                string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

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
                            BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_InvoiceAnalysis);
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
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TProcess_Attendance:
                                        {
                                            if (varSearchComponent[2].ToString() == txtProcessNumber.ID.ToString())
                                            {
                                                varControlArrayList.Add(txtProcessNumber);
                                                varControlArrayList.Add(DtpProcessDate);
                                                //varControlArrayList.Add(dtpStartingDate);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (txtProcessNumber.Text != "")
                                                {
                                                    ViewState["Search_From_TextChange"] = true;
                                                    DtpProcessDate.SelectedDate = objLogin_Information.NullDate;
                                                    DtpEntryDate.SelectedDate = objLogin_Information.NullDate;
                                                    //GrdValue_Set_DataSet(2);
                                                    btnSearch_Click(null, null);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProcessNumber);
                                                }
                                            }

                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                        {

                                            if (varSearchComponent[2].ToString() == txtEmployee.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfEmployeeID);
                                                varControlArrayList.Add(txtEmployee);
                                                varControlArrayList.Add(txtEmployeeDescription);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);
                                                if (hdfEmployeeID.Value == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbMonth);
                                                }
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MDepartment:
                                        {
                                            if (varSearchComponent[2].ToString() == txtDepartmentCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfDepartmentID);
                                                varControlArrayList.Add(txtDepartmentCode);
                                                varControlArrayList.Add(txtDepartment);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (hdfDepartmentID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
                                                }
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser:
                                        {
                                            if (varSearchComponent[2].ToString() == txtOrganizationUnitCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfOrganizationUnitID);
                                                varControlArrayList.Add(txtOrganizationUnitCode);
                                                varControlArrayList.Add(txtOrganizationUnit);
                                                //varControlArrayList.Add(hdfOUCalendarStartingDate);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (hdfOrganizationUnitID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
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
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
            }

        }

        protected void grdProcessAttendance_PreRender(object sender, EventArgs e)
        {
            //if ((bool)ViewState["Edit_Row"] == true)
            //{
            //    for (int i = 0; i < grdProcessAttendance.Items.Count; i++)
            //    {
            //        grdProcessAttendance.Items[i].Edit = true;
            //    }
            //    grdProcessAttendance.Rebind();
            //    ViewState["Edit_Row"] = false;
            //}
            //SetSelectColumn();
        }

        protected void gridBtnExcel_Click(object sender, EventArgs e)
        {
            ExportToExcel(ViewState["HR_Process_Attendance"] as DataSet);
        }
        private void ExportToExcel(DataSet MyDataset)
        {
            DataTable dt = new DataTable();

            dt = MyDataset.Tables[0].Copy();

            string FileName = "Process Attendance";

            string attachment = "attachment; filename=" + FileName + ".xls";
            HttpContext.Current.Response.Clear();
            HttpContext.Current.Response.AddHeader("content-disposition", attachment);
            HttpContext.Current.Response.ContentType = "application/vnd.ms-excel";
            string sTab = "";
            foreach (DataColumn dc in dt.Columns)
            {
                HttpContext.Current.Response.Write(sTab + dc.ColumnName);
                sTab = "\t";
            }
            HttpContext.Current.Response.Write("\n");
            int i;
            foreach (DataRow dr in dt.Rows)
            {
                sTab = "";
                for (i = 0; i < dt.Columns.Count; i++)
                {
                    HttpContext.Current.Response.Write(sTab + dr[i].ToString());
                    sTab = "\t";
                }
                HttpContext.Current.Response.Write("\n");
            }
            HttpContext.Current.Response.End();
        }
        protected void grdProcessAttendance_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
            Update_Into_Detail_DataSet();

        }
        protected void grdProcessAttendance_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                if (ViewState["HR_Process_Attendance"] != null)
                {
                    foreach (DataRow row in (ViewState["HR_Process_Attendance"] as DataSet).Tables[0].Rows)
                    {
                        row[pconst_grdProcessAttendance_AttendanceProcessed] = true;
                    }

                }
                foreach (GridDataItem dataItem in grdProcessAttendance.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                    dataItem.Selected = true;
                }
            }
            else
            {
                if (ViewState["HR_Process_Attendance"] != null)
                {
                    foreach (DataRow row in (ViewState["HR_Process_Attendance"] as DataSet).Tables[0].Rows)
                    {
                        row[pconst_grdProcessAttendance_AttendanceProcessed] = false;
                    }
                }

                foreach (GridDataItem dataItem in grdProcessAttendance.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                    dataItem.Selected = false;
                }
            }
            Update_Into_Detail_DataSet();

        }
        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {

                SQL_MyDataSet_Detail_Information = (ViewState["HR_Process_Attendance"] as DataSet);
                for (int i = 0; i < grdProcessAttendance.Items.Count; i++)
                {
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdProcessAttendance.PageSize * grdProcessAttendance.CurrentPageIndex) + i][pconst_grdProcessAttendance_AttendanceProcessed] = (grdProcessAttendance.Items[i][pconst_grdProcessAttendance_AttendanceProcessed].FindControl("chkSelectAll") as CheckBox).Checked;
                }

                SQL_MyDataSet_Detail_Information.AcceptChanges();
                ViewState["HR_Process_Attendance"] = SQL_MyDataSet_Detail_Information;

                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }



        protected void btnSave_Click(object sender, EventArgs e)
        {
            int varError_Number = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            objWS_HR = new WS_MetaCube.WS_HR();
            int varProcessAttendanceID = 0;
            int varProcessAttendanceReferenceID = 0;
            string varTransactionNumber = "";
            if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful) && (ViewState["HR_Process_Attendance"] != null))
            {
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    try
                    {
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            DataSet Sql_MyDataSet = new DataSet();
                            Sql_MyDataSet = (DataSet)ViewState["Hr_TProcess_Attendance_header"];

                            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                            //*** Screen wise changes for parameters

                            varError_Number = objWS_HR.Save_Process_Attendance_Update((int)Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["ProcessAttendanceID"], (int)Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["ReferenceID"], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DtpProcessDate.SelectedDate.ToString())),
                            txtReferenceEntryNumber.Text, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DtpEntryDate.SelectedDate.ToString())), txtRemark.Text.Trim(),
                            (ViewState["HR_Process_Attendance"] as DataSet), Convert.ToString(((DataSet)ViewState["HR_Process_Attendance"]).DataSetName), Convert.ToString(((DataSet)ViewState["HR_Process_Attendance"]).Tables[0].TableName), objLogin_Information.LoginUserID);
                            Sql_MyDataSet = null;

                            //$$$ If update into database is sucessful
                            if (varError_Number == 0)
                            {
                                //$$$ If insert into dataset is sucessful
                                if (Update_Into_DataSet() == true)
                                {
                                    hdfEmployeeID.Value = "";
                                    txtEmployee.Text = "";
                                    txtEmployeeDescription.Text = "";

                                    Set_Control_Value_From_DataSet();
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                }
                                //$$$ If update into dataset is not sucessful
                                else
                                {
                                    Clear_Page_Control();
                                    SaveButtonEnableDisable();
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
                        else
                        {
                            if (cmbMonth.SelectedValue == "0")
                            {
                                ajxmngr.Alert("Please Select Month.");
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbMonth);
                                return;
                            }



                            string varErrorMsg = "";
                            DataSet dsErrorDetails = new DataSet();

                            dsErrorDetails = objWS_HR.Check_Process_Attendance_Detail((ViewState["HR_Process_Attendance"] as DataSet),
                                                                                      Convert.ToString(((DataSet)ViewState["HR_Process_Attendance"]).DataSetName),
                                                                                      Convert.ToString(((DataSet)ViewState["HR_Process_Attendance"]).Tables[0].TableName),
                                                                                      objLogin_Information.LoginUserID,
                                                                                      1,
                                                                                      out varErrorMsg);

                            if (varErrorMsg == "")
                            {

                                if (dsErrorDetails.Tables[0].Rows.Count > 0)
                                {
                                    ViewState["HR_Process_Attendance_ErrorDetails"] = dsErrorDetails;

                                    lnkbtnViewErrorDetails.Visible = true;
                                    ajxmngr.Alert("Incorrect data found in file.");
                                    return;

                                }
                                else
                                {
                                    lnkbtnViewErrorDetails.Visible = false;
                                    varError_Number = objWS_HR.Save_Process_Attendance(txtProcessNumber.Text, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DtpProcessDate.SelectedDate.ToString())),
                                              txtReferenceEntryNumber.Text, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DtpEntryDate.SelectedDate.ToString())), txtRemark.Text.Trim(),
                                              (bool)ViewState["AutomaticNumberingSystem"], (ViewState["HR_Process_Attendance"] as DataSet), Convert.ToString(((DataSet)ViewState["HR_Process_Attendance"]).DataSetName), Convert.ToString(((DataSet)ViewState["HR_Process_Attendance"]).Tables[0].TableName), objLogin_Information.LoginUserID,
                                              out varProcessAttendanceID, out varProcessAttendanceReferenceID, out varTransactionNumber);



                                    if (varError_Number == 0)
                                    {
                                        btnClear_Click(null, null);
                                        lblMessage.Text = ("Record inserted successfully with code : " + varTransactionNumber);

                                    }
                                    else
                                    {
                                        if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                                        }
                                        else
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                                        }
                                    }
                                }
                            }
                            else
                            {
                                ajxmngr.Alert(varErrorMsg);
                                return;
                            }
                        }
                    }
                    catch
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    }
                    finally
                    {
                        objWS_HR = null;

                    }
                }
            }
        }
        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            DataSet SQL_MyDataSet_Detail_Information;
            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["HR_Process_Attendance"];

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            objWS_HR = new WS_MetaCube.WS_HR();
            try
            {
                //if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["HR_Process_Attendance"] as DataSet).Tables[0], "Employee", "AttendanceProcessed", false) == false)
                //{
                //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdProcessAttendance);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}

                if ((bool)ViewState["ScreenInEditMode"] == false)
                {
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((ViewState["HR_Process_Attendance"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment], pconst_grdProcessAttendance_AttendanceProcessed) == false)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdProcessAttendance);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
            }
            finally
            {
                objLogin_Information = null;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        protected void imgbtnProcessNumber_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow = null;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TProcess_Attendance, txtProcessNumber.Text.Trim(), true, true, txtProcessNumber.ID, out My_DataRow, 0, 0, objLogin_Information.LoginReferenceID, 0, 0, txtProcessNumber.Text.Trim(), 0, BL_Common.Common.Enum_SituationID.One);
            if (My_DataRow["ID"].ToString() != "")
            {
                txtProcessNumber.Text = My_DataRow["TransactionNumber"].ToString();
                DtpProcessDate.SelectedDate = objLogin_Information.NullDate;
                DtpEntryDate.SelectedDate = objLogin_Information.NullDate;
                ViewState["Search_From_TextChange"] = true;
                btnSearch_Click(null, null);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProcessNumber);

            }
            ViewState["ImageButtonClicked"] = false;
        }
        #region Set_Control_Value_From_DataSet
        private void Set_Control_Value_From_DataSet()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {

                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                ViewState["ProcessAttendanceID"] = (ViewState["Hr_TProcess_Attendance_header"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["ProcessAttendanceID"].ToString();
                ViewState["ReferenceID"] = (ViewState["Hr_TProcess_Attendance_header"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();
                txtProcessNumber.Text = (ViewState["Hr_TProcess_Attendance_header"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["Transactionnumber"].ToString();
                DtpProcessDate.SelectedDate = Convert.ToDateTime((ViewState["Hr_TProcess_Attendance_header"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["Transactiondate"]);
                dtpOperationalDate_Top.Value = Convert.ToDateTime((ViewState["Hr_TProcess_Attendance_header"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["Transactiondate"]).ToString();
                txtReferenceEntryNumber.Text = (ViewState["Hr_TProcess_Attendance_header"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"].ToString();
                DtpEntryDate.SelectedDate = Convert.ToDateTime((ViewState["Hr_TProcess_Attendance_header"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["EntryDate"]);
                txtRemark.Text = (ViewState["Hr_TProcess_Attendance_header"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["Remark"].ToString();

                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["ProcessAttendanceID"]), Convert.ToInt32(ViewState["ReferenceID"]), false, Convert.ToByte(BL_Common.Common.Enum_SituationID.None), Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value));
                txtProcessNumber.ReadOnly = true;
                imgbtnProcessNumber.Enabled = false;
                btnGetDetails.Enabled = false;

                ViewState["RecordToBeDeleted"] = false;

                txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord.Text = (ViewState["Hr_TProcess_Attendance_header"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows.Count.ToString();




                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProcessNumber);
                Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt)] = null;
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt)] = null;

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                throw ex;
            }
        }
        #endregion
        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet(int varProcessEmployeePaymentReceiptID, int varReferenceID, bool varFromPageLoad, byte varSituationID, int varEmployeeID)
        {
            try
            {
                if (Search_Detail_Information(varProcessEmployeePaymentReceiptID, varReferenceID, varFromPageLoad, varSituationID, varEmployeeID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    BL_Common.Grid_Common_Function.Clear_Grid(grdProcessAttendance);

                    //grdPaymentInformation.VirtualItemCount = (ViewState["HR_Process_Attendance"] as DataSet).Tables[0].Rows.Count;
                    //grdPaymentInformation.CurrentPageIndex = 0;
                    grdProcessAttendance.DataSource = (DataSet)ViewState["HR_Process_Attendance"];
                    grdProcessAttendance.DataBind();
                    ViewState["Edit_Row"] = true;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion
        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varProcessEmployeePaymentReceiptID, int varReferenceID, bool varFromPageLoad, byte varSituationID, int varEmployeeID)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            // SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            //BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            //objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            objWS_HR = new WS_MetaCube.WS_HR();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            DataSet Sql_MyDataSet_Header = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            string varSelectedMonth = "", varSelectedYear = "";
            varSelectedMonth = (cmbMonth.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbMonth.SelectedValue);
            varSelectedYear = (cmbMonth.Items[cmbMonth.SelectedIndex].FindControl("lblYear") as Label).Text;

            try
            {
                if (varFromPageLoad == true)
                {
                    Sql_MyDataSet = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdProcessAttendance);
                    ViewState["HR_Process_Attendance"] = Sql_MyDataSet.Copy();
                    ViewState["Hr_TProcess_Attendance_DataSet_Original"] = Sql_MyDataSet.Copy();
                }

                else
                {
                    objWS_HR = new WS_MetaCube.WS_HR();
                    returnVal = objWS_HR.Search_Process_Attendance_Detail(varSelectedMonth, varSelectedYear, txtProcessNumber.Text, txtReferenceEntryNumber.Text, Convert.ToDateTime(DtpProcessDate.SelectedDate == null ? objLogin_Information.NullDate : DtpProcessDate.SelectedDate), Convert.ToDateTime(DtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : DtpEntryDate.SelectedDate), 0, out Sql_MyDataSet, out SQL_MyDataAdapter, varEmployeeID);

                    ViewState["HR_Process_Attendance"] = Sql_MyDataSet;
                    ViewState["Hr_TProcess_Attendance_DataSet_Original"] = Sql_MyDataSet;
                    grdProcessAttendance.DataSource = (DataSet)ViewState["HR_Process_Attendance"];
                    grdProcessAttendance.DataBind();


                    // if (returnVal == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    // {
                    //if (varSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                    //{
                    //    CheckForExistingDataAndAddNew(Sql_MyDataSet);
                    //}
                    //else
                    //{
                    //    ViewState["HR_Process_Attendance"] = Sql_MyDataSet;
                    //}
                    //  }
                    if (Sql_MyDataSet.Tables[0].Rows.Count == 0)
                    {
                        ajxmngr.Alert("No Record(s) Found.");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdProcessAttendance);
                    }
                    if (Sql_MyDataSet.Tables[0].Rows.Count == 0)
                    {
                        txtMonth1.Text = "";
                        txtYear.Text = "";
                        txtDaysMonth.Text = "";
                        txtWorkingDaysMonth.Text = "";
                        txtNoOfSundaysMonth.Text = "";
                        txtNoOfHolidaysMonth.Text = "";
                        ajxmngr.Alert("No Record Found");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                    }
                    else
                    {
                        txtMonth1.Text = Sql_MyDataSet.Tables[0].Rows[0]["Month"].ToString();
                        txtYear.Text = Sql_MyDataSet.Tables[0].Rows[0]["Year"].ToString();
                        txtDaysMonth.Text = Sql_MyDataSet.Tables[0].Rows[0]["Days_Month"].ToString();
                        txtWorkingDaysMonth.Text = Sql_MyDataSet.Tables[0].Rows[0]["WorkingDays_Month"].ToString();
                        txtNoOfSundaysMonth.Text = Sql_MyDataSet.Tables[0].Rows[0]["NoOfSundays_Month"].ToString();
                        txtNoOfHolidaysMonth.Text = Sql_MyDataSet.Tables[0].Rows[0]["NoOfHolidays_Month"].ToString();
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdProcessAttendance);
                    }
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
        # region Update_Into_DataSet
        protected bool Update_Into_DataSet()
        {
            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                Sql_MyDataSet = (ViewState["Hr_TProcess_Attendance_header"] as DataSet);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                // *** Screen wise changes
                if ((bool)ViewState["AutomaticNumberingSystem"] == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["Transactionnumber"] = txtProcessNumber.Text.Trim();
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["Transactiondate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, DtpProcessDate.SelectedDate.ToString()));
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"] = txtReferenceEntryNumber.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["EntryDate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, DtpEntryDate.SelectedDate.ToString()));
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemark.Text.Trim();

                Sql_MyDataSet.AcceptChanges();
                ViewState["Hr_TProcess_Attendance_header"] = Sql_MyDataSet;

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                varReturnVal = false;
            }
            finally
            {
                Sql_MyDataSet = null;
            }

            return varReturnVal;
        }
        #endregion

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            objWS_HR = new WS_MetaCube.WS_HR();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            DataSet Sql_MyDataSet_Header = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            string varSelectedMonth = "", varSelectedYear = "";
            varSelectedMonth = (cmbMonth.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbMonth.SelectedValue);
            varSelectedYear = (cmbMonth.Items[cmbMonth.SelectedIndex].FindControl("lblYear") as Label).Text;

            try
            {

                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_HR.Search_Process_Attendance_Header(txtProcessNumber.Text, txtReferenceEntryNumber.Text, Convert.ToDateTime(DtpProcessDate.SelectedDate == null ? objLogin_Information.NullDate : DtpProcessDate.SelectedDate), Convert.ToDateTime(DtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : DtpEntryDate.SelectedDate), out Sql_MyDataSet_Header, out SQL_MyDataAdapter, objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID);


                    ViewState["Search_From_TextChange"] = false;

                }

                else
                {
                    SearchResult = objWS_HR.Search_Process_Attendance_Header(txtProcessNumber.Text, txtReferenceEntryNumber.Text, Convert.ToDateTime(DtpProcessDate.SelectedDate == null ? objLogin_Information.NullDate : DtpProcessDate.SelectedDate), Convert.ToDateTime(DtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : DtpEntryDate.SelectedDate), out Sql_MyDataSet_Header, out SQL_MyDataAdapter, objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID,objLogin_Information.LoginOrganizationUnitID);
                    //SearchResult = objWS_HR.Search_TProcessAttendance(varSelectedMonth, varSelectedYear, txtProcessNumber.Text, txtReferenceEntryNumber.Text, Convert.ToDateTime(DtpProcessDate.SelectedDate == null ? objLogin_Information.NullDate : DtpProcessDate.SelectedDate), Convert.ToDateTime(DtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : DtpEntryDate.SelectedDate), 0, out Sql_MyDataSet, out SQL_MyDataAdapter);

                }

                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["Hr_TProcess_Attendance_header"] = Sql_MyDataSet_Header;
                    Session["Hr_TProcess_Attendance_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;
                    Set_Control_Value_From_DataSet();
                    SaveButtonEnableDisable();
                    Set_Operation_Button();

                    btnSave.Enabled = false;

                    lblMessage.Text = Sql_MyDataSet_Header.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows.Count.ToString() + " " + "Record(s) found.";

                }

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
                objWS_HR = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }
        #region Delete_From_DataSet

        protected bool Delete_From_DataSet(DataSet Sql_MyDataSet)
        {
            bool varReturnVal = true;

            try
            {
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                varReturnVal = false;
            }

            return varReturnVal;
        }

        #endregion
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
                objWS_HR = new WS_MetaCube.WS_HR();

                int varError_Number = 0;
                DataSet Sql_MyDataSet = new DataSet();

                try
                {

                    if ((ViewState["Hr_TProcess_Attendance_DataSet_Original"] as DataSet) != null)
                    {
                        DataRow[] dr = (ViewState["Hr_TProcess_Attendance_DataSet_Original"] as DataSet).Tables[0].Select("ProcessNumber <> ''").ToArray();
                        if (dr != null && dr.Length > 0)
                        {
                            ajxmngr.Alert("Cannot Delete. Salary Process has been done.");
                            return;
                        }
                    }
                    Sql_MyDataSet = (DataSet)ViewState["Hr_TProcess_Attendance_header"];
                    pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows.Count;
                    int varDeletedProcessAttendanceID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["ProcessAttendanceID"]; ;
                    int varDeletedReferenceID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["ReferenceID"]; ;
                    //$$$ If delete from dataset is successful
                    if (Delete_From_DataSet(Sql_MyDataSet) == true)
                    {
                        //*** Screen wise changes for parameter
                        varError_Number = objWS_HR.Delete_TProcessAttendance(varDeletedProcessAttendanceID, varDeletedReferenceID);

                        //$$$ If delete from database is successful
                        if (varError_Number == 0)
                        {
                            Sql_MyDataSet.AcceptChanges();
                            ViewState["Hr_TProcess_Attendance_header"] = Sql_MyDataSet;

                            //$$$ If only one record was present and that was deleted suceessfully.
                            if ((varTotalCount == 1) && (pvarDataSet_RowCounter == BL_Common.Common.Const_On_First_Record))
                            {
                                Clear_Page_Control();
                                SaveButtonEnableDisable();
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
                catch (Exception ex)
                {
                    Sql_MyDataSet.RejectChanges();
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
                }
                finally
                {
                    objWS_HR = null;
                    Sql_MyDataSet = null;
                }

            }
        }
        //protected void grdProcessAttendance_ToggleRowSelection(object sender, EventArgs e)
        //{
        //    ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        //    Update_Into_Detail_DataSet();
        //    //Get_Base_Amount(true);
        //}

        //protected void grdProcessAttendance_ToggleSelectedState(object sender, EventArgs e)
        //{
        //    if ((sender as CheckBox).Checked)
        //    {
        //        if (ViewState["HR_Process_Attendance"] != null)
        //        {
        //            foreach (DataRow row in (ViewState["HR_Process_Attendance"] as DataSet).Tables[0].Rows)
        //            {
        //                row["Select"] = true;
        //            }

        //        }
        //        foreach (GridDataItem dataItem in grdProcessAttendance.MasterTableView.Items)
        //        {
        //            (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
        //            dataItem.Selected = true;
        //        }
        //    }
        //    else
        //    {
        //        if (ViewState["HR_Process_Attendance"] != null)
        //        {
        //            foreach (DataRow row in (ViewState["HR_Process_Attendance"] as DataSet).Tables[0].Rows)
        //            {
        //                row["Select"] = false;
        //            }
        //        }

        //        foreach (GridDataItem dataItem in grdProcessAttendance.MasterTableView.Items)
        //        {
        //            (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
        //            dataItem.Selected = false;
        //        }
        //    }
        //    Update_Into_Detail_DataSet();
        //    //Get_Base_Amount(true);
        //}

        private void SetSelectColumn()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = ViewState["HR_Process_Attendance"] as DataSet;
            if (SQL_MyDataSet_Detail_Information != null)
            {
                for (int i = 0; i < grdProcessAttendance.MasterTableView.Items.Count; i++)
                {
                    (grdProcessAttendance.Items[i][pconst_grdProcessAttendance_AttendanceProcessed].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdProcessAttendance_AttendanceProcessed]);
                }
            }
        }

        private void SaveButtonEnableDisable()
        {
            if ((ViewState["Hr_TProcess_Attendance_DataSet_Original"] as DataSet) != null)
            {
                DataRow[] dr = (ViewState["Hr_TProcess_Attendance_DataSet_Original"] as DataSet).Tables[0].Select("ProcessNumber <> ''").ToArray();
                if (dr != null && dr.Length > 0)
                {
                    //btnDelete.Enabled = false;
                    //btnSave.Enabled = true;
                    btnDelete.Visible = false;
                    btnSave.Visible = true;
                }
                else
                {
                    btnDelete.Visible = true;
                    btnSave.Visible = true;
                    //btnDelete.Enabled = true;
                    //btnSave.Enabled = true;
                }
            }
            else
            {
                //btnDelete.Enabled = true;
                //btnSave.Enabled = true;

                btnDelete.Visible = true;
                btnSave.Visible = true;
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
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["Hr_TProcess_Attendance_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[0].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        ViewState["Hr_TProcess_Attendance_header"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[0].Rows.Count)
                        {
                            pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                            ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                        }
                        SaveButtonEnableDisable();
                        Set_Operation_Button();
                        Set_Control_Value_From_DataSet();

                        btnSave.Enabled = false;
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshSuccessful]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        SaveButtonEnableDisable();
                        Set_Operation_Button();
                        btnSave.Enabled = true;
                    }

                }
                //$$$ If Screen in insert mode
                else
                {
                    Clear_Page_Control();
                    Set_Default_Value_In_Controls();
                    SaveButtonEnableDisable();
                    Set_Operation_Button();
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                    DtpEntryDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
                    DtpProcessDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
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
        protected void imgbtnOrganizationUnitCode_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
        }

        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode_.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, (short)objLogin_Information.LoginUserID, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(objLogin_Information.LoginCompanyID), "", txtOrganizationUnitCode_.Text.Trim(), 0, 0, 0, 0, true);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtOrganizationUnitCode.Text.Trim());
            hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            txtOrganizationUnit.Text = My_DataRow["Description"].ToString();
            //hdfOUCalendarStartingDate.Value = My_DataRow["OUCalendarStartingDate"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (hdfOrganizationUnitID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        protected void lnkbtnViewErrorDetails_Click(object sender, EventArgs e)
        {
            grdUploadErrorDetails.DataSource = (DataSet)ViewState["HR_Process_Attendance_ErrorDetails"];
            grdUploadErrorDetails.DataBind();
            tltpImportErrorDetails.Show();
        }
        protected void Page_Locking_Setup()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            //Check for Lock setup

            if (DtpProcessDate.SelectedDate != null && BL_Common.Form_Common_Method.Check_PageLockingSystem(Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.HR_TProcess_Attendance), Convert.ToInt32(objLogin_Information.LoginUserID), DtpProcessDate.SelectedDate.Value, objLogin_Information.FinancialYearClose) == true)
            {
                btnSave.Enabled = false;
                //btnSave_Top.Enabled = false;
                DtpProcessDate.SelectedDate = null;
                ajxmngr.Alert(BL_Common.Common.Const_PageLock_Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, DtpProcessDate);
                return;

            }
            else
            {
                if (objLogin_Information.FinancialYearClose == false)
                {
                    btnSave.Enabled = Convert.ToBoolean((ViewState["pg_Hr_TProcess_Attendance"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Insert]["Hasprivilege"]) || Convert.ToBoolean((ViewState["pg_Hr_TProcess_Attendance"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Granted]["Hasprivilege"]); ;
                    //btnSave_Top.Enabled = Convert.ToBoolean((ViewState["pg_Hr_TProcess_Attendance"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Insert]["Hasprivilege"]) || Convert.ToBoolean((ViewState["pg_Hr_TProcess_Attendance"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Granted]["Hasprivilege"]); ;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, DtpProcessDate);
                }
            }
            //
        }

        protected void DtpProcessDate_SelectedDateChanged(object sender, Telerik.Web.UI.Calendar.SelectedDateChangedEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            Page_Locking_Setup();
        }

        protected void btnDownloadProvisionalStmt_Click(object sender, EventArgs e)
        {
            objWS_Report = new WS_DentaSoft.WS_Reports();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataSet Sql_MyDataSet = new DataSet();
            Sql_MyDataSet = (DataSet)ViewState["Hr_TProcess_Attendance_header"];

            if (Sql_MyDataSet == null)
            {
                ajxmngr.Alert("No Record Found.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDownloadProvisionalStmt);
                return;
            }

            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

            int varProcessAttendanceID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["ProcessAttendanceID"];
            int varReferenceID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["ReferenceID"];



            DataSet SQL_MyDataSet_Detail_Information = new DataSet();


            SQL_MyDataSet_Detail_Information = objWS_Report.Get_SalaryStatements_Report_Details(
                                    objLogin_Information.LoginCompanyID,
                                    objLogin_Information.LoginOrganizationUnitID,
                                    objLogin_Information.LoginReferenceID,
                                    objLogin_Information.LoginRoleTypeID,
                                    0,
                                    0, "",
                                    "", "", "", 0,
                                    5// Download ProvisionalStatement
                                    , varProcessAttendanceID, varReferenceID, 0,
                                    objLogin_Information.LoginUserID
                                    );


            if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count == 0)
            {
                ajxmngr.Alert("No Record Found.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDownloadProvisionalStmt);
                return;
            }

            ViewState["DownloadProvisionalStatement_Detail"] = SQL_MyDataSet_Detail_Information;

            if (ViewState["DownloadProvisionalStatement_Detail"] != null)
            {
                if ((ViewState["DownloadProvisionalStatement_Detail"] as DataSet).Tables[0].Rows.Count > 0)
                {
                    DataTable dt = new DataTable();
                    DataTable dt1 = new DataTable();
                    dt = (ViewState["DownloadProvisionalStatement_Detail"] as DataSet).Tables[0].Copy();

                    string FileName = "DownloadProvisionalStatement";

                    string attachment = "attachment; filename=" + FileName + ".xls";
                    HttpContext.Current.Response.Clear();
                    HttpContext.Current.Response.AddHeader("content-disposition", attachment);
                    HttpContext.Current.Response.ContentType = "application/vnd.ms-excel";
                    string sTab = "";
                    foreach (DataColumn dc in dt.Columns)
                    {
                        HttpContext.Current.Response.Write(sTab + dc.ColumnName);
                        sTab = "\t";
                    }


                    HttpContext.Current.Response.Write("\n");
                    int i;
                    foreach (DataRow dr in dt.Rows)
                    {
                        sTab = "";
                        string varValue = "";
                        for (i = 0; i < dt.Columns.Count; i++)
                        {
                            varValue = dr[i].ToString();
                            HttpContext.Current.Response.Write(sTab + varValue);

                            sTab = "\t";
                        }
                        HttpContext.Current.Response.Write("\n");
                    }

                    HttpContext.Current.Response.End();
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                    ajxmngr.Alert("Nothing To Export");
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                ajxmngr.Alert("Nothing To Export");
            }
        }

        protected void btnReCalculateAttendance_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if ((bool)ViewState["ScreenInEditMode"] == true)
            {

                DataSet Sql_MyDataSet = new DataSet();
                Sql_MyDataSet = (DataSet)ViewState["Hr_TProcess_Attendance_header"];

                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                int varProcessAttendanceID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["ProcessAttendanceID"];
                int varReferenceID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["ReferenceID"];

                objWS_HR = new WS_MetaCube.WS_HR();
                WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                string varGetErrorMsg = "";
                DataSet ds = new DataSet();
                ds = objWS_HR.Search_Process_Attendance_GetDetail(0, 0, "", "", 0, varProcessAttendanceID, varReferenceID, 1, out varGetErrorMsg, objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID, Convert.ToByte(cmbCategory.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCategory.SelectedValue));
                if (varGetErrorMsg == "")
                {
                    if (ds != null)
                    {
                        if (ds.Tables[0].Rows.Count == 0)
                        {
                            txtMonth1.Text = "";
                            txtYear.Text = "";
                            txtDaysMonth.Text = "";
                            txtWorkingDaysMonth.Text = "";
                            txtNoOfSundaysMonth.Text = "";
                            txtNoOfHolidaysMonth.Text = "";
                            ajxmngr.Alert("No Record Found");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);

                            lblRecordCount.Visible = true;
                            lblRecordCount.Text = "No of Record(s) : " + ds.Tables[0].Rows.Count;
                            ViewState["HR_Process_Attendance"] = ds;
                            ViewState["Edit_Row"] = true;
                            grdProcessAttendance.DataSource = ds;
                            grdProcessAttendance.VirtualItemCount = (ViewState["HR_Process_Attendance"] as DataSet).Tables[0].Rows.Count;
                            grdProcessAttendance.Rebind();
                        }
                        else
                        {
                            if (ds.Tables[0].Columns.Contains("IsSalaryProcessed") == true)
                            {
                                txtMonth1.Text = "";
                                txtYear.Text = "";
                                txtDaysMonth.Text = "";
                                txtWorkingDaysMonth.Text = "";
                                txtNoOfSundaysMonth.Text = "";
                                txtNoOfHolidaysMonth.Text = "";
                                ajxmngr.Alert("Cannot be Re-Calculate, Salary process has been done.");
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                                return;
                            }
                            else
                            {
                                ViewState["HR_Process_Attendance"] = ds;

                                string varErrorMsg = "";
                                DataSet dsErrorDetails = new DataSet();

                                dsErrorDetails = objWS_HR.Check_Process_Attendance_Detail((ViewState["HR_Process_Attendance"] as DataSet),
                                                                                          Convert.ToString(((DataSet)ViewState["HR_Process_Attendance"]).DataSetName),
                                                                                          Convert.ToString(((DataSet)ViewState["HR_Process_Attendance"]).Tables[0].TableName),
                                                                                          objLogin_Information.LoginUserID,
                                                                                          0,
                                                                                          out varErrorMsg);


                                if (varErrorMsg == "")
                                {

                                    if (dsErrorDetails.Tables[0].Rows.Count > 0)
                                    {
                                        ViewState["HR_Process_Attendance_ErrorDetails"] = dsErrorDetails;

                                        lnkbtnViewErrorDetails.Visible = true;
                                        ajxmngr.Alert("Incorrect data found in file.");
                                        return;

                                    }
                                    else
                                    {
                                        lnkbtnViewErrorDetails.Visible = false;
                                        txtMonth1.Text = ds.Tables[0].Rows[0]["Month"].ToString();
                                        txtYear.Text = ds.Tables[0].Rows[0]["Year"].ToString();
                                        txtDaysMonth.Text = ds.Tables[0].Rows[0]["Days_Month"].ToString();
                                        txtWorkingDaysMonth.Text = ds.Tables[0].Rows[0]["WorkingDays_Month"].ToString();
                                        txtNoOfSundaysMonth.Text = ds.Tables[0].Rows[0]["NoOfSundays_Month"].ToString();
                                        txtNoOfHolidaysMonth.Text = ds.Tables[0].Rows[0]["NoOfHolidays_Month"].ToString();
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdProcessAttendance);

                                        lblRecordCount.Visible = true;
                                        lblRecordCount.Text = "No of Record(s) : " + ds.Tables[0].Rows.Count;

                                        ViewState["Edit_Row"] = true;
                                        grdProcessAttendance.DataSource = ds;
                                        grdProcessAttendance.VirtualItemCount = (ViewState["HR_Process_Attendance"] as DataSet).Tables[0].Rows.Count;
                                        grdProcessAttendance.Rebind();
                                    }
                                }
                                else
                                {
                                    ajxmngr.Alert(varErrorMsg);
                                    return;
                                }
                            }
                        }
                    }
                    else
                    {
                        ajxmngr.Alert("No Record Found");
                    }
                }
                else
                {
                    ajxmngr.Alert(varGetErrorMsg);
                }

            }
            else
            {
                ajxmngr.Alert("No Record Found");

            }
        }

        protected void btnReCalculateAttendance_Single_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_TSalary_Utility('" + (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TProcess_Attendance + "','" + Convert.ToInt32(ViewState["ProcessAttendanceID"]) + "','" + Convert.ToInt32(ViewState["ReferenceID"]) + "');", true);
        }

        protected void grdProcessAttendance_ItemCreated(object sender, GridItemEventArgs e)
        {
            //Below code has been added by Amit on 29-07-2019 to restrict Export to Excel based on User access..
            if (e.Item.ItemType == GridItemType.CommandItem)
            {
                if (Convert.ToBoolean((ViewState["pg_Hr_TProcess_Attendance"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                {
                    var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
                    BtnExceltoExcel.Visible = false;
                }

            }
        }
    }
}

