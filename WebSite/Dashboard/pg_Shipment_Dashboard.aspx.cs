using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;
using Telerik.Web.UI;
using System.Configuration;
using System.Collections;
using System.IO;

namespace DentaSoft.Dashboard
{
    public partial class pg_Shipment_Dashboard : System.Web.UI.Page
    {
        #region Varibles_Declaration
        const byte pconstDataSet_Table_ShipmentDashboard_Dashboard = 0;
        WS_DentaSoft.WS_ProductionPlanning objWSProductionPlanning;

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWSProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWSProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_Shipment_Dashboard, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["pg_Shipment_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    ViewState["SetReadOnlyColumn_Attachment"] = true;
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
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


                    ViewShipmentDashboard_ReportSet();
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
                    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                   if (Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["IsFrench"]) == true)
                       BL_Common.Form_Common_Method.Set_Screen_Control_Text(SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmShipmentDashboard);

                    //BL_Common.Form_Common_Method.InsertPageContolLableInMultiLanguage(frmShipmentDashboard, 3153, 4, "", "labguru", "Common_I18N_New", 0);

                }
                catch (Exception ex)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
                finally
                {
                    objWSProductionPlanning = null;
                }
            }
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {

            DataTable dt = new DataTable();
            (ViewState["PP_RescheduledCases_Dashboard_DataSet"] as DataSet).Tables[0].Columns.Remove("Edit");
            (ViewState["PP_RescheduledCases_Dashboard_DataSet"] as DataSet).Tables[0].Columns.Remove("Delete");
            (ViewState["PP_RescheduledCases_Dashboard_DataSet"] as DataSet).Tables[0].Columns.Remove("CourierRegisterID");
            (ViewState["PP_RescheduledCases_Dashboard_DataSet"] as DataSet).Tables[0].Columns.Remove("JobDeliveryID");
            (ViewState["PP_RescheduledCases_Dashboard_DataSet"] as DataSet).Tables[0].Columns.Remove("ReferenceID");
            (ViewState["PP_RescheduledCases_Dashboard_DataSet"] as DataSet).Tables[0].Columns.Remove("ThirdPartyCustomerCode");
            dt = (ViewState["PP_RescheduledCases_Dashboard_DataSet"] as DataSet).Tables[0].Copy();

            string FileName = "Shipment_Dashboard";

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

        /*protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (Page.IsValid)
                {

                    if ((grdShipmentDashboard.EditItems.Count != 0) || (grdShipmentDashboard.MasterTableView.IsItemInserted == true))
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdShipmentDashboard);
                        return;
                    }

                    objWSProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    DataSet ds_result = new DataSet();
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                    int varReturn = 0;
                    ds_result = (ViewState["PP_RescheduledCases_Dashboard_DataSet"] as DataSet);

                    for (int i = 0; i < ds_result.Tables[0].Rows.Count; i++)
                    {
                        objWSProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                        if (ds_result.Tables[0].Rows[i]["StatusID"].ToString().Equals("3") && ds_result.Tables[0].Rows[i]["DeliveryDate"].ToString().Equals(""))
                        {
                            ajxmngr.Alert("Please provide Delivery Date.");
                            BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdShipmentDashboard, i, "StatusID", true);                        
                            return;
                        }
                    }

                    varReturn = objWSProductionPlanning.Save_Detail_Information(objLogin_Information.LoginUserID, (ViewState["PP_RescheduledCases_Dashboard_DataSet"] as DataSet));

                    if (varReturn == 0)
                    {
                        ajxmngr.Alert("Record(s) saved successfully.");
                        DataSet SQL_MyDataSet_Detail_Information = new DataSet();

                        SQL_MyDataSet_Detail_Information = objWSProductionPlanning.Search_Detail_Information(objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, objLogin_Information.LoginOrganizationUnitID, Convert.ToInt32(cmbDuration.SelectedValue), Convert.ToByte(cmbStatus.SelectedValue));

                        ViewState["PP_RescheduledCases_Dashboard_DataSet"] = SQL_MyDataSet_Detail_Information;
                        ViewState["PP_RescheduledCases_Dashboard_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();


                        grdShipmentDashboard.DataSource = SQL_MyDataSet_Detail_Information;
                        grdShipmentDashboard.VirtualItemCount = (ViewState["PP_RescheduledCases_Dashboard_DataSet"] as DataSet).Tables[pconstDataSet_Table_RescheduledCases_Dashboard].Rows.Count;
                        grdShipmentDashboard.Rebind();
                        //grdShipmentDashboard.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }*/

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });

        }

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }


        protected void ViewShipmentDashboard_ReportSet()
        {
            objWSProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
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

            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            SQL_MyDataSet_Detail_Information = objWSProductionPlanning.ViewShipmentDashboard_ReportSet(objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, objLogin_Information.LoginOrganizationUnitID, Convert.ToInt32(cmbDuration.SelectedValue), varSelectedOU.Substring(1), objLogin_Information.LoginOrganizationUnitID == 0 ? cmbOU.Items.Count == varSelectedOUCount ? true : false : false);

            ViewState["PP_RescheduledCases_Dashboard_DataSet"] = SQL_MyDataSet_Detail_Information;
            ViewState["PP_RescheduledCases_Dashboard_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();

            lblRecordCount.Visible = true;
            lblRecordCount.Text = "No of Record(s) : " + SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;

            grdShipmentDashboard.DataSource = SQL_MyDataSet_Detail_Information;
            grdShipmentDashboard.VirtualItemCount = (ViewState["PP_RescheduledCases_Dashboard_DataSet"] as DataSet).Tables[pconstDataSet_Table_ShipmentDashboard_Dashboard].Rows.Count;
            grdShipmentDashboard.Rebind();
        }

        protected void cmbDuration_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            ViewShipmentDashboard_ReportSet();
        }

        //protected void cmbStatus_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        //{
        //    ViewShipmentDashboard_ReportSet();
        //}

        protected void grdShipmentDashboard_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdShipmentDashboard.DataSource = (ViewState["PP_RescheduledCases_Dashboard_DataSet"] as DataSet);
            }
        }

        protected void grdShipmentDashboard_PreRender(object sender, EventArgs e)
        {
            if ((bool)ViewState["SetReadOnlyColumn_Attachment"] == true)
            {
                for (int i = 0; i < grdShipmentDashboard.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdShipmentDashboard, (ViewState["PP_RescheduledCases_Dashboard_DataSet"] as DataSet).Tables[0], "Edit", "Delete", i);
                }
                ViewState["SetReadOnlyColumn_Attachment"] = false;
            }
        }

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            try
            {


            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdShipmentDashboard);
            }
        }

        protected void grdShipmentDashboard_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdShipmentDashboard, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdShipmentDashboard, e);


            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdShipmentDashboard, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item["StatusID"].Controls[0] as RadComboBox), (item["Weight"].Controls[0] as RadNumericTextBox));


            }
        }

        protected void grdShipmentDashboard_ItemCreated(object sender, GridItemEventArgs e)
        {

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdShipmentDashboard_Row"] = e;
            }
            if (e.Item.ItemType == GridItemType.CommandItem)
            {
                try
                {
                    if (Convert.ToBoolean(( Session["pg_Shipment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                    {
                        var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
                        BtnExceltoExcel.Visible = false;
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdShipmentDashboard);

                }

            }

        }

        protected void grdShipmentDashboard_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            grdShipmentDashboard.Rebind();
            ViewState["CourierRegister_Edit_Row"] = true;
        }

        protected void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_RescheduledCases_Dashboard_DataSet"];

                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {

                    }
                    else
                    {
                        if (e.Item.OwnerGridID == grdShipmentDashboard.ID)
                        {
                            //Paging
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdShipmentDashboard.PageSize * grdShipmentDashboard.CurrentPageIndex) + e.Item.ItemIndex];
                        }
                    }

                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

                    if (varCompulsary_Column_UniqueName != "")
                    {
                        Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Canceled == false) ///New added @@@@@@@@
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                            }
                            else
                            {
                                if (e.Item.OwnerGridID == grdShipmentDashboard.ID)
                                {
                                    DataSet_Row["Edit"] = true;
                                }
                                ViewState["PP_RescheduledCases_Dashboard_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                e.Canceled = true;
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        protected void grdShipmentDashboard_ItemCommand(object source, GridCommandEventArgs e)
        {
            //pnlAttempt.Visible = false;

            if ((grdShipmentDashboard.EditItems.Count != 0) && (e.CommandName == RadGrid.EditCommandName))
            {
                e.Canceled = true;
                return;
            }

            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset(e);
            }


            if (
                    (e.CommandName == RadGrid.EditCommandName)
                    || (e.CommandName == RadGrid.CancelCommandName)
                    || (e.CommandName == RadGrid.UpdateCommandName)
                    || (e.CommandName == RadGrid.InitInsertCommandName)
                    || (e.CommandName == RadGrid.PerformInsertCommandName)
                    || (e.CommandName == RadGrid.DeleteCommandName)
                )
            {
                ViewState["SetReadOnlyColumn_Attachment"] = true;

                if (e.CommandName == RadGrid.EditCommandName)
                {

                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        ViewState["SetReadOnlyColumn_Attachment"] = true;
                        grdShipmentDashboard.Rebind();
                    }
                }
                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (grdShipmentDashboard.EditItems.Count != 0 || grdShipmentDashboard.MasterTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                }
            }
            
        }

        protected void dsShipmentType_Init(object sender, EventArgs e)
        {

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsShipmentType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_pp_CourierRegisterStatus, 2);
        }

        protected void dsStatus_Init(object sender, EventArgs e)
        {

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_pp_CourierRegisterStatus, 1);
        }
    }
}
