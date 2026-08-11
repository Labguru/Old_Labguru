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
    public partial class pg_PP_CasesAnalysis_India : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_PP_MCustomerRequestType = 0;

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
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_CasesAnalysis_India, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["Dashboard_duedate_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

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
                    Set_Atribute_For_Search_Component_And_Link_Window();

                    RefreshGrid();
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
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
            int varSelectedOUCount = 0;
            string varSelectedOU = "";
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataSet MyDataset = new DataSet();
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
            DateTime varDays;
            varDays = Convert.ToDateTime(objLogin_Information.ServerDate.AddDays(0));

            MyDataset = objWS_ProductionPlanning.PP_CasesAnalysis_India(varDays, 2, objLogin_Information.LoginOrganizationUnitID, varSelectedOU.Substring(1), objLogin_Information.LoginOrganizationUnitID == 0 ? cmbOU.Items.Count == varSelectedOUCount ? true : false : false, "", Convert.ToInt32(hdFCustomerID.Value == "" ? "0" : hdFCustomerID.Value), Convert.ToInt32(cmbDigitalOrImportant.SelectedValue == "" ? "0" : cmbDigitalOrImportant.SelectedValue));
            grdInvoiceDetail.DataSource = MyDataset;
            grdInvoiceDetail.DataBind();
            if (MyDataset.Tables[0].Rows.Count > 0)
            {
                grdInvoiceDetail.MasterTableView.Columns[0].HeaderText = objLogin_Information.ServerDate.AddDays(-6).Day.ToString() + " - " + objLogin_Information.ServerDate.AddDays(-6).Date.ToString("MMMM");
                grdInvoiceDetail.MasterTableView.Columns[1].HeaderText = objLogin_Information.ServerDate.AddDays(-5).Day.ToString() + " - " + objLogin_Information.ServerDate.AddDays(-5).Date.ToString("MMMM");
                grdInvoiceDetail.MasterTableView.Columns[2].HeaderText = objLogin_Information.ServerDate.AddDays(-4).Day.ToString() + " - " + objLogin_Information.ServerDate.AddDays(-4).Date.ToString("MMMM");
                grdInvoiceDetail.MasterTableView.Columns[3].HeaderText = objLogin_Information.ServerDate.AddDays(-3).Day.ToString() + " - " + objLogin_Information.ServerDate.AddDays(-3).Date.ToString("MMMM");
                grdInvoiceDetail.MasterTableView.Columns[4].HeaderText = objLogin_Information.ServerDate.AddDays(-2).Day.ToString() + " - " + objLogin_Information.ServerDate.AddDays(-2).Date.ToString("MMMM");
                grdInvoiceDetail.MasterTableView.Columns[5].HeaderText = objLogin_Information.ServerDate.AddDays(-1).Day.ToString() + " - " + objLogin_Information.ServerDate.AddDays(-1).Date.ToString("MMMM");
                grdInvoiceDetail.MasterTableView.Columns[6].HeaderText = objLogin_Information.ServerDate.AddDays(0).Day.ToString() + " - " + objLogin_Information.ServerDate.AddDays(0).Date.ToString("MMMM");
            }
            grdInvoiceDetail_New.DataSource = MyDataset;
            grdInvoiceDetail_New.DataBind();
            if (MyDataset.Tables[0].Rows.Count > 0)
            {
                grdInvoiceDetail_New.MasterTableView.Columns[0].HeaderText = objLogin_Information.ServerDate.AddDays(-13).Day.ToString() + " - " + objLogin_Information.ServerDate.AddDays(-13).Date.ToString("MMMM");
                grdInvoiceDetail_New.MasterTableView.Columns[1].HeaderText = objLogin_Information.ServerDate.AddDays(-12).Day.ToString() + " - " + objLogin_Information.ServerDate.AddDays(-12).Date.ToString("MMMM");
                grdInvoiceDetail_New.MasterTableView.Columns[2].HeaderText = objLogin_Information.ServerDate.AddDays(-11).Day.ToString() + " - " + objLogin_Information.ServerDate.AddDays(-11).Date.ToString("MMMM");
                grdInvoiceDetail_New.MasterTableView.Columns[3].HeaderText = objLogin_Information.ServerDate.AddDays(-10).Day.ToString() + " - " + objLogin_Information.ServerDate.AddDays(-10).Date.ToString("MMMM");
                grdInvoiceDetail_New.MasterTableView.Columns[4].HeaderText = objLogin_Information.ServerDate.AddDays(-9).Day.ToString() + " - " + objLogin_Information.ServerDate.AddDays(-9).Date.ToString("MMMM");
                grdInvoiceDetail_New.MasterTableView.Columns[5].HeaderText = objLogin_Information.ServerDate.AddDays(-8).Day.ToString() + " - " + objLogin_Information.ServerDate.AddDays(-8).Date.ToString("MMMM");
                grdInvoiceDetail_New.MasterTableView.Columns[6].HeaderText = objLogin_Information.ServerDate.AddDays(-7).Day.ToString() + " - " + objLogin_Information.ServerDate.AddDays(-7).Date.ToString("MMMM");
            }
            ViewState["DueDate_Edit_Row_USA"] = true;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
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
            //    grdInvoiceDetail.DataSource = (Session["PP_CasesAnalysis"] as DataSet).Tables[0];
            //}
        }

        protected void grdInvoiceDetail_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {

            grdInvoiceDetail.Rebind();
        }

        protected void grdInvoiceDetail_New_PreRender(object source, EventArgs e)
        {
            for (int i = 0; i < grdInvoiceDetail_New.Items.Count; i++)
            {
                grdInvoiceDetail_New.Items[i].Edit = true;
            }
            grdInvoiceDetail_New.Rebind();
        }
        protected void grdInvoiceDetail_New_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            //if (e.RebindReason == GridRebindReason.ExplicitRebind)
            //{
            //    grdInvoiceDetail.DataSource = (Session["PP_CasesAnalysis"] as DataSet).Tables[0];
            //}
        }

        protected void grdInvoiceDetail_New_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {

            grdInvoiceDetail_New.Rebind();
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
            int varSelectedOUCount = 0;
            string varSelectedOU = "";
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                DataSet MyDataset = new DataSet();
                GridEditableItem item = (GridEditableItem)e.Item;
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                int varCustomerID = Convert.ToInt32(hdFCustomerID.Value == "" ? "0" : hdFCustomerID.Value);
                RadGrid grdSatusCount_Today = (RadGrid)e.Item.FindControl("grdSatusCount_Today");
                Label lblgrdSatusCount_Today = (Label)e.Item.FindControl("lblgrdSatusCount_Today");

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

                if (grdSatusCount_Today != null)
                {

                    DateTime varDays;
                    varDays = Convert.ToDateTime(objLogin_Information.ServerDate.AddDays(0));

                    MyDataset = objWS_ProductionPlanning.PP_CasesAnalysis_India(varDays, 0, objLogin_Information.LoginOrganizationUnitID, varSelectedOU.Substring(1), objLogin_Information.LoginOrganizationUnitID == 0 ? cmbOU.Items.Count == varSelectedOUCount ? true : false : false, "", Convert.ToInt32(hdFCustomerID.Value == "" ? "0" : hdFCustomerID.Value), Convert.ToInt32(cmbDigitalOrImportant.SelectedValue == "" ? "0" : cmbDigitalOrImportant.SelectedValue));

                    ViewState["grd1"] = MyDataset;
                    lblgrdSatusCount_Today.Text = "Total : " + MyDataset.Tables[0].Rows[0]["Total"].ToString();
                    grdSatusCount_Today.DataSource = MyDataset;
                    grdSatusCount_Today.DataBind();
                }

                RadGrid grdSatusCount_Two = (RadGrid)e.Item.FindControl("grdSatusCount_Two");
                Label lblgrdSatusCount_Two = (Label)e.Item.FindControl("lblgrdSatusCount_Two");
                if (grdSatusCount_Two != null)
                {
                    DateTime varDays;
                    varDays = Convert.ToDateTime(objLogin_Information.ServerDate.AddDays(-1));

                    MyDataset = objWS_ProductionPlanning.PP_CasesAnalysis_India(varDays, 0, objLogin_Information.LoginOrganizationUnitID, varSelectedOU.Substring(1), objLogin_Information.LoginOrganizationUnitID == 0 ? cmbOU.Items.Count == varSelectedOUCount ? true : false : false, "", Convert.ToInt32(hdFCustomerID.Value == "" ? "0" : hdFCustomerID.Value), Convert.ToInt32(cmbDigitalOrImportant.SelectedValue == "" ? "0" : cmbDigitalOrImportant.SelectedValue));
                    ViewState["grd2"] = MyDataset;
                    lblgrdSatusCount_Two.Text = "Total : " + MyDataset.Tables[0].Rows[0]["Total"].ToString();
                    grdSatusCount_Two.DataSource = MyDataset;
                    grdSatusCount_Two.DataBind();
                }
                RadGrid grdSatusCount_Three = (RadGrid)e.Item.FindControl("grdSatusCount_Three");
                Label lblgrdSatusCount_Three = (Label)e.Item.FindControl("lblgrdSatusCount_Three");
                if (grdSatusCount_Three != null)
                {
                    DateTime varDays;
                    varDays = Convert.ToDateTime(objLogin_Information.ServerDate.AddDays(-2));
                    MyDataset = objWS_ProductionPlanning.PP_CasesAnalysis_India(varDays, 0, objLogin_Information.LoginOrganizationUnitID, varSelectedOU.Substring(1), objLogin_Information.LoginOrganizationUnitID == 0 ? cmbOU.Items.Count == varSelectedOUCount ? true : false : false, "", Convert.ToInt32(hdFCustomerID.Value == "" ? "0" : hdFCustomerID.Value), Convert.ToInt32(cmbDigitalOrImportant.SelectedValue == "" ? "0" : cmbDigitalOrImportant.SelectedValue));
                    ViewState["grd3"] = MyDataset;
                    lblgrdSatusCount_Three.Text = "Total : " + MyDataset.Tables[0].Rows[0]["Total"].ToString();
                    grdSatusCount_Three.DataSource = MyDataset;
                    grdSatusCount_Three.DataBind();
                }
                RadGrid grdSatusCount_Four = (RadGrid)e.Item.FindControl("grdSatusCount_Four");
                Label lblgrdSatusCount_Four = (Label)e.Item.FindControl("lblgrdSatusCount_Four");
                if (grdSatusCount_Four != null)
                {
                    DateTime varDays;
                    varDays = Convert.ToDateTime(objLogin_Information.ServerDate.AddDays(-3));

                    MyDataset = objWS_ProductionPlanning.PP_CasesAnalysis_India(varDays, 0, objLogin_Information.LoginOrganizationUnitID, varSelectedOU.Substring(1), objLogin_Information.LoginOrganizationUnitID == 0 ? cmbOU.Items.Count == varSelectedOUCount ? true : false : false, "", Convert.ToInt32(hdFCustomerID.Value == "" ? "0" : hdFCustomerID.Value), Convert.ToInt32(cmbDigitalOrImportant.SelectedValue == "" ? "0" : cmbDigitalOrImportant.SelectedValue));
                    ViewState["grd4"] = MyDataset;
                    lblgrdSatusCount_Four.Text = "Total : " + MyDataset.Tables[0].Rows[0]["Total"].ToString();
                    grdSatusCount_Four.DataSource = MyDataset;
                    grdSatusCount_Four.DataBind();
                }
                RadGrid grdSatusCount_Five = (RadGrid)e.Item.FindControl("grdSatusCount_Five");
                Label lblgrdSatusCount_Five = (Label)e.Item.FindControl("lblgrdSatusCount_Five");
                if (grdSatusCount_Five != null)
                {
                    DateTime varDays;
                    varDays = Convert.ToDateTime(objLogin_Information.ServerDate.AddDays(-4));

                    MyDataset = objWS_ProductionPlanning.PP_CasesAnalysis_India(varDays, 0, objLogin_Information.LoginOrganizationUnitID, varSelectedOU.Substring(1), objLogin_Information.LoginOrganizationUnitID == 0 ? cmbOU.Items.Count == varSelectedOUCount ? true : false : false, "", Convert.ToInt32(hdFCustomerID.Value == "" ? "0" : hdFCustomerID.Value), Convert.ToInt32(cmbDigitalOrImportant.SelectedValue == "" ? "0" : cmbDigitalOrImportant.SelectedValue));
                    ViewState["grd5"] = MyDataset;
                    lblgrdSatusCount_Five.Text = "Total : " + MyDataset.Tables[0].Rows[0]["Total"].ToString();
                    grdSatusCount_Five.DataSource = MyDataset;
                    grdSatusCount_Five.DataBind();
                }
                RadGrid grdSatusCount_Six = (RadGrid)e.Item.FindControl("grdSatusCount_Six");
                Label lblgrdSatusCount_Six = (Label)e.Item.FindControl("lblgrdSatusCount_Six");
                if (grdSatusCount_Six != null)
                {
                    DateTime varDays;
                    varDays = Convert.ToDateTime(objLogin_Information.ServerDate.AddDays(-5));

                    MyDataset = objWS_ProductionPlanning.PP_CasesAnalysis_India(varDays, 0, objLogin_Information.LoginOrganizationUnitID, varSelectedOU.Substring(1), objLogin_Information.LoginOrganizationUnitID == 0 ? cmbOU.Items.Count == varSelectedOUCount ? true : false : false, "", Convert.ToInt32(hdFCustomerID.Value == "" ? "0" : hdFCustomerID.Value), Convert.ToInt32(cmbDigitalOrImportant.SelectedValue == "" ? "0" : cmbDigitalOrImportant.SelectedValue));
                    ViewState["grd5"] = MyDataset;
                    lblgrdSatusCount_Six.Text = "Total : " + MyDataset.Tables[0].Rows[0]["Total"].ToString();
                    grdSatusCount_Six.DataSource = MyDataset;
                    grdSatusCount_Six.DataBind();
                }
                RadGrid grdSatusCount_Seven = (RadGrid)e.Item.FindControl("grdSatusCount_Seven");
                Label lblgrdSatusCount_Seven = (Label)e.Item.FindControl("lblgrdSatusCount_Seven");
                if (grdSatusCount_Seven != null)
                {
                    DateTime varDays;
                    varDays = Convert.ToDateTime(objLogin_Information.ServerDate.AddDays(-6));

                    MyDataset = objWS_ProductionPlanning.PP_CasesAnalysis_India(varDays, 0, objLogin_Information.LoginOrganizationUnitID, varSelectedOU.Substring(1), objLogin_Information.LoginOrganizationUnitID == 0 ? cmbOU.Items.Count == varSelectedOUCount ? true : false : false, "", Convert.ToInt32(hdFCustomerID.Value == "" ? "0" : hdFCustomerID.Value), Convert.ToInt32(cmbDigitalOrImportant.SelectedValue == "" ? "0" : cmbDigitalOrImportant.SelectedValue));
                    ViewState["grd5"] = MyDataset;
                    lblgrdSatusCount_Seven.Text = "Total : " + MyDataset.Tables[0].Rows[0]["Total"].ToString();
                    grdSatusCount_Seven.DataSource = MyDataset;
                    grdSatusCount_Seven.DataBind();
                }
                //grdInvoiceDetail.Rebind();
            }
            ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
        }

        protected void grdInvoiceDetail_New_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdInvoiceDetail_New, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            int varSelectedOUCount = 0;
            string varSelectedOU = "";
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                DataSet MyDataset = new DataSet();
                GridEditableItem item = (GridEditableItem)e.Item;
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                int varCustomerID = Convert.ToInt32(hdFCustomerID.Value == "" ? "0" : hdFCustomerID.Value);
                RadGrid grdSatusCount_Eight = (RadGrid)e.Item.FindControl("grdSatusCount_Eight");
                Label lblgrdSatusCount_Eight = (Label)e.Item.FindControl("lblgrdSatusCount_Eight");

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

                GridDataItem dataItem = (GridDataItem)e.Item;

                RadGrid grid = (RadGrid)sender;

                if (grdSatusCount_Eight != null)
                {
                    DateTime varDays;
                    varDays = Convert.ToDateTime(objLogin_Information.ServerDate.AddDays(-13));
                    MyDataset = objWS_ProductionPlanning.PP_CasesAnalysis_India(varDays, 0, objLogin_Information.LoginOrganizationUnitID, varSelectedOU.Substring(1), objLogin_Information.LoginOrganizationUnitID == 0 ? cmbOU.Items.Count == varSelectedOUCount ? true : false : false, "", Convert.ToInt32(hdFCustomerID.Value == "" ? "0" : hdFCustomerID.Value), Convert.ToInt32(cmbDigitalOrImportant.SelectedValue == "" ? "0" : cmbDigitalOrImportant.SelectedValue));
                    ViewState["grd8"] = MyDataset;
                    lblgrdSatusCount_Eight.Text = "Total : " + MyDataset.Tables[0].Rows[0]["Total"].ToString();
                    grdSatusCount_Eight.DataSource = MyDataset;
                    grdSatusCount_Eight.DataBind();
                }

                RadGrid grdSatusCount_Nine = (RadGrid)e.Item.FindControl("grdSatusCount_Nine");
                Label lblgrdSatusCount_Nine = (Label)e.Item.FindControl("lblgrdSatusCount_Nine");
                if (grdSatusCount_Nine != null)
                {
                    DateTime varDays;
                    varDays = Convert.ToDateTime(objLogin_Information.ServerDate.AddDays(-12));

                    MyDataset = objWS_ProductionPlanning.PP_CasesAnalysis_India(varDays, 0, objLogin_Information.LoginOrganizationUnitID, varSelectedOU.Substring(1), objLogin_Information.LoginOrganizationUnitID == 0 ? cmbOU.Items.Count == varSelectedOUCount ? true : false : false, "", Convert.ToInt32(hdFCustomerID.Value == "" ? "0" : hdFCustomerID.Value), Convert.ToInt32(cmbDigitalOrImportant.SelectedValue == "" ? "0" : cmbDigitalOrImportant.SelectedValue));
                    ViewState["grd9"] = MyDataset;
                    lblgrdSatusCount_Nine.Text = "Total : " + MyDataset.Tables[0].Rows[0]["Total"].ToString();
                    grdSatusCount_Nine.DataSource = MyDataset;
                    grdSatusCount_Nine.DataBind();
                }
                RadGrid grdSatusCount_Ten = (RadGrid)e.Item.FindControl("grdSatusCount_Ten");
                Label lblgrdSatusCount_Ten = (Label)e.Item.FindControl("lblgrdSatusCount_Ten");
                if (grdSatusCount_Ten != null)
                {
                    DateTime varDays;
                    varDays = Convert.ToDateTime(objLogin_Information.ServerDate.AddDays(-11));

                    MyDataset = objWS_ProductionPlanning.PP_CasesAnalysis_India(varDays, 0, objLogin_Information.LoginOrganizationUnitID, varSelectedOU.Substring(1), objLogin_Information.LoginOrganizationUnitID == 0 ? cmbOU.Items.Count == varSelectedOUCount ? true : false : false, "", Convert.ToInt32(hdFCustomerID.Value == "" ? "0" : hdFCustomerID.Value), Convert.ToInt32(cmbDigitalOrImportant.SelectedValue == "" ? "0" : cmbDigitalOrImportant.SelectedValue));
                    ViewState["grd10"] = MyDataset;
                    lblgrdSatusCount_Ten.Text = "Total : " + MyDataset.Tables[0].Rows[0]["Total"].ToString();
                    grdSatusCount_Ten.DataSource = MyDataset;
                    grdSatusCount_Ten.DataBind();
                }
                RadGrid grdSatusCount_Eleven = (RadGrid)e.Item.FindControl("grdSatusCount_Eleven");
                Label lblgrdSatusCount_Eleven = (Label)e.Item.FindControl("lblgrdSatusCount_Eleven");
                if (grdSatusCount_Eleven != null)
                {
                    DateTime varDays;
                    varDays = Convert.ToDateTime(objLogin_Information.ServerDate.AddDays(-10));

                    MyDataset = objWS_ProductionPlanning.PP_CasesAnalysis_India(varDays, 0, objLogin_Information.LoginOrganizationUnitID, varSelectedOU.Substring(1), objLogin_Information.LoginOrganizationUnitID == 0 ? cmbOU.Items.Count == varSelectedOUCount ? true : false : false, "", Convert.ToInt32(hdFCustomerID.Value == "" ? "0" : hdFCustomerID.Value), Convert.ToInt32(cmbDigitalOrImportant.SelectedValue == "" ? "0" : cmbDigitalOrImportant.SelectedValue));
                    ViewState["grd11"] = MyDataset;
                    lblgrdSatusCount_Eleven.Text = "Total : " + MyDataset.Tables[0].Rows[0]["Total"].ToString();
                    grdSatusCount_Eleven.DataSource = MyDataset;
                    grdSatusCount_Eleven.DataBind();
                }
                RadGrid grdSatusCount_Twelve = (RadGrid)e.Item.FindControl("grdSatusCount_Twelve");
                Label lblgrdSatusCount_Twelve = (Label)e.Item.FindControl("lblgrdSatusCount_Twelve");
                if (grdSatusCount_Twelve != null)
                {
                    DateTime varDays;
                    varDays = Convert.ToDateTime(objLogin_Information.ServerDate.AddDays(-9));

                    MyDataset = objWS_ProductionPlanning.PP_CasesAnalysis_India(varDays, 0, objLogin_Information.LoginOrganizationUnitID, varSelectedOU.Substring(1), objLogin_Information.LoginOrganizationUnitID == 0 ? cmbOU.Items.Count == varSelectedOUCount ? true : false : false, "", Convert.ToInt32(hdFCustomerID.Value == "" ? "0" : hdFCustomerID.Value), Convert.ToInt32(cmbDigitalOrImportant.SelectedValue == "" ? "0" : cmbDigitalOrImportant.SelectedValue));
                    ViewState["grd12"] = MyDataset;
                    lblgrdSatusCount_Twelve.Text = "Total : " + MyDataset.Tables[0].Rows[0]["Total"].ToString();
                    grdSatusCount_Twelve.DataSource = MyDataset;
                    grdSatusCount_Twelve.DataBind();
                }
                RadGrid grdSatusCount_Thirteen = (RadGrid)e.Item.FindControl("grdSatusCount_Thirteen");
                Label lblgrdSatusCount_Thirteen = (Label)e.Item.FindControl("lblgrdSatusCount_Thirteen");
                if (grdSatusCount_Thirteen != null)
                {
                    DateTime varDays;
                    varDays = Convert.ToDateTime(objLogin_Information.ServerDate.AddDays(-8));

                    MyDataset = objWS_ProductionPlanning.PP_CasesAnalysis_India(varDays, 0, objLogin_Information.LoginOrganizationUnitID, varSelectedOU.Substring(1), objLogin_Information.LoginOrganizationUnitID == 0 ? cmbOU.Items.Count == varSelectedOUCount ? true : false : false, "", Convert.ToInt32(hdFCustomerID.Value == "" ? "0" : hdFCustomerID.Value), Convert.ToInt32(cmbDigitalOrImportant.SelectedValue == "" ? "0" : cmbDigitalOrImportant.SelectedValue));
                    ViewState["grd13"] = MyDataset;
                    lblgrdSatusCount_Thirteen.Text = "Total : " + MyDataset.Tables[0].Rows[0]["Total"].ToString();
                    grdSatusCount_Thirteen.DataSource = MyDataset;
                    grdSatusCount_Thirteen.DataBind();
                }
                RadGrid grdSatusCount_Fourteen = (RadGrid)e.Item.FindControl("grdSatusCount_Fourteen");
                Label lblgrdSatusCount_Fourteen = (Label)e.Item.FindControl("lblgrdSatusCount_Fourteen");
                if (grdSatusCount_Fourteen != null)
                {
                    DateTime varDays;
                    varDays = Convert.ToDateTime(objLogin_Information.ServerDate.AddDays(-7));

                    MyDataset = objWS_ProductionPlanning.PP_CasesAnalysis_India(varDays, 0, objLogin_Information.LoginOrganizationUnitID, varSelectedOU.Substring(1), objLogin_Information.LoginOrganizationUnitID == 0 ? cmbOU.Items.Count == varSelectedOUCount ? true : false : false, "", Convert.ToInt32(hdFCustomerID.Value == "" ? "0" : hdFCustomerID.Value), Convert.ToInt32(cmbDigitalOrImportant.SelectedValue == "" ? "0" : cmbDigitalOrImportant.SelectedValue));
                    ViewState["grd14"] = MyDataset;
                    lblgrdSatusCount_Fourteen.Text = "Total : " + MyDataset.Tables[0].Rows[0]["Total"].ToString();
                    grdSatusCount_Fourteen.DataSource = MyDataset;
                    grdSatusCount_Fourteen.DataBind();
                }
            }
            ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
        }

        protected void grdSatusCount_Today_SortCommand(object source, Telerik.Web.UI.GridSortCommandEventArgs e)
        {
            DataSet SortedDataSet = BL_Common.Helper.TableSortView((ViewState["grd1"] as DataSet), e.SortExpression, e.NewSortOrder);
            e.Item.OwnerTableView.DataSource = SortedDataSet;
            e.Item.OwnerTableView.Rebind();

        }

        protected void grdSatusCount_Two_SortCommand(object source, Telerik.Web.UI.GridSortCommandEventArgs e)
        {
            DataSet SortedDataSet = BL_Common.Helper.TableSortView((ViewState["grd2"] as DataSet), e.SortExpression, e.NewSortOrder);
            e.Item.OwnerTableView.DataSource = SortedDataSet;
            e.Item.OwnerTableView.Rebind();

        }

        protected void grdSatusCount_Three_SortCommand(object source, Telerik.Web.UI.GridSortCommandEventArgs e)
        {

            DataSet SortedDataSet = BL_Common.Helper.TableSortView((ViewState["grd3"] as DataSet), e.SortExpression, e.NewSortOrder);
            e.Item.OwnerTableView.DataSource = SortedDataSet;
            e.Item.OwnerTableView.Rebind();

        }

        protected void grdSatusCount_Four_SortCommand(object source, Telerik.Web.UI.GridSortCommandEventArgs e)
        {

            DataSet SortedDataSet = BL_Common.Helper.TableSortView((ViewState["grd4"] as DataSet), e.SortExpression, e.NewSortOrder);
            e.Item.OwnerTableView.DataSource = SortedDataSet;
            e.Item.OwnerTableView.Rebind();

        }

        protected void grdSatusCount_Five_SortCommand(object source, Telerik.Web.UI.GridSortCommandEventArgs e)
        {
            DataSet SortedDataSet = BL_Common.Helper.TableSortView((ViewState["grd5"] as DataSet), e.SortExpression, e.NewSortOrder);
            e.Item.OwnerTableView.DataSource = SortedDataSet;
            e.Item.OwnerTableView.Rebind();

        }

        protected void grdSatusCount_Today_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            RadGrid grdSatusCount_Today = (RadGrid)grdInvoiceDetail.Items[0].FindControl("grdSatusCount_Today");
            if (grdSatusCount_Today != null)
            {
                grdSatusCount_Today.Rebind();
            }
        }
        protected void grdSatusCount_Today_ItemDataBound(object sender, GridItemEventArgs e)
        {
            //// BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdSatusCount_Today, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);

            // BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            // objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            // CreateHeaderControls(e);
            // if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            // {
            //     GridEditableItem item = (GridEditableItem)e.Item;

            // }
        }
        protected void grdSatusCount_Today_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["DueDate_Edit_Row_USA"]) == true)
            {
                RadGrid grdSatusCount_Today = (RadGrid)grdInvoiceDetail.Items[0].FindControl("grdSatusCount_Today");
                for (int i = 0; i < grdSatusCount_Today.Items.Count; i++)
                {
                    if (i < grdSatusCount_Today.Items.Count)
                    {
                        grdSatusCount_Today.Items[i].Edit = true;
                    }
                }
                grdSatusCount_Today.Rebind();
                ViewState["DueDate_Edit_Row_USA"] = true;
            }
        }

        protected void grdSatusCount_Two_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            RadGrid grdSatusCount_Two = (RadGrid)grdInvoiceDetail.Items[0].FindControl("grdSatusCount_Two");
            if (grdSatusCount_Two != null)
            {
                grdSatusCount_Two.Rebind();
            }
        }
        protected void grdSatusCount_Two_ItemDataBound(object sender, GridItemEventArgs e)
        {
            //// BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdSatusCount_Two, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);

            // BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            // objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            // CreateHeaderControls(e);
            // if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            // {
            //     GridEditableItem item = (GridEditableItem)e.Item;

            // }
        }
        protected void grdSatusCount_Two_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["DueDate_Edit_Row_USA"]) == true)
            {
                RadGrid grdSatusCount_Two = (RadGrid)grdInvoiceDetail.Items[0].FindControl("grdSatusCount_Two");
                for (int i = 0; i < grdSatusCount_Two.Items.Count; i++)
                {
                    if (i < grdSatusCount_Two.Items.Count)
                    {
                        grdSatusCount_Two.Items[i].Edit = true;
                    }
                }
                grdSatusCount_Two.Rebind();
                ViewState["DueDate_Edit_Row_USA"] = true;
            }
        }

        protected void grdSatusCount_Three_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            RadGrid grdSatusCount_Three = (RadGrid)grdInvoiceDetail.Items[0].FindControl("grdSatusCount_Three");
            if (grdSatusCount_Three != null)
            {
                grdSatusCount_Three.Rebind();
            }
        }
        protected void grdSatusCount_Three_ItemDataBound(object sender, GridItemEventArgs e)
        {
            //// BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdSatusCount_Three, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);

            // BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            // objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            // CreateHeaderControls(e);
            // if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            // {
            //     GridEditableItem item = (GridEditableItem)e.Item;

            // }
        }
        protected void grdSatusCount_Three_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["DueDate_Edit_Row_USA"]) == true)
            {
                RadGrid grdSatusCount_Three = (RadGrid)grdInvoiceDetail.Items[0].FindControl("grdSatusCount_Three");
                for (int i = 0; i < grdSatusCount_Three.Items.Count; i++)
                {
                    if (i < grdSatusCount_Three.Items.Count)
                    {
                        grdSatusCount_Three.Items[i].Edit = true;
                    }
                }
                grdSatusCount_Three.Rebind();
                ViewState["DueDate_Edit_Row_USA"] = true;
            }
        }

        protected void grdSatusCount_Four_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            RadGrid grdSatusCount_Four = (RadGrid)grdInvoiceDetail.Items[0].FindControl("grdSatusCount_Four");
            if (grdSatusCount_Four != null)
            {
                grdSatusCount_Four.Rebind();
            }
        }
        protected void grdSatusCount_Four_ItemDataBound(object sender, GridItemEventArgs e)
        {
            //// BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdSatusCount_Four, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);

            // BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            // objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            // CreateHeaderControls(e);
            // if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            // {
            //     GridEditableItem item = (GridEditableItem)e.Item;

            // }
        }
        protected void grdSatusCount_Four_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["DueDate_Edit_Row_USA"]) == true)
            {
                RadGrid grdSatusCount_Four = (RadGrid)grdInvoiceDetail.Items[0].FindControl("grdSatusCount_Four");
                for (int i = 0; i < grdSatusCount_Four.Items.Count; i++)
                {
                    if (i < grdSatusCount_Four.Items.Count)
                    {
                        grdSatusCount_Four.Items[i].Edit = true;
                    }
                }
                grdSatusCount_Four.Rebind();
                ViewState["DueDate_Edit_Row_USA"] = true;
            }
        }

        protected void grdSatusCount_Five_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            RadGrid grdSatusCount_Five = (RadGrid)grdInvoiceDetail.Items[0].FindControl("grdSatusCount_Five");
            if (grdSatusCount_Five != null)
            {
                grdSatusCount_Five.Rebind();
            }
        }
        protected void grdSatusCount_Five_ItemDataBound(object sender, GridItemEventArgs e)
        {
            //// BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdSatusCount_Five, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);

            // BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            // objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            // CreateHeaderControls(e);
            // if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            // {
            //     GridEditableItem item = (GridEditableItem)e.Item;

            // }
        }
        protected void grdSatusCount_Five_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["DueDate_Edit_Row_USA"]) == true)
            {
                RadGrid grdSatusCount_Five = (RadGrid)grdInvoiceDetail.Items[0].FindControl("grdSatusCount_Five");
                for (int i = 0; i < grdSatusCount_Five.Items.Count; i++)
                {
                    if (i < grdSatusCount_Five.Items.Count)
                    {
                        grdSatusCount_Five.Items[i].Edit = true;
                    }
                }
                grdSatusCount_Five.Rebind();
                ViewState["DueDate_Edit_Row_USA"] = true;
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
        protected void lnkbtnCount_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            int varSelectedOUCount = 0;
            string varSelectedOU = "";
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataSet MyDataset = new DataSet();
            for (int i = 0; i < cmbOU.Items.Count; i++)
            {
                if ((cmbOU.Items[i].FindControl("chkOU") as CheckBox).Checked == true)
                {
                    varSelectedOU = varSelectedOU + "," + (cmbOU.Items[i].FindControl("lblCode") as Label).Text;
                    varSelectedOUCount++;
                }
            }
            if ((sender as LinkButton).Text != "0")
            {
                string varStatus = "";
                varStatus = (item["Status"].Controls[0] as TextBox).Text.ToString();

                if (varSelectedOU == "")
                {
                    ajxmngr.Alert("Please Select OU");
                    return;
                }
                DateTime varDays = objLogin_Information.NullDate;
                if ((sender as LinkButton).Parent.ClientID.Contains("grdSatusCount_Today"))
                {
                    varDays = Convert.ToDateTime(objLogin_Information.ServerDate.AddDays(0));
                    Label1.Text = "Cases Analysis on : " + objLogin_Information.ServerDate.AddDays(0).Day.ToString() + " - " + objLogin_Information.ServerDate.AddDays(0).Date.ToString("MMMM");
                }
                else if ((sender as LinkButton).Parent.ClientID.Contains("grdSatusCount_Two"))
                {
                    varDays = Convert.ToDateTime(objLogin_Information.ServerDate.AddDays(-1));
                    Label1.Text = "Cases Analysis on : " + objLogin_Information.ServerDate.AddDays(-1).Day.ToString() + " - " + objLogin_Information.ServerDate.AddDays(-1).Date.ToString("MMMM");
                }
                else if ((sender as LinkButton).Parent.ClientID.Contains("grdSatusCount_Three"))
                {
                    varDays = Convert.ToDateTime(objLogin_Information.ServerDate.AddDays(-2));
                    Label1.Text = "Cases Analysis on : " + objLogin_Information.ServerDate.AddDays(-2).Day.ToString() + " - " + objLogin_Information.ServerDate.AddDays(-2).Date.ToString("MMMM");
                }
                else if ((sender as LinkButton).Parent.ClientID.Contains("grdSatusCount_Four"))
                {
                    varDays = Convert.ToDateTime(objLogin_Information.ServerDate.AddDays(-3));
                    Label1.Text = "Cases Analysis on : " + objLogin_Information.ServerDate.AddDays(-3).Day.ToString() + " - " + objLogin_Information.ServerDate.AddDays(-3).Date.ToString("MMMM");
                }
                else if ((sender as LinkButton).Parent.ClientID.Contains("grdSatusCount_Five"))
                {
                    varDays = Convert.ToDateTime(objLogin_Information.ServerDate.AddDays(-4));
                    Label1.Text = "Cases Analysis on : " + objLogin_Information.ServerDate.AddDays(-4).Day.ToString() + " - " + objLogin_Information.ServerDate.AddDays(-4).Date.ToString("MMMM");
                }
                else if ((sender as LinkButton).Parent.ClientID.Contains("grdSatusCount_Six"))
                {
                    varDays = Convert.ToDateTime(objLogin_Information.ServerDate.AddDays(-5));
                    Label1.Text = "Cases Analysis on : " + objLogin_Information.ServerDate.AddDays(-5).Day.ToString() + " - " + objLogin_Information.ServerDate.AddDays(-5).Date.ToString("MMMM");
                }
                else if ((sender as LinkButton).Parent.ClientID.Contains("grdSatusCount_Seven"))
                {
                    varDays = Convert.ToDateTime(objLogin_Information.ServerDate.AddDays(-6));
                    Label1.Text = "Cases Analysis on : " + objLogin_Information.ServerDate.AddDays(-6).Day.ToString() + " - " + objLogin_Information.ServerDate.AddDays(-6).Date.ToString("MMMM");
                }
                if ((sender as LinkButton).Parent.ClientID.Contains("grdSatusCount_Eight"))
                {
                    varDays = Convert.ToDateTime(objLogin_Information.ServerDate.AddDays(-13));
                    Label1.Text = "Cases Analysis on : " + objLogin_Information.ServerDate.AddDays(-13).Day.ToString() + " - " + objLogin_Information.ServerDate.AddDays(-13).Date.ToString("MMMM");
                }
                else if ((sender as LinkButton).Parent.ClientID.Contains("grdSatusCount_Nine"))
                {
                    varDays = Convert.ToDateTime(objLogin_Information.ServerDate.AddDays(-12));
                    Label1.Text = "Cases Analysis on : " + objLogin_Information.ServerDate.AddDays(-12).Day.ToString() + " - " + objLogin_Information.ServerDate.AddDays(-12).Date.ToString("MMMM");
                }
                else if ((sender as LinkButton).Parent.ClientID.Contains("grdSatusCount_Ten"))
                {
                    varDays = Convert.ToDateTime(objLogin_Information.ServerDate.AddDays(-11));
                    Label1.Text = "Cases Analysis on : " + objLogin_Information.ServerDate.AddDays(-11).Day.ToString() + " - " + objLogin_Information.ServerDate.AddDays(-11).Date.ToString("MMMM");
                }
                else if ((sender as LinkButton).Parent.ClientID.Contains("grdSatusCount_Eleven"))
                {
                    varDays = Convert.ToDateTime(objLogin_Information.ServerDate.AddDays(-10));
                    Label1.Text = "Cases Analysis on : " + objLogin_Information.ServerDate.AddDays(-10).Day.ToString() + " - " + objLogin_Information.ServerDate.AddDays(-10).Date.ToString("MMMM");
                }
                else if ((sender as LinkButton).Parent.ClientID.Contains("grdSatusCount_Twelve"))
                {
                    varDays = Convert.ToDateTime(objLogin_Information.ServerDate.AddDays(-9));
                    Label1.Text = "Cases Analysis on : " + objLogin_Information.ServerDate.AddDays(-9).Day.ToString() + " - " + objLogin_Information.ServerDate.AddDays(-9).Date.ToString("MMMM");
                }
                else if ((sender as LinkButton).Parent.ClientID.Contains("grdSatusCount_Thirteen"))
                {
                    varDays = Convert.ToDateTime(objLogin_Information.ServerDate.AddDays(-8));
                    Label1.Text = "Cases Analysis on : " + objLogin_Information.ServerDate.AddDays(-8).Day.ToString() + " - " + objLogin_Information.ServerDate.AddDays(-8).Date.ToString("MMMM");
                }
                else if ((sender as LinkButton).Parent.ClientID.Contains("grdSatusCount_Fourteen"))
                {
                    varDays = Convert.ToDateTime(objLogin_Information.ServerDate.AddDays(-7));
                    Label1.Text = "Cases Analysis on : " + objLogin_Information.ServerDate.AddDays(-7).Day.ToString() + " - " + objLogin_Information.ServerDate.AddDays(-7).Date.ToString("MMMM");
                }

                MyDataset = objWS_ProductionPlanning.PP_CasesAnalysis_India(varDays, 1, objLogin_Information.LoginOrganizationUnitID, varSelectedOU.Substring(1), objLogin_Information.LoginOrganizationUnitID == 0 ? cmbOU.Items.Count == varSelectedOUCount ? true : false : false, varStatus, Convert.ToInt32(hdFCustomerID.Value == "" ? "0" : hdFCustomerID.Value), Convert.ToInt32(cmbDigitalOrImportant.SelectedValue == "" ? "0" : cmbDigitalOrImportant.SelectedValue));
                grdCasesIformation.DataSource = MyDataset;
                grdCasesIformation.DataBind();
                tltpDataOffice.Show();
            }
            else
            {
                ajxmngr.Alert("Nothing to display");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdInvoiceDetail);
                return;
            }
        }

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            ReportDocument myReportDocument = new ReportDocument();
            int varSelectedOUCount = 0;
            string varSelectedOU = "";
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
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
            MyDataset = objWS_ProductionPlanning.PP_Duedate_Dashboard((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, objLogin_Information.NatureOfBusinessID, varCustomerID, 0, Convert.ToByte(cmbOption.SelectedValue), 0,
                objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginReferenceID, objLogin_Information.LoginOrganizationUnitID, varSelectedOU.Substring(1), objLogin_Information.LoginOrganizationUnitID == 0 ? cmbOU.Items.Count == varSelectedOUCount ? true : false : false, true, 
                Convert.ToInt32(cmbDigitalOrImportant.SelectedValue == "" ? "0" : cmbDigitalOrImportant.SelectedValue),0,0);
            if (MyDataset.Tables[0].Rows.Count > 0)
            {
                ExportToExcel(MyDataset);
                //myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_PP_CasesAnalysis.rpt"));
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
        }
        protected void grdSatusCount_Six_ItemDataBound(object sender, GridItemEventArgs e)
        {
            //// BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdSatusCount_Five, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);

            // BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            // objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            // CreateHeaderControls(e);
            // if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            // {
            //     GridEditableItem item = (GridEditableItem)e.Item;

            // }
        }
        protected void grdSatusCount_Six_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["DueDate_Edit_Row_USA"]) == true)
            {
                RadGrid grdSatusCount_Six = (RadGrid)grdInvoiceDetail.Items[0].FindControl("grdSatusCount_Six");
                for (int i = 0; i < grdSatusCount_Six.Items.Count; i++)
                {
                    if (i < grdSatusCount_Six.Items.Count)
                    {
                        grdSatusCount_Six.Items[i].Edit = true;
                    }
                }
                grdSatusCount_Six.Rebind();
                ViewState["DueDate_Edit_Row_USA"] = true;
            }
        }
        protected void grdSatusCount_Seven_ItemDataBound(object sender, GridItemEventArgs e)
        {
            //// BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdSatusCount_Five, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);

            // BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            // objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            // CreateHeaderControls(e);
            // if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            // {
            //     GridEditableItem item = (GridEditableItem)e.Item;

            // }
        }
        protected void grdSatusCount_Seven_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["DueDate_Edit_Row_USA"]) == true)
            {
                RadGrid grdSatusCount_Seven = (RadGrid)grdInvoiceDetail.Items[0].FindControl("grdSatusCount_Seven");
                for (int i = 0; i < grdSatusCount_Seven.Items.Count; i++)
                {
                    if (i < grdSatusCount_Seven.Items.Count)
                    {
                        grdSatusCount_Seven.Items[i].Edit = true;
                    }
                }
                grdSatusCount_Seven.Rebind();
                ViewState["DueDate_Edit_Row_USA"] = true;
            }
        }
        protected void grdSatusCount_Six_SortCommand(object source, Telerik.Web.UI.GridSortCommandEventArgs e)
        {
            DataSet SortedDataSet = BL_Common.Helper.TableSortView((ViewState["grd6"] as DataSet), e.SortExpression, e.NewSortOrder);
            e.Item.OwnerTableView.DataSource = SortedDataSet;
            e.Item.OwnerTableView.Rebind();

        }
        protected void grdSatusCount_Seven_SortCommand(object source, Telerik.Web.UI.GridSortCommandEventArgs e)
        {
            DataSet SortedDataSet = BL_Common.Helper.TableSortView((ViewState["grd7"] as DataSet), e.SortExpression, e.NewSortOrder);
            e.Item.OwnerTableView.DataSource = SortedDataSet;
            e.Item.OwnerTableView.Rebind();

        }
        protected void grdSatusCount_Six_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            RadGrid grdSatusCount_Six = (RadGrid)grdInvoiceDetail.Items[0].FindControl("grdSatusCount_Five");
            if (grdSatusCount_Six != null)
            {
                grdSatusCount_Six.Rebind();
            }
        }
        protected void grdSatusCount_Seven_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            RadGrid grdSatusCount_Seven = (RadGrid)grdInvoiceDetail.Items[0].FindControl("grdSatusCount_Five");
            if (grdSatusCount_Seven != null)
            {
                grdSatusCount_Seven.Rebind();
            }
        }

        protected void grdSatusCount_Eight_SortCommand(object source, Telerik.Web.UI.GridSortCommandEventArgs e)
        {
            DataSet SortedDataSet = BL_Common.Helper.TableSortView((ViewState["grd8"] as DataSet), e.SortExpression, e.NewSortOrder);
            e.Item.OwnerTableView.DataSource = SortedDataSet;
            e.Item.OwnerTableView.Rebind();

        }
        protected void grdSatusCount_Eight_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            RadGrid grdSatusCount_Eight = (RadGrid)grdInvoiceDetail_New.Items[0].FindControl("grdSatusCount_Eight");
            if (grdSatusCount_Eight != null)
            {
                grdSatusCount_Eight.Rebind();
            }
        }
        protected void grdSatusCount_Eight_ItemDataBound(object sender, GridItemEventArgs e)
        {
            //// BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdSatusCount_Two, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);

            // BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            // objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            // CreateHeaderControls(e);
            // if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            // {
            //     GridEditableItem item = (GridEditableItem)e.Item;

            // }
        }
        protected void grdSatusCount_Eight_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["DueDate_Edit_Row_USA"]) == true)
            {
                RadGrid grdSatusCount_Eight = (RadGrid)grdInvoiceDetail_New.Items[0].FindControl("grdSatusCount_Eight");
                for (int i = 0; i < grdSatusCount_Eight.Items.Count; i++)
                {
                    if (i < grdSatusCount_Eight.Items.Count)
                    {
                        grdSatusCount_Eight.Items[i].Edit = true;
                    }
                }
                grdSatusCount_Eight.Rebind();
                ViewState["DueDate_Edit_Row_USA"] = true;
            }
        }

        protected void grdSatusCount_Nine_SortCommand(object source, Telerik.Web.UI.GridSortCommandEventArgs e)
        {
            DataSet SortedDataSet = BL_Common.Helper.TableSortView((ViewState["grd9"] as DataSet), e.SortExpression, e.NewSortOrder);
            e.Item.OwnerTableView.DataSource = SortedDataSet;
            e.Item.OwnerTableView.Rebind();

        }
        protected void grdSatusCount_Nine_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            RadGrid grdSatusCount_Nine = (RadGrid)grdInvoiceDetail_New.Items[0].FindControl("grdSatusCount_Nine");
            if (grdSatusCount_Nine != null)
            {
                grdSatusCount_Nine.Rebind();
            }
        }
        protected void grdSatusCount_Nine_ItemDataBound(object sender, GridItemEventArgs e)
        {
            //// BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdSatusCount_Two, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);

            // BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            // objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            // CreateHeaderControls(e);
            // if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            // {
            //     GridEditableItem item = (GridEditableItem)e.Item;

            // }
        }
        protected void grdSatusCount_Nine_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["DueDate_Edit_Row_USA"]) == true)
            {
                RadGrid grdSatusCount_Nine = (RadGrid)grdInvoiceDetail_New.Items[0].FindControl("grdSatusCount_Nine");
                for (int i = 0; i < grdSatusCount_Nine.Items.Count; i++)
                {
                    if (i < grdSatusCount_Nine.Items.Count)
                    {
                        grdSatusCount_Nine.Items[i].Edit = true;
                    }
                }
                grdSatusCount_Nine.Rebind();
                ViewState["DueDate_Edit_Row_USA"] = true;
            }
        }

        protected void grdSatusCount_Ten_SortCommand(object source, Telerik.Web.UI.GridSortCommandEventArgs e)
        {
            DataSet SortedDataSet = BL_Common.Helper.TableSortView((ViewState["grd10"] as DataSet), e.SortExpression, e.NewSortOrder);
            e.Item.OwnerTableView.DataSource = SortedDataSet;
            e.Item.OwnerTableView.Rebind();

        }
        protected void grdSatusCount_Ten_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            RadGrid grdSatusCount_Ten = (RadGrid)grdInvoiceDetail_New.Items[0].FindControl("grdSatusCount_Ten");
            if (grdSatusCount_Ten != null)
            {
                grdSatusCount_Ten.Rebind();
            }
        }
        protected void grdSatusCount_Ten_ItemDataBound(object sender, GridItemEventArgs e)
        {
            //// BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdSatusCount_Two, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);

            // BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            // objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            // CreateHeaderControls(e);
            // if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            // {
            //     GridEditableItem item = (GridEditableItem)e.Item;

            // }
        }
        protected void grdSatusCount_Ten_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["DueDate_Edit_Row_USA"]) == true)
            {
                RadGrid grdSatusCount_Ten = (RadGrid)grdInvoiceDetail_New.Items[0].FindControl("grdSatusCount_Ten");
                for (int i = 0; i < grdSatusCount_Ten.Items.Count; i++)
                {
                    if (i < grdSatusCount_Ten.Items.Count)
                    {
                        grdSatusCount_Ten.Items[i].Edit = true;
                    }
                }
                grdSatusCount_Ten.Rebind();
                ViewState["DueDate_Edit_Row_USA"] = true;
            }
        }

        protected void grdSatusCount_Eleven_SortCommand(object source, Telerik.Web.UI.GridSortCommandEventArgs e)
        {
            DataSet SortedDataSet = BL_Common.Helper.TableSortView((ViewState["grd11"] as DataSet), e.SortExpression, e.NewSortOrder);
            e.Item.OwnerTableView.DataSource = SortedDataSet;
            e.Item.OwnerTableView.Rebind();

        }
        protected void grdSatusCount_Eleven_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            RadGrid grdSatusCount_Eleven = (RadGrid)grdInvoiceDetail_New.Items[0].FindControl("grdSatusCount_Eleven");
            if (grdSatusCount_Eleven != null)
            {
                grdSatusCount_Eleven.Rebind();
            }
        }
        protected void grdSatusCount_Eleven_ItemDataBound(object sender, GridItemEventArgs e)
        {
            //// BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdSatusCount_Two, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);

            // BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            // objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            // CreateHeaderControls(e);
            // if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            // {
            //     GridEditableItem item = (GridEditableItem)e.Item;

            // }
        }
        protected void grdSatusCount_Eleven_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["DueDate_Edit_Row_USA"]) == true)
            {
                RadGrid grdSatusCount_Eleven = (RadGrid)grdInvoiceDetail_New.Items[0].FindControl("grdSatusCount_Eleven");
                for (int i = 0; i < grdSatusCount_Eleven.Items.Count; i++)
                {
                    if (i < grdSatusCount_Eleven.Items.Count)
                    {
                        grdSatusCount_Eleven.Items[i].Edit = true;
                    }
                }
                grdSatusCount_Eleven.Rebind();
                ViewState["DueDate_Edit_Row_USA"] = true;
            }
        }

        protected void grdSatusCount_Twelve_SortCommand(object source, Telerik.Web.UI.GridSortCommandEventArgs e)
        {
            DataSet SortedDataSet = BL_Common.Helper.TableSortView((ViewState["grd12"] as DataSet), e.SortExpression, e.NewSortOrder);
            e.Item.OwnerTableView.DataSource = SortedDataSet;
            e.Item.OwnerTableView.Rebind();

        }
        protected void grdSatusCount_Twelve_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            RadGrid grdSatusCount_Twelve = (RadGrid)grdInvoiceDetail_New.Items[0].FindControl("grdSatusCount_Twelve");
            if (grdSatusCount_Twelve != null)
            {
                grdSatusCount_Twelve.Rebind();
            }
        }
        protected void grdSatusCount_Twelve_ItemDataBound(object sender, GridItemEventArgs e)
        {
            //// BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdSatusCount_Two, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);

            // BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            // objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            // CreateHeaderControls(e);
            // if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            // {
            //     GridEditableItem item = (GridEditableItem)e.Item;

            // }
        }
        protected void grdSatusCount_Twelve_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["DueDate_Edit_Row_USA"]) == true)
            {
                RadGrid grdSatusCount_Twelve = (RadGrid)grdInvoiceDetail_New.Items[0].FindControl("grdSatusCount_Twelve");
                for (int i = 0; i < grdSatusCount_Twelve.Items.Count; i++)
                {
                    if (i < grdSatusCount_Twelve.Items.Count)
                    {
                        grdSatusCount_Twelve.Items[i].Edit = true;
                    }
                }
                grdSatusCount_Twelve.Rebind();
                ViewState["DueDate_Edit_Row_USA"] = true;
            }
        }

        protected void grdSatusCount_Thirteen_SortCommand(object source, Telerik.Web.UI.GridSortCommandEventArgs e)
        {
            DataSet SortedDataSet = BL_Common.Helper.TableSortView((ViewState["grd13"] as DataSet), e.SortExpression, e.NewSortOrder);
            e.Item.OwnerTableView.DataSource = SortedDataSet;
            e.Item.OwnerTableView.Rebind();

        }
        protected void grdSatusCount_Thirteen_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            RadGrid grdSatusCount_Thirteen = (RadGrid)grdInvoiceDetail_New.Items[0].FindControl("grdSatusCount_Thirteen");
            if (grdSatusCount_Thirteen != null)
            {
                grdSatusCount_Thirteen.Rebind();
            }
        }
        protected void grdSatusCount_Thirteen_ItemDataBound(object sender, GridItemEventArgs e)
        {
            //// BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdSatusCount_Two, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);

            // BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            // objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            // CreateHeaderControls(e);
            // if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            // {
            //     GridEditableItem item = (GridEditableItem)e.Item;

            // }
        }
        protected void grdSatusCount_Thirteen_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["DueDate_Edit_Row_USA"]) == true)
            {
                RadGrid grdSatusCount_Thirteen = (RadGrid)grdInvoiceDetail_New.Items[0].FindControl("grdSatusCount_Thirteen");
                for (int i = 0; i < grdSatusCount_Thirteen.Items.Count; i++)
                {
                    if (i < grdSatusCount_Thirteen.Items.Count)
                    {
                        grdSatusCount_Thirteen.Items[i].Edit = true;
                    }
                }
                grdSatusCount_Thirteen.Rebind();
                ViewState["DueDate_Edit_Row_USA"] = true;
            }
        }

        protected void grdSatusCount_Fourteen_SortCommand(object source, Telerik.Web.UI.GridSortCommandEventArgs e)
        {
            DataSet SortedDataSet = BL_Common.Helper.TableSortView((ViewState["grd14"] as DataSet), e.SortExpression, e.NewSortOrder);
            e.Item.OwnerTableView.DataSource = SortedDataSet;
            e.Item.OwnerTableView.Rebind();

        }
        protected void grdSatusCount_Fourteen_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            RadGrid grdSatusCount_Fourteen = (RadGrid)grdInvoiceDetail_New.Items[0].FindControl("grdSatusCount_Fourteen");
            if (grdSatusCount_Fourteen != null)
            {
                grdSatusCount_Fourteen.Rebind();
            }
        }
        protected void grdSatusCount_Fourteen_ItemDataBound(object sender, GridItemEventArgs e)
        {
            //// BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdSatusCount_Two, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);

            // BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            // objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            // CreateHeaderControls(e);
            // if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            // {
            //     GridEditableItem item = (GridEditableItem)e.Item;

            // }
        }
        protected void grdSatusCount_Fourteen_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["DueDate_Edit_Row_USA"]) == true)
            {
                RadGrid grdSatusCount_Fourteen = (RadGrid)grdInvoiceDetail_New.Items[0].FindControl("grdSatusCount_Fourteen");
                for (int i = 0; i < grdSatusCount_Fourteen.Items.Count; i++)
                {
                    if (i < grdSatusCount_Fourteen.Items.Count)
                    {
                        grdSatusCount_Fourteen.Items[i].Edit = true;
                    }
                }
                grdSatusCount_Fourteen.Rebind();
                ViewState["DueDate_Edit_Row_USA"] = true;
            }
        }
        protected void cmbDigitalOrImportant_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            RefreshGrid();
        }
    }
}
