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
    public partial class pg_Hr_TEdit_Attendance : System.Web.UI.Page
    {

        WS_MetaCube.WS_HR objWS_HR;
        const string pconst_grdEditAttendance_Edit = "Edit";
        const string pconst_grdEditAttendance_Delete = "Delete";
        const string pconst_grdEditAttendance_LogID = "LogID";
        const string pconst_grdEditAttendance_EmployeeID = "EmployeeID#";
        const string pconst_grdEditAttendance_Code = "Code";
        const string pconst_grdEditAttendance_Employee = "Employee";
        const string pconst_grdEditAttendance_AttendanceDate = "AttendanceDate#";
        const string pconst_grdEditAttendance_Date = "Date#";
        const string pconst_grdEditAttendance_ActualPresentyDate = "ActualPresentyDate";
        const string pconst_grdEditAttendance_InOut = "InOut";
        const string pconst_grdEditAttendance_Remark = "Remark";
        const string pconst_grdEditAttendance_SourceDB = "SourceDB";
        const string pconst_grdEditAttendance_ModifyByID = "ModifyBy";
        const string pconst_grdEditAttendance_ModificationDate = "ModificationDate";
        const string pconst_grdEditAttendance_IsImportedData = "IsImportedData";
        const string pconst_grdEditAttendance_ConsiderInOut = "ConsiderInOut";

        const int pconst_grdEditAttendance_ColIndex_Edit = 0;
        const int pconst_grdEditAttendance_ColIndex_Delete = 1;
        const int pconst_grdEditAttendance_ColIndex_LogID = 2;
        const int pconst_grdEditAttendance_ColIndex_EmployeeID = 3;
        const int pconst_grdEditAttendance_ColIndex_Code = 4;
        const int pconst_grdEditAttendance_ColIndex_Employee = 5;
        const int pconst_grdEditAttendance_ColIndex_Date = 6;
        const int pconst_grdEditAttendance_ColIndex_InOut = 7;
        const int pconst_grdEditAttendance_ColIndex_Remark = 8;
        const int pconst_grdEditAttendance_ColIndex_SourceDB = 9;
        const int pconst_grdEditAttendance_ColIndex_ModifyByID = 10;
        const int pconst_grdEditAttendance_ColIndex_ModificationDate = 11;

        const string pconst_grdBlankSpace = "&nbsp;";

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["pg_Hr_TEdit_Attendance"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["pg_Hr_TEdit_Attendance"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], false, false, pnlOperationButton, false);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString());
                throw ex;
            }
        }


        private void Clear_Page_Control()
        {
            try
            {
                hdfEmployeeID.Value = "";
                txtEmployee.Text = "";
                txtEmployeeDescription.Text = "";
                hdfDepartmentID.Value = "";
                txtDepartment.Text = "";
                txtDepartmentCode.Text = "";
                dtpStartingDate.SelectedDate = null;
                ViewState["GeneralLedgerAccountGroupID"] = 0;
                ViewState["Set_Edit_Delete_Column"] = true;
                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                BL_Common.Grid_Common_Function.Clear_Grid(grdEditAttendance);
                (ViewState["HR_Edit_Attendance"] as DataSet).Tables[0].Rows.Clear();
                grdEditAttendance.DataSource = ViewState["HR_Edit_Attendance"] as DataSet;
                grdEditAttendance.DataBind();
                hdfSoftwareSubComponentID.Value = "";
                chkAbsent.Checked = false;
                chkRemoveAttendanceForSundayorHoliday.Checked = false;
                Chk_SelectAll.Checked = false;
                txtRemark.Text = "";
                chkAbsent.Enabled = false;
                chkRemoveAttendanceForSundayorHoliday.Enabled = false;
                txtRemark.Enabled = false;
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEditAttendance)] = null;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
                BL_Common.Grid_Common_Function.Clear_Grid(grdEditAttendance);
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                lblTime.Text = "";
                ViewState["DayAllow"] = -4;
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
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyScreenInitialInformation_DataSet = objWS_HR.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEditAttendance, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["pg_Hr_TEdit_Attendance"] = SQL_MyScreenInitialInformation_DataSet;
                    //ViewState["Dates"] = "";
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["DayAllow"] = -4;

                    if (Convert.ToBoolean(SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Authorize]["Hasprivilege"]))
                    {
                        ViewState["DayAllow"] = -40;
                        Btn_AddAttendance.Visible = true;
                    }

                    

                    Set_Operation_Button();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdEditAttendance);
                    ViewState["HR_Edit_Attendance"] = SQL_MyDataSet_Detail_Information.Copy();
                    grdEditAttendance.DataSource = SQL_MyDataSet_Detail_Information;
                    grdEditAttendance.DataBind();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    cmbAttendanceType.SelectedValue = "1";
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbMonth, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_Last12Month_Including_Current, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbYear, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_CurrentYear, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                    cmbMonth.SelectedValue = System.DateTime.Now.Month.ToString();
                    cmbYear.SelectedValue = System.DateTime.Now.Year.ToString();
                    cmbAttendanceType_SelectedIndexChanged(null, null);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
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

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployee, txtEmployee.ID, imgbtnEmployee.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployeeCode1, txtEmployeeCode1.ID, imgbtnEmployee1.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MDepartment, txtDepartmentCode, txtDepartmentCode.ID, imgbtnDepartmentCode.ID, "", 0, "");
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
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
            }
        }


        protected void btnGetDetails_Click(object sender, EventArgs e)
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                //if (txtEmployee.Text == "")
                //{
                //    ajxmngr.Alert("Please Provide Employee ");
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
                //    return;
                //}
                //if (dtpStartingDate.SelectedDate == null)
                //{
                //    ajxmngr.Alert("Please Provide Date ");
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
                //    return;
                //}
                objWS_HR = new WS_MetaCube.WS_HR();
                WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet ds = new DataSet();
                SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                DataSet Sql_MyDataSet = new DataSet();
                ds = objWS_HR.Search_Edit_Attendance(Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value), Convert.ToDateTime(dtpStartingDate.SelectedDate), Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value));
                ViewState["HR_Edit_Attendance"] = ds;
                grdEditAttendance.DataSource = ViewState["HR_Edit_Attendance"];
                grdEditAttendance.DataBind();
                ViewState["Set_Edit_Delete_Column"] = true;
                if (ds.Tables[0].Rows.Count == 0)
                {
                    ajxmngr.Alert("No Record Found");
                    chkAbsent.Enabled = false;
                    chkRemoveAttendanceForSundayorHoliday.Enabled = false;
                    txtRemark.Enabled = false;
                    chkAbsent.Checked = false;
                    chkRemoveAttendanceForSundayorHoliday.Checked = false;
                    txtRemark.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
                    lblMessage.Text = "";
                }
                else
                {
                    chkAbsent.Enabled = true;
                    chkRemoveAttendanceForSundayorHoliday.Enabled = true;
                    txtRemark.Enabled = true;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
                }
                if (ds.Tables[1].Rows.Count > 0)
                {
                    chkAbsent.Enabled = true;
                    txtRemark.Enabled = true;
                    chkAbsent.Checked = Convert.ToBoolean(ds.Tables[1].Rows[0]["Absent"]);
                    chkRemoveAttendanceForSundayorHoliday.Enabled = true;
                    //txtRemark.Enabled = true;
                    chkRemoveAttendanceForSundayorHoliday.Checked = Convert.ToBoolean(ds.Tables[1].Rows[0]["RemoveAttendanceForSundayOrHoliday"]);
                    txtRemark.Text = Convert.ToString(ds.Tables[1].Rows[0]["Remark"]);
                }


                string varHoursToBeCompleted;
                string varHoursCompleted;
                if (ds != null && ds.Tables[1].Rows.Count > 0)
                {
                    varHoursToBeCompleted = Convert.ToString(ds.Tables[1].Rows[0]["HoursToBeCompleted"]);
                    varHoursCompleted = Convert.ToString(ds.Tables[1].Rows[0]["HoursCompleted"]);


                    lblTime.Text = "Hours to be completed:-" + varHoursToBeCompleted + "    Hours completed:-" + varHoursCompleted;
                }
                else
                {
                    lblTime.Text = "";

                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
            }
        }
        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(bool varbtn)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdEditAttendance, false) == false)
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }


            try
            {
                if (varbtn)
                {
                    if (chkAbsent.Checked == false)
                    {
                        if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["HR_Edit_Attendance"] as DataSet).Tables[0], pconst_grdEditAttendance_Code, pconst_grdEditAttendance_Delete, false) == false)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdEditAttendance);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                    if (chkRemoveAttendanceForSundayorHoliday.Checked == false)
                    {
                        if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["HR_Edit_Attendance"] as DataSet).Tables[0], pconst_grdEditAttendance_Code, pconst_grdEditAttendance_Delete, false) == false)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdEditAttendance);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }

                    if (chkAbsent.Checked == true && chkRemoveAttendanceForSundayorHoliday.Checked == true)
                    {
                        chkRemoveAttendanceForSundayorHoliday.Checked = false;
                        chkAbsent.Checked = false;
                        ajxmngr.Alert("Only Allow Mark Absent Or Remove Attendance At A Time  ");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    DateTime date = Convert.ToDateTime(dtpStartingDate.SelectedDate);
                    DayOfWeek day = date.DayOfWeek;

                    bool varHoliday = false;
                    varHoliday = new BL_Common.Form_Common_Method().Check_PP_MEmployee_IsHoliday(
                       Convert.ToDateTime(dtpStartingDate.SelectedDate),
                        Convert.ToInt32(Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value)));
                    if (chkAbsent.Checked == true)
                    {

                        if (day == DayOfWeek.Sunday)
                        {
                            chkAbsent.Checked = false;
                            ajxmngr.Alert("Mark Absent Not Allow For Sunday");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                        else if (varHoliday == true)
                        {
                            chkAbsent.Checked = false;
                            ajxmngr.Alert("Mark Absent Not Allow For Holiday");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }


                    }

                    if (chkRemoveAttendanceForSundayorHoliday.Checked == true)
                    {
                        if (day != DayOfWeek.Sunday && varHoliday == false)
                        {
                            chkRemoveAttendanceForSundayorHoliday.Checked = false;
                            ajxmngr.Alert("Please Select Date of Sunday or Holiday");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful; 
                        }
                        //else if (varHoliday == false)
                        //{
                        //    chkRemoveAttendanceForSundayorHoliday.Checked = false;
                        //    ajxmngr.Alert("Please Select Date of Holiday");
                        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
                        //    return;

                        //}
                    }
                    if (chkAbsent.Checked == true && txtRemark.Text == "")
                    {
                        ajxmngr.Alert("Please Provide Remark");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    if (chkRemoveAttendanceForSundayorHoliday.Checked == true && txtRemark.Text == "")
                    {
                        ajxmngr.Alert("Please Provide Remark");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    if (dtpStartingDate.SelectedDate == null)
                    {
                        ajxmngr.Alert("Please Provide Date");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if ((ViewState["HR_Edit_Attendance"] as DataSet) == null || (ViewState["HR_Edit_Attendance"] as DataSet).Tables[0].Rows.Count == 0)
                    {
                        ajxmngr.Alert("No Records Found.");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, Calendar1);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    objWS_HR = new WS_MetaCube.WS_HR();
                    bool varIsAllowanceApplicable = objWS_HR.Check_IsAllowanceApplicableFromPage(Convert.ToInt32(hdfEmployeeID.Value), Convert.ToDateTime(dtpStartingDate.SelectedDate));
                    if (varIsAllowanceApplicable == true)
                    {
                        ajxmngr.Alert("Please delete from Allowance Applicable from page.");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    string varShortfallAdjustment = objWS_HR.Check_ShortfallAdjustment(Convert.ToInt32(hdfEmployeeID.Value), Convert.ToDateTime(dtpStartingDate.SelectedDate));
                    if (varShortfallAdjustment != "")
                    {
                        ajxmngr.Alert(varShortfallAdjustment);
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    bool varFoundIn = false;
                    bool varFoundOut = false;
                    int countIn = 0;
                    int countOut = 0;
                    for (int i = 0; i < (ViewState["HR_Edit_Attendance"] as DataSet).Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToBoolean((ViewState["HR_Edit_Attendance"] as DataSet).Tables[0].Rows[i]["Delete"]) == false &&
                           Convert.ToDateTime((ViewState["HR_Edit_Attendance"] as DataSet).Tables[0].Rows[i]["AttendanceDate"]).Date > Convert.ToDateTime(dtpStartingDate.SelectedDate).AddDays(1).Date)
                        {
                            ajxmngr.Alert("Attendance Date cannot be greater than 2 days.");
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdEditAttendance, i, pconst_grdEditAttendance_AttendanceDate, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                        if (Convert.ToBoolean((ViewState["HR_Edit_Attendance"] as DataSet).Tables[0].Rows[i]["Delete"]) == false &&
                            Convert.ToDateTime((ViewState["HR_Edit_Attendance"] as DataSet).Tables[0].Rows[i]["AttendanceDate"]).Date < Convert.ToDateTime(dtpStartingDate.SelectedDate).Date)
                        {
                            ajxmngr.Alert("Grid Attendance Date cannot be less than provided Date");
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdEditAttendance, i, pconst_grdEditAttendance_AttendanceDate, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                        if (Convert.ToBoolean(Convert.ToString((ViewState["HR_Edit_Attendance"] as DataSet).Tables[0].Rows[i]["AttendanceProcessed"]) == "" ? "false" : Convert.ToString((ViewState["HR_Edit_Attendance"] as DataSet).Tables[0].Rows[i]["AttendanceProcessed"])) == true)
                        {
                            ajxmngr.Alert("Grid Attendance Date cannot be Edit, Attendance has been processed.");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdEditAttendance);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                        //For In
                        if (Convert.ToBoolean((ViewState["HR_Edit_Attendance"] as DataSet).Tables[0].Rows[i]["Delete"]) == false
                           && Convert.ToBoolean((ViewState["HR_Edit_Attendance"] as DataSet).Tables[0].Rows[i][pconst_grdEditAttendance_ConsiderInOut]) == true
                           && Convert.ToBoolean((ViewState["HR_Edit_Attendance"] as DataSet).Tables[0].Rows[i][pconst_grdEditAttendance_InOut]) == false)
                        {
                            varFoundIn = true;

                        }
                        //For Out
                        if (Convert.ToBoolean((ViewState["HR_Edit_Attendance"] as DataSet).Tables[0].Rows[i]["Delete"]) == false
                           && Convert.ToBoolean((ViewState["HR_Edit_Attendance"] as DataSet).Tables[0].Rows[i][pconst_grdEditAttendance_ConsiderInOut]) == true
                           && Convert.ToBoolean((ViewState["HR_Edit_Attendance"] as DataSet).Tables[0].Rows[i][pconst_grdEditAttendance_InOut]) == true)
                        {
                            varFoundOut = true;

                        }

                        if (Convert.ToBoolean((ViewState["HR_Edit_Attendance"] as DataSet).Tables[0].Rows[i]["Delete"]) == false
                          && Convert.ToBoolean((ViewState["HR_Edit_Attendance"] as DataSet).Tables[0].Rows[i][pconst_grdEditAttendance_InOut]) == false)
                        {
                            countIn++;
                        }
                        if (Convert.ToBoolean((ViewState["HR_Edit_Attendance"] as DataSet).Tables[0].Rows[i]["Delete"]) == false
                           && Convert.ToBoolean((ViewState["HR_Edit_Attendance"] as DataSet).Tables[0].Rows[i][pconst_grdEditAttendance_InOut]) == true)
                        {
                            countOut++;
                        }
                    }
                    if (varFoundIn == false && countIn > 0)
                    {
                        ajxmngr.Alert("Please Tick any one record for Consider In.");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdEditAttendance);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (varFoundOut == false && countOut > 0)
                    {
                        ajxmngr.Alert("Please Tick any one record for Consider Out.");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdEditAttendance);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    DateTime varAttendanceDate;
                    TimeSpan varTimeIn = new TimeSpan();
                    for (int i = 0; i < (ViewState["HR_Edit_Attendance"] as DataSet).Tables[0].Rows.Count; i++)
                    {
                        varTimeIn = Convert.ToDateTime((ViewState["HR_Edit_Attendance"] as DataSet).Tables[0].Rows[i]["Date"]).TimeOfDay;
                        varAttendanceDate = Convert.ToDateTime((ViewState["HR_Edit_Attendance"] as DataSet).Tables[0].Rows[i]["AttendanceDate"]).Date;
                        varAttendanceDate = varAttendanceDate.AddMinutes(varTimeIn.TotalMinutes);
                        (ViewState["HR_Edit_Attendance"] as DataSet).Tables[0].Rows[i]["AttendanceDate"] = varAttendanceDate;
                        (ViewState["HR_Edit_Attendance"] as DataSet).Tables[0].Rows[i]["Date"] = dtpStartingDate.SelectedDate;


                    }
                }
                else
                {
                    if (Convert.ToInt32(hdfEmployeeID1.Value == "" ? "0" : hdfEmployeeID1.Value) == 0)
                    {
                        ajxmngr.Alert("Please Provide Employee Code.");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode1);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    // SelectedDates.Add(Calendar1.SelectedDate);
                    if (SelectedDates.Count() == 0)
                    {
                        ajxmngr.Alert("Please Select Days.");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, Calendar1);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    //if((ViewState["DayWiseDataSet"] as DataSet) == null || (ViewState["DayWiseDataSet"] as DataSet).Tables[0].Rows.Count == 0)
                    //{
                    //    ajxmngr.Alert("No Records Found.");
                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, Calendar1);
                    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //}
                    //if ((ViewState["DayWiseDataSet"] as DataSet) != null && (ViewState["DayWiseDataSet"] as DataSet).Tables[0].Rows.Count > 0 && Convert.ToBoolean((ViewState["DayWiseDataSet"] as DataSet).Tables[0].Rows[0]["AttendanceProcessed"]) == true)
                    //{
                    //    ajxmngr.Alert("Grid Attendance Date cannot be Edit, Attendance has been processed.");
                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, Calendar1);
                    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //}

                    //if ((ViewState["DayWiseDataSet"] as DataSet) != null && (ViewState["DayWiseDataSet"] as DataSet).Tables[0].Rows.Count > 0 && Convert.ToBoolean((ViewState["DayWiseDataSet"] as DataSet).Tables[0].Rows[0]["IsPaidLeave"]) == true)
                    //{
                    //    ajxmngr.Alert("Please delete the shortfall leave adjusted.");
                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, Calendar1);
                    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //}

                    if (Convert.ToBoolean(ViewState["AttendanceProcessed"]) == true)
                    {
                        ajxmngr.Alert("Grid Attendance Date cannot be Edit, Attendance has been processed.");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, Calendar1);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    else if (Convert.ToBoolean(ViewState["IsPaidLeave"]) == true)
                    {
                        ajxmngr.Alert("Please delete the shortfall leave adjusted.");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, Calendar1);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                  

                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {

            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }


        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation(true) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    

                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                    int varID = 0;
                    WS_MetaCube.WS_HR objWS_HR = new WS_MetaCube.WS_HR();
                    objWS_HR = new WS_MetaCube.WS_HR();
                    DataSet Sql_MyDataSet = new DataSet();
                    try
                    {

                        bool varIsOTForm;
                        string varErrorMsg = "";

                        varIsOTForm = new BL_Common.Form_Common_Method().Get_EmployeeIsOTForm(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpStartingDate.SelectedDate), hdfEmployeeID.Value == "" ? 0 : Convert.ToInt32(hdfEmployeeID.Value), 0, out varErrorMsg);

                        if (varErrorMsg != "")
                        {
                            ajxmngr.Alert(varErrorMsg);
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
                            return;
                        }

                        if (varIsOTForm == true)
                        {
                            ajxmngr.Alert("Cannot be Save. Provided Date and Employee OT Form has been filled.");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
                            return;
                        }

                        if (BL_Common.Form_Common_Method.Check_AdjustmentEmployeeCode(hdfEmployeeID.Value == "" ? 0 : Convert.ToInt32(hdfEmployeeID.Value), dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpStartingDate.SelectedDate), 2))
                        {                             
                            ajxmngr.Alert("Cannot be Save.Record already exists for provided Date and Employee in Absent Adjustment Form.");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
                            return;
                        }

                        varID = objWS_HR.Edit_Attendance_Insert(Session, (ViewState["HR_Edit_Attendance"] as DataSet), objLogin_Information.LoginUserID, Convert.ToInt32(hdfEmployeeID.Value), Convert.ToDateTime(dtpStartingDate.SelectedDate), chkAbsent.Checked, txtRemark.Text, chkRemoveAttendanceForSundayorHoliday.Checked);
                        if (varID == 0)
                        {
                            if (txtEmployee.Text == "")
                            {
                                ajxmngr.Alert("Please Provide Employee ");
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
                                return;
                            }
                            if (dtpStartingDate.SelectedDate == null)
                            {
                                ajxmngr.Alert("Please Provide Date ");
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
                                return;
                            }
                            btnGetDetails_Click(null, null);
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordInsertedSuccessfully]["Description"].ToString();
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
                        }
                        else
                        {
                            ajxmngr.Alert("Failed !");
                        }
                    }
                    catch (Exception ex)
                    {
                        ajxmngr.Alert(ex.Message);
                    }
                    finally
                    {
                        objWS_HR = null;
                    }
                    //$$$ If Screen is in edit mode then update record
                }
            }
        }
        protected void imgbtnEmployee_Click(object sender, EventArgs e)
        {

            ViewState["ImageButtonClicked"] = true;
            txtEmployee_TextChanged(sender, e);

        }

        protected void txtEmployee_TextChanged(object sender, EventArgs e)
        {
            if (dtpStartingDate.SelectedDate != null)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                DataRow My_DataRow;

                //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployee.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployee.ID, out My_DataRow, Convert.ToInt32(hdfDepartmentID.Value == "" ? "0" : hdfDepartmentID.Value));

                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtEmployee.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployee.ID, out My_DataRow,
               (byte)BL_Common.Common.Enum_SituationID.Six, 0, 0, objLogin_Information.LoginOrganizationUnitID,objLogin_Information.LoginUserID,objLogin_Information.LoginCompanyID
               );

                hdfEmployeeID.Value = My_DataRow["ID"].ToString();
                txtEmployee.Text = My_DataRow["Code"].ToString();
                txtEmployeeDescription.Text = My_DataRow["Description"].ToString();

                bool varIsNightShift;
                string varErrorMsg = "";

                varIsNightShift = new BL_Common.Form_Common_Method().Get_EmployeeIsNightShift(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpStartingDate.SelectedDate), hdfEmployeeID.Value == "" ? 0 : Convert.ToInt32(hdfEmployeeID.Value), 0, out varErrorMsg);

                if (varErrorMsg == "")
                {
                    hdfIsNightShift.Value = varIsNightShift.ToString();
                }
                else
                {
                    hdfIsNightShift.Value = "false";
                    ajxmngr.Alert(varErrorMsg);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
                    return;
                }


                if (hdfEmployeeID.Value != "0" && hdfEmployeeID.Value != "")
                {
                    btnGetDetails_Click(null, null);
                }
                else
                {
                    (ViewState["HR_Edit_Attendance"] as DataSet).Tables[0].Rows.Clear();
                    grdEditAttendance.DataSource = ViewState["HR_Edit_Attendance"] as DataSet;
                    grdEditAttendance.DataBind();
                }
                ViewState["ImageButtonClicked"] = false;
            }
            else
            {
                txtEmployee.Text = "";
                ajxmngr.Alert("Please select Date");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
            }
        }


        protected void dsInoutID_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsInoutID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_HR_TimeInout, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEditAttendance, 1, true);
        }

        protected void grdEditAttendance_ItemCreated(object sender, GridItemEventArgs e)
        {

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdEditAttendance_Row"] = e;
                ((e.Item as GridEditableItem)[pconst_grdEditAttendance_Code].Controls[0] as TextBox).AutoPostBack = true;
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, ((e.Item as GridEditableItem)[pconst_grdEditAttendance_Code].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdEditAttendance_Code.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdEditAttendance.ID);// ""
            }
        }

        protected void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            try
            {
                bool varPreviousConsiderInOut = false;
                bool varCurrentConsiderInOut = false;

                bool varInOut = false;

                int varLogID = 0;
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["HR_Edit_Attendance"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        if (e.Item.OwnerGridID == grdEditAttendance.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                        }
                    }
                    else
                    {
                        if (e.Item.OwnerGridID == grdEditAttendance.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex];

                            varPreviousConsiderInOut = Convert.ToBoolean(DataSet_Row[pconst_grdEditAttendance_ConsiderInOut]);
                            varLogID = Convert.ToInt32(DataSet_Row[pconst_grdEditAttendance_LogID]);
                        }
                    }
                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

                    varInOut = Convert.ToBoolean(DataSet_Row[pconst_grdEditAttendance_InOut]);
                    varCurrentConsiderInOut = Convert.ToBoolean(DataSet_Row[pconst_grdEditAttendance_ConsiderInOut]);
                    if (varCompulsary_Column_UniqueName != "")
                    {
                        Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Canceled == false) ///New added @@@@@@@@
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                if (e.Item.OwnerGridID == grdEditAttendance.ID)
                                {
                                    DataSet_Row[pconst_grdEditAttendance_Delete] = false;

                                    if (varCurrentConsiderInOut == true)
                                    {
                                        for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                                        {
                                            if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdEditAttendance_InOut]) == varInOut)
                                            {
                                                SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdEditAttendance_ConsiderInOut] = false;
                                                SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdEditAttendance_Edit] = true;
                                            }
                                        }
                                    }

                                    SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);


                                }

                                ViewState["HR_Edit_Attendance"] = SQL_MyDataSet_Detail_Information;
                            }
                            else
                            {
                                if (e.Item.OwnerGridID == grdEditAttendance.ID)
                                {
                                    DataSet_Row[pconst_grdEditAttendance_Edit] = true;
                                }

                                if (varCurrentConsiderInOut != varPreviousConsiderInOut)
                                {
                                    if (varCurrentConsiderInOut == true)
                                    {
                                        for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                                        {
                                            if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdEditAttendance_LogID]) != varLogID)
                                            {
                                                if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdEditAttendance_InOut]) == varInOut)
                                                {
                                                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdEditAttendance_ConsiderInOut] = false;
                                                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdEditAttendance_Edit] = true;
                                                }
                                            }
                                        }
                                    }
                                }

                                ViewState["HR_Edit_Attendance"] = SQL_MyDataSet_Detail_Information;

                            }


                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdEditAttendance.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["HR_Edit_Attendance"];
                    if (e.Item.OwnerGridID == grdEditAttendance.ID)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdEditAttendance_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdEditAttendance_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdEditAttendance_Delete].ToString()));
                        ViewState["HR_Edit_Attendance"] = SQL_MyDataSet_Detail_Information;
                    }
                }

            }
            catch
            {
                e.Canceled = true;
                //lblMessage.Text = ex.Message;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            try
            {


                if (varColumnUniqueName == pconst_grdEditAttendance_EmployeeID)
                {
                    ajxmngr.Alert("Please Provide Employee.");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdEditAttendance, varItemIndex, pconst_grdEditAttendance_EmployeeID, false);
                }
                if (varColumnUniqueName == pconst_grdEditAttendance_AttendanceDate)
                {
                    ajxmngr.Alert("Please provide Attendance Date");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdEditAttendance, varItemIndex, pconst_grdEditAttendance_AttendanceDate, false);
                    //BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdEditAttendance, varItemIndex, pconst_grdEditAttendance_AttendanceDate);
                }
                if (varColumnUniqueName == pconst_grdEditAttendance_Date)
                {
                    ajxmngr.Alert("Please Provide Time.");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdEditAttendance, varItemIndex, pconst_grdEditAttendance_Date, false);
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(" Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);

            }
        }
        protected void grdEditAttendance_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdEditAttendance.DataSource = (ViewState["HR_Edit_Attendance"] as DataSet);
            }
        }
        protected void grdEditAttendance_ItemDataBound(object sender, GridItemEventArgs e)
        {
            //BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdEditAttendance, e, BL_Common.Common.Enum_SoftwareComponent.HR);
            BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdEditAttendance);
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                (item[pconst_grdEditAttendance_Code].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdEditAttendance_Code].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdEditAttendance_EmployeeID].Controls[0] as RadNumericTextBox).Text = hdfEmployeeID.Value;
                (item[pconst_grdEditAttendance_Code].Controls[0] as TextBox).Text = txtEmployee.Text;
                (item[pconst_grdEditAttendance_Employee].Controls[0] as TextBox).Text = txtEmployeeDescription.Text;

                (item[pconst_grdEditAttendance_Employee].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdEditAttendance_Employee].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                //if((item[pconst_grdEditAttendance_Date].Controls[0] as RadDateTimePicker).SelectedDate == null)
                //    {
                //    (item[pconst_grdEditAttendance_Date].Controls[0] as RadDateTimePicker).SelectedDate = dtpStartingDate.SelectedDate;

                //} 
                (item[pconst_grdEditAttendance_Code].Controls[0] as TextBox).Width = System.Web.UI.WebControls.Unit.Percentage(99);
                (item[pconst_grdEditAttendance_InOut].Controls[0] as RadComboBox).Width = System.Web.UI.WebControls.Unit.Percentage(99);


                (item[pconst_grdEditAttendance_AttendanceDate].Controls[0] as RadDatePicker).DateInput.DateFormat = "dd-MM-yyyy";
                (item[pconst_grdEditAttendance_AttendanceDate].Controls[0] as RadDatePicker).DateInput.DisplayDateFormat = "dd-MM-yyyy";
                (item[pconst_grdEditAttendance_AttendanceDate].Controls[0] as RadDatePicker).Width = System.Web.UI.WebControls.Unit.Percentage(99);

                (item[pconst_grdEditAttendance_Date].Controls[0] as RadTimePicker).DateInput.DateFormat = "hh:mm tt";
                (item[pconst_grdEditAttendance_Date].Controls[0] as RadTimePicker).DateInput.DisplayDateFormat = "hh:mm tt";
                (item[pconst_grdEditAttendance_Date].Controls[0] as RadTimePicker).Width = System.Web.UI.WebControls.Unit.Percentage(99);



                if (Convert.ToBoolean((item[pconst_grdEditAttendance_IsImportedData].Controls[0] as TextBox).Text == "" ? false : Convert.ToBoolean((item[pconst_grdEditAttendance_IsImportedData].Controls[0] as TextBox).Text)) == true)
                {
                    (item[pconst_grdEditAttendance_AttendanceDate].Controls[0] as RadDatePicker).Enabled = false;
                    (item[pconst_grdEditAttendance_Date].Controls[0] as RadTimePicker).Enabled = false;
                    (item[pconst_grdEditAttendance_InOut].Controls[0] as RadComboBox).Enabled = false;
                }
                else
                {
                    if (dtpStartingDate.SelectedDate != null && Convert.ToBoolean(hdfIsNightShift.Value) == true)
                    {
                        (item[pconst_grdEditAttendance_AttendanceDate].Controls[0] as RadDatePicker).Enabled = true;
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdEditAttendance, e, BL_Common.Common.Enum_SoftwareComponent.HR, (item[pconst_grdEditAttendance_AttendanceDate].Controls[0] as RadDatePicker), (item[pconst_grdEditAttendance_Remark].Controls[0] as TextBox));
                    }
                    else
                    {
                        (item[pconst_grdEditAttendance_AttendanceDate].Controls[0] as RadDatePicker).Enabled = false;
                        (item[pconst_grdEditAttendance_AttendanceDate].Controls[0] as RadDatePicker).SelectedDate = dtpStartingDate.SelectedDate;
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdEditAttendance, e, BL_Common.Common.Enum_SoftwareComponent.HR, (item[pconst_grdEditAttendance_Date].Controls[0] as RadDatePicker), (item[pconst_grdEditAttendance_Remark].Controls[0] as TextBox));
                    }


                    //(item[pconst_grdEditAttendance_AttendanceDate].Controls[0] as RadDatePicker).Enabled = true;
                    //(item[pconst_grdEditAttendance_Date].Controls[0] as RadTimePicker).Enabled = true;
                    //(item[pconst_grdEditAttendance_InOut].Controls[0] as RadComboBox).Enabled = true;
                }

            }
        }
        protected void grdEditAttendance_ItemCommand(object source, GridCommandEventArgs e)
        {

            if (chkAbsent.Checked)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
                ajxmngr.Alert("Punch Edit Delete Not allowed when Employee is Absent");
                e.Canceled = true;
                return;
            }

            if ((e.CommandName == RadGrid.DeleteCommandName))
            {
                if (grdEditAttendance.Items[e.Item.ItemIndex][pconst_grdEditAttendance_IsImportedData].Text == "" ||
                    grdEditAttendance.Items[e.Item.ItemIndex][pconst_grdEditAttendance_IsImportedData].Text == pconst_grdBlankSpace ? false : Convert.ToBoolean(grdEditAttendance.Items[e.Item.ItemIndex][pconst_grdEditAttendance_IsImportedData].Text) == true
                   )
                {
                    e.Canceled = true;
                    ajxmngr.Alert("Delete Cannot be Allowed of Original Attendance record.");
                    return;
                }
            }


            hdfSearchComponent.Value = "";
            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset(e);
            }

            if (
                    (e.CommandName == RadGrid.EditCommandName)
                    || (e.CommandName == RadGrid.CancelCommandName)
                    || (e.CommandName == RadGrid.UpdateCommandName)
                    || (e.CommandName == RadGrid.InitInsertCommandName)
                    || (e.CommandName == RadGrid.PerformInsertCommandName)
                    || (e.CommandName == RadGrid.DeleteCommandName)
                )
            {

                if (hdfEmployeeID.Value == "")
                {
                    ajxmngr.Alert("Please Provide Employee.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
                    e.Canceled = true;
                    return;
                }
                if (dtpStartingDate.SelectedDate == null)
                {
                    ajxmngr.Alert("Please Provide Date.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
                    e.Canceled = true;
                    return;
                }

                ViewState["Set_Edit_Delete_Column"] = true;

                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        ViewState["Set_Edit_Delete_Column"] = true;
                        grdEditAttendance.Rebind();
                    }
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["HR_Edit_Attendance"];

                }
                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if ((grdEditAttendance.EditItems.Count != 0) || (grdEditAttendance.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        grdEditAttendance.Rebind();
                    }
                }
            }
        }

        protected void grdEditAttendance_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdEditAttendance.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdEditAttendance, (ViewState["HR_Edit_Attendance"] as DataSet).Tables[0], pconst_grdEditAttendance_Edit, pconst_grdEditAttendance_Delete, i);

                }
                ViewState["Set_Edit_Delete_Column"] = false;

            }
        }

        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        //>>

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
                    case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForConfirmationMessage:
                        {
                            if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Customer"]) == true)
                            {
                                if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                                {
                                    (ViewState["HR_Edit_Attendance"] as DataSet).Tables[0].Rows.Clear();
                                    grdEditAttendance.Rebind();
                                    txtEmployee_TextChanged(sender, e);
                                }
                                else
                                {
                                    txtEmployee.Text = ViewState["Code"].ToString();

                                }
                                ViewState["ConfirmationPostBack_Customer"] = false;
                                BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtEmployee.ID.ToString(), false);
                                BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdEditAttendance.ID.ToString(), false);
                            }
                        }
                        break;
                    case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                        {
                            BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEditAttendance);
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
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                        {
                                            if (varSearchComponent[2].ToString() == txtEmployee.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfEmployeeID);
                                                varControlArrayList.Add(txtEmployee);
                                                varControlArrayList.Add(txtEmployeeDescription);
                                                varControlArrayList.Add(hdfIsNightShift);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_8, varSearchComponent.Length);
                                                if (hdfEmployeeID.Value != "0" && hdfEmployeeID.Value != "")
                                                {
                                                    bool varIsNightShift;
                                                    string varErrorMsg = "";

                                                    varIsNightShift = new BL_Common.Form_Common_Method().Get_EmployeeIsNightShift(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpStartingDate.SelectedDate), hdfEmployeeID.Value == "" ? 0 : Convert.ToInt32(hdfEmployeeID.Value), 0, out varErrorMsg);

                                                    if (varErrorMsg == "")
                                                    {
                                                        hdfIsNightShift.Value = varIsNightShift.ToString();
                                                    }
                                                    else
                                                    {
                                                        hdfIsNightShift.Value = "false";
                                                        ajxmngr.Alert(varErrorMsg);
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
                                                        return;
                                                    }
                                                    btnGetDetails_Click(null, null);
                                                }
                                                else
                                                {
                                                    (ViewState["HR_Edit_Attendance"] as DataSet).Tables[0].Rows.Clear();
                                                    grdEditAttendance.DataSource = ViewState["HR_Edit_Attendance"] as DataSet;
                                                    grdEditAttendance.DataBind();
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
                                                }



                                            }

                                            if (varSearchComponent[2].ToString() == txtEmployeeCode1.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfEmployeeID1);
                                                varControlArrayList.Add(txtEmployeeCode1);
                                                varControlArrayList.Add(txtEmployeeDescription1);
                                                varControlArrayList.Add(hdfIsNightShift1);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_8, varSearchComponent.Length);
                                                if (hdfEmployeeID1.Value != "0" && hdfEmployeeID1.Value != "")
                                                {
                                                    Set_Data_IN_Calendar();
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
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
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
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
        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdEditAttendance_Row"];
            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });

                ViewState["ImageButtonClicked"] = true;
                e1 = (GridItemEventArgs)Session["grdEditAttendance_Row"];
            }
        }

        protected void dtpStartingDate_SelectedDateChanged(object sender, Telerik.Web.UI.Calendar.SelectedDateChangedEventArgs e)
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (dtpStartingDate.SelectedDate != null && Convert.ToDateTime(dtpStartingDate.SelectedDate).Date > objLogin_Information.ServerDate.Date)
            {
                dtpStartingDate.SelectedDate = null;
                ajxmngr.Alert("Date Cannot be greater than Server Date.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
                return;
            }

            if (hdfEmployeeID.Value != "0" && hdfEmployeeID.Value != "" && dtpStartingDate.SelectedDate != null)
            {
                bool varIsNightShift;
                string varErrorMsg = "";

                varIsNightShift = new BL_Common.Form_Common_Method().Get_EmployeeIsNightShift(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpStartingDate.SelectedDate), hdfEmployeeID.Value == "" ? 0 : Convert.ToInt32(hdfEmployeeID.Value), 0, out varErrorMsg);

                if (varErrorMsg == "")
                {
                    hdfIsNightShift.Value = varIsNightShift.ToString();
                }
                else
                {
                    hdfIsNightShift.Value = "false";
                    ajxmngr.Alert(varErrorMsg);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
                    return;
                }

                btnGetDetails_Click(null, null);
            }
            else
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
        }
        protected void imgbtnEmployee1_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtEmployeeCode1_TextChanged(sender, e);
        }

        protected void txtEmployeeCode1_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataRow My_DataRow;

            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployeeCode1.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode1.ID, out My_DataRow, 0);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtEmployeeCode1.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode1.ID, out My_DataRow,
              (byte)BL_Common.Common.Enum_SituationID.Seven, 0, 0, objLogin_Information.LoginOrganizationUnitID,objLogin_Information.LoginUserID,objLogin_Information.LoginCompanyID
              );
            hdfEmployeeID1.Value = My_DataRow["ID"].ToString();
            txtEmployeeCode1.Text = My_DataRow["Code"].ToString();
            txtEmployeeDescription1.Text = My_DataRow["Description"].ToString();
            hdfIsNightShift1.Value = My_DataRow["IsNightShift"].ToString();

            if (hdfEmployeeID1.Value != "0" && hdfEmployeeID1.Value != "")
            {
                Set_Data_IN_Calendar();
            }
            else
            {
                btnClear1_Click(null, null);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode1);
            }
            ViewState["ImageButtonClicked"] = false;
            Chk_SelectAll.Checked = false;

        }

        protected void cmbAttendanceType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbAttendanceType.SelectedValue == "1")
            {
                pnlJobMonthlyBases.Style.Add("display", "none");
                pnlJobCardMonthlyBases.Style.Add("display", "none");
                //btnSave1.Style.Add("display", "none");
                //btnClear1.Style.Add("display", "none");

                btnSave1.Visible = false;
                btnClear1.Visible = false;
                btnSave.Visible = true;
                btnClear.Visible = true;
                Chk_SelectAll.Visible = false;
                lbl_SelectAll.Visible = false;

                pnlJobEntryRegister.Style.Add("display", "block");
                pnlJobCartInformation.Style.Add("display", "block");
                //btnSave.Style.Add("display", "block");
                //btnClear.Style.Add("display", "block");
            }
            else if (cmbAttendanceType.SelectedValue == "2")
            {
                pnlJobEntryRegister.Style.Add("display", "none");
                pnlJobCartInformation.Style.Add("display", "none");
                //btnSave.Style.Add("display", "none");
                //btnClear.Style.Add("display", "none");

                pnlJobMonthlyBases.Style.Add("display", "block");
                pnlJobCardMonthlyBases.Style.Add("display", "block");
                //btnSave1.Style.Add("display", "block");
                //btnClear1.Style.Add("display", "block");

                btnSave1.Visible = true;
                btnClear1.Visible = true;
                btnSave.Visible = false;
                btnClear.Visible = false;
                Chk_SelectAll.Visible = true;
                lbl_SelectAll.Visible = true;
            }
            btnClear1_Click(null, null);
            lblMessage.Text = "";
        }
        public List<DateTime> SelectedDates
        {
            get
            {
                if (ViewState["Dates"] == null)
                    ViewState["Dates"] = new List<DateTime>();
                return (List<DateTime>)ViewState["Dates"];
            }
            set
            {
                ViewState["Dates"] = value;
            }
        }
        protected void Calendar1_PreRender(object sender, EventArgs e)
        {


            Calendar1.SelectedDates.Clear();
            foreach (DateTime dt in SelectedDates)
                Calendar1.SelectedDates.Add(dt);

        }
        //rupesh
        protected void Calendar1_SelectionChanged(object sender, EventArgs e)
        {

            if (Convert.ToBoolean(ViewState["FromCheckbox"]))
            {

                Calendar1.SelectedDate = Convert.ToDateTime(ViewState["AddedDates"]);

                if (!SelectedDates.Contains(Calendar1.SelectedDate))
                    SelectedDates.Add(Calendar1.SelectedDate);

                ViewState["Dates"] = SelectedDates;


            }
            else
            {
                WS_MetaCube.WS_HR objWS_HR = new WS_MetaCube.WS_HR();

                if (Convert.ToInt32(hdfEmployeeID1.Value == "" ? "0" : hdfEmployeeID1.Value) == 0)
                {
                    ajxmngr.Alert("Please Provide Employee Code.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode1);
                    return;
                }

                bool varIsVerify = objWS_HR.Check_IsVerifiedAttendance(Convert.ToInt32(hdfEmployeeID1.Value), Calendar1.SelectedDate);

                if (varIsVerify == true)
                {
                    ajxmngr.Alert("Attendance has been Verified.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode1);
                    return;
                }

               
                bool varIsAllowanceApplicable = objWS_HR.Check_IsAllowanceApplicableFromPage(Convert.ToInt32(hdfEmployeeID1.Value), Calendar1.SelectedDate);
                if (varIsAllowanceApplicable == true)
                {
                    ajxmngr.Alert("Please delete from Allowance Applicable from page.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode1);
                    return;
                }

                if (SelectedDates.Contains(Calendar1.SelectedDate))
                    SelectedDates.Remove(Calendar1.SelectedDate);
                else
                    SelectedDates.Add(Calendar1.SelectedDate);
                ViewState["Dates"] = SelectedDates;
            }

            ViewState["FromCheckbox"] = false;




        }
        protected void Calendar1_DayRender(object sender, System.Web.UI.WebControls.DayRenderEventArgs e)
        {
            if (e.Day.Date > DateTime.Today)
            {
                e.Day.IsSelectable = false;
            }
            if (e.Day.IsOtherMonth)
            {
                e.Day.IsSelectable = false;
                e.Cell.Text = "";
            }

            DateTime endDate = DateTime.Today.AddDays(Convert.ToInt32(ViewState["DayAllow"]));
            if (e.Day.Date <= endDate)
            {
                e.Day.IsSelectable = false;
            }
        }


        protected void btnSave1_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation(false) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                    string varErrror = "";
                    List<DateTime> Dates = null;

                    List<DateTime> MissingDates = new List<DateTime>();
                    List<DateTime> Dates_Copy = null;
                    List<DateTime> Final_Dates = null;
                    int SaveDelete = 0;
                    objWS_HR = new WS_MetaCube.WS_HR();
                    DataSet Sql_MyDataSet = new DataSet();
                    try
                    {
                        // SelectedDates.Add(Calendar1.SelectedDate);


                        DateTime varStartDate = new DateTime(Convert.ToInt32(cmbYear.SelectedValue), Convert.ToInt32(cmbMonth.SelectedValue), 1);
                        DateTime varEndDate = new DateTime(Convert.ToInt32(cmbYear.SelectedValue), Convert.ToInt32(cmbMonth.SelectedValue), Convert.ToInt32(DateTime.DaysInMonth(varStartDate.Year, varStartDate.Month)));

                        Dates = (ViewState["Dates"] as List<DateTime>).Distinct().ToList();

                        if (varEndDate.Date > objLogin_Information.ServerDate.Date)
                            varEndDate = objLogin_Information.ServerDate.Date;

                        if (varEndDate.Date != objLogin_Information.NullDate.Date)
                        {
                            while (varStartDate <= varEndDate)
                            {
                                if (!Dates.Contains(varStartDate))
                                    MissingDates.Add(varStartDate);

                                //Increment date
                                varStartDate = varStartDate.AddDays(1);
                            }
                        }


                        //int DateCount =Dates.Count();
                        //if (DateCount == 1)
                        //{
                        //    DateTime date = Dates[0];
                        //    if(date== DateTime.MinValue)
                        //    {
                        //        Dates[0] = Convert.ToDateTime("1900-01-01 00:00:00.000");
                        //        ViewState["Dates"] = Dates;
                        //    }                                                    
                        //}

                        //if (ViewState["Dates_Copy"] != null)
                        //{
                        //    Dates_Copy = (ViewState["Dates_Copy"] as List<DateTime>).Distinct().ToList();
                        //    Final_Dates = (ViewState["Dates_Copy"] as List<DateTime>).Distinct().ToList();
                        //}
                        //else
                        //{
                        //    Dates_Copy = (ViewState["Dates"] as List<DateTime>).Distinct().ToList();
                        //}
                        if (Dates != null && Dates.Count > 0)
                        {
                            for (int i = 0; i < Dates.Count; i++)
                            {
                                if (BL_Common.Form_Common_Method.Check_AdjustmentEmployeeCode(hdfEmployeeID1.Value == "" ? 0 : Convert.ToInt32(hdfEmployeeID1.Value), Convert.ToDateTime(Dates[i]), 2))
                                {
                                    ajxmngr.Alert("Cannot be Save.Record already exists for provided Date and Employee in Absent Adjustment Form.");
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, Calendar1);
                                    return;
                                }

                                bool varIsAllowanceApplicable = objWS_HR.Check_IsAllowanceApplicableFromPage(Convert.ToInt32(hdfEmployeeID1.Value), Convert.ToDateTime(Dates[i]));
                                if (varIsAllowanceApplicable == true)
                                {
                                    ajxmngr.Alert("Please delete from Allowance Applicable from page for provided date(" + Convert.ToDateTime(Dates[i]).ToString("dd-MM-yyyy") +")");
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, Calendar1);
                                    return;
                                }

                            }
                        }

                        if (MissingDates != null && MissingDates.Count > 0)
                        {
                            for (int i = 0; i < MissingDates.Count; i++)
                            {
                                if (BL_Common.Form_Common_Method.Check_AdjustmentEmployeeCode(hdfEmployeeID1.Value == "" ? 0 : Convert.ToInt32(hdfEmployeeID1.Value), Convert.ToDateTime(MissingDates[i]), 2))
                                {
                                    ajxmngr.Alert("Cannot be Save.Record already exists for provided Date and Employee in Absent Adjustment Form.");
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, Calendar1);
                                    return;
                                }

                                bool varIsAllowanceApplicable = objWS_HR.Check_IsAllowanceApplicableFromPage(Convert.ToInt32(hdfEmployeeID1.Value), Convert.ToDateTime(MissingDates[i]));
                                if (varIsAllowanceApplicable == true)
                                {
                                    ajxmngr.Alert("Please delete from Allowance Applicable from page for provided date(" + Convert.ToDateTime(Dates[i]).ToString("dd-MM-yyyy") + ")");
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, Calendar1);
                                    return;
                                }

                            }
                        }

                        if (Dates != null && Dates.Count > 0)
                        {
                            DateTime dt = Dates[0];
                            if (dt.Date != DateTime.MinValue.Date)
                                varErrror = objWS_HR.Edit_Attendance_Insert_Monthly(Session, Convert.ToInt32(cmbMonth.SelectedValue == "" ? "0" : cmbMonth.SelectedValue), Convert.ToInt32(cmbYear.SelectedValue == "" ? "0" : cmbYear.SelectedValue), objLogin_Information.LoginUserID, Convert.ToInt32(hdfEmployeeID1.Value), Dates, chkAbsent.Checked, txtRemark.Text);
                            SaveDelete = 1;
                        }
                        if (varErrror == "" && MissingDates != null && MissingDates.Count > 0)
                        {
                            varErrror = objWS_HR.Edit_Attendance_Delete_Monthly(Session, Convert.ToInt32(cmbMonth.SelectedValue == "" ? "0" : cmbMonth.SelectedValue), Convert.ToInt32(cmbYear.SelectedValue == "" ? "0" : cmbYear.SelectedValue),
                                objLogin_Information.LoginUserID, Convert.ToInt32(hdfEmployeeID1.Value), MissingDates, chkAbsent.Checked, txtRemark.Text);
                            SaveDelete = 2;
                        }
                        //else
                        //{
                        //    for (int i = 0; i < Final_Dates.Count; i++)
                        //    {
                        //        if (Dates.Exists(x => x == Final_Dates[i]))
                        //        {
                        //            Dates_Copy.Remove(Final_Dates[i]);
                        //        }
                        //    }
                        //    if (Dates_Copy != null && Dates_Copy.Count != 0)
                        //    {
                        //        varErrror = objWS_HR.Edit_Attendance_Delete_Monthly(Session, Convert.ToInt32(cmbMonth.SelectedValue == "" ? "0" : cmbMonth.SelectedValue), Convert.ToInt32(cmbYear.SelectedValue == "" ? "0" : cmbYear.SelectedValue),
                        //            objLogin_Information.LoginUserID, Convert.ToInt32(hdfEmployeeID1.Value), Dates_Copy, chkAbsent.Checked, txtRemark.Text);
                        //        SaveDelete = 2;
                        //    }
                        //}
                        if (varErrror == "")
                        {
                            Set_Data_IN_Calendar();
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordInsertedSuccessfully]["Description"].ToString();

                            //if (SaveDelete == 1)
                            //{
                            //    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordInsertedSuccessfully]["Description"].ToString();
                            //}
                            //else if (SaveDelete == 2)
                            //{
                            //    lblMessage.Text = "Record Deleted successfully.";
                            //}
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
                        }
                        else
                        {
                            ajxmngr.Alert(varErrror);
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave1);
                        }


                    }
                    catch (Exception ex)
                    {
                        ajxmngr.Alert(ex.Message);
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave1);
                    }
                }
            }
        }
        protected void btnClear1_Click(object sender, EventArgs e)
        {
            hdfEmployeeID1.Value = "";
            txtEmployeeCode1.Text = "";
            txtEmployeeDescription1.Text = "";
            cmbMonth.SelectedValue = System.DateTime.Now.Month.ToString();
            cmbYear.SelectedValue = System.DateTime.Now.Year.ToString();
            ViewState["Dates"] = null;
            ViewState["Dates_Copy"] = null;
            ViewState["DayWiseDataSet"] = null;
            ViewState["AttendanceProcessed"] = false;
            ViewState["IsPaidLeave"] = false;
            Calendar1.SelectedDates.Clear();
            lblMessage.Text = "";
            Chk_SelectAll.Checked = false;
        }



        private void Set_Data_IN_Calendar()
        {
            objWS_HR = new WS_MetaCube.WS_HR();
            DataSet ds = new DataSet();

            if (Convert.ToInt32(hdfEmployeeID1.Value == "" ? "0" : hdfEmployeeID1.Value) != 0)
            {
                ds = objWS_HR.Search_Edit_Calendar(Convert.ToInt32(hdfEmployeeID1.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID1.Value),
                    Convert.ToInt32(cmbMonth.SelectedValue == "" ? "0" : cmbMonth.SelectedValue), Convert.ToInt32(cmbYear.SelectedValue == "" ? "0" : cmbYear.SelectedValue));

          
                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    ViewState["AttendanceProcessed"] = Convert.ToBoolean(ds.Tables[0].Rows[0]["AttendanceProcessed"]);
                    ViewState["IsPaidLeave"] = Convert.ToBoolean(ds.Tables[0].Rows[0]["IsPaidLeave"]);
                 
                    string Dates = ds.Tables[0].Rows[0]["Dates"].ToString();
                    if (Dates != null && Dates != "")
                    {
                        string[] values = Dates.Split(',');
                        ViewState["Dates"] = null;
                        ViewState["Dates_Copy"] = null;
                        Calendar1.SelectedDates.Clear();
                        for (int i = 0; i < values.Length; i++)
                        {
                            Calendar1.SelectedDate = Convert.ToDateTime(values[i].Trim());
                            SelectedDates.Add(Calendar1.SelectedDate);
                            ViewState["Dates"] = SelectedDates;
                            ViewState["Dates_Copy"] = SelectedDates;
                        }
                    }
                    else
                    {
                        ViewState["Dates"] = null;
                        ViewState["Dates_Copy"] = null;
                        Calendar1.SelectedDates.Clear();
                    }
                }
                else
                {
                    ViewState["AttendanceProcessed"] = false;
                    ViewState["IsPaidLeave"] = false;
                    ViewState["Dates"] = null;
                    ViewState["Dates_Copy"] = null;
                    Calendar1.SelectedDates.Clear();
                }
                Calendar1.VisibleDate = new DateTime(Convert.ToInt32(cmbYear.SelectedValue == "" ? "0" : cmbYear.SelectedValue), Convert.ToInt32(cmbMonth.SelectedValue == "" ? "0" : cmbMonth.SelectedValue), 1);


            }
            else
            {
                ajxmngr.Alert("Please Provide Employee Code.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode1);
            }
        }

        protected void cmbMonth_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {

            Set_Data_IN_Calendar();
            Chk_SelectAll.Checked = false;

        }

        protected void cmbYear_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            Set_Data_IN_Calendar();
            Chk_SelectAll.Checked = false;
        }


        public List<DateTime> GetDates(int year, int month)
        {
            var dates = new List<DateTime>();
            var today = DateTime.Now;
            for (var date = new DateTime(year, month, 1); date.Month == month; date = date.AddDays(1))
            {
                ViewState["FromCheckbox"] = true;

                if (date.DayOfWeek != DayOfWeek.Sunday && date.Date <= today.Date)
                {
                    ViewState["AddedDates"] = date;
                    dates.Add(date);
                    Calendar1_SelectionChanged(null, null);
                }

            }

            return dates;
        }



        protected void Chk_SelectAll_CheckedChanged(object sender, EventArgs e)
        {
            DateTime dtDefaultDate = new DateTime(Convert.ToInt32(cmbYear.SelectedValue == "" ? "0" : cmbYear.SelectedValue), Convert.ToInt32(cmbMonth.SelectedValue == "" ? "0" : cmbMonth.SelectedValue), 1);
            int month = dtDefaultDate.Month;
            int year = dtDefaultDate.Year;
            if ((Chk_SelectAll.Checked == true) && (txtEmployeeCode1.Text.ToString() == "" || txtEmployeeCode1.Text.ToString() == null))
            {
                ajxmngr.Alert("Please Provide Employee Code.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode1);
                Chk_SelectAll.Checked = false;

            }
            else if (Chk_SelectAll.Checked)
            {
                GetDates(year, month);
            }
            else
            {
                Calendar1.SelectedDates.Clear();
                ViewState["Dates"] = null;
            }


        }

        protected void Btn_AddAttendance_Click(object sender, EventArgs e)
        {
            string varErrror = "";
            objWS_HR = new WS_MetaCube.WS_HR();
            varErrror = objWS_HR.Save_Saturday_Attendance_Monthly();
            if(varErrror == "")
            {
                ajxmngr.Alert("Saturday Attendance Added Successfully");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
            }
            else
            {
                ajxmngr.Alert(varErrror);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
            }
        }
    }
}
