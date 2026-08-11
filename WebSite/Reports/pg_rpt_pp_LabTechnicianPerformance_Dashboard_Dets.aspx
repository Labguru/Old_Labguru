<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_rpt_pp_LabTechnicianPerformance_Dashboard_Dets.aspx.cs"
    Inherits="DentaSoft.Reports.pg_rpt_pp_LabTechnicianPerformance_Dashboard_Dets" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <style type="text/css">
        .button-success, .button-error, .button-warning, .button-secondary {
            color: white;
            font-size: smaller;
        }

        .button-success {
            background: rgb(102, 163, 255); /* this is a green */
            font-size: smaller;
        }

        .styled-button-5 {
            background-color: #606c88;
            color: #fff;
            font-family: 'Helvetica Neue',sans-serif;
            font-size: 12px;
            line-height: 30px;
            border-radius: 20px;
            -webkit-border-radius: 20px;
            -moz-border-radius: 20px;
            border: 0;
            text-shadow: #C17C3A 0 -1px 0;
            width: 100px;
            height: 32px;
        }
    </style>
    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">


            function gridRequestStart(grid, eventArgs) {
                if ((eventArgs.EventTarget.indexOf("gridBtnExcel") != -1)) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            } </script>

    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmLabTechnicianPerformence_Dashboard_Dets" runat="server" defaultbutton="btnrdwinClose">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="true" OnAjaxRequest="ajxmngr_AjaxRequest"
            ClientEvents-OnRequestStart="gridRequestStart" ClientEvents-OnResponseEnd="OnResponseEnd"
            DefaultLoadingPanelID="RadAjaxLoadingPanel1">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdLabTechnician">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdLabTechnician" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlDetail" UpdatePanelRenderMode="Inline" /> 

                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmblastWeek">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="lblScreenInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdHR">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdHR" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>


            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="LAB TECHNICIAN PERFORMANCE DETAILS"
                        SkinID="ScreenInformation" CssClass="Screen_HeaderInformation"></asp:Label>
                </td>
            </tr>
        </table>

        <table class="PanelTable" border="0">
            <tr>
                <td class="TD_New1">
                    <asp:Label ID="lbllastWeek" runat="server" Text="Last Week"></asp:Label>
                </td>
                <td class="TD1_1">
                    <telerik:RadComboBox SkinID="Pages_Combo" ID="cmblastWeek" runat="server" TabIndex="1" AutoPostBack="true" OnSelectedIndexChanged="cmblastWeek_SelectedIndexChanged">
                    </telerik:RadComboBox>
                </td>

                <td class="TD_New1">
                    <asp:Label ID="Label1" runat="server" Text="Job Type"></asp:Label>
                </td>
                <td class="TD1_1">
                    <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbJobType" runat="server" TabIndex="3">
                        <Items>
                            <telerik:RadComboBoxItem Value="0" Text="All" />
                            <telerik:RadComboBoxItem Value="1" Text="New Job" />
                            <telerik:RadComboBoxItem Value="2" Text="New Job Less" />
                            <telerik:RadComboBoxItem Value="3" Text="Other Job" />
                        </Items>
                    </telerik:RadComboBox>
                </td>
                <td style="display:none;">
                    <asp:Label ID="lblHourlyReport" runat="server" Text="Show hourly productivity"></asp:Label>
                    <asp:CheckBox ID="chkShowHPR" runat="server" />
                </td>

                <td class="TD1_1" align="left">
                    <asp:Button ID="btnGetDetail" runat="server" CssClass="btn_TurGreen" Text="Get Detail"
                        TabIndex="4" OnClick="btnGetDetail_Click" />
                </td>

            </tr>
        </table>

        <asp:Panel ID="pnlDetail" runat="server">
            <table class="PanelTable" border="0">
                <tr id="tr1" runat="server" visible="false">
                    <td>
                        <telerik:RadGrid ID="grdLabTechnician" runat="server"
                            AllowMultiRowEdit="false" Height="510px" SkinID="Pages_Grid_Without_Height_Max_Width_NoAddRow_1"
                            TabIndex="-1" GridLines="Both" ItemStyle-BorderStyle="Solid" HeaderStyle-BorderStyle="Solid"
                            AllowSorting="true" OnSortCommand="grdLabTechnician_SortCommand">
                            <ExportSettings>
                                <Excel FileExtension="xls" />
                                <Pdf PageTitle="Report" Title="Report" />
                            </ExportSettings>
                            <MasterTableView CommandItemDisplay="Top" Width="100%" ShowFooter="true">
                                <CommandItemTemplate>
                                    <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" Text="Download" CssClass="btn_Red"
                                        runat="server" />
                                </CommandItemTemplate>
                                <Columns>
                                    <telerik:GridBoundColumn DataField="JobEntryNo" UniqueName="JobEntryNo" HeaderText="Case No"
                                        HeaderStyle-Width="45px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                        DataType="System.String" ReadOnly="true">
                                    </telerik:GridBoundColumn>
                                    <%-- <telerik:GridBoundColumn DataField="GivenTime" UniqueName="GivenTime" HeaderText="Given Time"
                                        HeaderStyle-Width="45px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                        DataType="System.String" ReadOnly="true">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="ReciveTime" UniqueName="ReciveTime" HeaderText="Receive Time"
                                        HeaderStyle-Width="45px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                        DataType="System.String" ReadOnly="true">
                                    </telerik:GridBoundColumn>--%>
                                    <telerik:GridBoundColumn DataField="Units" UniqueName="Units" HeaderText="Units"
                                        HeaderStyle-Width="45px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                        DataType="System.Int32" ReadOnly="true" Aggregate="Sum" FooterText=" " FooterStyle-Font-Bold="true"
                                        FooterStyle-HorizontalAlign="Center">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="TeethType" UniqueName="TeethType" HeaderText="Teeth Type"
                                        HeaderStyle-Width="45px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                        DataType="System.String" ReadOnly="true">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="JobType" UniqueName="JobType" HeaderText="Job Type"
                                        HeaderStyle-Width="45px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                        DataType="System.String" ReadOnly="true">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="Employee" UniqueName="Employee" HeaderText="Employee"
                                        HeaderStyle-Width="45px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                        DataType="System.String" ReadOnly="true">
                                    </telerik:GridBoundColumn>

                                </Columns>
                            </MasterTableView>
                            <ClientSettings AllowKeyboardNavigation="true">
                                <Scrolling AllowScroll="false" SaveScrollPosition="false" EnableVirtualScrollPaging="false"
                                    UseStaticHeaders="true" />
                                <KeyboardNavigationSettings FocusKey="G" />
                            </ClientSettings>
                        </telerik:RadGrid>
                    </td>
                </tr>
                <tr id="tr2" runat="server" visible="false">
                    <td>
                        <telerik:RadGrid ID="grdHR" runat="server"
                            AllowMultiRowEdit="false" Height="510px" SkinID="Pages_Grid_ForExport" AutoGenerateColumns="true"
                            TabIndex="-1" GridLines="Both" ItemStyle-BorderStyle="Solid" HeaderStyle-BorderStyle="Solid"
                            AllowSorting="true" OnSortCommand="grdLabTechnician_SortCommand">
                            <ExportSettings>
                                <Excel FileExtension="xls" />
                                <Pdf PageTitle="Report" Title="Report" />
                            </ExportSettings>
                            <MasterTableView CommandItemDisplay="Top" Width="100%" ShowFooter="true">
                                <CommandItemTemplate>
                                    <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" Text="Download" CssClass="btn_Red"
                                        runat="server" />
                                </CommandItemTemplate>

                            </MasterTableView>
                            <ClientSettings AllowKeyboardNavigation="true">
                                <Scrolling AllowScroll="false" SaveScrollPosition="false" EnableVirtualScrollPaging="false"
                                    UseStaticHeaders="true" />
                                <KeyboardNavigationSettings FocusKey="G" />
                            </ClientSettings>
                        </telerik:RadGrid>
                    </td>
                </tr>
            </table>
        </asp:Panel>

        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
    </form>
</body>
</html>
