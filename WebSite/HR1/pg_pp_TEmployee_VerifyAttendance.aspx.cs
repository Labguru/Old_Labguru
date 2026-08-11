using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Telerik.Web.UI;
using System.Collections;
using CrystalDecisions.CrystalReports.Engine;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.html.simpleparser;
using iTextSharp.text.pdf;

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_TEmployee_VerifyAttendance : System.Web.UI.Page
    {
        #region Varibles_Declaration

        //*** Changes required if module is different
        const byte pconstDataSet_Table_PP_MEmployeeAttendance = 0;
        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;


        const string pconst_grdEmployeeAttendance_Select = "Select";
        const string pconst_grdEmployeeAttendance_Edit = "Edit";
        const string pconst_grdEmployeeAttendance_Delete = "Delete";
        const string pconst_grdEmployeeAttendance_EmployeeAttendanceID = "EmployeeAttendanceID#";
        const string pconst_grdEmployeeAttendance_Days = "Days";
        const string pconst_grdEmployeeAttendance_Date = "Date";
        const string pconst_grdEmployeeAttendance_EmployeeID = "EmployeeID";
        const string pconst_grdEmployeeAttendance_EmployeeCode = "EmployeeCode";
        const string pconst_grdEmployeeAttendance_Employee = "Employee";
        const string pconst_grdEmployeeAttendance_TimeIn = "TimeIn";
        const string pconst_grdEmployeeAttendance_TimeOut = "TimeOut";
        const string pconst_grdEmployeeAttendance_Absent = "Absent";
        const string pconst_grdEmployeeAttendance_TotalTime = "TotalTime";
        const string pconst_grdEmployeeAttendance_FirstJobIn = "FirstJobIn";
        const string pconst_grdEmployeeAttendance_LastJobOut = "LastJobOut";
        const string pconst_grdEmployeeAttendance_Createdby = "Createdby";
        const string pconst_grdEmployeeAttendance_CreationDate = "CreationDate";
        const string pconst_grdEmployeeAttendance_ModifyBy = "ModifyBy";
        const string pconst_grdEmployeeAttendance_ModificationDate = "ModificationDate";

        //*** Changes required grid column index constants
        const int pconst_grdEmployeeAttendance_ColIndex_Edit = 0;
        const int pconst_grdEmployeeAttendance_ColIndex_Delete = 1;
        const int pconst_grdEmployeeAttendance_ColIndex_EmployeeAttendanceID = 2;
        const int pconst_grdEmployeeAttendance_ColIndex_Days = 3;
        const int pconst_grdEmployeeAttendance_ColIndex_Date = 4;
        const int pconst_grdEmployeeAttendance_ColIndex_EmployeeID = 5;
        const int pconst_grdEmployeeAttendance_ColIndex_EmployeeCode = 6;
        const int pconst_grdEmployeeAttendance_ColIndex_Employee = 7;
        const int pconst_grdEmployeeAttendance_ColIndex_TimeIn = 8;
        const int pconst_grdEmployeeAttendance_ColIndex_TimeOut = 9;
        //const int pconst_grdEmployeeAttendance_ColIndex_Absent = 9;
        //const int pconst_grdEmployeeAttendance_ColIndex_TotalTime = 10;
        //const int pconst_grdEmployeeAttendance_ColIndex_FirstJobIn = 11;
        //const int pconst_grdEmployeeAttendance_ColIndex_LastJobOut = 12;
        //const int pconst_grdEmployeeAttendance_ColIndex_Createdby = 13;
        //const int pconst_grdEmployeeAttendance_ColIndex_CreationDate = 14;
        //const int pconst_grdEmployeeAttendance_ColIndex_ModifyBy = 15;
        //const int pconst_grdEmployeeAttendance_ColIndex_ModificationDate = 16;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ErrorMsgSettingProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpFromDate);
                throw ex;
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["PP_MEmployeeAttendance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["PP_MEmployeeAttendance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], true, false, pnlOperationButton, false);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpFromDate);
                throw ex;
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                // BL_Common.Grid_Common_Function.Clear_Grid(grdEmployeeAttendance);
                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdEmployeeAttendance);
                    Session["PP_MEmployeeAttendance_Detail"] = SQL_MyDataSet_Detail_Information.Copy();
                    Session["PP_MEmployeeAttendance_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();

                    lblRecordCount.Text = "";
                    lblHourstobecompleted.Text = "";
                    lblHourscompleted.Text = "";
                }
                else
                {
                   
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_MEmployee_Verify_Attendance_Search_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_Attendance,
                        Convert.ToDateTime(dtpFromDate.SelectedDate),
                        Convert.ToDateTime(dtpToDate.SelectedDate),
                        Convert.ToInt32(hdfDepartmentID.Value == "" ? "0" : hdfDepartmentID.Value),
                        Convert.ToInt32(hdfEmployeeID.Value == "" ? "0" : hdfEmployeeID.Value),
                        Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                        Convert.ToInt32(cmbVerifyStatus.SelectedValue),
                        Convert.ToInt32(cmblocation.SelectedValue),
                        chkShowInProperInOut.Checked, objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID
                        );
                    Session["PP_MEmployeeAttendance_Detail"] = SQL_MyDataSet_Detail_Information;
                    Session["PP_MEmployeeAttendance_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                    if ((Session["PP_MEmployeeAttendance_Detail"] as DataSet).Tables[0].Rows.Count == 0)
                    {
                        lblRecordCount.Text = "";
                        lblHourstobecompleted.Text = "";
                        lblHourscompleted.Text = "";
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    }
                    else
                    {
                        lblRecordCount.Text = "No of Record(s) :" + (Session["PP_MEmployeeAttendance_Detail"] as DataSet).Tables[0].Rows.Count;
                        lblHourstobecompleted.Text = "Total Hours to be Completed -: " + ((Session["PP_MEmployeeAttendance_Detail"] as DataSet).Tables[1].Rows[0]["TotalHourstobedone"]).ToString();
                        lblHourscompleted.Text = "Total Hours Completed -: " + ((Session["PP_MEmployeeAttendance_Detail"] as DataSet).Tables[1].Rows[0]["TotalHoursdone"]).ToString();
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

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet(bool varFromPageLoad)
        {
            try
            {
                if (chkShowInProperInOut.Checked == true)
                {
                    btnRectify.Enabled = true;
                    btnVerify.Enabled = false;
                }
                else
                {
                    btnRectify.Enabled = false;
                    btnVerify.Enabled = true;
                }

                if (Search_Detail_Information(varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdEmployeeAttendance.DataSource = (DataSet)Session["PP_MEmployeeAttendance_Detail"];
                    grdEmployeeAttendance.VirtualItemCount = (Session["PP_MEmployeeAttendance_Detail"] as DataSet).Tables[0].Rows.Count;
                    grdEmployeeAttendance.DataBind();
                    ViewState["Set_Edit_Delete_Column"] = true;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpFromDate);
                
            }
        }

        #endregion



        public void Set_Value_To_DateTime_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            dtpFromDate.SelectedDate = new DateTime(objLogin_Information.ServerDate.Year, objLogin_Information.ServerDate.Month, 1);
            dtpToDate.SelectedDate = objLogin_Information.ServerDate;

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
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.pp_TEmployee_VerifyAttendance, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_MEmployeeAttendance_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    Set_Value_To_DateTime_Controls();
                    Set_Default_Value_In_Controls();
                    Set_Validator_Error_Message();

                    Set_Grid_Value_From_DataSet(true);
                    Set_Operation_Button();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmblocation, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MLocation, BL_Common.Common.Enum_ComboListType.Clt_Boundid,BL_Common.Common.Enum_LocationTypeID.Payroll);
                    if (Request.QueryString["EmployeeID"] != null)
                    {
                        ViewState["Search_From_TextChange"] = true;
                        ViewState["EmployeeID"] = Request.QueryString["EmployeeID"].ToString();
                        hdfEmployeeID.Value = Request.QueryString["EmployeeID"].ToString();
                        txtEmployeeCode.Text = Request.QueryString["EmployeeCode"].ToString();
                        txtEmployee.Text = Request.QueryString["Employee"].ToString();
                        dtpFromDate.SelectedDate = Convert.ToDateTime(Request.QueryString["FromDate"].ToString());
                        dtpToDate.SelectedDate = Convert.ToDateTime(Request.QueryString["ToDate"].ToString());
                        btnGetDetails_Click(null, null);

                    }
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpFromDate);

                    if (chkShowInProperInOut.Checked == true)
                    {
                        btnRectify.Enabled = true;
                        btnVerify.Enabled = false;
                    }
                    else
                    {
                        btnRectify.Enabled = false;
                        btnVerify.Enabled = true;
                    }


                    //Below code has been added by Amit on 29-07-2019 to restrict Export to Excel based on User access..

                    if (Convert.ToBoolean((ViewState["PP_MEmployeeAttendance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                    {
                        btnExport.Visible = false;
                    }
                    else
                    {
                        btnExport.Visible = true;
                    }
                   

                  
                }

                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpFromDate);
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
                int varError_Number = 0;

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    varError_Number = objWS_ProductionPlanning.PP_MEmployee_Attendance_Save_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_Attendance, objLogin_Information.LoginUserID,
                        (DataSet)Session["PP_MEmployeeAttendance_Detail"]);
                    if (varError_Number == 0)
                    {
                        Set_Grid_Value_From_DataSet(false);
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                    }
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                    }
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Set_Value_To_DateTime_Controls();
                hdfDepartmentID.Value = "";
                txtDepartmentCode.Text = "";
                txtDepartment.Text = "";
                hdfEmployeeID.Value = "";
                txtEmployeeCode.Text = "";
                txtEmployee.Text = "";
                txtOrganizationUnitCode.Text = "";
                txtOrganizationUnit.Text = "";
                hdfOrganizationUnitID.Value = "";

                Set_Default_Value_In_Controls();

                chkShowInProperInOut.Checked = false;
                Set_Grid_Value_From_DataSet(true);
                Set_Operation_Button();
                lblRecordCount.Text = "";
                lblHourstobecompleted.Text = "";
                lblHourscompleted.Text = "";
                cmbVerifyStatus.SelectedValue = "0";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpFromDate);

             
               
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpFromDate);
            }
        }

        #region Grid Related code

        protected void grdEmployeeAttendance_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                //DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                //SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_MEmployeeAttendance_Detail"];

                for (int i = 0; i < grdEmployeeAttendance.Items.Count; i++)
                {
                    if ((grdEmployeeAttendance.Items[i][pconst_grdEmployeeAttendance_Absent].Controls[0] as CheckBox).Checked == true)
                    {
                        grdEmployeeAttendance.Items[i].BackColor = System.Drawing.Color.Red;
                    }
                    //else if ((grdEmployeeAttendance.Items[i][pconst_grdEmployeeAttendance_Absent].Controls[0] as CheckBox).Checked == false)
                    //{
                    //    grdEmployeeAttendance.Items[i].BackColor = System.Drawing.Color.Green;
                    //}
                    else if ((grdEmployeeAttendance.Items[i][pconst_grdEmployeeAttendance_Days].Text == "Sunday") || (grdEmployeeAttendance.Items[i]["IsHoliday"].Controls[0] as CheckBox).Checked == true)
                    {
                        grdEmployeeAttendance.Items[i].BackColor = System.Drawing.Color.Orange;
                    }
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
        }

        protected void grdEmployeeAttendance_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdEmployeeAttendance.DataSource = (DataSet)Session["PP_MEmployeeAttendance_Detail"];
            }
        }

        protected void grdEmployeeAttendance_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdEmployeeAttendance, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                //  (item[pconst_grdEmployeeAttendance_Employee].Controls[0] as TextBox).Enabled = false;
                // (item[pconst_grdEmployeeAttendance_Employee].Controls[0] as TextBox).ReadOnly = true;
                (item[grdEmployeeAttendance.Columns[pconst_grdEmployeeAttendance_ColIndex_TimeIn].UniqueName].Controls[0] as RadTimePicker).DateInput.DisplayDateFormat = "HH:mm:ss";
                (item[grdEmployeeAttendance.Columns[pconst_grdEmployeeAttendance_ColIndex_TimeOut].UniqueName].Controls[0] as RadTimePicker).DateInput.DisplayDateFormat = "HH:mm:ss";
                //if (chkShowInProperInOut.Checked == true)
                //{
                //    (item[pconst_grdEmployeeAttendance_Select].Controls[0] as Label).Text = "Rectify";
                //}
                //else
                //{
                //    (item[pconst_grdEmployeeAttendance_Select].Controls[0] as Label).Text = "Verify";
                //}
                //  BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdEmployeeAttendance, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[grdEmployeeAttendance.Columns[pconst_grdEmployeeAttendance_ColIndex_TimeIn].UniqueName].Controls[0] as RadTimePicker), (item[pconst_grdEmployeeAttendance_Absent].Controls[0] as CheckBox));
            }
        }

        protected void chkAbsent_CheckChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as CheckBox).NamingContainer as GridEditableItem;
            if ((sender as CheckBox).Checked == true)
            {
                (varGridEditableItem[pconst_grdEmployeeAttendance_TimeIn].Controls[0] as RadTimePicker).SelectedDate = null;
                (varGridEditableItem[pconst_grdEmployeeAttendance_TimeOut].Controls[0] as RadTimePicker).SelectedDate = null;
                (varGridEditableItem[pconst_grdEmployeeAttendance_TimeIn].Controls[0] as RadTimePicker).Enabled = false;
                (varGridEditableItem[pconst_grdEmployeeAttendance_TimeOut].Controls[0] as RadTimePicker).Enabled = false;
            }
            else
            {
                (varGridEditableItem[pconst_grdEmployeeAttendance_TimeIn].Controls[0] as RadTimePicker).Enabled = true;
                (varGridEditableItem[pconst_grdEmployeeAttendance_TimeOut].Controls[0] as RadTimePicker).Enabled = true;
            }
        }

        protected void grdEmployeeAttendance_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdEmployeeAttendance_Row"] = e;
                ((e.Item as GridEditableItem)[pconst_grdEmployeeAttendance_Absent].Controls[0] as CheckBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdEmployeeAttendance_Absent].Controls[0] as CheckBox).CheckedChanged += new EventHandler(chkAbsent_CheckChanged);

            }
        }

        protected void grdEmployeeAttendance_ItemCommand(object source, GridCommandEventArgs e)
        {
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            //$$$ If New row or exiting row information confirmed by user
            hdfSearchComponent.Value = "";
            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset(e);
            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                Session["PP_MEmployeeAttendance_Detail"] = null;
                Session["PP_MEmployeeAttendance_Detail"] = (Session["PP_MEmployeeAttendance_Detail_Original"] as DataSet).Copy();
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

            }
        }


        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_MEmployeeAttendance_Detail"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MEmployeeAttendance].NewRow();
                    }
                    else
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MEmployeeAttendance].Rows[e.Item.ItemIndex];
                    }

                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

                    if (varCompulsary_Column_UniqueName != "")
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Canceled == false)
                        {
                            DataSet_Row[pconst_grdEmployeeAttendance_Edit] = true;
                            Session["PP_MEmployeeAttendance_Detail"] = SQL_MyDataSet_Detail_Information;
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_MEmployeeAttendance_Detail"];
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MEmployeeAttendance].Rows[e.Item.ItemIndex][pconst_grdEmployeeAttendance_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MEmployeeAttendance].Rows[e.Item.ItemIndex][pconst_grdEmployeeAttendance_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MEmployeeAttendance].Rows[e.Item.ItemIndex][pconst_grdEmployeeAttendance_Delete].ToString()));
                    Session["PP_MEmployeeAttendance_Detail"] = SQL_MyDataSet_Detail_Information;
                }

            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        #endregion

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

            //Exit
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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_Attendance);
                        hdfSoftwareSubComponentID.Value = "";
                        //return;
                    }
                    break;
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
                            if (varSearchComponent.Length > 1)
                            {
                                switch (Convert.ToInt16(varSearchComponent[1]))
                                {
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
                                                    hdfEmployeeID.Value = "";
                                                    txtEmployeeCode.Text = "";
                                                    txtEmployee.Text = "";
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
                                                }
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch:

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                        {

                                            if (varSearchComponent[2].ToString() == txtEmployeeCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfEmployeeID);
                                                varControlArrayList.Add(txtEmployeeCode);
                                                varControlArrayList.Add(txtEmployee);
                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);
                                                if (hdfEmployeeID.Value == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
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
                            }
                        }

                    }
                    break;
            }
        }

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            try
            {
                if (Session["PP_MEmployeeAttendance_Detail"] != null &&
                    (Session["PP_MEmployeeAttendance_Detail"] as DataSet).Tables[0].Rows.Count > 0)
                {
                    WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();


                    ReportDocument myReportDocument = new ReportDocument();
                    myReportDocument.Load(Server.MapPath(@"~/Reports1/rpt_pp_EmployeeAttandence.rpt"));
                    if (objWS_ProductionPlanning.Print_EmployeeAttendance(this, myReportDocument,
                     BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_Attendance, (DataSet)Session["PP_MEmployeeAttendance_Detail"],
                     Convert.ToDateTime(dtpFromDate.SelectedDate == null ? objLogin_Information.NullDate : dtpFromDate.SelectedDate),
                     Convert.ToDateTime(dtpToDate.SelectedDate == null ? objLogin_Information.NullDate : dtpToDate.SelectedDate)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
                        return;
                    }
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Print_Fail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
            }


        }

        #region txtDepartmentCode_TextChanged

        protected void txtDepartmentCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MDepartment, txtDepartmentCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDepartmentCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfDepartmentID.Value = My_DataRow["ID"].ToString();
            txtDepartmentCode.Text = My_DataRow["Code"].ToString();
            txtDepartment.Text = My_DataRow["Description"].ToString();

            if (hdfDepartmentID.Value != "")
            {
                hdfEmployeeID.Value = "";
                txtEmployeeCode.Text = "";
                txtEmployee.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
            }
        }

        protected void imgbtnDepartmentCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDepartmentCode_TextChanged(sender, e);
        }

        #endregion

        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnitCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MDepartment, txtDepartmentCode, txtDepartmentCode.ID, imgbtnDepartmentCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployeeCode, txtEmployeeCode.ID, imgbtnEmployee.ID, "", 0, "");
        }

        #endregion

        protected void txtEmployeeCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataRow My_DataRow;
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployeeCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode.ID, out My_DataRow);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtEmployeeCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode.ID, out My_DataRow,
                (byte)BL_Common.Common.Enum_SituationID.Ten, 0, Convert.ToInt32(hdfDepartmentID.Value == "" ? "0" : hdfDepartmentID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? "0" : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID,objLogin_Information.LoginCompanyID//Ou
                );
            ViewState["ImageButtonClicked"] = false;
            hdfEmployeeID.Value = My_DataRow["ID"].ToString();
            txtEmployeeCode.Text = My_DataRow["Code"].ToString();
            txtEmployee.Text = My_DataRow["Description"].ToString();
            if (hdfEmployeeID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
            }


        }
        protected void imgbtnEmployee_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtEmployeeCode_TextChanged(sender, e);
        }



        protected void btnGetDetails_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (Convert.ToDateTime(dtpFromDate.SelectedDate) == null || Convert.ToDateTime(dtpToDate.SelectedDate) == null)
            {
                ajxmngr.Alert("Please Select From and To Date.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpFromDate);
                return;
            }

            DateTime varFromDate = Convert.ToDateTime(dtpFromDate.SelectedDate == null ? objLogin_Information.NullDate : dtpFromDate.SelectedDate);
            DateTime varToDate = Convert.ToDateTime(dtpToDate.SelectedDate == null ? objLogin_Information.NullDate : dtpToDate.SelectedDate);


            int DateDiffInDays = 0;
            DateDiffInDays = (dtpToDate.SelectedDate.Value - dtpFromDate.SelectedDate.Value).Days + 1;

            if (DateDiffInDays > 7 && txtEmployeeCode.Text == "")
            {
                ajxmngr.Alert("Please Select Date Range upto 7 Days Max.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpFromDate);
            }
            else
            {
               

                Set_Grid_Value_From_DataSet(false);
            }
        }

        protected void lnkbtnTotalUnits_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            HiddenField hdfAttendanceDate = (HiddenField)item.FindControl("hdfAttendanceDate");
            HiddenField hdfEmployeeID = (HiddenField)item.FindControl("hdfEmployeeID");
            HiddenField hdfEmployee = (HiddenField)item.FindControl("hdfEmployee");

            try
            {
                if (imgbtnview.Text != "0")
                {
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                    WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                    ReportDocument myReportDocument = new ReportDocument();
                    myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_LabTechnician_Performance_New_1.rpt"));
                    if (objWS_ProductionPlanning.Show_RPT_PP_LabtechnicianPerformance_New_1(Session, this, myReportDocument,
                        objLogin_Information.OrganizationLanguageID,
                        objLogin_Information.LoginLanguageID,
                        objLogin_Information.LoginRoleTypeID,
                        objLogin_Information.LoginUserID,
                        objLogin_Information.LoginReferenceID,
                        0,
                        0,
                        Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value),
                        0,
                        0,
                        Convert.ToDateTime(hdfAttendanceDate.Value),
                        Convert.ToDateTime(hdfAttendanceDate.Value),
                        false,
                        0,
                        "",
                        "",
                        hdfEmployee.Value,
                        "",
                        "",
                        0,
                        0,
                        objLogin_Information.LoginOrganizationUnit, 0, false
                        ) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
                        return;
                    }
                }
                else
                {
                    ajxmngr.Alert("Nothing to display.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);

                }

            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Print_Fail]["Description"].ToString());

            }
        }
        protected void btnExporttoPDF_Click(object sender, EventArgs e)//ADDED BY V!vEk
        {
            if (Session["PP_MEmployeeAttendance_Detail"] != null)
            {
                if ((Session["PP_MEmployeeAttendance_Detail"] as DataSet).Tables[0].Rows.Count > 0)
                {
                    //**Start Working For Column "Absent"
                    //grdEmployeeAttendance.ExportSettings.ExportOnlyData = true;
                    //grdEmployeeAttendance.ExportSettings.IgnorePaging = true;
                    //grdEmployeeAttendance.ExportSettings.OpenInNewWindow = true;
                    //grdEmployeeAttendance.DataSource = (Session["PP_MEmployeeAttendance_Detail"] as DataTable);
                    //grdEmployeeAttendance.ExportSettings.Pdf.PageWidth = Unit.Parse("800mm");
                    ////grdEmployeeAttendance.ExportSettings.Pdf.PageHeight = Unit.Parse("162mm");
                    ////grdEmployeeAttendance.ExportSettings.Pdf.PageWidth = Unit.Parse("800mm");
                    //grdEmployeeAttendance.DataBind();
                    //grdEmployeeAttendance.MasterTableView.ExportToPdf(); END**\\
                    //Create a dummy GridView
                    DataTable dt = new DataTable();
                    dt = (Session["PP_MEmployeeAttendance_Detail"] as DataSet).Tables[0].Copy();
                    //dt.Columns.Remove("Edit");
                    //dt.Columns.Remove("Delete");
                    //dt.Columns.Remove("EmployeeAttendanceID");
                    dt.Columns.Remove("EmployeeID");
                    dt.Columns.Remove("VerifyByID");
                    GridView GridView1 = new GridView();
                    GridView1.AllowPaging = false;
                    GridView1.DataSource = dt;

                    GridView1.DataBind();
                    Response.ContentType = "application/pdf";
                    Response.AddHeader("content-disposition", "attachment;filename=Employee_Attendance.pdf");
                    Response.Cache.SetCacheability(HttpCacheability.NoCache);
                    StringWriter sw = new StringWriter();
                    HtmlTextWriter hw = new HtmlTextWriter(sw);
                    GridView1.RenderControl(hw);
                    StringReader sr = new StringReader(sw.ToString());
                    Document pdfDoc = new Document(PageSize.A0, 10f, 10f, 10f, 0f);
                    HTMLWorker htmlparser = new HTMLWorker(pdfDoc);
                    PdfWriter.GetInstance(pdfDoc, Response.OutputStream);
                    pdfDoc.Open();
                    htmlparser.Parse(sr);
                    pdfDoc.Close();
                    Response.Write(pdfDoc);
                    Response.End();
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

        protected void btnExport_Click(object sender, EventArgs e)
        {
            if (Session["PP_MEmployeeAttendance_Detail"] != null)
            {
                if ((Session["PP_MEmployeeAttendance_Detail"] as DataSet).Tables[0].Rows.Count > 0)
                {
                    DataTable dt = new DataTable();
                    dt = (Session["PP_MEmployeeAttendance_Detail"] as DataSet).Tables[0].Copy();
                    //dt.Columns.Remove("Edit");
                    //dt.Columns.Remove("Delete");
                    //dt.Columns.Remove("Select");
                    dt.Columns.Remove("EmployeeAttendanceID");
                    dt.Columns.Remove("EmployeeID");
                    dt.Columns.Remove("VerifyByID");
                    string FileName = "EmployeeAttendance";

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
                            if (dt.Columns[i].ColumnName == "Date")
                            {
                                varValue = Convert.ToDateTime(dr[i]).ToShortDateString();
                            }
                            else if (dt.Columns[i].ColumnName == "TimeIn" ||
                                dt.Columns[i].ColumnName == "TimeIn" ||
                                dt.Columns[i].ColumnName == "TimeOut" ||
                                dt.Columns[i].ColumnName == "TotalTime" ||
                                dt.Columns[i].ColumnName == "FirstJobIn" ||
                                dt.Columns[i].ColumnName == "LastJobOut" ||
                                dt.Columns[i].ColumnName == "Duty_Time" ||
                                dt.Columns[i].ColumnName == "Duty_Hrs" ||
                                dt.Columns[i].ColumnName == "TotalWorking_Hrs" ||
                                dt.Columns[i].ColumnName == "Early_hrs" ||
                                dt.Columns[i].ColumnName == "Late_hrs" ||
                                dt.Columns[i].ColumnName == "IdleTime" ||
                                dt.Columns[i].ColumnName == "ActualWorkingTime" ||
                                dt.Columns[i].ColumnName == "ActualWorkingLessHrs" ||

                                dt.Columns[i].ColumnName == "OT_Hrs")
                            {
                                if (dr[i].ToString() != "")
                                {
                                    if (dt.Columns[i].ColumnName == "Duty_Time" ||
                                        dt.Columns[i].ColumnName == "Duty_Hrs" ||
                                        dt.Columns[i].ColumnName == "TotalWorking_Hrs" ||
                                        dt.Columns[i].ColumnName == "Early_hrs" ||
                                        dt.Columns[i].ColumnName == "Late_hrs" ||
                                        dt.Columns[i].ColumnName == "IdleTime" ||
                                        dt.Columns[i].ColumnName == "ActualWorkingTime" ||
                                        dt.Columns[i].ColumnName == "ActualWorkingLessHrs" ||
                                        dt.Columns[i].ColumnName == "OT_Hrs")
                                    {
                                        varValue = Convert.ToDateTime(dr[i]).ToString("HH:mm");
                                    }
                                    else
                                    {
                                        varValue = Convert.ToDateTime(dr[i]).ToShortTimeString();
                                    }
                                }
                                else
                                {
                                    varValue = "";
                                }
                            }
                            else
                            {
                                varValue = dr[i].ToString();
                            }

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

        //=======================================================================
        //Vishal
        protected void lnkbtnIdleTime_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            int employeeID = 0;
            employeeID = Convert.ToInt32(item["EmployeeID"].Text);
            DateTime dtSelectedDate = new DateTime();
            HiddenField hdfAttendanceDate = (HiddenField)item.FindControl("hdfAttendanceDate");
            dtSelectedDate = Convert.ToDateTime(hdfAttendanceDate.Value); // Convert.ToDateTime(item["Date1"].Text);

            DataSet SearchResult = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

            lblDetails.Text = "Employee IN-Out Details  For " + item["Employee"].Text + " on " + dtSelectedDate.ToString("dd-MMM-yyyy");
            objWS_ProductionPlanning.View_EmployeeInOutDetails_Report(
                    employeeID,
                    dtSelectedDate,
                    out SearchResult);

            grdInOutDetails.DataSource = SearchResult.Tables[0];
            grdInOutDetails.DataBind();
            tltTimeOutDetails.Show();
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

        protected void imgbtnOrganizationUnitCode_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
            }
        }

        protected void grdEmployeeAttendance_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
            Update_Into_Detail_DataSet();
        }

        protected void grdEmployeeAttendance_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                if (Session["PP_MEmployeeAttendance_Detail"] != null)
                {
                    foreach (DataRow row in (Session["PP_MEmployeeAttendance_Detail"] as DataSet).Tables[0].Rows)
                    {
                        row[pconst_grdEmployeeAttendance_Select] = true;
                    }

                }
                foreach (GridDataItem dataItem in grdEmployeeAttendance.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                    dataItem.Selected = true;
                }
            }
            else
            {
                if (Session["PP_MEmployeeAttendance_Detail"] != null)
                {
                    foreach (DataRow row in (Session["PP_MEmployeeAttendance_Detail"] as DataSet).Tables[0].Rows)
                    {
                        row[pconst_grdEmployeeAttendance_Select] = false;
                    }
                }

                foreach (GridDataItem dataItem in grdEmployeeAttendance.MasterTableView.Items)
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
                SQL_MyDataSet_Detail_Information = (Session["PP_MEmployeeAttendance_Detail"] as DataSet);
                for (int i = 0; i < grdEmployeeAttendance.Items.Count; i++)
                {
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdEmployeeAttendance.PageSize * grdEmployeeAttendance.CurrentPageIndex) + i][pconst_grdEmployeeAttendance_Select] = (grdEmployeeAttendance.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked;
                }
                
                Session["PP_MEmployeeAttendance_Detail"] = SQL_MyDataSet_Detail_Information;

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

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (Session["PP_MEmployeeAttendance_Detail"] as DataSet);

            for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
            {
                if ((Convert.ToBoolean(Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"]) == "" ? "false" : Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"])) == true))                    
                {
                    int varEmployeeID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]);
                    string varEmployeeCode = Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeCode"]);
                    DateTime varDate = Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Date"]);

                    if(Convert.ToBoolean(Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AttendanceProcessed"]) == "" ? "false" : Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AttendanceProcessed"])) == true)
                    {
                        ajxmngr.Alert("Attendance has been processed. Cannot be Select for EmployeeCode:" + varEmployeeCode + " and Date:" + varDate.ToString("dd-MM-yyyy") + ".");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    bool varIsOTForm;
                    string varErrorMsg = "";
                    varIsOTForm = new BL_Common.Form_Common_Method().Get_EmployeeIsOTForm(varDate, varEmployeeID, 0, out varErrorMsg);

                    if (varErrorMsg != "")
                    {
                        ajxmngr.Alert(varErrorMsg);
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (varIsOTForm == true)
                    {
                        ajxmngr.Alert("OT Form has been filled. Cannot be Select for EmployeeCode:" + varEmployeeCode + " and Date:" + varDate.ToString("dd-MM-yyyy") + ".");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }


              
                    

            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        protected void btnVerify_Click(object sender, EventArgs e)
        {
            try
            {

                Update_Into_Detail_DataSet();
               
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                //Grid New Code
                //*** Screen wise changes for parameter
                SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_MEmployee_Verify_Attendance(
                    (Session["PP_MEmployeeAttendance_Detail"] as DataSet).DataSetName,
                    (Session["PP_MEmployeeAttendance_Detail"] as DataSet).Tables[0].TableName,
                    objLogin_Information.LoginUserID,
                    (Session["PP_MEmployeeAttendance_Detail"] as DataSet)
                    );
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnVerify);
                ajxmngr.Alert("Attendance Verified Successfully");
                
            }
            catch (Exception ex)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnVerify);
                ajxmngr.Alert(ex.Message);
            }
        }
        protected void grdEmployeeAttendance_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            Update_Into_Detail_DataSet();
            grdEmployeeAttendance.Rebind();
            ViewState["Set_Edit_Delete_Column"] = true;
        }

        protected void btnRectify_Click(object sender, EventArgs e)
        {
            try
            {
                Update_Into_Detail_DataSet();
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();

                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_MEmployee_Rectify_Attendance(
                        (Session["PP_MEmployeeAttendance_Detail"] as DataSet).DataSetName,
                        (Session["PP_MEmployeeAttendance_Detail"] as DataSet).Tables[0].TableName,
                        objLogin_Information.LoginUserID,
                        (Session["PP_MEmployeeAttendance_Detail"] as DataSet)
                        );

                    Set_Grid_Value_From_DataSet(true);
                      
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnVerify);
                    ajxmngr.Alert("Attendance Rectified Successfully");

                }
            }
            catch (Exception ex)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnRectify);
                ajxmngr.Alert(ex.Message);
            }
        }

        protected void grdInOutDetails_ItemCreated(object sender, GridItemEventArgs e)
        {
            //Below code has been added by Amit on 29-07-2019 to restrict Export to Excel based on User access..
            if (e.Item.ItemType == GridItemType.CommandItem)
            {
                try
                {
                    if (Convert.ToBoolean((ViewState["PP_MEmployeeAttendance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                    {
                        var BtnExceltoExcel = (Button)e.Item.FindControl("btnExport");
                        BtnExceltoExcel.Visible = false;
                    }
                }

                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);

                    throw;
                }
            }
        }
    }
}




