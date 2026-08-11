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

namespace DentaSoft.HR1
{
    public partial class pg_Hr_TCfOTAndLeaveAdjustment : System.Web.UI.Page
    {
        WS_MetaCube.WS_HR objWS_HR;
        const string pconst_grdBlankSpace = "&nbsp;";
        const string pconst_grdCfOTAndLeaveAdjustment_Edit = "Edit";
        const string pconst_grdCfOTAndLeaveAdjustment_Delete = "Delete";
        const string pconst_grdCfOTAndLeaveAdjustment_ID = "ID";
        const string pconst_grdCfOTAndLeaveAdjustment_EmployeeID = "EmployeeID#";
        const string pconst_grdCfOTAndLeaveAdjustment_Code = "Code";
        const string pconst_grdCfOTAndLeaveAdjustment_Employee = "Employee";
        const string pconst_grdCfOTAndLeaveAdjustment_ForMonth = "ForMonth#";

        const string pconst_grdCfOTAndLeaveAdjustment_BalanceHrs = "BalanceHrs";
        const string pconst_grdCfOTAndLeaveAdjustment_BalanceMins = "BalanceMins";
        const string pconst_grdCfOTAndLeaveAdjustment_BalanceDays = "BalanceDays";
        const string pconst_grdCfOTAndLeaveAdjustment_Hrs = "Hrs";
        const string pconst_grdCfOTAndLeaveAdjustment_Hrs_Comp = "Hrs";
        const string pconst_grdCfOTAndLeaveAdjustment_Mins = "Mins";
        const string pconst_grdCfOTAndLeaveAdjustment_Days = "Days";
        const string pconst_grdCfOTAndLeaveAdjustment_Days_Comp = "Days#";
        const string pconst_grdCfOTAndLeaveAdjustment_Remark = "Remark#";
        const string pconst_grdCfOTAndLeaveAdjustment_IsProcessed = "IsProcessed";
        const string pconst_grdCfOTAndLeaveAdjustment_CreatedBy = "CreatedBy";
        const string pconst_grdCfOTAndLeaveAdjustment_CreationDate = "CreationDate";
        const string pconst_grdCfOTAndLeaveAdjustment_ModifyByID = "ModifyBy";
        const string pconst_grdCfOTAndLeaveAdjustment_ModificationDate = "ModificationDate";

        const int pconst_grdCfOTAndLeaveAdjustment_ColIndex_Edit = 0;
        const int pconst_grdCfOTAndLeaveAdjustment_ColIndex_Delete = 1;
        const int pconst_grdCfOTAndLeaveAdjustment_ColIndex_ID = 2;
        const int pconst_grdCfOTAndLeaveAdjustment_ColIndex_EmployeeID = 3;
        const int pconst_grdCfOTAndLeaveAdjustment_ColIndex_Code = 4;
        const int pconst_grdCfOTAndLeaveAdjustment_ColIndex_Employee = 5;
        const int pconst_grdCfOTAndLeaveAdjustment_ColIndex_ForMonth = 6;
        const int pconst_grdCfOTAndLeaveAdjustment_ColIndex_BalanceHrs = 7;
        const int pconst_grdCfOTAndLeaveAdjustment_ColIndex_BalanceMins = 8;
        const int pconst_grdCfOTAndLeaveAdjustment_ColIndex_BalanceDays = 9;
        const int pconst_grdCfOTAndLeaveAdjustment_ColIndex_Hrs = 10;
        const int pconst_grdCfOTAndLeaveAdjustment_ColIndex_Mins = 11;
        const int pconst_grdCfOTAndLeaveAdjustment_ColIndex_Days = 12;

        const int pconst_grdCfOTAndLeaveAdjustment_ColIndex_Remark = 13;
        const int pconst_grdCfOTAndLeaveAdjustment_ColIndex_IsProcessed = 14;
        const int pconst_grdCfOTAndLeaveAdjustment_ColIndex_CreatedBy = 15;
        const int pconst_grdCfOTAndLeaveAdjustment_ColIndex_CreationDate = 16;
        const int pconst_grdCfOTAndLeaveAdjustment_ColIndex_ModifyByID = 17;

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["pg_HR_TCfOTAndLeaveAdjustment"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["pg_HR_TCfOTAndLeaveAdjustment"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], false, false, pnlOperationButton, false);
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

                ViewState["Set_Edit_Delete_Column"] = true;
                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                BL_Common.Grid_Common_Function.Clear_Grid(grdCfOTAndLeaveAdjustment);
                (ViewState["HR_CfOtAndLeave_Adj"] as DataSet).Tables[0].Rows.Clear();
                grdCfOTAndLeaveAdjustment.DataSource = ViewState["HR_CfOtAndLeave_Adj"] as DataSet;

