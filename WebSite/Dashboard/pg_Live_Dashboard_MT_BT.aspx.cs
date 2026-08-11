using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

namespace DentaSoft.Dashboard
{
    public partial class pg_Live_Dashboard_MT_BT : System.Web.UI.Page
    {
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
                    //for Page Load Warning Message
                    string LiveUrl = new BL_Common.Form_Common_Method().Get_LiveUrl();
                    if (LiveUrl != "")
                    {
                        HyperLiveUrl.Text = LiveUrl;
                        HyperLiveUrl.NavigateUrl = LiveUrl;
                        tltpPageLoadMessage.Show();
                    }

                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_Live_Dashboard_MT_BT, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["Live_Dashboard_MT_BT"] = SQL_MyScreenInitialInformation_DataSet;
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCityGroup, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCityGroup, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    btnGetDetails_Click(null, null);

                    if (Convert.ToBoolean((ViewState["Live_Dashboard_MT_BT"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                    {
                        btnExports.Visible = false;
                    }
                    else
                    {
                        btnExports.Visible = true;
                    }

                    if (Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["IsFrench"]) == true)
                        BL_Common.Form_Common_Method.Set_Screen_Control_Text(SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmLiveQueryDashboardCityGroupWise);

                    // BL_Common.Form_Common_Method.InsertPageContolLableInMultiLanguage(frmLiveQueryDashboardCityGroupWise, 3211, 4, "", "labguru", "Common_I18N_New", 0);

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

        protected void btnGetDetails_Click(object sender, EventArgs e)
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                DataSet ds = new DataSet();
                ds = new BL_Common.Form_Common_Method().Get_Live_Live_Dashboard_MT_BT(objLogin_Information.LoginOrganizationUnitID, 0, 0, Convert.ToInt32(cmbDigitalOrImportant.SelectedValue == "" ? "0" : cmbDigitalOrImportant.SelectedValue));
                lblScreenInformation.Font.Name = "Cambria";
                lblScreenInformation.Font.Size = FontUnit.Parse("25px");
                int varNumOfTables = ds.Tables.Count;
                if (varNumOfTables != 0)
                {
                    for (int i = 0; i < varNumOfTables; i++)
                    {
                        if (ds.Tables[i] != null || ds.Tables[i].Rows.Count > 0)
                        {
                            Label lbl = new Label();
                            lbl.ID = "lbl1" + i.ToString();
                            lbl.Text = ds.Tables[i].Rows[0]["CityGroup"].ToString().ToUpper() + "(" + ds.Tables[i].Rows.Count.ToString() + ")";
                            lbl.Font.Bold = true;
                            lbl.SkinID = "No_Skin";
                            lbl.Font.Size = FontUnit.XLarge;
                            //lbl.Style.Value = "text-align:center;";

                            lbl.ForeColor = System.Drawing.ColorTranslator.FromHtml("#2919fb");

                            Label lbl1 = new Label();
                            lbl1.ID = "lbl5" + i.ToString();
                            lbl1.Text = "";
                            lbl1.Width = Unit.Percentage(100);
                            lbl1.Font.Bold = true;
                            lbl1.SkinID = "No_Skin";


                            ds.Tables[i].Columns.Remove("CityGroup");
                            RadGrid gv = new RadGrid();
                            gv.ID = "GridView" + i.ToString();
                            gv.SkinID = "Pages_Grid_Without_Height_ForLiveQuery";
                            gv.Height = Unit.Pixel(190);
                            gv.Width = Unit.Percentage(100);
                            gv.DataSource = ds.Tables[i];
                            gv.DataBind();
                            gv.HeaderStyle.Font.Size = FontUnit.XXLarge;
                            for (int j = 0; j < gv.Items.Count; j++)
                            {
                                //DateTime varimpdate = Convert.ToDateTime(gv.Items[j]["Imp Date"].Text);
                                string varAgeing = gv.Items[j]["Ageing"].Text;
                                string[] varAgeingSplitted = varAgeing.Split(',');
                                string[] varNoOfMonth = varAgeingSplitted[0].Split(' ');
                                string[] varNoOfDays = varAgeingSplitted[1].Split(' ');
                                //if (Convert.ToInt32(varNoOfDays[0].ToString()) > 14 || Convert.ToInt32(varNoOfHrs[1].ToString()) > 23)
                                if (Convert.ToInt32(varNoOfMonth[0].ToString()) >= 1 || Convert.ToInt32(varNoOfDays[0].ToString()) > 14)
                                {
                                    gv.Items[j]["Ageing"].BackColor = System.Drawing.Color.Red;
                                }
                                else
                                {
                                    //gv.Items[j]["Ageing"].ForeColor = System.Drawing.Color.White;
                                }
                               // gv.Items[j]["Imp Date"].Text = varimpdate.ToString("dd-MM-yyyy");
                            }

                            Table tbl = new Table();
                            tbl.ID = "tbl" + i.ToString();
                            TableRow tRow = new TableRow();
                            TableCell tCell = new TableCell();
                            tCell.Style.Value = "font-size:15px";
                            tCell.Controls.Add(lbl);
                            tCell.Controls.Add(gv);
                            tCell.Controls.Add(lbl1);
                            tCell.HorizontalAlign = HorizontalAlign.Center;

                            tRow.Cells.Add(tCell);

                            tbl.Rows.Add(tRow);

                            pnlGridViewCityGroupWise.Controls.Add(tbl);
                        }
                    }
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "GridCount", "GridCount('" + ds.Tables.Count.ToString() + "');", true);
                }
                else
                {
                    ajxmngr.Alert("No Records Found");
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }

        protected void btnExports_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataSet ds = new DataSet();
            if (cmbCityGroup.SelectedValue != "" || cmbCityGroup.SelectedValue != "0")
            {
                ds = new BL_Common.Form_Common_Method().Get_Live_Live_Dashboard_MT_BT(objLogin_Information.LoginOrganizationUnitID, Convert.ToInt16(cmbCityGroup.SelectedValue), 1, Convert.ToInt32(cmbDigitalOrImportant.SelectedValue == "" ? "0" : cmbDigitalOrImportant.SelectedValue));

                DataTable dt = new DataTable();
                dt = ds.Tables[0].Copy();
                //dt.Columns.Remove("Edit");
                //dt.Columns.Remove("Delete");
                //dt.Columns.Remove("EmployeeAttendanceID");
                //dt.Columns.Remove("EmployeeID");
                string FileName = "Pending Job IN_" + cmbCityGroup.SelectedItem.Text;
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
                    string varValue = "";
                    for (i = 0; i < dt.Columns.Count; i++)
                    {
                        varValue = dr[i].ToString();
                        HttpContext.Current.Response.Write(sTab + varValue);
                        sTab = "\t";
                    }
                    HttpContext.Current.Response.Write("\n");
                }
                HttpContext.Current.Response.End();
            }
        }

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {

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
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }
            }
        }
        protected void cmbDigitalOrImportant_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            btnGetDetails_Click(null, null);
        }
    }
}