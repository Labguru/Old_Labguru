using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Collections;
using CrystalDecisions.CrystalReports.Engine;
using Telerik.Web.UI;
using Telerik.Web.UI.Grid;
using System.Data.OleDb;
namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_ReceivedCasesDashboard : System.Web.UI.Page
    {
        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["RPT_PP_CustomerAnalysis"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["RPT_PP_CustomerAnalysis"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], false, false, pnlOperationButton, false);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString());
                throw ex;
            }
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
                    //*** Screen wise changes for softwaresubcomponent                  --PP_RPT_CUSTOMERANALYSIS, 
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_ReceivedCases,objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["RPT_PP_CustomerAnalysis"] = SQL_MyScreenInitialInformation_DataSet;
                    //for Page Load Warning Message
                    //string LiveUrl = new BL_Common.Form_Common_Method().Get_LiveUrl();

                    //if (LiveUrl != "")
                    //{
                    //    HyperLiveUrl.Text = LiveUrl;
                    //    HyperLiveUrl.NavigateUrl = LiveUrl;
                    //    tltpPageLoadMessage.Show();
                    //}


                    //BL_Common.Form_Common_Method.Combo_Fill(Session, "", BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerTerritory, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbMonth, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_Last12Month, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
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

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                    //BL_Common.Form_Common_Method.Combo_Fill(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, 0, true, false);

                    grdTurnOver.Visible = false;
                    //SetGridColumnsForTurnOver();

                    ViewState["Export"] = false;
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode, txtCustomerCode.ID, imgbtnFromCustomerCode.ID, "", 0, "");
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
                    if (Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["IsFrench"]) == true)
                      BL_Common.Form_Common_Method.Set_Screen_Control_Text(SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmReceivedCasesDashboard);

                    //BL_Common.Form_Common_Method.InsertPageContolLableInMultiLanguage(frmReceivedCasesDashboard, 3144, 4, "", "labguru", "Common_I18N_New", 0);

                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }
            }

        }

        protected void btnClear_Click(object sender, EventArgs e)
        {

            for (int i = 0; i < cmbMonth.Items.Count; i++)
            {
                (cmbMonth.Items[i].FindControl("chkSelectMonth") as CheckBox).Checked = false;

            }

            for (int i = 0; i < cmbOU.Items.Count; i++)
            {
                (cmbOU.Items[i].FindControl("chkOU") as CheckBox).Checked = false;

            }
            cmbMonth.SelectedValue = "0";
            txtCustomerCode.Text = "";
            hdfCustomerID.Value = "";
            txtCustomerDiscription.Text = "";

            grdTurnOver.DataSource = null;
            grdTurnOver.DataBind();
            grdTurnOver.Visible = false;
            trOld.Visible = false;
            lblRecordCount.Text = "No of Record(s) : " + 0;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
        }
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            //Exit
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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_CustomerAnalysis);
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

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch:
                                    {//
                                        if (varSearchComponent[2].ToString() == txtCustomerCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCustomerID);
                                            varControlArrayList.Add(txtCustomerCode);
                                            varControlArrayList.Add(txtCustomerDiscription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                            if (hdfCustomerID.Value == "")
                                            {

                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                                            }
                                        }

                                    }
                                    break;

                            }
                        }
                    }
                    break;
                //Exit
            }
        }

        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            string varSelectedMonth = "", varSelectedYear = "";
            int varSelectedOUCount = 0;
            string varSelectedOU = "";

            for (int i = 0; i < cmbMonth.Items.Count; i++)
            {
                if ((cmbMonth.Items[i].FindControl("chkSelectMonth") as CheckBox).Checked == true)
                {
                    varSelectedMonth = varSelectedMonth + "," + (cmbMonth.Items[i].FindControl("lblCode") as Label).Text;
                    varSelectedYear = varSelectedYear + "," + (cmbMonth.Items[i].FindControl("lblYear") as Label).Text;
                }
            }

            if (varSelectedMonth == "")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
                ajxmngr.Alert("Please Select Month");
                return;
            }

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
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet ds = new DataSet();
                ds = objWS_ProductionPlanning.PP_ReceivedCasesDashboard(varSelectedMonth == "" ? "0" : varSelectedMonth.Substring(1),
                     varSelectedYear == "" ? "0" : varSelectedYear.Substring(1), Convert.ToInt32(hdfCustomerID.Value == "" ? "0" : hdfCustomerID.Value),
                     objLogin_Information.LoginReferenceID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID, objLogin_Information.NatureOfBusinessID,
                      varSelectedOU.Substring(1), objLogin_Information.LoginOrganizationUnitID == 0 ? cmbOU.Items.Count == varSelectedOUCount ? true : false : false, Convert.ToInt32(cmbDigitalOrImportant.SelectedValue == "" ? "0" : cmbDigitalOrImportant.SelectedValue));

                ViewState["CustomerAnalysis"] = ds;
                lblRecordCount.Visible = true;
                lblRecordCount.Text = "No of Record(s) : " + ds.Tables[0].Rows.Count;

                trOld.Visible = true;
                //foreach (GridColumn col in grdTurnOver.Columns)
                //{
                //    col.Visible = false;
                //}

                //grdTurnOver.Columns[0].Visible = true;
                //grdTurnOver.Columns[1].Visible = true;
                //grdTurnOver.Columns[14].Visible = true;
                //grdTurnOver.Columns[15].Visible = true;
                //grdTurnOver.Columns[16].Visible = true;
                //grdTurnOver.Columns[17].Visible = true;
                //grdTurnOver.Columns[18].Visible = true;
                //grdTurnOver.Columns[19].Visible = true;
                ////grdTurnOver.Columns[20].Visible = true;

                //for (int i = 1; i < cmbMonth.Items.Count; i++)
                //{
                //    if ((cmbMonth.Items[i].FindControl("chkSelectMonth") as CheckBox).Checked == true)
                //    {
                //        grdTurnOver.Columns[GetColumnIndexByNameUnits(grdTurnOver, (cmbMonth.Items[i].FindControl("Label2") as Label).Text)].Visible = true;
                //    }
                //}

                //string varSelectedMonthName = "";
                //int SelectedMonthCount = 0;

                //for (int j = 1; j < cmbMonth.Items.Count; j++)
                //{
                //    if ((cmbMonth.Items[j].FindControl("chkSelectMonth") as CheckBox).Checked == true)
                //    {
                //        varSelectedMonthName = (cmbMonth.Items[j].FindControl("Label2") as Label).Text;

                //        if (varSelectedMonthName != "")
                //        {
                //            if (varSelectedMonthName == grdTurnOver.Columns[GetColumnIndexByUniqueNameUnits(grdTurnOver, (cmbMonth.Items[j].FindControl("Label2") as Label).Text)].HeaderText)
                //            {
                //                grdTurnOver.Columns[GetColumnIndexByUniqueNameUnits(grdTurnOver, (cmbMonth.Items[j].FindControl("Label2") as Label).Text)].HeaderText = grdTurnOver.Columns[GetColumnIndexByNameUnits(grdTurnOver, (cmbMonth.Items[j].FindControl("Label2") as Label).Text)].HeaderText + " - " + (cmbMonth.Items[j].FindControl("lblYear") as Label).Text;
                //            }
                //        }

                //        SelectedMonthCount++;
                //    }
                //}

                for (int i = 1; i < cmbMonth.Items.Count; i++)
                {
                    if ((cmbMonth.Items[i].FindControl("chkSelectMonth") as CheckBox).Checked == false)
                    {
                        ds.Tables[0].Columns.Remove(cmbMonth.Items[i].Text);
                    }
                }

                grdTurnOver.DataSource = ds;
                grdTurnOver.DataBind();
                grdTurnOver.Visible = true;

                if (ds != null && ds.Tables[0].Rows.Count == 0)
                {
                    ajxmngr.Alert("No Data found for selected Filer Criteria");
                }

                cmbMonth.OpenDropDownOnLoad = false;
                ViewState["Export"] = false;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert("Search Fail " + ex.Message);
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdPriceList);
            }
            ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
        }
        protected void imbbtnFromCustomer_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerCode_TextChanged(sender, e);
        }
        protected void txtCustomerCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            if (objLogin_Information.NatureOfBusinessID == Convert.ToByte(BL_Common.Common.Enum_Auto_FI_NatureOfBusiness.Manufacturing))
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow,
                   (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, 0, objLogin_Information.LoginUserID, txtCustomerCode.Text.Trim(), false, false, true, 0, 0);

            }
            else
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID,
                    objLogin_Information.LoginOrganizationID,
                    objLogin_Information.LoginUserID,
                    txtCustomerCode.Text.Trim(), false, true, true, 0,
                    467);
            }
            hdfCustomerID.Value = My_DataRow["ID"].ToString();
            txtCustomerCode.Text = My_DataRow["Code"].ToString();
            txtCustomerDiscription.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;

            if (My_DataRow["Description"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
            ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
        }

        protected void chkMonth_CheckedChanged(object sender, EventArgs e)
        {
            cmbMonth.OpenDropDownOnLoad = true;
            if (((sender as CheckBox).Parent).ID == "i0")
            {
                for (int i = 0; i < cmbMonth.Items.Count; i++)
                {
                    (cmbMonth.Items[i].FindControl("chkSelectMonth") as CheckBox).Checked = (sender as CheckBox).Checked;
                }
            }
            else
            {
                BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbMonth.ID, false);
            }
            ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
        }

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            if (ViewState["CustomerAnalysis"] != null)
            {
                dt = (ViewState["CustomerAnalysis"] as DataSet).Tables[0].Copy();
                string FileName = "CustomerAnalysis";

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
        }

        protected void grdTurnOver_ItemCommand(object sender, GridCommandEventArgs e)
        {
            try
            {
                switch (e.CommandName)
                {
                    case RadGrid.ExportToExcelCommandName:
                        //grdTurnOver.PageSize = grdTurnOver.MasterTableView.VirtualItemCount;
                        grdTurnOver.ExportSettings.ExportOnlyData = true;
                        grdTurnOver.ExportSettings.IgnorePaging = true;
                        grdTurnOver.ExportSettings.OpenInNewWindow = true;
                        grdTurnOver.MasterTableView.ExportToExcel();
                        ViewState["Export"] = true;

                        break;
                    default: break;
                }
            }
            catch (Exception Ex)
            {
                ajxmngr.Alert(Ex.Message);
            }
        }
        protected void grdTurnOver_CustomAggregate(object sender, GridCustomAggregateEventArgs e)
        {
        }
        protected void grdTurnOver_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Export"]) == false)
            {
                for (int i = 0; i < grdTurnOver.Items.Count; i++)
                {
                    foreach (GridColumn col in grdTurnOver.Columns)
                    {
                        if (col.Visible)
                        {
                            if (grdTurnOver.Items[i][col.UniqueName].Text == "&nbsp;")
                            {
                                grdTurnOver.Items[i][col.UniqueName].Text = "0";
                            }
                            else if (col.DataType == typeof(System.Decimal))
                            {
                                grdTurnOver.Items[i][col.UniqueName].Text = Convert.ToDouble(grdTurnOver.Items[i][col.UniqueName].Text).ToString();
                            }
                        }
                    }
                }
            }
            ViewState["Export"] = true;
        }
        protected void grdTurnOver_SortCommand(object source, Telerik.Web.UI.GridSortCommandEventArgs e)
        {
            GridSortExpression sortExpr = new GridSortExpression();
            sortExpr.FieldName = e.SortExpression;
            // string varDataSetSort = "";
            if (e.NewSortOrder == GridSortOrder.Ascending)
            {
                sortExpr.SortOrder = GridSortOrder.Ascending;
                //   varDataSetSort = "DESC";
            }
            else if (e.NewSortOrder == GridSortOrder.Descending)
            {
                sortExpr.SortOrder = GridSortOrder.Descending;
                //  varDataSetSort = "ASC";

            }
            else if (e.NewSortOrder == GridSortOrder.None)
            {
                sortExpr.SortOrder = GridSortOrder.None;
            }
            
            e.Item.OwnerTableView.SortExpressions.AddSortExpression(sortExpr);
            grdTurnOver.Rebind();
        }
        protected void grdTurnOver_ItemDataBound(object sender, GridItemEventArgs e)
        {

        }
        protected void grdTurnOver_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdTurnOver.DataSource = (ViewState["CustomerAnalysis"] as DataSet).Tables[0];
            }
        }
        protected void grdTurnOver_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            grdTurnOver.Rebind();
        }

        private void SetGridColumnsForTurnOver()
        {
            GridBoundColumn Code = new GridBoundColumn();
            grdTurnOver.MasterTableView.Columns.Add(Code);
            Code.HeaderText = "Code";
            Code.UniqueName = "Code";
            Code.DataField = "Code";
            Code.HeaderStyle.Font.Bold = true;
            Code.HeaderStyle.Width = System.Web.UI.WebControls.Unit.Pixel(50);

            GridBoundColumn Customer = new GridBoundColumn();
            grdTurnOver.MasterTableView.Columns.Add(Customer);
            Customer.HeaderText = "Customer";
            Customer.UniqueName = "Customer";
            Customer.DataField = "Customer";
            Customer.HeaderStyle.Font.Bold = true;
            Customer.HeaderStyle.Width = System.Web.UI.WebControls.Unit.Pixel(150);

            GridBoundColumn Jan = new GridBoundColumn(); //2 tp
            grdTurnOver.MasterTableView.Columns.Add(Jan);
            Jan.HeaderText = "Jan";
            Jan.UniqueName = "Jan";
            Jan.DataField = "Jan";
            Jan.ItemStyle.VerticalAlign = VerticalAlign.Top;
            Jan.ItemStyle.HorizontalAlign = HorizontalAlign.Right;
            Jan.Aggregate = GridAggregateFunction.Sum;
            Jan.FooterText = "Total:";
            Jan.FooterStyle.HorizontalAlign = HorizontalAlign.Right;
            Jan.DataFormatString = "{0:f2}";
            Jan.HeaderStyle.Font.Bold = true;
            Jan.DataType = typeof(System.Decimal);

            GridBoundColumn Feb = new GridBoundColumn();
            grdTurnOver.MasterTableView.Columns.Add(Feb);
            Feb.HeaderText = "Feb";
            Feb.UniqueName = "Feb";
            Feb.DataField = "Feb";
            Feb.ItemStyle.VerticalAlign = VerticalAlign.Top;
            Feb.ItemStyle.HorizontalAlign = HorizontalAlign.Right;
            Feb.Aggregate = GridAggregateFunction.Sum;
            Feb.FooterText = "Total:";
            Feb.FooterStyle.HorizontalAlign = HorizontalAlign.Right;
            Feb.DataFormatString = "{0:f2}";
            Feb.HeaderStyle.Font.Bold = true;
            Feb.DataType = typeof(System.Decimal);

            GridBoundColumn Mar = new GridBoundColumn();
            grdTurnOver.MasterTableView.Columns.Add(Mar);
            Mar.HeaderText = "Mar";
            Mar.UniqueName = "Mar";
            Mar.DataField = "Mar";
            Mar.ItemStyle.VerticalAlign = VerticalAlign.Top;
            Mar.ItemStyle.HorizontalAlign = HorizontalAlign.Right;
            Mar.Aggregate = GridAggregateFunction.Sum;
            Mar.FooterText = "Total:";
            Mar.FooterStyle.HorizontalAlign = HorizontalAlign.Right;
            Mar.DataFormatString = "{0:f2}";
            Mar.HeaderStyle.Font.Bold = true;
            Mar.DataType = typeof(System.Decimal);

            GridBoundColumn Apr = new GridBoundColumn();
            grdTurnOver.MasterTableView.Columns.Add(Apr);
            Apr.HeaderText = "Apr";
            Apr.UniqueName = "Apr";
            Apr.DataField = "Apr";
            Apr.ItemStyle.VerticalAlign = VerticalAlign.Top;
            Apr.ItemStyle.HorizontalAlign = HorizontalAlign.Right;
            Apr.Aggregate = GridAggregateFunction.Sum;
            Apr.FooterText = "Total:";
            Apr.FooterStyle.HorizontalAlign = HorizontalAlign.Right;
            Apr.DataFormatString = "{0:f2}";
            Apr.HeaderStyle.Font.Bold = true;
            Apr.DataType = typeof(System.Decimal);

            GridBoundColumn May = new GridBoundColumn();
            grdTurnOver.MasterTableView.Columns.Add(May);
            May.HeaderText = "May";
            May.UniqueName = "May";
            May.DataField = "May";
            May.ItemStyle.VerticalAlign = VerticalAlign.Top;
            May.ItemStyle.HorizontalAlign = HorizontalAlign.Right;
            May.Aggregate = GridAggregateFunction.Sum;
            May.FooterText = "Total:";
            May.FooterStyle.HorizontalAlign = HorizontalAlign.Right;
            May.DataFormatString = "{0:f2}";
            May.HeaderStyle.Font.Bold = true;
            May.DataType = typeof(System.Decimal);

            GridBoundColumn Jun = new GridBoundColumn();
            grdTurnOver.MasterTableView.Columns.Add(Jun);
            Jun.HeaderText = "Jun";
            Jun.UniqueName = "Jun";
            Jun.DataField = "Jun";
            Jun.ItemStyle.VerticalAlign = VerticalAlign.Top;
            Jun.ItemStyle.HorizontalAlign = HorizontalAlign.Right;
            Jun.Aggregate = GridAggregateFunction.Sum;
            Jun.FooterText = "Total:";
            Jun.FooterStyle.HorizontalAlign = HorizontalAlign.Right;
            Jun.DataFormatString = "{0:f2}";
            Jun.HeaderStyle.Font.Bold = true;
            Jun.DataType = typeof(System.Decimal);

            GridBoundColumn Jul = new GridBoundColumn();
            grdTurnOver.MasterTableView.Columns.Add(Jul);
            Jul.HeaderText = "Jul";
            Jul.UniqueName = "Jul";
            Jul.DataField = "Jul";
            Jul.ItemStyle.VerticalAlign = VerticalAlign.Top;
            Jul.ItemStyle.HorizontalAlign = HorizontalAlign.Right;
            Jul.Aggregate = GridAggregateFunction.Sum;
            Jul.FooterText = "Total:";
            Jul.FooterStyle.HorizontalAlign = HorizontalAlign.Right;
            Jul.DataFormatString = "{0:f2}";
            Jul.HeaderStyle.Font.Bold = true;
            Jul.DataType = typeof(System.Decimal);

            GridBoundColumn Aug = new GridBoundColumn();
            grdTurnOver.MasterTableView.Columns.Add(Aug);
            Aug.HeaderText = "Aug";
            Aug.UniqueName = "Aug";
            Aug.DataField = "Aug";
            Aug.ItemStyle.VerticalAlign = VerticalAlign.Top;
            Aug.ItemStyle.HorizontalAlign = HorizontalAlign.Right;
            Aug.Aggregate = GridAggregateFunction.Sum;
            Aug.FooterText = "Total:";
            Aug.FooterStyle.HorizontalAlign = HorizontalAlign.Right;
            Aug.DataFormatString = "{0:f2}";
            Aug.HeaderStyle.Font.Bold = true;
            Aug.DataType = typeof(System.Decimal);


            GridBoundColumn Sep = new GridBoundColumn();
            grdTurnOver.MasterTableView.Columns.Add(Sep);
            Sep.HeaderText = "Sep";
            Sep.UniqueName = "Sep";
            Sep.DataField = "Sep";
            Sep.ItemStyle.VerticalAlign = VerticalAlign.Top;
            Sep.ItemStyle.HorizontalAlign = HorizontalAlign.Right;
            Sep.Aggregate = GridAggregateFunction.Sum;
            Sep.FooterText = "Total:";
            Sep.FooterStyle.HorizontalAlign = HorizontalAlign.Right;
            Sep.DataFormatString = "{0:f2}";
            Sep.HeaderStyle.Font.Bold = true;
            Sep.DataType = typeof(System.Decimal);

            GridBoundColumn Oct = new GridBoundColumn();
            grdTurnOver.MasterTableView.Columns.Add(Oct);
            Oct.HeaderText = "Oct";
            Oct.UniqueName = "Oct";
            Oct.DataField = "Oct";
            Oct.ItemStyle.VerticalAlign = VerticalAlign.Top;
            Oct.ItemStyle.HorizontalAlign = HorizontalAlign.Right;
            Oct.Aggregate = GridAggregateFunction.Sum;
            Oct.FooterText = "Total:";
            Oct.FooterStyle.HorizontalAlign = HorizontalAlign.Right;
            Oct.DataFormatString = "{0:f2}";
            Oct.HeaderStyle.Font.Bold = true;
            Oct.DataType = typeof(System.Decimal);

            GridBoundColumn Nov = new GridBoundColumn();
            grdTurnOver.MasterTableView.Columns.Add(Nov);
            Nov.HeaderText = "Nov";
            Nov.UniqueName = "Nov";
            Nov.DataField = "Nov";
            Nov.ItemStyle.VerticalAlign = VerticalAlign.Top;
            Nov.ItemStyle.HorizontalAlign = HorizontalAlign.Right;
            Nov.Aggregate = GridAggregateFunction.Sum;
            Nov.FooterText = "Total:";
            Nov.FooterStyle.HorizontalAlign = HorizontalAlign.Right;
            Nov.DataFormatString = "{0:f2}";
            Nov.HeaderStyle.Font.Bold = true;
            Nov.DataType = typeof(System.Decimal);

            GridBoundColumn Dec = new GridBoundColumn();
            grdTurnOver.MasterTableView.Columns.Add(Dec);
            Dec.HeaderText = "Dec";
            Dec.UniqueName = "Dec";
            Dec.DataField = "Dec";
            Dec.ItemStyle.VerticalAlign = VerticalAlign.Top;
            Dec.ItemStyle.HorizontalAlign = HorizontalAlign.Right;
            Dec.Aggregate = GridAggregateFunction.Sum;
            Dec.FooterText = "Total:";
            Dec.FooterStyle.HorizontalAlign = HorizontalAlign.Right;
            Dec.DataFormatString = "{0:f2}";
            Dec.HeaderStyle.Font.Bold = true;
            Dec.DataType = typeof(System.Decimal);

            GridBoundColumn Week1 = new GridBoundColumn();
            grdTurnOver.MasterTableView.Columns.Add(Week1);
            Week1.HeaderText = "Week 1";
            Week1.UniqueName = "Week 1";
            Week1.DataField = "Week 1";
            Week1.ItemStyle.VerticalAlign = VerticalAlign.Top;
            Week1.ItemStyle.HorizontalAlign = HorizontalAlign.Right;
            Week1.Aggregate = GridAggregateFunction.Sum;
            Week1.FooterText = "Total:";
            Week1.FooterStyle.HorizontalAlign = HorizontalAlign.Right;
            Week1.DataFormatString = "{0:f2}";
            Week1.HeaderStyle.Font.Bold = true;
            Week1.DataType = typeof(System.Decimal);

            GridBoundColumn Week2 = new GridBoundColumn();
            grdTurnOver.MasterTableView.Columns.Add(Week2);
            Week2.HeaderText = "Week 2";
            Week2.UniqueName = "Week 2";
            Week2.DataField = "Week 2";
            Week2.ItemStyle.VerticalAlign = VerticalAlign.Top;
            Week2.ItemStyle.HorizontalAlign = HorizontalAlign.Right;
            Week2.Aggregate = GridAggregateFunction.Sum;
            Week2.FooterText = "Total:";
            Week2.FooterStyle.HorizontalAlign = HorizontalAlign.Right;
            Week2.DataFormatString = "{0:f2}";
            Week2.HeaderStyle.Font.Bold = true;
            Week2.DataType = typeof(System.Decimal);


            GridBoundColumn Week3 = new GridBoundColumn();
            grdTurnOver.MasterTableView.Columns.Add(Week3);
            Week3.HeaderText = "Week 3";
            Week3.UniqueName = "Week 3";
            Week3.DataField = "Week 3";
            Week3.ItemStyle.VerticalAlign = VerticalAlign.Top;
            Week3.ItemStyle.HorizontalAlign = HorizontalAlign.Right;
            Week3.Aggregate = GridAggregateFunction.Sum;
            Week3.FooterText = "Total:";
            Week3.FooterStyle.HorizontalAlign = HorizontalAlign.Right;
            Week3.DataFormatString = "{0:f2}";
            Week3.HeaderStyle.Font.Bold = true;
            Week3.DataType = typeof(System.Decimal);

            GridBoundColumn Week4 = new GridBoundColumn();
            grdTurnOver.MasterTableView.Columns.Add(Week4);
            Week4.HeaderText = "Week 4";
            Week4.UniqueName = "Week 4";
            Week4.DataField = "Week 4";
            Week4.ItemStyle.VerticalAlign = VerticalAlign.Top;
            Week4.ItemStyle.HorizontalAlign = HorizontalAlign.Right;
            Week4.Aggregate = GridAggregateFunction.Sum;
            Week4.FooterText = "Total:";
            Week4.FooterStyle.HorizontalAlign = HorizontalAlign.Right;
            Week4.DataFormatString = "{0:f2}";
            Week4.HeaderStyle.Font.Bold = true;
            Week4.DataType = typeof(System.Decimal);

            GridBoundColumn WeekTotal = new GridBoundColumn();
            grdTurnOver.MasterTableView.Columns.Add(WeekTotal);
            WeekTotal.HeaderText = "Month Total";
            WeekTotal.UniqueName = "WeekTotal";
            WeekTotal.DataField = "WeekTotal";
            WeekTotal.ItemStyle.VerticalAlign = VerticalAlign.Top;
            WeekTotal.ItemStyle.HorizontalAlign = HorizontalAlign.Right;
            WeekTotal.Aggregate = GridAggregateFunction.Sum;
            WeekTotal.FooterText = "Total:";
            WeekTotal.FooterStyle.HorizontalAlign = HorizontalAlign.Right;
            WeekTotal.DataFormatString = "{0:f2}";
            WeekTotal.HeaderStyle.Font.Bold = true;
            WeekTotal.DataType = typeof(System.Decimal);

            GridBoundColumn Total = new GridBoundColumn();
            grdTurnOver.MasterTableView.Columns.Add(Total);
            Total.HeaderText = "Grand Total";
            Total.UniqueName = "Total";
            Total.DataField = "Total";
            Total.ItemStyle.VerticalAlign = VerticalAlign.Top;
            Total.ItemStyle.HorizontalAlign = HorizontalAlign.Right;
            Total.Aggregate = GridAggregateFunction.Sum;
            Total.FooterText = "Total:";
            Total.FooterStyle.HorizontalAlign = HorizontalAlign.Right;
            Total.DataFormatString = "{0:f2}";
            Total.HeaderStyle.Font.Bold = true;
            Total.DataType = typeof(System.Decimal);

            //GridBoundColumn Currency = new GridBoundColumn();
            //grdTurnOver.MasterTableView.Columns.Add(Currency);
            //Currency.HeaderText = "Currency";
            //Currency.UniqueName = "Currency";
            //Currency.DataField = "Currency";
            //Currency.HeaderStyle.Font.Bold = true;
            //Currency.HeaderStyle.Width = System.Web.UI.WebControls.Unit.Pixel(50);

        }

        private int GetColumnIndexByNameUnits(RadGrid grid, string name)
        {
            try
            {
                foreach (GridColumn Gcol in grid.Columns)
                {
                    if (Gcol.HeaderText.ToLower().Trim() == name.ToLower().Trim())
                    {
                        return grid.Columns.IndexOf(Gcol);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return -1;
        }

        protected void grdUnitsConsolidated_ColumnCreating(object sender, GridColumnCreatingEventArgs e)
        {

        }

        private int GetColumnIndexByUniqueNameUnits(RadGrid grid, string uniquename)
        {
            try
            {
                foreach (GridColumn Gcol in grid.Columns)
                {
                    if (Gcol.UniqueName.ToLower().Trim() == uniquename.ToLower().Trim())
                    {
                        return grid.Columns.IndexOf(Gcol);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
                    return -1;
        }

        protected void grdTurnOver_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item.ItemType == GridItemType.CommandItem)
            {
                try
                {
                    if (Convert.ToBoolean((ViewState["RPT_PP_CustomerAnalysis"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                    {
                        var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
                        BtnExceltoExcel.Visible = false;
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdTurnOver);

                }

            }
            //End
        }
    }
}
