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
using System.Text;


namespace DentaSoft
{
    public partial class pg_mc_Search1 : System.Web.UI.Page
    {
        protected void Page_PreInit(object sender, EventArgs e)
        {
            switch (Convert.ToByte(Request["SoftwareComponentID"]))
            {
                case (byte)BL_Common.Common.Enum_SoftwareComponent.Administrator:
                case (byte)BL_Common.Common.Enum_SoftwareComponent.Finance:
                case (byte)BL_Common.Common.Enum_SoftwareComponent.Production_Planning:
                case (byte)BL_Common.Common.Enum_SoftwareComponent.Call_Center:
                case (byte)BL_Common.Common.Enum_SoftwareComponent.Account:
                case (byte)BL_Common.Common.Enum_SoftwareComponent.Controlling:

                    {
                        Page.Theme = "PagesSkin";
                        grdSearchShow.EnableEmbeddedSkins = false;
                        grdSearchShow.Skin = "PagesSkin";
                    }
                    break;
                case (byte)BL_Common.Common.Enum_SoftwareComponent.Material_Management:
                    {
                        Page.Theme = "LogisticSkin";
                        grdSearchShow.EnableEmbeddedSkins = false;
                        grdSearchShow.Skin = "LogisticSkin";
                    }
                    break;
                case (byte)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution:
                    {
                        Page.Theme = "SalesDistributionSkin";
                        grdSearchShow.EnableEmbeddedSkins = false;
                        grdSearchShow.Skin = "SalesDistributionSkin";
                    }
                    break;
                case (byte)BL_Common.Common.Enum_SoftwareComponent.HR:
                    {
                        Page.Theme = "HRSkin";
                        grdSearchShow.EnableEmbeddedSkins = false;
                        grdSearchShow.Skin = "HRSkin";
                    }
                    break;

            }
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                WS_DentaSoft.WS_Admin objWS_Admin = new WS_DentaSoft.WS_Admin();
                SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                DataSet sql_MyDataSet = new DataSet();
                ViewState["SetActiveRow"] = 0;
                if (Convert.ToByte(Request["FilterationBasedON"]) == (byte)BL_Common.Common.Enum_Filteration_Based_ON.Show_Activate_Deactivate)
                {
                    chkShowDeactivatedRecord.Visible = true;
                    btnGetDetail.Visible = true;
                }
                else
                {
                    chkShowDeactivatedRecord.Visible = false;
                    btnGetDetail.Visible = false;
                }
                ViewState["ActiveRow_FirstTime"] = "";
                hdfSoftwareSubComponentID.Value = Request["SoftwareSubComponentID"].ToString() + "," + Request["CallingFrom"].ToString() + "," + Request["SituationID"].ToString();
                if ((Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0].Columns.Contains("Select") == false)
                {
                    (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0].Columns.Add("Select", System.Type.GetType("System.Boolean"));
                }
                (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0].Columns[0].ColumnName = "ID";
                (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0].AcceptChanges();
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
                    boundColumn.ShowSortIcon = false;
                }
                ViewState["ActiveRow"] = -1;

                if (Convert.ToByte(Request["FilterationBasedON"]) == (byte)BL_Common.Common.Enum_Filteration_Based_ON.Show_Activate_Deactivate)
                {
                    grdSearchShow.MasterTableView.DataSource = (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0].Select("Deactivate = " + chkShowDeactivatedRecord.Checked);
                    grdSearchShow.MasterTableView.VirtualItemCount = (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0].Select("Deactivate = " + chkShowDeactivatedRecord.Checked).Length;
                }
                else
                {
                    grdSearchShow.DataSource = (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet);
                    grdSearchShow.VirtualItemCount = (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0].Rows.Count;
                }
                ViewState["SetFocus"] = true;
                grdSearchShow.DataBind();
                grdSearchShow.Rebind();
                grdSearchShow.CurrentPageIndex = 0;


