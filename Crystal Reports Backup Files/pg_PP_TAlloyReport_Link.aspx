<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_PP_TAlloyReport_Link.aspx.cs"
    Inherits="DentaSoft.Reports.pg_PP_TAlloyReport_Link" Theme="DentaSoftSkin" StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <script src="../Scripts/Script.js" type="text/javascript"></script>

    <script src="../Scripts/Script_New.js" type="text/javascript"></script>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">

            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }


            function requestStart(sender, args) {
                if (args.get_eventTarget().indexOf("DownloadPDF") > 0)
                    args.set_enableAjax(false);
            }

            function gridRequestStart(grid, eventArgs) {
                if ((eventArgs.EventTarget.indexOf("gridBtnExcel") != -1) || (eventArgs.EventTarget.indexOf("gridBtnWord") != -1) || (eventArgs.EventTarget.indexOf("gridBtnPdf") != -1) || (eventArgs.EventTarget.indexOf("gridBtnCsv") != -1)) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }
            function CloseIt() {
                var oWindow = GetRadWindow();
                oWindow.Close();
            }

        </script>

    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmCustomerStatement" runat="server" defaultbutton="btnrdwinClose">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="false"
            OnAjaxRequest="ajxmngr_AjaxRequest" ClientEvents-OnRequestStart="gridRequestStart"
            ClientEvents-OnResponseEnd="OnResponseEnd" DefaultLoadingPanelID="RadAjaxLoadingPanel1">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlInwardOutward" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdInwardOutward">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdInwardOutward" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdClosingStock">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdClosingStock" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="ALLOY REPORT" SkinID="ScreenInformation"
                        CssClass="Screen_HeaderInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                    <img alt="" src="../Image/Pages_Screen_Help.gif" />
                </td>
            </tr>
        </table>
        <asp:Panel ID="pnlInwardOutward" runat="server" Visible="true">
            <div class="Control_Holder_Head">
                <h3 class="trigger">
                    <a>
                        <asp:Label ID="lblSectionHeader2" runat="server" Text="Item Report" SkinID="SectionHeaderLabel"
                            CssClass="SectionHeaderLabel"></asp:Label></a></h3>
                <div class="Control_Holder">
                    <table class="PanelTable_1">
                        <tr>
                            <td class="TD1_1"></td>
                            <td class="TD1_2"></td>
                            <td class="TD1_3"></td>
                            <td class="TD1_4"></td>
                            <td class="TD1_5"></td>
                            <td class="TD1_6"></td>
                            <td class="TD1_7"></td>
                            <td class="TD1_8"></td>
                        </tr>
                        <tr>
                            <td colspan="4">
                                <asp:Label ID="lblitemCode" runat="server" Text="Item" Style="font-weight: bold"></asp:Label>
                            </td>
                            <td colspan="4" align="right">
                                <asp:Button ID="btnClose" runat="server" Text="X" Style="color: red;" OnClientClick="CloseIt();" ToolTip="Click to close" />
                            </td>
                        </tr>
                    </table>
                    <br />
                    <asp:Button ID="btnExpandAll" CssClass="btn_Red" Text="Expand All" OnClick="btnExpandAll_Click"
                        Style="color: Green;" runat="server" />
                    <telerik:RadGrid ID="grdInwardOutward" runat="server" OnPreRender="grdInwardOutward_PreRender"
                        SkinID="Pages_Grid_Without_Height_Max_Width_NoAddRow" AllowMultiRowEdit="false" Height="450px" AutoGenerateColumns="false"
                        GridLines="Both" OnNeedDataSource="grdInwardOutward_NeedDataSource" TabIndex="-1" ShowFooter="true"
                        ItemStyle-BorderStyle="Solid" HeaderStyle-BorderStyle="Solid" AllowFilteringByColumn="false">
                        <ExportSettings>
                            <Excel Format="Html" FileExtension=".xls" />
                            <Pdf PageTitle="Report" Title="Report" />
                        </ExportSettings>
                        <GroupingSettings CaseSensitive="false"></GroupingSettings>
                        <MasterTableView CommandItemDisplay="Top" Width="100%" GroupsDefaultExpanded="false" ShowGroupFooter="true"
                            GroupLoadMode="Client">
                            <GroupByExpressions>
                                <telerik:GridGroupByExpression>
                                    <SelectFields>
                                        <telerik:GridGroupByField FieldName="Month" HeaderText="Month" HeaderValueSeparator=" : "
                                            FormatString="<strong>{0}</strong>" />
                                        <telerik:GridGroupByField FieldName="Year" HeaderText="Year" HeaderValueSeparator=" : "
                                            FormatString="<strong>{0}</strong>" />
                                    </SelectFields>
                                    <GroupByFields>
                                        <telerik:GridGroupByField FieldName="Year" SortOrder="Descending" />
                                        <telerik:GridGroupByField FieldName="Monthno" SortOrder="Descending" />
                                    </GroupByFields>
                                </telerik:GridGroupByExpression>
                            </GroupByExpressions>
                            <CommandItemTemplate>
                                <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" runat="server"
                                    Text="Export to Excel" />
                            </CommandItemTemplate>
                            <Columns>
                                <telerik:GridBoundColumn DataField="Type" UniqueName="Type"
                                    HeaderText="Type" DataType="System.String" HeaderStyle-Width="100px" ReadOnly="true"
                                    HeaderStyle-Font-Italic="true" FilterListOptions="VaryByDataType" />
                                <telerik:GridBoundColumn DataField="Transactionnumber" UniqueName="Transactionnumber"
                                    HeaderText="Trans No." DataType="System.String" HeaderStyle-Width="100px" ReadOnly="true"
                                    HeaderStyle-Font-Italic="true" FilterListOptions="VaryByDataType" />
                                <telerik:GridBoundColumn DataField="Transactiondate" UniqueName="Transactiondate"
                                    HeaderText="Trans Date" DataType="System.String" HeaderStyle-Width="100px" ReadOnly="true"
                                    HeaderStyle-Font-Italic="true" FilterListOptions="VaryByDataType" />
                                <telerik:GridBoundColumn DataField="Units" UniqueName="Units" HeaderText="Quantity" Aggregate="Sum" FooterText=" " ItemStyle-HorizontalAlign="Right"
                                    FooterStyle-HorizontalAlign="Right"
                                    DataType="System.Decimal" HeaderStyle-Width="50px" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                                <telerik:GridBoundColumn DataField="Reason" UniqueName="Reason" HeaderText="Reason" Visible="false"
                                    DataType="System.String" HeaderStyle-Width="50px" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                            </Columns>
                        </MasterTableView>
                        <ClientSettings AllowKeyboardNavigation="true">
                            <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false" />
                            <KeyboardNavigationSettings FocusKey="G" />
                        </ClientSettings>
                        <GroupingSettings RetainGroupFootersVisibility="true" />
                    </telerik:RadGrid>
                    <telerik:RadGrid ID="grdClosingStock" runat="server" SkinID="Pages_Grid_Without_Height_Max_Width_NoAddRow" AllowMultiRowEdit="false"
                        Height="450px" AutoGenerateColumns="false" GridLines="Both" TabIndex="-1" ItemStyle-BorderStyle="Solid"
                        HeaderStyle-BorderStyle="Solid" AllowFilteringByColumn="false" ShowFooter="true">
                        <ExportSettings>
                            <Excel Format="Html" FileExtension=".xls" />
                            <Pdf PageTitle="Report" Title="Report" />
                        </ExportSettings>
                        <MasterTableView CommandItemDisplay="Top" Width="100%">
                            <CommandItemTemplate>
                                <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="Button" runat="server"
                                    Text="Export to Excel" />
                            </CommandItemTemplate>
                            <Columns>
                                <telerik:GridBoundColumn DataField="Type" UniqueName="Type"
                                    HeaderText="Type" DataType="System.String" HeaderStyle-Width="100px" ReadOnly="true"
                                    HeaderStyle-Font-Italic="true" FilterListOptions="VaryByDataType" />
                                <telerik:GridBoundColumn DataField="Transactionnumber" UniqueName="Transactionnumber"
                                    HeaderText="Trans No." DataType="System.String" HeaderStyle-Width="100px" ReadOnly="true"
                                    HeaderStyle-Font-Italic="true" FilterListOptions="VaryByDataType" />
                                <telerik:GridBoundColumn DataField="Transactiondate" UniqueName="Transactiondate"
                                    HeaderText="Trans Date" DataType="System.String" HeaderStyle-Width="100px" ReadOnly="true"
                                    HeaderStyle-Font-Italic="true" FilterListOptions="VaryByDataType" />
                                <telerik:GridBoundColumn DataField="Units" UniqueName="Units" HeaderText="Quantity" Aggregate="Sum" FooterText=" " ItemStyle-HorizontalAlign="Right"
                                    FooterStyle-HorizontalAlign="Right"
                                    DataType="System.Decimal" HeaderStyle-Width="50px" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                                <telerik:GridBoundColumn DataField="Reason" UniqueName="Reason" HeaderText="Reason" Visible="false"
                                    DataType="System.String" HeaderStyle-Width="50px" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                            </Columns>
                        </MasterTableView>

                        <ClientSettings AllowKeyboardNavigation="true">
                            <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false" />
                            <KeyboardNavigationSettings FocusKey="G" />
                        </ClientSettings>
                        <GroupingSettings RetainGroupFootersVisibility="true" />
                    </telerik:RadGrid>
                </div>
            </div>
        </asp:Panel>
        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnPrint" runat="server" Text="Print" CssClass="Operation_Button"
                            Width="45px" ValidationGroup="SavingValidation" CommandName="Print" TabIndex="11"
                            Visible="false" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" CommandName="Clear" TabIndex="12" Visible="false" OnClick="btnClear_Click   " />
                    </asp:Panel>
                </td>
            </tr>
        </table>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeaderMessage" runat="server" Text="Message" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel">
                    </asp:Label>
                </a>
            </h3>
            <asp:Panel ID="pnlMessage" runat="server">
                <table class="PanelTable">
                    <tr>
                        <td>
                            <asp:Label ID="lblMessage" runat="server" SkinID="lblMessage"></asp:Label>
                            <asp:ValidationSummary ID="vSummary" runat="server" ValidationGroup="SavingValidation"
                                SkinID="DentaSoft_vSummary" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
    </form>
</body>
</html>
