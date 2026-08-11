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

namespace DentaSoft
{
    public partial class pg_MastersReport : System.Web.UI.Page
    {
        #region Varibles_Declaration
        WS_DentaSoft.WS_Admin objWS_Admin;

        #endregion
        //<<<< reporting new code......

        protected void Page_PreLoad(object sender, EventArgs e)
        {
            //if (!IsPostBack)
            //{
            //    ViewState["Report_NeedDataSource"] = null;
            //}
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                objWS_Admin = new WS_DentaSoft.WS_Admin();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                SQL_MyScreenInitialInformation_DataSet = objWS_Admin.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_MasterReport, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                ViewState["Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSSC, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_softwareSubcomponent, BL_Common.Common.Enum_ComboListType.Clt_Boundid,objLogin_Information.LoginRoleID);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSSC);
            }
        }
        protected void dsMainMenu_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsMainMenu, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_Numbering_Sytem_Menuitem_New);
        }


        protected void grdReport_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (!e.IsFromDetailTable)
            {
                if ((ViewState["Report_NeedDataSource"] as DataTable) != null)
                {
                    if ((ViewState["Report_NeedDataSource"] as DataTable).Rows.Count > 0)
                    {
                        grdReport.DataSource = (ViewState["Report_NeedDataSource"] as DataTable);
                    }
                }
            }
        }

        protected void LinkButton1_Click(object sender, EventArgs e)
        {

        }
        protected void grdReport_ItemCommand(object source, GridCommandEventArgs e)
        {

            grdReport.ExportSettings.FileName = Convert.ToString(ViewState["BusinessProcess"]);

            //e.Item.Style["color"] = "white"; //Default color for headeritem/dataitem
            //foreach (TableCell cell in e.Item.Cells)
            //{
            //    cell.Style["font-family"] = "Verdana";
            //    cell.Style["text-align"] = "center";
            //    cell.Style["vertical-align"] = "middle";
            //    cell.Style["font-size"] = "16px";
            //}
            //GridDataItem item = e.Item as GridDataItem;
            //if (item != null)
            //{
            //    item["Code"].Style["font-weight"] = "bolder";
            //    item["Description"].Style["font-size"] = "10px";
            //}

            //if (e.Item is GridDataItem || e.Item is GridHeaderItem)
            //{

            //}
            //switch (e.Item.ItemType) //Mimic RadGrid appearance for the exported PDF file
            //{
            //    case GridItemType.Item: e.Item.Style["background-color"] = "#4F4F4F"; break;
            //    case GridItemType.AlternatingItem: e.Item.Style["background-color"] = "#494949"; break;
            //    case GridItemType.Header: e.Item.Style["background-color"] = "#2B2B2B"; break;
            //    case GridItemType.CommandItem: e.Item.Style["background-color"] = "#000000"; break;
            //}
            //if (e.Item is GridCommandItem)
            //{
            //    e.Item.PrepareItemStyle(); //needed to span the image over the CommandItem cells
            //}


            //if (e.CommandName == "EnablePaging")
            //{
            //    grdReport.AllowPaging = true;
            //    grdReport.Rebind();
            //}
            //if (
            //    (e.CommandName == RadGrid.ExportToExcelCommandName || e.CommandName == RadGrid.ExportToPdfCommandName || e.CommandName == RadGrid.ExportToWordCommandName || e.CommandName == RadGrid.ExportToCsvCommandName)
            //   )
            //{

            //    grdReport.AllowPaging = false;
            //    grdReport.AllowSorting = false;
            //    grdReport.ExportSettings.ExportOnlyData = true;
            //    grdReport.ExportSettings.IgnorePaging = true;
            //    grdReport.ExportSettings.OpenInNewWindow = true;
            //}

        }
        private void setGridProperty(RadTreeNodeEventArgs e)
        {
            switch (Convert.ToInt32(e.Node.Value))
            {
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCDAccountDefination:
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProcess:
                    {
                        grdReport.ShowGroupPanel = true;
                        grdReport.AllowFilteringByColumn = false;
                    }
                    break;
            }
        }
        private void setGridProperty_New(int SSCID)
        {
            switch (Convert.ToInt32(SSCID))
            {
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCDAccountDefination:
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProcess:
                    {
                        grdReport.ShowGroupPanel = true;
                        grdReport.AllowFilteringByColumn = false;
                    }
                    break;
            }
        }

        protected void cmbSSC_SelectedIndexChanged(object sender, EventArgs e)
        {
            grdReport.ShowGroupPanel = false;
            grdReport.AllowFilteringByColumn = false;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (cmbSSC.SelectedValue != "0")
                {
                    setGridProperty_New(Convert.ToInt32(cmbSSC.SelectedValue));
                    ViewState["BusinessProcess"] = Convert.ToString(cmbSSC.SelectedItem.Text);
                    SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["DENTASOFTConnectionString"].ConnectionString);
                    SqlCommand cmd = new SqlCommand();
                    cmd.CommandText = "usp_select_rpt_PP_Master";
                    cmd.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout_45;
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Connection = con;
                    con.Open();
                    SqlParameter SSCID = new SqlParameter("ModuleSoftwareSubcomponentID", SqlDbType.SmallInt, Convert.ToInt32(cmbSSC.SelectedValue));
                    SqlParameter varOrganizationLanguageID = new SqlParameter("OrganizationLanguageID", SqlDbType.TinyInt, Convert.ToByte(objLogin_Information.OrganizationLanguageID));
                    SqlParameter varLoginLanguageID = new SqlParameter("LoginLanguageID", SqlDbType.TinyInt, Convert.ToByte(objLogin_Information.OrganizationLanguageID));
                    SqlDataReader reader;
                    DataTable MenuDataTable;
                    cmd.Parameters.AddWithValue("ModuleSoftwareSubcomponentID", Convert.ToInt32(cmbSSC.SelectedValue));
                    cmd.Parameters.AddWithValue("OrganizationLanguageID", Convert.ToByte(objLogin_Information.OrganizationLanguageID));
                    cmd.Parameters.AddWithValue("LoginLanguageID", Convert.ToByte(objLogin_Information.OrganizationLanguageID));
                    cmd.Parameters.AddWithValue("LoginUserID", Convert.ToInt32(objLogin_Information.LoginUserID));
                    cmd.Parameters.AddWithValue("LoginOrganizationUnitID", Convert.ToByte(objLogin_Information.LoginOrganizationUnitID));
                    cmd.Parameters.AddWithValue("LoginCompanyID", Convert.ToByte(objLogin_Information.LoginCompanyID));
                    reader = cmd.ExecuteReader();
                    MenuDataTable = new DataTable("Report");
                    MenuDataTable.Load(reader);
                    ViewState["Report_NeedDataSource"] = MenuDataTable;
                    reader.Close();
                    reader = cmd.ExecuteReader();
                    if (MenuDataTable.Rows.Count > 0)
                    {
                        //grdReport.DataSource = MenuDataTable;
                        //grdReport.DataBind();
                        grdReport.DataSource = MenuDataTable;
                        grdReport.VirtualItemCount = MenuDataTable.Rows.Count;
                        grdReport.Rebind();
                    }
                    else
                    {
                        grdReport.DataSource = null;
                        grdReport.DataBind();
                    }

                }
                else
                {
                    grdReport.DataSource = null;
                    grdReport.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert("The server is under heavy load. You may experience slower response times. We’re working to resolve this");
            }
        }

        protected void NodeClick_Click(object sender, RadTreeNodeEventArgs e)
        {
            grdReport.ShowGroupPanel = false;
            grdReport.AllowFilteringByColumn = false;
            RadTreeNodeCollection nextNode = e.Node.Nodes;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (nextNode.Count == 0)
            {
                setGridProperty(e);
                SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["DENTASOFTConnectionString"].ConnectionString);
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "usp_select_rpt_PP_Master";
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Connection = con;
                con.Open();
                SqlParameter SSCID = new SqlParameter("ModuleSoftwareSubcomponentID", SqlDbType.SmallInt, Convert.ToInt32(e.Node.Value));
                SqlParameter varOrganizationLanguageID = new SqlParameter("OrganizationLanguageID", SqlDbType.TinyInt, Convert.ToByte(objLogin_Information.OrganizationLanguageID));
                SqlParameter varLoginLanguageID = new SqlParameter("LoginLanguageID", SqlDbType.TinyInt, Convert.ToByte(objLogin_Information.OrganizationLanguageID));
                SqlDataReader reader;
                DataTable MenuDataTable;
                cmd.Parameters.AddWithValue("ModuleSoftwareSubcomponentID", Convert.ToInt32(e.Node.Value));
                cmd.Parameters.AddWithValue("OrganizationLanguageID", Convert.ToByte(objLogin_Information.OrganizationLanguageID));
                cmd.Parameters.AddWithValue("LoginLanguageID", Convert.ToByte(objLogin_Information.OrganizationLanguageID));
                cmd.Parameters.AddWithValue("LoginUserID", Convert.ToInt32(objLogin_Information.LoginUserID));
                cmd.Parameters.AddWithValue("LoginOrganizationUnitID", Convert.ToByte(objLogin_Information.LoginOrganizationUnitID));
                cmd.Parameters.AddWithValue("LoginCompanyID", Convert.ToByte(objLogin_Information.LoginCompanyID));
                reader = cmd.ExecuteReader();
                MenuDataTable = new DataTable("Report");
                MenuDataTable.Load(reader);
                ViewState["Report_NeedDataSource"] = MenuDataTable;
                reader.Close();
                reader = cmd.ExecuteReader();
                if (MenuDataTable.Rows.Count > 0)
                {
                    grdReport.DataSource = MenuDataTable;
                    grdReport.DataBind();
                }
                else
                {
                    grdReport.DataSource = null;
                    grdReport.DataBind();
                }
                cmbFunctions.SelectedItem.Text = e.Node.Text;
            }
            else
            {

            }

        }



        //>>>>>














        protected void grdReport_ItemCreated(object sender, Telerik.Web.UI.GridItemEventArgs e)
        {
            if (e.Item is GridFilteringItem)
            {
                e.Item.Style["font-weight"] = "bolder";
            }
            if (e.Item is GridGroupHeaderItem)
            {
                e.Item.Cells[0].Visible = false;

            }

            if (e.Item is GridDataItem || e.Item is GridHeaderItem)
            {
                // e.Item.Style["color"] = "white"; //Default color for headeritem/dataitem
                //foreach (TableCell cell in e.Item.Cells)
                //{
                //    cell.Style["font-family"] = "Verdana";
                //    cell.Style["text-align"] = "center";
                //    cell.Style["vertical-align"] = "middle";
                //    cell.Style["font-size"] = "16px";
                //}
                // GridDataItem item = e.Item as GridDataItem;
                //if (item != null)
                //{
                //    item["Code"].Style["font-weight"] = "bolder";
                //    item["Description"].Style["font-size"] = "10px";
                //}
            }
            //switch (e.Item.ItemType) //Mimic RadGrid appearance for the exported PDF file
            //{
            //    case GridItemType.Item: e.Item.Style["background-color"] = "#4F4F4F"; break;
            //    case GridItemType.AlternatingItem: e.Item.Style["background-color"] = "#494949"; break;
            //    case GridItemType.Header: e.Item.Style["background-color"] = "#2B2B2B"; break;
            //    case GridItemType.CommandItem: e.Item.Style["background-color"] = "#000000"; break;
            //}
            if (e.Item is GridCommandItem)
            {
                e.Item.PrepareItemStyle(); //needed to span the image over the CommandItem cells
            }

        }


        //protected void btnExcel_Click(object sender, EventArgs e)
        //{

        //    grdReport.ExportSettings.ExportOnlyData = true;
        //    grdReport.ExportSettings.IgnorePaging = true;
        //    grdReport.ExportSettings.OpenInNewWindow = true;
        //    grdReport.DataSource = (ViewState["Report_NeedDataSource"] as DataTable);
        //    grdReport.DataBind();
        //    grdReport.MasterTableView.ExportToExcel();

        //}

        //protected void btnWord_Click(object sender, EventArgs e)
        //{

        //    grdReport.ExportSettings.ExportOnlyData = true;
        //    grdReport.ExportSettings.IgnorePaging = true;
        //    grdReport.ExportSettings.OpenInNewWindow = true;
        //    grdReport.DataSource = (ViewState["Report_NeedDataSource"] as DataTable);
        //    grdReport.DataBind();
        //    grdReport.MasterTableView.ExportToWord();

        //}


        protected void btnPdf_Click(object sender, EventArgs e)
        {

            grdReport.ExportSettings.ExportOnlyData = true;
            grdReport.ExportSettings.IgnorePaging = true;
            grdReport.ExportSettings.OpenInNewWindow = true;
            grdReport.DataSource = (ViewState["Report_NeedDataSource"] as DataTable);
            grdReport.DataBind();
            grdReport.MasterTableView.ExportToPdf();

        }

        protected void btnCsv_Click(object sender, EventArgs e)
        {

            grdReport.ExportSettings.ExportOnlyData = true;
            grdReport.ExportSettings.IgnorePaging = true;
            grdReport.ExportSettings.OpenInNewWindow = true;
            grdReport.DataSource = (ViewState["Report_NeedDataSource"] as DataTable);
            grdReport.DataBind();
            grdReport.MasterTableView.ExportToCSV();

        }
        //protected void grdTeethLeft_PreRender(object source, EventArgs e)
        //{
        //    for (int i = 0; i < grdTeethLeft.Items.Count; i++)
        //    {
        //        if (i < grdTeethLeft.Items.Count)
        //        {
        //            grdTeethLeft.Items[i].Edit = true;
        //        }
        //    }
        //    grdTeethLeft.Rebind();

        //}

        //protected void grdTeethRight_PreRender(object source, EventArgs e)
        //{
        //    for (int i = 0; i < grdTeethRight.Items.Count; i++)
        //    {
        //        if (i < grdTeethRight.Items.Count)
        //        {
        //            grdTeethRight.Items[i].Edit = true;
        //        }
        //    }
        //    grdTeethRight.Rebind();

        //}
        //protected void grdShadeLeft_PreRender(object source, EventArgs e)
        //{
        //    for (int i = 0; i < grdShadeLeft.Items.Count; i++)
        //    {
        //        if (i < grdShadeLeft.Items.Count)
        //        {
        //            grdShadeLeft.Items[i].Edit = true;
        //        }
        //    }
        //    grdShadeLeft.Rebind();

        //}

        //protected void grdShadeRight_PreRender(object source, EventArgs e)
        //{
        //    for (int i = 0; i < grdShadeRight.Items.Count; i++)
        //    {
        //        if (i < grdShadeRight.Items.Count)
        //        {
        //            grdShadeRight.Items[i].Edit = true;
        //        }
        //    }
        //    grdShadeRight.Rebind();

        //}
        protected void grdReport_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            grdReport.Rebind();
        }

        protected void gridBtnExcel_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            //(ViewState["PP_CourierRegister_DataSet"] as DataSet).Tables[0].Columns.Remove("Edit");
            //(ViewState["PP_CourierRegister_DataSet"] as DataSet).Tables[0].Columns.Remove("Delete");
            //(ViewState["PP_CourierRegister_DataSet"] as DataSet).Tables[0].Columns.Remove("CourierRegisterID");
            //(ViewState["PP_CourierRegister_DataSet"] as DataSet).Tables[0].Columns.Remove("JobDeliveryID");
            //(ViewState["PP_CourierRegister_DataSet"] as DataSet).Tables[0].Columns.Remove("ReferenceID");
            //(ViewState["PP_CourierRegister_DataSet"] as DataSet).Tables[0].Columns.Remove("ThirdPartyCustomerCode");
            dt = (ViewState["Report_NeedDataSource"] as DataTable).Copy();

            string FileName = Convert.ToString(ViewState["BusinessProcess"]);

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

        protected void grdReport_ItemCreated1(object sender, GridItemEventArgs e)
        {   //Start Vivek 05.07.2019 restriction  User wise
            if (e.Item.ItemType == GridItemType.CommandItem)//
            {
                if (Convert.ToBoolean((ViewState["Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                {
                    var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
                    var BtnExceltoExcel1 = (Button)e.Item.FindControl("btnexcel");
                    BtnExceltoExcel.Visible = false;
                    BtnExceltoExcel1.Visible = false;
                }
            }//End
        }
    }
}