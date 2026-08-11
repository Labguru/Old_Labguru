using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;


namespace DentaSoft.MaterialManagement
{
    public partial class pg_Consumption_Dashboard : System.Web.UI.Page
    {



        #region Clear_Page_Control

        private void Clear_Page_Control()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (ViewState["PP_Live_Query_Detail_DataSet1"] != null)
                {
                    (ViewState["PP_Live_Query_Detail_DataSet1"] as DataSet).Tables[0].Rows.Clear();

                }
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
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.MM_MConsumption_Dashboard, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["Page_Live_Query_DashBoard_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    btnGetDetails_Click(null, null);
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

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
            }
        }

        protected void btnGetDetails_Click(object sender, EventArgs e)
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                DataSet ds = new DataSet();
                ds = new BL_Common.Form_Common_Method().Get_Consumption_Dashboard();


                ViewState["CustomerInformation_Edit_Row"] = true;
                ViewState["PP_Live_Query_Detail_DataSet1"] = ds;
                int varNumOfTables = ds.Tables.Count;
                if (varNumOfTables != 0)
                {
                    for (int i = 0; i < varNumOfTables; i++)
                    {
                        if (ds.Tables[i] != null || ds.Tables[i].Rows.Count > 0)
                        {
                            Label lbl1 = new Label();
                            lbl1.ID = "lbl5" + i.ToString();
                            lbl1.Text = "";
                            lbl1.Width = Unit.Percentage(100);
                            lbl1.Font.Bold = true;
                            lbl1.SkinID = "No_Skin";

                            RadGrid gv = new RadGrid();
                            gv.ID = "GridView" + i.ToString();
                            gv.SkinID = "Logistics_Grid_Without_Height_ForLiveQuery";
                            gv.Height = Unit.Pixel(500);
                            gv.Width = Unit.Percentage(100);
                            gv.DataSource = ds.Tables[i];
                            gv.DataBind();
                            gv.HeaderStyle.Font.Size = FontUnit.XXLarge;
                            gv.MasterTableView.GetColumn("Code").HeaderStyle.Width = Unit.Pixel(100);
                            gv.MasterTableView.GetColumn("Item").HeaderStyle.Width = Unit.Pixel(250);
                            gv.MasterTableView.GetColumn("Current Month").HeaderStyle.Width = Unit.Pixel(100);
                            gv.MasterTableView.GetColumn("Ave.Three Month").HeaderStyle.Width = Unit.Pixel(110);
                            //gv.MasterTableView.GetColumn("Ave.Per Day").HeaderStyle.Width = Unit.Pixel(90);
                            gv.MasterTableView.GetColumn("Ave.Per Month").HeaderStyle.Width = Unit.Pixel(100);
                            for (int j = 0; j < gv.Items.Count; j++)
                            {
                                gv.Items[j]["Trend"].ForeColor = System.Drawing.Color.White;
                                if (gv.Items[j]["Trend"].Text == "Bad")
                                {
                                    gv.Items[j]["Trend"].BackColor = System.Drawing.Color.Red;
                                }
                                if (gv.Items[j]["Trend"].Text == "Good")
                                {
                                    gv.Items[j]["Trend"].BackColor = System.Drawing.Color.Green;
                                }
                            }
                            Table tbl = new Table();
                            tbl.ID = "tbl" + i.ToString();
                            TableRow tRow = new TableRow();
                            TableCell tCell = new TableCell();
                            tCell.Style.Value = "font-size:15px";
                            tCell.Controls.Add(gv);
                            tCell.Controls.Add(lbl1);
                            tCell.HorizontalAlign = HorizontalAlign.Center;
                            tRow.Cells.Add(tCell);
                            tbl.Rows.Add(tRow);
                            pnlJobCartInformation.Controls.Add(tbl);
                        }
                    }
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "GridCount", "GridCount('" + ds.Tables.Count.ToString() + "');", true);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }



        //New Added Code


        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        //>>
        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();

            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });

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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_JobEntryRegister);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }
                //break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        if (varSearchComponent.Length > 2)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);

                            if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                            {

                                switch (Convert.ToInt16(varSearchComponent[1]))
                                {
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser:
                                        {


                                        }
                                        break;
                                }
                            }
                        }
                        Session[BL_Common.Common.Const_Search_Component_Session] = null;
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
            }
        }


        protected void btnExport_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            dt = (ViewState["PP_Live_Query_Detail_DataSet1"] as DataSet).Tables[0].Copy();

            string FileName = "Consumption Dashboard";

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
}
