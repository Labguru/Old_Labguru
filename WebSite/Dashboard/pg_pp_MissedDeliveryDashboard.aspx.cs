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
    public partial class pg_pp_MissedDeliveryDashboard : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_PP_MCustomerRequestType = 0;
        const string pconst_JobEntryLOCID = "JobEntryLocationID";
        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        // int pvarDataSet_RowCounter;

        #endregion


        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["Dashboard_duedate_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["Dashboard_duedate_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], false, false, pnlOperationButton, false);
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
                  //  for Page Load Warning Message
                    string LiveUrl = new BL_Common.Form_Common_Method().Get_LiveUrl();

                    if (LiveUrl != "")
                    {
                        HyperLiveUrl.Text = LiveUrl;
                        HyperLiveUrl.NavigateUrl = LiveUrl;
                        tltpPageLoadMessage.Show();
                    }

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_MissedDelivery, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["Dashboard_duedate_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbOU, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, true, false);
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCityGroup, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCityGroup, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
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

                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCaseType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_CaseType, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbJobEntryLocation, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_JobEntryLocation, BL_Common.Common.Enum_ComboListType.Clt_Boundid);

                    cmbCaseType.Items.Insert(0, new RadComboBoxItem("", BL_Common.Common.Const_Zero_Value_In_String_DataType));
                    cmbCaseType.SelectedValue = "0";

                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Operation_Button();

                    Set_Cookies();
                    Get_Cookies();
                    RefreshGrid();
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
                     if (Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["IsFrench"]) == true)
                     BL_Common.Form_Common_Method.Set_Screen_Control_Text(SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmCustomerStatement);

                   // BL_Common.Form_Common_Method.InsertPageContolLableInMultiLanguage(frmCustomerStatement, 3132, 4, "", "labguru", "Common_I18N_New", 0);
                    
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

        protected void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshGrid();
            ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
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

            MyDataset = objWS_ProductionPlanning.PP_MissedDelivery_Dashboard((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, objLogin_Information.NatureOfBusinessID, Convert.ToInt32(hdFCustomerID.Value == "" ? "0" : hdFCustomerID.Value), 0, 0, 0, 0,
                objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginReferenceID, objLogin_Information.LoginOrganizationUnitID, true, Convert.ToInt32(cmbStatus.SelectedValue == "" ? "0" : cmbStatus.SelectedValue), 0, varSelectedOU.Substring(1), objLogin_Information.LoginOrganizationUnitID == 0 ? cmbOU.Items.Count == varSelectedOUCount ? true : false : false,
                Convert.ToDateTime(dtpDueDate.SelectedDate == null ? objLogin_Information.NullDate : dtpDueDate.SelectedDate), 0, Convert.ToInt32(cmbCityGroup.SelectedValue == "" ? "0" : cmbCityGroup.SelectedValue), Convert.ToInt32(cmbDigitalOrImportant.SelectedValue == "" ? "0" : cmbDigitalOrImportant.SelectedValue)
                ,Convert.ToInt32(cmbCaseType.SelectedValue == "" ? "0" : cmbCaseType.SelectedValue), Convert.ToInt32(cmbJobEntryLocation.SelectedValue == "" ? "0" : cmbJobEntryLocation.SelectedValue)
                );
            grdInvoiceDetail.DataSource = MyDataset;
            grdInvoiceDetail.DataBind();
            ViewState["grdInvoiceDetail"] = MyDataset;

            DataView view = new DataView(MyDataset.Tables[1]);
            DataTable distinctValues = view.ToTable(true, "JobEntryNumber");

            if (MyDataset.Tables[1].Rows.Count > 0)
            {
                grdInvoiceDetail.MasterTableView.Columns[0].HeaderText = "Delivery Missed ( " + distinctValues.Rows.Count.ToString() + " ) ";
            }
            else
            {
                grdInvoiceDetail.MasterTableView.Columns[0].HeaderText = "Delivery Missed ( " + 0.ToString() + " ) ";
            }
            ViewState["DueDate_Edit_Row_Warehouse"] = true;
        }



        protected void txtCustomerCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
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
            ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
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
                                                RefreshGrid();
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnRefresh);
                                            }
                                        }
                                        ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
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

        }

        protected void grdInvoiceDetail_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {

            grdInvoiceDetail.Rebind();
        }
        protected void lnkbtnCode_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;

            try
            {
                bool status = BL_Common.Form_Common_Method.Check_For_Security((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobInquiry, objLogin_Information.LoginRoleID, BL_Common.Common.Enum_ScreenPrivilege.Prv_View_Screen);
                if (status)
                {
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_UpdateDueDate('" + imgbtnview.Text.Replace("*", "") + "');", true);
                    imgbtnview.ForeColor = System.Drawing.ColorTranslator.FromHtml(BL_Common.Common.Enum_Hyperlink_Visited);
                }
                else
                {
                    ajxmngr.Alert("No Rights to access the Page.");
                }
                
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
                int varCustomerID = Convert.ToInt32(hdFCustomerID.Value == "" ? "0" : hdFCustomerID.Value);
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


                RadGrid grdDueToday_Two = (RadGrid)e.Item.FindControl("grdDueToday_Two");
                if (grdDueToday_Two != null)
                {
                    
                    MyDataset = (ViewState["grdInvoiceDetail"] as DataSet);

                    grdDueToday_Two.DataSource = MyDataset.Tables[1];
                    grdDueToday_Two.Rebind();
                    ViewState["grdDueToday_Two"] = MyDataset;
                }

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
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                //GridEditableItem item = (GridEditableItem)e.Item;
                //BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                //objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                //if ((item["ExpectedDeliveryDate"].Controls[0] as RadDateTimePicker).SelectedDate < objLogin_Information.ServerDate)
                //{
                //    item["ExpectedDeliveryDate"].ForeColor = System.Drawing.Color.Red;
                //}
                //else
                //{
                //    item["ExpectedDeliveryDate"].ForeColor = System.Drawing.Color.Green;
                //}
            }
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
        protected void grdDueToday_Two_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                RadGrid grdDueToday_Two = (RadGrid)grdInvoiceDetail.Items[0].FindControl("grdDueToday_Two");
                grdDueToday_Two.DataSource = (ViewState["grdInvoiceDetail"] as DataSet).Tables[1];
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
            //e.Item.OwnerTableView.SortExpressions.AddSortExpression(sortExpr);
            //grdDueToday_Two.Rebind();
            DataSet dsFromDT = new DataSet();
            dsFromDT.Tables.Add(ViewState["grdDueToday_Two"] as DataTable);
            DataSet SortedDataSet = BL_Common.Helper.TableSortView(dsFromDT, e.SortExpression, e.NewSortOrder);
            e.Item.OwnerTableView.DataSource = SortedDataSet;
            e.Item.OwnerTableView.Rebind();


        }

        //protected void btnPrint_Click(object sender, EventArgs e)
        //{
        //    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
        //    ReportDocument myReportDocument = new ReportDocument();
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

        //    int varCustomerID = Convert.ToInt32(hdFCustomerID.Value == "" ? "0" : hdFCustomerID.Value);
        //    DataTable MyDataset = new DataTable();
        //    MyDataset = objWS_ProductionPlanning.PP_TodayDelivery_Dashboard((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, objLogin_Information.NatureOfBusinessID, varCustomerID, 0, Convert.ToByte(cmbOption.SelectedValue),0, 0,
        //        objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginReferenceID, objLogin_Information.LoginOrganizationUnitID, true);
        //    if (MyDataset.Rows.Count > 0)
        //    {
        //        myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_DueDateDashboard.rpt"));
        //        if (objWS_ProductionPlanning.Show_DueDateCase(Session, this, myReportDocument, 0, cmbOption.SelectedItem.Text, MyDataset) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
        //        {
        //            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbOption);
        //            return;
        //        }
        //    }
        //    else
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbOption);
        //        return;
        //    }

        //    objWS_ProductionPlanning = null;
        //    myReportDocument = null;
        //}

        protected void btnPrint_Click(object sender, EventArgs e)
        {

            DataTable dt = new DataTable();
            dt = (ViewState["grdInvoiceDetail"] as DataSet).Tables[1].Copy();
            string FileName = "MissedDelivery";

            dt.Columns.Remove("JobEntryID");
            dt.Columns.Remove("ReferenceID");
            //dt.Columns.Remove("ExpectedDeliveryDate");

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
            ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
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
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Print_Fail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
        }

        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        protected void cmbCityGroup_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            RefreshGrid();
        }

        protected void cmbDigitalOrImportant_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            RefreshGrid();
        }

        protected void cmbCaseType_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            RefreshGrid();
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
