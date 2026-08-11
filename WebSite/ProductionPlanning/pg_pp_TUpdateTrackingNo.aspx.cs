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
using System.Web.UI.HtmlControls;
using System.Collections;

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_TUpdateTrackingNo : System.Web.UI.Page
    {
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;

        #region Clear_Page_Control

        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            try
            {
                hdfCustomerID.Value = "";
                txtCustomerCode.Text = "";
                txtCustomer.Text = "";
                hdfBillingBranchID.Value = "";
                txtBillingBranchCode.Text = "";
                txtBillingBranch.Text = "";
                txtTrackingno.Text = "";
                dtpStartDate.SelectedDate = null;
                dtpEndDate.SelectedDate = null;
                grdUpdateTrackingNo.DataSource = null;
                grdUpdateTrackingNo.DataBind();

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);

                throw ex;
            }
        }

        #endregion

        protected void dtpInvoiceDate_SelectedDateChanged(object sender, EventArgs e)
        {
            RefreshGrid();
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                try
                {

                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                    dtpInvoiceDate.SelectedDate = objLogin_Information.ServerDate;
                    RefreshGrid();
                  //  BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode, txtCustomerCode.ID, imgbtnCustomer.ID, "", 0, "");
                  //  BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtBillingBranchCode, txtBillingBranchCode.ID, imgbtnBillingBranchCode.ID, "", 0, "");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                }
            }
        }

        protected void imgbtnCustomer_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerCode_TextChanged(sender, e);
        }
        protected void imgbtnBillingBranchCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtBillingBranchCode_TextChanged(sender, e);
        }
        protected void txtTrackingno_TextChanged(object sender, EventArgs e)
        {
            if (Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value) != 0 &&
                Convert.ToInt32(hdfBillingBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBillingBranchID.Value) != 0 &&
                dtpInvoiceDate.SelectedDate != null)
            {
                if (txtTrackingno.Text != "")
                {
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    int varError_Number = 0;
                    varError_Number = objWS_ProductionPlanning.PP_TCustomerInvoice_ClientService_Insert_TrackingInfo(
                                                Convert.ToDateTime(dtpInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : dtpInvoiceDate.SelectedDate),
                                                Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                                                Convert.ToInt32(hdfBillingBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBillingBranchID.Value), txtTrackingno.Text.Trim(),
                                               objLogin_Information.LoginUserID);

                    //$$$ If update into database is sucessful
                    if (varError_Number == 0)
                    {
                        Clear_Page_Control();
                        RefreshGrid();
                    }
                }
            }
            else
            {
                if (dtpInvoiceDate.SelectedDate == null)
                {
                    ajxmngr.Alert("Please provide invoice date");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInvoiceDate);
                }
                if (Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value) == 0)
                {
                    ajxmngr.Alert("Please provide Customer");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                if (Convert.ToInt32(hdfBillingBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBillingBranchID.Value) == 0)
                {
                    ajxmngr.Alert("Please provide office");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBillingBranchCode);
                }
            }

        }
        private void RefreshGrid()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            grdUpdateTrackingNo.DataSource = objWS_ProductionPlanning.PP_TCustomerInvoice_ClientService_Search_Tracking_Information(
                                       Convert.ToDateTime(dtpInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : dtpInvoiceDate.SelectedDate),
                                       Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                                       Convert.ToInt32(hdfBillingBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBillingBranchID.Value), 
                                       txtTrackingno.Text.Trim(),
                                       Convert.ToDateTime(dtpStartDate.SelectedDate == null ? objLogin_Information.NullDate : dtpStartDate.SelectedDate),
                                       Convert.ToDateTime(dtpEndDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEndDate.SelectedDate)
                                       );
            grdUpdateTrackingNo.DataBind();
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);


        }
        protected void txtCustomerCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            if (dtpInvoiceDate.SelectedDate != null)
            {
                DataRow My_DataRow; DataSet My_DataSet = new DataSet();
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtCustomerCode.Text.Trim(), false, false, true, 0, 0);
                ViewState["ImageButtonClicked"] = false;
                hdfCustomerID.Value = My_DataRow["ID"].ToString();
                txtCustomerCode.Text = My_DataRow["Code"].ToString();
                txtCustomer.Text = My_DataRow["Description"].ToString();
                hdfBillingBranchID.Value = My_DataRow["BranchID"].ToString();
                txtBillingBranchCode.Text = My_DataRow["BranchCode"].ToString();
                txtBillingBranch.Text = My_DataRow["Branch"].ToString();

                if (My_DataRow["Description"].ToString() == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                else
                {
                    if (txtBillingBranchCode.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBillingBranchCode);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTrackingno);
                    }
                }
            }
            else
            {
                ajxmngr.Alert("Please provide invoice date");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInvoiceDate);
            }
        }
        protected void txtBillingBranchCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value) != 0)
            {
                DataRow My_DataRow; DataSet My_DataSet = new DataSet();
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, txtBillingBranchCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtBillingBranchCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), 0, "", txtBillingBranchCode.Text.Trim(), 0, false, 0, true);
                ViewState["ImageButtonClicked"] = false;

                hdfBillingBranchID.Value = My_DataRow["ID"].ToString();
                txtBillingBranchCode.Text = My_DataRow["Code"].ToString();
                txtBillingBranch.Text = My_DataRow["Description"].ToString();

                if (hdfBillingBranchID.Value != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTrackingno);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBillingBranchCode);
                }
            }
            else
            {
                txtBillingBranchCode.Text = "";
                ajxmngr.Alert("Please Provide Customer");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
            }
            catch (Exception  ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }
        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
            if (varSearchComponent.Length > 1)
            {
                switch (Convert.ToInt16(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
                {
                    case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.GlobalKeyPress:
                        {
                            BL_Common.Form_Common_Method.Open_Global_Page(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                            hdfSoftwareSubComponentID.Value = "";
                        }
                        break;

                    case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                        {
                            BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCreditCases);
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
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info:
                                        {
                                            if (varSearchComponent[2].ToString() == txtBillingBranchCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfBillingBranchID);
                                                varControlArrayList.Add(txtBillingBranchCode);
                                                varControlArrayList.Add(txtBillingBranch);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                if (hdfBillingBranchID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTrackingno);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBillingBranchCode);
                                                }
                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch:
                                        {
                                            if (varSearchComponent[2].ToString() == txtCustomerCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfCustomerID);
                                                varControlArrayList.Add(txtCustomerCode);
                                                varControlArrayList.Add(txtCustomer);
                                                varControlArrayList.Add(hdfBillingBranchID);
                                                varControlArrayList.Add(txtBillingBranchCode);
                                                varControlArrayList.Add(txtBillingBranch);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_13, varSearchComponent.Length);
                                                if (hdfCustomerID.Value == "")
                                                {

                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                                }
                                                else
                                                {
                                                    if (txtBillingBranchCode.Text == "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBillingBranchCode);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTrackingno);
                                                    }
                                                }
                                            }

                                        }
                                        break;
                                }
                            }
                            Session[BL_Common.Common.Const_Search_Component_Session] = null;
                            hdfSoftwareSubComponentID.Value = "";
                            hdfSearchComponent.Value = "";
                        }
                        break;
                }
            }
            // }
        }

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void btnGetDetails_Click(object sender, EventArgs e)
        {
            //Start Date and EndDate both should be selected if any otherwise OK
            if (dtpStartDate.SelectedDate != null || dtpEndDate.SelectedDate != null)
            {
                if (dtpStartDate.SelectedDate == null)
                {
                    ajxmngr.Alert("Both date should be selected.");
                    dtpStartDate.Focus();
                    return;
                }
                if (dtpEndDate.SelectedDate == null)
                {
                    ajxmngr.Alert("Both date should be selected.");
                    dtpEndDate.Focus();
                    return;
                }

            }
            RefreshGrid();
        }
    }
}


