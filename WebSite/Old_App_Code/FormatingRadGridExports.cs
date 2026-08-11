//***********************************************************************
// Assembly         TelerikDemoforExportFormatting 
// Author           : Ken@Lassesen.com
// Created          : 06-23-2010
//
// Last Modified By : Ken.Lassesen
// Last Modified On : 06-23-2010
// Description      : Telerik Demo for Formatting. This is implemented as a
//            static routine to allow one line application to any grid in
//            a web application.
//***********************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

/// <summary>
/// Summary description for FormatingRadGridExports
/// </summary>
public static class FormatingRadGridExports
{
    /// <summary>
    /// Applies the default settings to the page. If user customization is implemented
    /// the settings here would come from their preferences stored in a Session object.
    /// Cavaet: Flat tables are assumed (no Axis involved)
    /// </summary>
    /// <param name="grid">a radGrid control</param>
    /// <param name="denyInserts">Turn off add new</param>
    /// <param name="gridid">Explicit name for resolving to</param>
    public static void Grid_ApplyExportFormatting(RadGrid grid)
    {
        grid.AutoGenerateColumns = grid.MasterTableView.Columns.Count == 0;
        grid.MasterTableView.CommandItemSettings.ShowExportToCsvButton = true;
        grid.MasterTableView.CommandItemSettings.ShowExportToExcelButton = true;
        grid.MasterTableView.CommandItemSettings.ShowExportToPdfButton = true;
        grid.MasterTableView.CommandItemSettings.ShowExportToWordButton = true;

        grid.ItemCreated += Grid_ItemCreated;
        grid.ItemCommand += Grid_ItemCommand;
        // NO Add record Button
        grid.ItemDataBound += Grid_ItemDataBoundNoAddRecord;

        grid.ExportSettings.Excel.Format = GridExcelExportFormat.Html;
        grid.ExportSettings.ExportOnlyData = false;
        grid.ExportSettings.HideStructureColumns = true;
        grid.ExportSettings.IgnorePaging = true;
        grid.ExportSettings.OpenInNewWindow = true;
        grid.ExportSettings.Pdf.Author = "Ken@Lassesen.com";
        grid.ExportSettings.Pdf.PageTitle = grid.MasterTableView.Caption;
        grid.ExportSettings.Pdf.Producer = "Telerik Demos";
        grid.ExportSettings.Pdf.Subject = grid.MasterTableView.Summary;

        // Change to legal paper for high column counts
        if (grid.MasterTableView.Columns.Count > 9)
        {
            grid.ExportSettings.Pdf.PaperSize = GridPaperSize.Legal;
        }
        // Change to portrait if many columns
        if (grid.MasterTableView.Columns.Count > 6)
        {
            Unit swapUnit = grid.ExportSettings.Pdf.PageWidth;
            grid.ExportSettings.Pdf.PageWidth = grid.ExportSettings.Pdf.PageHeight;
            grid.ExportSettings.Pdf.PageHeight = swapUnit;
        }
    }

    /// <summary>
    /// EVent handler to hide "Add New Record"
    /// </summary>
    /// <param name="sender">a radGrid instance</param>
    /// <param name="e">the type of event - looking for a GridCommandItem event</param>
    static void Grid_ItemDataBoundNoAddRecord(object sender, GridItemEventArgs e)
    {
        if (e.Item is GridCommandItem)
        {
            System.Web.UI.WebControls.Button addButton = e.Item.FindControl("AddNewRecordButton") as System.Web.UI.WebControls.Button;
            addButton.Visible = false;
            System.Web.UI.WebControls.LinkButton lnkButton = (System.Web.UI.WebControls.LinkButton)e.Item.FindControl("InitInsertButton");
            lnkButton.Visible = false;
        }
    }