                grdCfOTAndLeaveAdjustment.DataBind();
                hdfSoftwareSubComponentID.Value = "";
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TCfOTAndLeaveAdjustment)] = null;
                BL_Common.Grid_Common_Function.Clear_Grid(grdCfOTAndLeaveAdjustment);
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                Set_Default_Value_In_Controls();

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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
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
                    SQL_MyScreenInitialInformation_DataSet = objWS_HR.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.HR_TCfOTAndLeaveAdjustment, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["pg_HR_TCfOTAndLeaveAdjustment"] = SQL_MyScreenInitialInformation_DataSet;
                    //ViewState["Dates"] = "";
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["ConfirmationPostBack_cmbType"] = false;
                    Set_Default_Value_In_Controls();
                    Set_Operation_Button();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdCfOTAndLeaveAdjustment);
                    ViewState["HR_CfOtAndLeave_Adj"] = SQL_MyDataSet_Detail_Information.Copy();
                    grdCfOTAndLeaveAdjustment.DataSource = SQL_MyDataSet_Detail_Information;
                    grdCfOTAndLeaveAdjustment.DataBind();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_LabTechnicianPerformance_Report, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.HR_TCfOTAndLeaveAdjustment), objLogin_Information.LoginRoleID, 0);
                    cmbType.Items.Insert(0, new RadComboBoxItem("", BL_Common.Common.Const_Zero_Value_In_String_DataType));
                    cmbType.SelectedValue = "0";

                    ViewState["TypeID"] = "0";
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbMonth, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_Last12Month_Including_Current, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbYear, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_CurrentYear, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                    cmbMonth.SelectedValue = System.DateTime.Now.Month.ToString();
                    cmbYear.SelectedValue = System.DateTime.Now.Year.ToString();

                    cmbType.SelectedValue = Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.Auto_HR_TCfOTAndLeaveAdjustment_CFOT).ToString();
                    cmbType_SelectedIndexChanged(null, null);

                    EnableLinkButton();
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
                EnableLinkButton();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
            }
        }
        protected void btnGetDetails_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (Convert.ToInt32(cmbType.SelectedValue) == 0)
                {
                    ajxmngr.Alert("Please Select Type.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbType);
                    return;
                }
                else if (Convert.ToInt32(cmbMonth.SelectedValue) == 0)
                {
                    ajxmngr.Alert("Please Select Month.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbType);
                    return;
                }

                objWS_HR = new WS_MetaCube.WS_HR();
                WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet ds = new DataSet();
                SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                DataSet Sql_MyDataSet = new DataSet();
                ds = objWS_HR.Search_CfOtAndLeaveAdjustment(
                    Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value),
                     Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                     Convert.ToInt32(cmbYear.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbYear.SelectedValue),
                    Convert.ToString(cmbMonth.Text == "" ? "" : cmbMonth.Text),
                    Convert.ToInt32(ViewState["TypeID"]),
                    Convert.ToInt32(cmbAttendanceType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAttendanceType.SelectedValue));

                ViewState["HR_CfOtAndLeave_Adj"] = ds;
                grdCfOTAndLeaveAdjustment.DataSource = ViewState["HR_CfOtAndLeave_Adj"];
                grdCfOTAndLeaveAdjustment.DataBind();
                ViewState["Set_Edit_Delete_Column"] = true;
                //(ds.Tables[0].Rows.Count == 0) ||
                if (ds == null)
                {
                    ajxmngr.Alert("No Record Found");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
                    DisableLinkButton();
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
            }
        }

        private void DisableLinkButton()
        {
            GridCommandItem cmdItem = (GridCommandItem)grdCfOTAndLeaveAdjustment.MasterTableView.GetItems(GridItemType.CommandItem)[0];
            LinkButton linkBtn1 = (LinkButton)cmdItem.FindControl("lnkbtnAddRecord");
            linkBtn1.Visible = false;
        }
        private void EnableLinkButton()
        {
            GridCommandItem cmdItem = (GridCommandItem)grdCfOTAndLeaveAdjustment.MasterTableView.GetItems(GridItemType.CommandItem)[0];
            LinkButton linkBtn1 = (LinkButton)cmdItem.FindControl("lnkbtnAddRecord");
            linkBtn1.Visible = true;
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(bool varbtn)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdCfOTAndLeaveAdjustment, false) == false)
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }

            try
            {
                if (varbtn)
                {

                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdCfOTAndLeaveAdjustment, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["HR_CfOtAndLeave_Adj"] as DataSet).Tables[0], pconst_grdCfOTAndLeaveAdjustment_ColIndex_ID, pconst_grdCfOTAndLeaveAdjustment_ColIndex_Delete, false, pconst_grdCfOTAndLeaveAdjustment_ColIndex_EmployeeID) == false)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCfOTAndLeaveAdjustment);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }


                    for (int i = 0; i < (ViewState["HR_CfOtAndLeave_Adj"] as DataSet).Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToBoolean(Convert.ToString((ViewState["HR_CfOtAndLeave_Adj"] as DataSet).Tables[0].Rows[i]["IsProcessed"]) == "" ? "false" : Convert.ToString((ViewState["HR_CfOtAndLeave_Adj"] as DataSet).Tables[0].Rows[i]["IsProcessed"])) == true)
                        {
                            ajxmngr.Alert("Grid Attendance Date cannot be Edit, Attendance has been processed.");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCfOTAndLeaveAdjustment);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }

                    int varBalanceHrs;
                    int varBalanceMinutes;
                    decimal varBalanceDays;
                    int varHrs;
                    int varMinutes;
                    decimal varDays;

                    int varAttendanceTypeID;
                    varAttendanceTypeID = Convert.ToInt32(cmbAttendanceType.SelectedValue);

                    for (int i = 0; i < (ViewState["HR_CfOtAndLeave_Adj"] as DataSet).Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToBoolean((ViewState["HR_CfOtAndLeave_Adj"] as DataSet).Tables[0].Rows[i]["Delete"]) == false)
                        {
                            if (varAttendanceTypeID == 1)//hrs
                            {
                                varBalanceHrs = Convert.ToInt32((ViewState["HR_CfOtAndLeave_Adj"] as DataSet).Tables[0].Rows[i]["BalanceHrs"].ToString() == "" ? "0" : (ViewState["HR_CfOtAndLeave_Adj"] as DataSet).Tables[0].Rows[i]["BalanceHrs"]);
                                varBalanceMinutes = Convert.ToInt32((ViewState["HR_CfOtAndLeave_Adj"] as DataSet).Tables[0].Rows[i]["BalanceMins"].ToString() == "" ? "0" : (ViewState["HR_CfOtAndLeave_Adj"] as DataSet).Tables[0].Rows[i]["BalanceMins"]);

                                varHrs = Convert.ToInt32((ViewState["HR_CfOtAndLeave_Adj"] as DataSet).Tables[0].Rows[i]["HRs"].ToString() == "" ? "0" : (ViewState["HR_CfOtAndLeave_Adj"] as DataSet).Tables[0].Rows[i]["Hrs"]);
                                varMinutes = Convert.ToInt32((ViewState["HR_CfOtAndLeave_Adj"] as DataSet).Tables[0].Rows[i]["Mins"].ToString() == "" ? "0" : (ViewState["HR_CfOtAndLeave_Adj"] as DataSet).Tables[0].Rows[i]["Mins"]);

                                decimal varTotalBalanceHrs;
                                decimal varTotalHrs;
                                varTotalBalanceHrs = varBalanceHrs + Convert.ToDecimal("0." + Convert.ToString(varBalanceMinutes));
                                varTotalHrs = varHrs + Convert.ToDecimal("0." + Convert.ToString(varMinutes));
                                if (varHrs == 0 && varMinutes == 0)
                                {
                                    ajxmngr.Alert("Please Provide Hrs or Minutes.");
                                    if (varHrs == 0)
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCfOTAndLeaveAdjustment, i, pconst_grdCfOTAndLeaveAdjustment_Hrs_Comp, true);
                                    }
                                    else
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCfOTAndLeaveAdjustment, i, pconst_grdCfOTAndLeaveAdjustment_Mins, true);
                                    }
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }

                                else if (varTotalHrs > varTotalBalanceHrs)
                                {
                                    ajxmngr.Alert("Provided Hrs cannot be greater than Balance Hrs and Minutes.");

                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCfOTAndLeaveAdjustment, i, pconst_grdCfOTAndLeaveAdjustment_Hrs_Comp, true);

                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }

                            }
                            else if (varAttendanceTypeID == 2)//day
                            {
                                varBalanceDays = Convert.ToDecimal((ViewState["HR_CfOtAndLeave_Adj"] as DataSet).Tables[0].Rows[i]["BalanceDays"].ToString() == "" ? "0" : (ViewState["HR_CfOtAndLeave_Adj"] as DataSet).Tables[0].Rows[i]["BalanceDays"]);
                                varDays = Convert.ToDecimal((ViewState["HR_CfOtAndLeave_Adj"] as DataSet).Tables[0].Rows[i]["Days"].ToString() == "" ? "0" : (ViewState["HR_CfOtAndLeave_Adj"] as DataSet).Tables[0].Rows[i]["Days"]);

                                if (varBalanceDays == 0)
                                {
                                    ajxmngr.Alert("Please Provide Days.");

                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCfOTAndLeaveAdjustment, i, pconst_grdCfOTAndLeaveAdjustment_Days_Comp, true);

                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                                else if (varDays > varBalanceDays)
                                {
                                    ajxmngr.Alert("Provided Days cannot be greater than Balance Days.");

                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCfOTAndLeaveAdjustment, i, pconst_grdCfOTAndLeaveAdjustment_Days, true);

                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            }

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


                        varID = objWS_HR.Save_CfOtAndLeaveAdjustment(Session, (ViewState["HR_CfOtAndLeave_Adj"] as DataSet),
                                           Convert.ToInt32(ViewState["TypeID"]), objLogin_Information.LoginUserID, Convert.ToInt32(cmbAttendanceType.SelectedValue));
                        if (varID == 0)
                        {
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
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataRow My_DataRow;

            if (Convert.ToInt32(cmbType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.Auto_HR_TCfOTAndLeaveAdjustment_CFOT))
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtEmployee.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployee.ID, out My_DataRow,
                   (byte)BL_Common.Common.Enum_SituationID.Eighteen, 0, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? "0" : hdfOrganizationUnitID.Value)
                   , objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID
                   );
            }
            else
            {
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
            }
            hdfEmployeeID.Value = My_DataRow["ID"].ToString();
            txtEmployee.Text = My_DataRow["Code"].ToString();
            txtEmployeeDescription.Text = My_DataRow["Description"].ToString();

            if (hdfEmployeeID.Value != "0" && hdfEmployeeID.Value != "")
            {
                btnGetDetails_Click(null, null);
            }
            else
            {
                (ViewState["HR_CfOtAndLeave_Adj"] as DataSet).Tables[0].Rows.Clear();
                grdCfOTAndLeaveAdjustment.DataSource = ViewState["HR_CfOtAndLeave_Adj"] as DataSet;
                grdCfOTAndLeaveAdjustment.DataBind();
            }
            ViewState["ImageButtonClicked"] = false;
        }


        protected void grdCfOTAndLeaveAdjustment_ItemCreated(object sender, Telerik.Web.UI.GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdCfOTAndLeaveAdjustment_Row"] = e;

                ((e.Item as GridEditableItem)[pconst_grdCfOTAndLeaveAdjustment_Code].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdCfOTAndLeaveAdjustment_Code].Controls[0] as TextBox).TextChanged += new EventHandler(txtEmployeeCode_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdCfOTAndLeaveAdjustment.Columns[pconst_grdCfOTAndLeaveAdjustment_ColIndex_Code].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, ((e.Item as GridEditableItem)[pconst_grdCfOTAndLeaveAdjustment_Code].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdCfOTAndLeaveAdjustment_Code.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdCfOTAndLeaveAdjustment.ID);

                ((e.Item as GridEditableItem)[pconst_grdCfOTAndLeaveAdjustment_ForMonth].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdCfOTAndLeaveAdjustment_ForMonth].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbForMonth_SelectedIndexChanged);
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
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["HR_CfOtAndLeave_Adj"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        if (e.Item.OwnerGridID == grdCfOTAndLeaveAdjustment.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                        }
                    }
                    else
                    {
                        if (e.Item.OwnerGridID == grdCfOTAndLeaveAdjustment.ID)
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
                                if (e.Item.OwnerGridID == grdCfOTAndLeaveAdjustment.ID)
                                {
                                    DataSet_Row[pconst_grdCfOTAndLeaveAdjustment_Delete] = false;

                                    int varTypeID;
                                    int varAttendanceTypeID;
                                    varAttendanceTypeID = Convert.ToInt32(cmbAttendanceType.SelectedValue);

                                    varTypeID = Convert.ToInt32(ViewState["TypeID"]);

                                    int varResult = 0;
                                    string varForMonth = Convert.ToString(DataSet_Row.ItemArray[pconst_grdCfOTAndLeaveAdjustment_ColIndex_ForMonth]);

                                    varResult = BL_Common.Form_Common_Method.Check_Hr_TCfOTAndLeaveAdjustment(
                                            Convert.ToInt32(DataSet_Row.ItemArray[pconst_grdCfOTAndLeaveAdjustment_ColIndex_EmployeeID]),
                                        varForMonth, varTypeID, varAttendanceTypeID, 0);

                                    if (varResult == 1)
                                    {
                                        e.Canceled = true;
                                        ajxmngr.Alert("Record Already Exist For Selected Employee & ForMonth, kindly Search The Record");
                                        ViewState["HR_CfOtAndLeave_Adj"] = SQL_MyDataSet_Detail_Information;
                                        return;
                                    }
                                    else if (varResult == 2)
                                    {
                                        e.Canceled = true;
                                        ajxmngr.Alert("Cannot be adjust Previous Month(" + varForMonth + "), kindly select latest ForMonth.");
                                        ViewState["HR_CfOtAndLeave_Adj"] = SQL_MyDataSet_Detail_Information;
                                        return;
                                    }
                                    //else if (varResult == 3)
                                    //{
                                    //    e.Canceled = true;
                                    //    ajxmngr.Alert("Balance Cannot be zero.");
                                    //    ViewState["HR_CfOtAndLeave_Adj"] = SQL_MyDataSet_Detail_Information;
                                    //    return;
                                    //}
                                    else
                                    {
                                        SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);
                                    }

                                }

                                ViewState["HR_CfOtAndLeave_Adj"] = SQL_MyDataSet_Detail_Information;
                            }
                            else
                            {
                                if (e.Item.OwnerGridID == grdCfOTAndLeaveAdjustment.ID)
                                {
                                    DataSet_Row[pconst_grdCfOTAndLeaveAdjustment_Edit] = true;
                                }
                                ViewState["HR_CfOtAndLeave_Adj"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdCfOTAndLeaveAdjustment.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["HR_CfOtAndLeave_Adj"];
                    if (e.Item.OwnerGridID == grdCfOTAndLeaveAdjustment.ID)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdCfOTAndLeaveAdjustment_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdCfOTAndLeaveAdjustment_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdCfOTAndLeaveAdjustment_Delete].ToString()));
                        ViewState["HR_CfOtAndLeave_Adj"] = SQL_MyDataSet_Detail_Information;
                    }
                }

            }
            catch (Exception ex)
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
                if (varColumnUniqueName == pconst_grdCfOTAndLeaveAdjustment_EmployeeID)
                {
                    ajxmngr.Alert("Please Provide Employee.");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCfOTAndLeaveAdjustment, varItemIndex, pconst_grdCfOTAndLeaveAdjustment_EmployeeID, false);
                }

                if (varColumnUniqueName == pconst_grdCfOTAndLeaveAdjustment_ForMonth)
                {
                    ajxmngr.Alert("Please Select ForMonth.");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCfOTAndLeaveAdjustment, varItemIndex, pconst_grdCfOTAndLeaveAdjustment_ForMonth, false);
                }
                if (varColumnUniqueName == pconst_grdCfOTAndLeaveAdjustment_Hrs_Comp)
                {
                    ajxmngr.Alert("Please Provide HRs.");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCfOTAndLeaveAdjustment, varItemIndex, pconst_grdCfOTAndLeaveAdjustment_Hrs_Comp, false);
                }

                if (varColumnUniqueName == pconst_grdCfOTAndLeaveAdjustment_Days_Comp)
                {
                    ajxmngr.Alert("Please Provide Days.");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCfOTAndLeaveAdjustment, varItemIndex, pconst_grdCfOTAndLeaveAdjustment_Days_Comp, false);
                }
                if (varColumnUniqueName == pconst_grdCfOTAndLeaveAdjustment_Remark)
                {
                    ajxmngr.Alert("Please Provide Remark.");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCfOTAndLeaveAdjustment, varItemIndex, pconst_grdCfOTAndLeaveAdjustment_Remark, false);
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(" Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);

            }
        }
        protected void grdCfOTAndLeaveAdjustment_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdCfOTAndLeaveAdjustment.DataSource = (ViewState["HR_CfOtAndLeave_Adj"] as DataSet);
            }
        }

        protected void grdCfOTAndLeaveAdjustment_ItemDataBound(object sender, Telerik.Web.UI.GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdCfOTAndLeaveAdjustment, e, BL_Common.Common.Enum_SoftwareComponent.HR);
            BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdCfOTAndLeaveAdjustment);
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                (item[pconst_grdCfOTAndLeaveAdjustment_Employee].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdCfOTAndLeaveAdjustment_Employee].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdCfOTAndLeaveAdjustment_IsProcessed].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdCfOTAndLeaveAdjustment_IsProcessed].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdCfOTAndLeaveAdjustment_BalanceHrs].Controls[0] as RadNumericTextBox).ReadOnly = true;
                (item[pconst_grdCfOTAndLeaveAdjustment_BalanceHrs].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdCfOTAndLeaveAdjustment_BalanceMins].Controls[0] as RadNumericTextBox).ReadOnly = true;
                (item[pconst_grdCfOTAndLeaveAdjustment_BalanceMins].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdCfOTAndLeaveAdjustment_BalanceDays].Controls[0] as RadNumericTextBox).ReadOnly = true;
                (item[pconst_grdCfOTAndLeaveAdjustment_BalanceDays].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.None;

                if (Convert.ToInt32(cmbAttendanceType.SelectedValue) == 1)
                {
                    (item[pconst_grdCfOTAndLeaveAdjustment_Mins].Controls[0] as RadNumericTextBox).MinValue = -59;
                    (item[pconst_grdCfOTAndLeaveAdjustment_Mins].Controls[0] as RadNumericTextBox).MaxValue = 59;
                }
                else if (Convert.ToInt32(cmbAttendanceType.SelectedValue) == 2)
                {
                    (item[pconst_grdCfOTAndLeaveAdjustment_Days_Comp].Controls[0] as RadNumericTextBox).MinValue = -15;
                    (item[pconst_grdCfOTAndLeaveAdjustment_Days_Comp].Controls[0] as RadNumericTextBox).MaxValue = 15;
                }

                if ((item[pconst_grdCfOTAndLeaveAdjustment_ID].Controls[0] as RadNumericTextBox).Text != null && (item[pconst_grdCfOTAndLeaveAdjustment_ID].Controls[0] as RadNumericTextBox).Text != "0" && (item[pconst_grdCfOTAndLeaveAdjustment_ID].Controls[0] as RadNumericTextBox).Text != "")
                {
                    ((e.Item as GridEditableItem)[pconst_grdCfOTAndLeaveAdjustment_ForMonth].Controls[0] as RadComboBox).Enabled = false;
                    ((e.Item as GridEditableItem)[pconst_grdCfOTAndLeaveAdjustment_Code].Controls[0] as TextBox).Enabled = false;
                }


                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdCfOTAndLeaveAdjustment, e, BL_Common.Common.Enum_SoftwareComponent.HR, (item[pconst_grdCfOTAndLeaveAdjustment_Code].Controls[0] as TextBox), (item[pconst_grdCfOTAndLeaveAdjustment_Remark].Controls[0] as TextBox));
            }
        }

        protected void grdCfOTAndLeaveAdjustment_ItemCommand(object source, Telerik.Web.UI.GridCommandEventArgs e)
        {
            if ((e.CommandName == RadGrid.EditCommandName) || (e.CommandName == RadGrid.DeleteCommandName))
            {
                if ((grdCfOTAndLeaveAdjustment.Items[e.Item.ItemIndex][pconst_grdCfOTAndLeaveAdjustment_ID].Text != BL_Common.Common.Const_Zero_Value_In_String_DataType) && (grdCfOTAndLeaveAdjustment.Items[e.Item.ItemIndex][pconst_grdCfOTAndLeaveAdjustment_ID].Text != pconst_grdBlankSpace)
                     && (Convert.ToBoolean(grdCfOTAndLeaveAdjustment.Items[e.Item.ItemIndex][pconst_grdCfOTAndLeaveAdjustment_IsProcessed].Text) == true)
                     && ((e.CommandName == RadGrid.EditCommandName) || (e.CommandName == RadGrid.DeleteCommandName)))
                {
                    e.Canceled = true;
                    ajxmngr.Alert("Edit/Delete Not Allowed.");
                    return;
                }

                if ((e.CommandName == RadGrid.EditCommandName)
                    && (grdCfOTAndLeaveAdjustment.Items[e.Item.ItemIndex][pconst_grdCfOTAndLeaveAdjustment_ID].Text != BL_Common.Common.Const_Zero_Value_In_String_DataType) && (grdCfOTAndLeaveAdjustment.Items[e.Item.ItemIndex][pconst_grdCfOTAndLeaveAdjustment_ID].Text != pconst_grdBlankSpace))
                {
                    e.Canceled = true;
                    ajxmngr.Alert("Update Not Allowed.");
                    return;
                }
            }

            if (Convert.ToInt32(cmbType.SelectedValue) == 0)
            {
                ajxmngr.Alert("Please Select Type.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbType);
                e.Canceled = true;
                return;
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
                        grdCfOTAndLeaveAdjustment.Rebind();
                    }
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["HR_CfOtAndLeave_Adj"];

                }
                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if ((grdCfOTAndLeaveAdjustment.EditItems.Count != 0) || (grdCfOTAndLeaveAdjustment.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        grdCfOTAndLeaveAdjustment.Rebind();
                    }
                }
            }
        }


        protected void grdCfOTAndLeaveAdjustment_PreRender(object sender, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdCfOTAndLeaveAdjustment.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdCfOTAndLeaveAdjustment, (ViewState["HR_CfOtAndLeave_Adj"] as DataSet).Tables[0], pconst_grdCfOTAndLeaveAdjustment_Edit, pconst_grdCfOTAndLeaveAdjustment_Delete, i);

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
                            if (Convert.ToBoolean(ViewState["ConfirmationPostBack_cmbType"]) == true)
                            {
                                BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbType.ID, false);
                                if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                                {
                                    (ViewState["HR_CfOtAndLeave_Adj"] as DataSet).Tables[0].Rows.Clear();
                                    BL_Common.Grid_Common_Function.Clear_Grid(grdCfOTAndLeaveAdjustment);
                                    grdCfOTAndLeaveAdjustment.Rebind();
                                    GridColumnChange();
                                }
                                else
                                {
                                    cmbType.SelectedValue = "0";
                                    ViewState["TypeID"] = "0";

                                }
                                ViewState["ConfirmationPostBack_cmbType"] = false;
                            }
                            if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Customer"]) == true)
                            {
                                if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                                {
                                    (ViewState["HR_CfOtAndLeave_Adj"] as DataSet).Tables[0].Rows.Clear();
                                    grdCfOTAndLeaveAdjustment.Rebind();
                                    txtEmployee_TextChanged(sender, e);
                                }
                                else
                                {
                                    txtEmployee.Text = ViewState["Code"].ToString();

                                }
                                ViewState["ConfirmationPostBack_Customer"] = false;
                                BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtEmployee.ID.ToString(), false);
                                BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdCfOTAndLeaveAdjustment.ID.ToString(), false);
                            }
                        }
                        break;
                    case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                        {
                            BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TCfOTAndLeaveAdjustment);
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


                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_8, varSearchComponent.Length);
                                                if (hdfEmployeeID.Value != "0" && hdfEmployeeID.Value != "")
                                                {
                                                    btnGetDetails_Click(null, null);
                                                }
                                                else
                                                {
                                                    (ViewState["HR_CfOtAndLeave_Adj"] as DataSet).Tables[0].Rows.Clear();
                                                    grdCfOTAndLeaveAdjustment.DataSource = ViewState["HR_CfOtAndLeave_Adj"] as DataSet;
                                                    grdCfOTAndLeaveAdjustment.DataBind();
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
                                                }
                                            }
                                            if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent_Grid[2] == grdCfOTAndLeaveAdjustment.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdCfOTAndLeaveAdjustment_Row"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdCfOTAndLeaveAdjustment_Code)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCfOTAndLeaveAdjustment_EmployeeID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCfOTAndLeaveAdjustment_Code].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCfOTAndLeaveAdjustment_Employee].Controls[0] as TextBox);

                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);
                                                        Session["grdCfOTAndLeaveAdjustment_Row"] = null;

                                                        hdfSearchComponent.Value = "";
                                                        if (((e1.Item as GridEditableItem)[pconst_grdCfOTAndLeaveAdjustment_EmployeeID].Controls[0] as RadNumericTextBox).Text != "")
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdCfOTAndLeaveAdjustment_ForMonth].Controls[0] as RadComboBox));
                                                        }
                                                        else
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdCfOTAndLeaveAdjustment_Code].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdCfOTAndLeaveAdjustment_Employee].Controls[0] as TextBox));
                                                            }
                                                        }
                                                    }
                                                    Session["grdCfOTAndLeaveAdjustment_Row"] = null;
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

            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdCfOTAndLeaveAdjustment_Row"];
            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });

                ViewState["ImageButtonClicked"] = true;
                e1 = (GridItemEventArgs)Session["grdCfOTAndLeaveAdjustment_Row"];
            }
        }

        protected void cmbType_SelectedIndexChanged(object o, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (Convert.ToInt32(cmbType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.Auto_HR_TCfOTAndLeaveAdjustment_CFOT))
            {
                cmbAttendanceType.SelectedValue = "1";
                cmbAttendanceType.Enabled = false;
                ViewState["TypeID"] = 1;
            }
            else if (Convert.ToInt32(cmbType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.Auto_HR_TCfOTAndLeaveAdjustment_Leave))
            {
                ViewState["TypeID"] = 2;
                cmbAttendanceType.Enabled = true;
            }
            else
            {
                ViewState["TypeID"] = 0;
            }
            if (grdCfOTAndLeaveAdjustment.Items.Count > 0)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_cmbType"] = true;
                return;
            }
            txtEmployee.Text = "";
            txtEmployeeDescription.Text = "";
            hdfEmployeeID.Value = "";
            GridColumnChange();
            lblMessage.Text = "";
            ViewState["ConfirmationPostBack_cmbType"] = true;
        }
        protected void cmbAttendanceType_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (grdCfOTAndLeaveAdjustment.Items.Count > 0)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_cmbType"] = true;
                return;
            }
            txtEmployee.Text = "";
            txtEmployeeDescription.Text = "";
            hdfEmployeeID.Value = "";
            GridColumnChange();
            lblMessage.Text = "";
            ViewState["ConfirmationPostBack_cmbType"] = true;
            GridColumnChange();
        }
        protected void dsForMonthID_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsForMonthID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_HR_TCfOTAndLeaveAdjustment_Month, BL_Common.Common.Enum_SoftwareSubComponent.HR_TCfOTAndLeaveAdjustment, 1, true);
        }

        protected void txtEmployeeCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

            DataRow My_DataRow;

            if (Convert.ToInt32(cmbType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.Auto_HR_TCfOTAndLeaveAdjustment_CFOT))
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtEmployee.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployee.ID, out My_DataRow,
                   (byte)BL_Common.Common.Enum_SituationID.Eighteen, 0, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? "0" : hdfOrganizationUnitID.Value)
                   , objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID
                   );
            }
            else
            {
                if (cmbAttendanceType.SelectedValue == "1")
                {
                    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdCfOTAndLeaveAdjustment_Code.ToString()), out My_DataRow,
                     (byte)BL_Common.Common.Enum_SituationID.Six, 0, 0, objLogin_Information.LoginOrganizationUnitID
                     , objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID
                   );
                }
                else
                {
                    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdCfOTAndLeaveAdjustment_Code.ToString()), out My_DataRow,
                         (byte)BL_Common.Common.Enum_SituationID.Seven, 0, 0, objLogin_Information.LoginOrganizationUnitID
                         , objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID
                       );
                }
            }

            (varGridEditableItem[pconst_grdCfOTAndLeaveAdjustment_EmployeeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdCfOTAndLeaveAdjustment_Code].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdCfOTAndLeaveAdjustment_Employee].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;

            if ((varGridEditableItem[pconst_grdCfOTAndLeaveAdjustment_EmployeeID].Controls[0] as RadNumericTextBox).Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdCfOTAndLeaveAdjustment_Code].Controls[0] as TextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdCfOTAndLeaveAdjustment_ForMonth].Controls[0] as RadComboBox));
            }
        }

        private void GridColumnChange()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (Convert.ToByte(cmbAttendanceType.SelectedValue) == 1)
            {
                grdCfOTAndLeaveAdjustment.Columns[pconst_grdCfOTAndLeaveAdjustment_ColIndex_Hrs].UniqueName = pconst_grdCfOTAndLeaveAdjustment_Hrs_Comp;
                grdCfOTAndLeaveAdjustment.Columns[pconst_grdCfOTAndLeaveAdjustment_ColIndex_Days].UniqueName = pconst_grdCfOTAndLeaveAdjustment_Days;
            }
            else if (Convert.ToByte(cmbAttendanceType.SelectedValue) == 2)
            {
                grdCfOTAndLeaveAdjustment.Columns[pconst_grdCfOTAndLeaveAdjustment_ColIndex_Hrs].UniqueName = pconst_grdCfOTAndLeaveAdjustment_Hrs;
                grdCfOTAndLeaveAdjustment.Columns[pconst_grdCfOTAndLeaveAdjustment_ColIndex_Days].UniqueName = pconst_grdCfOTAndLeaveAdjustment_Days_Comp;
            }

            if (Convert.ToByte(cmbAttendanceType.SelectedValue) == 1)
            {
                grdCfOTAndLeaveAdjustment.MasterTableView.GetColumn(pconst_grdCfOTAndLeaveAdjustment_BalanceHrs).Visible = true;
                (grdCfOTAndLeaveAdjustment.MasterTableView.GetColumn(pconst_grdCfOTAndLeaveAdjustment_BalanceHrs) as GridBoundColumn).ReadOnly = false;

                grdCfOTAndLeaveAdjustment.MasterTableView.GetColumn(pconst_grdCfOTAndLeaveAdjustment_BalanceMins).Visible = true;
                (grdCfOTAndLeaveAdjustment.MasterTableView.GetColumn(pconst_grdCfOTAndLeaveAdjustment_BalanceMins) as GridBoundColumn).ReadOnly = false;

                grdCfOTAndLeaveAdjustment.MasterTableView.GetColumn(pconst_grdCfOTAndLeaveAdjustment_BalanceDays).Visible = false;
                (grdCfOTAndLeaveAdjustment.MasterTableView.GetColumn(pconst_grdCfOTAndLeaveAdjustment_BalanceDays) as GridBoundColumn).ReadOnly = true;


                grdCfOTAndLeaveAdjustment.MasterTableView.GetColumn(pconst_grdCfOTAndLeaveAdjustment_Hrs_Comp).Visible = true;
                (grdCfOTAndLeaveAdjustment.MasterTableView.GetColumn(pconst_grdCfOTAndLeaveAdjustment_Hrs_Comp) as GridBoundColumn).ReadOnly = false;

                grdCfOTAndLeaveAdjustment.MasterTableView.GetColumn(pconst_grdCfOTAndLeaveAdjustment_Mins).Visible = true;
                (grdCfOTAndLeaveAdjustment.MasterTableView.GetColumn(pconst_grdCfOTAndLeaveAdjustment_Mins) as GridBoundColumn).ReadOnly = false;

                grdCfOTAndLeaveAdjustment.MasterTableView.GetColumn(pconst_grdCfOTAndLeaveAdjustment_Days).Visible = false;
                (grdCfOTAndLeaveAdjustment.MasterTableView.GetColumn(pconst_grdCfOTAndLeaveAdjustment_Days) as GridBoundColumn).ReadOnly = true;
            }
            else if (Convert.ToByte(cmbAttendanceType.SelectedValue) == 2)
            {
                grdCfOTAndLeaveAdjustment.MasterTableView.GetColumn(pconst_grdCfOTAndLeaveAdjustment_BalanceHrs).Visible = false;
                (grdCfOTAndLeaveAdjustment.MasterTableView.GetColumn(pconst_grdCfOTAndLeaveAdjustment_BalanceHrs) as GridBoundColumn).ReadOnly = true;

                grdCfOTAndLeaveAdjustment.MasterTableView.GetColumn(pconst_grdCfOTAndLeaveAdjustment_BalanceMins).Visible = false;
                (grdCfOTAndLeaveAdjustment.MasterTableView.GetColumn(pconst_grdCfOTAndLeaveAdjustment_BalanceMins) as GridBoundColumn).ReadOnly = true;

                grdCfOTAndLeaveAdjustment.MasterTableView.GetColumn(pconst_grdCfOTAndLeaveAdjustment_BalanceDays).Visible = true;
                (grdCfOTAndLeaveAdjustment.MasterTableView.GetColumn(pconst_grdCfOTAndLeaveAdjustment_BalanceDays) as GridBoundColumn).ReadOnly = false;


                grdCfOTAndLeaveAdjustment.MasterTableView.GetColumn(pconst_grdCfOTAndLeaveAdjustment_Hrs).Visible = false;
                (grdCfOTAndLeaveAdjustment.MasterTableView.GetColumn(pconst_grdCfOTAndLeaveAdjustment_Hrs) as GridBoundColumn).ReadOnly = true;

                grdCfOTAndLeaveAdjustment.MasterTableView.GetColumn(pconst_grdCfOTAndLeaveAdjustment_Mins).Visible = false;
                (grdCfOTAndLeaveAdjustment.MasterTableView.GetColumn(pconst_grdCfOTAndLeaveAdjustment_Mins) as GridBoundColumn).ReadOnly = true;

                grdCfOTAndLeaveAdjustment.MasterTableView.GetColumn(pconst_grdCfOTAndLeaveAdjustment_Days_Comp).Visible = true;
                (grdCfOTAndLeaveAdjustment.MasterTableView.GetColumn(pconst_grdCfOTAndLeaveAdjustment_Days_Comp) as GridBoundColumn).ReadOnly = false;
            }
            grdCfOTAndLeaveAdjustment.Rebind();
        }

        protected void btnSearchComponent_Click1(object sender, EventArgs e)
        {
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdCfOTAndLeaveAdjustment_Row"];
            ViewState["ImageButtonClicked"] = true;

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee))
                {
                    txtEmployeeCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdCfOTAndLeaveAdjustment_Code].Controls[0] as TextBox), e);
                }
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
            WS_MetaCube.WS_HR objWS_HR = new WS_MetaCube.WS_HR();
            objWS_HR = new WS_MetaCube.WS_HR();

            int varTypeID = 0;
            int varAttendanceTypeID = 0;

            varTypeID = Convert.ToInt32(ViewState["TypeID"]);


            varAttendanceTypeID = Convert.ToInt32(cmbAttendanceType.SelectedValue);
            DataSet ds = new DataSet();
            GridEditableItem item = (sender as RadComboBox).NamingContainer as GridEditableItem;

            int varEmployeeID = Convert.ToInt32((item[pconst_grdCfOTAndLeaveAdjustment_EmployeeID].Controls[0] as RadNumericTextBox).Text);
            ds = objWS_HR.Get_CfOtAndLeaveAdjustment_Balance(varEmployeeID, varTypeID, varAttendanceTypeID, 0);
            if (ds != null)
            {
                if (ds.Tables[0].Rows.Count > 0)
                {
                    if (varAttendanceTypeID == 1) //hrly
                    {
                        if (Convert.ToInt32(ds.Tables[0].Rows[0]["BalanceHrs"]) <= 0 && Convert.ToInt32(ds.Tables[0].Rows[0]["BalanceHrs"]) <= 0)
                        {
                            (item[pconst_grdCfOTAndLeaveAdjustment_EmployeeID].Controls[0] as RadNumericTextBox).Text = "";
                            (item[pconst_grdCfOTAndLeaveAdjustment_Code].Controls[0] as TextBox).Text = "";
                            (item[pconst_grdCfOTAndLeaveAdjustment_Employee].Controls[0] as TextBox).Text = "";

                            (item[pconst_grdCfOTAndLeaveAdjustment_ForMonth].Controls[0] as RadComboBox).SelectedValue = "0";

                            (item[pconst_grdCfOTAndLeaveAdjustment_BalanceHrs].Controls[0] as RadNumericTextBox).Text = "0";
                            (item[pconst_grdCfOTAndLeaveAdjustment_BalanceMins].Controls[0] as RadNumericTextBox).Text = "0";
                            (item[pconst_grdCfOTAndLeaveAdjustment_BalanceDays].Controls[0] as RadNumericTextBox).Text = "0";


                            ajxmngr.Alert("Available balance hours and minutes not available");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdCfOTAndLeaveAdjustment_Code].Controls[0] as TextBox));
                            return;
                        }
                        (item[pconst_grdCfOTAndLeaveAdjustment_BalanceHrs].Controls[0] as RadNumericTextBox).Text = ds.Tables[0].Rows[0]["BalanceHrs"].ToString();
                        (item[pconst_grdCfOTAndLeaveAdjustment_BalanceMins].Controls[0] as RadNumericTextBox).Text = ds.Tables[0].Rows[0]["BalanceMins"].ToString();
                        (item[pconst_grdCfOTAndLeaveAdjustment_BalanceDays].Controls[0] as RadNumericTextBox).Text = "0";


                    }
                    else if (varAttendanceTypeID == 2) //day
                    {
                        if (Convert.ToDecimal(ds.Tables[0].Rows[0]["BalanceDays"]) <= 0)
                        {
                            (item[pconst_grdCfOTAndLeaveAdjustment_EmployeeID].Controls[0] as RadNumericTextBox).Text = "";
                            (item[pconst_grdCfOTAndLeaveAdjustment_Code].Controls[0] as TextBox).Text = "";
                            (item[pconst_grdCfOTAndLeaveAdjustment_Employee].Controls[0] as TextBox).Text = "";

                            (item[pconst_grdCfOTAndLeaveAdjustment_ForMonth].Controls[0] as RadComboBox).SelectedValue = "0";

                            (item[pconst_grdCfOTAndLeaveAdjustment_BalanceHrs].Controls[0] as RadNumericTextBox).Text = "0";
                            (item[pconst_grdCfOTAndLeaveAdjustment_BalanceMins].Controls[0] as RadNumericTextBox).Text = "0";
                            (item[pconst_grdCfOTAndLeaveAdjustment_BalanceDays].Controls[0] as RadNumericTextBox).Text = "0";

                            ajxmngr.Alert("Available balance days not available");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdCfOTAndLeaveAdjustment_Code].Controls[0] as TextBox));

                            return;
                        }

                        (item[pconst_grdCfOTAndLeaveAdjustment_BalanceHrs].Controls[0] as RadNumericTextBox).Text = "0";
                        (item[pconst_grdCfOTAndLeaveAdjustment_BalanceMins].Controls[0] as RadNumericTextBox).Text = "0";
                        (item[pconst_grdCfOTAndLeaveAdjustment_BalanceDays].Controls[0] as RadNumericTextBox).Text = ds.Tables[0].Rows[0]["BalanceDays"].ToString();


                    }
                }
                else
                {

                    (item[pconst_grdCfOTAndLeaveAdjustment_EmployeeID].Controls[0] as RadNumericTextBox).Text = "";
                    (item[pconst_grdCfOTAndLeaveAdjustment_Code].Controls[0] as TextBox).Text = "";
                    (item[pconst_grdCfOTAndLeaveAdjustment_Employee].Controls[0] as TextBox).Text = "";

                    (item[pconst_grdCfOTAndLeaveAdjustment_ForMonth].Controls[0] as RadComboBox).SelectedValue = "0";

                    (item[pconst_grdCfOTAndLeaveAdjustment_BalanceHrs].Controls[0] as RadNumericTextBox).Text = "0";
                    (item[pconst_grdCfOTAndLeaveAdjustment_BalanceMins].Controls[0] as RadNumericTextBox).Text = "0";
                    (item[pconst_grdCfOTAndLeaveAdjustment_BalanceDays].Controls[0] as RadNumericTextBox).Text = "0";

                    ajxmngr.Alert("Unable to find details, Kindly contact to administrator.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdCfOTAndLeaveAdjustment_Code].Controls[0] as TextBox));


                }
            }
            else
            {
                (item[pconst_grdCfOTAndLeaveAdjustment_EmployeeID].Controls[0] as RadNumericTextBox).Text = "";
                (item[pconst_grdCfOTAndLeaveAdjustment_Code].Controls[0] as TextBox).Text = "";
                (item[pconst_grdCfOTAndLeaveAdjustment_Employee].Controls[0] as TextBox).Text = "";

                (item[pconst_grdCfOTAndLeaveAdjustment_ForMonth].Controls[0] as RadComboBox).SelectedValue = "0";

                (item[pconst_grdCfOTAndLeaveAdjustment_BalanceHrs].Controls[0] as RadNumericTextBox).Text = "0";
                (item[pconst_grdCfOTAndLeaveAdjustment_BalanceMins].Controls[0] as RadNumericTextBox).Text = "0";
                (item[pconst_grdCfOTAndLeaveAdjustment_BalanceDays].Controls[0] as RadNumericTextBox).Text = "0";
                ajxmngr.Alert("Unable to find details, Kindly contact to administrator.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdCfOTAndLeaveAdjustment_Code].Controls[0] as TextBox));
            }
        }


    }
}