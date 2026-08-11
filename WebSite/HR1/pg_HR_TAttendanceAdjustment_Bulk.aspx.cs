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
    public partial class pg_HR_TAttendanceAdjustment_Bulk : System.Web.UI.Page
    {

        WS_MetaCube.WS_HR objWS_HR;
        const string pconst_grdBlankSpace = "&nbsp;";
        const string pconst_grdAttendanceAdjustment_Edit = "Edit";
        const string pconst_grdAttendanceAdjustment_Delete = "Delete";
        const string pconst_grdAttendanceAdjustment_AttendanceAdjustmentID = "AttendanceAdjustmentID";
        const string pconst_grdAttendanceAdjustment_EmployeeID = "EmployeeID#";
        const string pconst_grdAttendanceAdjustment_Code = "Code";
        const string pconst_grdAttendanceAdjustment_Employee = "Employee";
        const string pconst_grdAttendanceAdjustment_ForMonth = "ForMonth";
        const string pconst_grdAttendanceAdjustment_Date = "Date#";

        const string pconst_grdAttendanceAdjustment_TimeIn = "TimeIn";
        const string pconst_grdAttendanceAdjustment_TimeOut = "TimeOut";
        const string pconst_grdAttendanceAdjustment_TotalTime = "TotalTime";

        const string pconst_grdAttendanceAdjustment_HRs = "HRs";
        const string pconst_grdAttendanceAdjustment_HRs_Comp = "HRs";
        const string pconst_grdAttendanceAdjustment_Mins = "Mins";
        const string pconst_grdAttendanceAdjustment_Day = "Day";
        const string pconst_grdAttendanceAdjustment_Day_Comp = "Day#";
        const string pconst_grdAttendanceAdjustment_ForYear = "ForYear";
        const string pconst_grdAttendanceAdjustment_Remark = "Remark#";
        const string pconst_grdAttendanceAdjustment_IsProcessed = "IsProcessed";
        const string pconst_grdAttendanceAdjustment_CreatedBy = "CreatedBy";
        const string pconst_grdAttendanceAdjustment_CreationDate = "CreationDate";
        const string pconst_grdAttendanceAdjustment_ModifyByID = "ModifyBy";
        const string pconst_grdAttendanceAdjustment_ModificationDate = "ModificationDate";

        const int pconst_grdAttendanceAdjustment_ColIndex_Edit = 0;
        const int pconst_grdAttendanceAdjustment_ColIndex_Delete = 1;
        const int pconst_grdAttendanceAdjustment_ColIndex_AttendanceAdjustmentID = 2;
        const int pconst_grdAttendanceAdjustment_ColIndex_EmployeeID = 3;
        const int pconst_grdAttendanceAdjustment_ColIndex_Code = 4;
        const int pconst_grdAttendanceAdjustment_ColIndex_Employee = 5;
        const int pconst_grdAttendanceAdjustment_ColIndex_ForMonth = 6;
        const int pconst_grdAttendanceAdjustment_ColIndex_Date = 7;
        const int pconst_grdAttendanceAdjustment_ColIndex_TimeIn = 8;
        const int pconst_grdAttendanceAdjustment_ColIndex_TimeOut = 9;
        const int pconst_grdAttendanceAdjustment_ColIndex_TotalTime = 10;
        const int pconst_grdAttendanceAdjustment_ColIndex_Hrs = 11;
        const int pconst_grdAttendanceAdjustment_ColIndex_Mins = 12;
        const int pconst_grdAttendanceAdjustment_ColIndex_Day = 13;
        const int pconst_grdAttendanceAdjustment_ColIndex_ForYear = 14;
        const int pconst_grdAttendanceAdjustment_ColIndex_Remark = 15;
        const int pconst_grdAttendanceAdjustment_ColIndex_IsProcessed = 16;
        const int pconst_grdAttendanceAdjustment_ColIndex_CreatedBy = 17;
        const int pconst_grdAttendanceAdjustment_ColIndex_CreationDate = 18;
        const int pconst_grdAttendanceAdjustment_ColIndex_ModifyByID = 19;
        const int pconst_grdAttendanceAdjustment_ColIndex_ModificationDate = 20;


        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["pg_HR_TAttendanceAdjustment"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["pg_HR_TAttendanceAdjustment"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], false, false, pnlOperationButton, false);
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
                Set_Grid_Value_From_DataSet(true, "", 0);
                ViewState["Set_Edit_Delete_Column"] = true;
                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                BL_Common.Grid_Common_Function.Clear_Grid(grdAttendanceAdjustment);
                (ViewState["HR_Attendance_Adjus"] as DataSet).Tables[0].Rows.Clear();
                grdAttendanceAdjustment.DataSource = ViewState["HR_Attendance_Adjus"] as DataSet;
                ViewState["cmbReceivingMode_Old"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                grdAttendanceAdjustment.DataBind();
                hdfSoftwareSubComponentID.Value = "";
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TAttendanceAdjustment)] = null;
                BL_Common.Grid_Common_Function.Clear_Grid(grdAttendanceAdjustment);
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
                    SQL_MyScreenInitialInformation_DataSet = objWS_HR.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.HR_TAttendanceAdjustment, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["pg_HR_TAttendanceAdjustment"] = SQL_MyScreenInitialInformation_DataSet;
                    //ViewState["Dates"] = "";
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["ConfirmationPostBack_cmbAttendanceType"] = false;
                    dtpDate.SelectedDate = System.DateTime.Now;
                    Set_Operation_Button();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdAttendanceAdjustment);
                    ViewState["HR_Attendance_Adjus"] = SQL_MyDataSet_Detail_Information.Copy();
                    grdAttendanceAdjustment.DataSource = SQL_MyDataSet_Detail_Information;
                    grdAttendanceAdjustment.DataBind();
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbShift, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MShift, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 0);
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    cmbAttendanceType.SelectedValue = "1";
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbMonth, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_Last12Month_Including_Current, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbYear, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_CurrentYear, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                    cmbMonth.SelectedValue = System.DateTime.Now.Month.ToString();
                    cmbYear.SelectedValue = System.DateTime.Now.Year.ToString();
                    cmbAttendanceType_SelectedIndexChanged(null, null);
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
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnitCode.ID, "", 0, "");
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

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(bool varFromPageLoad, string varEmployeeCode_Split, int varSituationID)

        {

            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            DataSet ds = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            objWS_HR = new WS_MetaCube.WS_HR();

            try
            {
                if (varFromPageLoad == true)
                {
                    ds = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdAttendanceAdjustment);
                    Session["HR_TOTForm_Bulk_Detail"] = ds.Copy();
                    Session["HR_TOTForm_Bulk_Original"] = ds.Copy();
                }

                else
                {
                    objWS_HR = new WS_MetaCube.WS_HR();
                    WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                    SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                    DataSet Sql_MyDataSet = new DataSet();
                    ds = objWS_HR.Search_Attendance_Adjus_Bulk(Convert.ToInt32(cmbAttendanceType.SelectedValue == "" ? "0" : cmbAttendanceType.SelectedValue),
                        Convert.ToInt32(cmbShift.SelectedValue == "" ? "0" : cmbShift.SelectedValue), Convert.ToDateTime(dtpDate.SelectedDate == null ? objLogin_Information.NullDate : dtpDate.SelectedDate));
                    ViewState["HR_Attendance_Adjus"] = ds;
                    ViewState["HR_Attendance_Adjus"] = ds.Copy();
                    if (ds.Tables[0].Rows.Count == 0)
                    {
                        ajxmngr.Alert("No Record Found !!!");
                        grdAttendanceAdjustment.DataSource = (DataSet)ViewState["HR_Attendance_Adjus"];
                        grdAttendanceAdjustment.VirtualItemCount = (ViewState["HR_Attendance_Adjus"] as DataSet).Tables[0].Rows.Count;
                        grdAttendanceAdjustment.DataBind();
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
                    }
                }
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
            }
            finally
            {
                ds = null;
            }
            return returnVal;
        }
        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet(bool varFromPageLoad, string varEmployeeCode, int varSituationID)
        {
            try
            {
                if (Search_Detail_Information(varFromPageLoad, varEmployeeCode, varSituationID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdAttendanceAdjustment.DataSource = (DataSet)ViewState["HR_Attendance_Adjus"];
                    grdAttendanceAdjustment.VirtualItemCount = (ViewState["HR_Attendance_Adjus"] as DataSet).Tables[0].Rows.Count;
                    grdAttendanceAdjustment.DataBind();
                    ViewState["Set_Edit_Delete_Column"] = true;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDate);
                throw ex;
            }
        }

        #endregion
        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(bool varbtn)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdAttendanceAdjustment, false) == false)
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }

            try
            {
                if (varbtn)
                {


                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((ViewState["HR_Attendance_Adjus"] as DataSet).Tables[0], "Select") == false)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAttendanceAdjustment);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                    }
                    int varHrs;
                    int varMinutes;

                    if (Convert.ToInt32(cmbAttendanceType.SelectedValue == "" ? "0" : cmbAttendanceType.SelectedValue) == 1)
                    {
                        for (int i = 0; i < (ViewState["HR_Attendance_Adjus"] as DataSet).Tables[0].Rows.Count; i++)
                        {
                            varHrs = Convert.ToInt32((ViewState["HR_Attendance_Adjus"] as DataSet).Tables[0].Rows[i]["HRs"].ToString() == "" ? "0" : (ViewState["HR_Attendance_Adjus"] as DataSet).Tables[0].Rows[i]["HRs"]);
                            varMinutes = Convert.ToInt32((ViewState["HR_Attendance_Adjus"] as DataSet).Tables[0].Rows[i]["Mins"].ToString() == "" ? "0" : (ViewState["HR_Attendance_Adjus"] as DataSet).Tables[0].Rows[i]["Mins"]);
                            if (varHrs == 0 && varMinutes == 0)
                            {
                                ajxmngr.Alert("Please Provide Hrs or Minutes.");
                                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAttendanceAdjustment);
                                if (varHrs == 0)
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAttendanceAdjustment, i, pconst_grdAttendanceAdjustment_HRs, true);
                                }
                                else
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAttendanceAdjustment, i, pconst_grdAttendanceAdjustment_Mins, true);
                                }
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                    }
                    DateTime varDate;
                    string[] varForMonth;
                    int varMounthNo = 0;
                    for (int i = 0; i < (ViewState["HR_Attendance_Adjus"] as DataSet).Tables[0].Rows.Count; i++)
                    {
                        varDate = Convert.ToDateTime((ViewState["HR_Attendance_Adjus"] as DataSet).Tables[0].Rows[i]["Date"].ToString() == "" ? null : (ViewState["HR_Attendance_Adjus"] as DataSet).Tables[0].Rows[i]["Date"]);
                        varForMonth = Convert.ToString((ViewState["HR_Attendance_Adjus"] as DataSet).Tables[0].Rows[i]["ForMonth"].ToString() == "" ? "" : (ViewState["HR_Attendance_Adjus"] as DataSet).Tables[0].Rows[i]["ForMonth"]).Split('-');

                        if (varForMonth[0].Trim() == "Jan")
                        {
                            varMounthNo = 1;
                        }
                        else if (varForMonth[0].Trim() == "Feb")
                        {
                            varMounthNo = 2;
                        }
                        else if (varForMonth[0].Trim() == "Mar")
                        {
                            varMounthNo = 3;
                        }
                        else if (varForMonth[0].Trim() == "Apr")
                        {
                            varMounthNo = 4;
                        }
                        else if (varForMonth[0].Trim() == "May")
                        {
                            varMounthNo = 5;
                        }
                        else if (varForMonth[0].Trim() == "Jun")
                        {
                            varMounthNo = 6;
                        }
                        else if (varForMonth[0].Trim() == "Jul")
                        {
                            varMounthNo = 7;
                        }
                        else if (varForMonth[0].Trim() == "Aug")
                        {
                            varMounthNo = 8;
                        }
                        else if (varForMonth[0].Trim() == "Sep")
                        {
                            varMounthNo = 9;
                        }
                        else if (varForMonth[0].Trim() == "Oct")
                        {
                            varMounthNo = 10;
                        }
                        else if (varForMonth[0].Trim() == "Nov")
                        {
                            varMounthNo = 11;
                        }
                        else if (varForMonth[0].Trim() == "Dec")
                        {
                            varMounthNo = 12;
                        }
                        DateTime first = new DateTime(Convert.ToInt32(varForMonth[1]), varMounthNo, 1);
                        DateTime last = first.AddMonths(1).AddSeconds(-1);


                        if (!(varDate >= first && varDate < last))
                        {
                            ajxmngr.Alert("Select Date Should be " + first.ToString("dd-MM-yyyy") + " and " + last.ToString("dd-MM-yyyy"));
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAttendanceAdjustment, i, pconst_grdAttendanceAdjustment_Date, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }
                else
                {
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
            DataSet My_DataSet_CustomerInvoice = (ViewState["HR_Attendance_Adjus"] as DataSet);
            if (Page.IsValid)
            {
                if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful) && (ViewState["HR_Attendance_Adjus"] != null))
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
                            varID = objWS_HR.Save_AttendanceAdjustment_Bulk_Insert(Session, objLogin_Information.LoginUserID, (ViewState["HR_Attendance_Adjus"] as DataSet));
                            if (varID == 0)
                            {
                                My_DataSet_CustomerInvoice = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdAttendanceAdjustment);
                                ViewState["HR_Attendance_Adjus"] = My_DataSet_CustomerInvoice.Copy();
                                ViewState["HR_Attendance_Adjus_Original"] = My_DataSet_CustomerInvoice.Copy();
                                Set_Grid_Value_From_DataSet(true, "", 0);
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

            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployee.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployee.ID, out My_DataRow, 0);
            if (cmbAttendanceType.SelectedValue == "1")
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtEmployee.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployee.ID, out My_DataRow,
               (byte)BL_Common.Common.Enum_SituationID.Six, 0, 0, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID
               );
            }
            else
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtEmployee.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployee.ID, out My_DataRow,
                  (byte)BL_Common.Common.Enum_SituationID.Seven, 0, 0, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID
                  );
            }
            hdfEmployeeID.Value = My_DataRow["ID"].ToString();
            txtEmployee.Text = My_DataRow["Code"].ToString();
            txtEmployeeDescription.Text = My_DataRow["Description"].ToString();
            hdfIsNightShift.Value = My_DataRow["IsNightShift"].ToString();
            if (hdfEmployeeID.Value != "0" && hdfEmployeeID.Value != "")
            {
                //btnGetDetails_Click(null, null);
            }
            else
            {
                (ViewState["HR_Attendance_Adjus"] as DataSet).Tables[0].Rows.Clear();
                grdAttendanceAdjustment.DataSource = ViewState["HR_Attendance_Adjus"] as DataSet;
                grdAttendanceAdjustment.DataBind();
            }
            ViewState["ImageButtonClicked"] = false;
        }

        protected void dsInoutID_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsInoutID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_HR_TimeInout, BL_Common.Common.Enum_SoftwareSubComponent.HR_TAttendanceAdjustment, 1, true);
        }

        protected void grdAttendanceAdjustment_ItemCreated(object sender, GridItemEventArgs e)
        {

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdAttendanceAdjustment_Row"] = e;

                ((e.Item as GridEditableItem)[pconst_grdAttendanceAdjustment_Code].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdAttendanceAdjustment_Code].Controls[0] as TextBox).TextChanged += new EventHandler(txtEmployeeCode_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdAttendanceAdjustment.Columns[pconst_grdAttendanceAdjustment_ColIndex_Code].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, ((e.Item as GridEditableItem)[pconst_grdAttendanceAdjustment_Code].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAttendanceAdjustment_Code.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAttendanceAdjustment.ID);

                //((e.Item as GridEditableItem)[pconst_grdAttendanceAdjustment_ForMonth].Controls[0] as RadComboBox).AutoPostBack = true;
                //((e.Item as GridEditableItem)[pconst_grdAttendanceAdjustment_ForMonth].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbForMonth_SelectedIndexChanged);
            }
        }

        protected void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["HR_Attendance_Adjus"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        if (e.Item.OwnerGridID == grdAttendanceAdjustment.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                        }
                    }
                    else
                    {
                        if (e.Item.OwnerGridID == grdAttendanceAdjustment.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex];
                        }
                    }
                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);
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
                                if (e.Item.OwnerGridID == grdAttendanceAdjustment.ID)
                                {
                                    DataSet_Row[pconst_grdAttendanceAdjustment_Delete] = false;


                                    if (BL_Common.Form_Common_Method.Check_AdjustmentEmployeeCode(Convert.ToInt32(DataSet_Row.ItemArray[pconst_grdAttendanceAdjustment_ColIndex_EmployeeID]), Convert.ToDateTime(DataSet_Row.ItemArray[pconst_grdAttendanceAdjustment_ColIndex_Date]), 0))
                                    {
                                        e.Canceled = true;
                                        ajxmngr.Alert("Record Already Exist For Selected Employee & Date, kindly Search The Record");
                                        ViewState["HR_Attendance_Adjus"] = SQL_MyDataSet_Detail_Information;
                                        return;
                                    }
                                    else
                                    {
                                        SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);
                                    }

                                }

                                ViewState["HR_Attendance_Adjus"] = SQL_MyDataSet_Detail_Information;
                            }
                            else
                            {
                                if (e.Item.OwnerGridID == grdAttendanceAdjustment.ID)
                                {
                                    DataSet_Row[pconst_grdAttendanceAdjustment_Edit] = true;
                                }
                                ViewState["HR_Attendance_Adjus"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdAttendanceAdjustment.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["HR_Attendance_Adjus"];
                    if (e.Item.OwnerGridID == grdAttendanceAdjustment.ID)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdAttendanceAdjustment_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdAttendanceAdjustment_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdAttendanceAdjustment_Delete].ToString()));
                        ViewState["HR_Attendance_Adjus"] = SQL_MyDataSet_Detail_Information;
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
                if (varColumnUniqueName == pconst_grdAttendanceAdjustment_EmployeeID)
                {
                    ajxmngr.Alert("Please Provide Employee.");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAttendanceAdjustment, varItemIndex, pconst_grdAttendanceAdjustment_EmployeeID, false);
                }

                if (varColumnUniqueName == pconst_grdAttendanceAdjustment_Date)
                {
                    ajxmngr.Alert("Please Select Date.");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAttendanceAdjustment, varItemIndex, pconst_grdAttendanceAdjustment_Date, false);
                }
                if (varColumnUniqueName == pconst_grdAttendanceAdjustment_HRs_Comp)
                {
                    ajxmngr.Alert("Please Provide HRs.");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAttendanceAdjustment, varItemIndex, pconst_grdAttendanceAdjustment_HRs_Comp, false);
                }
                if (varColumnUniqueName == pconst_grdAttendanceAdjustment_Day_Comp)
                {
                    ajxmngr.Alert("Please Provide Day.");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAttendanceAdjustment, varItemIndex, pconst_grdAttendanceAdjustment_Day_Comp, false);
                }
                if (varColumnUniqueName == pconst_grdAttendanceAdjustment_Remark)
                {
                    ajxmngr.Alert("Please Provide Remark.");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAttendanceAdjustment, varItemIndex, pconst_grdAttendanceAdjustment_Remark, false);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(" Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);

            }
        }
        protected void grdAttendanceAdjustment_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdAttendanceAdjustment.DataSource = (ViewState["HR_Attendance_Adjus"] as DataSet);
            }
        }
        protected void grdAttendanceAdjustment_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdAttendanceAdjustment, e, BL_Common.Common.Enum_SoftwareComponent.HR);
            BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdAttendanceAdjustment);
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                (item[pconst_grdAttendanceAdjustment_Employee].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdAttendanceAdjustment_Employee].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdAttendanceAdjustment_IsProcessed].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdAttendanceAdjustment_IsProcessed].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                if (Convert.ToByte(cmbAttendanceType.SelectedValue) == 1)
                {
                    (item[pconst_grdAttendanceAdjustment_HRs_Comp].Controls[0] as RadNumericTextBox).MinValue = -24;
                    (item[pconst_grdAttendanceAdjustment_HRs_Comp].Controls[0] as RadNumericTextBox).MaxValue = 24;

                    (item[pconst_grdAttendanceAdjustment_Mins].Controls[0] as RadNumericTextBox).MinValue = -60;
                    (item[pconst_grdAttendanceAdjustment_Mins].Controls[0] as RadNumericTextBox).MaxValue = 60;
                }
                else if (Convert.ToByte(cmbAttendanceType.SelectedValue) == 2)
                {
                    (item[pconst_grdAttendanceAdjustment_Day_Comp].Controls[0] as RadNumericTextBox).MinValue = -5;
                    (item[pconst_grdAttendanceAdjustment_Day_Comp].Controls[0] as RadNumericTextBox).MaxValue = 5;
                }


                if ((item[pconst_grdAttendanceAdjustment_AttendanceAdjustmentID].Controls[0] as RadNumericTextBox).Text != null && (item[pconst_grdAttendanceAdjustment_AttendanceAdjustmentID].Controls[0] as RadNumericTextBox).Text != "0" && (item[pconst_grdAttendanceAdjustment_AttendanceAdjustmentID].Controls[0] as RadNumericTextBox).Text != "")
                {
                    ((e.Item as GridEditableItem)[pconst_grdAttendanceAdjustment_ForMonth].Controls[0] as TextBox).Enabled = false;
                    ((e.Item as GridEditableItem)[pconst_grdAttendanceAdjustment_Code].Controls[0] as TextBox).Enabled = false;
                    ((e.Item as GridEditableItem)[pconst_grdAttendanceAdjustment_Date].Controls[0] as RadDatePicker).Enabled = false;
                }




                (item[pconst_grdAttendanceAdjustment_Date].Controls[0] as RadDatePicker).DateInput.DateFormat = "dd-MM-yyyy";
                (item[pconst_grdAttendanceAdjustment_Date].Controls[0] as RadDatePicker).DateInput.DisplayDateFormat = "dd-MM-yyyy";

                if ((item[pconst_grdAttendanceAdjustment_Date].Controls[0] as RadDatePicker).SelectedDate == null)
                {
                    (item[pconst_grdAttendanceAdjustment_Date].Controls[0] as RadDatePicker).SelectedDate = System.DateTime.Now.Date;
                }
                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdAttendanceAdjustment, e, BL_Common.Common.Enum_SoftwareComponent.HR, (item[pconst_grdAttendanceAdjustment_Code].Controls[0] as TextBox), (item[pconst_grdAttendanceAdjustment_Remark].Controls[0] as TextBox));
            }
        }
        protected void grdAttendanceAdjustment_ItemCommand(object source, GridCommandEventArgs e)
        {
            if ((e.CommandName == RadGrid.EditCommandName) || (e.CommandName == RadGrid.DeleteCommandName))
            {
                if ((grdAttendanceAdjustment.Items[e.Item.ItemIndex][pconst_grdAttendanceAdjustment_AttendanceAdjustmentID].Text != BL_Common.Common.Const_Zero_Value_In_String_DataType) && (grdAttendanceAdjustment.Items[e.Item.ItemIndex][pconst_grdAttendanceAdjustment_AttendanceAdjustmentID].Text != pconst_grdBlankSpace)
                     && (Convert.ToBoolean(grdAttendanceAdjustment.Items[e.Item.ItemIndex][pconst_grdAttendanceAdjustment_IsProcessed].Text) == true)
                     && ((e.CommandName == RadGrid.EditCommandName) || (e.CommandName == RadGrid.DeleteCommandName)))
                {
                    e.Canceled = true;
                    ajxmngr.Alert("Edit/Delete Not Allowed.");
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
                        grdAttendanceAdjustment.Rebind();
                    }
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["HR_Attendance_Adjus"];

                }
                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if ((grdAttendanceAdjustment.EditItems.Count != 0) || (grdAttendanceAdjustment.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        grdAttendanceAdjustment.Rebind();
                    }
                }
            }
        }

        protected void grdAttendanceAdjustment_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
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
                            if (Convert.ToBoolean(ViewState["ConfirmationPostBack_cmbAttendanceType"]) == true)
                            {
                                BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbAttendanceType.ID, false);
                                if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                                {
                                    (ViewState["HR_Attendance_Adjus"] as DataSet).Tables[0].Rows.Clear();
                                    BL_Common.Grid_Common_Function.Clear_Grid(grdAttendanceAdjustment);
                                    grdAttendanceAdjustment.Rebind();
                                    GridColumnChange();
                                }
                                else
                                {
                                    cmbAttendanceType.SelectedValue = ViewState["cmbReceivingMode_Old"].ToString();
                                }
                                ViewState["ConfirmationPostBack_cmbAttendanceType"] = false;
                            }
                            if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Customer"]) == true)
                            {
                                if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                                {
                                    (ViewState["HR_Attendance_Adjus"] as DataSet).Tables[0].Rows.Clear();
                                    grdAttendanceAdjustment.Rebind();
                                    txtEmployee_TextChanged(sender, e);
                                }
                                else
                                {
                                    txtEmployee.Text = ViewState["Code"].ToString();

                                }
                                ViewState["ConfirmationPostBack_Customer"] = false;
                                BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtEmployee.ID.ToString(), false);
                                BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdAttendanceAdjustment.ID.ToString(), false);
                            }
                        }
                        break;
                    case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                        {
                            BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TAttendanceAdjustment);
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
                                                    //btnGetDetails_Click(null, null);
                                                }
                                                else
                                                {
                                                    (ViewState["HR_Attendance_Adjus"] as DataSet).Tables[0].Rows.Clear();
                                                    grdAttendanceAdjustment.DataSource = ViewState["HR_Attendance_Adjus"] as DataSet;
                                                    grdAttendanceAdjustment.DataBind();
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
                                                }
                                            }
                                            if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent_Grid[2] == grdAttendanceAdjustment.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAttendanceAdjustment_Row"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdAttendanceAdjustment_Code)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAttendanceAdjustment_EmployeeID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAttendanceAdjustment_Code].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAttendanceAdjustment_Employee].Controls[0] as TextBox);

                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);
                                                        Session["grdAttendanceAdjustment_Row"] = null;

                                                        hdfSearchComponent.Value = "";
                                                        if (((e1.Item as GridEditableItem)[pconst_grdAttendanceAdjustment_EmployeeID].Controls[0] as RadNumericTextBox).Text != "")
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAttendanceAdjustment_HRs_Comp].Controls[0] as RadNumericTextBox));
                                                        }
                                                        else
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAttendanceAdjustment_Code].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAttendanceAdjustment_Employee].Controls[0] as TextBox));
                                                            }
                                                        }
                                                    }
                                                    Session["grdAttendanceAdjustment_Row"] = null;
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
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (hdfOrganizationUnitID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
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
        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAttendanceAdjustment_Row"];
            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });

                ViewState["ImageButtonClicked"] = true;
                e1 = (GridItemEventArgs)Session["grdAttendanceAdjustment_Row"];
            }
        }

        protected void cmbAttendanceType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (grdAttendanceAdjustment.Items.Count > 0)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_cmbAttendanceType"] = true;
                return;
            }
            Set_Grid_Value_From_DataSet(true, "", 0);
            GridColumnChange();
            lblMessage.Text = "";
            ViewState["ConfirmationPostBack_cmbAttendanceType"] = true;
        }

        protected void dsForYearID_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsForYearID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_HR_TAttendanceAdjustment_Year, BL_Common.Common.Enum_SoftwareSubComponent.HR_TAttendanceAdjustment, 1, true);
        }

        //protected void txtEmployeeCode_TextChanged(object sender, EventArgs e)
        //{
        //    GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
        //    DataRow My_DataRow = null; DataSet My_DataSet = new DataSet();

        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning,
        //        (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, (sender as TextBox).Text.ToString(), false,
        //        Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAttendanceAdjustment_Code.ToString()), out My_DataRow);

        //    (varGridEditableItem[pconst_grdAttendanceAdjustment_EmployeeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
        //    (varGridEditableItem[pconst_grdAttendanceAdjustment_Code].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
        //    (varGridEditableItem[pconst_grdAttendanceAdjustment_Employee].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

        //    hdfSearchComponent.Value = "";
        //    ViewState["ImageButtonClicked"] = false;
        //    if ((varGridEditableItem[pconst_grdAttendanceAdjustment_EmployeeID].Controls[0] as RadNumericTextBox).Text != "")
        //    {
        //        if (cmbAttendanceType.SelectedValue == "1")
        //        {
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAttendanceAdjustment_HRs_Comp].Controls[0] as RadNumericTextBox));
        //        }
        //        else
        //        {
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAttendanceAdjustment_HRs].Controls[0] as RadNumericTextBox));
        //        }
        //    }
        //    else
        //    {
        //        if (objLogin_Information.MultiLanguageSupported == true)
        //        {
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAttendanceAdjustment_Code].Controls[0] as TextBox));
        //        }
        //        else
        //        {
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAttendanceAdjustment_Employee].Controls[0] as TextBox));
        //        }
        //    }
        //}

        protected void txtEmployeeCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

            DataRow My_DataRow;
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAttendanceAdjustment_Code.ToString()), out My_DataRow,
            //     (byte)BL_Common.Common.Enum_SituationID.One, 0, 0, 0
            //   );
            if (cmbAttendanceType.SelectedValue == "1")
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAttendanceAdjustment_Code.ToString()), out My_DataRow,
                 (byte)BL_Common.Common.Enum_SituationID.Six, 0, 0, objLogin_Information.LoginOrganizationUnitID
               );
            }
            else
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAttendanceAdjustment_Code.ToString()), out My_DataRow,
                     (byte)BL_Common.Common.Enum_SituationID.Seven, 0, 0, objLogin_Information.LoginOrganizationUnitID
                   );
            }

            (varGridEditableItem[pconst_grdAttendanceAdjustment_EmployeeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdAttendanceAdjustment_Code].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdAttendanceAdjustment_Employee].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;

            if ((varGridEditableItem[pconst_grdAttendanceAdjustment_EmployeeID].Controls[0] as RadNumericTextBox).Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAttendanceAdjustment_Code].Controls[0] as TextBox));
            }
            else
            {
                if (cmbAttendanceType.SelectedValue == "1")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAttendanceAdjustment_HRs_Comp].Controls[0] as RadNumericTextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAttendanceAdjustment_Day_Comp].Controls[0] as RadNumericTextBox));
                }
            }
        }


        private void GridColumnChange()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (Convert.ToByte(cmbAttendanceType.SelectedValue) == 1)
            {
                grdAttendanceAdjustment.MasterTableView.GetColumn(pconst_grdAttendanceAdjustment_HRs_Comp).Visible = true;
                grdAttendanceAdjustment.MasterTableView.GetColumn(pconst_grdAttendanceAdjustment_Mins).Visible = true;
                grdAttendanceAdjustment.MasterTableView.GetColumn(pconst_grdAttendanceAdjustment_Day).Visible = false;
                //grdAttendanceAdjustment.Columns[pconst_grdAttendanceAdjustment_ColIndex_Hrs].UniqueName = pconst_grdAttendanceAdjustment_HRs_Comp;
                //grdAttendanceAdjustment.Columns[pconst_grdAttendanceAdjustment_ColIndex_Day].UniqueName = pconst_grdAttendanceAdjustment_Day;
            }
            else
            {
                grdAttendanceAdjustment.MasterTableView.GetColumn(pconst_grdAttendanceAdjustment_HRs_Comp).Visible = false;
                grdAttendanceAdjustment.MasterTableView.GetColumn(pconst_grdAttendanceAdjustment_Mins).Visible = false;
                grdAttendanceAdjustment.MasterTableView.GetColumn(pconst_grdAttendanceAdjustment_Day).Visible = true;
            }
            //else if (Convert.ToByte(cmbAttendanceType.SelectedValue) == 2)
            //{
            //    grdAttendanceAdjustment.Columns[pconst_grdAttendanceAdjustment_ColIndex_Hrs].UniqueName = pconst_grdAttendanceAdjustment_HRs;
            //    grdAttendanceAdjustment.Columns[pconst_grdAttendanceAdjustment_ColIndex_Day].UniqueName = pconst_grdAttendanceAdjustment_Day_Comp;
            //}

            //if (Convert.ToByte(cmbAttendanceType.SelectedValue) == 1)
            //{
            //    grdAttendanceAdjustment.MasterTableView.GetColumn(pconst_grdAttendanceAdjustment_HRs_Comp).Visible = true;
            //    (grdAttendanceAdjustment.MasterTableView.GetColumn(pconst_grdAttendanceAdjustment_HRs_Comp) as GridBoundColumn).ReadOnly = false;

            //    grdAttendanceAdjustment.MasterTableView.GetColumn(pconst_grdAttendanceAdjustment_Mins).Visible = true;
            //    (grdAttendanceAdjustment.MasterTableView.GetColumn(pconst_grdAttendanceAdjustment_Mins) as GridBoundColumn).ReadOnly = false;

            //    grdAttendanceAdjustment.MasterTableView.GetColumn(pconst_grdAttendanceAdjustment_Day).Visible = false;
            //    (grdAttendanceAdjustment.MasterTableView.GetColumn(pconst_grdAttendanceAdjustment_Day) as GridBoundColumn).ReadOnly = true;
            //}
            //else if (Convert.ToByte(cmbAttendanceType.SelectedValue) == 2)
            //{ 
            //    grdAttendanceAdjustment.MasterTableView.GetColumn(pconst_grdAttendanceAdjustment_Day_Comp).Visible = true;
            //    (grdAttendanceAdjustment.MasterTableView.GetColumn(pconst_grdAttendanceAdjustment_Day_Comp) as GridBoundColumn).ReadOnly = false;

            //    grdAttendanceAdjustment.MasterTableView.GetColumn(pconst_grdAttendanceAdjustment_HRs).Visible = false;
            //    (grdAttendanceAdjustment.MasterTableView.GetColumn(pconst_grdAttendanceAdjustment_HRs) as GridBoundColumn).ReadOnly = true;

            //    grdAttendanceAdjustment.MasterTableView.GetColumn(pconst_grdAttendanceAdjustment_Mins).Visible = false;
            //    (grdAttendanceAdjustment.MasterTableView.GetColumn(pconst_grdAttendanceAdjustment_Mins) as GridBoundColumn).ReadOnly = true;
            //}
            grdAttendanceAdjustment.Rebind();
        }
        protected void btnSearchComponent_Click1(object sender, EventArgs e)
        {
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAttendanceAdjustment_Row"];
            ViewState["ImageButtonClicked"] = true;

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee))
                {
                    txtEmployeeCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAttendanceAdjustment_Code].Controls[0] as TextBox), e);
                }
            }
        }
        protected void imgbtnOrganizationUnitCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
        }

        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, 0, objLogin_Information.LoginUserID, txtOrganizationUnitCode.Text.Trim());
            hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            txtOrganizationUnit.Text = My_DataRow["Description"].ToString();

            ViewState["ImageButtonClicked"] = false;
            if (hdfOrganizationUnitID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        protected void cmbForMonth_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridEditableItem item = (sender as RadComboBox).NamingContainer as GridEditableItem;
            (item[pconst_grdAttendanceAdjustment_Date].Controls[0] as RadDatePicker).SelectedDate = null;
        }
        protected void lnkAllowanceAdjustment_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_BulkAllowanceAdjustment_window('');", true);
        }
        protected void grdAttendanceAdjustment_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
            Update_Into_Detail_DataSet();
        }
        protected void grdAttendanceAdjustment_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                if (ViewState["HR_Attendance_Adjus"] != null)
                {
                    foreach (DataRow row in (ViewState["HR_Attendance_Adjus"] as DataSet).Tables[0].Rows)
                    {
                        row["Select"] = true;
                    }
                }
                foreach (GridDataItem dataItem in grdAttendanceAdjustment.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                    dataItem.Selected = true;
                }
            }
            else
            {
                if (ViewState["HR_Attendance_Adjus"] != null)
                {
                    foreach (DataRow row in (ViewState["HR_Attendance_Adjus"] as DataSet).Tables[0].Rows)
                    {
                        row["Select"] = false;
                    }
                }

                foreach (GridDataItem dataItem in grdAttendanceAdjustment.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                    dataItem.Selected = false;
                }
            }
            Update_Into_Detail_DataSet();
        }



        #region Update_Into_Detail_DataSet //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            try
            {
                SQL_MyDataSet_Detail_Information = (ViewState["HR_Attendance_Adjus"] as DataSet);
                for (int i = 0; i < grdAttendanceAdjustment.Items.Count; i++)
                {
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdAttendanceAdjustment.PageSize * grdAttendanceAdjustment.CurrentPageIndex) + i]["Select"] = (grdAttendanceAdjustment.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked;
                }
                ViewState["HR_Attendance_Adjus"] = SQL_MyDataSet_Detail_Information;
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

        #endregion
        //if (dtpDate.SelectedDate == null)
        //{
        //    ajxmngr.Alert("Please Select Date.");
        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDate);
        //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
        //}
        //if (cmbShift.SelectedValue == "0")
        //{
        //    ajxmngr.Alert("Please Select Shift.");
        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbShift);
        //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
        //    }
        protected void btnGetDetails_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (cmbShift.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ajxmngr.Alert("Please Select Shift.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbShift);
                return;
            }

            if (dtpDate.SelectedDate == null)
            {
                ajxmngr.Alert("Please select Date.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDate);
                return;
            }
            Set_Grid_Value_From_DataSet(false, "", 0);
        }

        protected void grdAttendanceAdjustment_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            Update_Into_Detail_DataSet();
            grdAttendanceAdjustment.Rebind();
            ViewState["Set_Edit_Delete_Column"] = true;
        }
    }
}
