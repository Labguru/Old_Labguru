<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_mc_Search1.aspx.cs"
    Inherits="DentaSoft.pg_mc_Search1" Theme="PagesSkin"  %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <script type="text/javascript" src="Scripts/collapsible_div.js"></script>

    <script type="text/javascript" src="Scripts/Script.js"></script>

    <telerik:RadCodeBlock ID="RadCodeBlock" runat="server">

        <script type="text/javascript">
            function HandleScrolling(e) {
                var grid = $find("<%=grdSearchShow.ClientID %>");

                var scrollArea = document.getElementById("<%= grdSearchShow.ClientID %>" + "_GridData");

                if (IsScrolledToBottom(scrollArea)) {
                    var currentlyDisplayedRecords = grid.get_masterTableView().get_pageSize() * (grid.get_masterTableView().get_currentPageIndex() + 1);

                    //if the presently visible items are less than the entire source records count 
                    //trigger an ajax request to increase them
                    if (currentlyDisplayedRecords < 100000 && grid.get_masterTableView()._virtualItemCount > grid.get_masterTableView().get_pageSize()) {
                        $find("<%= ajxmngr.ClientID %>").ajaxRequest("LoadMoreRecords");
                        //GridCreated();
                    }
                   
                    // var gridHeader = sender.GridHeaderDiv;
                   // var parent = $get("gridContainer");

                   // scrollArea.style.height = parent.clientHeight - scrollArea.clientHeight + "px";
                   // scrollArea.style.height = 500 + "px";
                }
            }
            //this method calculates whether you have reached the bottom when dragging the vertical grid scroll
            function IsScrolledToBottom(scrollArea) {
                var currentPosition = scrollArea.scrollTop + scrollArea.clientHeight;
                return currentPosition == scrollArea.scrollHeight;
            }

            function GridCreated() {
                var RadGrid1 = $find("<%= grdSearchShow.ClientID %>");
                //select one of the rows
               // RadGrid1.get_masterTableView().get_dataItems()[17].set_selected("true");
                // get the selected row
                var row = RadGrid1.get_masterTableView().get_selectedItems()[0];
                if (row) {
                    setTimeout(function() {
                        var rowElement = row.get_element();
                        //get the main table scrollArea HTML element
                        var scrollArea = RadGrid1.GridDataDiv;

                        //check if the selected row is below the viewable grid area
                        if ((rowElement.offsetTop - scrollArea.scrollTop) +
       rowElement.offsetHeight + 20 > scrollArea.offsetHeight) {
                            //scroll down to selected row
                            scrollArea.scrollTop = scrollArea.scrollTop +
        (rowElement.offsetTop - scrollArea.scrollTop) +
        (rowElement.offsetHeight - scrollArea.offsetHeight) +
        rowElement.offsetHeight;
                        }
                        //chck if the selected row is above the viewable grid area
                        else if ((rowElement.offsetTop - scrollArea.scrollTop) < 0) {
                            //scroll the selected row to the top
                            scrollArea.scrollTop = rowElement.offsetTop;
                        }
                    }, 200);
                }
            }

        </script>

        <script type="text/javascript">
            var editedRow = 0;
            var FromUpArrow = false;
            function SetActiveRow(sender, eventArgs) {
                var MasterTable;
                var grid = $find("<%= grdSearchShow.ClientID %>");
                if (grid != null) {
                    if (event.keyCode == 13 && grid.get_masterTableView().get_dataItems().length > 0) {

                        $find("<%= ajxmngr.ClientID %>").ajaxRequest("SetFalse");
                        grid.get_masterTableView().clearSelectedItems();
                        grid.get_masterTableView().fireCommand("Edit", editedRow);
                        AtFilter = false;
                    }
                    if (event.keyCode == 9) {
                        grid.raise_rowClick();
                    }
                    FromUpArrow = false
                }
            }

            var AtFilter = false;
            function MoveRow(sender, eventArgs) {

                var grid = $find("<%= grdSearchShow.ClientID %>");
                var masterTable = grid.get_masterTableView();

                // when pressed enter
                if (event.keyCode == 13) {
                    var grid = $find("<%= grdSearchShow.ClientID %>");
                    masterTable = sender.get_masterTableView();
                    if (grid.get_masterTableView().get_dataItems().length > 0) {
                        grid.get_masterTableView().get_dataItems()[editedRow].set_selected(true);
                        grid.get_masterTableView().fireCommand("Edit", editedRow);
                        if (grid.get_masterTableView().get_dataItems().length == parseInt(editedRow) + 1 && FromUpArrow == true) {
                            FromUpArrow = false;
                            SendAndClose();
                        }
                    }
                }
                // moving cursor from  filter to last record in grid
                if (eventArgs._keyCode == 38 && AtFilter == true && grid.get_masterTableView().get_dataItems().length != 1 && grid.get_masterTableView().get_dataItems().length != 0) {
                    var MasterTable;
                    var grid = $find("<%= grdSearchShow.ClientID %>");
                    grid.get_masterTableView().clearSelectedItems();
                    grid.get_masterTableView().get_dataItems()[grid.get_masterTableView().get_dataItems().length - 1].set_selected(true);
                    $find("<%= ajxmngr.ClientID %>").ajaxRequest("SetFocus1");
                    // grid.get_masterTableView().fireCommand("Edit", editedRow);
                    AtFilter = false;
                    FromUpArrow = true;
                }
                // moving cursor from  filter to First  record in grid
                if (eventArgs._keyCode == 40 && AtFilter == true && grid.get_masterTableView().get_dataItems().length != 1 && grid.get_masterTableView().get_dataItems().length != 0) {
                    var MasterTable;
                    var grid = $find("<%= grdSearchShow.ClientID %>");
                    grid.get_masterTableView().clearSelectedItems();
                    grid.get_masterTableView().get_dataItems()[0].set_selected(true);
                    grid.get_masterTableView().fireCommand("Edit", editedRow);
                    AtFilter = false;
                    FromUpArrow = true;
                }
                // moving cursor first record to filter in grid
                if ((eventArgs._keyCode == 38 && editedRow == 0)) { // up arrow key      
                    var grid = $find("<%= grdSearchShow.ClientID %>");
                    var masterTable = grid.get_masterTableView();
                    grid.get_masterTableView().clearSelectedItems();
                    grid.get_masterTableView().fireCommand("Edit", editedRow);
                    AtFilter = true;
                    FromUpArrow = true;
                    grid.clearActiveRow = true;
                }

                // moving cursor From Last record to filter in grid
                var grid = $find("<%= grdSearchShow.ClientID %>");
                var masterTable = grid.get_masterTableView();
                if (eventArgs._keyCode == 40 && grid.get_masterTableView().get_dataItems().length == parseInt(editedRow) + 1) { // down arrow key                     
                    if (grid.get_masterTableView().PageCount > 0 && grid.get_masterTableView().get_dataItems().length < grid.get_masterTableView()._virtualItemCount) {
                        $find("<%= ajxmngr.ClientID %>").ajaxRequest("LoadMoreRecords");
                    }
                    else {
                        grid.get_masterTableView().clearSelectedItems();
                        grid.get_masterTableView().fireCommand("Edit", editedRow);
                        AtFilter = true;
                    }
                }
                if ((eventArgs._keyCode == 40 || eventArgs._keyCode == 38) && AtFilter == true && grid.get_masterTableView().get_dataItems().length == 1) {
                    AtFilter = false;
                    FromUpArrow = true;
                    var grid = $find("<%= grdSearchShow.ClientID %>");
                    masterTable = sender.get_masterTableView();
                    grid.get_masterTableView().get_dataItems()[editedRow].set_selected(true);
                }
            }
            function GetItemIndex(sender, eventArgs) {
                var varMasterTable = sender.get_masterTableView();
                editedRow = eventArgs.get_itemIndexHierarchical();

            }
            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

            var masterTable;
            function GetGridObject(sender, eventArgs) {
                masterTable = sender.get_masterTableView();
            }
            function GetRadWindow() {
                var oWindow = null;
                if (window.radWindow) oWindow = window.radWindow;
                else if (window.frameElement.radWindow) oWindow = window.frameElement.radWindow;
                return oWindow;
            }

            function SendAndClose() {
                var oWindow = GetRadWindow();
                if (oWindow != null) {
                    var arg = new Array(1);
                    arg[0] = document.getElementById("hdfSoftwareSubComponentID").value;
                    document.getElementById("hdfKeyCode").value = "13";
                    $find("<%= ajxmngr.ClientID %>").ajaxRequest("SetItem");
                    oWindow.Close(arg);
                }
            }
            function JustClose() {
                var oWindow = GetRadWindow();
                if (oWindow != null) {
                    var arg = new Array(1);
                    arg[0] = document.getElementById("hdfSoftwareSubComponentID").value;
                    oWindow.Close(arg);
                }
            }
            function CloseWin() {
                if (event.keyCode == 27) {
                    var oWindow = GetRadWindow();
                    var arg = new Array(2);
                    arg[0] = document.getElementById("hdfSoftwareSubComponentID").value;
                    arg[1] = true;
                    $find("<%= ajxmngr.ClientID %>").ajaxRequest("SetFalse");
                    oWindow.Close(arg);
                }
                document.getElementById("hdfKeyCode").value = event.keyCode;
            }
        </script>

    </telerik:RadCodeBlock>
