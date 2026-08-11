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

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_Report : System.Web.UI.Page
    {
        #region Varibles_Declaration
            WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        #endregion

        protected void Page_PreLoad(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Session["Report_NeedDataSource"] = null;
            }
        }
        
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbfunction, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Report_Account, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                if (Convert.ToInt32(cmbfunction.SelectedValue == ""? BL_Common.Common.Const_Zero_Value_In_String_DataType:cmbfunction.SelectedValue) != 0)
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbreport, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Report_Account, BL_Common.Common.Enum_ComboListType.Clt_Boundid, cmbfunction.SelectedValue, 0, true);
                }
                ViewState["CurrentParentGroup"] = "";
            }
        }

        protected void cmbfunction_SelectedIndexChanged(object sender, EventArgs e)
        {
            grdReport.DataSource = null;
            grdReport.MasterTableView.GroupByExpressions.Clear();
            string[] str = new string[0];
            grdReport.MasterTableView.DataKeyNames = str;
            grdReport.MasterTableView.DataSource = null;
            grdReport.DataBind();
            if (Convert.ToInt32(cmbfunction.SelectedValue) != 0)
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbreport, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Report_Account, BL_Common.Common.Enum_ComboListType.Clt_Boundid, cmbfunction.SelectedValue, 0, true);
            }
        }

        protected void cmbreport_SelectedIndexChanged(object sender, EventArgs e)
        {
            grdReport.DataSource = null;
            grdReport.MasterTableView.GroupByExpressions.Clear();
            string[] str = new string[0];
            grdReport.MasterTableView.DataKeyNames = str;
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            //if (Convert.ToInt16(cmbreport.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_Auto_Report_Account.Account_Detail))
            //{
            //    ViewState["DefaultGroupBy"] = true;
            //    Session["Report_NeedDetailDataSource"] = objWS_ProductionPlanning.ProductionPlanning_Get_Report_DataTable(BL_Common.Common.Enum_Auto_Report_Account.Account_Detail, 2, BL_Common.Common.Enum_SoftwareSubComponent.PP_MMaterial, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, "", "", 0, 0, "");
            //    Session["Report_NeedDataSource"] = objWS_ProductionPlanning.ProductionPlanning_Get_Report_DataTable(BL_Common.Common.Enum_Auto_Report_Account.Account_Detail, 1, BL_Common.Common.Enum_SoftwareSubComponent.PP_MMaterial, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, "", "", 0, 0, "");

            //    GridGroupByField groupfield = new GridGroupByField();
            //    groupfield.FieldName = "ChartOfAccountID";
            //    groupfield.FieldAlias = "Chart_Of_Account";
            //    GridGroupByField selectfield = new GridGroupByField();
            //    selectfield.FieldName = "ChartOfAccount";
            //    selectfield.FieldAlias = "ChartOfAccount";
            //    GridGroupByExpression expression = new GridGroupByExpression();
            //    expression.SelectFields.Add(selectfield);
            //    expression.GroupByFields.Add(groupfield);
            //    grdReport.MasterTableView.GroupByExpressions.Add(expression);

            //    groupfield = new GridGroupByField();
            //    groupfield.FieldName = "AccountgroupID";
            //    groupfield.FieldAlias = "Account_Group";
            //    selectfield = new GridGroupByField();
            //    selectfield.FieldName = "AccountGroupID";

            //    expression = new GridGroupByExpression();
            //    expression.SelectFields.Add(selectfield);
            //    expression.GroupByFields.Add(groupfield);

            //    grdReport.MasterTableView.GroupByExpressions.Add(expression);

            //    if (Convert.ToInt16(cmbreport.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_Auto_Report_Account.Account_Detail))
            //    {
            //        grdReport.ShowHeader = true;
            //    }

            //    grdReport.DataSource = (Session["Report_NeedDataSource"] as DataTable);

            //    GridTableView grdTableViewDetail = new GridTableView();
            //    grdTableViewDetail.DataKeyNames = new string[] { "ChartOfAccountID","AccountGroupID" };
            //    grdReport.MasterTableView.DataKeyNames = new string[] { "ChartOfAccountID","AccountGroupID" };
            //    grdReport.MasterTableView.DetailTables.Add(grdTableViewDetail);

            //    GridRelationFields grdTableViewRelation1 = new GridRelationFields();
            //    grdTableViewRelation1.MasterKeyField = "AccountGroupID";
            //    grdTableViewRelation1.DetailKeyField = "ParentGroupID";

            //    //grdReport.grid

            //    grdReport.DataBind();
            //}
        }

        protected void grdReport_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (!e.IsFromDetailTable)
            {
                grdReport.DataSource = (Session["Report_NeedDataSource"] as DataTable);
            }
        }

        protected void Add_DetailGridView(GridTableView grdTableView, DataRow[] drowData)
        {
            GridTableView grdTableView1 = new GridTableView();
            GridRelationFields grdTableViewRelation1 = new GridRelationFields();
        }

        protected void grdReport_DetailTableDataBind(object source, Telerik.Web.UI.GridDetailTableDataBindEventArgs e)
        {
            try
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                GridDataItem dataItem = (GridDataItem)e.DetailTableView.ParentItem;
                string varChartOfAccountID = dataItem.GetDataKeyValue("ChartOfAccountID").ToString();
                string varAccountGroupID = dataItem.GetDataKeyValue("AccountGroupID").ToString();
                if (ViewState["CurrentParentGroup"].ToString() != varAccountGroupID)
                {
                    ViewState["CurrentParentGroup"] = varAccountGroupID;
                    if ((Session["Report_NeedDetailDataSource"] as DataTable).Select("ChartOfAccountID = " + varChartOfAccountID + "and ParentgroupID = " + ViewState["CurrentParentGroup"]).Length > 0)
                    {
                        e.DetailTableView.DataSource = (Session["Report_NeedDetailDataSource"] as DataTable).Select("ChartOfAccountID = " + varChartOfAccountID + "and ParentgroupID = " + ViewState["CurrentParentGroup"]);
                        GridTableView grdTableViewDetaillDetail = new GridTableView();
                        grdTableViewDetaillDetail.DataKeyNames = new string[] { "ChartOfAccountID", "AccountGroupID" };
                        e.DetailTableView.DetailTables.Add(grdTableViewDetaillDetail);

                        GridRelationFields grdTableViewRelation1 = new GridRelationFields();
                        grdTableViewRelation1.MasterKeyField = "AccountGroupID";
                        grdTableViewRelation1.DetailKeyField = "ParentGroupID";
                        e.DetailTableView.ParentTableRelation.Add(grdTableViewRelation1);
                        e.DetailTableView.DataBind();
                    }
                }
            }
            catch { }
        }

        private void FirstTime_GroupBy(GridGroupByExpression expression, int varSoftwaresubComponentID)
        {
            switch (varSoftwaresubComponentID)
            {
                case 1:
                    //avoid adding the total field twice
                    GridGroupByField existing = expression.SelectFields.FindByName("Description");
                    if (existing == null) //field is not present
                    {
                        //Construct and add a new aggregate field 
                        GridGroupByField field = new GridGroupByField();
                        field.FieldName = "Description";
                        field.FieldAlias = "Item";
                        field.Aggregate = GridAggregateFunction.None;
                        field.FormatString = "{0:D}";
                        expression.SelectFields.Add(field);
                        field = new GridGroupByField();
                        field.FieldName = "ItemCategory";
                        field.FieldAlias = "ItemCategory";
                        field.Aggregate = GridAggregateFunction.None;
                        field.FormatString = "{0:D}";
                        expression.SelectFields.Add(field);
                        field = new GridGroupByField();
                        field.FieldName = "ItemGroup";
                        field.FieldAlias = "ItemGroup";
                        field.Aggregate = GridAggregateFunction.None;
                        field.FormatString = "{0:D}";
                        expression.SelectFields.Add(field);
                        expression.GroupByFields.Add(field);
                    }
                    else //field is present then set a format string
                    {
                        existing.FormatString = "{0:C}";
                    }
                    break;
            }
        }

        protected void grdReport_DataBinding(object sender, EventArgs e)
        {
            //try
            //{
            //    GridTableView grdTableView1 = new GridTableView();
            //    GridRelationFields grdTableViewRelation1 = new GridRelationFields();
            //    grdTableView1.ShowHeadersWhenNoRecords = true;
            //    grdTableView1.TableLayout = GridTableLayout.Fixed;
            //    grdTableView1.Width = 500;

            //    GridTableView grdTableView2 = new GridTableView();
            //    GridRelationFields grdTableViewRelation2 = new GridRelationFields();
            //    grdTableView2.ShowHeadersWhenNoRecords = true;
            //    grdTableView2.TableLayout = GridTableLayout.Fixed;
            //    grdTableView2.Width = 500;

            //    if (Convert.ToInt16(cmbreport.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_Auto_Report_Account.Products_by_Cases))
            //    {
            //        grdReport.MasterTableView.DataKeyNames = new string[] { "ItemID" };
            //        grdReport.MasterTableView.DetailTables.Add(grdTableView1);
            //        //grdTableView1.AllowFilteringByColumn = true;
            //        grdTableView1.DataKeyNames = new string[] { "CaseID" };
            //        grdTableView1.ParentTableRelation.Add(grdTableViewRelation1);
            //        grdTableViewRelation1.DetailKeyField = "ItemID";
            //        grdTableViewRelation1.MasterKeyField = "ItemID";
            //        grdTableView1.Name = "Case";

            //        grdTableView1.DetailTables.Add(grdTableView2);
            //        grdTableView2.ParentTableRelation.Add(grdTableViewRelation2);
            //        //grdTableView2.AllowFilteringByColumn = true;
            //        grdTableViewRelation2.DetailKeyField = "CaseID";
            //        grdTableViewRelation2.MasterKeyField = "CaseID";
            //        grdTableView2.DataKeyNames = new string[] { "CaseID" };
            //        grdTableView2.Name = "Solution";

            //        if (this.grdReport.MasterTableView.GroupByExpressions.Count == 0 && Convert.ToBoolean(ViewState["DefaultGroupBy"]))
            //        {
            //            GridGroupByField field = new GridGroupByField();
            //            field.FieldName = "ItemID";
            //            field.FieldAlias = "Item";
            //            //field.Aggregate = GridAggregateFunction.None;
            //            GridGroupByExpression expression = new GridGroupByExpression();

            //            expression.SelectFields.Add(field);
            //            expression.GroupByFields.Add(field);

            //            ViewState["DefaultGroupBy"] = false;
            //            try
            //            {
            //                this.grdReport.MasterTableView.GroupByExpressions.Add(expression);
            //                this.grdReport.MasterTableView.GroupsDefaultExpanded = true;
            //                if (this.grdReport.MasterTableView.GroupByExpressions.Count > 0)
            //                {
            //                    //refresh on RreRender if grid not rebound
            //                    this.grdReport.MasterTableView.SetLevelRequiresBinding();
            //                }
            //            }
            //            catch (Exception ex)
            //            {
            //            }
            //            finally
            //            {
            //                grdReport.Rebind();
            //            }
            //        }
            //    }
            //}
            //catch { }
            //finally { }

        }

        protected void grdReport_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridNestedViewItem)
            {
                GridNestedViewItem nestedItem = e.Item as GridNestedViewItem;
                nestedItem.NestedViewCell.PreRender += new EventHandler(NestedViewCell_PreRender);
            }
        }

        private void grdReport_PreRender(object sender, EventArgs e)
        {
            SetGrid_Columns(grdReport.MasterTableView, 1, 2, 3, 4, 5);
        }

        private void NestedViewCell_PreRender(object sender, EventArgs e)
        {
            ((Control)sender).Controls[0].SetRenderMethodDelegate(new RenderMethod(this.NestedViewTable_Render));
        }

        protected void NestedViewTable_Render(HtmlTextWriter writer, Control control)
        {
            control.SetRenderMethodDelegate(null);

            writer.Write("<div style='height: 200px; width: 900px; overflow: auto;'>");
            control.RenderControl(writer);
            writer.Write("</div>");
        }

        protected void grdReport_ItemDataBound(object sender, GridItemEventArgs e) { }

        public static void SetGrid_Columns(GridTableView tbl, params int[] arg)
        {
            for (int j = 0; j < tbl.AutoGeneratedColumns.Length; j++)
            {
                tbl.AutoGeneratedColumns[j].HeaderStyle.Width = 150;
                //tbl.AutoGeneratedColumns[j].HeaderText = tbl.AutoGeneratedColumns[j].HeaderText.Replace('_',' ');
            }
            for (int i = 0; i < arg.Length; i++)
            {
                if (tbl.AutoGeneratedColumns.Length > arg[i])
                    tbl.AutoGeneratedColumns[arg[i]].Visible = false;
            }
        }
    }
}