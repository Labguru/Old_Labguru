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
    public partial class pg_HR_SalaryStatement_Report : System.Web.UI.Page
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
                    SQL_MyScreenInitialInformation_DataSet = objWS_Report.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.HR_SalaryStatement_Report);
                    Session["RPT_HR_Report_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCalendar, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Admin_MCompanyfinancialyear, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToByte(3), Convert.ToInt32(objLogin_Information.LoginCompanyID), false);
                    cmbCalendar.SelectedValue = objLogin_Information.LoginFinancialYearID.ToString();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Fill_Combo();
                    ViewState["StatementID"] = Convert.ToInt32(Request.QueryString["StatementID"]);
                    Set_Default_Value_In_Controls();

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    cmbFromYear.SelectedValue = objLogin_Information.ServerDate.Year.ToString();
                    cmbFromMonth.SelectedValue = objLogin_Information.ServerDate.Month.ToString();
                    cmbToYear.SelectedValue = objLogin_Information.ServerDate.Year.ToString();
                    cmbToMonth.SelectedValue = objLogin_Information.ServerDate.Month.ToString();

                    if (Convert.ToInt32(ViewState["StatementID"]) == 3)
                    {
                        cmbReportType.SelectedValue = "3";
                        cmbReportType.Enabled = false;
                        lblScreenInformation.Text = "FORM 16";
                    }
                    else
                    {
                        lblScreenInformation.Text = "STATEMENTS";
                    }
                    cmbReportType_SelectedIndexChanged(null, null);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReportType);

                    grdSalaryStatementReport.Visible = false;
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
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbFromMonth, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_Last12Month_Including_Current, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbFromYear, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_CurrentYear, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCategory, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCategory, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 1, 0, 0);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbToMonth, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_Last12Month_Including_Current, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbToYear, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_CurrentYear, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
        }

        #endregion
        private void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployeeCode, txtEmployeeCode.ID, imgbtnDeliveryBoyEMP.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MDepartment, txtDepartmentCode, txtDepartmentCode.ID, imgbtnDepartment.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnitCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, hlnkHelp);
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
                                                hdfEmplyeeID.Value = "";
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
            grdSalaryStatementReport.ExportSettings.ExportOnlyData = true;
            grdSalaryStatementReport.ExportSettings.IgnorePaging = true;
            grdSalaryStatementReport.ExportSettings.OpenInNewWindow = true;
            grdSalaryStatementReport.DataSource = (ViewState["SalaryStatementReport"] as DataTable);
            grdSalaryStatementReport.DataBind();
            grdSalaryStatementReport.MasterTableView.ExportToPdf();
        }
        protected void grdSalaryStatementReport_PreRender(object source, EventArgs e)
        {

        }

        protected void grdSalaryStatementReport_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdSalaryStatementReport.DataSource = (ViewState["SalaryStatementReport"] as DataSet).Tables[0];
            }
        }

        protected void btnPdf1_Click(object sender, EventArgs e)
        {
            grdSalaryStatementReport.ExportSettings.ExportOnlyData = true;
            grdSalaryStatementReport.ExportSettings.IgnorePaging = true;
            grdSalaryStatementReport.ExportSettings.OpenInNewWindow = true;
            grdSalaryStatementReport.DataSource = (ViewState["SalaryStatementReport"] as DataTable);
            grdSalaryStatementReport.DataBind();
            grdSalaryStatementReport.MasterTableView.ExportToPdf();
        }


        protected void imgbtnItemCategory_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
        }


        protected void btnPrint_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            string varSelectedFromMonth = "", varSelectedFromYear = "", varSelectedTOMonth = "", varSelectedTOYear = "";
            int varMonth1 = Convert.ToInt32(cmbFromMonth.SelectedValue);
            varSelectedFromMonth = cmbFromMonth.SelectedItem.Text;
            varSelectedFromYear = (cmbFromMonth.Items[cmbFromMonth.SelectedIndex].FindControl("lblYear") as Label).Text;


            if (cmbFromMonth.SelectedValue == "0")
            {
                ajxmngr.Alert("Please select From Month.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbFromMonth);
                return;
            }
            if (cmbFromYear.SelectedValue == "0")
            {
                ajxmngr.Alert("Please select From Year.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbFromYear);
                return;
            }

            int varMonth2 = Convert.ToInt32(cmbToMonth.SelectedValue);
            varSelectedTOMonth = cmbToMonth.SelectedItem.Text;
            varSelectedTOYear = (cmbToMonth.Items[cmbToMonth.SelectedIndex].FindControl("lblYear") as Label).Text;
            if (cmbToMonth.SelectedValue == "0")
            {
                ajxmngr.Alert("Please select To Month.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbFromMonth);
                return;
            }
            if (cmbToYear.SelectedValue == "0")
            {
                ajxmngr.Alert("Please select To Year.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbFromYear);
                return;
            }

            objWS_Report = new WS_DentaSoft.WS_Reports();
            DataSet ds = new DataSet();


            //ds = objWS_Report.RPT_SalaryStatements_Report_Details(
            //    objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginReferenceID, objLogin_Information.LoginRoleTypeID,
            //    Convert.ToInt32(hdfDepartmentID.Value == "" ? "0" : hdfDepartmentID.Value),
            //   Convert.ToInt32(hdfEmplyeeID.Value == "" ? "0" : hdfEmplyeeID.Value), varSelectedFromMonth, varSelectedFromYear, varSelectedTOMonth, varSelectedTOYear, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? "0" : hdfOrganizationUnitID.Value), Convert.ToInt32(cmbReportType.SelectedValue == "" ? "0" : cmbReportType.SelectedValue),0, Convert.ToInt32(cmbCalendar.SelectedValue));

            if (ds.Tables.Count != 0 || ds.Tables[0].Rows.Count != 0)
            {
                grdSalaryStatementReport.DataSource = ds;
                grdSalaryStatementReport.DataBind();
                ViewState["SalaryStatementReport"] = ds;
                grdSalaryStatementReport.VirtualItemCount = (ViewState["SalaryStatementReport"] as DataSet).Tables[0].Rows.Count;
                grdSalaryStatementReport.Rebind();
            }
            else
            {
                ajxmngr.Alert("No Record Found.");
            }

            if (ds.Tables[0].Rows.Count == 0)
            {
                ajxmngr.Alert("No Record Found.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
            }
        }

        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            string varSelectedFromMonth = "", varSelectedFromYear = "", varSelectedTOMonth = "", varSelectedTOYear = "";
            int varMonth1 = Convert.ToInt32(cmbFromMonth.SelectedValue);
            varSelectedFromMonth = cmbFromMonth.SelectedItem.Text;
            varSelectedFromYear = cmbFromYear.SelectedValue;// (cmbFromMonth.Items[cmbFromMonth.SelectedIndex].FindControl("lblYear") as Label).Text;

            if (cmbReportType.SelectedValue == "0")
            {
                ajxmngr.Alert("Please select Report Type.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReportType);
                return;
            }
            if (cmbReportType.SelectedValue == "3" && hdfEmplyeeID.Value == "")
            {
                ajxmngr.Alert("Please Provide Employee.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                return;
            }
            if (cmbReportType.SelectedValue == "3" && cmbCalendar.SelectedValue == "0")
            {
                ajxmngr.Alert("Please select Financial Year.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCalendar);
                return;
            }

            if (cmbFromMonth.SelectedValue == "0")
            {
                ajxmngr.Alert("Please select From Month.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbFromMonth);
                return;
            }
            if (cmbFromYear.SelectedValue == "0")
            {
                ajxmngr.Alert("Please select From Year.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbFromYear);
                return;
            }

            int varMonth2 = Convert.ToInt32(cmbToMonth.SelectedValue);
            varSelectedTOMonth = cmbToMonth.SelectedItem.Text;
            varSelectedTOYear = cmbToYear.SelectedValue; //(cmbToMonth.Items[cmbToMonth.SelectedIndex].FindControl("lblYear") as Label).Text;
            if (cmbToMonth.SelectedValue == "0")
            {
                ajxmngr.Alert("Please select To Month.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbToMonth);
                return;
            }
            if (cmbToYear.SelectedValue == "0")
            {
                ajxmngr.Alert("Please select To Year.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbToYear);
                return;
            }

            objWS_Report = new WS_DentaSoft.WS_Reports();
            DataSet ds = new DataSet();

            try
            {
                //Salary Statement || Professional Tax
                if (Convert.ToInt32(cmbReportType.SelectedValue == "" ? "0" : cmbReportType.SelectedValue) == 1 ||
                    Convert.ToInt32(cmbReportType.SelectedValue == "" ? "0" : cmbReportType.SelectedValue) == 4 ||
                    Convert.ToInt32(cmbReportType.SelectedValue == "" ? "0" : cmbReportType.SelectedValue) == 6 ||
                    Convert.ToInt32(cmbReportType.SelectedValue == "" ? "0" : cmbReportType.SelectedValue) == 6 ||
                    Convert.ToInt32(cmbReportType.SelectedValue == "" ? "0" : cmbReportType.SelectedValue) == 7 ||
                    Convert.ToInt32(cmbReportType.SelectedValue == "" ? "0" : cmbReportType.SelectedValue) == 8 ||
                    Convert.ToInt32(cmbReportType.SelectedValue == "" ? "0" : cmbReportType.SelectedValue) == 9 ||
                    Convert.ToInt32(cmbReportType.SelectedValue == "" ? "0" : cmbReportType.SelectedValue) == 10
                    )
                {
                    ViewState["FromMonth"] = cmbFromMonth.SelectedItem.Text;
                    ViewState["FromYear"] = cmbFromYear.SelectedItem.Text;
                    grdSalaryStatementReport.Visible = true;
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();


                    SQL_MyDataSet_Detail_Information = objWS_Report.Get_SalaryStatements_Report_Details(objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginReferenceID, objLogin_Information.LoginRoleTypeID,
                                            Convert.ToInt32(hdfDepartmentID.Value == "" ? "0" : hdfDepartmentID.Value),
                                            Convert.ToInt32(hdfEmplyeeID.Value == "" ? "0" : hdfEmplyeeID.Value), varSelectedFromMonth,
                                            varSelectedFromYear, varSelectedTOMonth, varSelectedTOYear, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? "0" : hdfOrganizationUnitID.Value),
                                            Convert.ToInt32(cmbReportType.SelectedValue == "" ? "0" : cmbReportType.SelectedValue), 0, 0, Convert.ToInt32(cmbCategory.SelectedValue == "" ? "0" : cmbCategory.SelectedValue),
                                            objLogin_Information.LoginUserID);

                    if (SQL_MyDataSet_Detail_Information.Tables.Count != 0 || SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count != 0 || SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count > 0)
                    {
                        ViewState["SalaryStatementReport"] = SQL_MyDataSet_Detail_Information;
                        grdSalaryStatementReport.DataSource = SQL_MyDataSet_Detail_Information;
                        grdSalaryStatementReport.DataBind();
                        Session["SalaryStatement"] = SQL_MyDataSet_Detail_Information;
                        if (chkExport.Checked == true || SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count >= new BL_Common.Form_Common_Method().MaxRowCount(0))
                        {
                            export();
                        }

                    }
                    if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count == 0)
                    {
                        ajxmngr.Alert("No Record Found.");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                    }
                }
                if (Convert.ToInt32(cmbReportType.SelectedValue == "" ? "0" : cmbReportType.SelectedValue) == 3) //Form 16
                {

                    ReportDocument myReportDocument = new ReportDocument();
                    myReportDocument.Load(Server.MapPath(@"~/Reports1/rpt_PP_MEmployee_Form16.rpt"));
                    grdSalaryStatementReport.DataSource = null;
                    grdSalaryStatementReport.DataBind();
                    grdSalaryStatementReport.Visible = false;
                    if (objWS_Report.RPT_SalaryStatements_Report_Details(this, myReportDocument, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginReferenceID, objLogin_Information.LoginRoleTypeID,
                                            Convert.ToInt32(hdfDepartmentID.Value == "" ? "0" : hdfDepartmentID.Value),
                                            Convert.ToInt32(hdfEmplyeeID.Value == "" ? "0" : hdfEmplyeeID.Value), varSelectedFromMonth,
                                            varSelectedFromYear, varSelectedTOMonth, varSelectedTOYear, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? "0" : hdfOrganizationUnitID.Value),
                                            Convert.ToInt32(cmbReportType.SelectedValue == "" ? "0" : cmbReportType.SelectedValue), Convert.ToInt32(cmbCalendar.SelectedValue)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
                        return;
                    }
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Print_Fail]["Description"].ToString() + "\n" + ex.Message + "\n" + ex.InnerException);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
                grdSalaryStatementReport.DataSource = null;
                grdSalaryStatementReport.DataBind();
            }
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
                chkExport.Checked = false;
                cmbReportType.SelectedValue = "0";
                hdfEmplyeeID.Value = "";
                txtEmployeeCode.Text = "";
                txtEmployee.Text = "";
                txtDepartmentCode.Text = "";
                txtDepartment.Text = "";
                hdfDepartmentID.Value = "";
                cmbFromMonth.SelectedValue = "0";
                cmbToMonth.SelectedValue = "0";
                grdSalaryStatementReport.DataSource = null;
                grdSalaryStatementReport.DataBind();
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
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployeeCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode.ID, out My_DataRow);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtEmployeeCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode.ID, out My_DataRow,
              (byte)BL_Common.Common.Enum_SituationID.Ten, 0, Convert.ToInt32(hdfDepartmentID.Value == "" ? "0" : hdfDepartmentID.Value),
              Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? "0" : hdfOrganizationUnitID.Value),
               objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID //Ou
              );

            ViewState["ImageButtonClicked"] = false;
            hdfEmplyeeID.Value = My_DataRow["ID"].ToString();
            txtEmployeeCode.Text = My_DataRow["Code"].ToString();
            txtEmployee.Text = My_DataRow["Description"].ToString();

            if (hdfEmplyeeID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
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

        protected void grdSalaryStatementReport_ColumnCreated(object sender, GridColumnCreatedEventArgs e)
        {
            //if (
            //e.Column.UniqueName == "Advance Amount" ||
            //e.Column.UniqueName == "Deducting Amount" ||
            //e.Column.UniqueName == "Balance Amount" ||
            //e.Column.UniqueName == "TDS Amount" ||
            //e.Column.UniqueName == "Loan Amount" ||
            //e.Column.UniqueName == "Deducting Amount" ||
            //e.Column.UniqueName == "Interest In Percent"
            //)
            //{
            //    GridBoundColumn boundColumn = e.Column as GridBoundColumn;
            //    boundColumn.DataFormatString = "{0:f2}";
            //}
            //if (e.Column.UniqueName == "Issue Date"
            //    || e.Column.UniqueName == "Creation Date"
            //    || e.Column.UniqueName == "Modification Date"
            //    || e.Column.UniqueName == "Request Date"
            //    || e.Column.UniqueName == "Instrument Date"
            //    || e.Column.UniqueName == "Date"
            //    || e.Column.UniqueName == "Time In"
            //    || e.Column.UniqueName == "Time Out"
            //    || e.Column.UniqueName == "Total Time"
            //    || e.Column.UniqueName == "Idle Time"
            //    || e.Column.UniqueName == "Actual Working Time"
            //    || e.Column.UniqueName == "Duty Time"
            //    || e.Column.UniqueName == "Duty Hrs"
            //    || e.Column.UniqueName == "Total Working Hrs"
            //    || e.Column.UniqueName == "OT Hrs"
            //    || e.Column.UniqueName == "Actual Working Less Hrs"
            //    )
            //{
            //    GridBoundColumn boundColumn = e.Column as GridBoundColumn;
            //    boundColumn.DataFormatString = "{0:d}";
            //}

            foreach (GridBoundColumn col in grdSalaryStatementReport.MasterTableView.AutoGeneratedColumns)
            {
                if (col.UniqueName == "Employee Code")
                {
                    col.HeaderStyle.Width = Unit.Pixel(90);
                }
                if (col.UniqueName == "Name")
                {
                    col.HeaderStyle.Width = Unit.Pixel(250);
                }
                if (col.UniqueName == "Year")
                {
                    col.HeaderStyle.Width = Unit.Pixel(50);
                }
                if (col.UniqueName == "Month")
                {
                    col.HeaderStyle.Width = Unit.Pixel(50);
                }
                if (col.UniqueName == "BASIC" || col.UniqueName == "HRA" || col.UniqueName == "EDU_ALLOW" || col.UniqueName == "LTA" || col.UniqueName == "CON_ALLOW" || col.UniqueName == "MED_ALLOW" || col.UniqueName == "Gross Salary" || col.UniqueName == "EARLY SHIFT" ||
                    col.UniqueName == "NIGHT SHIFT" || col.UniqueName == "AOI" || col.UniqueName == "Incentive" || col.UniqueName == "TA" || col.UniqueName == "Salary Earned" || col.UniqueName == "PTAX" || col.UniqueName == "PF" ||
                    col.UniqueName == "ESIC" || col.UniqueName == "Advance" || col.UniqueName == "Loan" || col.UniqueName == "Loan Interest" || col.UniqueName == "SMTA" || col.UniqueName == "MLWF" || col.UniqueName == "SC" ||
                    col.UniqueName == "SL" || col.UniqueName == "TDS" || col.UniqueName == "Total Deduction" || col.UniqueName == "Net Salary")
                {
                    col.HeaderStyle.Width = Unit.Pixel(130);
                }

                if (col.UniqueName == "Catetory")
                {
                    col.FooterText = "Total";
                    col.FooterStyle.Font.Bold = true;
                }

            }
            if (e.Column.DataType.Name == "Decimal")
            {
                GridBoundColumn bndcol = (GridBoundColumn)e.Column;
                bndcol.Aggregate = GridAggregateFunction.Sum;
                bndcol.FooterText = " ";
                bndcol.FooterAggregateFormatString = "{0:n}";
                bndcol.DataFormatString = "{0:n}";
                bndcol.FooterStyle.Font.Bold = true;
            }

        }

        protected void imgbtnDepartment_Click(object sender, EventArgs e)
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
            if (hdfDepartmentID.Value != "")
            {
                hdfEmplyeeID.Value = "";
                txtEmployeeCode.Text = "";
                txtEmployee.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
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
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode_.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, (short)objLogin_Information.LoginUserID, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(objLogin_Information.LoginCompanyID), "", txtOrganizationUnitCode_.Text.Trim(), 0, 0, 0, 0, true);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtOrganizationUnitCode.Text.Trim());
            hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            txtOrganizationUnit.Text = My_DataRow["Description"].ToString();
            //hdfOUCalendarStartingDate.Value = My_DataRow["OUCalendarStartingDate"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (hdfOrganizationUnitID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReportType);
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
            cmbReportType.SelectedValue = "0";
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
        protected void grdSalaryStatementReport_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            grdSalaryStatementReport.Rebind();
        }

        protected void grdSalaryStatementReport_ItemCommand(object source, GridCommandEventArgs e)
        {
            if (cmbReportType.SelectedValue == "1")
            {
                grdSalaryStatementReport.ExportSettings.FileName = "Salary Statement";
            }
            if (cmbReportType.SelectedValue == "2")
            {
                grdSalaryStatementReport.ExportSettings.FileName = "Form 3 A";
            }
            if (cmbReportType.SelectedValue == "3")
            {
                grdSalaryStatementReport.ExportSettings.FileName = "Form 16";
            }
            if (cmbReportType.SelectedValue == "4")
            {
                grdSalaryStatementReport.ExportSettings.FileName = "Professional Tax Report_" + Convert.ToString(ViewState["FromMonth"]) + "_" + Convert.ToString(ViewState["FromYear"]);
            }
        }

        private void export()
        {
            //new export function rupesh
            DataTable dt = new DataTable();
            dt = (Session["SalaryStatement"] as DataSet).Tables[0].Copy();
            grdSalaryStatementReport_ItemCommand(null, null);
            string FileName = grdSalaryStatementReport.ExportSettings.FileName;
            string attachment = "attachment; filename=" + FileName + ".xls";



            //excel       
            HttpContext.Current.Response.Clear();
            HttpContext.Current.Response.ClearContent();
            HttpContext.Current.Response.ClearHeaders();
            HttpContext.Current.Response.Buffer = true;
            HttpContext.Current.Response.ContentType = "application/ms-excel";
            HttpContext.Current.Response.Write(@"<!DOCTYPE HTML PUBLIC ""-//W3C//DTD HTML 4.0 Transitional//EN"">");
            HttpContext.Current.Response.AddHeader("content-disposition", attachment);
            HttpContext.Current.Response.Charset = "utf-8";
            HttpContext.Current.Response.ContentEncoding = System.Text.Encoding.GetEncoding("windows-1250");

            //sets font
            HttpContext.Current.Response.Write("<font style='font-size:10.0pt; font-family:Calibri;'>");
            HttpContext.Current.Response.Write("<BR><BR><BR>");
            //sets the table border, cell spacing, border color, font of the text, background, foreground, font height
            HttpContext.Current.Response.Write("<Table border='1' bgColor='#ffffff' " +
              "borderColor='#000000' cellSpacing='0' cellPadding='0' " +
              "style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");
            //am getting my grid's column headers
            string sTab = "";
            foreach (DataColumn dc in dt.Columns)
            {
                HttpContext.Current.Response.Write("<Td>");
                //Get column headers  and make it as bold in excel columns
                HttpContext.Current.Response.Write("<B>");
                HttpContext.Current.Response.Write(sTab + dc.ColumnName);
                sTab = "\t";
                HttpContext.Current.Response.Write("</B>");
                HttpContext.Current.Response.Write("</Td>");
            }

            HttpContext.Current.Response.Write("</TR>");
            int i;

            foreach (DataRow dr in dt.Rows)
            {
                //write in new row
                sTab = "";
                HttpContext.Current.Response.Write("<TR>");
                for (i = 0; i < dt.Columns.Count; i++)
                {
                    HttpContext.Current.Response.Write("<Td>");
                    HttpContext.Current.Response.Write(dr[i].ToString());
                    HttpContext.Current.Response.Write("</Td>");
                }

                HttpContext.Current.Response.Write("</TR>");
            }
            HttpContext.Current.Response.Write("</Table>");
            HttpContext.Current.Response.Write("</font>");
            HttpContext.Current.Response.Flush();
            HttpContext.Current.Response.End();
        }

        protected void cmbReportType_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (Convert.ToInt32(ViewState["StatementID"]) == 3)
            {
                if (cmbReportType.SelectedValue == "3")
                {
                    cmbFromMonth.Visible = false;
                    lblFromMonth.Visible = false;
                    lblFromYear.Visible = false;
                    cmbFromYear.Visible = false;
                    lblToMonth.Visible = false;
                    lblToYear.Visible = false;
                    cmbToMonth.Visible = false;
                    cmbToYear.Visible = false;
                    btnForm16.Visible = true;
                    cmbCategory.Visible = false;
                    lblCategory.Visible = false;
                    lblDepartment.Visible = false;
                    txtDepartment.Visible = false;
                    imgbtnDepartment.Visible = false;
                    txtDepartmentCode.Visible = false;
                    chkExport.Visible = false;
                    btnGetDetail.Visible = false;
                    cmbReportType.Items.FindItemByText("Form 16").Visible = true;
                }
            }
            else
            {
                cmbFromMonth.Visible = true;
                lblFromMonth.Visible = true;
                lblFromYear.Visible = true;
                cmbFromYear.Visible = true;
                lblToMonth.Visible = true;
                lblToYear.Visible = true;
                cmbToMonth.Visible = true;
                cmbToYear.Visible = true;
                cmbCategory.Visible = true;
                lblCategory.Visible = true;
                lblDepartment.Visible = true;
                txtDepartment.Visible = true;
                imgbtnDepartment.Visible = true;
                txtDepartmentCode.Visible = true;
                chkExport.Visible = true;
                btnForm16.Visible = false;
                btnGetDetail.Visible = true;
                cmbReportType.Enabled = true;
                cmbReportType.Items.FindItemByText("Form 16").Visible = false;
            }
        }

        protected void btnForm16_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            string varSelectedFromMonth = "", varSelectedFromYear = "", varSelectedTOMonth = "", varSelectedTOYear = "";
            int varMonth1 = Convert.ToInt32(cmbFromMonth.SelectedValue);
            varSelectedFromMonth = cmbFromMonth.SelectedItem.Text;
            varSelectedFromYear = cmbFromYear.SelectedValue;

            int varMonth2 = Convert.ToInt32(cmbToMonth.SelectedValue);
            varSelectedTOMonth = cmbToMonth.SelectedItem.Text;
            varSelectedTOYear = (cmbToMonth.Items[cmbToMonth.SelectedIndex].FindControl("lblYear") as Label).Text;

            if (cmbReportType.SelectedValue == "3" && hdfEmplyeeID.Value == "")
            {
                ajxmngr.Alert("Please Provide Employee.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                return;
            }
            objWS_Report = new WS_DentaSoft.WS_Reports();
            DataSet ds = new DataSet();
            try
            {
                if (Convert.ToInt32(cmbReportType.SelectedValue == "" ? "0" : cmbReportType.SelectedValue) == 3) //Form 16
                {
                    ReportDocument myReportDocument = new ReportDocument();
                    myReportDocument.Load(Server.MapPath(@"~/Reports1/rpt_PP_MEmployee_Form16.rpt"));
                    grdSalaryStatementReport.DataSource = null;
                    grdSalaryStatementReport.DataBind();
                    grdSalaryStatementReport.Visible = false;
                    if (objWS_Report.RPT_SalaryStatements_Report_Details(this, myReportDocument, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginReferenceID, objLogin_Information.LoginRoleTypeID,
                                            Convert.ToInt32(hdfDepartmentID.Value == "" ? "0" : hdfDepartmentID.Value),
                                            Convert.ToInt32(hdfEmplyeeID.Value == "" ? "0" : hdfEmplyeeID.Value), varSelectedFromMonth,
                                            varSelectedFromYear, varSelectedTOMonth, varSelectedTOYear, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? "0" : hdfOrganizationUnitID.Value),
                                            Convert.ToInt32(cmbReportType.SelectedValue == "" ? "0" : cmbReportType.SelectedValue), Convert.ToInt32(cmbCalendar.SelectedValue)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Print_Fail]["Description"].ToString() + "\n" + ex.Message + "\n" + ex.InnerException);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
            }

        }

        protected void grdSalaryStatementReport_ItemCreated(object sender, GridItemEventArgs e)
        {
            //Below code has been added by Amit on 29-07-2019 to restrict Export to Excel based on User access..
            if (e.Item.ItemType == GridItemType.CommandItem)
            {
                try
                {
                    if (Convert.ToBoolean((Session["RPT_HR_Report_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                    {
                        var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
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
