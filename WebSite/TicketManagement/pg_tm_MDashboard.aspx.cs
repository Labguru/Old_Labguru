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

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_tm_MDashboard : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_PP_MCustomerRequestType = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_TicketManagement objWS_TicketManagement;
        
        #endregion


        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["Dashboard_Ticket_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["Dashboard_Ticket_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, false);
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

                objWS_TicketManagement = new WS_DentaSoft.WS_TicketManagement();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_TicketManagement.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_DueDateDashboard, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["Dashboard_Ticket_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //for Page Load Warning Message
                    //string LiveUrl = new BL_Common.Form_Common_Method().Get_LiveUrl();
                    //if (LiveUrl != "")
                    //{
                    //    HyperLiveUrl.Text = LiveUrl;
                    //    HyperLiveUrl.NavigateUrl = LiveUrl;
                    //    tltpPageLoadMessage.Show();
                    //}

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    dtpStartingDate.SelectedDate = objLogin_Information.ServerDate.AddMonths(-1);
                    dtpEndingDate.SelectedDate = objLogin_Information.ServerDate;
                    Fill_Combo();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    RefreshGrid();
                    
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_TicketManagement = null;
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
                cmbDepartment.SelectedValue = "0";
                CmbDoctor.Text = "";
                cmbOffice.Items.Clear();
                CmbDoctor.Items.Clear();
                dtpStartingDate.SelectedDate = objLogin_Information.ServerDate.AddMonths(-1);
                dtpEndingDate.SelectedDate = objLogin_Information.ServerDate;
                if (ViewState["DashBoard_Dataset"] != null)
                {
                    (ViewState["DashBoard_Dataset"] as DataSet).Tables[0].Rows.Clear();
                    grdInvoiceDetail.DataSource = (ViewState["DashBoard_Dataset"] as DataSet).Tables[0];
                    grdInvoiceDetail.DataBind();
                }

                if (ViewState["DashBoard_CaseDetails_Dataset"] != null)
                {
                    (ViewState["DashBoard_CaseDetails_Dataset"] as DataSet).Tables[0].Rows.Clear();
                    grdCaseDetails.DataSource = (ViewState["DashBoard_CaseDetails_Dataset"] as DataSet).Tables[0];
                    grdCaseDetails.DataBind();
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

        private void RefreshGrid()
        {

            objWS_TicketManagement = new WS_DentaSoft.WS_TicketManagement();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataSet MyDataset = new DataSet();
            byte SituationID = 0;
            for (SituationID = 0; SituationID <= 1; SituationID++)
            {
                MyDataset = objWS_TicketManagement.TM_Ticket_Dashboard((short)BL_Common.Common.Enum_SoftwareSubComponent.TM_MTicketRegistration, objLogin_Information.NatureOfBusinessID, Convert.ToInt32(hdFCustomerID.Value == "" ? "0" : hdFCustomerID.Value),
                    Convert.ToInt32(cmbOffice.SelectedValue == "" ? "0" : cmbOffice.SelectedValue),
                    Convert.ToInt32(CmbDoctor.SelectedValue == "" ? "0" : CmbDoctor.SelectedValue),
                    Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpStartingDate.SelectedDate),
                    Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEndingDate.SelectedDate), 1, SituationID,
                    objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginReferenceID,
                    objLogin_Information.LoginOrganizationUnitID,
                    Convert.ToInt32(cmbDepartment.SelectedValue == "0" ? "0" : cmbDepartment.SelectedValue), true);

                if (SituationID == 0)
                {
                    ViewState["DashBoard_Dataset"] = MyDataset;
                    grdInvoiceDetail.DataSource = MyDataset;
                    grdInvoiceDetail.DataBind();
                }
                else if (SituationID == 1)
                {
                    ViewState["DashBoard_CaseDetails_Dataset"] = MyDataset;
                    grdCaseDetails.DataSource = MyDataset;
                    grdCaseDetails.DataBind();
                }
            }
            //if (MyDataset.Tables[0].Rows.Count > 0)
            //{
            //    grdInvoiceDetail.MasterTableView.Columns[0].HeaderText = "Due In One Day ( " + MyDataset.Tables[0].Rows[0]["DueInOneDay"].ToString() + " ) ";
            //    grdInvoiceDetail.MasterTableView.Columns[1].HeaderText = "Due In Two Days ( " + MyDataset.Tables[0].Rows[0]["DueInTwoDay"].ToString() + " ) ";
            //    grdInvoiceDetail.MasterTableView.Columns[2].HeaderText = "Due In Three Days ( " + MyDataset.Tables[0].Rows[0]["DueInThreeDay"].ToString() + " ) ";
            //    grdInvoiceDetail.MasterTableView.Columns[3].HeaderText = "Due In Four Days ( " + MyDataset.Tables[0].Rows[0]["DueInFourDay"].ToString() + " ) ";
            //    grdInvoiceDetail.MasterTableView.Columns[4].HeaderText = "Due In Five Days ( " + MyDataset.Tables[0].Rows[0]["DueInFiveDay"].ToString() + " ) ";

            //}
            ViewState["DueDate_Edit_Row_Warehouse"] = true;
        }

        //public string GetUrl(object Status, object Days)
        //{
        //    string url = "pg_tm_TTicketAnalyzer.aspx?customerid=" + 1 + "&Days=" +
        //    Server.UrlEncode(Days.ToString());
        //    return url;
        //}

        protected void grdCaseDetails_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridFooterItem)
            {
                GridFooterItem item = (GridFooterItem)e.Item;

                (item["Open"].FindControl("lblOpenTotalCountVal") as Label).Text = (ViewState["DashBoard_CaseDetails_Dataset"] as DataSet).Tables[0].Compute("Sum(Count_1)", "").ToString();
                (item["Pending"].FindControl("lblPendingTotalCountVal") as Label).Text = (ViewState["DashBoard_CaseDetails_Dataset"] as DataSet).Tables[0].Compute("Sum(Count_2)", "").ToString();
               
            }
        }

        protected void txtCustomerCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            if (objLogin_Information.NatureOfBusinessID == Convert.ToByte(BL_Common.Common.Enum_Auto_FI_NatureOfBusiness.Manufacturing))
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow);
            }
            else
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID,
                    objLogin_Information.LoginOrganizationID,
                    objLogin_Information.LoginUserID,
                    txtCustomerCode.Text.Trim(), false, true, true, 0,
                    467);
            }
            hdFCustomerID.Value = My_DataRow["ID"].ToString();
            txtCustomerCode.Text = My_DataRow["Code"].ToString();
            txtCustomerDiscription.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;

            if (hdFCustomerID.Value != "0" && hdFCustomerID.Value != "")
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbOffice, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, BL_Common.Common.Enum_ComboListType.Clt_Boundcode, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, hdFCustomerID.Value, 0, 2);
            }

            if (My_DataRow["Description"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnRefresh);
            }
            else
            {

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }

        }

        protected void btnGetDetails_Click(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        protected void grdCaseDetails_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {

        }

        protected void grdCaseDetails_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {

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

        protected void imbbtnFromCustomer_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerCode_TextChanged(sender, e);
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
                    //break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);

                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer:
                                    {//
                                        if (varSearchComponent[2].ToString() == txtCustomerCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdFCustomerID);
                                            varControlArrayList.Add(txtCustomerCode);
                                            varControlArrayList.Add(txtCustomerDiscription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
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

        protected void grdInvoiceDetail_PreRender(object source, EventArgs e)
        {
            for (int i = 0; i < grdInvoiceDetail.Items.Count; i++)
            {
                grdInvoiceDetail.Items[i].Edit = true;
            }
            grdInvoiceDetail.Rebind();
        }
        protected void grdInvoiceDetail_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            //if (e.RebindReason == GridRebindReason.ExplicitRebind)
            //{
            //    grdInvoiceDetail.DataSource = (Session["PP_DueDateDashboard"] as DataSet).Tables[0];
            //}
        }

        protected void grdInvoiceDetail_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {

            grdInvoiceDetail.Rebind();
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

        protected void grdInvoiceDetail_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdInvoiceDetail, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
            }
        }

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            
        }

        private void Fill_Combo()
        {
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDepartment, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MDepartment, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
        }

    }
}