</head>
<body onkeydown="CloseWin()">
    <form id="form1" runat="server">
    <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
    </telerik:RadScriptManager>
    <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
        <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
    </telerik:RadAjaxLoadingPanel>
    <telerik:RadAjaxManager ID="ajxmngr" runat="server" ClientEvents-OnRequestStart="centerLoadingPanel"
        ClientEvents-OnResponseEnd="OnResponseEnd" EnablePageHeadUpdate="false" OnAjaxRequest="RadAjaxManager1_AjaxRequest">
        <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="grdSearchShow">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdSearchShow" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnGetDetail">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdSearchShow" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="ajxmngr">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdSearchShow" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbPhaseInfo">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdSearchShow" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnOk">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdSearchShow" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <asp:CheckBox ID="chkShowDeactivatedRecord" TabIndex="-1" runat="server" Text="Show deactivated record" />
    <asp:Button ID="btnGetDetail" TabIndex="-1" runat="server" Text="Get Detail" OnClick="btnGetDetail_Click" />
   <%-- <div style="height: 500px; width: 800px" id="gridContainer">--%>
        <telerik:RadGrid ID="grdSearchShow" runat="server" AutoGenerateColumns="false" OnNeedDataSource="grdSearchShow_NeedDataSource"
            TabIndex="-1" OnItemDataBound="grdSearchShow_ItemDataBound" Width="99%" ShowHeader="true"
            AllowSorting="true" GroupingSettings-CaseSensitive="false" Height="520px" PagerStyle-Visible="false"
            OnItemCommand="grdSearchShow_ItemCommand" AllowPaging="true" PageSize="50" AllowCustomPaging="true"
            ClientSettings-Resizing-AllowColumnResize="true" ClientSettings-Resizing-ResizeGridOnColumnResize="false"
            OnSelectedIndexChanged="grdSearchShow_SelectedIndexChanged" OnPreRender="grdSearchShow_PreRender"
            ClientSettings-Scrolling-EnableVirtualScrollPaging="false" ClientSettings-KeyboardNavigationSettings-AllowActiveRowCycle="false"
            SortingSettings-EnableSkinSortStyles="false">
            <MasterTableView TableLayout="Fixed" HeaderStyle-HorizontalAlign="Center" Width="100%">
                <Columns>
                    <telerik:GridTemplateColumn UniqueName="CheckBoxTemplateColumn" AllowFiltering="false">
                        <ItemTemplate>
                            <asp:CheckBox ID="CheckBox1" runat="server" AutoPostBack="True" />
                        </ItemTemplate>
                        <HeaderTemplate>
                            <asp:CheckBox ID="headerChkbox" runat="server" AutoPostBack="True" />
                        </HeaderTemplate>
                    </telerik:GridTemplateColumn>
                </Columns>
            </MasterTableView>
            <ClientSettings AllowKeyboardNavigation="true" EnablePostBackOnRowClick="false">
                <ClientEvents OnRowDblClick="SendAndClose" OnGridCreated="GetGridObject" OnKeyPress="MoveRow"
                    OnActiveRowChanged="GetItemIndex" OnScroll="HandleScrolling" />
                <Selecting AllowRowSelect="true" UseClientSelectColumnOnly="true" />
                <Scrolling AllowScroll="true" UseStaticHeaders="true" SaveScrollPosition="false" />
            </ClientSettings>
        </telerik:RadGrid>
   <%-- </div>--%>
    <br />
    <telerik:RadComboBox ID="cmbPhaseInfo" runat="server" TabIndex="3" Visible="false"
        HighlightTemplatedItems="true" Width="20%" Font-Names="Tahoma" Font-Size="11px"
        ForeColor="Black" EnableEmbeddedSkins="false" OnSelectedIndexChanged="cmbPhaseInfo_SelectedIndexChanged"
        AutoPostBack="true">
        <ItemTemplate>
            <table>
                <tr>
                    <td>
                        <asp:Label ID="lblDescription" runat="server" Text='<%# Eval("Description")%>' Visible="true"></asp:Label>
                    </td>
                    <td>
                        <asp:Label ID="lblFromphase" runat="server" Text='<%# Eval("Fromphase")%>' Visible="false"></asp:Label>
                    </td>
                    <td>
                        <asp:Label ID="lblTophase" runat="server" Text='<%# Eval("Tophase")%>' Visible="false"></asp:Label>
                    </td>
                </tr>
            </table>
        </ItemTemplate>
    </telerik:RadComboBox>
    <asp:Button ID="btnOk" runat="server" CssClass="btn_TurGreen" OnClick="btnOk_click" Text="OK"
        TabIndex="-1" />
    <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
    <asp:HiddenField ID="hdfKeyCode" runat="server" />
    </form>
</body>
</html>
