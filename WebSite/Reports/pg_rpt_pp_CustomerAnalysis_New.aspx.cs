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
namespace DentaSoft.Reports
{
    public partial class pg_rpt_pp_CustomerAnalysis_New : System.Web.UI.Page
    {
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;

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
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_CUSTOMERANALYSIS, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["RPT_PP_CustomerAnalysis"] = SQL_MyScreenInitialInformation_DataSet;

                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbTeritory, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerTerritory, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbMonth, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_Last12Month, BL_Common.Common.Enum_ComboListType.Clt_Boundid);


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
                    grdUnits_Product.Visible = false;
                    grdUnits_ProductGroup.Visible = false;
                    grdUnits_ProductCategory.Visible = false;

                    grdPriceList.Visible = false;
                    grdTurnOver.Visible = false;
                    //SetGridColumnsForTurnOver();
                    // SetGridColumnsForProduct_Units();
                    SetGridColumnsForProductGroup_Units();
                    SetGridColumnsForProductCategory_Units();
                    //SetGridColumnsForPriceList();
                    //SetGridColumnsForConsolidated();
                    ViewState["Export"] = false;
                    cmbReportType_SelectedIndexChanged(null, null);

                    cmbWeek.Enabled = false;
                    cmbVariation.Enabled = false;
                    txtPercentage.Enabled = false;
                    cmbCriteria.Enabled = false;

                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode, txtCustomerCode.ID, imgbtnFromCustomerCode.ID, "", 0, "");

                    btnPrint.Visible = Convert.ToBoolean((ViewState["RPT_PP_CustomerAnalysis"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Print]["Hasprivilege"]);
                    btnGetDetail.Visible = Convert.ToBoolean((ViewState["RPT_PP_CustomerAnalysis"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Search]["Hasprivilege"]);
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
                    if (Convert.ToBoolean((ViewState["RPT_PP_CustomerAnalysis"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                    {
                        btnPrint.Visible = false;
                    }
                    else
                    {
                        btnPrint.Visible = true;
                    }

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
            cmbReportType.SelectedValue = "0";
            cmbTeritory.SelectedValue = "0";
            cmbHeader.SelectedValue = "0";
            cmbSubHeader.Items.Clear();

            for (int i = 0; i < cmbMonth.Items.Count; i++)
            {
                (cmbMonth.Items[i].FindControl("chkSelectMonth") as CheckBox).Checked = false;

            }
            cmbMonth.SelectedValue = "0";
            cmbArea.Items.Clear();
            txtCustomerCode.Text = "";
            hdfCustomerID.Value = "";
            txtCustomerDiscription.Text = "";

            cmbVariation.SelectedValue = "0";
            txtPercentage.Text = "";
            cmbCriteria.SelectedValue = "0";
            cmbWeek.SelectedValue = "0";

            lblCommon.Text = "Select";
            grdPriceList.DataSource = null;
            grdPriceList.DataBind();
            grdUnits_Product.DataSource = null;
            grdUnits_Product.DataBind();

            grdUnits_ProductGroup.DataSource = null;
            grdUnits_ProductGroup.DataBind();

            grdUnits_ProductCategory.DataSource = null;
            grdUnits_ProductCategory.DataBind();

            grdTurnOver.DataSource = null;
            grdTurnOver.DataBind();

            grdUnits_Product.Visible = false;
            grdUnits_ProductGroup.Visible = false;
            grdUnits_ProductCategory.Visible = false;

            grdPriceList.Visible = false;
            grdTurnOver.Visible = false;

            trNew.Visible = false;
            trOld.Visible = false;

            grdUnitsConsolidated.DataSource = null;
            grdUnitsConsolidated.DataBind();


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
                                                cmbTeritory.Enabled = true;
                                                cmbArea.Enabled = true;
                                                cmbTeritory.SelectedValue = "0";
                                                cmbArea.SelectedValue = "0";
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                            }
                                            else
                                            {
                                                cmbTeritory.Enabled = false;
                                                cmbArea.Enabled = false;
                                                cmbTeritory.SelectedValue = "0";
                                                cmbArea.SelectedValue = "0";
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

        protected void cmbTeritory_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbTeritory.SelectedValue != "0")
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbArea, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerArea, BL_Common.Common.Enum_ComboListType.Clt_Boundid, cmbTeritory.SelectedValue);

            }
            else
            {
                cmbArea.Items.Clear();
            }
            ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
        }
        protected void cmbReportType_SelectedIndexChanged(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);

            lblCommon.Text = "Select";
            grdPriceList.DataSource = null;
            grdPriceList.DataBind();

            cmbTeritory.SelectedValue = "0";
            cmbArea.Items.Clear();

            cmbHeader.SelectedValue = "0";
            cmbSubHeader.Items.Clear();

            grdUnits_Product.DataSource = null;
            grdUnits_Product.DataBind();

            grdUnits_ProductGroup.DataSource = null;
            grdUnits_ProductGroup.DataBind();

            grdUnits_ProductCategory.DataSource = null;
            grdUnits_ProductCategory.DataBind();


            cmbWeek.SelectedValue = "0";
            cmbVariation.SelectedValue = "0";
            txtPercentage.Text = "";
            cmbCriteria.SelectedValue = "0";
            grdTurnOver.DataSource = null;
            grdTurnOver.DataBind();

            //Neha
            grdUnitsConsolidatedNew.DataSource = null;
            grdUnitsConsolidatedNew.DataBind();

            grdUnitsConsolidatedNew.Visible = false;
            //Neha

            grdUnits_Product.Visible = false;
            grdUnits_ProductGroup.Visible = false;
            grdUnits_ProductCategory.Visible = false;

            grdPriceList.Visible = false;
            grdTurnOver.Visible = false;

            hdfCustomerID.Value = "";
            txtCustomerCode.Text = "";
            txtCustomerDiscription.Text = "";

            cmbTeritory.Enabled = true;
            cmbArea.Enabled = true;

            grdUnitsConsolidated.DataSource = null;
            grdUnitsConsolidated.DataBind();
            trOld.Visible = false;
            trNew.Visible = false;

            for (int i = 0; i < cmbMonth.Items.Count; i++)
            {
                (cmbMonth.Items[i].FindControl("chkSelectMonth") as CheckBox).Checked = false;

            }
            if (cmbReportType.SelectedValue == "1")
            {
                cmbMonth.Enabled = false;
                cmbHeader.Enabled = true;
                cmbSubHeader.Enabled = true;
                cmbWeek.Enabled = false;
                cmbVariation.Enabled = false;
                txtPercentage.Enabled = false;
                cmbCriteria.Enabled = false;

                foreach (RadComboBoxItem itm in cmbHeader.Items)
                {
                    if (itm.Value == "2" || itm.Value == "3")
                    {
                        itm.Visible = false;
                    }
                }

            }
            if (cmbReportType.SelectedValue == "2")
            {
                cmbMonth.Enabled = true;
                cmbHeader.Enabled = true;
                cmbSubHeader.Enabled = true;
                cmbWeek.Enabled = false;
                cmbVariation.Enabled = false;
                txtPercentage.Enabled = false;
                cmbCriteria.Enabled = false;


                foreach (RadComboBoxItem itm in cmbHeader.Items)
                {
                    if (itm.Value == "2" || itm.Value == "3")
                    {
                        itm.Visible = false;
                    }
                }
            }
            if (cmbReportType.SelectedValue == "3")
            {
                cmbMonth.Enabled = true;
                cmbHeader.Enabled = false;
                cmbSubHeader.Enabled = false;
                cmbWeek.Enabled = true;

                foreach (RadComboBoxItem itm in cmbHeader.Items)
                {
                    if (itm.Value == "2" || itm.Value == "3")
                    {
                        itm.Visible = false;
                    }
                }
            }

            if (cmbReportType.SelectedValue == "4")
            {
                cmbMonth.Enabled = true;
                cmbHeader.Enabled = true;
                cmbSubHeader.Enabled = true;
                cmbHeader.SelectedValue = "1";
                AbbreviationID.Visible = true;
                cmbHeader_SelectedIndexChanged(null, null);
                cmbWeek.Enabled = false;
                cmbVariation.Enabled = false;
                txtPercentage.Enabled = false;
                cmbCriteria.Enabled = false;

                foreach (RadComboBoxItem itm in cmbHeader.Items)
                {
                    //Old_Code
                    //if (itm.Value == "2" || itm.Value == "3")
                    //{
                    //    itm.Visible = false;
                    //}
                    //Neha
                    if (itm.Value == "3")
                    {
                        itm.Visible = true;
                    }
                }

                for (int i = 0; i < cmbOU.Items.Count; i++)
                {
                    (cmbOU.Items[i].FindControl("chkOU") as CheckBox).Visible = true;
                    (cmbOU.Items[i].FindControl("lblDescription") as Label).Visible = false;

                }

            }
            else
            {
                for (int i = 0; i < cmbOU.Items.Count; i++)
                {
                    (cmbOU.Items[i].FindControl("chkOU") as CheckBox).Visible = true;
                    (cmbOU.Items[i].FindControl("lblDescription") as Label).Visible = false;

                }
                AbbreviationID.Visible = false;
            }

            ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
        }


        protected void cmbHeader_SelectedIndexChanged(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
            cmbSubHeader.Items.Clear();

            grdPriceList.DataSource = null;
            grdPriceList.DataBind();

            grdUnits_Product.DataSource = null;
            grdUnits_Product.DataBind();

            grdUnits_ProductGroup.DataSource = null;
            grdUnits_ProductGroup.DataBind();

            grdUnits_ProductCategory.DataSource = null;
            grdUnits_ProductCategory.DataBind();

            grdTurnOver.DataSource = null;
            grdTurnOver.DataBind();

            //Neha
            grdUnitsConsolidatedNew.DataSource = null;
            grdUnitsConsolidatedNew.DataBind();

            grdUnitsConsolidatedNew.Visible = false;
            //Neha

            grdUnits_Product.Visible = false;
            grdUnits_ProductGroup.Visible = false;
            grdUnits_ProductCategory.Visible = false;

            grdPriceList.Visible = false;
            grdTurnOver.Visible = false;
            trOld.Visible = false;
            trNew.Visible = false;
            for (int i = 0; i < cmbMonth.Items.Count; i++)
            {
                (cmbMonth.Items[i].FindControl("chkSelectMonth") as CheckBox).Checked = false;

            }
            if (cmbHeader.SelectedValue != "0")
            {
                cmbSubHeader.Items.Clear();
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

                    naming.Text = "CS --> Category Sale";
                    Label1.Text = "CU --> Category Unit";
                    Label3.Text = "CR --> Category Redo";
                    Label4.Visible = false;
                    AbbreviationID.Visible = false;
                }
                else
                {
                    naming.Text = "PS --> Product Sale";
                    Label1.Text = "PU --> Product Unit";
                    Label3.Text = "PR --> Product Redo";
                    Label4.Visible = true;
                    AbbreviationID.Visible = true;
                }
                //if (cmbReportType.SelectedValue == "4")
                //{
                //    cmbSubHeader.Items[0].Visible = false;
                //    cmbSubHeader.ClearSelection();
                //    cmbSubHeader.SelectedIndex = 0;                  
                //    for (int i = 0; i < cmbSubHeader.Items.Count; i++)
                //    {
                //        (cmbSubHeader.Items[i].FindControl("chkSelectHeader") as CheckBox).Visible = false;
                //        (cmbSubHeader.Items[i].FindControl("lblDescription") as Label).Visible = true;
                //    }
                //}
                //else
                //{
                //    cmbSubHeader.Items[0].Visible = true;
                //}

            }
            else
            {
                lblCommon.Text = "Select";
                cmbSubHeader.Items.Clear();
            }
            ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
        }

        protected void cmbWeek_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cmbWeek.SelectedValue == "0")
            {
                cmbVariation.SelectedValue = "0";
                txtPercentage.Text = "";
                cmbCriteria.SelectedValue = "0";
                cmbVariation.Enabled = false;
                txtPercentage.Enabled = false;
                cmbCriteria.Enabled = false;
            }
            else
            {
                cmbVariation.SelectedValue = "0";
                txtPercentage.Text = "";
                cmbCriteria.SelectedValue = "0";
                cmbVariation.Enabled = true;
                txtPercentage.Enabled = true;
                cmbCriteria.Enabled = true;

                if (cmbVariation.SelectedValue == "0")
                {
                    txtPercentage.Enabled = false;
                    cmbCriteria.Enabled = false;
                }
                else
                {
                    txtPercentage.Enabled = true;
                    cmbCriteria.Enabled = true;
                }
            }
            ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
        }

        protected void txtPercentage_TextChanged(object sender, EventArgs e)
        {

        }

        protected void cmbVariation_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            txtPercentage.Text = "";
            cmbCriteria.SelectedValue = "0";

            if (cmbVariation.SelectedValue == "0")
            {
                txtPercentage.Enabled = false;
                cmbCriteria.Enabled = false;
            }
            else
            {
                txtPercentage.Enabled = true;
                cmbCriteria.Enabled = true;
            }
        }

        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
            if (cmbReportType.SelectedValue == "0")
            {
                ajxmngr.Alert("Please select report type");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReportType);
                return;
            }

            if (cmbHeader.SelectedValue == "0" && (cmbReportType.SelectedValue == "1" || cmbReportType.SelectedValue == "2" || cmbReportType.SelectedValue == "4"))
            {
                ajxmngr.Alert("Please select Header Type");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbHeader);
                return;
            }

            string varSelectedArea = "", varSelectedHeader = "", varSelectedMonth = "", varSelectedYear = "", varSelectedOU = "";
            int varSelectedProductCount = 0, varSelectedOUCount = 0, varSelectedMonthCount = 0;

            for (int i = 0; i < cmbSubHeader.Items.Count; i++)
            {
                if ((cmbSubHeader.Items[i].FindControl("chkSelectHeader") as CheckBox).Checked == true)
                {
                    varSelectedHeader = varSelectedHeader + "," + (cmbSubHeader.Items[i].FindControl("lblCode") as Label).Text;
                    varSelectedProductCount++;
                }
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

            if (varSelectedHeader == "" && (cmbReportType.SelectedValue == "1" || cmbReportType.SelectedValue == "2"))
            {
                if (cmbHeader.SelectedValue == "1")
                {
                    ajxmngr.Alert("Please Select Product to Show");
                    return;
                }
                if (cmbHeader.SelectedValue == "2")
                {
                    ajxmngr.Alert("Please Select Product Group to Show");
                    return;
                }
                if (cmbHeader.SelectedValue == "3")
                {
                    ajxmngr.Alert("Please Select Product Category to Show");
                    return;
                }
            }
            for (int i = 0; i < cmbMonth.Items.Count; i++)
            {
                if ((cmbMonth.Items[i].FindControl("chkSelectMonth") as CheckBox).Checked == true)
                {
                    varSelectedMonth = varSelectedMonth + "," + (cmbMonth.Items[i].FindControl("lblCode") as Label).Text;
                    varSelectedYear = varSelectedYear + "," + (cmbMonth.Items[i].FindControl("lblYear") as Label).Text;
                    varSelectedMonthCount++;
                }
            }

            if ((cmbReportType.SelectedValue == "2" || cmbReportType.SelectedValue == "3" || cmbReportType.SelectedValue == "4") &&
                varSelectedMonth == ""
                )
            {
                ajxmngr.Alert("Please Select Month");
                return;
            }

            for (int i = 0; i < cmbArea.Items.Count; i++)
            {
                if ((cmbArea.Items[i].FindControl("chkSelectArea") as CheckBox).Checked == true)
                {
                    varSelectedArea = varSelectedArea + "," + (cmbArea.Items[i].FindControl("lblCode") as Label).Text;
                }
            }

            try
            {

                //if (cmbVariation.SelectedValue != "0")
                //{
                //    if (txtPercentage.Text == "")
                //    {
                //        ajxmngr.Alert("Please Provide Percentage.");
                //        return;
                //    }

                //    if (cmbCriteria.SelectedValue == "0")
                //    {
                //        ajxmngr.Alert("Please Select Criteria.");
                //        return;
                //    }
                //}

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet ds = new DataSet();
                ds = objWS_ProductionPlanning.RPT_PP_CustomerAnalysis(Convert.ToByte(cmbReportType.SelectedValue),
                     cmbTeritory.SelectedValue, varSelectedArea == "" ? "0" : varSelectedArea.Substring(1),
                     Convert.ToByte(cmbHeader.SelectedValue),
                     varSelectedHeader == "" ? "0" : varSelectedHeader.Substring(1),
                     varSelectedMonth == "" ? "0" : varSelectedMonth.Substring(1),
                     varSelectedYear == "" ? "0" : varSelectedYear.Substring(1), Convert.ToInt32(hdfCustomerID.Value == "" ? "0" : hdfCustomerID.Value),
                     Convert.ToInt32(cmbOU.SelectedValue), objLogin_Information.LoginReferenceID,
                     objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID,
                     objLogin_Information.NatureOfBusinessID, varSelectedOU.Substring(1), cmbSubHeader.Items.Count == varSelectedProductCount ? true : false, cmbMonth.Items.Count == varSelectedMonthCount ? true : false,
                     objLogin_Information.LoginOrganizationUnitID == 0 ? cmbOU.Items.Count == varSelectedOUCount ? true : false : false,
                     Convert.ToInt32(cmbWeek.SelectedValue == "" ? "0" : cmbWeek.SelectedValue),
                     Convert.ToInt32(cmbVariation.SelectedValue == "" ? "0" : cmbVariation.SelectedValue),
                     Convert.ToDecimal(txtPercentage.Text == "" ? "0" : txtPercentage.Text),
                     Convert.ToInt32(cmbCriteria.SelectedValue == "" ? "0" : cmbCriteria.SelectedValue));


                Session["CustomerAnalysis"] = ds;
                if (cmbReportType.SelectedValue == "1") // price list
                {
                    trOld.Visible = true;
                    trNew.Visible = false;

                    grdPriceList.DataSource = ds;
                    grdPriceList.DataBind();
                    grdPriceList.Visible = true;
                    grdUnits_ProductGroup.Visible = false;
                    grdUnits_ProductCategory.Visible = false;
                    grdUnits_Product.Visible = false;
                    grdTurnOver.Visible = false;
                }
                else if (cmbReportType.SelectedValue == "3") // turn over
                {
                    grdTurnOver.Columns[19].Visible = true;
                    grdTurnOver.Columns[21].Visible = true;
                    grdTurnOver.Columns[23].Visible = true;
                    grdTurnOver.Columns[25].Visible = true;

                    grdTurnOver.Columns[20].Visible = true;
                    grdTurnOver.Columns[22].Visible = true;
                    grdTurnOver.Columns[24].Visible = true;
                    grdTurnOver.Columns[26].Visible = true;

                    //For Week Columns
                    if (Convert.ToInt32(cmbWeek.SelectedValue == "" ? "0" : cmbWeek.SelectedValue) == 1)
                    {
                        grdTurnOver.Columns[21].Visible = false;
                        grdTurnOver.Columns[23].Visible = false;
                        grdTurnOver.Columns[25].Visible = false;
                    }
                    else if (Convert.ToInt32(cmbWeek.SelectedValue == "" ? "0" : cmbWeek.SelectedValue) == 2)
                    {
                        grdTurnOver.Columns[19].Visible = false;
                        grdTurnOver.Columns[23].Visible = false;
                        grdTurnOver.Columns[25].Visible = false;
                    }
                    else if (Convert.ToInt32(cmbWeek.SelectedValue == "" ? "0" : cmbWeek.SelectedValue) == 3)
                    {
                        grdTurnOver.Columns[19].Visible = false;
                        grdTurnOver.Columns[21].Visible = false;
                        grdTurnOver.Columns[25].Visible = false;
                    }
                    else if (Convert.ToInt32(cmbWeek.SelectedValue == "" ? "0" : cmbWeek.SelectedValue) == 4)
                    {
                        grdTurnOver.Columns[19].Visible = false;
                        grdTurnOver.Columns[21].Visible = false;
                        grdTurnOver.Columns[23].Visible = false;
                    }
                    else if (Convert.ToInt32(cmbWeek.SelectedValue == "" ? "0" : cmbWeek.SelectedValue) == 0)
                    {
                        grdTurnOver.Columns[19].Visible = true;
                        grdTurnOver.Columns[21].Visible = true;
                        grdTurnOver.Columns[23].Visible = true;
                        grdTurnOver.Columns[25].Visible = true;
                    }

                    //For Variance Columns
                    if (Convert.ToInt32(cmbWeek.SelectedValue == "" ? "0" : cmbWeek.SelectedValue) == 4)
                    {
                        grdTurnOver.Columns[20].Visible = false;
                        grdTurnOver.Columns[22].Visible = false;
                        grdTurnOver.Columns[24].Visible = false;
                    }
                    else if (Convert.ToInt32(cmbWeek.SelectedValue == "" ? "0" : cmbWeek.SelectedValue) == 3)
                    {
                        grdTurnOver.Columns[20].Visible = false;
                        grdTurnOver.Columns[22].Visible = false;
                        grdTurnOver.Columns[26].Visible = false;
                    }
                    else if (Convert.ToInt32(cmbWeek.SelectedValue == "" ? "0" : cmbWeek.SelectedValue) == 2)
                    {
                        grdTurnOver.Columns[20].Visible = false;
                        grdTurnOver.Columns[24].Visible = false;
                        grdTurnOver.Columns[26].Visible = false;
                    }
                    else if (Convert.ToInt32(cmbWeek.SelectedValue == "" ? "0" : cmbWeek.SelectedValue) == 1)
                    {
                        grdTurnOver.Columns[22].Visible = false;
                        grdTurnOver.Columns[24].Visible = false;
                        grdTurnOver.Columns[26].Visible = false;
                    }
                    else if (Convert.ToInt32(cmbWeek.SelectedValue == "" ? "0" : cmbWeek.SelectedValue) == 0)
                    {
                        grdTurnOver.Columns[20].Visible = true;
                        grdTurnOver.Columns[22].Visible = true;
                        grdTurnOver.Columns[24].Visible = true;
                        grdTurnOver.Columns[26].Visible = true;
                    }

                    for (int i = 1; i < cmbMonth.Items.Count; i++)
                    {
                        if ((cmbMonth.Items[i].FindControl("chkSelectMonth") as CheckBox).Checked == true)
                        {
                            grdTurnOver.Columns[GetColumnIndexByUniqueNameUnits(grdTurnOver, (cmbMonth.Items[i].FindControl("Label2") as Label).Text)].Visible = true;
                        }
                        else if ((cmbMonth.Items[i].FindControl("chkSelectMonth") as CheckBox).Checked == false)
                        {

                            grdTurnOver.Columns[GetColumnIndexByUniqueNameUnits(grdTurnOver, (cmbMonth.Items[i].FindControl("Label2") as Label).Text)].Visible = false;
                        }
                    }

                    grdTurnOver.DataSource = ds;
                    //
                    string varSelectedMonthName = "";
                    int SelectedMonthCount = 0;

                    for (int j = 1; j < cmbMonth.Items.Count; j++)
                    {
                        if ((cmbMonth.Items[j].FindControl("chkSelectMonth") as CheckBox).Checked == true)
                        {
                            varSelectedMonthName = (cmbMonth.Items[j].FindControl("Label2") as Label).Text;

                            if (varSelectedMonthName != "")
                            {
                                if (varSelectedMonthName == grdTurnOver.Columns[GetColumnIndexByUniqueNameUnits(grdTurnOver, (cmbMonth.Items[j].FindControl("Label2") as Label).Text)].HeaderText)
                                {
                                    grdTurnOver.Columns[GetColumnIndexByUniqueNameUnits(grdTurnOver, (cmbMonth.Items[j].FindControl("Label2") as Label).Text)].HeaderText = grdTurnOver.Columns[GetColumnIndexByNameUnits(grdTurnOver, (cmbMonth.Items[j].FindControl("Label2") as Label).Text)].HeaderText + " - " + (cmbMonth.Items[j].FindControl("lblYear") as Label).Text;
                                }
                            }

                            SelectedMonthCount++;
                        }
                    }

                    //
                    grdTurnOver.DataBind();
                    grdTurnOver.Visible = true;
                    grdUnits_Product.Visible = false;
                    grdUnits_ProductGroup.Visible = false;
                    grdUnits_ProductCategory.Visible = false;
                    grdPriceList.Visible = false;
                }
                if (cmbReportType.SelectedValue == "4")
                {
                    if (cmbHeader.SelectedValue == "3")
                    {
                        for (int i = 1; i < cmbSubHeader.Items.Count; i++)
                        {
                            if (grdUnitsConsolidatedNew.MasterTableView.Columns.Cast<GridColumn>().Count(x => x.UniqueName == (cmbSubHeader.Items[i].FindControl("lblCode") as Label).Text) > 0)
                                grdUnitsConsolidatedNew.Columns[GetColumnIndexByNameUnits(grdUnitsConsolidatedNew, (cmbSubHeader.Items[i].FindControl("lblCode") as Label).Text)].Visible = false;

                        }

                        for (int i = 1; i < cmbSubHeader.Items.Count; i++)
                        {
                            if ((cmbSubHeader.Items[i].FindControl("chkSelectHeader") as CheckBox).Checked == true)
                            {
                                if (grdUnitsConsolidatedNew.MasterTableView.Columns.Cast<GridColumn>().Count(x => x.UniqueName == (cmbSubHeader.Items[i].FindControl("lblCode") as Label).Text) > 0)
                                    grdUnitsConsolidatedNew.Columns[GetColumnIndexByNameUnits(grdUnitsConsolidatedNew, (cmbSubHeader.Items[i].FindControl("lblCode") as Label).Text)].Visible = true;
                            }
                        }

                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            grdUnitsConsolidatedNew.DataSource = ds;
                            grdUnitsConsolidatedNew.DataBind();
                        }

                    }
                    else if (cmbHeader.SelectedValue == "1")
                    {
                        grdUnitsConsolidated.DataSource = ds;
                        grdUnitsConsolidated.DataBind();
                    }

                    //foreach (GridColumn col in grdUnitsConsolidated.Columns)
                    //{
                    //    col.Visible = false;
                    //}
                    //grdUnitsConsolidated.Columns[GetColumnIndexByNameUnits(grdUnitsConsolidated, "Code")].Visible = true;
                    //grdUnitsConsolidated.Columns[GetColumnIndexByNameUnits(grdUnitsConsolidated, "Customer")].Visible = true;
                    //grdUnitsConsolidated.Columns[GetColumnIndexByNameUnits(grdUnitsConsolidated, "Month")].Visible = true;
                    //grdUnitsConsolidated.Columns[GetColumnIndexByNameUnits(grdUnitsConsolidated, "Redo%")].Visible = true;
                    //grdUnitsConsolidated.Columns[GetColumnIndexByNameUnits(grdUnitsConsolidated, "Total Sale")].Visible = true;
                    //grdUnitsConsolidated.Columns[GetColumnIndexByNameUnits(grdUnitsConsolidated, "Total Units")].Visible = true;

                    //for (int i = 1; i < cmbSubHeader.Items.Count; i++)
                    //{
                    //    if ((cmbSubHeader.Items[i].FindControl("chkSelectHeader") as CheckBox).Checked == true)
                    //    {
                    //        grdUnitsConsolidated.Columns[GetColumnIndexByNameUnits(grdUnitsConsolidated, (cmbSubHeader.Items[i].FindControl("lblCode") as Label).Text + "_PU")].Visible = true;
                    //        grdUnitsConsolidated.Columns[GetColumnIndexByNameUnits(grdUnitsConsolidated, (cmbSubHeader.Items[i].FindControl("lblCode") as Label).Text + "_PP")].Visible = true;
                    //        grdUnitsConsolidated.Columns[GetColumnIndexByNameUnits(grdUnitsConsolidated, (cmbSubHeader.Items[i].FindControl("lblCode") as Label).Text + "_PS")].Visible = true;
                    //        grdUnitsConsolidated.Columns[GetColumnIndexByNameUnits(grdUnitsConsolidated, (cmbSubHeader.Items[i].FindControl("lblCode") as Label).Text + "_PR")].Visible = true;
                    //    }
                    //}
                    if (cmbHeader.SelectedValue == "3")
                    {
                        grdUnitsConsolidatedNew.Visible = true;
                    }
                    else if (cmbHeader.SelectedValue == "1")
                    {
                        grdUnitsConsolidated.Visible = true;
                    }
                    trOld.Visible = false;
                    trNew.Visible = true;
                    if (cmbHeader.SelectedValue == "3")
                    {
                        grdUnitsConsolidated.Visible = false;
                    }
                    grdPriceList.Visible = false;
                    grdTurnOver.Visible = false;
                    grdUnits_Product.Visible = false;
                    grdUnits_ProductGroup.Visible = false;
                }

                else
                {
                    trOld.Visible = true;
                    trNew.Visible = false;
                    if (cmbHeader.SelectedValue == "1")
                    {
                        //foreach (GridColumn col in grdUnits_Product.Columns)
                        //{
                        //    col.Visible = false;
                        //}
                        //grdUnits_Product.Columns[GetColumnIndexByNameUnits(grdUnits_Product, "Code")].Visible = true;
                        //grdUnits_Product.Columns[GetColumnIndexByNameUnits(grdUnits_Product, "Customer")].Visible = true;
                        //grdUnits_Product.Columns[GetColumnIndexByNameUnits(grdUnits_Product, "Month")].Visible = true;

                        //for (int i = 1; i < cmbSubHeader.Items.Count; i++)
                        //{
                        //    if ((cmbSubHeader.Items[i].FindControl("chkSelectHeader") as CheckBox).Checked == true)
                        //    {
                        //        grdUnits_Product.Columns[GetColumnIndexByNameUnits(grdUnits_Product, (cmbSubHeader.Items[i].FindControl("lblCode") as Label).Text)].Visible = true;
                        //    }
                        //}

                        grdUnits_Product.DataSource = ds;
                        grdUnits_Product.DataBind();
                        grdUnits_Product.Visible = true;

                        grdPriceList.Visible = false;
                        grdTurnOver.Visible = false;
                        grdUnits_ProductGroup.Visible = false;
                        grdUnits_ProductCategory.Visible = false;
                    }
                    if (cmbHeader.SelectedValue == "2")
                    {
                        foreach (GridColumn col in grdUnits_ProductGroup.Columns)
                        {
                            col.Visible = false;
                        }
                        grdUnits_ProductGroup.Columns[GetColumnIndexByNameUnits(grdUnits_ProductGroup, "Code")].Visible = true;
                        grdUnits_ProductGroup.Columns[GetColumnIndexByNameUnits(grdUnits_ProductGroup, "Customer")].Visible = true;
                        grdUnits_ProductGroup.Columns[GetColumnIndexByNameUnits(grdUnits_ProductGroup, "Month")].Visible = true;

                        for (int i = 1; i < cmbSubHeader.Items.Count; i++)
                        {
                            if ((cmbSubHeader.Items[i].FindControl("chkSelectHeader") as CheckBox).Checked == true)
                            {
                                grdUnits_ProductGroup.Columns[GetColumnIndexByNameUnits(grdUnits_ProductGroup, (cmbSubHeader.Items[i].FindControl("lblCode") as Label).Text)].Visible = true;
                            }
                        }

                        grdUnits_ProductGroup.DataSource = ds;
                        grdUnits_ProductGroup.DataBind();
                        grdUnits_ProductGroup.Visible = true;

                        grdPriceList.Visible = false;
                        grdTurnOver.Visible = false;
                        grdUnits_Product.Visible = false;
                        grdUnits_ProductCategory.Visible = false;
                    }
                    if (cmbHeader.SelectedValue == "3")
                    {
                        foreach (GridColumn col in grdUnits_ProductCategory.Columns)
                        {
                            col.Visible = false;
                        }
                        grdUnits_ProductCategory.Columns[GetColumnIndexByNameUnits(grdUnits_ProductCategory, "Code")].Visible = true;
                        grdUnits_ProductCategory.Columns[GetColumnIndexByNameUnits(grdUnits_ProductCategory, "Customer")].Visible = true;
                        grdUnits_ProductCategory.Columns[GetColumnIndexByNameUnits(grdUnits_ProductCategory, "Month")].Visible = true;
                        // grdUnits_ProductCategory.Columns[GetColumnIndexByNameUnits_ProductCategrory(grdUnits_ProductCategory, "Currency")].Visible = true;

                        for (int i = 1; i < cmbSubHeader.Items.Count; i++)
                        {
                            if ((cmbSubHeader.Items[i].FindControl("chkSelectHeader") as CheckBox).Checked == true)
                            {
                                grdUnits_ProductCategory.Columns[GetColumnIndexByNameUnits(grdUnits_ProductCategory, (cmbSubHeader.Items[i].FindControl("lblCode") as Label).Text)].Visible = true;
                            }
                        }

                        grdUnits_ProductCategory.DataSource = ds;
                        grdUnits_ProductCategory.DataBind();
                        grdUnits_ProductCategory.Visible = true;

                        grdPriceList.Visible = false;
                        grdTurnOver.Visible = false;
                        grdUnits_Product.Visible = false;
                        grdUnits_ProductGroup.Visible = false;
                    }


                }
                if (ds != null && ds.Tables[0].Rows.Count == 0)
                {
                    ajxmngr.Alert("No Data found for selected Filer Criteria");
                }

                cmbArea.OpenDropDownOnLoad = false;
                cmbMonth.OpenDropDownOnLoad = false;
                cmbSubHeader.OpenDropDownOnLoad = false;
                ViewState["Export"] = false;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdPriceList);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert("Search Fail " + ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdPriceList);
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
                   (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(cmbOU.SelectedValue), objLogin_Information.LoginUserID, txtCustomerCode.Text.Trim(), false, false, true, 0, 0);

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
                cmbTeritory.Enabled = false;
                cmbArea.Enabled = false;
                cmbTeritory.SelectedValue = "0";

                cmbArea.Items.Clear();

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
            }
            else
            {
                cmbTeritory.Enabled = true;
                cmbArea.Enabled = true;
                cmbTeritory.SelectedValue = "0";
                cmbArea.Items.Clear();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
            ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
        }


        protected void chkCommon_CheckedChanged(object sender, EventArgs e)
        {
            cmbSubHeader.OpenDropDownOnLoad = true;
            cmbMonth.OpenDropDownOnLoad = false;
            cmbArea.OpenDropDownOnLoad = false;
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
        protected void chkArea_CheckedChanged(object sender, EventArgs e)
        {
            cmbArea.OpenDropDownOnLoad = true;
            cmbMonth.OpenDropDownOnLoad = false;
            cmbSubHeader.OpenDropDownOnLoad = false;
            if (((sender as CheckBox).Parent).ID == "i0")
            {
                for (int i = 0; i < cmbArea.Items.Count; i++)
                {
                    (cmbArea.Items[i].FindControl("chkSelectArea") as CheckBox).Checked = (sender as CheckBox).Checked;
                }
            }
            else
            {
                return;
            }

        }

        protected void chkMonth_CheckedChanged(object sender, EventArgs e)
        {
            cmbMonth.OpenDropDownOnLoad = true;
            cmbSubHeader.OpenDropDownOnLoad = false;
            cmbArea.OpenDropDownOnLoad = false;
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
        }

        protected void btnPrint_Click(object sender, EventArgs e)
        {

            ViewState["CustomerAnalysis"] = (Session["CustomerAnalysis"] as DataSet).Copy();
            DataTable dt = new DataTable();
            if (ViewState["CustomerAnalysis"] != null)
            {
                if (cmbReportType.SelectedValue == "4" && cmbHeader.SelectedValue == "3")
                    for (int z = 0; z < cmbSubHeader.Items.Count; z++)
                    {
                        if ((cmbSubHeader.Items[z].FindControl("chkSelectHeader") as CheckBox).Checked == false)
                        {
                            if ((cmbSubHeader.Items[z].FindControl("lblCode") as Label).Text != "")
                            {
                                if ((ViewState["CustomerAnalysis"] as DataSet).Tables[0].Columns.Contains((cmbSubHeader.Items[z].FindControl("lblCode") as Label).Text + "_CS"))
                                {
                                    (ViewState["CustomerAnalysis"] as DataSet).Tables[0].Columns.Remove((cmbSubHeader.Items[z].FindControl("lblCode") as Label).Text + "_CS");
                                    (ViewState["CustomerAnalysis"] as DataSet).Tables[0].Columns.Remove((cmbSubHeader.Items[z].FindControl("lblCode") as Label).Text + "_CU");
                                    (ViewState["CustomerAnalysis"] as DataSet).Tables[0].Columns.Remove((cmbSubHeader.Items[z].FindControl("lblCode") as Label).Text + "_CR");
                                }
                            }
                        }

                    }
                string MonthToRemove = string.Empty;
                for (int k = 1; k < cmbMonth.Items.Count; k++)
                {
                    if ((cmbMonth.Items[k].FindControl("chkSelectMonth") as CheckBox).Checked == false)
                    {
                        MonthToRemove = (cmbMonth.Items[k].FindControl("chkSelectMonth") as CheckBox).Text.ToString();
                        (ViewState["CustomerAnalysis"] as DataSet).Tables[0].Columns.Remove(MonthToRemove);
                    }
                }


                //(ViewState["CustomerAnalysis"] as DataSet).Tables[0].Columns.Remove("PM");

                if (cmbWeek.Text.ToString() == "Week 1")
                {
                    (ViewState["CustomerAnalysis"] as DataSet).Tables[0].Columns.Remove("week2");
                    (ViewState["CustomerAnalysis"] as DataSet).Tables[0].Columns.Remove("week3");
                    (ViewState["CustomerAnalysis"] as DataSet).Tables[0].Columns.Remove("week4");

                    (ViewState["CustomerAnalysis"] as DataSet).Tables[0].Columns.Remove("Variance2");
                    (ViewState["CustomerAnalysis"] as DataSet).Tables[0].Columns.Remove("Variance3");
                    (ViewState["CustomerAnalysis"] as DataSet).Tables[0].Columns.Remove("Variance4");
                }
                else if (cmbWeek.Text.ToString() == "Week 2")
                {
                    (ViewState["CustomerAnalysis"] as DataSet).Tables[0].Columns.Remove("week1");
                    (ViewState["CustomerAnalysis"] as DataSet).Tables[0].Columns.Remove("week3");
                    (ViewState["CustomerAnalysis"] as DataSet).Tables[0].Columns.Remove("week4");

                    (ViewState["CustomerAnalysis"] as DataSet).Tables[0].Columns.Remove("Variance1");
                    (ViewState["CustomerAnalysis"] as DataSet).Tables[0].Columns.Remove("Variance3");
                    (ViewState["CustomerAnalysis"] as DataSet).Tables[0].Columns.Remove("Variance4");
                }
                else if (cmbWeek.Text.ToString() == "Week 3")
                {
                    (ViewState["CustomerAnalysis"] as DataSet).Tables[0].Columns.Remove("week1");
                    (ViewState["CustomerAnalysis"] as DataSet).Tables[0].Columns.Remove("week2");
                    (ViewState["CustomerAnalysis"] as DataSet).Tables[0].Columns.Remove("week4");

                    (ViewState["CustomerAnalysis"] as DataSet).Tables[0].Columns.Remove("Variance1");
                    (ViewState["CustomerAnalysis"] as DataSet).Tables[0].Columns.Remove("Variance2");
                    (ViewState["CustomerAnalysis"] as DataSet).Tables[0].Columns.Remove("Variance4");
                }
                else if (cmbWeek.Text.ToString() == "Week 4")
                {
                    (ViewState["CustomerAnalysis"] as DataSet).Tables[0].Columns.Remove("week1");
                    (ViewState["CustomerAnalysis"] as DataSet).Tables[0].Columns.Remove("week2");
                    (ViewState["CustomerAnalysis"] as DataSet).Tables[0].Columns.Remove("week3");

                    (ViewState["CustomerAnalysis"] as DataSet).Tables[0].Columns.Remove("Variance1");
                    (ViewState["CustomerAnalysis"] as DataSet).Tables[0].Columns.Remove("Variance2");
                    (ViewState["CustomerAnalysis"] as DataSet).Tables[0].Columns.Remove("Variance3");
                }
                  
                //
                string varSelectedMonthName = "";
                int SelectedMonthCount = 0;

                for (int j = 1; j < cmbMonth.Items.Count; j++)
                {
                    if ((cmbMonth.Items[j].FindControl("chkSelectMonth") as CheckBox).Checked == true)
                    {
                        varSelectedMonthName = (cmbMonth.Items[j].FindControl("Label2") as Label).Text;

                        if (varSelectedMonthName != "")
                        {
                            for (int k = 0; k < (ViewState["CustomerAnalysis"] as DataSet).Tables[0].Columns.Count; k++)
                            {
                                if (varSelectedMonthName == (ViewState["CustomerAnalysis"] as DataSet).Tables[0].Columns[k].ColumnName)
                                {
                                    (ViewState["CustomerAnalysis"] as DataSet).Tables[0].Columns[k].ColumnName = (ViewState["CustomerAnalysis"] as DataSet).Tables[0].Columns[k].ColumnName + " - " + (cmbMonth.Items[j].FindControl("lblYear") as Label).Text;
                                }
                            }
                        }

                        SelectedMonthCount++;
                    }
                }
                //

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

        protected void grdPriceList_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Export"]) == false)
            {
                for (int i = 0; i < grdPriceList.Items.Count; i++)
                {
                    foreach (GridColumn col in grdPriceList.Columns)
                    {
                        if (col.Visible)
                        {
                            if (grdPriceList.Items[i][col.UniqueName].Text == "&nbsp;" && col.UniqueName != "LastFollowUpDate")
                            {
                                grdPriceList.Items[i][col.UniqueName].Text = "0";
                            }
                            else if (col.DataType == typeof(System.Decimal))
                            {
                                grdPriceList.Items[i][col.UniqueName].Text = Convert.ToDouble(grdPriceList.Items[i][col.UniqueName].Text).ToString();
                            }
                        }
                    }
                }
            }
            ViewState["Export"] = true;

        }
        protected void grdPriceList_ItemDataBound(object sender, GridItemEventArgs e)
        {
            //if (e.Item is GridGroupHeaderItem)
            //{
            //    GridGroupHeaderItem item = (GridGroupHeaderItem)e.Item;
            //    DataRowView groupDataRow = (DataRowView)e.Item.DataItem;
            //}
        }
        protected void grdPriceList_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdPriceList.DataSource = (Session["CustomerAnalysis"] as DataSet).Tables[0];
            }
        }
        protected void grdPriceList_ItemCommand(object sender, GridCommandEventArgs e)
        {
            try
            {
                switch (e.CommandName)
                {
                    case RadGrid.ExportToExcelCommandName:
                        //grdPriceList.PageSize = grdPriceList.MasterTableView.VirtualItemCount;
                        grdPriceList.ExportSettings.ExportOnlyData = true;
                        grdPriceList.ExportSettings.IgnorePaging = true;
                        grdPriceList.ExportSettings.OpenInNewWindow = true;
                        grdPriceList.MasterTableView.ExportToExcel();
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
        protected void grdPriceList_CustomAggregate(object sender, GridCustomAggregateEventArgs e)
        {
            if ((Session["CustomerAnalysis"] as DataSet).Tables[0].Rows.Count > 0)
            {
                string varTotal = "";
                for (int i = 0; i < cmbMonth.Items.Count; i++)
                {
                    if ((cmbMonth.Items[i].FindControl("chkSelectMonth") as CheckBox).Checked == true)
                    {
                        varTotal = (Session["CustomerAnalysis"] as DataSet).Tables[0].Compute("Sum(" + (cmbMonth.Items[i].FindControl("lblCode") as Label).Text + ")", "").ToString();
                        if (e.Column.UniqueName == (cmbMonth.Items[i].FindControl("lblCode") as Label).Text)
                        {
                            e.Result = varTotal;
                        }
                    }
                }
            }

        }
        protected void grdPriceList_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            grdPriceList.Rebind();
        }
        protected void grdPriceList_SortCommand(object source, Telerik.Web.UI.GridSortCommandEventArgs e)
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
            //if (ViewState["PP_TicketAnalyzer_DataSet"] != null)
            //{
            //    DataTable PP_TicketAnalyzer_DataSet = new DataTable();
            //    PP_TicketAnalyzer_DataSet = (ViewState["PP_TicketAnalyzer_DataSet"] as DataTable);
            //    PP_TicketAnalyzer_DataSet.DefaultView.Sort = "" + sortExpr.FieldName + " " + varDataSetSort + "";
            //    PP_TicketAnalyzer_DataSet.AcceptChanges();
            //    PP_TicketAnalyzer_DataSet = PP_TicketAnalyzer_DataSet.DefaultView.ToTable();
            //    ViewState["PP_TicketAnalyzer_DataSet"] = PP_TicketAnalyzer_DataSet;
            //}

            e.Item.OwnerTableView.SortExpressions.AddSortExpression(sortExpr);
            grdPriceList.Rebind();
        }


        protected void grdUnits_Product_ItemCommand(object sender, GridCommandEventArgs e)
        {
            try
            {
                switch (e.CommandName)
                {
                    case RadGrid.ExportToExcelCommandName:
                        //grdUnits_Product.PageSize = grdUnits_Product.MasterTableView.VirtualItemCount;
                        grdUnits_Product.ExportSettings.ExportOnlyData = true;
                        grdUnits_Product.ExportSettings.IgnorePaging = true;
                        grdUnits_Product.ExportSettings.OpenInNewWindow = true;
                        grdUnits_Product.MasterTableView.ExportToExcel();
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
        protected void grdUnits_Product_CustomAggregate(object sender, GridCustomAggregateEventArgs e)
        {
        }
        protected void grdUnits_Product_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Export"]) == false)
            {
                for (int i = 0; i < grdUnits_Product.Items.Count; i++)
                {
                    foreach (GridColumn col in grdUnits_Product.Columns)
                    {
                        if (col.Visible)
                        {
                            if (grdUnits_Product.Items[i][col.UniqueName].Text == "&nbsp;" && col.UniqueName != "LastFollowUpDate")
                            {
                                grdUnits_Product.Items[i][col.UniqueName].Text = "0";
                            }
                            else if (col.DataType == typeof(System.Decimal))
                            {
                                grdUnits_Product.Items[i][col.UniqueName].Text = Convert.ToDouble(grdUnits_Product.Items[i][col.UniqueName].Text).ToString();
                            }
                        }
                    }
                }
            }
            ViewState["Export"] = true;
        }
        protected void grdUnits_Product_SortCommand(object source, Telerik.Web.UI.GridSortCommandEventArgs e)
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
            grdUnits_Product.Rebind();
        }
        protected void grdUnits_Product_ItemDataBound(object sender, GridItemEventArgs e)
        {

        }
        protected void grdUnits_Product_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdUnits_Product.DataSource = (Session["CustomerAnalysis"] as DataSet).Tables[0];
            }
        }
        protected void grdUnits_Product_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            grdUnits_Product.Rebind();
        }

        protected void grdUnits_ProductGroup_ItemCommand(object sender, GridCommandEventArgs e)
        {
            try
            {
                switch (e.CommandName)
                {
                    case RadGrid.ExportToExcelCommandName:
                        //grdUnits_ProductGroup.PageSize = grdUnits_ProductGroup.MasterTableView.VirtualItemCount;
                        grdUnits_ProductGroup.ExportSettings.ExportOnlyData = true;
                        grdUnits_ProductGroup.ExportSettings.IgnorePaging = true;
                        grdUnits_ProductGroup.ExportSettings.OpenInNewWindow = true;
                        grdUnits_ProductGroup.MasterTableView.ExportToExcel();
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
        protected void grdUnits_ProductGroup_CustomAggregate(object sender, GridCustomAggregateEventArgs e)
        {
        }
        protected void grdUnits_ProductGroup_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Export"]) == false)
            {
                for (int i = 0; i < grdUnits_ProductGroup.Items.Count; i++)
                {
                    foreach (GridColumn col in grdUnits_ProductGroup.Columns)
                    {
                        if (grdUnits_ProductGroup.Items[i][col.UniqueName].Text == "&nbsp;" && col.UniqueName != "LastFollowUpDate")
                        {
                            grdUnits_ProductGroup.Items[i][col.UniqueName].Text = "0";
                        }
                        else if (col.DataType == typeof(System.Decimal))
                        {
                            grdUnits_ProductGroup.Items[i][col.UniqueName].Text = Convert.ToDouble(grdUnits_ProductGroup.Items[i][col.UniqueName].Text).ToString();
                        }
                    }
                }
            }
            ViewState["Export"] = true;
        }
        protected void grdUnits_ProductGroup_SortCommand(object source, Telerik.Web.UI.GridSortCommandEventArgs e)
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
            grdUnits_ProductGroup.Rebind();
        }
        protected void grdUnits_ProductGroup_ItemDataBound(object sender, GridItemEventArgs e)
        {

        }
        protected void grdUnits_ProductGroup_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdUnits_ProductGroup.DataSource = (Session["CustomerAnalysis"] as DataSet).Tables[0];
            }
        }
        protected void grdUnits_ProductGroup_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            grdUnits_ProductGroup.Rebind();
        }


        protected void grdUnits_ProductCategory_ItemCommand(object sender, GridCommandEventArgs e)
        {
            try
            {
                switch (e.CommandName)
                {
                    case RadGrid.ExportToExcelCommandName:
                        //grdUnits_ProductCategory.PageSize = grdUnits_ProductCategory.MasterTableView.VirtualItemCount;
                        grdUnits_ProductCategory.ExportSettings.ExportOnlyData = true;
                        grdUnits_ProductCategory.ExportSettings.IgnorePaging = true;
                        grdUnits_ProductCategory.ExportSettings.OpenInNewWindow = true;
                        grdUnits_ProductCategory.MasterTableView.ExportToExcel();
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
        protected void grdUnits_ProductCategory_CustomAggregate(object sender, GridCustomAggregateEventArgs e)
        {
        }
        protected void grdUnits_ProductCategory_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Export"]) == false)
            {
                for (int i = 0; i < grdUnits_ProductCategory.Items.Count; i++)
                {
                    foreach (GridColumn col in grdUnits_ProductCategory.Columns)
                    {
                        if (grdUnits_ProductCategory.Items[i][col.UniqueName].Text == "&nbsp;" && col.UniqueName != "LastFollowUpDate")
                        {
                            grdUnits_ProductCategory.Items[i][col.UniqueName].Text = "0";
                        }
                        else if (col.DataType == typeof(System.Decimal))
                        {
                            grdUnits_ProductCategory.Items[i][col.UniqueName].Text = Convert.ToDouble(grdUnits_ProductCategory.Items[i][col.UniqueName].Text).ToString();
                        }
                    }
                }
            }
            ViewState["Export"] = true;
        }
        protected void grdUnits_ProductCategory_SortCommand(object source, Telerik.Web.UI.GridSortCommandEventArgs e)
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
            grdUnits_ProductCategory.Rebind();
        }
        protected void grdUnits_ProductCategory_ItemDataBound(object sender, GridItemEventArgs e)
        {

        }
        protected void grdUnits_ProductCategory_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdUnits_ProductCategory.DataSource = (Session["CustomerAnalysis"] as DataSet).Tables[0];
            }
        }
        protected void grdUnits_ProductCategory_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            grdUnits_ProductCategory.Rebind();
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
                            if (grdTurnOver.Items[i][col.UniqueName].Text == "&nbsp;" && col.UniqueName != "LastFollowUpDate")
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
            if (Session["CustomerAnalysis"] != null)
            {
                if (e.Item is GridEditableItem)
                {
                    GridEditableItem item = (GridEditableItem)e.Item;
                    System.Web.UI.WebControls.Image ImgVariance1 = (item["Variance1"].FindControl("ImgVariance1") as System.Web.UI.WebControls.Image);
                    System.Web.UI.WebControls.Image ImgVariance2 = (item["Variance2"].FindControl("ImgVariance2") as System.Web.UI.WebControls.Image);
                    System.Web.UI.WebControls.Image ImgVariance3 = (item["Variance3"].FindControl("ImgVariance3") as System.Web.UI.WebControls.Image);
                    System.Web.UI.WebControls.Image ImgVariance4 = (item["Variance4"].FindControl("ImgVariance4") as System.Web.UI.WebControls.Image);
                    System.Web.UI.WebControls.Image ImgThisMonthVariation = (item["ThisMonthVariation"].FindControl("ImgThisMonthVariation") as System.Web.UI.WebControls.Image);
                    
                    if (ImgVariance1 != null)
                    {
                        if (Convert.ToDecimal((item["Variance1"].FindControl("lblVariance1") as Label).Text) > 0 && Convert.ToDecimal((item["Variance1"].FindControl("lblVariance1") as Label).Text) <= 5)
                        {
                            ImgVariance1.ImageUrl = "~/Image/Profit_10.png";
                        }
                        else if (Convert.ToDecimal((item["Variance1"].FindControl("lblVariance1") as Label).Text) > 5)
                        {
                            ImgVariance1.ImageUrl = "~/Image/Profit.png";
                        }
                        else if (Convert.ToDecimal((item["Variance1"].FindControl("lblVariance1") as Label).Text) < -5)
                        {
                            ImgVariance1.ImageUrl = "~/Image/DownwardArrow.png";
                        }
                        else if (Convert.ToDecimal((item["Variance1"].FindControl("lblVariance1") as Label).Text) < 0 && Convert.ToDecimal((item["Variance1"].FindControl("lblVariance1") as Label).Text) > -5)
                        {
                            ImgVariance1.ImageUrl = "~/Image/Loss_10.png";
                        }
                        else if (Convert.ToDecimal((item["Variance1"].FindControl("lblVariance1") as Label).Text) == 0)
                        {
                            ImgVariance1.ImageUrl = "";
                        }
                    }

                    if (ImgVariance2 != null)
                    {
                        if (Convert.ToDecimal((item["Variance2"].FindControl("lblVariance2") as Label).Text) > 0 && Convert.ToDecimal((item["Variance2"].FindControl("lblVariance2") as Label).Text) <= 5)
                        {
                            ImgVariance2.ImageUrl = "~/Image/Profit_10.png";
                        }
                        else if (Convert.ToDecimal((item["Variance2"].FindControl("lblVariance2") as Label).Text) > 5)
                        {
                            ImgVariance2.ImageUrl = "~/Image/Profit.png";
                        }
                        else if (Convert.ToDecimal((item["Variance2"].FindControl("lblVariance2") as Label).Text) < -5)
                        {
                            ImgVariance2.ImageUrl = "~/Image/DownwardArrow.png";
                        }
                        else if (Convert.ToDecimal((item["Variance2"].FindControl("lblVariance2") as Label).Text) < 0 && Convert.ToDecimal((item["Variance2"].FindControl("lblVariance2") as Label).Text) > -5)
                        {
                            ImgVariance2.ImageUrl = "~/Image/Loss_10.png";
                        }
                        else if (Convert.ToDecimal((item["Variance2"].FindControl("lblVariance2") as Label).Text) == 0)
                        {
                            ImgVariance2.ImageUrl = "";
                        }
                    }

                    if (ImgVariance3 != null)
                    {
                        if (Convert.ToDecimal((item["Variance3"].FindControl("lblVariance3") as Label).Text) > 0 && Convert.ToDecimal((item["Variance3"].FindControl("lblVariance3") as Label).Text) <= 5)
                        {
                            ImgVariance3.ImageUrl = "~/Image/Profit_10.png";
                        }
                        else if (Convert.ToDecimal((item["Variance3"].FindControl("lblVariance3") as Label).Text) > 5)
                        {
                            ImgVariance3.ImageUrl = "~/Image/Profit.png";
                        }
                        else if (Convert.ToDecimal((item["Variance3"].FindControl("lblVariance3") as Label).Text) < -5)
                        {
                            ImgVariance3.ImageUrl = "~/Image/DownwardArrow.png";
                        }
                        else if (Convert.ToDecimal((item["Variance3"].FindControl("lblVariance3") as Label).Text) < 0 && Convert.ToDecimal((item["Variance3"].FindControl("lblVariance3") as Label).Text) > -5)
                        {
                            ImgVariance3.ImageUrl = "~/Image/Loss_10.png";
                        }
                        else if (Convert.ToDecimal((item["Variance3"].FindControl("lblVariance3") as Label).Text) == 0)
                        {
                            ImgVariance3.ImageUrl = "";
                        }
                    }

                    if (ImgVariance4 != null)
                    {
                        if (Convert.ToDecimal((item["Variance4"].FindControl("lblVariance4") as Label).Text) > 0 && Convert.ToDecimal((item["Variance4"].FindControl("lblVariance4") as Label).Text) < 5)
                        {
                            ImgVariance4.ImageUrl = "~/Image/Profit_10.png";
                        }
                        else if (Convert.ToDecimal((item["Variance4"].FindControl("lblVariance4") as Label).Text) > 5)
                        {
                            ImgVariance4.ImageUrl = "~/Image/Profit.png";
                        }
                        else if (Convert.ToDecimal((item["Variance4"].FindControl("lblVariance4") as Label).Text) < -5)
                        {
                            ImgVariance4.ImageUrl = "~/Image/DownwardArrow.png";
                        }
                        else if (Convert.ToDecimal((item["Variance4"].FindControl("lblVariance4") as Label).Text) < 0 && Convert.ToDecimal((item["Variance4"].FindControl("lblVariance4") as Label).Text) > -5)
                        {
                            ImgVariance4.ImageUrl = "~/Image/Loss_10.png";
                        }
                        else if (Convert.ToDecimal((item["Variance4"].FindControl("lblVariance4") as Label).Text) == 0)
                        {
                            ImgVariance4.ImageUrl = "";
                        }
                    }

                    if (ImgThisMonthVariation != null)
                    {
                        if (Convert.ToDecimal((item["ThisMonthVariation"].FindControl("lblThisMonthVariation") as Label).Text) > 0 && Convert.ToDecimal((item["ThisMonthVariation"].FindControl("lblThisMonthVariation") as Label).Text) <= 5)
                        {
                            ImgThisMonthVariation.ImageUrl = "~/Image/Profit_10.png";
                        }
                        else if (Convert.ToDecimal((item["ThisMonthVariation"].FindControl("lblThisMonthVariation") as Label).Text) > 5)
                        {
                            ImgThisMonthVariation.ImageUrl = "~/Image/Profit.png";
                        }
                        else if (Convert.ToDecimal((item["ThisMonthVariation"].FindControl("lblThisMonthVariation") as Label).Text) < -5)
                        {
                            ImgThisMonthVariation.ImageUrl = "~/Image/DownwardArrow.png";
                        }
                        else if (Convert.ToDecimal((item["ThisMonthVariation"].FindControl("lblThisMonthVariation") as Label).Text) < 0 && Convert.ToDecimal((item["ThisMonthVariation"].FindControl("lblThisMonthVariation") as Label).Text) > -5)
                        {
                            ImgThisMonthVariation.ImageUrl = "~/Image/Loss_10.png";
                        }
                        else if (Convert.ToDecimal((item["ThisMonthVariation"].FindControl("lblThisMonthVariation") as Label).Text) == 0)
                        {
                            ImgThisMonthVariation.ImageUrl = "";
                        }
                    }
                }
            }
        }
        protected void grdTurnOver_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdTurnOver.DataSource = (Session["CustomerAnalysis"] as DataSet).Tables[0];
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
            Code.HeaderStyle.Width = System.Web.UI.WebControls.Unit.Pixel(90);

            GridBoundColumn Customer = new GridBoundColumn();
            grdTurnOver.MasterTableView.Columns.Add(Customer);
            Customer.HeaderText = "Customer";
            Customer.UniqueName = "Customer";
            Customer.DataField = "Customer";
            Customer.HeaderStyle.Font.Bold = true;
            Customer.HeaderStyle.Width = System.Web.UI.WebControls.Unit.Pixel(170);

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
            Jan.HeaderStyle.Width = System.Web.UI.WebControls.Unit.Pixel(70);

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
            Feb.HeaderStyle.Width = System.Web.UI.WebControls.Unit.Pixel(50);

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
            Mar.HeaderStyle.Width = System.Web.UI.WebControls.Unit.Pixel(50);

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
            Apr.HeaderStyle.Width = System.Web.UI.WebControls.Unit.Pixel(50);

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
            May.HeaderStyle.Width = System.Web.UI.WebControls.Unit.Pixel(50);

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
            Jun.HeaderStyle.Width = System.Web.UI.WebControls.Unit.Pixel(50);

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
            Jul.HeaderStyle.Width = System.Web.UI.WebControls.Unit.Pixel(80);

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
            Aug.HeaderStyle.Width = System.Web.UI.WebControls.Unit.Pixel(50);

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
            Sep.HeaderStyle.Width = System.Web.UI.WebControls.Unit.Pixel(50);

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
            Oct.HeaderStyle.Width = System.Web.UI.WebControls.Unit.Pixel(50);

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
            Nov.HeaderStyle.Width = System.Web.UI.WebControls.Unit.Pixel(50);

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
            Dec.HeaderStyle.Width = System.Web.UI.WebControls.Unit.Pixel(50);

            GridBoundColumn Week1 = new GridBoundColumn();
            grdTurnOver.MasterTableView.Columns.Add(Week1);
            Week1.HeaderText = "week 1";
            Week1.UniqueName = "week 1";
            Week1.DataField = "week 1";
            Week1.ItemStyle.VerticalAlign = VerticalAlign.Top;
            Week1.ItemStyle.HorizontalAlign = HorizontalAlign.Right;
            Week1.Aggregate = GridAggregateFunction.Sum;
            Week1.FooterText = "Total:";
            Week1.FooterStyle.HorizontalAlign = HorizontalAlign.Right;
            Week1.DataFormatString = "{0:f2}";
            Week1.HeaderStyle.Font.Bold = true;
            Week1.DataType = typeof(System.Decimal);
            Week1.HeaderStyle.Width = System.Web.UI.WebControls.Unit.Pixel(70);

            GridBoundColumn Week2 = new GridBoundColumn();
            grdTurnOver.MasterTableView.Columns.Add(Week2);
            Week2.HeaderText = "week 2";
            Week2.UniqueName = "week 2";
            Week2.DataField = "week 2";
            Week2.ItemStyle.VerticalAlign = VerticalAlign.Top;
            Week2.ItemStyle.HorizontalAlign = HorizontalAlign.Right;
            Week2.Aggregate = GridAggregateFunction.Sum;
            Week2.FooterText = "Total:";
            Week2.FooterStyle.HorizontalAlign = HorizontalAlign.Right;
            Week2.DataFormatString = "{0:f2}";
            Week2.HeaderStyle.Font.Bold = true;
            Week2.DataType = typeof(System.Decimal);
            Week2.HeaderStyle.Width = System.Web.UI.WebControls.Unit.Pixel(70);


            GridBoundColumn Week3 = new GridBoundColumn();
            grdTurnOver.MasterTableView.Columns.Add(Week3);
            Week3.HeaderText = "week 3";
            Week3.UniqueName = "week 3";
            Week3.DataField = "week 3";
            Week3.ItemStyle.VerticalAlign = VerticalAlign.Top;
            Week3.ItemStyle.HorizontalAlign = HorizontalAlign.Right;
            Week3.Aggregate = GridAggregateFunction.Sum;
            Week3.FooterText = "Total:";
            Week3.FooterStyle.HorizontalAlign = HorizontalAlign.Right;
            Week3.DataFormatString = "{0:f2}";
            Week3.HeaderStyle.Font.Bold = true;
            Week3.DataType = typeof(System.Decimal);
            Week3.HeaderStyle.Width = System.Web.UI.WebControls.Unit.Pixel(70);

            GridBoundColumn Week4 = new GridBoundColumn();
            grdTurnOver.MasterTableView.Columns.Add(Week4);
            Week4.HeaderText = "week 4";
            Week4.UniqueName = "week 4";
            Week4.DataField = "week 4";
            Week4.ItemStyle.VerticalAlign = VerticalAlign.Top;
            Week4.ItemStyle.HorizontalAlign = HorizontalAlign.Right;
            Week4.Aggregate = GridAggregateFunction.Sum;
            Week4.FooterText = "Total:";
            Week4.FooterStyle.HorizontalAlign = HorizontalAlign.Right;
            Week4.DataFormatString = "{0:f2}";
            Week4.HeaderStyle.Font.Bold = true;
            Week4.DataType = typeof(System.Decimal);
            Week4.HeaderStyle.Width = System.Web.UI.WebControls.Unit.Pixel(70);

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
            WeekTotal.HeaderStyle.Width = System.Web.UI.WebControls.Unit.Pixel(70);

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
            Total.HeaderStyle.Width = System.Web.UI.WebControls.Unit.Pixel(70);

            GridBoundColumn Currency = new GridBoundColumn();
            grdTurnOver.MasterTableView.Columns.Add(Currency);
            Currency.HeaderText = "Currency";
            Currency.UniqueName = "Currency";
            Currency.DataField = "Currency";
            Currency.HeaderStyle.Font.Bold = true;
            Currency.HeaderStyle.Width = System.Web.UI.WebControls.Unit.Pixel(70);

            /*grdTurnOver.MasterTableView.RenderColumns[6].OrderIndex = 27;
            grdTurnOver.MasterTableView.RenderColumns[5].OrderIndex = 27;
            grdTurnOver.MasterTableView.RenderColumns[4].OrderIndex = 27;
            grdTurnOver.MasterTableView.RenderColumns[3].OrderIndex = 27;*/
        }

        private void SetGridColumnsForProduct_Units()
        {
            GridBoundColumn Code = new GridBoundColumn();
            grdUnits_Product.MasterTableView.Columns.Add(Code);
            Code.HeaderText = "Code";
            Code.UniqueName = "Code";
            Code.DataField = "Code";
            Code.HeaderStyle.Font.Bold = true;
            Code.HeaderStyle.Width = System.Web.UI.WebControls.Unit.Pixel(50);

            GridBoundColumn Customer = new GridBoundColumn();
            grdUnits_Product.MasterTableView.Columns.Add(Customer);
            Customer.HeaderText = "Customer";
            Customer.UniqueName = "Customer";
            Customer.DataField = "Customer";
            Customer.HeaderStyle.Font.Bold = true;
            Customer.HeaderStyle.Width = System.Web.UI.WebControls.Unit.Pixel(150);

            GridBoundColumn Month = new GridBoundColumn();
            grdUnits_Product.MasterTableView.Columns.Add(Month);
            Month.HeaderText = "Month";
            Month.UniqueName = "Month";
            Month.DataField = "Month";
            Month.HeaderStyle.Font.Bold = true;
            Month.HeaderStyle.Width = System.Web.UI.WebControls.Unit.Pixel(50);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbProduct, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            for (int i = 1; i < cmbProduct.Items.Count; i++)
            {
                GridBoundColumn boundColumn = new GridBoundColumn();
                grdUnits_Product.MasterTableView.Columns.Add(boundColumn);
                boundColumn.HeaderText = (cmbProduct.Items[i].FindControl("lblCode") as Label).Text;
                boundColumn.UniqueName = (cmbProduct.Items[i].FindControl("lblCode") as Label).Text;
                boundColumn.DataField = (cmbProduct.Items[i].FindControl("lblCode") as Label).Text;
                boundColumn.HeaderStyle.Font.Bold = true;
                boundColumn.ItemStyle.VerticalAlign = VerticalAlign.Top;
                boundColumn.ItemStyle.HorizontalAlign = HorizontalAlign.Right;
                boundColumn.Aggregate = GridAggregateFunction.Sum;
                boundColumn.FooterText = "Total:";
                boundColumn.FooterStyle.HorizontalAlign = HorizontalAlign.Right;
                boundColumn.DataFormatString = "{0:f2}";
                boundColumn.DataType = typeof(System.Decimal);
                boundColumn.HeaderStyle.Width = System.Web.UI.WebControls.Unit.Pixel(65);
            }
            GridBoundColumn Total = new GridBoundColumn();
            grdUnits_Product.MasterTableView.Columns.Add(Total);
            Total.HeaderText = "Total";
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
            //grdUnits_Product.MasterTableView.Columns.Add(Currency);
            //Currency.HeaderText = "Currency";
            //Currency.UniqueName = "Currency";
            //Currency.DataField = "Currency";
            //Currency.HeaderStyle.Font.Bold = true;
            //Currency.HeaderStyle.Width = System.Web.UI.WebControls.Unit.Pixel(50);

        }
        private void SetGridColumnsForProductGroup_Units()
        {
            GridBoundColumn Code = new GridBoundColumn();
            grdUnits_ProductGroup.MasterTableView.Columns.Add(Code);
            Code.HeaderText = "Code";
            Code.UniqueName = "Code";
            Code.DataField = "Code";
            Code.HeaderStyle.Font.Bold = true;
            Code.HeaderStyle.Width = System.Web.UI.WebControls.Unit.Pixel(50);

            GridBoundColumn Customer = new GridBoundColumn();
            grdUnits_ProductGroup.MasterTableView.Columns.Add(Customer);
            Customer.HeaderText = "Customer";
            Customer.UniqueName = "Customer";
            Customer.DataField = "Customer";
            Customer.HeaderStyle.Font.Bold = true;
            Customer.HeaderStyle.Width = System.Web.UI.WebControls.Unit.Pixel(150);

            GridBoundColumn Month = new GridBoundColumn();
            grdUnits_ProductGroup.MasterTableView.Columns.Add(Month);
            Month.HeaderText = "Month";
            Month.UniqueName = "Month";
            Month.DataField = "Month";
            Month.HeaderStyle.Font.Bold = true;
            Month.HeaderStyle.Width = System.Web.UI.WebControls.Unit.Pixel(50);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbProductGroup, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProductGroup, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            for (int i = 1; i < cmbProductGroup.Items.Count; i++)
            {
                GridBoundColumn boundColumn = new GridBoundColumn();
                grdUnits_ProductGroup.MasterTableView.Columns.Add(boundColumn);
                boundColumn.HeaderText = (cmbProductGroup.Items[i].FindControl("lblCode") as Label).Text;
                boundColumn.UniqueName = (cmbProductGroup.Items[i].FindControl("lblCode") as Label).Text;
                boundColumn.DataField = (cmbProductGroup.Items[i].FindControl("lblCode") as Label).Text;
                boundColumn.HeaderStyle.Font.Bold = true;
                boundColumn.ItemStyle.VerticalAlign = VerticalAlign.Top;
                boundColumn.ItemStyle.HorizontalAlign = HorizontalAlign.Right;
                boundColumn.Aggregate = GridAggregateFunction.Sum;
                boundColumn.FooterText = "Total:";
                boundColumn.FooterStyle.HorizontalAlign = HorizontalAlign.Right;
                boundColumn.DataFormatString = "{0:f2}";
                boundColumn.DataType = typeof(System.Decimal);
                boundColumn.HeaderStyle.Width = System.Web.UI.WebControls.Unit.Pixel(65);
            }
            GridBoundColumn Total = new GridBoundColumn();
            grdUnits_ProductGroup.MasterTableView.Columns.Add(Total);
            Total.HeaderText = "Total";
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
            //grdUnits_ProductGroup.MasterTableView.Columns.Add(Currency);
            //Currency.HeaderText = "Currency";
            //Currency.UniqueName = "Currency";
            //Currency.DataField = "Currency";
            //Currency.HeaderStyle.Font.Bold = true;
            //Currency.HeaderStyle.Width = System.Web.UI.WebControls.Unit.Pixel(50);

        }
        private void SetGridColumnsForProductCategory_Units()
        {
            GridBoundColumn Code = new GridBoundColumn();
            grdUnits_ProductCategory.MasterTableView.Columns.Add(Code);
            Code.HeaderText = "Code";
            Code.UniqueName = "Code";
            Code.DataField = "Code";
            Code.HeaderStyle.Font.Bold = true;
            Code.HeaderStyle.Width = System.Web.UI.WebControls.Unit.Pixel(50);

            GridBoundColumn Customer = new GridBoundColumn();
            grdUnits_ProductCategory.MasterTableView.Columns.Add(Customer);
            Customer.HeaderText = "Customer";
            Customer.UniqueName = "Customer";
            Customer.DataField = "Customer";
            Customer.HeaderStyle.Font.Bold = true;
            Customer.HeaderStyle.Width = System.Web.UI.WebControls.Unit.Pixel(150);

            GridBoundColumn Month = new GridBoundColumn();
            grdUnits_ProductCategory.MasterTableView.Columns.Add(Month);
            Month.HeaderText = "Month";
            Month.UniqueName = "Month";
            Month.DataField = "Month";
            Month.HeaderStyle.Font.Bold = true;
            Month.HeaderStyle.Width = System.Web.UI.WebControls.Unit.Pixel(50);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbProductCategory, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProductCategory, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            for (int i = 1; i < cmbProductCategory.Items.Count; i++)
            {
                GridBoundColumn boundColumn = new GridBoundColumn();
                grdUnits_ProductCategory.MasterTableView.Columns.Add(boundColumn);
                boundColumn.HeaderText = (cmbProductCategory.Items[i].FindControl("lblCode") as Label).Text;
                boundColumn.UniqueName = (cmbProductCategory.Items[i].FindControl("lblCode") as Label).Text;
                boundColumn.DataField = (cmbProductCategory.Items[i].FindControl("lblCode") as Label).Text;
                boundColumn.HeaderStyle.Font.Bold = true;
                boundColumn.ItemStyle.VerticalAlign = VerticalAlign.Top;
                boundColumn.ItemStyle.HorizontalAlign = HorizontalAlign.Right;
                boundColumn.Aggregate = GridAggregateFunction.Sum;
                boundColumn.FooterText = "Total:";
                boundColumn.FooterStyle.HorizontalAlign = HorizontalAlign.Right;
                boundColumn.DataFormatString = "{0:f2}";
                boundColumn.DataType = typeof(System.Decimal);
                boundColumn.HeaderStyle.Width = System.Web.UI.WebControls.Unit.Pixel(65);
            }
            GridBoundColumn Total = new GridBoundColumn();
            grdUnits_ProductCategory.MasterTableView.Columns.Add(Total);
            Total.HeaderText = "Total";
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
            //grdUnits_ProductCategory.MasterTableView.Columns.Add(Currency);
            //Currency.HeaderText = "Currency";
            //Currency.UniqueName = "Currency";
            //Currency.DataField = "Currency";
            //Currency.HeaderStyle.Font.Bold = true;
            //Currency.HeaderStyle.Width = System.Web.UI.WebControls.Unit.Pixel(50);

        }

        private void SetGridColumnsForConsolidated()
        {
            GridBoundColumn Code = new GridBoundColumn();
            grdUnitsConsolidated.MasterTableView.Columns.Add(Code);
            Code.HeaderText = "Code";
            Code.UniqueName = "Code";
            Code.DataField = "Code";
            Code.HeaderStyle.Font.Bold = true;
            Code.DataType = typeof(System.String);
            Code.HeaderStyle.Width = System.Web.UI.WebControls.Unit.Pixel(50);

            GridBoundColumn Customer = new GridBoundColumn();
            grdUnitsConsolidated.MasterTableView.Columns.Add(Customer);
            Customer.HeaderText = "Customer";
            Customer.UniqueName = "Customer";
            Customer.DataField = "Customer";
            Customer.HeaderStyle.Font.Bold = true;
            Customer.DataType = typeof(System.String);
            Customer.HeaderStyle.Width = System.Web.UI.WebControls.Unit.Pixel(150);

            GridBoundColumn Month = new GridBoundColumn();
            grdUnitsConsolidated.MasterTableView.Columns.Add(Month);
            Month.HeaderText = "Month";
            Month.UniqueName = "Month";
            Month.DataField = "Month";
            Month.HeaderStyle.Font.Bold = true;
            Month.DataType = typeof(System.String);
            Month.HeaderStyle.Width = System.Web.UI.WebControls.Unit.Pixel(50);

            GridBoundColumn Redo = new GridBoundColumn();
            grdUnitsConsolidated.MasterTableView.Columns.Add(Redo);
            Redo.HeaderText = "Redo%";
            Redo.UniqueName = "Redo#";
            Redo.DataField = "Redo%";
            Redo.HeaderStyle.Font.Bold = true;
            Redo.DataType = typeof(System.String);
            Redo.HeaderStyle.Width = System.Web.UI.WebControls.Unit.Pixel(50);

            GridBoundColumn TS = new GridBoundColumn();
            grdUnitsConsolidated.MasterTableView.Columns.Add(TS);
            TS.HeaderText = "Total Sale";
            TS.UniqueName = "Total Sale";
            TS.DataField = "Total Sale";
            TS.HeaderStyle.Font.Bold = true;
            TS.Aggregate = GridAggregateFunction.Sum;
            TS.FooterText = " ";
            TS.FooterStyle.HorizontalAlign = HorizontalAlign.Right;
            TS.DataFormatString = "{0:f2}";
            TS.DataType = typeof(System.String);
            TS.HeaderStyle.Width = System.Web.UI.WebControls.Unit.Pixel(50);

            GridBoundColumn TU = new GridBoundColumn();
            grdUnitsConsolidated.MasterTableView.Columns.Add(TU);
            TU.HeaderText = "Total Units";
            TU.UniqueName = "Total Units";
            TU.DataField = "Total Units";
            TU.HeaderStyle.Font.Bold = true;
            TU.Aggregate = GridAggregateFunction.Sum;
            TU.FooterText = " ";
            TU.FooterStyle.HorizontalAlign = HorizontalAlign.Right;
            TU.DataFormatString = "{0:f2}";
            TU.DataType = typeof(System.String);
            TU.HeaderStyle.Width = System.Web.UI.WebControls.Unit.Pixel(50);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbProduct, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            for (int i = 1; i < cmbProduct.Items.Count; i++)
            {
                if ((cmbProduct.Items[i].FindControl("lblCode") as Label).Text != "1002" &&
                (cmbProduct.Items[i].FindControl("lblCode") as Label).Text != "5YWULTR**" &&
                (cmbProduct.Items[i].FindControl("lblCode") as Label).Text != "a" &&
                (cmbProduct.Items[i].FindControl("lblCode") as Label).Text != "LAVA**" &&
                (cmbProduct.Items[i].FindControl("lblCode") as Label).Text != "MRBP" &&
                (cmbProduct.Items[i].FindControl("lblCode") as Label).Text != "TT" &&
                (cmbProduct.Items[i].FindControl("lblCode") as Label).Text != "OK"
                    )
                {
                    GridBoundColumn boundColumn_PU = new GridBoundColumn();
                    grdUnitsConsolidated.MasterTableView.Columns.Add(boundColumn_PU);
                    boundColumn_PU.HeaderText = (cmbProduct.Items[i].FindControl("lblCode") as Label).Text + "_PU";
                    boundColumn_PU.UniqueName = (cmbProduct.Items[i].FindControl("lblCode") as Label).Text + "_PU";
                    boundColumn_PU.DataField = (cmbProduct.Items[i].FindControl("lblCode") as Label).Text + "_PU";
                    boundColumn_PU.HeaderStyle.Font.Bold = true;
                    boundColumn_PU.ItemStyle.VerticalAlign = VerticalAlign.Top;
                    boundColumn_PU.ItemStyle.HorizontalAlign = HorizontalAlign.Right;
                    boundColumn_PU.Aggregate = GridAggregateFunction.Sum;
                    boundColumn_PU.FooterText = " ";
                    boundColumn_PU.FooterStyle.HorizontalAlign = HorizontalAlign.Right;
                    //boundColumn_PU.DataFormatString = "{0:f2}";
                    boundColumn_PU.DataType = typeof(System.String);
                    boundColumn_PU.HeaderStyle.Width = System.Web.UI.WebControls.Unit.Pixel(100);

                    GridBoundColumn boundColumn_PP = new GridBoundColumn();
                    grdUnitsConsolidated.MasterTableView.Columns.Add(boundColumn_PP);
                    boundColumn_PP.HeaderText = (cmbProduct.Items[i].FindControl("lblCode") as Label).Text + "_PP";
                    boundColumn_PP.UniqueName = (cmbProduct.Items[i].FindControl("lblCode") as Label).Text + "_PP";
                    boundColumn_PP.DataField = (cmbProduct.Items[i].FindControl("lblCode") as Label).Text + "_PP";
                    boundColumn_PP.HeaderStyle.Font.Bold = true;
                    boundColumn_PP.ItemStyle.VerticalAlign = VerticalAlign.Top;
                    boundColumn_PP.ItemStyle.HorizontalAlign = HorizontalAlign.Right;
                    boundColumn_PP.Aggregate = GridAggregateFunction.Sum;
                    boundColumn_PP.FooterText = " ";
                    boundColumn_PP.FooterStyle.HorizontalAlign = HorizontalAlign.Right;
                    //boundColumn_PP.DataFormatString = "{0:f2}";
                    boundColumn_PP.DataType = typeof(System.String);
                    boundColumn_PP.HeaderStyle.Width = System.Web.UI.WebControls.Unit.Pixel(100);

                    GridBoundColumn boundColumn_PS = new GridBoundColumn();
                    grdUnitsConsolidated.MasterTableView.Columns.Add(boundColumn_PS);
                    boundColumn_PS.HeaderText = (cmbProduct.Items[i].FindControl("lblCode") as Label).Text + "_PS";
                    boundColumn_PS.UniqueName = (cmbProduct.Items[i].FindControl("lblCode") as Label).Text + "_PS";
                    boundColumn_PS.DataField = (cmbProduct.Items[i].FindControl("lblCode") as Label).Text + "_PS";
                    boundColumn_PS.HeaderStyle.Font.Bold = true;
                    boundColumn_PS.ItemStyle.VerticalAlign = VerticalAlign.Top;
                    boundColumn_PS.ItemStyle.HorizontalAlign = HorizontalAlign.Right;
                    boundColumn_PS.Aggregate = GridAggregateFunction.Sum;
                    boundColumn_PS.FooterText = " ";
                    boundColumn_PS.FooterStyle.HorizontalAlign = HorizontalAlign.Right;
                    // boundColumn_PS.DataFormatString = "{0:f2}";
                    boundColumn_PS.DataType = typeof(System.String);
                    boundColumn_PS.HeaderStyle.Width = System.Web.UI.WebControls.Unit.Pixel(100);

                    GridBoundColumn boundColumn_PR = new GridBoundColumn();
                    grdUnitsConsolidated.MasterTableView.Columns.Add(boundColumn_PR);
                    boundColumn_PR.HeaderText = (cmbProduct.Items[i].FindControl("lblCode") as Label).Text + "_PR";
                    boundColumn_PR.UniqueName = (cmbProduct.Items[i].FindControl("lblCode") as Label).Text + "_PR";
                    boundColumn_PR.DataField = (cmbProduct.Items[i].FindControl("lblCode") as Label).Text + "_PR";
                    boundColumn_PR.HeaderStyle.Font.Bold = true;
                    boundColumn_PR.ItemStyle.VerticalAlign = VerticalAlign.Top;
                    boundColumn_PR.ItemStyle.HorizontalAlign = HorizontalAlign.Right;
                    boundColumn_PR.Aggregate = GridAggregateFunction.Sum;
                    boundColumn_PR.FooterText = " ";
                    boundColumn_PR.FooterStyle.HorizontalAlign = HorizontalAlign.Right;
                    // boundColumn_PR.DataFormatString = "{0:f2}";
                    boundColumn_PR.DataType = typeof(System.String);
                    boundColumn_PR.HeaderStyle.Width = System.Web.UI.WebControls.Unit.Pixel(100);
                }
            }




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

        private void SetGridColumnsForPriceList()
        {
            GridBoundColumn Code = new GridBoundColumn();
            grdPriceList.MasterTableView.Columns.Add(Code);
            Code.HeaderText = "Code";
            Code.UniqueName = "Code";
            Code.DataField = "Code";
            Code.HeaderStyle.Font.Bold = true;
            Code.HeaderStyle.Width = System.Web.UI.WebControls.Unit.Pixel(50);

            GridBoundColumn Customer = new GridBoundColumn();
            grdPriceList.MasterTableView.Columns.Add(Customer);
            Customer.HeaderText = "Customer";
            Customer.UniqueName = "Customer";
            Customer.DataField = "Customer";
            Customer.HeaderStyle.Font.Bold = true;
            Customer.HeaderStyle.Width = System.Web.UI.WebControls.Unit.Pixel(150);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbProduct, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            for (int i = 1; i < cmbProduct.Items.Count; i++)
            {
                GridBoundColumn boundColumn = new GridBoundColumn();
                grdPriceList.MasterTableView.Columns.Add(boundColumn);
                boundColumn.HeaderText = (cmbProduct.Items[i].FindControl("lblCode") as Label).Text;
                boundColumn.UniqueName = (cmbProduct.Items[i].FindControl("lblCode") as Label).Text;
                boundColumn.DataField = (cmbProduct.Items[i].FindControl("lblCode") as Label).Text;
                boundColumn.HeaderStyle.Font.Bold = true;
                boundColumn.ItemStyle.VerticalAlign = VerticalAlign.Top;
                boundColumn.ItemStyle.HorizontalAlign = HorizontalAlign.Right;
                boundColumn.DataFormatString = "{0:f2}";
                boundColumn.DataType = typeof(System.Decimal);
                boundColumn.HeaderStyle.Width = System.Web.UI.WebControls.Unit.Pixel(65);
            }


            GridBoundColumn Currency = new GridBoundColumn();
            grdPriceList.MasterTableView.Columns.Add(Currency);
            Currency.HeaderText = "Currency";
            Currency.UniqueName = "Currency";
            Currency.DataField = "Currency";
            Currency.HeaderStyle.Font.Bold = true;
            Currency.HeaderStyle.Width = System.Web.UI.WebControls.Unit.Pixel(50);

        }



        protected void grdUnitsConsolidated_ColumnCreating(object sender, GridColumnCreatingEventArgs e)
        {

        }
        protected void grdUnitsConsolidated_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            grdUnitsConsolidated.Rebind();
        }
        protected void grdUnitsConsolidated_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdUnitsConsolidated.DataSource = (Session["CustomerAnalysis"] as DataSet).Tables[0];
            }
        }

        protected void lnkbtnviewAttempt_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            byte varTypeOfReportID = Convert.ToByte(cmbReportType.SelectedValue);
            byte varHeaderTypeID = Convert.ToByte(cmbHeader.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbHeader.SelectedValue);
            string varCustomerCode = (item["Code"].Text).ToString();
            string varMonth = "";
            string varYear = "";
            string varHeaderName = lblScreenInformation.Text;

            if (varTypeOfReportID.ToString() == "1")//Price List
            {
                varMonth = "";
                varYear = "";
            }
            else if (varTypeOfReportID.ToString() == "2") //Units
            {
                varMonth = ((item["Month"].Text).ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item["Month"].Text).ToString());
                varYear = ((item["Year"].Text).ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item["Year"].Text).ToString()); ;
            }
            else if (varTypeOfReportID.ToString() == "3")//Turnover
            {
                varMonth = "";
                varYear = "";
            }
            else if (varTypeOfReportID.ToString() == "4") //Consolidated(Units & Turnover)
            {
                varMonth = ((item["Month"].Text).ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item["Month"].Text).ToString());
                varYear = ((item["Year"].Text).ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item["Year"].Text).ToString()); ;
            }

            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_CustomerAnalysis_New_Attempts(" + varTypeOfReportID + " ,'" + varHeaderTypeID + "','" + varCustomerCode + "','" + varMonth + "','" + varYear + "','" + varHeaderName + "')", true);
        }

        //private Hashtable GroupHeadersText
        //{
        //    get
        //    {
        //        if (ViewState["groups"] == null)
        //        {
        //            ViewState["groups"] = new Hashtable();
        //        }
        //        return (Hashtable)ViewState["groups"];
        //    }
        //    set
        //    {
        //        ViewState["groups"] = value;
        //    }
        //}

        //private void GridHead(GridGroupHeaderItem item)
        //{
        //    string varHeaderText = "";

        //    if (GroupHeadersText.ContainsKey(item.GroupIndex))
        //    {
        //        varHeaderText = GroupHeadersText[item.GroupIndex].ToString();
        //    }
        //    else
        //    {
        //        varHeaderText = item.DataCell.Text;
        //    }
        //    string varTotal = "";
        //    if (varHeaderText != "&nbsp;")
        //    {
        //        if (Session["CustomerAnalysis"] != null)
        //        {
        //            string varItemGroup = varHeaderText.Substring(varHeaderText.IndexOf(">") + 1, varHeaderText.Substring(varHeaderText.IndexOf(">") + 1).Length - "</strong>".Length);
        //            varTotal = (Session["CustomerAnalysis"] as DataSet).Tables[0].Compute("Sum(OpeningValue)", "ItemGroup = '" + varItemGroup + "'").ToString();
        //        }

        //        item.DataCell.Text = item.DataCell.Text + " (<strong>Group Total : " + varTotal + "</strong> )";
        //    }
        //}

        protected void grdUnitsConsolidatedNew_ItemDataBound(object sender, GridItemEventArgs e)
        {
            //if (e.Item is GridGroupHeaderItem)
            //{
            //    GridHead(e.Item as GridGroupHeaderItem);
            //}

            if (e.Item is GridFooterItem)
            {
                GridFooterItem item = (GridFooterItem)e.Item;

                (item["Composite"].FindControl("lblCompositeCSValue") as Label).Text = (Session["CustomerAnalysis"] as DataSet).Tables[0].Compute("Sum(Composite_CS)", "").ToString();
                (item["Composite"].FindControl("lblCompositeCUValue") as Label).Text = (Session["CustomerAnalysis"] as DataSet).Tables[0].Compute("Sum(Composite_CU)", "").ToString();
                (item["Composite"].FindControl("lblCompositeCRValue") as Label).Text = Math.Round(Convert.ToDecimal((Session["CustomerAnalysis"] as DataSet).Tables[0].Compute("Avg(Composite_CR)", "")), 2).ToString();

                (item["E_Max"].FindControl("lblE_MaxCSValue") as Label).Text = (Session["CustomerAnalysis"] as DataSet).Tables[0].Compute("Sum(E_Max_CS)", "").ToString();
                (item["E_Max"].FindControl("lblE_MaxCUValue") as Label).Text = (Session["CustomerAnalysis"] as DataSet).Tables[0].Compute("Sum(E_Max_CU)", "").ToString();
                (item["E_Max"].FindControl("lblE_MaxCRValue") as Label).Text = Math.Round(Convert.ToDecimal((Session["CustomerAnalysis"] as DataSet).Tables[0].Compute("Avg(E_Max_CR)", "")), 2).ToString();

                (item["Full_Metal"].FindControl("lblFull_MetalCSValue") as Label).Text = (Session["CustomerAnalysis"] as DataSet).Tables[0].Compute("Sum(Full_Metal_CS)", "").ToString();
                (item["Full_Metal"].FindControl("lblFull_MetalCUValue") as Label).Text = (Session["CustomerAnalysis"] as DataSet).Tables[0].Compute("Sum(Full_Metal_CU)", "").ToString();
                (item["Full_Metal"].FindControl("lblFull_MetalCRValue") as Label).Text = Math.Round(Convert.ToDecimal((Session["CustomerAnalysis"] as DataSet).Tables[0].Compute("Avg(Full_Metal_CR)", "")), 2).ToString();

                (item["Implant"].FindControl("lblImplantCSValue") as Label).Text = (Session["CustomerAnalysis"] as DataSet).Tables[0].Compute("Sum(Implant_CS)", "").ToString();
                (item["Implant"].FindControl("lblImplantCUValue") as Label).Text = (Session["CustomerAnalysis"] as DataSet).Tables[0].Compute("Sum(Implant_CU)", "").ToString();
                (item["Implant"].FindControl("lblImplantCRValue") as Label).Text = Math.Round(Convert.ToDecimal((Session["CustomerAnalysis"] as DataSet).Tables[0].Compute("Avg(Implant_CR)", "")), 2).ToString();

                (item["INC"].FindControl("lblINCCSValue") as Label).Text = (Session["CustomerAnalysis"] as DataSet).Tables[0].Compute("Sum(INC_CS)", "").ToString();
                (item["INC"].FindControl("lblINCCUValue") as Label).Text = (Session["CustomerAnalysis"] as DataSet).Tables[0].Compute("Sum(INC_CU)", "").ToString();
                (item["INC"].FindControl("lblINCCRValue") as Label).Text = Math.Round(Convert.ToDecimal((Session["CustomerAnalysis"] as DataSet).Tables[0].Compute("Avg(INC_CR)", "")), 2).ToString();

                (item["MLS_PFM_NP"].FindControl("lblMLS_PFM_NPCSValue") as Label).Text = (Session["CustomerAnalysis"] as DataSet).Tables[0].Compute("Sum(MLS_PFM_NP_CS)", "").ToString();
                (item["MLS_PFM_NP"].FindControl("lblMLS_PFM_NPCUValue") as Label).Text = (Session["CustomerAnalysis"] as DataSet).Tables[0].Compute("Sum(MLS_PFM_NP_CU)", "").ToString();
                (item["MLS_PFM_NP"].FindControl("lblMLS_PFM_NPCRValue") as Label).Text = Math.Round(Convert.ToDecimal((Session["CustomerAnalysis"] as DataSet).Tables[0].Compute("Avg(MLS_PFM_NP_CR)", "")), 2).ToString();

                (item["Other"].FindControl("lblOtherCSValue") as Label).Text = (Session["CustomerAnalysis"] as DataSet).Tables[0].Compute("Sum(Other_CS)", "").ToString();
                (item["Other"].FindControl("lblOtherCUValue") as Label).Text = (Session["CustomerAnalysis"] as DataSet).Tables[0].Compute("Sum(Other_CU)", "").ToString();
                (item["Other"].FindControl("lblOtherCRValue") as Label).Text = Math.Round(Convert.ToDecimal((Session["CustomerAnalysis"] as DataSet).Tables[0].Compute("Avg(Other_CR)", "")), 2).ToString();

                (item["PFM_Captek"].FindControl("lblPFM_CaptekCSValue") as Label).Text = (Session["CustomerAnalysis"] as DataSet).Tables[0].Compute("Sum(PFM_Captek_CS)", "").ToString();
                (item["PFM_Captek"].FindControl("lblPFM_CaptekCUValue") as Label).Text = (Session["CustomerAnalysis"] as DataSet).Tables[0].Compute("Sum(PFM_Captek_CU)", "").ToString();
                (item["PFM_Captek"].FindControl("lblPFM_CaptekCRValue") as Label).Text = Math.Round(Convert.ToDecimal((Session["CustomerAnalysis"] as DataSet).Tables[0].Compute("Avg(PFM_Captek_CR)", "")), 2).ToString();

                (item["PFM_Gold"].FindControl("lblPFM_GoldCSValue") as Label).Text = (Session["CustomerAnalysis"] as DataSet).Tables[0].Compute("Sum(PFM_Gold_CS)", "").ToString();
                (item["PFM_Gold"].FindControl("lblPFM_GoldCUValue") as Label).Text = (Session["CustomerAnalysis"] as DataSet).Tables[0].Compute("Sum(PFM_Gold_CU)", "").ToString();
                (item["PFM_Gold"].FindControl("lblPFM_GoldCRValue") as Label).Text = Math.Round(Convert.ToDecimal((Session["CustomerAnalysis"] as DataSet).Tables[0].Compute("Avg(Full_Metal_CR)", "")), 2).ToString();

                (item["PFM_NF"].FindControl("lblPFM_NFCSValue") as Label).Text = (Session["CustomerAnalysis"] as DataSet).Tables[0].Compute("Sum(PFM_NF_CS)", "").ToString();
                (item["PFM_NF"].FindControl("lblPFM_NFCUValue") as Label).Text = (Session["CustomerAnalysis"] as DataSet).Tables[0].Compute("Sum(PFM_NF_CU)", "").ToString();
                (item["PFM_NF"].FindControl("lblPFM_NFCRValue") as Label).Text = Math.Round(Convert.ToDecimal((Session["CustomerAnalysis"] as DataSet).Tables[0].Compute("Avg(PFM_NF_CR)", "")), 2).ToString();

                (item["PFM_NP"].FindControl("lblPFM_NPCSValue") as Label).Text = (Session["CustomerAnalysis"] as DataSet).Tables[0].Compute("Sum(PFM_NP_CS)", "").ToString();
                (item["PFM_NP"].FindControl("lblPFM_NPCUValue") as Label).Text = (Session["CustomerAnalysis"] as DataSet).Tables[0].Compute("Sum(PFM_NP_CU)", "").ToString();
                (item["PFM_NP"].FindControl("lblPFM_NPCRValue") as Label).Text = Math.Round(Convert.ToDecimal((Session["CustomerAnalysis"] as DataSet).Tables[0].Compute("Avg(PFM_NP_CR)", "")), 2).ToString();

                (item["PFM_NP_5YW"].FindControl("lblPFM_NP_5YWCSValue") as Label).Text = (Session["CustomerAnalysis"] as DataSet).Tables[0].Compute("Sum(PFM_NP_5YW_CS)", "").ToString();
                (item["PFM_NP_5YW"].FindControl("lblPFM_NP_5YWCUValue") as Label).Text = (Session["CustomerAnalysis"] as DataSet).Tables[0].Compute("Sum(PFM_NP_5YW_CU)", "").ToString();
                (item["PFM_NP_5YW"].FindControl("lblPFM_NP_5YWCRValue") as Label).Text = Math.Round(Convert.ToDecimal((Session["CustomerAnalysis"] as DataSet).Tables[0].Compute("Avg(PFM_NP_5YW_CR)", "")), 2).ToString();

                (item["Post"].FindControl("lblPostCSValue") as Label).Text = (Session["CustomerAnalysis"] as DataSet).Tables[0].Compute("Sum(Post_CS)", "").ToString();
                (item["Post"].FindControl("lblPostCUValue") as Label).Text = (Session["CustomerAnalysis"] as DataSet).Tables[0].Compute("Sum(Post_CU)", "").ToString();
                (item["Post"].FindControl("lblPostCRValue") as Label).Text = Math.Round(Convert.ToDecimal((Session["CustomerAnalysis"] as DataSet).Tables[0].Compute("Avg(Post_CR)", "")), 2).ToString();

                (item["Removable"].FindControl("lblRemovableCSValue") as Label).Text = (Session["CustomerAnalysis"] as DataSet).Tables[0].Compute("Sum(Removable_CS)", "").ToString();
                (item["Removable"].FindControl("lblRemovableCUValue") as Label).Text = (Session["CustomerAnalysis"] as DataSet).Tables[0].Compute("Sum(Removable_CU)", "").ToString();
                (item["Removable"].FindControl("lblRemovableCRValue") as Label).Text = Math.Round(Convert.ToDecimal((Session["CustomerAnalysis"] as DataSet).Tables[0].Compute("Avg(Removable_CR)", "")), 2).ToString();

                (item["Temporary"].FindControl("lblTemporaryCSValue") as Label).Text = (Session["CustomerAnalysis"] as DataSet).Tables[0].Compute("Sum(Temporary_CS)", "").ToString();
                (item["Temporary"].FindControl("lblTemporaryCUValue") as Label).Text = (Session["CustomerAnalysis"] as DataSet).Tables[0].Compute("Sum(Temporary_CU)", "").ToString();
                (item["Temporary"].FindControl("lblTemporaryCRValue") as Label).Text = Math.Round(Convert.ToDecimal((Session["CustomerAnalysis"] as DataSet).Tables[0].Compute("Avg(Temporary_CR)", "")), 2).ToString();

                (item["Tilite"].FindControl("lblTiliteCSValue") as Label).Text = (Session["CustomerAnalysis"] as DataSet).Tables[0].Compute("Sum(Tilite_CS)", "").ToString();
                (item["Tilite"].FindControl("lblTiliteCUValue") as Label).Text = (Session["CustomerAnalysis"] as DataSet).Tables[0].Compute("Sum(Tilite_CU)", "").ToString();
                (item["Tilite"].FindControl("lblTiliteCRValue") as Label).Text = Math.Round(Convert.ToDecimal((Session["CustomerAnalysis"] as DataSet).Tables[0].Compute("Avg(Tilite_CR)", "")), 2).ToString();

                (item["Zirconia"].FindControl("lblZirconiaCSValue") as Label).Text = (Session["CustomerAnalysis"] as DataSet).Tables[0].Compute("Sum(Zirconia_CS)", "").ToString();
                (item["Zirconia"].FindControl("lblZirconiaCUValue") as Label).Text = (Session["CustomerAnalysis"] as DataSet).Tables[0].Compute("Sum(Zirconia_CU)", "").ToString();
                (item["Zirconia"].FindControl("lblZirconiaCRValue") as Label).Text = Math.Round(Convert.ToDecimal((Session["CustomerAnalysis"] as DataSet).Tables[0].Compute("Avg(Zirconia_CR)", "")), 2).ToString();
            }
        }

        protected void grdUnitsConsolidatedNew_SortCommand(object source, GridSortCommandEventArgs e)
        {

        }

        protected void grdUnitsConsolidatedNew_ItemCommand(object source, GridCommandEventArgs e)
        {

        }

        protected void grdUnitsConsolidatedNew_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            grdUnitsConsolidatedNew.Rebind();
        }

        protected void grdUnitsConsolidatedNew_CustomAggregate(object sender, GridCustomAggregateEventArgs e)
        {

        }

        protected void grdUnitsConsolidatedNew_PreRender(object sender, EventArgs e)
        {

        }

        protected void grdUnitsConsolidatedNew_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdUnitsConsolidatedNew.DataSource = (Session["CustomerAnalysis"] as DataSet).Tables[0];
            }
        }

        protected void lnkbtnPSandPU_Click(object sender, EventArgs e)
        {
            if ((sender as LinkButton).Text == "0")
            {
                ajxmngr.Alert("Nothing to display!");
                return;
            }
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            int varCustomerID = 0;
            int varMonth = 0;
            int varOUID = 0;
            byte varSituationID = 0;
            string varYear = "";
            string varProductCategory = "";

            varCustomerID = Convert.ToInt32((item["CustomerID"]).Text);
            varMonth = Convert.ToInt32((item["MonthSequence"]).Text);
            varYear = (item["Year"]).Text;
            varProductCategory = (sender as LinkButton).ID.Substring(6);
            varProductCategory = varProductCategory.Remove(varProductCategory.Length - 2);
            varOUID = Convert.ToInt32((item["OUID"]).Text);

            if ((sender as LinkButton).ToolTip == "Click to view Amount detail")
            {
                varSituationID = 0;
            }
            else if ((sender as LinkButton).ToolTip == "Click to view Units detail")
            {
                varSituationID = 1;
            }

            DataSet SearchResult = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

            objWS_ProductionPlanning.View_ProductCategoryDetails_Report(BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_CUSTOMERANALYSIS,
                    varOUID,
                    varCustomerID, varMonth, varYear, varProductCategory,
                    varSituationID,
                    out SearchResult);

            grdPCategoryDetails.DataSource = SearchResult.Tables[0];
            grdPCategoryDetails.DataBind();
            tltpPCategoryDetails.Show();

        }

        protected void grdUnits_Product_ItemCreated(object sender, GridItemEventArgs e)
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
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);

                }

            }
            //End
        }

        protected void grdUnits_ProductGroup_ItemCreated(object sender, GridItemEventArgs e)
        {
            //Below code has been added by rupesh on 08-07-2019 to restrict Export to Excel based on User access..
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdUnits_ProductGroup);

            }//end
        }

        protected void grdUnits_ProductCategory_ItemCreated(object sender, GridItemEventArgs e)
        {
            //Below code has been added by rupesh on 08-07-2019 to restrict Export to Excel based on User access..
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdUnits_ProductCategory);

            }//end
        }

        protected void grdTurnOver_ItemCreated(object sender, GridItemEventArgs e)
        {
            //Below code has been added by rupesh on 08-07-2019 to restrict Export to Excel based on User access..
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

            }//end
        }

        protected void grdUnitsConsolidated_ItemCreated(object sender, GridItemEventArgs e)
        {
            //Below code has been added by rupesh on 08-07-2019 to restrict Export to Excel based on User access..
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdUnitsConsolidated);

            }//end
        }

        protected void grdUnitsConsolidatedNew_ItemCreated(object sender, GridItemEventArgs e)
        {
            //Below code has been added by rupesh on 08-07-2019 to restrict Export to Excel based on User access..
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdUnitsConsolidatedNew);

            }//end
        }

        protected void grdPCategoryDetails_ItemCommand(object source, GridCommandEventArgs e)
        {
            //Below code has been added by rupesh on 08-07-2019 to restrict Export to Excel based on User access..
            try
            {
                if (Convert.ToBoolean((ViewState["RPT_PP_CustomerAnalysis"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                {
                    var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel2");
                    BtnExceltoExcel.Visible = false;

                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdUnitsConsolidatedNew);

            }//end
        }
        //protected void lnkbtnCU_Click(object sender, EventArgs e)
        //{
        //    ajxmngr.Alert("Work in Progress");
        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdUnitsConsolidatedNew);
        //}

        //protected void lnkbtnCR_Click(object sender, EventArgs e)
        //{
        //    ajxmngr.Alert("Work in Progress");
        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdUnitsConsolidatedNew);
        //}
    }
}
