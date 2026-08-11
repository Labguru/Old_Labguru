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
    public partial class pg_pp_TodayDeliveryDashboard : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_PP_MCustomerRequestType = 0;
        const string pconst_JobEntryLOCID = "JobEntryLocationID";
        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        //int pvarDataSet_RowCounter;

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["Dashboard_duedate_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["Dashboard_duedate_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, false);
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
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerArea, txtAreaCode, txtAreaCode.ID, imgbtnArea.ID, "", 0, "");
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
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TodaysDelivery, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["Dashboard_duedate_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    //for Page Load Warning Message
                    string LiveUrl = new BL_Common.Form_Common_Method().Get_LiveUrl();

                    if (LiveUrl != "")
                    {
                        HyperLiveUrl.Text = LiveUrl;
                        HyperLiveUrl.NavigateUrl = LiveUrl;
                        tltpPageLoadMessage.Show();
                    }

                    int varSelectedOUCount = 0;
                    string varSelectedOU = "";
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbOU, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, true, false);
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCityGroup, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCityGroup, BL_Common.Common.Enum_ComboListType.Clt_Boundid,1);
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
                                varSelectedOU = varSelectedOU + "," + (cmbOU.Items[i].FindControl("lblCode") as Label).Text;
                                varSelectedOUCount++;
                            }
                        }
                    }

                    if (cmbOU.Items.Count == 2)
                    {
                        //cmbOU.Enabled = false;
                        (cmbOU.Items[1].FindControl("chkOU") as CheckBox).Checked = true;
                    }

                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCaseType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_CaseType, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                    cmbCaseType.Items.Insert(0, new RadComboBoxItem("", BL_Common.Common.Const_Zero_Value_In_String_DataType));
                    cmbCaseType.SelectedValue = "0";

                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode, txtCustomerCode.ID, imgbtnCustomer.ID, "", 0, "");
                    //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCustomer, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginOrganizationUnitID, (varSelectedOU == "" ? "" : varSelectedOU.Substring(1)), objLogin_Information.LoginOrganizationUnitID == 0 ? cmbOU.Items.Count == varSelectedOUCount ? true : false : false, objLogin_Information.LoginUserID, 0, 0, 5);
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbAttention, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_Attention, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                    Set_Cookies();
                    Get_Cookies();
                    btnRefresh_Click(null, null);

                    if (Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["IsFrench"]) == true)
                        BL_Common.Form_Common_Method.Set_Screen_Control_Text(SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmCustomerStatement);

                    //BL_Common.Form_Common_Method.InsertPageContolLableInMultiLanguage(frmCustomerStatement , 3131, 4, "", "labguru", "Common_I18N_New", 0);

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

        //protected void cmbOU_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    cmbCustomer.SelectedValue = "";
        //    cmbCustomer.Text = "";

        //    int varSelectedOUCount = 0;
        //    string varSelectedOU = "";
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

        //    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbOU, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, true, false);
        //    cmbOU.SelectedValue = objLogin_Information.LoginOrganizationUnitID.ToString();
        //    if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
        //    {
        //        cmbOU.Enabled = false;
        //        (cmbOU.Items[cmbOU.SelectedIndex].FindControl("chkOU") as CheckBox).Checked = true;
        //    }
        //    else
        //    {
        //        if (cmbOU.Items.Count > 1)
        //        {
        //            for (int i = 0; i < cmbOU.Items.Count; i++)
        //            {
        //                (cmbOU.Items[i].FindControl("chkOU") as CheckBox).Checked = true;
        //                varSelectedOU = varSelectedOU + "," + (cmbOU.Items[i].FindControl("lblCode") as Label).Text;
        //                varSelectedOUCount++;
        //            }
        //        }
        //    }

        //    if (cmbOU.Items.Count == 2)
        //    {
        //        //cmbOU.Enabled = false;
        //        (cmbOU.Items[1].FindControl("chkOU") as CheckBox).Checked = true;
        //    }

        //    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCustomer, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginOrganizationUnitID, (varSelectedOU == "" ? "" : varSelectedOU.Substring(1)), objLogin_Information.LoginOrganizationUnitID == 0 ? cmbOU.Items.Count == varSelectedOUCount ? true : false : false, objLogin_Information.LoginUserID, 0, 0, 1);
        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "Radiocheck", "Radiocheck();", true);
        //}

        private void RefreshGrid()
        {

            DataTable table1 = new DataTable();
            table1.Columns.Add("id");
            table1.Rows.Add(1);

            //objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            //BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            //objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            //MyDataset = objWS_ProductionPlanning.PP_TodayDelivery_Dashboard((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, objLogin_Information.NatureOfBusinessID, Convert.ToInt32(hdFCustomerID.Value == "" ? "0" : hdFCustomerID.Value), 0, Convert.ToInt32(hdfAreaID.Value == "" ? "0" : hdfAreaID.Value), 1, 1,
            //    objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginReferenceID, objLogin_Information.LoginOrganizationUnitID, true);
            grdInvoiceDetail.DataSource = table1;
            grdInvoiceDetail.Rebind();
            ViewState["Main"] = table1;
            //if (MyDataset.Tables[0].Rows.Count > 0)
            //{
            //    grdInvoiceDetail.MasterTableView.Columns[0].HeaderText = "Today's Delivery (Cases - " + MyDataset.Tables[0].Rows[0]["DueToDay"].ToString() + "";
            //    grdInvoiceDetail.MasterTableView.Columns[1].HeaderText = "Area wise Count";
            //    BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdInvoiceDetail.ID, false);

            //}
            ViewState["DueDate_Edit_Row_Warehouse"] = true;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
        }


        protected void txtAreaCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerArea, txtAreaCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtAreaCode.ID, out My_DataRow);//, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, 0, 0, "", txtCustomerCode.Text.Trim());
            hdfAreaID.Value = My_DataRow["ID"].ToString();
            txtAreaCode.Text = My_DataRow["Code"].ToString();
            txtArea.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["Description"].ToString() != "")
            {
                RefreshGrid();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnRefresh);
            }
            else
            {

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAreaCode);
            }

            ViewState["ImageButtonClicked"] = false;
        }

        protected void imgbtnArea_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtAreaCode_TextChanged(sender, e);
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
                //break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);

                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerArea:
                                    {

                                        if (varSearchComponent[2].ToString() == txtAreaCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfAreaID);
                                            varControlArrayList.Add(txtAreaCode);
                                            varControlArrayList.Add(txtArea);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfAreaID.Value != "")
                                            {
                                                RefreshGrid();
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnRefresh);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAreaCode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer:
                                    {

                                        if (varSearchComponent[2].ToString() == txtCustomerCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCustomerID);
                                            varControlArrayList.Add(txtCustomerCode);
                                            varControlArrayList.Add(txtCustomerDescription);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);

                                            if (hdfCustomerID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAreaCode);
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
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdInvoiceDetail.DataSource = (ViewState["Main"] as DataTable);
            }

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
                imgbtnview.ForeColor = System.Drawing.ColorTranslator.FromHtml(BL_Common.Common.Enum_Hyperlink_Visited);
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
                DataTable MyDataset = new DataTable();
                GridEditableItem item = (GridEditableItem)e.Item;
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                int varCustomerID = Convert.ToInt32(hdfCustomerID.Value == "" ? "0" : hdfCustomerID.Value);
                int varAttentionID = Convert.ToInt32(cmbAttention.SelectedValue == "" ? "0" : cmbAttention.SelectedValue);
                //Convert.ToInt32(cmbCustomer.SelectedValue == "" ? "0" : cmbCustomer.SelectedValue);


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

                RadGrid grdDueToday_Today = (RadGrid)e.Item.FindControl("grdDueToday_Today");
                if (grdDueToday_Today != null)
                {

                    MyDataset = objWS_ProductionPlanning.PP_TodayDelivery_Dashboard((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, objLogin_Information.NatureOfBusinessID, varCustomerID, 0, Convert.ToInt32(hdfAreaID.Value == "" ? "0" : hdfAreaID.Value), 1, 0,
                        objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginReferenceID, objLogin_Information.LoginOrganizationUnitID, true, 0, Convert.ToInt16(cmbFilterOn.SelectedValue == "" ? "0" : cmbFilterOn.SelectedValue), varSelectedOU.Substring(1), objLogin_Information.LoginOrganizationUnitID == 0 ? cmbOU.Items.Count == varSelectedOUCount ? true : false : false, objLogin_Information.NullDate, Convert.ToInt32(cmbStatus.SelectedValue), Convert.ToInt32(cmbCityGroup.SelectedValue == "" ? "0" : cmbCityGroup.SelectedValue),
                        Convert.ToInt32(cmbDigitalOrImportant.SelectedValue == "" ? "0" : cmbDigitalOrImportant.SelectedValue), varAttentionID,
                        Convert.ToInt32(cmbCaseType.SelectedValue == "" ? "0" : cmbCaseType.SelectedValue),
                          Convert.ToInt32(cmbJobEntryLocation.SelectedValue == "" ? "0" : cmbJobEntryLocation.SelectedValue)
                        );

                    grdInvoiceDetail.MasterTableView.Columns[0].HeaderText = "Today's Delivery (Cases - " + MyDataset.Compute("Count(JobEntryNumber)", "") + " , Units - " + MyDataset.Compute("Sum(Unit)", "") + " ) ";

                    //(item["DueToDay"].FindControl("lblRCDueToDay") as Label).Text = "";
                    //(item["DueToDay"].FindControl("lblRCDueToDay") as Label).Text = "No of Record(s) : " + MyDataset.Rows.Count;

                    ViewState["grdDueToday_Today"] = MyDataset;
                    grdDueToday_Today.DataSource = MyDataset;
                    grdDueToday_Today.DataBind();
                }
                RadGrid grdDueToday_Three = (RadGrid)e.Item.FindControl("grdDueToday_Three");
                RadGrid grdDueToday_Two = (RadGrid)e.Item.FindControl("grdDueToday_Two");

                if (cmbFilterOn.SelectedValue == "1")
                {
                    grdDueToday_Two.Columns[0].HeaderText = "Area";
                    grdDueToday_Three.Columns[0].HeaderText = "Area";
                    grdInvoiceDetail.Columns[1].HeaderText = "Area wise Count";
                    grdInvoiceDetail.Columns[2].HeaderText = "Area wise Count";
                }
                else if (cmbFilterOn.SelectedValue == "2")
                {
                    grdDueToday_Two.Columns[0].HeaderText = "City";
                    grdDueToday_Three.Columns[0].HeaderText = "City";
                    grdInvoiceDetail.Columns[1].HeaderText = "City wise Count";
                    grdInvoiceDetail.Columns[2].HeaderText = "City wise Count";
                }
                else if (cmbFilterOn.SelectedValue == "3")
                {
                    grdDueToday_Two.Columns[0].HeaderText = "Station";
                    grdDueToday_Three.Columns[0].HeaderText = "Station";
                    grdInvoiceDetail.Columns[1].HeaderText = "Station wise Count";
                    grdInvoiceDetail.Columns[2].HeaderText = "Station wise Count";
                }
                else
                {
                    grdDueToday_Two.Columns[0].HeaderText = "State";
                    grdDueToday_Three.Columns[0].HeaderText = "State";
                    grdInvoiceDetail.Columns[1].HeaderText = "State wise Count";
                    grdInvoiceDetail.Columns[2].HeaderText = "State wise Count";
                }

                if (grdDueToday_Two != null)
                {
                    MyDataset = objWS_ProductionPlanning.PP_TodayDelivery_Dashboard((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, objLogin_Information.NatureOfBusinessID, varCustomerID, 0, Convert.ToInt32(hdfAreaID.Value == "" ? "0" : hdfAreaID.Value), 3, 0,
                        objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginReferenceID, objLogin_Information.LoginOrganizationUnitID, true, 0, Convert.ToInt16(cmbFilterOn.SelectedValue == "" ? "0" : cmbFilterOn.SelectedValue), varSelectedOU.Substring(1), objLogin_Information.LoginOrganizationUnitID == 0 ? cmbOU.Items.Count == varSelectedOUCount ? true : false : false, objLogin_Information.NullDate, 0, 0,
                        Convert.ToInt32(cmbDigitalOrImportant.SelectedValue == "" ? "0" : cmbDigitalOrImportant.SelectedValue), varAttentionID,
                        Convert.ToInt32(cmbCaseType.SelectedValue == "" ? "0" : cmbCaseType.SelectedValue),
                        Convert.ToInt32(cmbJobEntryLocation.SelectedValue == "" ? "0" : cmbJobEntryLocation.SelectedValue));
                    //  grdInvoiceDetail.MasterTableView.Columns[0].HeaderText = "Today's Delivery (Cases - " + MyDataset.Tables[0].Compute("Count(JobEntryNumber)", "") + " , Units - " + MyDataset.Tables[0].Compute("Sum(Unit)", "") + " ) ";

                    //(item["DeliveryMissed"].FindControl("lblRCDeliveryMissedOne") as Label).Text = "";
                    //(item["DeliveryMissed"].FindControl("lblRCDeliveryMissedOne") as Label).Text = "No of Record(s) : " + MyDataset.Rows.Count;

                    grdDueToday_Two.DataSource = MyDataset;
                    grdDueToday_Two.DataBind();
                    ViewState["grdDueToday_Two"] = MyDataset;
                }
                if (grdDueToday_Three != null)
                {
                    MyDataset = objWS_ProductionPlanning.PP_TodayDelivery_Dashboard((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, objLogin_Information.NatureOfBusinessID, varCustomerID, 0, Convert.ToInt32(hdfAreaID.Value == "" ? "0" : hdfAreaID.Value), 4, 0,
                    objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginReferenceID, objLogin_Information.LoginOrganizationUnitID, true, 0, Convert.ToInt16(cmbFilterOn.SelectedValue == "" ? "0" : cmbFilterOn.SelectedValue), varSelectedOU.Substring(1), objLogin_Information.LoginOrganizationUnitID == 0 ? cmbOU.Items.Count == varSelectedOUCount ? true : false : false, objLogin_Information.NullDate, 0, 0,
                    Convert.ToInt32(cmbDigitalOrImportant.SelectedValue == "" ? "0" : cmbDigitalOrImportant.SelectedValue), varAttentionID,
                    Convert.ToInt32(cmbCaseType.SelectedValue == "" ? "0" : cmbCaseType.SelectedValue),
                    Convert.ToInt32(cmbJobEntryLocation.SelectedValue == "" ? "0" : cmbJobEntryLocation.SelectedValue));
                    //  grdInvoiceDetail.MasterTableView.Columns[0].HeaderText = "Today's Delivery (Cases - " + MyDataset.Tables[0].Compute("Count(JobEntryNumber)", "") + " , Units - " + MyDataset.Tables[0].Compute("Sum(Unit)", "") + " ) ";

                    //(item["DeliveryMissed"].FindControl("lblRCDeliveryMissedTwo") as Label).Text = "";
                    //(item["DeliveryMissed"].FindControl("lblRCDeliveryMissedTwo") as Label).Text = "No of Record(s) : " + MyDataset.Rows.Count;

                    grdDueToday_Three.DataSource = MyDataset;
                    grdDueToday_Three.DataBind();
                    ViewState["grdDueToday_Three"] = MyDataset;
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
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                if ((item["ExpectedDeliveryDate"].Controls[0] as RadDateTimePicker).SelectedDate < objLogin_Information.ServerDate)
                {
                    item["ExpectedDeliveryDate"].ForeColor = System.Drawing.Color.Red;
                }
                else
                {
                    item["ExpectedDeliveryDate"].ForeColor = System.Drawing.Color.Green;
                }
            }
        }
        protected void grdDueToday_Today_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["DueDate_Edit_Row_Warehouse"]) == true)
            {
                RadGrid grdDueToday_Today = (RadGrid)grdInvoiceDetail.Items[0].FindControl("grdDueToday_Today");
                for (int i = 0; i < grdDueToday_Today.Items.Count; i++)
                {
                    if (i < grdDueToday_Today.Items.Count)
                    {
                        grdDueToday_Today.Items[i].Edit = true;
                    }
                }
                grdDueToday_Today.Rebind();
                ViewState["DueDate_Edit_Row_Warehouse"] = false;
            }
        }
        protected void grdDueToday_Today_SortCommand(object source, Telerik.Web.UI.GridSortCommandEventArgs e)
        {

            ////RadGrid grdDueToday_Today = (RadGrid)grdInvoiceDetail.Items[0].FindControl("grdDueToday_Today");
            ////GridSortExpression sortExpr = new GridSortExpression();
            ////sortExpr.FieldName = e.SortExpression;
            ////if (e.NewSortOrder == GridSortOrder.Ascending)
            ////{
            ////    sortExpr.SortOrder = GridSortOrder.Ascending;
            ////}
            ////else if (e.NewSortOrder == GridSortOrder.Descending)
            ////{
            ////    sortExpr.SortOrder = GridSortOrder.Descending;
            ////}
            ////else if (e.NewSortOrder == GridSortOrder.None)
            ////{
            ////    sortExpr.SortOrder = GridSortOrder.None;
            ////}
            ////e.Item.OwnerTableView.SortExpressions.AddSortExpression(sortExpr);
            ////grdDueToday_Today.Rebind();

            //GridSortExpression sortExpr = new GridSortExpression();
            //sortExpr.FieldName = e.SortExpression;
            //string varDataSetSort = "";
            //if (e.NewSortOrder == GridSortOrder.Ascending)
            //{
            //    sortExpr.SortOrder = GridSortOrder.Ascending;
            //    varDataSetSort = "DESC";
            //}
            //else if (e.NewSortOrder == GridSortOrder.Descending)
            //{
            //    sortExpr.SortOrder = GridSortOrder.Descending;
            //    varDataSetSort = "ASC";

            //}
            //else if (e.NewSortOrder == GridSortOrder.None)
            //{
            //    sortExpr.SortOrder = GridSortOrder.None;
            //}
            //if (ViewState["grdDueToday_Today"] != null)
            //{
            //    DataTable DueToday_Today = new DataTable();
            //    DueToday_Today = (ViewState["grdDueToday_Today"] as DataTable);
            //    DueToday_Today.DefaultView.Sort = "" + sortExpr.FieldName + " " + varDataSetSort + "";
            //    DueToday_Today.AcceptChanges();
            //    DueToday_Today = DueToday_Today.DefaultView.ToTable();
            //    ViewState["grdDueToday_Today"] = DueToday_Today;
            //}

            //e.Item.OwnerTableView.SortExpressions.AddSortExpression(sortExpr);
            ////grdDueToday_Today.Rebind();
            RadGrid grdDueToday_Today = (RadGrid)grdInvoiceDetail.Items[0].FindControl("grdDueToday_Today");
            DataSet dsFromDT = new DataSet();
            dsFromDT.Tables.Add(ViewState["grdDueToday_Today"] as DataTable);
            DataSet SortedDataSet = BL_Common.Helper.TableSortView(dsFromDT, e.SortExpression, e.NewSortOrder);
            //e.Item.OwnerTableView.DataSource = SortedDataSet;
            //e.Item.OwnerTableView.Rebind();
            grdDueToday_Today.DataSource = SortedDataSet;
            grdDueToday_Today.Rebind();


        }
        protected void grdDueToday_Today_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                RadGrid grdDueToday_Today = (RadGrid)grdInvoiceDetail.Items[0].FindControl("grdDueToday_Today");
                grdDueToday_Today.DataSource = (ViewState["grdDueToday_Today"] as DataTable);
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
        protected void grdDueToday_Two_ItemDataBound(object sender, GridItemEventArgs e)
        {

        }
        protected void grdDueToday_Two_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["DueDate_Edit_Row_Warehouse"]) == true)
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
                ViewState["DueDate_Edit_Row_Warehouse"] = false;
            }
        }
        protected void grdDueToday_Two_SortCommand(object source, Telerik.Web.UI.GridSortCommandEventArgs e)
        {

            //RadGrid grdDueToday_Two = (RadGrid)grdInvoiceDetail.Items[0].FindControl("grdDueToday_Two");
            //GridSortExpression sortExpr = new GridSortExpression();
            //sortExpr.FieldName = e.SortExpression;
            //if (e.NewSortOrder == GridSortOrder.Ascending)
            //{
            //    sortExpr.SortOrder = GridSortOrder.Ascending;
            //}
            //else if (e.NewSortOrder == GridSortOrder.Descending)
            //{
            //    sortExpr.SortOrder = GridSortOrder.Descending;
            //}
            //else if (e.NewSortOrder == GridSortOrder.None)
            //{
            //    sortExpr.SortOrder = GridSortOrder.None;
            //}
            //e.Item.OwnerTableView.SortExpressions.AddSortExpression(sortExpr);
            //grdDueToday_Two.Rebind();
            RadGrid grdDueToday_Two = (RadGrid)grdInvoiceDetail.Items[0].FindControl("grdDueToday_Today");
            DataSet dsFromDT = new DataSet();
            dsFromDT.Tables.Add(ViewState["grdDueToday_Two"] as DataTable);
            DataSet SortedDataSet = BL_Common.Helper.TableSortView(dsFromDT, e.SortExpression, e.NewSortOrder);
            //e.Item.OwnerTableView.DataSource = SortedDataSet;
            //e.Item.OwnerTableView.Rebind();
            grdDueToday_Two.DataSource = SortedDataSet;
            grdDueToday_Two.Rebind();


        }
        protected void grdDueToday_Two_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                RadGrid grdDueToday_Two = (RadGrid)grdInvoiceDetail.Items[0].FindControl("grdDueToday_Two");
                grdDueToday_Two.DataSource = (ViewState["grdDueToday_Two"] as DataTable);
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
        protected void grdDueToday_Three_ItemDataBound(object sender, GridItemEventArgs e)
        {

        }
        protected void grdDueToday_Three_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["DueDate_Edit_Row_Warehouse"]) == true)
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
                ViewState["DueDate_Edit_Row_Warehouse"] = false;
            }
        }
        protected void grdDueToday_Three_SortCommand(object source, Telerik.Web.UI.GridSortCommandEventArgs e)
        {

            //RadGrid grdDueToday_Three = (RadGrid)grdInvoiceDetail.Items[0].FindControl("grdDueToday_Three");
            //GridSortExpression sortExpr = new GridSortExpression();
            //sortExpr.FieldName = e.SortExpression;
            //if (e.NewSortOrder == GridSortOrder.Ascending)
            //{
            //    sortExpr.SortOrder = GridSortOrder.Ascending;
            //}
            //else if (e.NewSortOrder == GridSortOrder.Descending)
            //{
            //    sortExpr.SortOrder = GridSortOrder.Descending;
            //}
            //else if (e.NewSortOrder == GridSortOrder.None)
            //{
            //    sortExpr.SortOrder = GridSortOrder.None;
            //}
            //e.Item.OwnerTableView.SortExpressions.AddSortExpression(sortExpr);
            //grdDueToday_Three.Rebind();
            RadGrid grdDueToday_Three = (RadGrid)grdInvoiceDetail.Items[0].FindControl("grdDueToday_Today");
            DataSet dsFromDT = new DataSet();
            dsFromDT.Tables.Add(ViewState["grdDueToday_Three"] as DataTable);
            DataSet SortedDataSet = BL_Common.Helper.TableSortView(dsFromDT, e.SortExpression, e.NewSortOrder);
            //e.Item.OwnerTableView.DataSource = SortedDataSet;
            //e.Item.OwnerTableView.Rebind();
            grdDueToday_Three.DataSource = SortedDataSet;
            grdDueToday_Three.Rebind();

        }
        protected void grdDueToday_Three_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                RadGrid grdDueToday_Three = (RadGrid)grdInvoiceDetail.Items[0].FindControl("grdDueToday_Three");
                grdDueToday_Three.DataSource = (ViewState["grdDueToday_Three"] as DataTable);
            }
        }
        protected void btnPrint_Click(object sender, EventArgs e)
        {
            if ((ViewState["grdDueToday_Today"] as DataTable).Rows.Count > 0)
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                ReportDocument myReportDocument = new ReportDocument();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                //int varCustomerID = Convert.ToInt32(cmbCustomer.SelectedValue == "" ? "0" : cmbCustomer.SelectedValue);
                int varCustomerID = Convert.ToInt32(hdfCustomerID.Value == "" ? "0" : hdfCustomerID.Value);
                myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_TodayDeliveryDashboard.rpt"));

                objWS_ProductionPlanning.PP_TodayDelivery_Dashboard_Print(Session, Page, myReportDocument, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, objLogin_Information.NatureOfBusinessID, varCustomerID, 0, Convert.ToInt32(hdfAreaID.Value == "" ? "0" : hdfAreaID.Value), Convert.ToByte(cmbOption.SelectedValue), 0,
                    objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginReferenceID, objLogin_Information.LoginOrganizationUnitID, true, (ViewState["grdDueToday_Today"] as DataTable));

            }
            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataTable).Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbOption);
                return;
            }
            objWS_ProductionPlanning = null;
        }

        protected void lnkbtnProgress_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            HiddenField JobEntryID = (HiddenField)item.FindControl("JobEntryID");
            HiddenField ReferenceID = (HiddenField)item.FindControl("ReferenceID");
            LinkButton lnkbtnImpNo = (LinkButton)item.FindControl("lnkbtnImpNo");
            try
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1_pro", "Open_JobProgressDetail(" + JobEntryID.Value + ", " + ReferenceID.Value + ",3036 ,'" + lnkbtnImpNo.Text.Replace("*", "") + "');", true);

            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataTable).Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Print_Fail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = new DataTable();
                (ViewState["grdDueToday_Today"] as DataTable).Columns.Remove("JobEntryID");
                (ViewState["grdDueToday_Today"] as DataTable).Columns.Remove("ReferenceID");
                //(ViewState["grdDueToday_Today"] as DataTable).Columns.Remove("Area");
                dt = (ViewState["grdDueToday_Today"] as DataTable).Copy();
                string FileName = "Today'sDelivery";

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
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }

        }
        protected void cmbFilterOn_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cmbFilterOn.SelectedValue == "1")
            {
                cmbFilterOn.SelectedValue = "1";
                RefreshGrid();
            }
            else if (cmbFilterOn.SelectedValue == "2")
            {
                cmbFilterOn.SelectedValue = "2";
                RefreshGrid();
            }
            else if (cmbFilterOn.SelectedValue == "3")
            {
                cmbFilterOn.SelectedValue = "3";
                RefreshGrid();
            }
            else
            {
                cmbFilterOn.SelectedValue = "4";
                RefreshGrid();
            }
        }

        protected void cmbStatus_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            RefreshGrid();
        }

        protected void cmbCityGroup_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            RefreshGrid();
        }

        protected void imgbtnCustomer_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerCode_TextChanged(sender, e);
        }
        protected void txtCustomerCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow,
                  (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtCustomerCode.Text.Trim(), false, false, true, 0, 0);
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAreaCode);
            }
        }
        protected void cmbDigitalOrImportant_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            RefreshGrid();
        }

        protected void cmbAttention_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            RefreshGrid();
        }

        protected void cmbCaseType_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            RefreshGrid();
        }

        protected void grdInvoiceDetail_ItemCreated(object sender, GridItemEventArgs e)
        {
            //Below code has been added by amit on 06-07-2019 to restrict Export to Excel based on User access..
            if (e.Item.ItemType == GridItemType.CommandItem)
            {
                try
                {
                    if (Convert.ToBoolean((ViewState["Dashboard_duedate_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                    {
                        var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
                        BtnExceltoExcel.Visible = false;
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdInvoiceDetail);
                }
                
            }
            //End
        }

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
