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

namespace DentaSoft.Dashboard
{
    public partial class pg_Cad_Cam_Dashboard : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_PP_MCustomerRequestType = 0;
        const string pconst_grdJobDelivery_ProductHours = "ProductHours";
        const string pconst_grdJobDelivery_TodaysCases = "TodaysCases";
        const string pconst_grdJobDelivery_Open = "1000";
        const string pconst_grdJobDelivery_InProcess = "1005";
        const string pconst_grdJobDelivery_Completed = "1006";
        const string pconst_grdJobDelivery_Cancelled = "1007";
        const string pconst_grdJobDelivery_Delivered = "Delivered";
        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        string FooterTodays = string.Empty;
        string FooterOpen = string.Empty;
        string FooterInProcess = string.Empty;
        string FooterCompleted = string.Empty;
        string FooterCancelled = string.Empty;
        #endregion


        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["Dashboard_Cad-Cam_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["Dashboard_Ticket_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, false);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString());
                throw ex;
            }
        }
        #endregion


        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode, txtCustomerCode.ID, imgbtnFromCustomerCode.ID, "", 0, "");
        }
        #endregion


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
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_Cad_Cam_Dashboard, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["Dashboard_Cad-Cam_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    dtpStartingDate.SelectedDate = objLogin_Information.ServerDate.AddMonths(-1);
                    dtpEndingDate.SelectedDate = objLogin_Information.ServerDate;

                    Set_Atribute_For_Search_Component_And_Link_Window();
                    ViewState["grdCadCamDashboard"] = true;
                    ViewState["grdCadCamDashboardOpen"] = true;
                    ViewState["grdCadCamDashboardInProcess"] = true;
                    RefreshGrid();

                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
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
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
            }
        }

        private void Clear_Page_Control()
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                txtCustomerCode.Text = "";
                txtCustomerDiscription.Text = "";
                hdFCustomerID.Value = "0";
                cmbOffice.SelectedValue = "0";
                cmbOffice.Text = "";
                CmbDoctor.SelectedValue = "0";
                CmbDoctor.Text = "";
                //cmbDashboardType.SelectedValue = "1";
                cmbOffice.Items.Clear();
                CmbDoctor.Items.Clear();
                dtpStartingDate.SelectedDate = objLogin_Information.ServerDate.AddMonths(-1);
                dtpEndingDate.SelectedDate = objLogin_Information.ServerDate;
                if (ViewState["DashBoard_Dataset"] != null)
                {
                    (ViewState["DashBoard_Dataset"] as DataSet).Tables[0].Rows.Clear();
                    grdCadCamDashboard.DataSource = (ViewState["DashBoard_Dataset"] as DataSet).Tables[0];
                    grdCadCamDashboard.DataBind();
                }

                if (ViewState["DashBoard_CadCamDetails_Open_Dataset"] != null)
                {
                    (ViewState["DashBoard_CadCamDetails_Open_Dataset"] as DataTable).Rows.Clear();
                    grdCadCamDashboardOpen.DataSource = (ViewState["DashBoard_CadCamDetails_Open_Dataset"] as DataTable);
                    grdCadCamDashboardOpen.DataBind();
                    grdCadCamDashboardOpen.Visible = false;
                    lblgrdCadCamDashboardDetails.Visible = false;
                }

                if (ViewState["DashBoard_CadCamDetails_InProcess_Dataset"] != null)
                {
                    (ViewState["DashBoard_CadCamDetails_InProcess_Dataset"] as DataTable).Rows.Clear();
                    grdCadCamDashboardInProcess.DataSource = (ViewState["DashBoard_CadCamDetails_InProcess_Dataset"] as DataTable);
                    grdCadCamDashboardInProcess.DataBind();
                    grdCadCamDashboardInProcess.Visible = false;
                    lblgrdCadCamDashboardDetails.Visible = false;
                }
                

                ViewState["Set_Edit_Delete_Column"] = true;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        protected void cmbDashboardType_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            Clear_Page_Control();
            RefreshGrid();
        }

        private void RefreshGrid()
        {

            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataSet MyDataset = new DataSet();

            //byte SituationID = 0;
            //for (SituationID = 0; SituationID <= 2; SituationID++)
            //{
                MyDataset = objWS_ProductionPlanning.View_CadCam_Dashboard((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Cad_Cam_Dashboard, objLogin_Information.NatureOfBusinessID, Convert.ToInt32(hdFCustomerID.Value == "" ? "0" : hdFCustomerID.Value),
                    Convert.ToInt32(cmbOffice.SelectedValue == "" ? "0" : cmbOffice.SelectedValue),
                    CmbDoctor.Text.ToString().Trim(),
                    Convert.ToInt32(cmbDashboardType.SelectedValue == "" ? "0" : cmbDashboardType.SelectedValue),
                    Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpStartingDate.SelectedDate),
                    Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEndingDate.SelectedDate), 1, 0,
                    objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginReferenceID,
                    objLogin_Information.LoginOrganizationUnitID, true,0);

               // if (SituationID == 0)
               // {
                    ViewState["grdCadCamDashboard"] = true;
                
                    ViewState["DashBoard_Dataset"] = MyDataset;
                    if (MyDataset != null && MyDataset.Tables.Count > 0)
                    {
                        grdCadCamDashboard.DataSource = MyDataset;
                        grdCadCamDashboard.DataBind();
                    }
                //}
                //else if (SituationID == 1)
                //{
                //    ViewState["grdCadCamDashboardOpen"] = true;
                  
                //    ViewState["DashBoard_CadCamDetails_Open_Dataset"] = MyDataset;
                //    if (MyDataset != null && MyDataset.Tables.Count > 0)
                //    {
                //        grdCadCamDashboardOpen.DataSource = MyDataset;
                //        grdCadCamDashboardOpen.DataBind();
                //    }
                //}
                //else if (SituationID == 2)
                //{
                //    ViewState["grdCadCamDashboardInProcess"] = true;
                //    ViewState["DashBoard_CadCamDetails_InProcess_Dataset"] = MyDataset;
                //    if (MyDataset != null && MyDataset.Tables.Count > 0)
                //    {
                //        grdCadCamDashboardInProcess.DataSource = MyDataset;
                //        grdCadCamDashboardInProcess.DataBind();
                //    }
                }

        protected void grdCadCamDashboard_ItemCommand(object source, GridCommandEventArgs e)
        {
            if ((grdCadCamDashboard.EditItems.Count != 0) && (e.CommandName == RadGrid.EditCommandName))
            {
                e.Canceled = true;
                return;
            }

            if (e.CommandName == "RowClick")
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                DataSet MyDataset = new DataSet();

                int varProductHours = 0;
                varProductHours = Convert.ToInt32((ViewState["DashBoard_Dataset"] as DataSet).Tables[0].Rows[e.Item.ItemIndex]["Hrs"]);
                ViewState["varProductHours"] = varProductHours;
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                MyDataset = objWS_ProductionPlanning.View_CadCam_Dashboard((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Cad_Cam_Dashboard, objLogin_Information.NatureOfBusinessID, Convert.ToInt32(hdFCustomerID.Value == "" ? "0" : hdFCustomerID.Value),
                Convert.ToInt32(cmbOffice.SelectedValue == "" ? "0" : cmbOffice.SelectedValue),
                CmbDoctor.Text.ToString().Trim(),
                Convert.ToInt32(cmbDashboardType.SelectedValue == "" ? "0" : cmbDashboardType.SelectedValue),
                Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpStartingDate.SelectedDate),
                Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEndingDate.SelectedDate), 1, 1,
                objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginReferenceID,
                objLogin_Information.LoginOrganizationUnitID, true,
                varProductHours);


                ViewState["grdCadCamDashboardOpen"] = true;
                ViewState["DashBoard_CadCamDetails_Open_Dataset"] = MyDataset.Tables[0];
                if (MyDataset != null && MyDataset.Tables.Count > 0)
                {
                    lblgrdCadCamDashboardDetails.Visible = true;
                    grdCadCamDashboardOpen.Visible = true;
                    grdCadCamDashboardOpen.DataSource = MyDataset.Tables[0];
                    grdCadCamDashboardOpen.DataBind();
                }
                else
                {
                    lblgrdCadCamDashboardDetails.Visible = false;
                    grdCadCamDashboardOpen.Visible = false;
                }

                ViewState["grdCadCamDashboardInProcess"] = true;
                ViewState["DashBoard_CadCamDetails_InProcess_Dataset"] = MyDataset.Tables[1];
                if (MyDataset != null && MyDataset.Tables.Count > 0)
                {
                    lblgrdCadCamDashboardDetails.Visible = true;
                    grdCadCamDashboardInProcess.Visible = true;
                    grdCadCamDashboardInProcess.DataSource = MyDataset.Tables[1];
                    grdCadCamDashboardInProcess.DataBind();
                }
                else
                {
                    lblgrdCadCamDashboardDetails.Visible = false;
                    grdCadCamDashboardInProcess.Visible = false;
                }

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCadCamDashboard);

            }
        }

        protected void grdCadCamDashboard_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdCadCamDashboard, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);


           
            if (e.Item is GridEditableItem)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                if (cmbDashboardType.SelectedValue == "2")
                {
                    grdCadCamDashboard.Columns[4].HeaderText = "Delivered";
                  //  grdCadCamDashboard.Columns[4].UniqueName = "Delivered";
                    (item[pconst_grdJobDelivery_TodaysCases].Controls[0] as HyperLink).NavigateUrl = "pg_pp_MillingCenter_Dashboard.aspx?Status=" + 0 + "&Hours=" + -1 + "&PHours=" + (ViewState["DashBoard_Dataset"] as DataSet).Tables[0].Rows[e.Item.ItemIndex]["HRS"];
                    (item[pconst_grdJobDelivery_Open].Controls[0] as HyperLink).NavigateUrl = "pg_pp_MillingCenter_Dashboard.aspx?Status=" + 1000 + "&Hours=" + -1 + "&PHours=" + (ViewState["DashBoard_Dataset"] as DataSet).Tables[0].Rows[e.Item.ItemIndex]["HRS"];
                    (item[pconst_grdJobDelivery_InProcess].Controls[0] as HyperLink).NavigateUrl = "pg_pp_MillingCenter_Dashboard.aspx?Status=" + 1005 + "&Hours=" + -1 + "&PHours=" + (ViewState["DashBoard_Dataset"] as DataSet).Tables[0].Rows[e.Item.ItemIndex]["HRS"];
                    (item[pconst_grdJobDelivery_Delivered].Controls[0] as HyperLink).NavigateUrl = "pg_pp_MillingCenter_Dashboard.aspx?Status=" + 1006 + "&Hours=" + -1 + "&PHours=" + (ViewState["DashBoard_Dataset"] as DataSet).Tables[0].Rows[e.Item.ItemIndex]["HRS"];
                    (item[pconst_grdJobDelivery_Cancelled].Controls[0] as HyperLink).NavigateUrl = "pg_pp_MillingCenter_Dashboard.aspx?Status=" + 1007 + "&Hours=" + -1 + "&PHours=" + (ViewState["DashBoard_Dataset"] as DataSet).Tables[0].Rows[e.Item.ItemIndex]["HRS"];
                }
                else
                {
                    grdCadCamDashboard.Columns[4].HeaderText = "Completed";
                    (item[pconst_grdJobDelivery_TodaysCases].Controls[0] as HyperLink).NavigateUrl = "pg_CaseEntry_Dashboard.aspx?Status=" + 0 + "&Hours=" + -1 + "&PHours=" + (ViewState["DashBoard_Dataset"] as DataSet).Tables[0].Rows[e.Item.ItemIndex]["HRS"];
                    (item[pconst_grdJobDelivery_Open].Controls[0] as HyperLink).NavigateUrl = "pg_CaseEntry_Dashboard.aspx?Status=" + 1000 + "&Hours=" + -1 + "&PHours=" + (ViewState["DashBoard_Dataset"] as DataSet).Tables[0].Rows[e.Item.ItemIndex]["HRS"];
                    (item[pconst_grdJobDelivery_InProcess].Controls[0] as HyperLink).NavigateUrl = "pg_CaseEntry_Dashboard.aspx?Status=" + 1005 + "&Hours=" + -1 + "&PHours=" + (ViewState["DashBoard_Dataset"] as DataSet).Tables[0].Rows[e.Item.ItemIndex]["HRS"];
                    (item[pconst_grdJobDelivery_Delivered].Controls[0] as HyperLink).NavigateUrl = "pg_CaseEntry_Dashboard.aspx?Status=" + 1006 + "&Hours=" + -1 + "&PHours=" + (ViewState["DashBoard_Dataset"] as DataSet).Tables[0].Rows[e.Item.ItemIndex]["HRS"];
                    (item[pconst_grdJobDelivery_Cancelled].Controls[0] as HyperLink).NavigateUrl = "pg_CaseEntry_Dashboard.aspx?Status=" + 1007 + "&Hours=" + -1 + "&PHours=" + (ViewState["DashBoard_Dataset"] as DataSet).Tables[0].Rows[e.Item.ItemIndex]["HRS"];
                }

                (item[pconst_grdJobDelivery_TodaysCases].Controls[0] as HyperLink).Text = (item[pconst_grdJobDelivery_TodaysCases].Controls[0] as HyperLink).Text == "" ? "0" : (item[pconst_grdJobDelivery_TodaysCases].Controls[0] as HyperLink).Text;
                (item[pconst_grdJobDelivery_Open].Controls[0] as HyperLink).Text = (item[pconst_grdJobDelivery_Open].Controls[0] as HyperLink).Text == "" ? "0" : (item[pconst_grdJobDelivery_Open].Controls[0] as HyperLink).Text;
                (item[pconst_grdJobDelivery_InProcess].Controls[0] as HyperLink).Text = (item[pconst_grdJobDelivery_InProcess].Controls[0] as HyperLink).Text == "" ? "0" : (item[pconst_grdJobDelivery_InProcess].Controls[0] as HyperLink).Text;
                (item[pconst_grdJobDelivery_Delivered].Controls[0] as HyperLink).Text = (item[pconst_grdJobDelivery_Delivered].Controls[0] as HyperLink).Text == "" ? "0" : (item[pconst_grdJobDelivery_Delivered].Controls[0] as HyperLink).Text;
                (item[pconst_grdJobDelivery_Cancelled].Controls[0] as HyperLink).Text = (item[pconst_grdJobDelivery_Cancelled].Controls[0] as HyperLink).Text == "" ? "0" : (item[pconst_grdJobDelivery_Cancelled].Controls[0] as HyperLink).Text;
                (item[pconst_grdJobDelivery_Completed].Controls[0] as HyperLink).Text = (item[pconst_grdJobDelivery_Completed].Controls[0] as HyperLink).Text == "" ? "0" : (item[pconst_grdJobDelivery_Completed].Controls[0] as HyperLink).Text;
               

                (item[pconst_grdJobDelivery_TodaysCases].Controls[0] as HyperLink).ForeColor = System.Drawing.Color.Blue;
                (item[pconst_grdJobDelivery_Open].Controls[0] as HyperLink).ForeColor = System.Drawing.Color.Blue;
                (item[pconst_grdJobDelivery_InProcess].Controls[0] as HyperLink).ForeColor = System.Drawing.Color.Blue;
                (item[pconst_grdJobDelivery_Delivered].Controls[0] as HyperLink).ForeColor= System.Drawing.Color.Blue;
                (item[pconst_grdJobDelivery_Cancelled].Controls[0] as HyperLink).ForeColor= System.Drawing.Color.Blue;
                (item[pconst_grdJobDelivery_Completed].Controls[0] as HyperLink).ForeColor = System.Drawing.Color.Blue;

                if ((item[pconst_grdJobDelivery_TodaysCases].Controls[0] as HyperLink).Text == "0")
                    (item[pconst_grdJobDelivery_TodaysCases].Controls[0] as HyperLink).Enabled = false;
                else
                    (item[pconst_grdJobDelivery_TodaysCases].Controls[0] as HyperLink).Enabled = true;
                if ((item[pconst_grdJobDelivery_Open].Controls[0] as HyperLink).Text == "0")

                    (item[pconst_grdJobDelivery_Open].Controls[0] as HyperLink).Enabled = false;
                else
                    (item[pconst_grdJobDelivery_Open].Controls[0] as HyperLink).Enabled = true;
                if ((item[pconst_grdJobDelivery_InProcess].Controls[0] as HyperLink).Text == "0")
                    (item[pconst_grdJobDelivery_InProcess].Controls[0] as HyperLink).Enabled = false;
                else
                    (item[pconst_grdJobDelivery_InProcess].Controls[0] as HyperLink).Enabled = true;

                if ((item[pconst_grdJobDelivery_Delivered].Controls[0] as HyperLink).Text == "0")
                    (item[pconst_grdJobDelivery_Delivered].Controls[0] as HyperLink).Enabled = false;
                else
                    (item[pconst_grdJobDelivery_Delivered].Controls[0] as HyperLink).Enabled = true;

                if ((item[pconst_grdJobDelivery_Cancelled].Controls[0] as HyperLink).Text == "0")
                    (item[pconst_grdJobDelivery_Cancelled].Controls[0] as HyperLink).Enabled = false;
                else
                    (item[pconst_grdJobDelivery_Cancelled].Controls[0] as HyperLink).Enabled = true;
            }
        }

        protected void grdCadCamDashboardOpen_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                if (cmbDashboardType.SelectedValue == "2")
                {
                    if ((item["Open"].FindControl("lblOpenCountVal") as HyperLink) != null)
                        (item["Open"].FindControl("lblOpenCountVal") as HyperLink).NavigateUrl = "pg_pp_MillingCenter_Dashboard.aspx?Status=" + 1000 + "&Hours=" + (ViewState["DashBoard_CadCamDetails_Open_Dataset"] as DataTable).Rows[e.Item.ItemIndex]["HRS"] + "&PHours=" + ViewState["varProductHours"];
                }
                else
                {
                    if ((item["Open"].FindControl("lblOpenCountVal") as HyperLink) != null)
                        (item["Open"].FindControl("lblOpenCountVal") as HyperLink).NavigateUrl = "pg_CaseEntry_Dashboard.aspx?Status=" + 1000 + "&Hours=" + (ViewState["DashBoard_CadCamDetails_Open_Dataset"] as DataTable).Rows[e.Item.ItemIndex]["HRS"] + "&PHours=" + ViewState["varProductHours"];
                }

                if ((ViewState["DashBoard_CadCamDetails_Open_Dataset"] as DataTable).Rows[e.Item.ItemIndex]["COUNT"].ToString() == "0")
                    (item["Open"].FindControl("lblOpenCountVal") as HyperLink).Enabled = false;
                else
                    (item["Open"].FindControl("lblOpenCountVal") as HyperLink).Enabled = true;
            }
            if (e.Item is GridFooterItem)
            {
                GridFooterItem item = (GridFooterItem)e.Item;
                if ((item["Open"].FindControl("lblOpenTotalCountVal") as Label) != null)
                    (item["Open"].FindControl("lblOpenTotalCountVal") as Label).Text = (ViewState["DashBoard_CadCamDetails_Open_Dataset"] as DataTable).Compute("Sum(COUNT)", "").ToString();
            }
        }

        protected void grdCadCamDashboardInProcess_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                if (cmbDashboardType.SelectedValue == "2")
                {
                    if ((item["InProcess"].FindControl("lblInProcessCountVal") as HyperLink) != null)
                        (item["InProcess"].FindControl("lblInProcessCountVal") as HyperLink).NavigateUrl = "pg_pp_MillingCenter_Dashboard.aspx?Status=" + 1005 + "&Hours=" + (ViewState["DashBoard_CadCamDetails_InProcess_Dataset"] as DataTable).Rows[e.Item.ItemIndex]["HRS"] + "&PHours=" + ViewState["varProductHours"];
                }
                else
                {
                    if ((item["InProcess"].FindControl("lblInProcessCountVal") as HyperLink) != null)
                        (item["InProcess"].FindControl("lblInProcessCountVal") as HyperLink).NavigateUrl = "pg_CaseEntry_Dashboard.aspx?Status=" + 1005 + "&Hours=" + (ViewState["DashBoard_CadCamDetails_InProcess_Dataset"] as DataTable).Rows[e.Item.ItemIndex]["HRS"] + "&PHours=" + ViewState["varProductHours"];
                }
                if ((ViewState["DashBoard_CadCamDetails_InProcess_Dataset"] as DataTable).Rows[e.Item.ItemIndex]["COUNT"].ToString() == "0")
                    (item["InProcess"].FindControl("lblInProcessCountVal") as HyperLink).Enabled = false;
                else
                    (item["InProcess"].FindControl("lblInProcessCountVal") as HyperLink).Enabled = true;
            }

            if (e.Item is GridFooterItem)
            {
                GridFooterItem item = (GridFooterItem)e.Item;
                if ((item["InProcess"].FindControl("lblInProcessTotalCountVal") as Label) != null)
                    (item["InProcess"].FindControl("lblInProcessTotalCountVal") as Label).Text = (ViewState["DashBoard_CadCamDetails_InProcess_Dataset"] as DataTable).Compute("Sum(COUNT)", "").ToString();
            }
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

            //if (hdfOrganizationUnitID.Value != "")
            //{
                DataRow My_DataRow;
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow,
                    (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, 0, objLogin_Information.LoginUserID, txtCustomerCode.Text.Trim(), false, false, true, 0, 0);

                hdFCustomerID.Value = My_DataRow["ID"].ToString();
                txtCustomerCode.Text = My_DataRow["Code"].ToString();
                txtCustomerDiscription.Text = My_DataRow["Description"].ToString();          
            //}
            //else
            //{
            //    txtCustomerCode.Text = "";
            //    ajxmngr.Alert((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
            //}

            ViewState["ImageButtonClicked"] = false;
        }

        protected void btnGetDetails_Click(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        protected void cmbOffice_SelectedIndexChanged(object o, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            CmbDoctor.SelectedValue = "0";
            CmbDoctor.Text = "";
            CmbDoctor.Items.Clear();

            if (cmbOffice.SelectedValue != "0")
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, CmbDoctor, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, hdFCustomerID.Value, cmbOffice.SelectedValue, 3);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbOffice);
            }
        }

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });

            switch (Convert.ToInt16(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer);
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

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCustomerCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdFCustomerID);
                                            varControlArrayList.Add(txtCustomerCode);
                                            varControlArrayList.Add(txtCustomerDiscription);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                            if (hdFCustomerID.Value == "")
                                            {
                                                RefreshGrid();
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbOffice, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, BL_Common.Common.Enum_ComboListType.Clt_Boundcode, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, hdFCustomerID.Value, 0, 2);
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnRefresh);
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

        protected void grdCadCamDashboard_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["grdCadCamDashboard"]) == true)
            {
                for (int i = 0; i < grdCadCamDashboard.Items.Count; i++)
                {
                    grdCadCamDashboard.Items[i].Edit = true;
                }
                ViewState["grdCadCamDashboard"] = false;
                grdCadCamDashboard.Rebind();
            }

            if ((ViewState["DashBoard_Dataset"] as DataSet) != null && (ViewState["DashBoard_Dataset"] as DataSet).Tables[0].Rows.Count > 0)
            {
                if (grdCadCamDashboard.MasterTableView.GetItems(GridItemType.Footer).Length > 0)
                {
                    FooterTodays = ((ViewState["DashBoard_Dataset"] as DataSet).Tables[0].Compute("Sum([TodaysCases])", "").ToString() == "" ? "0" : (ViewState["DashBoard_Dataset"] as DataSet).Tables[0].Compute("Sum([TodaysCases])", "").ToString());
                    FooterOpen = ((ViewState["DashBoard_Dataset"] as DataSet).Tables[0].Compute("Sum([1000])", "").ToString() == "" ? "0" : (ViewState["DashBoard_Dataset"] as DataSet).Tables[0].Compute("Sum([1000])", "").ToString());
                    FooterInProcess = ((ViewState["DashBoard_Dataset"] as DataSet).Tables[0].Compute("Sum([1005])", "").ToString() == "" ? "0" : (ViewState["DashBoard_Dataset"] as DataSet).Tables[0].Compute("Sum([1005])", "").ToString());
                    FooterCompleted = ((ViewState["DashBoard_Dataset"] as DataSet).Tables[0].Compute("Sum([1006])", "").ToString() == "" ? "0" : (ViewState["DashBoard_Dataset"] as DataSet).Tables[0].Compute("Sum([1006])", "").ToString());
                    FooterCancelled = ((ViewState["DashBoard_Dataset"] as DataSet).Tables[0].Compute("Sum([1007])", "").ToString() == "" ? "0" : (ViewState["DashBoard_Dataset"] as DataSet).Tables[0].Compute("Sum([1007])", "").ToString());

                    foreach (GridFooterItem footerItem in grdCadCamDashboard.MasterTableView.GetItems(GridItemType.Footer))
                    {
                        footerItem.Cells[2].Text = "Total";
                        footerItem.Cells[3].Text = FooterTodays;
                        footerItem.Cells[4].Text = FooterOpen;
                        footerItem.Cells[5].Text = FooterInProcess;
                        footerItem.Cells[6].Text = FooterCompleted;
                        footerItem.Cells[7].Text = FooterCancelled;
                    }

                }
            }
        }

        protected void grdCadCamDashboardOpen_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["grdCadCamDashboardOpen"]) == true)
            {
                for (int i = 0; i < grdCadCamDashboardOpen.Items.Count; i++)
                {
                    grdCadCamDashboardOpen.Items[i].Edit = true;
                }
                ViewState["grdCadCamDashboardOpen"] = false;
                grdCadCamDashboard.Rebind();
            }
        }

        protected void grdCadCamDashboardInProcess_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["grdCadCamDashboardInProcess"]) == true)
            {
                for (int i = 0; i < grdCadCamDashboardInProcess.Items.Count; i++)
                {
                    grdCadCamDashboardInProcess.Items[i].Edit = true;
                }
                ViewState["grdCadCamDashboardInProcess"] = false;
                grdCadCamDashboard.Rebind();
            }
        }

        protected void grdCadCamDashboard_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            //if (e.RebindReason == GridRebindReason.ExplicitRebind)
            //{
            //    grdCadCamDashboard.DataSource = (Session["PP_DueDateDashboard"] as DataSet).Tables[0];
            //}
        }

        protected void grdCadCamDashboard_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {

            grdCadCamDashboard.Rebind();
        }
        protected void lnkbtnCode_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            
            try
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_UpdateDueDate('" + imgbtnview.Text.Replace("*","") + "');", true);

            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Print_Fail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
        }

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            
        }
    }
}
