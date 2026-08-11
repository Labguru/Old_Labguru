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


namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_CaseMonitoringDashboard : System.Web.UI.Page
    {
        #region Varible_Declaration
        //WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        #endregion

        #region Clear_Page_Control
        private void Clear_Page_Control()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                cmbDept.SelectedValue = "0";
                cmbProcess.SelectedValue = "0";
                cmbStatus.SelectedValue = "0";
                txtIdleTime.Text = "";

               // dtpStartingDate.SelectedDate = objLogin_Information.ServerDate.AddMonths(-12);
               // dtpEndingDate.SelectedDate = objLogin_Information.ServerDate;

                grdCaseMonitoring.DataSource = null;
                grdCaseMonitoring.DataBind();

                lblRecordCount.Text = "No of Record(s) : " + 0;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                //ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }
        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                try
                {
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TCaseMonitoringDashboard, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["pg_pp_CaseMonitoringDashboard_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //*** Screen wise changes for softwaresubcomponent
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDept, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MDepartment, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                    /*dtpStartingDate.SelectedDate = objLogin_Information.ServerDate.AddMonths(-12);
                    dtpEndingDate.SelectedDate = objLogin_Information.ServerDate;

                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbOU, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, 0, true, false);
                    cmbOU.SelectedValue = objLogin_Information.LoginOrganizationUnitID.ToString();

                    if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                    {
                        cmbOU.Enabled = false;
                        (cmbOU.Items[cmbOU.SelectedIndex].FindControl("chkOU") as CheckBox).Checked = true;
                        btnGetDetails_Click(null,null);
                    }
                    else if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User))
                    {
                        if (cmbOU.Items.Count == 2)
                        {
                            cmbOU.Enabled = false;
                            (cmbOU.Items[1].FindControl("chkOU") as CheckBox).Checked = true;
                            btnGetDetails_Click(null, null);
                        }
                        else
                        {
                            cmbOU.Enabled = true;
                        }
                    }
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);*/
                    btnGetDetails_Click(null, null);

                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                }
                finally
                {
                    //objWS_ProductionPlanning = null;
                    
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
            }
        }


        protected void grdCaseMonitoring_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdCaseMonitoring.DataSource = (ViewState["CaseMonitoring"] as DataSet).Tables[0];
            }
        }

        protected void grdCaseMonitoring_PreRender(object sender, EventArgs e)
        {
            for (int i = 0; i < (ViewState["CaseMonitoring"] as DataSet).Tables[0].Rows.Count; i++)
            {
                if (Convert.ToInt32((ViewState["CaseMonitoring"] as DataSet).Tables[0].Rows[i]["Process Ageing"]) > 0 && (ViewState["CaseMonitoring"] as DataSet).Tables[0].Rows[i]["IsProcessOutDone"].ToString() == "Done")
                {
                    grdCaseMonitoring.Items[i].BackColor = System.Drawing.Color.Green;
                }
                else if (Convert.ToInt32((ViewState["CaseMonitoring"] as DataSet).Tables[0].Rows[i]["Process Ageing"]) > 0 && (ViewState["CaseMonitoring"] as DataSet).Tables[0].Rows[i]["IsProcessOutDone"].ToString() == "Not Done")
                {
                    grdCaseMonitoring.Items[i].BackColor = System.Drawing.Color.Yellow;
                }
                else if (Convert.ToInt32((ViewState["CaseMonitoring"] as DataSet).Tables[0].Rows[i]["Process Ageing"]) < 0 && (ViewState["CaseMonitoring"] as DataSet).Tables[0].Rows[i]["IsProcessOutDone"].ToString() == "Not Done")
                {
                    grdCaseMonitoring.Items[i].BackColor = System.Drawing.Color.Red;
                }
            }
        }

        protected void btnGetDetails_Click(object sender, EventArgs e)
        {
            try
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                
                //string varSelectedOU = "";
                //int varSelectedOUCount = 0;

                //for (int i = 0; i < cmbOU.Items.Count; i++)
                //{
                //    if ((cmbOU.Items[i].FindControl("chkOU") as CheckBox).Checked == true)
                //    {
                //        varSelectedOU = varSelectedOU + "," + (cmbOU.Items[i].FindControl("lblCode") as Label).Text;
                //        varSelectedOUCount++;
                //    }
                //}

                //if (varSelectedOU == "")
                //{
                //    ajxmngr.Alert("Please Select OU.");
                //    return;
                //}

                SQL_MyDataSet_Detail_Information = new BL_Common.Form_Common_Method().View_CaseMonitoring_Dashboard(
                     objLogin_Information.LoginOrganizationUnitID,
                    // varSelectedOU.Substring(1),
                     //objLogin_Information.LoginOrganizationUnitID == 0 ? cmbOU.Items.Count == varSelectedOUCount ? true : false : false,
                     objLogin_Information.NatureOfBusinessID,
                     Convert.ToInt32(cmbDept.SelectedValue == "" ? "0" : cmbDept.SelectedValue),
                     Convert.ToInt32(cmbProcess.SelectedValue == "" ? "0" : cmbProcess.SelectedValue),
                     Convert.ToInt32(cmbStatus.SelectedValue == "" ? "0" : cmbStatus.SelectedValue),
                     Convert.ToInt32(txtIdleTime.Text == "" ? "0" : txtIdleTime.Text),
                     Convert.ToInt32(cmbDigitalOrImportant.SelectedValue == "" ? "0" : cmbDigitalOrImportant.SelectedValue)
                     //Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpStartingDate.SelectedDate),
                     //Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEndingDate.SelectedDate)
                     );
                ViewState["CaseMonitoring"] = SQL_MyDataSet_Detail_Information;
                lblRecordCount.Visible = true;
                lblRecordCount.Text = "No of Record(s) : " + SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;

                grdCaseMonitoring.Columns.Clear();
                foreach (DataColumn col in SQL_MyDataSet_Detail_Information.Tables[0].Columns)
                {
                    if (col.ColumnName != "StatusID" && col.ColumnName != "ProcessID" && col.ColumnName != "DepartmentID" && col.ColumnName != "OUID"
                        && col.ColumnName != "IsProcessOutDone" && col.ColumnName != "IsProcessInDone" && col.ColumnName != "IsDept.Out" && col.ColumnName != "IsDept.In"
                        && col.ColumnName != "Process Out Time" && col.ColumnName != "Process In Time" && col.ColumnName != "Dept. Out Time" && col.ColumnName != "Dept. In Time")
                    {
                        GridBoundColumn boundColumn = new GridBoundColumn();
                        grdCaseMonitoring.MasterTableView.Columns.Add(boundColumn);
                        boundColumn.HeaderText = col.ColumnName;
                        boundColumn.UniqueName = col.ColumnName;
                        boundColumn.DataField = col.ColumnName;
                        boundColumn.HeaderStyle.Font.Bold = true;
                        boundColumn.ItemStyle.VerticalAlign = VerticalAlign.Top;
                        boundColumn.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
                        boundColumn.HeaderStyle.VerticalAlign = VerticalAlign.Top;
                        boundColumn.HeaderStyle.HorizontalAlign = HorizontalAlign.Center;

                        boundColumn.FooterStyle.VerticalAlign = VerticalAlign.Top;
                        boundColumn.FooterStyle.HorizontalAlign = HorizontalAlign.Center;
                        boundColumn.FooterStyle.Font.Bold = true;

                        boundColumn.HeaderStyle.Width = System.Web.UI.WebControls.Unit.Pixel(60);
                        if (col.ColumnName == "Due Date" || col.ColumnName == "Dept IN Time")
                        {
                            boundColumn.HeaderStyle.Width = System.Web.UI.WebControls.Unit.Pixel(150);
                        }

                        if (col.ColumnName == "Product")
                        {
                            boundColumn.HeaderStyle.Width = System.Web.UI.WebControls.Unit.Pixel(250);
                        }

                        if (col.ColumnName == "Process")
                        {
                            boundColumn.HeaderStyle.Width = System.Web.UI.WebControls.Unit.Pixel(110);
                        }

                        if (col.ColumnName == "Department" || col.ColumnName == "Case No" || col.ColumnName == "Idle Time" | col.ColumnName == "Current Time")
                        {
                            boundColumn.HeaderStyle.Width = System.Web.UI.WebControls.Unit.Pixel(100);
                        }

                        if (col.ColumnName == "Job Design" || col.ColumnName == "Expected Time" || col.ColumnName == "Process Ageing" || col.ColumnName == "Employee")
                        {
                            boundColumn.HeaderStyle.Width = System.Web.UI.WebControls.Unit.Pixel(120);
                        }

                    }
                }

                grdCaseMonitoring.DataSource = SQL_MyDataSet_Detail_Information;
                grdCaseMonitoring.DataBind();
                if (SQL_MyDataSet_Detail_Information != null && SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count == 0)
                {
                    ajxmngr.Alert("No Record(s) Found.");
                }
                //ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
            }
            catch (Exception ex)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                ajxmngr.Alert(ex.Message);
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
                    //break;
                
            }
        }

        protected void cmbDept_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cmbDept.SelectedValue != "0")
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbProcess, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProcess, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt32(cmbDept.SelectedValue));
            }
        }

        protected void cmbStatus_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {

        }

     
    }
}
