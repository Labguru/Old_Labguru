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
using CrystalDecisions.CrystalReports.Engine;
using OfficeOpenXml;
using System.Web.Services;
using Newtonsoft.Json;


namespace DentaSoft.Reports1
{
    public partial class pg_rpt_pp_LabguruReports_New : System.Web.UI.Page
    {
        #region Varible_Declaration
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        #endregion

        #region Fill_Combo

        private void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbJobtype, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SoftwareSubcomponent_usage, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.JobEntry_Type, false, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDuration, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_JobEntryRegister, objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDeliveryMode, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_ReceivingMode, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbThirdPartylab, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MThirdPartyLab, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginOrganizationUnitID);

        }

        #endregion

        #region Set_Duration_Information

        public void Set_Duration_Information(bool varSetOptionButtonValue)
        {
            if (varSetOptionButtonValue == true)
            {
                optDuration.Checked = true;
                cmbDuration.Enabled = true;
                cmbDuration.SelectedValue = Convert.ToString(BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration));

                optCustomRange.Checked = false;
                dtpStartingDate.SelectedDate = null;
                dtpEndingDate.SelectedDate = null;
                dtpStartingDate.Enabled = false;
                dtpEndingDate.Enabled = false;
            }
            if (optDuration.Checked == true)
            {
                cmbDuration.Enabled = true;

                DateTime varStartDate, varEndDate;
                BL_Common.Form_Common_Method.Get_StartAndEndDate(Session, Convert.ToByte(cmbDuration.SelectedValue), out varStartDate, out varEndDate);
                dtpStartingDate.SelectedDate = varStartDate;
                dtpEndingDate.SelectedDate = varEndDate;

                dtpStartingDate.Enabled = false;
                dtpEndingDate.Enabled = false;

                if (cmbDuration.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    dtpStartingDate.SelectedDate = null;
                    dtpEndingDate.SelectedDate = null;
                }
            }
            if (optCustomRange.Checked == true)
            {
                dtpStartingDate.Enabled = true;
                dtpEndingDate.Enabled = true;
                cmbDuration.Enabled = false;
                cmbDuration.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            }
        }

        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                cmbThirdPartylab.SelectedValue = "";
                cmbState.SelectedValue = "0";
                cmbCustomerArea.SelectedValue = "0";
                cmbCity.SelectedValue = "0";
                cmbStation.SelectedValue = "0";
                chkExport.Checked = false;
                hdfCustomerOfficeID.Value = "";
                txtCustomerOfficeCode.Text = "";
                txtCustomerOffice.Text = "";

                hdfParentCustomerID.Value = "";
                txtParentCustomerCode.Text = "";
                txtParentDescription.Text = "";

                hdfCustomerID.Value = "";
                txtCustomerCode.Text = "";
                txtCustomerDescription.Text = "";

                hdfRefCustomerID.Value = "";
                txtRefCustomerCode.Text = "";
                txtRefCustomer.Text = "";
                txtDoctorCode.Text = "";

                txtFromImpressionNo.Text = "";
                txtToImpressionNo.Text = "";
                chkDiscard.Checked = false;

                //cmbJobtype.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                Set_Duration_Information(true);
                hdfCustomerAreaID.Value = "";
                txtCustomerAreaCode.Text = "";
                txtCustomerArea.Text = "";
                txtRedoReasonCode.Text = "";
                txtRedoReasonDescription.Text = "";
                cmbDeliveryMode.SelectedValue = "";
                txtOutgoingCourierAWBNo.Text = "";
                txtOutgoingcourier.Text = "";
                txtOutgoingdescription.Text = "";
                txtDeliveryBoyEMPCode.Text = "";
                txtDeliveryBoyEMP.Text = "";
                grdCaseDetails.DataSource = "";
                grdCaseDetails.DataBind();
                chkDataFromAllCustomers.Checked = false;
                lblRecordCount.Text = "";
                lblRecordCount.Visible = false;
                cmbJobtype.Enabled = false;

                if (objLogin_Information.LoginOrganizationUnitID == 0)
                {


                    for (int i = 0; i < cmbOU.Items.Count; i++)
                    {
                        (cmbOU.Items[i].FindControl("chkOU") as CheckBox).Checked = false;

                    }
                }
                //cmbReporttype.SelectedValue = "3999";
                //if (cmbReporttype.SelectedValue == "3999")
                //{
                //    tr1.Visible = false;
                //    tr2.Visible = false;
                //    tr3.Visible = false;
                //    tr4.Visible = false;
                //}

                ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
                if (objLogin_Information.LoginRoleTypeID != (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User)
                {
                    //hdfOrganizationUnit.Value = "";
                    //txtOrganizationUnitCode.Text = "";
                    //txtOrganizationUnit.Text = "";

                    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerArea, txtCustomerAreaCode, txtCustomerAreaCode.ID, imgbtnCustomerAreaCode.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganization.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerOfficeCode, txtCustomerOfficeCode.ID, imgbtnCustomerOffice.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode, txtCustomerCode.ID, imgbtnCustomer.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtRefCustomerCode, txtRefCustomerCode.ID, imgbtnRefCustomerCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtDoctorCode, txtDoctorCode.ID, imgbtnDoctorCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MReason, txtRedoReasonCode, txtRedoReasonCode.ID, imgbtnRedoReasonCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier, txtOutgoingcourier, txtOutgoingcourier.ID, imgbtnCourier.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtDeliveryBoyEMPCode, txtDeliveryBoyEMPCode.ID, imgbtnDeliveryBoyEMP.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtParentCustomerCode, txtParentCustomerCode.ID, imgParentCustomerCode.ID, "", 0, "");
        }

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    ViewState["SSCID"] = Convert.ToInt16(Request.QueryString["SSCID"]);
                    //*** Screen wise changes for softwaresubcomponent
                    if (Convert.ToInt16(ViewState["SSCID"]) == (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_JobEntryRegister)
                    {
                        SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_Labguru_Report_JobEntry, 
                            objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    }
                    else if (Convert.ToInt16(ViewState["SSCID"]) == (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_RedoJobsRegister)
                    {
                        SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_Labguru_Report_JobEntry_Redo,
                            objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    }
                    else if (Convert.ToInt16(ViewState["SSCID"]) == (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_Correction)
                    {
                        SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_Labguru_Report_JobEntry_Correction,
                            objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    }
                    else if (Convert.ToInt16(ViewState["SSCID"]) == (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_JobDelivery_Reg)
                    {
                        SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_Labguru_Report_JobDelivery,
                            objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    }
                    else if (Convert.ToInt16(ViewState["SSCID"]) == (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDispatch)
                    {
                        SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_Labguru_Report_JobDispatch,
                            objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    }
                    else if (Convert.ToInt16(ViewState["SSCID"]) == (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_PendingJob)
                    {
                        SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_Labguru_Report_PendingJobs,
                            objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    }
                    else if (Convert.ToInt16(ViewState["SSCID"]) == (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_Rejected_Case)
                    {
                        SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_Labguru_Report_PendingJobs,
                            objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    }
                    Session["RPT_PP_JobEntryRegister_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    if (Convert.ToBoolean((Session["RPT_PP_JobEntryRegister_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                    {
                        chkExport.Visible = false;
                    }

                    Fill_Combo();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Duration_Information(true);
                    //Sudhir 
                    hdfLoginCompanyID.Value = objLogin_Information.LoginCompanyID.ToString();
                    hdfLoginRoleTypeID.Value = objLogin_Information.LoginRoleTypeID.ToString();
                    hdfLoginUserID.Value = objLogin_Information.LoginUserID.ToString();
                    hdfLoginReferenceID.Value = objLogin_Information.LoginReferenceID.ToString();
                    hdfLoginOrganizationUnitID.Value = objLogin_Information.LoginOrganizationUnitID.ToString();
                    //End Sudhir 
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbOU, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, true, false);
                    cmbOU.SelectedValue = objLogin_Information.LoginOrganizationUnitID.ToString();
                    if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                    {
                        cmbOU.Enabled = false;
                        (cmbOU.Items[cmbOU.SelectedIndex].FindControl("chkOU") as CheckBox).Checked = true;
                    }
                    else
                    {
                        if (cmbOU.Items.Count > 1)
                        {
                            for (int i = 0; i < cmbOU.Items.Count; i++)
                            {
                                (cmbOU.Items[i].FindControl("chkOU") as CheckBox).Checked = true;
                            }
                        }
                    }

                    if (cmbOU.Items.Count == 2)
                    {
                        //cmbOU.Enabled = false;
                        (cmbOU.Items[1].FindControl("chkOU") as CheckBox).Checked = true;
                    }
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);

                    if (objLogin_Information.LoginRoleTypeID == (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User)
                    {
                        //txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                        //txtOrganizationUnit.Text = objLogin_Information.LoginOrganizationUnit;
                        //hdfOrganizationUnit.Value = objLogin_Information.LoginOrganizationUnitID.ToString();
                        //txtOrganizationUnitCode.ReadOnly = true;

                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                    }

                    if (cmbReporttype.SelectedValue == "3999")
                    {
                        tr1.Visible = false;
                        tr2.Visible = false;
                        tr3.Visible = false;
                        tr4.Visible = false;

                    }
                    cmbReporttype.SelectedValue = Convert.ToString(ViewState["SSCID"]);
                    cmbReporttype_SelectedIndexChanged(null, null);
                    cmbReporttype.Enabled = false;

                    if(cmbReporttype.SelectedValue== "3040")
                    {
                        cmbJobtype.SelectedValue = "3040";
                        cmbJobtype.Enabled = false;
                    }
                    cmbJobtype.Enabled = false;
                }


                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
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
                Clear_Page_Control();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbOU);
            }
            ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
        }

        protected void gridBtnExcel_click(object sender, EventArgs e)
        {
            ExportToExcel((Session["Labguru_Reports"] as DataSet));
        }
        private void ExportToExcel(DataSet MyDataset)
        {
            DataTable dt = new DataTable();

            dt = MyDataset.Tables[0].Copy();

            string FileName = "Labguru_Report";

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
        protected void btnGetDetails_Click(object sender, EventArgs e)
        {
            TimeSpan diff;
            diff = Convert.ToDateTime(dtpEndingDate.SelectedDate) - Convert.ToDateTime(dtpStartingDate.SelectedDate);

            if (diff.TotalDays > 60)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
                ajxmngr.Alert("Date range cannot exceed 60 days");
                return;
            }

            int varSelectedOUCount = 0;
            string varSelectedOU = "";
            for (int i = 0; i < cmbOU.Items.Count; i++)
            {
                if ((cmbOU.Items[i].FindControl("chkOU") as CheckBox).Checked == true)
                {
                    varSelectedOU = varSelectedOU + "," + (cmbOU.Items[i].FindControl("lblCode") as Label).Text;
                    varSelectedOUCount++;
                }
            }


            if (varSelectedOU == "")
            {
                ajxmngr.Alert("Please Select OU");
                return;
            }

            try
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                //ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_Product_ItemMappedwindow('" + Convert.ToInt32(cmbReporttype.SelectedValue) + "," + Convert.ToInt32(cmbCustomerArea.SelectedValue == "" ? "0" : cmbCustomerArea.SelectedValue) + "," + Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value) + ","
                //    + Convert.ToInt32(hdfRefCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefCustomerID.Value) + "," + Convert.ToInt32(hdfCustomerOfficeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerOfficeID.Value) + ","
                //    + Convert.ToInt32(hdfDoctorID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDoctorID.Value) + "," + txtFromImpressionNo.Text + "," + txtToImpressionNo.Text + "," + Convert.ToInt32(cmbJobtype.SelectedValue) + "," + chkDiscard.Checked + "');", true);
                if (Convert.ToInt32(cmbReporttype.SelectedValue) != (int)BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_Rejected_Case)
                {
                    SQL_MyDataSet_Detail_Information = new BL_Common.Form_Common_Method().CaseDetails_ForReports_New(
                    Convert.ToInt32(cmbReporttype.SelectedValue),
                    Convert.ToInt32(cmbCustomerArea.SelectedValue == "" ? "0" : cmbCustomerArea.SelectedValue),
                    Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                    Convert.ToInt32(hdfRefCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefCustomerID.Value),
                    Convert.ToInt32(hdfCustomerOfficeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerOfficeID.Value),
                    Convert.ToInt32(hdfDoctorID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDoctorID.Value),
                    txtFromImpressionNo.Text,
                    txtToImpressionNo.Text,
                    Convert.ToInt32(cmbJobtype.SelectedValue), chkDiscard.Checked,
                    Convert.ToInt32(hdfRedoReason.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRedoReason.Value),
                    Convert.ToByte(cmbDeliveryMode.SelectedValue),
                    txtOutgoingCourierAWBNo.Text,
                    Convert.ToInt32(hdfoutgoingcourierid.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfoutgoingcourierid.Value),
                    Convert.ToInt32(hdfDeliveryBoyEMPID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDeliveryBoyEMPID.Value),
                    Convert.ToDateTime(dtpStartingDate.SelectedDate), Convert.ToDateTime(dtpEndingDate.SelectedDate),
                    objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, Convert.ToInt32(hdfParentCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentCustomerID.Value), objLogin_Information.LoginCompanyID,
                    varSelectedOU.Substring(1), objLogin_Information.LoginOrganizationUnitID == 0 ? cmbOU.Items.Count == varSelectedOUCount ? true : false : false, objLogin_Information.LoginOrganizationUnitID,
                    Convert.ToInt32(cmbState.SelectedValue == "" ? "0" : cmbState.SelectedValue),
                    Convert.ToInt32(cmbCity.SelectedValue == "" ? "0" : cmbCity.SelectedValue),
                    Convert.ToInt32(cmbStation.SelectedValue == "" ? "0" : cmbStation.SelectedValue),
                    Convert.ToInt32(cmbThirdPartylab.SelectedValue == "" ? "0" : cmbThirdPartylab.SelectedValue), false);
                }
                else
                {
                    new BL_Common.Form_Common_Method().Get_CaseEntry_ForDesigning_Local(new BL_Common.PP_TCaseEntryDTO()
                    {
                        CustomerID = 0,
                        AlternateNumber = "",
                        BranchID = 0,
                        Doctor = "",
                        StatusID = Convert.ToInt16(1011),
                        TransactionNumber = "",
                        Patient = "",
                        FromDate = objLogin_Information.NullDate, //Convert.ToDateTime(dtpStartingDate.SelectedDate),
                        ToDate = objLogin_Information.NullDate, //Convert.ToDateTime(dtpEndingDate.SelectedDate),
                        ProductID = 0,
                        NatureOfBusinessID = objLogin_Information.NatureOfBusinessID,
                        LoginUserID = objLogin_Information.LoginUserID,
                        LoginOrganizationUnitID = Convert.ToInt32(objLogin_Information.LoginOrganizationUnitID),
                    }, out SQL_MyDataSet_Detail_Information, 1, -1, 0);
                }
                if (chkExport.Checked == true || SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count >= new BL_Common.Form_Common_Method().MaxRowCount(0))
                {
                    export(SQL_MyDataSet_Detail_Information);
                }
                else
                {
                    lblRecordCount.Visible = true;
                    lblRecordCount.Text = "No of Record(s) : " + SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                    Session["Labguru_Reports"] = SQL_MyDataSet_Detail_Information;

                    grdCaseDetails.DataSource = SQL_MyDataSet_Detail_Information;
                    grdCaseDetails.VirtualItemCount = (Session["Labguru_Reports"] as DataSet).Tables[0].Rows.Count;
                    grdCaseDetails.Rebind();
                }
            }
            catch (Exception ex)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                ajxmngr.Alert(ex.Message);
            }
            ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
        }

        protected void cmbState_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cmbState.SelectedValue != "0")
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCustomerArea, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerArea, BL_Common.Common.Enum_ComboListType.Clt_Boundid, cmbState.SelectedValue);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCity, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerArea, BL_Common.Common.Enum_ComboListType.Clt_Boundid, cmbState.SelectedValue, 1);
                cmbStation.Items.Clear();
            }
            else
            {
                cmbCustomerArea.Items.Clear();
                cmbCity.Items.Clear();
                cmbStation.Items.Clear();
            }
            ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
        }

        protected void cmbCity_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cmbStation.SelectedValue != "0")
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStation, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerArea, BL_Common.Common.Enum_ComboListType.Clt_Boundid, cmbCity.SelectedValue, 2);
            }
            ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
        }

        protected void cmbCustomerArea_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cmbCustomerArea.SelectedValue != "0")
            {
                //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCity, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerArea, BL_Common.Common.Enum_ComboListType.Clt_Boundid, cmbState.SelectedValue, 1);
            }
            else
            {
                cmbCity.Items.Clear();
            }
            ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
        }

        protected void optDurationOption_CheckedChanged(object sender, EventArgs e)
        {
            Set_Duration_Information(false);
            if (optDuration.Checked == true)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDuration);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, optCustomRange);
            }
            ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
        }


        protected void cmbDuration_SelectedIndexChanged(object sender, EventArgs e)
        {
            Set_Duration_Information(false);
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
            ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
        }

        protected void cmbReporttype_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblRecordCount.Visible = false;
            grdCaseDetails.DataSource = "";
            grdCaseDetails.DataBind();
            lblRecordCount.Text = "";
            lblRecordCount.Visible = false;

            if (cmbReporttype.SelectedValue == "3999" || cmbReporttype.SelectedValue == "3974")
            {
                tr1.Visible = false;
                tr2.Visible = false;
                tr3.Visible = false;
                tr4.Visible = false;

                cmbJobtype.SelectedValue = "0";
                cmbJobtype.Enabled = true;
            }
            else if (cmbReporttype.SelectedValue == "3964")
            {
                tr1.Visible = true;
                tr2.Visible = false;
                tr3.Visible = false;
                tr4.Visible = false;

                cmbJobtype.SelectedValue = "3038";
                cmbJobtype.Enabled = false;

            }
            else if (cmbReporttype.SelectedValue == "3986")
            {
                tr1.Visible = false;
                tr2.Visible = true;
                tr3.Visible = true;
                tr4.Visible = false;

                cmbJobtype.SelectedValue = "0";
                cmbJobtype.Enabled = true;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
            }
            else if (cmbReporttype.SelectedValue == "3165")
            {
                tr1.Visible = false;
                tr2.Visible = false;
                tr3.Visible = false;
                tr4.Visible = true;
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbState, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerTerritory, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            }
            else
            {
                tr1.Visible = false;
                tr2.Visible = false;
                tr3.Visible = false;
                tr4.Visible = false;
            }

            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbOU);
            ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
        }

        //protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        //{
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

        //    DataRow My_DataRow;
        //    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text, false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtOrganizationUnitCode.Text.Trim());
        //    ViewState["ImageButtonClicked"] = false;
        //    //hdfOrganizationUnit.Value = My_DataRow["ID"].ToString();
        //    //txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
        //    //txtOrganizationUnit.Text = My_DataRow["Description"].ToString();

        //    if (My_DataRow["ID"].ToString() == "")
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
        //    }
        //    else
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerAreaCode);
        //    }
        //}

        protected void txtCustomerAreaCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerArea, txtCustomerAreaCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerAreaCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfCustomerAreaID.Value = My_DataRow["ID"].ToString();
            txtCustomerAreaCode.Text = My_DataRow["Code"].ToString();
            txtCustomerArea.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerAreaCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);

            }
            ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
        }

        protected void txtParentCustomerCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            //if (hdfOrganizationUnit.Value != "")
            //{
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtParentCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtParentCustomerCode.ID, out My_DataRow,
                (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID,
                objLogin_Information.LoginLanguageID,
                objLogin_Information.LoginCompanyID,
                Convert.ToInt32(cmbOU.SelectedValue == "" ? "0" : cmbOU.SelectedValue),
            objLogin_Information.LoginUserID,
            txtParentCustomerCode.Text.Trim(),
            true,
            false,
            true,
            0,
            0);
            hdfParentCustomerID.Value = My_DataRow["ID"].ToString();
            txtParentCustomerCode.Text = My_DataRow["Code"].ToString();
            txtParentDescription.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["Description"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtParentCustomerCode);
            }
            //}
            //else
            //{
            //    ajxmngr.Alert((ViewState["RPT_PP_JobEntryRegister_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            //}
            ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
        }

        protected void txtCustomerCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataRow My_DataRow;
            // Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow,
                  (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtCustomerCode.Text.Trim(), false, false, true, Convert.ToInt32(hdfParentCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentCustomerID.Value), 0);

            ViewState["ImageButtonClicked"] = false;
            hdfCustomerID.Value = My_DataRow["ID"].ToString();
            txtCustomerCode.Text = My_DataRow["Code"].ToString();
            txtCustomerDescription.Text = My_DataRow["Description"].ToString();
            if (My_DataRow["ID"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefCustomerCode);
            }
            ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
        }

        protected void txtRefCustomerCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (hdfCustomerID.Value != "")
            {
                DataRow My_DataRow;
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtRefCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefCustomerCode.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtRefCustomerCode.Text.Trim(), false, true, true, 0, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value));

                hdfRefCustomerID.Value = My_DataRow["ID"].ToString();
                txtRefCustomerCode.Text = My_DataRow["Code"].ToString();
                txtRefCustomer.Text = My_DataRow["Description"].ToString();
                hdfCustomerOfficeID.Value = My_DataRow["BranchID"].ToString();
                txtCustomerOfficeCode.Text = My_DataRow["BranchCode"].ToString();
                txtCustomerOffice.Text = My_DataRow["Branch"].ToString();
                ViewState["ImageButtonClicked"] = false;
                if (My_DataRow["Description"].ToString() != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerOfficeCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefCustomerCode);
                }
            }
            else
            {
                txtRefCustomerCode.Text = "";
                ajxmngr.Alert((Session["RPT_PP_JobEntryRegister_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
            hdfDoctorID.Value = "";
            txtDoctorCode.Text = "";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
        }

        protected void txtCustomerOfficeCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, txtCustomerOfficeCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerOfficeCode.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID,
                Convert.ToInt32(hdfRefCustomerID.Value == "" ? hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value : hdfRefCustomerID.Value),
                0, "", txtCustomerOfficeCode.Text.Trim(), 0, false, 0, true);
            ViewState["ImageButtonClicked"] = false;
            hdfCustomerOfficeID.Value = My_DataRow["ID"].ToString();
            txtCustomerOfficeCode.Text = My_DataRow["Code"].ToString();
            txtCustomerOffice.Text = My_DataRow["Description"].ToString();
            hdfDoctorID.Value = "";
            txtDoctorCode.Text = "";
            if (My_DataRow["ID"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerOfficeCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDoctorCode);
            }
            ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);

        }

        protected void txtDoctorCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (hdfCustomerID.Value != "")
            {
                if (hdfCustomerOfficeID.Value != "")
                {
                    DataRow My_DataRow;
                    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Doctor, txtDoctorCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDoctorCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Doctor, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, 0, Convert.ToInt32(hdfCustomerOfficeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerOfficeID.Value), "", txtDoctorCode.Text.Trim(), true);

                    hdfDoctorID.Value = My_DataRow["ID"].ToString();
                    //txtDoctorCode.Text = My_DataRow["Code"].ToString();
                    txtDoctorCode.Text = My_DataRow["Description"].ToString();

                    ViewState["ImageButtonClicked"] = false;
                    if (My_DataRow["Description"].ToString() != "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtFromImpressionNo);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDoctorCode);
                    }
                }
                else
                {
                    txtDoctorCode.Text = "";
                    ajxmngr.Alert("Please provide Customer office.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerOfficeCode);
                }
            }
            else
            {
                txtDoctorCode.Text = "";
                ajxmngr.Alert((Session["RPT_PP_JobEntryRegister_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
            ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
        }

        protected void txtRedoReasonCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MReason_Type, txtRedoReasonCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRedoReasonCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MReason, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, txtRedoReasonCode.Text.Trim(), Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReasonType.Redo));
            hdfRedoReason.Value = My_DataRow["ID"].ToString();
            txtRedoReasonCode.Text = My_DataRow["Code"].ToString();
            txtRedoReasonDescription.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["Description"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, optDuration);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRedoReasonCode);
            }

        }

        protected void cmbDeliveryMode_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            DeliveryModeChange();

            if (cmbDeliveryMode.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.Courier)))
            {
                hdfDeliveryBoyEMPID.Value = "";
                txtDeliveryBoyEMPCode.Text = "";
                txtDeliveryBoyEMP.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOutgoingCourierAWBNo);
            }
            else if (cmbDeliveryMode.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.DeliveryBoy)))
            {
                hdfoutgoingcourierid.Value = "";
                txtOutgoingcourier.Text = "";
                txtOutgoingdescription.Text = "";
                txtOutgoingCourierAWBNo.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeliveryBoyEMPCode);
            }
            else
            {
                hdfDeliveryBoyEMPID.Value = "";
                txtDeliveryBoyEMPCode.Text = "";
                txtDeliveryBoyEMP.Text = "";
                hdfoutgoingcourierid.Value = "";
                txtOutgoingcourier.Text = "";
                txtOutgoingdescription.Text = "";
                txtOutgoingCourierAWBNo.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDeliveryMode);
            }

            if (cmbDeliveryMode.Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, optDuration);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDeliveryMode);
            }

        }

        protected void txtOutgoingcourier_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier, txtOutgoingcourier.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOutgoingcourier.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfoutgoingcourierid.Value = My_DataRow["ID"].ToString();
            txtOutgoingcourier.Text = My_DataRow["Code"].ToString();
            txtOutgoingdescription.Text = My_DataRow["Description"].ToString();

            if (hdfoutgoingcourierid.Value != "")
            {
                // BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpFromDate);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOutgoingcourier);
            }
        }

        protected void txtDeliveryBoyEMPCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtDeliveryBoyEMPCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDeliveryBoyEMPCode.ID, out My_DataRow);

            ViewState["ImageButtonClicked"] = false;
            hdfDeliveryBoyEMPID.Value = My_DataRow["ID"].ToString();
            txtDeliveryBoyEMPCode.Text = My_DataRow["Code"].ToString();
            txtDeliveryBoyEMP.Text = My_DataRow["Description"].ToString();

            if (hdfDeliveryBoyEMPID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeliveryBoyEMPCode);
            }
        }

        protected void imgbtnRefCustomerCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtRefCustomerCode_TextChanged(sender, e);
        }

        protected void imgbtnDoctorCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDoctorCode_TextChanged(sender, e);
        }

        protected void imgbtnCustomerAreaCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerAreaCode_TextChanged(sender, e);
        }

        protected void imgbtnCustomerOffice_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerOfficeCode_TextChanged(sender, e);
        }

        //protected void imgbtnOrganization_Click(object sender, EventArgs e)
        //{
        //    ViewState["ImageButtonClicked"] = true;
        //    txtOrganizationUnitCode_TextChanged(sender, e);
        //}

        protected void imgParentCustomerCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtParentCustomerCode_TextChanged(sender, e);
        }

        protected void imgbtnCustomer_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerCode_TextChanged(sender, e);
        }

        protected void imgbtnCourier_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOutgoingcourier_TextChanged(sender, e);
        }

        protected void imgbtnDeliveryBoyEMP_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDeliveryBoyEMPCode_TextChanged(sender, e);
        }

        protected void imgbtnRedoReasonCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtRedoReasonCode_TextChanged(sender, e);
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

            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });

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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_JobEntryRegister);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }
                ///break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);

                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {

                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {
                                //case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser:
                                //    {

                                //        if (varSearchComponent[2].ToString() == txtOrganizationUnitCode.ID.ToString())
                                //        {
                                //            varControlArrayList.Add(hdfOrganizationUnit);
                                //            varControlArrayList.Add(txtOrganizationUnitCode);
                                //            varControlArrayList.Add(txtOrganizationUnit);
                                //            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                //            if (hdfOrganizationUnit.Value != "")
                                //            {
                                //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerAreaCode);
                                //            }
                                //            else
                                //            {
                                //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                //            }
                                //        }
                                //    }
                                //    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCustomerCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCustomerID);
                                            varControlArrayList.Add(txtCustomerCode);
                                            varControlArrayList.Add(txtCustomerDescription);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null); // PRODUCT
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_7, varSearchComponent.Length);

                                            if (hdfCustomerID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefCustomerCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                            }
                                        }
                                        if (varSearchComponent[2].ToString() == txtParentCustomerCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfParentCustomerID);
                                            varControlArrayList.Add(txtParentCustomerCode);
                                            varControlArrayList.Add(txtParentDescription);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null); // PRODUCT
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_7, varSearchComponent.Length);

                                            if (hdfParentCustomerID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtParentCustomerCode);
                                            }
                                        }
                                        if (varSearchComponent[2].ToString() == txtRefCustomerCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfRefCustomerID);
                                            varControlArrayList.Add(txtRefCustomerCode);
                                            varControlArrayList.Add(txtRefCustomer);
                                            varControlArrayList.Add(hdfCustomerOfficeID);
                                            varControlArrayList.Add(txtCustomerOfficeCode);
                                            varControlArrayList.Add(txtCustomerOffice);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_9, varSearchComponent.Length);
                                            if (txtRefCustomerCode.Text != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerOfficeCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefCustomerCode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer:
                                    {

                                        if (varSearchComponent[2].ToString() == txtCustomerCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCustomerID);
                                            varControlArrayList.Add(txtCustomerCode);
                                            varControlArrayList.Add(txtCustomerDescription);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                            if (hdfCustomerID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefCustomerCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                            }
                                        }

                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Doctor:
                                    {
                                        if (varSearchComponent[2].ToString() == txtDoctorCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfDoctorID);
                                            varControlArrayList.Add(txtDoctorCode);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_8, varSearchComponent.Length);
                                            if (hdfDoctorID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtFromImpressionNo);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDoctorCode);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCustomerOfficeCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCustomerOfficeID);
                                            varControlArrayList.Add(txtCustomerOfficeCode);
                                            varControlArrayList.Add(txtCustomerOffice);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfCustomerOfficeID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDoctorCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerOfficeCode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerArea:
                                    {

                                        if (varSearchComponent[2].ToString() == txtCustomerAreaCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCustomerAreaID);
                                            varControlArrayList.Add(txtCustomerAreaCode);
                                            varControlArrayList.Add(txtCustomerArea);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfCustomerAreaID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerAreaCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier:
                                    {
                                        if (varSearchComponent[2].ToString() == txtOutgoingcourier.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfoutgoingcourierid);
                                            varControlArrayList.Add(txtOutgoingcourier);
                                            varControlArrayList.Add(txtOutgoingdescription);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfoutgoingcourierid.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOutgoingcourier);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeliveryBoyEMPCode);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                    {
                                        if (varSearchComponent[2].ToString() == txtDeliveryBoyEMPCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfDeliveryBoyEMPID);
                                            varControlArrayList.Add(txtDeliveryBoyEMPCode);
                                            varControlArrayList.Add(txtDeliveryBoyEMP);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfDeliveryBoyEMPID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeliveryBoyEMPCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, optDuration);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MReason_Type:
                                    {
                                        if (varSearchComponent[2].ToString() == txtRedoReasonCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfRedoReason);
                                            varControlArrayList.Add(txtRedoReasonCode);
                                            varControlArrayList.Add(txtRedoReasonDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfRedoReason.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDeliveryMode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRedoReasonCode);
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

        private void SearchDefaultCourier()
        {
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            SearchResult = objWS_ProductionPlanning.PP_MCourier_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, "", "", "", "", true, false, false, out Sql_MyDataSet, out SQL_MyDataAdapter);

            if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                hdfoutgoingcourierid.Value = Sql_MyDataSet.Tables[0].Rows[0]["CourierID"].ToString();
                txtOutgoingcourier.Text = Sql_MyDataSet.Tables[0].Rows[0]["Code"].ToString();
                txtOutgoingdescription.Text = Sql_MyDataSet.Tables[0].Rows[0]["Description"].ToString();
            }
        }

        private void DeliveryModeChange()
        {
            if (cmbDeliveryMode.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.Courier)))
            {
                txtOutgoingcourier.ReadOnly = false;
                imgbtnCourier.Enabled = true;
                txtOutgoingCourierAWBNo.ReadOnly = false;
                txtDeliveryBoyEMPCode.ReadOnly = true;
                imgbtnDeliveryBoyEMP.Enabled = false;
                SearchDefaultCourier();
            }
            else if (cmbDeliveryMode.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.DeliveryBoy)))
            {
                txtOutgoingcourier.ReadOnly = true;
                imgbtnCourier.Enabled = false;
                txtOutgoingCourierAWBNo.ReadOnly = true;
                txtDeliveryBoyEMPCode.ReadOnly = false;
                imgbtnDeliveryBoyEMP.Enabled = true;
            }
            else
            {
                txtOutgoingcourier.ReadOnly = true;
                imgbtnCourier.Enabled = false;
                txtOutgoingCourierAWBNo.ReadOnly = true;
                txtDeliveryBoyEMPCode.ReadOnly = true;
                imgbtnDeliveryBoyEMP.Enabled = false;
            }
        }
        protected void grdCaseDetails_ColumnCreated(object sender, GridColumnCreatedEventArgs e)
        {

            if (e.Column.UniqueName == "Imp. Date" ||
                e.Column.UniqueName == "Entry Date" ||
                e.Column.UniqueName == "Delivery Date" ||
                e.Column.UniqueName == "Resolve Date" ||
                e.Column.UniqueName == "Received Date" ||
                e.Column.UniqueName == "EntryDate" ||
                e.Column.UniqueName == "CSI Date" ||
                e.Column.UniqueName == "Delivery Date" ||
                e.Column.UniqueName == "Challan Date" ||
                e.Column.UniqueName == "Query Date" ||
                e.Column.UniqueName == "IMP Date")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.DataFormatString = "{0:d}";
            }
        }

        protected void grdCaseDetails_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            grdCaseDetails.Rebind();
        }

        protected void grdCaseDetails_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdCaseDetails.DataSource = (Session["Labguru_Reports"] as DataSet).Tables[0];
            }
        }

        private void export(DataSet SQL_MyDataSet_Detail_Information)
        {

            DataTable dt = new DataTable();
            dt = SQL_MyDataSet_Detail_Information.Tables[0].Copy();

            //dt.Columns.Remove("ItemID");
            //dt.Columns.Remove("OrganizationUnitID");

            //dt.Columns["OpeningUnits"].ColumnName = "Opening Balance Units";
            //dt.Columns["ItemCost"].ColumnName = "Opening Balance Rate";
            //dt.Columns["OpeningValue"].ColumnName = "Opening Balance Value";

            string FileName = "Labguru_Report";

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

        protected void grdCaseDetails_ItemCommand(object source, GridCommandEventArgs e)
        {
            if (cmbReporttype.SelectedValue == "3999")
            {
                grdCaseDetails.ExportSettings.FileName = "Job Entry Register";
            }
            else if (cmbReporttype.SelectedValue == "3964")
            {
                grdCaseDetails.ExportSettings.FileName = "Redo Job Register";
            }
            else if (cmbReporttype.SelectedValue == "3040")
            {
                grdCaseDetails.ExportSettings.FileName = "Correction Job Register";
            }
            else if (cmbReporttype.SelectedValue == "3986")
            {
                grdCaseDetails.ExportSettings.FileName = "Job Delivery Register";
            }
            else if (cmbReporttype.SelectedValue == "3974")
            {
                grdCaseDetails.ExportSettings.FileName = "Pending Jobs";
            }
            else if (cmbReporttype.SelectedValue == "3143")
            {
                grdCaseDetails.ExportSettings.FileName = "Courier Register";
            }
            else if (cmbReporttype.SelectedValue == "3969")
            {
                grdCaseDetails.ExportSettings.FileName = "Turn Around Days";
            }
            else if (cmbReporttype.SelectedValue == "3046")
            {
                grdCaseDetails.ExportSettings.FileName = "Invalid JobEntry For Invoice";
            }
            else if (cmbReporttype.SelectedValue == "3165")
            {
                grdCaseDetails.ExportSettings.FileName = "Job Dispatch";
            }
            else if (cmbReporttype.SelectedValue == "3084")
            {
                grdCaseDetails.ExportSettings.FileName = "Collect New Job";
            }
            else if (cmbReporttype.SelectedValue == "9005")
            {
                grdCaseDetails.ExportSettings.FileName = "Query Registration";
            }
            else if (cmbReporttype.SelectedValue == "1")
            {
                grdCaseDetails.ExportSettings.FileName = "User Login Activity";
            }
            else if (cmbReporttype.SelectedValue == "3056")
            {
                grdCaseDetails.ExportSettings.FileName = "Customer Service Invoice";
            }
            else if (cmbReporttype.SelectedValue == "3268")
            {
                grdCaseDetails.ExportSettings.FileName = "Rejected Case";
            }
            
        }

        protected void grdCaseDetails_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item.ItemType == GridItemType.CommandItem)
            {
                try
                {
                    if (Convert.ToBoolean((Session["RPT_PP_JobEntryRegister_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                    {
                        var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
                        BtnExceltoExcel.Visible = false;
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCaseDetails);

                }

            }
        }
    }
}
