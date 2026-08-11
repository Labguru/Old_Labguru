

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

namespace DentaSoft.ProductionPlanning1
{
    public partial class pg_pp_TProcess_Wise_HoursDetail : System.Web.UI.Page
    {
        #region Varibles_Declaration

        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;

        #endregion
        const string pconst_Is_Process_Fixed = "Is_Process_Fixed";
        const string pconst_ProcessID = "ProcessID";
        const string pconst_ProcessCode = "ProcessCode";
        const string pconst_Process = "Process";

        const string pconst_Is_Dept_Fixed = "Is_Dept_Fixed";
        const string pconst_DeptID = "DeptID";
        const string pconst_DeptCode = "DeptCode";
        const string pconst_Dept = "Dept";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {

                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    //*** Screen wise changes for softwaresubcomponent
                    ViewState["DueDate_Edit_Row_Warehouse"] = true;
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_Process_Wise_HoursDetail, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["Dashboard_duedate_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();


                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmblocation, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MLocation, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_LocationTypeID.Production);
                    const string pconst_LOC = "LOC";
                    HttpCookie LOC = Request.Cookies[pconst_LOC];
                    string varLocation = LOC == null ? "" : LOC[pconst_LOC];
                    const string pconst_LOCID = "LocationID";
                    HttpCookie LOCID = Request.Cookies[pconst_LOCID];
                    int varLocationID = 0;
                    if (LOCID != null)
                    {
                        varLocationID = Convert.ToInt32(LOCID[pconst_LOCID] == "" ? "0" : LOCID[pconst_LOCID]);
                        cmblocation.SelectedValue = varLocationID.ToString();
                    }
                    if (varLocation == "" && objLogin_Information.LoginUserID != 1)
                    {
                        //pnlMain.Visible = false;
                        ajxmngr.Alert("Alert : Please ask Admin to set Process Location for this system!");
                        //lblMessage.Text = "Alert : Please ask Admin to set Process Location for this system!";
                        return;
                    }
                    else
                    {
                        lblScreenInformation.Text = "PROCESS WISE HOURS DETAIL FOR LOCATION :";

                    }

                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdDepartmentWise);
                    ViewState["DepartmentWise"] = SQL_MyDataSet_Detail_Information.Copy();
                    grdDepartmentWise.DataSource = SQL_MyDataSet_Detail_Information;
                    grdDepartmentWise.DataBind();
                    RefreshGrid();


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



        protected void cmblocation_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            RefreshGrid();
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {

                //ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
            }
        }

