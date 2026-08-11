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

namespace DentaSoft.Reports
{
    public partial class pg_pp_Check_Invoice_Reference : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_PP_MCustomerRequestType = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                try
                {
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.pg_pp_Check_Invoice_Reference, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["pg_pp_Check_Invoice_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    cmbType_SelectedIndexChanged(null, null);
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();



                    //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbOU, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, BL_Common.Common.Enum_ComboListType.Clt_Boundid,
                    //   (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID,
                    //   0, objLogin_Information.LoginUserID, false, true);

                    if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User))
                    {
                        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbOrganizationUnit, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, BL_Common.Common.Enum_ComboListType.Clt_Boundid,
                        (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID,
                        0, objLogin_Information.LoginUserID, false, true);
                    }
                    else
                    {
                        cmbOrganizationUnit.SelectedValue = objLogin_Information.LoginOrganizationUnitID.ToString();
                        cmbOrganizationUnit.Visible = false;
                    }
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbTransactionType);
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

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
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
                            }
                        }
                    }
                    break;
            }
        }

        protected void btnPdf_Click(object sender, EventArgs e)
        {
            grdCheckInvoiceReference.ExportSettings.ExportOnlyData = true;
            grdCheckInvoiceReference.ExportSettings.IgnorePaging = true;
            grdCheckInvoiceReference.ExportSettings.OpenInNewWindow = true;
            grdCheckInvoiceReference.DataSource = (ViewState["FinanceTransactionReport"] as DataTable);
            grdCheckInvoiceReference.DataBind();
            grdCheckInvoiceReference.MasterTableView.ExportToPdf();
        }

        protected void grdCheckInvoiceReference_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdCheckInvoiceReference.DataSource = (ViewState["FinanceTransactionReport"] as DataSet).Tables[0];
            }
        }

        protected void btnPdf1_Click(object sender, EventArgs e)
        {
            grdCheckInvoiceReference.ExportSettings.ExportOnlyData = true;
            grdCheckInvoiceReference.ExportSettings.IgnorePaging = true;
            grdCheckInvoiceReference.ExportSettings.OpenInNewWindow = true;
            grdCheckInvoiceReference.DataSource = (ViewState["FinanceTransactionReport"] as DataTable);
            grdCheckInvoiceReference.DataBind();
            grdCheckInvoiceReference.MasterTableView.ExportToPdf();
        }
        #region Get Detail
        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (cmbTransactionType.SelectedValue == "0")
            {
                ajxmngr.Alert("Please select Transaction Type.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbTransactionType);
                return;
            }
            if (txtInvoiceReference.Text == "")
            {
                ajxmngr.Alert("Please Provide Invoice No.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceReference);
                return;
            }
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            DataSet ds = new DataSet();
            ds = objWS_ProductionPlanning.PP_Check_Invoice_Reference(//Convert.ToInt32(cmbOrganizationUnit.SelectedValue),
                    Convert.ToInt32(cmbType.SelectedValue), Convert.ToInt32(cmbTransactionType.SelectedValue), txtInvoiceReference.Text.Trim());

            grdCheckInvoiceReference.DataSource = ds;
            grdCheckInvoiceReference.VirtualItemCount = ds.Tables[0].Rows.Count;
            grdCheckInvoiceReference.CurrentPageIndex = 0;
            grdCheckInvoiceReference.Rebind();
            ViewState["FinanceTransactionReport"] = ds;
        }
        #endregion

        #region Clear_Page_Control
        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
            }
        }

        private void Clear_Page_Control()
        {
            try
            {
                cmbTransactionType.SelectedValue = "2";
                txtInvoiceReference.Text = "";
                grdCheckInvoiceReference.DataSource = null;
                grdCheckInvoiceReference.DataBind();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User))
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbOrganizationUnit, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, BL_Common.Common.Enum_ComboListType.Clt_Boundid,
                    (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID,
                    0, objLogin_Information.LoginUserID, false, true);
                }
                else
                {
                    cmbOrganizationUnit.SelectedValue = objLogin_Information.LoginOrganizationUnitID.ToString();
                    cmbOrganizationUnit.Visible = false;
                }
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbTransactionType);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }
        #endregion

        protected void grdCheckInvoiceReference_ColumnCreated(object sender, GridColumnCreatedEventArgs e)
        {
            if (
            e.Column.UniqueName == "Rate" ||
            e.Column.UniqueName == "Amount" ||
            e.Column.UniqueName == "Consumable Unit Rate" ||
            e.Column.UniqueName == "Consumable Unit Amount" ||
            e.Column.UniqueName == "Amount INR" ||
            e.Column.UniqueName == "Exchange Rate" ||
            e.Column.UniqueName == "TCDAmount" ||
            e.Column.UniqueName == "Invoice TCD Amount" ||
            e.Column.UniqueName == "External TCD Amount" ||
            e.Column.UniqueName == "Consumable Unit Rate" ||
            e.Column.UniqueName == "Consumable Unit Invoice TCD Amount" ||
            e.Column.UniqueName == "Consumable Unit External TCD Amount" ||
            e.Column.UniqueName == "Consumable Unit Amount (INR)" ||
            e.Column.UniqueName == "TCD" ||
            e.Column.UniqueName == "Amount (INR)" ||
            e.Column.UniqueName == "T % C Amount" ||
            e.Column.UniqueName == "Amount Consumed" ||
            e.Column.UniqueName == "Discount" ||
            e.Column.UniqueName == "Transfer Rate" ||
            e.Column.UniqueName == "Transfer Amount"
                )
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.DataFormatString = "{0:f2}";
            }
            if (e.Column.UniqueName == "Transaction Date" || e.Column.UniqueName == "PO Date" || e.Column.UniqueName == "Transaction date")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.DataFormatString = "{0:d}";
            }
        }

        protected void cmbTransactionType_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (ViewState["FinanceTransactionReport"] != null)
            {
                (ViewState["FinanceTransactionReport"] as DataSet).Tables[0].Rows.Clear();
                grdCheckInvoiceReference.DataSource = null;
                //grdCheckInvoiceReference.DataSource = (ViewState["FinanceTransactionReport"] as DataSet).Tables[0];
                grdCheckInvoiceReference.VirtualItemCount = (ViewState["FinanceTransactionReport"] as DataSet).Tables[0].Rows.Count;
                grdCheckInvoiceReference.CurrentPageIndex = 0;
                grdCheckInvoiceReference.Rebind();
            }
        }

        protected void grdCheckInvoiceReference_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            grdCheckInvoiceReference.Rebind();
        }

        protected void cmbType_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (Convert.ToByte(cmbType.SelectedValue) == 1)
            {
                foreach (RadComboBoxItem BoxItem in cmbTransactionType.Items)
                {
                    if (BoxItem.Value == "12023" || BoxItem.Value == "12025" || BoxItem.Value == "12173" || BoxItem.Value == "12022" || BoxItem.Value == "12031" || BoxItem.Value == "12136" || BoxItem.Value == "12079" || BoxItem.Value == "1028" || BoxItem.Value == "12114")
                    {
                        cmbTransactionType.SelectedValue = "0";
                        BoxItem.Visible = false;
                    }
                    else

                        BoxItem.Visible = true;
                }
            }
            else if (Convert.ToByte(cmbType.SelectedValue) == 2)
            {
                foreach (RadComboBoxItem BoxItem in cmbTransactionType.Items)
                {
                    if (BoxItem.Value == "12018" || BoxItem.Value == "12002" || BoxItem.Value == "12175" || BoxItem.Value == "12015" || BoxItem.Value == "12084" || BoxItem.Value == "12003" || BoxItem.Value == "12103" || BoxItem.Value == "12102" || BoxItem.Value == "12079" || BoxItem.Value == "1028" || BoxItem.Value == "12114")
                    {
                        cmbTransactionType.SelectedValue = "0";
                        BoxItem.Visible = false;
                    }
                    else
                        BoxItem.Visible = true;
                }
            }
            else
            {
                foreach (RadComboBoxItem BoxItem in cmbTransactionType.Items)
                {
                    if (BoxItem.Value == "12023" || BoxItem.Value == "12025" || BoxItem.Value == "12173" || BoxItem.Value == "12022" || BoxItem.Value == "12031" || BoxItem.Value == "12136" || BoxItem.Value == "12018" || BoxItem.Value == "12002" || BoxItem.Value == "12175" || BoxItem.Value == "12015" || BoxItem.Value == "12084" || BoxItem.Value == "12003" || BoxItem.Value == "12103" || BoxItem.Value == "12102")
                    {
                        cmbTransactionType.SelectedValue = "0";
                        BoxItem.Visible = false;
                    }
                    else
                        BoxItem.Visible = true;
                }
            }
        }

        protected void grdCheckInvoiceReference_ItemCreated(object sender, GridItemEventArgs e)
        {
            //Below code has been added by amit on 08-07-2019 to restrict Export to Excel based on User access..
            if (e.Item.ItemType == GridItemType.CommandItem)
            {
                try
                {
                    if (Convert.ToBoolean((Session["pg_pp_Check_Invoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                    {
                        var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
                        BtnExceltoExcel.Visible = false;
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCheckInvoiceReference);
                  
                }
               
            }
            //End
        }
    }
}