    /// <summary>
    /// Handles the ItemCommand event of the Grid control and sets the
    /// CssClass to Export to signal ItemCreated to apply Sttles
    /// </summary>
    /// <param name="source">The source of the event.</param>
    /// <param name="e">The <see cref="Telerik.Web.UI.GridCommandEventArgs"/> instance containing the event data.</param>
    private static void Grid_ItemCommand(object source, GridCommandEventArgs e)
    {
        RadGrid grid = source as RadGrid;
        bool exportMe = false;
        switch (e.CommandName)
        {
            case RadGrid.ExportToPdfCommandName:
                exportMe = true;
                break;
            case RadGrid.ExportToWordCommandName:
                exportMe = true;
                break;
            case RadGrid.ExportToExcelCommandName:
                exportMe = true;
                break;
        }
        if (exportMe)
        {
            grid.CssClass = "Export";
            grid.MasterTableView.CommandItemDisplay = GridCommandItemDisplay.None;
            grid.MasterTableView.AllowFilteringByColumn = false;
            grid.MasterTableView.AllowSorting = false;
        }
    }

    /// <summary>
    /// Handles the ItemCreated event of the Grid control to apply
    /// formatting to the export
    /// </summary>
    /// <param name="sender">The source of the event.</param>
    /// <param name="e">The <see cref="GridItemEventArgs"/> instance containing the event data.</param>
    private static void Grid_ItemCreated(object sender, GridItemEventArgs e)
    {
        RadGrid grid = sender as RadGrid;
        if ((!string.IsNullOrEmpty(grid.CssClass)) && grid.CssClass == "Export")
        {
            if (e.Item is GridHeaderItem)
            {
                foreach (GridColumn col in grid.MasterTableView.Columns)
                {
                    if (col is GridButtonColumn)
                    {
                        col.Visible = false;
                    }
                }
                //GridHeaderItem headerItem = (GridHeaderItem)e.Item;
                //var items = GetStyleArray(Resources.Css.GridHeaderItem);
                //foreach (string key in items.Keys)
                //{
                //    headerItem.Style.Add(key, items[key]);
                //}
                //items = GetStyleArray(Resources.Css.GridHeaderItemCell);
                //foreach (TableCell cell in headerItem.Cells)
                //{
                //    foreach (string key in items.Keys)
                //    {
                //        cell.Style[key] = items[key];
                //    }
                //}
            }
            else if (e.Item is GridItem)
            {
                //GridItem gridItem = (GridItem)e.Item;
                //var items = GetStyleArray(Resources.Css.GridItem);
                //foreach (string key in items.Keys)
                //{
                //    gridItem.Style.Add(key, items[key]);
                //}

                //if (e.Item.ItemType == GridItemType.AlternatingItem)
                //{
                //    // If not given, fallback to usual
                //    items = String.IsNullOrEmpty(Resources.Css.GridAlternativeItemCell)
                //    ? GetStyleArray(Resources.Css.GridItemCell)
                //    : GetStyleArray(Resources.Css.GridAlternativeItemCell);
                //}
                //else
                //{
                //    items = GetStyleArray(Resources.Css.GridItemCell);
                //}

                //foreach (TableCell cell in gridItem.Cells)
                //{
                //    foreach (string key in items.Keys)
                //    {
                //        cell.Style.Add(key, items[key]);
                //    }
                //}
            }
            else if (e.Item is GridFooterItem)
            {
                //GridFooterItem footerItem = (GridFooterItem)e.Item;
                //var items = GetStyleArray(Resources.Css.GridFooterItem);
                //foreach (string key in items.Keys)
                //{
                //    footerItem.Style[key] = items[key];
                //}
                //items = GetStyleArray(Resources.Css.GridFooterItemCell);
                //foreach (TableCell cell in footerItem.Cells)
                //{
                //    foreach (string key in items.Keys)
                //    {
                //        cell.Style.Add(key, items[key]);
                //    }
                //}
            }
            else
            {
                Console.Write(e.Item.GetType().Name);
            }
        }
    }
    /// <summary>
    /// Gets a style array suitable for a griditem from a string.
    /// </summary>
    /// <param name="css">The CSS.</param>
    /// <returns></returns>
    private static SortedList<string, string> GetStyleArray(string css)
    {
        char[] sep1 = { ';', '{', '}', ' ' };
        char[] sep2 = { ':' };
        var ret = new SortedList<string, string>();
        string[] elements = css.Split(sep1, StringSplitOptions.RemoveEmptyEntries);
        foreach (string element in elements)
        {
            var parts = element.Split(sep2, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 2)
            {
                if (!ret.ContainsKey(parts[0]))
                {
                    ret.Add(parts[0], parts[1]);
                }
            }
        }
        return ret;
    }
}