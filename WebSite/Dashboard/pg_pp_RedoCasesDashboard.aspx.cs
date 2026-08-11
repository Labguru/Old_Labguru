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
    public partial class pg_pp_RedoCasesDashboard : System.Web.UI.Page
    {
        #region Varibles_Declaration
        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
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


                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_RedoCasesDashboard, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["pg_pp_RedoCasesDashboard_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //for Page Load Warning Message
                    //string LiveUrl = new BL_Common.Form_Common_Method().Get_LiveUrl();

                    //if (LiveUrl != "")
                    //{
                    //    HyperLiveUrl.Text = LiveUrl;
                    //    HyperLiveUrl.NavigateUrl = LiveUrl;
                    //    tltpPageLoadMessage.Show();
                    //}
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbOU, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, true, false);
                    cmbOU.SelectedValue = objLogin_Information.LoginOrganizationUnitID.ToString();
                    if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                    {
                        cmbOU.Enabled = false;
                        // trComp.Visible = false;
                    }
                    //else
                    //{

                    //    grdInvoiceDetail.Columns[1].Visible = false;
                    //    grdInvoiceDetail.Columns[2].Visible = false;
                    //    grdInvoiceDetail.Columns[3].Visible = false;
                    //    grdInvoiceDetail.Columns[4].Visible = false;
                    //}
                    Set_Atribute_For_Search_Component_And_Link_Window();

                    if (rbType.SelectedValue == "3038")
                    {
                        lblScreenInformation.Text = "REDO CASES";
                    }
                    else
                    {
                        lblScreenInformation.Text = "CORRECTION CASES";
                    }
                    rbType_SelectedIndexChanged(null, null);
                    if (Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["IsFrench"]) == true)
                        BL_Common.Form_Common_Method.Set_Screen_Control_Text(SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmCustomerStatement);

                    //BL_Common.Form_Common_Method.InsertPageContolLableInMultiLanguage(frmCustomerStatement, 3137, 4, "", "labguru", "Common_I18N_New", 0);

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

        protected void rbType_SelectedIndexChanged(Object sender, EventArgs e)
        {
            if (rbType.SelectedValue == "3038")
            {
                lblScreenInformation.Text = "REDO CASES";
            }
            else
            {
                lblScreenInformation.Text = "CORRECTION CASES";
            }
            RefreshGrid(Convert.ToInt32(rbType.SelectedValue));
        }

        private void RefreshGrid(int varReportType)
        {

            if (cmbFrequency.SelectedValue == "0")
            {
                grdInvoiceDetail.Columns[1].Visible = true;
                grdInvoiceDetail.Columns[2].Visible = true;
                grdInvoiceDetail.Columns[3].Visible = true;
                grdInvoiceDetail.Columns[4].Visible = true;
            }
            else
            {
                grdInvoiceDetail.Columns[1].Visible = false;
                grdInvoiceDetail.Columns[2].Visible = false;
                grdInvoiceDetail.Columns[3].Visible = false;
                grdInvoiceDetail.Columns[4].Visible = false;
            }
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataSet MyDataset = new DataSet();
            MyDataset = objWS_ProductionPlanning.PP_RedoCases_Dashboard((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, objLogin_Information.NatureOfBusinessID, Convert.ToInt32(hdFCustomerID.Value == "" ? "0" : hdFCustomerID.Value), 0, 1, 1,
            objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginReferenceID,
            Convert.ToInt32(cmbOU.SelectedValue), true, Convert.ToByte(cmbHeader.SelectedValue),
            Convert.ToString(ViewState["SelectedHeader"]), Convert.ToInt32(rbType.SelectedValue), Convert.ToInt32(cmbDigitalOrImportant.SelectedValue == "" ? "0" : cmbDigitalOrImportant.SelectedValue));
            grdInvoiceDetail.DataSource = MyDataset;
            grdInvoiceDetail.DataBind();

            ViewState["grdDueToday_Five"] = true;
            ViewState["grdDueToday_Four"] = true;
            ViewState["grdDueToday_Three"] = true;
            ViewState["grdDueToday_Two"] = true;
            ViewState["grdDueToday_Today"] = true;

            if (cmbFrequency.SelectedValue == "0")
            {
                grdInvoiceDetail.MasterTableView.Columns[0].HeaderText = "Redo/Correction Cases In Last 1 Year";
            }

            else if (cmbFrequency.SelectedValue == "1")
            {
                grdInvoiceDetail.MasterTableView.Columns[0].HeaderText = "Redo/Correction Cases In Last 1 Days";
            }
            else if (cmbFrequency.SelectedValue == "2")
            {
                grdInvoiceDetail.MasterTableView.Columns[0].HeaderText = "Redo/Correction Cases In Last 2 Days";
            }
            else if (cmbFrequency.SelectedValue == "3")
            {
                grdInvoiceDetail.MasterTableView.Columns[0].HeaderText = "Redo/Correction Cases In Last 3 Days";
            }
            else if (cmbFrequency.SelectedValue == "4")
            {
                grdInvoiceDetail.MasterTableView.Columns[0].HeaderText = "Redo/Correction Cases In Last 4 Days";
            }
            else if (cmbFrequency.SelectedValue == "5")
            {
                grdInvoiceDetail.MasterTableView.Columns[0].HeaderText = "Redo/Correction Cases In Last 5 Days";
            }
            else if (cmbFrequency.SelectedValue == "6")
            {
                grdInvoiceDetail.MasterTableView.Columns[0].HeaderText = "Redo/Correction Cases In Last 6 Days";
            }
            else if (cmbFrequency.SelectedValue == "7")
            {
                grdInvoiceDetail.MasterTableView.Columns[0].HeaderText = "Redo/Correction Cases In Last 7 Days";
            }
            else if (cmbFrequency.SelectedValue == "30")
            {
                grdInvoiceDetail.MasterTableView.Columns[0].HeaderText = "Redo/Correction Cases In Last 30 Days";
            }
            else if (cmbFrequency.SelectedValue == "365")
            {
                grdInvoiceDetail.MasterTableView.Columns[0].HeaderText = "Redo/Correction Cases In Last 1 Year";
            }
            else if (cmbFrequency.SelectedValue == "275")
            {
                grdInvoiceDetail.MasterTableView.Columns[0].HeaderText = "Redo/Correction Cases In Last 9 Months";
            }
            else if (cmbFrequency.SelectedValue == "180")
            {
                grdInvoiceDetail.MasterTableView.Columns[0].HeaderText = "Redo/Correction Cases In Last 6 Months";
            }
            else if (cmbFrequency.SelectedValue == "90")
            {
                grdInvoiceDetail.MasterTableView.Columns[0].HeaderText = "Redo/Correction Cases In Last 3 Months";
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

            if (My_DataRow["Description"].ToString() != "")
            {
                //RefreshGrid();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
            }
            else
            {

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                tltpDataOffice.Visible = false;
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
            RefreshGrid(Convert.ToInt32(rbType.SelectedValue));
            tltpDataOffice.Visible = false;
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
                                            if (hdFCustomerID.Value != "")
                                            {
                                                //RefreshGrid();
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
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
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_UpdateDueDate('" + imgbtnview.Text.Replace("*", "") + "');", true);

            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Print_Fail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
        }

        protected void grdDueToday_Today_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                (grdInvoiceDetail.Items[0].FindControl("grdDueToday_Today") as RadGrid).DataSource = (ViewState["grd1"] as DataSet);
            }
        }

        protected void grdDueToday_Two_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                (grdInvoiceDetail.Items[0].FindControl("grdDueToday_Two") as RadGrid).DataSource = (ViewState["grd2"] as DataSet);
            }
        }

        protected void grdDueToday_Three_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                (grdInvoiceDetail.Items[0].FindControl("grdDueToday_Three") as RadGrid).DataSource = (ViewState["grd3"] as DataSet);
            }
        }

        protected void grdDueToday_Four_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                (grdInvoiceDetail.Items[0].FindControl("grdDueToday_Four") as RadGrid).DataSource = (ViewState["grd4"] as DataSet);
            }
        }

        protected void grdDueToday_Five_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                (grdInvoiceDetail.Items[0].FindControl("grdDueToday_Five") as RadGrid).DataSource = (ViewState["grd5"] as DataSet);
            }
        }

        protected void grdInvoiceDetail_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdInvoiceDetail, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                DataSet MyDataset = new DataSet();
                GridEditableItem item = (GridEditableItem)e.Item;
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                int varCustomerID = Convert.ToInt32(hdFCustomerID.Value == "" ? "0" : hdFCustomerID.Value);

                //if (rbType.SelectedValue == "3038")
                //{
                //    grdCaseDetails.MasterTableView.Columns[0].HeaderText = "Redo Cases In Last 1 Year";
                //    grdCaseDetails.MasterTableView.Columns[1].HeaderText = "Redo Cases In Last 9 Months";
                //    grdCaseDetails.MasterTableView.Columns[2].HeaderText = "Redo Cases In Last 6 Months";
                //    grdCaseDetails.MasterTableView.Columns[3].HeaderText = "Redo Cases In Last 3 Months";
                //    grdCaseDetails.MasterTableView.Columns[4].HeaderText = "Redo Cases In Last 30 Days";
                //}
                //else
                //{
                //    grdCaseDetails.MasterTableView.Columns[0].HeaderText = "Correction Cases In Last 1 Year";
                //    grdCaseDetails.MasterTableView.Columns[1].HeaderText = "Correction Cases In Last 9 Months";
                //    grdCaseDetails.MasterTableView.Columns[2].HeaderText = "Correction Cases In Last 6 Months";
                //    grdCaseDetails.MasterTableView.Columns[3].HeaderText = "Correction Cases In Last 3 Months";
                //    grdCaseDetails.MasterTableView.Columns[4].HeaderText = "Correction Cases In Last 30 Days";
                //}
                if (cmbFrequency.SelectedValue == "0")
                {
                    grdInvoiceDetail.MasterTableView.Columns[0].HeaderText = "Redo/Correction Cases In Last 1 Year";
                }
                else if (cmbFrequency.SelectedValue == "1")
                {
                    grdInvoiceDetail.MasterTableView.Columns[0].HeaderText = "Redo/Correction Cases In Last 1 Days";
                }
                else if (cmbFrequency.SelectedValue == "2")
                {
                    grdInvoiceDetail.MasterTableView.Columns[0].HeaderText = "Redo/Correction Cases In Last 2 Days";
                }
                else if (cmbFrequency.SelectedValue == "3")
                {
                    grdInvoiceDetail.MasterTableView.Columns[0].HeaderText = "Redo/Correction Cases In Last 3 Days";
                }
                else if (cmbFrequency.SelectedValue == "4")
                {
                    grdInvoiceDetail.MasterTableView.Columns[0].HeaderText = "Redo/Correction Cases In Last 4 Days";
                }
                else if (cmbFrequency.SelectedValue == "5")
                {
                    grdInvoiceDetail.MasterTableView.Columns[0].HeaderText = "Redo/Correction Cases In Last 5 Days";
                }
                else if (cmbFrequency.SelectedValue == "6")
                {
                    grdInvoiceDetail.MasterTableView.Columns[0].HeaderText = "Redo/Correction Cases In Last 6 Days";
                }
                else if (cmbFrequency.SelectedValue == "7")
                {
                    grdInvoiceDetail.MasterTableView.Columns[0].HeaderText = "Redo/Correction Cases In Last 7 Days";
                }
                else if (cmbFrequency.SelectedValue == "30")
                {
                    grdInvoiceDetail.MasterTableView.Columns[0].HeaderText = "Redo/Correction Cases In Last 30 Days";
                }
                else if (cmbFrequency.SelectedValue == "365")
                {
                    grdInvoiceDetail.MasterTableView.Columns[0].HeaderText = "Redo/Correction Cases In Last 1 Year";
                }
                else if (cmbFrequency.SelectedValue == "275")
                {
                    grdInvoiceDetail.MasterTableView.Columns[0].HeaderText = "Redo/Correction Cases In Last 9 Months";
                }
                else if (cmbFrequency.SelectedValue == "180")
                {
                    grdInvoiceDetail.MasterTableView.Columns[0].HeaderText = "Redo/Correction Cases In Last 6 Months";
                }
                else if (cmbFrequency.SelectedValue == "90")
                {
                    grdInvoiceDetail.MasterTableView.Columns[0].HeaderText = "Redo/Correction Cases In Last 3 Months";
                }
                RadGrid grdDueToday_Today = (RadGrid)e.Item.FindControl("grdDueToday_Today");
                if (grdDueToday_Today != null)
                {
                    if (rbType.SelectedValue == "3038")
                    {
                        grdDueToday_Today.MasterTableView.Columns[6].HeaderText = "Redo Cases";
                        grdDueToday_Today.MasterTableView.Columns[8].HeaderText = "Redo Units";
                        grdDueToday_Today.MasterTableView.Columns[9].HeaderText = "Redo Cases %";
                        grdDueToday_Today.MasterTableView.Columns[10].HeaderText = "Redo Units %";
                        grdDueToday_Today.MasterTableView.Columns[6].HeaderStyle.Width = new Unit(45);
                        grdDueToday_Today.MasterTableView.Columns[8].HeaderStyle.Width = new Unit(45);
                        grdDueToday_Today.MasterTableView.Columns[9].HeaderStyle.Width = new Unit(45);
                        grdDueToday_Today.MasterTableView.Columns[10].HeaderStyle.Width = new Unit(45);
                    }
                    else
                    {
                        grdDueToday_Today.MasterTableView.Columns[6].HeaderText = "Correction Cases";
                        grdDueToday_Today.MasterTableView.Columns[8].HeaderText = "Correction Units";
                        grdDueToday_Today.MasterTableView.Columns[9].HeaderText = "Correction Cases %";
                        grdDueToday_Today.MasterTableView.Columns[10].HeaderText = "Correction Units %";
                        grdDueToday_Today.MasterTableView.Columns[6].HeaderStyle.Width = new Unit(60);
                        grdDueToday_Today.MasterTableView.Columns[8].HeaderStyle.Width = new Unit(60);
                        grdDueToday_Today.MasterTableView.Columns[9].HeaderStyle.Width = new Unit(60);
                        grdDueToday_Today.MasterTableView.Columns[10].HeaderStyle.Width = new Unit(60);
                    }
                    ViewState["grdDueToday_Today"] = true;
                    MyDataset = objWS_ProductionPlanning.PP_RedoCases_Dashboard((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, objLogin_Information.NatureOfBusinessID,
                        varCustomerID, 0, Convert.ToInt32(cmbFrequency.SelectedValue) == 0 ? 365 : Convert.ToInt32(cmbFrequency.SelectedValue),
                    0, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginReferenceID,
                    Convert.ToInt32(cmbOU.SelectedValue), true, Convert.ToByte(cmbHeader.SelectedValue),
                    Convert.ToString(ViewState["SelectedHeader"]), Convert.ToInt32(rbType.SelectedValue), Convert.ToInt32(cmbDigitalOrImportant.SelectedValue == "" ? "0" : cmbDigitalOrImportant.SelectedValue));
                    ViewState["grd1"] = MyDataset;
                    grdDueToday_Today.DataSource = MyDataset;
                    grdDueToday_Today.VirtualItemCount = (ViewState["grd1"] as DataSet).Tables[0].Rows.Count;
                    grdDueToday_Today.Rebind();
                    //  (item["DueInOneDay"].FindControl("lblRCDueInOneDay") as Label).Text = "";
                    // (item["DueInOneDay"].FindControl("lblRCDueInOneDay") as Label).Text = "No of Record(s) : " + MyDataset.Tables[0].Rows.Count;
                }

                RadGrid grdDueToday_Two = (RadGrid)e.Item.FindControl("grdDueToday_Two");
                if (grdDueToday_Two != null && grdInvoiceDetail.Columns[1].Visible == true)
                {
                    if (rbType.SelectedValue == "3038")
                    {
                        grdDueToday_Two.MasterTableView.Columns[5].HeaderText = "Redo Cases";
                        grdDueToday_Two.MasterTableView.Columns[7].HeaderText = "Redo Units";
                        grdDueToday_Two.MasterTableView.Columns[8].HeaderText = "Redo Cases %";
                        grdDueToday_Two.MasterTableView.Columns[9].HeaderText = "Redo Units %";
                        grdDueToday_Two.MasterTableView.Columns[5].HeaderStyle.Width = new Unit(45);
                        grdDueToday_Two.MasterTableView.Columns[7].HeaderStyle.Width = new Unit(45);
                        grdDueToday_Two.MasterTableView.Columns[8].HeaderStyle.Width = new Unit(45);
                        grdDueToday_Two.MasterTableView.Columns[9].HeaderStyle.Width = new Unit(45);
                    }
                    else
                    {
                        grdDueToday_Two.MasterTableView.Columns[5].HeaderText = "Correction Cases";
                        grdDueToday_Two.MasterTableView.Columns[7].HeaderText = "Correction Units";
                        grdDueToday_Two.MasterTableView.Columns[8].HeaderText = "Correction Cases %";
                        grdDueToday_Two.MasterTableView.Columns[9].HeaderText = "Correction Units %";
                        grdDueToday_Two.MasterTableView.Columns[5].HeaderStyle.Width = new Unit(60);
                        grdDueToday_Two.MasterTableView.Columns[7].HeaderStyle.Width = new Unit(60);
                        grdDueToday_Two.MasterTableView.Columns[8].HeaderStyle.Width = new Unit(60);
                        grdDueToday_Two.MasterTableView.Columns[9].HeaderStyle.Width = new Unit(60);

                    }

                    ViewState["grdDueToday_Two"] = true;
                    MyDataset = objWS_ProductionPlanning.PP_RedoCases_Dashboard((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, objLogin_Information.NatureOfBusinessID, varCustomerID, 0, 275, 0,
                    objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginReferenceID,
                    Convert.ToInt32(cmbOU.SelectedValue), true, Convert.ToByte(cmbHeader.SelectedValue),
                    Convert.ToString(ViewState["SelectedHeader"]), Convert.ToInt32(rbType.SelectedValue), Convert.ToInt32(cmbDigitalOrImportant.SelectedValue == "" ? "0" : cmbDigitalOrImportant.SelectedValue));
                    ViewState["grd2"] = MyDataset;
                    grdDueToday_Two.DataSource = MyDataset;
                    grdDueToday_Two.VirtualItemCount = (ViewState["grd2"] as DataSet).Tables[0].Rows.Count;
                    grdDueToday_Two.Rebind();
                }
                RadGrid grdDueToday_Three = (RadGrid)e.Item.FindControl("grdDueToday_Three");
                if (grdDueToday_Three != null && grdInvoiceDetail.Columns[2].Visible == true)
                {
                    if (rbType.SelectedValue == "3038")
                    {
                        grdDueToday_Three.MasterTableView.Columns[5].HeaderText = "Redo Cases";
                        grdDueToday_Three.MasterTableView.Columns[7].HeaderText = "Redo Units";
                        grdDueToday_Three.MasterTableView.Columns[8].HeaderText = "Redo Cases %";
                        grdDueToday_Three.MasterTableView.Columns[9].HeaderText = "Redo Units %";
                        grdDueToday_Three.MasterTableView.Columns[5].HeaderStyle.Width = new Unit(45);
                        grdDueToday_Three.MasterTableView.Columns[7].HeaderStyle.Width = new Unit(45);
                        grdDueToday_Three.MasterTableView.Columns[8].HeaderStyle.Width = new Unit(45);
                        grdDueToday_Three.MasterTableView.Columns[9].HeaderStyle.Width = new Unit(45);
                    }
                    else
                    {
                        grdDueToday_Three.MasterTableView.Columns[5].HeaderText = "Correction Cases";
                        grdDueToday_Three.MasterTableView.Columns[7].HeaderText = "Correction Units";
                        grdDueToday_Three.MasterTableView.Columns[8].HeaderText = "Correction Cases %";
                        grdDueToday_Three.MasterTableView.Columns[9].HeaderText = "Correction Units %";
                        grdDueToday_Three.MasterTableView.Columns[5].HeaderStyle.Width = new Unit(60);
                        grdDueToday_Three.MasterTableView.Columns[7].HeaderStyle.Width = new Unit(60);
                        grdDueToday_Three.MasterTableView.Columns[8].HeaderStyle.Width = new Unit(60);
                        grdDueToday_Three.MasterTableView.Columns[9].HeaderStyle.Width = new Unit(60);
                    }
                    ViewState["grdDueToday_Three"] = true;
                    MyDataset = objWS_ProductionPlanning.PP_RedoCases_Dashboard((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, objLogin_Information.NatureOfBusinessID, varCustomerID, 0, 180, 0,
                    objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginReferenceID,
                    Convert.ToInt32(cmbOU.SelectedValue), true, Convert.ToByte(cmbHeader.SelectedValue),
                    Convert.ToString(ViewState["SelectedHeader"]), Convert.ToInt32(rbType.SelectedValue), Convert.ToInt32(cmbDigitalOrImportant.SelectedValue == "" ? "0" : cmbDigitalOrImportant.SelectedValue));
                    ViewState["grd3"] = MyDataset;
                    grdDueToday_Three.DataSource = MyDataset;
                    grdDueToday_Three.VirtualItemCount = (ViewState["grd3"] as DataSet).Tables[0].Rows.Count;
                    grdDueToday_Three.Rebind();
                }
                RadGrid grdDueToday_Four = (RadGrid)e.Item.FindControl("grdDueToday_Four");
                if (grdDueToday_Four != null && grdInvoiceDetail.Columns[3].Visible == true)
                {
                    if (rbType.SelectedValue == "3038")
                    {
                        grdDueToday_Four.MasterTableView.Columns[5].HeaderText = "Redo Cases";
                        grdDueToday_Four.MasterTableView.Columns[7].HeaderText = "Redo Units";
                        grdDueToday_Four.MasterTableView.Columns[8].HeaderText = "Redo Cases %";
                        grdDueToday_Four.MasterTableView.Columns[9].HeaderText = "Redo Units %";
                        grdDueToday_Four.MasterTableView.Columns[5].HeaderStyle.Width = new Unit(45);
                        grdDueToday_Four.MasterTableView.Columns[7].HeaderStyle.Width = new Unit(45);
                        grdDueToday_Four.MasterTableView.Columns[8].HeaderStyle.Width = new Unit(45);
                        grdDueToday_Four.MasterTableView.Columns[9].HeaderStyle.Width = new Unit(45);
                    }
                    else
                    {
                        grdDueToday_Four.MasterTableView.Columns[5].HeaderText = "Correction Cases";
                        grdDueToday_Four.MasterTableView.Columns[7].HeaderText = "Correction Units";
                        grdDueToday_Four.MasterTableView.Columns[8].HeaderText = "Correction Cases %";
                        grdDueToday_Four.MasterTableView.Columns[9].HeaderText = "Correction Units %";
                        grdDueToday_Four.MasterTableView.Columns[5].HeaderStyle.Width = new Unit(60);
                        grdDueToday_Four.MasterTableView.Columns[7].HeaderStyle.Width = new Unit(60);
                        grdDueToday_Four.MasterTableView.Columns[8].HeaderStyle.Width = new Unit(60);
                        grdDueToday_Four.MasterTableView.Columns[9].HeaderStyle.Width = new Unit(60);
                    }
                    ViewState["grdDueToday_Four"] = true;
                    MyDataset = objWS_ProductionPlanning.PP_RedoCases_Dashboard((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, objLogin_Information.NatureOfBusinessID, varCustomerID, 0, 90, 0,
                    objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginReferenceID,
                    Convert.ToInt32(cmbOU.SelectedValue), true, Convert.ToByte(cmbHeader.SelectedValue),
                    Convert.ToString(ViewState["SelectedHeader"]), Convert.ToInt32(rbType.SelectedValue), Convert.ToInt32(cmbDigitalOrImportant.SelectedValue == "" ? "0" : cmbDigitalOrImportant.SelectedValue));
                    ViewState["grd4"] = MyDataset;
                    grdDueToday_Four.DataSource = MyDataset;
                    grdDueToday_Four.VirtualItemCount = (ViewState["grd4"] as DataSet).Tables[0].Rows.Count;
                    grdDueToday_Four.Rebind();
                }
                RadGrid grdDueToday_Five = (RadGrid)e.Item.FindControl("grdDueToday_Five");
                if (grdDueToday_Five != null && grdInvoiceDetail.Columns[4].Visible == true)
                {
                    if (rbType.SelectedValue == "3038")
                    {
                        grdDueToday_Five.MasterTableView.Columns[5].HeaderText = "Redo Cases";
                        grdDueToday_Five.MasterTableView.Columns[7].HeaderText = "Redo Units";
                        grdDueToday_Five.MasterTableView.Columns[8].HeaderText = "Redo Cases %";
                        grdDueToday_Five.MasterTableView.Columns[9].HeaderText = "Redo Units %";
                        grdDueToday_Five.MasterTableView.Columns[5].HeaderStyle.Width = new Unit(45);
                        grdDueToday_Five.MasterTableView.Columns[7].HeaderStyle.Width = new Unit(45);
                        grdDueToday_Five.MasterTableView.Columns[8].HeaderStyle.Width = new Unit(45);
                        grdDueToday_Five.MasterTableView.Columns[9].HeaderStyle.Width = new Unit(45);
                    }
                    else
                    {
                        grdDueToday_Five.MasterTableView.Columns[5].HeaderText = "Correction Cases";
                        grdDueToday_Five.MasterTableView.Columns[7].HeaderText = "Correction Units";
                        grdDueToday_Five.MasterTableView.Columns[8].HeaderText = "Correction Cases %";
                        grdDueToday_Five.MasterTableView.Columns[8].HeaderText = "Correction Units %";
                        grdDueToday_Five.MasterTableView.Columns[5].HeaderStyle.Width = new Unit(60);
                        grdDueToday_Five.MasterTableView.Columns[7].HeaderStyle.Width = new Unit(60);
                        grdDueToday_Five.MasterTableView.Columns[8].HeaderStyle.Width = new Unit(60);
                        grdDueToday_Five.MasterTableView.Columns[9].HeaderStyle.Width = new Unit(60);
                    }

                    ViewState["grdDueToday_Five"] = true;
                    MyDataset = objWS_ProductionPlanning.PP_RedoCases_Dashboard((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, objLogin_Information.NatureOfBusinessID, varCustomerID, 0, 30, 0,
                    objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginReferenceID,
                    Convert.ToInt32(cmbOU.SelectedValue), true, Convert.ToByte(cmbHeader.SelectedValue),
                    Convert.ToString(ViewState["SelectedHeader"]), Convert.ToInt32(rbType.SelectedValue), Convert.ToInt32(cmbDigitalOrImportant.SelectedValue == "" ? "0" : cmbDigitalOrImportant.SelectedValue));
                    ViewState["grd5"] = MyDataset;
                    grdDueToday_Five.DataSource = MyDataset;
                    grdDueToday_Five.VirtualItemCount = (ViewState["grd5"] as DataSet).Tables[0].Rows.Count;
                    grdDueToday_Five.Rebind();
                }
            }

        }

        protected void grdDueToday_Today_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            RadGrid grdDueToday_Today = (RadGrid)grdInvoiceDetail.Items[0].FindControl("grdDueToday_Today");
            if (grdDueToday_Today != null)
            {
                grdDueToday_Today.Rebind();
            }
        }
        protected void grdDueToday_Today_ItemDataBound(object sender, GridItemEventArgs e)
        {

            //if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            //{
            //    GridEditableItem item = (GridEditableItem)e.Item;
            //    if ((item["ExpectedDeliveryDate"].Controls[0] as RadDatePicker).SelectedDate < System.DateTime.Now.Date)
            //    {
            //        item["ExpectedDeliveryDate"].ForeColor = System.Drawing.Color.Red;
            //    }
            //    else
            //    {
            //        item["ExpectedDeliveryDate"].ForeColor = System.Drawing.Color.Green;
            //    }
            //}
            if (e.Item is GridFooterItem)
            {
                if ((ViewState["grd1"] as DataSet).Tables[0].Rows.Count > 0)
                {
                    GridFooterItem item = (GridFooterItem)e.Item;
                    item["Cases Redo %"].Text = "% : 0";
                    item["Units Redo %"].Text = "% : 0";
                    string varNewCase = (ViewState["grd1"] as DataSet).Tables[0].Compute("Sum([New Cases])", "").ToString();
                    string varRedoCase = (ViewState["grd1"] as DataSet).Tables[0].Compute("Sum([Redo Cases])", "").ToString();
                    string varNewUnits = (ViewState["grd1"] as DataSet).Tables[0].Compute("Sum([New Units])", "").ToString();
                    string varRedoUnits = (ViewState["grd1"] as DataSet).Tables[0].Compute("Sum([Redo Units])", "").ToString();
                    //string varSales = (ViewState["grd1"] as DataSet).Tables[0].Compute("Sum([Sales-Unit])", "").ToString();
                    string varSalesUnit = (ViewState["grd1"] as DataSet).Tables[0].Compute("Sum([Sales Unit])", "").ToString();

                    if (Convert.ToInt32(varNewCase) > 0 && Convert.ToInt32(varRedoCase) > 0)
                    {
                        item["Cases Redo %"].Text = Math.Round(((Convert.ToDecimal(varRedoCase) / Convert.ToDecimal(varNewCase)) * 100), 2).ToString();
                    }
                    if (Convert.ToInt32(varNewUnits) > 0 && Convert.ToInt32(varRedoUnits) > 0)
                    {
                        item["Units Redo %"].Text = Math.Round(((Convert.ToDecimal(varRedoUnits) / Convert.ToDecimal(varNewUnits)) * 100), 2).ToString();
                    }
                }
            }
        }
        protected void grdDueToday_Today_PreRender(object source, EventArgs e)
        {
            //if (Convert.ToBoolean(ViewState["grdDueToday_Today"]) == true)
            //{
            //    RadGrid grdDueToday_Today = (RadGrid)grdInvoiceDetail.Items[0].FindControl("grdDueToday_Today");
            //    for (int i = 0; i < grdDueToday_Today.Items.Count; i++)
            //    {
            //        if (i < grdDueToday_Today.Items.Count)
            //        {
            //            grdDueToday_Today.Items[i].Edit = true;
            //        }
            //    }
            //    grdDueToday_Today.Rebind();
            //    ViewState["grdDueToday_Today"] = false;
            //}
        }

        protected void grdDueToday_Today_SortCommand(object source, Telerik.Web.UI.GridSortCommandEventArgs e)
        {

            //if (!e.Item.OwnerTableView.SortExpressions.ContainsExpression(e.SortExpression))
            //{
            //    GridSortExpression sortExpr = new GridSortExpression();
            //    sortExpr.FieldName = e.SortExpression;
            //    sortExpr.SortOrder = GridSortOrder.Ascending;

            //    e.Item.OwnerTableView.SortExpressions.AddSortExpression(sortExpr);
            //}

            DataSet SortedDataSet = BL_Common.Helper.TableSortView((ViewState["grd1"] as DataSet), e.SortExpression, e.NewSortOrder);
            e.Item.OwnerTableView.DataSource = SortedDataSet;
            e.Item.OwnerTableView.Rebind();

        }

        protected void grdDueToday_Two_SortCommand(object source, Telerik.Web.UI.GridSortCommandEventArgs e)
        {
            DataSet SortedDataSet = BL_Common.Helper.TableSortView((ViewState["grd2"] as DataSet), e.SortExpression, e.NewSortOrder);
            e.Item.OwnerTableView.DataSource = SortedDataSet;
            e.Item.OwnerTableView.Rebind();

        }

        protected void grdDueToday_Three_SortCommand(object source, Telerik.Web.UI.GridSortCommandEventArgs e)
        {

            DataSet SortedDataSet = BL_Common.Helper.TableSortView((ViewState["grd3"] as DataSet), e.SortExpression, e.NewSortOrder);
            e.Item.OwnerTableView.DataSource = SortedDataSet;
            e.Item.OwnerTableView.Rebind();

        }

        protected void grdDueToday_Four_SortCommand(object source, Telerik.Web.UI.GridSortCommandEventArgs e)
        {

            DataSet SortedDataSet = BL_Common.Helper.TableSortView((ViewState["grd4"] as DataSet), e.SortExpression, e.NewSortOrder);
            e.Item.OwnerTableView.DataSource = SortedDataSet;
            e.Item.OwnerTableView.Rebind();

        }

        protected void grdDueToday_Five_SortCommand(object source, Telerik.Web.UI.GridSortCommandEventArgs e)
        {
            DataSet SortedDataSet = BL_Common.Helper.TableSortView((ViewState["grd5"] as DataSet), e.SortExpression, e.NewSortOrder);
            e.Item.OwnerTableView.DataSource = SortedDataSet;
            e.Item.OwnerTableView.Rebind();

        }

        protected void grdDueToday_Two_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            RadGrid grdDueToday_Two = (RadGrid)grdInvoiceDetail.Items[0].FindControl("grdDueToday_Two");
            if (grdDueToday_Two != null)
            {
                grdDueToday_Two.Rebind();
            }
        }
        protected void grdDueToday_Two_ItemDataBound(object sender, GridItemEventArgs e)
        {

            //if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            //{
            //    GridEditableItem item = (GridEditableItem)e.Item;
            //    if ((item["ExpectedDeliveryDate"].Controls[0] as RadDatePicker).SelectedDate < System.DateTime.Now.Date)
            //    {
            //        item["ExpectedDeliveryDate"].ForeColor = System.Drawing.Color.Red;
            //    }
            //    else
            //    {
            //        item["ExpectedDeliveryDate"].ForeColor = System.Drawing.Color.Green;
            //    }
            //}
            if (e.Item is GridFooterItem)
            {
                if ((ViewState["grd2"] as DataSet).Tables[0].Rows.Count > 0)
                {
                    GridFooterItem item = (GridFooterItem)e.Item;
                    item["Cases Redo %"].Text = "% : 0";
                    item["Units Redo %"].Text = "% : 0";
                    string varNewCase = (ViewState["grd2"] as DataSet).Tables[0].Compute("Sum([New Cases])", "").ToString();
                    string varRedoCase = (ViewState["grd2"] as DataSet).Tables[0].Compute("Sum([Redo Cases])", "").ToString();
                    string varNewUnits = (ViewState["grd2"] as DataSet).Tables[0].Compute("Sum([New Units])", "").ToString();
                    string varRedoUnits = (ViewState["grd2"] as DataSet).Tables[0].Compute("Sum([Redo Units])", "").ToString();
                    //string varSales = (ViewState["grd2"] as DataSet).Tables[0].Compute("Sum([Sales-Unit])", "").ToString();
                    string varSalesUnit = (ViewState["grd2"] as DataSet).Tables[0].Compute("Sum([Sales Unit])", "").ToString();

                    if (Convert.ToInt32(varNewCase) > 0 && Convert.ToInt32(varRedoCase) > 0)
                    {
                        item["Cases Redo %"].Text = Math.Round(((Convert.ToDecimal(varRedoCase) / Convert.ToDecimal(varNewCase)) * 100), 2).ToString();
                    }
                    if (Convert.ToInt32(varNewUnits) > 0 && Convert.ToInt32(varRedoUnits) > 0)
                    {
                        item["Units Redo %"].Text = Math.Round(((Convert.ToDecimal(varRedoUnits) / Convert.ToDecimal(varNewUnits)) * 100), 2).ToString();
                    }
                }
            }
        }
        protected void grdDueToday_Two_PreRender(object source, EventArgs e)
        {
            //if (Convert.ToBoolean(ViewState["grdDueToday_Two"]) == true)
            //{
            //    RadGrid grdDueToday_Two = (RadGrid)grdInvoiceDetail.Items[0].FindControl("grdDueToday_Two");
            //    for (int i = 0; i < grdDueToday_Two.Items.Count; i++)
            //    {
            //        if (i < grdDueToday_Two.Items.Count)
            //        {
            //            grdDueToday_Two.Items[i].Edit = true;
            //        }
            //    }
            //    grdDueToday_Two.Rebind();
            //    ViewState["grdDueToday_Two"] = false;
            //}
        }

        protected void grdDueToday_Three_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            RadGrid grdDueToday_Three = (RadGrid)grdInvoiceDetail.Items[0].FindControl("grdDueToday_Three");
            if (grdDueToday_Three != null)
            {
                grdDueToday_Three.Rebind();
            }
        }
        protected void grdDueToday_Three_ItemDataBound(object sender, GridItemEventArgs e)
        {

            //if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            //{
            //    GridEditableItem item = (GridEditableItem)e.Item;
            //    if ((item["ExpectedDeliveryDate"].Controls[0] as RadDatePicker).SelectedDate < System.DateTime.Now.Date)
            //    {
            //        item["ExpectedDeliveryDate"].ForeColor = System.Drawing.Color.Red;
            //    }
            //    else
            //    {
            //        item["ExpectedDeliveryDate"].ForeColor = System.Drawing.Color.Green;
            //    }
            //}
            if (e.Item is GridFooterItem)
            {
                if ((ViewState["grd3"] as DataSet).Tables[0].Rows.Count > 0)
                {
                    GridFooterItem item = (GridFooterItem)e.Item;
                    item["Cases Redo %"].Text = "% : 0";
                    item["Units Redo %"].Text = "% : 0";
                    string varNewCase = (ViewState["grd3"] as DataSet).Tables[0].Compute("Sum([New Cases])", "").ToString();
                    string varRedoCase = (ViewState["grd3"] as DataSet).Tables[0].Compute("Sum([Redo Cases])", "").ToString();
                    string varNewUnits = (ViewState["grd3"] as DataSet).Tables[0].Compute("Sum([New Units])", "").ToString();
                    string varRedoUnits = (ViewState["grd3"] as DataSet).Tables[0].Compute("Sum([Redo Units])", "").ToString();
                    //string varSales = (ViewState["grd3"] as DataSet).Tables[0].Compute("Sum([Sales-Unit])", "").ToString();
                    string varSalesUnit = (ViewState["grd3"] as DataSet).Tables[0].Compute("Sum([Sales Unit])", "").ToString();

                    if (Convert.ToInt32(varNewCase) > 0 && Convert.ToInt32(varRedoCase) > 0)
                    {
                        item["Cases Redo %"].Text = Math.Round(((Convert.ToDecimal(varRedoCase) / Convert.ToDecimal(varNewCase)) * 100), 2).ToString();
                    }
                    if (Convert.ToInt32(varNewUnits) > 0 && Convert.ToInt32(varRedoUnits) > 0)
                    {
                        item["Units Redo %"].Text = Math.Round(((Convert.ToDecimal(varRedoUnits) / Convert.ToDecimal(varNewUnits)) * 100), 2).ToString();
                    }
                }
            }
        }
        protected void grdDueToday_Three_PreRender(object source, EventArgs e)
        {
            //if (Convert.ToBoolean(ViewState["grdDueToday_Three"]) == true)
            //{
            //    RadGrid grdDueToday_Three = (RadGrid)grdInvoiceDetail.Items[0].FindControl("grdDueToday_Three");
            //    for (int i = 0; i < grdDueToday_Three.Items.Count; i++)
            //    {
            //        if (i < grdDueToday_Three.Items.Count)
            //        {
            //            grdDueToday_Three.Items[i].Edit = true;
            //        }
            //    }
            //    grdDueToday_Three.Rebind();
            //    ViewState["grdDueToday_Three"] = false;
            //}
        }

        protected void grdDueToday_Four_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            RadGrid grdDueToday_Four = (RadGrid)grdInvoiceDetail.Items[0].FindControl("grdDueToday_Four");
            if (grdDueToday_Four != null)
            {
                grdDueToday_Four.Rebind();
            }
        }
        protected void grdDueToday_Four_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                //GridEditableItem item = (GridEditableItem)e.Item;
                //if ((item["ExpectedDeliveryDate"].Controls[0] as RadDatePicker).SelectedDate < System.DateTime.Now.Date)
                //{
                //    item["ExpectedDeliveryDate"].ForeColor = System.Drawing.Color.Red;
                //}
                //else
                //{
                //    item["ExpectedDeliveryDate"].ForeColor = System.Drawing.Color.Green;
                //}
            }
            if (e.Item is GridFooterItem)
            {
                if ((ViewState["grd4"] as DataSet).Tables[0].Rows.Count > 0)
                {
                    GridFooterItem item = (GridFooterItem)e.Item;
                    item["Cases Redo %"].Text = "% : 0";
                    item["Units Redo %"].Text = "% : 0";
                    string varNewCase = (ViewState["grd4"] as DataSet).Tables[0].Compute("Sum([New Cases])", "").ToString();
                    string varRedoCase = (ViewState["grd4"] as DataSet).Tables[0].Compute("Sum([Redo Cases])", "").ToString();
                    string varNewUnits = (ViewState["grd4"] as DataSet).Tables[0].Compute("Sum([New Units])", "").ToString();
                    string varRedoUnits = (ViewState["grd4"] as DataSet).Tables[0].Compute("Sum([Redo Units])", "").ToString();
                    //string varSales = (ViewState["grd4"] as DataSet).Tables[0].Compute("Sum([Sales-Unit])", "").ToString();
                    string varSalesUnit = (ViewState["grd4"] as DataSet).Tables[0].Compute("Sum([Sales Unit])", "").ToString();

                    if (Convert.ToInt32(varNewCase) > 0 && Convert.ToInt32(varRedoCase) > 0)
                    {
                        item["Cases Redo %"].Text = Math.Round(((Convert.ToDecimal(varRedoCase) / Convert.ToDecimal(varNewCase)) * 100), 2).ToString();
                    }
                    if (Convert.ToInt32(varNewUnits) > 0 && Convert.ToInt32(varRedoUnits) > 0)
                    {
                        item["Units Redo %"].Text = Math.Round(((Convert.ToDecimal(varRedoUnits) / Convert.ToDecimal(varNewUnits)) * 100), 2).ToString();
                    }
                }
            }

        }
        protected void grdDueToday_Four_PreRender(object source, EventArgs e)
        {
            //if (Convert.ToBoolean(ViewState["grdDueToday_Four"]) == true)
            //{
            //    RadGrid grdDueToday_Four = (RadGrid)grdInvoiceDetail.Items[0].FindControl("grdDueToday_Four");
            //    for (int i = 0; i < grdDueToday_Four.Items.Count; i++)
            //    {
            //        if (i < grdDueToday_Four.Items.Count)
            //        {
            //            grdDueToday_Four.Items[i].Edit = true;
            //        }
            //    }
            //    grdDueToday_Four.Rebind();
            //    ViewState["grdDueToday_Four"] = false;
            //}
        }

        protected void grdDueToday_Five_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            RadGrid grdDueToday_Five = (RadGrid)grdInvoiceDetail.Items[0].FindControl("grdDueToday_Five");
            if (grdDueToday_Five != null)
            {
                grdDueToday_Five.Rebind();
            }
        }
        protected void grdDueToday_Five_ItemDataBound(object sender, GridItemEventArgs e)
        {

            //if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            //{
            //    GridEditableItem item = (GridEditableItem)e.Item;
            //    if ((item["ExpectedDeliveryDate"].Controls[0] as RadDatePicker).SelectedDate < System.DateTime.Now.Date)
            //    {
            //        item["ExpectedDeliveryDate"].ForeColor = System.Drawing.Color.Red;
            //    }
            //    else
            //    {
            //        item["ExpectedDeliveryDate"].ForeColor = System.Drawing.Color.Green;
            //    }
            //}
            if (e.Item is GridFooterItem)
            {
                if ((ViewState["grd5"] as DataSet).Tables[0].Rows.Count > 0)
                {
                    GridFooterItem item = (GridFooterItem)e.Item;
                    item["Cases Redo %"].Text = "% : 0";
                    item["Units Redo %"].Text = "% : 0";
                    string varNewCase = (ViewState["grd5"] as DataSet).Tables[0].Compute("Sum([New Cases])", "").ToString();
                    string varRedoCase = (ViewState["grd5"] as DataSet).Tables[0].Compute("Sum([Redo Cases])", "").ToString();
                    string varNewUnits = (ViewState["grd5"] as DataSet).Tables[0].Compute("Sum([New Units])", "").ToString();
                    string varRedoUnits = (ViewState["grd5"] as DataSet).Tables[0].Compute("Sum([Redo Units])", "").ToString();
                    //string varSales = (ViewState["grd5"] as DataSet).Tables[0].Compute("Sum([Sales-Unit])", "").ToString();
                    string varSalesUnit = (ViewState["grd5"] as DataSet).Tables[0].Compute("Sum([Sales Unit])", "").ToString();

                    if (Convert.ToInt32(varNewCase) > 0 && Convert.ToInt32(varRedoCase) > 0)
                    {
                        item["Cases Redo %"].Text = Math.Round(((Convert.ToDecimal(varRedoCase) / Convert.ToDecimal(varNewCase)) * 100), 2).ToString();
                    }
                    if (Convert.ToInt32(varNewUnits) > 0 && Convert.ToInt32(varRedoUnits) > 0)
                    {
                        item["Units Redo %"].Text = Math.Round(((Convert.ToDecimal(varRedoUnits) / Convert.ToDecimal(varNewUnits)) * 100), 2).ToString();
                    }
                }
            }
        }
        protected void grdDueToday_Five_PreRender(object source, EventArgs e)
        {
            //if (Convert.ToBoolean(ViewState["grdDueToday_Five"]) == true)
            //{
            //    RadGrid grdDueToday_Five = (RadGrid)grdInvoiceDetail.Items[0].FindControl("grdDueToday_Five");
            //    for (int i = 0; i < grdDueToday_Five.Items.Count; i++)
            //    {
            //        if (i < grdDueToday_Five.Items.Count)
            //        {
            //            grdDueToday_Five.Items[i].Edit = true;
            //        }
            //    }
            //    grdDueToday_Five.Rebind();
            //    ViewState["grdDueToday_Five"] = false;
            //}
        }

        protected void chkCommon_CheckedChanged(object sender, EventArgs e)
        {
            cmbSubHeader.OpenDropDownOnLoad = true;
            if (((sender as CheckBox).Parent).ID == "i0")
            {
                for (int i = 0; i < cmbSubHeader.Items.Count; i++)
                {
                    (cmbSubHeader.Items[i].FindControl("chkSelectHeader") as CheckBox).Checked = (sender as CheckBox).Checked;
                }
            }
            else
            {

            }
        }
        protected void cmbFrequency_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshGrid(Convert.ToInt32(rbType.SelectedValue));
        }

        protected void cmbHeader_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbSubHeader.Items.Clear();
            grdInvoiceDetail.DataSource = null;
            grdInvoiceDetail.DataBind();

            if (cmbHeader.SelectedValue != "0")
            {
                if (cmbHeader.SelectedValue == "1")
                {
                    lblCommon.Text = "Product";
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSubHeader, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                }
                if (cmbHeader.SelectedValue == "2")
                {
                    lblCommon.Text = "Product Group";
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSubHeader, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProductGroup, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                }
                if (cmbHeader.SelectedValue == "3")
                {
                    lblCommon.Text = "Product Category";
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSubHeader, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProductCategory, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                }
            }
            else
            {
                lblCommon.Text = "Select";
                cmbSubHeader.Items.Clear();
            }
            cmbSubHeader.OpenDropDownOnLoad = false;
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSubHeader);
            ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
        }

        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            string varSelectedHeader = "";
            try
            {
                for (int i = 0; i < cmbSubHeader.Items.Count; i++)
                {
                    if ((cmbSubHeader.Items[i].FindControl("chkSelectHeader") as CheckBox).Checked == true)
                    {
                        varSelectedHeader = varSelectedHeader + "," + (cmbSubHeader.Items[i].FindControl("lblCode") as Label).Text;
                    }
                }
                if (varSelectedHeader == "")
                {
                    if (cmbHeader.SelectedValue == "1")
                    {
                        ajxmngr.Alert("Please Select Product to filter");
                        return;
                    }
                    if (cmbHeader.SelectedValue == "2")
                    {
                        ajxmngr.Alert("Please Select Product Group to filter");
                        return;
                    }
                    if (cmbHeader.SelectedValue == "3")
                    {
                        ajxmngr.Alert("Please Select Product Category to filter");
                        return;
                    }
                }

                ViewState["SelectedHeader"] = varSelectedHeader == "" ? "0" : varSelectedHeader.Substring(1);
                Session["Header"] = cmbHeader.SelectedValue;
                Session["SubHeader"] = varSelectedHeader;
                RefreshGrid(Convert.ToInt32(rbType.SelectedValue));
                cmbSubHeader.OpenDropDownOnLoad = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdInvoiceDetail);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert("Search Fail " + ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdInvoiceDetail);
            }
        }

        protected void grdDueToday_Today_ItemCommand(object source, GridCommandEventArgs e)
        {

        }

        protected void lnkbtnToolTip_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            HiddenField varItemID = (HiddenField)item.FindControl("hdfGridItemID");
            string varCustCode = (sender as LinkButton).Text;
            int varOUID = Convert.ToInt32(cmbOU.SelectedValue);
            int varReportType = Convert.ToInt32(rbType.SelectedValue);
            int varDuration = Convert.ToInt32(cmbFrequency.SelectedValue);
            string varFrequncy = cmbFrequency.Text.ToString();
            //if (item.Parent.UniqueID.Contains("_Today"))
            //{
            //    varDuration = 365;
            //}
            //if (item.Parent.UniqueID.Contains("_Two"))
            //{
            //    varDuration = 275;
            //}
            //if (item.Parent.UniqueID.Contains("_Three"))
            //{
            //    varDuration = 180;
            //}
            //if (item.Parent.UniqueID.Contains("_Four"))
            //{
            //    varDuration = 90;
            //}
            //if (item.Parent.UniqueID.Contains("_Five"))
            //{
            //    varDuration = 30;
            //}
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg2", "Open_RedoCaseDetails('" + varCustCode + "'," + varOUID + "," + varReportType + "," + varDuration + ",'" + varFrequncy + "');", true);

        }
        protected void lnkbtnSaleAmount_Units_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            int varCustomerID = Convert.ToInt32(item["CustomerID"].Text == "" ? "0" : item["CustomerID"].Text);
            string varCustomerCode = item["Customer"].Text == "" ? "0" : item["Customer"].Text;
            DataSet DSRecord = new DataSet();
            if (varCustomerID != 0)
            {
                DSRecord = objWS_ProductionPlanning.PP_RedoCases_Dashboard((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, objLogin_Information.NatureOfBusinessID, varCustomerID, 0, 1, 2,
                objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginReferenceID,
                Convert.ToInt32(cmbOU.SelectedValue), true, Convert.ToByte(cmbHeader.SelectedValue),
                Convert.ToString(ViewState["SelectedHeader"]), Convert.ToInt32(rbType.SelectedValue), Convert.ToInt32(cmbDigitalOrImportant.SelectedValue == "" ? "0" : cmbDigitalOrImportant.SelectedValue));
                if (DSRecord.Tables[1].Rows.Count != 0)
                {
                    tltpDataOffice.Visible = true;
                    lblRecords.Text = varCustomerCode + " : " + "6th Month Sales Units/Amount";
                    grdAddressInformation_New.DataSource = DSRecord.Tables[1];
                    grdAddressInformation_New.DataBind();
                    tltpDataOffice.Show();
                }
                else
                {
                    ajxmngr.Alert("No Records Found.");
                }
            }
            else
            {
                ajxmngr.Alert("No Records Found.");
            }
        }
        protected void cmbDigitalOrImportant_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            RefreshGrid(Convert.ToInt32(rbType.SelectedValue));
        }

        protected void grdDueToday_Today_ItemCreated(object sender, GridItemEventArgs e)
        {
            //Below code has been added by rupesh on 08-07-2019 to restrict Export to Excel based on User access..
            if (e.Item.ItemType == GridItemType.CommandItem)
            {
                try
                {
                    if (Convert.ToBoolean((ViewState["pg_pp_RedoCasesDashboard_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                    {
                        var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
                        BtnExceltoExcel.Visible = false;
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbHeader);

                }

            }
            //End
        }

        protected void grdDueToday_Two_ItemCreated(object sender, GridItemEventArgs e)
        {
            //Below code has been added by rupesh on 08-07-2019 to restrict Export to Excel based on User access..
            if (e.Item.ItemType == GridItemType.CommandItem)
            {
                try
                {
                    if (Convert.ToBoolean((ViewState["pg_pp_RedoCasesDashboard_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                    {
                        var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
                        BtnExceltoExcel.Visible = false;
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbHeader);

                }

            }
            //End
        }

        protected void grdDueToday_Three_ItemCreated(object sender, GridItemEventArgs e)
        {
            //Below code has been added by rupesh on 08-07-2019 to restrict Export to Excel based on User access..
            if (e.Item.ItemType == GridItemType.CommandItem)
            {
                try
                {
                    if (Convert.ToBoolean((ViewState["pg_pp_RedoCasesDashboard_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                    {
                        var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
                        BtnExceltoExcel.Visible = false;
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbHeader);

                }

            }
            //End
        }

        protected void grdDueToday_Four_ItemCreated(object sender, GridItemEventArgs e)
        {
            //Below code has been added by rupesh on 08-07-2019 to restrict Export to Excel based on User access..
            if (e.Item.ItemType == GridItemType.CommandItem)
            {
                try
                {
                    if (Convert.ToBoolean((ViewState["pg_pp_RedoCasesDashboard_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                    {
                        var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
                        BtnExceltoExcel.Visible = false;
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbHeader);

                }

            }
            //End
        }

        protected void grdDueToday_Five_ItemCreated(object sender, GridItemEventArgs e)
        {
            //Below code has been added by rupesh on 08-07-2019 to restrict Export to Excel based on User access..
            if (e.Item.ItemType == GridItemType.CommandItem)
            {
                try
                {
                    if (Convert.ToBoolean((ViewState["pg_pp_RedoCasesDashboard_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                    {
                        var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
                        BtnExceltoExcel.Visible = false;
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbHeader);

                }

            }
            //End
        }

        protected void grdAddressInformation_New_ItemCreated(object sender, GridItemEventArgs e)
        {
            //Below code has been added by rupesh on 08-07-2019 to restrict Export to Excel based on User access..
            if (e.Item.ItemType == GridItemType.CommandItem)
            {
                try
                {
                    if (Convert.ToBoolean((ViewState["pg_pp_RedoCasesDashboard_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                    {
                        var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
                        BtnExceltoExcel.Visible = false;
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbHeader);

                }

            }
            //End
        }
    }
}
