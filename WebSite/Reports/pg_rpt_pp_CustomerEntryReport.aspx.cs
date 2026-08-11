using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;
using Telerik.Web.UI;
using System.Configuration;
using System.Collections;
using System.IO;
using CrystalDecisions.CrystalReports.Engine;

namespace DentaSoft.Reports
{
    public partial class pg_rpt_pp_CustomerEntryReport : System.Web.UI.Page
    {
        #region Varibles_Declaration
        const byte pconstDataSet_Table_PP_TCustomerEntry = 0;
        WS_DentaSoft.WS_ProductionPlanning objWSProductionPlanning;
        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWSProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWSProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_CustomerEntryReport, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["pg_rpt_pp_CustomerEntryReport_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    ViewState["SetReadOnlyColumn_Attachment"] = true;
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();

                    dtpStartingDate.SelectedDate = objLogin_Information.ServerDate.AddMonths(-1);
                    dtpEndingDate.SelectedDate = objLogin_Information.ServerDate;

                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbOU, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, 0, true, false);
                    cmbOU.SelectedValue = objLogin_Information.LoginOrganizationUnitID.ToString();

                    if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                    {
                        cmbOU.Enabled = false;
                        (cmbOU.Items[cmbOU.SelectedIndex].FindControl("chkOU") as CheckBox).Checked = true;
                        ViewCustomerEntry_Report();
                    }
                    else if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User))
                    {
                        if (cmbOU.Items.Count == 2)
                        {
                            cmbOU.Enabled = false;
                            // cmbOU.Text = cmbOU.Items[1].Text;
                            // cmbOU.SelectedValue = cmbOU.Items[1].Value;
                            (cmbOU.Items[1].FindControl("chkOU") as CheckBox).Checked = true;
                            ViewCustomerEntry_Report();
                        }
                        else
                        {
                            cmbOU.Enabled = true;
                        }
                    }
                    // Set_Atribute_For_Search_Component_And_Link_Window();
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbState, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerTerritory, BL_Common.Common.Enum_ComboListType.Clt_Boundid);

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
                }
                finally
                {
                    objWSProductionPlanning = null;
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
            }
        }

        #region Clear_Page_Control
        private void Clear_Page_Control()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                cmbState.SelectedValue = "0";
                cmbCustomerArea.SelectedValue = "0";
                cmbCity.SelectedValue = "0";
                cmbStation.SelectedValue = "0";

                dtpStartingDate.SelectedDate = objLogin_Information.ServerDate.AddMonths(-1);
                dtpEndingDate.SelectedDate = objLogin_Information.ServerDate;

                grdCustomerEntry.DataSource = null;
                grdCustomerEntry.DataBind();

                lblRecordCount.Text = "No of Record(s) : " + 0;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }
        #endregion

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });

        }

        protected void grdCustomerEntry_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            grdCustomerEntry.Rebind();
        }

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void btnGetDetails_Click(object sender, EventArgs e)
        {
            ViewCustomerEntry_Report();
            ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
        }

        protected void cmbState_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cmbState.SelectedValue != "0")
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCustomerArea, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerArea, BL_Common.Common.Enum_ComboListType.Clt_Boundid, cmbState.SelectedValue);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCity, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerArea, BL_Common.Common.Enum_ComboListType.Clt_Boundid, cmbState.SelectedValue,1);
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

        protected void cmbCity_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cmbStation.SelectedValue != "0")
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStation, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerArea, BL_Common.Common.Enum_ComboListType.Clt_Boundid, cmbCity.SelectedValue, 2);
            }
            ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
        }

        protected void ViewCustomerEntry_Report()
        {
            objWSProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            string varSelectedOU = "";
            int varSelectedOUCount = 0;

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
                ajxmngr.Alert("Please Select OU.");
                return;
            }

            SQL_MyDataSet_Detail_Information = objWSProductionPlanning.ViewCustomerEntry_Report(objLogin_Information.LoginRoleTypeID,
                objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, objLogin_Information.LoginOrganizationUnitID,
                varSelectedOU.Substring(1),
                objLogin_Information.LoginOrganizationUnitID == 0 ? cmbOU.Items.Count == varSelectedOUCount ? true : false : false,
                Convert.ToInt32(cmbState.SelectedValue == "" ? "0" : cmbState.SelectedValue),
                Convert.ToInt32(cmbCustomerArea.SelectedValue == "" ? "0" : cmbCustomerArea.SelectedValue),
                Convert.ToInt32(cmbCity.SelectedValue == "" ? "0" : cmbCity.SelectedValue),
                Convert.ToInt32(cmbStation.SelectedValue == "" ? "0" : cmbStation.SelectedValue),
                Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpStartingDate.SelectedDate),
                Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEndingDate.SelectedDate), 0,
                objLogin_Information.NatureOfBusinessID, 0, 0);


            DataView view = new DataView(SQL_MyDataSet_Detail_Information.Tables[0]);
            DataTable distinctValues = view.ToTable(true, "Code");    

            ViewState["PP_CustomerEntryReport_DataSet"] = SQL_MyDataSet_Detail_Information;
            ViewState["PP_CustomerEntryReport_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();

            lblRecordCount.Visible = true;
            lblRecordCount.Text = "No of Record(s) : " + distinctValues.Rows.Count;

            grdCustomerEntry.DataSource = SQL_MyDataSet_Detail_Information;
            grdCustomerEntry.VirtualItemCount = (ViewState["PP_CustomerEntryReport_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerEntry].Rows.Count;
            grdCustomerEntry.Rebind();
        }

        protected void lnkbtnWeekwiseSale_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            objWSProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            int varCustomerID = 0;
            int varOUID = 0;
            string varSelectedOU = "";
            int varSelectedOUCount = 0;
            byte Week = 0;
            Week = Convert.ToByte((sender as LinkButton).ID.Substring(4));

            varCustomerID = Convert.ToInt32((item["CustomerID"]).Text);
            varOUID = Convert.ToInt32((item["OUID"]).Text);

            for (int i = 0; i < cmbOU.Items.Count; i++)
            {
                if ((cmbOU.Items[i].FindControl("chkOU") as CheckBox).Checked == true)
                {
                    varSelectedOU = varSelectedOU + "," + (cmbOU.Items[i].FindControl("lblCode") as Label).Text;
                    varSelectedOUCount++;
                }
            }

            SQL_MyDataSet_Detail_Information = objWSProductionPlanning.ViewCustomerEntry_Report(objLogin_Information.LoginRoleTypeID,
                objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, varOUID,
                varSelectedOU.Substring(1),
                objLogin_Information.LoginOrganizationUnitID == 0 ? cmbOU.Items.Count == varSelectedOUCount ? true : false : false,
                Convert.ToInt32(cmbState.SelectedValue == "" ? "0" : cmbState.SelectedValue),
                Convert.ToInt32(cmbCustomerArea.SelectedValue == "" ? "0" : cmbCustomerArea.SelectedValue),
                Convert.ToInt32(cmbCity.SelectedValue == "" ? "0" : cmbCity.SelectedValue),
                Convert.ToInt32(cmbStation.SelectedValue == "" ? "0" : cmbStation.SelectedValue),
                Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpStartingDate.SelectedDate),
                Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEndingDate.SelectedDate),
                varCustomerID, objLogin_Information.NatureOfBusinessID, Week, 1);

            ViewState["PP_WeekwiseDetails_DataSet"] = SQL_MyDataSet_Detail_Information;
            ViewState["PP_WeekwiseDetails_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();

            grdCustomerDetails.DataSource = SQL_MyDataSet_Detail_Information;
            grdCustomerDetails.DataBind();
            tltpCustomerDetails.Show();
        }

        protected void lnkbtnAvgSaleAmount_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            objWSProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            int varCustomerID = 0;
            int varOUID = 0;
            string varSelectedOU = "";
            int varSelectedOUCount = 0;

            varCustomerID = Convert.ToInt32((item["CustomerID"]).Text);
            varOUID = Convert.ToInt32((item["OUID"]).Text);

            for (int i = 0; i < cmbOU.Items.Count; i++)
            {
                if ((cmbOU.Items[i].FindControl("chkOU") as CheckBox).Checked == true)
                {
                    varSelectedOU = varSelectedOU + "," + (cmbOU.Items[i].FindControl("lblCode") as Label).Text;
                    varSelectedOUCount++;
                }
            }

            SQL_MyDataSet_Detail_Information = objWSProductionPlanning.ViewCustomerEntry_Report(objLogin_Information.LoginRoleTypeID,
                objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, varOUID,
                varSelectedOU.Substring(1),
                objLogin_Information.LoginOrganizationUnitID == 0 ? cmbOU.Items.Count == varSelectedOUCount ? true : false : false,
                Convert.ToInt32(cmbState.SelectedValue == "" ? "0" : cmbState.SelectedValue),
                Convert.ToInt32(cmbCustomerArea.SelectedValue == "" ? "0" : cmbCustomerArea.SelectedValue),
                Convert.ToInt32(cmbCity.SelectedValue == "" ? "0" : cmbCity.SelectedValue),
                Convert.ToInt32(cmbStation.SelectedValue == "" ? "0" : cmbStation.SelectedValue),
                Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpStartingDate.SelectedDate),
                Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEndingDate.SelectedDate),
                varCustomerID, objLogin_Information.NatureOfBusinessID, 0, 2);

            ViewState["PP_WeekwiseDetails_DataSet"] = SQL_MyDataSet_Detail_Information;
            ViewState["PP_WeekwiseDetails_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();

            grdCustomerDetails.DataSource = SQL_MyDataSet_Detail_Information;
            grdCustomerDetails.DataBind();
            tltpCustomerDetails.Show();
        }

        protected void lnkbtnviewAttempt_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            byte varTypeOfReportID = 6;
            byte varHeaderTypeID = 0;
            string varCustomerCode = (item["Code"].Text).ToString();
            string varMonth = "";
            string varYear = "";
            string varHeaderName = lblScreenInformation.Text;
           
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_CustomerAnalysis_New_Attempts(" + varTypeOfReportID + " ,'" + varHeaderTypeID + "','" + varCustomerCode + "','" + varMonth + "','" + varYear + "','" + varHeaderName + "')", true);
        }

        protected void cmbDuration_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
        }

        protected void cmbStatus_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            ViewCustomerEntry_Report();
        }

        protected void grdCustomerEntry_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdCustomerEntry.DataSource = (ViewState["PP_CustomerEntryReport_DataSet"] as DataSet);
            }
        }

        protected void gridBtnExcel_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            (ViewState["PP_CustomerEntryReport_DataSet"] as DataSet).Tables[0].Columns.Remove("OUID");
            dt = (ViewState["PP_CustomerEntryReport_DataSet"] as DataSet).Tables[0].Copy();

            string FileName = "Customer Entry Report";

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

        protected void grdCustomerEntry_ItemCreated(object sender, GridItemEventArgs e)
        {
            //Below code has been added by rupesh on 06-07-2019 to restrict Export to Excel based on User access..
            if (e.Item.ItemType == GridItemType.CommandItem)
            {
                try
                {
                    if (Convert.ToBoolean((Session["pg_rpt_pp_CustomerEntryReport_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                    {
                        var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
                        BtnExceltoExcel.Visible = false;
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCustomerEntry);

                }

            }
            //End
        }

        protected void grdCustomerDetails_ItemCommand(object source, GridCommandEventArgs e)
        {
            //Below code has been added by rupesh on 06-07-2019 to restrict Export to Excel based on User access..
            if (e.Item.ItemType == GridItemType.CommandItem)
            {
                try
                {
                    if (Convert.ToBoolean((Session["pg_rpt_pp_CustomerEntryReport_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                    {
                        var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
                        BtnExceltoExcel.Visible = false;
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCustomerDetails);

                }

            }
            //End
        }
    }
}