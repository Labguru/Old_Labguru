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

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_Verify_JobCardDashboard : System.Web.UI.Page
    {

        #region Varible_Declaration

        const byte pconstDataSet_Table_Customer = 0;
        const byte pconstDataSet_Table_Customer_Detail = 0;


        const string pconst_grdVerifyJobCartDashboard_Delete = "Delete";
        const string pconst_grdVerifyJobCartDashboard_Edit = "Edit";
        const string pconst_grdVerifyJobCartDashboard_Select = "Select";

        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        int pvarDataSet_RowCounter;

        const int pconst_grdVerifyJobCartDashboard_ColIndex_Delete = 0;
        const int pconst_grdVerifyJobCartDashboard_ColIndex_Edit = 1;
        const int pconst_grdVerifyJobCartDashboard_ColIndex_Select = 2;

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["pp_Dashboard_Verify_JobCart_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["pp_Dashboard_Verify_JobCart_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], false, false, pnlOperationButton, false);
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
            //chkShowAvaliableCoupon.Checked = false;
            cmbUser.SelectedIndex = 0;
            try
            {
                if (Session["PP_JobCartVerify_Detail_DataSet"] != null)
                {
                    (Session["PP_JobCartVerify_Detail_DataSet"] as DataSet).Tables[0].Rows.Clear();
                    grdVerifyJobCartDashboard.DataSource = (Session["PP_JobCartVerify_Detail_DataSet"] as DataSet).Tables[0];
                    grdVerifyJobCartDashboard.DataBind();
                   
                }

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbUser);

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
                WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    //  dtpStartingDate.SelectedDate = DateTime.Now.AddDays(-30).Date;
                    dtpStartingDate.SelectedDate = DateTime.Now.Date;
                    dtpEndingDate.SelectedDate = DateTime.Now.Date;

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_VerifyJobCartDashboard, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["pp_Dashboard_Verify_JobCart_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    //btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    ViewState["Set_Edit_Delete_Column"] = true;
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbUser, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_VerifiedJobCardUser, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                    Set_Operation_Button();
                    btnGetDetails_Click(null, null);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbUser);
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

        protected void cmbUser_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cmbUser.SelectedValue != "" && cmbUser.SelectedIndex != 0)
            {
                btnGetDetails_Click(null, null);
            }
            //else
            //{
            //    cmbUser.SelectedValue = "";
            //    cmbUser.SelectedIndex = 0;
            //    ajxmngr.Alert("Please Select User");
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbUser);
            //}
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

        protected void btnGetDetails_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            try
            {
                if (dtpStartingDate.SelectedDate == null || dtpEndingDate.SelectedDate == null)
                {
                    ajxmngr.Alert("Please Provide Date Range");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
                    return;
                }
                WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet ds = new DataSet();

                ds = objWS_ProductionPlanning.Show_PP_Dashboard_VerifiedJobCardUser( Convert.ToDateTime(dtpStartingDate.SelectedDate), Convert.ToDateTime(dtpEndingDate.SelectedDate),
                     Convert.ToInt32((cmbUser.SelectedItem.FindControl("lblSearchUserID") as Label).Text == null ? "" : (cmbUser.SelectedItem.FindControl("lblSearchUserID") as Label).Text.Trim()), 
                    objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID,objLogin_Information.LoginReferenceID,0);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);
                Session["PP_JobCartVerify_Detail_DataSet"] = ds;
                grdVerifyJobCartDashboard.DataSource = Session["PP_JobCartVerify_Detail_DataSet"];
                grdVerifyJobCartDashboard.VirtualItemCount = (Session["PP_JobCartVerify_Detail_DataSet"] as DataSet).Tables[0].Rows.Count;
                grdVerifyJobCartDashboard.DataBind();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbUser);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbUser);
            }
        }
        /// <summary>
        /// AdDeD bY vIvEk
        /// </summary>
        /// <param name="source"></param>
        /// <param name="e"></param>
        protected void grdVerifyJobCartDashboard_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdVerifyJobCartDashboard.DataSource = (Session["PP_JobCartVerify_Detail_DataSet"] as DataSet);
            }
        }
        protected void grdVerifyJobCartDashboard_ItemCommand(object source, GridCommandEventArgs e)
         {
            if (
                  (e.CommandName == RadGrid.PerformInsertCommandName)
                  || (e.CommandName == RadGrid.UpdateCommandName)
                  || (e.CommandName == RadGrid.DeleteCommandName)
                 )
            {
                Update_Single_Row_In_Dataset(e);

            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                Session["PP_JobCartVerify_Detail_DataSet"] = null;
                Session["PP_JobCartVerify_Detail_DataSet"] = (Session["Admin_TProductCorrection_Detail_DataSet_Original"] as DataSet).Copy();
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
                ViewState["Set_Edit_Delete_Column"] = true;
                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if ((grdVerifyJobCartDashboard.EditItems.Count != 0) || (grdVerifyJobCartDashboard.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }
                }
            }
        }
        protected void grdVerifyJobCartDashboard_PreRender(object source, EventArgs e)
        {
            //if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            //{
            //    for (int i = 0; i < grdVerifyJobCartDashboard.Items.Count; i++)
            //    {
            //        BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdVerifyJobCartDashboard, (Session["PP_JobCartVerify_Detail_DataSet"] as DataSet).Tables[0], pconst_grdVerifyJobCartDashboard_Edit, pconst_grdVerifyJobCartDashboard_Delete, i);
            //    }
            //    ViewState["Set_Edit_Delete_Column"] = false;
            //}
        }
        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_JobCartVerify_Detail_DataSet"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                    }
                    else
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex];
                    }

                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);
                    if (e.Canceled == false)
                    {
                        if (e.Item.OwnerTableView.IsItemInserted)
                        {
                            //DataSet_Row[pconst_grdVerifyJobCartDashboard_Delete] = false;
                            SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                            Session["PP_JobCartVerify_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                        }
                        else
                        {
                            DataSet_Row[pconst_grdVerifyJobCartDashboard_Edit] = true;
                            Session["PP_JobCartVerify_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                        }
                        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdVerifyJobCartDashboard.Items.Count + " );", true);
                        ViewState["Detail_Info_Changed"] = true;
                    }
                }
                else
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_JobCartVerify_Detail_DataSet"];
                    //SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdVerifyJobCartDashboard_Delete] = !Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdVerifyJobCartDashboard_Delete]);
                    //SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdVerifyJobCartDashboard.PageSize * grdVerifyJobCartDashboard.CurrentPageIndex) + e.Item.ItemIndex][pconst_grdVerifyJobCartDashboard_Delete] = !Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdVerifyJobCartDashboard.PageSize * grdVerifyJobCartDashboard.CurrentPageIndex) + e.Item.ItemIndex][pconst_grdVerifyJobCartDashboard_Delete]);
                    Session["PP_JobCartVerify_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch (Exception ex)
            {
                e.Canceled = true;
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }
     

      

        protected void lnkbtnTotalCount_Click(object sender, EventArgs e)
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdVerifyJobCartDashboard);
                return;
            }
            int varuserID = 0;
            varuserID = Convert.ToInt32(item["UserID"].Text);
        
            ds = objWS_ProductionPlanning.Show_PP_Dashboard_VerifiedJobCardUser(Convert.ToDateTime(dtpStartingDate.SelectedDate), Convert.ToDateTime(dtpEndingDate.SelectedDate),
                     varuserID,
                     objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginReferenceID,  1);
            //Added by sudhir 
            //grdVerifyJobCartDashboardDetail.MasterTableView.Columns[1].Visible = false;
            //grdVerifyJobCartDashboardDetail.MasterTableView.Columns[2].Visible = false;
            //grdVerifyJobCartDashboardDetail.MasterTableView.Columns[3].Visible = false;
            //grdVerifyJobCartDashboardDetail.MasterTableView.Columns[4].Visible = false;
            //grdVerifyJobCartDashboardDetail.MasterTableView.Columns[5].Visible = false;
            tltpVerifyJobCartDashboardDetails.Height = 400;
            tltpVerifyJobCartDashboardDetails.Width = 400;
            //end
            grdVerifyJobCartDashboardDetail.DataSource = ds;
            //grdVerifyJobCartDashboard.VirtualItemCount = (Session["PP_JobCartVerify_Detail_DataSet"] as DataSet).Tables[0].Rows.Count;
            grdVerifyJobCartDashboardDetail.DataBind();
            tltpVerifyJobCartDashboardDetails.Show();
        }
    
        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void grdVerifyJobCartDashboard_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {

            grdVerifyJobCartDashboard.Rebind();
            ViewState["Set_Edit_Delete_Column"] = true;
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {

            DataTable dt = new DataTable();
            //(Session["PP_JobCartVerify_Detail_DataSet"] as DataSet).Tables[0].Columns.RemoveAt(0);
            //(Session["PP_JobCartVerify_Detail_DataSet"] as DataSet).Tables[0].Columns.RemoveAt(0);
            //(Session["PP_JobCartVerify_Detail_DataSet"] as DataSet).Tables[0].Columns.RemoveAt(0);
            //(Session["PP_JobCartVerify_Detail_DataSet"] as DataSet).Tables[0].Columns.RemoveAt(0);
            //(Session["PP_JobCartVerify_Detail_DataSet"] as DataSet).Tables[0].Columns.RemoveAt(0);
           
            dt = (Session["PP_JobCartVerify_Detail_DataSet"] as DataSet).Tables[0].Copy();
            dt.Columns.Remove("UserID");
            string FileName = "JobCartVerifyDashboard";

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

        protected void grdVerifyJobCartDashboard_ItemCreated(object sender, GridItemEventArgs e)
        {
            //Below code has been added by rupesh on 06-07-2019 to restrict Export to Excel based on User access..
            if (e.Item.ItemType == GridItemType.CommandItem)
            {
                try
                {
                    if (Convert.ToBoolean((Session["pp_Dashboard_Verify_JobCart_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                    {
                        var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
                        BtnExceltoExcel.Visible = false;
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdVerifyJobCartDashboard);
                   
                }
                
            }
            //End
        }

        protected void grdVerifyJobCartDashboardDetail_ItemCreated(object sender, GridItemEventArgs e)
        {
            //Below code has been added by rupesh on 06-07-2019 to restrict Export to Excel based on User access..
            if (e.Item.ItemType == GridItemType.CommandItem)
            {
                try
                {
                    if (Convert.ToBoolean((Session["pp_Dashboard_Verify_JobCart_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                    {
                        var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
                        BtnExceltoExcel.Visible = false;
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdVerifyJobCartDashboard);

                }

            }
            //End

        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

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
                               
                            }
                            Session[BL_Common.Common.Const_Search_Component_Session] = null;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                    }
                    break;
            }

        }

    }
}
