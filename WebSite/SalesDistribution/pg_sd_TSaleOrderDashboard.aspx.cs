using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using Telerik.Web.UI;
using Telerik.Web.UI.Grid;
using System.Collections;
using CrystalDecisions.CrystalReports.Engine;
using System.Text;

namespace DentaSoft.SalesDistribution
{
    public partial class pg_sd_TSaleOrderDashboard : System.Web.UI.Page
    {

        #region Varible_Declaration

        const byte pconstDataSet_Table_Customer = 0;
        const byte pconstDataSet_Table_Customer_Detail = 0;


        const string pconst_grdSaleOrderDashboardCustomer_Delete = "Delete";
        const string pconst_grdSaleOrderDashboardCustomer_Edit = "Edit";
        const string pconst_grdSaleOrderDashboardCustomer_Select = "Select";

        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        int pvarDataSet_RowCounter;

        const int pconst_grdSaleOrderDashboardCustomer_ColIndex_Delete = 0;
        const int pconst_grdSaleOrderDashboardCustomer_ColIndex_Edit = 1;
        const int pconst_grdSaleOrderDashboardCustomer_ColIndex_Select = 2;
        DataSet SQL_MyScreenInitialInformation_DataSet_New = new DataSet();
        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                //  BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["SD_TSaleOrderDashboard_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["SD_TSaleOrderDashboard_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], false, false, pnlOperationButton, false);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            //chkShowLessClosingStock.Checked = false;
            //hdfCustomerID.Value = "";
            //txtCustomerCode.Text = "";
            //txtCustomerDescription.Text = "";
            //hdfItemID.Value = "";
            //txtItemCode.Text = "";
            //txtItem.Text = "";
            //hdfEmplyeeID.Value = "";
            //txtEmployeeCode.Text = "";
            //txtEmployee.Text = "";
            //chkShowLessClosingStock.Checked = false;
            //cmbDuration.SelectedValue = "0";
            //optCustomRange.Checked = false;
            //dtpEndingDate.SelectedDate = null;
            //dtpStartingDate.SelectedDate = null;
            //cmbStatus.SelectedValue = "";
            hdfSaleOrderNo.Value = "0";
            hdfSaleOrderRefID.Value = "0";
            txtSaleOrderNo.Text = "";
            dtpSaleOrderDate.SelectedDate = null;
            hdfStatusID.Value = "0";
            lblStatusset.Text = "";
            lblSetIsFromMvc.Text = "";
            cmbStatusset.SelectedValue = "";
            cmbStatusset.Items.Clear();
            // cmbStatusset.ClearSelection();
            // Set_Default_Value_In_Controls();
            try
            {
                //if (Session["PP_TSaleorder_Detail_DataSet"] != null)
                //{
                //    (Session["PP_TSaleorder_Detail_DataSet"] as DataSet).Tables[0].Rows.Clear();
                //    grdSaleOrderDashboardCustomer.DataSource = (Session["PP_TSaleorder_Detail_DataSet"] as DataSet).Tables[0];
                //    grdSaleOrderDashboardCustomer.DataBind();

                //    //grdSaleOrderDashboardCustomer.DataSource = "";
                //    //grdSaleOrderDashboardCustomer.DataBind();
                //}

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleOrderNo);

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }
        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                //Convert.ToInt32(hdfEmplyeeID.Value == "" ? "0" : hdfEmplyeeID.Value),  sales person
                WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    dtpStartingDate.SelectedDate = DateTime.Now.AddDays(-30).Date;
                    dtpEndingDate.SelectedDate = DateTime.Now.Date;
                    btnSave.Enabled = false;
                    //PP_Dashboard_Coupon
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrderDashboard, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["SD_TSaleOrderDashboard_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    //btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    ViewState["Set_Edit_Delete_Column"] = true;
                    Set_Atribute_For_Search_Component_And_Link_Window();
                   
                    //Set_Operation_Button();
                    Set_Default_Value_In_Controls();
                    //if (Convert.ToBoolean((ViewState["Live_Dashboard_MT_BT"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                    //{
                    //    btn.Visible = false;
                    //}
                    //else
                    //{
                    //    btnExports.Visible = true;
                    //}

                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDuration, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_CustomerStatement, objLogin_Information.LoginLanguageID, true);
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder), objLogin_Information.LoginLanguageID, false);
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatusset, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder), objLogin_Information.LoginLanguageID, false);
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStausFalse, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder), objLogin_Information.LoginLanguageID, false);
                    cmbStatus.SelectedValue = Convert.ToString(BL_Common.Common.Enum_Common_Status.All);
                    //btnGetDetails_Click(null, null);
                   
                    //optDuration.Checked = true;
                    //cmbDuration.SelectedIndex = 1;
                    //optDurationOption_CheckedChanged(null, null);
                    

                    if (cmbReportType.SelectedValue == "1")  //Customer Report
                    {
                        ItemReport.Visible = false;
                        BackOrderReport.Visible = false;
                        CustReport.Visible = true;
                    }
                    else if(cmbReportType.SelectedValue == "2") // Item Report
                    {
                        ItemReport.Visible = true;
                        BackOrderReport.Visible = false;
                        CustReport.Visible = false;
                    }
                    else
                    {
                        ItemReport.Visible = false;
                        BackOrderReport.Visible = true;
                        CustReport.Visible = false;
                    }
                    cmbReportType_SelectedIndexChanged(null, null);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                    ViewState["Product_Edit_Row"] = true;
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }
            }
        }
        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                //if (varGridSearchComponent[2] == grdItemInformation.ID)
                //{
                //    if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList))
                //    {
                //        ViewState["SearchComponentButtonClicked"] = true;
                //        GridItemEventArgs e1 = (GridItemEventArgs)Session["AccountDefinationInformationCommon"];
                //        if (objLogin_Information.MultiLanguageSupported == true)
                //        {
                //            txtPriceListCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox), e);
                //        }
                //        else
                //        {
                //            txtPriceListCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceList].Controls[0] as TextBox), e);
                //        }
                //    }

                //    if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem))
                //    {
                //        ViewState["SearchComponentButtonClicked"] = true;
                //        GridItemEventArgs e1 = (GridItemEventArgs)Session["AccountDefinationInformationCommon"];

                //        txtItem_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox), e);
                //    }


                //    if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom))
                //    {
                //        ViewState["SearchComponentButtonClicked"] = true;
                //        GridItemEventArgs e1 = (GridItemEventArgs)Session["AccountDefinationInformationCommon"];
                //        if (objLogin_Information.MultiLanguageSupported == true)
                //        {
                //            txtUOM_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox), e);
                //        }
                //        else
                //        {
                //            txtUOM_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox), e);
                //        }
                //    }

                //    if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info))
                //    {
                //        ViewState["SearchComponentButtonClicked"] = true;
                //        GridItemEventArgs e1 = (GridItemEventArgs)Session["AccountDefinationInformationCommon"];
                //        if (objLogin_Information.MultiLanguageSupported == true)
                //        {
                //            txtCustomerBranchCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_CustomerBranchCode].Controls[0] as TextBox), e);
                //        }
                //        else
                //        {
                //            txtCustomerBranchCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_CustomerBranch].Controls[0] as TextBox), e);
                //        }
                //    }

                //    if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD))
                //    {
                //        ViewState["SearchComponentButtonClicked"] = true;
                //        GridItemEventArgs e1 = (GridItemEventArgs)Session["AccountDefinationInformationCommon"];
                //        if (objLogin_Information.MultiLanguageSupported == true)
                //        {
                //            txtGroupTCDCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_GroupTCDCode].Controls[0] as TextBox), e);
                //        }
                //        else
                //        {
                //            txtGroupTCDCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_GroupTCD].Controls[0] as TextBox), e);
                //        }
                //    }
                //}
                //if (varGridSearchComponent[2] == grdInvoiceTCD.ID)
                //{
                //    if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier))
                //    {

                //        ViewState["SearchComponentButtonClicked"] = true;
                //        GridItemEventArgs e1 = (GridItemEventArgs)Session["grdInvoiceTCD_Row"];
                //        if (objLogin_Information.MultiLanguageSupported == true)
                //        {
                //            txtSupplier_TextChanged(((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_SupplierCode].Controls[0] as TextBox), e);
                //        }
                //        else
                //        {
                //            txtSupplier_TextChanged(((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_Supplier].Controls[0] as TextBox), e);
                //        }
                //    }

                //    if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD))
                //    {
                //        ViewState["SearchComponentButtonClicked"] = true;
                //        GridItemEventArgs e1 = (GridItemEventArgs)Session["grdInvoiceTCD_Row"];
                //        if (objLogin_Information.MultiLanguageSupported == true)
                //        {
                //            txtTCD_TextChanged(((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_TCDCode].Controls[0] as TextBox), e);
                //        }
                //        else
                //        {
                //            txtTCD_TextChanged(((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_TCD].Controls[0] as TextBox), e);
                //        }
                //    }
                //}
            }
        }
        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationunitcode, txtOrganizationunitcode.ID, imgbtnOrganizationunit.ID, "", 0, "");
            // BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice, txtInvoiceNo, txtInvoiceNo.ID, imgbtnInvoiceNo.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode, txtCustomerCode.ID, imgbtnCustomerCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployeeCode, txtEmployeeCode.ID, imgbtnDeliveryBoyEMP.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, txtItemCode, txtItemCode.ID, imgbtnItem.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder, txtSaleOrderNo, txtSaleOrderNo.ID, imgbtnSaleOrderNo.ID, "", 0, "");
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
            }
        }
        protected void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Status_Changed();
            //Set_Focus_To_Next_Control(cmbStatus);

            //Search_Default_UDT();
            //Status_Changed();
        }
        protected void btnGetDetails_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            try
            {
                if (cmbReportType.SelectedValue != "3")  //Back Report
                {

                    if (dtpStartingDate.SelectedDate == null || dtpEndingDate.SelectedDate == null)
                    {
                        ajxmngr.Alert("Please Provide Date Range");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
                        return;
                    }
                }
                else
                {
                    dtpStartingDate.SelectedDate = null;
                    dtpEndingDate.SelectedDate = null;
                }
              
                WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet ds = new DataSet();

                ds = objWS_ProductionPlanning.Get_SD_SalesOrderDashboardData(
                    Session, this.Page, Convert.ToDateTime(dtpStartingDate.SelectedDate==null?objLogin_Information.NullDate: dtpStartingDate.SelectedDate),
                    Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEndingDate.SelectedDate),
                    Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                     Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value),
                      Convert.ToInt32(hdfEmplyeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmplyeeID.Value),
                      Convert.ToInt32(hdfItemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemID.Value),
                       chkShowLessClosingStock.Checked,
                       Convert.ToInt32(cmbReportType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReportType.SelectedValue),
                        Convert.ToInt32(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                       objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrderDashboard),
                      objLogin_Information.LoginRoleTypeID);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);
                Session["PP_TSaleorder_Detail_DataSet"] = ds;
                if (cmbReportType.SelectedValue == "1")  //Customer Report
                {
                    grdSaleOrderDashboardCustomer.DataSource = Session["PP_TSaleorder_Detail_DataSet"];
                    grdSaleOrderDashboardCustomer.VirtualItemCount = (Session["PP_TSaleorder_Detail_DataSet"] as DataSet).Tables[0].Rows.Count;
                    grdSaleOrderDashboardCustomer.DataBind();
                }
                else if(cmbReportType.SelectedValue == "2")  //Item Report
                {
                    grdSaleOrderDashboardItem.DataSource = Session["PP_TSaleorder_Detail_DataSet"];
                    grdSaleOrderDashboardItem.VirtualItemCount = (Session["PP_TSaleorder_Detail_DataSet"] as DataSet).Tables[0].Rows.Count;
                    grdSaleOrderDashboardItem.DataBind();
                }
                else  //back Order report
                {
                    grdBackOrderDashboard.DataSource = Session["PP_TSaleorder_Detail_DataSet"];
                    grdBackOrderDashboard.VirtualItemCount = (Session["PP_TSaleorder_Detail_DataSet"] as DataSet).Tables[0].Rows.Count;
                    grdBackOrderDashboard.DataBind();
                }

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
        }

        protected bool Delete_From_DataSet(DataSet Sql_MyDataSet)
        {
            bool varReturnVal = true;
            try
            {
                Sql_MyDataSet.Tables[0].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                varReturnVal = false;
            }
            return varReturnVal;
        }


        protected void lnkbtnOrderDetails_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            //GridHeaderItem itemH = null;
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataSet ds = new DataSet();
            if ((sender as LinkButton).Text == "0")
            {
                ajxmngr.Alert("Nothing to display");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdSaleOrderDashboardCustomer);
                return;
            }
            int varSaleOrderID = 0;
            int varSaleOrderReferenceID = 0;
            int varCustomerID = 0;
            string varTransactionNumber = "";
            int varOUID = 0;
            string varOU = "";
            string varCustomer = "";


            varSaleOrderID = Convert.ToInt32(item["SaleOrderID"].Text);
            varSaleOrderReferenceID = Convert.ToInt32(item["SaleOrderReferenceID"].Text);
            varCustomerID = Convert.ToInt32(item["CustomerID"].Text);
            varTransactionNumber = Convert.ToString(item["TransactionNumber"].Text);
            varOUID = Convert.ToInt32(item["OUID"].Text);
            varOU = Convert.ToString(item["OU"].Text);
            varCustomer = Convert.ToString(item["Customer"].Text);
            HiddenField varTransactionNumbernew = (HiddenField)item.FindControl("TransactionNumber");

            tltpOrderDetailsCustomer.Text = "OU : " + varOU + "      "+ " | " +" Transaction Number : " + Convert.ToString(varTransactionNumbernew.Value) + "      "+ " | "+ "Customer : " + varCustomer;

            ds = objWS_ProductionPlanning.Get_SD_SalesOrderDashboardDetailsData(Session, this.Page, 
                Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpStartingDate.SelectedDate),
                    Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEndingDate.SelectedDate),
                varSaleOrderID, varCustomerID, varTransactionNumber, false, varOUID, varSaleOrderReferenceID,0);
            grdSaleOrderDashboardOrderDetail.DataSource = ds;
            grdSaleOrderDashboardOrderDetail.DataBind();
            tltpOrderDetalis.Show();
        }
        protected void lnkbtnDeliveryDetails_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataSet ds = new DataSet();
            if ((sender as LinkButton).Text == "0")
            {
                ajxmngr.Alert("Nothing to display");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdSaleOrderDashboardCustomer);
                return;
            }

            int varSaleOrderID = 0;
            int varSaleOrderReferenceID = 0;
            int varCustomerID = 0;
            string varTransactionNumber = "";
            int varOUID = 0;
            int varItemID = 0;
            string varOU = "";
            string varCustomer = "";

            varSaleOrderID = Convert.ToInt32(item["SaleOrderID"].Text);
            varSaleOrderReferenceID = Convert.ToInt32(item["SaleOrderReferenceID"].Text);
            varCustomerID = Convert.ToInt32(item["CustomerID"].Text);
            varTransactionNumber = Convert.ToString(item["TransactionNumber"].Text);
            varOUID = Convert.ToInt32(item["OUID"].Text);
            varItemID = Convert.ToInt32(item["ItemID"].Text);
            varOU = Convert.ToString(item["OU"].Text);
            varCustomer = Convert.ToString(item["Customer"].Text);
            HiddenField varTransactionNumbernew = (HiddenField)item.FindControl("TransactionNumber"); 
            //lbltltpOU.InnerText = varOU;
            //lbltltpTransactionNumber.InnerText = Convert.ToString(varTransactionNumbernew.Value);
            //lbltltpCustomer.InnerText = varCustomer;

            lbltltpheaderCustomerDeliveryDetails.Text = "OU : " + varOU + "      " + " | " + " Transaction Number : " + Convert.ToString(varTransactionNumbernew.Value) +"      "+ " | " + "Customer : " + varCustomer;

            ds = objWS_ProductionPlanning.Get_SD_SalesOrderDashboardDeliveryDetailsData(Session, this.Page,
               Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpStartingDate.SelectedDate),
                    Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEndingDate.SelectedDate),
                varSaleOrderID, varCustomerID, varTransactionNumber, false, varOUID, varSaleOrderReferenceID, varItemID,0);
            grdSaleOrderDeliveryDetail.DataSource = ds;
            grdSaleOrderDeliveryDetail.DataBind();
            tltpDeliveryDetails.Show();
        }

        protected void lnkbtnDeliveryDetailsOrder_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataSet ds = new DataSet();
            if ((sender as LinkButton).Text == "0")
            {
                ajxmngr.Alert("Nothing to display");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdSaleOrderDashboardCustomer);
                return;
            }

            int varSaleOrderID = 0;
            int varSaleOrderReferenceID = 0;
            int varCustomerID = 0;
            string varTransactionNumber = "";
            int varOUID = 0;
            int varItemID = 0;
            string varOU = "";
            string varCustomer = "";

            varSaleOrderID = Convert.ToInt32(item["SaleOrderID"].Text);
            varSaleOrderReferenceID = Convert.ToInt32(item["SaleOrderReferenceID"].Text);
            varCustomerID = Convert.ToInt32(item["CustomerID"].Text);
            varTransactionNumber = Convert.ToString(item["TransactionNumber"].Text);
            varOUID = Convert.ToInt32(item["OUID"].Text);
            varItemID = Convert.ToInt32(item["ItemID"].Text);
            HiddenField varTransactionNumbernew = (HiddenField)item.FindControl("TransactionNumber");
            varCustomer = Convert.ToString(item["Customer"].Text);
            varOU = Convert.ToString(item["OU"].Text);

            lbltltpheaderCustomerDeliveryDetails.Text = "OU : " + varOU + "      "+ " | " +" Transaction Number : " + Convert.ToString(varTransactionNumbernew.Value) + "      " + " | " + "Customer : " + varCustomer;
            

             ds = objWS_ProductionPlanning.Get_SD_SalesOrderDashboardDeliveryDetailsData(Session, this.Page,
               Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpStartingDate.SelectedDate),
                    Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEndingDate.SelectedDate),
                varSaleOrderID, varCustomerID, varTransactionNumber, false, varOUID, varSaleOrderReferenceID, varItemID,0);
            grdSaleOrderDeliveryDetail.DataSource = ds;
            grdSaleOrderDeliveryDetail.DataBind();
            tltpDeliveryDetails.Show();
        }


        protected void lnkbtnDeliveryDetailsBackOrder_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataSet ds = new DataSet();
            if ((sender as LinkButton).Text == "0")
            {
                ajxmngr.Alert("Nothing to display");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdSaleOrderDashboardCustomer);
                return;
            }

            int varSaleOrderID = 0;
            int varSaleOrderReferenceID = 0;
            int varCustomerID = 0;
            string varTransactionNumber = "";
            int varOUID = 0;
            int varItemID = 0;
            string varOU = "";
            string varCustomer = "";
            string vatitem = "";


            varSaleOrderID = Convert.ToInt32(item["SaleOrderID"].Text);
            varSaleOrderReferenceID = Convert.ToInt32(item["SaleOrderReferenceID"].Text);
            varCustomerID = Convert.ToInt32(item["CustomerID"].Text);
            varTransactionNumber = Convert.ToString(item["InvoiceNo"].Text);
            varOUID = Convert.ToInt32(item["OUID"].Text);
            varItemID = Convert.ToInt32(item["ItemID"].Text);
            vatitem = Convert.ToString(item["Item"].Text);
            HiddenField varTransactionNumbernew = (HiddenField)item.FindControl("InvoiceNo");
            varOU = Convert.ToString(item["OU"].Text);
            varCustomer = Convert.ToString(item["Customer"].Text);

           // lbltltpheaderCustomerDeliveryDetails.Text = "OU : " + varOU + "    " +" | "+ " Transaction Number : " + Convert.ToString(varTransactionNumbernew.Value) + "      " + " | " + "Customer : " + varCustomer;

            lbltltpheaderCustomerDeliveryDetails.Text = " Invoice Number : " + Convert.ToString(varTransactionNumbernew.Value) ;


            ds = objWS_ProductionPlanning.Get_SD_SalesOrderDashboardDeliveryDetailsData(Session, this.Page,
               Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpStartingDate.SelectedDate),
                    Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEndingDate.SelectedDate),
                varSaleOrderID, varCustomerID, varTransactionNumber, false, varOUID, varSaleOrderReferenceID, varItemID, 0);
            grdSaleOrderDeliveryDetail.DataSource = ds;
            grdSaleOrderDeliveryDetail.DataBind();
            tltpDeliveryDetails.Show();
        }

        protected void lnkbtnItemDeliveryDetails_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataSet ds = new DataSet();
            if ((sender as LinkButton).Text == "0")
            {
                ajxmngr.Alert("Nothing to display");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdSaleOrderDashboardCustomer);
                return;
            }

            int varSaleOrderID = 0;
            int varSaleOrderReferenceID = 0;
            int varCustomerID = 0;
            string varTransactionNumber = "";
            int varOUID = 0;
            int varItemID = 0;
            string varOU = "";
            string varCustomer = "";
            string vatitem = "";

            varSaleOrderID = Convert.ToInt32(item["SaleOrderID"].Text);
            varSaleOrderReferenceID = Convert.ToInt32(item["SaleOrderReferenceID"].Text);
            varCustomerID = Convert.ToInt32(item["CustomerID"].Text);
            varTransactionNumber = Convert.ToString(item["TransactionNumber"].Text);
            varOUID = Convert.ToInt32(item["OUID"].Text);
            varItemID = Convert.ToInt32(item["ItemID"].Text);
            vatitem = Convert.ToString(item["Item"].Text);
            HiddenField varTransactionNumbernew = (HiddenField)item.FindControl("TransactionNumber");
            varOU = Convert.ToString(item["OU"].Text);
            varCustomer = Convert.ToString(item["Customer"].Text);

            lbltltpheaderItemDeliveryDetails.Text =  "OU : " + varOU + "      " + " | "+" Transaction Number : " + Convert.ToString(varTransactionNumbernew.Value) + "      "+ " | " + "Customer : " + varCustomer+ " | "+ "Item : " + vatitem  ;
            ds = objWS_ProductionPlanning.Get_SD_SalesOrderDashboardDeliveryDetailsData(Session, this.Page,
                Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpStartingDate.SelectedDate),
                    Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEndingDate.SelectedDate),
                varSaleOrderID, varCustomerID, varTransactionNumber, false, varOUID, varSaleOrderReferenceID, varItemID,0);
            grdSaleOrderItemDeliveryDetail.DataSource = ds;
            grdSaleOrderItemDeliveryDetail.DataBind();
            tltpItemDeliveryDetail.Show();
        }


        protected void grdSaleOrderItemDeliveryDetail_ItemCreated(object sender, GridItemEventArgs e)
        {
            //Below code has been added by rupesh on 06-07-2019 to restrict Export to Excel based on User access..

            try
            {
                if (Convert.ToBoolean((Session["SD_TSaleOrderDashboard_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                {
                    var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
                    BtnExceltoExcel.Visible = false;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdSaleOrderDashboardCustomer);

            }


            //End
        }

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void grdSaleOrderDashboardCustomer_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdSaleOrderDashboardCustomer.DataSource = (Session["PP_TSaleorder_Detail_DataSet"] as DataSet);
            }
        }
        protected void grdSaleOrderDashboardCustomer_ItemCreated(object sender, GridItemEventArgs e)
        {
            //Below code has been added by rupesh on 06-07-2019 to restrict Export to Excel based on User access..

            try
            {
                if (Convert.ToBoolean((Session["SD_TSaleOrderDashboard_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                {
                    var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
                    BtnExceltoExcel.Visible = false;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdSaleOrderDashboardCustomer);

            }


            //End
        }
        protected void grdSaleOrderDashboardCustomer_PreRender(object source, EventArgs e)
        {
            SQL_MyScreenInitialInformation_DataSet_New = Session["SD_TSaleOrderDashboard_Screen_Initial_Information_Session"] as DataSet;
            RadGrid radgridCustomer = (RadGrid)source;

            if (Convert.ToBoolean(SQL_MyScreenInitialInformation_DataSet_New.Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Authorize]["Hasprivilege"]) == false)
            {
                radgridCustomer.MasterTableView.GetColumnSafe("NetAmount").Visible = false;

            }
            else
            {
                radgridCustomer.MasterTableView.GetColumnSafe("NetAmount").Visible = true;
            }

            //if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            //{
            //    for (int i = 0; i < grdSaleOrderDashboardCustomer.Items.Count; i++)
            //    {
            //        BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdSaleOrderDashboardCustomer, (Session["PP_TSaleorder_Detail_DataSet"] as DataSet).Tables[0], pconst_grdSaleOrderDashboardCustomer_Edit, pconst_grdSaleOrderDashboardCustomer_Delete, i);
            //    }
            //    ViewState["Set_Edit_Delete_Column"] = false;
            //}
        }
        protected void grdSaleOrderDashboardCustomer_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {

            grdSaleOrderDashboardCustomer.Rebind();
            ViewState["Set_Edit_Delete_Column"] = true;
        }


        protected void grdSaleOrderDashboardItem_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdSaleOrderDashboardItem.DataSource = (Session["PP_TSaleorder_Detail_DataSet"] as DataSet);
            }
        }
        protected void grdSaleOrderDashboardItem_ItemCreated(object sender, GridItemEventArgs e)
        {
            //Below code has been added by rupesh on 06-07-2019 to restrict Export to Excel based on User access..

            try
            {
                if (Convert.ToBoolean((Session["SD_TSaleOrderDashboard_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                {
                    var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
                    BtnExceltoExcel.Visible = false;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdSaleOrderDashboardCustomer);

            }


            //End
        }
        protected void grdSaleOrderDashboardItem_PreRender(object source, EventArgs e)
        {
            SQL_MyScreenInitialInformation_DataSet_New = Session["SD_TSaleOrderDashboard_Screen_Initial_Information_Session"] as DataSet;
            RadGrid radgridItem = (RadGrid)source;

            if (Convert.ToBoolean(SQL_MyScreenInitialInformation_DataSet_New.Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Authorize]["Hasprivilege"]) == false)
            {
                radgridItem.MasterTableView.GetColumnSafe("Amount").Visible = false;
                radgridItem.MasterTableView.GetColumnSafe("Rate").Visible = false;

            }
            else
            {
                radgridItem.MasterTableView.GetColumnSafe("Amount").Visible = true;
                radgridItem.MasterTableView.GetColumnSafe("Rate").Visible = true;

            }

            //if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            //{
            //    for (int i = 0; i < grdSaleOrderDashboardCustomer.Items.Count; i++)
            //    {
            //        BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdSaleOrderDashboardCustomer, (Session["PP_TSaleorder_Detail_DataSet"] as DataSet).Tables[0], pconst_grdSaleOrderDashboardCustomer_Edit, pconst_grdSaleOrderDashboardCustomer_Delete, i);
            //    }
            //    ViewState["Set_Edit_Delete_Column"] = false;
            //}
        }
        protected void grdSaleOrderDashboardItem_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {

            grdSaleOrderDashboardItem.Rebind();
            ViewState["Set_Edit_Delete_Column"] = true;
        }


        protected void btnExport_Click(object sender, EventArgs e)
        {

            DataTable dt = new DataTable();


            (Session["PP_TSaleorder_Detail_DataSet"] as DataSet).Tables[0].Columns.Remove("SaleOrderID");
            (Session["PP_TSaleorder_Detail_DataSet"] as DataSet).Tables[0].Columns.Remove("SaleOrderReferenceID");
            (Session["PP_TSaleorder_Detail_DataSet"] as DataSet).Tables[0].Columns.Remove("OUID");
            (Session["PP_TSaleorder_Detail_DataSet"] as DataSet).Tables[0].Columns.Remove("OrderDetails");
            (Session["PP_TSaleorder_Detail_DataSet"] as DataSet).Tables[0].Columns.Remove("DeliveryDetails");
            (Session["PP_TSaleorder_Detail_DataSet"] as DataSet).Tables[0].Columns.Remove("CustomerID");
            (Session["PP_TSaleorder_Detail_DataSet"] as DataSet).Tables[0].Columns.Remove("ItemID");
            (Session["PP_TSaleorder_Detail_DataSet"] as DataSet).Tables[0].Columns.Remove("BalanceUnit");
            (Session["PP_TSaleorder_Detail_DataSet"] as DataSet).Tables[0].Columns.Remove("ClosingStock");
            (Session["PP_TSaleorder_Detail_DataSet"] as DataSet).Tables[0].Columns.Remove("IsLessClosingStock");
            

            dt = (Session["PP_TSaleorder_Detail_DataSet"] as DataSet).Tables[0].Copy();

            string FileName = "SaleOrderCustomerDashboardReport";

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

        protected void btnExportItem_Click(object sender, EventArgs e)
        {

            DataTable dt = new DataTable();


            (Session["PP_TSaleorder_Detail_DataSet"] as DataSet).Tables[0].Columns.Remove("SaleOrderID");
            (Session["PP_TSaleorder_Detail_DataSet"] as DataSet).Tables[0].Columns.Remove("SaleOrderReferenceID");
            (Session["PP_TSaleorder_Detail_DataSet"] as DataSet).Tables[0].Columns.Remove("OUID");
            (Session["PP_TSaleorder_Detail_DataSet"] as DataSet).Tables[0].Columns.Remove("CustomerID");
            (Session["PP_TSaleorder_Detail_DataSet"] as DataSet).Tables[0].Columns.Remove("ItemID");
            (Session["PP_TSaleorder_Detail_DataSet"] as DataSet).Tables[0].Columns.Remove("DeliveryDetails");
            
            dt = (Session["PP_TSaleorder_Detail_DataSet"] as DataSet).Tables[0].Copy();

            string FileName = "SaleOrderItemDashboardReport";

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

        protected void grdSaleOrderDashboardOrderDetail_ItemCreated(object sender, GridItemEventArgs e)
        {
            //Below code has been added by rupesh on 06-07-2019 to restrict Export to Excel based on User access..
            if (e.Item.ItemType == GridItemType.CommandItem)
            {
                try
                {
                    if (Convert.ToBoolean((Session["SD_TSaleOrderDashboard_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                    {
                        var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
                        BtnExceltoExcel.Visible = false;
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdSaleOrderDashboardOrderDetail);

                }

            }
            //End

        }


        protected void grdSaleOrderDeliveryDetail_ItemCreated(object sender, GridItemEventArgs e)
        {
            //Below code has been added by rupesh on 06-07-2019 to restrict Export to Excel based on User access..
            if (e.Item.ItemType == GridItemType.CommandItem)
            {
                try
                {
                    if (Convert.ToBoolean((Session["SD_TSaleOrderDashboard_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                    {
                        var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
                        BtnExceltoExcel.Visible = false;
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdSaleOrderDashboardOrderDetail);

                }

            }
            //End

        }

        protected void imgbtnCustomerCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerCode_TextChanged(sender, e);
        }
        protected void txtCustomerCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer,
                objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), objLogin_Information.LoginUserID, txtCustomerCode.Text.Trim(), false, false, true, 0, 0, (byte)BL_Common.Common.Enum_Auto_sd_natureofbusiness.Trader_Sale);
            ViewState["ImageButtonClicked"] = false;
            hdfCustomerID.Value = My_DataRow["ID"].ToString();
            txtCustomerCode.Text = My_DataRow["Code"].ToString();
            txtCustomerDescription.Text = My_DataRow["Description"].ToString();

            if (hdfCustomerID.Value == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
            }
        }

        protected void imgbtnOrganizationUnit_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
        }
        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            bool varIsApplicableform = false;
            //if (hdfOrganizationunitID.Value != "")
            //{
            //    BL_Common.Error_Message.ShowConfirm((ViewState["PP_TCustomerInvoiceCharges_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
            //    ViewState["ConfirmationPostBack_OU"] = true;
            //    return;
            //}
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationunitcode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationunitcode.ID, out My_DataRow);
            hdfOrganizationunitID.Value = My_DataRow["ID"].ToString();
            txtOrganizationunitcode.Text = My_DataRow["Code"].ToString();
            txtOrganizationUnit.Text = My_DataRow["Description"].ToString();
            hdfOUCalendarStartingDate.Value = My_DataRow["OUCalendarStartingDate"].ToString();
            hdfLoginOULegacyCode.Value = My_DataRow["LegacyCode"].ToString();

            ViewState["ImageButtonClicked"] = false;
            if (hdfOrganizationunitID.Value != "")
            {
                ViewState["OrganizationUnit"] = txtOrganizationunitcode.Text;

                varIsApplicableform = objWS_ProductionPlanning.fn_check_FormApplicable(Convert.ToInt32(hdfOrganizationunitID.Value == "" ? "0" : hdfOrganizationunitID.Value));
                if (varIsApplicableform)
                {
                    ajxmngr.Alert("Please ask Admin to set System Configuration Details");
                    hdfOrganizationunitID.Value = "";
                    txtOrganizationUnit.Text = "";
                    txtOrganizationunitcode.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationunitcode);
                    return;
                }
                //if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                //{
                //    txtNumberingDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                //}
                //else
                //{
                //    txtNumberingDescription.Text = "";
                //}
                //Set_Numbering_System_ViewState();
                //if ((bool)ViewState["AutomaticNumberingSystem"] == true)
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesOrderDispatcnNumber);
                //}
                //else
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
                //}
            }
            else
            {
                //cmbNumberingType.Items.Clear();
                //txtNumberingDescription.Text = "";
                txtItemCode.Text = "";
                txtItem.Text = "";
                hdfItemID.Value = "0";
                hdfCustomerID.Value = "0";
                txtCustomerCode.Text = "";
                txtCustomerDescription.Text = "";

                txtEmployeeCode.Text = "";
                txtEmployee.Text = "";
                hdfEmplyeeID.Value = "0";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationunitcode);
            }
            txtItemCode.Text = "";
            txtItem.Text = "";
            hdfItemID.Value = "0";
            hdfCustomerID.Value = "0";
            txtCustomerCode.Text = "";
            txtCustomerDescription.Text = "";

            txtEmployeeCode.Text = "";
            txtEmployee.Text = "";
            hdfEmplyeeID.Value = "0";
        }


        protected void imgbtnEmployee_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtEmployeeCode_TextChanged(sender, e);
        }
        protected void txtEmployeeCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow;
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployeeCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode.ID, out My_DataRow, 5);

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtEmployeeCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode.ID, out My_DataRow,
               (byte)BL_Common.Common.Enum_SituationID.Three, 0, 0, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID
               );

            ViewState["ImageButtonClicked"] = false;
            hdfEmplyeeID.Value = My_DataRow["ID"].ToString();
            txtEmployeeCode.Text = My_DataRow["Code"].ToString();
            txtEmployee.Text = My_DataRow["Description"].ToString();

            if (hdfEmplyeeID.Value != "")
            {
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbTransactionType);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
            }


        }

        protected void optDurationOption_CheckedChanged(object sender, EventArgs e)
        {
            Set_Duration_Information(false);
        }
        protected void optCustomRange_CheckedChanged(object sender, EventArgs e)
        {
            Set_Duration_Information(false);
        }
        protected void cmbDuration_SelectedIndexChanged(object sender, EventArgs e)
        {
            Set_Duration_Information(false);
        }
        public void Set_Duration_Information(bool varSetOptionButtonValue)
        {
            if (varSetOptionButtonValue == true)
            {
                optDuration.Checked = true;
                cmbDuration.Enabled = true;
                cmbDuration.SelectedValue = Convert.ToString(BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration));

                optCustomRange.Checked = false;
                dtpStartingDate.SelectedDate = null;
                dtpEndingDate.SelectedDate = null;
                dtpStartingDate.Enabled = false;
                dtpEndingDate.Enabled = false;
            }
            if (optDuration.Checked == true)
            {
                cmbDuration.Enabled = true;

                if (cmbDuration.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    cmbDuration.SelectedValue = Convert.ToString(BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration));
                }

                DateTime varStartDate, varEndDate;
                BL_Common.Form_Common_Method.Get_StartAndEndDate(Session, Convert.ToByte(cmbDuration.SelectedValue), out varStartDate, out varEndDate);
                dtpStartingDate.SelectedDate = varStartDate;
                dtpEndingDate.SelectedDate = varEndDate;

                dtpStartingDate.Enabled = false;
                dtpEndingDate.Enabled = false;

                if (cmbDuration.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    dtpStartingDate.SelectedDate = null;
                    dtpEndingDate.SelectedDate = null;
                }
            }
            if (optCustomRange.Checked == true)
            {
                dtpStartingDate.Enabled = true;
                dtpEndingDate.Enabled = true;
                cmbDuration.Enabled = false;
                cmbDuration.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            }
        }

        protected void imgbtnItem_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtItemCode_TextChanged(sender, e);
        }
        protected void txtItemCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Seventeen, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, txtItemCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtItemCode.ID, out My_DataRow,
                objLogin_Information.LoginCompanyID, objLogin_Information.LoginWarehouseID,
               Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, 0,
                txtItemCode.Text.Trim(), false, true, 0, 0, 0,
                BL_Common.Common.Enum_SituationID.Seventeen);

            ViewState["ImageButtonClicked"] = false;
            hdfItemID.Value = My_DataRow["ID"].ToString();
            txtItemCode.Text = My_DataRow["Code"].ToString();
            txtItem.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, optDuration);

            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCode);
            }
        }
        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_InvoiceAnalysis);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        if (varSearchComponent_Grid.Length == 1)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent_Grid[2].ToString(), false);
                        }

                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrderDashboard:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Reference_QuickSearch:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice_QuickSearch:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCustomerCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCustomerID);
                                            varControlArrayList.Add(txtCustomerCode);
                                            varControlArrayList.Add(txtCustomerDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_20, varSearchComponent.Length);

                                            ViewState["CustomerID"] = hdfCustomerID.Value;
                                            ViewState["CustomerCode"] = txtCustomerCode.Text;
                                            ViewState["Customer"] = txtCustomerDescription.Text;
                                            if (hdfCustomerID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                            }
                                            else
                                            {

                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser:
                                    {
                                        bool varIsApplicableform = false;
                                        if (varSearchComponent[2].ToString() == txtOrganizationunitcode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfOrganizationunitID);
                                            varControlArrayList.Add(txtOrganizationunitcode);
                                            varControlArrayList.Add(txtOrganizationUnit);
                                            varControlArrayList.Add(hdfOUCalendarStartingDate);
                                            varControlArrayList.Add(hdfLoginOULegacyCode);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            if (hdfOrganizationunitID.Value != "")
                                            {
                                                ViewState["OrganizationUnit"] = txtOrganizationunitcode.Text;
                                                varIsApplicableform = objWS_ProductionPlanning.fn_check_FormApplicable(Convert.ToInt32(hdfOrganizationunitID.Value == "" ? "0" : hdfOrganizationunitID.Value));
                                                if (varIsApplicableform)
                                                {
                                                    ajxmngr.Alert("Please ask Admin to set System Configuration Details");
                                                    hdfOrganizationunitID.Value = "";
                                                    txtOrganizationUnit.Text = "";
                                                    txtOrganizationunitcode.Text = "";
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationunitcode);
                                                    return;
                                                }

                                            }
                                            else
                                            {

                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationunitcode);
                                            }
                                            txtItemCode.Text = "";
                                            txtItem.Text = "";
                                            hdfItemID.Value = "0";
                                            hdfCustomerID.Value = "0";
                                            txtCustomerCode.Text = "";
                                            txtCustomerDescription.Text = "";

                                            txtEmployeeCode.Text = "";
                                            txtEmployee.Text = "";
                                            hdfEmplyeeID.Value = "0";
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem:
                                    {
                                        if (varSearchComponent[2].ToString() == txtItemCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfItemID);
                                            varControlArrayList.Add(txtItemCode);
                                            varControlArrayList.Add(txtItem);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfItemID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, optDuration);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder:
                                    {
                                        if (varSearchComponent[2].ToString() == txtSaleOrderNo.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfSaleOrderNo);
                                            varControlArrayList.Add(hdfSaleOrderRefID);
                                            varControlArrayList.Add(txtSaleOrderNo);
                                            varControlArrayList.Add(dtpSaleOrderDate);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(hdfStatusID);
                                            varControlArrayList.Add(lblStatusset);
                                            varControlArrayList.Add(hdfIsDirectSale);
                                            varControlArrayList.Add(hdfIsFromMVC);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                            if (txtSaleOrderNo.Text != "")
                                            {

                                                cmbStatusset.Items.Clear();
                                                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatusset, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder), objLogin_Information.LoginLanguageID, false);
                                                cmbStausFalse.SelectedValue = hdfStatusID.Value;
                                                lblStatusset.Text = cmbStausFalse.SelectedItem.Text;
                                                lblSetIsFromMvc.Text = hdfIsFromMVC.Value;

                                                ViewState["Search_From_TextChange"] = true;

                                                string varStatusValues = "";
                                                foreach (RadComboBoxItem item in cmbStatusset.Items)
                                                {
                                                    varStatusValues = varStatusValues + "," + item.Value;
                                                }
                                                varStatusValues = varStatusValues.Remove(0, 1);

                                                string[] arrStatusValues = varStatusValues.Split(',');

                                                if (Convert.ToInt32(hdfStatusID.Value) == Convert.ToInt32(BL_Common.Common.Enum_Common_Status.Fresh))
                                                {
                                                     
                                                    for (int i = 0; i < arrStatusValues.Length; i++)
                                                    {
                                                        string varStatusValue = arrStatusValues[i].ToString();


                                                        if (Convert.ToInt32(varStatusValue) == Convert.ToInt32(BL_Common.Common.Enum_Common_Status.Authorize)
                                                            || Convert.ToInt32(varStatusValue) == Convert.ToInt32(BL_Common.Common.Enum_Common_Status.Hold)
                                                            || Convert.ToInt32(varStatusValue) == Convert.ToInt32(BL_Common.Common.Enum_Common_Status.Canceled))
                                                        {
                                                        }
                                                        else
                                                        {
                                                            cmbStatusset.Items.Remove(cmbStatusset.Items.FindItemByValue(varStatusValue));
                                                        }

                                                    }


                                                    cmbStatusset.Enabled = true;
                                                    btnSave.Enabled = true;
                                                }
                                                else if (Convert.ToInt32(hdfStatusID.Value) == Convert.ToInt32(BL_Common.Common.Enum_Common_Status.Authorize))
                                                {
                                                    for (int i = 0; i < arrStatusValues.Length; i++)
                                                    {
                                                        string varStatusValue = arrStatusValues[i].ToString();

                                                        if (Convert.ToBoolean(hdfIsDirectSale.Value) == true)
                                                        {
                                                            if (Convert.ToInt32(varStatusValue) == Convert.ToInt32(BL_Common.Common.Enum_Common_Status.ShortClose)
                                                            || Convert.ToInt32(varStatusValue) == Convert.ToInt32(BL_Common.Common.Enum_Common_Status.Hold)
                                                             )
                                                            {
                                                            }
                                                            else
                                                            {
                                                                cmbStatusset.Items.Remove(cmbStatusset.Items.FindItemByValue(varStatusValue));
                                                            }
                                                        }
                                                        else
                                                        {
                                                            if (  Convert.ToInt32(varStatusValue) == Convert.ToInt32(BL_Common.Common.Enum_Common_Status.Hold)
                                                           || Convert.ToInt32(varStatusValue) == Convert.ToInt32(BL_Common.Common.Enum_Common_Status.Canceled))
                                                            {
                                                            }
                                                            else
                                                            {
                                                                cmbStatusset.Items.Remove(cmbStatusset.Items.FindItemByValue(varStatusValue));
                                                            }
                                                        }
                                                    }
                                                    cmbStatusset.Enabled = true;
                                                    btnSave.Enabled = true;
                                                }
                                                else if (Convert.ToInt32(hdfStatusID.Value) == Convert.ToInt32(BL_Common.Common.Enum_Common_Status.Hold))
                                                {
                                                    for (int i = 0; i < arrStatusValues.Length; i++)
                                                    {
                                                        string varStatusValue = arrStatusValues[i].ToString();


                                                        if (Convert.ToInt32(varStatusValue) == Convert.ToInt32(BL_Common.Common.Enum_Common_Status.Authorize))
                                                        {
                                                        }
                                                        else
                                                        {
                                                            cmbStatusset.Items.Remove(cmbStatusset.Items.FindItemByValue(varStatusValue));
                                                        }
                                                    }
                                                    cmbStatusset.Enabled = true;
                                                    btnSave.Enabled = true;
                                                }
                                                else if (Convert.ToInt32(hdfStatusID.Value) == Convert.ToInt32(BL_Common.Common.Enum_Common_Status.ShortClose) ||
                                                        Convert.ToInt32(hdfStatusID.Value) == Convert.ToInt32(BL_Common.Common.Enum_Common_Status.Canceled) ||
                                                        Convert.ToInt32(hdfStatusID.Value) == Convert.ToInt32(BL_Common.Common.Enum_Common_Status.Closed)
                                                 )
                                                {
                                                    btnSave.Enabled = false;
                                                    cmbStatusset.Items.Clear();
                                                    cmbStatusset.Enabled = false;
                                                }


                                            }
                                            else
                                            {                                                
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch:
                                    {
                                        if (varSearchComponent[2].ToString() == txtEmployeeCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfEmplyeeID);
                                            varControlArrayList.Add(txtEmployeeCode);
                                            varControlArrayList.Add(txtEmployee);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length); //Result_Pattern_1
                                            if (hdfEmplyeeID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                                            }
                                            else
                                            {
                                                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbTransactionType);
                                            }
                                        }
                                    }
                                    break;

                            }
                            Session[BL_Common.Common.Const_Search_Component_Session] = null;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                    }
                    break;
            }

        }

        protected void Set_Default_Value_In_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                txtOrganizationunitcode.Text = objLogin_Information.LoginOrganizationUnitCode;
                txtOrganizationUnit.Text = objLogin_Information.LoginOrganizationUnit;
                hdfOrganizationunitID.Value = Convert.ToString(objLogin_Information.LoginOrganizationUnitID);
                txtOrganizationunitcode.ReadOnly = true;
                imgbtnOrganizationunit.Enabled = false;


            }
            else
            {
                txtOrganizationunitcode.Text = "";
                txtOrganizationUnit.Text = "";
                hdfOrganizationunitID.Value = "";
                txtOrganizationunitcode.ReadOnly = false;
                imgbtnOrganizationunit.Enabled = true;
            }
        }

        protected void lnkbtnTransactionNumber_Click(object sender, EventArgs e)
        {
            LinkButton lnkbtnviewJobDetail = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)lnkbtnviewJobDetail.NamingContainer;
            GridEditableItem varGridEditableItem = (sender as LinkButton).NamingContainer as GridEditableItem;
            string varImpressionNo = "";
            varImpressionNo = item["TransactionNumber"].Text;
            lnkbtnviewJobDetail.ForeColor = System.Drawing.ColorTranslator.FromHtml(BL_Common.Common.Enum_Hyperlink_Visited);
            Page page = HttpContext.Current.CurrentHandler as Page;
            HiddenField varTransactionNumber = (HiddenField)item.FindControl("TransactionNumber");
            if (varTransactionNumber.Value != "")
                ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_SaleOrder_Page('" + varTransactionNumber.Value + "')", true);

        }
        protected void cmbReportType_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {

            ClearAllControls();
            btnClear_Click(null, null);
            if (cmbReportType.SelectedValue == "1")  //Customer Report
            {

                txtCustomerCode.Enabled = true;
                txtCustomerDescription.Enabled = true;
                imgbtnCustomerCode.Enabled = true;

                txtItem.Text = "";
                txtItemCode.Text = "";
                txtItem.Enabled = false;
                txtItemCode.Enabled = false;
                imgbtnItem.Enabled = false;
                hdfItemID.Value = "0";
                chkShowLessClosingStock.Checked = false;
                chkShowLessClosingStock.Enabled = false;
                CustReport.Visible = true;
                ItemReport.Visible = false;
                BackOrderReport.Visible = false;
                cmbStatus.Enabled = true;
                optDuration.Enabled = true;
                cmbDuration.Enabled = true;
                optCustomRange.Enabled = true;
               

                dtpStartingDate.Enabled = true;
                dtpEndingDate.Enabled = true;

                //dtpStartingDate.SelectedDate = DateTime.Now.AddDays(-30).Date;
                //dtpEndingDate.SelectedDate = DateTime.Now.Date;
                chkShowLessClosingStock.Enabled = false;
                txtOrganizationunitcode.Text = "";
                txtOrganizationUnit.Text = "";
                hdfOrganizationunitID.Value = "";
                txtOrganizationunitcode.ReadOnly = false;
                imgbtnOrganizationunit.Enabled = true;

                ItemReport.Visible = false;
                BackOrderReport.Visible = false;
                CustReport.Visible = true;
                if (txtSaleOrderNo.Text == "")
                {
                    btnSave.Enabled = false;
                }
                else
                {
                    btnSave.Enabled = true;
                }
            }
            else if(cmbReportType.SelectedValue == "2") //Item Report
            {

                txtCustomerCode.Enabled = true;
                txtCustomerDescription.Enabled = true;
                imgbtnCustomerCode.Enabled = true;

                txtItem.Enabled = true;
                txtItemCode.Enabled = true;
                txtItemCode.Text = "";
                hdfCustomerID.Value = "0";
                txtCustomerCode.Text = "";
                txtCustomerDescription.Text = "";
                imgbtnItem.Enabled = true;
                ItemReport.Visible = true;
                BackOrderReport.Visible = false;
                CustReport.Visible = false;
                chkShowLessClosingStock.Enabled = true;

                cmbStatus.Enabled = true;
                optDuration.Enabled = true;
                cmbDuration.Enabled = true;
                optCustomRange.Enabled = true;
                

                dtpStartingDate.Enabled = true;
                dtpEndingDate.Enabled = true;

                //dtpStartingDate.SelectedDate = DateTime.Now.AddDays(-30).Date;
                //dtpEndingDate.SelectedDate = DateTime.Now.Date;

                chkShowLessClosingStock.Enabled = true;
                txtOrganizationunitcode.Text = "";
                txtOrganizationUnit.Text = "";
                hdfOrganizationunitID.Value = "";
                txtOrganizationunitcode.ReadOnly = false;
                imgbtnOrganizationunit.Enabled = true;

                ItemReport.Visible = true;
                BackOrderReport.Visible = false;
                CustReport.Visible = false;
                if (txtSaleOrderNo.Text == "")
                {
                    btnSave.Enabled = false;
                }
                else
                {
                    btnSave.Enabled = true;
                }
            }
            else      //Back Order
            {
                txtCustomerCode.Enabled = false;
                txtCustomerDescription.Enabled = false;
                imgbtnCustomerCode.Enabled = false;

                cmbStatus.Enabled = false;
                optDuration.Enabled = false;
                cmbDuration.Enabled = false;
                optCustomRange.Enabled = false;
                dtpStartingDate.SelectedDate= null;
                dtpEndingDate.SelectedDate= null;

                dtpStartingDate.Enabled = false;
                dtpEndingDate.Enabled = false;

                chkShowLessClosingStock.Enabled = false;

                //txtCustomerCode.Enabled = true;
                //txtCustomerDescription.Enabled = true;
                //imgbtnCustomerCode.Enabled = true;

                txtItem.Enabled = true;
                txtItemCode.Enabled = true;
                imgbtnItem.Enabled= true;
                ItemReport.Visible = false;
                BackOrderReport.Visible = true;
                CustReport.Visible = false;
                txtOrganizationunitcode.Text = "";
                txtOrganizationUnit.Text = "";
                hdfOrganizationunitID.Value = "";
                txtOrganizationunitcode.ReadOnly = false;
                imgbtnOrganizationunit.Enabled = true;
                ItemReport.Visible = false;
                BackOrderReport.Visible = true;
                CustReport.Visible = false;
                if (txtSaleOrderNo.Text == "")
                {
                    btnSave.Enabled = false;
                }
                else
                {
                    btnSave.Enabled = true;
                }
            }
            Set_Default_Value_In_Controls();
            //btnGetDetails_Click(null, null);
        }

        protected void grdSaleOrderDashboardCustomer_ItemDataBound(object sender, GridItemEventArgs e)
        {
           
            grdSaleOrderDashboardCustomer.Columns[10].Visible = false;
            if (e.Item is GridDataItem)
            {
                GridDataItem dataItem = (GridDataItem)e.Item;
                //if (Convert.ToBoolean(SQL_MyScreenInitialInformation_DataSet_New.Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Authorize]["Hasprivilege"]) == false)
                //{
                //    dataItem["NetAmount"].Visible = false;
                   
                //}
                //else
                //{
                //    dataItem["NetAmount"].Visible = true;
                //}
                //if (dataItem["Customer"].Text == "Dr. Ketan Patil") //row
                //{
                //    dataItem.BackColor = System.Drawing.Color.Red;
                //    dataItem.ForeColor = System.Drawing.Color.White;

                //}
                //if (dataItem["Customer"].Text == "Dr. Ketan Patil") //for column
                //{
                //    dataItem["TransactionNumber"].BackColor = System.Drawing.Color.Red;
                //    dataItem["TransactionNumber"].ForeColor = System.Drawing.Color.White;
                //}




                //if (dataItem["Status"].Text == "Close" || dataItem["Status"].Text == "Authorize" || dataItem["Status"].Text == "Short Close") //for column
                //{
                //    dataItem["DeliveryDetails"].Enabled = true;
                //}
                //else
                //{
                //    dataItem["DeliveryDetails"].Enabled = false;
                //}

                //double varBalanceUnit = Convert.ToDouble(dataItem["BalanceUnit"].Text);
                //double varClosingStock = Convert.ToDouble(dataItem["ClosingStock"].Text);

                double varIsLessClosingStock = Convert.ToDouble(dataItem["IsLessClosingStock"].Text);
                if (varIsLessClosingStock == 1)
                {
                    dataItem["TransactionNumber"].BackColor = System.Drawing.Color.Red;
                    dataItem["TransactionNumber"].ForeColor = System.Drawing.Color.White;
                }

            }
        }
        protected void grdSaleOrderDashboardItem_ItemDataBound(object sender, GridItemEventArgs e)
        {

            //SQL_MyScreenInitialInformation_DataSet_New =Session["SD_TSaleOrderDashboard_Screen_Initial_Information_Session"] as DataSet;
            if (e.Item is GridDataItem)
            {
                GridDataItem dataItem = (GridDataItem)e.Item;
               // dataItem["Amount"].Visible = false;
              

                //if (Convert.ToBoolean(SQL_MyScreenInitialInformation_DataSet_New.Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Authorize]["Hasprivilege"]) == false)
                //{
                //    dataItem["NetAmount"].Visible = false;
                //}
                //else 
                //{
                //    dataItem["NetAmount"].Visible = true;
                //}

                //if (dataItem["NetAmount"].Text == "Dr. Ketan Patil") //row
                //{
                //    dataItem.BackColor = System.Drawing.Color.Red;
                //    dataItem.ForeColor = System.Drawing.Color.White;

                //}
                //if (dataItem["Status"].Text == "Close" || dataItem["Status"].Text == "Authorize" || dataItem["Status"].Text == "Short Close") //for column
                //{
                //    dataItem["DeliveryDetails"].Enabled = true;
                //}
                //else
                //{
                //    dataItem["DeliveryDetails"].Enabled = false;
                //}
                double varBalanceUnit = Convert.ToDouble(dataItem["BalanceUnit"].Text);
                double varClosingStock = Convert.ToDouble(dataItem["ClosingStock"].Text);

                if (varClosingStock < varBalanceUnit)  
                {
                    dataItem["TransactionNumber"].BackColor = System.Drawing.Color.Red;
                    dataItem["TransactionNumber"].ForeColor = System.Drawing.Color.White;
                }

            }

        }

        protected void imgbtnSaleOrderNo_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSaleOrderNo_TextChanged(sender, e);
        }
        protected void txtSaleOrderNo_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr,
                BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Seven,
                false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder, txtSaleOrderNo.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSaleOrderNo.ID, out My_DataRow);

            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["TransactionNumber"].ToString() != "")
            {
                hdfSaleOrderNo.Value = My_DataRow["ID"].ToString();
                txtSaleOrderNo.Text = My_DataRow["TransactionNumber"].ToString();
                hdfSaleOrderRefID.Value = My_DataRow["ReferenceID"].ToString();
                dtpSaleOrderDate.SelectedDate = Convert.ToDateTime(My_DataRow["TransactionDate"].ToString());
                hdfStatusID.Value = My_DataRow["StatusID"].ToString();

                hdfIsDirectSale.Value =  My_DataRow["IsDirectSale"].ToString();
                hdfIsFromMVC.Value= My_DataRow["IsFromMVC"].ToString();
                if (txtSaleOrderNo.Text != "")
                {
                    cmbStatusset.Items.Clear();
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatusset, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder), objLogin_Information.LoginLanguageID, false);
                    cmbStausFalse.SelectedValue = hdfStatusID.Value;
                    lblStatusset.Text = cmbStausFalse.SelectedItem.Text;
                    lblSetIsFromMvc.Text = hdfIsFromMVC.Value;
                    ViewState["Search_From_TextChange"] = true;
                    btnSave.Enabled = true;
                    string varStatusValues = "";                    
                    foreach (RadComboBoxItem item in cmbStatusset.Items)
                    {
                         varStatusValues = varStatusValues +"," + item.Value;
                    }
                    varStatusValues= varStatusValues.Remove(0, 1);

                    string[] arrStatusValues = varStatusValues.Split(',');

                    if (Convert.ToInt32(hdfStatusID.Value) == Convert.ToInt32(BL_Common.Common.Enum_Common_Status.Fresh))
                    {
                        
                        
                        for (int i = 0; i < arrStatusValues.Length; i++)
                        {
                            string varStatusValue = arrStatusValues[i].ToString();
                             
                            if (Convert.ToInt32(varStatusValue) == Convert.ToInt32(BL_Common.Common.Enum_Common_Status.Authorize)
                                || Convert.ToInt32(varStatusValue) == Convert.ToInt32(BL_Common.Common.Enum_Common_Status.Hold)
                                || Convert.ToInt32(varStatusValue) == Convert.ToInt32(BL_Common.Common.Enum_Common_Status.Canceled))
                            {
                            }
                            else
                            {                                
                                cmbStatusset.Items.Remove(cmbStatusset.Items.FindItemByValue(varStatusValue));
                            }

                        }

                        
                        cmbStatusset.Enabled = true;
                        btnSave.Enabled = true;
                    }
                    else if (Convert.ToInt32(hdfStatusID.Value) == Convert.ToInt32(BL_Common.Common.Enum_Common_Status.Authorize))
                    {


                        for (int i = 0; i < arrStatusValues.Length; i++)
                        {
                            string varStatusValue = arrStatusValues[i].ToString();

                            if(Convert.ToBoolean(hdfIsDirectSale.Value) == true)
                            {
                                if (Convert.ToInt32(varStatusValue) == Convert.ToInt32(BL_Common.Common.Enum_Common_Status.ShortClose)
                               || Convert.ToInt32(varStatusValue) == Convert.ToInt32(BL_Common.Common.Enum_Common_Status.Hold)
                                )
                                {
                                }
                                else
                                {
                                    cmbStatusset.Items.Remove(cmbStatusset.Items.FindItemByValue(varStatusValue));
                                }
                            }
                            else
                            {
                                if ( Convert.ToInt32(varStatusValue) == Convert.ToInt32(BL_Common.Common.Enum_Common_Status.Hold)
                               || Convert.ToInt32(varStatusValue) == Convert.ToInt32(BL_Common.Common.Enum_Common_Status.Canceled))
                                {
                                }
                                else
                                {
                                    cmbStatusset.Items.Remove(cmbStatusset.Items.FindItemByValue(varStatusValue));
                                }
                            }
                           

                        }
                        cmbStatusset.Enabled = true;
                        btnSave.Enabled = true;
                    }

                    else if (Convert.ToInt32(hdfStatusID.Value) == Convert.ToInt32(BL_Common.Common.Enum_Common_Status.Hold))
                    {
                        for (int i = 0; i < arrStatusValues.Length; i++)
                        {
                            string varStatusValue = arrStatusValues[i].ToString();

                            if (Convert.ToInt32(varStatusValue) == Convert.ToInt32(BL_Common.Common.Enum_Common_Status.Authorize))
                            {
                            }
                            else
                            {
                                cmbStatusset.Items.Remove(cmbStatusset.Items.FindItemByValue(varStatusValue));
                            }
                        }
                        cmbStatusset.Enabled = true;
                        btnSave.Enabled = true;

                    }
                    else if (Convert.ToInt32(hdfStatusID.Value) == Convert.ToInt32(BL_Common.Common.Enum_Common_Status.ShortClose) ||
                       Convert.ToInt32(hdfStatusID.Value) == Convert.ToInt32(BL_Common.Common.Enum_Common_Status.Canceled) ||
                        Convert.ToInt32(hdfStatusID.Value) == Convert.ToInt32(BL_Common.Common.Enum_Common_Status.Closed)
                       )
                    {
                        btnSave.Enabled = false;
                        cmbStatusset.Items.Clear();
                        cmbStatusset.Enabled = false;
                    }

                }

                //ViewState["Search_From_TextChange"] = true;
                //btnSearch_Click(sender, e);
                //txtSaleOrderNo.Visible = true;
            }
            else
            {
                //btnClear_Click(null, null);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleOrderNo);
            }

        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (txtSaleOrderNo.Text == null || txtSaleOrderNo.Text == "")
            {
                ajxmngr.Alert("Please Sale Order No");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleOrderNo);
                return;
            }

            SqlCommand SQL_MyCommand;
            SqlTransaction SQL_MyTran;
            SQL_MyCommand = new SqlCommand();
            SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;

            SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
            SQL_MyTran = null;
            SQL_MyCommand.Transaction = SQL_MyTran;
            int varReturnVal = 0;

            try
            {
                varReturnVal = (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder,
                Convert.ToInt32(hdfSaleOrderNo.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrderNo.Value),
                 Convert.ToInt32(hdfSaleOrderRefID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrderRefID.Value),
                 Convert.ToByte(cmbStatusset.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatusset.SelectedValue), 0, false, 0, SQL_MyTran, SQL_MyCommand.Connection));

                ajxmngr.Alert("Record Updated Successfully.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleOrderNo);
                btnClear_Click(null, null);
                //btnGetDetails_Click(null, null);
            }
            catch (SqlException ex)
            {
                varReturnVal = ex.Number;
                ajxmngr.Alert(ex.Message);
            }
            catch (Exception ex)
            {
                varReturnVal = -1;
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
            finally
            {
                if (SQL_MyCommand.Connection.State == ConnectionState.Open && SQL_MyTran == null)
                {
                    SQL_MyCommand.Connection.Dispose();
                }
            }

            //if (varReturnVal == 0)
            //{

            //    // Status Authorized than send SMS
            //    if (Convert.ToByte(cmbStatusset.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatusset.SelectedValue) == 2)
            //    {
            //        string SMSMessageTemplate = "";

            //        //SMSMessageTemplate = new BL_Common.Form_Common_Method().GetSMSMessageText(varSoftwareSubComponentID, SQL_MyTran);
            //        SMSMessageTemplate = new BL_Common.Form_Common_Method().Get_Auto_SMS_EventSmsMessageText((int)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrderDashboard, objLogin_Information.LoginOrganizationUnitID, SQL_MyTran);

            //        if (!String.IsNullOrEmpty(SMSMessageTemplate))
            //        {


            //            {

            //                SMSMessageTemplate = SMSMessageTemplate.Replace("<<DOCTOR>>", "Doctor");
            //                SMSMessageTemplate = SMSMessageTemplate.Replace("<<PATIENT_NAME>>", "Test");
            //                SMSMessageTemplate = SMSMessageTemplate.Replace("<<AMOUNT>>", "Test");
            //                SMSMessageTemplate = SMSMessageTemplate.Replace("<<LINK>>", "Test");
            //                SMSMessageTemplate = SMSMessageTemplate.Replace("<<CREDIT_CONTROL>>", "Test");
            //                SMSMessageTemplate = SMSMessageTemplate.Replace("<<OU_NAME>>", "Test");

            //                SMSMessageTemplate = SMSMessageTemplate.Replace("(AAA)", "Doctor");
            //                SMSMessageTemplate = SMSMessageTemplate.Replace("(BBB)", "Test");
            //                SMSMessageTemplate = SMSMessageTemplate.Replace("(CCC)", "Test");

            //                //if (SQL_MyDataSet_Detail_Information != null)
            //                //{

            //                //    if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobDeliveryModeID"]) == 1)//Courier
            //                //    {
            //                //        string CourierInfo = Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CourierCode"]) + "- (Tracking No: " + Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OutgoingCourierAWBNo"]) + ")";
            //                //        SMSMessageTemplate = SMSMessageTemplate.Replace("<<DELIVERY_MODE>>", "Courier");
            //                //        SMSMessageTemplate = SMSMessageTemplate.Replace("<<DELIVERY_DESC>>", CourierInfo);
            //                //    }
            //                //    else
            //                //    {
            //                //        string DeliveryBoyInfo = Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DeliveryBoyEmployee"]) + "- (Mobile No: " + Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MobileNumber"]) + ")";
            //                //        SMSMessageTemplate = SMSMessageTemplate.Replace("<<DELIVERY_MODE>>", "Delivery Person");
            //                //        SMSMessageTemplate = SMSMessageTemplate.Replace("<<DELIVERY_DESC>>", DeliveryBoyInfo);
            //                //    }

            //                //}
            //                BL_Common.SMSTransationDTO objSMSTransactionDTO = new BL_Common.SMSTransationDTO();
            //                objSMSTransactionDTO.TransactionNumber = "Test123";
            //                objSMSTransactionDTO.CustomerID = 420;
            //                objSMSTransactionDTO.OrganisationUnitID = objLogin_Information.LoginOrganizationUnitID;
            //                objSMSTransactionDTO.SituationDescription = "Job Dispatch";
            //                objSMSTransactionDTO.ScheduledOn = DateTime.Now;
            //                objSMSTransactionDTO.SMSTypeID = 1;
            //                objSMSTransactionDTO.MessageText = SMSMessageTemplate;
            //                objSMSTransactionDTO.SentStatus = false;
            //                objSMSTransactionDTO.CreatedBy = objLogin_Information.LoginUser;
            //                objSMSTransactionDTO.SituationCode = (int)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrderDashboard;
            //                objSMSTransactionDTO.BranchID = 420;
            //                objSMSTransactionDTO.JobEntryNo = "Test 1234";
            //                objSMSTransactionDTO.DoctorID = 420;


            //                BL_Common.Form_Common_Method.Save_SMSTransaction(objSMSTransactionDTO, null);
            //            }
            //        }




            //        ajxmngr.Alert("Record Update Successfully.. ");
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleOrderNo);
            //    }

            //}


          

        }

        //back order report start
        protected void grdBackOrderDashboard_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdBackOrderDashboard.DataSource = (Session["PP_TSaleorder_Detail_DataSet"] as DataSet);
            }
        }
        protected void grdBackOrderDashboard_ItemCreated(object sender, GridItemEventArgs e)
        {
            //Below code has been added by rupesh on 06-07-2019 to restrict Export to Excel based on User access..

            try
            {
                if (Convert.ToBoolean((Session["SD_TSaleOrderDashboard_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                {
                    var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
                    BtnExceltoExcel.Visible = false;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdBackOrderDashboard);

            }


            //End
        }
        protected void grdBackOrderDashboard_PreRender(object source, EventArgs e)
        {
            SQL_MyScreenInitialInformation_DataSet_New = Session["SD_TSaleOrderDashboard_Screen_Initial_Information_Session"] as DataSet;
            RadGrid radgridBackorder = (RadGrid)source;

            //if (Convert.ToBoolean(SQL_MyScreenInitialInformation_DataSet_New.Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Authorize]["Hasprivilege"]) == false)
            //{
            //    radgridBackorder.MasterTableView.GetColumnSafe("Amount").Visible = false;

            //}
            //else
            //{
            //    radgridBackorder.MasterTableView.GetColumnSafe("Amount").Visible = true;
            //}

            //if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            //{
            //    for (int i = 0; i < grdSaleOrderDashboardCustomer.Items.Count; i++)
            //    {
            //        BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdSaleOrderDashboardCustomer, (Session["PP_TSaleorder_Detail_DataSet"] as DataSet).Tables[0], pconst_grdSaleOrderDashboardCustomer_Edit, pconst_grdSaleOrderDashboardCustomer_Delete, i);
            //    }
            //    ViewState["Set_Edit_Delete_Column"] = false;
            //}
        }
        protected void grdBackOrderDashboard_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {

            grdBackOrderDashboard.Rebind();
            ViewState["Set_Edit_Delete_Column"] = true;
        }

        protected void grdBackOrderDashboard_ItemDataBound(object sender, GridItemEventArgs e)
        {
            //SQL_MyScreenInitialInformation_DataSet_New = Session["SD_TSaleOrderDashboard_Screen_Initial_Information_Session"] as DataSet;
            if (e.Item is GridDataItem)
            {
                GridDataItem dataItem = (GridDataItem)e.Item;
                //if (Convert.ToBoolean(SQL_MyScreenInitialInformation_DataSet_New.Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Authorize]["Hasprivilege"]) == false)
                //{
                //    dataItem["Amount"].Visible = false;
                //}
                //else
                //{
                //    dataItem["Amount"].Visible = true;
                //}

                //    GridDataItem dataItem = (GridDataItem)e.Item;
                //    //if (dataItem["Customer"].Text == "Dr. Ketan Patil") //row
                //    //{
                //    //    dataItem.BackColor = System.Drawing.Color.Red;
                //    //    dataItem.ForeColor = System.Drawing.Color.White;

                //    //}
                //    if (dataItem["Status"].Text == "Close" || dataItem["Status"].Text == "Authorize" || dataItem["Status"].Text == "Short Close") //for column
                //    {
                //        dataItem["DeliveryDetails"].Enabled = true;
                //    }
                //    else
                //    {
                //        dataItem["DeliveryDetails"].Enabled = false;
                //    }
                //    double varBalanceUnit = Convert.ToDouble(dataItem["BalanceUnit"].Text);
                //    double varClosingStock = Convert.ToDouble(dataItem["ClosingStock"].Text);

                //    if (varClosingStock < varBalanceUnit)
                //    {
                //        dataItem["TransactionNumber"].BackColor = System.Drawing.Color.Red;
                //        dataItem["TransactionNumber"].ForeColor = System.Drawing.Color.White;
                //    }

            }

        }


        protected void btnBackOrderDashboardExport_Click(object sender, EventArgs e)
        {

            DataTable dt = new DataTable();

            (Session["PP_TSaleorder_Detail_DataSet"] as DataSet).Tables[0].Columns.Remove("ItemID");

            (Session["PP_TSaleorder_Detail_DataSet"] as DataSet).Tables[0].Columns.Remove("DeliveryDetails");
           
            dt = (Session["PP_TSaleorder_Detail_DataSet"] as DataSet).Tables[0].Copy();

            string FileName = "BackOrderDashboardReport";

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


        protected void lnkbtnBackOrderDeliveryDetails_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataSet ds = new DataSet();
            if ((sender as LinkButton).Text == "0")
            {
                ajxmngr.Alert("Nothing to display");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdBackOrderDashboard);
                return;
            }
            int varSaleOrderID = 0;
            int varSaleOrderReferenceID = 0;
            int varCustomerID = 0;
            string varTransactionNumber = "";
            int varOUID = Convert.ToInt32(item["OUID"].Text);
            int varItemID = 0;
            string varOU = "";
            string varCustomer = "";
            varItemID = Convert.ToInt32(item["ItemID"].Text);

            string varItem = "";
            varItem = Convert.ToString(item["Item"].Text);

            tltpOrderDetailsCustomer.Text = "Item : " + varItem;
            
            ds = objWS_ProductionPlanning.Get_SD_SalesOrderDashboardDetailsData(Session, this.Page,
                Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpStartingDate.SelectedDate),
                    Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEndingDate.SelectedDate),
                varSaleOrderID, varCustomerID, varTransactionNumber, false, varOUID, varSaleOrderReferenceID, varItemID);
            grdSaleOrderDashboardOrderDetail.DataSource = ds;
            grdSaleOrderDashboardOrderDetail.DataBind();
            tltpOrderDetalis.Show();
        }


        protected void grdBackOrderDeliveryDetail_ItemCreated(object sender, GridItemEventArgs e)
        {
            //Below code has been added by rupesh on 06-07-2019 to restrict Export to Excel based on User access..
            if (e.Item.ItemType == GridItemType.CommandItem)
            {
                try
                {
                    if (Convert.ToBoolean((Session["SD_TSaleOrderDashboard_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                    {
                        var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
                        BtnExceltoExcel.Visible = false;
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdBackOrderDashboard);

                }

            }
            //End

        }
        //back order report end

        public void ClearAllControls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            cmbStatus.SelectedValue = Convert.ToString(BL_Common.Common.Enum_Common_Status.All);
            txtOrganizationunitcode.Text = "";
            txtOrganizationUnit.Text = "";
            hdfOrganizationunitID.Value = "0";
            hdfOUCalendarStartingDate.Value = Convert.ToString(objLogin_Information.NullDate);
            hdfLoginOULegacyCode.Value = "0";

            txtCustomerCode.Text = "";
            txtCustomerDescription.Text = "";
            hdfCustomerID.Value = "0";

            txtEmployeeCode.Text = "";
            hdfEmplyeeID.Value = "0";
            txtEmployee.Text = "";

            txtItemCode.Text = "";
            txtItem.Text = "";
            hdfItemID.Value = "0";

            optDuration.Checked = true;
            cmbDuration.SelectedIndex = 1;
            optCustomRange.Checked = false;
            Set_Duration_Information(false);
           

            //dtpStartingDate.SelectedDate = null;
            //dtpEndingDate.SelectedDate = null;

            chkShowLessClosingStock.Checked = false;

            txtOrganizationunitcode.ReadOnly = false;
            imgbtnOrganizationunit.Enabled = false;

            if(Session["PP_TSaleorder_Detail_DataSet"] !=null)
            {
                if ((Session["PP_TSaleorder_Detail_DataSet"] as DataSet).Tables[0].Rows.Count > 0)
                {
                    (Session["PP_TSaleorder_Detail_DataSet"] as DataSet).Tables[0].Rows.Clear();
                }
            }
            
            BL_Common.Grid_Common_Function.Clear_Grid(grdSaleOrderDashboardItem);
            grdSaleOrderDashboardItem.DataSource = Session["PP_TSaleorder_Detail_DataSet"] as DataSet;
            grdSaleOrderDashboardItem.DataBind();

            BL_Common.Grid_Common_Function.Clear_Grid(grdSaleOrderDashboardCustomer);
            grdSaleOrderDashboardCustomer.DataSource = Session["PP_TSaleorder_Detail_DataSet"] as DataSet;
            grdSaleOrderDashboardCustomer.DataBind();

            BL_Common.Grid_Common_Function.Clear_Grid(grdBackOrderDashboard);
            grdBackOrderDashboard.DataSource = Session["PP_TSaleorder_Detail_DataSet"] as DataSet;
            grdBackOrderDashboard.DataBind();

            if (txtSaleOrderNo.Text == "")
            {
                btnSave.Enabled = false;
            }
            else
            {
                btnSave.Enabled = true;
            }


        }

        protected void grdSaleOrderDashboardOrderDetail_ItemCommand(object source, GridCommandEventArgs e)
        {
            if (e.CommandName == RadGrid.ExportToExcelCommandName)
            {
                grdSaleOrderDashboardOrderDetail.MasterTableView.GetColumn("DeliveryDetails").Visible = false;
            }
        }

        protected void grdBackOrderDeliveryDetail_ItemCommand(object source, GridCommandEventArgs e)
        {
            if (e.CommandName == RadGrid.ExportToExcelCommandName)
            {
                grdBackOrderDeliveryDetail.MasterTableView.GetColumn("DeliveryDetails").Visible = false;
            }
        }

        protected void grdSaleOrderDashboardOrderDetail_PreRender(object sender, EventArgs e)
        {

            SQL_MyScreenInitialInformation_DataSet_New = Session["SD_TSaleOrderDashboard_Screen_Initial_Information_Session"] as DataSet;
            RadGrid radgridItem = (RadGrid)sender;

            if (Convert.ToBoolean(SQL_MyScreenInitialInformation_DataSet_New.Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Authorize]["Hasprivilege"]) == false)
            {
                radgridItem.MasterTableView.GetColumnSafe("Amount").Visible = false;
                radgridItem.MasterTableView.GetColumnSafe("Rate").Visible = false;
                
            }
            else
            {
                radgridItem.MasterTableView.GetColumnSafe("Amount").Visible = true;
                radgridItem.MasterTableView.GetColumnSafe("Rate").Visible = true;
                
            }
        }
    }
    
}
