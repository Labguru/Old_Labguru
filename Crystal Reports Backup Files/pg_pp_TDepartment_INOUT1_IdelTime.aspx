<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_TDepartment_INOUT1_IdelTime.aspx.cs"
    Inherits="DentaSoft.ProductionPlanning.pg_pp_TDepartment_INOUT1_IdelTime" Theme="DentaSoftSkin"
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
                <telerik:AjaxSetting AjaxControlID="grdShipmentDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdShipmentDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbTIdleTime">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdShipmentDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="IDLE TIME" SkinID="ScreenInformation"
                        CssClass="Screen_HeaderInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                    <img alt="" src="../Image/Pages_Screen_Help.gif" />
                </td>
            </tr>
        </table>
        <asp:Panel ID="pnlImport" runat="server">
            <table class="PanelTable" border="0">
                <tr>
                    <td class="TD1"></td>
                    <td class="TD3"></td>
                    <td class="TD4"></td>
                    <td class="TD5"></td>
                    <td class="TD6"></td>
                    <td class="TD1"></td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblIdelTime" runat="server" Text="Idle Time Frequencey"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadComboBox SkinID="Pages_Combo_WithoutWidth" ID="cmbTIdleTime" runat="server" TabIndex="1"
                            OnSelectedIndexChanged="cmbTIdleTime_SelectedIndexChanged" AutoPostBack="true">
                            <Items>
                               <%-- <telerik:RadComboBoxItem Value="0" Text="" Selected="true" />--%>
                                <telerik:RadComboBoxItem Value="1" Text="30 Min" />
                                <telerik:RadComboBoxItem Value="2" Text="1 HR" />
                                <telerik:RadComboBoxItem Value="3" Text="2 HRs" />
                                <telerik:RadComboBoxItem Value="4" Text="4 HRs" />
                                <telerik:RadComboBoxItem Value="5" Text="6 HRs" />
                                <telerik:RadComboBoxItem Value="6" Text="8 HRs" />
                                <telerik:RadComboBoxItem Value="7" Text="10 HRs" />
                                <telerik:RadComboBoxItem Value="8" Text="12 HRs" />
                                <telerik:RadComboBoxItem Value="9" Text="14 HRs" />
                                <telerik:RadComboBoxItem Value="10" Text="16 HRs" />
                            </Items>
                        </telerik:RadComboBox>
                    </td>
                </tr>
            </table>
        </asp:Panel>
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
                <tr id="trOld" runat="server">
                    <td colspan="6">
                        <asp:Label ID="lblRecordCount" runat="server" Style="color: red; text-decoration: underline;" Font-Bold="true" Visible="false"></asp:Label>
                        <telerik:RadGrid ID="grdShipmentDetails" runat="server" OnPreRender="grdShipmentDetails_PreRender"
                            SkinID="Pages_Grid_Without_Height_Export" AllowMultiRowEdit="true" Height="475px"
                            TabIndex="-1" ItemStyle-BorderStyle="Solid" AutoGenerateColumns="true"
                            AllowSorting="false" AllowPaging="true" HeaderStyle-Width="100px"
                            OnNeedDataSource="grdShipmentDetails_NeedDataSource"
                            PageSize="50" OnPageIndexChanged="grdShipmentDetails_PageIndexChanged"
                            OnColumnCreated="grdShipmentDetails_ColumnCreated"
                            ExportSettings-ExportOnlyData="true" ExportSettings-IgnorePaging="true" ShowFooter="true"
                            OnCustomAggregate="grdShipmentDetails_CustomAggregate">
                            <ExportSettings>
                                <Excel Format="Html" FileExtension=".xls" />
                                <Pdf PageTitle="Report" Title="Report" />
                            </ExportSettings>
                            <MasterTableView CommandItemDisplay="Top" Width="100%" GroupsDefaultExpanded="true"
                                GroupLoadMode="Client" ShowGroupFooter="false">
                                <CommandItemTemplate>
                                    <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="Button" runat="server"
                                        Text="Export to Excel" OnClick="gridBtnExcel_Click" Visible="false" />
                                </CommandItemTemplate>
                            </MasterTableView>
                            <ClientSettings AllowKeyboardNavigation="true">
                                <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false"
                                    UseStaticHeaders="true" />
                                <KeyboardNavigationSettings FocusKey="G" />
                            </ClientSettings>
                            <GroupingSettings RetainGroupFootersVisibility="false" />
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
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button" Visible="false"
                            OnClick="btnClear_Click" Width="45px" CommandName="Clear" TabIndex="4" />
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="55px"
                            CommandName="Save" TabIndex="9"
                            Visible="false" />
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

