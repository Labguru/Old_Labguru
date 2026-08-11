<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_ds_Search.aspx.cs" Inherits="DentaSoft.pg_ds_Search"
    Theme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>

    <script type="text/javascript" src="Scripts/collapsible_div.js"></script>
  <telerik:RadCodeBlock ID="RadCodeBlock" runat="server">

        <script type="text/javascript">
            var editedRow = 0;
            var FromUpArrow = false;
            function SetActiveRow(sender, eventArgs) {
                var MasterTable;
                var grid = $find("<%= grdSearchShow.ClientID %>");
                if (grid != null) {
                    if (event.keyCode == 13 && grid.get_masterTableView().get_dataItems().length > 0) {

                        grid.get_masterTableView().clearSelectedItems();
                        grid.get_masterTableView().fireCommand("Edit", 0);
                        AtFilter = false;
                    }
                    if (event.keyCode == 9) {
                        grid.raise_rowClick();
                    }
                    FromUpArrow = false
                }
            }


            var AtFilter = false;
            function MoveRow(sender, eventArgs) {  // before it was control + down arrow key  //&& eventArgs._isCtrlPressed == true

                var grid = $find("<%= grdSearchShow.ClientID %>");
                var masterTable = grid.get_masterTableView();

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
                if (eventArgs._keyCode == 38 && AtFilter == true && grid.get_masterTableView().get_dataItems().length != 1 && grid.get_masterTableView().get_dataItems().length != 0) {
                    var MasterTable;
                    var grid = $find("<%= grdSearchShow.ClientID %>");
                    grid.get_masterTableView().clearSelectedItems();
                    grid.get_masterTableView().get_dataItems()[grid.get_masterTableView().get_dataItems().length - 1].set_selected(true);
                    grid.get_masterTableView().fireCommand("Edit", editedRow);
                    AtFilter = false;
                    FromUpArrow = true;
                }
                if (eventArgs._keyCode == 40 && AtFilter == true && grid.get_masterTableView().get_dataItems().length != 1 && grid.get_masterTableView().get_dataItems().length != 0) {
                    var MasterTable;
                    var grid = $find("<%= grdSearchShow.ClientID %>");
                    grid.get_masterTableView().clearSelectedItems();
                    grid.get_masterTableView().get_dataItems()[0].set_selected(true);
                    grid.get_masterTableView().fireCommand("Edit", editedRow);
                    AtFilter = false;
                    FromUpArrow = true;
                }
                //                //New Changes by sanjay on 17-June-2011....

                if ((eventArgs._keyCode == 38 && editedRow == 0)) { // up arrow key      
                    var grid = $find("<%= grdSearchShow.ClientID %>");
                    var masterTable = grid.get_masterTableView();
                    grid.get_masterTableView().clearSelectedItems();
                     grid.get_masterTableView().fireCommand("Edit", editedRow);
                    AtFilter = true;
                    FromUpArrow = true;
                    grid.clearActiveRow = true;
                }
                var grid = $find("<%= grdSearchShow.ClientID %>");
                var masterTable = grid.get_masterTableView();
                if (eventArgs._keyCode == 40 && grid.get_masterTableView().get_dataItems().length == parseInt(editedRow) + 1) { // down arrow key                     
                    grid.get_masterTableView().clearSelectedItems();
                    grid.get_masterTableView().fireCommand("Edit", editedRow);
                    AtFilter = true;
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
                editedRow = eventArgs.get_itemIndexHierarchical();


            }
            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

          
        </script>

    </telerik:RadCodeBlock>

    <script type="text/javascript">

        var masterTable;
        function GetGridObject(sender, eventArgs) {
            masterTable = sender.get_masterTableView();
            //sender._activeRowIndex = 0;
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
                oWindow.Close(arg);
                document.getElementById("hdfKeyCode").value = "13";
            }
        }

        function CloseWin() {
            if (event.keyCode == 27) {
                var oWindow = GetRadWindow();
                var arg = new Array(2);
                arg[0] = document.getElementById("hdfSoftwareSubComponentID").value;
                arg[1] = true;
                oWindow.Close(arg);
            }
            document.getElementById("hdfKeyCode").value = event.keyCode;

            //RowClick();
        }
    </script>
</head>
<body onkeydown="CloseWin()">
    <form id="form1" runat="server">
    <telerik:RadScriptManager ID="RadScriptManager1" runat="server">
    </telerik:RadScriptManager>
      <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
        <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
    </telerik:RadAjaxLoadingPanel>
    <telerik:RadAjaxManager ID="ajxmngr" runat="server" ClientEvents-OnRequestStart="centerLoadingPanel"
       EnablePageHeadUpdate="false" >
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
        </AjaxSettings>
    </telerik:RadAjaxManager>
    
    <asp:Button ID="btnGetDetail" runat="server" Visible="false" Text="Get Detail" OnClick="btnGetDetail_Click"/>
    <telerik:RadGrid ID="grdSearchShow" runat="server" AutoGenerateColumns="false" OnNeedDataSource="grdSearchShow_NeedDataSource" TabIndex="1" OnItemDataBound="grdSearchShow_ItemDataBound" Width="99%" AllowSorting="true"
        GroupingSettings-CaseSensitive="false" Height="520px" ClientSettings-Resizing-AllowColumnResize="true"
        ClientSettings-Resizing-ResizeGridOnColumnResize="false" OnSelectedIndexChanged="grdSearchShow_SelectedIndexChanged"
        OnPreRender="grdSearchShow_PreRender" OnItemCommand="grdSearchShow_ItemCommand"
        ClientSettings-KeyboardNavigationSettings-AllowActiveRowCycle="false">
        <MasterTableView tablelayout="Fixed" headerstyle-horizontalalign="Center" >
            <Columns>
                <telerik:GridTemplateColumn UniqueName="CheckBoxTemplateColumn" AllowFiltering="false"  >
                    <ItemTemplate>
                        <asp:CheckBox ID="CheckBox1" runat="server" OnCheckedChanged="ToggleRowSelection" 
                            AutoPostBack="True" />
                    </ItemTemplate>
                    <HeaderTemplate>
                        <asp:CheckBox ID="headerChkbox" runat="server" OnCheckedChanged="ToggleSelectedState"
                            AutoPostBack="True" />
                    </HeaderTemplate>
                </telerik:GridTemplateColumn>
            </Columns>
        </MasterTableView>
        <ClientSettings AllowKeyboardNavigation="true" EnablePostBackOnRowClick="true"   >
            <ClientEvents OnRowDblClick="SendAndClose" OnGridCreated="GetGridObject"  OnKeyPress="MoveRow" OnActiveRowChanged="GetItemIndex"   />
            <Selecting AllowRowSelect="true" UseClientSelectColumnOnly="true" />
            <Scrolling AllowScroll="true" UseStaticHeaders="true"
                SaveScrollPosition="true" />
        </ClientSettings>
    </telerik:RadGrid>
   <asp:Button ID="btnOk" runat="server" OnClick="btnOk_click" Text="OK" CssClass="btn_TurGreen"/>
    <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
    <asp:HiddenField ID="hdfKeyCode" runat="server" />
    
    </form>
</body>
</html>