                ////
                //// Filter Related Code......
                if ((Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0].Columns.Contains("ReferenceID") == true)
                {
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                    SQL_MyDataAdapter = (SqlDataAdapter)Session[BL_Common.Common.Const_Search_Component_SQLDataAdapter_Session];
                    if (SQL_MyDataAdapter != null)
                    {
                        if (SQL_MyDataAdapter.SelectCommand.Parameters.Contains("@FromDate") == true)
                        {
                            cmbPhaseInfo.Visible = true;
                            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbPhaseInfo, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_UPhase, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.Admin_UPhase, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, 0, true, false, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));

                            if (Convert.ToDateTime(SQL_MyDataAdapter.SelectCommand.Parameters["@FromDate"].Value) == objLogin_Information.NullDate)
                            {
                                cmbPhaseInfo.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                            }
                            else
                            {
                                cmbPhaseInfo.SelectedValue = BL_Common.Common.Const_FirstPhaseID.ToString();
                            }
                        }
                    }
                    if ((Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0].Columns.Contains("TransactionDate") == true)
                    {
                        GridSortExpression expression = new GridSortExpression();
                        expression.FieldName = "TransactionDate";
                        expression.SortOrder = GridSortOrder.Descending;
                        grdSearchShow.MasterTableView.SortExpressions.AddSortExpression(expression);
                        grdSearchShow.MasterTableView.Rebind();
                    }
                }
                ////


                ajxmngr.FocusControl(grdSearchShow.ClientID);
            }
        }

        protected void grdSearchShow_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind || (e.RebindReason == GridRebindReason.PostBackEvent))
            {
                if (Convert.ToByte(Request["FilterationBasedON"]) == (byte)BL_Common.Common.Enum_Filteration_Based_ON.Show_Activate_Deactivate)
                {
                    grdSearchShow.MasterTableView.DataSource = (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0].Select("Deactivate = " + chkShowDeactivatedRecord.Checked);
                }
                else
                {
                    grdSearchShow.MasterTableView.DataSource = (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet);
                }
            }
        }

        protected void grdSearchShow_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (!IsPostBack)
            {
                BL_Common.Search_Component.Software_SubComponent_Wise_Set_Grid_Information_New(Session, Convert.ToByte(Request["SituationID"].ToString()), Convert.ToInt16(Request["SoftwareSubComponentID"].ToString()), grdSearchShow);//, (ViewState["Search_For_Functionality"] == null ? "" : ViewState["Search_For_Functionality"].ToString()));
                Page.Title = BL_Common.Search_Component.PageTitle;
            }
            int i = 0;
            double varGridWidth = grdSearchShow.Width.Value;
            string varFirstVisibleColumnUniqueName = "", varSecondVisibleColumnUniqueName = "";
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
                            varSecondVisibleColumnUniqueName = grdSearchShow.Columns[j + 1].UniqueName;
                            //ViewState["SecondVisibleColumnUniqueName"] = grdSearchShow.Columns[j+1].UniqueName;
                        }
                        i++;
                    }
                }
                foreach (GridColumn grColumn in grdSearchShow.Columns)
                {
                    if ((grColumn is GridEditableColumn) && (!(grColumn is GridTemplateColumn)))
                    {
                        if (filteringItem[grColumn.UniqueName].Controls[0] is CheckBox)
                        {
                            (filteringItem[grColumn.UniqueName].Controls[0] as CheckBox).Visible = false;
                        }
                        if (filteringItem[grColumn.UniqueName].Controls[0] is TextBox)
                        {
                            (filteringItem[grColumn.UniqueName].Controls[0] as TextBox).Width = System.Web.UI.WebControls.Unit.Percentage((int)(varGridWidth));
                            //(filteringItem[grColumn.UniqueName].Controls[0] as TextBox).AutoCompleteType = AutoCompleteType.None;
                            (filteringItem[grColumn.UniqueName].Controls[0] as TextBox).AutoCompleteType = AutoCompleteType.Disabled;
                            (filteringItem[grColumn.UniqueName].Controls[0] as TextBox).TabIndex = 1;
                           
                            (filteringItem[varFirstVisibleColumnUniqueName].Controls[0] as TextBox).Attributes.Add("OnKeyDown", "SetActiveRow(this,event)");
                            if (grdSearchShow.MasterTableView.GetItems(GridItemType.FilteringItem).Length > 1)
                            {
                                (filteringItem[varSecondVisibleColumnUniqueName].Controls[0] as TextBox).Attributes.Add("OnKeyDown", "SetActiveRow(this,event)");
                            }

                        }
                    }
                }
            }
        }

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
                    if ((Convert.ToInt32(ViewState["ActiveRow_FirstTime"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ActiveRow_FirstTime"]) == 0) && grdSearchShow.SelectedItems.Count == 0)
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
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Close_Page", "JustClose();", true);
                }
                return;
            }
        }
        protected void RadAjaxManager1_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            if (e.Argument == "SetFocus")
            {
                if (grdSearchShow.MasterTableView.GetItems(GridItemType.FilteringItem).Length > 0)
                {
                    GridFilteringItem filteringItem = (GridFilteringItem)grdSearchShow.MasterTableView.GetItems(GridItemType.FilteringItem)[0];
                    TextBox txtFirstFilterColumn = filteringItem[ViewState["FirstVisibleColumnUniqueName"].ToString()].Controls[0] as TextBox;
                    txtFirstFilterColumn.AutoCompleteType = AutoCompleteType.None;
                    txtFirstFilterColumn.AutoCompleteType = AutoCompleteType.Disabled;
                    txtFirstFilterColumn.Focus();
                }
            }
            else if (e.Argument == "LoadMoreRecords")
            {
                grdSearchShow.PageSize = grdSearchShow.PageSize = BL_Common.Common.Const_ComponentSearch_GridPageSize + grdSearchShow.PageSize;
                grdSearchShow.Rebind();
                ViewState["SetFocus"] = false;
                ViewState["SetActiveRow"] = Convert.ToInt32(ViewState["SetActiveRow"]) + 19;
            }
            else if (e.Argument == "SetItem")
            {
                grdSearchShow_SelectedIndexChanged(grdSearchShow, e);
            }
            else if (e.Argument == "SetFalse")
            {
                DataRow[] My_DataRow;
                if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                {
                    My_DataRow = (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0].Select("select = true");
                    if (My_DataRow.Length > 0)
                    {
                        My_DataRow[0]["select"] = false;
                    }
                    (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0].AcceptChanges();
                }
            }
        }
        protected void grdSearchShow_PreRender(object sender, EventArgs e)
        {
            if ((Convert.ToInt32(ViewState["ActiveRow"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ActiveRow"]) == -1) || (ViewState["ActiveRow_FirstTime"].ToString() == ""))
            {
                if (grdSearchShow.Items.Count > 0)
                {
                    grdSearchShow.Focus();
                    grdSearchShow.MasterTableView.Focus();
                    //  grdSearchShow.ClientSettings.ActiveRowIndex = grdSearchShow.PageSize.ToString();// (grdSearchShow.PageSize * grdSearchShow.CurrentPageIndex).ToString();
                    grdSearchShow.ClientSettings.ActiveRowIndex = ViewState["SetActiveRow"].ToString();
                    ViewState["ActiveRow_FirstTime"] = 0;
                }
            }
            else
            {
                ajxmngr.FocusControl(grdSearchShow);
                ajxmngr.FocusControl(grdSearchShow.MasterTableView);
                grdSearchShow.ClientSettings.ActiveRowIndex = ViewState["ActiveRow"].ToString();
                ViewState["ActiveRow"] = -1;
            }
            if (grdSearchShow.MasterTableView.GetItems(GridItemType.FilteringItem).Length > 0 && Convert.ToBoolean(ViewState["SetFocus"]) == true)
            {
                GridFilteringItem filteringItem = (GridFilteringItem)grdSearchShow.MasterTableView.GetItems(GridItemType.FilteringItem)[0];
                TextBox txtFirstFilterColumn = filteringItem[ViewState["FirstVisibleColumnUniqueName"].ToString()].Controls[0] as TextBox;
                txtFirstFilterColumn.Focus();
                txtFirstFilterColumn.AutoCompleteType = AutoCompleteType.None;
                txtFirstFilterColumn.AutoCompleteType = AutoCompleteType.Disabled;
            }
            else
            {
                ajxmngr.FocusControl(grdSearchShow);
                ajxmngr.FocusControl(grdSearchShow.MasterTableView);
            }
            foreach (GridColumn clm in grdSearchShow.Columns)
            {
                clm.CurrentFilterFunction = GridKnownFunction.Contains;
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
                e.Canceled = true;
            }
        }

        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            grdSearchShow.MasterTableView.DataSource = (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0].Select("Deactivate = " + chkShowDeactivatedRecord.Checked);
            grdSearchShow.Rebind();
            ViewState["SetFocus"] = true;
        }

        protected void btnOk_click(object sender, EventArgs e)
        {
            if (grdSearchShow.Items.Count != 0)
            {
                grdSearchShow_SelectedIndexChanged(grdSearchShow, e);
                ScriptManager.RegisterStartupScript(this, this.GetType(), "close_searchcomponent", "JustClose();", true);
            }
        }


        protected void cmbPhaseInfo_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                //if (Convert.ToInt32(cmbPhaseInfo.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPhaseInfo.SelectedValue) == 0)
                //{
                //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionPhaseRange]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPhaseInfo);
                //    return;
                //}

                SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                DataSet Sql_MyDataSet = new DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                int varFromphase, varToPhase;
                varFromphase = Convert.ToInt32((cmbPhaseInfo.Items[cmbPhaseInfo.SelectedIndex].FindControl("lblFromphase") as Label).Text);
                varToPhase = Convert.ToInt32((cmbPhaseInfo.Items[cmbPhaseInfo.SelectedIndex].FindControl("lblTophase") as Label).Text);

                SQL_MyDataAdapter = (SqlDataAdapter)Session[BL_Common.Common.Const_Search_Component_SQLDataAdapter_Session];
                if (SQL_MyDataAdapter != null)
                {
                    if (SQL_MyDataAdapter.SelectCommand.Parameters.Contains("@FromDate") == true)
                    {
                        if (varToPhase == 0)
                        {
                            SQL_MyDataAdapter.SelectCommand.Parameters[SQL_MyDataAdapter.SelectCommand.Parameters.IndexOf("@FromDate")].Value = objLogin_Information.NullDate.Date;
                        }
                        else
                        {
                            SQL_MyDataAdapter.SelectCommand.Parameters[SQL_MyDataAdapter.SelectCommand.Parameters.IndexOf("@FromDate")].Value = objLogin_Information.ServerDate.AddDays(1 - varToPhase).Date;
                        }
                    }

                    if (SQL_MyDataAdapter.SelectCommand.Parameters.Contains("@ToDate") == true)
                    {
                        SQL_MyDataAdapter.SelectCommand.Parameters[SQL_MyDataAdapter.SelectCommand.Parameters.IndexOf("@ToDate")].Value = objLogin_Information.ServerDate.AddDays(1 - varFromphase).Date;
                    }

                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);
                    Session[BL_Common.Common.Const_Search_Component_Session] = Sql_MyDataSet;

                    if ((Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0].Columns.Contains("Select") == false)
                    {
                        (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0].Columns.Add("Select", System.Type.GetType("System.Boolean"));
                    }
                    (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0].Columns[0].ColumnName = "ID";
                    (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0].AcceptChanges();
                    grdSearchShow.VirtualItemCount = (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0].Rows.Count;
                    grdSearchShow.PageSize = BL_Common.Common.Const_ComponentSearch_GridPageSize;
                    if ((Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0].Columns.Contains("TransactionDate") == true)
                    {
                        GridSortExpression expression = new GridSortExpression();
                        expression.FieldName = "TransactionDate";
                        expression.SortOrder = GridSortOrder.Descending;
                        grdSearchShow.MasterTableView.SortExpressions.AddSortExpression(expression);
                    }
                    grdSearchShow.Rebind();
                    ViewState["SetFocus"] = true;
                }
            }
            catch
            {
                throw;
            }
        }


    }
}