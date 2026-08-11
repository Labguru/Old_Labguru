<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_rpt_pp_QueryRegistrationReport.aspx.cs"
    Inherits="DentaSoft.Reports1.pg_rpt_pp_QueryRegistrationReport" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">

            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

            function gridRequestStart(grid, eventArgs) {
                if ((eventArgs.EventTarget.indexOf("gridBtnExcel") != -1) || (eventArgs.EventTarget.indexOf("gridBtnWord") != -1) || (eventArgs.EventTarget.indexOf("gridBtnPdf") != -1) || (eventArgs.EventTarget.indexOf("gridBtnCsv") != -1)) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }


        </script>

    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmMJobEntryRegister" runat="server" defaultbutton="btnrdwinClose">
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
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpQueryDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtCustomerCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnCustomer">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomer" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlQueryRegistration" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpQueryDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>               
                <telerik:AjaxSetting AjaxControlID="grdQueryRegistrationReport">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdQueryRegistrationReport" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpQueryDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnQueryCount">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdQueryInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpQueryDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdQueryRegistrationReport" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdQueryInformation">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdQueryInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlQueryRegistration" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpQueryDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                  <telerik:AjaxSetting AjaxControlID="grdQueryInformation">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdQueryInformation" UpdatePanelRenderMode="Inline" />
                       <telerik:AjaxUpdatedControl ControlID="pnlQueryRegistration" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpQueryDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="QUERY REGISTRATION" SkinID="ScreenInformation"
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
                <asp:Panel ID="pnlJobEntryRegister" runat="server">
                    <table class="PanelTable" border="0">
                        <tr>
                            <td>
                                <asp:Label ID="lblType" runat="server" Text="Organization Unit"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbOrgUnit" runat="server"
                                    AutoPostBack="false" SkinID="Pages_Combo" DropDownWidth="200px" TabIndex="1">
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="lblCustomer" runat="server" Text="Customer"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtCustomerCode" runat="server" SkinID="Pages_Text_Mid" AutoCompleteType="Disabled"
                                    AutoPostBack="true" OnTextChanged="txtCustomerCode_TextChanged" TabIndex="2">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnCustomer" runat="server" ImageUrl="~/Image/Component_Search.png"
                                    OnClick="imgbtnCustomer_Click" TabIndex="-1" />
                                <asp:HiddenField ID="hdfCustomerID" runat="server" />
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtCustomerDescription" runat="server" SkinID="Pages_Text_ReadOnly"
                                    AutoCompleteType="Disabled" TabIndex="-1">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblDateRange" runat="server" Text="From Date"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker SkinID="Pages_DTP" ID="dtpStartingDate" runat="server" TabIndex="3">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                <asp:Label ID="lblEnddate" runat="server" Text="To Date"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker SkinID="Pages_DTP" ID="dtpEndingDate" runat="server" TabIndex="4">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                <asp:Button ID="btnGetDetail" runat="server" Text="Get Detail" CssClass="btn_TurGreen"
                                    ValidationGroup="GetValidation" TabIndex="5" OnClick="btnGetDetail_Click" />
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <asp:Panel ID="pnlQueryRegistration" runat="server">
                    <table class="PanelTable">
                        <tr>
                            <td>
                                <telerik:RadGrid ID="grdQueryRegistrationReport" runat="server" SkinID="Pages_Grid_Without_Height_Paging"
                                    AllowMultiRowEdit="false" Height="480px" AutoGenerateColumns="true" GridLines="Both" HeaderStyle-Width="150px"
                                    TabIndex="6" AllowPaging="true" AllowCustomPaging="true" PageSize="20"
                                    OnPageIndexChanged="grdQueryRegistrationReport_PageIndexChanged" OnNeedDataSource="grdQueryRegistrationReport_NeedDataSource">
                                    <ExportSettings>
                                        <Excel Format="Html" FileExtension=".xls"  />
                                        <Pdf PageTitle="Report" Title="Report" />
                                    </ExportSettings>
                                    <MasterTableView CommandItemDisplay="Top" Width="100%">
                                        <CommandItemTemplate>
                                            <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" runat="server"
                                                Text="Export to Excel" OnClick="btnExport_Click" />
                                        </CommandItemTemplate>
                                        <Columns>
                                            <telerik:GridBoundColumn DataField="Transactionnumber" UniqueName="Transactionnumber" HeaderText="Imp No."
                                                DataType="System.String" />

                                            <telerik:GridBoundColumn DataField="Patient" UniqueName="Patient" HeaderText="Patient"
                                                HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String" ReadOnly="true" HeaderStyle-Font-Italic="true">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="Description" UniqueName="Description" HeaderText="Customer"
                                                HeaderStyle-Width="180px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String" ReadOnly="true" HeaderStyle-Font-Italic="true">
                                            </telerik:GridBoundColumn>

                                            <telerik:GridTemplateColumn UniqueName="QueryCount"  HeaderText="Query Count" HeaderStyle-Width="75px"
                                                SortExpression="QueryCount" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkbtnQueryCount" runat="server" Text='<%# Eval("QueryCount")%>'
                                                        OnClick="lnkbtnQueryCount_Click" ForeColor="Blue"></asp:LinkButton>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridDateTimeColumn DataField="Transactiondate" UniqueName="Transactiondate" HeaderText="Impression Date" DataFormatString="{0:dd-MM-yyyy}"
                                                DataType="System.DateTime" HeaderStyle-Width="130px" Visible="true" ReadOnly="true" />

                                        </Columns>
                                    </MasterTableView>
                                    <ClientSettings AllowKeyboardNavigation="true">
                                        <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false" />
                                        <KeyboardNavigationSettings FocusKey="G" />
                                    </ClientSettings>
                                </telerik:RadGrid>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
                <telerik:RadToolTip ID="tltpQueryDetails" Position="TopCenter" Animation="Resize" runat="server"
                    IsClientID="true" ManualClose="true" Skin="Web20" Width="700px" Height="500px"
                    ShowEvent="FromCode" TargetControlID="img1" ContentScrolling="Auto">
                    <asp:Label ID="Label2" runat="server" Text="Query Information" Style="font-weight: bold; color: blue;"></asp:Label>
                    <telerik:RadGrid ID="grdQueryInformation" runat="server" AutoGenerateColumns="true" 
                        Skin="PagesSkin" Style="height: auto; width: auto;" EnableEmbeddedSkins="false" Font-Names="Times New Roman"
                        Font-Size="11px" GridLines="Both" MasterTableView-NoMasterRecordsText="" MasterTableView-TableLayout="Auto" MasterTableView-EditMode="InPlace"
                        MasterTableView-HeaderStyle-HorizontalAlign="Center" MasterTableView-HeaderStyle-VerticalAlign="Middle"  >
                        <ExportSettings Excel-Format="Html" ExportOnlyData="true" FileName="Query Information">
                            <Excel FileExtension="xls" />
                            <Pdf PageTitle="Report" Title="Report" />
                        </ExportSettings>
                        <MasterTableView CommandItemDisplay="Top">
                            <CommandItemTemplate>
                                <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" Text="Export to Excel"
                                    runat="server" />
                            </CommandItemTemplate>
                        </MasterTableView>
                    </telerik:RadGrid>
                </telerik:RadToolTip>
            </div>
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
