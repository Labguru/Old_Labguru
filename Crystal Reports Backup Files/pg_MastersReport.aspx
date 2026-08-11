<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_MastersReport.aspx.cs"
    Inherits="DentaSoft.pg_MastersReport" Theme="DentaSoftSkin" StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <script src="Scripts/collapsible_div.js" type="text/javascript"></script>

    <script src="Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript" language="javascript">

            function gridRequestStart(grid, eventArgs) {
                if ((eventArgs.EventTarget.indexOf("gridBtnExcel") != -1) || (eventArgs.EventTarget.indexOf("btnexcel") != -1) || (eventArgs.EventTarget.indexOf("gridBtnPdf") != -1) || (eventArgs.EventTarget.indexOf("gridBtnCsv") != -1)) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }
        </script>

    </telerik:RadScriptBlock>
</head>
<body>
    <form id="form1" runat="server">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="false"
            ClientEvents-OnRequestStart="gridRequestStart" ClientEvents-OnResponseEnd="OnResponseEnd"
            DefaultLoadingPanelID="RadAjaxLoadingPanel1">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="grdReport">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlMain" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdReport" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbSSC">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlMain" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdReport" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <asp:Panel ID="pnlMain" runat="server">
            <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
            <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
                <tr>
                    <td class="Screen_Information">
                        <asp:Label ID="lblScreenInformation" runat="server" Text="MASTER-REPORT" SkinID="ScreenInformation"></asp:Label>
                    </td>
                    <td class="Screen_Help" align="center">
                        <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help"></asp:HyperLink>
                        <img alt="" src="../Image/Finance_Screen_Help.gif" />
                    </td>
                </tr>
            </table>
            <table class="PanelTable">
                <tr>
                    <td style="width: 30px"></td>
                    <td class="TD1"></td>
                    <td class="TD3"></td>
                    <td class="TD4"></td>
                    <td class="TD5"></td>
                    <td class="TD2"></td>
                    <td class="TD6"></td>
                </tr>
                <tr>

                    <td colspan="2">
                        <asp:Label ID="lblBusinessprocess" runat="server" Text="Business process" SkinID="RequiredField"></asp:Label>
                    </td>
                    <td colspan="2">
                        <telerik:RadComboBox ID="cmbSSC" runat="server" SkinID="Pages_Combo" AutoPostBack="true" AllowCustomText="true" MarkFirstMatch="true"
                            OnSelectedIndexChanged="cmbSSC_SelectedIndexChanged">
                        </telerik:RadComboBox>
                        <telerik:RadComboBox ID="cmbFunctions" runat="server" SkinID="DentaSoft_Max_Combo"
                            Width="450px" Visible="false">
                            <Items>
                                <telerik:RadComboBoxItem runat="server" Selected="True" Text="" Value="0" />
                            </Items>
                            <ItemTemplate>
                                <div id="div2">
                                    <telerik:RadTreeView runat="server" ID="rdtrvwNumberingSystem" DataSourceID="dsMainMenu"
                                        DataFieldID="SoftwareSubComponentID" DataFieldParentID="ParentID" DataTextField="SoftwareSubComponent"
                                        DataValueField="SoftwareSubComponentID" OnNodeClick="NodeClick_Click" Height="300px">
                                        <DataBindings>
                                            <telerik:RadTreeNodeBinding TextField="SoftwareSubComponent" Expanded="false" Checked="true"
                                                Checkable="true" />
                                        </DataBindings>
                                    </telerik:RadTreeView>
                                </div>
                            </ItemTemplate>
                        </telerik:RadComboBox>
                        <asp:RequiredFieldValidator ID="rqfvUserDefine" runat="server" ControlToValidate="cmbFunctions"
                            Display="None" ErrorMessage="Please Select Master" SetFocusOnError="True" ValidationGroup="SavingValidation">
                        </asp:RequiredFieldValidator>
                    </td>
                </tr>
            </table>
            <div>
                <telerik:RadGrid ID="grdReport" runat="server"
                    AllowMultiRowEdit="true" GridLines="Both" HeaderStyle-Wrap="true" HeaderStyle-Width="195px"
                    SkinID="Pages_Grid_Without_Height_Export" Height="450px"
                    TabIndex="-1" ItemStyle-BorderStyle="Solid" HeaderStyle-BorderStyle="Solid" AutoGenerateColumns="true"
                    AllowSorting="false" AllowCustomPaging="true"
                    AllowPaging="true" PageSize="20" OnItemCreated="grdReport_ItemCreated1"
                    ShowFooter="false" ExportSettings-ExportOnlyData="true"
                    OnNeedDataSource="grdReport_NeedDataSource"
                    OnItemCommand="grdReport_ItemCommand"
                    OnPageIndexChanged="grdReport_PageIndexChanged" MasterTableView-GridLines="Both">
                    <ExportSettings IgnorePaging="true" FileName="Customers">
                        <Excel Format="Html" FileExtension=".xls"   />
                        <Pdf PageTitle="Report" Title="Report"  />
                    </ExportSettings>
                    <MasterTableView CommandItemDisplay="Top" Width="100%">
                        <CommandItemTemplate>
                            <asp:Button ID="gridBtnExcel" CssClass="btn_Red" Text="Export to Excel"
                                runat="server" OnClick="gridBtnExcel_Click"  />
                            <asp:Button ID="gridBtnWord" CommandName="ExportToWord" CssClass="Button" Text="Export to Word"
                                runat="server" Visible="false" />
                            <asp:Button ID="gridBtnPdf" CssClass="Button" Text="Export to PDF" OnClick="btnPdf_Click"
                                runat="server" Visible="false" />
                            <asp:Button ID="gridBtnCsv" CommandName="ExportToCsv" CssClass="Button" Text="Export to CSV"
                                runat="server" Visible="false" />
                            <asp:Button ID="btnexcel" CommandName="ExportToExcel"  runat="server"  CssClass="btn_Red"
                                Text="Export to Excel new"  />
                        </CommandItemTemplate>
                    </MasterTableView>
                    <ClientSettings AllowDragToGroup="True">
                        <%--<Scrolling AllowScroll="true" SaveScrollPosition="true" ScrollHeight="100" EnableVirtualScrollPaging="true"
                        UseStaticHeaders="true" />--%>
                        <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false" />
                        <KeyboardNavigationSettings FocusKey="G" />
                    </ClientSettings>
                    <GroupingSettings ShowUnGroupButton="true" />
                </telerik:RadGrid>
            </div>
        </asp:Panel>
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
        <asp:SqlDataSource ID="dsMainMenu" OnInit="dsMainMenu_Init" runat="server"></asp:SqlDataSource>
    </form>
</body>
</html>
