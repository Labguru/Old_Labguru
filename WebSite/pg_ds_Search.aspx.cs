using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using Telerik.Web.UI;
using System.Web.UI.HtmlControls;
using System.Configuration;
using System.Collections;


namespace DentaSoft
{
    public partial class pg_ds_Search : System.Web.UI.Page
    {
        protected void Page_PreInit(object sender, EventArgs e)
        {
            switch (Convert.ToByte(Request["SoftwareComponentID"]))
            {
                case (byte)BL_Common.Common.Enum_SoftwareComponent.Administrator:
                case (byte)BL_Common.Common.Enum_SoftwareComponent.Finance:
                case (byte)BL_Common.Common.Enum_SoftwareComponent.Production_Planning:
                case (byte)BL_Common.Common.Enum_SoftwareComponent.Call_Center:
                case (byte)BL_Common.Common.Enum_SoftwareComponent.Ticket_Management:
                case (byte)BL_Common.Common.Enum_SoftwareComponent.HR:
                    {
                        Page.Theme = "PagesSkin";
                        grdSearchShow.EnableEmbeddedSkins = false;
                        grdSearchShow.Skin = "PagesSkin";
                    }
                    break;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                WS_DentaSoft.WS_Admin objWS_Admin = new WS_DentaSoft.WS_Admin();
                SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                DataSet sql_MyDataSet = new DataSet();
                
                hdfSoftwareSubComponentID.Value = Request["SoftwareSubComponentID"].ToString() + "," + HttpUtility.UrlDecode(Request["CallingFrom"].ToString(), System.Text.Encoding.Default);
                if ((Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0].Columns[(Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0].Columns.Count - 1].ColumnName != "Select")
                {
                    (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0].Columns.Add("Select", System.Type.GetType("System.Boolean"));
                }
                (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0].Columns[0].ColumnName = "ID";
                (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0].AcceptChanges();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdSearchShow);

                foreach (DataColumn col in (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0].Columns)
                {
                    GridBoundColumn boundColumn = new GridBoundColumn();
                    grdSearchShow.MasterTableView.Columns.Add(boundColumn);
                    boundColumn.UniqueName = col.ColumnName;
                    boundColumn.DataField = col.ColumnName;
                    boundColumn.Visible = false;
                    grdSearchShow.MasterTableView.AllowFilteringByColumn = true;
                    boundColumn.CurrentFilterFunction = GridKnownFunction.Contains;
                    boundColumn.AutoPostBackOnFilter = true;
                    boundColumn.ShowFilterIcon = false;
                    boundColumn.CurrentFilterValue = "";
                }
                ViewState["ActiveRow"] = -1;
                grdSearchShow.DataSource = (DataSet)Session[BL_Common.Common.Const_Search_Component_Session];
                grdSearchShow.VirtualItemCount = (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0].Rows.Count;
                grdSearchShow.DataBind();
                grdSearchShow.Rebind();
                ajxmngr.FocusControl(grdSearchShow.ClientID);
            }
        }

