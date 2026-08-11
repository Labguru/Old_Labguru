<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_PendingNotDispatchCaseDashboard.aspx.cs"
    Inherits="DentaSoft.Dashboard.pg_pp_PendingNotDispatchCaseDashboard" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">

            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

            function gridRequestStart(grid, eventArgs) {
                if ((eventArgs.EventTarget.indexOf("gridBtnExcel") != -1) ||
                    (eventArgs.EventTarget.indexOf("btnPrint") != -1)
                ) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }
        </script>
    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmReceivedCasesDashboard" runat="server" defaultbutton="btnrdwinClose">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="false"
            ClientEvents-OnRequestStart="gridRequestStart" ClientEvents-OnResponseEnd="OnResponseEnd"
            DefaultLoadingPanelID="RadAjaxLoadingPanel1" OnAjaxRequest="ajxmngr_AjaxRequest">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerAnalysis" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetail" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnPrint">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerAnalysis" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetail" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdDueToday_Two">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdDueToday_Two" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbFilterOn">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdDueToday_Two" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetail" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                 <telerik:AjaxSetting AjaxControlID="cmbJobEntryLocation">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdDueToday_Two" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetail" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="NOT DISPATCH CASES - AREA WISE" SkinID="ScreenInformation"
                        CssClass="Screen_HeaderInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                    <img alt="" src="../Image/Pages_Screen_Help.gif" />
                </td>
            </tr>
        </table>
        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <asp:Panel ID="pnlCustomerAnalysis" runat="server">
                    <table class="PanelTable" border="0">
                        <tr>
                            <td class="TD1_1"></td>
                            <td class="TD1_2"></td>
                            <td class="TD1_3"></td>
                            <td class="TD1_4"></td>
                            <td class="TD1_5"></td>
                            <td class="TD1_6"></td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblFilterOn" runat="server" Text="Filter On."></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo_WithoutWidth" ID="cmbFilterOn" runat="server" AutoPostBack="true"
                                    OnSelectedIndexChanged="cmbFilterOn_SelectedIndexChanged" Width="90px">
                                    <Items>
                                        <telerik:RadComboBoxItem Value="1" Text="Area" />
                                        <telerik:RadComboBoxItem Value="2" Text="City" Selected="true" />
                                        <telerik:RadComboBoxItem Value="3" Text="Station" />
                                        <telerik:RadComboBoxItem Value="4" Text="State" />
                                    </Items>
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="lblLocation" runat="server" Text="Location"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbJobEntryLocation" SkinID="Pages_Combo" TabIndex="16"
                                    runat="server" AutoPostBack="true" OnSelectedIndexChanged="cmbJobEntryLocation_SelectedIndexChanged" >
                                </telerik:RadComboBox>
                            </td>

                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <asp:Panel ID="pnlDetail" runat="server">
            <table class="PanelTable" border="0">
                <tr>
                    <td class="TD1_1"></td>
                    <td class="TD1_2"></td>
                    <td class="TD1_3"></td>
                    <td class="TD1_4"></td>
                    <td class="TD1_5"></td>
                    <td class="TD1_6"></td>
                </tr>
                <tr>
                    <td colspan="6">
                        <asp:Label ID="lblRecordCount" runat="server" Style="color: red; text-decoration: underline;" Font-Bold="true" Visible="false"></asp:Label>
                        <telerik:RadGrid ID="grdDueToday_Two" runat="server" SkinID="Pages_Grid_Without_Height_Export"
                            AllowMultiRowEdit="true" AllowPaging="false" AllowCustomPaging="false"
                            OnPreRender="grdDueToday_Two_PreRender" ShowFooter="true" GridLines="Both" BorderStyle="Solid">
                            <MasterTableView AutoGenerateColumns="false" EditMode="InPlace" GroupsDefaultExpanded="false"
                                CommandItemDisplay="Top">
                                <CommandItemTemplate>
                                    <asp:Button ID="gridBtnExcel1" CommandName="ExportToExcel" CssClass="btn_Red" Text="Export to Excel"
                                        runat="server" />
                                    <asp:Button ID="btnRefreshh" CommandName="Refresh" CssClass="btn_Red" Text="Refresh" Visible="false"
                                        runat="server" />
                                </CommandItemTemplate>
                                <Columns>
                                    <telerik:GridNumericColumn DataField="AreaID" UniqueName="AreaID" Visible="false"
                                        NumericType="Number" />
                                    <telerik:GridBoundColumn DataField="Area" UniqueName="Area" HeaderText="Area" HeaderStyle-Width="48px"
                                        ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                        SortExpression="Area" ReadOnly="true">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="Unit" UniqueName="Unit" HeaderText="NO. Of Cases" HeaderStyle-Width="15px"
                                        ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" DataType="System.Int32"
                                        ReadOnly="true" Aggregate="Sum" FooterText=" ">
                                    </telerik:GridBoundColumn>
                                </Columns>
                            </MasterTableView>
                            <ClientSettings Selecting-AllowRowSelect="false" EnablePostBackOnRowClick="false">
                            </ClientSettings>
                            <%-- <ClientSettings  AllowExpandCollapse="true">
                                    <Selecting AllowRowSelect="true" />
                                    <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false" UseStaticHeaders="true"/>
                                    <KeyboardNavigationSettings FocusKey="G" />
                                </ClientSettings>--%>
                        </telerik:RadGrid>
                    </td>
                </tr>

            </table>
        </asp:Panel>
        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnPrint" runat="server" Visible="false" Text="Export" CssClass="Operation_Button"
                            Width="45px" TabIndex="17" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" CommandName="Clear" TabIndex="7" Visible="false" />
                    </asp:Panel>
                </td>
            </tr>
        </table>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeaderMessage" runat="server" Text="Message" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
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
        <asp:Button runat="server" ID="btnrdwinClose" Style="display: none;" OnClick="btnrdwinClose_Click" />
    </form>
</body>
</html>
