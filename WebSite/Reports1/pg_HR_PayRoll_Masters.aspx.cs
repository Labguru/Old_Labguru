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
using CrystalDecisions.CrystalReports.Engine;

namespace DentaSoft.Reports
{
    public partial class pg_HR_PayRoll_Masters : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_PP_MCustomerRequestType = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        WS_DentaSoft.WS_Reports objWS_Report;

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_Report = new WS_DentaSoft.WS_Reports();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                    SQL_MyScreenInitialInformation_DataSet = objWS_Report.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.HR_PayRoll_Masters);
                    Session["RPT_HR_Report_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Fill_Combo();
                    Set_Default_Value_In_Controls();
                    ViewState["ExportToExcel"] = 0;
                    cmbDepartment_SelectedIndexChanged(null, null);
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();


                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }

            }
        }
        #region Fill_Combo

        private void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReportType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_LabTechnicianPerformance_Report, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.HR_PayRoll_Masters), objLogin_Information.LoginRoleID, 0);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbMonth, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_Last12Month_Including_Current, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbYear, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Year, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCategory, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCategory, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCategory, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCategory, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 1, 0, 0);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSubCategory, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MSubCategory, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 2, 1, 0);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSubCategory1, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_EmployeeSubcategory1, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 0, 0, 0);
            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSubCategory, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MSubCategory, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbGender, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_Gender, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbMaritalStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_MaritalStatus, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbShift, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MShift, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 2);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDepartment, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MDepartment, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbMonthYear, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.HR_Track_Pay_Slip, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 2);


            cmbReportType.Items.Insert(0, new RadComboBoxItem("", BL_Common.Common.Const_Zero_Value_In_String_DataType));
            cmbReportType.SelectedValue = "0";
        }

        #endregion

        protected void cmbDepartment_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cmbDepartment.SelectedValue != "0")
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCurrentProcess, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProcess, BL_Common.Common.Enum_ComboListType.Clt_Boundid, cmbDepartment.SelectedValue, 0);//rupesh
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrentProcess);
            }
            else
            {
                cmbCurrentProcess.SelectedValue = "0";
                cmbCurrentProcess.Items.Clear();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDepartment);
            }
        }

        private void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployeeCode, txtEmployeeCode.ID, imgbtnDeliveryBoyEMP.ID, "", 0, "");

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnitCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtDesignation, txtDesignation.ID, imgbtnDesignation.ID, "", 0, "", Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_Designation));
            BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, hlnkHelp);
        }
        protected void imgbtnDesignation_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDesignation_TextChanged(sender, e);
        }
        protected void txtDesignation_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtDesignation.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDesignation.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_Designation, 1, 1, 0, txtDesignation.Text, 0, 1, 0);
            ViewState["ImageButtonClicked"] = false;
            hdfDesignationID.Value = My_DataRow["ID"].ToString();
            txtDesignation.Text = My_DataRow["Code"].ToString();
            txtDesignationdescription.Text = My_DataRow["Description"].ToString();

            if (hdfDesignationID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDesignation);
            }
        }
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();

            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });

            switch (Convert.ToInt16(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer);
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

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch:
                                    {
                                        if (varSearchComponent[2].ToString() == txtEmployeeCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfEmplyeeID);
                                            varControlArrayList.Add(txtEmployeeCode);
                                            varControlArrayList.Add(txtEmployee);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);
                                            if (hdfEmplyeeID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                    {
                                        if (varSearchComponent[2].ToString() == txtEmployeeCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfEmplyeeID);
                                            varControlArrayList.Add(txtEmployeeCode);
                                            varControlArrayList.Add(txtEmployee);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfEmplyeeID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype:
                                    {
                                        if (varSearchComponent[2].ToString() == txtDesignation.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfDesignationID);
                                            varControlArrayList.Add(txtDesignation);
                                            varControlArrayList.Add(txtDesignationdescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                            if (hdfDesignationID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDesignation);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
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
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReportType);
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
                    break;
            }
        }

        protected void btnPdf_Click(object sender, EventArgs e)
        {
            grdPayRoleReport.ExportSettings.ExportOnlyData = true;
            grdPayRoleReport.ExportSettings.IgnorePaging = true;
            grdPayRoleReport.ExportSettings.OpenInNewWindow = true;
            grdPayRoleReport.DataSource = (ViewState["PayRoleReport"] as DataTable);
            grdPayRoleReport.DataBind();
            grdPayRoleReport.MasterTableView.ExportToPdf();
        }
        protected void grdPayRoleReport_PreRender(object source, EventArgs e)
        {

        }

        protected void grdPayRoleReport_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdPayRoleReport.DataSource = (ViewState["PayRoleReport"] as DataSet).Tables[0];
            }
        }

        protected void btnPdf1_Click(object sender, EventArgs e)
        {
            grdPayRoleReport.ExportSettings.ExportOnlyData = true;
            grdPayRoleReport.ExportSettings.IgnorePaging = true;
            grdPayRoleReport.ExportSettings.OpenInNewWindow = true;
            grdPayRoleReport.DataSource = (ViewState["PayRoleReport"] as DataTable);
            grdPayRoleReport.DataBind();
            grdPayRoleReport.MasterTableView.ExportToPdf();
        }


        protected void imgbtnItemCategory_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
        }


        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);


            objWS_Report = new WS_DentaSoft.WS_Reports();
            DataSet ds = new DataSet();

            if (Convert.ToInt32(cmbReportType.SelectedValue == "" ? "0" : cmbReportType.SelectedValue) == 0)
            {
                ajxmngr.Alert("Please Select Report Type.. !");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReportType);
                return;
            }

            if (Convert.ToInt32(cmbReportType.SelectedValue == "" ? "0" : cmbReportType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.HR_PayRoll_PAP)) //14014
            {
                if (Convert.ToString(cmbMonthYear.SelectedValue == "" ? "" : cmbMonthYear.SelectedValue) == "")
                {
                    ajxmngr.Alert("Please Select Month & Year.. !");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbMonthYear);
                    return;
                }
            }
            else if (Convert.ToInt32(cmbReportType.SelectedValue == "" ? "0" : cmbReportType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.HR_PayRoll_Employee)) //14016)
            {

            }
            else
            {
                if (dtpFromDate.SelectedDate == null)
                {
                    ajxmngr.Alert("Please Provide From Date.. !");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpFromDate);
                    return;
                }
                else if (dtpToDate.SelectedDate == null)
                {
                    ajxmngr.Alert("Please Provide To Date.. !");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpToDate);
                    return;
                }
            }

            ds = objWS_Report.HR_PayRoll_Masters
                (
                Convert.ToInt32(cmbReportType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReportType.SelectedValue),
                Convert.ToInt32(hdfEmplyeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmplyeeID.Value),
                Convert.ToInt32(cmbCategory.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCategory.SelectedValue),
                Convert.ToInt32(cmbSubCategory.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSubCategory.SelectedValue),
                Convert.ToInt32(cmbGender.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbGender.SelectedValue),
                Convert.ToInt32(cmbMaritalStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbMaritalStatus.SelectedValue),
                Convert.ToInt32(cmbShift.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbShift.SelectedValue),
                Convert.ToInt32(cmbDepartment.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDepartment.SelectedValue),
                Convert.ToInt32(cmbCurrentProcess.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrentProcess.SelectedValue),
                Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                Convert.ToInt32(hdfDesignationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDesignationID.Value),
               Convert.ToByte(chkShowWorkingEmp.Checked), Convert.ToInt32(cmbSubCategory1.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSubCategory1.SelectedValue),
               Convert.ToDateTime(dtpFromDate.SelectedDate == null ? objLogin_Information.NullDate : dtpFromDate.SelectedDate),
               Convert.ToDateTime(dtpToDate.SelectedDate == null ? objLogin_Information.NullDate : dtpToDate.SelectedDate),
               Convert.ToString(cmbMonthYear.SelectedValue == "" ? "" : cmbMonthYear.SelectedValue),
               objLogin_Information.LoginCompanyID, objLogin_Information.LoginUserID
               );

            //if ( (bool)ViewState["ExportToExcel"] == true)
            //{
            //    export(ds);
            //}
            //else
            //{
            //    grdPayRoleReport.DataSource = ds;
            //    grdPayRoleReport.DataBind();
            //    ViewState["PayRoleReport"] = ds;
            //    grdPayRoleReport.VirtualItemCount = (ViewState["PayRoleReport"] as DataSet).Tables[0].Rows.Count;
            //    grdPayRoleReport.Rebind();
            //}
            if (ds != null && ds.Tables.Count != 0)
            {
                if (ds.Tables.Count != 0 || ds.Tables[0].Rows.Count != 0)
                {
                    grdPayRoleReport.DataSource = ds;
                    grdPayRoleReport.DataBind();
                    ViewState["PayRoleReport"] = ds;
                    grdPayRoleReport.VirtualItemCount = (ViewState["PayRoleReport"] as DataSet).Tables[0].Rows.Count;
                    grdPayRoleReport.Rebind();

                    Session["PayRole"] = ds;
                }
                else
                {
                    ajxmngr.Alert("No Record Found.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else
            {
                ajxmngr.Alert("No Record Found.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
            }

            //if (ds.Tables[0].Rows.Count == 0)
            //{
            //    ajxmngr.Alert("No Record Found.");
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
            //}
        }

        #region Clear_Page_Control

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
            }
        }

        private void Clear_Page_Control()
        {
            try
            {
                ViewState["ExportToExcel"] = false;
                chkExport.Checked = false;
                cmbReportType.SelectedValue = "0";
                hdfEmplyeeID.Value = "";
                txtEmployeeCode.Text = "";
                txtEmployee.Text = "";

                cmbMonth.SelectedValue = "0";
                cmbCategory.SelectedValue = "0";
                cmbSubCategory.SelectedValue = "0";
                cmbGender.SelectedValue = "0";
                cmbMaritalStatus.SelectedValue = "0";
                cmbShift.SelectedValue = "0";
                cmbCurrentProcess.SelectedValue = "0";
                cmbCurrentProcess.Items.Clear();
                cmbDepartment.SelectedValue = "0";
                txtDesignation.Text = "";
                txtDesignationdescription.Text = "";
                hdfDesignationID.Value = "";
                cmbSubCategory.SelectedValue = "0";
                cmbSubCategory.Items.Clear();
                cmbSubCategory1.SelectedValue = "0";
                cmbSubCategory1.Items.Clear();

                grdPayRoleReport.DataSource = null;
                grdPayRoleReport.DataBind();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                {
                    hdfOrganizationUnitID.Value = "";
                    txtOrganizationUnitCode.Text = "";
                    txtOrganizationUnit.Text = "";
                    txtOrganizationUnitCode.ReadOnly = false;
                    imgbtnOrganizationUnitCode.Enabled = true;
                }

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReportType);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }
        #endregion

        protected void txtEmployeeCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtEmployeeCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode.ID, out My_DataRow,
              (byte)BL_Common.Common.Enum_SituationID.Ten, 0, 0,Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? "0" : hdfOrganizationUnitID.Value),
                 objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID); //2 new parameter added by rupesh

            ViewState["ImageButtonClicked"] = false;
            hdfEmplyeeID.Value = My_DataRow["ID"].ToString();
            txtEmployeeCode.Text = My_DataRow["Code"].ToString();
            txtEmployee.Text = My_DataRow["Description"].ToString();

            if (hdfEmplyeeID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCategory);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
            }
        }

        protected void imgbtnDeliveryBoyEMP_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtEmployeeCode_TextChanged(sender, e);
        }

        protected void grdPayRoleReport_ColumnCreated(object sender, GridColumnCreatedEventArgs e)
        {
            foreach (GridBoundColumn col in grdPayRoleReport.MasterTableView.AutoGeneratedColumns)
            {
                if (Convert.ToInt32(cmbReportType.SelectedValue == "" ? "0" : cmbReportType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.HR_PayRoll_PAP))
                {
                    if (col.UniqueName == "Employee Code" || col.UniqueName == "DOB" || col.UniqueName == "Department" || col.UniqueName == "Process" || col.UniqueName == "Employee"
                        || col.UniqueName == "Gender" || col.UniqueName == "Work Location")
                    {
                        //col.HeaderStyle.Width = Unit.Pixel(50);
                    }
                    else
                    {
                        col.HeaderStyle.Width = Unit.Pixel(60);
                    }
                }
            }
        }

        protected void cmbReportType_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            var now = DateTime.Now;
            var first = new DateTime(now.Year, now.Month, 1);
            //var last = first.AddMonths(1).AddDays(-1);
            var last = System.DateTime.Now;

            if (Convert.ToInt32(cmbReportType.SelectedValue == "" ? "0" : cmbReportType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.HR_PayRoll_Employee))
            {
                dtpToDate.Visible = false;
                lblToDate.Visible = false;
                lblFromDate.Visible = false;
                dtpFromDate.Visible = false;
                lblMonthYear.Visible = false;
                cmbMonthYear.Visible = false;
            }
            else if (Convert.ToInt32(cmbReportType.SelectedValue == "" ? "0" : cmbReportType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.HR_PayRoll_PAP))// 14014
            {
                dtpToDate.Visible = false;
                lblToDate.Visible = false;
                lblFromDate.Visible = false;
                dtpFromDate.Visible = false;
                lblMonthYear.Visible = true;
                cmbMonthYear.Visible = true;
            }
            else
            {
                dtpToDate.Visible = true;
                lblToDate.Visible = true;
                lblFromDate.Visible = true;
                dtpFromDate.Visible = true;
                lblMonthYear.Visible = false;
                cmbMonthYear.Visible = false;
                dtpToDate.SelectedDate = last;
                dtpFromDate.SelectedDate = first;
            }
            if (cmbReportType.SelectedValue != "0")
            {
                ViewState["ExportToExcel"] = 0;
                bool ExportToExcel = BL_Common.Form_Common_Method.Check_For_Security(Convert.ToInt16(cmbReportType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReportType.SelectedValue), objLogin_Information.LoginRoleID, BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel_SP);
                ViewState["ExportToExcel"] = ExportToExcel;
            }
            grdPayRoleReport.DataSource = "";
            grdPayRoleReport.DataBind();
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
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtOrganizationUnitCode.Text.Trim());
            hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            txtOrganizationUnit.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (hdfOrganizationUnitID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDepartment);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }
        protected void Set_Default_Value_In_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            //cmbReportType.SelectedValue = "14016";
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
        protected void grdPayRoleReport_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            grdPayRoleReport.Rebind();
        }

        protected void grdPayRoleReport_ItemCommand(object source, GridCommandEventArgs e)
        {
            grdPayRoleReport.ExportSettings.FileName = cmbReportType.SelectedItem.Text;
        }

        protected void grdPayRoleReport_ItemCreated(object sender, GridItemEventArgs e)
        {

            //Start Vivek 05.07.2019 restriction  User wise
            if (e.Item.ItemType == GridItemType.CommandItem)
            {
                if ((bool)ViewState["ExportToExcel"] == false)
                {
                    var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
                    BtnExceltoExcel.Visible = false;

                }
            }//End

        }

        protected void cmbCategory_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {

            if (cmbCategory.SelectedValue != "0")
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSubCategory, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MSubCategory, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 2, cmbCategory.SelectedValue, 0);
                cmbSubCategory1.SelectedValue = "0";
                cmbSubCategory1.Items.Clear();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSubCategory);
            }
            else
            {
                cmbSubCategory.SelectedValue = "0";
                cmbSubCategory.Items.Clear();
                cmbSubCategory1.SelectedValue = "0";
                cmbSubCategory1.Items.Clear();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCategory);
            }
        }

        protected void cmbSubCategory_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cmbSubCategory.SelectedValue != "0")
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSubCategory1, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_EmployeeSubcategory1, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 3, cmbCategory.SelectedValue, cmbSubCategory.SelectedValue);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSubCategory1);
            }
            else
            {
                cmbSubCategory1.SelectedValue = "0";
                cmbSubCategory1.Items.Clear();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSubCategory);
            }
        }
    }

}