        protected void grdSearchShow_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdSearchShow.MasterTableView.DataSource = (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet);
            }
        }

        protected void grdSearchShow_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (!IsPostBack)
            {
                BL_Common.Search_Component.Software_SubComponent_Wise_Set_Grid_Information(Session, Convert.ToInt16(Request["SoftwareSubComponentID"].ToString()), grdSearchShow);//, (ViewState["Search_For_Functionality"] == null ? "" : ViewState["Search_For_Functionality"].ToString()));
                Page.Title = BL_Common.Search_Component.PageTitle;
            }
            int i = 0;
            double varGridWidth = grdSearchShow.Width.Value;
            string varFirstVisibleColumnUniqueName = "";
            //grdSearchShow.Attributes.Add("onkeydown", "SetSelected(" + e.Item.ItemIndex + ")");
            if (e.Item is GridFilteringItem)
            {
                GridFilteringItem filteringItem = e.Item as GridFilteringItem;
                Session["event"] = filteringItem;
                for (int j = 0; j < grdSearchShow.Columns.Count; j++)
                {
                    if (grdSearchShow.Columns[j].Visible == true)
                    {
                        if (i == 0)
                        {
                            varFirstVisibleColumnUniqueName = grdSearchShow.Columns[j].UniqueName;
                            ViewState["FirstVisibleColumnUniqueName"] = grdSearchShow.Columns[j].UniqueName;
                        }
                        i++;
                    }
                }
                foreach (GridColumn grColumn in grdSearchShow.Columns)
                {
                    if ((grColumn is GridEditableColumn) && (!(grColumn is GridTemplateColumn)))
                    {
                        if (filteringItem[grColumn.UniqueName].Controls[0] is TextBox)
                        {
                            (filteringItem[grColumn.UniqueName].Controls[0] as TextBox).Width = System.Web.UI.WebControls.Unit.Percentage((int)(varGridWidth));
                            (filteringItem[varFirstVisibleColumnUniqueName].Controls[0] as TextBox).Attributes.Add("OnKeyDown", "SetActiveRow(this,event)");
                            //(filteringItem[varFirstVisibleColumnUniqueName].Controls[0] as TextBox).Attributes.Add("onblur", "Test(this,event)");
                            //(filteringItem[varFirstVisibleColumnUniqueName].Controls[0] as TextBox).Focus();
                        }
                    }
                }
            }
        }

        //protected void grdSearchShow_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    if (grdSearchShow.Columns[0].Visible == false && Session[BL_Common.Common.Const_Search_Component_Session] != null)
        //    {
        //        if ((Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0].Columns.Contains("ReferenceID") && ((Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0].Columns.Contains("ID")))
        //        {
        //            DataRow[] My_DataRow = (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0].Select("id = " + grdSearchShow.Items[grdSearchShow.SelectedIndexes[0]]["ID"].Text + " and referenceid = " + grdSearchShow.Items[grdSearchShow.SelectedIndexes[0]]["ReferenceID"].Text);
        //            My_DataRow[0]["select"] = true;
        //        }
        //        else
        //        {
        //            DataRow[] My_DataRow = (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0].Select("id = '" + grdSearchShow.Items[grdSearchShow.SelectedIndexes[0]]["ID"].Text + "'");
        //            My_DataRow[0]["select"] = true;
        //        }

        //        (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0].AcceptChanges();
        //        //SetFocus(grdSearchShow.Items[grdSearchShow.SelectedIndexes[0]].ClientID);
        //        ViewState["ActiveRow"] = grdSearchShow.SelectedIndexes[0];
        //        if (hdfKeyCode.Value == "13" || hdfKeyCode.Value == "")
        //        {
        //            ScriptManager.RegisterStartupScript(this, this.GetType(), "Close_Page", "SendAndClose();", true);
        //        }
        //        return;
        //    }
        //}

        protected void grdSearchShow_SelectedIndexChanged(object sender, EventArgs e)
        {
            //string strActiveRowIndex = grdSearchShow.ClientSettings.ActiveRowIndex.Substring(grdSearchShow.ClientSettings.ActiveRowIndex.IndexOf("__") + 2);
            if (grdSearchShow.Columns[0].Visible == false && Session[BL_Common.Common.Const_Search_Component_Session] != null)
            {

                // JUST CHECK
                if ((Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0].Columns.Contains("Select") == false)
                {
                    (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0].Columns.Add("Select", System.Type.GetType("System.Boolean"));
                    //(Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0].Columns[0].ColumnName = "ID";
                    (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0].AcceptChanges();
                }
                // 




                DataRow[] My_DataRow;

                My_DataRow = (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0].Select("select = true");
                if (My_DataRow.Length > 0)
                {
                    My_DataRow[0]["select"] = false;
                }

                if ((Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0].Columns.Contains("ReferenceID") && ((Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0].Columns.Contains("ID")))
                {
                    if ((Convert.ToInt32(ViewState["ActiveRow_FirstTime"]) == 0) && grdSearchShow.SelectedItems.Count == 0)
                    {
                        My_DataRow = (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0].Select("id = " + grdSearchShow.Items[0]["ID"].Text + " and referenceid = " + grdSearchShow.Items[0]["ReferenceID"].Text);
                        My_DataRow[0]["select"] = true;
                    }
                    else
                    {
                        My_DataRow = (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0].Select("id = " + grdSearchShow.Items[grdSearchShow.SelectedIndexes[0]]["ID"].Text + " and referenceid = " + grdSearchShow.Items[grdSearchShow.SelectedIndexes[0]]["ReferenceID"].Text);
                        My_DataRow[0]["select"] = true;
                    }
                }
                else if ((Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0].Columns.Contains("ReferenceID") == false)
                {
                    if ((Convert.ToInt32(ViewState["ActiveRow_FirstTime"]) == 0) && grdSearchShow.SelectedItems.Count == 0)
                    {
                        My_DataRow = (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0].Select("id = '" + grdSearchShow.Items[0]["ID"].Text + "'");
                        My_DataRow[0]["select"] = true;
                    }
                    else
                    {
                        My_DataRow = (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0].Select("id = '" + grdSearchShow.Items[grdSearchShow.SelectedIndexes[0]]["ID"].Text + "'");
                        My_DataRow[0]["select"] = true;
                    }
                }
                else
                {
                    // My_DataRow[0]["select"] = false;
                }

                (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0].AcceptChanges();
                //SetFocus(grdSearchShow.Items[grdSearchShow.SelectedIndexes[0]].ClientID);
                if (grdSearchShow.SelectedItems.Count != 0)
                {
                    ViewState["ActiveRow"] = grdSearchShow.SelectedIndexes[0];
                }

                if (hdfKeyCode.Value == "13" || hdfKeyCode.Value == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Close_Page", "SendAndClose();", true);
                }
                return;
            }
        }


        protected void ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
            int varID = Convert.ToInt32(grdSearchShow.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex]["ID"].Text);
            for (int i = 0; i < (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0].Rows.Count; i++)
            {
                if (Convert.ToInt32((Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0].Rows[i][ViewState["ID"].ToString()]) == varID)
                {
                    (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0].Rows[i]["select"] = (sender as CheckBox).Checked;
                    break;
                }
            }
        }

        protected void ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdSearchShow.MasterTableView.Items)
                {
                    (dataItem.FindControl("CheckBox1") as CheckBox).Checked = true;
                    dataItem.Selected = true;
                    (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0].Rows[(grdSearchShow.PageSize * grdSearchShow.CurrentPageIndex) + (dataItem.ItemIndex)]["Select"] = true;
                }
            }
            else
            {
                foreach (GridDataItem dataItem in grdSearchShow.MasterTableView.Items)
                {
                    (dataItem.FindControl("CheckBox1") as CheckBox).Checked = false;
                    dataItem.Selected = false;
                    (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0].Rows[(grdSearchShow.PageSize * grdSearchShow.CurrentPageIndex) + (dataItem.ItemIndex)]["Select"] = false;
                }
            }
        }

        protected void grdSearchShow_PreRender(object sender, EventArgs e)
        {
            if (Convert.ToInt32(ViewState["ActiveRow"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ActiveRow"]) == -1)
            {
                if (grdSearchShow.Items.Count > 0)
                {
                    //ajxmngr.FocusControl(grdSearchShow);
                    grdSearchShow.Focus();
                    //ajxmngr.FocusControl(grdSearchShow.MasterTableView);
                    grdSearchShow.MasterTableView.Focus();
                    grdSearchShow.ClientSettings.ActiveRowIndex = "0";

                }
            }
            else
            {
                ajxmngr.FocusControl(grdSearchShow);
                ajxmngr.FocusControl(grdSearchShow.MasterTableView);
                grdSearchShow.ClientSettings.ActiveRowIndex = ViewState["ActiveRow"].ToString();
                ViewState["ActiveRow"] = -1;
            }

            if (grdSearchShow.MasterTableView.GetItems(GridItemType.FilteringItem).Length > 0)
            {
                GridFilteringItem filteringItem = (GridFilteringItem)grdSearchShow.MasterTableView.GetItems(GridItemType.FilteringItem)[0];
                TextBox txtfltr = filteringItem[ViewState["FirstVisibleColumnUniqueName"].ToString()].Controls[0] as TextBox;
                txtfltr.AutoCompleteType = AutoCompleteType.None;
                txtfltr.AutoCompleteType = AutoCompleteType.Disabled;
                txtfltr.Focus();                
            }
            else
            {
                ajxmngr.FocusControl(grdSearchShow);
                ajxmngr.FocusControl(grdSearchShow.MasterTableView);

            }
        }

        protected void grdSearchShow_ItemCommand(object source, GridCommandEventArgs e)
        {
            if (e.CommandName == RadGrid.EditCommandName)
            {
                e.Canceled = true;
            }

            if (e.CommandName == RadGrid.CancelCommandName)
            {
                ajxmngr.FocusControl(grdSearchShow.ClientID);
                e.Canceled = true;
            }
            if (e.CommandName == RadGrid.DeleteCommandName)
            {
                grdSearchShow_SelectedIndexChanged(grdSearchShow, e);
            }
        }

        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            //grdSearchShow.MasterTableView.DataSource = (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0].Select("Deactivate = " + chkShowDeactivatedRecord.Checked);
            //grdSearchShow.Rebind();
        }
        protected void btnOk_click(object sender, EventArgs e)
        {
            grdSearchShow_SelectedIndexChanged(grdSearchShow, e);
            ScriptManager.RegisterStartupScript(this, this.GetType(), "close_searchcomponent", "SendAndClose();", true);
        }
    }
}