        void btnAutoRefresh_Click(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        private void RefreshGrid()
        {

            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataSet MyDataset = new DataSet();

            MyDataset = new BL_Common.Form_Common_Method().View_TProcesswiseHourDetail(
                0, 0, objLogin_Information.LoginOrganizationUnitID, "", Convert.ToInt32(cmblocation.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmblocation.SelectedValue));

            ViewState["DepartmentWise"] = MyDataset;
            ViewState["DueDate_Edit_Row_Warehouse"] = true;
             
            // lblRecordCount.Text = "No of Record(s) : " + MyDataset.Rows.Count;
            grdDepartmentWise.DataSource = MyDataset;
            grdDepartmentWise.DataBind();
            if (MyDataset != null && MyDataset.Tables[0].Rows.Count == 0)
            {
                ajxmngr.Alert("Record Not Found ");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDepartmentWise);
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
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            switch (Convert.ToInt16(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }

            }
            Session[BL_Common.Common.Const_Search_Component_Session] = null;
            hdfSoftwareSubComponentID.Value = "";
        }

        protected void grdDepartmentWise_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["DueDate_Edit_Row_Warehouse"] == true)
            {
                for (int i = 0; i < grdDepartmentWise.Items.Count; i++)
                {
                    grdDepartmentWise.Items[i].Edit = true;
                }
                grdDepartmentWise.Rebind();
            }
            ViewState["DueDate_Edit_Row_Warehouse"] = false;
        }
        protected void grdDepartmentWise_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdDepartmentWise.DataSource = (ViewState["DepartmentWise"] as DataTable);
            }
        }

        protected void grdDepartmentWise_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            grdDepartmentWise.Rebind();
        }

        protected void grdDepartmentWise_ItemDataBound(object sender, GridItemEventArgs e)
        {

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;


                if ((item["1 Hr"].FindControl("lnkbtn2Hr") as LinkButton).Text == "0")
                {
                    (item["1 Hr"].FindControl("lnkbtn2Hr") as LinkButton).Enabled = false;
                }
                else
                {
                    (item["1 Hr"].FindControl("lnkbtn2Hr") as LinkButton).Enabled = true;
                }

                if ((item["2 Hr"].FindControl("lnkbtn4Hr") as LinkButton).Text == "0")
                {
                    (item["2 Hr"].FindControl("lnkbtn4Hr") as LinkButton).Enabled = false;
                }
                else
                {
                    (item["2 Hr"].FindControl("lnkbtn4Hr") as LinkButton).Enabled = true;
                }

                if ((item["3 Hr"].FindControl("lnkbtn6Hr") as LinkButton).Text == "0")
                {
                    (item["3 Hr"].FindControl("lnkbtn6Hr") as LinkButton).Enabled = false;
                }
                else
                {
                    (item["3 Hr"].FindControl("lnkbtn6Hr") as LinkButton).Enabled = true;
                }
                if ((item["4 Hr"].FindControl("lnkbtn9Hr") as LinkButton).Text == "0")
                {
                    (item["4 Hr"].FindControl("lnkbtn9Hr") as LinkButton).Enabled = false;
                }
                else
                {
                    (item["4 Hr"].FindControl("lnkbtn9Hr") as LinkButton).Enabled = true;
                }
                if ((item["5 Hr"].FindControl("lnkbtn12Hr") as LinkButton).Text == "0")
                {
                    (item["5 Hr"].FindControl("lnkbtn12Hr") as LinkButton).Enabled = false;
                }
                else
                {
                    (item["5 Hr"].FindControl("lnkbtn12Hr") as LinkButton).Enabled = true;
                }
                if ((item["Count"].FindControl("lnkbtn15Hr") as LinkButton).Text == "0")
                {
                    (item["Count"].FindControl("lnkbtn15Hr") as LinkButton).Enabled = false;
                }
                else
                {
                    (item["Count"].FindControl("lnkbtn15Hr") as LinkButton).Enabled = true;
                }

            }

        }
        protected void btnPrint_Click(object sender, EventArgs e)
        {

            ExportToExcel(ViewState["DepartmentWise"] as DataSet);


        }
        private void ExportToExcel(DataSet MyDataset)
        {
            DataTable dt = new DataTable();

            dt = MyDataset.Tables[0].Copy();

            string FileName = lblScreenInformation.Text;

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

        protected void btnGetDetails_Click(object sender, EventArgs e)
        {
            RefreshGrid();

        }


        protected void lnkbtnStatus_Click(object sender, EventArgs e)
        {
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataSet MyDataset = new DataSet();
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            if ((sender as LinkButton).Text == "0")
            {
                ajxmngr.Alert("Nothing to display");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDepartmentDetails);
                return;

            }

            int varProcessID = 0;
            string varProcess = "";
            int varSituationID = 1;

            //byte DueFlag = 0;


            string Hours = string.Empty;
            string HeaderText = string.Empty;
            if ((sender as LinkButton).ID == "lnkbtn2Hr")
            {
                Hours = "1";
                HeaderText = grdDepartmentWise.MasterTableView.Columns[1].HeaderText;
            }
            else if ((sender as LinkButton).ID == "lnkbtn4Hr")
            {
                Hours = "2";
                HeaderText = grdDepartmentWise.MasterTableView.Columns[2].HeaderText;
            }
            else if ((sender as LinkButton).ID == "lnkbtn6Hr")
            {
                Hours = "3";
                HeaderText = grdDepartmentWise.MasterTableView.Columns[3].HeaderText;
            }
            else if ((sender as LinkButton).ID == "lnkbtn9Hr")
            {
                Hours = "4";
                HeaderText = grdDepartmentWise.MasterTableView.Columns[4].HeaderText;
            }
            else if ((sender as LinkButton).ID == "lnkbtn12Hr")
            {
                Hours = "5";
                HeaderText = grdDepartmentWise.MasterTableView.Columns[5].HeaderText;
            }
            else if ((sender as LinkButton).ID == "lnkbtn15Hr")
            {
                Hours = "6";
                HeaderText = grdDepartmentWise.MasterTableView.Columns[6].HeaderText;
            }

            varProcessID = Convert.ToInt32((ViewState["DepartmentWise"] as DataSet).Tables[0].Rows[item.ItemIndex]["ProcessID"]);
            varProcess = Convert.ToString((ViewState["DepartmentWise"] as DataSet).Tables[0].Rows[item.ItemIndex]["Process"]);


            MyDataset = new BL_Common.Form_Common_Method().View_TProcesswiseHourDetail(
               varProcessID, varSituationID,
               objLogin_Information.LoginOrganizationUnitID, Hours, Convert.ToInt32(cmblocation.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmblocation.SelectedValue));


            // int ResultCount = MyDataset.DefaultView.ToTable(true, "Imp. No.").Rows.Count;
            ViewState["DepartmentWiseDetails"] = MyDataset;
            grdDepartmentDetails.DataSource = MyDataset;
            grdDepartmentDetails.DataBind();
            lblContact.Text = "  Process - " + varProcess + " " + "For " + HeaderText;
            lblContact.Font.Bold = true;
            tltpDepartmentDetails.Show();

        }



        private void Clear_Grid()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdDepartmentWise);
            ViewState["DepartmentWise"] = SQL_MyDataSet_Detail_Information.Copy();
            grdDepartmentWise.DataSource = SQL_MyDataSet_Detail_Information;
            grdDepartmentWise.DataBind();
        }

        protected void grdDepartmentDetails_ItemCreated(object sender, GridItemEventArgs e)
        {
            //Below code has been added by amit on 06-07-2019 to restrict Export to Excel based on User access..
            if (e.Item.ItemType == GridItemType.CommandItem)
            {
                try
                {
                    if (Convert.ToBoolean((Session["Dashboard_duedate_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                    {
                        var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
                        BtnExceltoExcel.Visible = false;
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDepartmentDetails);

                }

            }

        }

        protected void grdDepartmentWise_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item.ItemType == GridItemType.CommandItem)
            {
                try
                {
                    if (Convert.ToBoolean((Session["Dashboard_duedate_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                    {
                        var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
                        BtnExceltoExcel.Visible = false;
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDepartmentDetails);

                }
            }
        }

        protected void grdDepartmentWise_ExcelExportCellFormatting(object source, ExcelExportCellFormattingEventArgs e)
        {
            GridDataItem item = e.Cell.Parent as GridDataItem;
            if (e.FormattedColumn.UniqueName == "2 Hr")
            {
                item.FindControl("lnkbtn2Hr").Visible = false;
                item.FindControl("lbl2Hr").Visible = true;
            }
            else if (e.FormattedColumn.UniqueName == "4 Hr")
            {
                item.FindControl("lnkbtn4Hr").Visible = false;
                item.FindControl("lbl4Hr").Visible = true;
            }

            else if (e.FormattedColumn.UniqueName == "6 Hr")
            {
                item.FindControl("lnkbtn6Hr").Visible = false;
                item.FindControl("lbl6Hr").Visible = true;
            }
            else if (e.FormattedColumn.UniqueName == "9 Hr")
            {
                item.FindControl("lnkbtn9Hr").Visible = false;
                item.FindControl("lbl9Hr").Visible = true;
            }
            else if (e.FormattedColumn.UniqueName == "12 Hr")
            {
                item.FindControl("lnkbtn12Hr").Visible = false;
                item.FindControl("lbl12Hr").Visible = true;
            }

            else if (e.FormattedColumn.UniqueName == "Count")
            {
                item.FindControl("lnkbtn15Hr").Visible = false;
                item.FindControl("lbl15Hr").Visible = true;
            }
        }
    }
}

