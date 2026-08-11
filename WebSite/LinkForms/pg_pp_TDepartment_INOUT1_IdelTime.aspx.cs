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
using System.Configuration;
namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_TDepartment_INOUT1_IdelTime : System.Web.UI.Page
    {
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        const byte pconstDataSet_Table_PP_MCustomer_UpdateShipmentDetails = 0;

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
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                    DataSet ds = new DataSet();

                    ViewState["DepartmentID"] = Request.QueryString["DepartmentID"].ToString();
                    ViewState["locationID"] = Request.QueryString["locationID"].ToString();
                    ViewState["Filter"] = Request.QueryString["Filter"].ToString();
                    ViewState["IdleTime"] = Request.QueryString["IdleTime"].ToString();
                    ViewState["SituationID"] = Request.QueryString["SituationID"].ToString();
                    ViewState["OrganizationUnitID"] = Request.QueryString["OrganizationUnitID"].ToString();
                    string name = ViewState["IdleTime"].ToString();
                    lblScreenInformation.Text = "CASES DETAIL FOR STAGE " + name.ToUpper();// + " IDLE TIME";
                    ds = new BL_Common.Form_Common_Method().Select_DepartmentInOut_IdleTime(
                          Convert.ToInt32(ViewState["DepartmentID"]),
                           Convert.ToInt32(ViewState["locationID"]),
                        Convert.ToString(ViewState["Filter"]),
                       Convert.ToByte(ViewState["SituationID"]), Convert.ToString(ViewState["IdleTime"]), Convert.ToInt32(cmbTIdleTime.SelectedValue == "" ? "0" : cmbTIdleTime.SelectedValue), Convert.ToInt32(ViewState["OrganizationUnitID"]));

                    ViewState["Customer_ShipmentDetails"] = ds;
                    ViewState["Export"] = false;

                    grdShipmentDetails.DataSource = ds;
                    grdShipmentDetails.VirtualItemCount = (ViewState["Customer_ShipmentDetails"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_UpdateShipmentDetails].Rows.Count;
                    grdShipmentDetails.Rebind();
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

        protected void btnAttached_Click(object sender, EventArgs e)
        {

        }

        protected void btnSave_Click(object sender, EventArgs e)
        {

        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            Clear_Page_Control();
        }

        private void Clear_Page_Control()
        {
            grdShipmentDetails.DataSource = null;
            grdShipmentDetails.DataBind();
            grdShipmentDetails.Visible = false;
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
            }
        }






        protected void grdShipmentDetails_ItemCommand(object sender, GridCommandEventArgs e)
        {

        }
        protected void grdShipmentDetails_CustomAggregate(object sender, GridCustomAggregateEventArgs e)
        {
        }
        protected void grdShipmentDetails_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Export"]) == false)
            {
                for (int i = 0; i < grdShipmentDetails.Items.Count; i++)
                {
                    foreach (GridColumn col in grdShipmentDetails.Columns)
                    {
                        if (col.Visible)
                        {
                            if (grdShipmentDetails.Items[i][col.UniqueName].Text == "&nbsp;")
                            {
                                grdShipmentDetails.Items[i][col.UniqueName].Text = "0";
                            }
                            else if (col.DataType == typeof(System.Decimal))
                            {
                                grdShipmentDetails.Items[i][col.UniqueName].Text = Convert.ToDouble(grdShipmentDetails.Items[i][col.UniqueName].Text).ToString();
                            }
                        }
                    }
                }
            }
            ViewState["Export"] = true;
        }


        protected void grdShipmentDetails_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdShipmentDetails.DataSource = (ViewState["Customer_ShipmentDetails"] as DataSet).Tables[0];
            }
        }
        protected void grdShipmentDetails_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            grdShipmentDetails.Rebind();
        }

        protected void cmbTIdleTime_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {

            if (Convert.ToInt32(cmbTIdleTime.SelectedValue) != 0)
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();

                SQL_MyDataSet_Detail_Information = new BL_Common.Form_Common_Method().Select_DepartmentInOut_IdleTime(
                           Convert.ToInt32(ViewState["DepartmentID"]),
                            Convert.ToInt32(ViewState["locationID"]),
                         Convert.ToString(ViewState["Filter"]),
                        Convert.ToByte(ViewState["SituationID"]), Convert.ToString(ViewState["IdleTime"]),
                        Convert.ToInt32(cmbTIdleTime.SelectedValue == "" ? "0" : cmbTIdleTime.SelectedValue),
                        Convert.ToInt32(ViewState["OrganizationUnitID"]));
                if (SQL_MyDataSet_Detail_Information != null)
                {
                    ViewState["Customer_ShipmentDetails"] = SQL_MyDataSet_Detail_Information.Tables[0];
                    grdShipmentDetails.DataSource = SQL_MyDataSet_Detail_Information.Tables[0];
                    grdShipmentDetails.Rebind();
                }
            }
            else
            {
                ViewState["Customer_ShipmentDetails"] = null;
                grdShipmentDetails.DataSource = null;
                grdShipmentDetails.Rebind();
            }
        }

        protected void gridBtnExcel_Click(object sender, EventArgs e)
        {
            ExportToExcel(ViewState["Customer_ShipmentDetails"] as DataSet);
        }
        private void ExportToExcel(DataSet MyDataset)
        {
            DataTable dt = new DataTable();

            dt = MyDataset.Tables[0].Copy();

            string FileName = "Department INOUT IdelTime";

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

        protected void grdShipmentDetails_ColumnCreated(object sender, GridColumnCreatedEventArgs e)
        {
            if (e.Column.DataType.Name == "Int32")
            {
                GridBoundColumn bndcol = (GridBoundColumn)e.Column;
                bndcol.Aggregate = GridAggregateFunction.Sum;
                bndcol.FooterText = " ";
            }
        }
    }
}
