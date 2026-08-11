<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_Report.aspx.cs" Inherits="DentaSoft.ProductionPlanning.pg_pp_Report" Theme="DentaSoftSkin" StylesheetTheme ="PagesSkin"%>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
    <title></title>
    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>
    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>
    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>
    <script type="text/javascript" language="javascript">
        function requestStart(sender, args) {
                    if (args.get_eventTarget().indexOf("DownloadPDF") > 0)
                args.set_enableAjax(false);
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
    <telerik:RadScriptManager ID="RadScriptManager1" Runat="server" AsyncPostBackTimeout="0">
    </telerik:RadScriptManager> 
    
    <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" Transparency="10" BackgroundPosition="Center" Height="100%" Width="100%">
        <img alt="" src="../Image/LoadingProgressBar.gif" style="border:0;"/>
    </telerik:RadAjaxLoadingPanel>
    <telerik:RadAjaxPanel ID="RadAjaxPanel1" runat="server" Width="98%">
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="ProductionPlanning-REPORT" SkinID="ScreenInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                   <%-- <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" />--%>
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help"></asp:HyperLink>
                    <img alt="" src="../Image/ProductionPlanning_Screen_Help.gif" />
                </td>
            </tr>
        </table>
        
        <table class="PanelTable">      
        
            <tr>
	            
                
                <td style="width:30px">
                </td> 
	             <td class="TD1">
                </td>
                
                
                <td class="TD3" >
                </td>
                
                
                <td class="TD4">
                </td>
                
                <td class="TD5">
                </td>
                
                <td class="TD2">
                </td>

                
                <td class="TD6">
                </td>
            </tr>
            <tr>
                
                <td style="width:30px">
                </td>
                <td>
                    <asp:Label ID="lblfunction" runat="server" SkinID="RequiredField" Text="Function"></asp:Label>
                </td>
                <td colspan = "2">
                    <telerik:RadComboBox ID="cmbfunction" runat="server" SkinID="ProductionPlanning_Combo" AutoPostBack="true" OnSelectedIndexChanged = "cmbfunction_SelectedIndexChanged"></telerik:RadComboBox>
                </td>
                <td>
                    <asp:Label ID="bllreport" runat="server" SkinID="RequiredField" Text="Report"></asp:Label>
                </td>
                <td colspan="2">
                    <telerik:RadComboBox ID="cmbreport" runat="server" SkinID="ProductionPlanning_Combo" AutoPostBack="true" OnSelectedIndexChanged = "cmbreport_SelectedIndexChanged"></telerik:RadComboBox>
                </td>
            </tr>
            
        </table>
        
        
            <div class="Control_Holder">
                <table class="PanelTable"  width="100%">
                    <tr>
                        <td>
                            <telerik:RadGrid ID="grdReport" runat="server" 
                                OnNeedDataSource="grdReport_NeedDataSource"
                                OnDetailTableDataBind="grdReport_DetailTableDataBind"
                                OnDataBinding="grdReport_DataBinding" 
                                PagerStyle-AlwaysVisible="true"
                                Height = "500px"
                                ShowGroupPanel="True" gridlines="None"
                                OnItemCreated = "grdReport_ItemCreated" onitemdatabound="grdReport_ItemDataBound"
                                > 
                                <MasterTableView HierarchyDefaultExpanded="false" AllowFilteringByColumn="true" TableLayout="Fixed" GroupLoadMode="server">
                                </MasterTableView>
                                <HeaderContextMenu>
			                        <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
		                        </HeaderContextMenu> 
                                <ClientSettings  ReorderColumnsOnClient="True" AllowDragToGroup="True" AllowColumnsReorder="True">
                                    <Scrolling AllowScroll="true"  />
                                    <Selecting AllowRowSelect="True"></Selecting>
                                    <Resizing AllowRowResize="True" AllowColumnResize="True" EnableRealTimeResize="True" ResizeGridOnColumnResize="false"></Resizing>
                                </ClientSettings>
                                <GroupingSettings ShowUnGroupButton="true" />
		                        <FilterMenu>
			                        <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
		                        </FilterMenu>
                            </telerik:RadGrid>
                        <%--<telerik:radgrid id="grdReport" runat="server" showgrouppanel="True" gridlines="None"
                            OnDetailTableDataBind="grdReport_DetailTableDataBind"
                            OnDataBinding="grdReport_DataBinding" 
                            PagerStyle-AlwaysVisible="true"
                            >
			                <HeaderContextMenu>
				                <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
			                </HeaderContextMenu>
			                <MasterTableView GroupLoadMode="server">
			                </MasterTableView>
			                <ClientSettings AllowDragToGroup="True">
			                </ClientSettings>
			                <FilterMenu>
				                <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
			                </FilterMenu>
		                </telerik:radgrid>--%>
                    </td>
                </tr>
              </table>
            </div>
        
        
        <%--<telerik:RadGrid ID="RadGrid2" runat="server" Skin="Outlook" DataSourceID="SqlDataSource1">
           <MasterTableView HierarchyDefaultExpanded="true" HierarchyLoadMode="Client" AllowSorting="true"
               DataKeyNames="MenuItemID, ParentMenuItemID" Width="100%">
               <SelfHierarchySettings ParentKeyName="ParentMenuItemID" KeyName="MenuItemID" />
           </MasterTableView>
           <ClientSettings AllowExpandCollapse="true" />
       </telerik:RadGrid>


<asp:SqlDataSource ID="SqlDataSource1" ConnectionString="<%$ ConnectionStrings:METACUBEConnectionString %>"
           ProviderName="System.Data.SqlClient" SelectCommand="select [Description], [MenuItemID], [Url],
[ParentMenuItemID] = case ParentMenuItemID when 0 
						then null else ParentMenuItemID end,
[ShowMenu], [SoftwareSubComponentID]
from [dbo].[auto_menuitem]
where parentmenuitemid in (306, 12, 22)
order by [ParentMenuItemID], [SequenceNo]"
           runat="server"></asp:SqlDataSource>--%>
           
        </telerik:RadAjaxPanel> 
            <telerik:RadWindowManager ID="rdwinOpen" runat="server" InitialBehaviors="Maximize"
            Behaviors="None" Modal="true" VisibleStatusbar="false" Skin="Vista" DestroyOnClose="true">
        </telerik:RadWindowManager>
        <%--<asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />    --%>
    </form>
</body>
</html>