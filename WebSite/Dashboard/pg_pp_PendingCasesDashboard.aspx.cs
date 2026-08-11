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
    public partial class pg_pp_PendingCasesDashboard : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_PP_MCustomerRequestType = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        const string pconst_JobEntryLOCID = "JobEntryLocationID";

        #endregion


        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["Dashboard_PendingCasesDashboard_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["Dashboard_PendingCasesDashboard_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], false, false, pnlOperationButton, false);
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
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_PendingCasesDashboard, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["Dashboard_PendingCasesDashboard_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    //for Page Load Warning Message
                    //string LiveUrl = new BL_Common.Form_Common_Method().Get_LiveUrl();

                    //if (LiveUrl != "")
                    //{
                    //    HyperLiveUrl.Text = LiveUrl;
                    //    HyperLiveUrl.NavigateUrl = LiveUrl;
                    //    tltpPageLoadMessage.Show();
                    //}

                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbOU, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, true, false);
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbJobEntryLocation, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_JobEntryLocation, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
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
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Operation_Button();
                    Set_Cookies();
                    Get_Cookies();
                    RefreshGrid();
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }

            }

        }

        private void RefreshGrid()
        {

            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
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
            DataSet MyDataset = new DataSet();
            MyDataset = objWS_ProductionPlanning.PP_PendingCases_Dashboard((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, objLogin_Information.NatureOfBusinessID, Convert.ToInt32(hdFCustomerID.Value == "" ? "0" : hdFCustomerID.Value), 0, 1, 1,
                objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginReferenceID, objLogin_Information.LoginOrganizationUnitID, varSelectedOU.Substring(1), objLogin_Information.LoginOrganizationUnitID == 0 ? cmbOU.Items.Count == varSelectedOUCount ? true : false : false, true, 
                Convert.ToInt32(cmbDigitalOrImportant.SelectedValue == "" ? "0" : cmbDigitalOrImportant.SelectedValue),
                Convert.ToInt32(cmbJobEntryLocation.SelectedValue == "" ? "0" : cmbJobEntryLocation.SelectedValue));
            grdInvoiceDetail.DataSource = MyDataset;
            grdInvoiceDetail.DataBind();
            if (MyDataset.Tables[0].Rows.Count > 0)
            {
                grdInvoiceDetail.MasterTableView.Columns[7].HeaderText = "Pending From One Day ( " + MyDataset.Tables[0].Rows[0]["DueInOneDay"].ToString() + " ) ";
                grdInvoiceDetail.MasterTableView.Columns[6].HeaderText = "Pending From Two Days ( " + MyDataset.Tables[0].Rows[0]["DueInTwoDay"].ToString() + " ) ";
                grdInvoiceDetail.MasterTableView.Columns[5].HeaderText = "Pending From Three Days ( " + MyDataset.Tables[0].Rows[0]["DueInThreeDay"].ToString() + " ) ";

                grdInvoiceDetail.MasterTableView.Columns[4].HeaderText = "Pending From Four Days ( " + MyDataset.Tables[0].Rows[0]["DueInFourDay"].ToString() + " ) ";
                grdInvoiceDetail.MasterTableView.Columns[3].HeaderText = "Pending From Five Days ( " + MyDataset.Tables[0].Rows[0]["DueInFiveDay"].ToString() + " ) ";
                grdInvoiceDetail.MasterTableView.Columns[2].HeaderText = "Pending From Six Days ( " + MyDataset.Tables[0].Rows[0]["DueInSixDay"].ToString() + " ) ";
                grdInvoiceDetail.MasterTableView.Columns[1].HeaderText = "Pending From Seven Days ( " + MyDataset.Tables[0].Rows[0]["DueInSevenDay"].ToString() + " ) ";
                grdInvoiceDetail.MasterTableView.Columns[0].HeaderText = "Pending From Eight Days ( " + MyDataset.Tables[0].Rows[0]["DueInEightDay"].ToString() + " ) ";
            }
            ViewState["grdDueToday_One"] = true;
            ViewState["grdDueToday_Two"] = true;
            ViewState["grdDueToday_Three"] = true;
            ViewState["grdDueToday_Four"] = true;
            ViewState["grdDueToday_Five"] = true;

            ViewState["grdDueToday_Six"] = true;
            ViewState["grdDueToday_Seven"] = true;
            ViewState["grdDueToday_Eight"] = true;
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
                RefreshGrid();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnRefresh);
            }
            else
            {

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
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
                                                RefreshGrid();
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                            }
                                            else
                                            {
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
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_UpdateDueDate('" + imgbtnview.Text.Replace("*", "") + "');", true);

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
                DataSet MyDataset = new DataSet();
                GridEditableItem item = (GridEditableItem)e.Item;
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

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

                int varCustomerID = Convert.ToInt32(hdFCustomerID.Value == "" ? "0" : hdFCustomerID.Value);
                RadGrid grdDueToday_One = (RadGrid)e.Item.FindControl("grdDueToday_One");

                //MyDataset = objWS_ProductionPlanning.PP_PendingCases_Dashboard((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, objLogin_Information.NatureOfBusinessID, varCustomerID, 0, 4, 0,
                // objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginReferenceID, objLogin_Information.LoginOrganizationUnitID, true);

                if (grdDueToday_One != null)
                {
                    ViewState["grdDueToday_One"] = true;
                    MyDataset = objWS_ProductionPlanning.PP_PendingCases_Dashboard((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, objLogin_Information.NatureOfBusinessID, varCustomerID, 0, 1, 0,
                        objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginReferenceID, objLogin_Information.LoginOrganizationUnitID, varSelectedOU.Substring(1), objLogin_Information.LoginOrganizationUnitID == 0 ? cmbOU.Items.Count == varSelectedOUCount ? true : false : false, true, 
                        Convert.ToInt32(cmbDigitalOrImportant.SelectedValue == "" ? "0" : cmbDigitalOrImportant.SelectedValue),
                         Convert.ToInt32(cmbJobEntryLocation.SelectedValue == "" ? "0" : cmbJobEntryLocation.SelectedValue));

                    //(item["DueInOneDay"].FindControl("lblRCDueInOneDay") as Label).Text = "";
                    //(item["DueInOneDay"].FindControl("lblRCDueInOneDay") as Label).Text = "No of Record(s) : " + MyDataset.Tables[0].Rows.Count;
                    //grdDueToday_One.DataSource = MyDataset.Tables[0].Select("PendingDays = 1");
                    grdDueToday_One.DataSource = MyDataset;
                    grdDueToday_One.DataBind();
                    //DataTable dtTable = new DataTable();
                    //dtTable = MyDataset.Tables[0].Clone();
                    //dtTable.Rows.Clear();
                    //foreach (DataRow row in MyDataset.Tables[0].Select("PendingDays = 1"))
                    //{
                    //    dtTable.LoadDataRow(row.ItemArray, true);
                    //}
                    ViewState["grd1"] = MyDataset;
                }

                RadGrid grdDueToday_Two = (RadGrid)e.Item.FindControl("grdDueToday_Two");
                if (grdDueToday_Two != null)
                {
                    ViewState["grdDueToday_Two"] = true;
                    MyDataset = objWS_ProductionPlanning.PP_PendingCases_Dashboard((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, objLogin_Information.NatureOfBusinessID, varCustomerID, 0, 2, 0,
                        objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginReferenceID, objLogin_Information.LoginOrganizationUnitID, varSelectedOU.Substring(1), objLogin_Information.LoginOrganizationUnitID == 0 ? cmbOU.Items.Count == varSelectedOUCount ? true : false : false, true, 
                        Convert.ToInt32(cmbDigitalOrImportant.SelectedValue == "" ? "0" : cmbDigitalOrImportant.SelectedValue),
                         Convert.ToInt32(cmbJobEntryLocation.SelectedValue == "" ? "0" : cmbJobEntryLocation.SelectedValue));

                    //(item["DueInTwoDay"].FindControl("lblRCDueInTwoDay") as Label).Text = "";
                    //(item["DueInTwoDay"].FindControl("lblRCDueInTwoDay") as Label).Text = "No of Record(s) : " + MyDataset.Tables[0].Rows.Count;
                    //grdDueToday_Two.DataSource = MyDataset.Tables[0].Select("PendingDays = 2");
                    grdDueToday_Two.DataSource = MyDataset;
                    grdDueToday_Two.DataBind();
                    //DataTable dtTable = new DataTable();
                    //dtTable = MyDataset.Tables[0].Clone();
                    //dtTable.Rows.Clear();
                    //foreach (DataRow row in MyDataset.Tables[0].Select("PendingDays = 2"))
                    //{
                    //    dtTable.LoadDataRow(row.ItemArray, true);
                    //}
                    ViewState["grd2"] = MyDataset;
                }
                RadGrid grdDueToday_Three = (RadGrid)e.Item.FindControl("grdDueToday_Three");
                if (grdDueToday_Three != null)
                {
                    ViewState["grdDueToday_Three"] = true;
                    MyDataset = objWS_ProductionPlanning.PP_PendingCases_Dashboard((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, objLogin_Information.NatureOfBusinessID, varCustomerID, 0, 3, 0,
                       objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginReferenceID, objLogin_Information.LoginOrganizationUnitID, varSelectedOU.Substring(1), objLogin_Information.LoginOrganizationUnitID == 0 ? cmbOU.Items.Count == varSelectedOUCount ? true : false : false, true, 
                       Convert.ToInt32(cmbDigitalOrImportant.SelectedValue == "" ? "0" : cmbDigitalOrImportant.SelectedValue),
                        Convert.ToInt32(cmbJobEntryLocation.SelectedValue == "" ? "0" : cmbJobEntryLocation.SelectedValue));

                    //(item["DueInThreeDay"].FindControl("lblRCDueInThreeDay") as Label).Text = "";
                    //(item["DueInThreeDay"].FindControl("lblRCDueInThreeDay") as Label).Text = "No of Record(s) : " + MyDataset.Tables[0].Rows.Count;
                    //grdDueToday_Three.DataSource = MyDataset.Tables[0].Select("PendingDays = 3");
                    grdDueToday_Three.DataSource = MyDataset;
                    grdDueToday_Three.DataBind();
                    //DataTable dtTable = new DataTable();
                    //dtTable = MyDataset.Tables[0].Clone();
                    //dtTable.Rows.Clear();
                    //foreach (DataRow row in MyDataset.Tables[0].Select("PendingDays = 3"))
                    //{
                    //    dtTable.LoadDataRow(row.ItemArray, true);
                    //}
                    ViewState["grd3"] = MyDataset;
                }
                RadGrid grdDueToday_Four = (RadGrid)e.Item.FindControl("grdDueToday_Four");
                if (grdDueToday_Four != null)
                {
                    ViewState["grdDueToday_Four"] = true;
                    MyDataset = objWS_ProductionPlanning.PP_PendingCases_Dashboard((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, objLogin_Information.NatureOfBusinessID, varCustomerID, 0, 4, 0,
                        objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginReferenceID, objLogin_Information.LoginOrganizationUnitID, varSelectedOU.Substring(1), objLogin_Information.LoginOrganizationUnitID == 0 ? cmbOU.Items.Count == varSelectedOUCount ? true : false : false, true, 
                        Convert.ToInt32(cmbDigitalOrImportant.SelectedValue == "" ? "0" : cmbDigitalOrImportant.SelectedValue),
                         Convert.ToInt32(cmbJobEntryLocation.SelectedValue == "" ? "0" : cmbJobEntryLocation.SelectedValue));

                    //(item["DueInFourDay"].FindControl("lblRCDueInFourDay") as Label).Text = "";
                    //(item["DueInFourDay"].FindControl("lblRCDueInFourDay") as Label).Text = "No of Record(s) : " + MyDataset.Tables[0].Rows.Count;
                    //grdDueToday_Four.DataSource = MyDataset.Tables[0].Select("PendingDays = 4");
                    grdDueToday_Four.DataSource = MyDataset;
                    grdDueToday_Four.DataBind();
                    //DataTable dtTable = new DataTable();
                    //dtTable = MyDataset.Tables[0].Clone();
                    //dtTable.Rows.Clear();
                    //foreach (DataRow row in MyDataset.Tables[0].Select("PendingDays = 4"))
                    //{
                    //    dtTable.LoadDataRow(row.ItemArray, true);
                    //}
                    ViewState["grd4"] = MyDataset;
                }
                RadGrid grdDueToday_Five = (RadGrid)e.Item.FindControl("grdDueToday_Five");
                if (grdDueToday_Five != null)
                {
                    ViewState["grdDueToday_Five"] = true;
                    MyDataset = objWS_ProductionPlanning.PP_PendingCases_Dashboard((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, objLogin_Information.NatureOfBusinessID, varCustomerID, 0, 5, 0,
                        objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginReferenceID, objLogin_Information.LoginOrganizationUnitID, varSelectedOU.Substring(1), objLogin_Information.LoginOrganizationUnitID == 0 ? cmbOU.Items.Count == varSelectedOUCount ? true : false : false, true, 
                        Convert.ToInt32(cmbDigitalOrImportant.SelectedValue == "" ? "0" : cmbDigitalOrImportant.SelectedValue),
                         Convert.ToInt32(cmbJobEntryLocation.SelectedValue == "" ? "0" : cmbJobEntryLocation.SelectedValue));

                    //(item["DueInFiveDay"].FindControl("lblRCDueInFiveDay") as Label).Text = "";
                    //(item["DueInFiveDay"].FindControl("lblRCDueInFiveDay") as Label).Text = "No of Record(s) : " + MyDataset.Tables[0].Rows.Count;
                    //grdDueToday_Five.DataSource = MyDataset.Tables[0].Select("PendingDays = 5");
                    grdDueToday_Five.DataSource = MyDataset;
                    grdDueToday_Five.DataBind();
                    //DataTable dtTable = new DataTable();
                    //dtTable = MyDataset.Tables[0].Clone();
                    //dtTable.Rows.Clear();
                    //foreach (DataRow row in MyDataset.Tables[0].Select("PendingDays = 5"))
                    //{
                    //    dtTable.LoadDataRow(row.ItemArray, true);
                    //}
                    ViewState["grd5"] = MyDataset;
                }

                RadGrid grdDueToday_Six = (RadGrid)e.Item.FindControl("grdDueToday_Six");
                if (grdDueToday_Six != null)
                {
                    ViewState["grdDueToday_Six"] = true;
                    MyDataset = objWS_ProductionPlanning.PP_PendingCases_Dashboard((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, objLogin_Information.NatureOfBusinessID, varCustomerID, 0, 6, 0,
                        objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginReferenceID, objLogin_Information.LoginOrganizationUnitID, varSelectedOU.Substring(1), objLogin_Information.LoginOrganizationUnitID == 0 ? cmbOU.Items.Count == varSelectedOUCount ? true : false : false, true, 
                        Convert.ToInt32(cmbDigitalOrImportant.SelectedValue == "" ? "0" : cmbDigitalOrImportant.SelectedValue),
                         Convert.ToInt32(cmbJobEntryLocation.SelectedValue == "" ? "0" : cmbJobEntryLocation.SelectedValue));

                    //(item["DueInSixDay"].FindControl("lblRCDueInSixDay") as Label).Text = "";
                    //(item["DueInSixDay"].FindControl("lblRCDueInSixDay") as Label).Text = "No of Record(s) : " + MyDataset.Tables[0].Rows.Count;
                    //grdDueToday_Six.DataSource = MyDataset.Tables[0].Select("PendingDays = 6");
                    grdDueToday_Six.DataSource = MyDataset;
                    grdDueToday_Six.DataBind();
                    //DataTable dtTable = new DataTable();
                    //dtTable = MyDataset.Tables[0].Clone();
                    //dtTable.Rows.Clear();
                    //foreach (DataRow row in MyDataset.Tables[0].Select("PendingDays = 6"))
                    //{
                    //    dtTable.LoadDataRow(row.ItemArray, true);
                    //}
                    ViewState["grd6"] = MyDataset;
                }
                RadGrid grdDueToday_Seven = (RadGrid)e.Item.FindControl("grdDueToday_Seven");
                if (grdDueToday_Seven != null)
                {
                    ViewState["grdDueToday_Seven"] = true;
                    MyDataset = objWS_ProductionPlanning.PP_PendingCases_Dashboard((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, objLogin_Information.NatureOfBusinessID, varCustomerID, 0, 7, 0,
                        objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginReferenceID, objLogin_Information.LoginOrganizationUnitID, varSelectedOU.Substring(1), objLogin_Information.LoginOrganizationUnitID == 0 ? cmbOU.Items.Count == varSelectedOUCount ? true : false : false, true, 
                        Convert.ToInt32(cmbDigitalOrImportant.SelectedValue == "" ? "0" : cmbDigitalOrImportant.SelectedValue),
                         Convert.ToInt32(cmbJobEntryLocation.SelectedValue == "" ? "0" : cmbJobEntryLocation.SelectedValue));

                    //(item["DueInSevenDay"].FindControl("lblRCDueInSevenDay") as Label).Text = "";
                    //(item["DueInSevenDay"].FindControl("lblRCDueInSevenDay") as Label).Text = "No of Record(s) : " + MyDataset.Tables[0].Rows.Count;
                    //grdDueToday_Seven.DataSource = MyDataset.Tables[0].Select("PendingDays = 7");
                    grdDueToday_Seven.DataSource = MyDataset;
                    grdDueToday_Seven.DataBind();
                    //DataTable dtTable = new DataTable();
                    //dtTable = MyDataset.Tables[0].Clone();
                    //dtTable.Rows.Clear();
                    //foreach (DataRow row in MyDataset.Tables[0].Select("PendingDays = 7"))
                    //{
                    //    dtTable.LoadDataRow(row.ItemArray, true);
                    //}
                    ViewState["grd7"] = MyDataset;
                }
                RadGrid grdDueToday_Eight = (RadGrid)e.Item.FindControl("grdDueToday_Eight");
                if (grdDueToday_Eight != null)
                {
                    ViewState["grdDueToday_Eight"] = true;
                    MyDataset = objWS_ProductionPlanning.PP_PendingCases_Dashboard((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, objLogin_Information.NatureOfBusinessID, varCustomerID, 0, 8, 0,
                        objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginReferenceID, objLogin_Information.LoginOrganizationUnitID, varSelectedOU.Substring(1), objLogin_Information.LoginOrganizationUnitID == 0 ? cmbOU.Items.Count == varSelectedOUCount ? true : false : false, true,
                        Convert.ToInt32(cmbDigitalOrImportant.SelectedValue == "" ? "0" : cmbDigitalOrImportant.SelectedValue),
                         Convert.ToInt32(cmbJobEntryLocation.SelectedValue == "" ? "0" : cmbJobEntryLocation.SelectedValue));

                    //(item["DueInEightDay"].FindControl("lblRCDueInEightDay") as Label).Text = "";
                    //(item["DueInEightDay"].FindControl("lblRCDueInEightDay") as Label).Text = "No of Record(s) : " + MyDataset.Tables[0].Rows.Count;
                    //grdDueToday_Eight.DataSource = MyDataset.Tables[0].Select("PendingDays = 8");
                    grdDueToday_Eight.DataSource = MyDataset;
                    grdDueToday_Eight.DataBind();
                    //DataTable dtTable = new DataTable();
                    //dtTable = MyDataset.Tables[0].Clone();
                    //dtTable.Rows.Clear();
                    //foreach (DataRow row in MyDataset.Tables[0].Select("PendingDays = 8"))
                    //{
                    //    dtTable.LoadDataRow(row.ItemArray, true);
                    //}
                    ViewState["grd8"] = MyDataset;
                }
            }

        }

        private void ExportToExcel(DataSet MyDataset)
        {
            DataTable dt = new DataTable();
            MyDataset.Tables[0].Columns.Remove("JobEntryID");
            MyDataset.Tables[0].Columns.Remove("ReferenceID");

            dt = MyDataset.Tables[0].Copy();

            string FileName = cmbOption.SelectedItem.Text.ToString();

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


        protected void btnPrint_Click(object sender, EventArgs e)
        {
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            ReportDocument myReportDocument = new ReportDocument();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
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
            int varCustomerID = Convert.ToInt32(hdFCustomerID.Value == "" ? "0" : hdFCustomerID.Value);
            DataSet MyDataset = new DataSet();
            MyDataset = objWS_ProductionPlanning.PP_PendingCases_Dashboard((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, objLogin_Information.NatureOfBusinessID, varCustomerID, 0, Convert.ToByte(cmbOption.SelectedValue), 0,
                objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginReferenceID, objLogin_Information.LoginOrganizationUnitID, varSelectedOU.Substring(1), objLogin_Information.LoginOrganizationUnitID == 0 ? cmbOU.Items.Count == varSelectedOUCount ? true : false : false, true,
                Convert.ToInt32(cmbDigitalOrImportant.SelectedValue == "" ? "0" : cmbDigitalOrImportant.SelectedValue),
                 Convert.ToInt32(cmbJobEntryLocation.SelectedValue == "" ? "0" : cmbJobEntryLocation.SelectedValue));
            if (MyDataset.Tables[0].Rows.Count > 0)
            {
                ExportToExcel(MyDataset);
                //myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_PendingCasesDashboard.rpt"));
                //if (objWS_ProductionPlanning.Show_DueDateCase(Session, this, myReportDocument, 0, cmbOption.SelectedItem.Text, MyDataset.Tables[0]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                //{
                //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbOption);
                //    return;
                //}
            }
            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbOption);
                return;
            }

            objWS_ProductionPlanning = null;
            myReportDocument = null;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
        }
        protected void cmbDigitalOrImportant_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            RefreshGrid();
        }

        #region grdDueToday_One
        protected void grdDueToday_One_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                //if ((item["ExpectedDeliveryDate"].Controls[0] as RadDatePicker).SelectedDate < System.DateTime.Now.Date)
                //{
                //    item["ExpectedDeliveryDate"].ForeColor = System.Drawing.Color.Red;
                //}
                //else
                //{
                //    item["ExpectedDeliveryDate"].ForeColor = System.Drawing.Color.Green;
                //}
                if ((item["DueDate1"].Controls[0] as RadDateTimePicker).SelectedDate != null)
                {
                    if (Convert.ToDateTime((item["DueDate1"].Controls[0] as RadDateTimePicker).SelectedDate.Value) < System.DateTime.Now.Date)
                    {
                        item["DueDate"].ForeColor = System.Drawing.Color.Red;
                    }
                    else
                    {
                        item["DueDate"].ForeColor = System.Drawing.Color.Green;
                    }
                }

            }
        }

        protected void grdDueToday_One_PreRender(object sender, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["grdDueToday_One"]) == true)
            {
                RadGrid grdDueToday_One = (RadGrid)grdInvoiceDetail.Items[0].FindControl("grdDueToday_One");
                for (int i = 0; i < grdDueToday_One.Items.Count; i++)
                {
                    if (i < grdDueToday_One.Items.Count)
                    {
                        grdDueToday_One.Items[i].Edit = true;
                    }
                }
                grdDueToday_One.Rebind();
                ViewState["grdDueToday_One"] = false;
            }
        }

        protected void grdDueToday_One_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            RadGrid grdDueToday_One = (RadGrid)grdInvoiceDetail.Items[0].FindControl("grdDueToday_One");
            if (grdDueToday_One != null)
            {
                grdDueToday_One.Rebind();
            }
        }

        protected void grdDueToday_One_SortCommand(object source, GridSortCommandEventArgs e)
        {
            DataSet SortedDataSet = BL_Common.Helper.TableSortView((ViewState["grd1"] as DataSet), e.SortExpression, e.NewSortOrder);
            e.Item.OwnerTableView.DataSource = SortedDataSet;
            e.Item.OwnerTableView.Rebind();
        }
        #endregion

        #region grdDueToday_Two
        protected void grdDueToday_Two_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                //if ((item["ExpectedDeliveryDate"].Controls[0] as RadDatePicker).SelectedDate < System.DateTime.Now.Date)
                //{
                //    item["ExpectedDeliveryDate"].ForeColor = System.Drawing.Color.Red;
                //}
                //else
                //{
                //    item["ExpectedDeliveryDate"].ForeColor = System.Drawing.Color.Green;
                //}
                if ((item["DueDate1"].Controls[0] as RadDateTimePicker).SelectedDate != null)
                {
                    if (Convert.ToDateTime((item["DueDate1"].Controls[0] as RadDateTimePicker).SelectedDate.Value) < System.DateTime.Now.Date)
                    {
                        item["DueDate"].ForeColor = System.Drawing.Color.Red;
                    }
                    else
                    {
                        item["DueDate"].ForeColor = System.Drawing.Color.Green;
                    }
                }

            }
        }

        protected void grdDueToday_Two_PreRender(object sender, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["grdDueToday_Two"]) == true)
            {
                RadGrid grdDueToday_Two = (RadGrid)grdInvoiceDetail.Items[0].FindControl("grdDueToday_Two");
                for (int i = 0; i < grdDueToday_Two.Items.Count; i++)
                {
                    if (i < grdDueToday_Two.Items.Count)
                    {
                        grdDueToday_Two.Items[i].Edit = true;
                    }
                }
                grdDueToday_Two.Rebind();
                ViewState["grdDueToday_Two"] = false;
            }
        }

        protected void grdDueToday_Two_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            RadGrid grdDueToday_Two = (RadGrid)grdInvoiceDetail.Items[0].FindControl("grdDueToday_Two");
            if (grdDueToday_Two != null)
            {
                grdDueToday_Two.Rebind();
            }
        }

        protected void grdDueToday_Two_SortCommand(object source, GridSortCommandEventArgs e)
        {
            DataSet SortedDataSet = BL_Common.Helper.TableSortView((ViewState["grd2"] as DataSet), e.SortExpression, e.NewSortOrder);
            e.Item.OwnerTableView.DataSource = SortedDataSet;
            e.Item.OwnerTableView.Rebind();
        }
        #endregion

        #region grdDueToday_Three
        protected void grdDueToday_Three_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                //if ((item["ExpectedDeliveryDate"].Controls[0] as RadDatePicker).SelectedDate < System.DateTime.Now.Date)
                //{
                //    item["ExpectedDeliveryDate"].ForeColor = System.Drawing.Color.Red;
                //}
                //else
                //{
                //    item["ExpectedDeliveryDate"].ForeColor = System.Drawing.Color.Green;
                //}
                if ((item["DueDate1"].Controls[0] as RadDateTimePicker).SelectedDate != null)
                {
                    if (Convert.ToDateTime((item["DueDate1"].Controls[0] as RadDateTimePicker).SelectedDate.Value) < System.DateTime.Now.Date)
                    {
                        item["DueDate"].ForeColor = System.Drawing.Color.Red;
                    }
                    else
                    {
                        item["DueDate"].ForeColor = System.Drawing.Color.Green;
                    }
                }

            }
        }

        protected void grdDueToday_Three_PreRender(object sender, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["grdDueToday_Three"]) == true)
            {
                RadGrid grdDueToday_Three = (RadGrid)grdInvoiceDetail.Items[0].FindControl("grdDueToday_Three");
                for (int i = 0; i < grdDueToday_Three.Items.Count; i++)
                {
                    if (i < grdDueToday_Three.Items.Count)
                    {
                        grdDueToday_Three.Items[i].Edit = true;
                    }
                }
                grdDueToday_Three.Rebind();
                ViewState["grdDueToday_Three"] = false;
            }
        }

        protected void grdDueToday_Three_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            RadGrid grdDueToday_Three = (RadGrid)grdInvoiceDetail.Items[0].FindControl("grdDueToday_Three");
            if (grdDueToday_Three != null)
            {
                grdDueToday_Three.Rebind();
            }
        }

        protected void grdDueToday_Three_SortCommand(object source, GridSortCommandEventArgs e)
        {
            DataSet SortedDataSet = BL_Common.Helper.TableSortView((ViewState["grd3"] as DataSet), e.SortExpression, e.NewSortOrder);
            e.Item.OwnerTableView.DataSource = SortedDataSet;
            e.Item.OwnerTableView.Rebind();
        }
        #endregion

        # region grdDueToday_Four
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
                GridEditableItem item = (GridEditableItem)e.Item;
                //if ((item["ExpectedDeliveryDate"].Controls[0] as RadDatePicker).SelectedDate < System.DateTime.Now.Date)
                //{
                //    item["ExpectedDeliveryDate"].ForeColor = System.Drawing.Color.Red;
                //}
                //else
                //{
                //    item["ExpectedDeliveryDate"].ForeColor = System.Drawing.Color.Green;
                //}
                if ((item["DueDate1"].Controls[0] as RadDateTimePicker).SelectedDate != null)
                {
                    if (Convert.ToDateTime((item["DueDate1"].Controls[0] as RadDateTimePicker).SelectedDate.Value) < System.DateTime.Now.Date)
                    {
                        item["DueDate"].ForeColor = System.Drawing.Color.Red;
                    }
                    else
                    {
                        item["DueDate"].ForeColor = System.Drawing.Color.Green;
                    }
                }

            }
        }
        protected void grdDueToday_Four_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["grdDueToday_Four"]) == true)
            {
                RadGrid grdDueToday_Four = (RadGrid)grdInvoiceDetail.Items[0].FindControl("grdDueToday_Four");
                for (int i = 0; i < grdDueToday_Four.Items.Count; i++)
                {
                    if (i < grdDueToday_Four.Items.Count)
                    {
                        grdDueToday_Four.Items[i].Edit = true;
                    }
                }
                grdDueToday_Four.Rebind();
                ViewState["grdDueToday_Four"] = false;
            }
        }

        protected void grdDueToday_Four_SortCommand(object source, Telerik.Web.UI.GridSortCommandEventArgs e)
        {
            DataSet SortedDataSet = BL_Common.Helper.TableSortView((ViewState["grd4"] as DataSet), e.SortExpression, e.NewSortOrder);
            e.Item.OwnerTableView.DataSource = SortedDataSet;
            e.Item.OwnerTableView.Rebind();

        }
        #endregion

        # region grdDueToday_Five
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

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                //if ((item["ExpectedDeliveryDate"].Controls[0] as RadDatePicker).SelectedDate < System.DateTime.Now.Date)
                //{
                //    item["ExpectedDeliveryDate"].ForeColor = System.Drawing.Color.Red;
                //}
                //else
                //{
                //    item["ExpectedDeliveryDate"].ForeColor = System.Drawing.Color.Green;
                //}
                if ((item["DueDate1"].Controls[0] as RadDateTimePicker).SelectedDate != null)
                {
                    if (Convert.ToDateTime((item["DueDate1"].Controls[0] as RadDateTimePicker).SelectedDate.Value) < System.DateTime.Now.Date)
                    {
                        item["DueDate"].ForeColor = System.Drawing.Color.Red;
                    }
                    else
                    {
                        item["DueDate"].ForeColor = System.Drawing.Color.Green;
                    }
                }

            }
        }
        protected void grdDueToday_Five_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["grdDueToday_Five"]) == true)
            {
                RadGrid grdDueToday_Five = (RadGrid)grdInvoiceDetail.Items[0].FindControl("grdDueToday_Five");
                for (int i = 0; i < grdDueToday_Five.Items.Count; i++)
                {
                    if (i < grdDueToday_Five.Items.Count)
                    {
                        grdDueToday_Five.Items[i].Edit = true;
                    }
                }
                grdDueToday_Five.Rebind();
                ViewState["grdDueToday_Five"] = false;
            }
        }

        protected void grdDueToday_Five_SortCommand(object source, Telerik.Web.UI.GridSortCommandEventArgs e)
        {
            DataSet SortedDataSet = BL_Common.Helper.TableSortView((ViewState["grd5"] as DataSet), e.SortExpression, e.NewSortOrder);
            e.Item.OwnerTableView.DataSource = SortedDataSet;
            e.Item.OwnerTableView.Rebind();

        }

        #endregion

        #region grdDueToday_Six
        protected void grdDueToday_Six_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            RadGrid grdDueToday_Six = (RadGrid)grdInvoiceDetail.Items[0].FindControl("grdDueToday_Six");
            if (grdDueToday_Six != null)
            {
                grdDueToday_Six.Rebind();
            }
        }
        protected void grdDueToday_Six_ItemDataBound(object sender, GridItemEventArgs e)
        {

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                //if ((item["ExpectedDeliveryDate"].Controls[0] as RadDatePicker).SelectedDate < System.DateTime.Now.Date)
                //{
                //    item["ExpectedDeliveryDate"].ForeColor = System.Drawing.Color.Red;
                //}
                //else
                //{
                //    item["ExpectedDeliveryDate"].ForeColor = System.Drawing.Color.Green;
                //}
                if ((item["DueDate1"].Controls[0] as RadDateTimePicker).SelectedDate != null)
                {
                    if (Convert.ToDateTime((item["DueDate1"].Controls[0] as RadDateTimePicker).SelectedDate.Value) < System.DateTime.Now.Date)
                    {
                        item["DueDate"].ForeColor = System.Drawing.Color.Red;
                    }
                    else
                    {
                        item["DueDate"].ForeColor = System.Drawing.Color.Green;
                    }
                }

            }
        }
        protected void grdDueToday_Six_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["grdDueToday_Six"]) == true)
            {
                RadGrid grdDueToday_Six = (RadGrid)grdInvoiceDetail.Items[0].FindControl("grdDueToday_Six");
                for (int i = 0; i < grdDueToday_Six.Items.Count; i++)
                {
                    if (i < grdDueToday_Six.Items.Count)
                    {
                        grdDueToday_Six.Items[i].Edit = true;
                    }
                }
                grdDueToday_Six.Rebind();
                ViewState["grdDueToday_Six"] = false;
            }
        }

        protected void grdDueToday_Six_SortCommand(object source, Telerik.Web.UI.GridSortCommandEventArgs e)
        {

            DataSet SortedDataSet = BL_Common.Helper.TableSortView((ViewState["grd6"] as DataSet), e.SortExpression, e.NewSortOrder);
            e.Item.OwnerTableView.DataSource = SortedDataSet;
            e.Item.OwnerTableView.Rebind();

        }

        # endregion

        # region grdDueToday_Seven
        protected void grdDueToday_Seven_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            RadGrid grdDueToday_Seven = (RadGrid)grdInvoiceDetail.Items[0].FindControl("grdDueToday_Seven");
            if (grdDueToday_Seven != null)
            {
                grdDueToday_Seven.Rebind();
            }
        }
        protected void grdDueToday_Seven_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                //if ((item["ExpectedDeliveryDate"].Controls[0] as RadDatePicker).SelectedDate < System.DateTime.Now.Date)
                //{
                //    item["ExpectedDeliveryDate"].ForeColor = System.Drawing.Color.Red;
                //}
                //else
                //{
                //    item["ExpectedDeliveryDate"].ForeColor = System.Drawing.Color.Green;
                //}
                if ((item["DueDate1"].Controls[0] as RadDateTimePicker).SelectedDate != null)
                {
                    if (Convert.ToDateTime((item["DueDate1"].Controls[0] as RadDateTimePicker).SelectedDate.Value) < System.DateTime.Now.Date)
                    {
                        item["DueDate"].ForeColor = System.Drawing.Color.Red;
                    }
                    else
                    {
                        item["DueDate"].ForeColor = System.Drawing.Color.Green;
                    }
                }

            }
        }
        protected void grdDueToday_Seven_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["grdDueToday_Seven"]) == true)
            {
                RadGrid grdDueToday_Seven = (RadGrid)grdInvoiceDetail.Items[0].FindControl("grdDueToday_Seven");
                for (int i = 0; i < grdDueToday_Seven.Items.Count; i++)
                {
                    if (i < grdDueToday_Seven.Items.Count)
                    {
                        grdDueToday_Seven.Items[i].Edit = true;
                    }
                }
                grdDueToday_Seven.Rebind();
                ViewState["grdDueToday_Seven"] = false;
            }
        }

        protected void grdDueToday_Seven_SortCommand(object source, Telerik.Web.UI.GridSortCommandEventArgs e)
        {

            DataSet SortedDataSet = BL_Common.Helper.TableSortView((ViewState["grd7"] as DataSet), e.SortExpression, e.NewSortOrder);
            e.Item.OwnerTableView.DataSource = SortedDataSet;
            e.Item.OwnerTableView.Rebind();

        }
        #endregion

        #region grdDueToday_Eight
        protected void grdDueToday_Eight_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            RadGrid grdDueToday_Eight = (RadGrid)grdInvoiceDetail.Items[0].FindControl("grdDueToday_Eight");
            if (grdDueToday_Eight != null)
            {
                grdDueToday_Eight.Rebind();
            }
        }
        protected void grdDueToday_Eight_ItemDataBound(object sender, GridItemEventArgs e)
        {

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                //if ((item["ExpectedDeliveryDate"].Controls[0] as RadDatePicker).SelectedDate < System.DateTime.Now.Date)
                //{
                //    item["ExpectedDeliveryDate"].ForeColor = System.Drawing.Color.Red;
                //}
                //else
                //{
                //    item["ExpectedDeliveryDate"].ForeColor = System.Drawing.Color.Green;
                //}
                if ((item["DueDate1"].Controls[0] as RadDateTimePicker).SelectedDate != null)
                {
                    if (Convert.ToDateTime((item["DueDate1"].Controls[0] as RadDateTimePicker).SelectedDate.Value) < System.DateTime.Now.Date)
                    {
                        item["DueDate"].ForeColor = System.Drawing.Color.Red;
                    }
                    else
                    {
                        item["DueDate"].ForeColor = System.Drawing.Color.Green;
                    }
                }
            }
        }
        protected void grdDueToday_Eight_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["grdDueToday_Eight"]) == true)
            {
                RadGrid grdDueToday_Eight = (RadGrid)grdInvoiceDetail.Items[0].FindControl("grdDueToday_Eight");
                for (int i = 0; i < grdDueToday_Eight.Items.Count; i++)
                {
                    if (i < grdDueToday_Eight.Items.Count)
                    {
                        grdDueToday_Eight.Items[i].Edit = true;
                    }
                }
                grdDueToday_Eight.Rebind();
                ViewState["grdDueToday_Eight"] = false;
            }
        }

        protected void grdDueToday_Eight_SortCommand(object source, Telerik.Web.UI.GridSortCommandEventArgs e)
        {
            DataSet SortedDataSet = BL_Common.Helper.TableSortView((ViewState["grd8"] as DataSet), e.SortExpression, e.NewSortOrder);
            e.Item.OwnerTableView.DataSource = SortedDataSet;
            e.Item.OwnerTableView.Rebind();

        }
        #endregion

        protected void cmbJobEntryLocation_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            RefreshGrid();
        }

        private void Set_Cookies()
        {
            try
            {
                #region Job Entry Location

                HttpCookie LocationID = new HttpCookie(pconst_JobEntryLOCID);
                LocationID[pconst_JobEntryLOCID] = Convert.ToString(cmbJobEntryLocation.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbJobEntryLocation.SelectedValue);
                LocationID.Expires = DateTime.MaxValue;
                Response.Cookies.Add(LocationID);

               

                #endregion
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }


        private void Get_Cookies()
        {
            try
            {
                HttpCookie LocationID = Request.Cookies[pconst_JobEntryLOCID];
                cmbJobEntryLocation.SelectedValue = (LocationID == null ? "" : LocationID[pconst_JobEntryLOCID].ToString());
                
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
