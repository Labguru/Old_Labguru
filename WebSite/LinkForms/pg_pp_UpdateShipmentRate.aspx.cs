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
    public partial class pg_pp_UpdateShipmentRate : System.Web.UI.Page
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
                    ds = new BL_Common.Form_Common_Method().GetDetails_UpdateShipmentRate(0, "", 0);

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
            //********************************old******************************************************
            /*BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataSet My_Excel_DataSet = new DataSet();
            DataTable My_Excel_DataTable;

            if (fuBtnUpload.HasFile == true)
            {
                string varFileExt = System.IO.Path.GetExtension(fuBtnUpload.FileName);
                if (varFileExt.ToLower() == ".xls" || varFileExt.ToLower() == ".xlsx")
                {
                    string strFileName = fuBtnUpload.FileName;
                    string strFileType = varFileExt;
                    fuBtnUpload.SaveAs(Server.MapPath("~/Upload_NewShipmentDetails/" + strFileName));
                    string strNewPath = Server.MapPath("~/Upload_NewShipmentDetails/" + strFileName);
                    btnSave.Enabled = true;
                    ViewState["strFileType"] = strFileType;
                    ViewState["strNewPath"] = strNewPath;
                    OleDbConnection conn = new OleDbConnection(BL_Common.Form_Common_Method.Get_Excel_ConnectionString(strFileType, strNewPath));

                    try
                    {
                        string sheet = "Sheet1$";

                        OleDbCommand My_OleDbCommand = new OleDbCommand("SELECT * FROM [" + sheet + "]", conn);
                        My_OleDbCommand.CommandType = CommandType.Text;

                        My_Excel_DataTable = new DataTable();
                        My_Excel_DataSet.Tables.Add(My_Excel_DataTable);

                        OleDbDataAdapter oad = new OleDbDataAdapter();
                        oad.SelectCommand = My_OleDbCommand;
                        oad.FillSchema(My_Excel_DataTable, SchemaType.Source);

                        oad.Fill(My_Excel_DataTable);

                        ViewState["Customer_ShipmentDetails"] = My_Excel_DataSet;

                        grdShipmentDetails.DataSource = My_Excel_DataSet;
                        grdShipmentDetails.VirtualItemCount = (ViewState["Customer_ShipmentDetails"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_UpdateShipmentDetails].Rows.Count;
                        grdShipmentDetails.Rebind();
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdShipmentDetails.ID, false);
                    }
                    catch (Exception ex)
                    {
                        if (conn.State == ConnectionState.Open)
                        {
                            conn.Close();
                        }
                    }

                }
                else
                {
                    ajxmngr.Alert("Please Select Excel File.");
                }
            }
            else
            {
                ajxmngr.Alert("Please Select File.");
            }*/
            //************************************************************************************************************************

            //Get path from web.config file to upload
            //string FilePath = ConfigurationManager.AppSettings["FilePath"].ToString();
            //string filename = string.Empty;
            //To check whether file is selected or not to uplaod
            if (fuBtnUpload.HasFile)
            {
                try
                {
                    //string[] allowdFile = { ".xls", ".xlsx" };
                    //Here we are allowing only excel file so verifying selected file pdf or not
                    //string FileExt = System.IO.Path.GetExtension(fuBtnUpload.PostedFile.FileName);
                    //Check whether selected file is valid extension or not
                    //bool isValidFile = allowdFile.Contains(FileExt);
                    //if (!isValidFile)
                    //{
                    //    //lblMsg.ForeColor = System.Drawing.Color.Red;
                    //    //lblMsg.Text = "Please upload only Excel";
                    //}
                    //else
                    //{
                        string varFileExt = System.IO.Path.GetExtension(fuBtnUpload.FileName);
                        // Get size of uploaded file, here restricting size of file
                        int FileSize = fuBtnUpload.PostedFile.ContentLength;
                        //if (FileSize <= 1048576)//1048576 byte = 1MB
                        //{
                            //Get file name of selected file
                         string strFileName = fuBtnUpload.FileName;
                         string strFileType = varFileExt;
                         fuBtnUpload.SaveAs(Server.MapPath("~/Upload_NewShipmentDetails/" + strFileName));
                         string strNewPath = Server.MapPath("~/Upload_NewShipmentDetails/" + strFileName);
                         btnSave.Enabled = true;
                         ViewState["strFileType"] = strFileType;
                         ViewState["strNewPath"] = strNewPath;

                            //Save selected file into server location
                         //fuBtnUpload.SaveAs(Server.MapPath(strNewPath) + strFileName);
                            //Get file path
                         //string filePath = Server.MapPath(strNewPath) + strFileName;
                            //Open the connection with excel file based on excel version
                            OleDbConnection con = null;
                            if (strFileType == ".xls")
                            {
                                con = new OleDbConnection(@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + strNewPath + ";Extended Properties=Excel 8.0;");

                            }
                            else if (strFileType == ".xlsx")
                            {
                                con = new OleDbConnection(@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + strNewPath + ";Extended Properties=Excel 12.0;");
                            }
                            con.Open();
                            //Get the list of sheet available in excel sheet
                            DataTable dt = con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
                            //Get first sheet name
                            string getExcelSheetName = dt.Rows[0]["Table_Name"].ToString();
                            //Select rows from first sheet in excel sheet and fill into dataset
                            OleDbCommand ExcelCommand = new OleDbCommand(@"SELECT * FROM [" + getExcelSheetName + @"]", con);
                            OleDbDataAdapter ExcelAdapter = new OleDbDataAdapter(ExcelCommand);
                            DataSet ExcelDataSet = new DataSet();
                            ExcelAdapter.Fill(ExcelDataSet);
                            con.Close();
                            //Bind the dataset into gridview to display excel contents
                            ViewState["Customer_ShipmentDetails"] = ExcelDataSet;

                            grdShipmentDetails.DataSource = ExcelDataSet;
                            //grdShipmentDetails.DataBind();
                            grdShipmentDetails.VirtualItemCount = (ViewState["Customer_ShipmentDetails"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_UpdateShipmentDetails].Rows.Count;
                            grdShipmentDetails.Rebind();
                        //}
                        //else
                        //{
                        //    ajxmngr.Alert("Attachment file size should not be greater then 1 MB!");
                        //}
                    //}
                }
                catch (Exception ex)
                {
                    //ajxmngr.Alert("Error occurred while uploading a file: " + ex.Message);
                    ajxmngr.Alert(ex.Message);
                }
            }
            else
            {
                ajxmngr.Alert("Please select a file to upload.");
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {

                DataSet ds_result = new DataSet();
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                for (int i = 0; i < (ViewState["Customer_ShipmentDetails"] as DataSet).Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToDecimal((ViewState["Customer_ShipmentDetails"] as DataSet).Tables[0].Rows[i]["NewRatePerShipment"].ToString() == "" ? "0" : (ViewState["Customer_ShipmentDetails"] as DataSet).Tables[0].Rows[i]["NewRatePerShipment"].ToString()) > 0)
                    {
                        new BL_Common.Form_Common_Method().GetDetails_UpdateShipmentRate(1, (ViewState["Customer_ShipmentDetails"] as DataSet).Tables[0].Rows[i]["Code"].ToString(), Convert.ToDecimal((ViewState["Customer_ShipmentDetails"] as DataSet).Tables[0].Rows[i]["NewRatePerShipment"]));
                    }
                }

                ajxmngr.Alert("Records Updated Successfully.");
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                Clear_Page_Control();
            }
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
     
        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
           
        }
      

        protected void btnPrint_Click(object sender, EventArgs e)
        {

            DataTable dt = new DataTable();
            if (ViewState["Customer_ShipmentDetails"] != null)
            {
                dt = (ViewState["Customer_ShipmentDetails"] as DataSet).Tables[0].Copy();
                string FileName = "Customer_ShipmentDetails";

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

        protected void grdShipmentDetails_ItemCommand(object sender, GridCommandEventArgs e)
        {
            try
            {
                switch (e.CommandName)
                {
                    case RadGrid.ExportToExcelCommandName:
                        //grdShipmentDetails.PageSize = grdShipmentDetails.MasterTableView.VirtualItemCount;
                        grdShipmentDetails.ExportSettings.ExportOnlyData = true;
                        grdShipmentDetails.ExportSettings.IgnorePaging = true;
                        grdShipmentDetails.ExportSettings.OpenInNewWindow = true;
                        grdShipmentDetails.MasterTableView.ExportToExcel();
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
        protected void grdShipmentDetails_SortCommand(object source, Telerik.Web.UI.GridSortCommandEventArgs e)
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
            grdShipmentDetails.Rebind();
        }
        protected void grdShipmentDetails_ItemDataBound(object sender, GridItemEventArgs e)
        {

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
      
    }
}
